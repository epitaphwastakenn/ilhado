using UnityEngine;

namespace Ilhado
{
    public readonly struct ItemFrame
    {
        public readonly PoiBuild b;
        public readonly Vector3 origin;
        public readonly Quaternion rotation;

        public ItemFrame(PoiBuild b, Vector3 origin, float yaw)
        {
            this.b = b;
            this.origin = origin;
            rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        public Vector3 At(Vector3 local) => origin + rotation * local;

        public void Box(Vector3 center, Vector3 size, Swatch swatch) => b.Box(At(center), rotation, size, swatch);

        public void Box(Vector3 center, Quaternion turn, Vector3 size, Swatch swatch) => b.Box(At(center), rotation * turn, size, swatch);

        public void Faces(Vector3 center, Vector3 size, Swatch swatch, int mask) => b.Faces(At(center), rotation, size, swatch, mask);

        public void Cylinder(Vector3 bottom, float radius, float height, int sides, Swatch swatch) => b.Frustum(At(bottom), radius, radius, height, sides, swatch);

        public void Frustum(Vector3 bottom, float r0, float r1, float height, int sides, Swatch swatch) => b.Frustum(At(bottom), r0, r1, height, sides, swatch);

        public void Rod(Vector3 from, Vector3 to, float radius, Swatch swatch) => b.Rod(At(from), At(to), radius, radius, 6, swatch, 0f);

        public void Blob(Vector3 center, Vector3 radii, Swatch swatch) => b.Blob(At(center), radii, 0.15f, swatch);

        public void Glow(Vector3 center, Vector3 size, Swatch swatch) => b.Glow(At(center), rotation, size, swatch);

        public void Solid(Vector3 center, Vector3 size) => b.CollideRotated(At(center), rotation, size);

        public void Solid(Vector3 center, Quaternion turn, Vector3 size) => b.CollideRotated(At(center), rotation * turn, size);
    }

    public static class PoiFurniture
    {
        public static void Bed(PoiBuild b, Vector3 position, float yaw, float width, Swatch blanket, Swatch wood)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Cama", PartRole.Furniture))
            {
                f.Box(new Vector3(0f, 0.17f, 0f), new Vector3(width, 0.34f, 1.96f), wood);
                f.Box(new Vector3(0f, 0.44f, 0.02f), new Vector3(width - 0.1f, 0.2f, 1.88f), Swatch.PlasterWhite);
                f.Box(new Vector3(0f, 0.49f, 0.3f), new Vector3(width - 0.02f, 0.18f, 1.24f), blanket);
                int pillows = width > 1.2f ? 2 : 1;
                for (int i = 0; i < pillows; i++)
                {
                    float x = pillows == 1 ? 0f : (i == 0 ? -1f : 1f) * width * 0.24f;
                    f.Box(new Vector3(x, 0.6f, -0.72f), new Vector3(Mathf.Min(0.6f, width * 0.42f), 0.12f, 0.34f), Swatch.White);
                }
                f.Box(new Vector3(0f, 0.44f, -1.0f), new Vector3(width + 0.08f, 0.88f, 0.08f), wood);
                f.Box(new Vector3(0f, 0.895f, -0.945f), new Vector3(width, 0.07f, 0.12f), PoiStyles.Darker(wood));
                f.Box(new Vector3(0f, 0.3f, 1.0f), new Vector3(width + 0.08f, 0.6f, 0.08f), wood);
                f.Solid(new Vector3(0f, 0.35f, 0f), new Vector3(width + 0.08f, 0.7f, 2.08f));
                f.LootShelf(new Vector3(0f, 0.585f, 0.35f), width * 0.5f - 0.1f, 0.5f);
            }
        }

        public static void BunkBed(PoiBuild b, Vector3 position, float yaw, Swatch blanket)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Beliche", PartRole.Furniture))
            {
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2) f.Box(new Vector3(sx * 0.46f, 0.8f, sz * 0.98f), new Vector3(0.06f, 1.6f, 0.06f), Swatch.MetalDark);
                }
                for (int level = 0; level < 2; level++)
                {
                    float y = level == 0 ? 0.3f : 1.18f;
                    f.Box(new Vector3(0f, y, 0f), new Vector3(0.86f, 0.08f, 1.9f), Swatch.MetalPlateDark);
                    f.Box(new Vector3(0f, y + 0.12f, 0.02f), new Vector3(0.8f, 0.16f, 1.84f), Swatch.ClothOlive);
                    f.Box(new Vector3(0f, y + 0.17f, 0.3f), new Vector3(0.86f, 0.14f, 1.2f), blanket);
                    f.Box(new Vector3(0f, y + 0.26f, -0.72f), new Vector3(0.5f, 0.1f, 0.3f), Swatch.PlasterWhite);
                }
                for (int sz = -1; sz <= 1; sz += 2) f.Box(new Vector3(0f, 1.56f, sz * 0.98f), new Vector3(0.86f, 0.06f, 0.06f), Swatch.MetalDark);
                f.Box(new Vector3(0.46f, 1.42f, 0f), new Vector3(0.05f, 0.05f, 1.9f), Swatch.MetalDark);
                f.Solid(new Vector3(0f, 0.8f, 0f), new Vector3(1f, 1.6f, 2.02f));
                f.LootShelf(new Vector3(0f, 0.545f, 0.3f), 0.36f, 0.5f);
            }
        }

        public static void HospitalBed(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Maca", PartRole.Furniture))
            {
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2) f.Box(new Vector3(sx * 0.42f, 0.28f, sz * 0.9f), new Vector3(0.05f, 0.56f, 0.05f), Swatch.MetalLight);
                }
                f.Box(new Vector3(0f, 0.56f, 0f), new Vector3(0.9f, 0.08f, 1.9f), Swatch.MetalLight);
                f.Box(new Vector3(0f, 0.68f, 0.25f), new Vector3(0.84f, 0.16f, 1.36f), Swatch.PlasterWhite);
                f.Box(new Vector3(0f, 0.88f, -0.62f), Quaternion.Euler(-28f, 0f, 0f), new Vector3(0.84f, 0.12f, 0.68f), Swatch.PlasterWhite);
                f.Box(new Vector3(0f, 0.75f, 0.53f), new Vector3(0.78f, 0.1f, 0.64f), Swatch.PlasterSky);
                for (int sx = -1; sx <= 1; sx += 2) f.Box(new Vector3(sx * 0.46f, 0.78f, 0.1f), new Vector3(0.03f, 0.03f, 1.1f), Swatch.MetalLight);
                f.Box(new Vector3(0f, 0.55f, -0.98f), new Vector3(0.92f, 0.95f, 0.05f), Swatch.MetalLight);
                f.Solid(new Vector3(0f, 0.45f, 0f), new Vector3(0.96f, 0.9f, 2f));
                f.LootShelf(new Vector3(0f, 0.805f, 0.52f), 0.34f, 0.28f);
            }
        }

        public static void IvStand(PoiBuild b, Vector3 position)
        {
            using (b.Group("Soro", PartRole.Decor))
            {
                b.Frustum(position, 0.22f, 0.22f, 0.04f, 5, Swatch.MetalDark);
                b.Frustum(position + Vector3.up * 0.04f, 0.02f, 0.02f, 1.7f, 5, Swatch.MetalLight);
                b.Box(position + new Vector3(0.1f, 1.62f, 0f), new Vector3(0.22f, 0.02f, 0.02f), Swatch.MetalLight);
                b.Box(position + new Vector3(0.18f, 1.53f, 0f), new Vector3(0.1f, 0.16f, 0.05f), Swatch.Glass);
            }
        }

        public static void Nightstand(PoiBuild b, Vector3 position, float yaw, Swatch wood)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Criado", PartRole.Furniture))
            {
                f.Faces(new Vector3(0f, 0.28f, -0.015f), new Vector3(0.44f, 0.56f, 0.37f), wood, PoiBuild.faceAll & ~PoiBuild.faceBottom);
                f.Box(new Vector3(0f, 0.4f, 0.19f), new Vector3(0.4f, 0.16f, 0.03f), PoiStyles.Darker(wood));
                f.Box(new Vector3(0f, 0.18f, 0.19f), new Vector3(0.4f, 0.22f, 0.03f), PoiStyles.Darker(wood));
                f.Box(new Vector3(0f, 0.4f, 0.225f), new Vector3(0.06f, 0.03f, 0.04f), Swatch.Gold);
                using (b.Role(PartRole.Decor))
                {
                    f.Cylinder(new Vector3(-0.08f, 0.56f, -0.04f), 0.06f, 0.18f, 6, Swatch.MetalDark);
                    f.Frustum(new Vector3(-0.08f, 0.74f, -0.04f), 0.13f, 0.08f, 0.14f, 8, Swatch.Canvas);
                }
                f.Solid(new Vector3(0f, 0.28f, 0f), new Vector3(0.44f, 0.56f, 0.4f));
            }
        }

        public static void Wardrobe(PoiBuild b, Vector3 position, float yaw, Swatch wood)
        {
            var f = new ItemFrame(b, position, yaw);
            Swatch door = PoiStyles.Darker(wood) == wood ? Swatch.WoodLight : PoiStyles.Darker(wood);
            using (b.Group("Guarda-roupa", PartRole.Furniture))
            {
                f.Faces(new Vector3(0f, 0.95f, -0.015f), new Vector3(1.0f, 1.9f, 0.53f), wood, PoiBuild.faceAll & ~PoiBuild.faceBottom);
                for (int side = -1; side <= 1; side += 2)
                {
                    f.Box(new Vector3(side * 0.25f, 0.98f, 0.27f), new Vector3(0.48f, 1.76f, 0.03f), door);
                    f.Box(new Vector3(side * 0.05f, 1.0f, 0.3f), new Vector3(0.03f, 0.16f, 0.03f), Swatch.Gold);
                }
                f.Box(new Vector3(0f, 1.93f, 0f), new Vector3(1.06f, 0.06f, 0.6f), wood);
                f.Solid(new Vector3(0f, 0.96f, 0f), new Vector3(1.0f, 1.92f, 0.58f));
            }
        }

        public static void Dresser(PoiBuild b, Vector3 position, float yaw, Swatch wood)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Comoda", PartRole.Furniture))
            {
                f.Faces(new Vector3(0f, 0.42f, -0.015f), new Vector3(1.0f, 0.84f, 0.45f), wood, PoiBuild.faceAll & ~PoiBuild.faceBottom);
                for (int k = 0; k < 3; k++)
                {
                    float y = 0.14f + k * 0.26f;
                    f.Box(new Vector3(0f, y, 0.225f), new Vector3(0.94f, 0.22f, 0.03f), PoiStyles.Darker(wood) == wood ? Swatch.WoodLight : PoiStyles.Darker(wood));
                    f.Box(new Vector3(0f, y, 0.255f), new Vector3(0.12f, 0.03f, 0.03f), Swatch.Gold);
                }
                using (b.Role(PartRole.Decor))
                {
                    f.Frustum(new Vector3(0.3f, 0.84f, -0.05f), 0.07f, 0.05f, 0.2f, 6, b.Pick(Swatch.ClothBlue, Swatch.Clay, Swatch.Glass));
                    f.Box(new Vector3(-0.2f, 0.865f, -0.08f), new Vector3(0.26f, 0.05f, 0.2f), b.Pick(Swatch.ClothRed, Swatch.ClothBlue, Swatch.PaintGreen));
                }
                f.Solid(new Vector3(0f, 0.42f, 0f), new Vector3(1.0f, 0.84f, 0.5f));
                f.LootTop(new Vector3(0.07f, 0.84f, 0.02f), 0.13f, 0.2f);
            }
        }

        public static void Chest(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Bau", PartRole.Furniture))
            {
                f.Box(new Vector3(0f, 0.2f, 0f), new Vector3(0.9f, 0.4f, 0.48f), Swatch.WoodDark);
                f.Box(new Vector3(0f, 0.45f, 0f), new Vector3(0.96f, 0.1f, 0.54f), Swatch.WoodLight);
                for (int side = -1; side <= 1; side += 2) f.Box(new Vector3(side * 0.3f, 0.27f, 0f), new Vector3(0.06f, 0.56f, 0.6f), Swatch.MetalDark);
                f.Solid(new Vector3(0f, 0.25f, 0f), new Vector3(0.94f, 0.5f, 0.6f));
                f.LootTop(new Vector3(0f, 0.5f, 0f), 0.26f, 0.22f);
            }
        }

        public static void KitchenCounter(PoiBuild b, Vector3 position, float yaw, float length, Swatch body, Swatch top)
        {
            var f = new ItemFrame(b, position, yaw);
            const float depth = 0.62f;
            const float height = 0.9f;
            using (b.Group("Bancada", PartRole.Furniture))
            {
                f.Faces(new Vector3(0f, 0.4225f, -0.02f), new Vector3(length, 0.845f, depth - 0.04f), body, PoiBuild.faceAll & ~PoiBuild.faceBottom & ~PoiBuild.faceTop);
                int doors = Mathf.Max(1, Mathf.RoundToInt(length / 0.5f));
                float doorWidth = length / doors;
                for (int i = 0; i < doors; i++)
                {
                    float x = -length * 0.5f + (i + 0.5f) * doorWidth;
                    f.Box(new Vector3(x, 0.5f, depth * 0.5f - 0.025f), new Vector3(doorWidth - 0.03f, 0.68f, 0.03f), PoiStyles.Darker(body) == body ? Swatch.PlasterCream : PoiStyles.Darker(body));
                    f.Box(new Vector3(x + doorWidth * 0.3f, 0.72f, depth * 0.5f + 0.005f), new Vector3(0.03f, 0.1f, 0.03f), Swatch.MetalLight);
                }
                float sink = length > 1.3f ? length * 0.18f : 0f;
                const float sinkWidth = 0.56f;
                const float slab = 0.05f;
                float y = height - slab * 0.5f;
                if (sink > 0f)
                {
                    float left = sink - sinkWidth * 0.5f;
                    float right = sink + sinkWidth * 0.5f;
                    f.Box(new Vector3((-length * 0.5f - 0.01f + left) * 0.5f, y, 0f), new Vector3(left + length * 0.5f + 0.01f, slab, depth + 0.02f), top);
                    f.Box(new Vector3((right + length * 0.5f + 0.01f) * 0.5f, y, 0f), new Vector3(length * 0.5f + 0.01f - right, slab, depth + 0.02f), top);
                    f.Box(new Vector3(sink, y, -depth * 0.5f + 0.08f), new Vector3(sinkWidth, slab, 0.17f), top);
                    f.Box(new Vector3(sink, y, depth * 0.5f - 0.03f), new Vector3(sinkWidth, slab, 0.09f), top);
                    f.Box(new Vector3(sink, height - 0.13f, 0.02f), new Vector3(sinkWidth, 0.16f, 0.36f), Swatch.MetalLight);
                    f.Box(new Vector3(sink, height + 0.04f, -depth * 0.5f + 0.06f), new Vector3(0.05f, 0.08f, 0.05f), Swatch.MetalLight);
                    f.Box(new Vector3(sink, height + 0.065f, -depth * 0.5f + 0.15f), new Vector3(0.04f, 0.03f, 0.16f), Swatch.MetalLight);
                }
                else
                {
                    f.Box(new Vector3(0f, y, 0f), new Vector3(length + 0.02f, slab, depth + 0.02f), top);
                }
                using (b.Role(PartRole.Decor))
                {
                    if (length > 1.6f) f.Cylinder(new Vector3(-length * 0.5f + 0.3f, height, -0.05f), 0.1f, 0.14f, 8, Swatch.MetalDark);
                    if (length > 1.0f) f.Box(new Vector3(length * 0.5f - 0.3f, height + 0.015f, 0f), new Vector3(0.36f, 0.03f, 0.26f), Swatch.WoodLight);
                }
                f.Solid(new Vector3(0f, height * 0.5f, 0f), new Vector3(length, height, depth));
                float lootLeft = -length * 0.5f + (length > 1.6f ? 0.44f : 0.08f);
                float lootRight = length > 1.3f ? length * 0.18f - 0.31f : length * 0.5f - 0.52f;
                f.LootTop(new Vector3((lootLeft + lootRight) * 0.5f, height, 0.02f), (lootRight - lootLeft) * 0.5f, 0.26f);
            }
        }

        public static void Stove(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Fogao", PartRole.Furniture))
            {
                f.Box(new Vector3(0f, 0.45f, 0f), new Vector3(0.62f, 0.9f, 0.6f), Swatch.PlasterWhite);
                f.Box(new Vector3(0f, 0.42f, 0.315f), new Vector3(0.5f, 0.36f, 0.03f), Swatch.ClothBlack);
                f.Box(new Vector3(0f, 0.56f, 0.345f), new Vector3(0.4f, 0.03f, 0.03f), Swatch.MetalLight);
                for (int i = 0; i < 4; i++) f.Cylinder(new Vector3(i % 2 == 0 ? -0.15f : 0.15f, 0.9f, i < 2 ? -0.12f : 0.12f), 0.08f, 0.03f, 8, Swatch.MetalDark);
                f.Box(new Vector3(0f, 1.0f, -0.27f), new Vector3(0.62f, 0.2f, 0.06f), Swatch.PlasterWhite);
                for (int i = 0; i < 4; i++) f.Box(new Vector3(-0.21f + i * 0.14f, 1.0f, -0.225f), new Vector3(0.05f, 0.05f, 0.03f), Swatch.MetalDark);
                f.Solid(new Vector3(0f, 0.5f, 0f), new Vector3(0.62f, 1.0f, 0.6f));
            }
        }

        public static void WoodStove(PoiBuild b, Vector3 position, float yaw, float pipeTop, int attachTo)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Fogareiro", PartRole.Furniture))
            {
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2) f.Box(new Vector3(sx * 0.26f, 0.08f, sz * 0.2f), new Vector3(0.06f, 0.16f, 0.06f), Swatch.ClothBlack);
                }
                f.Box(new Vector3(0f, 0.46f, 0f), new Vector3(0.66f, 0.6f, 0.52f), Swatch.ClothBlack);
                f.Box(new Vector3(0f, 0.8f, 0f), new Vector3(0.72f, 0.08f, 0.58f), Swatch.MetalDark);
                f.Box(new Vector3(0f, 0.44f, 0.275f), new Vector3(0.36f, 0.28f, 0.03f), Swatch.MetalDark);
                f.Glow(new Vector3(0f, 0.44f, 0.31f), new Vector3(0.24f, 0.14f, 0.04f), Swatch.Ember);
                f.Solid(new Vector3(0f, 0.42f, 0f), new Vector3(0.72f, 0.84f, 0.58f));
            }
            using (b.Group("Cano", PartRole.Structure, attachTo))
            {
                f.Cylinder(new Vector3(0f, 0.84f, -0.08f), 0.08f, pipeTop - position.y - 0.84f, 8, Swatch.MetalDark);
                f.Frustum(new Vector3(0f, pipeTop - position.y, -0.08f), 0.16f, 0.05f, 0.14f, 8, Swatch.MetalDark);
            }
        }

        public static void Fridge(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Geladeira", PartRole.Furniture))
            {
                f.Faces(new Vector3(0f, 0.92f, -0.015f), new Vector3(0.7f, 1.84f, 0.63f), Swatch.PlasterWhite, PoiBuild.faceAll & ~PoiBuild.faceBottom);
                f.Box(new Vector3(0f, 1.55f, 0.315f), new Vector3(0.68f, 0.5f, 0.03f), Swatch.White);
                f.Box(new Vector3(0f, 0.65f, 0.315f), new Vector3(0.68f, 1.24f, 0.03f), Swatch.White);
                f.Box(new Vector3(-0.28f, 1.45f, 0.345f), new Vector3(0.03f, 0.22f, 0.03f), Swatch.MetalLight);
                f.Box(new Vector3(-0.28f, 1.0f, 0.345f), new Vector3(0.03f, 0.3f, 0.03f), Swatch.MetalLight);
                f.Solid(new Vector3(0f, 0.92f, 0f), new Vector3(0.7f, 1.84f, 0.66f));
            }
        }

        public static void Shelf(
            PoiBuild b,
            Vector3 position,
            float yaw,
            float width,
            float height,
            float depth,
            Swatch wood,
            bool goods)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Estante", PartRole.Furniture))
            {
                for (int side = -1; side <= 1; side += 2) f.Box(new Vector3(side * (width * 0.5f - 0.025f), height * 0.5f, 0f), new Vector3(0.05f, height, depth), wood);
                f.Box(new Vector3(0f, height * 0.5f, -depth * 0.5f + 0.015f), new Vector3(width - 0.1f, height, 0.03f), PoiStyles.Darker(wood));
                int levels = Mathf.Max(2, Mathf.RoundToInt(height / 0.42f));
                int openLevel = 1 + Mathf.Abs(PoiLoot.Hash(b.World(position))) % 2;
                float spacing = (height - 0.08f) / levels;
                for (int k = 0; k <= levels; k++)
                {
                    float y = 0.04f + k * spacing;
                    f.Box(new Vector3(0f, Mathf.Min(y, height - 0.02f), 0.015f), new Vector3(width - 0.1f, 0.04f, depth - 0.03f), wood);
                    if (!goods || k == levels) continue;
                    bool open = k == openLevel;
                    using (b.Role(PartRole.Decor)) Goods(b, f, new Vector3(0f, y + 0.02f, 0.02f), width - 0.16f, depth - 0.1f, spacing - 0.08f, open);
                    if (open) f.LootShelf(new Vector3(0f, y + 0.02f, 0.03f), width * 0.5f - 0.1f, depth * 0.5f - 0.06f);
                }
                f.Solid(new Vector3(0f, height * 0.5f, 0f), new Vector3(width, height, depth));
            }
        }

        static void Goods(PoiBuild b, ItemFrame f, Vector3 shelf, float width, float depth, float clearance) => Goods(b, f, shelf, width, depth, clearance, false);

        static void Goods(PoiBuild b, ItemFrame f, Vector3 shelf, float width, float depth, float clearance, bool empty)
        {
            float cursor = -width * 0.5f;
            int guard = 0;
            while (cursor < width * 0.5f - 0.06f && guard++ < 40)
            {
                float w = b.Range(0.07f, 0.2f);
                if (cursor + w > width * 0.5f) break;
                float h = Mathf.Min(clearance - 0.02f, b.Range(0.12f, 0.3f));
                if (b.Chance(0.25f))
                {
                    cursor += w + 0.03f;
                    continue;
                }
                bool round = b.Chance(0.4f);
                float deep = round ? 0f : depth * b.Range(0.6f, 0.95f);
                Swatch paint = PoiStyles.Goods(b);
                if (empty)
                {
                    cursor += w + 0.015f;
                    continue;
                }
                if (round) f.Cylinder(shelf + new Vector3(cursor + w * 0.5f, 0f, 0f), w * 0.45f, h, 6, paint);
                else f.Box(shelf + new Vector3(cursor + w * 0.5f, h * 0.5f, 0f), new Vector3(w - 0.01f, h, deep), paint);
                cursor += w + 0.015f;
            }
        }

        public static void Books(PoiBuild b, Vector3 position, float yaw, float width, float height)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Livros", PartRole.Furniture))
            {
                const float depth = 0.34f;
                for (int side = -1; side <= 1; side += 2) f.Box(new Vector3(side * (width * 0.5f - 0.025f), height * 0.5f, 0f), new Vector3(0.05f, height, depth), Swatch.WoodDark);
                f.Box(new Vector3(0f, height * 0.5f, -depth * 0.5f + 0.015f), new Vector3(width - 0.1f, height, 0.03f), Swatch.WoodDark);
                int levels = Mathf.Max(2, Mathf.RoundToInt(height / 0.38f));
                float spacing = (height - 0.06f) / levels;
                for (int k = 0; k <= levels; k++)
                {
                    float y = 0.03f + k * spacing;
                    f.Box(new Vector3(0f, Mathf.Min(y, height - 0.02f), 0.015f), new Vector3(width - 0.1f, 0.04f, depth - 0.03f), Swatch.WoodDark);
                    if (k == levels) continue;
                    float cursor = -width * 0.5f + 0.06f;
                    using (b.Role(PartRole.Decor))
                    {
                        while (cursor < width * 0.5f - 0.1f)
                        {
                            float w = b.Range(0.035f, 0.07f);
                            float h = Mathf.Min(spacing - 0.06f, b.Range(0.18f, 0.27f));
                            if (b.Chance(0.12f))
                            {
                                cursor += 0.08f;
                                continue;
                            }
                            f.Box(new Vector3(cursor + w * 0.5f, y + 0.02f + h * 0.5f, 0f), new Vector3(w - 0.004f, h, depth * 0.7f), PoiStyles.Fabric(b));
                            cursor += w;
                        }
                    }
                }
                f.Solid(new Vector3(0f, height * 0.5f, 0f), new Vector3(width, height, depth));
            }
        }

        public static void Table(
            PoiBuild b,
            Vector3 position,
            float yaw,
            float width,
            float depth,
            Swatch wood,
            int chairs)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Mesa", PartRole.Furniture))
            {
                f.Box(new Vector3(0f, 0.735f, 0f), new Vector3(width, 0.05f, depth), wood);
                f.Box(new Vector3(0f, 0.65f, 0f), new Vector3(width - 0.2f, 0.12f, depth - 0.2f), PoiStyles.Darker(wood));
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2) f.Box(new Vector3(sx * (width * 0.5f - 0.08f), 0.355f, sz * (depth * 0.5f - 0.08f)), new Vector3(0.06f, 0.71f, 0.06f), PoiStyles.Darker(wood));
                }
                using (b.Role(PartRole.Decor))
                {
                    if (b.Chance(0.6f))
                    {
                        f.Frustum(new Vector3(0f, 0.76f, 0f), 0.14f, 0.18f, 0.08f, 8, b.Pick(Swatch.Clay, Swatch.PlasterWhite, Swatch.ClothBlue));
                        if (b.Chance(0.6f)) f.Blob(new Vector3(0.02f, 0.86f, 0f), new Vector3(0.1f, 0.05f, 0.1f), b.Pick(Swatch.Berry, Swatch.ClothOrange, Swatch.LeafLight));
                    }
                }
                f.Solid(new Vector3(0f, 0.38f, 0f), new Vector3(width, 0.76f, depth));
                for (int side = -1; side <= 1; side += 2) f.LootTop(new Vector3(side * (width * 0.25f + 0.09f), 0.76f, 0f), width * 0.25f - 0.12f, depth * 0.5f - 0.08f);
            }
            for (int i = 0; i < chairs; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                if (chairs <= 2) Chair(b, f.At(new Vector3(0f, 0f, side * (depth * 0.5f + 0.24f))), yaw + (side < 0 ? 0f : 180f), wood);
                else
                {
                    float x = (i < 2 ? -1f : 1f) * width * 0.24f;
                    Chair(b, f.At(new Vector3(x, 0f, side * (depth * 0.5f + 0.24f))), yaw + (side < 0 ? 0f : 180f), wood);
                }
            }
        }

        public static void Chair(PoiBuild b, Vector3 position, float yaw, Swatch wood)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Cadeira", PartRole.Furniture))
            {
                f.Box(new Vector3(0f, 0.45f, 0f), new Vector3(0.42f, 0.05f, 0.4f), wood);
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2) f.Box(new Vector3(sx * 0.18f, 0.215f, sz * 0.17f), new Vector3(0.04f, 0.43f, 0.04f), PoiStyles.Darker(wood));
                    f.Box(new Vector3(sx * 0.18f, 0.72f, -0.18f), new Vector3(0.04f, 0.5f, 0.04f), PoiStyles.Darker(wood));
                }
                f.Box(new Vector3(0f, 0.92f, -0.18f), new Vector3(0.32f, 0.08f, 0.04f), wood);
                f.Box(new Vector3(0f, 0.7f, -0.18f), new Vector3(0.32f, 0.06f, 0.03f), wood);
                f.Solid(new Vector3(0f, 0.48f, 0f), new Vector3(0.42f, 0.96f, 0.4f));
            }
        }

        public static void Stool(PoiBuild b, Vector3 position, Swatch seat)
        {
            using (b.Group("Banqueta", PartRole.Furniture))
            {
                b.Frustum(position, 0.16f, 0.14f, 0.04f, 8, Swatch.MetalDark);
                b.Frustum(position + Vector3.up * 0.04f, 0.035f, 0.035f, 0.66f, 6, Swatch.MetalDark);
                b.Frustum(position + Vector3.up * 0.7f, 0.18f, 0.18f, 0.08f, 8, seat);
                b.Collide(position + Vector3.up * 0.39f, new Vector3(0.34f, 0.78f, 0.34f));
            }
        }

        public static void Sofa(PoiBuild b, Vector3 position, float yaw, float width, Swatch fabric)
        {
            var f = new ItemFrame(b, position, yaw);
            Swatch dark = PoiStyles.Darker(fabric);
            using (b.Group("Sofa", PartRole.Furniture))
            {
                f.Box(new Vector3(0f, 0.2f, 0f), new Vector3(width - 0.36f, 0.4f, 0.82f), dark == fabric ? Swatch.WoodDark : dark);
                int cushions = width > 1.4f ? 2 : 1;
                float cushion = (width - 0.36f) / cushions;
                for (int i = 0; i < cushions; i++) f.Box(new Vector3(-width * 0.5f + 0.18f + (i + 0.5f) * cushion, 0.47f, 0.08f), new Vector3(cushion - 0.03f, 0.14f, 0.62f), fabric);
                f.Box(new Vector3(0f, 0.635f, -0.3f), new Vector3(width - 0.36f, 0.47f, 0.22f), fabric);
                for (int side = -1; side <= 1; side += 2) f.Box(new Vector3(side * (width * 0.5f - 0.09f), 0.31f, 0f), new Vector3(0.18f, 0.62f, 0.84f), dark == fabric ? Swatch.WoodDark : dark);
                f.Solid(new Vector3(0f, 0.43f, 0f), new Vector3(width, 0.86f, 0.84f));
                f.LootShelf(new Vector3(0f, 0.54f, 0.1f), width * 0.5f - 0.22f, 0.26f);
            }
        }

        public static void CoffeeTable(PoiBuild b, Vector3 position, float yaw, Swatch wood)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Mesinha", PartRole.Furniture))
            {
                f.Box(new Vector3(0f, 0.4f, 0f), new Vector3(1.0f, 0.05f, 0.56f), wood);
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2) f.Box(new Vector3(sx * 0.44f, 0.19f, sz * 0.22f), new Vector3(0.05f, 0.38f, 0.05f), PoiStyles.Darker(wood));
                }
                using (b.Role(PartRole.Decor)) f.Box(new Vector3(0.15f, 0.44f, 0.02f), new Vector3(0.26f, 0.03f, 0.2f), PoiStyles.Fabric(b));
                f.Solid(new Vector3(0f, 0.21f, 0f), new Vector3(1.0f, 0.42f, 0.56f));
                f.LootTop(new Vector3(-0.24f, 0.426f, 0f), 0.22f, 0.24f);
            }
        }

        public static void TvStand(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Televisao", PartRole.Furniture))
            {
                f.Box(new Vector3(0f, 0.24f, 0f), new Vector3(1.1f, 0.48f, 0.42f), Swatch.WoodDark);
                f.Box(new Vector3(0f, 0.24f, 0.225f), new Vector3(1.0f, 0.36f, 0.03f), Swatch.WoodLight);
                f.Box(new Vector3(0f, 0.74f, 0f), new Vector3(0.68f, 0.52f, 0.38f), Swatch.MetalPlateDark);
                f.Box(new Vector3(-0.05f, 0.75f, 0.205f), new Vector3(0.48f, 0.38f, 0.03f), Swatch.ClothBlack);
                f.Box(new Vector3(0.27f, 0.62f, 0.205f), new Vector3(0.06f, 0.06f, 0.03f), Swatch.MetalLight);
                f.Solid(new Vector3(0f, 0.5f, 0f), new Vector3(1.1f, 1.0f, 0.44f));
            }
        }

        public static void Fireplace(PoiBuild b, Vector3 position, float yaw, Swatch stone)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Lareira", PartRole.Furniture))
            {
                const float width = 1.5f;
                const float depth = 0.55f;
                for (int side = -1; side <= 1; side += 2) f.Box(new Vector3(side * 0.6f, 0.55f, 0f), new Vector3(0.3f, 1.1f, depth), stone);
                f.Box(new Vector3(0f, 0.95f, 0f), new Vector3(0.9f, 0.3f, depth), stone);
                f.Box(new Vector3(0f, 0.4f, -0.2f), new Vector3(0.9f, 0.8f, 0.15f), Swatch.ClothBlack);
                f.Box(new Vector3(0f, 0.06f, 0.05f), new Vector3(0.84f, 0.12f, 0.45f), PoiStyles.Darker(stone));
                f.Box(new Vector3(0f, 1.14f, 0.05f), new Vector3(width - 0.04f, 0.08f, depth + 0.05f), Swatch.WoodDark);
                f.Rod(new Vector3(-0.25f, 0.2f, 0f), new Vector3(0.25f, 0.2f, -0.05f), 0.06f, Swatch.BarkDark);
                f.Rod(new Vector3(-0.2f, 0.29f, -0.08f), new Vector3(0.28f, 0.29f, 0.04f), 0.05f, Swatch.BarkLight);
                f.Glow(new Vector3(0f, 0.15f, -0.02f), new Vector3(0.5f, 0.06f, 0.24f), Swatch.Ember);
                using (b.Role(PartRole.Decor))
                {
                    f.Cylinder(new Vector3(-0.5f, 1.18f, 0f), 0.05f, 0.16f, 6, Swatch.Gold);
                    f.Box(new Vector3(0.4f, 1.3f, -0.12f), new Vector3(0.36f, 0.26f, 0.04f), Swatch.WoodLight);
                }
                f.Solid(new Vector3(0f, 0.6f, 0f), new Vector3(width, 1.2f, depth));
            }
        }

        public static void Rug(
            PoiBuild b,
            Vector3 position,
            float yaw,
            float width,
            float depth,
            Swatch field,
            Swatch border)
        {
            var f = new ItemFrame(b, position, yaw);
            const float height = 0.03f;
            const float edge = 0.12f;
            f.LootRug(height, width * 0.5f, depth * 0.5f);
            using (b.Group("Tapete", PartRole.Ground))
            {
                f.Box(new Vector3(0f, height * 0.5f, 0f), new Vector3(width - edge * 2f, height, depth - edge * 2f), field);
                for (int side = -1; side <= 1; side += 2)
                {
                    f.Box(new Vector3(0f, height * 0.5f, side * (depth * 0.5f - edge * 0.5f)), new Vector3(width, height, edge), border);
                    f.Box(new Vector3(side * (width * 0.5f - edge * 0.5f), height * 0.5f, 0f), new Vector3(edge, height, depth - edge * 2f), border);
                }
            }
        }

        public static void Plant(PoiBuild b, Vector3 position, float scale)
        {
            using (b.Group("Planta", PartRole.Decor))
            {
                b.Frustum(position, 0.15f * scale, 0.2f * scale, 0.32f * scale, 8, Swatch.Clay);
                b.Blob(position + Vector3.up * 0.6f * scale, new Vector3(0.21f, 0.3f, 0.21f) * scale, 0.15f, Swatch.LeafMid);
            }
        }

        public static void FloorLamp(PoiBuild b, Vector3 position)
        {
            using (b.Group("Luminaria", PartRole.Decor))
            {
                b.Frustum(position, 0.16f, 0.14f, 0.04f, 8, Swatch.MetalDark);
                b.Frustum(position + Vector3.up * 0.04f, 0.025f, 0.025f, 1.4f, 6, Swatch.MetalDark);
                b.Frustum(position + Vector3.up * 1.36f, 0.24f, 0.14f, 0.28f, 8, Swatch.Canvas);
            }
        }

        public static void Picture(PoiBuild b, Vector3 position, float yaw, float width, float height)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Quadro", PartRole.Decor))
            {
                f.Box(new Vector3(0f, 0f, 0.02f), new Vector3(width, height, 0.04f), Swatch.WoodDark);
                f.Box(new Vector3(0f, 0f, 0.0575f), new Vector3(width - 0.1f, height - 0.1f, 0.035f), b.Pick(Swatch.PlasterSky, Swatch.LeafLight, Swatch.ClothYellow, Swatch.PlasterPink, Swatch.Stained));
            }
        }

        public static void ShopCounter(PoiBuild b, Vector3 position, float yaw, float length, Swatch accent)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Balcao", PartRole.Furniture))
            {
                f.Faces(new Vector3(0f, 0.48f, -0.02f), new Vector3(length, 0.96f, 0.56f), Swatch.WoodDark, PoiBuild.faceAll & ~PoiBuild.faceBottom & ~PoiBuild.faceTop & ~PoiBuild.faceFront);
                f.Box(new Vector3(0f, 0.48f, 0.275f), new Vector3(length, 0.96f, 0.03f), accent);
                for (int i = 0; i < Mathf.RoundToInt(length / 0.6f); i++) f.Box(new Vector3(-length * 0.5f + 0.3f + i * 0.6f, 0.48f, 0.3075f), new Vector3(0.06f, 0.86f, 0.035f), Swatch.WoodLight);
                f.Box(new Vector3(0f, 0.985f, 0.01f), new Vector3(length, 0.05f, 0.64f), Swatch.WoodLight);
                f.Box(new Vector3(length * 0.25f, 1.12f, -0.05f), new Vector3(0.36f, 0.22f, 0.3f), Swatch.MetalPlateDark);
                f.Box(new Vector3(length * 0.25f, 1.3f, -0.1f), Quaternion.Euler(-20f, 0f, 0f), new Vector3(0.22f, 0.14f, 0.04f), Swatch.ClothBlack);
                using (b.Role(PartRole.Decor))
                {
                    for (int i = 0; i < 3; i++) f.Cylinder(new Vector3(-length * 0.3f + i * 0.16f, 1.01f, 0f), 0.06f, 0.18f, 6, Swatch.Glass);
                }
                f.Solid(new Vector3(0f, 0.5f, 0f), new Vector3(length, 1.0f, 0.62f));
                f.LootTop(new Vector3(0.1f - length * 0.025f, 1.01f, 0f), length * 0.275f - 0.3f, 0.26f);
            }
        }

        public static void Cooler(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Freezer", PartRole.Furniture))
            {
                f.Faces(new Vector3(0f, 1.0f, -0.02f), new Vector3(0.9f, 2.0f, 0.64f), Swatch.PlasterWhite, PoiBuild.faceAll & ~PoiBuild.faceBottom);
                f.Box(new Vector3(0f, 1.0f, 0.315f), new Vector3(0.86f, 1.6f, 0.03f), Swatch.Glass);
                f.Box(new Vector3(0f, 1.9f, 0.315f), new Vector3(0.86f, 0.18f, 0.03f), Swatch.ClothRed);
                f.Box(new Vector3(0f, 0.1f, 0.315f), new Vector3(0.86f, 0.18f, 0.03f), Swatch.MetalDark);
                for (int k = 0; k < 3; k++) f.Box(new Vector3(0f, 0.55f + k * 0.45f, 0.345f), new Vector3(0.8f, 0.03f, 0.03f), Swatch.MetalLight);
                f.Solid(new Vector3(0f, 1.0f, 0f), new Vector3(0.9f, 2.0f, 0.68f));
            }
        }

        public static void Gondola(PoiBuild b, Vector3 position, float yaw, float length)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Gondola", PartRole.Furniture))
            {
                f.Box(new Vector3(0f, 0.06f, 0f), new Vector3(length, 0.12f, 0.8f), Swatch.MetalDark);
                f.Box(new Vector3(0f, 0.75f, 0f), new Vector3(length - 0.04f, 1.3f, 0.06f), Swatch.MetalLight);
                for (int side = -1; side <= 1; side += 2)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        float y = 0.16f + k * 0.42f;
                        f.Box(new Vector3(0f, y, side * 0.21f), new Vector3(length - 0.04f, 0.03f, 0.36f), Swatch.MetalLight);
                        bool open = k == (side < 0 ? 2 : 1);
                        using (b.Role(PartRole.Decor)) Goods(b, f, new Vector3(0f, y + 0.015f, side * 0.22f), length - 0.12f, 0.3f, 0.36f, open);
                        if (open) f.LootShelf(new Vector3(0f, y + 0.015f, side * 0.22f), length * 0.5f - 0.1f, 0.15f);
                    }
                }
                f.Solid(new Vector3(0f, 0.7f, 0f), new Vector3(length, 1.4f, 0.8f));
            }
        }

        public static void BarSet(PoiBuild b, Vector3 position, float yaw, float length, int stools)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Prateleira", PartRole.Furniture))
            {
                f.Faces(new Vector3(0f, 1.0f, -1.13f), new Vector3(length, 2.0f, 0.34f), Swatch.WoodDark, PoiBuild.faceAll & ~PoiBuild.faceBottom);
                f.Faces(new Vector3(0f, 0.44f, -0.85f), new Vector3(length, 0.88f, 0.22f), Swatch.WoodDark, PoiBuild.faceAll & ~PoiBuild.faceBottom);
                f.Box(new Vector3(0f, 0.9f, -0.85f), new Vector3(length, 0.04f, 0.22f), Swatch.WoodLight);
                f.Box(new Vector3(0f, 1.3f, -0.88f), new Vector3(length, 0.04f, 0.16f), Swatch.WoodLight);
                f.Box(new Vector3(0f, 1.75f, -0.945f), new Vector3(length * 0.5f, 0.4f, 0.03f), Swatch.Glass);
                using (b.Role(PartRole.Decor))
                {
                    for (int k = 0; k < 2; k++)
                    {
                        float y = k == 0 ? 0.92f : 1.32f;
                        float z = k == 0 ? -0.86f : -0.88f;
                        for (float x = -length * 0.5f + 0.12f; x < length * 0.5f - 0.1f; x += 0.15f) f.Cylinder(new Vector3(x, y, z), 0.035f, b.Range(0.2f, 0.28f), 6, b.Pick(Swatch.PaintGreen, Swatch.Clay, Swatch.Glass, Swatch.TimberRedDark));
                    }
                }
                f.Solid(new Vector3(0f, 1.0f, -1.02f), new Vector3(length, 2.0f, 0.56f));
            }
            float counter = length - 1.0f;
            using (b.Group("Balcao", PartRole.Furniture))
            {
                f.Box(new Vector3(0.5f, 0.5f, 0.41f), new Vector3(counter, 1.0f, 0.5f), Swatch.WoodDark);
                f.Box(new Vector3(0.5f, 1.04f, 0.46f), new Vector3(counter + 0.08f, 0.08f, 0.66f), Swatch.WoodLight);
                int slats = Mathf.Max(1, Mathf.RoundToInt(counter / 0.7f));
                for (int i = 0; i < slats; i++) f.Box(new Vector3(0.5f - counter * 0.5f + (i + 0.5f) * counter / slats, 0.5f, 0.6775f), new Vector3(0.08f, 0.9f, 0.035f), Swatch.WoodLight);
                f.Rod(new Vector3(0.5f - counter * 0.5f + 0.05f, 0.18f, 0.8f), new Vector3(0.5f + counter * 0.5f - 0.05f, 0.18f, 0.8f), 0.025f, Swatch.Gold);
                for (int side = -1; side <= 1; side += 2) f.Box(new Vector3(0.5f + side * counter * 0.4f, 0.18f, 0.73f), new Vector3(0.03f, 0.03f, 0.14f), Swatch.Gold);
                f.Solid(new Vector3(0.5f, 0.54f, 0.46f), new Vector3(counter, 1.08f, 0.66f));
                f.LootTop(new Vector3(0.5f, 1.08f, 0.44f), counter * 0.5f - 0.2f, 0.24f);
            }
            for (int i = 0; i < stools; i++) Stool(b, f.At(new Vector3(0.5f - counter * 0.5f + 0.4f + i * (counter - 0.8f) / Mathf.Max(1, stools - 1), 0f, 1.08f)), Swatch.Leather);
        }

        public static void Piano(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Piano", PartRole.Furniture))
            {
                f.Box(new Vector3(0f, 0.65f, -0.12f), new Vector3(1.5f, 1.3f, 0.36f), Swatch.WoodDark);
                f.Box(new Vector3(0f, 0.72f, 0.14f), new Vector3(1.4f, 0.05f, 0.2f), Swatch.White);
                for (int i = 0; i < 9; i++) f.Box(new Vector3(-0.6f + i * 0.15f, 0.765f, 0.1f), new Vector3(0.05f, 0.04f, 0.11f), Swatch.ClothBlack);
                for (int side = -1; side <= 1; side += 2) f.Box(new Vector3(side * 0.72f, 0.35f, 0.14f), new Vector3(0.06f, 0.7f, 0.2f), Swatch.WoodDark);
                f.Box(new Vector3(0f, 1.34f, -0.1f), new Vector3(1.56f, 0.06f, 0.4f), Swatch.WoodLight);
                f.Solid(new Vector3(0f, 0.67f, -0.02f), new Vector3(1.5f, 1.34f, 0.56f));
            }
        }

        public static void Pew(PoiBuild b, Vector3 position, float yaw, float length, Swatch wood)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Banco", PartRole.Furniture))
            {
                f.Box(new Vector3(0f, 0.45f, 0.04f), new Vector3(length - 0.1f, 0.05f, 0.4f), wood);
                f.Box(new Vector3(0f, 0.74f, -0.19f), Quaternion.Euler(-8f, 0f, 0f), new Vector3(length - 0.1f, 0.5f, 0.05f), wood);
                for (int side = -1; side <= 1; side += 2) f.Box(new Vector3(side * (length * 0.5f - 0.03f), 0.48f, -0.04f), new Vector3(0.06f, 0.96f, 0.54f), PoiStyles.Darker(wood));
                f.Box(new Vector3(0f, 0.12f, 0.06f), new Vector3(length - 0.1f, 0.05f, 0.12f), PoiStyles.Darker(wood));
                f.Solid(new Vector3(0f, 0.48f, -0.02f), new Vector3(length, 0.96f, 0.56f));
                f.LootShelf(new Vector3(0f, 0.475f, 0.05f), length * 0.5f - 0.2f, 0.18f);
            }
        }

        public static void Altar(PoiBuild b, Vector3 position, float yaw, Swatch stone)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Altar", PartRole.Furniture))
            {
                f.Box(new Vector3(0f, 0.46f, -0.02f), new Vector3(1.7f, 0.92f, 0.76f), stone);
                f.Box(new Vector3(0f, 0.96f, 0f), new Vector3(1.86f, 0.08f, 0.9f), Swatch.Marble);
                f.Box(new Vector3(0f, 0.62f, 0.375f), new Vector3(0.6f, 0.6f, 0.03f), Swatch.Velvet);
                f.Box(new Vector3(0f, 0.7f, 0.405f), new Vector3(0.12f, 0.34f, 0.03f), Swatch.Gold);
                f.Box(new Vector3(0f, 1.03f, -0.02f), new Vector3(1.04f, 0.06f, 0.72f), Swatch.Velvet);
                for (int side = -1; side <= 1; side += 2)
                {
                    f.Cylinder(new Vector3(side * 0.78f, 1.0f, 0f), 0.06f, 0.04f, 6, Swatch.Gold);
                    f.Cylinder(new Vector3(side * 0.78f, 1.04f, 0f), 0.025f, 0.24f, 6, Swatch.Gold);
                    f.Cylinder(new Vector3(side * 0.78f, 1.28f, 0f), 0.035f, 0.16f, 6, Swatch.White);
                    f.Glow(new Vector3(side * 0.78f, 1.48f, 0f), new Vector3(0.05f, 0.08f, 0.05f), Swatch.Fire);
                }
                f.Solid(new Vector3(0f, 0.5f, 0f), new Vector3(1.86f, 1.0f, 0.9f));
            }
        }

        public static void Lectern(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Atril", PartRole.Furniture))
            {
                f.Box(new Vector3(0f, 0.04f, 0f), new Vector3(0.5f, 0.08f, 0.4f), Swatch.WoodDark);
                f.Box(new Vector3(0f, 0.55f, 0f), new Vector3(0.12f, 1.0f, 0.12f), Swatch.WoodDark);
                f.Box(new Vector3(0f, 1.12f, 0f), Quaternion.Euler(28f, 0f, 0f), new Vector3(0.56f, 0.05f, 0.42f), Swatch.WoodLight);
                f.Box(new Vector3(0f, 1.17f, 0.02f), Quaternion.Euler(28f, 0f, 0f), new Vector3(0.36f, 0.04f, 0.26f), Swatch.Velvet);
                f.Solid(new Vector3(0f, 0.6f, 0f), new Vector3(0.56f, 1.2f, 0.42f));
            }
        }

        public static void WallCross(PoiBuild b, Vector3 position, float yaw, float size, Swatch swatch)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Cruz", PartRole.Decor))
            {
                f.Box(new Vector3(0f, 0f, 0.04f), new Vector3(0.16f, size, 0.08f), swatch);
                f.Box(new Vector3(0f, size * 0.18f, 0.04f), new Vector3(size * 0.6f, 0.16f, 0.08f), swatch);
            }
        }

        public static void Desk(PoiBuild b, Vector3 position, float yaw, bool computer)
        {
            var f = new ItemFrame(b, new ItemFrame(b, position, yaw).At(new Vector3(0f, 0f, -0.3f)), yaw);
            using (b.Group("Escrivaninha", PartRole.Furniture))
            {
                f.Box(new Vector3(0f, 0.74f, 0f), new Vector3(1.4f, 0.05f, 0.7f), Swatch.WoodLight);
                f.Box(new Vector3(0.48f, 0.355f, 0f), new Vector3(0.42f, 0.71f, 0.64f), Swatch.WoodDark);
                for (int k = 0; k < 3; k++) f.Box(new Vector3(0.48f, 0.13f + k * 0.22f, 0.335f), new Vector3(0.38f, 0.18f, 0.03f), Swatch.WoodLight);
                for (int sz = -1; sz <= 1; sz += 2) f.Box(new Vector3(-0.64f, 0.355f, sz * 0.28f), new Vector3(0.06f, 0.71f, 0.06f), Swatch.WoodDark);
                f.Box(new Vector3(-0.1f, 0.4f, -0.31f), new Vector3(1.0f, 0.5f, 0.03f), Swatch.WoodDark);
                if (computer)
                {
                    f.Box(new Vector3(-0.15f, 0.97f, -0.12f), new Vector3(0.44f, 0.4f, 0.4f), Swatch.PlasterCream);
                    f.Box(new Vector3(-0.15f, 0.99f, 0.095f), new Vector3(0.34f, 0.28f, 0.03f), Swatch.ClothBlack);
                    f.Box(new Vector3(-0.15f, 0.785f, 0.22f), new Vector3(0.4f, 0.04f, 0.14f), Swatch.PlasterCream);
                }
                else
                {
                    using (b.Role(PartRole.Decor)) f.Box(new Vector3(-0.2f, 0.785f, 0.05f), new Vector3(0.26f, 0.05f, 0.2f), b.Pick(Swatch.ClothRed, Swatch.ClothBlue, Swatch.PaintGreen));
                }
                f.Solid(new Vector3(0f, 0.38f, 0f), new Vector3(1.4f, 0.76f, 0.7f));
                f.LootTop(new Vector3(0.37f, 0.765f, 0.02f), 0.24f, 0.3f);
            }
            OfficeChair(b, f.At(new Vector3(-0.1f, 0f, 0.62f)), yaw + 180f);
        }

        public static void OfficeChair(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("CadeiraEscritorio", PartRole.Furniture))
            {
                f.Box(new Vector3(0f, 0.04f, 0f), new Vector3(0.5f, 0.05f, 0.08f), Swatch.MetalDark);
                f.Box(new Vector3(0f, 0.04f, 0f), new Vector3(0.08f, 0.05f, 0.5f), Swatch.MetalDark);
                f.Cylinder(new Vector3(0f, 0.065f, 0f), 0.03f, 0.36f, 6, Swatch.MetalDark);
                f.Box(new Vector3(0f, 0.47f, 0f), new Vector3(0.46f, 0.08f, 0.44f), Swatch.ClothBlack);
                f.Box(new Vector3(0f, 0.78f, -0.2f), new Vector3(0.42f, 0.52f, 0.06f), Swatch.ClothBlack);
                f.Solid(new Vector3(0f, 0.5f, 0f), new Vector3(0.5f, 1.0f, 0.5f));
            }
        }

        public static void FilingCabinet(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Arquivo", PartRole.Furniture))
            {
                f.Faces(new Vector3(0f, 0.65f, -0.015f), new Vector3(0.5f, 1.3f, 0.57f), Swatch.MetalPlate, PoiBuild.faceAll & ~PoiBuild.faceBottom);
                for (int k = 0; k < 4; k++)
                {
                    f.Box(new Vector3(0f, 0.17f + k * 0.32f, 0.285f), new Vector3(0.46f, 0.28f, 0.03f), Swatch.MetalLight);
                    f.Box(new Vector3(0f, 0.22f + k * 0.32f, 0.315f), new Vector3(0.14f, 0.03f, 0.03f), Swatch.MetalDark);
                }
                f.Solid(new Vector3(0f, 0.65f, 0f), new Vector3(0.5f, 1.3f, 0.6f));
                f.LootTop(new Vector3(0f, 1.3f, 0f), 0.2f, 0.24f);
            }
        }

        public static void Locker(PoiBuild b, Vector3 position, float yaw, Swatch paint)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Armario", PartRole.Furniture))
            {
                f.Faces(new Vector3(0f, 0.95f, -0.015f), new Vector3(0.5f, 1.9f, 0.47f), paint, PoiBuild.faceAll & ~PoiBuild.faceBottom);
                f.Box(new Vector3(0f, 0.95f, 0.235f), new Vector3(0.46f, 1.84f, 0.03f), PoiStyles.Darker(paint) == paint ? Swatch.MetalPlateDark : PoiStyles.Darker(paint));
                for (int k = 0; k < 3; k++) f.Box(new Vector3(0f, 1.6f + k * 0.07f, 0.265f), new Vector3(0.28f, 0.03f, 0.03f), Swatch.MetalDark);
                f.Box(new Vector3(0.16f, 1.0f, 0.27f), new Vector3(0.04f, 0.12f, 0.04f), Swatch.MetalLight);
                f.Solid(new Vector3(0f, 0.95f, 0f), new Vector3(0.5f, 1.9f, 0.5f));
            }
        }

        public static void Footlocker(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Bau", PartRole.Furniture))
            {
                f.Box(new Vector3(0f, 0.19f, 0f), new Vector3(0.8f, 0.38f, 0.44f), Swatch.ClothOlive);
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2) f.Box(new Vector3(sx * 0.4f, 0.19f, sz * 0.22f), new Vector3(0.06f, 0.3f, 0.06f), Swatch.MetalDark);
                }
                f.Solid(new Vector3(0f, 0.2f, 0f), new Vector3(0.84f, 0.4f, 0.48f));
                f.LootTop(new Vector3(0f, 0.385f, 0f), 0.34f, 0.18f);
            }
        }

        public static void WeaponRack(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Armeiro", PartRole.Furniture))
            {
                f.Box(new Vector3(0f, 0.9f, -0.12f), new Vector3(1.2f, 1.6f, 0.06f), Swatch.WoodDark);
                f.Box(new Vector3(0f, 0.3f, 0f), new Vector3(1.2f, 0.06f, 0.3f), Swatch.WoodDark);
                f.Box(new Vector3(0f, 1.45f, -0.05f), new Vector3(1.2f, 0.06f, 0.1f), Swatch.WoodLight);
                using (b.Role(PartRole.Decor))
                {
                    for (int i = 0; i < 4; i++)
                    {
                        float x = -0.42f + i * 0.28f;
                        f.Box(new Vector3(x, 0.88f, 0f), Quaternion.Euler(0f, 0f, 4f), new Vector3(0.06f, 1.1f, 0.1f), Swatch.ClothBlack);
                        f.Box(new Vector3(x, 0.46f, 0f), new Vector3(0.12f, 0.26f, 0.18f), Swatch.WoodLight);
                    }
                }
                f.Solid(new Vector3(0f, 0.85f, -0.02f), new Vector3(1.2f, 1.7f, 0.32f));
            }
        }

        public static void MedicineCabinet(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("ArmarioRemedio", PartRole.Furniture))
            {
                f.Faces(new Vector3(0f, 0.95f, -0.015f), new Vector3(0.9f, 1.9f, 0.37f), Swatch.PlasterWhite, PoiBuild.faceAll & ~PoiBuild.faceBottom);
                for (int side = -1; side <= 1; side += 2) f.Box(new Vector3(side * 0.22f, 1.2f, 0.185f), new Vector3(0.42f, 1.2f, 0.03f), Swatch.Glass);
                f.Box(new Vector3(0f, 0.3f, 0.185f), new Vector3(0.86f, 0.5f, 0.03f), Swatch.White);
                f.Box(new Vector3(0f, 0.3f, 0.215f), new Vector3(0.3f, 0.08f, 0.03f), Swatch.Red);
                f.Box(new Vector3(0f, 0.3f, 0.215f), new Vector3(0.08f, 0.3f, 0.03f), Swatch.Red);
                f.Solid(new Vector3(0f, 0.95f, 0f), new Vector3(0.9f, 1.9f, 0.4f));
            }
        }

        public static void Curtain(PoiBuild b, Vector3 position, float yaw, float length)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Cortina", PartRole.Furniture))
            {
                f.Box(new Vector3(0f, 2.0f, 0f), new Vector3(0.03f, 0.03f, length), Swatch.MetalLight);
                f.Box(new Vector3(0f, 1.0f, length * 0.5f - 0.015f), new Vector3(0.03f, 2.0f, 0.03f), Swatch.MetalLight);
                f.Box(new Vector3(0f, 1.12f, 0f), new Vector3(0.04f, 1.6f, length - 0.1f), Swatch.PlasterSky);
            }
        }

        public static void CellBars(PoiBuild b, Vector3 position, float yaw, float length, float door)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Grade", PartRole.Furniture))
            {
                const float height = 2.05f;
                f.Box(new Vector3(0f, height, 0f), new Vector3(length, 0.08f, 0.08f), Swatch.MetalDark);
                f.Box(new Vector3(0f, 0.04f, 0f), new Vector3(length, 0.08f, 0.08f), Swatch.MetalDark);
                float doorStart = length * 0.5f - door - 0.2f;
                for (float x = -length * 0.5f + 0.06f; x < length * 0.5f - 0.04f; x += 0.16f)
                {
                    if (x > doorStart && x < doorStart + door) continue;
                    f.Cylinder(new Vector3(x, 0.08f, 0f), 0.022f, height - 0.12f, 5, Swatch.MetalDark);
                }
                if (door > 0f)
                {
                    float slidFrom = Mathf.Max(-length * 0.5f + 0.02f, doorStart - door);
                    float slid = (slidFrom + doorStart) * 0.5f;
                    float slidWidth = doorStart - slidFrom;
                    f.Box(new Vector3(slid, 0.03f, 0.09f), new Vector3(slidWidth, 0.06f, 0.05f), Swatch.MetalDark);
                    f.Box(new Vector3(slid, height - 0.03f, 0.09f), new Vector3(slidWidth, 0.06f, 0.05f), Swatch.MetalDark);
                    for (float x = slidFrom + 0.08f; x < doorStart - 0.04f; x += 0.16f) f.Cylinder(new Vector3(x, 0.06f, 0.09f), 0.02f, height - 0.12f, 5, Swatch.MetalDark);
                    f.Solid(new Vector3((-length * 0.5f + doorStart) * 0.5f, height * 0.5f, 0f), new Vector3(doorStart + length * 0.5f, height, 0.1f));
                    f.Solid(new Vector3((doorStart + door + length * 0.5f) * 0.5f, height * 0.5f, 0f), new Vector3(length * 0.5f - doorStart - door, height, 0.1f));
                }
                else
                {
                    f.Solid(new Vector3(0f, height * 0.5f, 0f), new Vector3(length, height, 0.1f));
                }
            }
        }

        public static void Cot(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Catre", PartRole.Furniture))
            {
                f.Box(new Vector3(0f, 0.22f, 0f), new Vector3(0.8f, 0.44f, 1.9f), Swatch.ConcreteDark);
                f.Box(new Vector3(0f, 0.5f, 0.05f), new Vector3(0.72f, 0.12f, 1.76f), Swatch.ClothGray);
                f.Solid(new Vector3(0f, 0.28f, 0f), new Vector3(0.8f, 0.56f, 1.9f));
                f.LootTop(new Vector3(0f, 0.56f, 0.2f), 0.3f, 0.5f);
            }
        }

        public static void PalletRack(PoiBuild b, Vector3 position, float yaw, float length)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Porta-palete", PartRole.Furniture))
            {
                const float depth = 1.0f;
                const float height = 2.6f;
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2) f.Box(new Vector3(sx * (length * 0.5f - 0.05f), height * 0.5f, sz * (depth * 0.5f - 0.05f)), new Vector3(0.08f, height, 0.08f), Swatch.ClothBlue);
                }
                for (int level = 0; level < 3; level++)
                {
                    float y = 0.12f + level * 0.98f;
                    for (int sz = -1; sz <= 1; sz += 2) f.Box(new Vector3(0f, y, sz * (depth * 0.5f - 0.05f)), new Vector3(length - 0.18f, 0.1f, 0.06f), Swatch.ClothOrange);
                    Pallet(b, f, new Vector3(0f, y + 0.05f, 0f), length - 0.3f);
                }
                f.Solid(new Vector3(0f, height * 0.5f, 0f), new Vector3(length, height, depth));
            }
        }

        static void Pallet(PoiBuild b, ItemFrame f, Vector3 bottom, float length)
        {
            f.Box(bottom + new Vector3(0f, 0.06f, 0f), new Vector3(length, 0.12f, 0.86f), Swatch.PlankLight);
            int stacks = Mathf.Max(1, Mathf.RoundToInt(length / 0.6f));
            float spacing = length / stacks;
            using (b.Role(PartRole.Decor))
            {
                for (int i = 0; i < stacks; i++)
                {
                    if (b.Chance(0.2f)) continue;
                    float h = b.Range(0.3f, 0.7f);
                    f.Box(bottom + new Vector3(-length * 0.5f + (i + 0.5f) * spacing, 0.12f + h * 0.5f, 0f), new Vector3(spacing - 0.06f, h, 0.72f), b.Pick(Swatch.Canvas, Swatch.PlankLight, Swatch.ClothKhaki));
                }
            }
        }

        public static void PalletStack(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Palete", PartRole.Furniture))
            {
                Pallet(b, f, Vector3.zero, 1.2f);
                f.Solid(new Vector3(0f, 0.45f, 0f), new Vector3(1.2f, 0.9f, 0.9f));
            }
        }

        public static void Workbench(PoiBuild b, Vector3 position, float yaw, float length)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Bancada", PartRole.Furniture))
            {
                f.Box(new Vector3(0f, 0.86f, 0f), new Vector3(length, 0.08f, 0.7f), Swatch.WoodLight);
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2) f.Box(new Vector3(sx * (length * 0.5f - 0.08f), 0.41f, sz * 0.27f), new Vector3(0.08f, 0.82f, 0.08f), Swatch.WoodDark);
                }
                f.Box(new Vector3(0f, 0.22f, 0f), new Vector3(length - 0.2f, 0.04f, 0.56f), Swatch.WoodDark);
                f.Box(new Vector3(length * 0.5f - 0.2f, 0.96f, 0.3f), new Vector3(0.16f, 0.12f, 0.14f), Swatch.MetalDark);
                using (b.Role(PartRole.Decor))
                {
                    f.Box(new Vector3(-0.2f, 0.92f, 0.05f), Quaternion.Euler(0f, 30f, 0f), new Vector3(0.05f, 0.04f, 0.4f), Swatch.WoodDark);
                    f.Box(new Vector3(0.1f, 0.92f, -0.1f), new Vector3(0.4f, 0.04f, 0.14f), Swatch.MetalLight);
                }
                f.Solid(new Vector3(0f, 0.45f, 0f), new Vector3(length, 0.9f, 0.7f));
                f.LootTop(new Vector3(-length * 0.5f + 0.27f, 0.9f, 0f), 0.2f, 0.28f);
                f.LootTop(new Vector3(length * 0.5f - 0.36f, 0.9f, -0.02f), 0.13f, 0.22f);
            }
        }

        public static void ToolRack(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Ferramentas", PartRole.Furniture))
            {
                f.Box(new Vector3(0f, 1.2f, -0.065f), new Vector3(1.2f, 0.9f, 0.04f), Swatch.PlankLight);
                using (b.Role(PartRole.Decor))
                {
                    f.Box(new Vector3(-0.4f, 1.15f, -0.03f), new Vector3(0.04f, 0.9f, 0.04f), Swatch.WoodLight);
                    f.Box(new Vector3(-0.4f, 0.65f, 0.01f), new Vector3(0.22f, 0.26f, 0.03f), Swatch.MetalLight);
                    f.Box(new Vector3(0f, 1.2f, -0.03f), new Vector3(0.04f, 0.8f, 0.04f), Swatch.WoodLight);
                    f.Box(new Vector3(0f, 1.55f, -0.015f), new Vector3(0.24f, 0.08f, 0.08f), Swatch.MetalDark);
                    f.Box(new Vector3(0.4f, 1.25f, -0.03f), new Vector3(0.04f, 0.7f, 0.04f), Swatch.WoodDark);
                    f.Box(new Vector3(0.46f, 1.5f, 0.01f), new Vector3(0.14f, 0.18f, 0.03f), Swatch.MetalLight);
                }
                f.Solid(new Vector3(0f, 1.2f, -0.04f), new Vector3(1.2f, 0.9f, 0.1f));
            }
        }

        public static void HayBales(PoiBuild b, Vector3 position, float yaw, int levels)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Feno", PartRole.Furniture))
            {
                for (int level = 0; level < levels; level++)
                {
                    int count = Mathf.Max(1, 2 - level);
                    for (int i = 0; i < count; i++)
                    {
                        float x = (i - (count - 1) * 0.5f) * 1.12f;
                        Vector3 center = new Vector3(x, 0.24f + level * 0.48f, 0f);
                        f.Box(center, new Vector3(1.08f, 0.48f, 0.56f), level % 2 == 0 ? Swatch.Hay : Swatch.HayDark);
                        f.Box(center + new Vector3(-0.27f, 0.035f, 0f), new Vector3(0.04f, 0.48f, 0.63f), Swatch.Rope);
                        f.Box(center + new Vector3(0.27f, 0.035f, 0f), new Vector3(0.04f, 0.48f, 0.63f), Swatch.Rope);
                    }
                }
                f.Solid(new Vector3(0f, levels * 0.24f, 0f), new Vector3(2.24f, levels * 0.48f, 0.6f));
                if (levels == 1) f.LootTop(new Vector3(0f, 0.48f, 0f), 0.95f, 0.22f);
            }
        }

        public static void StallFence(PoiBuild b, Vector3 position, float yaw, float length)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Baia", PartRole.Furniture))
            {
                for (int i = 0; i < 2; i++) f.Box(new Vector3(0f, 0.65f, i == 0 ? -length * 0.5f + 0.06f : length * 0.5f - 0.06f), new Vector3(0.12f, 1.3f, 0.12f), Swatch.WoodDark);
                for (int k = 0; k < 3; k++) f.Box(new Vector3(0f, 0.3f + k * 0.42f, 0f), new Vector3(0.06f, 0.16f, length - 0.12f), Swatch.PlankLight);
                f.Solid(new Vector3(0f, 0.65f, 0f), new Vector3(0.12f, 1.3f, length));
            }
        }

        public static void Trough(PoiBuild b, Vector3 position, float yaw, float length)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Cocho", PartRole.Furniture))
            {
                f.Box(new Vector3(0f, 0.05f, 0f), new Vector3(length, 0.1f, 0.5f), Swatch.WoodDark);
                for (int side = -1; side <= 1; side += 2)
                {
                    f.Box(new Vector3(0f, 0.27f, side * 0.22f), new Vector3(length, 0.44f, 0.06f), Swatch.WoodDark);
                    f.Box(new Vector3(side * (length * 0.5f - 0.03f), 0.27f, 0f), new Vector3(0.06f, 0.44f, 0.38f), Swatch.WoodDark);
                }
                f.Box(new Vector3(0f, 0.2f, 0f), new Vector3(length - 0.12f, 0.2f, 0.38f), Swatch.WaterShallow);
                f.Solid(new Vector3(0f, 0.25f, 0f), new Vector3(length, 0.5f, 0.5f));
            }
        }

        public static void NetPile(PoiBuild b, Vector3 position)
        {
            using (b.Group("Rede", PartRole.Decor))
            {
                b.Blob(position + Vector3.up * 0.15f, new Vector3(0.55f, 0.16f, 0.45f), 0.25f, Swatch.ClothGreen);
                b.Blob(position + new Vector3(0.3f, 0.24f, 0.1f), new Vector3(0.09f, 0.09f, 0.09f), 0.1f, Swatch.ClothRed);
                b.Blob(position + new Vector3(-0.25f, 0.22f, -0.12f), new Vector3(0.08f, 0.08f, 0.08f), 0.1f, Swatch.White);
            }
        }

        public static void RodRack(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Varas", PartRole.Furniture))
            {
                f.Box(new Vector3(0f, 0.08f, -0.03f), new Vector3(1.0f, 0.16f, 0.22f), Swatch.WoodDark);
                f.Box(new Vector3(0f, 1.5f, -0.11f), new Vector3(1.0f, 0.1f, 0.06f), Swatch.WoodDark);
                using (b.Role(PartRole.Decor))
                {
                    for (int i = 0; i < 4; i++)
                    {
                        float x = -0.36f + i * 0.24f;
                        f.Rod(new Vector3(x, 0.16f, 0f), new Vector3(x + 0.04f, 2.1f, -0.1f), 0.015f, Swatch.WoodLight);
                        f.Cylinder(new Vector3(x + 0.02f, 0.5f, 0.02f), 0.04f, 0.06f, 6, Swatch.MetalDark);
                    }
                }
                f.Solid(new Vector3(0f, 1.0f, -0.03f), new Vector3(1.0f, 2.0f, 0.22f));
            }
        }

        public static void Barrel(PoiBuild b, Vector3 position, Swatch paint)
        {
            using (b.Group("Barril", PartRole.Prop))
            {
                b.Frustum(position, 0.3f, 0.34f, 0.12f, 10, Swatch.MetalDark);
                b.Frustum(position + Vector3.up * 0.12f, 0.33f, 0.36f, 0.3f, 10, paint);
                b.Frustum(position + Vector3.up * 0.42f, 0.375f, 0.375f, 0.06f, 10, Swatch.MetalDark);
                b.Frustum(position + Vector3.up * 0.48f, 0.36f, 0.33f, 0.3f, 10, paint);
                b.Frustum(position + Vector3.up * 0.78f, 0.34f, 0.3f, 0.12f, 10, Swatch.MetalDark);
                b.Frustum(position + Vector3.up * 0.9f, 0.27f, 0.27f, 0.02f, 10, PoiStyles.Darker(paint) == paint ? Swatch.MetalDark : PoiStyles.Darker(paint));
                b.Collide(position + Vector3.up * 0.46f, new Vector3(0.6f, 0.92f, 0.6f));
            }
        }

        public static void Sack(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Saco", PartRole.Prop))
            {
                f.Blob(new Vector3(0f, 0.25f, 0f), new Vector3(0.26f, 0.26f, 0.19f), Swatch.Canvas);
                f.Cylinder(new Vector3(0f, 0.48f, 0f), 0.08f, 0.1f, 6, Swatch.Rope);
            }
        }
    }
}
