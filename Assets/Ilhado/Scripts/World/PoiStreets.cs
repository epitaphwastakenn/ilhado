using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum VillageShape : byte
    {
        Bend,
        Tee,
        Cross,
        Ring,
        Fork,
        Square,
        Ladder,
        Crescent
    }

    public struct StreetLine
    {
        public Vector2 from;
        public Vector2 to;
        public float half;
        public float walk;
        public int gate;
        public bool paved;

        public float front => half + walk;
        public float length => Vector2.Distance(from, to);
        public Vector2 direction => (to - from).normalized;
        public Vector2 middle => (from + to) * 0.5f;
        public float yaw => Mathf.Atan2(to.x - from.x, to.y - from.y) * Mathf.Rad2Deg;

        public Vector2 Normal(int side)
        {
            Vector2 d = direction;
            return new Vector2(d.y, -d.x) * side;
        }

        public Vector3 Point(float along, float across, int side)
        {
            Vector2 p = from + direction * along + Normal(side) * across;
            return new Vector3(p.x, 0f, p.y);
        }

        public float FacingRoad(int side)
        {
            Vector2 n = Normal(side);
            return Mathf.Atan2(-n.x, -n.y) * Mathf.Rad2Deg;
        }

        public float Distance(Vector2 point)
        {
            Vector2 segment = to - from;
            float t = Mathf.Clamp01(Vector2.Dot(point - from, segment) / Mathf.Max(0.0001f, segment.sqrMagnitude));
            return Vector2.Distance(point, from + segment * t);
        }
    }

    public struct StreetCap
    {
        public Vector2 point;
        public Vector2 direction;
        public float half;
        public float walk;
        public float radius;
    }

    public sealed class StreetPlan
    {
        public string shape = string.Empty;
        public readonly List<StreetLine> lines = new List<StreetLine>();
        public readonly List<Vector2> gates = new List<Vector2>();
        public readonly List<StreetCap> caps = new List<StreetCap>();
        public Vector2 focus;
        public Vector2 focusHalf;
        public float focusYaw;
        public int plaza = -1;
        public float plazaZ;
        public float rowA;
        public float rowB;
        public int gasEnd = -1;

        public bool hasFocus => focusHalf.x > 0f;

        public float Distance(Vector2 point)
        {
            float best = float.MaxValue;
            for (int i = 0; i < lines.Count; i++) best = Mathf.Min(best, lines[i].Distance(point) - lines[i].half);
            return best;
        }

        public void Add(Vector2 from, Vector2 to, float half, float walk) => lines.Add(new StreetLine { from = from, to = to, half = half, walk = walk, gate = -1 });

        public void AddExit(Vector2 from, Vector2 gate, float half, float walk)
        {
            lines.Add(new StreetLine { from = from, to = gate, half = half, walk = walk, gate = gates.Count });
            gates.Add(gate);
        }
    }

    public struct StreetProp
    {
        public int poi;
        public string kind;
        public Vector3 position;
        public Vector3 forward;
        public Vector2 half;
    }

    [NoAutoStaticsCleanup]
    public static class PoiStreets
    {
        public const float lane = 2.5f;
        public const float verge = 0.9f;
        public const int shapeCount = 8;
        static readonly List<StreetProp> props = new List<StreetProp>();

        public static IReadOnlyList<StreetProp> audit => props;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetAudit() => props.Clear();

        static float Range(System.Random random, float min, float max) => min + (float)random.NextDouble() * (max - min);

        static int Sign(System.Random random) => random.Next(2) == 0 ? -1 : 1;

        static Vector2 Ray(float degrees) => new Vector2(Mathf.Sin(degrees * Mathf.Deg2Rad), Mathf.Cos(degrees * Mathf.Deg2Rad));

        static Vector2 Rim(Vector2 from, Vector2 direction, float reach)
        {
            float b = Vector2.Dot(from, direction);
            float c = from.sqrMagnitude - reach * reach;
            return from + direction * (-b + Mathf.Sqrt(Mathf.Max(0f, b * b - c)));
        }

        public static StreetPlan Village(VillageShape shape, System.Random random, float radius)
        {
            var plan = new StreetPlan { shape = shape.ToString() };
            float reach = radius + 5f;
            Vector2 start = Ray(180f) * reach;
            switch (shape)
            {
                case VillageShape.Bend:
                    {
                        var pivot = new Vector2(Range(random, -7f, 7f), Range(random, -8f, 4f));
                        Vector2 exit = Rim(pivot, Ray(Sign(random) * Range(random, 60f, 100f)), reach);
                        Vector2 near = pivot + (start - pivot).normalized * 8f;
                        Vector2 far = pivot + (exit - pivot).normalized * 8f;
                        plan.Add(near, far, lane, verge);
                        plan.AddExit(near, start, lane, verge);
                        plan.AddExit(far, exit, lane, verge);
                        Spur(plan, (near + far) * 0.5f, -(near - pivot).normalized - (far - pivot).normalized, Range(random, 26f, 32f), radius);
                        break;
                    }
                case VillageShape.Tee:
                    {
                        float x = Range(random, -9f, 9f);
                        var joint = new Vector2(x, Range(random, -8f, 8f));
                        int side = x > 0f ? -1 : 1;
                        plan.AddExit(joint, Rim(joint, Vector2.down, reach), lane, verge);
                        plan.AddExit(joint, Rim(joint, Vector2.up, reach), lane, verge);
                        plan.AddExit(joint, Rim(joint, Ray(side * Range(random, 78f, 102f)), reach), lane, verge);
                        break;
                    }
                case VillageShape.Cross:
                    {
                        var joint = new Vector2(Range(random, -6f, 6f), Range(random, -7f, 7f));
                        float tilt = Range(random, 72f, 108f);
                        plan.AddExit(joint, Rim(joint, Vector2.down, reach), lane, verge);
                        plan.AddExit(joint, Rim(joint, Vector2.up, reach), lane, verge);
                        plan.AddExit(joint, Rim(joint, Ray(tilt), reach), lane, verge);
                        plan.Add(joint, joint - Ray(tilt) * Range(random, 30f, 36f), lane, verge);
                        break;
                    }
                case VillageShape.Ring:
                    {
                        int sides = random.Next(6, 9);
                        float ring = Range(random, 15.5f, 18f);
                        var center = new Vector2(Range(random, -4f, 4f), Range(random, -4f, 4f));
                        for (int i = 0; i < sides; i++) plan.Add(center + Ray(180f + i * 360f / sides) * ring, center + Ray(180f + (i + 1) * 360f / sides) * ring, lane, verge);
                        plan.AddExit(center + Ray(180f) * ring, start, lane, verge);
                        int jump = sides / 2 + (sides % 2 == 0 ? random.Next(-1, 2) : random.Next(0, 2));
                        float angle = 180f + jump * 360f / sides;
                        Vector2 leave = center + Ray(angle) * ring;
                        plan.AddExit(leave, Rim(leave, Ray(angle), reach), lane, verge);
                        plan.focus = center;
                        float inner = (ring * Mathf.Cos(Mathf.PI / sides) - lane - verge) * 0.707f;
                        plan.focusHalf = new Vector2(inner, inner);
                        plan.focusYaw = Range(random, 0f, 90f);
                        break;
                    }
                case VillageShape.Fork:
                    {
                        var joint = new Vector2(Range(random, -5f, 5f), Range(random, -14f, -5f));
                        plan.AddExit(joint, start, lane, verge);
                        plan.AddExit(joint, Rim(joint, Ray(Range(random, 30f, 48f)), reach), lane, verge);
                        plan.AddExit(joint, Rim(joint, Ray(-Range(random, 32f, 62f)), reach), lane, verge);
                        break;
                    }
                case VillageShape.Square:
                    {
                        float hx = Range(random, 13.5f, 17f);
                        float hz = Range(random, 12f, 15f);
                        var center = new Vector2(Range(random, -3f, 3f), Range(random, -4f, 4f));
                        int turn = Sign(random);
                        Vector2 a = center + new Vector2(-hx, -hz);
                        Vector2 b = center + new Vector2(hx, -hz);
                        Vector2 c = center + new Vector2(hx, hz);
                        Vector2 d = center + new Vector2(-hx, hz);
                        plan.Add(a, b, lane, verge);
                        plan.Add(b, c, lane, verge);
                        plan.Add(c, d, lane, verge);
                        plan.Add(d, a, lane, verge);
                        Vector2 low = turn > 0 ? a : b;
                        Vector2 high = turn > 0 ? c : d;
                        plan.AddExit(low, Rim(low, Vector2.down, reach), lane, verge);
                        plan.AddExit(high, Rim(high, random.Next(2) == 0 ? Vector2.up : new Vector2(turn, 0f), reach), lane, verge);
                        plan.focus = center;
                        plan.focusHalf = new Vector2(hx - lane - verge, hz - lane - verge);
                        break;
                    }
                case VillageShape.Ladder:
                    {
                        float a = Range(random, 15.5f, 17.5f) * Sign(random);
                        float low = -Range(random, 19f, 25f);
                        float high = Range(random, 19f, 25f);
                        plan.Add(new Vector2(-a, low), new Vector2(-a, high), lane, verge);
                        plan.Add(new Vector2(a, low), new Vector2(a, high), lane, verge);
                        plan.Add(new Vector2(-a, low), new Vector2(a, low), lane, verge);
                        plan.Add(new Vector2(-a, high), new Vector2(a, high), lane, verge);
                        plan.AddExit(new Vector2(-a, low), Rim(new Vector2(-a, low), Vector2.down, reach), lane, verge);
                        plan.AddExit(new Vector2(a, high), Rim(new Vector2(a, high), Vector2.up, reach), lane, verge);
                        break;
                    }
                default:
                    {
                        Vector2 exit = Ray(Sign(random) * Range(random, 55f, 88f)) * reach;
                        Vector2 control = new Vector2(Mathf.Sign(exit.x) * -Range(random, 2f, 12f), Range(random, 6f, 18f));
                        const int pieces = 3;
                        Vector2 previous = start * 0.62f;
                        Vector2 last = exit * 0.66f;
                        plan.AddExit(previous, start, lane, verge);
                        for (int i = 1; i <= pieces; i++)
                        {
                            float t = i / (float)pieces;
                            Vector2 next = Vector2.Lerp(Vector2.Lerp(start * 0.62f, control, t), Vector2.Lerp(control, last, t), t);
                            plan.Add(previous, next, lane, verge);
                            previous = next;
                        }
                        plan.AddExit(previous, exit, lane, verge);
                        Vector2 crown = (plan.lines[2].from + plan.lines[2].to) * 0.5f;
                        Spur(plan, crown, crown - (start * 0.62f + last) * 0.5f, Range(random, 20f, 27f), radius);
                        break;
                    }
            }
            return plan;
        }

        static void Spur(StreetPlan plan, Vector2 from, Vector2 direction, float length, float radius)
        {
            Vector2 to = from + direction.normalized * length;
            plan.Add(from, Vector2.ClampMagnitude(to, radius - 7f), lane, verge);
        }

        public static StreetPlan Town(System.Random random, float radius)
        {
            var plan = new StreetPlan();
            int variant = random.Next(4);
            plan.shape = "Cidade" + (variant + 1);
            plan.plaza = Sign(random);
            plan.plazaZ = Range(random, -3f, 3f);
            plan.rowA = Range(random, 29f, 38f);
            plan.rowB = -Range(random, 29f, 38f);
            plan.gasEnd = Sign(random);
            int other = -plan.plaza;
            float reach = radius + 5f;
            plan.lines.Add(Paved(new Vector2(0f, -PoiTown.streetLength), new Vector2(0f, PoiTown.streetLength), PoiTown.streetHalf, PoiTown.walk));
            bool plazaArmA = variant != 1;
            bool plazaArmB = variant != 2;
            float far = PoiTown.crossX;
            float armA = other * far;
            float armB = other * far;
            plan.lines.Add(Paved(new Vector2(plazaArmA ? plan.plaza * far : 0f, plan.rowA), new Vector2(armA, plan.rowA), PoiTown.crossHalf, PoiTown.crossWalk));
            plan.lines.Add(Paved(new Vector2(plazaArmB ? plan.plaza * far : 0f, plan.rowB), new Vector2(armB, plan.rowB), PoiTown.crossHalf, PoiTown.crossWalk));
            float back = other * Range(random, 41f, 45f);
            plan.lines.Add(Paved(new Vector2(back, plan.rowB), new Vector2(back, plan.rowA), PoiTown.backHalf, PoiTown.backWalk));
            if (variant == 3)
            {
                float mid = Range(random, -4f, 4f);
                plan.plazaZ = Mathf.Clamp(plan.plazaZ, -1.5f, 1.5f);
                plan.lines.Add(Paved(new Vector2(0f, mid), new Vector2(back, mid), PoiTown.backHalf, PoiTown.backWalk));
            }
            for (int end = -1; end <= 1; end += 2) plan.AddExit(new Vector2(0f, end * PoiTown.streetLength), new Vector2(0f, end * reach), 3.4f, 0.4f);
            float row = random.Next(2) == 0 ? plan.rowA : plan.rowB;
            plan.AddExit(new Vector2(other * far, row), new Vector2(other * Mathf.Sqrt(reach * reach - row * row), row), 2.8f, 0.4f);
            return plan;
        }

        public static StreetPlan TownTwo(System.Random random, float radius)
        {
            StreetPlan plan = Town(random, radius);
            plan.lines.RemoveAll(line => line.gate >= 0);
            plan.gates.Clear();
            float reach = radius + 5f;
            for (int end = -1; end <= 1; end += 2) plan.AddExit(new Vector2(0f, end * PoiTown.streetLength), new Vector2(0f, end * reach), 4.2f, 0.6f);
            int count = plan.lines.Count;
            for (int i = 1; i < count && i <= 2; i++)
            {
                StreetLine line = plan.lines[i];
                for (int end = 0; end < 2; end++)
                {
                    Vector2 tip = end == 0 ? line.from : line.to;
                    if (Mathf.Abs(tip.x) < 1f) continue;
                    plan.AddExit(tip, new Vector2(Mathf.Sign(tip.x) * Mathf.Sqrt(reach * reach - tip.y * tip.y), tip.y), 4.2f, 0.6f);
                }
            }
            return plan;
        }

        static StreetLine Paved(Vector2 from, Vector2 to, float half, float walk) => new StreetLine { from = from, to = to, half = half, walk = walk, gate = -1, paved = true };

        public static void Reserve(PoiBuild b, StreetPlan plan)
        {
            for (int i = 0; i < plan.lines.Count; i++)
            {
                StreetLine line = plan.lines[i];
                Vector2 middle = line.middle;
                b.Reserve(new Vector3(middle.x, 0f, middle.y), new Vector2(line.front, line.length * 0.5f + (line.paved ? 0f : line.half)), line.yaw);
            }
            for (int i = 0; i < plan.caps.Count; i++)
            {
                StreetCap cap = plan.caps[i];
                float reach = Mathf.Max(cap.radius, cap.half + cap.walk);
                Vector2 middle = cap.radius > 0f ? cap.point : cap.point + cap.direction * (reach * 0.5f);
                b.Reserve(new Vector3(middle.x, 0f, middle.y), new Vector2(reach + 0.4f, cap.radius > 0f ? reach + 0.4f : reach * 0.5f + 0.4f), Mathf.Atan2(cap.direction.x, cap.direction.y) * Mathf.Rad2Deg);
            }
        }

        public static bool Find(PoiBuild b, StreetPlan plan, float half, float depth, Vector2 near, float limit, out Vector3 front, out float yaw)
        {
            float best = float.MaxValue;
            front = Vector3.zero;
            yaw = 0f;
            for (int i = 0; i < plan.lines.Count; i++)
            {
                StreetLine line = plan.lines[i];
                float length = line.length;
                for (int side = -1; side <= 1; side += 2)
                {
                    float facing = line.FacingRoad(side);
                    for (float t = Mathf.Min(half, length * 0.5f); t <= Mathf.Max(length - half, length * 0.5f) + 0.01f; t += 1.25f)
                    {
                        Vector3 spot = line.Point(t, line.front, side);
                        float cost = Vector2.Distance(new Vector2(spot.x, spot.z), near);
                        if (cost >= best || !PoiLots.FitsBox(b, spot, facing, half, depth, limit)) continue;
                        best = cost;
                        front = spot;
                        yaw = facing;
                    }
                }
            }
            return best < float.MaxValue;
        }

        public static IEnumerator<LoadPause> PlaceLot(PoiBuild b, PoiSite site, StreetPlan plan, LotSpec lot, Vector2 near, float limit, LotTally tally = null)
        {
            if (!Find(b, plan, lot.building.width * 0.5f + lot.side, PoiLots.Depth(lot), near, limit, out Vector3 front, out float yaw)) yield break;
            yield return LoadPause.Run(PoiLots.Steps(b, site, front, yaw, lot));
            PoiLayouts.Home(b, site);
            if (tally != null) tally.count++;
        }

        public static IEnumerator<LoadPause> Fill(
            PoiBuild b,
            PoiSite site,
            StreetPlan plan,
            System.Func<PoiBuild, LotSpec> choose,
            float limit,
            int maximum,
            LotTally tally)
        {
            int offset = b.Next(0, plan.lines.Count);
            for (int k = 0; k < plan.lines.Count; k++)
            {
                StreetLine line = plan.lines[(k + offset) % plan.lines.Count];
                float length = line.length;
                int first = b.Chance(0.5f) ? 1 : -1;
                for (int s = 0; s < 2; s++)
                {
                    int side = s == 0 ? first : -first;
                    bool reverse = b.Chance(0.5f);
                    float skip = b.Range(0f, 2.5f);
                    Vector3 from = line.Point(reverse ? length : 0f, line.front, side);
                    Vector3 to = line.Point(reverse ? 0f : length, line.front, side);
                    from += (to - from).normalized * Mathf.Min(skip, length * 0.2f);
                    yield return LoadPause.Run(PoiLots.Frontage(b, site, from, to, line.FacingRoad(side), choose, limit, maximum - tally.count, tally));
                    PoiLayouts.Home(b, site);
                    if (tally.count >= maximum) yield break;
                }
            }
        }

        public static bool ClearOfEntrances(PoiBuild b, Vector3 local, float margin)
        {
            IReadOnlyList<LotInfo> lots = PoiLots.lots;
            for (int i = 0; i < lots.Count; i++)
            {
                LotInfo lot = lots[i];
                Quaternion back = Quaternion.Inverse(Quaternion.Euler(0f, lot.yaw, 0f));
                Vector3 p = back * (local - lot.front);
                if (p.z < -lot.depth || p.z > 7f || Mathf.Abs(p.x) > lot.halfWidth + margin) continue;
                if (lot.hasDrive && Mathf.Abs(p.x - lot.driveX) < 1.5f + margin) return false;
                if (lot.building == null) continue;
                for (int d = 0; d < lot.building.doors.Count; d++)
                {
                    Vector3 door = back * (b.Local(lot.building.doors[d]) - lot.front);
                    if (Mathf.Abs(door.x - p.x) < 0.8f + margin) return false;
                }
            }
            return true;
        }

        public static bool ClearOfJunctions(StreetPlan plan, int index, float along, float margin)
        {
            StreetLine line = plan.lines[index];
            Vector2 point = line.from + line.direction * along;
            for (int i = 0; i < plan.lines.Count; i++)
            {
                if (i == index) continue;
                StreetLine other = plan.lines[i];
                if (Mathf.Abs(Vector2.Dot(other.direction, line.direction)) > 0.96f) continue;
                if (other.Distance(point) < other.front + margin) return false;
            }
            return true;
        }

        public static void Lamp(PoiBuild b, Vector3 spot, float yaw, GameObject lamp)
        {
            PoiProps.LampPost(b, spot, yaw, lamp);
            Note(b, "poste", spot, yaw, new Vector2(0.2f, 0.2f));
        }

        public static void Seat(PoiBuild b, Vector3 spot, float yaw)
        {
            PoiProps.Bench(b, PoiProps.Settle(b, spot), yaw);
            Note(b, "banco", spot, yaw, new Vector2(0.8f, 0.3f));
        }

        public static void Park(PoiBuild b, Vector3 spot, float yaw, bool wreck)
        {
            PoiVehicles.Car(b, spot, yaw, b.Pick(Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothYellow, Swatch.ClothWhite, Swatch.PaintGreen, Swatch.PlasterSky), wreck);
            Note(b, "carro", spot, yaw, new Vector2(0.92f, 2.17f));
        }

        public static void Note(PoiBuild b, string kind, Vector3 spot, float yaw, Vector2 half)
        {
            if (!PoiBuild.recordAll || b.poiIndex < 0) return;
            props.Add(new StreetProp { poi = b.poiIndex, kind = kind, position = b.World(spot), forward = b.WorldDirection(Quaternion.Euler(0f, yaw, 0f) * Vector3.forward), half = half });
        }

        public static int Lamps(PoiBuild b, StreetPlan plan, float spacing, GameObject lamp)
        {
            int placed = 0;
            for (int i = 0; i < plan.lines.Count; i++)
            {
                StreetLine line = plan.lines[i];
                float length = line.length - (line.gate >= 0 ? 6f : 0f);
                if (line.paved && line.gate >= 0 || length < 9f) continue;
                int count = Mathf.Max(1, Mathf.RoundToInt(length / spacing));
                for (int k = 0; k < count; k++)
                {
                    int side = (k + i) % 2 == 0 ? 1 : -1;
                    float target = length * (k + 0.5f) / count;
                    for (int shift = 0; shift < 9; shift++)
                    {
                        float along = target + (shift % 2 == 0 ? 1f : -1f) * ((shift + 1) / 2) * 1.1f;
                        if (along < 2f || along > length - 1f) continue;
                        Vector3 spot = line.Point(along, line.half + (line.paved ? 0.4f : 0.45f), side);
                        if (!ClearOfJunctions(plan, i, along, 0.8f) || !ClearOfEntrances(b, spot, 0.5f) || !ClearOfProps(b, spot, 3.2f)) continue;
                        Lamp(b, spot, line.FacingRoad(side), lamp);
                        Taken(b, spot, 0.5f);
                        placed++;
                        break;
                    }
                }
            }
            return placed;
        }

        static readonly List<Vector3> taken = new List<Vector3>();

        public static void Begin() => taken.Clear();

        public static void Taken(PoiBuild b, Vector3 spot, float radius) => taken.Add(new Vector3(spot.x, radius, spot.z));

        public static bool ClearOfProps(PoiBuild b, Vector3 spot, float radius)
        {
            for (int i = 0; i < taken.Count; i++)
            {
                float reach = Mathf.Max(0f, taken[i].y + radius);
                float dx = taken[i].x - spot.x;
                float dz = taken[i].z - spot.z;
                if (dx * dx + dz * dz < reach * reach) return false;
            }
            return true;
        }

        public static int Cars(PoiBuild b, StreetPlan plan, int maximum)
        {
            int placed = 0;
            for (int attempt = 0; attempt < maximum * 5 && placed < maximum; attempt++)
            {
                int i = b.Next(0, plan.lines.Count);
                StreetLine line = plan.lines[i];
                if (!line.paved || line.length < 14f) continue;
                float along = b.Range(4f, line.length - 4f);
                int side = b.Chance(0.5f) ? 1 : -1;
                Vector3 spot = line.Point(along, line.half - 1.08f, side);
                if (!ClearOfJunctions(plan, i, along, 5.2f) || !ClearOfDrives(spot) || !ClearOfProps(b, spot, 3.4f)) continue;
                Park(b, spot, line.yaw + (side > 0 ? 0f : 180f), b.Chance(0.35f));
                Taken(b, spot, 2.6f);
                placed++;
            }
            return placed;
        }

        static bool ClearOfDrives(Vector3 local)
        {
            IReadOnlyList<LotInfo> lots = PoiLots.lots;
            for (int i = 0; i < lots.Count; i++)
            {
                LotInfo lot = lots[i];
                if (!lot.hasDrive) continue;
                Vector3 p = Quaternion.Inverse(Quaternion.Euler(0f, lot.yaw, 0f)) * (local - lot.front);
                if (p.z > -1f && p.z < 7f && Mathf.Abs(p.x - lot.driveX) < 3.8f) return false;
            }
            return true;
        }
    }
}
