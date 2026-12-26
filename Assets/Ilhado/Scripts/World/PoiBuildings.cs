using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum BuildingKind : byte
    {
        House,
        Cabin,
        Shop,
        Bar,
        Church,
        Barn,
        Warehouse,
        Police,
        Clinic,
        Station,
        Barracks,
        Shed,
        FishHut,
        Storage,
        Office,
        Bunker,
        PoliceStation
    }

    public enum RoomKind : byte
    {
        Studio,
        Living,
        Kitchen,
        Bedroom,
        Shop,
        Storage,
        Bar,
        Nave,
        Vestibule,
        Office,
        Cells,
        Ward,
        Barracks,
        Barn,
        Warehouse,
        Hut,
        Shed,
        Command,
        Lobby,
        Lockers,
        Armory,
        Garage,
        Corridor
    }

    public struct BuildingSpec
    {
        public BuildingKind kind;
        public float width;
        public float depth;
        public float wallHeight;
        public BuildingStyle style;
        public int crates;
        public bool military;
        public string sign;
        public bool porch;
        public bool noChimney;
        public bool plainAltar;
        public LootTag loot;
    }

    public sealed class RoomPlan
    {
        public RoomKind kind;
        public float x0;
        public float x1;
        public float z0;
        public float z1;
        public string name;

        public float width => x1 - x0;
        public float depth => z1 - z0;
        public Vector3 center => new Vector3((x0 + x1) * 0.5f, 0f, (z0 + z1) * 0.5f);
    }

    public sealed class PartitionPlan
    {
        public bool alongX;
        public float at;
        public float from;
        public float to;
        public readonly List<WallHole> holes = new List<WallHole>();
    }

    public sealed class BuildingPlan
    {
        public BuildingKind kind;
        public float width;
        public float depth;
        public float thickness;
        public float wallHeight;
        public float floorY;
        public float bottomY;
        public float column;
        public bool ridgeAlongZ;
        public bool flat;
        public int group;
        public int chimneySide;
        public float chimneyAt;
        public float roofTop;
        public float eaveY;
        public RoofInfo roof;
        public readonly List<RoomPlan> rooms = new List<RoomPlan>();
        public readonly List<WallHole> front = new List<WallHole>();
        public readonly List<WallHole> back = new List<WallHole>();
        public readonly List<WallHole> left = new List<WallHole>();
        public readonly List<WallHole> right = new List<WallHole>();
        public readonly List<PartitionPlan> partitions = new List<PartitionPlan>();

        public float innerX => width * 0.5f - thickness;
        public float innerZ => depth * 0.5f - thickness;

        public List<WallHole> Side(int side)
        {
            switch (side)
            {
                case 0: return front;
                case 1: return back;
                case 2: return left;
                default: return right;
            }
        }
    }

    public sealed class BuildingResult
    {
        public Vector3 position;
        public float yaw;
        public float floorY;
        public float width;
        public float depth;
        public float roofTop;
        public int group;
        public readonly List<Vector3> doors = new List<Vector3>();
        public readonly List<Vector3> doorNormals = new List<Vector3>();
    }

    [NoAutoStaticsCleanup]
    public static partial class PoiBuildings
    {
        public const float floorThickness = 0.14f;
        public const float doorWidth = 1.2f;
        public const float doorTop = 2.3f;
        public const float windowBottom = 0.95f;
        public const float windowTop = 2.2f;
        static readonly List<WallHole> scratch = new List<WallHole>();

        public static string Name(BuildingKind kind)
        {
            switch (kind)
            {
                case BuildingKind.Cabin: return "Cabana";
                case BuildingKind.Shop: return "Loja";
                case BuildingKind.Bar: return "Bar";
                case BuildingKind.Church: return "Igreja";
                case BuildingKind.Barn: return "Celeiro";
                case BuildingKind.Warehouse: return "Galpao";
                case BuildingKind.Police: return "Policia";
                case BuildingKind.Clinic: return "Clinica";
                case BuildingKind.Station: return "Posto";
                case BuildingKind.Barracks: return "Alojamento";
                case BuildingKind.Shed: return "Barracao";
                case BuildingKind.FishHut: return "Choupana";
                case BuildingKind.Storage: return "Armazem";
                case BuildingKind.Office: return "Escritorio";
                case BuildingKind.Bunker: return "Bunker";
                case BuildingKind.PoliceStation: return "Delegacia";
                default: return "Casa";
            }
        }

        public static BuildingResult Build(PoiBuild b, Vector3 position, float yaw, BuildingSpec spec)
        {
            var result = new BuildingResult();
            LoadRun.Finish(Steps(b, position, yaw, spec, result));
            return result;
        }

        public static IEnumerator<LoadPause> Steps(PoiBuild b, Vector3 position, float yaw, BuildingSpec spec, BuildingResult result)
        {
            b.Frame(position, yaw);
            b.guarded = Guarded(b, spec);
            BuildingStyle style = spec.style;
            BuildingPlan plan = Plan(b, spec, style);
            style = PoiLinings.Choose(b, style, spec.kind, spec.military, plan.floorY);
            result.position = position;
            result.yaw = yaw;
            result.width = plan.width;
            result.depth = plan.depth;
            using (b.Group(Name(spec.kind), PartRole.Structure))
            {
                result.group = b.group;
                plan.group = b.group;
                Foundation(b, plan, style);
                Floor(b, plan, style);
                Corners(b, plan, style);
                Walls(b, plan, style);
                yield return LoadPause.slice;
                Partitions(b, plan, style);
                Roof(b, plan, style);
                yield return LoadPause.slice;
                if (style.chimney && !spec.noChimney && plan.chimneySide != 0) Chimney(b, plan, style);
                Entrances(b, plan, style, spec, result);
                Extras(b, plan, style, spec);
                b.Shell(new Vector3(0f, plan.floorY, 0f), new Vector2(plan.width * 0.5f, plan.depth * 0.5f), plan.roofTop - plan.floorY);
                int crates = spec.crates;
                for (int i = 0; i < plan.rooms.Count; i++)
                {
                    RoomPlan room = plan.rooms[i];
                    b.Room(new Vector3((room.x0 + room.x1) * 0.5f, plan.floorY, (room.z0 + room.z1) * 0.5f), new Vector2(room.width * 0.5f, room.depth * 0.5f), room.name);
                }
                yield return LoadPause.slice;
                b.BeginDetail();
                for (int i = 0; i < plan.rooms.Count; i++)
                {
                    PoiInteriors.Furnish(b, plan, plan.rooms[i], style, spec, ref crates, i == plan.rooms.Count - 1);
                    yield return LoadPause.slice;
                }
                b.EndDetail(new Vector3(0f, plan.floorY + 1.4f, 0f), Mathf.Max(plan.width, plan.depth) + 1f);
                PoiLoot.Building(b, plan, spec);
                Obstacles(b, plan);
                b.Mark(Vector3.zero, plan.width + 0.6f, plan.depth + 0.6f, plan.flat ? style.wall : style.roof);
            }
            result.floorY = plan.floorY;
            result.roofTop = plan.roofTop;
        }

        static bool Guarded(PoiBuild b, BuildingSpec spec) => spec.kind == BuildingKind.Barracks || spec.kind == BuildingKind.Bunker || b.site != null && (b.site.info.kind == PoiKind.Military || b.site.info.kind == PoiKind.Airfield);

        public static BuildingPlan Plan(PoiBuild b, BuildingSpec spec, BuildingStyle style)
        {
            var plan = new BuildingPlan { kind = spec.kind, width = spec.width, depth = spec.depth };
            plan.thickness = Thickness(style.finish);
            plan.wallHeight = spec.wallHeight > 0f ? spec.wallHeight : DefaultHeight(spec.kind);
            plan.column = style.finish == WallFinish.Logs ? 0f : plan.thickness + 0.06f;
            plan.flat = style.roofKind == RoofKind.Flat;
            plan.ridgeAlongZ = spec.kind == BuildingKind.Church || spec.kind == BuildingKind.Barn;
            float halfW = spec.width * 0.5f + 0.35f;
            float halfD = spec.depth * 0.5f + 0.35f;
            float minimum = float.MaxValue;
            float maximum = float.MinValue;
            for (float x = -halfW; x <= halfW + 0.01f; x += Mathf.Max(0.6f, halfW / 4f))
            {
                for (float z = -halfD; z <= halfD + 0.01f; z += Mathf.Max(0.6f, halfD / 4f))
                {
                    float ground = b.GroundAt(x, z);
                    minimum = Mathf.Min(minimum, ground);
                    maximum = Mathf.Max(maximum, ground);
                }
            }
            plan.floorY = Mathf.Max(maximum, 0f) + 0.24f;
            plan.bottomY = minimum - 0.4f;
            plan.eaveY = plan.floorY + plan.wallHeight;
            plan.chimneyAt = -plan.innerZ + 1.0f;
            switch (spec.kind)
            {
                case BuildingKind.House:
                    PlanHouse(b, plan, style);
                    break;
                case BuildingKind.Shop:
                case BuildingKind.Station:
                case BuildingKind.Bar:
                    PlanShop(b, plan, spec.kind);
                    break;
                case BuildingKind.Church:
                    PlanChurch(b, plan);
                    break;
                case BuildingKind.Barn:
                    PlanBarn(b, plan);
                    break;
                case BuildingKind.Warehouse:
                case BuildingKind.Storage:
                    PlanWarehouse(b, plan, spec.kind);
                    break;
                case BuildingKind.Police:
                case BuildingKind.Clinic:
                case BuildingKind.Office:
                    PlanCivic(b, plan, spec.kind);
                    break;
                case BuildingKind.Barracks:
                    PlanBarracks(b, plan);
                    break;
                case BuildingKind.Bunker:
                    PlanBunker(b, plan);
                    break;
                case BuildingKind.PoliceStation:
                    PlanStation(plan);
                    break;
                default:
                    PlanSingle(b, plan, spec.kind, style);
                    break;
            }
            if (style.chimney && !spec.noChimney && plan.chimneySide == 0 && !plan.flat) plan.chimneySide = b.Chance(0.5f) ? 2 : 3;
            ReserveChimney(plan);
            return plan;
        }

        public static float Thickness(WallFinish finish)
        {
            switch (finish)
            {
                case WallFinish.Logs: return 0.26f;
                case WallFinish.Adobe: return 0.36f;
                case WallFinish.Stone: return 0.32f;
                case WallFinish.Concrete: return 0.26f;
                default: return 0.2f;
            }
        }

        static float DefaultHeight(BuildingKind kind)
        {
            switch (kind)
            {
                case BuildingKind.Cabin:
                case BuildingKind.FishHut: return 2.6f;
                case BuildingKind.Shed: return 2.4f;
                case BuildingKind.Shop:
                case BuildingKind.Bar:
                case BuildingKind.Station: return 3.2f;
                case BuildingKind.Church: return 4.6f;
                case BuildingKind.Barn: return 3.4f;
                case BuildingKind.Warehouse: return 4.4f;
                case BuildingKind.Storage: return 3.4f;
                case BuildingKind.Bunker: return 2.6f;
                case BuildingKind.PoliceStation: return 3.4f;
                default: return 2.9f;
            }
        }

        static void PlanHouse(PoiBuild b, BuildingPlan plan, BuildingStyle style)
        {
            float ix = plan.innerX;
            float iz = plan.innerZ;
            float inner = ix * 2f;
            float bedroom = Mathf.Clamp(inner * 0.36f, 2.7f, 3.3f);
            if (inner < 6.2f)
            {
                plan.rooms.Add(new RoomPlan { kind = RoomKind.Studio, x0 = -ix, x1 = ix, z0 = -iz, z1 = iz, name = "Sala" });
                Door(plan.front, b.Range(-ix * 0.25f, ix * 0.25f));
            }
            else if (inner < 8.6f || iz * 2f < 5.4f)
            {
                float split = -ix + bedroom;
                plan.rooms.Add(new RoomPlan { kind = RoomKind.Bedroom, x0 = -ix, x1 = split - 0.06f, z0 = -iz, z1 = iz, name = "Quarto" });
                plan.rooms.Add(new RoomPlan { kind = inner < 7.4f ? RoomKind.Studio : RoomKind.Living, x0 = split + 0.06f, x1 = ix, z0 = -iz, z1 = iz, name = "Sala" });
                Partition(plan, false, split, -iz, iz, iz - 0.85f);
                Door(plan.front, Mathf.Clamp((split + ix) * 0.5f + 0.2f, split + 1.6f, ix - 0.9f));
            }
            else
            {
                float split = -ix + bedroom;
                float kitchenDepth = Mathf.Clamp(iz * 2f * 0.42f, 2.6f, 3.2f);
                float divide = -iz + kitchenDepth;
                plan.rooms.Add(new RoomPlan { kind = RoomKind.Bedroom, x0 = -ix, x1 = split - 0.06f, z0 = -iz, z1 = iz, name = "Quarto" });
                plan.rooms.Add(new RoomPlan { kind = RoomKind.Living, x0 = split + 0.06f, x1 = ix, z0 = divide + 0.06f, z1 = iz, name = "Sala" });
                plan.rooms.Add(new RoomPlan { kind = RoomKind.Kitchen, x0 = split + 0.06f, x1 = ix, z0 = -iz, z1 = divide - 0.06f, name = "Cozinha" });
                Partition(plan, false, split, -iz, iz, iz - 0.85f);
                Partition(plan, true, divide, split + 0.06f, ix, ix - 0.85f);
                Door(plan.front, Mathf.Clamp((split + ix) * 0.5f, split + 1.7f, ix - 1.0f));
            }
            plan.chimneySide = style.chimney ? 2 : 0;
            if (plan.chimneySide == 2 && plan.rooms[0].kind == RoomKind.Bedroom && plan.rooms.Count > 1) plan.chimneySide = 3;
            Windows(b, plan, HoleStyle.Window, 1.1f, windowBottom, windowTop, 2.6f);
        }

        static void PlanSingle(PoiBuild b, BuildingPlan plan, BuildingKind kind, BuildingStyle style)
        {
            float ix = plan.innerX;
            float iz = plan.innerZ;
            RoomKind room = kind == BuildingKind.Shed ? RoomKind.Shed : kind == BuildingKind.FishHut ? RoomKind.Hut : RoomKind.Studio;
            plan.rooms.Add(new RoomPlan { kind = room, x0 = -ix, x1 = ix, z0 = -iz, z1 = iz, name = kind == BuildingKind.Shed ? "Barracao" : "Cabana" });
            float door = ix > 2.2f ? b.Range(-ix * 0.3f, ix * 0.3f) : 0f;
            Door(plan.front, door, kind == BuildingKind.Shed ? Mathf.Min(doorWidth, ix * 2f - 0.4f) : doorWidth, doorTop, HoleStyle.Door);
            plan.chimneySide = style.chimney && kind == BuildingKind.Cabin ? (b.Chance(0.5f) ? 2 : 3) : 0;
            if (kind == BuildingKind.Shed) return;
            Windows(b, plan, HoleStyle.Window, kind == BuildingKind.FishHut ? 0.8f : 1.0f, windowBottom, windowTop - 0.1f, 2.4f);
        }

        static void PlanShop(PoiBuild b, BuildingPlan plan, BuildingKind kind)
        {
            float ix = plan.innerX;
            float iz = plan.innerZ;
            bool storage = iz * 2f >= 6.4f && kind != BuildingKind.Bar;
            float divide = -iz + 2.1f;
            plan.rooms.Add(new RoomPlan { kind = kind == BuildingKind.Bar ? RoomKind.Bar : RoomKind.Shop, x0 = -ix, x1 = ix, z0 = storage ? divide + 0.06f : -iz, z1 = iz, name = kind == BuildingKind.Bar ? "Salao" : "Loja" });
            if (storage)
            {
                plan.rooms.Add(new RoomPlan { kind = RoomKind.Storage, x0 = -ix, x1 = ix, z0 = -iz, z1 = divide - 0.06f, name = "Estoque" });
                Partition(plan, true, divide, -ix, ix, ix - 0.85f);
            }
            if (kind == BuildingKind.Bar) Door(plan.front, 0f, 1.5f, doorTop + 0.1f, HoleStyle.WideDoor);
            else Door(plan.front, 0f, doorWidth, doorTop, HoleStyle.Door);
            float display = Mathf.Min(2.4f, ix - 1.25f);
            if (display > 1.2f)
            {
                for (int side = -1; side <= 1; side += 2) plan.front.Add(new WallHole { center = side * (0.95f + display * 0.5f + 0.12f), width = display, bottom = 0.55f, top = 2.45f, style = kind == BuildingKind.Bar ? HoleStyle.Window : HoleStyle.Display });
            }
            for (int side = 2; side <= 3; side++) WindowsOn(plan, side, storage ? divide + 0.5f : -iz + 0.6f, iz - 0.6f, HoleStyle.Window, 1.1f, windowBottom + 0.2f, windowTop + 0.2f, 2.8f);
        }

        static void PlanChurch(PoiBuild b, BuildingPlan plan)
        {
            float ix = plan.innerX;
            float iz = plan.innerZ;
            plan.rooms.Add(new RoomPlan { kind = RoomKind.Nave, x0 = -ix, x1 = ix, z0 = -iz, z1 = iz, name = "Nave" });
            plan.front.Add(new WallHole { center = 0f, width = 1.9f, bottom = 0f, top = 2.9f, style = HoleStyle.Gap });
            for (int side = 2; side <= 3; side++) WindowsOn(plan, side, -iz + 2.4f, iz - 0.9f, HoleStyle.Tall, 0.9f, 1.45f, 3.7f, 2.4f);
        }

        static void PlanBarn(PoiBuild b, BuildingPlan plan)
        {
            float ix = plan.innerX;
            float iz = plan.innerZ;
            plan.rooms.Add(new RoomPlan { kind = RoomKind.Barn, x0 = -ix, x1 = ix, z0 = -iz, z1 = iz, name = "Celeiro" });
            plan.front.Add(new WallHole { center = 0f, width = 3.2f, bottom = 0f, top = 3.1f, style = HoleStyle.Roller });
            plan.back.Add(new WallHole { center = ix * 0.45f, width = doorWidth + PoiWalls.frameWidth * 2f, bottom = 0f, top = doorTop, style = HoleStyle.Door });
            for (int side = 2; side <= 3; side++) WindowsOn(plan, side, -iz + 1.6f, iz - 1.6f, HoleStyle.Small, 0.8f, 1.9f, 2.6f, 3.6f);
        }

        static void PlanWarehouse(PoiBuild b, BuildingPlan plan, BuildingKind kind)
        {
            float ix = plan.innerX;
            float iz = plan.innerZ;
            plan.rooms.Add(new RoomPlan { kind = RoomKind.Warehouse, x0 = -ix, x1 = ix, z0 = -iz, z1 = iz, name = kind == BuildingKind.Storage ? "Armazem" : "Galpao" });
            float big = Mathf.Min(3.4f, ix * 2f - 3.2f);
            plan.front.Add(new WallHole { center = -ix * 0.25f, width = big, bottom = 0f, top = Mathf.Min(3.4f, plan.wallHeight - 0.5f), style = HoleStyle.Roller });
            float small = Mathf.Min(ix - 0.9f, -ix * 0.25f + big * 0.5f + 1.5f);
            plan.front.Add(new WallHole { center = small, width = doorWidth + PoiWalls.frameWidth * 2f, bottom = 0f, top = doorTop, style = HoleStyle.Door });
            for (int side = 2; side <= 3; side++) WindowsOn(plan, side, -iz + 1.0f, iz - 1.0f, HoleStyle.Small, 1.2f, plan.wallHeight - 1.5f, plan.wallHeight - 0.6f, 3.2f);
            WindowsOn(plan, 1, -ix + 1.0f, ix - 1.0f, HoleStyle.Small, 1.2f, plan.wallHeight - 1.5f, plan.wallHeight - 0.6f, 3.4f);
        }

        static void PlanCivic(PoiBuild b, BuildingPlan plan, BuildingKind kind)
        {
            float ix = plan.innerX;
            float iz = plan.innerZ;
            float divide = -iz + Mathf.Clamp(iz * 2f * 0.42f, 2.4f, 3.2f);
            RoomKind backRoom = kind == BuildingKind.Police ? RoomKind.Cells : kind == BuildingKind.Clinic ? RoomKind.Ward : RoomKind.Office;
            RoomKind frontRoom = kind == BuildingKind.Clinic ? RoomKind.Office : RoomKind.Office;
            plan.rooms.Add(new RoomPlan { kind = frontRoom, x0 = -ix, x1 = ix, z0 = divide + 0.06f, z1 = iz, name = kind == BuildingKind.Clinic ? "Recepcao" : "Escritorio" });
            plan.rooms.Add(new RoomPlan { kind = backRoom, x0 = -ix, x1 = ix, z0 = -iz, z1 = divide - 0.06f, name = kind == BuildingKind.Police ? "Celas" : kind == BuildingKind.Clinic ? "Enfermaria" : "Arquivo" });
            Partition(plan, true, divide, -ix, ix, -ix + 0.95f);
            Door(plan.front, ix * 0.2f, doorWidth, doorTop, HoleStyle.Door);
            if (kind == BuildingKind.Police)
            {
                WindowsOn(plan, 0, -ix + 0.55f, ix - 0.55f, HoleStyle.Window, 1.1f, windowBottom, windowTop, 2.4f);
                for (int side = 2; side <= 3; side++) WindowsOn(plan, side, divide + 0.6f, iz - 0.55f, HoleStyle.Window, 1.1f, windowBottom, windowTop, 2.4f);
                for (int side = 1; side <= 3; side++) WindowsOn(plan, side, side == 1 ? -ix + 0.8f : -iz + 0.4f, side == 1 ? ix - 0.8f : divide - 0.4f, HoleStyle.Small, 0.6f, 2.15f, 2.6f, 2.2f);
                return;
            }
            Windows(b, plan, HoleStyle.Window, 1.1f, windowBottom, windowTop, 2.4f);
        }

        static void PlanBarracks(PoiBuild b, BuildingPlan plan)
        {
            float ix = plan.innerX;
            float iz = plan.innerZ;
            plan.rooms.Add(new RoomPlan { kind = RoomKind.Barracks, x0 = -ix, x1 = ix, z0 = -iz, z1 = iz, name = "Alojamento" });
            Door(plan.front, -ix + 1.3f);
            Door(plan.front, ix - 1.3f);
            WindowsOn(plan, 0, -ix + 2.6f, ix - 2.6f, HoleStyle.Window, 1.0f, windowBottom + 0.3f, windowTop, 2.4f);
            WindowsOn(plan, 1, -ix + 0.9f, ix - 0.9f, HoleStyle.Window, 1.0f, 1.65f, windowTop + 0.1f, 2.0f);
        }

        static void PlanBunker(PoiBuild b, BuildingPlan plan)
        {
            float ix = plan.innerX;
            float iz = plan.innerZ;
            plan.rooms.Add(new RoomPlan { kind = RoomKind.Command, x0 = -ix, x1 = ix, z0 = -iz, z1 = iz, name = "Bunker" });
            Door(plan.front, 0f, doorWidth, doorTop, HoleStyle.Door);
            for (int side = 1; side <= 3; side++) WindowsOn(plan, side, (side == 1 ? -ix : -iz) + 0.8f, (side == 1 ? ix : iz) - 0.8f, HoleStyle.Small, 1.0f, 1.62f, 1.9f, 2.4f);
        }

        static void Door(List<WallHole> side, float center) => Door(side, center, doorWidth, doorTop, HoleStyle.Door);

        static void Door(List<WallHole> side, float center, float clear, float top, HoleStyle style)
        {
            side.Add(new WallHole { center = center, width = clear + PoiWalls.frameWidth * 2f, bottom = 0f, top = top, style = style, leafRight = center > 0f });
        }

        static void Partition(BuildingPlan plan, bool alongX, float at, float from, float to, float doorAt)
        {
            var partition = new PartitionPlan { alongX = alongX, at = at, from = from, to = to };
            partition.holes.Add(new WallHole { center = doorAt, width = 0.95f + 0.14f, bottom = 0f, top = 2.2f, style = HoleStyle.Door, leafRight = doorAt - from > to - doorAt });
            plan.partitions.Add(partition);
        }

        static void Windows(
            PoiBuild b,
            BuildingPlan plan,
            HoleStyle style,
            float width,
            float bottom,
            float top,
            float spacing)
        {
            for (int r = 0; r < plan.rooms.Count; r++)
            {
                RoomPlan room = plan.rooms[r];
                if (room.z1 >= plan.innerZ - 0.01f) WindowsOn(plan, 0, room.x0 + 0.55f, room.x1 - 0.55f, style, width, bottom, top, spacing);
                if (room.z0 <= -plan.innerZ + 0.01f) WindowsOn(plan, 1, room.x0 + 0.55f, room.x1 - 0.55f, style, width, bottom, top, spacing);
                if (room.x0 <= -plan.innerX + 0.01f) WindowsOn(plan, 2, room.z0 + 0.55f, room.z1 - 0.55f, style, width, bottom, top, spacing);
                if (room.x1 >= plan.innerX - 0.01f) WindowsOn(plan, 3, room.z0 + 0.55f, room.z1 - 0.55f, style, width, bottom, top, spacing);
            }
        }

        public static void WindowsOn(
            BuildingPlan plan,
            int side,
            float from,
            float to,
            HoleStyle style,
            float width,
            float bottom,
            float top,
            float spacing)
        {
            List<WallHole> holes = plan.Side(side);
            scratch.Clear();
            scratch.AddRange(holes);
            float span = to - from;
            if (span < width + 0.1f) return;
            int count = Mathf.Max(1, Mathf.FloorToInt((span + spacing - width) / spacing));
            for (int i = 0; i < count; i++)
            {
                float center = count == 1 ? (from + to) * 0.5f : Mathf.Lerp(from + width * 0.5f, to - width * 0.5f, i / (float)(count - 1));
                if (count > 1 && span / count < width + 0.6f) continue;
                bool blocked = false;
                for (int k = 0; k < scratch.Count && !blocked; k++)
                {
                    float gap = scratch[k].isDoor ? 0.75f : 0.45f;
                    blocked = Mathf.Abs(scratch[k].center - center) < (scratch[k].width + width) * 0.5f + gap;
                }
                if (side >= 2 && plan.chimneySide == side && Mathf.Abs(center - plan.chimneyAt) < 1.2f) blocked = true;
                if (blocked) continue;
                holes.Add(new WallHole { center = center, width = width + PoiWalls.frameWidth * 2f, bottom = bottom, top = top, style = style });
            }
        }

        static void ReserveChimney(BuildingPlan plan)
        {
            if (plan.chimneySide == 0) return;
            List<WallHole> holes = plan.Side(plan.chimneySide);
            for (int i = holes.Count - 1; i >= 0; i--)
            {
                if (!holes[i].isDoor && Mathf.Abs(holes[i].center - plan.chimneyAt) < 1.2f) holes.RemoveAt(i);
            }
        }

        public static void Foundation(PoiBuild b, BuildingPlan plan, BuildingStyle style)
        {
            float top = plan.floorY - floorThickness;
            float height = top - plan.bottomY;
            using (b.Role(PartRole.Foundation))
            {
                b.Faces(new Vector3(0f, plan.bottomY + height * 0.5f, 0f), Quaternion.identity, new Vector3(plan.width + 0.17f, height, plan.depth + 0.17f), style.foundation, PoiBuild.faceAll & ~PoiBuild.faceBottom);
                b.Collide(new Vector3(0f, (plan.bottomY + plan.floorY) * 0.5f, 0f), new Vector3(plan.width + 0.17f, plan.floorY - plan.bottomY, plan.depth + 0.17f));
            }
        }

        static void Floor(PoiBuild b, BuildingPlan plan, BuildingStyle style)
        {
            float ix = plan.innerX;
            float iz = plan.innerZ;
            bool tiles = style.floor == Swatch.FloorTile || style.floor == Swatch.Clay || style.floor == Swatch.Marble || style.floor == Swatch.Concrete;
            float y = plan.floorY - floorThickness * 0.5f;
            using (b.Role(PartRole.Floor))
            {
                if (!tiles)
                {
                    int strips = Mathf.Max(1, Mathf.RoundToInt(iz * 2f / 0.32f));
                    float strip = iz * 2f / strips;
                    for (int i = 0; i < strips; i++) b.Faces(new Vector3(0f, y, -iz + (i + 0.5f) * strip), Quaternion.identity, new Vector3(ix * 2f, floorThickness, strip), i % 3 == 1 ? style.floorAlt : style.floor, PoiBuild.faceTop);
                    return;
                }
                int columns = Mathf.Max(1, Mathf.RoundToInt(ix * 2f / 0.6f));
                int rows = Mathf.Max(1, Mathf.RoundToInt(iz * 2f / 0.6f));
                float cx = ix * 2f / columns;
                float cz = iz * 2f / rows;
                for (int j = 0; j < rows; j++)
                {
                    for (int i = 0; i < columns; i++) b.Faces(new Vector3(-ix + (i + 0.5f) * cx, y, -iz + (j + 0.5f) * cz), Quaternion.identity, new Vector3(cx, floorThickness, cz), (i + j) % 2 == 0 ? style.floor : style.floorAlt, PoiBuild.faceTop);
                }
            }
        }

        static void Corners(PoiBuild b, BuildingPlan plan, BuildingStyle style)
        {
            if (plan.column <= 0f) return;
            float cx = plan.width * 0.5f - plan.thickness * 0.5f;
            float cz = plan.depth * 0.5f - plan.thickness * 0.5f;
            float bottom = plan.floorY - floorThickness;
            float top = plan.flat ? plan.eaveY + 0.22f + Parapet(plan) - 0.04f : plan.eaveY;
            for (int sx = -1; sx <= 1; sx += 2)
            {
                for (int sz = -1; sz <= 1; sz += 2) PoiWalls.Corner(b, new Vector3(sx * cx, 0f, sz * cz), plan.column, bottom, top, style, new Vector2(sx, sz));
            }
        }

        static float Parapet(BuildingPlan plan) => plan.kind == BuildingKind.Church ? 0.7f : 0.5f;

        public static WallSpec SideWall(BuildingPlan plan, int side)
        {
            float t = plan.thickness;
            float cx = plan.width * 0.5f - t * 0.5f;
            float cz = plan.depth * 0.5f - t * 0.5f;
            float column = plan.column;
            bool logs = column <= 0f;
            var wall = new WallSpec { thickness = t, bottom = plan.floorY - floorThickness, top = plan.eaveY };
            if (plan.flat)
            {
                wall.top = plan.eaveY + 0.22f + Parapet(plan);
                wall.topVisible = true;
            }
            float overhang = logs ? 0.3f : 0f;
            switch (side)
            {
                case 0:
                    wall.start = new Vector3(-cx + column * 0.5f, 0f, cz);
                    wall.along = Vector3.right;
                    wall.outward = Vector3.forward;
                    wall.length = cx * 2f - column;
                    break;
                case 1:
                    wall.start = new Vector3(-cx + column * 0.5f, 0f, -cz);
                    wall.along = Vector3.right;
                    wall.outward = Vector3.back;
                    wall.length = cx * 2f - column;
                    break;
                case 2:
                    wall.start = new Vector3(-cx, 0f, -cz + column * 0.5f);
                    wall.along = Vector3.forward;
                    wall.outward = Vector3.left;
                    wall.length = cz * 2f - column;
                    wall.logShift = true;
                    break;
                default:
                    wall.start = new Vector3(cx, 0f, -cz + column * 0.5f);
                    wall.along = Vector3.forward;
                    wall.outward = Vector3.right;
                    wall.length = cz * 2f - column;
                    wall.logShift = true;
                    break;
            }
            wall.logOverhangStart = overhang;
            wall.logOverhangEnd = overhang;
            bool gable = !plan.flat && (plan.ridgeAlongZ ? side <= 1 : side >= 2);
            if (gable)
            {
                wall.gableRise = plan.roof.rise;
                float centerCoordinate = 0f;
                float startCoordinate = side <= 1 ? wall.start.x : wall.start.z;
                wall.gableCenter = centerCoordinate - startCoordinate;
                wall.gableHalf = (plan.ridgeAlongZ ? plan.width : plan.depth) * 0.5f;
                if (plan.roof.kneeY > plan.eaveY + 0.01f)
                {
                    wall.kneeRise = plan.roof.kneeY - plan.eaveY;
                    wall.kneeHalf = plan.roof.kneeAcross;
                }
            }
            return wall;
        }

        static void Walls(PoiBuild b, BuildingPlan plan, BuildingStyle style)
        {
            plan.roof = PoiRoofs.Measure(RoofFor(plan, style));
            for (int side = 0; side < 4; side++)
            {
                WallSpec wall = SideWall(plan, side);
                List<WallHole> holes = plan.Side(side);
                scratch.Clear();
                float origin = side <= 1 ? wall.start.x : wall.start.z;
                for (int i = 0; i < holes.Count; i++)
                {
                    WallHole hole = holes[i];
                    hole.center -= origin;
                    hole.bottom += plan.floorY;
                    hole.top += plan.floorY;
                    scratch.Add(hole);
                }
                PoiWalls.Build(b, wall, style, scratch);
            }
        }

        public static void Partitions(PoiBuild b, BuildingPlan plan, BuildingStyle style)
        {
            for (int i = 0; i < plan.partitions.Count; i++)
            {
                PartitionPlan partition = plan.partitions[i];
                var wall = new WallSpec { thickness = 0.12f, bottom = plan.floorY, top = plan.eaveY, interior = true };
                wall.start = partition.alongX ? new Vector3(partition.from, 0f, partition.at) : new Vector3(partition.at, 0f, partition.from);
                wall.along = partition.alongX ? Vector3.right : Vector3.forward;
                wall.outward = partition.alongX ? Vector3.forward : Vector3.right;
                wall.length = partition.to - partition.from;
                scratch.Clear();
                for (int h = 0; h < partition.holes.Count; h++)
                {
                    WallHole hole = partition.holes[h];
                    hole.center -= partition.from;
                    hole.bottom += plan.floorY;
                    hole.top += plan.floorY;
                    scratch.Add(hole);
                }
                BuildingStyle inner = style;
                inner.trim = style.finish == WallFinish.Logs ? Swatch.WoodDark : Swatch.PlankLight;
                PoiWalls.Build(b, wall, inner, scratch);
            }
        }

        public static RoofSpec RoofFor(BuildingPlan plan, BuildingStyle style)
        {
            var roof = new RoofSpec
            {
                center = Vector3.zero,
                ridge = plan.ridgeAlongZ ? Vector3.forward : Vector3.right,
                length = plan.ridgeAlongZ ? plan.depth : plan.width,
                span = plan.ridgeAlongZ ? plan.width : plan.depth,
                eaveY = plan.eaveY,
                pitch = style.pitch > 1f ? style.pitch : 30f,
                overhang = plan.kind == BuildingKind.Church ? 0.4f : 0.5f,
                gableOverhang = plan.kind == BuildingKind.Church ? 0.15f : 0.32f,
                thickness = style.snow ? 0.2f : 0.17f,
                wallThickness = plan.thickness,
                kind = style.roofKind,
                snow = style.snow,
                plates = true
            };
            if (plan.kind == BuildingKind.Barn && style.roofKind != RoofKind.Flat) roof.kind = RoofKind.Gambrel;
            if (plan.kind == BuildingKind.Warehouse) roof.pitch = 14f;
            if (plan.kind == BuildingKind.Church) roof.pitch = Mathf.Max(roof.pitch, 40f);
            return roof;
        }

        static void Roof(PoiBuild b, BuildingPlan plan, BuildingStyle style)
        {
            if (plan.flat)
            {
                PoiRoofs.Flat(b, Vector3.zero, plan.width, plan.depth, plan.eaveY, style, plan.thickness, style.vigas);
                float top = plan.eaveY + 0.22f + Parapet(plan);
                using (b.Role(PartRole.Roof)) PoiRoofs.Coping(b, Vector3.zero, plan.width, plan.depth, top, plan.thickness, style.finish == WallFinish.Adobe ? style.wall : style.trim);
                plan.roofTop = top + 0.08f;
                return;
            }
            RoofSpec roof = RoofFor(plan, style);
            plan.roof = PoiRoofs.Build(b, roof, style);
            plan.roofTop = plan.roof.ridgeY + 0.4f;
        }

        static void Chimney(PoiBuild b, BuildingPlan plan, BuildingStyle style)
        {
            Swatch stone = b.biome == Biome.Tundra ? Swatch.StoneBlockDark : b.biome == Biome.Desert ? Swatch.AdobeDark : Swatch.Brick;
            Swatch cap = b.biome == Biome.Tundra ? Swatch.Snow : Swatch.ConcreteDark;
            float top = plan.roof.ridgeY + 0.75f;
            if (plan.chimneySide == 2 || plan.chimneySide == 3)
            {
                float sx = plan.chimneySide == 2 ? -1f : 1f;
                var foot = new Vector3(sx * (plan.width * 0.5f), plan.bottomY + 0.3f, plan.chimneyAt);
                PoiRoofs.Chimney(b, foot, new Vector3(sx, 0f, 0f), plan.eaveY + plan.roof.rise * 0.3f, top, plan.floorY + 0.14f - foot.y, stone, cap);
                return;
            }
        }

        public static void Entrances(PoiBuild b, BuildingPlan plan, BuildingStyle style, BuildingSpec spec, BuildingResult result)
        {
            bool porch = (style.porch || spec.porch) && plan.kind != BuildingKind.Church && plan.kind != BuildingKind.Barn && plan.kind != BuildingKind.Warehouse && plan.width >= 5.5f;
            if (porch) Porch(b, plan, style);
            for (int side = 0; side < 4; side++)
            {
                List<WallHole> holes = plan.Side(side);
                for (int i = 0; i < holes.Count; i++)
                {
                    if (!holes[i].isDoor || holes[i].style == HoleStyle.Arch || holes[i].style == HoleStyle.Passage || holes[i].style == HoleStyle.Gap) continue;
                    Vector3 outward = SideNormal(side);
                    float face = side <= 1 ? plan.depth * 0.5f : plan.width * 0.5f;
                    Vector3 along = side <= 1 ? Vector3.right : Vector3.forward;
                    Vector3 sill = along * holes[i].center + outward * face;
                    result.doors.Add(b.World(sill + outward * 0.6f + Vector3.up * plan.floorY));
                    result.doorNormals.Add(b.WorldDirection(outward));
                    if (porch && side == 0) continue;
                    if (plan.kind == BuildingKind.PoliceStation && holes[i].style == HoleStyle.Roller)
                    {
                        GarageRamp(b, plan, holes[i]);
                        continue;
                    }
                    Steps(b, plan, style, sill, outward, along, holes[i].width + 0.4f);
                }
            }
        }

        public static Vector3 SideNormal(int side)
        {
            switch (side)
            {
                case 0: return Vector3.forward;
                case 1: return Vector3.back;
                case 2: return Vector3.left;
                default: return Vector3.right;
            }
        }

        static void Steps(
            PoiBuild b,
            BuildingPlan plan,
            BuildingStyle style,
            Vector3 sill,
            Vector3 outward,
            Vector3 along,
            float width)
        {
            float top = plan.floorY;
            float lowest = float.MaxValue;
            for (int k = 0; k < 4; k++)
            {
                Vector3 probe = sill + outward * (0.3f + k * 0.35f);
                lowest = Mathf.Min(lowest, b.GroundAt(probe.x, probe.z));
            }
            float drop = top - lowest;
            if (drop < 0.12f) return;
            int count = Mathf.Max(1, Mathf.CeilToInt(drop / 0.2f) - 1);
            float rise = drop / (count + 1);
            const float run = 0.3f;
            Swatch swatch = style.finish == WallFinish.Adobe || style.finish == WallFinish.Stone ? style.foundation : Swatch.StoneBlock;
            if (b.biome == Biome.Tundra) swatch = Swatch.PlankDark;
            Quaternion facing = Quaternion.LookRotation(outward, Vector3.up);
            using (b.Group("Degraus", PartRole.Floor, true))
            {
                for (int k = 0; k < count; k++)
                {
                    float stepTop = top - rise * (k + 1);
                    float near = 0.09f + k * run;
                    Vector3 point = sill + outward * (near + run * 0.5f);
                    if (stepTop - b.GroundAt(point.x, point.z) < 0.07f) break;
                    float ground = Mathf.Min(b.GroundAt(point.x, point.z), lowest) - 0.12f;
                    float height = stepTop - ground;
                    Vector3 center = new Vector3(point.x, ground + height * 0.5f, point.z);
                    new ItemFrame(b, new Vector3(point.x, ground, point.z), facing).Stand(Vector3.zero, Quaternion.identity, new Vector3(width, height, run), 0.02f, k % 2 == 0 ? swatch : PoiTones.Dark(swatch), PoiTones.Light(swatch));
                    b.CollideRotated(center, facing, new Vector3(width, height, run));
                }
            }
        }

        static void Porch(PoiBuild b, BuildingPlan plan, BuildingStyle style)
        {
            float depth = b.biome == Biome.Desert ? 2.2f : 1.9f;
            float width = Mathf.Min(plan.width - 0.6f, Mathf.Max(4.2f, plan.width * 0.8f));
            float z0 = plan.depth * 0.5f + 0.09f;
            float z1 = z0 + depth;
            float deck = plan.floorY - 0.06f;
            float lowest = float.MaxValue;
            for (float x = -width * 0.5f; x <= width * 0.5f + 0.01f; x += width * 0.25f)
            {
                lowest = Mathf.Min(lowest, b.GroundAt(x, z1));
                lowest = Mathf.Min(lowest, b.GroundAt(x, (z0 + z1) * 0.5f));
            }
            Swatch post = style.trim == Swatch.White ? Swatch.White : Swatch.WoodDark;
            if (b.biome == Biome.Desert) post = Swatch.WoodDark;
            float roofHigh = plan.eaveY - (plan.flat ? 0.25f : 0.2f);
            float roofLow = plan.flat ? roofHigh : roofHigh - depth * 0.27f;
            using (b.Group("Varanda", PartRole.Structure, true))
            {
                using (b.Role(PartRole.Floor))
                {
                    int boards = Mathf.Max(2, Mathf.RoundToInt(depth / 0.3f));
                    float board = depth / boards;
                    float baseY = lowest - 0.15f;
                    b.Faces(new Vector3(0f, (baseY + deck - 0.08f) * 0.5f, (z0 + z1) * 0.5f), Quaternion.identity, new Vector3(width, deck - 0.08f - baseY, depth), Swatch.StoneBlockDark, PoiBuild.faceAll & ~PoiBuild.faceBottom & ~PoiBuild.faceTop);
                    for (int i = 0; i < boards; i++) b.Faces(new Vector3(0f, deck - 0.04f, z0 + (i + 0.5f) * board), Quaternion.identity, new Vector3(width, 0.08f, board), i % 2 == 0 ? Swatch.PlankLight : Swatch.PlankDark, PoiBuild.faceAll & ~PoiBuild.faceBottom);
                    b.Collide(new Vector3(0f, (baseY + deck) * 0.5f, (z0 + z1) * 0.5f), new Vector3(width, deck - baseY, depth));
                }
                int posts = Mathf.Max(2, Mathf.RoundToInt(width / 2.4f) + 1);
                for (int i = 0; i < posts; i++)
                {
                    float x = Mathf.Lerp(-width * 0.5f + 0.12f, width * 0.5f - 0.12f, i / (float)(posts - 1));
                    float height = roofLow - deck;
                    var column = new ItemFrame(b, new Vector3(x, deck, z1 - 0.12f), 0f);
                    PoiFacade.PorchPost(column, height, post);
                    ItemFrame eave = column.Sub(new Vector3(0f, height - 0.05f, 0f));
                    if (i > 0) PoiFacade.Bracket(eave, -1f, post);
                    if (i < posts - 1) PoiFacade.Bracket(eave, 1f, post);
                    b.Collide(new Vector3(x, deck + height * 0.5f, z1 - 0.12f), new Vector3(0.14f, height, 0.14f));
                }
                new ItemFrame(b, new Vector3(0f, roofLow - 0.09f, z1 - 0.12f), 0f).Block(Vector3.zero, new Vector3(width, 0.18f, 0.16f), 0.02f, post);
                if (plan.flat)
                {
                    for (int i = 0; i < Mathf.RoundToInt(width / 0.7f); i++)
                    {
                        float x = -width * 0.5f + 0.35f + i * 0.7f;
                        if (x > width * 0.5f - 0.2f) break;
                        b.Rod(new Vector3(x, roofHigh + 0.07f, z0 - 0.02f), new Vector3(x, roofHigh + 0.07f, z1 + 0.25f), 0.07f, 0.07f, 6, Swatch.WoodDark, 0.3f);
                    }
                    b.Box(new Vector3(0f, roofHigh + 0.17f, (z0 + z1 + 0.25f) * 0.5f), new Vector3(width + 0.1f, 0.06f, depth + 0.3f), Swatch.WoodLight);
                }
                else
                {
                    float angle = Mathf.Atan2(roofHigh - roofLow, depth) * Mathf.Rad2Deg;
                    float length = Mathf.Sqrt((roofHigh - roofLow) * (roofHigh - roofLow) + depth * depth) + 0.35f;
                    Quaternion tilt = Quaternion.Euler(angle, 0f, 0f);
                    Vector3 middle = new Vector3(0f, (roofHigh + roofLow) * 0.5f + 0.06f, (z0 + z1) * 0.5f + 0.12f);
                    using (b.Role(PartRole.Roof))
                    {
                        var slab = new ItemFrame(b, middle, tilt);
                        PoiFacade.ShingleSlab(slab, width + 0.3f, length, 0.12f, style.roof);
                        b.CollideRotated(middle, tilt, new Vector3(width + 0.3f, 0.12f, length));
                        if (style.snow) slab.Cushion(new Vector3(0f, 0.14f, -0.05f), new Vector3(width + 0.1f, 0.18f, length - 0.16f), 0.07f, Swatch.Snow);
                    }
                }
                Railing(b, -width * 0.5f + 0.07f, z0, z1 - 0.12f, deck, true, post);
                Railing(b, width * 0.5f - 0.07f, z0, z1 - 0.12f, deck, true, post);
            }
            Vector3 sill = new Vector3(0f, 0f, z1);
            float drop = deck - lowest;
            if (drop > 0.14f)
            {
                var porchPlan = new BuildingPlan { floorY = deck };
                Steps(b, porchPlan, style, sill, Vector3.forward, Vector3.right, 1.6f);
            }
        }

        static void Railing(
            PoiBuild b,
            float x,
            float z0,
            float z1,
            float floor,
            bool alongZ,
            Swatch swatch)
        {
            float length = z1 - z0;
            if (length < 0.3f) return;
            PoiFacade.Railing(new ItemFrame(b, new Vector3(x, floor, (z0 + z1) * 0.5f), 0f), length, swatch);
            b.Collide(new Vector3(x, floor + 0.47f, (z0 + z1) * 0.5f), new Vector3(0.1f, 0.94f, length));
        }

        static void Extras(PoiBuild b, BuildingPlan plan, BuildingStyle style, BuildingSpec spec)
        {
            switch (spec.kind)
            {
                case BuildingKind.Church:
                    PoiChurch.Tower(b, plan, style);
                    break;
                case BuildingKind.Barn:
                    BarnDoors(b, plan, style);
                    break;
                case BuildingKind.Warehouse:
                case BuildingKind.Storage:
                    RollerDoor(b, plan, style);
                    break;
                case BuildingKind.Bunker:
                    Berms(b, plan);
                    break;
                case BuildingKind.PoliceStation:
                    RollerDoor(b, plan, style);
                    StationFront(b, plan, style);
                    break;
            }
            if ((spec.kind == BuildingKind.Shop || spec.kind == BuildingKind.Station) && b.biome != Biome.Tundra) Awning(b, plan, style);
            if (spec.kind == BuildingKind.Bar && b.biome == Biome.Desert) FalseFront(b, plan, style);
        }

        static void Awning(PoiBuild b, BuildingPlan plan, BuildingStyle style)
        {
            float width = plan.width - 1.0f;
            float y = plan.floorY + 2.5f;
            if (y > plan.eaveY - 0.25f) y = plan.eaveY - 0.25f;
            const float depth = 1.3f;
            float z = plan.depth * 0.5f + 0.03f;
            Swatch first = b.Pick(Swatch.ClothRed, Swatch.ClothGreen, Swatch.ClothBlue, Swatch.ClothOrange);
            int stripes = Mathf.Max(4, Mathf.RoundToInt(width / 0.42f));
            using (b.Group("Toldo", PartRole.Structure, true))
            {
                PoiFacade.Awning(new ItemFrame(b, new Vector3(0f, y, z), 0f), width, depth, 22f, stripes, first);
            }
        }

        static void FalseFront(PoiBuild b, BuildingPlan plan, BuildingStyle style)
        {
            float top = plan.eaveY + 0.22f + Parapet(plan);
            float z = plan.depth * 0.5f + 0.07f;
            using (b.Group("Fachada", PartRole.Structure, true))
            {
                b.Box(new Vector3(0f, top + 0.7f, z - 0.07f - plan.thickness * 0.5f + 0.1f), new Vector3(plan.width * 0.7f, 1.4f, 0.2f), style.wall);
                b.Box(new Vector3(0f, top + 1.44f, z - 0.07f - plan.thickness * 0.5f + 0.1f), new Vector3(plan.width * 0.74f, 0.08f, 0.28f), Swatch.WoodDark);
            }
        }

        static void BarnDoors(PoiBuild b, BuildingPlan plan, BuildingStyle style)
        {
            float z = plan.depth * 0.5f + 0.07f;
            float top = plan.floorY + 3.1f;
            float leaf = 1.65f;
            using (b.Group("PortaCorrer", PartRole.Door, true))
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    float x = side * (1.6f + leaf * 0.5f + 0.1f);
                    if (Mathf.Abs(x) + leaf * 0.5f > plan.width * 0.5f - 0.15f) x = side * (plan.width * 0.5f - 0.15f - leaf * 0.5f);
                    PoiFacade.BarnLeaf(new ItemFrame(b, new Vector3(x, plan.floorY + 1.6f, z + 0.02f), 0f), leaf, 3.08f, style.wall);
                }
                b.Box(new Vector3(0f, top + 0.09f, z + 0.03f), new Vector3(plan.width - 0.5f, 0.08f, 0.08f), Swatch.MetalDark);
            }
            float loftY = plan.eaveY + 0.35f;
            using (b.Group("Palheiro", PartRole.Structure, true))
            {
                PoiFacade.HayDoor(new ItemFrame(b, new Vector3(0f, loftY + 0.65f, plan.depth * 0.5f), 0f), style.wall);
            }
        }

        static void Berms(PoiBuild b, BuildingPlan plan)
        {
            Swatch earth = b.biome == Biome.Tundra ? Swatch.Snow : b.biome == Biome.Desert ? Swatch.DesertSandDark : Swatch.GrassDark;
            float top = plan.floorY + 1.45f;
            float reach = 1.7f;
            var outline = new Vector3[3];
            using (b.Group("Barranco", PartRole.Ground, true))
            {
                for (int side = 1; side <= 3; side++)
                {
                    Vector3 normal = SideNormal(side);
                    Vector3 along = side == 1 ? Vector3.right : Vector3.forward;
                    float face = side == 1 ? plan.depth * 0.5f : plan.width * 0.5f;
                    float length = (side == 1 ? plan.width : plan.depth) + (side == 1 ? reach * 2f : 0f);
                    float ground = plan.bottomY;
                    outline[0] = normal * (face + 0.05f) - along * (length * 0.5f) + Vector3.up * ground;
                    outline[1] = normal * (face + 0.05f) - along * (length * 0.5f) + Vector3.up * top;
                    outline[2] = normal * (face + 0.05f + reach) - along * (length * 0.5f) + Vector3.up * ground;
                    b.Extrude(outline, 3, along * length, earth, earth, earth);
                }
            }
        }

        static void RollerDoor(PoiBuild b, BuildingPlan plan, BuildingStyle style)
        {
            for (int i = 0; i < plan.front.Count; i++)
            {
                WallHole hole = plan.front[i];
                if (hole.style != HoleStyle.Roller) continue;
                float clear = hole.width - PoiWalls.frameWidth * 2f;
                float top = plan.floorY + hole.top - PoiWalls.frameWidth;
                using (b.Group("PortaRolo", PartRole.Door, true))
                {
                    int slats = 5;
                    var roller = new ItemFrame(b, new Vector3(hole.center, top, plan.depth * 0.5f), 0f);
                    for (int k = 0; k < slats; k++) roller.Block(new Vector3(0f, -0.1f - k * 0.18f, -plan.thickness * 0.5f), new Vector3(clear - 0.02f, 0.172f, 0.06f), 0.022f, k % 2 == 0 ? Swatch.MetalLight : Swatch.MetalPlate);
                    roller.Block(new Vector3(0f, 0.16f, 0.16f), new Vector3(clear + 0.2f, 0.32f, 0.22f), 0.05f, Swatch.MetalPlateDark);
                }
            }
        }

        public static void Obstacles(PoiBuild b, BuildingPlan plan)
        {
            float hx = plan.width * 0.5f;
            float hz = plan.depth * 0.5f;
            for (int side = 0; side < 4; side++)
            {
                List<WallHole> holes = plan.Side(side);
                float length = side <= 1 ? hx : hz;
                float cursor = -length;
                scratch.Clear();
                scratch.AddRange(holes);
                scratch.Sort((x, y) => x.center.CompareTo(y.center));
                for (int i = 0; i <= scratch.Count; i++)
                {
                    float end = length;
                    float next = length;
                    if (i < scratch.Count)
                    {
                        if (!scratch[i].isDoor) continue;
                        end = scratch[i].center - scratch[i].width * 0.5f - 0.2f;
                        next = scratch[i].center + scratch[i].width * 0.5f + 0.2f;
                    }
                    if (end > cursor + 0.2f) b.ObstacleLine(SidePoint(side, cursor, hx, hz), SidePoint(side, end, hx, hz), 0.45f);
                    cursor = next;
                }
            }
        }

        static Vector3 SidePoint(int side, float t, float hx, float hz)
        {
            switch (side)
            {
                case 0: return new Vector3(t, 0f, hz);
                case 1: return new Vector3(t, 0f, -hz);
                case 2: return new Vector3(-hx, 0f, t);
                default: return new Vector3(hx, 0f, t);
            }
        }
    }
}
