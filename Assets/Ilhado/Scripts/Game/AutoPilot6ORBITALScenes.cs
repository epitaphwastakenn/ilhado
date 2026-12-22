using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5F
    {
        static bool TryChamber(out Vector3 floor, out Vector3 above)
        {
            floor = Vector3.zero;
            above = Vector3.zero;
            TerrainGenerator terrain = Game.terrain;
            float best = 0f;
            foreach (CaveLayout cave in terrain.caves)
            {
                foreach (CaveChamber chamber in cave.chambers)
                {
                    Vector3 spot = chamber.center;
                    spot.y = terrain.GetHeight(spot.x, spot.z);
                    float top = terrain.SurfaceHeight(spot.x, spot.z);
                    if (!terrain.IsInsideCave(spot + Vector3.up) || OrbitalPlan.Blocked(new Vector3(spot.x, top, spot.z)) != null || top < terrain.seaLevel + 1f) continue;
                    float room = Mathf.Min(chamber.radiusX, chamber.radiusZ);
                    if (room <= best) continue;
                    best = room;
                    floor = spot;
                    above = new Vector3(spot.x, top, spot.z);
                }
            }
            return best > 0f;
        }

        static bool TrySlope(out Vector3 target, out Vector3 low)
        {
            target = Vector3.zero;
            low = Vector3.zero;
            TerrainGenerator terrain = Game.terrain;
            float half = terrain.mapWorldSize * 0.42f;
            float best = 0f;
            for (float x = -half; x <= half; x += 9f)
            {
                for (float z = -half; z <= half; z += 9f)
                {
                    float height = terrain.SurfaceHeight(x, z);
                    if (height < terrain.seaLevel + 7f || terrain.IsCaveFootprint(x, z)) continue;
                    for (int i = 0; i < 8; i++)
                    {
                        Vector3 way = Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward * 7f;
                        float lower = terrain.SurfaceHeight(x + way.x, z + way.z);
                        float drop = height - lower;
                        if (drop <= best || drop > 7f || lower < terrain.seaLevel + 1f || terrain.IsCaveFootprint(x + way.x, z + way.z)) continue;
                        if (OrbitalPlan.Blocked(new Vector3(x, height, z)) != null) continue;
                        best = drop;
                        target = new Vector3(x, height, z);
                        low = new Vector3(x + way.x, lower, z + way.z);
                    }
                }
            }
            return best > 4.5f;
        }

        static IEnumerator OrbitalRock()
        {
            SetClock(false, 0.4f);
            Check(TryChamber(out Vector3 floor, out Vector3 above), $"câmara de caverna com {above.y - floor.y:0.0} m de altura até a superfície");
            yield return MovePlayer(above + new Vector3(0f, 0f, -40f));
            var hidden = new List<StructurePiece>();
            var open = new List<StructurePiece>();
            for (int x = 0; x <= 1; x++) hidden.Add(Game.building.ServerSpawnFor(PieceOf(PieceKind.Foundation, BuildTier.Stone), floor + new Vector3(x * 3f, 0.3f, 0f), Quaternion.identity, player));
            hidden.Add(Game.building.ServerSpawnFor(PieceOf(PieceKind.Wall, BuildTier.Stone), floor + new Vector3(0f, 0.3f, 1.5f), Quaternion.identity, player));
            hidden.Add(Furnish("caixa_madeira", floor + new Vector3(3f, 0.3f, 0f)));
            open.Add(Game.building.ServerSpawnFor(PieceOf(PieceKind.Foundation, BuildTier.Stone), above + Vector3.up * 0.6f, Quaternion.identity, player));
            open.Add(Game.building.ServerSpawnFor(PieceOf(PieceKind.Wall, BuildTier.Stone), above + new Vector3(0f, 0.6f, 1.5f), Quaternion.identity, player));
            Enemy guest = Game.enemies.ServerSpawn("gosma", floor + new Vector3(-2f, 0.5f, 0f), 1f);
            yield return new WaitForSeconds(1f);
            var full = new List<float>();
            foreach (StructurePiece piece in hidden) full.Add(piece.health.Value);
            float life = guest != null ? guest.health.Value : 0f;
            air.ServerLaunch(player.OwnerClientId, player.transform.position, above);
            while (air.strikes.Count > 0) yield return null;
            yield return Judge("ataque aéreo", hidden, full, open, guest, life);
            open.Clear();
            open.Add(Game.building.ServerSpawnFor(PieceOf(PieceKind.Foundation, BuildTier.Stone), above + Vector3.up * 0.6f, Quaternion.identity, player));
            OrbitalData strike = orbit.ServerLaunch(player.OwnerClientId, above);
            while (orbit.clock - strike.time < OrbitalPlan.stop + 1f) yield return null;
            yield return Judge("canhão orbital", hidden, full, open, guest, life);
            Clean(hidden);
            if (guest != null && guest.IsSpawned) guest.NetworkObject.Despawn(true);
            yield return Inside(floor);
            orbit.strikes.Clear();
            Check(TrySlope(out Vector3 target, out Vector3 low), $"ladeira com queda de {target.y - low.y:0.0} m em 7 m");
            player.motor.Teleport(Grounded(target + new Vector3(0f, 0f, -45f)) + Vector3.up * 0.4f, 0f);
            yield return new WaitForSeconds(1f);
            Enemy lower = Game.enemies.ServerSpawn("gosma", low + Vector3.up * 0.4f, 1f);
            yield return new WaitForSeconds(0.5f);
            strike = orbit.ServerLaunch(player.OwnerClientId, target);
            float hold = 0f;
            while (orbit.clock - strike.time < OrbitalPlan.stop + 0.5f)
            {
                if (lower != null && lower.isAlive && orbit.clock - strike.time < OrbitalPlan.ignite && Vector3.Distance(lower.transform.position, low) > 1.5f) lower.transform.position = low + Vector3.up * 0.3f;
                if (lower != null && lower.isAlive) hold = target.y - lower.transform.position.y;
                yield return null;
            }
            Check(lower == null || !lower.isAlive, $"criatura {hold:0.0} m abaixo do centro, dentro do círculo, morreu no feixe");
        }

        static IEnumerator Judge(string title, List<StructurePiece> hidden, List<float> full, List<StructurePiece> open, Enemy guest, float life)
        {
            yield return new WaitForSeconds(0.5f);
            int kept = 0;
            for (int i = 0; i < hidden.Count; i++) kept += hidden[i] != null && hidden[i].isAlive && hidden[i].health.Value >= full[i] - 0.5f ? 1 : 0;
            int standing = 0;
            foreach (StructurePiece piece in open) standing += piece != null && piece.isAlive ? 1 : 0;
            Check(kept == hidden.Count, $"{title} em cima da rocha: {kept} de {hidden.Count} peças da caverna intactas");
            Check(standing == 0, $"{title}: {standing} de {open.Count} peças da superfície de pé");
            Check(guest != null && guest.isAlive && guest.health.Value >= life - 0.5f, title + ": criatura dentro da caverna ilesa");
        }

        static IEnumerator Inside(Vector3 floor)
        {
            player.motor.Teleport(floor + Vector3.up * 0.4f, 0f);
            yield return new WaitForSeconds(1f);
            DebugCheats.Give(player, OrbitalSystem.itemId, 1);
            yield return new WaitForSeconds(0.3f);
            player.inventory.RequestBindHotbarRpc(4, Game.items.IndexOf(OrbitalSystem.itemId));
            yield return new WaitForSeconds(0.2f);
            player.inventory.RequestSelectRpc(4);
            yield return new WaitForSeconds(1.2f);
            yield return Face(floor + new Vector3(0f, 0f, 5f));
            Check(!AirstrikeRadio.isValid, "mira dentro da caverna recusada: " + AirstrikeRadio.prompt);
            pilot.Shot("mira_na_caverna");
            yield return new WaitForSeconds(0.3f);
        }

        static Vector3 Offshore(out Vector3 beach)
        {
            TerrainGenerator terrain = Game.terrain;
            for (int i = 0; i < 72; i++)
            {
                Vector3 way = Quaternion.Euler(0f, i * 5f, 0f) * Vector3.forward;
                for (float reach = terrain.mapWorldSize * 0.46f; reach > 60f; reach -= 4f)
                {
                    Vector3 spot = way * reach;
                    if (terrain.GetHeight(spot.x, spot.z) < terrain.seaLevel + 0.4f) continue;
                    beach = spot;
                    beach.y = terrain.GetHeight(spot.x, spot.z);
                    Vector3 sea = way * (reach + 62f);
                    if (beach.y > terrain.seaLevel + 3f || terrain.GetHeight(sea.x, sea.z) > terrain.seaLevel - 2f || OrbitalPlan.Blocked(sea) != null) break;
                    sea.y = terrain.seaLevel;
                    return sea;
                }
            }
            beach = Vector3.zero;
            return Vector3.zero;
        }

        static IEnumerator Watch(string title, Vector3 site, Vector3[] spots, string stamps)
        {
            OrbitalData strike = orbit.ServerLaunch(player.OwnerClientId, site);
            foreach (string stamp in stamps.Split(','))
            {
                float time = float.Parse(stamp, CultureInfo.InvariantCulture);
                while (orbit.clock - strike.time < time) yield return null;
                for (int k = 0; k < spots.Length; k++)
                {
                    OrbitalSky.watch = spots[k];
                    yield return null;
                    yield return new WaitForEndOfFrame();
                    Snap($"{title}_{k}_{Mathf.RoundToInt(time * 100f):0000}", spots[k], Focus(site, spots[k]), 70f);
                }
            }
            OrbitalSky.watch = null;
            Develop();
            orbit.strikes.Clear();
            fires.ServerExtinguishAll();
            yield return new WaitForSeconds(1.2f);
        }

        static WAudioTap Listen()
        {
            AudioListener listener = Object.FindAnyObjectByType<AudioListener>();
            if (listener == null) return null;
            typeof(AutoPilot).GetField("muted", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(pilot, false);
            AudioListener.volume = 1f;
            var tape = listener.GetComponent<WAudioTap>();
            if (tape == null) tape = listener.gameObject.AddComponent<WAudioTap>();
            tape.Begin(AudioSettings.outputSampleRate, 40);
            return tape;
        }

        static IEnumerator Portrait()
        {
            DebugCheats.Give(player, OrbitalSystem.itemId, 1);
            yield return new WaitForSeconds(0.3f);
            player.inventory.RequestBindHotbarRpc(4, Game.items.IndexOf(OrbitalSystem.itemId));
            yield return new WaitForSeconds(0.2f);
            player.inventory.RequestSelectRpc(4);
            player.cameraRig.SetThirdPerson(true);
            yield return new WaitForSeconds(1.4f);
            Vector3 chest = player.transform.position + Vector3.up * 1.25f;
            Vector3 ahead = player.transform.forward;
            Vector3 side = player.transform.right;
            Snap("corpo_frente", chest + ahead * 1.9f + side * 0.5f, chest, 48f);
            Snap("corpo_lado", chest + side * 2f + ahead * 0.4f, chest, 48f);
            Snap("corpo_tras", chest - ahead * 2.2f + side * 0.9f + Vector3.up * 0.4f, chest, 48f);
            player.cameraRig.SetThirdPerson(false);
            yield return new WaitForSeconds(0.5f);
        }

        static IEnumerator OrbitalScenes()
        {
            Tune();
            var scenes = new List<string>(Option("-o6Scene", "tela,agua,chuva,areia,dois").Split(','));
            Vector3 site = Clearing(int.Parse(Option("-o6Site", "0")));
            if (scenes.Contains("tela"))
            {
                SetClock(false, 0.4f);
                yield return MovePlayer(site + new Vector3(0f, 0f, -30f));
                yield return Portrait();
                yield return Face(site + Vector3.up * 6f);
                WAudioTap tape = Listen();
                OrbitalData strike = orbit.ServerLaunch(player.OwnerClientId, site);
                foreach (float stamp in new[] { 0.6f, 2.4f, 4.5f, 6.1f, 6.6f, 8f, 11f, 15f })
                {
                    while (orbit.clock - strike.time < stamp) yield return null;
                    pilot.Shot("tela_" + Mathf.RoundToInt(stamp * 10f).ToString("000"));
                }
                while (orbit.clock - strike.time < 22f) yield return null;
                if (tape != null) tape.Save(System.IO.Path.Combine(pilot.shotFolder, "disparo_30m.wav"));
                orbit.strikes.Clear();
                yield return MovePlayer(site + new Vector3(3f, 0f, -4f));
                strike = orbit.ServerLaunch(player.OwnerClientId, site);
                foreach (float stamp in new[] { 1.5f, 4.5f, 6.5f, 7.5f })
                {
                    while (orbit.clock - strike.time < stamp) yield return null;
                    pilot.Shot("dentro_" + Mathf.RoundToInt(stamp * 10f).ToString("000"));
                }
                player.cameraRig.SetThirdPerson(true);
                yield return new WaitForSeconds(0.6f);
                pilot.Shot("dentro_terceira");
                yield return new WaitForSeconds(0.3f);
                player.cameraRig.SetThirdPerson(false);
                orbit.strikes.Clear();
                fires.ServerExtinguishAll();
                yield return new WaitForSeconds(1.5f);
            }
            player.model.gameObject.SetActive(false);
            if (scenes.Contains("agua"))
            {
                Vector3 sea = Offshore(out Vector3 beach);
                pilot.Note($"praia {beach} mar {sea}");
                foreach (bool night in new[] { false, true })
                {
                    SetClock(night, 0.4f);
                    yield return MovePlayer(beach);
                    yield return new WaitForSeconds(night ? 5f : 1.5f);
                    Vector3 way = (beach - sea).normalized;
                    yield return Watch(night ? "agua_noite" : "agua_dia", sea, new[] { beach + Vector3.up * 1.8f, sea + way * 26f + Vector3.up * 2.4f }, "3.5,6.5,7.4,10,13.8,16,22");
                }
            }
            foreach ((string name, WeatherKind kind) entry in new[] { ("chuva", WeatherKind.Storm), ("areia", WeatherKind.Sandstorm), ("nevasca", WeatherKind.Blizzard) })
            {
                if (!scenes.Contains(entry.name)) continue;
                SetClock(false, 0.4f);
                yield return MovePlayer(site + new Vector3(0f, 0f, -34f));
                WeatherSystem weather = WeatherSystem.instance;
                weather.ServerBegin(entry.kind, 1f, 400f, 35f);
                weather.now.Value = new WeatherNow { kind = entry.kind, start = weather.clock - 90f, duration = 400f, strength = 1f, heading = 35f };
                yield return new WaitForSeconds(6f);
                yield return Watch(entry.name, site, new[] { Vantage(site, 60f, 2f), Vantage(site, 200f, 2.2f), Vantage(site, 700f, 3.5f) }, "0,3.5,5.6,6.6,8.6,12,15,20,28");
                weather.ServerEnd();
                weather.now.Value = default;
                yield return new WaitForSeconds(1f);
            }
            if (scenes.Contains("dois"))
            {
                SetClock(false, 0.4f);
                yield return MovePlayer(site + new Vector3(0f, 0f, -34f));
                orbit.ServerLaunch(player.OwnerClientId, site);
                yield return new WaitForSeconds(OrbitalPlan.busyTime + 0.5f);
                yield return Watch("dois", site + new Vector3(30f, 0f, 12f), new[] { Vantage(site, 120f, 2.2f) }, "0.4,2,4,6,6.6,9,13,16,20");
            }
            player.model.gameObject.SetActive(true);
        }
    }
}
