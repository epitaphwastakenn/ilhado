using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using UnityEngine;

namespace Ilhado
{
    public static class UpdateInstaller
    {
        const string freshSuffix = ".novo";
        const int exitTimeoutMs = 90000;
        const int unlockTimeoutMs = 30000;

        sealed class Change
        {
            public string target;
            public string saved;
            public bool existed;
        }

        public static string StagedArguments(string install, int processId, string[] original)
        {
            var kept = new List<string>();
            for (int i = 1; i < original.Length; i++) kept.Add(UpdateFiles.Quote(original[i]));
            string encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(string.Join(" ", kept)));
            string log = Path.Combine(UpdateFiles.folder, "instalador-unity.log");
            return "-batchmode -nographics -applyUpdate " + UpdateFiles.Quote(install) + " -waitPid " + processId + " -logFile " + UpdateFiles.Quote(log) + (encoded.Length > 0 ? " -relaunch " + encoded : string.Empty);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Boot()
        {
            string install = SaveFolders.Argument("-applyUpdate");
            if (string.IsNullOrEmpty(install) || Application.isEditor) return;
            string staging = UpdateFiles.installFolder;
            string work = Path.GetDirectoryName(staging);
            string logPath = Path.Combine(work, UpdateFiles.logName);
            void Log(string text) => Append(logPath, text);
            string relaunch = string.Empty;
            string program = Path.Combine(install, UpdateFiles.executableName);
            var result = new UpdateResult { to = Application.version };
            try
            {
                string encoded = SaveFolders.Argument("-relaunch");
                if (!string.IsNullOrEmpty(encoded)) relaunch = Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
                install = Path.GetFullPath(install);
                program = Path.Combine(install, UpdateFiles.executableName);
                Log("instalando a " + Application.version + " em " + install);
                if (!string.Equals(Path.GetFileName(staging), UpdateFiles.stagingName, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("instalador fora da pasta de preparo");
                if (!File.Exists(program) || !Directory.Exists(Path.Combine(install, UpdateFiles.dataName))) throw new InvalidOperationException("a pasta do jogo não foi encontrada");
                WaitForExit(Log);
                result = Apply(install, staging, Path.Combine(work, UpdateFiles.rollbackName), Log);
            }
            catch (Exception exception)
            {
                result.ok = false;
                result.message = exception.Message;
                Log("falhou: " + exception);
            }
            try
            {
                UpdateFiles.WriteJson(Path.Combine(work, UpdateFiles.resultName), result);
                if (!result.damaged) UpdateFiles.DeleteFile(Path.Combine(work, UpdateFiles.journalName));
            }
            catch (Exception exception)
            {
                Log("resultado não gravado: " + exception.Message);
            }
            try
            {
                string chosen = result.damaged ? Path.Combine(staging, UpdateFiles.executableName) : program;
                Log("abrindo " + chosen);
                Process.Start(new ProcessStartInfo(chosen, relaunch) { WorkingDirectory = Path.GetDirectoryName(chosen), UseShellExecute = false });
            }
            catch (Exception exception)
            {
                Log("não deu para abrir o jogo: " + exception.Message);
            }
            Process.GetCurrentProcess().Kill();
        }

        static void WaitForExit(Action<string> log)
        {
            if (!int.TryParse(SaveFolders.Argument("-waitPid"), out int processId)) return;
            Process old;
            try
            {
                old = Process.GetProcessById(processId);
            }
            catch (ArgumentException)
            {
                return;
            }
            using (old)
            {
                log("esperando o jogo antigo fechar");
                if (!old.WaitForExit(exitTimeoutMs)) throw new TimeoutException("o jogo antigo não fechou");
            }
        }

        public static UpdateResult Apply(string install, string staging, string rollback, Action<string> log)
        {
            var result = new UpdateResult();
            UpdateManifest next = UpdateFiles.ReadManifest(staging);
            UpdateManifest previous = UpdateFiles.ReadManifest(install);
            if (next == null) throw new InvalidDataException("a versão nova está sem a lista de arquivos");
            result.to = next.version;
            result.from = previous != null ? previous.version : string.Empty;
            string problem = UpdateFiles.CheckTree(staging, null, null);
            if (problem != null) throw new InvalidDataException(problem);
            if (!UpdateFiles.IsWritable(install, out string reason)) throw new UnauthorizedAccessException("sem permissão para gravar na pasta do jogo", new IOException(reason));
            var pending = new List<ManifestFile>();
            foreach (ManifestFile file in next.files)
            {
                UpdateFiles.DeleteFile(UpdateFiles.SafePath(install, file.path) + freshSuffix);
                if (!UpdateFiles.Matches(UpdateFiles.SafePath(install, file.path), file)) pending.Add(file);
            }
            var obsolete = new List<ManifestFile>();
            if (previous != null)
            {
                foreach (ManifestFile file in previous.files)
                {
                    if (next.files.Exists(other => string.Equals(other.path, file.path, StringComparison.OrdinalIgnoreCase))) continue;
                    if (UpdateFiles.Matches(UpdateFiles.SafePath(install, file.path), file)) obsolete.Add(file);
                }
            }
            log(pending.Count + " arquivos para trocar, " + obsolete.Count + " para remover, " + (next.files.Count - pending.Count) + " iguais");
            foreach (ManifestFile file in pending) WaitUnlocked(UpdateFiles.SafePath(install, file.path));
            UpdateFiles.DeleteFolder(rollback);
            Directory.CreateDirectory(rollback);
            var changes = new List<Change>();
            string manifestTarget = Path.Combine(install, UpdateFiles.manifestName);
            foreach (ManifestFile file in pending) changes.Add(Save(install, rollback, file.path));
            Change manifestChange = Save(install, rollback, UpdateFiles.manifestName);
            var removals = new List<Change>();
            foreach (ManifestFile file in obsolete) removals.Add(Save(install, rollback, file.path));
            var applied = new List<Change>();
            try
            {
                for (int i = 0; i < pending.Count; i++)
                {
                    applied.Add(changes[i]);
                    Replace(UpdateFiles.SafePath(staging, pending[i].path), changes[i].target);
                    if (!UpdateFiles.Matches(changes[i].target, pending[i])) throw new IOException("cópia incompleta de " + pending[i].path);
                }
                foreach (Change removal in removals)
                {
                    applied.Add(removal);
                    File.Delete(removal.target);
                }
                applied.Add(manifestChange);
                Replace(Path.Combine(staging, UpdateFiles.manifestName), manifestTarget);
                result.ok = true;
                log("instalação concluída");
            }
            catch (Exception exception)
            {
                log("erro na cópia, desfazendo: " + exception);
                result.message = "o Windows não deixou trocar os arquivos do jogo";
                result.damaged = !Restore(applied, log);
            }
            return result;
        }

        static Change Save(string install, string rollback, string relative)
        {
            var change = new Change { target = UpdateFiles.SafePath(install, relative), saved = UpdateFiles.SafePath(rollback, relative) };
            change.existed = File.Exists(change.target);
            if (!change.existed) return change;
            Directory.CreateDirectory(Path.GetDirectoryName(change.saved));
            File.Copy(change.target, change.saved, true);
            File.SetAttributes(change.saved, FileAttributes.Normal);
            return change;
        }

        static void Replace(string source, string target)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(target));
            string fresh = target + freshSuffix;
            File.Copy(source, fresh, true);
            if (File.Exists(target))
            {
                File.SetAttributes(target, FileAttributes.Normal);
                File.Delete(target);
            }
            File.Move(fresh, target);
        }

        static bool Restore(List<Change> applied, Action<string> log)
        {
            bool complete = true;
            for (int i = applied.Count - 1; i >= 0; i--)
            {
                Change change = applied[i];
                UpdateFiles.DeleteFile(change.target + freshSuffix);
                bool restored = false;
                for (int attempt = 0; attempt < 10 && !restored; attempt++)
                {
                    try
                    {
                        if (change.existed) File.Copy(change.saved, change.target, true);
                        else if (File.Exists(change.target)) File.Delete(change.target);
                        restored = true;
                    }
                    catch (Exception exception)
                    {
                        log("tentando restaurar " + change.target + ": " + exception.Message);
                        Thread.Sleep(500);
                    }
                }
                complete &= restored;
            }
            log(complete ? "versão anterior restaurada" : "a versão anterior NÃO voltou por completo");
            return complete;
        }

        static void WaitUnlocked(string path)
        {
            if (!File.Exists(path)) return;
            FileAttributes attributes = File.GetAttributes(path);
            if ((attributes & FileAttributes.ReadOnly) != 0) File.SetAttributes(path, attributes & ~FileAttributes.ReadOnly);
            Stopwatch clock = Stopwatch.StartNew();
            while (true)
            {
                try
                {
                    using (new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) return;
                }
                catch (Exception exception)
                {
                    if (clock.ElapsedMilliseconds > unlockTimeoutMs) throw new IOException("o arquivo " + Path.GetFileName(path) + " está em uso por outro programa. Feche as outras janelas do Ilhado e tente de novo", exception);
                    Thread.Sleep(400);
                }
            }
        }

        static void Append(string path, string text)
        {
            try
            {
                File.AppendAllText(path, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + text + Environment.NewLine, new UTF8Encoding(false));
            }
            catch (Exception)
            {
                UnityEngine.Debug.LogWarning("[Atualização] " + text);
            }
        }
    }
}
