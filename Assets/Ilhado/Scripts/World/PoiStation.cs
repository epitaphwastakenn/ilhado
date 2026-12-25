using UnityEngine;

namespace Ilhado
{
    public static partial class PoiBuildings
    {
        const float wallHalf = 0.06f;

        static void PlanStation(BuildingPlan plan)
        {
            float ix = plan.innerX;
            float iz = plan.innerZ;
            float wing = Mathf.Clamp(ix * 0.61f, 4.6f, 5.4f);
            float east = ix - wing;
            float west = -ix + wing;
            float front = iz - Mathf.Clamp(iz * 0.79f, 4.2f, 5f);
            float hall = front - 1.75f;
            float bay = iz - Mathf.Clamp(iz * 1.1f, 6.2f, 7f);
            float split = Mathf.Lerp(-ix, east, 0.55f);
            float lobby = (west + east) * 0.5f;
            plan.rooms.Add(new RoomPlan { kind = RoomKind.Lobby, x0 = west + wallHalf, x1 = east - wallHalf, z0 = front + wallHalf, z1 = iz, name = "Recepcao" });
            plan.rooms.Add(new RoomPlan { kind = RoomKind.Office, x0 = -ix, x1 = west - wallHalf, z0 = front + wallHalf, z1 = iz, name = "Escritorio" });
            plan.rooms.Add(new RoomPlan { kind = RoomKind.Corridor, x0 = -ix, x1 = east - wallHalf, z0 = hall + wallHalf, z1 = front - wallHalf, name = "Corredor" });
            plan.rooms.Add(new RoomPlan { kind = RoomKind.Cells, x0 = -ix, x1 = split - wallHalf, z0 = -iz, z1 = hall - wallHalf, name = "Celas" });
            plan.rooms.Add(new RoomPlan { kind = RoomKind.Lockers, x0 = split + wallHalf, x1 = east - wallHalf, z0 = -iz, z1 = hall - wallHalf, name = "Vestiario" });
            plan.rooms.Add(new RoomPlan { kind = RoomKind.Garage, x0 = east + wallHalf, x1 = ix, z0 = bay + wallHalf, z1 = iz, name = "Garagem" });
            plan.rooms.Add(new RoomPlan { kind = RoomKind.Armory, x0 = east + wallHalf, x1 = ix, z0 = -iz, z1 = bay - wallHalf, name = "Arsenal" });
            Divide(plan, true, front, -ix, east - wallHalf, lobby, (-ix + west) * 0.5f);
            Divide(plan, false, west, front + wallHalf, iz, front + 1.2f);
            Divide(plan, false, east, -iz, iz, (front + hall) * 0.5f, -iz + 1.5f);
            Divide(plan, true, hall, -ix, east - wallHalf, Mathf.Lerp(-ix, split, 0.74f), Mathf.Lerp(split, east, 0.3f));
            Divide(plan, false, split, -iz, hall - wallHalf);
            Divide(plan, true, bay, east + wallHalf, ix);
            Door(plan.front, lobby, 1.5f, doorTop + 0.1f, HoleStyle.WideDoor);
            plan.front.Add(new WallHole { center = (east + ix) * 0.5f, width = Mathf.Min(3.7f, wing - 1f), bottom = 0f, top = Mathf.Min(2.95f, plan.wallHeight - 0.3f), style = HoleStyle.Roller });
            Door(plan.back, Mathf.Lerp(split, east, 0.72f), doorWidth, doorTop, HoleStyle.Door);
            WindowsOn(plan, 0, -ix + 0.5f, west - 0.4f, HoleStyle.Window, 1.2f, windowBottom, windowTop, 2.4f);
            WindowsOn(plan, 0, west + 0.45f, lobby - 1.1f, HoleStyle.Window, 1.2f, windowBottom, windowTop, 2.4f);
            WindowsOn(plan, 0, lobby + 1.1f, east - 0.45f, HoleStyle.Window, 1.2f, windowBottom, windowTop, 2.4f);
            WindowsOn(plan, 2, front + 0.6f, iz - 0.5f, HoleStyle.Window, 1.2f, windowBottom, windowTop, 2.2f);
            WindowsOn(plan, 2, -iz + 0.5f, hall - 0.5f, HoleStyle.Small, 0.6f, 2.15f, 2.6f, 2.2f);
            WindowsOn(plan, 1, -ix + 0.8f, split - 0.5f, HoleStyle.Small, 0.6f, 2.15f, 2.6f, 2.1f);
            WindowsOn(plan, 3, bay + 0.8f, iz - 0.8f, HoleStyle.Small, 1.1f, 2.1f, 2.7f, 2.6f);
        }

        static void Divide(BuildingPlan plan, bool alongX, float at, float from, float to, params float[] doors)
        {
            var partition = new PartitionPlan { alongX = alongX, at = at, from = from, to = to };
            for (int i = 0; i < doors.Length; i++) partition.holes.Add(new WallHole { center = doors[i], width = 0.95f + 0.14f, bottom = 0f, top = 2.2f, style = HoleStyle.Door, leafRight = doors[i] - from > to - doors[i] });
            plan.partitions.Add(partition);
        }

        static void GarageRamp(PoiBuild b, BuildingPlan plan, WallHole hole)
        {
            float width = hole.width - 0.1f;
            float near = plan.depth * 0.5f + 0.02f;
            float ground = b.GroundAt(hole.center, near + 2.2f);
            float drop = plan.floorY - ground;
            if (drop < 0.03f) return;
            float run = Mathf.Clamp(drop * 6.5f, 1.4f, 4.2f);
            ground = Mathf.Min(ground, b.GroundAt(hole.center, near + run)) - 0.05f;
            drop = plan.floorY - ground;
            float x0 = hole.center - width * 0.5f;
            float x1 = hole.center + width * 0.5f;
            using (b.Group("Rampa", PartRole.Floor, true))
            {
                var a = new Vector3(x0, plan.floorY, near - 0.12f);
                var c = new Vector3(x1, plan.floorY, near - 0.12f);
                var d = new Vector3(x1, ground, near + run);
                var e = new Vector3(x0, ground, near + run);
                b.Quad(a, c, d, e, Vector3.up, Swatch.Concrete);
                var low0 = new Vector3(x0, ground - 0.2f, near - 0.12f);
                var low1 = new Vector3(x1, ground - 0.2f, near - 0.12f);
                b.Triangle(a, e, low0, Vector3.left, Swatch.ConcreteDark);
                b.Triangle(c, d, low1, Vector3.right, Swatch.ConcreteDark);
                float slope = Mathf.Atan2(drop, run + 0.12f) * Mathf.Rad2Deg;
                float length = Mathf.Sqrt(drop * drop + (run + 0.12f) * (run + 0.12f));
                Quaternion tilt = Quaternion.Euler(slope, 0f, 0f);
                Vector3 middle = (a + d) * 0.5f;
                b.CollideRotated(middle - tilt * Vector3.up * 0.1f, tilt, new Vector3(width, 0.2f, length));
            }
        }

        static void StationFront(PoiBuild b, BuildingPlan plan, BuildingStyle style)
        {
            float face = plan.depth * 0.5f;
            float top = plan.flat ? plan.eaveY + 0.22f + Parapet(plan) : plan.eaveY;
            WallHole entry = plan.front[0];
            using (b.Group("Fachada da delegacia", PartRole.Structure, true))
            {
                const float reach = 2.1f;
                float deck = plan.floorY + 2.72f;
                var canopy = new ItemFrame(b, new Vector3(entry.center, 0f, face), 0f);
                canopy.Block(new Vector3(0f, deck, reach * 0.5f + 0.06f), new Vector3(4.4f, 0.24f, reach), 0.04f, Swatch.ClothNavy);
                canopy.Block(new Vector3(0f, deck + 0.14f, reach * 0.5f + 0.06f), new Vector3(4.5f, 0.06f, reach + 0.1f), 0.02f, Swatch.White);
                b.Collide(new Vector3(entry.center, deck, face + reach * 0.5f + 0.06f), new Vector3(4.4f, 0.24f, reach));
                for (int side = -1; side <= 1; side += 2)
                {
                    var foot = new Vector3(entry.center + side * 1.95f, 0f, face + reach - 0.18f);
                    foot.y = b.GroundAt(foot.x, foot.z) - 0.1f;
                    new ItemFrame(b, foot, 0f).Stand(Vector3.zero, new Vector3(0.26f, deck - foot.y - 0.11f, 0.26f), 0.03f, Swatch.White);
                    b.Collide(new Vector3(foot.x, (deck + foot.y) * 0.5f, foot.z), new Vector3(0.26f, deck - foot.y, 0.26f));
                    b.Glow(new Vector3(entry.center + side * 1.15f, plan.floorY + 2.2f, face + 0.09f), new Vector3(0.16f, 0.26f, 0.12f), side < 0 ? Swatch.ClothBlue : Swatch.Red);
                }
                const string title = "DELEGACIA";
                const float pixel = 0.062f;
                float board = PoiLetters.Columns(title) * pixel + 0.5f;
                float y = Mathf.Min(top - 0.42f, deck + 0.66f);
                var sign = new ItemFrame(b, new Vector3(entry.center, y, face + 0.05f), 0f);
                sign.Block(Vector3.zero, new Vector3(board + 0.1f, 0.82f, 0.1f), 0.02f, Swatch.White);
                sign.Block(new Vector3(0f, 0f, 0.012f), new Vector3(board, 0.72f, 0.1f), 0.02f, Swatch.ClothNavy);
                PoiLetters.Write(sign, new Vector3(0f, 0f, 0.066f), pixel, title, Swatch.White);
                Badge(sign.Sub(new Vector3(board * 0.5f + 0.5f, 0f, 0.02f)), 0.34f);
                Badge(sign.Sub(new Vector3(-board * 0.5f - 0.5f, 0f, 0.02f)), 0.34f);
                float left = -plan.width * 0.5f + plan.column;
                float right = plan.width * 0.5f - plan.column;
                for (int side = 0; side < 2; side++)
                {
                    float from = side == 0 ? left : entry.center + board * 0.5f + 1f;
                    float to = side == 0 ? entry.center - board * 0.5f - 1f : right;
                    if (to - from < 0.6f) continue;
                    var band = new ItemFrame(b, new Vector3((from + to) * 0.5f, y, face + 0.02f), 0f);
                    band.Block(Vector3.zero, new Vector3(to - from, 0.3f, 0.07f), 0.012f, Swatch.ClothNavy);
                    band.Block(new Vector3(0f, -0.21f, 0f), new Vector3(to - from, 0.07f, 0.06f), 0.01f, Swatch.ClothYellow);
                }
            }
            Bands(b, plan, Mathf.Min(top - 0.42f, plan.floorY + 2.72f + 0.66f));
            if (!plan.flat) return;
            using (b.Group("Teto da delegacia", PartRole.Decor, true))
            {
                float roof = plan.eaveY + 0.24f;
                var mast = new ItemFrame(b, new Vector3(-plan.width * 0.32f, roof, -plan.depth * 0.22f), 0f);
                mast.Block(new Vector3(0f, 0.1f, 0f), new Vector3(0.5f, 0.2f, 0.5f), 0.03f, Swatch.ConcreteDark);
                mast.Lathe(new Vector3(0f, 0.2f, 0f), 6, stackalloc Spin[] { new Spin(0.05f, 0f, Swatch.MetalPlate), new Spin(0.035f, 3.6f, Swatch.MetalPlate), new Spin(0f, 3.62f, Swatch.MetalDark) });
                for (int i = 0; i < 3; i++) mast.Box(new Vector3(0f, 2.3f + i * 0.45f, 0f), new Vector3(1.3f - i * 0.32f, 0.04f, 0.04f), Swatch.MetalLight);
                b.Glow(mast.At(new Vector3(0f, 3.86f, 0f)), new Vector3(0.12f, 0.14f, 0.12f), Swatch.Red);
                for (int i = 0; i < 2; i++)
                {
                    var unit = new ItemFrame(b, new Vector3(plan.width * (0.12f + i * 0.17f), roof, -plan.depth * 0.18f), i * 90f);
                    unit.Block(new Vector3(0f, 0.42f, 0f), new Vector3(1.2f, 0.74f, 0.9f), 0.03f, Swatch.MetalPlate);
                    unit.Louvres(new Vector3(0f, 0.42f, 0.452f), Quaternion.identity, new Vector2(0.96f, 0.5f), 5, 0.02f, Swatch.MetalLight, Swatch.MetalDark);
                    unit.Lathe(new Vector3(0f, 0.79f, 0f), 10, stackalloc Spin[] { new Spin(0.32f, 0f, Swatch.MetalDark), new Spin(0.32f, 0.05f, Swatch.MetalPlateDark), new Spin(0f, 0.06f, Swatch.MetalDark) });
                }
            }
        }

        static void Bands(PoiBuild b, BuildingPlan plan, float y)
        {
            using (b.Group("Faixa da delegacia", PartRole.Decor, true))
            {
                for (int side = 1; side < 4; side++)
                {
                    bool wide = side == 1;
                    float reach = wide ? plan.depth * 0.5f : plan.width * 0.5f;
                    float length = (wide ? plan.width : plan.depth) - plan.column * 2f;
                    Vector3 outward = side == 1 ? Vector3.back : side == 2 ? Vector3.left : Vector3.right;
                    var band = new ItemFrame(b, outward * (reach + 0.02f) + Vector3.up * y, Mathf.Atan2(outward.x, outward.z) * Mathf.Rad2Deg);
                    band.Block(Vector3.zero, new Vector3(length, 0.3f, 0.07f), 0.012f, Swatch.ClothNavy);
                    band.Block(new Vector3(0f, -0.21f, 0f), new Vector3(length, 0.07f, 0.06f), 0.01f, Swatch.ClothYellow);
                }
            }
        }

        public static void Badge(ItemFrame f, float size)
        {
            f.Lathe(Vector3.zero, PoiShapes.toFront, 8, stackalloc Spin[] { new Spin(size, 0f, Swatch.BrassDark), new Spin(size, 0.03f, Swatch.Brass), new Spin(size * 0.86f, 0.05f, Swatch.Gold), new Spin(0f, 0.052f, Swatch.ClothNavy) });
            PoiVehicles.Star(f, new Vector3(0f, 0f, 0.058f), Quaternion.identity, size * 0.62f);
        }
    }

    public static partial class PoiInteriors
    {
        static bool StationRoom(Layout l)
        {
            PoiBuild b = l.b;
            RoomPlan room = l.room;
            switch (room.kind)
            {
                case RoomKind.Lobby:
                    {
                        float width = Mathf.Min(3f, room.width - 3.2f);
                        Vector3 center = new Vector3(room.center.x, 0f, room.z0 + 1.95f);
                        var spot = new Spot { side = -1, yaw = 0f, center = center, rect = new Rect(center.x - width * 0.5f, center.x + width * 0.5f, center.z - 0.75f, center.z + 0.4f) };
                        Commit(l, spot, 1.1f);
                        FrontDesk(b, Floor(l, center), 0f, width);
                        return false;
                    }
                case RoomKind.Office:
                    {
                        int pairs = room.width > 4.9f ? 2 : 1;
                        float middle = room.z0 + Mathf.Min(2.95f, room.depth - 1.9f);
                        for (int k = 0; k < pairs * 2; k++)
                        {
                            float side = k % 2 == 0 ? 1f : -1f;
                            bool computer = k != 1;
                            Island(l, new Vector3(room.x0 + 1.75f + k / 2 * 1.5f, 0f, middle + side * 0.68f), 1.42f, 1.3f, side > 0f ? 0f : 180f, 1f, (s, y) => PoiFurniture.Desk(b, s, y, computer));
                        }
                        float free = room.z0 + 2.05f;
                        Row(l, 3, free, 0.5f, 0.6f, 1.3f, 3, (s, y) => PoiFurniture.FilingCabinet(b, s, y));
                        Row(l, 3, free + 1.6f, 1.2f, 0.34f, 1.75f, 1, (s, y) => PoiFurniture.WeaponRack(b, s, y));
                        Row(l, 1, room.x0 + 0.12f, 1.2f, 0.42f, 1.8f, 1, (s, y) => PoiFurniture.Shelf(b, s, y, 1.2f, 1.8f, 0.42f, Swatch.WoodDark, true, ShelfTheme.Storage));
                        return true;
                    }
                case RoomKind.Garage:
                    {
                        b.AddSurface(new Vector3(room.center.x, 0f, room.center.z), new Vector2(room.width * 0.5f, room.depth * 0.5f), 0f, l.floor);
                        Vector3 center = new Vector3(room.center.x, 0f, room.z0 + 3.35f);
                        var spot = new Spot { side = -1, yaw = 0f, center = center, rect = new Rect(center.x - 1.15f, center.x + 1.15f, center.z - 2.45f, center.z + 2.45f) };
                        Commit(l, spot, 1.5f);
                        l.keepouts.Add(new Rect(center.x - 1.9f, center.x + 1.9f, center.z, room.z1));
                        PoiVehicles.Patrol(b, new Vector3(center.x, l.floor, center.z), 0f);
                        return false;
                    }
                case RoomKind.Lockers:
                    Row(l, 2, room.z0 + 0.12f, 0.5f, 0.5f, 1.9f, 9, (s, y) => PoiFurniture.Locker(b, s, y, Swatch.ClothNavy));
                    for (int k = 0; k < 2; k++) Island(l, new Vector3(room.x0 + 1.95f + k * 1.45f, 0f, room.z0 + 3.1f), 0.44f, 1.7f, 0f, 0.44f, (s, y) => SlatBench(b, s, 1.7f));
                    Row(l, 3, room.z0 + 2.45f, 1.2f, 0.34f, 1.75f, 2, (s, y) => PoiFurniture.WeaponRack(b, s, y));
                    Cabinets(l, room.x0 + 0.72f, 1, "crate_police");
                    return true;
                case RoomKind.Armory:
                    {
                        Cabinets(l, room.x1 - 0.25f - 2f * (PoiBuild.CrateSize(false).x + 0.2f), 2, "crate_armory");
                        Row(l, 0, room.x0 + 0.22f, 1.2f, 0.34f, 1.75f, 4, (s, y) => PoiFurniture.WeaponRack(b, s, y));
                        Row(l, 3, room.z1 - 1.72f, 1.2f, 0.42f, 1.8f, 1, (s, y) => PoiFurniture.Shelf(b, s, y, 1.2f, 1.8f, 0.42f, Swatch.MetalLight, true, ShelfTheme.Tools));
                        Row(l, 3, room.z0 + 1.55f, 1.2f, 0.34f, 1.75f, 2, (s, y) => PoiFurniture.WeaponRack(b, s, y));
                        int lockers = Mathf.Clamp(Mathf.FloorToInt((room.depth - 2.4f - 0.34f - 0.5f) / 0.5f), 0, 5);
                        Row(l, 2, room.z0 + 2.4f, 0.5f, 0.5f, 1.9f, lockers, (s, y) => PoiFurniture.Locker(b, s, y, Swatch.ClothNavy));
                        Island(l, new Vector3(room.center.x + 0.15f, 0f, room.z0 + 3.2f), 0.95f, 2f, 0f, 0.95f, (s, y) => AmmoTable(b, s, 2f));
                        return true;
                    }
            }
            return false;
        }

        static void Island(Layout l, Vector3 center, float width, float depth, float yaw, float height, System.Action<Vector3, float> build)
        {
            var spot = new Spot { side = -1, yaw = yaw, center = center, rect = new Rect(center.x - width * 0.5f, center.x + width * 0.5f, center.z - depth * 0.5f, center.z + depth * 0.5f) };
            if (!Valid(l, spot, height, depth, 0f, false)) return;
            Commit(l, spot, height);
            build(Floor(l, center), yaw);
        }

        static void Row(
            Layout l,
            int side,
            float from,
            float width,
            float depth,
            float height,
            int count,
            System.Action<Vector3, float> build)
        {
            for (int k = 0; k < count; k++)
            {
                Spot spot = Against(l.room, side, from + k * width, width, depth, 0f);
                if (!Valid(l, new Spot { side = side, yaw = spot.yaw, center = spot.center, rect = Inner(spot.rect, side) }, height, depth, 0f, false)) continue;
                Commit(l, spot, height);
                build(Floor(l, spot.center), spot.yaw);
            }
        }

        static void Cabinets(Layout l, float from, int count, string table)
        {
            Vector3 size = PoiBuild.CrateSize(false);
            float step = size.x + 0.2f;
            for (int k = 0; k < count; k++)
            {
                Spot spot = Against(l.room, 1, from + step * k, step, size.z + 0.96f, 0.02f);
                if (!Valid(l, new Spot { side = 1, yaw = spot.yaw, center = spot.center, rect = Inner(spot.rect, 1) }, 1.95f, size.z + 0.96f, 0.02f, false)) continue;
                Commit(l, spot, 1.95f);
                l.b.Crate(new Vector3(spot.center.x, l.floor, l.room.z0 + size.z * 0.5f + 0.06f), 180f, table);
            }
        }

        static Rect Inner(Rect rect, int side)
        {
            float x = side <= 1 ? 0.045f : 0.001f;
            float z = side <= 1 ? 0.001f : 0.045f;
            return new Rect(rect.x0 + x, rect.x1 - x, rect.z0 + z, rect.z1 - z);
        }

        static void SlatBench(PoiBuild b, Vector3 position, float length)
        {
            var f = new ItemFrame(b, position, 0f);
            using (b.Group("Banco do vestiario", PartRole.Furniture))
            {
                using (f.Piece(Swatch.WoodLight))
                {
                    for (int i = 0; i < 3; i++) f.Block(V(-0.13f + i * 0.13f, 0.42f, 0f), V(0.115f, 0.04f, length), 0.01f, i == 1 ? Swatch.PlankLight : Swatch.WoodLight);
                    for (int end = -1; end <= 1; end += 2)
                    {
                        f.Block(V(0f, 0.38f, end * (length * 0.5f - 0.25f)), V(0.36f, 0.04f, 0.06f), 0.008f, Swatch.MetalPlateDark);
                        for (int side = -1; side <= 1; side += 2) f.Box(V(side * 0.14f, 0.19f, end * (length * 0.5f - 0.25f)), V(0.05f, 0.38f, 0.05f), Swatch.MetalPlateDark);
                    }
                }
                f.Solid(V(0f, 0.22f, 0f), V(0.4f, 0.44f, length));
            }
        }

        static void AmmoTable(PoiBuild b, Vector3 position, float length)
        {
            var f = new ItemFrame(b, position, 0f);
            int seed = PoiGoods.Seed(b, position);
            using (b.Group("Mesa do arsenal", PartRole.Furniture))
            {
                using (f.Piece(Swatch.MetalPlateDark))
                {
                    f.Block(V(0f, 0.86f, 0f), V(0.9f, 0.06f, length), 0.014f, Swatch.MetalPlate);
                    f.Box(V(0f, 0.895f, 0f), V(0.8f, 0.012f, length - 0.1f), Swatch.TundraMoss);
                    f.Block(V(0f, 0.3f, 0f), V(0.8f, 0.04f, length - 0.12f), 0.01f, Swatch.MetalPlateDark);
                    for (int end = -1; end <= 1; end += 2)
                    {
                        for (int side = -1; side <= 1; side += 2) f.Block(V(side * 0.4f, 0.42f, end * (length * 0.5f - 0.06f)), V(0.07f, 0.84f, 0.07f), 0.01f, Swatch.MetalPlateDark);
                    }
                }
                using (b.Role(PartRole.Decor))
                {
                    using (f.Fine())
                    {
                        for (int i = 0; i < 5; i++) PoiFurniture.AmmoBox(f, V(PoiGoods.Pick(seed, i) * 0.3f - 0.15f, 0.32f, -length * 0.5f + 0.32f + i * 0.34f), PoiGoods.Choose(seed, i + 9, Swatch.ClothOlive, Swatch.ClothKhaki, Swatch.PaintGreen));
                        for (int i = 0; i < 2; i++) PoiFurniture.AmmoBox(f, V(-0.26f + i * 0.28f, 0.9f, -length * 0.5f + 0.18f), i == 0 ? Swatch.ClothOlive : Swatch.ClothNavy);
                        string[] guns = { "escopeta_pump", "rifle_patrulha", "pistola" };
                        for (int i = 0; i < guns.Length; i++) f.Sub(V(0.02f - i * 0.05f, 0.93f, -0.22f + i * 0.42f), Quaternion.Euler(-90f, 0f, 0f)).Hang(guns[i], Vector3.zero, true, 90f, 1f);
                    }
                }
                f.Solid(V(0f, 0.45f, 0f), V(0.9f, 0.9f, length));
            }
        }

        static void FrontDesk(PoiBuild b, Vector3 position, float yaw, float width)
        {
            var f = new ItemFrame(b, position, yaw);
            int seed = PoiGoods.Seed(b, position);
            using (b.Group("Balcao da delegacia", PartRole.Furniture))
            {
                using (f.Piece(Swatch.ClothNavy))
                {
                    f.Box(V(0f, 0.06f, 0f), V(width - 0.08f, 0.12f, 0.6f), Swatch.RootDark);
                    f.Block(V(0f, 0.55f, 0f), V(width, 0.9f, 0.66f), 0.02f, Swatch.ClothNavy);
                    f.Box(V(0f, 0.74f, 0.332f), V(width - 0.06f, 0.09f, 0.012f), Swatch.White);
                    f.Box(V(0f, 0.2f, 0.332f), V(width - 0.06f, 0.05f, 0.012f), Swatch.ClothYellow);
                    f.Block(V(0f, 1.03f, 0.02f), V(width + 0.12f, 0.07f, 0.78f), 0.016f, Swatch.WoodLight);
                    for (int side = -1; side <= 1; side += 2) f.Block(V(side * (width * 0.5f - 0.16f), 0.55f, -0.38f), V(0.32f, 0.9f, 0.3f), 0.016f, Swatch.WoodDark);
                }
                PoiBuildings.Badge(f.Sub(V(0f, 0.47f, 0.33f)), 0.2f);
                using (b.Role(PartRole.Decor))
                {
                    using (f.Fine())
                    {
                        f.Block(V(-width * 0.26f, 1.085f, -0.02f), V(0.3f, 0.03f, 0.2f), 0.008f, Swatch.ClothBlack);
                        f.Block(V(-width * 0.26f, 1.3f, 0.02f), PoiShapes.Pitch(-8f), V(0.5f, 0.34f, 0.04f), 0.012f, Swatch.ClothBlack);
                        f.Card(V(-width * 0.26f, 1.3f, -0.006f), PoiShapes.Yaw(180f) * PoiShapes.Pitch(8f), 0.44f, 0.28f, Swatch.ClothBlue);
                        f.Lathe(V(width * 0.1f, 1.065f, 0.2f), 10, stackalloc Spin[] { new Spin(0.07f, 0f, Swatch.WoodDark), new Spin(0.06f, 0.02f, Swatch.WoodDark), new Spin(0.055f, 0.02f, Swatch.Brass), new Spin(0.03f, 0.06f, Swatch.Gold), new Spin(0.01f, 0.07f, Swatch.Brass), new Spin(0f, 0.09f, Swatch.Brass) });
                        for (int i = 0; i < 3; i++) f.Block(V(width * 0.28f, 1.075f + i * 0.022f, -0.06f), PoiShapes.Yaw(PoiGoods.Pick(seed, i) * 16f - 8f), V(0.24f, 0.02f, 0.32f), 0.004f, i % 2 == 0 ? Swatch.Paper : Swatch.PlasterCream);
                        f.Mug(V(width * 0.4f, 1.065f, 0.12f), 0.036f, 0.085f, Swatch.ClothNavy, 40f);
                    }
                }
                f.Solid(V(0f, 0.53f, 0f), V(width, 1.06f, 0.7f));
                f.LootTop(V(width * 0.16f, 1.066f, -0.02f), 0.3f, 0.24f);
            }
            PoiFurniture.Stool(b, f.At(V(0f, 0f, -0.62f)), Swatch.ClothBlack);
        }
    }
}
