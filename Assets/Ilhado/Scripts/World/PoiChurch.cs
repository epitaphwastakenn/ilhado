using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class PoiChurch
    {
        static readonly List<WallHole> holes = new List<WallHole>();

        public static void Tower(PoiBuild b, BuildingPlan plan, BuildingStyle style)
        {
            const float size = 3.6f;
            float t = Mathf.Max(0.3f, plan.thickness);
            float front = plan.depth * 0.5f;
            float centerZ = front + size * 0.5f;
            float bottom = plan.floorY - PoiBuildings.floorThickness;
            float ridge = plan.flat ? plan.eaveY + 1.2f : plan.roof.ridgeY;
            float top = Mathf.Max(ridge + 2.6f, plan.eaveY + 5.2f);
            float belfry = top - 2.3f;
            float lowest = float.MaxValue;
            for (int i = 0; i < 9; i++)
            {
                float x = -size * 0.5f - 0.2f + (i % 3) * (size * 0.5f + 0.2f);
                float z = front + (i / 3) * (size * 0.5f + 0.2f);
                lowest = Mathf.Min(lowest, b.GroundAt(x, z));
            }
            BuildingStyle tower = style;
            tower.shutters = false;
            tower.flowerBoxes = false;
            tower.snow = false;
            using (b.Role(PartRole.Foundation))
            {
                float baseHeight = bottom - (lowest - 0.4f);
                b.Faces(new Vector3(0f, lowest - 0.4f + baseHeight * 0.5f, centerZ), Quaternion.identity, new Vector3(size + 0.17f, baseHeight, size + 0.17f), style.foundation, PoiBuild.faceAll & ~PoiBuild.faceBottom);
                b.Collide(new Vector3(0f, (lowest - 0.4f + plan.floorY) * 0.5f, centerZ), new Vector3(size + 0.17f, plan.floorY - lowest + 0.4f, size + 0.17f));
            }
            float inner = size * 0.5f - t;
            using (b.Role(PartRole.Floor))
            {
                b.Faces(new Vector3(0f, plan.floorY - PoiBuildings.floorThickness * 0.5f, centerZ), Quaternion.identity, new Vector3(inner * 2f, PoiBuildings.floorThickness, inner * 2f), style.floorAlt, PoiBuild.faceTop);
            }
            float column = t + 0.06f;
            float cx = size * 0.5f - t * 0.5f;
            for (int sx = -1; sx <= 1; sx += 2)
            {
                for (int sz = -1; sz <= 1; sz += 2) PoiWalls.Corner(b, new Vector3(sx * cx, 0f, centerZ + sz * cx), column, bottom, top + 0.1f, tower, new Vector2(sx, sz));
            }
            for (int side = 0; side < 4; side++)
            {
                var wall = new WallSpec { thickness = t, bottom = bottom, top = top + 0.06f, topVisible = true };
                switch (side)
                {
                    case 0:
                        wall.start = new Vector3(-cx + column * 0.5f, 0f, centerZ + cx);
                        wall.along = Vector3.right;
                        wall.outward = Vector3.forward;
                        break;
                    case 1:
                        wall.start = new Vector3(-cx + column * 0.5f, 0f, centerZ - cx);
                        wall.along = Vector3.right;
                        wall.outward = Vector3.back;
                        break;
                    case 2:
                        wall.start = new Vector3(-cx, 0f, centerZ - cx + column * 0.5f);
                        wall.along = Vector3.forward;
                        wall.outward = Vector3.left;
                        break;
                    default:
                        wall.start = new Vector3(cx, 0f, centerZ - cx + column * 0.5f);
                        wall.along = Vector3.forward;
                        wall.outward = Vector3.right;
                        break;
                }
                wall.length = cx * 2f - column;
                float middle = wall.length * 0.5f;
                holes.Clear();
                if (side == 0) holes.Add(new WallHole { center = middle, width = 1.7f + PoiWalls.frameWidth * 2f, bottom = plan.floorY, top = plan.floorY + 2.8f, style = HoleStyle.WideDoor });
                if (side == 1) holes.Add(new WallHole { center = middle, width = 1.9f, bottom = plan.floorY, top = plan.floorY + 2.9f, style = HoleStyle.Gap });
                if (side >= 2) holes.Add(new WallHole { center = middle, width = 0.7f, bottom = plan.floorY + 4.2f, top = plan.floorY + 5.4f, style = HoleStyle.Tall });
                holes.Add(new WallHole { center = middle, width = 1.2f, bottom = belfry, top = belfry + 1.6f, style = HoleStyle.Plain });
                PoiWalls.Build(b, wall, tower, holes);
            }
            b.Room(new Vector3(0f, plan.floorY, centerZ), new Vector2(inner, inner), "Torre");
            b.Shell(new Vector3(0f, plan.floorY, centerZ), new Vector2(size * 0.5f, size * 0.5f), top - plan.floorY);
            using (b.Role(PartRole.Structure))
            {
                b.Faces(new Vector3(0f, belfry - 0.1f, centerZ), Quaternion.identity, new Vector3(inner * 2f, 0.2f, inner * 2f), Swatch.PlankDark, PoiBuild.faceTop | PoiBuild.faceBottom);
                b.Skip(1);
                Bell(new ItemFrame(b, new Vector3(0f, belfry, centerZ), 0f), inner);
                Cornice(b, centerZ, size, top, style);
            }
            float spireBase = top + 0.16f;
            using (b.Role(PartRole.Roof))
            {
                if (b.biome == Biome.Desert)
                {
                    b.Skip(1);
                    Dome(new ItemFrame(b, new Vector3(0f, spireBase, centerZ), 0f), size, style);
                    CrossOnTop(b, new Vector3(0f, spireBase + 0.6f + size * 0.3f - 0.05f, centerZ), Swatch.MetalDark);
                }
                else
                {
                    float height = b.biome == Biome.Tundra ? 6.4f : 5.2f;
                    Swatch slate = b.biome == Biome.Tundra ? Swatch.RoofShingleDark : style.roof;
                    var spire = new ItemFrame(b, new Vector3(0f, spireBase, centerZ), 0f);
                    spire.Canopy(Vector3.zero, 8, size * 0.62f, 0.05f, height, 0.16f, 9, slate, PoiTones.Dark(slate) == slate ? PoiTones.Light(slate) : PoiTones.Dark(slate), b.biome == Biome.Tundra ? Swatch.MetalPlateDark : style.trim);
                    if (b.biome == Biome.Tundra)
                    {
                        using (b.Role(PartRole.Decor)) b.Frustum(new Vector3(0f, spireBase + 0.05f, centerZ), size * 0.64f, size * 0.42f, height * 0.33f, 8, Swatch.Snow);
                    }
                    CrossOnTop(b, new Vector3(0f, spireBase + height - 0.15f, centerZ), Swatch.Gold);
                }
            }
            b.Mark(new Vector3(0f, 0f, centerZ), size + 0.4f, size + 0.4f, style.roof);
            b.ObstacleLine(new Vector3(-size * 0.5f, 0f, centerZ + size * 0.5f), new Vector3(-1.1f, 0f, centerZ + size * 0.5f), 0.4f);
            b.ObstacleLine(new Vector3(1.1f, 0f, centerZ + size * 0.5f), new Vector3(size * 0.5f, 0f, centerZ + size * 0.5f), 0.4f);
            b.ObstacleLine(new Vector3(-size * 0.5f, 0f, front), new Vector3(-size * 0.5f, 0f, front + size), 0.4f);
            b.ObstacleLine(new Vector3(size * 0.5f, 0f, front), new Vector3(size * 0.5f, 0f, front + size), 0.4f);
            float drop = plan.floorY - b.GroundAt(0f, front + size + 0.6f);
            if (drop > 0.12f) TowerSteps(b, style, front + size, plan.floorY, drop);
        }

        static void Bell(ItemFrame f, float inner)
        {
            f.Block(new Vector3(0f, 1.71f, 0f), new Vector3(inner * 2f, 0.16f, 0.16f), 0.02f, Swatch.WoodDark);
            using (f.Piece(Swatch.Gold))
            {
                f.Lathe(new Vector3(0f, 0.5f, 0f), 14, stackalloc Spin[] { new Spin(0.36f, 0.04f, Swatch.BrassDark), new Spin(0.45f, 0f, Swatch.BrassDark), new Spin(0.46f, 0.05f, Swatch.Gold), new Spin(0.4f, 0.1f, Swatch.Brass), new Spin(0.34f, 0.24f, Swatch.Gold), new Spin(0.3f, 0.26f, Swatch.BrassDark), new Spin(0.27f, 0.52f, Swatch.Gold), new Spin(0.24f, 0.7f, Swatch.Gold), new Spin(0.25f, 0.72f, Swatch.BrassDark), new Spin(0.18f, 0.84f, Swatch.Gold), new Spin(0.07f, 0.88f, Swatch.Brass), new Spin(0.06f, 0.96f, Swatch.BrassDark), new Spin(0f, 0.97f, Swatch.BrassDark) });
                f.Lathe(new Vector3(0f, 0.36f, 0f), 7, stackalloc Spin[] { new Spin(0f, 0f, Swatch.MetalDark), new Spin(0.08f, 0.05f, Swatch.MetalDark), new Spin(0.08f, 0.11f, Swatch.MetalPlateDark), new Spin(0.022f, 0.16f, Swatch.MetalDark), new Spin(0.022f, 0.6f, Swatch.MetalDark) });
                for (int side = -1; side <= 1; side += 2) f.Pipe(0.024f, 5, Swatch.MetalDark, false, stackalloc Vector3[] { new Vector3(side * 0.05f, 1.42f, 0f), new Vector3(side * 0.12f, 1.52f, 0f), new Vector3(side * 0.12f, 1.66f, 0f) });
                f.Lathe(new Vector3(inner - 0.12f, 1.71f, 0f), Quaternion.Euler(0f, 0f, 90f), 12, stackalloc Spin[] { new Spin(0.3f, 0f, Swatch.WoodDark), new Spin(0.36f, 0f, Swatch.WoodLight), new Spin(0.36f, 0.05f, Swatch.WoodLight), new Spin(0.3f, 0.05f, Swatch.WoodDark), new Spin(0.3f, 0f, Swatch.WoodDark) });
                for (int i = 0; i < 3; i++) f.Box(new Vector3(inner - 0.145f, 1.71f, 0f), Quaternion.Euler(i * 60f, 0f, 0f), new Vector3(0.04f, 0.64f, 0.04f), Swatch.WoodDark);
                f.Pipe(0.014f, 4, Swatch.Rope, false, stackalloc Vector3[] { new Vector3(inner - 0.145f, 1.71f, 0.36f), new Vector3(inner - 0.145f, 0.7f, 0.37f), new Vector3(inner - 0.145f, -0.08f, 0.36f) });
            }
        }

        static void Dome(ItemFrame f, float size, BuildingStyle style)
        {
            using (f.Round(Swatch.PlasterWhite))
            {
                f.Lathe(Vector3.zero, 16, stackalloc Spin[] { new Spin(size * 0.44f, 0f, PoiTones.Dark(style.wall)), new Spin(size * 0.44f, 0.12f, style.wall), new Spin(size * 0.4f, 0.16f, style.wall), new Spin(size * 0.38f, 0.5f, style.wall), new Spin(size * 0.41f, 0.55f, PoiTones.Dark(style.wall)), new Spin(size * 0.41f, 0.63f, PoiTones.Light(style.wall)), new Spin(size * 0.36f, 0.65f, PoiTones.Light(style.wall)) });
                f.Staves(new Vector3(0f, 0.6f, 0f), Quaternion.identity, 16, Swatch.PlasterWhite, Swatch.FloorTile, stackalloc Spin[] { new Spin(size * 0.36f, 0f, Swatch.PlasterWhite), new Spin(size * 0.352f, size * 0.09f, Swatch.PlasterWhite), new Spin(size * 0.31f, size * 0.17f, Swatch.PlasterWhite), new Spin(size * 0.23f, size * 0.24f, Swatch.PlasterWhite), new Spin(size * 0.12f, size * 0.285f, Swatch.PlasterWhite), new Spin(0f, size * 0.3f, Swatch.PlasterWhite) });
                for (int i = 0; i < 8; i++)
                {
                    Quaternion turn = Quaternion.Euler(0f, i * 45f + 22.5f, 0f);
                    f.Box(turn * new Vector3(0f, 0.33f, size * 0.375f), turn, new Vector3(0.2f, 0.26f, 0.05f), Swatch.ClothBlack);
                    f.Box(turn * new Vector3(0f, 0.19f, size * 0.385f), turn, new Vector3(0.28f, 0.04f, 0.06f), PoiTones.Light(style.wall));
                }
            }
        }

        static void Cornice(PoiBuild b, float centerZ, float size, float top, BuildingStyle style)
        {
            Swatch trim = b.biome == Biome.Desert ? style.wallAlt : style.trim;
            var f = new ItemFrame(b, new Vector3(0f, top, centerZ), 0f);
            float half = size * 0.5f;
            f.Loft(Vector3.zero, Quaternion.identity, PoiTones.Dark(trim), trim, PoiShapes.capBoth, stackalloc Hoop[] { new Hoop(-0.1f, half + 0.04f, half + 0.04f, 0f, PoiTones.Dark(trim)), new Hoop(0f, half + 0.12f, half + 0.12f, 0f, trim), new Hoop(0.08f, half + 0.16f, half + 0.16f, 0f, trim), new Hoop(0.16f, half + 0.12f, half + 0.12f, 0f, PoiTones.Light(trim)) });
        }

        static void CrossOnTop(PoiBuild b, Vector3 bottom, Swatch swatch)
        {
            var f = new ItemFrame(b, bottom, 0f);
            using (f.Piece(swatch))
            {
                f.Lathe(Vector3.zero, 8, stackalloc Spin[] { new Spin(0.09f, -0.05f, PoiTones.Dark(swatch)), new Spin(0.13f, 0.02f, swatch), new Spin(0.13f, 0.1f, swatch), new Spin(0.05f, 0.18f, PoiTones.Dark(swatch)), new Spin(0.035f, 0.26f, swatch) });
                f.Shape(new Vector3(0f, 0.2f, 0f), Quaternion.identity, 0.09f, 0.018f, swatch, stackalloc Vector2[] { new Vector2(-0.045f, 0f), new Vector2(0.045f, 0f), new Vector2(0.04f, 0.5f), new Vector2(0.24f, 0.49f), new Vector2(0.3f, 0.46f), new Vector2(0.3f, 0.66f), new Vector2(0.24f, 0.63f), new Vector2(0.04f, 0.62f), new Vector2(0.05f, 0.84f), new Vector2(0.09f, 0.92f), new Vector2(-0.09f, 0.92f), new Vector2(-0.05f, 0.84f), new Vector2(-0.04f, 0.62f), new Vector2(-0.24f, 0.63f), new Vector2(-0.3f, 0.66f), new Vector2(-0.3f, 0.46f), new Vector2(-0.24f, 0.49f), new Vector2(-0.04f, 0.5f) });
            }
        }

        static void TowerSteps(PoiBuild b, BuildingStyle style, float face, float floor, float drop)
        {
            int count = Mathf.Max(1, Mathf.CeilToInt(drop / 0.2f) - 1);
            float rise = drop / (count + 1);
            using (b.Group("Escadaria", PartRole.Floor, true))
            {
                for (int k = 0; k < count; k++)
                {
                    float topY = floor - rise * (k + 1);
                    float z = face + 0.09f + k * 0.32f + 0.16f;
                    if (topY - b.GroundAt(0f, z) < 0.07f) break;
                    float ground = b.GroundAt(0f, z) - 0.15f;
                    float height = topY - ground;
                    var f = new ItemFrame(b, new Vector3(0f, ground, z), 0f);
                    f.Stand(Vector3.zero, Quaternion.identity, new Vector3(2.6f, height, 0.32f), 0.022f, k % 2 == 0 ? Swatch.StoneBlock : Swatch.StoneBlockDark, Swatch.RockLight);
                    b.Collide(new Vector3(0f, ground + height * 0.5f, z), new Vector3(2.6f, height, 0.32f));
                }
            }
        }

        public static void Graveyard(PoiBuild b, Vector3 center, float width, float depth, float yaw)
        {
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            Swatch stone = b.biome == Biome.Desert ? Swatch.Sandstone : Swatch.StoneBlock;
            using (b.Group("Cemiterio", PartRole.Prop))
            {
                int rows = Mathf.Max(1, Mathf.FloorToInt((depth - 1.2f) / 1.9f));
                int columns = Mathf.Max(1, Mathf.FloorToInt((width - 1.0f) / 1.3f));
                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < columns; c++)
                    {
                        if (b.Chance(0.2f)) continue;
                        Vector3 local = new Vector3(-width * 0.5f + 0.9f + c * 1.3f, 0f, -depth * 0.5f + 1.1f + r * 1.9f);
                        Vector3 spot = center + rotation * local;
                        spot.y = b.GroundAt(spot.x, spot.z);
                        Grave(b, spot, yaw + b.Range(-4f, 4f), stone);
                    }
                }
                PoiProps.Fence(b, Corner(b, center, rotation, -width * 0.5f, -depth * 0.5f), Corner(b, center, rotation, width * 0.5f, -depth * 0.5f), FenceKind.Stone, stone);
                PoiProps.Fence(b, Corner(b, center, rotation, -width * 0.5f, depth * 0.5f), Corner(b, center, rotation, -0.8f, depth * 0.5f), FenceKind.Stone, stone);
                PoiProps.Fence(b, Corner(b, center, rotation, 0.8f, depth * 0.5f), Corner(b, center, rotation, width * 0.5f, depth * 0.5f), FenceKind.Stone, stone);
                PoiProps.Fence(b, Corner(b, center, rotation, -width * 0.5f, -depth * 0.5f), Corner(b, center, rotation, -width * 0.5f, depth * 0.5f), FenceKind.Stone, stone);
                PoiProps.Fence(b, Corner(b, center, rotation, width * 0.5f, -depth * 0.5f), Corner(b, center, rotation, width * 0.5f, depth * 0.5f), FenceKind.Stone, stone);
            }
        }

        static Vector3 Corner(PoiBuild b, Vector3 center, Quaternion rotation, float x, float z)
        {
            Vector3 point = center + rotation * new Vector3(x, 0f, z);
            point.y = b.GroundAt(point.x, point.z);
            return point;
        }

        static void Grave(PoiBuild b, Vector3 spot, float yaw, Swatch stone)
        {
            Quaternion facing = Quaternion.Euler(0f, yaw, 0f);
            using (b.Group("Tumulo", PartRole.Prop))
            {
                int kind = b.Next(0, 3);
                int seed = PoiGoods.Seed(b, spot);
                var f = new ItemFrame(b, spot, facing);
                PoiRelics.Grave(f, kind, stone, seed);
                if (b.biome == Biome.Island && b.Chance(0.6f))
                {
                    Swatch bloom = b.Pick(Swatch.ClothRed, Swatch.ClothYellow, Swatch.White);
                    b.Skip(1);
                    using (b.Role(PartRole.Vegetation)) PoiRelics.Bouquet(f, new Vector3(0.22f, 0.0f, -0.28f), bloom, seed);
                }
            }
        }
    }
}
