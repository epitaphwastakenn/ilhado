using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Collections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot6AUDIO
    {
        static AutoPilot pilot;
        static PlayerAgent player;
        static MixTap tap;
        static int checks;
        static int failures;
        static int heardCount;
        static float heardBlend;
        static Vector3 heardFrom;
        static float heardVolume;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            pilot = null;
            player = null;
            tap = null;
            checks = 0;
            failures = 0;
            heardCount = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("som6", Run);
            AutoPilot.RegisterMode("som6b", RunMore);
            AutoPilot.RegisterMode("som6rede", RunNet);
            AutoPilot.ShareMode("som6rede");
        }

        static void Run(AutoPilot runner, PlayerAgent agent, float t)
        {
            if (!runner.Once("som6")) return;
            pilot = runner;
            player = agent;
            runner.StartCoroutine(Script());
        }

        static void Check(string name, bool ok, string detail)
        {
            checks++;
            if (!ok) failures++;
            pilot.Note((ok ? "OK    " : "FALHA ") + name + ": " + detail);
        }

        static void OnPlayed(SfxId id, AudioSource source)
        {
            heardCount++;
            heardBlend = source.spatialBlend;
            heardFrom = source.transform.position;
            heardVolume = source.volume;
        }

        static void Cue(string name) => pilot.Note($"[{(tap != null ? tap.seconds : 0f):F2}s] {name}");

        static IEnumerator Go(Vector3 feet)
        {
            player.ServerTeleport(feet, 0f);
            yield return new WaitForSeconds(1.6f);
            SoundSpace.Listen();
        }

        static int Count(System.Action play)
        {
            heardCount = 0;
            play();
            return heardCount;
        }

        static GameObject Block(Vector3 center, Vector3 size)
        {
            var box = new GameObject("Parede de teste") { layer = Layers.world };
            box.transform.position = center;
            box.transform.rotation = Quaternion.LookRotation(new Vector3(center.x - SoundSpace.ear.x, 0f, center.z - SoundSpace.ear.z));
            box.AddComponent<BoxCollider>().size = size;
            Physics.SyncTransforms();
            return box;
        }

        static IEnumerator Script()
        {
            player.vitals.godMode = true;
            yield return new WaitForSeconds(1.5f);
            tap = pilot.gameObject.AddComponent<MixTap>();
            AudioListener.volume = 1f;
            GameSettings.sessionAmbience = 0f;
            SfxPlayer.instance.played += OnPlayed;
            int empty = 0;
            foreach (SfxId id in System.Enum.GetValues(typeof(SfxId)))
            {
                AudioClip[] clips = SfxPlayer.instance.ClipsOf(id);
                if (clips == null || clips.Length == 0 || clips[0] == null || clips[0].samples < 32) empty++;
            }
            Check("bancos", empty == 0, "ids sem som=" + empty);
            Vector3 home = player.transform.position;
            TerrainGenerator terrain = Game.terrain;
            Vector3 forward = Vector3.forward;
            Vector3 Ahead(float distance)
            {
                Vector3 point = SoundSpace.ear + forward * distance;
                point.y = SoundSpace.ear.y;
                return point;
            }
            SoundSpace.Listen();
            foreach (SfxId id in new[] { SfxId.Kill, SfxId.KillGoo, SfxId.KillFlesh, SfxId.Hit, SfxId.Headshot, SfxId.BuildBreak, SfxId.BreakStone, SfxId.IceCrack, SfxId.TreeFall })
                Check("longe " + id, Count(() => Sfx.PlayAt(id, Ahead(200f))) == 0, "a 200 m não toca");
            int far = Count(() => BossFx.Sound(SfxId.BossSlam, Ahead(110f), 1f, 1f, 160f));
            Check("chefe a 110 m", far == 1 && heardBlend > 0.99f, $"tocou={far} espacial={heardBlend:F2}");
            yield return new WaitForSeconds(1.5f);
            foreach (float d in new[] { 2f, 5f, 9f, 14f })
            {
                Cue($"passo a {d} m");
                Sfx.PlayAt(SfxId.StepHard, Ahead(d), 0.62f, 1f, 16f);
                yield return new WaitForSeconds(0.6f);
            }
            Check("passo a 17 m", Count(() => Sfx.PlayAt(SfxId.StepHard, Ahead(17f), 0.62f, 1f, 16f)) == 0, "mudo");
            Vector3 middle = Ahead(6f);
            GameObject wall = Block(middle, new Vector3(9f, 9f, 0.3f));
            SoundSpace.Resolve(Ahead(12f), 40f, out SoundSpace.Heard thin);
            Cue("porta atrás de parede");
            Sfx.PlayAt(SfxId.DoorClose, Ahead(12f));
            yield return new WaitForSeconds(1f);
            Object.DestroyImmediate(wall);
            wall = Block(middle, new Vector3(9f, 9f, 5f));
            SoundSpace.Resolve(Ahead(12f), 40f, out SoundSpace.Heard thick);
            Object.DestroyImmediate(wall);
            wall = Block(middle, new Vector3(0.6f, 9f, 0.6f));
            SoundSpace.Resolve(Ahead(12f), 40f, out SoundSpace.Heard trunk);
            Object.DestroyImmediate(wall);
            yield return null;
            Physics.SyncTransforms();
            SoundSpace.Resolve(Ahead(12f), 40f, out SoundSpace.Heard open);
            Cue("porta sem parede");
            Sfx.PlayAt(SfxId.DoorClose, Ahead(12f));
            yield return new WaitForSeconds(1f);
            Check("parede", open.gain >= 0.9f && trunk.gain > 0.85f && thin.gain < 0.55f && thick.gain < thin.gain, $"aberto={open.gain:F2} tronco={trunk.gain:F2} parede={thin.gain:F2}/{thin.cutoff:F0}Hz rocha={thick.gain:F2}/{thick.cutoff:F0}Hz");
            yield return Caves(terrain);
            yield return Go(home);
            GameSettings.sessionAmbience = 0.8f;
            WeatherAudio weather = SfxPlayer.instance.GetComponent<WeatherAudio>();
            foreach (WeatherKind kind in new[] { WeatherKind.Storm, WeatherKind.Blizzard, WeatherKind.Sandstorm })
            {
                Weather.kind = kind;
                Weather.intensity01 = 0.9f;
                Cue("clima " + kind);
                yield return new WaitForSeconds(4f);
                float loudest = 0f;
                for (int i = 0; i < 5; i++) loudest = Mathf.Max(loudest, weather.VolumeOf(i));
                Check("clima " + kind, loudest > 0.2f, $"volume={loudest:F2}");
            }
            Weather.Clear();
            Cue("motor e rotor");
            GameSettings.sessionAmbience = 0f;
            SoundLoop engine = SoundLoop.Attach(null, SfxId.EngineDrive);
            engine.transform.position = Ahead(8f);
            engine.Play();
            yield return new WaitForSeconds(1.5f);
            bool running = engine.output != null && engine.output.isPlaying && engine.output.volume > 0.1f;
            engine.Stop();
            yield return new WaitForSeconds(1f);
            Check("laço", running && !engine.output.isPlaying, $"tocou={running} parou={!engine.output.isPlaying}");
            SfxPlayer.instance.played -= OnPlayed;
            tap.Save(Path.Combine(pilot.shotFolder, "som6.wav"));
            pilot.Note($"RESULTADO som6: {checks - failures}/{checks} ok, falhas={failures}");
            pilot.Leave();
        }

        static IEnumerator Caves(TerrainGenerator terrain)
        {
            CaveLayout cave = null;
            Vector3 deep = Vector3.zero;
            float best = 0f;
            foreach (CaveLayout layout in terrain.caves)
            {
                foreach (CaveTunnel tunnel in layout.tunnels)
                {
                    foreach (Vector3 point in tunnel.points)
                    {
                        float depth = layout.Depth(point.x, point.z);
                        float cover = terrain.SurfaceHeight(point.x, point.z) - point.y;
                        if (depth < 20f || depth > 48f || cover < 7f || cover > 24f || depth <= best) continue;
                        best = depth;
                        deep = point;
                        cave = layout;
                    }
                }
            }
            if (cave == null)
            {
                Check("caverna", false, "nenhuma serve para o teste");
                yield break;
            }
            float top = terrain.SurfaceHeight(deep.x, deep.z);
            Vector3 above = new Vector3(deep.x, top + 0.1f, deep.z);
            CaveMouth mouth = cave.mouths[0];
            foreach (CaveMouth candidate in cave.mouths)
            {
                if (Vector3.Distance(candidate.position, deep) < Vector3.Distance(mouth.position, deep)) mouth = candidate;
            }
            yield return Go(above);
            pilot.Note($"caverna {cave.name}: fundo {best:F0} m da boca, {top - deep.y:F0} m abaixo do morro");
            Check("ouvido no morro", SoundSpace.earCave < 0, "caverna=" + SoundSpace.earCave);
            Check("passo na caverna, morro em cima", Count(() => Sfx.PlayAt(SfxId.StepHeavy, deep)) == 0, "não sobe pela rocha");
            Check("rosnado na caverna, morro em cima", Count(() => Sfx.PlayAt(SfxId.EnemyGrowl, deep + Vector3.up)) == 0, "não sobe pela rocha");
            bool boom = SoundSpace.Resolve(deep, 400f, true, out SoundSpace.Heard heard);
            float angle = Vector3.Angle(heard.position - SoundSpace.ear, mouth.position + Vector3.up * (mouth.height * 0.45f) - SoundSpace.ear);
            Check("tiro no fundo vem da boca", boom && angle < 25f && heard.wet > 0.5f, $"desvio={angle:F0} graus caminho={heard.distance:F0} m reta={Vector3.Distance(SoundSpace.ear, deep):F0} m corte={heard.cutoff:F0} eco={heard.wet:F2}");
            var outward = new Vector3(mouth.outward.x, 0f, mouth.outward.y);
            Vector3 porch = mouth.position + outward * 9f;
            porch.y = terrain.SurfaceHeight(porch.x, porch.z) + 0.1f;
            yield return Go(porch);
            Cue("martelada seca, fora da caverna");
            Sfx.PlayAt(SfxId.HammerHit, SoundSpace.ear + outward * 4f);
            yield return new WaitForSeconds(3f);
            Vector3 inside = Vector3.zero;
            float nearest = float.MaxValue;
            foreach (Vector3 point in cave.tunnels[mouth.tunnel].points)
            {
                float gap = Mathf.Abs(cave.Depth(point.x, point.z) - 12f);
                if (gap >= nearest) continue;
                nearest = gap;
                inside = point;
            }
            Cue("martelada a 12 m para dentro, ouvida de fora");
            bool played = Count(() => Sfx.PlayAt(SfxId.HammerHit, inside + Vector3.up)) == 1;
            Check("som de dentro ouvido na boca", played, $"volume={heardVolume:F2} ângulo={Vector3.Angle(heardFrom - SoundSpace.ear, -outward):F0}");
            yield return new WaitForSeconds(3.5f);
            yield return Go(deep + Vector3.up * 0.3f);
            Check("ouvido na caverna", SoundSpace.earCave == cave.index || SoundSpace.earCave >= 0, $"caverna={SoundSpace.earCave} eco={SoundSpace.earWet:F2}");
            SoundReverb reverb = SfxPlayer.instance.GetComponent<SoundReverb>();
            yield return new WaitForSeconds(1f);
            Check("eco ligado", reverb.amount > 0.9f && reverb.caveShare > 0.9f, $"nível={reverb.amount:F2} caverna={reverb.caveShare:F2}");
            Cue("martelada dentro da caverna");
            Sfx.PlayAt(SfxId.HammerHit, SoundSpace.ear + Vector3.forward * 2f);
            yield return new WaitForSeconds(3.5f);
            Cue("passo próprio dentro da caverna");
            Sfx.Play(SfxId.StepHard, 0.6f);
            yield return new WaitForSeconds(3f);
            Check("passo no morro ouvido da caverna", Count(() => Sfx.PlayAt(SfxId.StepHeavy, above)) == 0, "não desce pela rocha");
        }

        internal sealed class MixTap : MonoBehaviour
        {
            readonly List<float> samples = new List<float>(48000 * 2 * 90);
            int channels = 2;

            public float seconds => samples.Count / (float)(channels * AudioSettings.outputSampleRate);

            void OnEnable()
            {
                channels = AudioSettings.speakerMode == AudioSpeakerMode.Mono ? 1 : 2;
                AudioRenderer.Start();
            }

            void OnDisable() => AudioRenderer.Stop();

            void LateUpdate()
            {
                int count = AudioRenderer.GetSampleCountForCaptureFrame() * channels;
                if (count <= 0) return;
                var buffer = new NativeArray<float>(count, Allocator.Temp);
                if (AudioRenderer.Render(buffer)) samples.AddRange(buffer.ToArray());
                buffer.Dispose();
            }

            public void Save(string path)
            {
                enabled = false;
                using (var writer = new BinaryWriter(new FileStream(path, FileMode.Create)))
                {
                    int bytes = samples.Count * 2;
                    int rate = AudioSettings.outputSampleRate;
                    writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
                    writer.Write(36 + bytes);
                    writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
                    writer.Write(16);
                    writer.Write((short)1);
                    writer.Write((short)channels);
                    writer.Write(rate);
                    writer.Write(rate * channels * 2);
                    writer.Write((short)(channels * 2));
                    writer.Write((short)16);
                    writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
                    writer.Write(bytes);
                    foreach (float sample in samples) writer.Write((short)Mathf.Clamp(Mathf.RoundToInt(sample * 32767f), -32768, 32767));
                }
            }
        }
    }
}
