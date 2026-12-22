using System.Collections;
using System.Collections.Generic;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot6ESTRADAS
    {
        struct Photo
        {
            public string name;
            public Vector3 eye;
            public Vector3 target;
            public float fov;
        }

        static readonly List<Photo> photos = new List<Photo>();
        static readonly List<int> seeds = new List<int>();
        static int photoIndex;
        static int seedIndex;
        static float next;
        static int failures;
        static int checks;
        static bool first;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            photos.Clear();
            seeds.Clear();
            photoIndex = 0;
            seedIndex = 0;
            next = 0f;
            failures = 0;
            checks = 0;
            first = false;
        }

        static IEnumerator Before(IEnumerator run)
        {
            yield return run;
            first = true;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("estradasCheck", Check);
            AutoPilot.RegisterMode("estradasFotos", Photos);
            AutoPilot.RegisterMode("delegaciaFotos", StationPhotos);
            AutoPilot.RegisterMode("delegaciaSaque", StationLoot);
        }

        static string Argument(string key)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, key);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : string.Empty;
        }

        static void Expect(AutoPilot pilot, bool good, string text)
        {
            checks++;
            if (!good) failures++;
            pilot.Note((good ? "OK " : "FALHA ") + text);
        }

        static void Check(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t < 1.5f) return;
            if (pilot.worldGeneration >= 2 && pilot.Once("estradasViagem")) pilot.StartCoroutine(Before(AutoPilot6VEIC.Travel(pilot, player)));
            AutoPilot6VEIC.HoldKeys();
            if (pilot.worldGeneration >= 2 && !first) return;
            if (pilot.Once("estradasInicio"))
            {
                player.vitals.godMode = true;
                foreach (string part in Argument("-sementes").Split(','))
                {
                    if (int.TryParse(part, out int seed)) seeds.Add(seed);
                }
                if (seeds.Count == 0) seeds.Add(pilot.worldSeed);
                next = t;
            }
            if (seedIndex >= seeds.Count)
            {
                if (pilot.Once("estradasFim")) pilot.Note($"RESULTADO {checks - failures}/{checks} falhas={failures}");
                pilot.Leave();
                return;
            }
            if (t < next) return;
            if (Game.terrain.seed != seeds[seedIndex] && pilot.Once("estradasGera" + seedIndex))
            {
                Game.terrain.GenerateWorld(Game.data.Map(pilot.mapNumber), seeds[seedIndex], pilot.worldGeneration);
                next = t + 1.5f;
                return;
            }
            Inspect(pilot, seeds[seedIndex]);
            seedIndex++;
            next = t + 0.3f;
        }

        static void Inspect(AutoPilot pilot, int seed)
        {
            RoadNetwork network = Game.terrain.roadMap;
            string label = $"mapa={pilot.mapNumber} semente={seed} ";
            pilot.Note(label + $"geracao={Game.terrain.lastGenerationMilliseconds}ms linhas={(network != null ? network.lines.Count : 0)} metros={(network != null ? network.totalLength : 0f):0} cavernas={Game.terrain.caves.Count} caixas={Game.pois.crateSpots.Count}");
            if (network == null || network.lines.Count == 0)
            {
                Expect(pilot, false, label + "sem rede de estradas");
                return;
            }
            IReadOnlyList<PoiSite> sites = Game.pois.siteList;
            var reached = new HashSet<int>();
            for (int i = 0; i < network.lines.Count; i++)
            {
                if (network.lines[i].startSite >= 0) reached.Add(network.lines[i].startSite);
                if (network.lines[i].endSite >= 0) reached.Add(network.lines[i].endSite);
            }
            var missing = new StringBuilder();
            for (int i = 0; i < sites.Count; i++)
            {
                PoiKind kind = sites[i].info.kind;
                if ((kind == PoiKind.Town || kind == PoiKind.Village || kind == PoiKind.Military || kind == PoiKind.Trader) && !reached.Contains(i)) missing.Append(' ').Append(sites[i].info.name);
            }
            Expect(pilot, missing.Length == 0, label + "cidade, vilas, bases e posto ligados:" + (missing.Length == 0 ? " todos" : missing.ToString()));
            int blocked = 0;
            int gaps = 0;
            int bumps = 0;
            int samples = 0;
            float worst = 0f;
            var where = new StringBuilder();
            const int mask = Layers.worldMask | Layers.defaultMask | 1 << Layers.pane;
            for (int i = 0; i < network.lines.Count; i++)
            {
                RoadLine line = network.lines[i];
                if (line.site >= 0 && sites[line.site].info.kind == PoiKind.Town) continue;
                float previous = float.NaN;
                for (float s = 1f; s < line.length - 1f; s += 1f)
                {
                    Vector2 center = line.PointAt(s, out Vector2 tangent);
                    float half = Mathf.Min(1.5f, line.WidthAt(s) * 0.5f - 0.4f);
                    samples++;
                    float ground = Game.terrain.GetHeight(center.x, center.y);
                    if (!Physics.Raycast(new Vector3(center.x, ground + 1.2f, center.y), Vector3.down, out RaycastHit hit, 2.4f, mask, QueryTriggerInteraction.Ignore))
                    {
                        gaps++;
                        continue;
                    }
                    if (!float.IsNaN(previous))
                    {
                        float jump = Mathf.Abs(hit.point.y - previous);
                        worst = Mathf.Max(worst, jump);
                        if (jump > 0.62f) bumps++;
                    }
                    previous = hit.point.y;
                    Quaternion facing = Quaternion.LookRotation(new Vector3(tangent.x, 0f, tangent.y));
                    if (!Physics.CheckBox(new Vector3(center.x, hit.point.y + 1.35f, center.y), new Vector3(Mathf.Max(0.8f, half), 0.75f, 0.5f), facing, mask, QueryTriggerInteraction.Ignore)) continue;
                    blocked++;
                    if (where.Length < 700)
                    {
                        Collider[] found = Physics.OverlapBox(new Vector3(center.x, hit.point.y + 1.35f, center.y), new Vector3(Mathf.Max(0.8f, half), 0.75f, 0.5f), facing, mask, QueryTriggerInteraction.Ignore);
                        where.Append($" [{line.index}/{line.kind} {s:0}/{line.length:0} {center.x:0},{center.y:0} {(found.Length > 0 ? found[0].name + "<" + (found[0].transform.parent != null ? found[0].transform.parent.name : "-") : "?")}]");
                    }
                }
            }
            Expect(pilot, gaps == 0, label + $"piso em {samples} pontos, sem piso em {gaps}");
            Expect(pilot, bumps == 0, label + $"maior degrau em 1 m: {worst:0.00} m, acima de 0,62: {bumps}");
            Expect(pilot, blocked == 0, label + $"pontos com algo no caminho de um carro: {blocked}{where}");
            int plants = 0;
            foreach (ResourceNode node in Game.terrain.resourceNodes)
            {
                if (node != null && network.Near(node.transform.position.x, node.transform.position.z, 0.6f)) plants++;
            }
            Expect(pilot, plants == 0, label + $"arvores e pedras na pista: {plants}");
        }

        static void Add(string name, Vector3 eye, Vector3 target, float fov) => photos.Add(new Photo { name = name, eye = eye, target = target, fov = fov });

        static Vector3 On(Vector2 point, float height) => new Vector3(point.x, Game.terrain.GetHeight(point.x, point.y) + height, point.y);

        static void Photos(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t < 2f) return;
            if (pilot.worldGeneration >= 2 && pilot.Once("estradasPasseio")) pilot.StartCoroutine(Before(AutoPilot6VEIC.Stroll(pilot, player)));
            if (pilot.worldGeneration >= 2 && !first || t < next) return;
            if (pilot.Once("fotosInicio"))
            {
                player.vitals.godMode = true;
                RoadNetwork network = Game.terrain.roadMap;
                float radius = Game.terrain.islandRadius;
                Add("e00_topo", new Vector3(0f, radius * 2.3f, -1f), Vector3.zero, 52f);
                string folder = Argument("-shots");
                if (folder.Length > 0) System.IO.File.WriteAllBytes(folder + "/e01_mapa.png", WorldMapPainter.Paint(Game.terrain, 1024).EncodeToPNG());
                IReadOnlyList<PoiSite> sites = Game.pois.siteList;
                if (network == null)
                {
                    OldEnds(sites);
                    return;
                }
                int shown = 0;
                for (int i = 0; i < network.joints.Count && shown < 9; i++)
                {
                    RoadJoint joint = network.joints[i];
                    if (network.lines[joint.main].site >= 0) continue;
                    Vector2 direction = network.lines[joint.main].Direction(joint.along);
                    Vector2 side = new Vector2(direction.y, -direction.x) * joint.side;
                    Vector2 eye = joint.point + side * 17f + direction * 13f;
                    Add($"e1{shown}_encontro_{network.lines[joint.arm].kind}", On(eye, 13f), On(joint.point, 0.5f), 58f);
                    shown++;
                }
                shown = 0;
                for (int i = 0; i < network.lines.Count && shown < 14; i++)
                {
                    RoadLine line = network.lines[i];
                    if (line.site >= 0) continue;
                    float s = Mathf.Min(line.length * 0.5f, 60f);
                    Vector2 from = line.PointAt(s, out Vector2 tangent);
                    Vector2 to = line.PointAt(Mathf.Min(line.length, s + 22f), out _);
                    Add($"e2{shown:00}_motorista_{line.kind}", On(from + new Vector2(tangent.y, -tangent.x) * (line.width * 0.2f), 1.7f), On(to, 1.2f), 72f);
                    shown++;
                }
                shown = 0;
                for (int i = 0; i < network.caps.Count && shown < 6; i++)
                {
                    RoadCap cap = network.caps[i];
                    Vector2 side = new Vector2(cap.outward.y, -cap.outward.x);
                    Add($"e3{shown}_ponta", On(cap.point - cap.outward * 15f + side * 6f, 6f), On(cap.point, 0.8f), 62f);
                    shown++;
                }
                shown = 0;
                var arrivals = new int[32];
                for (int i = 0; i < network.lines.Count; i++)
                {
                    RoadLine line = network.lines[i];
                    if (line.site >= 0) continue;
                    for (int end = 0; end < 2; end++)
                    {
                        int site = end == 0 ? line.startSite : line.endSite;
                        if (site < 0 || ++arrivals[(int)sites[site].info.kind] > 2) continue;
                        float s = end == 0 ? Mathf.Min(line.length * 0.8f, line.startFlat + 22f) : line.length - Mathf.Min(line.length * 0.8f, line.endFlat + 22f);
                        Vector2 from = line.PointAt(s, out _);
                        Vector2 to = line.PointAt(end == 0 ? 0f : line.length, out _);
                        Add($"e4{shown:00}_chegada_{sites[site].info.kind}", On(from, 4f), On(to, 1.5f), 66f);
                        shown++;
                    }
                }
                for (int i = 0; i < sites.Count; i++)
                {
                    PoiKind kind = sites[i].info.kind;
                    if (kind != PoiKind.Town && kind != PoiKind.Village && kind != PoiKind.Military && kind != PoiKind.Trader && kind != PoiKind.GasStation && kind != PoiKind.DeadZone) continue;
                    Vector2 back = -sites[i].forward;
                    float reach = sites[i].info.radius;
                    Add($"e5{i:00}_{kind}", On(sites[i].center + (back + new Vector2(back.y, -back.x) * 0.5f).normalized * reach * 1.15f, reach * 0.85f), On(sites[i].center, 0f), 60f);
                }
                pilot.Note($"fotos={photos.Count}");
                return;
            }
            Take(pilot);
        }

        static void OldEnds(IReadOnlyList<PoiSite> sites)
        {
            int shown = 0;
            for (int i = 0; i < sites.Count; i++)
            {
                if (sites[i].info.kind != PoiKind.Town || sites[i].streets == null) continue;
                Vector2 forward = sites[i].forward;
                var right = new Vector2(forward.y, -forward.x);
                for (int k = 0; k < sites[i].streets.lines.Count && shown < 10; k++)
                {
                    StreetLine line = sites[i].streets.lines[k];
                    for (int end = line.gate >= 0 ? 1 : 0; end < 2; end++)
                    {
                        Vector2 local = end == 1 ? line.to : line.from;
                        Vector2 heading = end == 1 ? line.direction : -line.direction;
                        Vector2 point = sites[i].center + right * local.x + forward * local.y;
                        Vector2 outward = right * heading.x + forward * heading.y;
                        var side = new Vector2(outward.y, -outward.x);
                        Add($"e6{shown:00}_rua_fora", On(point + outward * 13f + side * 5f, 4.5f), On(point + outward * 2f, 0.3f), 64f);
                        Add($"e6{shown:00}_rua_dentro", On(point - outward * 9f - side * 1.5f, 3.4f), On(point + outward * 6f, 0.2f), 70f);
                        shown++;
                    }
                }
            }
        }

        static void Take(AutoPilot pilot)
        {
            if (photoIndex < photos.Count)
            {
                Photo photo = photos[photoIndex++];
                pilot.DroneShot(photo.name, photo.eye, photo.target, photo.fov, photo.eye.y > 400f ? 4000f : 1000f);
                return;
            }
            if (Game.terrain.roadMap != null && pilot.mapNumber != 2 && pilot.Once("fotosDeserto"))
            {
                photos.Clear();
                photoIndex = 0;
                Game.terrain.GenerateWorld(Game.data.Map(2), pilot.worldSeed + pilot.mapNumber, pilot.worldGeneration);
                RoadNetwork network = Game.terrain.roadMap;
                for (int i = 0; i < network.joints.Count && photos.Count < 24; i++)
                {
                    RoadJoint joint = network.joints[i];
                    if (network.lines[joint.main].site >= 0) continue;
                    Vector2 direction = network.lines[joint.main].Direction(joint.along);
                    Vector2 side = new Vector2(direction.y, -direction.x) * joint.side;
                    Add($"g{i:00}_deserto_alto", On(joint.point + side * 17f + direction * 13f, 13f), On(joint.point, 0.5f), 58f);
                    Add($"g{i:00}_deserto_carro", On(joint.point - side * 1.5f - direction * 17f, 2f), On(joint.point + side * 4f, 0.5f), 66f);
                }
                return;
            }
            pilot.Leave();
        }

        static void StationLoot(AutoPilot pilot, PlayerAgent player, float t)
        {
            GroundLoot loot = GroundLoot.instance;
            if (t < 2f || loot == null || !loot.isPopulated || !pilot.Once("delegaciaSaque")) return;
            IReadOnlyList<PoiLootRoom> rooms = Game.pois.lootRooms;
            var tags = new List<LootTag>();
            var tables = new List<string>();
            var text = new StringBuilder("comodos:");
            for (int i = 0; i < rooms.Count; i++)
            {
                PoiLootRoom room = rooms[i];
                if (room.outdoor || room.tag != LootTag.Police && room.tag != LootTag.Armory) continue;
                int spots = 0;
                int crates = 0;
                for (int k = 0; k < loot.serverSpots.Count; k++)
                {
                    if (!Inside(room, loot.serverSpots[k].position)) continue;
                    tags.Add(loot.serverSpots[k].tag);
                    spots++;
                }
                for (int k = 0; k < Game.pois.crateSpots.Count; k++)
                {
                    if (!Inside(room, Game.pois.crateSpots[k].position)) continue;
                    tables.Add(Game.pois.CrateTableId(Game.pois.crateSpots[k]));
                    crates++;
                }
                text.Append(' ').Append(room.tag).Append('(').Append(spots).Append(" chao, ").Append(crates).Append(" caixas)");
            }
            pilot.Note(text.ToString());
            pilot.Note("caixas: " + string.Join(", ", tables));
            const int visits = 600;
            int withGun = 0;
            int total = 0;
            var stacks = new List<ItemStack>();
            for (int v = 0; v < visits; v++)
            {
                int guns = 0;
                for (int i = 0; i < tags.Count; i++)
                {
                    if (Random.value < loot.fillChance) guns += Guns(loot.TableFor(tags[i]), stacks);
                }
                for (int i = 0; i < tables.Count; i++) guns += Guns(Game.data.FindLoot(tables[i]), stacks);
                total += guns;
                if (guns > 0) withGun++;
            }
            pilot.Note($"armas por visita={(float)total / visits:0.00} visitas com arma={withGun * 100f / visits:0}%");
            pilot.Leave();
        }

        static bool Inside(PoiLootRoom room, Vector3 point)
        {
            Vector3 local = Quaternion.Euler(0f, -room.yaw, 0f) * (point - room.center);
            return Mathf.Abs(local.x) < room.half.x + 0.2f && Mathf.Abs(local.z) < room.half.y + 0.2f && Mathf.Abs(local.y) < 2.5f;
        }

        static int Guns(LootTable table, List<ItemStack> stacks)
        {
            if (table == null) return 0;
            stacks.Clear();
            table.Roll(stacks, 0f);
            int guns = 0;
            for (int i = 0; i < stacks.Count; i++)
            {
                ItemDefinition item = stacks[i].definition;
                if (item != null && item.weapon != null && item.weapon.isGun) guns++;
            }
            return guns;
        }

        static void StationPhotos(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t < 2f) return;
            if (pilot.Once("delegaciaInicio"))
            {
                player.vitals.godMode = true;
                int index = 0;
                IReadOnlyList<PoiLootRoom> rooms = Game.pois.lootRooms;
                for (int i = 0; i < rooms.Count; i++)
                {
                    if (rooms[i].outdoor || rooms[i].tag != LootTag.Police && rooms[i].tag != LootTag.Armory) continue;
                    Quaternion turn = Quaternion.Euler(0f, rooms[i].yaw, 0f);
                    Vector2 half = rooms[i].half;
                    for (int k = 0; k < 2; k++)
                    {
                        float side = k == 0 ? 1f : -1f;
                        Vector3 corner = rooms[i].center + turn * new Vector3(side * (half.x - 0.4f), 1.75f, side * (half.y - 0.4f));
                        Vector3 other = rooms[i].center + turn * new Vector3(-side * half.x * 0.6f, 0.9f, -side * half.y * 0.6f);
                        Add($"d1{index:00}_{rooms[i].tag}_{k}", corner, other, 82f);
                    }
                    if (index == 0)
                    {
                        for (int k = 0; k < 8; k++)
                        {
                            Vector3 around = Quaternion.Euler(0f, rooms[i].yaw + k * 45f, 0f) * Vector3.forward * 24f;
                            Vector3 eye = rooms[i].center + around;
                            eye.y = Game.terrain.GetHeight(eye.x, eye.z) + (k % 2 == 0 ? 3f : 11f);
                            Add($"d0{k}_fora", eye, rooms[i].center + Vector3.up * 1.6f, 60f);
                        }
                    }
                    index++;
                }
                pilot.Note($"comodos de policia={index} fotos={photos.Count}");
                return;
            }
            Take(pilot);
        }
    }
}
