using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Threading;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(5000)]
    public sealed class AutoPilotFilme : MonoBehaviour
    {
        const int waitingLimit = 6;
        const float readyLimit = 6f;

        AutoPilot pilot;
        string file;
        string folder;
        string encoder;
        int rate;
        int width;
        int height;
        bool sounds;
        bool wasMuted;
        bool rolling;
        bool ended;
        bool blank;
        Texture2D picture;
        Thread worker;
        Process process;
        BlockingCollection<byte[]> waiting;
        readonly ConcurrentBag<byte[]> spare = new ConcurrentBag<byte[]>();
        BinaryWriter wave;
        int waveBytes;
        int channels = 2;
        string failure;

        static AutoPilotFilme watched;
        static string watchedName;
        static bool watchKnown;

        public static AutoPilotFilme current { get; private set; }
        public int frameCount { get; private set; }
        public float seconds => frameCount / (float)rate;
        public bool isRolling => rolling;
        public bool clean { get; set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            watched = null;
            watchedName = null;
            watchKnown = false;
            current = null;
        }

        public static AutoPilotFilme Begin(AutoPilot pilot, string name, int rate = 30, bool sound = true, int width = 1920, int height = 1080)
        {
            if (current != null) current.End();
            var holder = new GameObject("[Filme]");
            DontDestroyOnLoad(holder);
            var film = holder.AddComponent<AutoPilotFilme>();
            current = film;
            film.pilot = pilot;
            film.rate = Mathf.Clamp(rate, 10, 120);
            film.width = width / 2 * 2;
            film.height = height / 2 * 2;
            film.sounds = sound;
            film.wasMuted = pilot.muted;
            film.folder = Path.Combine(pilot.shotFolder, name);
            film.file = Path.Combine(pilot.shotFolder, name);
            film.encoder = Argument("-filmeCodec", null);
            if (film.encoder != null && !File.Exists(film.encoder)) film.encoder = null;
            pilot.Fit(film.width, film.height);
            Time.captureFramerate = film.rate;
            film.StartCoroutine(film.Roll());
            return film;
        }

        public IEnumerator Ready()
        {
            float limit = Time.realtimeSinceStartup + readyLimit;
            while (!rolling && !ended && Time.realtimeSinceStartup < limit) yield return null;
        }

        static string Argument(string flag, string fallback)
        {
            string[] args = Environment.GetCommandLineArgs();
            int at = Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length && !args[at + 1].StartsWith("-") ? args[at + 1] : fallback;
        }

        static float Number(string flag, float fallback) => float.TryParse(Argument(flag, null), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float value) ? value : fallback;

        internal static void Watch(AutoPilot pilot, float t)
        {
            if (!watchKnown)
            {
                watchKnown = true;
                watchedName = Argument("-filmar", null);
            }
            if (watchedName == null) return;
            if (watched == null)
            {
                if (t < Number("-filmarDe", 0f)) return;
                string[] size = Argument("-filmarTela", "1920x1080").Split('x');
                watched = Begin(pilot, watchedName, (int)Number("-filmarQuadros", 30f), true, int.Parse(size[0]), int.Parse(size[1]));
                watched.clean = Array.IndexOf(Environment.GetCommandLineArgs(), "-filmarLimpo") >= 0;
                return;
            }
            float until = Number("-filmarAte", 0f);
            if (until <= 0f || watched.seconds < until - Number("-filmarDe", 0f)) return;
            watched.End();
            watchedName = null;
        }

        IEnumerator Roll()
        {
            var last = new WaitForEndOfFrame();
            float limit = Time.realtimeSinceStartup + readyLimit;
            while (!pilot.Fits(width, height) && Time.realtimeSinceStartup < limit) yield return last;
            yield return last;
            RenderTexture source = pilot.picture;
            if (source == null)
            {
                pilot.Note("FALHA filme sem imagem: use -offscreenShots");
                End();
                yield break;
            }
            width = source.width / 2 * 2;
            height = source.height / 2 * 2;
            picture = new Texture2D(width, height, TextureFormat.RGB24, false);
            waiting = new BlockingCollection<byte[]>(waitingLimit);
            if (encoder == null) Directory.CreateDirectory(folder);
            else Open();
            worker = new Thread(Write) { IsBackground = true, Priority = System.Threading.ThreadPriority.AboveNormal };
            worker.Start();
            if (sounds) Listen();
            rolling = true;
            while (rolling)
            {
                yield return last;
                if (rolling) Take();
            }
        }

        void Take()
        {
            RenderTexture source = pilot.picture;
            if (source == null) return;
            RenderTexture before = RenderTexture.active;
            RenderTexture.active = source;
            picture.ReadPixels(new Rect(0f, 0f, width, height), 0, 0, false);
            RenderTexture.active = before;
            int size = width * height * 3;
            if (!spare.TryTake(out byte[] buffer) || buffer.Length != size) buffer = new byte[size];
            NativeArray<byte> raw = picture.GetRawTextureData<byte>();
            NativeArray<byte>.Copy(raw, 0, buffer, 0, size);
            while (failure == null && !waiting.TryAdd(buffer, 200)) { }
            frameCount++;
        }

        void Open()
        {
            string options = $"-y -hide_banner -loglevel error -f rawvideo -pixel_format rgb24 -video_size {width}x{height} -framerate {rate} -i - -vf \"vflip,scale=in_range=pc:out_range=tv:out_color_matrix=bt709,format=yuv420p\" -c:v h264_nvenc -preset p7 -rc vbr -cq 18 -b:v 0 -colorspace bt709 -color_primaries bt709 -color_trc bt709 -movflags +faststart \"{file}_mudo.mp4\"";
            process = Process.Start(new ProcessStartInfo(encoder, options) { UseShellExecute = false, RedirectStandardInput = true, CreateNoWindow = true });
        }

        void Write()
        {
            int index = 0;
            try
            {
                Stream pipe = process != null ? process.StandardInput.BaseStream : null;
                foreach (byte[] buffer in waiting.GetConsumingEnumerable())
                {
                    if (pipe != null) pipe.Write(buffer, 0, buffer.Length);
                    else File.WriteAllBytes(Path.Combine(folder, $"f_{index:00000}.jpg"), ImageConversion.EncodeArrayToJPG(buffer, UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8_SRGB, (uint)width, (uint)height, 0, 95));
                    index++;
                    spare.Add(buffer);
                }
                if (pipe != null) pipe.Close();
            }
            catch (Exception exception)
            {
                failure = exception.Message;
            }
        }

        void Listen()
        {
            pilot.muted = false;
            AudioListener.volume = GameSettings.masterVolume * EarVeil.gain;
            channels = AudioSettings.speakerMode == AudioSpeakerMode.Mono ? 1 : 2;
            wave = new BinaryWriter(new FileStream(file + ".wav", FileMode.Create));
            Header();
            AudioRenderer.Start();
        }

        void Header()
        {
            int frequency = AudioSettings.outputSampleRate;
            wave.Seek(0, SeekOrigin.Begin);
            wave.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
            wave.Write(36 + waveBytes);
            wave.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
            wave.Write(16);
            wave.Write((short)1);
            wave.Write((short)channels);
            wave.Write(frequency);
            wave.Write(frequency * channels * 2);
            wave.Write((short)(channels * 2));
            wave.Write((short)16);
            wave.Write(System.Text.Encoding.ASCII.GetBytes("data"));
            wave.Write(waveBytes);
        }

        void Update()
        {
            if (ended) return;
            NetworkManager network = NetworkManager.Singleton;
            if (network != null && network.NetworkTimeSystem != null) network.NetworkTimeSystem.Advance(Time.deltaTime - Time.unscaledDeltaTime);
            if (rolling && Game.session != null && Game.session.state == SessionState.Menu) End();
        }

        void LateUpdate()
        {
            if (ended) return;
            if (Time.captureFramerate != rate) Time.captureFramerate = rate;
            if (Game.ui != null && clean)
            {
                blank = true;
                Game.ui.hudCanvas.enabled = Game.ui.noticesCanvas.enabled = false;
            }
            else if (blank && Game.ui != null)
            {
                blank = false;
                Game.ui.hudCanvas.enabled = Game.ui.noticesCanvas.enabled = true;
            }
            if (!rolling || wave == null) return;
            int count = AudioRenderer.GetSampleCountForCaptureFrame() * channels;
            if (count <= 0) return;
            var buffer = new NativeArray<float>(count, Allocator.Temp);
            if (AudioRenderer.Render(buffer))
            {
                for (int i = 0; i < count; i++) wave.Write((short)Mathf.Clamp(Mathf.RoundToInt(buffer[i] * 32767f), -32768, 32767));
                waveBytes += count * 2;
            }
            buffer.Dispose();
        }

        public void End()
        {
            if (ended) return;
            ended = true;
            rolling = false;
            Time.captureFramerate = 0;
            if (blank && Game.ui != null) Game.ui.hudCanvas.enabled = Game.ui.noticesCanvas.enabled = true;
            if (waiting != null)
            {
                waiting.CompleteAdding();
                worker.Join(60000);
            }
            if (wave != null)
            {
                AudioRenderer.Stop();
                Header();
                wave.Dispose();
                pilot.muted = wasMuted;
            }
            if (process != null)
            {
                process.WaitForExit(60000);
                Join();
            }
            if (picture != null) Destroy(picture);
            pilot.Note($"FILME {Path.GetFileName(file)} quadros={frameCount} segundos={seconds:0.0} {width}x{height}{(failure != null ? " FALHA " + failure : string.Empty)}");
            if (current == this) current = null;
            Destroy(gameObject);
        }

        void Join()
        {
            string silent = file + "_mudo.mp4";
            string final = file + ".mp4";
            if (File.Exists(final)) File.Delete(final);
            if (wave == null)
            {
                if (File.Exists(silent)) File.Move(silent, final);
                return;
            }
            string options = $"-y -hide_banner -loglevel error -i \"{silent}\" -i \"{file}.wav\" -c:v copy -c:a aac -b:a 256k -shortest -movflags +faststart \"{final}\"";
            using (Process joining = Process.Start(new ProcessStartInfo(encoder, options) { UseShellExecute = false, CreateNoWindow = true })) joining.WaitForExit(60000);
            if (!File.Exists(final)) return;
            File.Delete(silent);
            File.Delete(file + ".wav");
        }

        void OnApplicationQuit() => End();

        void OnDestroy()
        {
            if (!ended) End();
        }
    }
}
