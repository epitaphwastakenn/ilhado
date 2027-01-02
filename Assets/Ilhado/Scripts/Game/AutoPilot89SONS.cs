using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot89SONS
    {
        sealed class Meter : MonoBehaviour
        {
            readonly object gate = new object();
            double sum;
            long count;
            float peak;

            void OnAudioFilterRead(float[] data, int channels)
            {
                lock (gate)
                {
                    for (int i = 0; i < data.Length; i++)
                    {
                        sum += data[i] * data[i];
                        peak = Mathf.Max(peak, Mathf.Abs(data[i]));
                    }
                    count += data.Length;
                }
                System.Array.Clear(data, 0, data.Length);
            }

            internal void Begin()
            {
                lock (gate)
                {
                    sum = 0.0;
                    count = 0;
                    peak = 0f;
                }
            }

            internal Vector2 End()
            {
                lock (gate) return new Vector2(Decibels(count > 0 ? (float)System.Math.Sqrt(sum / count) : 0f), peak);
            }
        }

        static SfxId wanted;
        static float loudness;
        static bool heard;
        static readonly SfxId[] extra = { SfxId.CallWhistle, SfxId.AnteaterCalm, SfxId.AnteaterAlert, SfxId.ManedWolfCalm, SfxId.ManedWolfAlert, SfxId.ManedWolfHurt };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("sonsFazenda", (pilot, player, t) => { if (t > 1f && pilot.Once("sonsFazenda")) pilot.StartCoroutine(Run(pilot, player)); });
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-ouvido") < 0) return;
            var holder = new GameObject("Ouvido de prova");
            Object.DontDestroyOnLoad(holder);
            holder.AddComponent<Listener>();
        }

        sealed class Listener : MonoBehaviour
        {
            IEnumerator Start()
            {
                AutoPilot pilot = null;
                while (pilot == null || SfxPlayer.instance == null || Game.localPlayer == null)
                {
                    yield return new WaitForSecondsRealtime(0.5f);
                    pilot = Object.FindAnyObjectByType<AutoPilot>();
                }
                yield return Listen(pilot);
            }
        }

        static IEnumerator Listen(AutoPilot pilot)
        {
            var counts = new Dictionary<SfxId, int>();
            var loops = new HashSet<SfxId>();
            var deeps = new HashSet<string>();
            GameSettings.sessionAmbience = 1f;
            SfxPlayer.instance.played += (id, source) =>
            {
                counts.TryGetValue(id, out int times);
                counts[id] = times + 1;
                if (times < 3) pilot.Note($"SOM {id} a {Vector3.Distance(source.transform.position, SoundSpace.ear):0.0} m volume {source.volume:0.000} tom {source.pitch:0.00} alcance {source.maxDistance:0}");
            };
            float next = Time.unscaledTime + 30f;
            while (true)
            {
                yield return new WaitForSecondsRealtime(1f);
                foreach (SoundLoop loop in Object.FindObjectsByType<SoundLoop>())
                {
                    if (!loop.isPlaying || loop.output == null || !loop.output.isPlaying || loop.output.volume < 0.005f || !loops.Add(loop.sound)) continue;
                    pilot.Note($"LACO {loop.sound} a {Vector3.Distance(loop.transform.position, SoundSpace.ear):0.0} m volume {loop.output.volume:0.000} tom {loop.output.pitch:0.00}");
                }
                foreach (AudioSource source in Object.FindObjectsByType<AudioSource>())
                {
                    if (!source.isPlaying || source.clip == null || source.volume < 0.005f || !source.clip.name.StartsWith("underwater") || !deeps.Add(source.clip.name)) continue;
                    pilot.Note($"FUNDO {source.clip.name} volume {source.volume:0.000} tom {source.pitch:0.00}");
                }
                if (Time.unscaledTime < next) continue;
                next = Time.unscaledTime + 30f;
                var text = new System.Text.StringBuilder("CONTA");
                foreach (KeyValuePair<SfxId, int> pair in counts) text.Append(' ').Append(pair.Key).Append('=').Append(pair.Value);
                pilot.Note(text.ToString());
            }
        }

        static float Decibels(float value) => 20f * Mathf.Log10(Mathf.Max(0.000001f, value));

        static void Check(AutoPilot pilot, bool ok, string text) => pilot.Note((ok ? "OK    " : "FALHA ") + text);

        static void Catch(SfxId id, AudioSource source)
        {
            if (id != wanted || source == null || !source.isPlaying) return;
            heard = true;
            loudness = source.volume;
        }

        static IEnumerator Run(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            GameSettings.sessionAmbience = 0f;
            pilot.muted = false;
            AudioListener.volume = 1f;
            SfxPlayer sounds = SfxPlayer.instance;
            sounds.played += Catch;
            Meter meter = Object.FindAnyObjectByType<AudioListener>().gameObject.AddComponent<Meter>();
            foreach (AnimalBehaviour loose in Object.FindObjectsByType<AnimalBehaviour>()) if (loose.IsSpawned) loose.NetworkObject.Despawn(true);
            if (AnimalSystem.instance != null) AnimalSystem.instance.enabled = false;
            yield return new WaitForSeconds(3f);
            meter.Begin();
            yield return new WaitForSeconds(1f);
            Vector2 silence = meter.End();
            pilot.Note($"fundo {silence.x:0.0} dB");
            int first = (int)SfxId.CowCalm;
            int last = (int)SfxId.UnderwaterDeep;
            int missing = 0;
            int mute = 0;
            int takes = 0;
            for (int i = first; i <= last + extra.Length; i++)
            {
                SfxId id = i <= last ? (SfxId)i : extra[i - last - 1];
                AudioClip[] clips = sounds.ClipsOf(id);
                bool recorded = clips != null && clips.Length > 0 && (clips[0].hideFlags & HideFlags.DontSave) == 0;
                if (!recorded)
                {
                    missing++;
                    pilot.Note("FALHA sem gravação: " + id);
                    continue;
                }
                takes += clips.Length;
                bool loop = id.ToString().EndsWith("Loop") || id == SfxId.WavesFar || id == SfxId.SailWind || id == SfxId.UnderwaterNear || id == SfxId.UnderwaterDeep;
                heard = false;
                wanted = id;
                loudness = 0f;
                meter.Begin();
                SoundLoop hum = null;
                Vector3 spot = SoundSpace.ear + player.transform.forward * 2.5f;
                if (loop)
                {
                    hum = SoundLoop.Attach(player.transform, id, 0f);
                    hum.transform.position = spot;
                    hum.flat = id == SfxId.UnderwaterNear || id == SfxId.UnderwaterDeep;
                    hum.Play();
                }
                else Sfx.PlayAt(id, spot);
                yield return new WaitForSeconds(loop ? 1f : Mathf.Clamp(clips[0].length, 0.25f, 0.9f));
                if (loop) heard = hum.output != null && hum.output.isPlaying;
                Vector2 level = meter.End();
                if (hum != null) Object.Destroy(hum.gameObject);
                bool sounded = heard && level.x > silence.x + 3f;
                if (!sounded) mute++;
                pilot.Note($"{(sounded ? "ok" : "FALHA mudo")} {id} x{clips.Length} {level.x:0.0} dB pico {level.y:0.00} volume {loudness:0.00}");
                yield return new WaitForSeconds(0.12f);
            }
            Check(pilot, missing == 0 && mute == 0, $"{last - first + 1 + extra.Length} sons novos, {takes} gravações, {missing} sem gravação, {mute} mudos");
            var quiet = new List<string>();
            foreach (AnimalKind kind in AnimalBook.all)
            {
                if (AnimalVoice.Find(kind.id) == null) quiet.Add(kind.id);
                if (!string.IsNullOrEmpty(kind.young) && AnimalVoice.Find(kind.young) == null) quiet.Add(kind.young);
            }
            Check(pilot, quiet.Count == 0, $"bichos do AnimalBook com voz: {AnimalBook.all.Count - quiet.Count} de {AnimalBook.all.Count} {string.Join(" ", quiet)}");
            heard = false;
            wanted = SfxId.CowCalm;
            AnimalVoice.Play("bezerro", AnimalMood.Calm, SoundSpace.ear + player.transform.forward * 3f, true);
            Check(pilot, heard, "filhote usa a voz do adulto mais aguda");
            sounds.played -= Catch;
            GameSettings.sessionAmbience = 1f;
            pilot.Note("fim sonsFazenda");
        }
    }
}
