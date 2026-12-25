using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot7APARECE
    {
        sealed class Recorder : MonoBehaviour
        {
            readonly List<float> kept = new List<float>(48000 * 12);
            internal volatile bool rolling;

            void OnAudioFilterRead(float[] data, int channels)
            {
                lock (kept)
                {
                    for (int i = 0; rolling && i + channels <= data.Length; i += channels)
                    {
                        float sum = 0f;
                        for (int c = 0; c < channels; c++) sum += data[i + c];
                        kept.Add(sum / channels);
                    }
                }
                System.Array.Clear(data, 0, data.Length);
            }

            internal void Begin()
            {
                lock (kept) kept.Clear();
                rolling = true;
            }

            internal float[] End()
            {
                rolling = false;
                lock (kept) return kept.ToArray();
            }
        }

        sealed class Noise
        {
            public string name;
            public System.Action play;
            public float before;
        }

        static Recorder recorder;
        static Vector3 overhead;
        static int recorded;

        static float Level(float[] sound)
        {
            double sum = 0.0;
            for (int i = 0; i < sound.Length; i++) sum += sound[i] * sound[i];
            return 10f * Mathf.Log10(Mathf.Max(1e-12f, (float)(sum / Mathf.Max(1, sound.Length))));
        }

        static float Above(float[] sound, float hertz)
        {
            float share = 1f - Mathf.Exp(-2f * Mathf.PI * hertz / AudioSettings.outputSampleRate);
            float low = 0f;
            float lower = 0f;
            double sum = 0.0;
            for (int i = 0; i < sound.Length; i++)
            {
                low += (sound[i] - low) * share;
                float high = sound[i] - low;
                lower += (high - lower) * share;
                high -= lower;
                sum += high * high;
            }
            return 10f * Mathf.Log10(Mathf.Max(1e-12f, (float)(sum / Mathf.Max(1, sound.Length))));
        }

        static AudioLowPassFilter EarFilter() => Eye().GetComponent<UnderwaterView>().filter;

        static string Veiled()
        {
            AudioLowPassFilter filter = EarFilter();
            AmbiencePlayer air = AmbiencePlayer.instance;
            float beds = 0f;
            for (int i = 0; i < System.Enum.GetValues(typeof(AmbiencePlayer.Layer)).Length; i++) beds += air.VolumeOf((AmbiencePlayer.Layer)i);
            return $"filtro {(filter.enabled ? filter.cutoffFrequency.ToString("0") + " Hz" : "desligado")}, volume geral {AudioListener.volume:0.000}, ambiente {beds:0.0000}";
        }

        static IEnumerator Hold(float seconds)
        {
            for (float until = Time.unscaledTime + seconds; Time.unscaledTime < until;)
            {
                Aim(500f);
                yield return null;
            }
        }

        static float place;

        static IEnumerator Bring(float angle, VultoKind kind = VultoKind.Ridge)
        {
            VultoDirector director = VultoDirector.current;
            for (int guard = 0; guard < 24 && director.figure == null; guard++)
            {
                goalYaw = place + 110f;
                goalPitch = 0f;
                yield return Hold(0.3f);
                Vector3 around = player.transform.position + Quaternion.Euler(0f, place, 0f) * Vector3.forward * 70f;
                if (Stand(around, out Vector3 stand))
                {
                    var path = new List<Vector3> { stand };
                    VultoSpots.Onward(stand, Quaternion.Euler(0f, place, 0f) * Vector3.forward, 2.4f, path);
                    if (path.Count > 1 && director.Stage(kind, path)) break;
                }
                place += 15f;
            }
            if (director.figure == null) yield break;
            LookAt(director.figure.transform.position + Vector3.up * 1.2f);
            goalYaw += angle;
        }

        static float Offset()
        {
            VultoActor actor = VultoDirector.current.figure;
            return actor == null ? -1f : Vector3.Angle(Eye().transform.forward, actor.transform.position + Vector3.up * 1.2f - Eye().transform.position);
        }

        static IEnumerator Take(string name, System.Action play, float seconds, System.Action<float[]> result)
        {
            recorder.Begin();
            float next = 0f;
            for (float until = Time.unscaledTime + seconds; Time.unscaledTime < until;)
            {
                if (Time.unscaledTime >= next)
                {
                    play?.Invoke();
                    next = Time.unscaledTime + 0.5f;
                }
                Aim(500f);
                yield return null;
            }
            float[] sound = recorder.End();
            Write(System.IO.Path.Combine(pilot.shotFolder, $"mudo_{recorded++:00}_{name}.wav"), sound, AudioSettings.outputSampleRate);
            result(sound);
        }

        static IEnumerator Muting()
        {
            Time.captureFramerate = 0;
            VultoDirector director = VultoDirector.current;
            FieldInfo muted = typeof(AutoPilot).GetField("muted", BindingFlags.NonPublic | BindingFlags.Instance);
            recorder = Eye().gameObject.AddComponent<Recorder>();
            Check(recorder.GetComponent<UnderwaterView>() != null && EarFilter() != null, "o ouvinte tem o filtro");
            yield return Sit(seats.Find(seat => seat.label == "alto"));
            place = yaw;
            if (Has("-vultoEco"))
            {
                overhead = player.transform.position + Vector3.up * 8f;
                muted.SetValue(pilot, false);
                AudioListener.volume = 1f;
                yield return Echo();
                yield return Each();
                muted.SetValue(pilot, true);
                AudioListener.volume = 0f;
                yield break;
            }
            if (Has("-vultoSair"))
            {
                yield return Bring(0f);
                yield return Hold(1.5f);
                Check(EarVeil.isActive, "saindo do mundo abafado: " + Veiled());
                AudioListener.volume = EarVeil.gain * 0.001f;
                Game.session.Leave();
                for (int i = 0; i < 6 && EarVeil.isActive; i++)
                {
                    Say($"  saida quadro {i}: {EarVeil.cutoff:0} Hz, ganho {EarVeil.gain:0.00}, estado {Game.session.state}");
                    yield return null;
                }
                Check(!EarVeil.isActive && EarVeil.gain == 1f && EarVeil.ambience == 1f, $"no menu nada fica preso: {EarVeil.cutoff:0} Hz, ganho {EarVeil.gain:0.00}, estado {Game.session.state}");
                yield break;
            }
            overhead = player.transform.position + Vector3.up * 8f;
            muted.SetValue(pilot, false);
            AudioListener.volume = 1f;
            yield return Hold(3f);
            var speaker = new GameObject("Motor de prova");
            speaker.transform.position = overhead;
            SoundLoop engine = SoundLoop.Attach(speaker.transform, SfxId.EngineIdle, 60f);
            var noises = new List<Noise>
            {
                new Noise { name = "ambiente" },
                new Noise { name = "tiro", play = () => GunAudio.Shot(GunVoice.Rifle, overhead, 1f, 760, 1f) },
                new Noise { name = "passo", play = () => Sfx.PlayAt(SfxId.StepGravel, overhead - Vector3.up * 5f, 1f, 1f) },
                new Noise { name = "criatura", play = () => Sfx.PlayAt(SfxId.EnemyGrowl, overhead, 1f, 1f) },
                new Noise { name = "explosao", play = () => Sfx.PlayAt(SfxId.Explosion, overhead, 1f, 1f) },
                new Noise { name = "som2d", play = () => Sfx.Play(SfxId.LevelUp, 1f, 1f) },
                new Noise { name = "tela", play = () => Sfx.Play(SfxId.UiConfirm, 1f, 1f) },
                new Noise { name = "motor", play = () => { if (!engine.isPlaying) engine.Play(); } }
            };
            System.Action all = () => { for (int i = 1; i < noises.Count; i++) noises[i].play(); };
            float[] sound = null;
            Say("normal: " + Veiled());
            foreach (Noise noise in noises)
            {
                yield return Take("antes_" + noise.name, noise.play, 1f, value => sound = value);
                noise.before = Above(sound, 1000f);
                Say($"  antes {noise.name}: {Level(sound):0.0} dB, acima de 1 kHz {noise.before:0.0} dB");
            }
            yield return Take("tudo_normal", all, 2f, value => sound = value);
            float whole = Level(sound);
            float high = Above(sound, 1000f);
            Say($"tudo normal: {whole:0.0} dB, acima de 1 kHz {high:0.0} dB, {Veiled()}");
            float last = high;
            foreach (float angle in new[] { 90f, 60f, 30f, 10f, 0f })
            {
                director.Unstage();
                yield return Bring(angle);
                yield return Hold(1f);
                float begun = Offset();
                yield return Take($"tudo_{angle:00}", all, 2f, value => sound = value);
                float now = Above(sound, 1000f);
                Say($"angulo {angle:0} (medido {begun:0.0} a {Offset():0.0}): {Level(sound):0.0} dB ({Level(sound) - whole:0.0}), acima de 1 kHz {now:0.0} dB ({now - high:0.0}), {Veiled()}");
                Check(begun >= 0f && now < last + 1f, $"angulo {angle:0}: abafa pelo menos tanto quanto o anterior");
                last = now;
            }
            foreach (Noise noise in noises)
            {
                if (director.figure == null) yield return Bring(0f);
                LookAt(director.figure.transform.position + Vector3.up * 1.2f);
                if (noise.name != "motor") engine.Stop();
                yield return Hold(1f);
                yield return Take("mira_" + noise.name, noise.play, 1f, value => sound = value);
                float now = Above(sound, 1000f);
                Check(noise.before - now > 12f || now < -75f, $"na mira, {noise.name}: {Level(sound):0.0} dB, acima de 1 kHz {now:0.0} dB ({now - noise.before:0.0})");
            }
            engine.Play();
            director.Unstage();
            yield return Hold(3.5f);
            yield return Bring(0f);
            yield return Hold(1.5f);
            UnderwaterView water = Eye().GetComponent<UnderwaterView>();
            FieldInfo muffle = typeof(UnderwaterView).GetField("muffle", BindingFlags.NonPublic | BindingFlags.Instance);
            MethodInfo strain = typeof(UnderwaterView).GetMethod("Strain", BindingFlags.NonPublic | BindingFlags.Instance);
            float held = (float)muffle.GetValue(water);
            muffle.SetValue(water, 1f);
            strain.Invoke(water, new object[] { 0f });
            Check(Mathf.Abs(water.filter.cutoffFrequency - EarVeil.cutoff) < 1f && EarVeil.cutoff < water.shallowCutoff, $"debaixo d'agua com ele na mira vale o menor corte: {water.filter.cutoffFrequency:0} Hz");
            muffle.SetValue(water, held);
            recorder.Begin();
            float start = Time.unscaledTime;
            director.Unstage();
            for (int i = 0; i <= 7; i++)
            {
                while (Time.unscaledTime < start + i * 0.5f)
                {
                    Aim(500f);
                    yield return null;
                }
                Say($"  solta {i * 0.5f:0.0} s: {Veiled()}");
            }
            sound = recorder.End();
            Write(System.IO.Path.Combine(pilot.shotFolder, "mudo_solta.wav"), sound, AudioSettings.outputSampleRate);
            Check(!EarFilter().enabled && !EarVeil.isActive && Mathf.Abs(AudioListener.volume - 1f) < 0.0001f && EarVeil.ambience == 1f, "depois de sair tudo volta ao normal: " + Veiled());
            Object.Destroy(speaker);
            yield return Echo();
            yield return Bring(0f);
            yield return Hold(1f);
            Check(EarVeil.isActive, "volta a abafar numa nova vez: " + Veiled());
            player.vitals.godMode = false;
            player.vitals.ServerKill(new DamageInfo { amount = 100000f });
            yield return new WaitForSecondsRealtime(3.2f);
            Check(!player.isAlive && !EarVeil.isActive && !EarFilter().enabled, $"morto (vivo={player.isAlive}): {Veiled()}");
            muted.SetValue(pilot, true);
            AudioListener.volume = 0f;
        }

        static IEnumerator Each()
        {
            VultoDirector director = VultoDirector.current;
            foreach (VultoKind kind in kinds)
            {
                if (kind == VultoKind.Scope) continue;
                director.Unstage();
                while (EarVeil.isActive) yield return null;
                yield return Bring(0f, kind);
                bool came = EarVeil.isActive || director.figure != null;
                float lowest = EarVeil.openCutoff;
                float start = Time.unscaledTime;
                float stayed = 0f;
                while (Time.unscaledTime < start + 1.4f)
                {
                    Aim(500f);
                    yield return null;
                    if (director.figure != null) stayed = Time.unscaledTime - start;
                    lowest = Mathf.Min(lowest, EarVeil.cutoff);
                }
                director.Unstage();
                float left = Time.unscaledTime;
                while (EarVeil.isActive && Time.unscaledTime < left + 6f) yield return null;
                Check(came && lowest < 3000f && !EarVeil.isActive, $"tipo {kind}: figura por {stayed:0.00} s, menor corte {lowest:0} Hz, solto em {Time.unscaledTime - left:0.0} s, {Veiled()}");
            }
        }

        static IEnumerator Echo()
        {
            FieldInfo echo = typeof(SoundSpace).GetField("echoUntil", BindingFlags.Static | BindingFlags.NonPublic);
            var holder = new GameObject("Eco de prova");
            holder.transform.position = overhead;
            var source = holder.AddComponent<AudioSource>();
            source.clip = SfxPlayer.instance.ClipsOf(SfxId.GunRifleNear)[0];
            var output = new float[1024];
            float[] sound = null;
            for (int pass = 0; pass < 3; pass++)
            {
                source.reverbZoneMix = Mathf.Min(pass, 1);
                var final = new List<float>();
                if (pass == 2)
                {
                    yield return Bring(0f);
                    yield return Hold(1f);
                }
                float loudest = 0f;
                for (float until = Time.unscaledTime + 1.5f; Time.unscaledTime < until;)
                {
                    echo.SetValue(null, Time.unscaledTime + 1f);
                    yield return null;
                }
                recorder.Begin();
                source.Play();
                for (float until = Time.unscaledTime + 1.5f; Time.unscaledTime < until;)
                {
                    echo.SetValue(null, Time.unscaledTime + 1f);
                    AudioListener.GetOutputData(output, 0);
                    final.AddRange(output);
                    foreach (float value in output) loudest = Mathf.Max(loudest, Mathf.Abs(value));
                    yield return null;
                }
                sound = recorder.End();
                Write(System.IO.Path.Combine(pilot.shotFolder, $"mudo_eco_{pass}.wav"), sound, AudioSettings.outputSampleRate);
                Say($"eco {(pass == 0 ? "desligado" : pass == 1 ? "ligado" : "ligado com ele na mira")}: passa pelo ouvinte {Level(sound):0.0} dB; saida final depois de zerar o ouvinte, pico {loudest:0.00000}, {Level(final.ToArray()):0.0} dB, acima de 1 kHz {Above(final.ToArray(), 1000f):0.0} dB, {Veiled()}");
            }
            echo.SetValue(null, 0f);
            VultoDirector.current.Unstage();
            Object.Destroy(holder);
            yield return new WaitForSecondsRealtime(3f);
        }

        internal static IEnumerator Overhear(AutoPilot owner)
        {
            VultoDirector director = VultoDirector.current;
            bool before = false;
            bool active = false;
            VultoKind kind = VultoKind.Any;
            float began = 0f;
            float gone = -100f;
            float lowest = 0f;
            float nearest = 0f;
            int odd = 0;
            while (true)
            {
                yield return null;
                bool there = director.isBusy && director.figure != null;
                float now = Time.unscaledTime;
                if (there && !before)
                {
                    kind = director.act.kind;
                    began = now;
                    lowest = EarVeil.openCutoff;
                    nearest = 180f;
                }
                if (there && Game.localPlayer != null) nearest = Mathf.Min(nearest, Vector3.Angle(Game.localPlayer.cameraRig.worldCamera.transform.forward, director.figure.transform.position + Vector3.up * 1.2f - Game.localPlayer.cameraRig.worldCamera.transform.position));
                if (!there && before) gone = now;
                before = there;
                if (EarVeil.isActive)
                {
                    active = true;
                    lowest = Mathf.Min(lowest, EarVeil.cutoff);
                    if (!there && now - gone > 4.6f && odd++ == 0) owner.Note("FALHA abafado sem ele");
                }
                else if (active)
                {
                    if (there) gone = now;
                    active = false;
                    owner.Note($"{(lowest < 3200f ? "OK   " : "FALHA")} abafou com {kind}: presente {gone - began:0.00} s, menor angulo {nearest:0}, menor corte {lowest:0} Hz, solto {now - gone:0.0} s depois, ganho {EarVeil.gain:0.00}, no mundo {Game.localPlayer != null}");
                }
            }
        }
    }
}
