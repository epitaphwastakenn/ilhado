using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot80ESTRADA
    {
        public static void Register()
        {
            AutoPilot.RegisterMode("estrada80", (pilot, player, t) => Begin(pilot, t, Survey(pilot)));
            AutoPilot.RegisterMode("estrada80Fotos", (pilot, player, t) => Begin(pilot, t, Photos(pilot, player)));
            AutoPilot.RegisterMode("estrada80Igual", (pilot, player, t) => Begin(pilot, t, Compare(pilot)));
            AutoPilot.RegisterMode("estrada80Grava", (pilot, player, t) => Begin(pilot, t, Store(pilot)));
            AutoPilot.RegisterMode("estrada80Carrega", (pilot, player, t) => Begin(pilot, t, Reload(pilot)));
            AutoPilot.ShareMode("estrada80Carrega");
            if (Has("-estrada80Grava") || Has("-semRampa")) TerrainGenerator.roadLiftAllowed = false;
        }

        static void Begin(AutoPilot pilot, float t, IEnumerator routine)
        {
            if (t > 1.5f && pilot.Once("estrada80")) pilot.StartCoroutine(routine);
        }

        static bool Has(string key) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), key) >= 0;

        static int[] Numbers(string key, string fallback) => System.Array.ConvertAll(AutoPilot7ZONAS.Argument(key, fallback).Split(','), int.Parse);

        static void Generate(int map, int seed, int generation, bool lift, int length = 0)
        {
            TerrainGenerator terrain = Game.terrain;
            TerrainGenerator.roadLiftAllowed = lift;
            terrain.rampChooser = length > 0 ? options => length : (System.Func<IReadOnlyList<int>, int>)null;
            terrain.GenerateWorld(Game.data.Map(map), seed, generation);
            TerrainGenerator.roadLiftAllowed = true;
        }

        static string Tell(int map, int seed)
        {
            TerrainGenerator terrain = Game.terrain;
            var text = new StringBuilder($"mapa {map} semente {seed} geração {terrain.worldGeneration} desnível {terrain.zoneRampGap:0.00} rampa {terrain.zoneRampLength} tempo {terrain.lastGenerationMilliseconds} ms");
            IReadOnlyList<PoiSite> sites = Game.pois.siteList;
            foreach (PoiValidator.RoadTipCheck tip in PoiValidator.RoadTips(Game.pois, terrain))
            {
                PoiKind kind = sites[tip.site].info.kind;
                if (kind == PoiKind.DeadZone) text.Append($" | ZONA porta {(tip.opened && Mathf.Abs(terrain.zoneRampGap) > 0.9f || Mathf.Abs(tip.gap) > 0.9f ? "forçada" : "normal")} fora do nível {tip.gap:0.00} degrau {tip.rise:0.00} a {tip.at:0} m");
                else if (tip.rise > 0.7f || Mathf.Abs(tip.gap) > 0.9f) text.Append($" | {kind} fora {tip.gap:0.00} degrau {tip.rise:0.00} a {tip.at:0} m de {terrain.roadMap.lines[tip.line].length:0}");
            }
            return text.ToString();
        }

        static IEnumerator Survey(AutoPilot pilot)
        {
            pilot.Once("timeout");
            int generation = pilot.worldGeneration > 0 ? pilot.worldGeneration : SaveMigration.currentGeneration;
            bool lift = !Has("-semRampa");
            foreach (int map in Numbers("-checkMaps", "0,1,2"))
            {
                foreach (int seed in Numbers("-checkSeeds", "7,42,1337"))
                {
                    Generate(map, seed, generation, lift);
                    yield return null;
                    yield return null;
                    pilot.Note(Tell(map, seed));
                    var issues = PoiValidator.Roads(Game.pois, Game.terrain);
                    foreach (PoiIssue issue in issues) pilot.Note($"    roadStep [{issue.poi}] {issue.detail} v={issue.amount:0.00} @ {issue.position:0}");
                }
            }
            pilot.Leave();
        }

        sealed class Picture
        {
            public float[] heights;
            public string plants;
            public string caves;
            public string crates;
            public Dictionary<int, Vector3> nodes = new Dictionary<int, Vector3>();
        }

        static Picture Take()
        {
            TerrainGenerator terrain = Game.terrain;
            var picture = new Picture();
            const int side = 577;
            picture.heights = new float[side * side];
            for (int j = 0; j < side; j++)
            {
                for (int i = 0; i < side; i++) picture.heights[j * side + i] = terrain.GetHeight(-720f + i * 2.5f, -720f + j * 2.5f);
            }
            foreach (ResourceNode node in terrain.resourceNodes) picture.nodes[node.nodeId] = node.transform.position;
            var caves = new StringBuilder();
            foreach (CaveLayout cave in terrain.caves) caves.Append(cave.minX.ToString("0.00")).Append(' ').Append(cave.minZ.ToString("0.00")).Append(' ').Append(cave.maxX.ToString("0.00")).Append(';');
            picture.caves = caves.ToString();
            var crates = new StringBuilder();
            foreach (PoiCrateSpot crate in Game.pois.crateSpots) crates.Append(crate.position.ToString("0.00"));
            picture.crates = crates.ToString();
            picture.plants = terrain.scatterChecksum + " " + terrain.scatterInstanceCount + " " + terrain.scatterDecorCount;
            return picture;
        }

        static IEnumerator Compare(AutoPilot pilot)
        {
            pilot.Once("timeout");
            int failures = 0;
            foreach (int map in Numbers("-checkMaps", "0,1,2"))
            {
                foreach (int seed in Numbers("-checkSeeds", "7,42,1337"))
                {
                    Generate(map, seed, 3, false);
                    yield return null;
                    Picture before = Take();
                    Generate(map, seed, 3, true);
                    yield return null;
                    Picture after = Take();
                    TerrainGenerator terrain = Game.terrain;
                    int moved = 0;
                    int outside = 0;
                    for (int index = 0; index < before.heights.Length; index++)
                    {
                        if (Mathf.Abs(before.heights[index] - after.heights[index]) < 0.0005f) continue;
                        moved++;
                        float x = -720f + index % 577 * 2.5f;
                        float z = -720f + index / 577 * 2.5f;
                        if (!terrain.RampTouches(terrain.zoneRampLength, x, z, 0f)) outside++;
                    }
                    int lifted = 0;
                    int strayed = 0;
                    float hover = 0f;
                    bool same = before.nodes.Count == after.nodes.Count;
                    foreach (KeyValuePair<int, Vector3> pair in before.nodes)
                    {
                        if (!after.nodes.TryGetValue(pair.Key, out Vector3 now) || Mathf.Abs(now.x - pair.Value.x) + Mathf.Abs(now.z - pair.Value.z) > 0.001f)
                        {
                            strayed++;
                            continue;
                        }
                        if (Mathf.Abs(now.y - pair.Value.y) < 0.0005f) continue;
                        lifted++;
                        hover = Mathf.Max(hover, now.y - terrain.GetHeight(now.x, now.z));
                    }
                    bool good = same && strayed == 0 && outside == 0 && before.caves == after.caves && before.plants == after.plants && before.crates == after.crates;
                    if (!good) failures++;
                    pilot.Note($"{(good ? "OK    " : "FALHA ")}mapa {map} semente {seed} desnível {terrain.zoneRampGap:0.00} rampa {terrain.zoneRampLength}: vértices movidos {moved}, fora do corredor {outside}, plantas trocadas {strayed}, plantas erguidas {lifted}, maior folga {hover:0.00}, cavernas iguais {before.caves == after.caves}, espalhado igual {before.plants == after.plants}, caixas iguais {before.crates == after.crates}");
                }
            }
            pilot.Note("resultado estrada80Igual: " + failures + " falhas");
            pilot.Leave();
        }

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            string wanted = AutoPilot7ZONAS.Argument("-lugar", "DeadZone");
            string[] stages = AutoPilot7ZONAS.Argument("-etapas", "antes,erguida,nova").Split(',');
            foreach (string world in AutoPilot7ZONAS.Argument("-mundos", pilot.mapNumber + ":" + pilot.worldSeed).Split(','))
            {
                string[] pair = world.Split(':');
                int map = int.Parse(pair[0]);
                int seed = int.Parse(pair[1]);
                float eye = float.MinValue;
                foreach (string stage in stages)
                {
                    Generate(map, seed, stage == "nova" ? 4 : 3, stage != "antes");
                    yield return null;
                    pilot.Note(stage + ": " + Tell(map, seed));
                    foreach (PoiValidator.RoadTipCheck tip in PoiValidator.RoadTips(Game.pois, Game.terrain))
                    {
                        if (Game.pois.siteList[tip.site].info.kind.ToString() != wanted) continue;
                        RoadLine line = Game.terrain.roadMap.lines[tip.line];
                        Vector2 near = line.PointAt(tip.atStart ? 0f : line.length, out Vector2 tangent);
                        Vector2 outward = tip.atStart ? tangent : -tangent;
                        var way = new Vector3(outward.x, 0f, outward.y);
                        var side = new Vector3(outward.y, 0f, -outward.x);
                        Vector3 mouth = Ground(near);
                        Vector3 foot = Ground(near + outward * 14f + new Vector2(outward.y, -outward.x) * 1.5f);
                        if (eye == float.MinValue) eye = mouth.y;
                        player.ServerTeleport(foot + side * 3f + Vector3.up * 0.3f, Mathf.Atan2(-outward.x, -outward.y) * Mathf.Rad2Deg);
                        Game.world.SkipToDay();
                        yield return new WaitForSeconds(3.5f);
                        string stem = $"m{map}s{seed}_{tip.site}_";
                        pilot.DroneShot(stem + "pe_" + stage, foot + Vector3.up * 1.7f, new Vector3(near.x, foot.y + 2.2f, near.y) - way * 6f, 66f, 900f);
                        pilot.DroneShot(stem + "alto_" + stage, new Vector3(near.x, eye + 26f, near.y) + way * 44f + side * 28f, new Vector3(near.x, eye, near.y) + way * 8f, 55f, 900f);
                        pilot.DroneShot(stem + "lado_" + stage, new Vector3(near.x, eye + 7f, near.y) + way * 16f + side * 36f, new Vector3(near.x, eye + 1f, near.y) + way * 12f, 60f, 900f);
                        Vector3 back = Ground(near - outward * 5f);
                        pilot.DroneShot(stem + "volta_" + stage, back + Vector3.up * 1.7f, back + way * 40f, 66f, 900f);
                    }
                }
            }
            pilot.Leave();
        }

        const string oldWorld = "estradaantiga";

        static RoadLine ZoneRoad(out bool atStart)
        {
            IReadOnlyList<PoiSite> sites = Game.pois.siteList;
            foreach (RoadLine line in Game.terrain.roadMap.lines)
            {
                atStart = line.startSite >= 0 && sites[line.startSite].info.kind == PoiKind.DeadZone;
                if (line.site < 0 && (atStart || line.endSite >= 0 && sites[line.endSite].info.kind == PoiKind.DeadZone)) return line;
            }
            atStart = false;
            return null;
        }

        static Vector3 Beside(float s, float across)
        {
            RoadLine line = ZoneRoad(out bool atStart);
            Vector2 center = line.PointAt(atStart ? s : line.length - s, out Vector2 tangent);
            return Ground(center + new Vector2(tangent.y, -tangent.x) * across);
        }

        static IEnumerator Store(AutoPilot pilot)
        {
            pilot.Once("timeout");
            float baseAt = float.Parse(AutoPilot7ZONAS.Argument("-baseEm", "40"), System.Globalization.CultureInfo.InvariantCulture);
            yield return new WaitForSeconds(3f);
            Game.save.SaveWorld();
            yield return new WaitForSecondsRealtime(1f);
            string folder = Game.save.savesFolder;
            string source = null;
            foreach (string file in Directory.GetFiles(folder, "autopilot*.json")) if (source == null || File.GetLastWriteTime(file) > File.GetLastWriteTime(source)) source = file;
            WorldSave save = JsonUtility.FromJson<WorldSave>(File.ReadAllText(source));
            save.worldName = oldWorld;
            save.gameVersion = "0.7.7";
            save.zoneRamp = -1;
            save.structures.Add(new StructureSave { pieceId = "fundacao_metal", position = Beside(baseAt, 9f), health = 3500f, ownerName = "Vizinho" });
            save.vehicles.Add(new VehicleSave { kind = "carro", spot = "teste-estrada", position = Beside(7f, 0f), rotation = Quaternion.identity, health = 500f, fuel = 20f });
            var items = new InventorySave();
            items.items.Add(new InventorySaveItem { id = "madeira", amount = 20 });
            save.bags.Add(new BagSave { position = Beside(4f, 2.5f), owner = "Vizinho", left = 3000f, items = items });
            string text = JsonUtility.ToJson(save).Replace(",\"zoneRamp\":-1", string.Empty);
            File.WriteAllText(Path.Combine(folder, oldWorld + ".json"), text);
            pilot.Note($"mundo antigo gravado de {Path.GetFileName(source)}: geração {save.worldGeneration}, semente {save.seed}, mapa {save.mapIndex}, campo novo ausente {!text.Contains("zoneRamp")}, carro em {save.vehicles[save.vehicles.Count - 1].position}, bolsa em {save.bags[save.bags.Count - 1].position}, base em {save.structures[save.structures.Count - 1].position}");
            pilot.Leave();
        }

        static IEnumerator Reload(AutoPilot pilot)
        {
            pilot.Once("timeout");
            if (Game.localPlayer != null) Game.localPlayer.vitals.godMode = true;
            yield return new WaitForSeconds(Game.isServer ? 6f : 2f);
            TerrainGenerator terrain = Game.terrain;
            int hash = 17;
            for (float z = -700f; z <= 700f; z += 2.5f)
            {
                for (float x = -700f; x <= 700f; x += 2.5f) hash = WorldNoise.Combine(hash, Mathf.RoundToInt(terrain.GetHeight(x, z) * 500f));
            }
            foreach (ResourceNode node in terrain.resourceNodes) hash = WorldNoise.Combine(hash, node.nodeId ^ Mathf.RoundToInt(node.transform.position.y * 500f));
            pilot.Note($"MARCA {hash} geração {terrain.worldGeneration} rampa {Game.world.zoneRampLength} aplicada {terrain.zoneRampLength} desnível {terrain.zoneRampGap:0.00}");
            if (!Game.isServer)
            {
                yield return new WaitForSeconds(5f);
                pilot.Leave();
                yield break;
            }
            foreach (PoiValidator.RoadTipCheck tip in PoiValidator.RoadTips(Game.pois, terrain))
            {
                if (Game.pois.siteList[tip.site].info.kind == PoiKind.DeadZone) pilot.Note($"{(Mathf.Abs(tip.gap) < 0.05f ? "OK    " : "FALHA ")}ponta da estrada fora do nível {tip.gap:0.00}, degrau {tip.rise:0.00}");
            }
            foreach (StructureSave piece in Game.save.current.structures)
            {
                float lift = terrain.GroundLiftAt(piece.position.x, piece.position.z);
                pilot.Note($"{(Mathf.Abs(lift) < 0.001f ? "OK    " : "FALHA ")}chão sob a construção mudou {lift:0.000}");
            }
            foreach (Vehicle vehicle in Object.FindObjectsByType<Vehicle>(FindObjectsInactive.Exclude))
            {
                Vector3 at = vehicle.transform.position;
                if (vehicle.spotKey != "teste-estrada") continue;
                float ground = terrain.GetHeight(at.x, at.z);
                pilot.Note($"{(at.y > ground - 0.5f && at.y < ground + 1.5f ? "OK    " : "FALHA ")}carro a {at.y - ground:0.00} m do chão em {at}, chão erguido {terrain.GroundLiftAt(at.x, at.z):0.00}");
            }
            foreach (DeathBag bag in Object.FindObjectsByType<DeathBag>(FindObjectsInactive.Exclude))
            {
                Vector3 at = bag.transform.position;
                float ground = terrain.GetHeight(at.x, at.z);
                pilot.Note($"{(at.y > ground - 0.4f && at.y < ground + 1f ? "OK    " : "FALHA ")}bolsa a {at.y - ground:0.00} m do chão, chão erguido {terrain.GroundLiftAt(at.x, at.z):0.00}");
            }
            Game.save.SaveWorld();
            yield return new WaitForSecondsRealtime(1f);
            WorldSave written = JsonUtility.FromJson<WorldSave>(File.ReadAllText(Path.Combine(Game.save.savesFolder, oldWorld + ".json")));
            pilot.Note($"{(written.zoneRamp == Game.world.zoneRampLength && written.worldGeneration == 3 ? "OK    " : "FALHA ")}gravado: rampa {written.zoneRamp}, geração {written.worldGeneration}");
            yield return new WaitForSeconds(50f);
            pilot.Leave();
        }

        static Vector3 Ground(Vector2 point) => new Vector3(point.x, Game.terrain.GetHeight(point.x, point.y), point.y);
    }
}
