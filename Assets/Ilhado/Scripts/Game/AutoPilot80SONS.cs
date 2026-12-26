using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot80SONS
    {
        static readonly string[] sites = { "veu", "bosque", "vila", "geodo", "cidadela", "afundado", "ponte", "nadir" };

        public static void Register()
        {
            AutoPilot.RegisterMode("somAbismo", (pilot, player, t) => { if (t > 1.5f && pilot.Once("somAbismo")) pilot.StartCoroutine(Tour(pilot, player)); });
            AutoPilot.RegisterMode("som80", (pilot, player, t) => { if (t > 1.5f && pilot.Once("som80")) pilot.StartCoroutine(Bank(pilot, player)); });
        }

        static void Check(AutoPilot pilot, bool ok, string text) => pilot.Note((ok ? "OK    " : "FALHA ") + text);

        static AutoPilot6AUDIO.MixTap Open(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            pilot.muted = false;
            player.vitals.godMode = true;
            GameSettings.sessionAmbience = 1f;
            AudioListener.volume = 1f;
            return pilot.gameObject.AddComponent<AutoPilot6AUDIO.MixTap>();
        }

        static IEnumerator Bank(AutoPilot pilot, PlayerAgent player)
        {
            AutoPilot6AUDIO.MixTap tap = Open(pilot, player);
            GameSettings.sessionAmbience = 0f;
            yield return new WaitForSeconds(1f);
            int missing = 0;
            for (SfxId id = SfxId.GalleonRoar; id <= SfxId.MapMark; id++)
            {
                AudioClip[] clips = SfxPlayer.instance.ClipsOf(id);
                bool own = clips != null && clips.Length > 0 && clips[0] != null && clips[0].name.StartsWith(id.ToString().ToLowerInvariant() + "_");
                if (own && SfxPlayer.instance.SettingsOf(id).standInPitch <= 0f) continue;
                missing++;
                pilot.Note("      sem gravação própria: " + id);
            }
            Check(pilot, missing == 0, $"banco: {(int)SfxId.MapMark - (int)SfxId.GalleonRoar + 1} sons novos, {missing} sem gravação");
            for (SfxId id = SfxId.GalleonRoar; id <= SfxId.MapMark; id++)
            {
                SoundSpace.Listen();
                Vector3 forward = player.cameraRig.worldCamera.transform.forward;
                pilot.Note($"CUE {tap.seconds:0.00} {id}");
                Sfx.PlayAt(id, SoundSpace.ear + new Vector3(forward.x, 0f, forward.z).normalized * 7f);
                float span = SfxPlayer.instance.SettingsOf(id).span;
                AudioClip[] clips = SfxPlayer.instance.ClipsOf(id);
                yield return new WaitForSeconds(span > 0f ? span + 0.4f : Mathf.Clamp(clips[0].length, 0.8f, 3f));
                if (span <= 0f) continue;
                AudioSource held = null;
                foreach (AudioSource source in SfxPlayer.instance.GetComponentsInChildren<AudioSource>()) if (source.isPlaying && System.Array.IndexOf(clips, source.clip) >= 0) held = source;
                Check(pilot, held == null, $"{id}: toque único acaba em {span:0.0} s");
            }
            tap.Save(Path.Combine(pilot.shotFolder, "banco.wav"));
            pilot.Leave();
        }

        static Vector3 Ground(Vector2 spot)
        {
            float height = Mathf.Max(Game.terrain.GetHeight(spot.x, spot.y), Game.terrain.seaLevel) + 1f;
            return new Vector3(spot.x, height, spot.y);
        }

        static IEnumerator Tour(AutoPilot pilot, PlayerAgent player)
        {
            AutoPilot6AUDIO.MixTap tap = Open(pilot, player);
            AmbiencePlayer ambience = AmbiencePlayer.instance;
            Check(pilot, CavernSound.here, "mapa " + Game.terrain.biome);
            yield return new WaitForSeconds(3f);
            for (int i = (int)AmbiencePlayer.Layer.HollowAir; i <= (int)AmbiencePlayer.Layer.Castle; i++) Check(pilot, ambience.HasClip((AmbiencePlayer.Layer)i), $"laço {(AmbiencePlayer.Layer)i}: {ambience.LengthOf((AmbiencePlayer.Layer)i):0.0} s");
            var heard = new HashSet<string>();
            foreach (string id in sites)
            {
                if (!Game.terrain.shape.TryCavernSite(id, out CavernSite site)) continue;
                Vector2 spot = id == "veu" ? site.center + (Vector2.zero == site.center ? Vector2.right : site.center.normalized) * (site.radius + 6f) : site.center;
                player.ServerTeleport(Ground(spot), 0f);
                float start = Time.time;
                pilot.Note($"CUE {tap.seconds:0.00} {id}");
                int calls = ambience.callCount;
                while (Time.time - start < 12f)
                {
                    if (ambience.callCount != calls)
                    {
                        calls = ambience.callCount;
                        heard.Add(ambience.lastCall);
                    }
                    yield return null;
                }
                var line = new System.Text.StringBuilder($"      {id}: altura {SoundSpace.ear.y:0}, dentro {Game.dayNight.indoor:0.00}, vasto {SoundSpace.vast:0.00}, salão {SoundSpace.hall:0.00}, eco {SoundSpace.earWet:0.00}, noite {Game.dayNight.nightBlend:0.00} |");
                for (int i = 0; i <= (int)AmbiencePlayer.Layer.Castle; i++) if (ambience.VolumeOf((AmbiencePlayer.Layer)i) > 0.002f) line.Append($" {(AmbiencePlayer.Layer)i} {ambience.VolumeOf((AmbiencePlayer.Layer)i):0.000}");
                pilot.Note(line.ToString());
                AudioReverbZone zone = SfxPlayer.instance.GetComponentInChildren<AudioReverbZone>(true);
                if (id == "veu" || id == "cidadela") pilot.Note($"      eco ligado {zone.enabled}, cauda {zone.decayTime:0.0} s, sala {zone.room}, atraso {zone.reflectionsDelay:0.000}");
                AmbiencePlayer.Layer wanted = id == "bosque" ? AmbiencePlayer.Layer.Grove : id == "vila" ? AmbiencePlayer.Layer.Town : id == "veu" ? AmbiencePlayer.Layer.Lake : AmbiencePlayer.Layer.HollowAir;
                Check(pilot, ambience.VolumeOf(wanted) > 0.01f || Game.dayNight.indoor > 0.5f, $"{id}: camada {wanted} em {ambience.VolumeOf(wanted):0.000}");
                GunAudio.Shot(GunVoice.Rifle, SoundSpace.ear + Vector3.forward * 40f, 1f, 777, 1f);
                yield return new WaitForSeconds(2.5f);
                if (id != "cidadela") continue;
                CastleMusic.instance.Hurry();
                yield return new WaitForSeconds(16f);
                Check(pilot, CastleMusic.instance.isPlaying, $"música do castelo em {CastleMusic.instance.volume:0.000}");
            }
            Check(pilot, ambience.VolumeOf(AmbiencePlayer.Layer.Sea) <= 0f && ambience.VolumeOf(AmbiencePlayer.Layer.SoftWind) <= 0f, "sem mar nem vento da ilha");
            pilot.Note("      avulsos ouvidos: " + string.Join(", ", heard));
            tap.Save(Path.Combine(pilot.shotFolder, "volta.wav"));
            pilot.Leave();
        }
    }
}
