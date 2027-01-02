using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot89OCEANO
    {
        public static void Register()
        {
            AutoPilot.RegisterMode("marConfere", (pilot, player, t) => { if (t > 1.5f && pilot.Once("marConfere")) pilot.StartCoroutine(Check(pilot)); });
            AutoPilot.RegisterMode("oceanoFotos", (pilot, player, t) => { if (t > 1.5f && pilot.Once("oceanoFotos")) pilot.StartCoroutine(Shoot(pilot, player)); });
            AutoPilot.RegisterMode("marDupla", (pilot, player, t) => { if (t > 2f && pilot.Once("marDupla")) pilot.StartCoroutine(Pair(pilot, player)); });
            AutoPilot.ShareMode("marDupla");
            AutoPilot.RegisterMode("oceanoFps", (pilot, player, t) => { if (t > 8f && pilot.Once("oceanoFps")) pilot.StartCoroutine(Measure(pilot, player)); });
        }

        static string Option(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, key);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static ulong Add(ulong hash, float value) => (hash ^ (uint)Mathf.RoundToInt(value * 20f)) * 1099511628211UL;

        static ulong Add(ulong hash, Vector3 value) => Add(Add(Add(hash, value.x), value.y), value.z);

        static string Inside()
        {
            ulong ground = 14695981039346656037UL;
            ulong places = ground;
            ulong crates = ground;
            ulong plants = ground;
            int count = 0;
            foreach (PoiInfo info in Game.pois.pois)
            {
                if (Game.terrain.InOcean(info.position.x, info.position.z)) continue;
                places = Add(Add(places, info.position), info.radius);
                count++;
            }
            foreach (PoiDoorway door in Game.pois.doorways) if (!Game.terrain.InOcean(door.position.x, door.position.z)) places = Add(places, door.position);
            foreach (PoiCrateSpot crate in Game.pois.crateSpots) if (!Game.terrain.InOcean(crate.position.x, crate.position.z)) crates = Add(Add(crates, crate.position), crate.yaw);
            var nodes = new List<ResourceNode>();
            foreach (ResourceNode node in Game.terrain.resourceNodes) if (node != null && !Game.terrain.InOcean(node.transform.position.x, node.transform.position.z)) nodes.Add(node);
            nodes.Sort((a, b) => a.nodeId.CompareTo(b.nodeId));
            foreach (ResourceNode node in nodes) plants = Add(Add(plants, node.nodeId), node.transform.position);
            return $"locais={places:x16}/{count} caixas={crates:x16} plantas={plants:x16}/{nodes.Count}";
        }

        static float[] Relief()
        {
            var heights = new float[461 * 461];
            for (int j = 0; j < 461; j++) for (int i = 0; i < 461; i++) heights[j * 461 + i] = Game.terrain.GetHeight((i - 230) * 2.8f, (j - 230) * 2.8f);
            return heights;
        }

        static string Moved(float[] before, float[] after, out bool same)
        {
            int dry = 0;
            int wet = 0;
            float shallowest = -99f;
            float lowered = 0f;
            for (int k = 0; k < before.Length; k++)
            {
                float x = (k % 461 - 230) * 2.8f;
                float z = (k / 461 - 230) * 2.8f;
                if (x * x + z * z > 644f * 644f || Mathf.Abs(before[k] - after[k]) < 0.001f) continue;
                if (before[k] > -4.5f) dry++;
                else wet++;
                shallowest = Mathf.Max(shallowest, before[k]);
                lowered = Mathf.Max(lowered, before[k] - after[k]);
            }
            same = dry == 0;
            return $"relevo: {dry} pontos mudados acima de -4,5 m, {wet} no fundo (o mais raso em {shallowest:0.0} m, desceu no maximo {lowered:0.0} m)";
        }

        static string Outside()
        {
            ulong ground = 14695981039346656037UL;
            ulong plants = ground;
            int count = 0;
            for (float z = -1500f; z <= 1500f; z += 23f) for (float x = -1500f; x <= 1500f; x += 23f) ground = Add(ground, Game.terrain.GetHeight(x, z));
            foreach (ResourceNode node in Game.terrain.resourceNodes)
            {
                if (node == null || !Game.terrain.InOcean(node.transform.position.x, node.transform.position.z)) continue;
                plants = Add(Add(plants, node.nodeId), node.transform.position);
                count++;
            }
            foreach (PoiInfo info in Game.pois.pois) if (Game.terrain.InOcean(info.position.x, info.position.z)) ground = Add(ground, info.position);
            return $"mar={ground:x16} mato={plants:x16}/{count}";
        }

        static IEnumerator Check(AutoPilot pilot)
        {
            pilot.Once("timeout");
            MapDefinition map = Game.terrain.map;
            int old = map.biome == Biome.Tundra ? 6 : map.biome == Biome.Desert ? 4 : 5;
            foreach (string part in Option("-sementes", "7,42,1337,5,99,2024,31,808").Split(','))
            {
                int seed = int.Parse(part);
                Game.terrain.GenerateWorld(map, seed, old);
                string before = Inside();
                float[] oldRelief = Relief();
                long oldTime = Game.terrain.lastGenerationMilliseconds;
                yield return null;
                Game.terrain.GenerateWorld(map, seed, PieceCatalog.oceanGeneration);
                string after = Inside();
                string moved = Moved(oldRelief, Relief(), out bool same);
                string sea = Outside();
                long time = Game.terrain.lastGenerationMilliseconds;
                float mine = Game.terrain.oceanMilliseconds;
                yield return null;
                TerrainGenerator terrain = Game.terrain;
                float jump = 0f;
                float deepest = 0f;
                float pierce = 0f;
                for (float k = -719f; k < 719f; k += 1.3f)
                {
                    jump = Mathf.Max(jump, Mathf.Abs(terrain.GetHeight(k, 720f) - terrain.GetHeight(k, 720.001f)), Mathf.Abs(terrain.GetHeight(k, -720f) - terrain.GetHeight(k, -720.001f)));
                    jump = Mathf.Max(jump, Mathf.Abs(terrain.GetHeight(720f, k) - terrain.GetHeight(720.001f, k)), Mathf.Abs(terrain.GetHeight(-720f, k) - terrain.GetHeight(-720.001f, k)));
                }
                int wrong = 0;
                int land = 0;
                var zones = new int[10];
                for (float z = -1490f; z < 1490f; z += 17f)
                {
                    for (float x = -1490f; x < 1490f; x += 17f)
                    {
                        if (x * x + z * z > 1490f * 1490f || !terrain.InOcean(x, z)) continue;
                        float depth = SeaMap.DepthAt(x, z);
                        deepest = Mathf.Max(deepest, depth);
                        zones[(int)SeaMap.ZoneAt(new Vector3(x, 0f, z))]++;
                        pierce = Mathf.Max(pierce, Mathf.Abs(terrain.GetHeight(x, z) - terrain.GetHeight(x + 0.5f, z)) * 2f);
                        if (depth >= 0f) continue;
                        land++;
                        bool known = false;
                        foreach (OceanShape.Islet islet in terrain.ocean.islets) known |= (islet.center - new Vector2(x, z)).magnitude < islet.radius * 1.5f;
                        if (!known) wrong++;
                    }
                }
                int berths = SeaMap.berths.Count;
                Game.terrain.GenerateWorld(map, seed, PieceCatalog.oceanGeneration);
                string again = Outside();
                pilot.Note($"{(before == after && same ? "OK" : "FALHA")} dentro igual semente {seed} | {(sea == again ? "OK" : "FALHA")} mar repete | {moved} | salto na emenda {jump:0.000} | terra solta {wrong} de {land} | fundo {deepest:0} m | encosta {pierce:0.00} | ilhotas {terrain.ocean.islets.Count} vagas {terrain.ocean.slots.Count} barco {berths} | {oldTime} -> {time} ms (mar {mine:0}) | zonas {string.Join(",", zones)}");
                if (before != after) pilot.Note(before + "\n" + after);
                if (sea != again) pilot.Note(sea + "\n" + again);
                yield return null;
            }
            pilot.Note("OK mar conferido");
            pilot.Leave();
        }

        static IEnumerator Measure(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            AutoPilot7ZONAS.SetClock(false, 0.45f);
            GraphicsOptions.sync.Set(0);
            Application.targetFrameRate = -1;
            yield return new WaitForSeconds(6f);
            var spots = new List<PoiInfo>();
            foreach (PoiInfo info in Game.pois.pois) if (!Game.terrain.InOcean(info.position.x, info.position.z) && spots.Count < 4 && (spots.Count == 0 || spots.TrueForAll(other => other.kind != info.kind))) spots.Add(info);
            var total = new List<float>();
            foreach (PoiInfo spot in spots)
            {
                Vector3 outward = new Vector3(spot.position.x, 0f, spot.position.z).normalized;
                Vector3 stand = spot.position + outward * (spot.radius + 4f);
                stand.y = Mathf.Max(Game.terrain.SurfaceHeight(stand.x, stand.z), 0f) + 1f;
                for (int turn = 0; turn < 2; turn++)
                {
                    player.motor.Teleport(stand, Mathf.Atan2(outward.x, outward.z) * Mathf.Rad2Deg + turn * 180f);
                    yield return new WaitForSeconds(3.5f);
                    var frames = new List<float>();
                    float until = Time.realtimeSinceStartup + 5f;
                    while (Time.realtimeSinceStartup < until)
                    {
                        yield return null;
                        frames.Add(Time.unscaledDeltaTime * 1000f);
                    }
                    frames.Sort();
                    total.Add(frames[frames.Count / 2]);
                    pilot.Note($"{spot.name} {(turn == 0 ? "para o mar" : "para a terra")}: mediana {frames[frames.Count / 2]:0.00} ms, pior 1% {frames[frames.Count * 99 / 100]:0.00} ms");
                }
            }
            float sum = 0f;
            foreach (float one in total) sum += one;
            pilot.Note($"OK fps geracao {pilot.worldGeneration}: media das medianas {sum / total.Count:0.00} ms, memoria C# {System.GC.GetTotalMemory(false) / 1048576} MB, reservada {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / 1048576} MB, placa {UnityEngine.Profiling.Profiler.GetAllocatedMemoryForGraphicsDriver() / 1048576} MB");
            pilot.Leave();
        }

        static IEnumerator Pair(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            pilot.Note("dupla " + Inside());
            pilot.Note("dupla " + Outside());
            OceanShape.Islet islet = Game.terrain.ocean.islets[0];
            var home = new Vector3(islet.center.x, Game.terrain.GetHeight(islet.center.x, islet.center.y) + 1.5f, islet.center.y);
            Vector3 born = player.transform.position;
            yield return new WaitForSeconds(6f);
            pilot.Note($"nasceu em {born}, 6 s depois em {player.transform.position}");
            player.motor.Teleport(home, 0f);
            yield return new WaitForSeconds(5f);
            Vector3 stood = player.transform.position;
            pilot.Note($"{(Mathf.Abs(stood.y - home.y) < 4f && (stood - home).magnitude < 8f ? "OK" : "FALHA")} de pe na {islet.name}: {stood}");
            Vector3 outward = new Vector3(home.x, 0f, home.z).normalized;
            player.motor.Teleport(outward * 1497f + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(6f);
            Vector3 drift = player.transform.position;
            pilot.Note($"{(drift.magnitude < 1495f && drift.y > -6f ? "OK" : "FALHA")} corrente da borda: {drift.magnitude:0} m, altura {drift.y:0.0}");
            Vector3 deep = outward * 1400f;
            float floor = Game.terrain.GetHeight(deep.x, deep.z);
            player.motor.Teleport(new Vector3(deep.x, floor + 1.2f, deep.z), 0f);
            yield return new WaitForSeconds(0.8f);
            bool solid = Physics.Raycast(new Vector3(deep.x, floor + 3f, deep.z), Vector3.down, out RaycastHit hit, 8f, Layers.groundMask, QueryTriggerInteraction.Ignore);
            pilot.Note($"{(solid && Mathf.Abs(hit.point.y - floor) < 0.1f ? "OK" : "FALHA")} fundo solido a {-floor:0.0} m");
            yield return new WaitForSeconds(4f);
            pilot.Note("OK dupla do mar");
        }

        static IEnumerator Shoot(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            string parts = Option("-partes", "abcmpt");
            AutoPilot7ZONAS.SetClock(Option("-hora", "d") == "n", 0.45f);
            yield return new WaitForSeconds(1.5f);
            TerrainGenerator terrain = Game.terrain;
            if (parts.Contains("m"))
            {
                Game.ui.hud.gameObject.SetActive(true);
                Save(WorldMapPainter.Chart(terrain, 1600), 1600, pilot);
            }
            Game.ui.hud.gameObject.SetActive(false);
            if (parts.Contains("a"))
            {
                yield return AutoPilot7ZONAS.Gaze(pilot, player, "a_alto", new Vector3(0f, 620f, -1250f), new Vector3(0f, 0f, -350f), 2.5f);
                yield return AutoPilot7ZONAS.Gaze(pilot, player, "a_medio", new Vector3(900f, 170f, 900f), new Vector3(500f, 0f, 500f), 2.5f);
                yield return AutoPilot7ZONAS.Gaze(pilot, player, "a_emenda", new Vector3(690f, 42f, 20f), new Vector3(760f, 0f, 90f), 2.5f);
                IReadOnlyList<SeaBerth> berths = SeaMap.berths;
                for (int i = 0; i < Mathf.Min(2, berths.Count); i++) yield return AutoPilot7ZONAS.Gaze(pilot, player, "a_vaga" + i, berths[i].position + berths[i].seaward * 16f + Vector3.up * 5f, berths[i].position - berths[i].seaward * 8f, 2f);
            }
            var seen = new int[10];
            foreach (SeaSpot spot in SeaMap.spots)
            {
                int kind = (int)spot.kind;
                if (!(spot.kind == SeaSpotKind.Place ? parts.Contains("p") : parts.Contains("b")) || seen[kind] >= (spot.kind == SeaSpotKind.Islet ? 3 : spot.kind == SeaSpotKind.Place ? 8 : 1)) continue;
                seen[kind]++;
                if (spot.kind == SeaSpotKind.Place)
                {
                    yield return Visit(pilot, player, spot);
                    continue;
                }
                Vector3 middle = spot.position;
                Vector3 home = new Vector3(-middle.x, 0f, -middle.z).normalized;
                string name = $"b_{spot.kind}{seen[kind]}";
                bool above = spot.kind == SeaSpotKind.Islet || spot.kind == SeaSpotKind.Rocks || spot.kind == SeaSpotKind.Iceberg || spot.kind == SeaSpotKind.Floe || spot.position.y > -0.1f && spot.kind == SeaSpotKind.Place;
                if (above)
                {
                    yield return AutoPilot7ZONAS.Gaze(pilot, player, name + "_agua", new Vector3(middle.x, 2.2f, middle.z) - home * (spot.radius * 1.5f + 30f), new Vector3(middle.x, 3f, middle.z), 2.5f);
                    yield return AutoPilot7ZONAS.Gaze(pilot, player, name + "_cima", new Vector3(middle.x, spot.radius * 1.1f + 20f, middle.z) + home * (spot.radius * 1.3f + 26f), middle, 2f);
                    if (spot.kind == SeaSpotKind.Islet) yield return AutoPilot7ZONAS.Gaze(pilot, player, name + "_dentro", new Vector3(middle.x, terrain.GetHeight(middle.x, middle.z) + 1.7f, middle.z), new Vector3(middle.x, terrain.GetHeight(middle.x, middle.z) + 1f, middle.z) + home * 30f, 2f);
                }
                else
                {
                    float floor = terrain.GetHeight(middle.x, middle.z);
                    yield return AutoPilot7ZONAS.Gaze(pilot, player, name + "_fundo", new Vector3(middle.x, Mathf.Min(floor + 3.2f, -0.7f), middle.z), new Vector3(middle.x, floor + 0.5f, middle.z) + home * 14f, 3f);
                    SeaLife life = Object.FindAnyObjectByType<SeaLife>();
                    if (life != null) pilot.Note($"{name}: fundo {-floor:0.0} m, plantas {life.plantCount}, peixes {life.fishCount}, zona {SeaMap.ZoneAt(middle)}");
                    yield return AutoPilot7ZONAS.Gaze(pilot, player, name + "_cima", new Vector3(middle.x, 34f, middle.z) + home * 30f, middle, 2f);
                }
            }
            if (parts.Contains("c"))
            {
                yield return AutoPilot7ZONAS.Gaze(pilot, player, "c_volta", new Vector3(0f, 3f, 1000f), new Vector3(0f, 20f, 0f), 2.5f);
                yield return AutoPilot7ZONAS.Gaze(pilot, player, "c_borda", new Vector3(0f, 3f, 1400f), new Vector3(0f, 2f, 1600f), 2.5f);
                yield return AutoPilot7ZONAS.Gaze(pilot, player, "c_fim", new Vector3(0f, 3f, 1495f), new Vector3(0f, 2f, 1700f), 2.5f);
            }
            if (parts.Contains("t"))
            {
                Game.ui.hud.gameObject.SetActive(true);
                player.motor.Teleport(new Vector3(0f, 0.5f, 900f), 0f);
                yield return new WaitForSeconds(3f);
                pilot.Shot("t_minimapa");
                yield return new WaitForSeconds(0.6f);
                Game.ui.OpenMap();
                yield return new WaitForSeconds(1.5f);
                pilot.Shot("t_mapaM");
                yield return new WaitForSeconds(1f);
                MapScreen screen = Object.FindAnyObjectByType<MapScreen>();
                typeof(MapScreen).GetMethod("ZoomBy", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.Invoke(screen, new object[] { 0.05f, Vector2.zero });
                yield return new WaitForSeconds(1.5f);
                pilot.Shot("t_mapaTodo");
                yield return new WaitForSeconds(1f);
                Game.ui.CloseAll();
            }
            pilot.Note("OK fotos do mar");
            pilot.Leave();
        }

        static IEnumerator Visit(AutoPilot pilot, PlayerAgent player, SeaSpot spot)
        {
            TerrainGenerator terrain = Game.terrain;
            Vector3 middle = spot.position;
            Vector3 home = new Vector3(-middle.x, 0f, -middle.z).normalized;
            var side = new Vector3(home.z, 0f, -home.x);
            bool sunk = middle.y < -0.1f;
            float floor = terrain.GetHeight(middle.x, middle.z);
            int index = -1;
            foreach (PoiInfo info in Game.pois.pois) if (new Vector2(info.position.x - middle.x, info.position.z - middle.z).magnitude < 1f) index = info.index;
            int crates = 0;
            foreach (PoiCrateSpot crate in Game.pois.crateSpots) if (crate.poiIndex == index) crates++;
            int rooms = 0;
            foreach (PoiLootRoom room in Game.pois.lootRooms) if (room.poiIndex == index) rooms++;
            pilot.Note($"{(index >= 0 && crates > 0 ? "OK" : "FALHA")} lugar {spot.name}: indice {index}, {crates} caixas, {rooms} comodos de saque, agua {-floor:0.0} m, raio {spot.radius:0}, a {new Vector2(middle.x, middle.z).magnitude:0} m do centro");
            string name = "p_" + spot.name.Replace(' ', '_');
            yield return AutoPilot7ZONAS.Gaze(pilot, player, name + "_agua", new Vector3(middle.x, 3f, middle.z) + (home + side * 0.5f) * (spot.radius + 24f), new Vector3(middle.x, sunk ? 0f : 5f, middle.z), 4f);
            if (sunk) yield return AutoPilot7ZONAS.Gaze(pilot, player, name + "_fundo", new Vector3(middle.x, Mathf.Min(floor + 8f, -1.5f), middle.z) + (home + side * 0.4f) * Mathf.Min(spot.radius, 24f), new Vector3(middle.x, floor + 2f, middle.z), 3f);
            yield return AutoPilot7ZONAS.Gaze(pilot, player, name + "_cima", new Vector3(middle.x, spot.radius + 14f, middle.z) + home * (spot.radius + 12f), new Vector3(middle.x, 0f, middle.z), 2f);
        }

        static void Save(Color32[] pixels, int size, AutoPilot pilot)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color32[] land = WorldMapPainter.Pixels(Game.terrain, size, Game.pois.roadNetwork, Game.pois.mapMarks);
            Game.terrain.BuildMapTexture(TerrainGenerator.mapResolution);
            float ratio = Game.terrain.chartSize / Game.terrain.mapWorldSize;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = ((x + 0.5f) / size - 0.5f) * ratio + 0.5f;
                    float v = ((y + 0.5f) / size - 0.5f) * ratio + 0.5f;
                    if (u < 0f || v < 0f || u >= 1f || v >= 1f) continue;
                    Color32 over = land[(int)(v * size) * size + (int)(u * size)];
                    Color32 mixed = Color32.Lerp(pixels[y * size + x], over, over.a / 255f);
                    pixels[y * size + x] = new Color32(mixed.r, mixed.g, mixed.b, 255);
                }
            }
            texture.SetPixels32(pixels);
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(Option("-shots", "."), "mapa.png"), texture.EncodeToPNG());
            Object.Destroy(texture);
        }
    }
}
