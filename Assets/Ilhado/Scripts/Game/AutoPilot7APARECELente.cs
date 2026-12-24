using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot7APARECE
    {
        [DllImport("kernel32.dll")]
        static extern System.IntPtr GetCurrentThread();

        [DllImport("kernel32.dll")]
        static extern bool QueryThreadCycleTime(System.IntPtr thread, out ulong cycles);

        static double cyclesPerMs;

        static ulong Cycles()
        {
            QueryThreadCycleTime(GetCurrentThread(), out ulong cycles);
            return cycles;
        }

        static void Calibrate()
        {
            double best = 0.0;
            for (int round = 0; round < 12; round++)
            {
                ulong from = Cycles();
                var watch = System.Diagnostics.Stopwatch.StartNew();
                double junk = 1.0;
                while (watch.Elapsed.TotalMilliseconds < 4.0) junk = System.Math.Sqrt(junk + 1.0);
                best = System.Math.Max(best, (Cycles() - from) / watch.Elapsed.TotalMilliseconds);
            }
            cyclesPerMs = best;
        }

        static ulong scaleAt;
        static double scaleWorst;
        static string scaleBusiest = string.Empty;
        static readonly List<string> scaleHeavy = new List<string>();
        static readonly List<float> scaleCosts = new List<float>(1 << 18);

        [DefaultExecutionOrder(799)]
        sealed class ScaleBefore : MonoBehaviour
        {
            void LateUpdate() => scaleAt = Cycles();
        }

        [DefaultExecutionOrder(801)]
        sealed class ScaleAfter : MonoBehaviour
        {
            void LateUpdate()
            {
                double last = (Cycles() - scaleAt) / cyclesPerMs;
                VultoDirector director = VultoDirector.current;
                if (director.phase == "Idle") return;
                scaleCosts.Add((float)last);
                if (last > 0.4) scaleHeavy.Add($"{last:0.00} {director.phase} {(director.phase == "Seek" ? director.searching : director.act.kind)} {string.Join("/", director.places.tally)} q{Time.frameCount}");
                if (last <= scaleWorst) return;
                scaleWorst = last;
                scaleBusiest = director.phase + " " + (director.phase == "Seek" ? director.searching : director.act.kind);
            }
        }

        static readonly List<float> drawWith = new List<float>(1 << 17);
        static readonly List<float> drawWithout = new List<float>(1 << 17);
        static ulong drawFrom;
        static int drawAsked;

        static void StartScale()
        {
            Calibrate();
            var holder = new GameObject("[Balanca]");
            holder.AddComponent<ScaleBefore>();
            holder.AddComponent<ScaleAfter>();
            UnityEngine.Rendering.RenderPipelineManager.beginContextRendering += (context, views) =>
            {
                drawFrom = Cycles();
                drawAsked = VultoDirector.current.eye.drawCount;
            };
            UnityEngine.Rendering.RenderPipelineManager.endContextRendering += (context, views) =>
            {
                float cost = (float)((Cycles() - drawFrom) / cyclesPerMs);
                if (!views.Contains(Eye())) return;
                (VultoDirector.current.eye.drawCount > drawAsked ? drawWith : drawWithout).Add(cost);
            };
        }

        static float Part(List<float> costs, double share) => costs.Count == 0 ? 0f : costs[(int)((costs.Count - 1) * share)];

        static void SayScale()
        {
            if (cyclesPerMs <= 0.0) return;
            scaleCosts.Sort();
            drawWith.Sort();
            drawWithout.Sort();
            Say($"PESO diretor: {scaleCosts.Count} quadros, metade {Part(scaleCosts, 0.5):0.000} ms, 99% {Part(scaleCosts, 0.99):0.000} ms, 99,9% {Part(scaleCosts, 0.999):0.000} ms, pior {scaleWorst:0.000} ms em {scaleBusiest}");
            Say($"PESO acima de 0,4 ms: {scaleHeavy.Count}; " + string.Join("; ", scaleHeavy.GetRange(0, Mathf.Min(40, scaleHeavy.Count))));
            Say($"PESO desenho: com olhada {drawWith.Count} quadros metade {Part(drawWith, 0.5):0.000} 95% {Part(drawWith, 0.95):0.000}; sem {drawWithout.Count} metade {Part(drawWithout, 0.5):0.000} 95% {Part(drawWithout, 0.95):0.000}; diferenca da metade {Part(drawWith, 0.5) - Part(drawWithout, 0.5):0.000} ms");
        }

        static IEnumerator Photograph(Camera view, Vector3 aim, string name)
        {
            yield return new WaitForEndOfFrame();
            var holder = new GameObject("[Foto]").AddComponent<Camera>();
            holder.CopyFrom(view);
            holder.enabled = false;
            holder.transform.SetPositionAndRotation(view.transform.position, Quaternion.LookRotation(aim - view.transform.position));
            var sheet = new RenderTexture(960, 540, 24);
            holder.targetTexture = sheet;
            holder.Render();
            RenderTexture.active = sheet;
            var picture = new Texture2D(960, 540, TextureFormat.RGB24, false);
            picture.ReadPixels(new Rect(0, 0, 960, 540), 0, 0);
            picture.Apply();
            RenderTexture.active = null;
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(pilot.shotFolder, name + ".png"), picture.EncodeToPNG());
            Object.Destroy(holder.gameObject);
        }

        static IEnumerator Lens()
        {
            StartScale();
            Say($"ciclos por ms {cyclesPerMs:0}");
            VultoEye lens = VultoDirector.current.eye;
            lens.Open();
            var feet = new List<Vector3>();
            for (int s = 0; s < 4; s++)
            {
                Seat seat = seats[(s * 11 + 3) % seats.Count];
                yield return Sit(seat);
                for (int i = 0; i < 30; i++) yield return null;
                drawWith.Clear();
                drawWithout.Clear();
                var asks = new List<float>();
                Camera view = Eye();
                Vector3 spot = view.transform.position + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 20f - Vector3.up * 1.6f;
                feet.Clear();
                for (int i = 0; i < 40; i++) feet.Add(spot + Vector3.right * (i * 0.2f - 4f));
                for (int i = 0; i < 240; i++)
                {
                    if (i % 2 == 0)
                    {
                        ulong from = Cycles();
                        lens.Drop(lens.Ask(view, spot + Vector3.up, feet, 0, 40, 0f, null, 26f));
                        asks.Add((float)((Cycles() - from) / cyclesPerMs));
                    }
                    yield return null;
                }
                var shares = new float[VultoEye.poseLimit];
                var pixels = new int[VultoEye.poseLimit];
                int ticket = lens.Ask(view, spot + Vector3.up, feet, 0, 40, 0f, null, 26f);
                while (!lens.Ready(ticket)) yield return null;
                bool good = lens.Take(ticket, shares, pixels, out int _, out Vector3 eye);
                var answers = new System.Text.StringBuilder();
                for (int i = 0; i < 40; i += 3)
                {
                    int clear = 0;
                    for (int h = 0; h < 5; h++) clear += Physics.Linecast(eye, feet[i] + Vector3.up * (0.3f + h * 0.4f), VultoViewer.sightMask, QueryTriggerInteraction.Ignore) ? 0 : 1;
                    answers.Append($" {pixels[i]}/{shares[i]:0.00}/{clear}");
                }
                Say($"  resposta {good}:{answers}");
                VultoEye.kept = true;
                ticket = lens.Ask(view, spot + Vector3.up, feet, 0, 40, 0f, null, 26f);
                while (!lens.Ready(ticket)) yield return null;
                lens.Take(ticket, shares, pixels, out int _, out Vector3 _);
                var request = UnityEngine.Rendering.AsyncGPUReadback.Request(lens.inner.rt, 0);
                request.WaitForCompletion();
                Say($"  fundo {(request.hasError ? "erro" : request.width + "x" + request.height)} olho {eye} mira {spot}");
                if (!request.hasError)
                {
                    Unity.Collections.NativeArray<float> deep = request.GetData<float>();
                    var picture = new Texture2D(request.width, request.height, TextureFormat.R8, false);
                    var tones = new byte[request.width * request.height];
                    for (int i = 0; i < tones.Length; i++) tones[i] = (byte)Mathf.Clamp(deep[i] * 2600f, 0f, 255f);
                    picture.LoadRawTextureData(tones);
                    picture.Apply();
                    System.IO.File.WriteAllBytes(System.IO.Path.Combine(pilot.shotFolder, "fundo_" + s + ".png"), picture.EncodeToPNG());
                }
                VultoEye.kept = false;
                yield return pilot.StartCoroutine(Photograph(view, spot + Vector3.up, "vista_" + s));
                asks.Sort();
                Say($"lugar {seat.label}: pergunta metade {Part(asks, 0.5):0.000} 95% {Part(asks, 0.95):0.000} ms");
                SayScale();
            }
        }
    }
}
