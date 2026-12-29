using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot80CARGA
    {
        [StructLayout(LayoutKind.Explicit)]
        struct Bits
        {
            [FieldOffset(0)] public float number;
            [FieldOffset(0)] public int whole;
        }

        static bool running;

        public static void Register()
        {
            running = false;
            AutoPilot.RegisterMode("cargaIgual", (pilot, player, t) => Start(pilot, t, Worlds(pilot)));
            AutoPilot.RegisterMode("cargaMarca", (pilot, player, t) => Start(pilot, t, Single(pilot)));
            AutoPilot.ShareMode("cargaMarca");
            RegisterMore();
        }

        static partial void RegisterMore();

        static void Start(AutoPilot pilot, float t, IEnumerator script)
        {
            if (t < 1.5f || running) return;
            running = true;
            pilot.Once("timeout");
            pilot.StartCoroutine(script);
        }

        static bool Has(string flag) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), flag) >= 0;

        static string Text(string flag, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static List<int> Numbers(string flag, string fallback)
        {
            var result = new List<int>();
            foreach (string part in Text(flag, fallback).Split(',')) if (int.TryParse(part, out int value)) result.Add(value);
            return result;
        }

        static void Tell(AutoPilot pilot, string text)
        {
            pilot.Note(text);
            File.AppendAllText(Path.Combine(pilot.shotFolder, Game.isServer ? "marcas.txt" : "marcas_cliente.txt"), text + "\n");
        }

        static IEnumerator Single(AutoPilot pilot)
        {
            StringBuilder dump = Has("-detalhe") ? new StringBuilder() : null;
            Tell(pilot, "MARCA mapa=" + Game.world.mapIndex.Value + " semente=" + Game.world.seed.Value + " geracao=" + Game.world.worldGeneration.Value + " zona=" + Game.world.deadzoneSlot.Value + " anexos=" + Game.world.deadzoneAnnexes.Value + " " + Print(dump));
            if (dump != null) File.WriteAllText(Path.Combine(pilot.shotFolder, Game.isServer ? "cena.txt" : "cena_cliente.txt"), dump.ToString());
            pilot.Note("MEMORIA C# em uso " + System.GC.GetTotalMemory(true) / 1048576 + " MB, nativa " + UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / 1048576 + " MB");
            if (!Game.isServer) yield break;
            for (float until = Time.realtimeSinceStartup + 70f; Time.realtimeSinceStartup < until && Has("-comVisita");) yield return null;
            pilot.Leave();
        }

        static IEnumerator Worlds(AutoPilot pilot)
        {
            WorldState world = Game.world;
            Game.localPlayer.vitals.godMode = true;
            foreach (int map in Numbers("-checkMaps", "0,1,2"))
            {
                foreach (int age in Numbers("-checkGens", "1,2,3"))
                {
                    foreach (int seed in Numbers("-checkSeeds", "7,42"))
                    {
                        foreach (bool menu in new[] { false, true })
                        {
                            if (menu && (!Has("-checkMenu") || map != 0)) continue;
                            Game.terrain.guestChooser = menu ? null : spots => PoiDeadZone.FreeSlot(spots, null);
                            Game.terrain.annexChooser = menu ? null : spots => PoiDeadZone.FreeAnnexes(spots, null);
                            if (menu) Game.world = null;
                            long clock = System.Diagnostics.Stopwatch.GetTimestamp();
                            yield return Generate(Game.data.Map(map), seed, age);
                            float spent = (System.Diagnostics.Stopwatch.GetTimestamp() - clock) * 1000f / System.Diagnostics.Stopwatch.Frequency;
                            Game.world = world;
                            yield return null;
                            yield return null;
                            string label = "mapa=" + map + " geracao=" + age + " semente=" + seed + (menu ? " menu" : string.Empty);
                            StringBuilder dump = Has("-detalhe") ? new StringBuilder() : null;
                            Tell(pilot, "MUNDO " + label + " " + Print(dump));
                            pilot.Note("tempo " + label + " " + spent.ToString("0") + " ms");
                            if (dump != null) File.WriteAllText(Path.Combine(pilot.shotFolder, label.Replace(' ', '_').Replace('=', '-') + ".txt"), dump.ToString());
                        }
                    }
                }
            }
            pilot.Leave();
        }

        static ulong Fresh() => 14695981039346656037UL;

        static ulong Add(ulong hash, int value)
        {
            unchecked
            {
                hash = (hash ^ (uint)value) * 1099511628211UL;
                return hash ^ hash >> 29;
            }
        }

        static ulong Add(ulong hash, float value) => Add(hash, new Bits { number = value + 0f }.whole);

        static ulong Add(ulong hash, Vector2 value) => Add(Add(hash, value.x), value.y);

        static ulong Add(ulong hash, Vector3 value) => Add(Add(Add(hash, value.x), value.y), value.z);

        static ulong Add(ulong hash, Quaternion value) => Add(Add(Add(Add(hash, value.x), value.y), value.z), value.w);

        static ulong Add(ulong hash, bool value) => Add(hash, value ? 1 : 0);

        static ulong Add(ulong hash, string value) => Add(hash, value == null ? 0 : WorldNoise.StableHash(value));

        static string Print(StringBuilder dump)
        {
            TerrainGenerator terrain = Game.terrain;
            PoiGenerator pois = Game.pois;
            float half = terrain.mapWorldSize * 0.5f;
            ulong ground = Fresh();
            ulong skin = Fresh();
            for (float z = -half; z <= half; z += 2.5f)
            {
                for (float x = -half; x <= half; x += 2.5f)
                {
                    ground = Add(Add(ground, terrain.GetHeight(x, z)), terrain.SurfaceHeight(x, z));
                    skin = Add(Add(skin, terrain.TrySwatchAt(x + 1f, z + 0.5f, out Swatch swatch) ? (int)swatch : -1), (int)terrain.PaintAt(x + 1f, z + 0.5f));
                    skin = Add(Add(skin, terrain.TryGroundColorAt(x, z, out Color color) ? color.r * 3f + color.g * 5f + color.b * 7f : -1f), terrain.ForestAt(x, z));
                }
            }
            ulong blocks = Fresh();
            var near = new List<Obstacle>();
            for (float z = -half; z <= half; z += 24f)
            {
                for (float x = -half; x <= half; x += 24f)
                {
                    terrain.QueryObstacles(new Vector3(x, 0f, z), 14f, near);
                    foreach (Obstacle one in near) blocks = Add(Add(blocks, one.position), one.radius);
                }
            }
            ulong places = Fresh();
            foreach (PoiInfo info in pois.pois) places = Add(Add(Add(Add(Add(places, info.position), (int)info.kind), info.radius), info.index), info.name);
            foreach (PoiSite site in pois.siteList) places = Add(Add(Add(places, site.seed), site.yaw), site.level);
            foreach (RoadSegment road in terrain.roadSegments) places = Add(Add(Add(places, road.start), road.end), road.width);
            foreach (Vector2 clearing in terrain.buildingSites) places = Add(places, clearing);
            ulong doors = Fresh();
            foreach (PoiDoorway door in pois.doorways) doors = Add(Add(Add(Add(Add(doors, door.id), door.position), door.rotation), door.width), door.height);
            foreach (PoiDoorLeaf leaf in pois.leaves) doors = Add(Add(Add(Add(doors, leaf.doorway), leaf.hinge), leaf.along), leaf.width);
            ulong loot = Fresh();
            foreach (PoiLootRoom room in pois.lootRooms) loot = Add(Add(Add(Add(loot, room.center), room.half), room.yaw), (int)room.tag * 100 + room.spots);
            foreach (PoiLootTop top in pois.lootTops) loot = Add(Add(Add(loot, top.center), top.half), top.yaw);
            foreach (Vector3 door in pois.lootDoors) loot = Add(loot, door);
            foreach (Vector3 art in pois.wallArt) loot = Add(loot, art);
            ulong crates = Fresh();
            foreach (PoiCrateSpot crate in pois.crateSpots) crates = Add(Add(Add(Add(crates, crate.position), crate.yaw), crate.table), crate.military);
            foreach (PoiCrateSpot crate in pois.removedCrates) crates = Add(crates, crate.position);
            ulong extras = Fresh();
            foreach (VehicleSpot spot in pois.vehicleSpots) extras = Add(Add(Add(Add(Add(extras, spot.position), spot.rotation), spot.kind), spot.key), spot.seed);
            foreach (Vector3 pump in pois.fuelPumps) extras = Add(extras, pump);
            foreach (PoiMapMark mark in pois.mapMarks) extras = Add(Add(Add(extras, mark.center), mark.halfSize), mark.yaw);
            foreach (Vector3 spawn in pois.spawnPoints) extras = Add(extras, spawn);
            extras = Add(Add(Add(extras, terrain.scatterChecksum), terrain.scatterInstanceCount), terrain.scatterDecorVertices);
            var text = new StringBuilder();
            text.Append($"chao={ground:x16} pele={skin:x16} obstaculos={blocks:x16}/{terrain.obstacleCount} lugares={places:x16}/{pois.pois.Count} portas={doors:x16}/{pois.doorways.Count} saque={loot:x16}/{pois.lootRooms.Count} caixas={crates:x16}/{pois.crateSpots.Count} extras={extras:x16} plantas={terrain.scatterChecksum:x8}/{terrain.resourceNodes.Count}");
            int count = 0;
            ulong solid = Branch(terrain.transform, dump, ref count);
            text.Append($" cena={solid:x16}/{count}");
            count = 0;
            ulong built = Branch(pois.transform, dump, ref count);
            text.Append($" predios={built:x16}/{count}");
            return text.ToString();
        }

        static ulong Branch(Transform root, StringBuilder dump, ref int count)
        {
            ulong total = Fresh();
            for (int i = 0; i < root.childCount; i++)
            {
                Transform child = root.GetChild(i);
                if (!child.gameObject.activeSelf || child.GetComponent<NetworkObject>() != null || child.GetComponentInChildren<WaterSystem>() != null) continue;
                int before = count;
                ulong own = Walk(child, Fresh(), ref count, dump, 0);
                dump?.AppendLine($"== {child.name} {own:x16} {count - before}");
                total = Add(Add(total, (int)own), (int)(own >> 32));
            }
            return total;
        }

        static ulong Walk(Transform at, ulong hash, ref int count, StringBuilder dump, int depth)
        {
            count++;
            ulong own = Add(Add(Add(Add(Add(Fresh(), at.name), at.localPosition), at.name == "Dobradica" ? Quaternion.identity : at.localRotation), at.localScale), at.gameObject.layer * 2 + (at.gameObject.activeSelf ? 1 : 0));
            if (at.TryGetComponent(out MeshFilter filter) && filter.sharedMesh != null) own = Add(own, Shape(filter.sharedMesh));
            if (at.TryGetComponent(out Renderer renderer)) own = Add(Add(own, renderer.sharedMaterial != null ? renderer.sharedMaterial.name : null), (int)renderer.shadowCastingMode);
            foreach (Collider collider in at.GetComponents<Collider>())
            {
                own = Add(Add(own, collider.GetType().Name), collider.isTrigger);
                if (collider is MeshCollider mesh && mesh.sharedMesh != null) own = Add(own, Shape(mesh.sharedMesh));
                else if (collider is BoxCollider box) own = Add(Add(own, box.center), box.size);
                else if (collider is CapsuleCollider capsule) own = Add(Add(Add(own, capsule.center), capsule.radius), capsule.height);
                else if (collider is SphereCollider sphere) own = Add(Add(own, sphere.center), sphere.radius);
            }
            if (at.TryGetComponent(out LODGroup group)) own = Add(Add(own, group.size), group.lodCount);
            if (at.TryGetComponent(out ResourceNode node)) own = Add(own, node.nodeId);
            if (at.TryGetComponent(out Light light)) own = Add(Add(own, light.range), light.intensity > 0f);
            dump?.AppendLine(new string(' ', depth) + at.name + " " + own.ToString("x16") + (at.name == "Dobradica" ? " " + at.localEulerAngles.ToString("0.00") : string.Empty));
            hash = Add(Add(hash, (int)own), (int)(own >> 32));
            for (int i = 0; i < at.childCount; i++) hash = Walk(at.GetChild(i), hash, ref count, dump, depth + 1);
            return Add(hash, at.childCount);
        }

        static ulong Add(ulong hash, ulong value) => Add(Add(hash, (int)value), (int)(value >> 32));

        static ulong Shape(Mesh mesh)
        {
            ulong hash = Add(Add(Add(Add(Fresh(), mesh.name), mesh.vertexCount), mesh.bounds.center), mesh.bounds.extents);
            for (int i = 0; i < mesh.subMeshCount; i++) hash = Add(hash, (int)mesh.GetIndexCount(i));
            if (!mesh.isReadable) return hash;
            Vector3[] points = mesh.vertices;
            Vector2[] paints = mesh.uv;
            foreach (int index in mesh.triangles)
            {
                hash = Add(hash, points[index]);
                if (index < paints.Length) hash = Add(hash, paints[index]);
            }
            return hash;
        }
    }
}
