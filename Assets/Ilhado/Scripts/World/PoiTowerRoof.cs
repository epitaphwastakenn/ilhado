using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class PoiTower
    {
        static void Terrace(PoiBuild b, BuildingPlan plan, TowerSpec spec, BuildingStyle style, float roofY, float stairEnd)
        {
            BuildingStyle deck = style;
            deck.floor = b.biome == Biome.Tundra ? Swatch.Snow : b.biome == Biome.Desert ? Swatch.AdobeLight : Swatch.Concrete;
            deck.floorAlt = b.biome == Biome.Tundra ? Swatch.SnowShadow : b.biome == Biome.Desert ? Swatch.Clay : Swatch.ConcreteDark;
            Slab(b, plan, deck, roofY, stairEnd, true);
            float hut = shaft + hutWall;
            holes.Clear();
            for (int side = 0; side < 4; side++)
            {
                WallSpec wall = PoiBuildings.SideWall(plan, side);
                wall.bottom = roofY - PoiBuildings.floorThickness;
                wall.top = roofY + parapet;
                wall.topVisible = true;
                wall.gableRise = 0f;
                if (side != 1)
                {
                    PoiWalls.Build(b, wall, style, holes);
                    continue;
                }
                float full = wall.length;
                Vector3 start = wall.start;
                wall.length = -hut - start.x;
                PoiWalls.Build(b, wall, style, holes);
                wall.start = new Vector3(hut, start.y, start.z);
                wall.length = start.x + full - hut;
                PoiWalls.Build(b, wall, style, holes);
                wall.start = new Vector3(-hut, start.y, start.z);
                wall.length = hut * 2f;
                wall.top = roofY + hutHeight;
                wall.topVisible = false;
                PoiWalls.Build(b, wall, style, holes);
            }
            Coping(b, plan, spec, roofY + parapet, hut);
            float front = stairEnd + 1.5f;
            float back = -plan.innerZ;
            for (int side = -1; side <= 1; side += 2)
            {
                var wall = new WallSpec { start = new Vector3(side * (shaft + hutWall * 0.5f), 0f, back), along = Vector3.forward, outward = side < 0 ? Vector3.left : Vector3.right, length = front + hutWall - back, bottom = roofY, top = roofY + hutHeight, thickness = hutWall };
                PoiWalls.Build(b, wall, style, holes);
            }
            var face = new WallSpec { start = new Vector3(-shaft, 0f, front + hutWall * 0.5f), along = Vector3.right, outward = Vector3.forward, length = shaft * 2f, bottom = roofY, top = roofY + hutHeight, thickness = hutWall };
            holes.Add(new WallHole { center = shaft, width = PoiBuildings.doorWidth + PoiWalls.frameWidth * 2f, bottom = roofY, top = roofY + PoiBuildings.doorTop - 0.05f, style = HoleStyle.Door });
            PoiWalls.Build(b, face, style, holes);
            holes.Clear();
            float outerBack = -plan.depth * 0.5f;
            var cap = new Vector3(0f, roofY + hutHeight + 0.09f, (outerBack + front + hutWall) * 0.5f);
            var capSize = new Vector3(hut * 2f + 0.3f, 0.18f, front + hutWall - outerBack + 0.3f);
            using (b.Role(PartRole.Roof)) b.Box(cap, capSize, spec.belt);
            b.Collide(cap, capSize);
            if (b.biome == Biome.Tundra)
            {
                using (b.Role(PartRole.Decor)) new ItemFrame(b, cap, 0f).Cushion(new Vector3(0f, 0.17f, 0f), new Vector3(capSize.x - 0.24f, 0.18f, capSize.z - 0.24f), 0.07f, Swatch.Snow);
            }
            b.Solid(new Vector3(0f, roofY + 0.5f, stairEnd - run * 0.5f), new Vector3(spine * 2f, 1f, run), style.inner);
            b.Solid(new Vector3(-(shaft + spine) * 0.5f, roofY + 0.5f, stairEnd + 0.06f), new Vector3(shaft - spine, 1f, 0.12f), style.inner);
            b.Room(new Vector3(0f, roofY, (stairEnd + 0.12f + front) * 0.5f), new Vector2(shaft, (front - stairEnd - 0.12f) * 0.5f), "Terraco");
        }

        static void Coping(PoiBuild b, BuildingPlan plan, TowerSpec spec, float top, float hut)
        {
            const float height = 0.08f;
            const float grow = 0.05f;
            float w = plan.thickness + grow * 2f;
            float cz = plan.depth * 0.5f - plan.thickness * 0.5f;
            float cx = plan.width * 0.5f - plan.thickness * 0.5f;
            float y = top + height * 0.5f;
            float half = plan.width * 0.5f + grow;
            using (b.Role(PartRole.Roof))
            {
                b.Box(new Vector3(0f, y, cz), new Vector3(half * 2f, height, w), spec.belt);
                for (int side = -1; side <= 1; side += 2)
                {
                    b.Box(new Vector3(side * cx, y, 0f), new Vector3(w, height, plan.depth - plan.thickness * 2f - grow * 2f), spec.belt);
                    b.Box(new Vector3(side * (half + hut) * 0.5f, y, -cz), new Vector3(half - hut, height, w), spec.belt);
                }
            }
        }

        static void TerraceProps(PoiBuild b, BuildingPlan plan, TowerSpec spec, float roofY)
        {
            float ix = plan.innerX;
            float iz = plan.innerZ;
            using (b.Group("Caixa d'agua do terraco", PartRole.Structure))
            {
                var foot = new Vector3(ix - 1.5f, roofY, -iz + 1.6f);
                Swatch tank = b.biome == Biome.Desert ? Swatch.PlankLight : b.biome == Biome.Tundra ? Swatch.MetalPlateDark : Swatch.ClothBlue;
                RoofTank(new ItemFrame(b, foot, 0f), tank);
                b.Collide(foot + Vector3.up * 1.25f, new Vector3(1.8f, 2.5f, 1.8f));
            }
            for (int k = 0; k < (ix > 6f ? 3 : 1); k++)
            {
                using (b.Group("Ar condicionado", PartRole.Prop))
                {
                    var foot = new Vector3(-ix + 0.9f + k * 1.5f, roofY, -iz + 0.8f);
                    RoofUnit(new ItemFrame(b, foot, 0f));
                    b.Collide(foot + Vector3.up * 0.42f, new Vector3(1.1f, 0.84f, 0.84f));
                }
            }
            using (b.Group("Antena", PartRole.Prop))
            {
                var foot = new Vector3(-ix + 0.8f, roofY, iz - 0.8f);
                RoofMast(new ItemFrame(b, foot, 0f));
                b.Collide(foot + Vector3.up * 1.7f, new Vector3(0.16f, 3.4f, 0.16f));
            }
            if (ix > 6f)
            {
                using (b.Group("Terraco mesa", PartRole.Prop))
                {
                    var foot = new Vector3(ix - 2.2f, roofY, iz - 2f);
                    RoofTable(new ItemFrame(b, foot, 0f), spec.panel);
                    b.Collide(foot + Vector3.up * 0.4f, new Vector3(1.1f, 0.8f, 1.1f));
                }
            }
            b.Crate(new Vector3(-ix + 1.2f, roofY, 0.6f), 90f, false);
        }

        static void RoofTank(ItemFrame f, Swatch tank)
        {
            Swatch dark = PoiTones.Dark(tank);
            bool snow = f.b.biome == Biome.Tundra;
            using (f.Piece(Swatch.MetalDark))
            {
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        f.Stand(new Vector3(sx * 0.7f, 0f, sz * 0.7f), new Vector3(0.12f, 0.7f, 0.12f), 0.012f, Swatch.MetalDark);
                        f.Block(new Vector3(sx * 0.7f, 0.02f, sz * 0.7f), new Vector3(0.24f, 0.04f, 0.24f), 0.008f, Swatch.MetalPlateDark);
                    }
                    f.Leg(new Vector3(sx * 0.7f, 0.08f, -0.66f), new Vector3(sx * 0.7f, 0.66f, 0.66f), 0.05f, 0.05f, Swatch.MetalPlateDark);
                    f.Leg(new Vector3(-0.66f, 0.08f, sx * 0.7f), new Vector3(0.66f, 0.66f, sx * 0.7f), 0.05f, 0.05f, Swatch.MetalPlateDark);
                }
                for (int i = 0; i < 7; i++) f.Block(new Vector3((i - 3) * 0.26f, 0.75f, 0f), new Vector3(0.24f, 0.08f, 1.8f), 0.01f, i % 2 == 0 ? Swatch.WoodDark : Swatch.PlankDark);
            }
            f.Lathe(new Vector3(0f, 0.79f, 0f), 16, stackalloc Spin[] { new Spin(0.86f, 0f, dark), new Spin(0.92f, 0.05f, dark), new Spin(0.94f, 0.36f, tank), new Spin(0.97f, 0.4f, PoiTones.Light(tank)), new Spin(0.94f, 0.44f, dark), new Spin(0.94f, 0.8f, tank), new Spin(0.97f, 0.84f, PoiTones.Light(tank)), new Spin(0.94f, 0.88f, dark), new Spin(0.94f, 1.24f, tank), new Spin(0.97f, 1.28f, PoiTones.Light(tank)), new Spin(0.94f, 1.32f, dark), new Spin(0.9f, 1.46f, tank), new Spin(0.6f, 1.64f, snow ? Swatch.Snow : tank), new Spin(0.36f, 1.7f, snow ? Swatch.Snow : tank), new Spin(0.36f, 1.76f, dark), new Spin(0.4f, 1.76f, PoiTones.Light(tank)), new Spin(0.4f, 1.83f, PoiTones.Light(tank)), new Spin(0.3f, 1.87f, tank), new Spin(0f, 1.88f, tank) });
            f.Pipe(0.035f, 6, Swatch.MetalPlate, false, stackalloc Vector3[] { new Vector3(0.5f, 0.86f, 0.98f), new Vector3(0.5f, 0.92f, 0.82f), new Vector3(0.5f, 0.86f, 1.0f), new Vector3(0.5f, 0.1f, 1.02f), new Vector3(0.5f, 0.04f, 1.4f) });
            f.Lathe(new Vector3(0.5f, 0.46f, 1.02f), PoiShapes.toFront, 7, stackalloc Spin[] { new Spin(0.02f, 0f, Swatch.MetalDark), new Spin(0.02f, 0.07f, Swatch.MetalDark), new Spin(0.075f, 0.07f, Swatch.ClothRed), new Spin(0.075f, 0.09f, Swatch.ClothRed), new Spin(0f, 0.09f, Swatch.TimberRed) });
        }

        static void RoofUnit(ItemFrame f)
        {
            using (f.Piece(Swatch.PlasterWhite))
            {
                for (int side = -1; side <= 1; side += 2) f.Block(new Vector3(side * 0.42f, 0.05f, 0f), new Vector3(0.1f, 0.1f, 0.84f), 0.012f, Swatch.MetalDark);
                f.Loft(new Vector3(0f, 0.1f, 0f), Quaternion.identity, Swatch.MetalDark, Swatch.PlasterWhite, PoiShapes.capBoth, stackalloc Hoop[] { new Hoop(0f, 0.54f, 0.39f, 0.03f, Swatch.MetalLight), new Hoop(0.1f, 0.54f, 0.39f, 0.03f, Swatch.MetalLight), new Hoop(0.1f, 0.55f, 0.4f, 0.03f, Swatch.PlasterWhite), new Hoop(0.68f, 0.55f, 0.4f, 0.03f, Swatch.PlasterWhite, Swatch.White), new Hoop(0.72f, 0.52f, 0.37f, 0.03f, Swatch.White) });
                f.Lathe(new Vector3(-0.12f, 0.46f, 0.4f), PoiShapes.toFront, 14, stackalloc Spin[] { new Spin(0.31f, 0f, Swatch.MetalLight), new Spin(0.31f, 0.03f, Swatch.MetalPlate), new Spin(0.28f, 0.035f, Swatch.MetalPlate), new Spin(0.27f, 0.008f, Swatch.ClothBlack), new Spin(0.07f, 0.008f, Swatch.ClothBlack), new Spin(0.06f, 0.03f, Swatch.MetalPlateDark), new Spin(0f, 0.032f, Swatch.MetalPlateDark) });
                for (int i = 0; i < 5; i++) f.Box(new Vector3(-0.12f, 0.46f, 0.415f) + PoiShapes.Roll(i * 72f) * new Vector3(0f, 0.16f, 0f), PoiShapes.Roll(i * 72f) * PoiShapes.Yaw(24f), new Vector3(0.1f, 0.19f, 0.01f), Swatch.MetalPlateDark);
                for (int i = 0; i < 2; i++) f.Box(new Vector3(-0.12f, 0.46f, 0.436f), PoiShapes.Roll(i * 90f), new Vector3(0.58f, 0.014f, 0.01f), Swatch.MetalPlate);
                f.Louvres(new Vector3(0.38f, 0.5f, 0.402f), Quaternion.identity, new Vector2(0.24f, 0.36f), 6, 0.02f, Swatch.PlasterWhite, Swatch.MetalDark);
                for (int side = -1; side <= 1; side += 2) f.Louvres(new Vector3(side * 0.552f, 0.48f, 0f), PoiShapes.Yaw(side * 90f), new Vector2(0.6f, 0.4f), 6, 0.02f, Swatch.PlasterWhite, Swatch.MetalDark);
                f.Pipe(0.026f, 5, Swatch.ClothBlack, false, stackalloc Vector3[] { new Vector3(0.44f, 0.26f, -0.38f), new Vector3(0.46f, 0.18f, -0.46f), new Vector3(0.46f, 0.005f, -0.47f) });
            }
        }

        static void RoofMast(ItemFrame f)
        {
            using (f.Piece(Swatch.MetalLight))
            {
                f.Block(new Vector3(0f, 0.05f, 0f), new Vector3(0.42f, 0.1f, 0.42f), 0.014f, Swatch.ConcreteDark);
                f.Lathe(Vector3.zero, 7, stackalloc Spin[] { new Spin(0.09f, 0.1f, Swatch.MetalDark), new Spin(0.07f, 0.18f, Swatch.MetalPlateDark), new Spin(0.04f, 0.2f, Swatch.MetalPlate), new Spin(0.036f, 1.86f, Swatch.MetalPlate), new Spin(0.05f, 1.88f, Swatch.MetalDark), new Spin(0.05f, 1.96f, Swatch.MetalDark), new Spin(0.026f, 1.98f, Swatch.MetalPlate), new Spin(0.022f, 3.4f, Swatch.MetalPlate), new Spin(0f, 3.42f, Swatch.ClothRed) });
                for (int i = 0; i < 3; i++) f.Pipe(0.006f, 3, Swatch.MetalPlate, false, stackalloc Vector3[] { new Vector3(0f, 1.9f, 0f), PoiShapes.Yaw(i * 120f + 40f) * new Vector3(0f, 0f, 0.58f) });
            }
            using (f.Sub(new Vector3(0f, 2.4f, 0f)).Piece(Swatch.MetalPlate))
            {
                f.Pipe(0.022f, 5, Swatch.MetalPlate, true, stackalloc Vector3[] { new Vector3(0f, 2.36f, -0.62f), new Vector3(0f, 2.42f, 0.6f) });
                for (int k = 0; k < 7; k++)
                {
                    float z = -0.56f + k * 0.18f;
                    float half = 0.52f - k * 0.05f;
                    f.Pipe(0.011f, 4, Swatch.MetalLight, true, stackalloc Vector3[] { new Vector3(-half, 2.37f + k * 0.009f, z), new Vector3(half, 2.37f + k * 0.009f, z) });
                }
                f.Staves(new Vector3(0.05f, 1.6f, 0.08f), Quaternion.Euler(52f, 30f, 0f), 12, Swatch.White, Swatch.PlasterWhite, stackalloc Spin[] { new Spin(0.05f, 0f, Swatch.MetalPlateDark), new Spin(0.2f, 0.05f, Swatch.MetalPlate), new Spin(0.32f, 0.13f, Swatch.MetalPlate), new Spin(0.33f, 0.15f, Swatch.White), new Spin(0.3f, 0.145f, Swatch.White), new Spin(0.18f, 0.07f, Swatch.White), new Spin(0f, 0.04f, Swatch.White) });
                f.Pipe(0.01f, 4, Swatch.MetalDark, true, stackalloc Vector3[] { new Vector3(0.05f, 1.62f, 0.1f), new Vector3(0.2f, 1.86f, 0.36f) });
            }
        }

        static void RoofTable(ItemFrame f, Swatch cloth)
        {
            f.Lathe(Vector3.zero, 10, stackalloc Spin[] { new Spin(0.32f, 0f, Swatch.MetalDark), new Spin(0.32f, 0.05f, Swatch.MetalPlateDark), new Spin(0.08f, 0.1f, Swatch.MetalDark), new Spin(0.045f, 0.14f, Swatch.WoodLight), new Spin(0.036f, 2.62f, Swatch.WoodLight), new Spin(0.05f, 2.64f, Swatch.Brass), new Spin(0f, 2.74f, Swatch.Gold) });
            using (f.Piece(Swatch.WoodLight))
            {
                f.Lathe(new Vector3(0f, 0.7f, 0f), 14, stackalloc Spin[] { new Spin(0.05f, 0f, Swatch.WoodDark), new Spin(0.58f, 0f, Swatch.WoodDark), new Spin(0.61f, 0.02f, Swatch.WoodLight), new Spin(0.6f, 0.055f, Swatch.WoodLight), new Spin(0.05f, 0.06f, Swatch.PlankLight) });
                for (int i = 0; i < 4; i++) f.Leg(PoiShapes.Yaw(i * 90f) * new Vector3(0f, 0.4f, 0.04f), PoiShapes.Yaw(i * 90f) * new Vector3(0f, 0.69f, 0.42f), 0.04f, 0.04f, Swatch.WoodDark);
                f.Mug(new Vector3(0.3f, 0.76f, 0.16f), 0.036f, 0.09f, Swatch.ClothYellow, 40f);
                f.Bottle(new Vector3(-0.2f, 0.76f, -0.24f), 0.035f, 0.26f, Swatch.PaintGreen, Swatch.Paper, Swatch.Gold);
            }
            f.Canopy(new Vector3(0f, 2.1f, 0f), 8, 1.5f, 0.06f, 0.5f, 0.2f, 3, cloth, Swatch.White, Swatch.WoodDark);
            for (int k = 0; k < 8; k++)
            {
                float angle = (k + 0.5f) * Mathf.PI * 0.25f;
                float next = (k + 1.5f) * Mathf.PI * 0.25f;
                Vector3 a = new Vector3(Mathf.Sin(angle) * 1.5f, 2.13f, Mathf.Cos(angle) * 1.5f);
                Vector3 c = new Vector3(Mathf.Sin(next) * 1.5f, 2.13f, Mathf.Cos(next) * 1.5f);
                Quaternion turn = Quaternion.LookRotation(new Vector3(a.x + c.x, 0f, a.z + c.z).normalized);
                float half = (c - a).magnitude * 0.5f;
                f.Shape((a + c) * 0.5f, turn, 0.016f, 0f, k % 2 == 0 ? cloth : Swatch.White, stackalloc Vector2[] { new Vector2(-half, 0f), new Vector2(-half, -0.09f), new Vector2(-half * 0.5f, -0.17f), new Vector2(0f, -0.09f), new Vector2(half * 0.5f, -0.17f), new Vector2(half, -0.09f), new Vector2(half, 0f) });
            }
        }

        static void RegisterDoors(PoiBuild b, List<BuildingPlan> plans, float roofY, float stairEnd)
        {
            for (int k = 0; k < plans.Count; k++)
            {
                BuildingPlan plan = plans[k];
                for (int side = 0; side < 4; side++)
                {
                    Vector3 outward = PoiBuildings.SideNormal(side);
                    Vector3 along = side <= 1 ? Vector3.right : Vector3.forward;
                    float face = (side <= 1 ? plan.depth : plan.width) * 0.5f - plan.thickness * 0.5f;
                    List<WallHole> source = plan.Side(side);
                    for (int i = 0; i < source.Count; i++)
                    {
                        if (source[i].style == HoleStyle.Door) AddDoor(b, along * source[i].center + outward * face + Vector3.up * plan.floorY, outward, source[i].width - PoiWalls.frameWidth * 2f, source[i].top - PoiWalls.frameWidth, false);
                    }
                }
                for (int p = 0; p < plan.partitions.Count; p++)
                {
                    PartitionPlan wall = plan.partitions[p];
                    for (int i = 0; i < wall.holes.Count; i++)
                    {
                        WallHole hole = wall.holes[i];
                        if (hole.style != HoleStyle.Door) continue;
                        Vector3 spot = wall.alongX ? new Vector3(hole.center, plan.floorY, wall.at) : new Vector3(wall.at, plan.floorY, hole.center);
                        AddDoor(b, spot, wall.alongX ? Vector3.forward : Vector3.right, hole.width - 0.14f, hole.top - 0.07f, true);
                    }
                }
            }
            AddDoor(b, new Vector3(0f, roofY, stairEnd + 1.5f + hutWall * 0.5f), Vector3.forward, PoiBuildings.doorWidth, PoiBuildings.doorTop - 0.05f - PoiWalls.frameWidth, false);
        }

        static void AddDoor(PoiBuild b, Vector3 local, Vector3 outward, float width, float height, bool interior) => b.owner.AddDoorway(new PoiDoorway { poiIndex = b.poiIndex, position = b.World(local), rotation = Quaternion.LookRotation(b.WorldDirection(outward), Vector3.up), width = width, height = height, interior = interior });

        static void RegisterLoot(PoiBuild b, List<BuildingPlan> plans)
        {
            for (int k = 0; k < plans.Count; k++)
            {
                for (int i = 0; i < plans[k].rooms.Count; i++)
                {
                    RoomPlan room = plans[k].rooms[i];
                    if (room.kind == RoomKind.Vestibule) continue;
                    b.owner.AddLootRoom(new PoiLootRoom { poiIndex = b.poiIndex, tag = TagOf(room.kind), center = b.World(new Vector3(room.center.x, plans[k].floorY, room.center.z)), yaw = b.yaw, half = new Vector2(room.width * 0.5f, room.depth * 0.5f), spots = room.width * room.depth > 20f ? 3 : 2 });
                }
            }
        }

        static LootTag TagOf(RoomKind kind)
        {
            switch (kind)
            {
                case RoomKind.Shop: return LootTag.Market;
                case RoomKind.Storage: return LootTag.Tools;
                case RoomKind.Bar: return LootTag.Bar;
                case RoomKind.Office: return LootTag.Office;
                case RoomKind.Kitchen: return LootTag.Kitchen;
                case RoomKind.Bedroom: return LootTag.Bedroom;
                default: return LootTag.Living;
            }
        }

        static void Route(PoiBuild b, List<BuildingPlan> plans, TowerSpec spec, float roofY, float stairEnd)
        {
            if (!PoiBuild.recordAll) return;
            float front = spec.depth * 0.5f;
            var route = new TowerRoute { name = spec.floors + " andares", poiIndex = b.poiIndex, floors = spec.floors, center = b.World(new Vector3(0f, plans[0].floorY, 0f)), yaw = b.yaw, width = spec.width, depth = spec.depth, roofY = b.World(new Vector3(0f, roofY, 0f)).y, groundY = b.World(new Vector3(0f, b.GroundAt(0f, front + 2.6f), 0f)).y };
            float middle = (shaft + spine) * 0.5f;
            float back = -plans[0].innerZ + 0.62f;
            float hall = stairEnd + 0.75f;
            Step(b, route, 0f, plans[0].floorY, front + 2.4f, -1);
            for (int k = 0; k < plans.Count; k++)
            {
                float y = plans[k].floorY;
                float entry = plans[k].partitions[0].holes[0].center;
                Step(b, route, 0f, y, entry, k);
                for (int side = -1; side <= 1; side += 2)
                {
                    Step(b, route, side * (core + 1.05f), y, entry, k);
                    Step(b, route, 0f, y, entry, k);
                }
                if (k > 0)
                {
                    Step(b, route, 0f, y, front + 0.6f, k);
                    Step(b, route, 0f, y, entry, k);
                }
                Step(b, route, -middle, y, hall, k);
                Step(b, route, -middle, y + storey * 0.5f, back, k);
                Step(b, route, middle, y + storey * 0.5f, back, k);
                Step(b, route, middle, y + storey, hall, k + 1);
            }
            Step(b, route, 0f, roofY, stairEnd + 1.0f, spec.floors);
            Step(b, route, 0f, roofY, stairEnd + 3.0f, spec.floors);
            Step(b, route, 0f, roofY, front - 0.9f, spec.floors);
            built.Add(route);
        }

        static void Step(PoiBuild b, TowerRoute route, float x, float y, float z, int level)
        {
            route.points.Add(b.World(new Vector3(x, y, z)));
            route.levels.Add(level);
        }
    }
}
