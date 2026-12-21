using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Networking;
using Debug = UnityEngine.Debug;

namespace Ilhado
{
    public enum UpdateState
    {
        Idle,
        Checking,
        Current,
        Offline,
        Available,
        Downloading,
        Verifying,
        Installing,
        Blocked,
        Failed,
        Postponed
    }

    [NoAutoStaticsCleanup]
    public class UpdateManager : MonoBehaviour
    {
        public const string pageUrl = "https://github.com/epitaphwastakenn/ilhado/releases/latest";

        const string releaseUrl = "https://github.com/epitaphwastakenn/ilhado/releases/latest/download/";
        const string infoName = "version.json";
        const string partialSuffix = ".parcial";
        const int checkTimeout = 8;
        const int infoLimit = 65536;
        const int maximumAttempts = 6;
        const float stallSeconds = 20f;
        const float farewellSeconds = 1.6f;
        const long spareSpace = 200L * 1024 * 1024;

        public static UpdateManager instance { get; private set; }

        readonly CancellationTokenSource quitting = new CancellationTokenSource();
        UnityWebRequest activeRequest;
        Coroutine work;
        string baseUrl;
        string failure;
        bool cancelled;
        volatile float taskProgress;
        float speedClock;
        long speedBytes;

        public UpdateState state { get; private set; }
        public UpdateInfo info { get; private set; }
        public string message { get; private set; } = string.Empty;
        public float progress { get; private set; }
        public long downloaded { get; private set; }
        public float bytesPerSecond { get; private set; }
        public int changes { get; private set; }

        public bool isBusy => state == UpdateState.Downloading || state == UpdateState.Verifying || state == UpdateState.Installing;
        public bool hasUpdate => info != null && GameVersion.IsNewer(info.version, Application.version);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => instance = null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (instance != null || Application.isEditor || SaveFolders.Argument("-applyUpdate") != null) return;
            string url = TestUrl();
            if (url == null && (SaveFolders.isAutopilot || Debug.isDebugBuild || Application.isBatchMode)) return;
            var holder = new GameObject("[Atualização]");
            DontDestroyOnLoad(holder);
            instance = holder.AddComponent<UpdateManager>();
            instance.baseUrl = url ?? releaseUrl;
        }

        static string TestUrl()
        {
            string value = SaveFolders.Argument("-updateUrl");
            if (string.IsNullOrEmpty(value)) return null;
            bool local = Uri.TryCreate(value, UriKind.Absolute, out Uri uri) && uri.Scheme == Uri.UriSchemeHttp && uri.Host == "127.0.0.1" && uri.UserInfo.Length == 0;
            if (!local) Debug.LogWarning("[Atualização] -updateUrl ignorado: só vale para http://127.0.0.1.");
            return local ? uri.GetLeftPart(UriPartial.Path).TrimEnd('/') + "/" : null;
        }

        IEnumerator Start()
        {
            gameObject.AddComponent<UpdateScreenHost>();
            if (string.Equals(Path.GetFileName(UpdateFiles.installFolder), UpdateFiles.stagingName, StringComparison.OrdinalIgnoreCase) && File.Exists(Path.Combine(Path.GetDirectoryName(UpdateFiles.installFolder), UpdateFiles.resultName)))
            {
                Set(UpdateState.Blocked, "A última atualização não terminou de ser instalada. Baixe o jogo de novo pela página de downloads para consertar a pasta dele. Seus mundos estão guardados.");
                yield break;
            }
            if (ResumeInterrupted()) yield break;
            UpdateResult last = UpdateFiles.ReadJson<UpdateResult>(Path.Combine(UpdateFiles.folder, UpdateFiles.resultName));
            bool finished = last != null && last.ok;
            Task cleaning = Task.Run(() => CleanUp(finished));
            if (last != null && last.ok && last.to == Application.version) GameEvents.Notify("Jogo atualizado para a versão " + Application.version + "!", UiTheme.good);
            if (last != null) Debug.Log("[Atualização] Resultado da instalação: ok=" + last.ok + " versão=" + last.to + " " + last.message);
            yield return Check();
            if (state != UpdateState.Available) yield break;
            while (!cleaning.IsCompleted) yield return null;
            if (last != null && last.to == info.version)
            {
                Set(UpdateState.Failed, last.ok ? "A versão " + info.version + " foi instalada, mas o jogo continua na " + Application.version + "." : "Não deu para instalar a versão " + info.version + ": " + last.message + ".\n\nO jogo continua como estava, na versão " + Application.version + ".");
                yield break;
            }
            Begin(false);
        }

        void OnDestroy()
        {
            quitting.Cancel();
            if (activeRequest != null) activeRequest.Abort();
            if (instance == this) instance = null;
        }

        void Set(UpdateState next, string text = "")
        {
            state = next;
            message = text ?? string.Empty;
            changes++;
            Debug.Log("[Atualização] " + next + (message.Length > 0 ? ": " + message : string.Empty));
        }

        public void Begin() => Begin(true);

        void Begin(bool refresh)
        {
            if (work != null || isBusy) return;
            cancelled = false;
            work = StartCoroutine(Work(refresh));
        }

        public void Postpone()
        {
            if (state == UpdateState.Installing) return;
            cancelled = true;
            if (activeRequest != null) activeRequest.Abort();
            if (!isBusy && state != UpdateState.Checking) Set(UpdateState.Postponed);
        }

        public void OpenPage() => Application.OpenURL(pageUrl);

        public static bool IsNewerHost(string hostVersion) => GameVersion.IsNewer(CleanVersion(hostVersion), Application.version);

        public static string CleanVersion(string version)
        {
            int dash = version != null ? version.IndexOf('-') : -1;
            return dash >= 0 ? version.Substring(dash + 1) : version ?? string.Empty;
        }

        public static void OfferFor(string hostVersion)
        {
            if (instance == null || Game.ui == null || !IsNewerHost(hostVersion)) return;
            Debug.Log("[Atualização] O host usa a " + CleanVersion(hostVersion) + "; oferecendo atualizar.");
            Game.ui.Confirm("Versões diferentes", "Quem está hospedando usa a versão " + CleanVersion(hostVersion) + " e você tem a " + Application.version + ". Quer atualizar agora para entrar?", "Atualizar agora", instance.Begin);
        }

        IEnumerator Work(bool refresh)
        {
            if (refresh || !hasUpdate) yield return Check();
            while (hasUpdate && !cancelled && Game.session != null && Game.session.state != SessionState.Menu) yield return null;
            if (!hasUpdate)
            {
                work = null;
                if (state == UpdateState.Offline) Set(UpdateState.Failed, "Não deu para falar com a página de downloads. Confira a internet e tente de novo.");
                else if (state == UpdateState.Current) Set(UpdateState.Failed, "A versão mais nova ainda não está na página de downloads. Tente de novo daqui a pouco.");
                yield break;
            }
            failure = null;
            if (!cancelled) yield return Prepare();
            work = null;
            if (cancelled) Set(UpdateState.Postponed);
            else if (failure != null) Set(UpdateState.Failed, failure);
        }

        IEnumerator Check()
        {
            Set(UpdateState.Checking);
            for (int attempt = 0; attempt < 2; attempt++)
            {
                using (UnityWebRequest request = Create(infoName, new DownloadHandlerBuffer()))
                {
                    request.timeout = checkTimeout;
                    activeRequest = request;
                    UnityWebRequestAsyncOperation operation = request.SendWebRequest();
                    while (!operation.isDone)
                    {
                        if (request.downloadedBytes > infoLimit) request.Abort();
                        yield return null;
                    }
                    activeRequest = null;
                    if (request.result == UnityWebRequest.Result.Success)
                    {
                        Read(request.downloadHandler.text);
                        yield break;
                    }
                    Debug.Log("[Atualização] Verificação falhou: " + request.error + " (" + request.responseCode + ")");
                }
                yield return new WaitForSecondsRealtime(1.5f);
            }
            Set(UpdateState.Offline, "Sem contato com a página de downloads");
        }

        void Read(string text)
        {
            UpdateInfo found = null;
            try
            {
                found = JsonUtility.FromJson<UpdateInfo>(text);
            }
            catch (ArgumentException exception)
            {
                Debug.LogWarning("[Atualização] " + infoName + " ilegível: " + exception.Message);
            }
            string problem = found == null ? "arquivo vazio" : found.Problem();
            if (problem != null)
            {
                Debug.LogWarning("[Atualização] " + infoName + " recusado: " + problem);
                Set(UpdateState.Offline, "Sem contato com a página de downloads");
                return;
            }
            info = found;
            Set(hasUpdate ? UpdateState.Available : UpdateState.Current, hasUpdate ? info.version : string.Empty);
        }

        UnityWebRequest Create(string file, DownloadHandler handler)
        {
            var request = new UnityWebRequest(baseUrl + file, UnityWebRequest.kHttpVerbGET, handler, null);
            request.redirectLimit = 6;
            request.SetRequestHeader("Cache-Control", "no-cache");
            return request;
        }

        IEnumerator Prepare()
        {
            string install = UpdateFiles.installFolder;
            if (!UpdateFiles.IsWritable(install, out string reason))
            {
                Debug.Log("[Atualização] Pasta protegida: " + reason);
                Set(UpdateState.Blocked, "Saiu a versão " + info.version + ", mas o Windows não deixa o jogo gravar na própria pasta:\n" + install + "\n\nMova a pasta do Ilhado para outro lugar (Documentos ou Área de Trabalho, por exemplo) e abra de novo, ou baixe a versão nova pela página.");
                yield break;
            }
            if (OtherWindowOpen(install))
            {
                failure = "Tem outra janela deste mesmo Ilhado aberta. Feche ela e tente de novo.";
                yield break;
            }
            long unpacked = info.unpacked > 0 ? info.unpacked : info.size * 3;
            long needed = info.size + unpacked * 2 + spareSpace;
            Directory.CreateDirectory(UpdateFiles.folder);
            Directory.CreateDirectory(UpdateFiles.downloads);
            long free = Math.Min(Math.Min(UpdateFiles.FreeSpace(UpdateFiles.folder), UpdateFiles.FreeSpace(UpdateFiles.downloads)), UpdateFiles.FreeSpace(install) + info.size + unpacked);
            if (free < needed)
            {
                Set(UpdateState.Blocked, "Saiu a versão " + info.version + ", mas falta espaço no disco. Libere pelo menos " + Megabytes(needed - free) + " MB e tente de novo.");
                yield break;
            }
            string signature = info.sha256.Substring(0, 12).ToLowerInvariant();
            string zip = Path.Combine(UpdateFiles.downloads, Path.GetFileNameWithoutExtension(info.file) + "-" + signature + ".zip");
            for (int round = 0; round < 2; round++)
            {
                failure = null;
                Set(UpdateState.Downloading);
                yield return Download(zip + partialSuffix);
                if (cancelled || failure != null) yield break;
                Set(UpdateState.Verifying, "Conferindo o arquivo...");
                yield return Run(() => Unpack(zip + partialSuffix, info, quitting.Token));
                if (failure == null) break;
                UpdateFiles.DeleteFile(zip + partialSuffix);
            }
            if (cancelled || failure != null) yield break;
            while (Game.session != null && Game.session.state != SessionState.Menu) yield return null;
            Set(UpdateState.Installing, "O jogo vai fechar e abrir de novo sozinho em alguns segundos.");
            yield return new WaitForSecondsRealtime(farewellSeconds);
            Launch(install, 1);
        }

        static bool OtherWindowOpen(string install)
        {
            string program = Path.Combine(install, UpdateFiles.executableName);
            int own = Process.GetCurrentProcess().Id;
            foreach (Process process in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(UpdateFiles.executableName)))
            {
                using (process)
                {
                    try
                    {
                        if (process.Id != own && string.Equals(process.MainModule.FileName, program, StringComparison.OrdinalIgnoreCase)) return true;
                    }
                    catch (Exception exception)
                    {
                        Debug.Log("[Atualização] Processo " + process.Id + " não identificado: " + exception.Message);
                    }
                }
            }
            return false;
        }

        void Unpack(string zip, UpdateInfo expected, CancellationToken token)
        {
            var file = new FileInfo(zip);
            if (!file.Exists || file.Length != expected.size || !string.Equals(UpdateFiles.Hash(zip), expected.sha256, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("o arquivo baixado chegou corrompido");
            token.ThrowIfCancellationRequested();
            UpdateFiles.Extract(zip, UpdateFiles.staging, value => taskProgress = value * 0.7f, token);
            string problem = UpdateFiles.CheckTree(UpdateFiles.staging, expected.version, value => taskProgress = 0.7f + value * 0.3f);
            if (problem != null) throw new InvalidDataException(problem);
        }

        IEnumerator Run(Action action)
        {
            taskProgress = 0f;
            Task task = Task.Run(action);
            while (!task.IsCompleted)
            {
                progress = taskProgress;
                yield return null;
            }
            if (!task.IsFaulted) yield break;
            Exception exception = task.Exception.GetBaseException();
            failure = "Não deu para preparar a atualização: " + exception.Message + ".";
            Debug.LogWarning("[Atualização] " + exception);
        }

        IEnumerator Download(string path)
        {
            int attempt = 0;
            while (!cancelled)
            {
                var existing = new FileInfo(path);
                long start = existing.Exists ? existing.Length : 0;
                if (start == info.size) yield break;
                if (start > info.size)
                {
                    UpdateFiles.DeleteFile(path);
                    start = 0;
                }
                var handler = new UpdateDownload(path, info.size, start);
                long code;
                string error;
                using (UnityWebRequest request = Create(info.file, handler))
                {
                    handler.request = request;
                    if (start > 0) request.SetRequestHeader("Range", "bytes=" + start + "-");
                    activeRequest = request;
                    UnityWebRequestAsyncOperation operation = request.SendWebRequest();
                    float lastChange = Time.unscaledTime;
                    long lastBytes = start;
                    speedClock = Time.unscaledTime;
                    speedBytes = start;
                    while (!operation.isDone)
                    {
                        float now = Time.unscaledTime;
                        if (handler.bytes != lastBytes)
                        {
                            lastBytes = handler.bytes;
                            lastChange = now;
                        }
                        else if (now - lastChange > stallSeconds) request.Abort();
                        Track(handler.bytes, now);
                        yield return null;
                    }
                    activeRequest = null;
                    handler.Finish();
                    code = request.responseCode;
                    error = handler.problem ?? request.error;
                    Track(handler.bytes, Time.unscaledTime);
                    if (handler.bytes > start) attempt = 0;
                    Debug.Log("[Atualização] Download: código " + code + ", de " + start + " até " + handler.bytes + " de " + info.size + (error != null ? ", erro " + error : string.Empty));
                    if (handler.problem != null) UpdateFiles.DeleteFile(path);
                }
                if (cancelled || new FileInfo(path) is { Exists: true } done && done.Length == info.size) yield break;
                if (code == 416) UpdateFiles.DeleteFile(path);
                attempt++;
                if (attempt >= maximumAttempts)
                {
                    failure = "O download parou no meio. Confira a internet e tente de novo: ele continua de onde estava.";
                    yield break;
                }
                message = "A conexão caiu, tentando de novo...";
                changes++;
                float wait = Time.unscaledTime + Mathf.Min(8f, Mathf.Pow(2f, attempt - 1));
                while (Time.unscaledTime < wait && !cancelled) yield return null;
                message = string.Empty;
                changes++;
            }
        }

        void Track(long bytes, float now)
        {
            downloaded = bytes;
            progress = (float)((double)bytes / info.size);
            float span = now - speedClock;
            if (span < 0.8f) return;
            bytesPerSecond = Mathf.Max(0f, (bytes - speedBytes) / span);
            speedBytes = bytes;
            speedClock = now;
        }

        void Launch(string install, int attempt)
        {
            try
            {
                UpdateFiles.WriteJson(Path.Combine(UpdateFiles.folder, UpdateFiles.journalName), new UpdateJournal { install = install, version = info != null ? info.version : string.Empty, attempts = attempt });
                string program = Path.Combine(UpdateFiles.staging, UpdateFiles.executableName);
                string arguments = UpdateInstaller.StagedArguments(install, Process.GetCurrentProcess().Id, Environment.GetCommandLineArgs());
                Process.Start(new ProcessStartInfo(program, arguments) { WorkingDirectory = UpdateFiles.staging, UseShellExecute = false });
                Debug.Log("[Atualização] Instalador aberto; fechando o jogo.");
                Application.Quit();
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Atualização] " + exception);
                UpdateFiles.DeleteFile(Path.Combine(UpdateFiles.folder, UpdateFiles.journalName));
                failure = "Não deu para abrir o instalador (" + exception.Message + "). O antivírus pode ter bloqueado.";
            }
        }

        bool ResumeInterrupted()
        {
            string journalPath = Path.Combine(UpdateFiles.folder, UpdateFiles.journalName);
            UpdateJournal journal = UpdateFiles.ReadJson<UpdateJournal>(journalPath);
            if (journal == null || File.Exists(Path.Combine(UpdateFiles.folder, UpdateFiles.resultName))) return false;
            bool same = string.Equals(journal.install, UpdateFiles.installFolder, StringComparison.OrdinalIgnoreCase);
            if (!same || journal.attempts >= 2 || UpdateFiles.CheckTree(UpdateFiles.staging, journal.version, null) != null) return false;
            Set(UpdateState.Installing, "Terminando a atualização que tinha sido interrompida.");
            Launch(journal.install, journal.attempts + 1);
            return failure == null;
        }

        static void CleanUp(bool finished)
        {
            for (int attempt = 0; attempt < 20; attempt++)
            {
                try
                {
                    UpdateFiles.DeleteFile(Path.Combine(UpdateFiles.folder, UpdateFiles.resultName));
                    UpdateFiles.DeleteFile(Path.Combine(UpdateFiles.folder, UpdateFiles.journalName));
                    UpdateFiles.DeleteFolder(UpdateFiles.staging);
                    UpdateFiles.DeleteFolder(UpdateFiles.rollback);
                    if (!Directory.Exists(UpdateFiles.downloads)) return;
                    foreach (string partial in Directory.GetFiles(UpdateFiles.downloads, "*" + partialSuffix))
                    {
                        if (finished || File.GetLastWriteTimeUtc(partial) < DateTime.UtcNow.AddDays(-14)) UpdateFiles.DeleteFile(partial);
                    }
                    return;
                }
                catch (Exception)
                {
                    Thread.Sleep(500);
                }
            }
        }

        public static string Megabytes(long bytes) => (bytes / 1048576f).ToString("0.0").Replace('.', ',');
    }
}
