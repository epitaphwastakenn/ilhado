using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public struct TowerSpec
    {
        public float width;
        public float depth;
        public int floors;
        public BuildingStyle style;
        public Swatch belt;
        public Swatch panel;
        public Swatch groundWall;
        public BuildingKind ground;
        public int offices;
        public int crates;
    }

    public sealed class TowerRoute
    {
        public string name;
        public int poiIndex;
        public int floors;
        public readonly List<Vector3> points = new List<Vector3>();
        public readonly List<int> levels = new List<int>();
        public Vector3 center;
        public float yaw;
        public float width;
        public float depth;
        public float roofY;
        public float groundY;
    }

    [NoAutoStaticsCleanup]
    public static partial class PoiTower
    {
        public const float storey = 3.1f;
        const float slab = 0.22f;
        const float core = 1.5f;
        const float shaft = core - 0.06f;
        const float spine = 0.1f;
        const float landing = 1.25f;
        const float run = 2.75f;
        const int steps = 8;
        const float parapet = 1.05f;
        const float hutHeight = 2.5f;
        const float hutWall = 0.2f;
        const float beltDrop = 0.25f;

        static readonly List<TowerRoute> built = new List<TowerRoute>();
        static readonly List<WallHole> holes = new List<WallHole>();

        public static IReadOnlyList<TowerRoute> routes => built;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetRoutes() => built.Clear();

        public static BuildingResult Build(PoiBuild b, Vector3 position, float yaw, TowerSpec spec)
        {
            var result = new BuildingResult();
            LoadRun.Finish(Steps(b, position, yaw, spec, result));
            return result;
        }

        public static IEnumerator<LoadPause> Steps(PoiBuild b, Vector3 position, float yaw, TowerSpec spec, BuildingResult result)
        {
            b.Frame(position, yaw);
            BuildingStyle style = spec.style;
            b.guarded = false;
            int doorwaysBefore = b.owner.doorways.Count;
            int lootBefore = b.owner.lootRooms.Count;
            BuildingPlan ground = Shell(b, spec, style);
            result.position = position;
            result.yaw = yaw;
            result.width = spec.width;
            result.depth = spec.depth;
            result.floorY = ground.floorY;
            var plans = new List<BuildingPlan>();
            float stairEnd = -ground.innerZ + landing + run;
            float roofY = ground.floorY + spec.floors * storey;
            using (b.Group("Predio", PartRole.Structure))
            {
                result.group = b.group;
                int root = b.group;
                PoiBuildings.Foundation(b, ground, style);
                Columns(b, ground, style, roofY);
                int crates = spec.crates;
                for (int k = 0; k < spec.floors; k++)
                {
                    BuildingPlan plan = Shell(b, spec, style);
                    plan.floorY = ground.floorY + k * storey;
                    plan.eaveY = plan.floorY + storey - slab;
                    plan.bottomY = ground.bottomY;
                    plan.kind = k == 0 ? spec.ground : k <= spec.offices ? BuildingKind.Office : BuildingKind.House;
                    plan.group = root;
                    Rooms(plan, spec, k, stairEnd);
                    plans.Add(plan);
                    using (b.Group("Predio andar " + (k + 1), PartRole.Structure, root)) yield return LoadPause.Run(Storey(b, plan, spec, k, stairEnd, result, crates));
                    if (crates > 0 && (k % 2 == 1 || k == 0)) crates--;
                    yield return LoadPause.slice;
                }
                using (b.Group("Predio terraco", PartRole.Structure, root)) Terrace(b, ground, spec, style, roofY, stairEnd);
                Belts(b, ground, spec, roofY);
                b.Shell(new Vector3(0f, ground.floorY, 0f), new Vector2(spec.width * 0.5f, spec.depth * 0.5f), roofY - ground.floorY);
                float hutFront = stairEnd + 1.5f + hutWall;
                b.Shell(new Vector3(0f, roofY, (hutFront - spec.depth * 0.5f) * 0.5f), new Vector2(shaft + hutWall, (hutFront + spec.depth * 0.5f) * 0.5f), hutHeight);
                PoiBuildings.Obstacles(b, plans[0]);
                b.Mark(Vector3.zero, spec.width + 0.6f, spec.depth + 0.6f, style.roof);
                b.Mark(Vector3.zero, spec.width * 0.5f, spec.depth * 0.5f, spec.belt);
            }
            result.roofTop = roofY + hutHeight + 0.3f;
            yield return LoadPause.slice;
            TerraceProps(b, ground, spec, roofY);
            if (b.owner.doorways.Count == doorwaysBefore) RegisterDoors(b, plans, roofY, stairEnd);
            if (b.owner.lootRooms.Count == lootBefore) RegisterLoot(b, plans);
            Route(b, plans, spec, roofY, stairEnd);
        }

        static IEnumerator<LoadPause> Storey(PoiBuild b, BuildingPlan plan, TowerSpec spec, int level, float stairEnd, BuildingResult result, int crates)
        {
            BuildingStyle style = spec.style;
            if (level == 0)
            {
                style.wall = spec.groundWall;
                style.wallAlt = PoiStyles.Darker(spec.groundWall);
                style.floor = Swatch.FloorTile;
                style.floorAlt = Swatch.Marble;
            }
            style = PoiLinings.Choose(b, style, level == 0 ? plan.kind : BuildingKind.House, false, plan.floorY);
            Slab(b, plan, style, plan.floorY, level > 0 ? stairEnd : float.NaN, false);
            Outer(b, plan, style);
            PoiBuildings.Partitions(b, plan, style);
            Flights(b, plan, style, stairEnd);
            if (level > 0) Balconies(b, plan, spec);
            for (int i = 0; i < plan.rooms.Count; i++)
            {
                RoomPlan room = plan.rooms[i];
                float wall = room.kind == RoomKind.Vestibule ? core + 0.16f - shaft : 0f;
                b.Room(new Vector3((room.x0 + room.x1) * 0.5f, plan.floorY, (room.z0 + room.z1) * 0.5f), new Vector2(room.width * 0.5f + wall, room.depth * 0.5f), room.name);
            }
            var interior = new BuildingSpec { kind = plan.kind, width = spec.width, depth = spec.depth, style = style };
            if (level == 0) PoiBuildings.Entrances(b, plan, style, interior, result);
            int budget = crates > 0 && (level % 2 == 1 || level == 0) ? 1 : 0;
            yield return LoadPause.slice;
            b.BeginDetail();
            for (int i = 0; i < plan.rooms.Count; i++)
            {
                PoiInteriors.Furnish(b, plan, plan.rooms[i], style, interior, ref budget, false);
                yield return LoadPause.slice;
            }
            b.EndDetail(new Vector3(0f, plan.floorY + 1.4f, 0f), Mathf.Max(spec.width, spec.depth) + 1f);
            PoiLoot.Building(b, plan, interior);
        }

        static BuildingPlan Shell(PoiBuild b, TowerSpec spec, BuildingStyle style)
        {
            var plan = new BuildingPlan { kind = spec.ground, width = spec.width, depth = spec.depth, thickness = PoiBuildings.Thickness(style.finish), wallHeight = storey - slab, flat = false };
            plan.column = plan.thickness + 0.06f;
            float halfW = spec.width * 0.5f + 0.35f;
            float halfD = spec.depth * 0.5f + 0.35f;
            float minimum = float.MaxValue;
            float maximum = float.MinValue;
            for (int i = 0; i <= 8; i++)
            {
                for (int j = 0; j <= 8; j++)
                {
                    float ground = b.GroundAt(Mathf.Lerp(-halfW, halfW, i / 8f), Mathf.Lerp(-halfD, halfD, j / 8f));
                    minimum = Mathf.Min(minimum, ground);
                    maximum = Mathf.Max(maximum, ground);
                }
            }
            plan.floorY = Mathf.Max(maximum, 0f) + 0.3f;
            plan.bottomY = minimum - 0.4f;
            plan.eaveY = plan.floorY + storey - slab;
            return plan;
        }

        static void Rooms(BuildingPlan plan, TowerSpec spec, int level, float stairEnd)
        {
            float ix = plan.innerX;
            float iz = plan.innerZ;
            float edge = core + 0.06f;
            float side = ix - edge;
            bool grand = side > 5.2f;
            float divide = grand ? 0.7f : -0.4f;
            float entry = divide + 1.5f;
            plan.rooms.Add(new RoomPlan { kind = RoomKind.Vestibule, x0 = -shaft, x1 = shaft, z0 = stairEnd, z1 = iz, name = "Corredor" });
            plan.front.Add(DoorHole(0f, level == 0 ? 1.3f : PoiBuildings.doorWidth));
            plan.back.Add(new WallHole { center = 0f, width = 0.9f + PoiWalls.frameWidth * 2f, bottom = 1.95f, top = 2.7f, style = HoleStyle.Small });
            for (int s = -1; s <= 1; s += 2)
            {
                float x0 = s < 0 ? -ix : edge;
                float x1 = s < 0 ? -edge : ix;
                var wall = new PartitionPlan { alongX = false, at = s * core, from = -iz, to = iz };
                wall.holes.Add(new WallHole { center = entry, width = 1.0f + 0.14f, bottom = 0f, top = 2.2f, style = level == 0 ? HoleStyle.Passage : HoleStyle.Door });
                plan.partitions.Add(wall);
                bool office = level > 0 && level <= spec.offices;
                bool shop = level == 0 && s < 0;
                RoomKind front = shop ? RoomKind.Shop : level == 0 ? spec.ground == BuildingKind.Bar ? RoomKind.Bar : RoomKind.Office : office ? RoomKind.Office : RoomKind.Living;
                RoomKind back = level == 0 ? RoomKind.Storage : office ? RoomKind.Office : RoomKind.Bedroom;
                plan.rooms.Add(new RoomPlan { kind = front, x0 = x0, x1 = x1, z0 = divide + 0.06f, z1 = iz, name = RoomName(front) });
                var across = new PartitionPlan { alongX = true, at = divide, from = x0, to = x1 };
                if (grand && level > 0)
                {
                    float middle = s < 0 ? x1 - side * 0.46f : x0 + side * 0.46f;
                    plan.partitions.Add(new PartitionPlan { alongX = false, at = middle, from = -iz, to = divide - 0.06f });
                    RoomKind nearCore = office ? RoomKind.Storage : RoomKind.Kitchen;
                    RoomKind low = s < 0 ? back : nearCore;
                    RoomKind high = s < 0 ? nearCore : back;
                    plan.rooms.Add(new RoomPlan { kind = low, x0 = x0, x1 = middle - 0.06f, z0 = -iz, z1 = divide - 0.06f, name = RoomName(low) });
                    plan.rooms.Add(new RoomPlan { kind = high, x0 = middle + 0.06f, x1 = x1, z0 = -iz, z1 = divide - 0.06f, name = RoomName(high) });
                    across.holes.Add(PassageHole(middle - 0.95f));
                    across.holes.Add(PassageHole(middle + 0.95f));
                }
                else
                {
                    plan.rooms.Add(new RoomPlan { kind = back, x0 = x0, x1 = x1, z0 = -iz, z1 = divide - 0.06f, name = RoomName(back) });
                    across.holes.Add(PassageHole(s < 0 ? x0 + side * 0.42f : x1 - side * 0.42f));
                }
                plan.partitions.Add(across);
                float center = (x0 + x1) * 0.5f;
                if (level == 0)
                {
                    float display = Mathf.Min(2f, side * 0.5f - 0.95f);
                    plan.front.Add(DoorHole(center, 1.2f));
                    if (display <= 0.9f) continue;
                    for (int k = -1; k <= 1; k += 2) plan.front.Add(new WallHole { center = center + k * (0.95f + display * 0.5f), width = display, bottom = 0.55f, top = 2.45f, style = HoleStyle.Display });
                }
                else if (!office && (grand || (level + (s > 0 ? 1 : 0)) % 2 == 0))
                {
                    plan.front.Add(DoorHole(center, 1.2f));
                }
            }
            for (int r = 1; r < plan.rooms.Count; r++)
            {
                RoomPlan room = plan.rooms[r];
                if (level > 0 && room.z1 >= iz - 0.01f) PoiBuildings.WindowsOn(plan, 0, room.x0 + 0.5f, room.x1 - 0.5f, HoleStyle.Window, 1.2f, 0.95f, 2.25f, 2.0f);
                if (room.z0 <= -iz + 0.01f) PoiBuildings.WindowsOn(plan, 1, room.x0 + 0.55f, room.x1 - 0.55f, HoleStyle.Window, 1.1f, 0.95f, 2.25f, 2.4f);
                if (room.x0 <= -ix + 0.01f) PoiBuildings.WindowsOn(plan, 2, room.z0 + 0.7f, room.z1 - 0.7f, HoleStyle.Window, 1.1f, 0.95f, 2.25f, 2.6f);
                if (room.x1 >= ix - 0.01f) PoiBuildings.WindowsOn(plan, 3, room.z0 + 0.7f, room.z1 - 0.7f, HoleStyle.Window, 1.1f, 0.95f, 2.25f, 2.6f);
            }
        }

        static WallHole DoorHole(float center, float clear) => new WallHole { center = center, width = clear + PoiWalls.frameWidth * 2f, bottom = 0f, top = PoiBuildings.doorTop, style = HoleStyle.Door, leafRight = center > 0f };

        static WallHole PassageHole(float center) => new WallHole { center = center, width = 1.0f + 0.14f, bottom = 0f, top = 2.2f, style = HoleStyle.Passage };

        static string RoomName(RoomKind kind)
        {
            switch (kind)
            {
                case RoomKind.Shop: return "Loja";
                case RoomKind.Storage: return "Estoque";
                case RoomKind.Bar: return "Salao";
                case RoomKind.Office: return "Escritorio";
                case RoomKind.Kitchen: return "Cozinha";
                case RoomKind.Bedroom: return "Quarto";
                default: return "Sala";
            }
        }

        static void Columns(PoiBuild b, BuildingPlan plan, BuildingStyle style, float roofY)
        {
            float cx = plan.width * 0.5f - plan.thickness * 0.5f;
            float cz = plan.depth * 0.5f - plan.thickness * 0.5f;
            for (int sx = -1; sx <= 1; sx += 2)
            {
                for (int sz = -1; sz <= 1; sz += 2)
                {
                    float from = plan.floorY - PoiBuildings.floorThickness;
                    for (float level = plan.floorY + storey; level <= roofY + 0.01f; level += storey)
                    {
                        PoiWalls.Corner(b, new Vector3(sx * cx, 0f, sz * cz), plan.column, from, level - beltDrop, style, new Vector2(sx, sz));
                        from = level - beltDrop;
                    }
                    PoiWalls.Corner(b, new Vector3(sx * cx, 0f, sz * cz), plan.column, from, roofY + parapet - 0.04f, style, new Vector2(sx, sz));
                }
            }
        }

        static void Outer(PoiBuild b, BuildingPlan plan, BuildingStyle style)
        {
            for (int side = 0; side < 4; side++)
            {
                WallSpec wall = PoiBuildings.SideWall(plan, side);
                wall.bottom = plan.floorY - PoiBuildings.floorThickness;
                wall.top = wall.bottom + storey;
                wall.topVisible = false;
                wall.gableRise = 0f;
                float origin = side <= 1 ? wall.start.x : wall.start.z;
                holes.Clear();
                List<WallHole> source = plan.Side(side);
                for (int i = 0; i < source.Count; i++)
                {
                    WallHole hole = source[i];
                    hole.center -= origin;
                    hole.bottom += plan.floorY;
                    hole.top += plan.floorY;
                    if (side == 1 || side == 2) hole.leafRight = !hole.leafRight;
                    holes.Add(hole);
                }
                PoiWalls.Build(b, wall, style, holes);
            }
        }

        static void Slab(PoiBuild b, BuildingPlan plan, BuildingStyle style, float top, float stairEnd, bool roof)
        {
            float ix = plan.innerX;
            float iz = plan.innerZ;
            using (b.Role(roof ? PartRole.Roof : PartRole.Floor))
            {
                if (float.IsNaN(stairEnd))
                {
                    Tiles(b, style, top, new Vector2(-ix, -iz), new Vector2(ix, iz), false, false);
                    return;
                }
                Tiles(b, style, top, new Vector2(-ix, -iz), new Vector2(-shaft, iz), true, false);
                Tiles(b, style, top, new Vector2(shaft, -iz), new Vector2(ix, iz), true, false);
                Tiles(b, style, top, new Vector2(-shaft, stairEnd), new Vector2(shaft, iz), true, true);
                float y = top - slab * 0.5f;
                b.Faces(new Vector3(-shaft - 0.05f, y, (stairEnd - iz) * 0.5f), Quaternion.identity, new Vector3(0.1f, slab, stairEnd + iz), style.inner, PoiBuild.faceRight);
                b.Faces(new Vector3(shaft + 0.05f, y, (stairEnd - iz) * 0.5f), Quaternion.identity, new Vector3(0.1f, slab, stairEnd + iz), style.inner, PoiBuild.faceLeft);
            }
        }

        static void Tiles(
            PoiBuild b,
            BuildingStyle style,
            float top,
            Vector2 low,
            Vector2 high,
            bool upper,
            bool lip)
        {
            float height = upper ? slab : PoiBuildings.floorThickness;
            float y = top - height * 0.5f;
            Vector2 span = high - low;
            bool planks = style.floor == Swatch.PlankLight || style.floor == Swatch.PlankDark;
            int columns = planks ? 1 : Mathf.Max(1, Mathf.RoundToInt(span.x / 0.95f));
            int rows = Mathf.Max(1, Mathf.RoundToInt(span.y / (planks ? 0.4f : 0.95f)));
            float cx = span.x / columns;
            float cz = span.y / rows;
            for (int j = 0; j < rows; j++)
            {
                for (int i = 0; i < columns; i++)
                {
                    bool alternate = planks ? j % 3 == 1 : (i + j) % 2 == 1;
                    b.Faces(new Vector3(low.x + (i + 0.5f) * cx, y, low.y + (j + 0.5f) * cz), Quaternion.identity, new Vector3(cx, height, cz), alternate ? style.floorAlt : style.floor, PoiBuild.faceTop);
                }
            }
            if (!upper) return;
            var center = new Vector3((low.x + high.x) * 0.5f, y, (low.y + high.y) * 0.5f);
            var size = new Vector3(span.x, height, span.y);
            b.Faces(center, Quaternion.identity, size, style.inner, lip ? PoiBuild.faceBottom | PoiBuild.faceBack : PoiBuild.faceBottom);
            b.Collide(center, size);
        }

        static void Flights(PoiBuild b, BuildingPlan plan, BuildingStyle style, float stairEnd)
        {
            float low = plan.floorY;
            float half = storey * 0.5f;
            float width = shaft - spine;
            float middle = (shaft + spine) * 0.5f;
            float back = -plan.innerZ;
            float tread = run / steps;
            float rise = half / steps;
            Swatch step = b.biome == Biome.Desert ? Swatch.Clay : Swatch.Concrete;
            Swatch edge = b.biome == Biome.Desert ? Swatch.AdobeDark : Swatch.ConcreteDark;
            using (b.Role(PartRole.Floor))
            {
                for (int i = 0; i < steps; i++)
                {
                    float top = rise * (i + 1);
                    float thick = i == 0 ? rise : rise + 0.12f;
                    b.Box(new Vector3(-middle, low + top - thick * 0.5f, stairEnd - tread * (i + 0.5f)), new Vector3(width, thick, tread), i % 2 == 0 ? step : edge);
                    b.Box(new Vector3(middle, low + half + top - (rise + 0.12f) * 0.5f, stairEnd - run + tread * (i + 0.5f)), new Vector3(width, rise + 0.12f, tread), i % 2 == 0 ? step : edge);
                }
                b.Box(new Vector3(0f, low + half - 0.1f, back + landing * 0.5f), new Vector3(shaft * 2f, 0.2f, landing), edge);
                b.Box(new Vector3(0f, low + storey * 0.5f, stairEnd - run * 0.5f), new Vector3(spine * 2f, storey, run), style.inner);
            }
            b.Collide(new Vector3(0f, low + half - 0.1f, back + (landing + tread * 0.5f) * 0.5f), new Vector3(shaft * 2f, 0.2f, landing + tread * 0.5f));
            b.Collide(new Vector3(0f, low + storey * 0.5f, stairEnd - run * 0.5f), new Vector3(spine * 2f, storey, run));
            b.Collide(new Vector3(middle, low + storey - 0.1f, stairEnd - tread * 0.25f), new Vector3(width, 0.2f, tread * 0.5f));
            float angle = Mathf.Atan2(half, run) * Mathf.Rad2Deg;
            float length = Mathf.Sqrt(half * half + run * run);
            const float thickness = 0.12f;
            for (int side = -1; side <= 1; side += 2)
            {
                var foot = new Vector3(side * middle, side < 0 ? low : low + half, side < 0 ? stairEnd + tread * 0.5f : stairEnd - run - tread * 0.5f);
                Quaternion ramp = Quaternion.Euler(0f, side < 0 ? 180f : 0f, 0f) * Quaternion.Euler(-angle, 0f, 0f);
                b.CollideRotated(foot + ramp * new Vector3(0f, -thickness * 0.5f, length * 0.5f), ramp, new Vector3(width, thickness, length));
            }
        }

        static void Balconies(PoiBuild b, BuildingPlan plan, TowerSpec spec)
        {
            const float depth = 1.3f;
            const float rail = 0.92f;
            for (int i = 0; i < plan.front.Count; i++)
            {
                WallHole hole = plan.front[i];
                if (!hole.isDoor) continue;
                float width = Mathf.Abs(hole.center) < 0.1f ? 2.5f : Mathf.Min(3.4f, plan.innerX - core - 0.4f);
                float z0 = plan.depth * 0.5f;
                float top = plan.floorY - 0.04f;
                using (b.Group("Sacada", PartRole.Structure, true))
                {
                    var center = new Vector3(hole.center, top - 0.09f, z0 + depth * 0.5f);
                    using (b.Role(PartRole.Floor)) b.Box(center, new Vector3(width, 0.18f, depth), Swatch.Concrete);
                    b.Collide(center, new Vector3(width, 0.18f, depth));
                    PoiFacade.BalconyPanel(new ItemFrame(b, new Vector3(hole.center, top + rail * 0.5f, z0 + depth - 0.05f), 0f), width, rail, spec.panel, spec.belt);
                    b.Box(new Vector3(hole.center, top + rail + 0.035f, z0 + depth - 0.05f), new Vector3(width + 0.04f, 0.07f, 0.14f), spec.belt);
                    b.Collide(new Vector3(hole.center, top + (rail + 0.07f) * 0.5f, z0 + depth - 0.05f), new Vector3(width, rail + 0.07f, 0.1f));
                    for (int side = -1; side <= 1; side += 2)
                    {
                        float x = hole.center + side * (width * 0.5f - 0.04f);
                        PoiFacade.BalconyPanel(new ItemFrame(b, new Vector3(x, top + rail * 0.5f, z0 + (depth - 0.09f) * 0.5f), 90f), depth - 0.09f, rail, spec.panel, spec.belt);
                        b.Box(new Vector3(x, top + rail + 0.035f, z0 + (depth - 0.12f) * 0.5f), new Vector3(0.12f, 0.07f, depth - 0.12f), spec.belt);
                        b.Collide(new Vector3(x, top + (rail + 0.07f) * 0.5f, z0 + depth * 0.5f), new Vector3(0.1f, rail + 0.07f, depth));
                    }
                }
            }
        }

        static void Belts(PoiBuild b, BuildingPlan plan, TowerSpec spec, float roofY)
        {
            const float reach = 0.16f;
            const float inset = 0.05f;
            for (float level = plan.floorY + storey; level <= roofY + 0.01f; level += storey)
            {
                float y = level - beltDrop;
                for (int side = -1; side <= 1; side += 2)
                {
                    b.Box(new Vector3(0f, y, side * (plan.depth * 0.5f + (reach - inset) * 0.5f)), new Vector3(plan.width + reach * 2f, 0.21f, reach + inset), spec.belt);
                    b.Box(new Vector3(side * (plan.width * 0.5f + (reach - inset) * 0.5f), y, 0f), new Vector3(reach + inset, 0.21f, plan.depth - inset * 2f), spec.belt);
                }
            }
        }
    }
}
