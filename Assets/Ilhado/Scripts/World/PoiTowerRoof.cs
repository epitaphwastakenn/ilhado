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
                using (b.Role(PartRole.Decor)) b.Box(cap + Vector3.up * 0.17f, new Vector3(capSize.x - 0.3f, 0.16f, capSize.z - 0.3f), Swatch.Snow);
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
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2) b.Box(foot + new Vector3(sx * 0.7f, 0.35f, sz * 0.7f), new Vector3(0.14f, 0.7f, 0.14f), Swatch.MetalDark);
                }
                b.Box(foot + Vector3.up * 0.75f, new Vector3(1.8f, 0.1f, 1.8f), Swatch.MetalDark);
                b.Frustum(foot + Vector3.up * 0.8f, 0.95f, 0.95f, 1.5f, 10, tank);
                b.Frustum(foot + Vector3.up * 2.3f, 1.0f, 0.3f, 0.3f, 10, b.biome == Biome.Tundra ? Swatch.Snow : spec.belt);
                b.Collide(foot + Vector3.up * 1.25f, new Vector3(1.8f, 2.5f, 1.8f));
            }
            for (int k = 0; k < (ix > 6f ? 3 : 1); k++)
            {
                using (b.Group("Ar condicionado", PartRole.Prop))
                {
                    var foot = new Vector3(-ix + 0.9f + k * 1.5f, roofY, -iz + 0.8f);
                    b.Box(foot + Vector3.up * 0.4f, new Vector3(1.1f, 0.8f, 0.8f), Swatch.MetalLight);
                    b.Box(foot + new Vector3(0f, 0.45f, 0.42f), new Vector3(0.8f, 0.5f, 0.04f), Swatch.MetalDark);
                    b.Collide(foot + Vector3.up * 0.42f, new Vector3(1.1f, 0.84f, 0.84f));
                }
            }
            using (b.Group("Antena", PartRole.Prop))
            {
                var foot = new Vector3(-ix + 0.8f, roofY, iz - 0.8f);
                b.Frustum(foot, 0.07f, 0.04f, 3.4f, 6, Swatch.MetalLight);
                for (int k = 0; k < 4; k++) b.Box(foot + Vector3.up * (2f + k * 0.38f), new Vector3(1.3f - k * 0.24f, 0.04f, 0.04f), Swatch.MetalLight);
                b.Collide(foot + Vector3.up * 1.7f, new Vector3(0.16f, 3.4f, 0.16f));
            }
            if (ix > 6f)
            {
                using (b.Group("Terraco mesa", PartRole.Prop))
                {
                    var foot = new Vector3(ix - 2.2f, roofY, iz - 2f);
                    b.Frustum(foot, 0.3f, 0.06f, 0.08f, 8, Swatch.MetalDark);
                    b.Frustum(foot + Vector3.up * 0.06f, 0.05f, 0.05f, 2.2f, 6, Swatch.WoodLight);
                    b.Frustum(foot + Vector3.up * 0.7f, 0.6f, 0.6f, 0.06f, 8, Swatch.WoodLight);
                    b.Frustum(foot + Vector3.up * 2.1f, 1.5f, 0.05f, 0.5f, 8, spec.panel);
                    b.Collide(foot + Vector3.up * 0.4f, new Vector3(1.1f, 0.8f, 1.1f));
                }
            }
            b.Crate(new Vector3(-ix + 1.2f, roofY, 0.6f), 90f, false);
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
