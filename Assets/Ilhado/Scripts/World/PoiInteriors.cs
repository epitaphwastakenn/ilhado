using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class PoiInteriors
    {
        public const float doorClearance = 1.3f;
        public const float walkway = 1.05f;

        enum Item : byte
        {
            BedDouble,
            BedSingle,
            Wardrobe,
            Dresser,
            Chest,
            Counter,
            Stove,
            Fridge,
            Cupboard,
            Dining,
            Sofa,
            Armchair,
            CoffeeTable,
            Tv,
            Bookshelf,
            Rug,
            Plant,
            Lamp,
            Crate,
            ShopCounter,
            Shelf,
            Gondola,
            Cooler,
            BarSet,
            BarTable,
            Piano,
            Barrel,
            Desk,
            Filing,
            Locker,
            WeaponRack,
            BunkBed,
            HospitalBed,
            MedCabinet,
            PalletRack,
            Pallet,
            Workbench,
            ToolRack,
            Hay,
            Trough,
            NetPile,
            RodRack,
            Sacks,
            Cot,
            Bench
        }

        enum Mode : byte
        {
            Wall,
            Corner,
            Center
        }

        struct Rect
        {
            public float x0;
            public float x1;
            public float z0;
            public float z1;

            public Rect(float x0, float x1, float z0, float z1)
            {
                this.x0 = x0;
                this.x1 = x1;
                this.z0 = z0;
                this.z1 = z1;
            }

            public bool Overlaps(Rect other, float margin) => x0 < other.x1 + margin && other.x0 < x1 + margin && z0 < other.z1 + margin && other.z0 < z1 + margin;
        }

        struct Zone
        {
            public Rect rect;
            public float maxHeight;
        }

        struct Spot
        {
            public Rect rect;
            public int side;
            public float yaw;
            public Vector3 center;
        }

        sealed class Layout
        {
            public PoiBuild b;
            public BuildingPlan plan;
            public RoomPlan room;
            public BuildingStyle style;
            public float floor;
            public readonly List<Rect> keepouts = new List<Rect>();
            public readonly List<Rect> placed = new List<Rect>();
            public readonly List<int> placedSides = new List<int>();
            public readonly List<float> placedHeights = new List<float>();
            public readonly List<Zone> windows = new List<Zone>();
            public readonly List<Vector3> doorsAlong = new List<Vector3>();
            public readonly List<Rect> leaves = new List<Rect>();
            public readonly List<Rect> swings = new List<Rect>();
            public readonly List<Taken> frames = new List<Taken>();
            public bool baseReady;
            public int openFailures;
            public int lastSide = -1;
        }

        static readonly Layout layout = new Layout();

        public static void Furnish(
            PoiBuild b,
            BuildingPlan plan,
            RoomPlan room,
            BuildingStyle style,
            BuildingSpec spec,
            ref int crates,
            bool last)
        {
            Layout l = Prepare(b, plan, room, style);
            int crateBudget = last ? crates : Mathf.Min(crates, room.kind == RoomKind.Vestibule ? 0 : 1);
            switch (room.kind)
            {
                case RoomKind.Nave:
                    Nave(l, spec, ref crates);
                    NaveDress(l);
                    if (last) Rafters(l, spec);
                    return;
                case RoomKind.Vestibule:
                    return;
                case RoomKind.Cells:
                    Cells(l);
                    break;
            }
            bool furnished = spec.kind == BuildingKind.PoliceStation && StationRoom(l);
            Fixtures(l);
            List<Item> program = furnished ? new List<Item> { Item.Plant } : Program(l, spec);
            for (int i = 0; i < program.Count; i++) Place(l, program[i], spec);
            int placedCrates = 0;
            for (int i = 0; i < crateBudget; i++)
            {
                if (Crate(l, spec.military || room.kind == RoomKind.Barracks)) placedCrates++;
            }
            crates -= placedCrates;
            Pictures(l);
            Arrange(l);
            if (room.kind == RoomKind.Barracks) Bunkhouse(l);
            Dress(l, spec);
            if (last) Rafters(l, spec);
        }

        static Layout Prepare(PoiBuild b, BuildingPlan plan, RoomPlan room, BuildingStyle style)
        {
            Layout l = layout;
            l.b = b;
            l.plan = plan;
            l.room = room;
            l.style = style;
            l.floor = plan.floorY;
            l.keepouts.Clear();
            l.placed.Clear();
            l.placedSides.Clear();
            l.placedHeights.Clear();
            l.windows.Clear();
            l.doorsAlong.Clear();
            l.leaves.Clear();
            l.swings.Clear();
            l.frames.Clear();
            l.baseReady = false;
            l.openFailures = 0;
            l.lastSide = -1;
            pending.Clear();
            stands.Clear();
            beds.Clear();
            for (int side = 0; side < 4; side++)
            {
                if (!Touches(plan, room, side)) continue;
                List<WallHole> holes = plan.Side(side);
                for (int i = 0; i < holes.Count; i++) AddHole(l, side, holes[i], true);
            }
            const float nub = 0.07f;
            for (int sx = 0; sx < 2; sx++)
            {
                for (int sz = 0; sz < 2; sz++)
                {
                    bool cornerX = sx == 0 ? room.x0 <= -plan.innerX + 0.02f : room.x1 >= plan.innerX - 0.02f;
                    bool cornerZ = sz == 0 ? room.z0 <= -plan.innerZ + 0.02f : room.z1 >= plan.innerZ - 0.02f;
                    if (!cornerX || !cornerZ) continue;
                    float x = sx == 0 ? room.x0 : room.x1 - nub;
                    float z = sz == 0 ? room.z0 : room.z1 - nub;
                    l.keepouts.Add(new Rect(x, x + nub, z, z + nub));
                }
            }
            for (int p = 0; p < plan.partitions.Count; p++)
            {
                PartitionPlan partition = plan.partitions[p];
                for (int side = 0; side < 4; side++)
                {
                    if (!Borders(room, partition, side)) continue;
                    for (int i = 0; i < partition.holes.Count; i++) AddHole(l, side, partition.holes[i], side == 0 || side == 3);
                }
            }
            b.host = plan.group;
            b.sills.Clear();
            for (int i = 0; i < l.windows.Count; i++) b.sills.Add(new PoiBuild.Sill { low = new Vector2(l.windows[i].rect.x0, l.windows[i].rect.z0), high = new Vector2(l.windows[i].rect.x1, l.windows[i].rect.z1), top = l.floor + l.windows[i].maxHeight });
            return l;
        }

        static bool Touches(BuildingPlan plan, RoomPlan room, int side)
        {
            switch (side)
            {
                case 0: return room.z1 >= plan.innerZ - 0.02f;
                case 1: return room.z0 <= -plan.innerZ + 0.02f;
                case 2: return room.x0 <= -plan.innerX + 0.02f;
                default: return room.x1 >= plan.innerX - 0.02f;
            }
        }

        static bool Borders(RoomPlan room, PartitionPlan partition, int side)
        {
            const float half = 0.06f;
            if (partition.alongX)
            {
                if (side == 0) return Mathf.Abs(room.z1 - (partition.at - half)) < 0.03f && room.x0 < partition.to && room.x1 > partition.from;
                if (side == 1) return Mathf.Abs(room.z0 - (partition.at + half)) < 0.03f && room.x0 < partition.to && room.x1 > partition.from;
                return false;
            }
            if (side == 3) return Mathf.Abs(room.x1 - (partition.at - half)) < 0.03f && room.z0 < partition.to && room.z1 > partition.from;
            if (side == 2) return Mathf.Abs(room.x0 - (partition.at + half)) < 0.03f && room.z0 < partition.to && room.z1 > partition.from;
            return false;
        }

        static void AddHole(Layout l, int side, WallHole hole, bool swings)
        {
            RoomPlan room = l.room;
            float min = side <= 1 ? room.x0 : room.z0;
            float max = side <= 1 ? room.x1 : room.z1;
            if (hole.center + hole.width * 0.5f < min || hole.center - hole.width * 0.5f > max) return;
            if (hole.isDoor)
            {
                l.keepouts.Add(Band(room, side, hole.center - hole.width * 0.5f - 0.12f, hole.center + hole.width * 0.5f + 0.12f, doorClearance));
                l.doorsAlong.Add(new Vector3(side, hole.center, hole.width));
                bool wide = hole.style == HoleStyle.WideDoor;
                if (swings && (hole.style == HoleStyle.Door || wide))
                {
                    l.swings.Add(Band(room, side, hole.center - hole.width * 0.5f, hole.center + hole.width * 0.5f, wide ? hole.width * 0.5f : hole.width));
                    for (int end = -1; end <= 1; end += 2)
                    {
                        if (!wide && end > 0 != hole.leafRight) continue;
                        float edge = hole.center + end * (hole.width * 0.5f - 0.12f);
                        l.leaves.Add(Band(room, side, edge - 0.03f, edge + 0.03f, Mathf.Max(0.3f, (wide ? hole.width * 0.5f : hole.width) - 0.16f)));
                    }
                }
                return;
            }
            l.windows.Add(new Zone { rect = Band(room, side, hole.center - hole.width * 0.5f - 0.08f, hole.center + hole.width * 0.5f + 0.08f, 0.6f), maxHeight = hole.bottom - 0.05f });
        }

        static Rect Trim(Rect rect, Rect cut)
        {
            if (!rect.Overlaps(cut, 0f)) return rect;
            float right = rect.x1 - cut.x0;
            float left = cut.x1 - rect.x0;
            float front = rect.z1 - cut.z0;
            float back = cut.z1 - rect.z0;
            float least = Mathf.Min(Mathf.Min(right, left), Mathf.Min(front, back));
            if (least == right) return new Rect(rect.x0, cut.x0, rect.z0, rect.z1);
            if (least == left) return new Rect(cut.x1, rect.x1, rect.z0, rect.z1);
            return least == front ? new Rect(rect.x0, rect.x1, rect.z0, cut.z0) : new Rect(rect.x0, rect.x1, cut.z1, rect.z1);
        }

        static Rect Band(RoomPlan room, int side, float a, float c, float depth)
        {
            switch (side)
            {
                case 0: return new Rect(a, c, room.z1 - depth, room.z1);
                case 1: return new Rect(a, c, room.z0, room.z0 + depth);
                case 2: return new Rect(room.x0, room.x0 + depth, a, c);
                default: return new Rect(room.x1 - depth, room.x1, a, c);
            }
        }

        static float Yaw(int side)
        {
            switch (side)
            {
                case 0: return 180f;
                case 1: return 0f;
                case 2: return 90f;
                default: return -90f;
            }
        }

        static Spot Against(RoomPlan room, int side, float along, float width, float depth, float gap)
        {
            Rect rect;
            switch (side)
            {
                case 0:
                    rect = new Rect(along, along + width, room.z1 - gap - depth, room.z1 - gap);
                    break;
                case 1:
                    rect = new Rect(along, along + width, room.z0 + gap, room.z0 + gap + depth);
                    break;
                case 2:
                    rect = new Rect(room.x0 + gap, room.x0 + gap + depth, along, along + width);
                    break;
                default:
                    rect = new Rect(room.x1 - gap - depth, room.x1 - gap, along, along + width);
                    break;
            }
            return new Spot { rect = rect, side = side, yaw = Yaw(side), center = new Vector3((rect.x0 + rect.x1) * 0.5f, 0f, (rect.z0 + rect.z1) * 0.5f) };
        }

        static bool Valid(Layout l, Spot spot, float height, float depth, float gap, bool strictWalk)
        {
            RoomPlan room = l.room;
            Rect r = spot.rect;
            if (r.x0 < room.x0 - 0.001f || r.x1 > room.x1 + 0.001f || r.z0 < room.z0 - 0.001f || r.z1 > room.z1 + 0.001f) return false;
            for (int i = 0; i < l.keepouts.Count; i++)
            {
                if (r.Overlaps(l.keepouts[i], 0f)) return false;
            }
            for (int i = 0; i < l.placed.Count; i++)
            {
                if (r.Overlaps(l.placed[i], 0.04f)) return false;
            }
            for (int i = 0; i < l.windows.Count; i++)
            {
                if (height > l.windows[i].maxHeight && r.Overlaps(l.windows[i].rect, 0f)) return false;
            }
            if (spot.side < 0) return true;
            float span = spot.side <= 1 ? room.depth : room.width;
            float opposite = 0f;
            int across = spot.side == 0 ? 1 : spot.side == 1 ? 0 : spot.side == 2 ? 3 : 2;
            for (int i = 0; i < l.placed.Count; i++)
            {
                if (l.placedSides[i] < 0) continue;
                Rect p = l.placed[i];
                bool overlapAlong = spot.side <= 1 ? p.x0 < r.x1 && r.x0 < p.x1 : p.z0 < r.z1 && r.z0 < p.z1;
                if (!overlapAlong) continue;
                float reach = Reach(room, p, across);
                if (l.placedSides[i] == across || reach > 0f) opposite = Mathf.Max(opposite, l.placedSides[i] == across ? reach : 0f);
            }
            float need = strictWalk ? walkway : walkway - 0.1f;
            return gap + depth + opposite + need <= span;
        }

        static float Reach(RoomPlan room, Rect p, int side)
        {
            switch (side)
            {
                case 0: return room.z1 - p.z0;
                case 1: return p.z1 - room.z0;
                case 2: return p.x1 - room.x0;
                default: return room.x1 - p.x0;
            }
        }

        static void Commit(Layout l, Spot spot, float height)
        {
            l.placed.Add(spot.rect);
            l.placedSides.Add(spot.side);
            l.placedHeights.Add(height);
            l.lastSide = spot.side;
            l.baseReady = false;
            l.openFailures = 0;
        }

        static bool FindWall(
            Layout l,
            float width,
            float depth,
            float height,
            float gap,
            Mode mode,
            int preferSide,
            out Spot result)
        {
            RoomPlan room = l.room;
            int start = preferSide >= 0 ? preferSide : l.b.Next(0, 4);
            for (int k = 0; k < 4; k++)
            {
                int side = (start + k) % 4;
                if (preferSide >= 0 && k == 1) side = Opposite(preferSide);
                else if (preferSide >= 0 && k == 3) side = (preferSide + 1) % 4 == Opposite(preferSide) ? (preferSide + 2) % 4 : (preferSide + 1) % 4;
                float min = side <= 1 ? room.x0 : room.z0;
                float max = (side <= 1 ? room.x1 : room.z1) - width;
                if (max < min) continue;
                int steps = Mathf.Max(1, Mathf.FloorToInt((max - min) / 0.1f));
                int offset = mode == Mode.Wall ? l.b.Next(0, steps + 1) : 0;
                for (int i = 0; i <= steps; i++)
                {
                    float along;
                    if (mode == Mode.Corner)
                    {
                        int index = i / 2;
                        along = i % 2 == 0 ? min + index * 0.1f : max - index * 0.1f;
                        if (along < min || along > max) continue;
                    }
                    else
                    {
                        along = min + ((i + offset) % (steps + 1)) * 0.1f;
                        if (along > max) along = max;
                    }
                    Spot spot = Against(room, side, along, width, depth, gap);
                    if (!Valid(l, spot, height, depth, gap, true)) continue;
                    if (!Snapped(l, spot, side, depth, gap)) continue;
                    if (!Open(l, spot.rect, height))
                    {
                        if (++l.openFailures > 12)
                        {
                            result = default;
                            return false;
                        }
                        continue;
                    }
                    result = spot;
                    return true;
                }
            }
            result = default;
            return false;
        }

        static int Opposite(int side) => side == 0 ? 1 : side == 1 ? 0 : side == 2 ? 3 : 2;

        static readonly List<int> fill = new List<int>(512);
        static float[] openBase = new float[1024];
        static bool[] openBlocked = new bool[1024];
        static bool[] openTight = new bool[1024];
        static bool[] openReached = new bool[1024];

        static bool Open(Layout l, Rect candidate, float height)
        {
            if (height < 0.45f || l.doorsAlong.Count == 0) return true;
            RoomPlan room = l.room;
            const float step = 0.2f;
            const float wide = 0.36f;
            const float tight = 0.22f;
            int width = Mathf.Max(1, Mathf.CeilToInt(room.width / step));
            int depth = Mathf.Max(1, Mathf.CeilToInt(room.depth / step));
            int total = width * depth;
            if (openBlocked.Length < total)
            {
                openBase = new float[total];
                openBlocked = new bool[total];
                openTight = new bool[total];
                openReached = new bool[total];
                l.baseReady = false;
            }
            if (!l.baseReady)
            {
                for (int j = 0; j < depth; j++)
                {
                    for (int i = 0; i < width; i++)
                    {
                        float x = room.x0 + (i + 0.5f) * step;
                        float z = room.z0 + (j + 0.5f) * step;
                        float gap = Mathf.Min(Mathf.Min(x - room.x0, room.x1 - x), Mathf.Min(z - room.z0, room.z1 - z));
                        for (int k = 0; k < l.placed.Count; k++)
                        {
                            if (l.placedHeights[k] < 0.45f) continue;
                            gap = Mathf.Min(gap, Distance(l.placed[k], x, z));
                        }
                        for (int k = 0; k < l.leaves.Count; k++) gap = Mathf.Min(gap, Distance(l.leaves[k], x, z));
                        openBase[j * width + i] = gap;
                    }
                }
                l.baseReady = true;
            }
            for (int j = 0; j < depth; j++)
            {
                for (int i = 0; i < width; i++)
                {
                    int cell = j * width + i;
                    float x = room.x0 + (i + 0.5f) * step;
                    float z = room.z0 + (j + 0.5f) * step;
                    float gap = openBase[cell];
                    if (gap > tight) gap = Mathf.Min(gap, Distance(candidate, x, z));
                    openBlocked[cell] = gap < wide;
                    openTight[cell] = gap < tight;
                    openReached[cell] = false;
                }
            }
            bool seeded = false;
            fill.Clear();
            for (int d = 0; d < l.doorsAlong.Count; d++)
            {
                int side = Mathf.RoundToInt(l.doorsAlong[d].x);
                float along = l.doorsAlong[d].y;
                for (int n = 0; n < 3; n++)
                {
                    float inward = 0.45f + n * 0.2f;
                    for (int m = -2; m <= 2; m++)
                    {
                        float slide = along + m * 0.2f;
                        float x = side == 2 ? room.x0 + inward : side == 3 ? room.x1 - inward : slide;
                        float z = side == 0 ? room.z1 - inward : side == 1 ? room.z0 + inward : slide;
                        if (x < room.x0 || x > room.x1 || z < room.z0 || z > room.z1) continue;
                        int i = Mathf.Clamp(Mathf.FloorToInt((x - room.x0) / step), 0, width - 1);
                        int j = Mathf.Clamp(Mathf.FloorToInt((z - room.z0) / step), 0, depth - 1);
                        int cell = j * width + i;
                        if (openBase[cell] >= wide) seeded = true;
                        if (openBlocked[cell] || openReached[cell]) continue;
                        openReached[cell] = true;
                        fill.Add(cell);
                    }
                }
            }
            if (fill.Count == 0) return !seeded;
            for (int head = 0; head < fill.Count; head++)
            {
                int cell = fill[head];
                int ci = cell % width;
                int cj = cell / width;
                for (int n = 0; n < 4; n++)
                {
                    int ni = ci + (n == 0 ? 1 : n == 1 ? -1 : 0);
                    int nj = cj + (n == 2 ? 1 : n == 3 ? -1 : 0);
                    if (ni < 0 || nj < 0 || ni >= width || nj >= depth) continue;
                    int next = nj * width + ni;
                    if (openBlocked[next] || openReached[next]) continue;
                    openReached[next] = true;
                    fill.Add(next);
                }
            }
            int lost = 0;
            for (int j = 0; j < depth; j++)
            {
                for (int i = 0; i < width; i++)
                {
                    int cell = j * width + i;
                    if (openTight[cell] || openReached[cell]) continue;
                    bool near = false;
                    for (int dj = -1; dj <= 1 && !near; dj++)
                    {
                        for (int di = -1; di <= 1 && !near; di++)
                        {
                            int ni = i + di;
                            int nj = j + dj;
                            if (ni < 0 || nj < 0 || ni >= width || nj >= depth) continue;
                            near = openReached[nj * width + ni];
                        }
                    }
                    if (!near && ++lost >= pocket) return false;
                }
            }
            return true;
        }

        static float Distance(Rect r, float x, float z)
        {
            float dx = Mathf.Max(0f, Mathf.Max(r.x0 - x, x - r.x1));
            float dz = Mathf.Max(0f, Mathf.Max(r.z0 - z, z - r.z1));
            return Mathf.Sqrt(dx * dx + dz * dz);
        }

        static bool Snapped(Layout l, Spot spot, int side, float depth, float gap)
        {
            RoomPlan room = l.room;
            bool alongX = side <= 1;
            float a = alongX ? spot.rect.x0 : spot.rect.z0;
            float c = alongX ? spot.rect.x1 : spot.rect.z1;
            float low = alongX ? room.x0 : room.z0;
            float high = alongX ? room.x1 : room.z1;
            Rect band = Band(room, side, low, high, gap + depth);
            for (int i = 0; i < l.placed.Count; i++)
            {
                Rect p = l.placed[i];
                if (!p.Overlaps(band, -0.001f)) continue;
                float p0 = alongX ? p.x0 : p.z0;
                float p1 = alongX ? p.x1 : p.z1;
                if (p1 <= a + 0.001f) low = Mathf.Max(low, p1);
                if (p0 >= c - 0.001f) high = Mathf.Min(high, p0);
            }
            float before = a - low;
            float after = high - c;
            return (before < 0.16f || before >= 1.0f) && (after < 0.16f || after >= 1.0f);
        }

        static bool FindCenter(Layout l, float width, float depth, float height, float clear, out Spot result)
        {
            RoomPlan room = l.room;
            Vector3 middle = room.center;
            for (int attempt = 0; attempt < 24; attempt++)
            {
                float dx = attempt == 0 ? 0f : l.b.Range(-room.width * 0.25f, room.width * 0.25f);
                float dz = attempt == 0 ? 0f : l.b.Range(-room.depth * 0.25f, room.depth * 0.25f);
                bool turn = attempt % 2 == 1 && room.depth > room.width;
                float w = turn ? depth : width;
                float d = turn ? width : depth;
                var rect = new Rect(middle.x + dx - w * 0.5f, middle.x + dx + w * 0.5f, middle.z + dz - d * 0.5f, middle.z + dz + d * 0.5f);
                var grown = new Rect(rect.x0 - clear, rect.x1 + clear, rect.z0 - clear, rect.z1 + clear);
                float margin = Mathf.Max(clear, 1.1f);
                if (rect.x0 - margin < room.x0 || rect.x1 + margin > room.x1 || rect.z0 - margin < room.z0 || rect.z1 + margin > room.z1) continue;
                bool blocked = false;
                for (int i = 0; i < l.keepouts.Count && !blocked; i++) blocked = rect.Overlaps(l.keepouts[i], 0.1f);
                for (int i = 0; i < l.placed.Count && !blocked; i++) blocked = grown.Overlaps(l.placed[i], 0f);
                if (blocked || !Open(l, rect, height)) continue;
                result = new Spot { rect = rect, side = -1, yaw = turn ? 90f : 0f, center = new Vector3((rect.x0 + rect.x1) * 0.5f, 0f, (rect.z0 + rect.z1) * 0.5f) };
                return true;
            }
            result = default;
            return false;
        }

        static Vector3 Floor(Layout l, Vector3 center) => new Vector3(center.x, l.floor, center.z);

        static void Fixtures(Layout l)
        {
            BuildingPlan plan = l.plan;
            RoomPlan room = l.room;
            if (plan.chimneySide < 2 || !l.style.chimney) return;
            int side = plan.chimneySide;
            if (!Touches(plan, room, side)) return;
            if (plan.chimneyAt < room.z0 + 0.8f || plan.chimneyAt > room.z1 - 0.8f) return;
            Spot spot = Against(room, side, plan.chimneyAt - 0.8f, 1.6f, 0.66f, 0f);
            if (!Valid(l, spot, 1.2f, 0.66f, 0f, false) || !Open(l, spot.rect, 1.2f)) return;
            Commit(l, spot, 1.2f);
            PoiFurniture.Fireplace(l.b, Floor(l, spot.center), spot.yaw, l.b.biome == Biome.Tundra ? Swatch.StoneBlockDark : Swatch.Brick);
        }

        static List<Item> Program(Layout l, BuildingSpec spec)
        {
            var list = new List<Item>(16);
            RoomPlan room = l.room;
            bool roomy = room.width >= 3.4f && room.depth >= 3.4f;
            switch (room.kind)
            {
                case RoomKind.Studio:
                    list.Add(roomy ? Item.BedDouble : Item.BedSingle);
                    if (l.b.biome == Biome.Tundra && !l.style.chimney) list.Add(Item.Stove);
                    list.Add(Item.Counter);
                    list.Add(Item.Dining);
                    list.Add(Item.Wardrobe);
                    list.Add(Item.Bookshelf);
                    list.Add(Item.Rug);
                    list.Add(Item.Plant);
                    break;
                case RoomKind.Living:
                    list.Add(Item.Sofa);
                    list.Add(Item.Tv);
                    list.Add(Item.Armchair);
                    list.Add(Item.Bookshelf);
                    list.Add(Item.Rug);
                    list.Add(Item.CoffeeTable);
                    list.Add(Item.Plant);
                    list.Add(Item.Lamp);
                    break;
                case RoomKind.Kitchen:
                    list.Add(Item.Counter);
                    list.Add(Item.Stove);
                    list.Add(Item.Fridge);
                    list.Add(Item.Dining);
                    list.Add(Item.Cupboard);
                    break;
                case RoomKind.Bedroom:
                    list.Add(room.width >= 2.9f ? Item.BedDouble : Item.BedSingle);
                    list.Add(Item.Wardrobe);
                    list.Add(Item.Dresser);
                    list.Add(Item.Chest);
                    list.Add(Item.Rug);
                    break;
                case RoomKind.Shop:
                    list.Add(Item.ShopCounter);
                    list.Add(Item.Cooler);
                    for (int i = 0; i < 6; i++) list.Add(Item.Shelf);
                    list.Add(Item.Gondola);
                    list.Add(Item.Gondola);
                    list.Add(Item.Plant);
                    break;
                case RoomKind.Storage:
                    for (int i = 0; i < 4; i++) list.Add(Item.Shelf);
                    list.Add(Item.Pallet);
                    list.Add(Item.Barrel);
                    list.Add(Item.Sacks);
                    break;
                case RoomKind.Bar:
                    list.Add(Item.BarSet);
                    list.Add(Item.Piano);
                    list.Add(Item.BarTable);
                    list.Add(Item.BarTable);
                    list.Add(Item.BarTable);
                    list.Add(Item.Barrel);
                    break;
                case RoomKind.Office:
                    list.Add(Item.Desk);
                    list.Add(Item.Filing);
                    list.Add(Item.Filing);
                    list.Add(spec.kind == BuildingKind.Police || spec.kind == BuildingKind.PoliceStation ? Item.WeaponRack : Item.Bookshelf);
                    list.Add(Item.Bench);
                    list.Add(Item.Desk);
                    list.Add(Item.Plant);
                    break;
                case RoomKind.Ward:
                    for (int i = 0; i < 4; i++) list.Add(Item.HospitalBed);
                    list.Add(Item.MedCabinet);
                    list.Add(Item.MedCabinet);
                    break;
                case RoomKind.Barracks:
                    for (int i = 0; i < 6; i++) list.Add(Item.BunkBed);
                    for (int i = 0; i < 4; i++) list.Add(Item.Locker);
                    list.Add(Item.WeaponRack);
                    list.Add(Item.Dining);
                    break;
                case RoomKind.Barn:
                    for (int i = 0; i < 4; i++) list.Add(Item.Hay);
                    list.Add(Item.Trough);
                    list.Add(Item.ToolRack);
                    list.Add(Item.Workbench);
                    list.Add(Item.Barrel);
                    list.Add(Item.Sacks);
                    break;
                case RoomKind.Warehouse:
                    for (int i = 0; i < 6; i++) list.Add(Item.PalletRack);
                    for (int i = 0; i < 4; i++) list.Add(Item.Pallet);
                    list.Add(Item.Barrel);
                    list.Add(Item.Barrel);
                    break;
                case RoomKind.Hut:
                    list.Add(Item.Cot);
                    list.Add(Item.RodRack);
                    list.Add(Item.Barrel);
                    list.Add(Item.NetPile);
                    list.Add(Item.Chest);
                    break;
                case RoomKind.Shed:
                    list.Add(Item.Workbench);
                    list.Add(Item.ToolRack);
                    list.Add(Item.Barrel);
                    list.Add(Item.Sacks);
                    break;
                case RoomKind.Cells:
                    list.Add(Item.Filing);
                    break;
                case RoomKind.Lobby:
                    list.Add(Item.Bench);
                    list.Add(Item.Bench);
                    list.Add(Item.Filing);
                    list.Add(Item.Plant);
                    list.Add(Item.Plant);
                    break;
                case RoomKind.Lockers:
                    for (int i = 0; i < 8; i++) list.Add(Item.Locker);
                    list.Add(Item.Bench);
                    list.Add(Item.WeaponRack);
                    list.Add(Item.Bench);
                    break;
                case RoomKind.Armory:
                    for (int i = 0; i < 4; i++) list.Add(Item.WeaponRack);
                    list.Add(Item.Workbench);
                    list.Add(Item.Locker);
                    list.Add(Item.Locker);
                    list.Add(Item.Locker);
                    break;
                case RoomKind.Garage:
                    list.Add(Item.ToolRack);
                    list.Add(Item.Workbench);
                    list.Add(Item.Barrel);
                    list.Add(Item.Barrel);
                    break;
                case RoomKind.Command:
                    list.Add(Item.Desk);
                    list.Add(Item.Dining);
                    list.Add(Item.Locker);
                    list.Add(Item.Locker);
                    list.Add(Item.WeaponRack);
                    list.Add(Item.Filing);
                    break;
            }
            return list;
        }

        static void Place(Layout l, Item item, BuildingSpec spec)
        {
            PoiBuild b = l.b;
            RoomPlan room = l.room;
            Swatch wood = l.b.biome == Biome.Tundra ? Swatch.WoodDark : l.b.biome == Biome.Desert ? Swatch.WoodLight : b.Pick(Swatch.WoodLight, Swatch.WoodDark, Swatch.PlankLight);
            Spot spot;
            switch (item)
            {
                case Item.BedDouble:
                case Item.BedSingle:
                    {
                        float width = item == Item.BedDouble ? 1.45f : 0.95f;
                        float total = width + 0.96f;
                        if (!FindWall(l, total, 2.08f, 0.88f, 0f, Mode.Wall, room.kind == RoomKind.Bedroom ? 1 : -1, out spot))
                        {
                            if (!FindWall(l, width + 0.1f, 2.08f, 0.88f, 0f, Mode.Corner, -1, out spot)) return;
                            Commit(l, spot, 0.88f);
                            PoiFurniture.Bed(b, Floor(l, spot.center), spot.yaw, width, PoiStyles.Fabric(b), wood);
                            return;
                        }
                        Commit(l, spot, 0.88f);
                        PoiFurniture.Bed(b, Floor(l, spot.center), spot.yaw, width, PoiStyles.Fabric(b), wood);
                        var frame = new ItemFrame(b, Floor(l, spot.center), spot.yaw);
                        for (int side = -1; side <= 1; side += 2) stands.Add(new Stand { at = frame.At(new Vector3(side * (width * 0.5f + 0.26f), 0f, -0.84f)), yaw = spot.yaw, wood = wood });
                        beds.Add(new BedPlace { index = l.placed.Count - 1, body = Narrow(spot, width + 0.08f) });
                        return;
                    }
                case Item.Wardrobe:
                    WallLater(l, item, new Vector3(1.06f, 1.96f, 0.6f), 0, Mode.Corner, (s, y) => PoiFurniture.Wardrobe(b, s, y, wood));
                    return;
                case Item.Dresser:
                    WallLater(l, item, new Vector3(1.0f, 0.86f, 0.5f), 2, Mode.Wall, (s, y) => PoiFurniture.Dresser(b, s, y, wood));
                    return;
                case Item.Chest:
                    WallLater(l, item, new Vector3(0.94f, 0.5f, 0.64f), 0, Mode.Wall, (s, y) => PoiFurniture.Chest(b, s, y));
                    return;
                case Item.Counter:
                    {
                        float length = Mathf.Clamp(Mathf.Max(room.width, room.depth) * 0.45f, 1.2f, 2.4f);
                        for (int attempt = 0; attempt < 3; attempt++)
                        {
                            if (FindWall(l, length, 0.62f, 0.9f, 0f, Mode.Corner, -1, out spot))
                            {
                                Later(l, item, spot, new Vector3(length, 0.9f, 0.62f), 0, (s, y) => PoiFurniture.KitchenCounter(b, s, y, fitted, b.biome == Biome.Desert ? Swatch.AdobeLight : Swatch.PlasterCream, b.biome == Biome.Tundra ? Swatch.WoodDark : Swatch.FloorTile));
                                return;
                            }
                            length -= 0.4f;
                            if (length < 1.0f) return;
                        }
                        return;
                    }
                case Item.Stove:
                    if (b.biome == Biome.Tundra && room.kind != RoomKind.Kitchen)
                    {
                        if (!FindWall(l, 0.8f, 0.7f, 0.9f, 0.12f, Mode.Wall, -1, out spot)) return;
                        Commit(l, spot, 0.9f);
                        PoiFurniture.WoodStove(b, Floor(l, spot.center), spot.yaw, PipeTop(l, spot.center), l.plan.group);
                        return;
                    }
                    WallLater(l, item, new Vector3(0.64f, 1.1f, 0.62f), 0, Mode.Wall, (s, y) => PoiFurniture.Stove(b, s, y));
                    return;
                case Item.Fridge:
                    WallLater(l, item, new Vector3(0.72f, 1.85f, 0.68f), 0, Mode.Corner, (s, y) => PoiFurniture.Fridge(b, s, y));
                    return;
                case Item.Cupboard:
                    WallRolled(l, item, new Vector3(1.0f, 1.8f, 0.42f), () => PoiFurniture.RollShelf(b, 1.0f, 1.8f), (s, y) => PoiFurniture.Shelf(b, s, y, fitted, 1.8f, 0.42f, wood, true, ShelfTheme.Pantry));
                    return;
                case Item.Bookshelf:
                    WallRolled(l, item, new Vector3(1.0f, 1.9f, 0.36f), () => PoiFurniture.RollBooks(b, 1.0f, 1.9f), (s, y) => PoiFurniture.Books(b, s, y, fitted, 1.9f));
                    return;
                case Item.Dining:
                    {
                        bool big = room.width > 3.6f && room.depth > 3.6f && room.kind != RoomKind.Barracks;
                        float width = big ? 1.4f : 1.0f;
                        float depth = room.kind == RoomKind.Barracks ? 1.8f : 0.8f;
                        int chairs = big ? 4 : 2;
                        if (!FindCenter(l, width, depth + 0.9f, 0.96f, 0.9f, out spot)) return;
                        Commit(l, spot, 0.96f);
                        PoiFurniture.Table(b, Floor(l, spot.center), spot.yaw, width, depth, wood, chairs);
                        return;
                    }
                case Item.Sofa:
                    WallLater(l, item, new Vector3(2.0f, 0.87f, 0.86f), 1, Mode.Wall, (s, y) => PoiFurniture.Sofa(b, s, y, 2.0f, PoiStyles.Fabric(b)));
                    return;
                case Item.Armchair:
                    WallLater(l, item, new Vector3(0.92f, 0.87f, 0.86f), 1, Mode.Corner, (s, y) => PoiFurniture.Sofa(b, s, y, 0.92f, PoiStyles.Fabric(b)));
                    return;
                case Item.Tv:
                    {
                        int prefer = l.lastSide >= 0 ? Opposite(l.lastSide) : -1;
                        if (!FindWall(l, 1.1f, 0.44f, 1.0f, 0f, Mode.Wall, prefer, out spot)) return;
                        Later(l, item, spot, new Vector3(1.1f, 1.0f, 0.44f), 0, (s, y) => PoiFurniture.TvStand(b, s, y));
                        return;
                    }
                case Item.CoffeeTable:
                    if (!FindCenter(l, 1.0f, 0.56f, 0.42f, 0.9f, out spot)) return;
                    Later(l, item, spot, new Vector3(1.0f, 0.42f, 0.56f), 1, (s, y) => PoiFurniture.CoffeeTable(b, s, y, wood));
                    return;
                case Item.Rug:
                    {
                        float width = Mathf.Min(2.4f, room.width - 1.8f);
                        float depth = Mathf.Min(1.7f, room.depth - 1.8f);
                        if (width < 1.2f || depth < 1.0f) return;
                        Vector3 center = room.center;
                        var rect = new Rect(center.x - width * 0.5f, center.x + width * 0.5f, center.z - depth * 0.5f, center.z + depth * 0.5f);
                        for (int i = 0; i < l.placed.Count; i++)
                        {
                            if (rect.Overlaps(l.placed[i], 0.05f) && l.placedSides[i] >= 0) return;
                        }
                        for (int i = 0; i < l.swings.Count; i++) rect = Trim(rect, l.swings[i]);
                        center = new Vector3((rect.x0 + rect.x1) * 0.5f, center.y, (rect.z0 + rect.z1) * 0.5f);
                        width = rect.x1 - rect.x0;
                        depth = rect.z1 - rect.z0;
                        if (width < 0.9f || depth < 0.7f) return;
                        PoiFurniture.Rug(b, Floor(l, center), 0f, width, depth, PoiStyles.Fabric(b), b.Pick(Swatch.Canvas, Swatch.PlasterCream, Swatch.WoodDark));
                        return;
                    }
                case Item.Plant:
                    if (!FindWall(l, 0.5f, 0.5f, 1.0f, 0.04f, Mode.Corner, -1, out spot)) return;
                    Later(l, item, spot, new Vector3(0.5f, 1.0f, 0.5f), 1, (s, y) => PoiFurniture.Plant(b, s, 1f));
                    return;
                case Item.Lamp:
                    if (!FindWall(l, 0.54f, 0.54f, 1.7f, 0.04f, Mode.Corner, -1, out spot)) return;
                    Later(l, item, spot, new Vector3(0.54f, 1.7f, 0.54f), 0, (s, y) => PoiFurniture.FloorLamp(b, s));
                    return;
                case Item.ShopCounter:
                    {
                        float length = Mathf.Clamp(room.depth * 0.5f, 1.6f, 2.6f);
                        int prefer = b.Chance(0.5f) ? 2 : 3;
                        if (!FindWall(l, length, 0.64f, 1.3f, 0.6f, Mode.Wall, prefer, out spot)) return;
                        Commit(l, spot, 1.3f);
                        PoiFurniture.ShopCounter(b, Floor(l, spot.center), spot.yaw, length, b.Pick(Swatch.ClothRed, Swatch.ClothBlue, Swatch.PaintGreen, Swatch.ClothYellow), ThemeOf(l, spec));
                        return;
                    }
                case Item.Shelf:
                    WallRolled(l, item, new Vector3(1.2f, 1.8f, 0.42f), () => PoiFurniture.RollShelf(b, 1.2f, 1.8f), (s, y) => PoiFurniture.Shelf(b, s, y, fitted, 1.8f, 0.42f, room.kind == RoomKind.Shop ? Swatch.MetalLight : wood, true, ThemeOf(l, spec)));
                    return;
                case Item.Gondola:
                    if (!FindCenter(l, 2.0f, 0.8f, 1.4f, 0.9f, out spot)) return;
                    Commit(l, spot, 1.4f);
                    PoiFurniture.Gondola(b, Floor(l, spot.center), spot.yaw, 2.0f, ThemeOf(l, spec));
                    return;
                case Item.Cooler:
                    WallLater(l, item, new Vector3(0.92f, 2.0f, 0.68f), 0, Mode.Corner, (s, y) => PoiFurniture.Cooler(b, s, y));
                    return;
                case Item.BarSet:
                    {
                        float length = Mathf.Clamp(room.width - 1.6f, 3.0f, 5.0f);
                        if (!FindWall(l, length, 2.6f, 2.0f, 0f, Mode.Wall, 1, out spot)) return;
                        Commit(l, spot, 2.0f);
                        PoiFurniture.BarSet(b, Floor(l, spot.center), spot.yaw, length, Mathf.Max(2, Mathf.RoundToInt((length - 1.0f) / 0.8f)));
                        return;
                    }
                case Item.BarTable:
                    if (!FindCenter(l, 0.9f, 1.8f, 0.96f, 0.9f, out spot)) return;
                    Commit(l, spot, 0.96f);
                    PoiFurniture.Table(b, Floor(l, spot.center), spot.yaw, 0.9f, 0.9f, Swatch.WoodDark, 2);
                    return;
                case Item.Piano:
                    Wall(l, 1.58f, 0.6f, 1.34f, Mode.Wall, (s, y) => PoiFurniture.Piano(b, s, y));
                    return;
                case Item.Barrel:
                    WallLater(l, item, new Vector3(0.78f, 0.92f, 0.78f), 1, Mode.Corner, (s, y) => PoiFurniture.Barrel(b, s, b.Pick(Swatch.WoodDark, Swatch.Rust, Swatch.ClothBlue, Swatch.ClothOlive)));
                    return;
                case Item.Sacks:
                    WallLater(l, item, new Vector3(0.62f, 0.55f, 0.48f), 1, Mode.Corner, (s, y) => PoiFurniture.Sack(b, s, y));
                    return;
                case Item.Desk:
                    if (!FindWall(l, 1.4f, 1.3f, 1.0f, 0f, Mode.Wall, -1, out spot))
                    {
                        if (!FindCenter(l, 1.4f, 1.3f, 1.0f, 0.9f, out spot)) return;
                    }
                    Commit(l, spot, 1.0f);
                    PoiFurniture.Desk(b, Floor(l, spot.center), spot.yaw, b.Chance(0.6f));
                    return;
                case Item.Filing:
                    WallLater(l, item, new Vector3(0.5f, 1.3f, 0.6f), 0, Mode.Corner, (s, y) => PoiFurniture.FilingCabinet(b, s, y));
                    return;
                case Item.Locker:
                    Wall(l, 0.5f, 0.5f, 1.9f, room.kind == RoomKind.Lockers ? Mode.Corner : Mode.Wall, (s, y) => PoiFurniture.Locker(b, s, y, spec.kind == BuildingKind.PoliceStation ? Swatch.ClothNavy : b.biome == Biome.Desert ? Swatch.ClothKhaki : Swatch.ClothOlive));
                    return;
                case Item.WeaponRack:
                    Wall(l, 1.2f, 0.34f, 1.75f, Mode.Wall, (s, y) => PoiFurniture.WeaponRack(b, s, y));
                    return;
                case Item.BunkBed:
                    {
                        if (!FindWall(l, 1.02f, 2.6f, 1.6f, 0f, Mode.Wall, 1, out spot)) return;
                        Commit(l, spot, 1.6f);
                        var frame = new ItemFrame(b, Floor(l, spot.center), spot.yaw);
                        PoiFurniture.BunkBed(b, frame.At(new Vector3(0f, 0f, -0.28f)), spot.yaw, PoiStyles.Darker(Swatch.ClothOlive) == Swatch.ClothOlive ? Swatch.ClothKhaki : Swatch.ClothKhaki);
                        PoiFurniture.Footlocker(b, frame.At(new Vector3(0f, 0f, 1.02f)), spot.yaw);
                        return;
                    }
                case Item.HospitalBed:
                    {
                        if (!FindWall(l, 1.4f, 2.04f, 0.98f, 0f, Mode.Wall, -1, out spot)) return;
                        Commit(l, spot, 0.98f);
                        var frame = new ItemFrame(b, Floor(l, spot.center), spot.yaw);
                        PoiFurniture.HospitalBed(b, frame.At(new Vector3(-0.2f, 0f, 0f)), spot.yaw);
                        PoiFurniture.IvStand(b, frame.At(new Vector3(0.48f, 0f, -0.7f)));
                        return;
                    }
                case Item.MedCabinet:
                    Wall(l, 0.92f, 0.42f, 1.92f, Mode.Wall, (s, y) => PoiFurniture.MedicineCabinet(b, s, y));
                    return;
                case Item.PalletRack:
                    Wall(l, 2.4f, 1.02f, 2.62f, Mode.Wall, (s, y) => PoiFurniture.PalletRack(b, s, y, 2.4f));
                    return;
                case Item.Pallet:
                    if (!FindCenter(l, 1.2f, 0.9f, 0.9f, 1.1f, out spot)) return;
                    Commit(l, spot, 0.9f);
                    PoiFurniture.PalletStack(b, Floor(l, spot.center), spot.yaw);
                    return;
                case Item.Workbench:
                    Wall(l, 1.6f, 0.72f, 1.05f, Mode.Wall, (s, y) => PoiFurniture.Workbench(b, s, y, 1.6f));
                    return;
                case Item.ToolRack:
                    Wall(l, 1.2f, 0.18f, 1.7f, Mode.Wall, (s, y) => PoiFurniture.ToolRack(b, s, y));
                    return;
                case Item.Hay:
                    {
                        int levels = b.Next(1, 3);
                        Wall(l, 2.26f, 0.72f, levels * 0.5f, Mode.Corner, (s, y) => PoiFurniture.HayBales(b, s, y, levels));
                        return;
                    }
                case Item.Trough:
                    Wall(l, 1.6f, 0.52f, 0.52f, Mode.Wall, (s, y) => PoiFurniture.Trough(b, s, y, 1.6f));
                    return;
                case Item.NetPile:
                    if (!FindCenter(l, 1.1f, 0.9f, 0.3f, 0.9f, out spot)) return;
                    PoiFurniture.NetPile(b, Floor(l, spot.center));
                    return;
                case Item.RodRack:
                    Wall(l, 1.0f, 0.28f, 2.1f, Mode.Wall, (s, y) => PoiFurniture.RodRack(b, s, y));
                    return;
                case Item.Cot:
                    Wall(l, 2.0f, 0.84f, 0.6f, Mode.Corner, (s, y) => PoiFurniture.Cot(b, s, y + 90f));
                    return;
                case Item.Bench:
                    Wall(l, 1.6f, 0.72f, 0.9f, Mode.Wall, (s, y) => PoiProps.Bench(b, s + Quaternion.Euler(0f, y, 0f) * Vector3.forward * 0.08f, y));
                    return;
            }
        }

        static void Wall(Layout l, float width, float depth, float height, Mode mode, System.Action<Vector3, float> build)
        {
            if (!FindWall(l, width, depth, height, 0f, mode, -1, out Spot spot)) return;
            Commit(l, spot, height);
            build(Floor(l, spot.center), spot.yaw);
        }

        static float PipeTop(Layout l, Vector3 center)
        {
            BuildingPlan plan = l.plan;
            if (plan.flat) return plan.roofTop + 0.6f;
            float across = plan.ridgeAlongZ ? Mathf.Abs(center.x) : Mathf.Abs(center.z);
            float half = (plan.ridgeAlongZ ? plan.width : plan.depth) * 0.5f;
            return plan.eaveY + Mathf.Max(0f, half - across) * plan.roof.slope + 0.95f;
        }

        static bool Crate(Layout l, bool military)
        {
            Vector3 size = PoiBuild.CrateSize(military);
            const float access = 0.8f;
            if (!FindWall(l, size.x + 0.12f, size.z + 0.16f + access, 0.6f, 0.12f, Mode.Wall, -1, out Spot spot)) return false;
            Commit(l, spot, 0.6f);
            Vector3 back = Quaternion.Euler(0f, spot.yaw, 0f) * Vector3.back * (access * 0.5f);
            l.b.Crate(Floor(l, spot.center + back), spot.yaw + 180f, military);
            return true;
        }

        static void Pictures(Layout l)
        {
            if (l.room.kind == RoomKind.Warehouse || l.room.kind == RoomKind.Barn || l.room.kind == RoomKind.Shed || l.room.kind == RoomKind.Cells || l.room.kind == RoomKind.Armory || l.room.kind == RoomKind.Garage || l.room.kind == RoomKind.Lockers || l.room.kind == RoomKind.Corridor) return;
            int count = l.b.Next(0, 3);
            for (int i = 0; i < count; i++)
            {
                float width = l.b.Range(0.45f, 0.8f);
                if (!FindWall(l, width + 0.3f, 0.06f, 2.2f, 0f, Mode.Wall, -1, out Spot spot)) return;
                bool clash = false;
                for (int k = 0; k < l.placed.Count && !clash; k++) clash = l.placedHeights[k] > 1.2f && spot.rect.Overlaps(l.placed[k], 0.15f);
                if (clash) continue;
                Commit(l, spot, 0.02f);
                if (l.b.owner != null) l.b.owner.AddWallArt(l.b.World(Floor(l, spot.center) + Vector3.up * 1.6f));
                float middle = l.b.Range(1.5f, 1.75f);
                float height = width * l.b.Range(0.65f, 1.1f);
                float along = spot.side <= 1 ? spot.center.x : spot.center.z;
                l.frames.Add(new Taken { side = spot.side, from = along - width * 0.5f - 0.06f, to = along + width * 0.5f + 0.06f, bottom = middle - height * 0.5f - 0.08f, top = middle + height * 0.5f + 0.08f });
                PoiFurniture.Picture(l.b, Floor(l, spot.center) + Vector3.up * middle + Quaternion.Euler(0f, spot.yaw, 0f) * Vector3.back * 0.03f, spot.yaw, width, height);
            }
        }

        static void Nave(Layout l, BuildingSpec spec, ref int crates)
        {
            PoiBuild b = l.b;
            RoomPlan room = l.room;
            Swatch stone = b.biome == Biome.Desert ? Swatch.AdobeDark : Swatch.StoneBlock;
            float platformDepth = 2.5f;
            float platformTop = l.floor + 0.2f;
            using (b.Group("Presbiterio", PartRole.Floor))
            {
                Chancel(new ItemFrame(b, new Vector3(0f, l.floor, room.z0), 0f), room.width - 0.1f, platformDepth);
                b.Collide(new Vector3(0f, l.floor + 0.1f, room.z0 + platformDepth * 0.5f), new Vector3(room.width - 0.1f, 0.2f, platformDepth));
            }
            Vector3 altar = new Vector3(0f, platformTop, room.z0 + 1.15f);
            PoiFurniture.Altar(b, altar, 0f, stone);
            b.Crate(altar + Vector3.up * 1.06f, 180f, spec.plainAltar ? CrateKind.Normal : CrateKind.Epic);
            crates = Mathf.Max(0, crates - 1);
            PoiFurniture.WallCross(b, new Vector3(0f, l.floor + 3.0f, room.z0), 0f, 1.6f, b.biome == Biome.Tundra ? Swatch.WoodDark : Swatch.Gold);
            PoiFurniture.Lectern(b, new Vector3(room.x0 + 1.3f, platformTop, room.z0 + 1.9f), 30f);
            for (int side = -1; side <= 1; side += 2)
            {
                using (b.Group("Castical", PartRole.Furniture))
                {
                    Vector3 stand = new Vector3(side * 1.45f, platformTop, room.z0 + 1.0f);
                    PoiFurniture.CandleStand(new ItemFrame(b, stand, 0f), Vector3.zero, 1.27f);
                    b.Glow(stand + Vector3.up * 1.52f, new Vector3(0.06f, 0.1f, 0.06f), Swatch.Fire);
                    b.Collide(stand + Vector3.up * 0.75f, new Vector3(0.3f, 1.5f, 0.3f));
                }
            }
            const float aisle = 1.5f;
            const float sideAisle = 0.55f;
            float pew = (room.width - aisle - sideAisle * 2f) * 0.5f;
            if (pew < 1.2f) return;
            float first = room.z0 + platformDepth + 1.1f;
            float last = room.z1 - doorClearance - 0.45f;
            Swatch wood = b.biome == Biome.Tundra ? Swatch.WoodDark : Swatch.WoodLight;
            for (float z = first; z <= last; z += 1.0f)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    float x = side * (aisle * 0.5f + pew * 0.5f);
                    PoiFurniture.Pew(b, new Vector3(x, l.floor, z), 180f, pew, wood);
                }
            }
            if (crates > 0)
            {
                Vector3 size = PoiBuild.CrateSize(false);
                b.Crate(new Vector3(room.x1 - 0.5f, platformTop, room.z0 + platformDepth - size.z * 0.5f - 0.1f), -90f, false);
                crates--;
            }
        }

        static void Chancel(ItemFrame f, float width, float depth)
        {
            using (f.Piece(Swatch.Marble))
            {
                f.Loft(new Vector3(0f, 0f, depth * 0.5f), Quaternion.identity, Swatch.StoneBlock, Swatch.Marble, PoiShapes.capNone, stackalloc Hoop[] { new Hoop(0f, width * 0.5f, depth * 0.5f, 0f, Swatch.StoneBlock), new Hoop(0.15f, width * 0.5f, depth * 0.5f, 0f, Swatch.StoneBlock), new Hoop(0.18f, width * 0.5f, depth * 0.5f - 0.02f, 0f, Swatch.White), new Hoop(0.2f, width * 0.5f, depth * 0.5f - 0.05f, 0f, Swatch.White) });
                int columns = Mathf.Max(4, Mathf.RoundToInt(width / 0.62f));
                int rows = Mathf.Max(2, Mathf.RoundToInt((depth - 0.05f) / 0.62f));
                float cx = width / columns;
                float cz = (depth - 0.05f) / rows;
                for (int j = 0; j < rows; j++)
                {
                    for (int i = 0; i < columns; i++) f.Faces(new Vector3(((i + 0.5f) - columns * 0.5f) * cx, 0.15f, (j + 0.5f) * cz), new Vector3(cx, 0.1f, cz), (i + j) % 2 == 0 ? Swatch.Marble : Swatch.FloorTile, PoiBuild.faceTop);
                }
                f.Faces(new Vector3(0f, 0.202f, depth * 0.5f), new Vector3(1.0f, 0.012f, depth - 0.12f), Swatch.Velvet, PoiBuild.faceAll & ~PoiBuild.faceBottom);
                for (int side = -1; side <= 1; side += 2) f.Faces(new Vector3(side * 0.46f, 0.206f, depth * 0.5f), new Vector3(0.04f, 0.012f, depth - 0.12f), Swatch.Gold, PoiBuild.faceAll & ~PoiBuild.faceBottom);
            }
        }

        static void Cells(Layout l)
        {
            PoiBuild b = l.b;
            RoomPlan room = l.room;
            float depth = Mathf.Clamp(room.depth - 1.5f, 1.2f, 2.2f);
            float z = room.z0 + depth;
            float half = room.width * 0.5f;
            PoiFurniture.CellBars(b, new Vector3(room.x0 + half * 0.5f, l.floor, z), 0f, half - 0.04f, 1.15f);
            PoiFurniture.CellBars(b, new Vector3(room.x0 + half * 1.5f, l.floor, z), 0f, half - 0.04f, 1.15f);
            PoiFurniture.CellBars(b, new Vector3(room.x0 + half, l.floor, room.z0 + depth * 0.5f), 90f, depth - 0.1f, 0f);
            if (half >= (l.plan.kind == BuildingKind.PoliceStation ? 2.95f : 3.3f))
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    float cellX0 = side < 0 ? room.x0 : room.x0 + half;
                    PoiFurniture.Cot(b, new Vector3(cellX0 + 1.07f, l.floor, room.z0 + 0.45f), 90f, true);
                    Commode(b, new Vector3(cellX0 + half - 0.42f, l.floor, room.z0), 0f);
                }
            }
            l.placed.Add(new Rect(room.x0, room.x1, room.z0, z + 0.1f));
            l.placedSides.Add(1);
            l.placedHeights.Add(2.4f);
        }
    }
}
