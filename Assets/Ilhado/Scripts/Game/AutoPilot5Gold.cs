using System.Collections.Generic;
using System.IO;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot5Gold
    {
        static readonly List<Vector2Int> queue = new List<Vector2Int>();
        static readonly StringBuilder report = new StringBuilder();
        static int index;
        static float next;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            queue.Clear();
            report.Clear();
            index = 0;
            next = 0f;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-gold") >= 0)
            {
                PoiBuild.recordAll = true;
                Deadzone.guestsAllowed = false;
            }
            AutoPilot.RegisterMode("gold", Run);
        }

        static void Run(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t < 1f) return;
            if (pilot.Once("goldSetup"))
            {
                queue.Clear();
                report.Clear();
                foreach (int map in Numbers("-checkMaps", pilot.mapNumber))
                {
                    foreach (int seed in Numbers("-checkSeeds", pilot.worldSeed)) queue.Add(new Vector2Int(map, seed));
                }
                index = 0;
                next = t;
            }
            if (index >= queue.Count)
            {
                if (pilot.Once("goldWrite")) File.WriteAllText(Path.Combine(pilot.shotFolder, "gold.txt"), report.ToString());
                pilot.Leave();
                return;
            }
            if (t < next) return;
            Vector2Int run = queue[index];
            bool loaded = Game.terrain.map == Game.data.Map(run.x) && Game.terrain.seed == run.y;
            if (!loaded && pilot.Once("goldGenerate" + index))
            {
                Game.terrain.GenerateWorld(Game.data.Map(run.x), run.y, pilot.worldGeneration);
                next = t + 1.5f;
                return;
            }
            index++;
            next = t + 0.3f;
            string line = $"mapa={run.x} semente={run.y} " + Describe();
            report.AppendLine(line);
            pilot.Note("OURO " + line);
        }

        public static string Describe()
        {
            PoiGenerator pois = Game.pois;
            ulong ground = Start();
            for (float z = -700f; z <= 700f; z += 7f)
            {
                for (float x = -700f; x <= 700f; x += 7f) ground = Add(ground, Game.terrain.GetHeight(x, z));
            }
            ulong places = Start();
            foreach (PoiInfo info in pois.pois) places = Add(Add(Add(places, info.position), (int)info.kind), info.radius);
            ulong doors = Start();
            foreach (PoiDoorway door in pois.doorways) doors = Add(Add(Add(Add(doors, door.id), door.position), door.width), door.height);
            ulong rooms = Start();
            foreach (PoiLootRoom room in pois.lootRooms) rooms = Add(Add(Add(rooms, room.center), room.half.x), room.half.y);
            ulong crates = Start();
            foreach (PoiCrateSpot crate in pois.crateSpots) crates = Add(Add(crates, crate.position), crate.yaw);
            ulong shells = Start();
            int shellCount = 0;
            foreach (PoiRecord record in pois.buildRecords)
            {
                shellCount += record.shells.Count;
                foreach (PoiShellRecord shell in record.shells) shells = Add(Add(Add(Add(shells, shell.center), shell.half.x), shell.half.y), shell.top);
            }
            var nodes = new List<ResourceNode>(Object.FindObjectsByType<ResourceNode>(FindObjectsInactive.Include));
            nodes.Sort((a, b) => a.nodeId.CompareTo(b.nodeId));
            ulong plants = Start();
            foreach (ResourceNode node in nodes) plants = Add(Add(Add(plants, node.nodeId), (int)node.kind), node.transform.position);
            return $"terreno={ground:x16} locais={places:x16}/{pois.pois.Count} portas={doors:x16}/{pois.doorways.Count} comodos={rooms:x16}/{pois.lootRooms.Count} caixas={crates:x16}/{pois.crateSpots.Count} predios={shells:x16}/{shellCount} natureza={plants:x16}/{nodes.Count}";
        }

        static ulong Start() => 14695981039346656037UL;

        static ulong Add(ulong hash, int value)
        {
            for (int i = 0; i < 4; i++)
            {
                hash ^= (byte)(value >> (i * 8));
                hash *= 1099511628211UL;
            }
            return hash;
        }

        static ulong Add(ulong hash, float value) => Add(hash, Mathf.RoundToInt(value * 20f));

        static ulong Add(ulong hash, Vector3 value) => Add(Add(Add(hash, value.x), value.y), value.z);

        static List<int> Numbers(string key, int fallback)
        {
            var result = new List<int>();
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, key);
            if (at >= 0 && at + 1 < args.Length)
            {
                foreach (string part in args[at + 1].Split(','))
                {
                    if (int.TryParse(part, out int value)) result.Add(value);
                }
            }
            if (result.Count == 0) result.Add(fallback);
            return result;
        }
    }
}
