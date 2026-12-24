using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot71NATUREZA
    {
        struct Spot
        {
            public string name;
            public Vector3 place;
            public float gap;
            public float size;
        }

        sealed class Tally
        {
            public SeatKind kind;
            public int count;
            public int loose;
            public int wide;
            public int huge;
            public float buried;
            public Spot worst;
        }

        sealed class Shape
        {
            public ScatterSeat seat;
            public Vector3[] samples;
            public Vector3 top;
        }

        const int auditSectors = 12;
        const float looseGap = 0.03f;
        const float wideGap = 0.1f;
        const float hugeGap = 0.25f;

        static readonly Dictionary<Mesh, Shape> shapes = new Dictionary<Mesh, Shape>();
        static readonly SortedDictionary<string, Tally> tallies = new SortedDictionary<string, Tally>(System.StringComparer.Ordinal);
        static readonly List<Spot> spots = new List<Spot>();
        static readonly float[] rims = new float[auditSectors];
        static readonly float[] gaps = new float[auditSectors];
        internal static int settled;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            shapes.Clear();
            tallies.Clear();
            spots.Clear();
            settled = 17;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("natMede", (pilot, player, t) => Begin(pilot, player, null));
            AutoPilot.ShareMode("natMede");
            AutoPilot.RegisterMode("natFotos", (pilot, player, t) => Begin(pilot, player, Photos));
            AutoPilot.RegisterMode("natTroncos", (pilot, player, t) => Begin(pilot, player, Trunks));
            AutoPilot.RegisterMode("natTudo", (pilot, player, t) => Begin(pilot, player, Everything));
            AutoPilot.RegisterMode("natPasseio", (pilot, player, t) => Begin(pilot, player, Walk));
            AutoPilot.RegisterMode("natNeve", (pilot, player, t) => Begin(pilot, player, Snow));
        }

        static string Option(string flag)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : null;
        }

        static void Begin(AutoPilot pilot, PlayerAgent player, System.Func<AutoPilot, PlayerAgent, TerrainGenerator, IEnumerator> photos)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated || !pilot.Once("natureza")) return;
            pilot.StartCoroutine(Run(pilot, player, terrain, photos));
        }

        static IEnumerator Run(AutoPilot pilot, PlayerAgent player, TerrainGenerator terrain, System.Func<AutoPilot, PlayerAgent, TerrainGenerator, IEnumerator> photos)
        {
            if (player.IsServer)
            {
                player.vitals.godMode = true;
                AutoPilot5ST.FreezeEnemies();
            }
            yield return new WaitForSeconds(1f);
            if (photos == null || photos == Photos) Audit(pilot, terrain);
            if (photos != null) yield return photos(pilot, player, terrain);
            pilot.Note("resultado natureza terminado");
            if (photos != null) pilot.Leave();
        }

        static IEnumerator Everything(AutoPilot pilot, PlayerAgent player, TerrainGenerator terrain)
        {
            Audit(pilot, terrain);
            yield return Walk(pilot, player, terrain);
            yield return Trunks(pilot, player, terrain);
            if (terrain.biome != Biome.Island) yield return Snow(pilot, player, terrain);
        }

        static Shape ShapeOf(Mesh mesh)
        {
            if (shapes.TryGetValue(mesh, out Shape shape)) return shape;
            shape = new Shape { seat = ScatterSeat.Of(mesh, null) };
            shapes[mesh] = shape;
            if (shape.seat == null) return shape;
            Bounds bounds = mesh.bounds;
            shape.top = new Vector3(bounds.center.x, bounds.max.y, bounds.center.z);
            var samples = new List<Vector3>();
            if (shape.seat.kind == SeatKind.Stems && bounds.min.y < -0.12f) samples.Add(new Vector3(0f, 0.02f, 0f));
            else if (shape.seat.kind == SeatKind.Stems) samples.AddRange(ScatterSeat.Feet(mesh.vertices, mesh.triangles).FindAll(foot => foot.y < bounds.min.y + bounds.size.y * 0.3f));
            else ScatterSeat.Sample(mesh.vertices, mesh.triangles, shape.seat.kind == SeatKind.Rooted ? 0.08f : bounds.min.y + bounds.size.y * 0.45f, samples);
            shape.samples = samples.ToArray();
            return shape;
        }

        static float Ground(TerrainGenerator terrain, Vector3 point)
        {
            float floor = terrain.GetHeight(point.x, point.z);
            float surface = terrain.SurfaceHeight(point.x, point.z);
            return Mathf.Abs(point.y - surface) < Mathf.Abs(point.y - floor) ? surface : floor;
        }

        internal static float GapOf(TerrainGenerator terrain, MeshFilter filter)
        {
            Shape shape = ShapeOf(filter.sharedMesh);
            return shape.seat == null || shape.samples.Length == 0 ? 0f : Gap(terrain, shape, filter.transform.localToWorldMatrix);
        }

        static float Gap(TerrainGenerator terrain, Shape shape, Matrix4x4 place)
        {
            float worst = float.MinValue;
            if (shape.seat.kind == SeatKind.Stems)
            {
                for (int i = 0; i < shape.samples.Length; i++)
                {
                    Vector3 foot = place.MultiplyPoint3x4(shape.samples[i]);
                    worst = Mathf.Max(worst, foot.y - Ground(terrain, foot));
                }
                return worst;
            }
            for (int k = 0; k < auditSectors; k++)
            {
                rims[k] = 0f;
                gaps[k] = float.MaxValue;
            }
            for (int i = 0; i < shape.samples.Length; i++)
            {
                int sector = ScatterSeat.Sector(shape.samples[i], auditSectors);
                rims[sector] = Mathf.Max(rims[sector], new Vector2(shape.samples[i].x, shape.samples[i].z).magnitude);
            }
            for (int i = 0; i < shape.samples.Length; i++)
            {
                int sector = ScatterSeat.Sector(shape.samples[i], auditSectors);
                if (new Vector2(shape.samples[i].x, shape.samples[i].z).magnitude < rims[sector] * 0.55f) continue;
                Vector3 point = place.MultiplyPoint3x4(shape.samples[i]);
                gaps[sector] = Mathf.Min(gaps[sector], point.y - Ground(terrain, point));
            }
            for (int k = 0; k < auditSectors; k++)
            {
                if (gaps[k] < 1000f) worst = Mathf.Max(worst, gaps[k]);
            }
            return worst;
        }

        static void Weigh(TerrainGenerator terrain, string name, Mesh mesh, Matrix4x4 place)
        {
            for (int i = 0; i < 16; i++) settled = WorldNoise.Combine(settled, Mathf.RoundToInt(place[i] * 1000f));
            Shape shape = ShapeOf(mesh);
            if (shape.seat == null || shape.samples.Length == 0) return;
            float gap = Gap(terrain, shape, place);
            var spot = new Vector3(place.m03, place.m13, place.m23);
            if (!tallies.TryGetValue(name, out Tally tally)) tallies[name] = tally = new Tally { kind = shape.seat.kind, worst = new Spot { gap = float.MinValue } };
            tally.count++;
            if (gap > looseGap) tally.loose++;
            if (gap > wideGap) tally.wide++;
            if (gap > hugeGap) tally.huge++;
            Vector3 top = place.MultiplyPoint3x4(shape.top);
            float tall = shape.top.y * place.lossyScale.y;
            tally.buried += Mathf.Clamp01(1f - (top.y - Ground(terrain, new Vector3(top.x, spot.y, top.z))) / Mathf.Max(0.05f, tall));
            var found = new Spot { name = name, place = new Vector3(spot.x, terrain.GetHeight(spot.x, spot.z), spot.z), gap = gap, size = Mathf.Max(tall, shape.seat.reach * place.lossyScale.x * 2f) };
            if (gap > tally.worst.gap) tally.worst = found;
        }

        internal static void Audit(AutoPilot pilot, TerrainGenerator terrain)
        {
            terrain.EachDecor((mesh, place) => Weigh(terrain, mesh.name, mesh, place));
            for (int i = 0; i < terrain.propsRoot.childCount; i++)
            {
                Transform prop = terrain.propsRoot.GetChild(i);
                if (prop.name == "Decoracao" || !prop.TryGetComponent(out MeshFilter filter) || filter.sharedMesh == null) continue;
                Weigh(terrain, prop.name, filter.sharedMesh, prop.localToWorldMatrix);
            }
            foreach (ResourceNode node in terrain.resourceNodes)
            {
                if (node == null || node.transform.parent == terrain.propsRoot || !node.TryGetComponent(out MeshFilter filter) || filter.sharedMesh == null) continue;
                Weigh(terrain, "caverna " + node.name, filter.sharedMesh, node.transform.localToWorldMatrix);
            }
            int total = 0;
            int loose = 0;
            int wide = 0;
            int huge = 0;
            var text = new StringBuilder();
            foreach (KeyValuePair<string, Tally> pair in tallies)
            {
                Tally tally = pair.Value;
                total += tally.count;
                loose += tally.loose;
                wide += tally.wide;
                huge += tally.huge;
                spots.Add(tally.worst);
                text.Append($"\n{pair.Key,-34} {tally.kind,-7} {tally.count,6} solto>3cm {tally.loose * 100f / tally.count,5:0.0}% >10cm {tally.wide * 100f / tally.count,5:0.0}% >25cm {tally.huge * 100f / tally.count,5:0.0}% pior {tally.worst.gap,6:0.00} enterrado {tally.buried * 100f / tally.count,4:0}% em {tally.worst.place.x:0.0};{tally.worst.place.z:0.0}");
            }
            pilot.Note($"natureza mapa {pilot.mapNumber}: {total} plantas e pedras, soltas mais de 3 cm {loose}, 10 cm {wide}, 25 cm {huge}, soma {terrain.scatterChecksum:X8}, assentamento {settled:X8}, dispersão {terrain.scatterMilliseconds} ms{text}");
        }

        static void Noon()
        {
            if (Game.world == null) return;
            Game.world.SkipToDay();
            Game.world.cycleAnchor.Value -= Game.world.dayLength.Value * 0.42f;
        }

        static Vector3 Downhill(TerrainGenerator terrain, Vector3 place)
        {
            Vector3 normal = terrain.GetNormal(place.x + 0.01f, place.z + 0.01f);
            var way = new Vector3(normal.x, 0f, normal.z);
            return way.sqrMagnitude > 0.0004f ? way.normalized : Vector3.right;
        }

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent player, TerrainGenerator terrain)
        {
            string list = Option("-natPontos");
            string file = list != null ? list + pilot.mapNumber + ".txt" : null;
            if (file != null && File.Exists(file))
            {
                spots.Clear();
                foreach (string line in File.ReadAllLines(file))
                {
                    string[] parts = line.Split(';');
                    if (parts.Length < 4) continue;
                    var culture = System.Globalization.CultureInfo.InvariantCulture;
                    float x = float.Parse(parts[1], culture);
                    float z = float.Parse(parts[2], culture);
                    spots.Add(new Spot { name = parts[0], place = new Vector3(x, terrain.GetHeight(x, z), z), size = float.Parse(parts[3], culture) });
                }
            }
            else
            {
                spots.RemoveAll(spot => spot.gap < looseGap);
                spots.Sort((a, b) => b.gap.CompareTo(a.gap));
                if (file != null)
                {
                    var lines = new List<string>();
                    foreach (Spot spot in spots) lines.Add(System.FormattableString.Invariant($"{spot.name};{spot.place.x:0.00};{spot.place.z:0.00};{spot.size:0.00}"));
                    File.WriteAllLines(file, lines);
                }
            }
            Noon();
            for (int i = 0; i < spots.Count; i++)
            {
                Spot spot = spots[i];
                Vector3 way = Quaternion.Euler(0f, 38f, 0f) * Downhill(terrain, spot.place);
                float away = Mathf.Clamp(spot.size * 1.3f + 1.2f, 2f, 11f);
                Vector3 eye = spot.place + way * away;
                eye.y = terrain.GetHeight(eye.x, eye.z) + 1.65f;
                player.ServerTeleport(eye + way * 3f + Vector3.up * 0.3f, 0f);
                yield return new WaitForSeconds(i == 0 ? 3f : 1.1f);
                pilot.DroneShot($"n{i:00}_{spot.name.Replace(' ', '_')}", eye, spot.place + Vector3.up * Mathf.Min(0.6f, spot.size * 0.2f), 55f, 900f);
            }
        }
    }
}
