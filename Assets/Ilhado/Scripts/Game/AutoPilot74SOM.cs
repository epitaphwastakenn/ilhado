using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot74SOM
    {
        struct Sample
        {
            public float whole;
            public float high;
            public float loud;
            public int blocks;
        }

        static AudioSource caught;

        public static void Register()
        {
            AutoPilot.RegisterMode("salaAbafada", (pilot, player, t) => { if (t > 1f && pilot.Once("salaAbafada")) pilot.StartCoroutine(Run(pilot, player)); });
            AutoPilot.RegisterMode("salaDupla", (pilot, player, t) => { if (t > 1f && pilot.Once("salaDupla")) pilot.StartCoroutine(Pair(pilot, player)); });
            AutoPilot.ShareMode("salaDupla");
        }

        static void Check(AutoPilot pilot, bool ok, string text) => pilot.Note((ok ? "OK    " : "FALHA ") + text);

        static float Decibels(float value) => 20f * Mathf.Log10(Mathf.Max(0.000001f, value));

        static float CutoffOf(AudioSource source) => source.TryGetComponent(out AudioLowPassFilter filter) && filter.enabled ? filter.cutoffFrequency : 22000f;

        static string Beds()
        {
            WeatherAudio weather = SfxPlayer.instance.GetComponent<WeatherAudio>();
            AmbiencePlayer air = AmbiencePlayer.instance;
            return $"chuva {weather.VolumeOf(0):0.000} vendaval {weather.VolumeOf(1):0.000} nevasca {weather.VolumeOf(2):0.000} areia {weather.VolumeOf(3):0.000} telhado {weather.VolumeOf(4):0.000} vento {air.VolumeOf(AmbiencePlayer.Layer.SoftWind) + air.VolumeOf(AmbiencePlayer.Layer.IceWind) + air.VolumeOf(AmbiencePlayer.Layer.DryWind) + air.VolumeOf(AmbiencePlayer.Layer.NightAir):0.000} mar {air.VolumeOf(AmbiencePlayer.Layer.Sea):0.000}";
        }

        static IEnumerator Stand(PlayerAgent player, Vector3 feet, float seconds)
        {
            player.motor.Teleport(feet + Vector3.up * 0.05f, 0f);
            yield return new WaitForSeconds(seconds);
        }

        static IEnumerator Mix(AutoPilot pilot, Ear ear, string name, System.Action<Sample> result)
        {
            ear.Begin();
            yield return new WaitForSeconds(1.5f);
            Sample sample = ear.End();
            pilot.Note($"      {name}: {sample.blocks} blocos, volume geral {AudioListener.volume:0.00}, saída {Decibels(sample.whole):0.0} dB, acima de 1 kHz {Decibels(sample.high):0.0} dB, isolamento {SoundSpace.shelter:0.00}, teto {SoundSpace.shelterCeiling:0} Hz | {Beds()}");
            result(sample);
        }

        static IEnumerator Voices(AutoPilot pilot, string name, Vector3 outside, Vector3 inside, float[] volumes)
        {
            Sfx.PlayAt(SfxId.EnemyGrowl, outside + Vector3.up, 1f, 1f);
            float growl = caught != null ? caught.volume : 0f;
            float growlCut = caught != null ? CutoffOf(caught) : 0f;
            caught = null;
            yield return new WaitForSeconds(0.6f);
            Sfx.PlayAt(SfxId.EnemyGrowl, inside + Vector3.up, 1f, 1f);
            float near = caught != null ? caught.volume : 0f;
            float nearCut = caught != null ? CutoffOf(caught) : 0f;
            caught = null;
            GunAudio.Shot(GunVoice.Rifle, outside + Vector3.up, 1f, 777, 1f);
            float shot = 0f;
            float shotCut = 22000f;
            foreach (AudioSource source in GunAudio.instance.GetComponentsInChildren<AudioSource>())
            {
                if (!source.name.StartsWith("Gun_") || !source.isPlaying || source.volume <= shot) continue;
                shot = source.volume;
                shotCut = CutoffOf(source);
            }
            var speaker = new GameObject("Motor de prova");
            speaker.transform.position = outside + Vector3.up;
            SoundLoop engine = SoundLoop.Attach(speaker.transform, SfxId.EngineIdle, 60f);
            engine.Play();
            yield return new WaitForSeconds(0.8f);
            float motor = engine.output != null ? engine.output.volume : 0f;
            float motorCut = engine.output != null ? CutoffOf(engine.output) : 0f;
            Object.Destroy(speaker);
            volumes[0] = growl;
            volumes[1] = near;
            volumes[2] = shot;
            volumes[3] = motor;
            volumes[4] = growlCut;
            volumes[5] = nearCut;
            pilot.Note($"      {name}: rosnado fora {growl:0.000} ({growlCut:0} Hz), rosnado dentro {near:0.000} ({nearCut:0} Hz), tiro fora {shot:0.000} ({shotCut:0} Hz), motor fora {motor:0.000} ({motorCut:0} Hz)");
        }

        static IEnumerator Alone(AutoPilot pilot, Ear ear, string id, Vector3 outside, Vector3 inside)
        {
            GameSettings.sessionAmbience = 0f;
            for (int pass = 0; pass < 2; pass++)
            {
                SoundSpace.sheltering = pass == 1;
                yield return new WaitForSeconds(4f);
                var playing = new System.Text.StringBuilder();
                foreach (AudioSource source in Object.FindObjectsByType<AudioSource>()) if (source.isPlaying && source.volume > 0.01f && !source.mute && (source.spatialBlend < 0.5f || Vector3.Distance(source.transform.position, SoundSpace.ear) < source.maxDistance)) playing.Append($" {(source.clip != null ? source.clip.name : source.name)} {source.volume:0.00} ({CutoffOf(source):0} Hz, {Vector3.Distance(source.transform.position, SoundSpace.ear):0} m);");
                pilot.Note("      tocando:" + playing);
                for (int kind = 0; kind < 4; kind++)
                {
                    ear.Begin();
                    if (kind == 1) Sfx.PlayAt(SfxId.EnemyGrowl, outside + Vector3.up, 1f, 1f);
                    else if (kind == 2) GunAudio.Shot(GunVoice.Rifle, outside + Vector3.up, 1f, 778, 1f);
                    else if (kind == 3) Sfx.PlayAt(SfxId.EnemyGrowl, inside + Vector3.up, 1f, 1f);
                    yield return new WaitForSeconds(0.8f);
                    Sample sample = ear.End();
                    pilot.Note($"      {id} sozinho, {(pass == 1 ? "regra nova" : "regra antiga")}, {(kind == 0 ? "silêncio" : kind == 1 ? "rosnado fora" : kind == 2 ? "tiro fora" : "rosnado dentro")}: {Decibels(sample.loud):0.0} dB");
                    yield return new WaitForSeconds(1.2f);
                }
            }
            GameSettings.sessionAmbience = 1f;
        }

        static IEnumerator Run(AutoPilot pilot, PlayerAgent player)
        {
            GameSettings.sessionAmbience = 1f;
            player.vitals.godMode = true;
            while (SecretVault.instance == null || SecretVault.instance.doorList.Count == 0) yield return null;
            WeatherSystem weather = WeatherSystem.instance;
            WeatherKind kind = Game.terrain.biome == Biome.Tundra ? WeatherKind.Blizzard : Game.terrain.biome == Biome.Desert ? WeatherKind.Sandstorm : WeatherKind.Storm;
            weather.ServerBegin(kind, 1f, 600f, 35f);
            weather.now.Value = new WeatherNow { kind = kind, start = weather.clock - 70f, duration = 600f, strength = 1f, heading = 35f };
            SfxPlayer.instance.played += Catch;
            Ear ear = Object.FindAnyObjectByType<AudioListener>().gameObject.AddComponent<Ear>();
            yield return null;
            pilot.muted = false;
            AudioListener.volume = 1f;
            Vector3 field = Deadzone.World(new Vector3(0f, 0f, Deadzone.radius + 60f));
            field.y = Game.terrain.SurfaceHeight(field.x, field.z);
            yield return Stand(player, field, 7f);
            Sample open = default;
            yield return Mix(pilot, ear, $"campo aberto, {kind}", sample => open = sample);
            var volumes = new float[6];
            var free = new float[6];
            IReadOnlyList<SecretDoor> doors = SecretVault.instance.doorList;
            for (int i = 0; i < doors.Count; i++)
            {
                SecretDoor door = doors[i];
                SecretRoomTone tone = SecretVault.instance.VoiceOf(door);
                string id = SecretVault.VoiceId(door.place.tone);
                pilot.Note($"{id}: sala {door.place.hasRoom}, tamanho {door.place.roomSize}, música {tone != null}");
                Vector3 front = door.transform.position + door.transform.forward * 2f;
                Vector3 outside = door.transform.position + door.transform.forward * 4f;
                Vector3 middle = door.place.hasRoom ? door.place.roomCenter : door.transform.position - door.transform.forward * 4.5f;
                middle.y = door.transform.position.y;
                Vector3 other = Vector3.Lerp(middle, door.transform.position, 0.35f);
                if (tone != null) tone.output.mute = true;
                door.SetOpen(false, true);
                yield return Stand(player, front, 2.5f);
                Sample away = default;
                yield return Mix(pilot, ear, "lado de fora da porta", sample => away = sample);
                Check(pilot, SoundSpace.shelter <= 0f, $"{id}: fora não abafa ({SoundSpace.shelter:0.00})");
                door.SetOpen(true, true);
                yield return Stand(player, door.transform.position - door.transform.forward * 0.9f, 1.6f);
                float gap = SoundSpace.shelter;
                yield return Mix(pilot, ear, "no vão, aberta", sample => { });
                yield return Stand(player, middle, 2f);
                float deep = SoundSpace.shelter;
                Sample ajar = default;
                yield return Mix(pilot, ear, "no meio, aberta", sample => ajar = sample);
                yield return Voices(pilot, "no meio, aberta", outside, other, volumes);
                door.SetOpen(false, true);
                yield return new WaitForSeconds(2f);
                Sample shut = default;
                yield return Mix(pilot, ear, "no meio, fechada", sample => shut = sample);
                yield return Voices(pilot, "no meio, fechada", outside, other, volumes);
                Check(pilot, gap < deep && deep < 1f && SoundSpace.shelter >= 0.999f, $"{id}: isolamento vão {gap:0.00}, fundo aberta {deep:0.00}, fechada {SoundSpace.shelter:0.00}");
                SoundSpace.sheltering = false;
                yield return new WaitForSeconds(2.5f);
                Sample before = default;
                yield return Mix(pilot, ear, "no meio, fechada, regra antiga", sample => before = sample);
                yield return Voices(pilot, "no meio, fechada, regra antiga", outside, other, free);
                float clock = 0f;
                SoundSpace.sheltering = true;
                while (SoundSpace.shelter < 0.999f && clock < 5f)
                {
                    clock += Time.deltaTime;
                    yield return null;
                }
                Check(pilot, before.blocks > 0 && shut.blocks > 0 && shut.whole < before.whole * 0.65f && shut.high < before.high, $"{id}: mistura antes {Decibels(before.whole):0.0} dB, agora fechada {Decibels(shut.whole):0.0}, aberta {Decibels(ajar.whole):0.0}, campo {Decibels(open.whole):0.0}; agudos {Decibels(before.high):0.0} para {Decibels(shut.high):0.0}; entrada em {clock:0.00} s");
                Check(pilot, volumes[0] > 0f && volumes[0] < free[0] * 0.45f && volumes[2] < free[2] * 0.45f && volumes[3] < free[3] * 0.45f && volumes[4] < 700f && Mathf.Abs(volumes[1] - free[1]) < 0.01f && volumes[5] > 2000f, $"{id}: rosnado fora {free[0]:0.000} para {volumes[0]:0.000}, dentro {free[1]:0.000} para {volumes[1]:0.000}; tiro {free[2]:0.000} para {volumes[2]:0.000}; motor {free[3]:0.000} para {volumes[3]:0.000}");
                if (i == doors.Count - 1) yield return Alone(pilot, ear, id, outside, other);
                if (tone == null) continue;
                tone.output.mute = false;
                for (float t = 0f; t < 14f && tone.level < 0.97f; t += Time.deltaTime) yield return null;
                Sample song = default;
                yield return Mix(pilot, ear, "com a música da sala", sample => song = sample);
                Check(pilot, tone.output.isPlaying && Mathf.Abs(tone.output.volume - tone.level * SecretRoomTone.PeakOf(id)) < 0.01f && tone.level > 0.9f, $"{id}: música volume {tone.output.volume:0.000}, nível {tone.level:0.00}, corte {tone.cutoff:0} Hz, saída com música {Decibels(song.whole):0.0} dB");
            }
            pilot.muted = true;
            AudioListener.volume = 0f;
            yield return new WaitForSeconds(0.3f);
            Object.Destroy(ear);
            SfxPlayer.instance.played -= Catch;
            pilot.Note("resultado salaAbafada terminado");
            pilot.Leave();
        }

        static AudioSource Loudest()
        {
            AudioSource best = null;
            foreach (AudioSource source in GunAudio.instance.GetComponentsInChildren<AudioSource>()) if (source.name.StartsWith("Gun_") && source.isPlaying && (best == null || source.volume > best.volume)) best = source;
            return best;
        }

        static IEnumerator Listen(AutoPilot pilot, Ear ear, SecretRoomTone tone, string name, float peak, bool sheltering)
        {
            SoundSpace.sheltering = sheltering;
            tone.peak = Mathf.Max(peak, 0.001f);
            tone.output.time = 30f;
            yield return new WaitForSeconds(2f);
            ear.Begin();
            yield return new WaitForSeconds(9f);
            Sample sample = ear.End();
            pilot.Note($"      {name}: {sample.blocks} blocos, meio {Decibels(sample.whole):0.0} dB, notas {Decibels(sample.loud):0.0} dB, acima de 1 kHz {Decibels(sample.high):0.0} dB");
        }

        static IEnumerator Pair(AutoPilot pilot, PlayerAgent player)
        {
            GameSettings.sessionAmbience = 1f;
            while (SecretVault.instance == null || SecretVault.instance.doorList.Count == 0) yield return null;
            bool host = player.IsServer;
            if (host) player.vitals.godMode = true;
            SecretDoor door = null;
            foreach (SecretDoor candidate in SecretVault.instance.doorList) if (SecretVault.instance.VoiceOf(candidate) != null && (door == null || SecretVault.VoiceId(candidate.place.tone).EndsWith("Blue"))) door = candidate;
            string id = SecretVault.VoiceId(door.place.tone);
            SecretRoomTone tone = SecretVault.instance.VoiceOf(door);
            Vector3 forward = door.transform.forward;
            Vector3 middle = door.place.hasRoom ? door.place.roomCenter : door.transform.position - forward * 4.5f;
            middle.y = door.transform.position.y;
            Vector3 blast = door.transform.position + forward * 25f + Vector3.up;
            door.SetOpen(false, true);
            yield return Stand(player, middle, 3f);
            Check(pilot, SoundSpace.shelter >= 0.999f, $"{(host ? "anfitrião" : "convidado")} em {id}: isolamento {SoundSpace.shelter:0.00}, teto {SoundSpace.shelterCeiling:0} Hz, dentro {door.IsInside(SoundSpace.ear)}");
            GunAudio.Blast(blast, 5f, true);
            yield return new WaitForSeconds(0.25f);
            AudioSource boom = Loudest();
            float inside = boom != null ? boom.volume : 0f;
            float insideCut = boom != null ? CutoffOf(boom) : 0f;
            door.SetOpen(true, true);
            yield return Stand(player, door.transform.position + forward * 2.5f, 1.2f);
            bool same = boom != null && boom.isPlaying;
            Check(pilot, same && boom.volume > inside * 1.5f && SoundSpace.shelter <= 0f, $"explosão começou dentro com {inside:0.000} ({insideCut:0} Hz) e ao sair ficou {(same ? boom.volume : 0f):0.000} ({(same ? CutoffOf(boom) : 0f):0} Hz), isolamento {SoundSpace.shelter:0.00}");
            GameInput.SimulatePress(GameButton.Perspective);
            yield return Stand(player, door.transform.position - forward * 3f, 2f);
            Check(pilot, !door.IsInside(SoundSpace.ear) || SoundSpace.shelter > 0.2f, $"terceira pessoa {player.cameraRig.isThirdPerson}: ouvido dentro {door.IsInside(SoundSpace.ear)}, isolamento {SoundSpace.shelter:0.00}, próprio corpo {SoundSpace.Veil(player.transform.position):0.00}");
            GameInput.SimulatePress(GameButton.Perspective);
            door.SetOpen(false, true);
            yield return Stand(player, middle, 12f);
            if (host)
            {
                Ear ear = Object.FindAnyObjectByType<AudioListener>().gameObject.AddComponent<Ear>();
                yield return null;
                pilot.muted = false;
                AudioListener.volume = 1f;
                float peak = tone.peak;
                yield return Listen(pilot, ear, tone, "antes, com música", id.EndsWith("TundraBlue") ? 0.2f : peak / 1.15f, false);
                yield return Listen(pilot, ear, tone, "antes, sem música", 0f, false);
                yield return Listen(pilot, ear, tone, "agora, com música", peak, true);
                yield return Listen(pilot, ear, tone, "agora, sem música", 0f, true);
                tone.peak = peak;
                pilot.muted = true;
                AudioListener.volume = 0f;
                yield return new WaitForSeconds(0.3f);
                Object.Destroy(ear);
            }
            float before = SoundSpace.shelter;
            Game.session.Leave();
            yield return new WaitForSeconds(4f);
            Check(pilot, before > 0.99f && Game.localPlayer == null && SoundSpace.shelter <= 0f && SoundSpace.shelterCeiling > 21000f, $"sair do mundo de dentro da sala: isolamento {before:0.00} para {SoundSpace.shelter:0.00}, teto {SoundSpace.shelterCeiling:0} Hz, estado {Game.session.state}");
            pilot.Leave();
        }

        static void Catch(SfxId id, AudioSource source)
        {
            if (id == SfxId.EnemyGrowl) caught = source;
        }

        sealed class Ear : MonoBehaviour
        {
            readonly List<float> wholes = new List<float>(400);
            readonly List<float> highs = new List<float>(400);
            readonly object gate = new object();
            float low;
            float share;
            bool listening;

            void Awake() => share = 1f - Mathf.Exp(-2f * Mathf.PI * 1000f / AudioSettings.outputSampleRate);

            public void Begin()
            {
                lock (gate)
                {
                    wholes.Clear();
                    highs.Clear();
                    listening = true;
                }
            }

            public Sample End()
            {
                lock (gate)
                {
                    listening = false;
                    return new Sample { whole = Middle(wholes, 0.5f), high = Middle(highs, 0.5f), loud = Middle(wholes, 0.9f), blocks = wholes.Count };
                }
            }

            static float Middle(List<float> values, float at)
            {
                if (values.Count == 0) return 0f;
                values.Sort();
                return Mathf.Sqrt(values[Mathf.Min(values.Count - 1, (int)(values.Count * at))]);
            }

            void OnAudioFilterRead(float[] data, int channels)
            {
                lock (gate)
                {
                    float whole = 0f;
                    float high = 0f;
                    for (int i = 0; i < data.Length; i += channels)
                    {
                        float value = data[i];
                        low += (value - low) * share;
                        whole += value * value;
                        high += (value - low) * (value - low);
                    }
                    if (listening)
                    {
                        wholes.Add(whole * channels / data.Length);
                        highs.Add(high * channels / data.Length);
                    }
                }
                System.Array.Clear(data, 0, data.Length);
            }
        }
    }
}
