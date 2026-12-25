using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot7APARECE
    {
        sealed class Place
        {
            public Seat seat;
            public Vector3 stand;
            public float share;
            public int rays;
        }

        static void RegisterMore()
        {
            AutoPilot.RegisterMode("vultoFolhas", (current, agent, t) => Drive(current, agent, t, Leaves));
            AutoPilot.RegisterMode("vultoSom", (current, agent, t) => Drive(current, agent, t, Quieting));
        }

        static IEnumerator Leaves()
        {
            judge = new GameObject("[Juiz]").AddComponent<Judge>();
            VultoDirector director = VultoDirector.current;
            director.eye.Open();
            if (Has("-vultoNoite")) Clock(true, 0.4f);
            yield return Scope(Number("-vultoZoom", 8f));
            int wanted = (int)Number("-vultoLugares", 4);
            var hidden = new List<Place>();
            var open = new List<Place>();
            var viewer = new VultoViewer();
            var feet = new List<Vector3>();
            var points = new List<Vector3>();
            var shares = new float[VultoEye.poseLimit];
            var pixels = new int[VultoEye.poseLimit];
            var order = new List<Seat>(seats);
            order.RemoveAll(seat => seat.label != "alto" && seat.label != "mato");
            order.Sort((a, b) => b.feet.y.CompareTo(a.feet.y));
            for (int s = 0; s < order.Count && (hidden.Count < wanted || open.Count < wanted); s++)
            {
                yield return Sit(order[s]);
                viewer.Refresh(player, Eye(), Time.deltaTime);
                int hiddenHere = 0;
                int openHere = 0;
                for (int i = 0; i < 700 && (hiddenHere < 2 || openHere < 2); i++)
                {
                    if (i % 30 == 29) yield return null;
                    Vector3 around = viewer.eye + Quaternion.Euler(0f, Between(0f, 360f), 0f) * Vector3.forward * Between(80f, 200f);
                    if (!Stand(around, out Vector3 stand)) continue;
                    VultoSpot.Shape(stand, points);
                    int rays = viewer.CountClear(points, 0, 1);
                    if (rays < 9) continue;
                    feet.Clear();
                    feet.Add(stand);
                    int ticket = director.eye.Ask(viewer.view, stand + Vector3.up * 1.1f, feet, 0, 1, 0f, null, Vector3.Distance(viewer.eye, stand) + 6f);
                    while (ticket > 0 && !director.eye.Ready(ticket)) yield return null;
                    if (ticket == 0 || !director.eye.Take(ticket, shares, pixels, out int _, out Vector3 _)) continue;
                    var place = new Place { seat = order[s], stand = stand, share = shares[0], rays = rays };
                    if (shares[0] >= 0f && shares[0] < 0.05f && hiddenHere < 2 && hidden.Count < wanted)
                    {
                        hidden.Add(place);
                        hiddenHere++;
                    }
                    else if (shares[0] > 0.93f && openHere < 2 && open.Count < wanted)
                    {
                        open.Add(place);
                        openHere++;
                    }
                }
            }
            Say($"achados: tapados {hidden.Count}, abertos {open.Count}");
            Check(hidden.Count > 0 && open.Count > 0, "ha lugares dos dois tipos");
            for (int i = 0; i < hidden.Count; i++) yield return Trying("copa", i, hidden[i], false);
            for (int i = 0; i < open.Count; i++) yield return Trying("aberto", i, open[i], !Has("-vultoNoite"));
            for (int i = 0; i < open.Count; i++) yield return Trying("borda", i, open[i], false);
            for (int i = 0; i < open.Count; i++) yield return Trying("corrida", i, open[i], false);
            wantAim = false;
        }

        static IEnumerator Trying(string manner, int index, Place place, bool counts)
        {
            VultoDirector director = VultoDirector.current;
            yield return Sit(place.seat);
            LookAt(place.stand + Vector3.up * 1.1f);
            float straight = goalYaw;
            goalYaw = straight + 30f;
            for (int i = 0; i < 40; i++)
            {
                Aim(300f);
                yield return null;
            }
            var path = new List<Vector3> { place.stand };
            for (int k = 0; k < 8 && path.Count < 8; k++)
            {
                path.RemoveRange(1, path.Count - 1);
                VultoSpots.Onward(place.stand, Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward, 2.4f, path);
            }
            if (!director.Stage(VultoKind.Scope, path))
            {
                Check(false, $"{manner} {index}: nao deu para por");
                yield break;
            }
            float began = Time.time;
            float found = -1f;
            float inside = -1f;
            float rays = 0f;
            float share = 0f;
            int seen = 0;
            int most = 0;
            int force = 0;
            int checks = 0;
            float aside = manner == "borda" ? Eye().fieldOfView * 0.5f * 1.2f : 0f;
            while (Time.time < began + 7f && director.figure != null && found < 0f)
            {
                LookAt(place.stand + Vector3.up * 1.1f);
                goalYaw += aside;
                if (manner == "corrida") goalYaw = straight + ((int)((Time.time - began) / 0.5f) % 2 == 0 ? -20f : 20f);
                Aim(manner == "corrida" ? 100f : 25f);
                yield return null;
                if (director.figure == null) break;
                if (director.isSeen && inside < 0f) inside = Time.time;
                rays = director.shownSeconds;
                share = Mathf.Max(share, director.lastShare);
                if (director.isNoticed) found = Time.time;
                if ((Time.time - began) * 60f % 30f < 1f || found >= 0f)
                {
                    int count = judge.Differ(director.figure, out int strongest);
                    if (manner == "copa" || found >= 0f || count > most)
                    {
                        judge.title = $"folhas_{manner}_{index:00}";
                        judge.Keep("vista");
                    }
                    most = Mathf.Max(most, count);
                    force = Mathf.Max(force, strongest);
                    if (count > 6) seen++;
                    checks++;
                }
            }
            bool noticed = found >= 0f;
            Check(noticed == counts, $"{manner} {index}: {(noticed ? "contou" : "nao contou")}, a {Vector3.Distance(place.stand, Eye().transform.position):0} m, raio livre {place.rays}/17 por {rays:0.00} s (regra antiga {(rays > 0.06f ? "contaria" : "nao contaria")}), imagem {place.share:0.00} antes e {share:0.00} no maximo, {director.lastPixels} px na lente, diferenca real {most} px (forca {force}, em {seen} de {checks}), somado {director.regarded:0.00} s, do primeiro raio ate contar {(noticed ? found - inside : 0f):0.00} s");
            if (manner == "copa" && !noticed)
            {
                bool stayed = director.figure != null;
                goalYaw = straight + 20f;
                for (int i = 0; i < 60 && director.figure != null; i++)
                {
                    Aim(60f);
                    yield return null;
                }
                Check(stayed && director.figure == null, $"{manner} {index}: tapado, sai assim que a mira se afasta 20 graus");
            }
            director.Unstage();
            yield return null;
        }

        sealed class Tape : MonoBehaviour
        {
            internal readonly List<float> kept = new List<float>(48000 * 40);
            internal volatile bool rolling;

            void OnAudioFilterRead(float[] data, int channels)
            {
                lock (kept)
                {
                    for (int i = 0; rolling && i < data.Length; i += channels) kept.Add(data[i]);
                }
                System.Array.Clear(data, 0, data.Length);
            }
        }

        static IEnumerator Quieting()
        {
            Time.captureFramerate = 0;
            FieldInfo until = typeof(VultoDirector).GetField("hushUntil", BindingFlags.Static | BindingFlags.NonPublic);
            Tape tape = Object.FindAnyObjectByType<AudioListener>().gameObject.AddComponent<Tape>();
            yield return null;
            typeof(AutoPilot).GetField("muted", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(pilot, false);
            AudioListener.volume = 1f;
            int rate = AudioSettings.outputSampleRate;
            int number = 0;
            foreach (string label in new[] { "mato", "alto" })
            {
                yield return Sit(seats.Find(seat => seat.label == label));
                yield return new WaitForSeconds(5f);
                lock (tape.kept) tape.kept.Clear();
                tape.rolling = true;
                yield return new WaitForSeconds(6f);
                float limit = Time.time + 3f;
                while (Time.time < limit)
                {
                    until.SetValue(null, Time.time + 0.1f);
                    yield return null;
                }
                yield return new WaitForSeconds(6f);
                tape.rolling = false;
                yield return null;
                float[] sound = tape.kept.ToArray();
                Smooth(label, sound, rate);
                Write(System.IO.Path.Combine(pilot.shotFolder, $"som_{number++}_{label}.wav"), sound, rate);
            }
            typeof(AutoPilot).GetField("muted", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(pilot, true);
            AudioListener.volume = 0f;
        }

        static void Smooth(string label, float[] sound, int rate)
        {
            int part = rate / 2;
            var text = new System.Text.StringBuilder();
            float calm = 0f;
            float worst = 0f;
            for (int from = 0; from + part < sound.Length; from += part)
            {
                double sum = 0.0;
                float edge = 0f;
                for (int i = from + 2; i < from + part; i++)
                {
                    sum += sound[i] * sound[i];
                    edge = Mathf.Max(edge, Mathf.Abs(sound[i] - 2f * sound[i - 1] + sound[i - 2]));
                }
                float at = from / (float)rate;
                if (at < 5.4f) calm = Mathf.Max(calm, edge);
                else worst = Mathf.Max(worst, edge);
                text.Append($" {at:0.0}s:{System.Math.Sqrt(sum / part) * 1000.0:0.0}/{edge * 1000f:0.00}");
            }
            Say($"SOM {label}: forca/quebra por meio segundo{text}");
            Check(calm > 0f && worst < calm * 1.6f, $"som {label}: quebra maior {worst * 1000f:0.00} durante e depois do abafamento, contra {calm * 1000f:0.00} antes");
        }

        static void Write(string path, float[] sound, int rate)
        {
            using (var writer = new System.IO.BinaryWriter(System.IO.File.Create(path)))
            {
                writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
                writer.Write(36 + sound.Length * 2);
                writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
                writer.Write(16);
                writer.Write((short)1);
                writer.Write((short)1);
                writer.Write(rate);
                writer.Write(rate * 2);
                writer.Write((short)2);
                writer.Write((short)16);
                writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
                writer.Write(sound.Length * 2);
                foreach (float value in sound) writer.Write((short)(Mathf.Clamp(value, -1f, 1f) * 32000f));
            }
        }
    }
}
