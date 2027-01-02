using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum ShelfTheme : byte
    {
        Pantry,
        Market,
        Clothing,
        Tools,
        Pharmacy,
        Storage
    }

    [NoAutoStaticsCleanup]
    public static class PoiGoods
    {
        sealed class Stamp
        {
            public ItemDefinition item;
            public Mesh mesh;
            public Vector3[] points;
            public Vector3[] normals;
            public Vector2[] paints;
            public int[] order;
            public Bounds bounds;
        }

        public const int hideNone = 0;
        public const int hideUnder = 1;
        public const int hideBack = 2;
        public const int hideBoth = 3;

        static readonly Dictionary<string, Stamp> stamps = new Dictionary<string, Stamp>();
        static readonly string[] garments = { "camiseta", "moletom", "calca_jeans", "jaqueta", "bermuda", "calca_cargo" };
        static readonly Swatch[] fabrics = { Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothYellow, Swatch.ClothGreen, Swatch.ClothWhite, Swatch.ClothNavy, Swatch.ClothOrange, Swatch.ClothGray, Swatch.Denim };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => stamps.Clear();

        static Stamp Find(string id)
        {
            if (stamps.TryGetValue(id, out Stamp known)) return known;
            if (Game.items == null) return null;
            ItemDefinition item = Game.items.Find(id);
            Stamp stamp = null;
            Mesh mesh = item == null ? null : item.id == FishBook.commonId && item.wornMesh != null ? item.wornMesh : item.mesh;
            if (mesh != null && mesh.isReadable) stamp = new Stamp { item = item, mesh = mesh, points = mesh.vertices, normals = mesh.normals, paints = mesh.uv, order = item.mesh.triangles, bounds = item.mesh.bounds };
            stamps[id] = stamp;
            return stamp;
        }

        public static bool Exists(string id) => Find(id) != null;

        static void Draw(ItemFrame f, Stamp stamp, Matrix4x4 local, int hide)
        {
            MeshKit kit = f.b.kit;
            int start = kit.triangleCount;
            Matrix4x4 pose = Matrix4x4.TRS(f.origin, f.rotation, Vector3.one) * local;
            Vector3 under = (hide & hideUnder) != 0 ? Vector3.down : Vector3.zero;
            Vector3 back = (hide & hideBack) != 0 ? f.rotation * Vector3.back : Vector3.zero;
            kit.Append(stamp.points, stamp.normals, stamp.paints, stamp.order, pose, under, back);
            if (!f.b.noting) return;
            Vector3 center = local.MultiplyPoint3x4(stamp.bounds.center);
            f.b.NoteRange(start, PartShape.Box, f.At(center), f.rotation * local.rotation, Vector3.Scale(stamp.bounds.extents, local.lossyScale), Swatch.MetalLight);
        }

        public static bool Item(this ItemFrame f, string id, Vector3 foot, float yaw, float scale, int hide)
        {
            Stamp stamp = Find(id);
            if (stamp == null) return false;
            Bounds rest = ItemPose.Rest(stamp.item, stamp.mesh, out Quaternion rotation);
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            Vector3 offset = turn * new Vector3(rest.center.x, rest.min.y, rest.center.z) * scale;
            Draw(f, stamp, Matrix4x4.TRS(foot - offset, turn * rotation, Vector3.one * scale), hide);
            return true;
        }

        public static bool Upright(this ItemFrame f, string id, Vector3 foot, float yaw, float scale, int hide)
        {
            Stamp stamp = Find(id);
            if (stamp == null) return false;
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            Vector3 low = new Vector3(stamp.bounds.center.x, stamp.bounds.min.y, stamp.bounds.center.z);
            Draw(f, stamp, Matrix4x4.TRS(foot - turn * low * scale, turn, Vector3.one * scale), hide);
            return true;
        }

        public static bool Posed(this ItemFrame f, string id, Vector3 center, Quaternion turn, float scale, int hide)
        {
            Stamp stamp = Find(id);
            if (stamp == null) return false;
            Draw(f, stamp, Matrix4x4.TRS(center - turn * stamp.bounds.center * scale, turn, Vector3.one * scale), hide);
            return true;
        }

        static void Axes(Bounds bounds, out Vector3 along, out Vector3 thin)
        {
            Vector3 size = bounds.size;
            int longest = size.x >= size.y && size.x >= size.z ? 0 : size.y >= size.z ? 1 : 2;
            int thinnest = longest == 0 ? 1 : 0;
            for (int i = 0; i < 3; i++)
            {
                if (i != longest && size[i] < size[thinnest]) thinnest = i;
            }
            along = Vector3.zero;
            thin = Vector3.zero;
            along[longest] = bounds.center[longest] >= 0f ? 1f : -1f;
            thin[thinnest] = 1f;
        }

        public static Vector3 ExtentsOf(string id)
        {
            Stamp stamp = Find(id);
            return stamp != null ? stamp.bounds.extents : Vector3.zero;
        }

        public static float LengthOf(string id)
        {
            Stamp stamp = Find(id);
            if (stamp == null) return 0f;
            Vector3 size = stamp.bounds.size;
            return Mathf.Max(size.x, Mathf.Max(size.y, size.z));
        }

        public static bool Hang(this ItemFrame f, string id, Vector3 center, bool headUp, float tilt, float scale)
        {
            Stamp stamp = Find(id);
            if (stamp == null) return false;
            Axes(stamp.bounds, out Vector3 along, out Vector3 thin);
            Quaternion turn = Quaternion.Euler(0f, 0f, tilt) * Quaternion.Inverse(Quaternion.LookRotation(thin, headUp ? along : -along));
            Draw(f, stamp, Matrix4x4.TRS(center - turn * stamp.bounds.center * scale, turn, Vector3.one * scale), hideBack);
            return true;
        }

        public static float Pick(int seed, int index) => WorldNoise.Hash01(seed, index, 71);

        public static int Seed(PoiBuild b, Vector3 local)
        {
            return Seed(b.World(local));
        }

        public static int Seed(Vector3 world) => WorldNoise.Combine(Mathf.RoundToInt(world.x * 4f), Mathf.RoundToInt(world.z * 4f) + Mathf.RoundToInt(world.y * 3f) * 7919);

        public static Swatch Choose(int seed, int index, params Swatch[] options) => options[Mathf.Min(options.Length - 1, Mathf.FloorToInt(Pick(seed, index) * options.Length))];

        public static void Card(this ItemFrame f, Vector3 center, float width, float height, Swatch paint) => Card(f, center, Quaternion.identity, width, height, paint);

        public static void Card(this ItemFrame f, Vector3 center, Quaternion turn, float width, float height, Swatch paint)
        {
            MeshKit kit = f.b.kit;
            int start = kit.triangleCount;
            Vector3 right = turn * Vector3.right * (width * 0.5f);
            Vector3 up = turn * Vector3.up * (height * 0.5f);
            kit.Quad(f.At(center + right - up), f.At(center + right + up), f.At(center - right + up), f.At(center - right - up), paint);
            if (f.b.noting) f.b.NoteRange(start, PartShape.Box, f.At(center), f.rotation * turn, new Vector3(width * 0.5f, height * 0.5f, 0.002f), paint);
        }

        public static void Carton(
            this ItemFrame f,
            Vector3 foot,
            Vector3 size,
            float yaw,
            Swatch paint,
            Swatch band,
            Swatch mark)
        {
            ItemFrame g = f.Sub(foot, Quaternion.Euler(0f, yaw, 0f));
            using (g.Piece(paint))
            {
                g.Faces(new Vector3(0f, size.y * 0.5f, 0f), size, paint, PoiBuild.faceAll & ~PoiBuild.faceBottom & ~PoiBuild.faceBack);
                float z = size.z * 0.5f + 0.004f;
                g.Card(new Vector3(0f, size.y * 0.68f, z), size.x * 0.98f, size.y * 0.24f, band);
                g.Card(new Vector3(0f, size.y * 0.3f, z), size.x * 0.56f, size.y * 0.34f, mark);
            }
        }

        public static void Bottle(
            this ItemFrame f,
            Vector3 foot,
            float radius,
            float height,
            Swatch glass,
            Swatch label,
            Swatch cap)
        {
            f.Lathe(foot, 8, stackalloc Spin[]
            {
                new Spin(radius * 0.94f, 0f, glass),
                new Spin(radius, height * 0.05f, glass),
                new Spin(radius, height * 0.18f, glass),
                new Spin(radius * 1.03f, height * 0.18f, label),
                new Spin(radius * 1.03f, height * 0.46f, label),
                new Spin(radius, height * 0.46f, label),
                new Spin(radius, height * 0.56f, glass),
                new Spin(radius * 0.4f, height * 0.74f, PoiTones.Light(glass)),
                new Spin(radius * 0.36f, height * 0.9f, glass),
                new Spin(radius * 0.46f, height * 0.9f, cap),
                new Spin(radius * 0.46f, height, cap),
                new Spin(0f, height, cap)
            });
        }

        public static void Jar(this ItemFrame f, Vector3 foot, float radius, float height, Swatch content, Swatch lid)
        {
            f.Lathe(foot, 8, stackalloc Spin[]
            {
                new Spin(radius * 0.92f, 0f, content),
                new Spin(radius, height * 0.08f, content),
                new Spin(radius, height * 0.66f, content),
                new Spin(radius * 0.86f, height * 0.78f, Swatch.Glass),
                new Spin(radius * 0.96f, height * 0.78f, lid),
                new Spin(radius * 0.96f, height * 0.97f, lid),
                new Spin(radius * 0.84f, height, PoiTones.Light(lid)),
                new Spin(0f, height, lid)
            });
        }

        public static void PaintCan(this ItemFrame f, Vector3 foot, float radius, float height, Swatch paint)
        {
            f.Lathe(foot, 10, stackalloc Spin[]
            {
                new Spin(radius * 1.03f, 0f, Swatch.MetalLight),
                new Spin(radius * 1.03f, height * 0.06f, Swatch.MetalLight),
                new Spin(radius, height * 0.08f, Swatch.MetalPlate),
                new Spin(radius, height * 0.24f, Swatch.MetalPlate),
                new Spin(radius * 1.01f, height * 0.24f, paint),
                new Spin(radius * 1.01f, height * 0.76f, paint),
                new Spin(radius, height * 0.76f, paint),
                new Spin(radius, height * 0.92f, Swatch.MetalPlate),
                new Spin(radius * 1.04f, height * 0.94f, Swatch.MetalLight),
                new Spin(radius * 1.04f, height, Swatch.RockLight),
                new Spin(radius * 0.86f, height * 0.985f, Swatch.MetalLight),
                new Spin(0f, height * 0.97f, paint)
            });
            f.Pipe(0.005f, 3, Swatch.MetalDark, false, stackalloc Vector3[] { foot + new Vector3(-radius * 1.02f, height * 0.86f, 0f), foot + new Vector3(-radius * 0.8f, height * 0.58f, radius * 0.9f), foot + new Vector3(radius * 0.8f, height * 0.58f, radius * 0.9f), foot + new Vector3(radius * 1.02f, height * 0.86f, 0f) });
        }

        public static void Pouch(this ItemFrame f, Vector3 foot, Vector3 size, Swatch paint, Swatch mark)
        {
            float x = size.x * 0.5f;
            float z = size.z * 0.5f;
            using (f.Sub(foot).Piece(paint))
            {
                f.Loft(foot, Quaternion.identity, paint, paint, PoiShapes.capHigh, stackalloc Hoop[]
                {
                    new Hoop(0f, x, z * 0.7f, 0.01f, paint),
                    new Hoop(size.y * 0.3f, x * 0.98f, z, z * 0.4f, paint),
                    new Hoop(size.y * 0.74f, x * 0.94f, z * 0.86f, z * 0.4f, paint),
                    new Hoop(size.y * 0.93f, x * 0.96f, z * 0.16f, 0.002f, PoiTones.Light(paint)),
                    new Hoop(size.y, x, z * 0.12f, 0.002f, PoiTones.Dark(paint))
                });
                f.Card(foot + new Vector3(0f, size.y * 0.46f, z + 0.004f), size.x * 0.62f, size.y * 0.3f, mark);
            }
        }

        public static void Milk(this ItemFrame f, Vector3 foot, float width, float height, Swatch paint, Swatch band)
        {
            float x = width * 0.5f;
            using (f.Sub(foot).Piece(paint))
            {
                f.Loft(foot, Quaternion.identity, paint, paint, PoiShapes.capHigh, stackalloc Hoop[]
                {
                    new Hoop(0f, x, x, 0f, paint),
                    new Hoop(height * 0.3f, x, x, 0f, band),
                    new Hoop(height * 0.72f, x, x, 0f, paint),
                    new Hoop(height * 0.92f, x, 0.008f, 0f, PoiTones.Light(paint), paint),
                    new Hoop(height, x, 0.008f, 0f, band)
                });
                f.Drum(foot + new Vector3(0f, height * 0.8f, x * 0.62f), PoiShapes.Pitch(48f), width * 0.13f, 0.022f, 6, 0.004f, band, band);
            }
        }

        public static void Loaf(this ItemFrame f, Vector3 foot, float yaw, float length, Swatch crust)
        {
            f.Loft(foot, Quaternion.Euler(0f, yaw, 0f), crust, PoiTones.Light(crust), PoiShapes.capHigh, stackalloc Hoop[]
            {
                new Hoop(0f, length * 0.46f, 0.048f, 0.012f, crust),
                new Hoop(0.045f, length * 0.5f, 0.06f, 0.024f, crust),
                new Hoop(0.085f, length * 0.44f, 0.046f, 0.024f, PoiTones.Light(crust)),
                new Hoop(0.1f, length * 0.34f, 0.022f, 0.012f, PoiTones.Light(crust))
            });
        }

        public static void Fruit(this ItemFrame f, Vector3 center, float radius, Swatch skin, bool stem)
        {
            f.Ball(center, new Vector3(radius, radius * 0.9f, radius), 1, skin);
            if (stem) f.Box(center + new Vector3(0f, radius * 0.95f, 0f), Quaternion.Euler(12f, 0f, 14f), new Vector3(0.007f, 0.024f, 0.007f), Swatch.BarkDark);
        }

        public static void Cardboard(this ItemFrame f, Vector3 foot, Vector3 size, float yaw, Swatch paper)
        {
            ItemFrame g = f.Sub(foot, Quaternion.Euler(0f, yaw, 0f));
            Swatch tape = PoiTones.Light(paper);
            Swatch dark = PoiTones.Dark(paper);
            float front = size.z * 0.5f + 0.004f;
            float strip = Mathf.Min(0.07f, size.x * 0.2f);
            using (g.Piece(paper))
            {
                g.Stand(Vector3.zero, size, 0.012f, paper);
                g.Card(new Vector3(0f, size.y + 0.004f, 0f), PoiShapes.toBack, strip, size.z * 0.96f, tape);
                g.Card(new Vector3(0f, size.y * 0.86f, front), strip, size.y * 0.2f, tape);
                g.Card(new Vector3(size.x * 0.24f, size.y * 0.36f, front), size.x * 0.28f, size.y * 0.28f, Swatch.Paper);
                g.Card(new Vector3(size.x * 0.24f, size.y * 0.42f, front + 0.004f), size.x * 0.2f, size.y * 0.04f, Swatch.MetalDark);
                g.Card(new Vector3(size.x * 0.21f, size.y * 0.32f, front + 0.004f), size.x * 0.14f, size.y * 0.04f, Swatch.MetalDark);
                g.Card(new Vector3(-size.x * 0.26f, size.y * 0.32f, front), size.x * 0.1f, size.y * 0.24f, dark);
            }
        }

        public static void Folded(this ItemFrame f, Vector3 foot, Vector2 size, int pieces, int seed)
        {
            float y = 0f;
            for (int i = 0; i < pieces; i++)
            {
                Swatch cloth = fabrics[Mathf.FloorToInt(Pick(seed, i * 3) * fabrics.Length)];
                float thick = 0.036f + Pick(seed, i * 3 + 1) * 0.012f;
                float turn = (Pick(seed, i * 3 + 2) - 0.5f) * 7f;
                f.Loft(foot + new Vector3(0f, y, 0f), Quaternion.Euler(0f, turn, 0f), cloth, cloth, PoiShapes.capHigh, stackalloc Hoop[]
                {
                    new Hoop(0f, size.x * 0.48f, size.y * 0.48f, 0f, PoiTones.Dark(cloth)),
                    new Hoop(thick * 0.5f, size.x * 0.5f, size.y * 0.5f, 0.02f, PoiTones.Dark(cloth)),
                    new Hoop(thick, size.x * 0.485f, size.y * 0.485f, 0.02f, PoiTones.Light(cloth))
                });
                y += thick;
            }
        }

        public static void Shoe(this ItemFrame f, Vector3 foot, float yaw, Swatch shoe)
        {
            f.Loft(foot, Quaternion.Euler(0f, yaw + 180f, 0f), Swatch.White, Swatch.RootDark, PoiShapes.capHigh, stackalloc Hoop[]
            {
                new Hoop(0f, 0.036f, 0.1f, 0.02f, Swatch.White),
                new Hoop(0.018f, 0.038f, 0.102f, 0.022f, Swatch.White),
                new Hoop(0.045f, 0.035f, 0.094f, 0.022f, shoe, shoe, 0f, -0.004f),
                new Hoop(0.062f, 0.03f, 0.054f, 0.016f, PoiTones.Light(shoe), shoe, 0f, -0.042f),
                new Hoop(0.092f, 0.028f, 0.04f, 0.014f, shoe, shoe, 0f, -0.056f)
            });
        }

        public static void Plates(this ItemFrame f, Vector3 foot, float radius, int count, Swatch china)
        {
            Swatch dark = PoiTones.Dark(china);
            for (int i = 0; i < count - 1; i++) f.Lathe(foot + new Vector3(0f, i * 0.015f, 0f), 10, stackalloc Spin[] { new Spin(radius * 0.6f, 0f, dark), new Spin(radius, 0.02f, china) });
            f.Lathe(foot + new Vector3(0f, (count - 1) * 0.015f, 0f), 10, stackalloc Spin[]
            {
                new Spin(radius * 0.6f, 0f, dark),
                new Spin(radius, 0.02f, dark),
                new Spin(radius * 0.94f, 0.024f, PoiTones.Light(china)),
                new Spin(radius * 0.6f, 0.012f, china),
                new Spin(0f, 0.012f, china)
            });
        }

        public static void Mug(this ItemFrame f, Vector3 foot, float radius, float height, Swatch china, float yaw)
        {
            f.Lathe(foot, 8, stackalloc Spin[]
            {
                new Spin(radius * 0.9f, 0f, PoiTones.Dark(china)),
                new Spin(radius, height * 0.12f, china),
                new Spin(radius, height, china),
                new Spin(radius * 0.84f, height, PoiTones.Light(china)),
                new Spin(radius * 0.8f, height * 0.72f, PoiTones.Dark(china)),
                new Spin(0f, height * 0.72f, Swatch.RootDark)
            });
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            f.Pipe(0.007f, 4, china, false, stackalloc Vector3[] { foot + turn * new Vector3(radius * 0.96f, height * 0.8f, 0f), foot + turn * new Vector3(radius * 1.6f, height * 0.7f, 0f), foot + turn * new Vector3(radius * 1.55f, height * 0.34f, 0f), foot + turn * new Vector3(radius * 0.96f, height * 0.24f, 0f) });
        }

        public static void Pot(this ItemFrame f, Vector3 foot, float radius, float height, Swatch enamel)
        {
            f.Lathe(foot, 10, stackalloc Spin[]
            {
                new Spin(radius * 0.86f, 0f, PoiTones.Dark(enamel)),
                new Spin(radius, height * 0.12f, PoiTones.Dark(enamel)),
                new Spin(radius, height * 0.9f, enamel),
                new Spin(radius * 1.06f, height * 0.94f, PoiTones.Light(enamel)),
                new Spin(radius * 1.04f, height, PoiTones.Light(enamel)),
                new Spin(radius * 0.7f, height * 1.16f, enamel),
                new Spin(radius * 0.16f, height * 1.24f, PoiTones.Light(enamel)),
                new Spin(radius * 0.1f, height * 1.24f, Swatch.ClothBlack),
                new Spin(radius * 0.2f, height * 1.42f, Swatch.ClothBlack),
                new Spin(0f, height * 1.46f, Swatch.ClothBlack)
            });
            for (int side = -1; side <= 1; side += 2) f.Handle(foot + new Vector3(side * radius * 0.96f, height * 0.72f, 0f), Quaternion.Euler(0f, side * 90f, 0f), 0.08f, false, 0.034f, 0.008f, Swatch.ClothBlack);
        }

        public static void Toolbox(this ItemFrame f, Vector3 foot, float width, float height, Swatch paint)
        {
            float body = height * 0.52f;
            using (f.Sub(foot).Piece(paint))
            {
                f.Stand(foot, new Vector3(width, body, width * 0.46f), 0.01f, paint);
                f.Loft(foot + new Vector3(0f, body + 0.004f, 0f), Quaternion.identity, paint, paint, PoiShapes.capHigh, stackalloc Hoop[]
                {
                    new Hoop(0f, width * 0.51f, width * 0.24f, 0.01f, paint),
                    new Hoop(height * 0.12f, width * 0.51f, width * 0.24f, 0.01f, PoiTones.Dark(paint)),
                    new Hoop(height * 0.26f, width * 0.49f, width * 0.12f, 0.01f, PoiTones.Light(paint))
                });
                f.Handle(foot + new Vector3(0f, body + height * 0.25f, 0f), PoiShapes.toBack, width * 0.5f, false, height * 0.2f, 0.009f, Swatch.ClothBlack);
                for (int side = -1; side <= 1; side += 2) f.Box(foot + new Vector3(side * width * 0.3f, body, width * 0.24f), new Vector3(0.028f, 0.05f, 0.018f), Swatch.MetalPlate);
            }
        }

        public static void Fill(
            ItemFrame f,
            Vector3 shelf,
            float width,
            float depth,
            float clearance,
            ShelfTheme theme,
            int seed)
        {
            using (f.Fine())
            {
                if (theme == ShelfTheme.Clothing)
                {
                    Clothes(f, shelf, width, depth, clearance, seed);
                    return;
                }
                float cursor = -width * 0.5f + 0.01f;
                float limit = width * 0.5f - 0.01f;
                for (int bin = 0; bin < 12 && cursor < limit - 0.05f; bin++)
                {
                    if (Pick(seed, bin * 7 + 5) < 0.1f)
                    {
                        cursor += 0.1f;
                        continue;
                    }
                    int kind = Mathf.FloorToInt(Pick(seed, bin * 7) * 8f);
                    float space = Width(theme, kind);
                    int facings = Mathf.Min(1 + Mathf.FloorToInt(Pick(seed, bin * 7 + 1) * 3f), Mathf.FloorToInt((limit - cursor) / space));
                    if (facings < 1) break;
                    for (int i = 0; i < facings; i++)
                    {
                        float jitter = (Pick(seed, bin * 7 + i + 40) - 0.5f) * 0.03f;
                        Product(f, shelf + new Vector3(cursor + (i + 0.5f) * space, 0f, depth * 0.16f + jitter), clearance, theme, kind, seed + bin * 131, i);
                    }
                    cursor += facings * space + 0.018f;
                }
            }
        }

        static float Width(ShelfTheme theme, int kind)
        {
            switch (theme)
            {
                case ShelfTheme.Market:
                    switch (kind)
                    {
                        case 0: return 0.115f;
                        case 1: return 0.09f;
                        case 2: return 0.11f;
                        case 3: return 0.17f;
                        case 4: return 0.16f;
                        case 5: return 0.11f;
                        case 6: return 0.12f;
                        default: return 0.22f;
                    }
                case ShelfTheme.Pharmacy: return kind == 0 ? 0.25f : kind == 1 ? 0.1f : kind == 2 ? 0.12f : kind < 5 ? 0.13f : 0.09f;
                case ShelfTheme.Tools: return kind == 0 ? 0.17f : kind == 1 ? 0.3f : kind == 2 ? 0.24f : kind == 3 ? 0.08f : kind == 4 ? 0.19f : 0.15f;
                case ShelfTheme.Storage: return kind < 3 ? 0.3f : kind == 3 ? 0.17f : kind == 4 ? 0.13f : kind == 5 ? 0.2f : 0.24f;
                default: return kind == 0 ? 0.2f : kind == 1 ? 0.13f : kind == 2 ? 0.1f : kind == 3 ? 0.27f : kind == 4 ? 0.14f : kind == 5 ? 0.09f : 0.15f;
            }
        }

        static void Product(
            ItemFrame f,
            Vector3 foot,
            float clearance,
            ShelfTheme theme,
            int kind,
            int seed,
            int facing)
        {
            switch (theme)
            {
                case ShelfTheme.Market:
                    Grocery(f, foot, clearance, kind, seed);
                    break;
                case ShelfTheme.Pharmacy:
                    Medicine(f, foot, clearance, kind, seed);
                    break;
                case ShelfTheme.Tools:
                    Hardware(f, foot, clearance, kind, seed, facing);
                    break;
                case ShelfTheme.Storage:
                    Stored(f, foot, clearance, kind, seed);
                    break;
                default:
                    Kitchen(f, foot, clearance, kind, seed);
                    break;
            }
        }

        static void Grocery(ItemFrame f, Vector3 foot, float clearance, int kind, int seed)
        {
            switch (kind)
            {
                case 0:
                    for (int k = 0; k < (clearance > 0.27f ? 2 : 1); k++) f.Item("enlatado", foot + new Vector3(0f, k * 0.13f, 0f), 180f, 1.12f, hideBoth);
                    return;
                case 1:
                    for (int k = 0; k < (clearance > 0.3f ? 2 : 1); k++) f.Item("refrigerante", foot + new Vector3(0f, k * 0.145f, 0f), 180f, 1.12f, hideBoth);
                    return;
                case 2:
                    f.Item("agua", foot, 180f, Mathf.Min(1.1f, (clearance - 0.02f) / 0.262f), hideBoth);
                    return;
                case 3:
                    f.Carton(foot, new Vector3(0.155f, Mathf.Min(clearance - 0.03f, 0.25f), 0.065f), 0f, Choose(seed, 1, Swatch.ClothYellow, Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothOrange, Swatch.ClothGreen), Choose(seed, 2, Swatch.White, Swatch.Paper, Swatch.ClothNavy), Choose(seed, 3, Swatch.PlankLight, Swatch.Hay, Swatch.MushroomRed, Swatch.LeafLight));
                    return;
                case 4:
                    f.Pouch(foot, new Vector3(0.15f, Mathf.Min(clearance - 0.03f, 0.22f), 0.09f), Choose(seed, 1, Swatch.ClothRed, Swatch.ClothYellow, Swatch.PaintGreen, Swatch.LichPurple), Choose(seed, 2, Swatch.ClothYellow, Swatch.White, Swatch.ClothOrange));
                    return;
                case 5:
                    f.Milk(foot, 0.095f, Mathf.Min(clearance - 0.03f, 0.23f), Swatch.White, Choose(seed, 1, Swatch.ClothBlue, Swatch.ClothRed, Swatch.ClothGreen));
                    return;
                case 6:
                    f.Jar(foot, 0.052f, Mathf.Min(clearance - 0.04f, 0.15f), Choose(seed, 1, Swatch.MushroomRed, Swatch.ClothOrange, Swatch.LeafDark, Swatch.Hay, Swatch.BarkDark), Choose(seed, 2, Swatch.ClothRed, Swatch.Gold, Swatch.White));
                    return;
                default:
                    f.Faces(foot + new Vector3(0f, 0.03f, 0f), new Vector3(0.2f, 0.06f, 0.15f), Choose(seed, 4, Swatch.ClothRed, Swatch.ClothOrange, Swatch.ClothBlue), PoiBuild.faceFront | PoiBuild.faceLeft | PoiBuild.faceRight);
                    for (int i = 0; i < 2; i++) f.Item("barra_cereal", foot + new Vector3(0f, 0.03f + i * 0.032f, 0.02f - i * 0.04f), 90f, 1.05f, hideUnder);
                    return;
            }
        }

        static void Medicine(ItemFrame f, Vector3 foot, float clearance, int kind, int seed)
        {
            switch (kind)
            {
                case 0:
                    f.Upright("kit_medico", foot, 180f, 0.78f, hideBoth);
                    return;
                case 1:
                    f.Upright("analgesico", foot, 180f, 1.15f, hideBoth);
                    return;
                case 2:
                    for (int k = 0; k < (clearance > 0.2f ? 2 : 1); k++) f.Upright("bandagem", foot + new Vector3(0f, k * 0.078f, 0f), 180f, 1.1f, hideBoth);
                    return;
                case 3:
                case 4:
                    f.Carton(foot, new Vector3(0.12f, 0.08f + Pick(seed, 9) * 0.06f, 0.07f), 0f, Swatch.White, Choose(seed, 1, Swatch.ClothBlue, Swatch.ClothGreen, Swatch.Red, Swatch.ClothOrange), Swatch.PlasterSky);
                    return;
                default:
                    f.Bottle(foot, 0.036f, Mathf.Min(clearance - 0.04f, 0.17f), Choose(seed, 1, Swatch.BrassDark, Swatch.White, Swatch.PlasterSky), Swatch.White, Choose(seed, 2, Swatch.White, Swatch.ClothBlue, Swatch.Red));
                    return;
            }
        }

        static void Hardware(ItemFrame f, Vector3 foot, float clearance, int kind, int seed, int facing)
        {
            switch (kind)
            {
                case 0:
                    f.PaintCan(foot, 0.075f, 0.16f, Choose(seed + facing * 17, 1, Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothYellow, Swatch.ClothGreen, Swatch.White, Swatch.ClothOrange));
                    return;
                case 1:
                    f.Toolbox(foot, 0.28f, Mathf.Min(0.2f, clearance - 0.03f), Choose(seed, 1, Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothYellow));
                    return;
                case 2:
                    f.Upright("corda", foot, 0f, 0.62f, hideUnder);
                    return;
                case 3:
                    f.Lathe(foot, 8, stackalloc Spin[]
                    {
                        new Spin(0.03f, 0f, Swatch.MetalLight),
                        new Spin(0.031f, 0.012f, Swatch.MetalLight),
                        new Spin(0.031f, 0.15f, Choose(seed, 1, Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothGreen, Swatch.ClothOrange)),
                        new Spin(0.018f, 0.17f, Swatch.MetalPlate),
                        new Spin(0.02f, 0.172f, Swatch.ClothBlack),
                        new Spin(0.02f, 0.2f, Swatch.ClothBlack),
                        new Spin(0f, 0.2f, Swatch.ClothBlack)
                    });
                    return;
                case 4:
                    Bits(f, foot, seed);
                    return;
                default:
                    f.Carton(foot, new Vector3(0.14f, 0.1f, 0.1f), 0f, Choose(seed, 1, Swatch.ClothKhaki, Swatch.ClothBlue, Swatch.ClothOrange), Swatch.Paper, Swatch.MetalDark);
                    return;
            }
        }

        static void Bits(ItemFrame f, Vector3 foot, int seed)
        {
            Swatch tray = Choose(seed, 1, Swatch.ClothBlue, Swatch.ClothRed, Swatch.ClothYellow);
            f.Loft(foot, Quaternion.identity, tray, Swatch.MetalLight, PoiShapes.capHigh, stackalloc Hoop[]
            {
                new Hoop(0f, 0.08f, 0.09f, 0f, tray),
                new Hoop(0.1f, 0.088f, 0.1f, 0f, tray),
                new Hoop(0.1f, 0.078f, 0.09f, 0f, PoiTones.Light(tray)),
                new Hoop(0.07f, 0.074f, 0.086f, 0f, PoiTones.Dark(tray))
            });
            for (int i = 0; i < 5; i++) f.Box(foot + new Vector3((Pick(seed, i + 11) - 0.5f) * 0.1f, 0.08f + i * 0.004f, (Pick(seed, i + 21) - 0.5f) * 0.12f), Quaternion.Euler(0f, Pick(seed, i + 31) * 180f, 0f), new Vector3(0.05f, 0.012f, 0.014f), i % 2 == 0 ? Swatch.MetalPlate : Swatch.MetalDark);
        }

        static void Stored(ItemFrame f, Vector3 foot, float clearance, int kind, int seed)
        {
            switch (kind)
            {
                case 0:
                case 1:
                case 2:
                    f.Cardboard(foot, new Vector3(0.27f, Mathf.Min(clearance - 0.03f, 0.18f + Pick(seed, 5) * 0.1f), 0.24f), (Pick(seed, 6) - 0.5f) * 8f, Choose(seed, 7, Swatch.PlankLight, Swatch.AdobeLight, Swatch.ClothKhaki));
                    return;
                case 3:
                    f.PaintCan(foot, 0.075f, 0.16f, Choose(seed, 1, Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothGreen, Swatch.White));
                    return;
                case 4:
                    f.Jar(foot, 0.056f, 0.16f, Choose(seed, 1, Swatch.MetalLight, Swatch.Hay, Swatch.BarkDark), Swatch.MetalDark);
                    return;
                case 5:
                    f.Folded(foot, new Vector2(0.18f, 0.2f), 3, seed);
                    return;
                default:
                    f.Toolbox(foot, 0.23f, Mathf.Min(0.18f, clearance - 0.03f), Choose(seed, 1, Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothOlive));
                    return;
            }
        }

        static void Kitchen(ItemFrame f, Vector3 foot, float clearance, int kind, int seed)
        {
            switch (kind)
            {
                case 0:
                    f.Plates(foot, 0.09f, 4, Choose(seed, 1, Swatch.White, Swatch.PlasterSky, Swatch.PlasterCream));
                    return;
                case 1:
                    f.Jar(foot, 0.056f, Mathf.Min(clearance - 0.04f, 0.17f), Choose(seed, 1, Swatch.Hay, Swatch.BarkDark, Swatch.MushroomRed, Swatch.Paper, Swatch.LeafDark), Choose(seed, 2, Swatch.WoodDark, Swatch.MetalLight, Swatch.ClothRed));
                    return;
                case 2:
                    f.Item("enlatado", foot, 180f, 1.12f, hideBoth);
                    return;
                case 3:
                    f.Pot(foot, 0.095f, 0.11f, Choose(seed, 1, Swatch.ClothRed, Swatch.MetalLight, Swatch.ClothNavy));
                    return;
                case 4:
                    f.Pouch(foot, new Vector3(0.13f, Mathf.Min(clearance - 0.03f, 0.2f), 0.09f), Choose(seed, 1, Swatch.Paper, Swatch.Canvas, Swatch.ClothBlue), Choose(seed, 2, Swatch.ClothRed, Swatch.PlankLight, Swatch.ClothGreen));
                    return;
                case 5:
                    f.Bottle(foot, 0.034f, Mathf.Min(clearance - 0.04f, 0.24f), Choose(seed, 1, Swatch.PaintGreen, Swatch.Hay, Swatch.BrassDark), Swatch.Paper, Choose(seed, 2, Swatch.ClothRed, Swatch.Gold));
                    return;
                default:
                    f.Mug(foot, 0.042f, 0.085f, Choose(seed, 1, Swatch.ClothRed, Swatch.ClothBlue, Swatch.White, Swatch.ClothYellow, Swatch.PaintGreen), Pick(seed, 3) * 80f - 40f);
                    return;
            }
        }

        static void Clothes(ItemFrame f, Vector3 shelf, float width, float depth, float clearance, int seed)
        {
            int piles = Mathf.Max(2, Mathf.FloorToInt(width / 0.34f));
            float pitch = width / piles;
            for (int i = 0; i < piles; i++)
            {
                Vector3 foot = shelf + new Vector3(-width * 0.5f + (i + 0.5f) * pitch, 0f, 0.01f);
                float roll = Pick(seed, i * 5);
                if (roll < 0.2f)
                {
                    ShoeBox(f, foot, seed + i * 37);
                    continue;
                }
                if (roll < 0.36f)
                {
                    bool cap = Pick(seed, i * 5 + 1) < 0.5f;
                    f.Upright(cap ? "bone" : "chapeu_cowboy", foot + new Vector3(0f, 0f, 0.02f), 180f + (Pick(seed, i * 5 + 2) - 0.5f) * (cap ? 40f : 12f), cap ? 1.05f : 0.72f, hideUnder);
                    continue;
                }
                int pieces = Mathf.Clamp(Mathf.FloorToInt((clearance - 0.12f) / 0.045f), 1, 2 + Mathf.FloorToInt(Pick(seed, i * 5 + 3) * 3f));
                f.Folded(foot, new Vector2(Mathf.Min(0.28f, pitch - 0.04f), Mathf.Min(0.26f, depth)), pieces, seed + i * 53);
                if (roll > 0.7f) f.Upright(garments[Mathf.FloorToInt(Pick(seed, i * 5 + 4) * garments.Length)], foot + new Vector3(0f, pieces * 0.048f, 0f), 180f, 0.42f, hideUnder);
            }
        }

        static void ShoeBox(ItemFrame f, Vector3 foot, int seed)
        {
            Swatch box = Choose(seed, 1, Swatch.ClothOrange, Swatch.ClothBlue, Swatch.ClothRed, Swatch.ClothWhite);
            f.Carton(foot, new Vector3(0.27f, 0.095f, 0.2f), 0f, box, PoiTones.Dark(box), Swatch.Paper);
            f.Faces(foot + new Vector3(0f, 0.112f, 0f), new Vector3(0.28f, 0.032f, 0.212f), PoiTones.Dark(box), PoiBuild.faceAll & ~PoiBuild.faceBack);
            Swatch shoe = Choose(seed, 2, Swatch.ClothRed, Swatch.ClothBlack, Swatch.White, Swatch.ClothBlue);
            for (int side = -1; side <= 1; side += 2) f.Shoe(foot + new Vector3(side * 0.055f, 0.13f, 0f), 0f, shoe);
        }
    }
}
