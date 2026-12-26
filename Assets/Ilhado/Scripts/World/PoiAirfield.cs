using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class PoiAirfield
    {
        public const float radius = 84f;
        public const float runwayZ = -34f;
        public const float runwayHalf = 68f;
        public const float runwayWidth = 15f;
        const float apronLeft = -63f;
        const float apronRight = 33f;
        const float apronBack = -18f;
        const float apronFront = 13.4f;
        const float laid = 0.05f;
        const float painted = 0.012f;

        static readonly Vector2[][] numerals =
        {
            new[] { new Vector2(0.25f, 0f), new Vector2(0.75f, 0f), new Vector2(1f, 0.12f), new Vector2(1f, 0.88f), new Vector2(0.75f, 1f), new Vector2(0.25f, 1f), new Vector2(0f, 0.88f), new Vector2(0f, 0.12f) },
            new[] { new Vector2(0f, 0.1f), new Vector2(0.25f, 0f), new Vector2(0.75f, 0f), new Vector2(1f, 0.12f), new Vector2(1f, 0.88f), new Vector2(0.75f, 1f), new Vector2(0.25f, 1f), new Vector2(0f, 0.88f), new Vector2(0f, 0.56f), new Vector2(0.25f, 0.44f), new Vector2(0.98f, 0.44f) },
            new[] { new Vector2(0f, 0.84f), new Vector2(0.25f, 1f), new Vector2(0.75f, 1f), new Vector2(1f, 0.88f), new Vector2(1f, 0.6f), new Vector2(0f, 0.2f), new Vector2(0f, 0f), new Vector2(1.12f, 0f) },
            new[] { new Vector2(-0.12f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0.84f), new Vector2(0.36f, -0.04f) }
        };

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public static Vector3 Guarded(PoiSite site) => site.info.position + Quaternion.Euler(0f, site.yaw, 0f) * new Vector3(-6f, 0f, 2f);

        public static void Pave(PoiSite site, List<TerrainPatch> patches)
        {
            Quaternion turn = Quaternion.Euler(0f, site.yaw, 0f);
            void Spot(float x, float z, float size, GroundStyle style)
            {
                Vector3 offset = turn * new Vector3(x, 0f, z);
                patches.Add(new TerrainPatch { center = site.center + new Vector2(offset.x, offset.z), flatRadius = size, blend = 1f, height = site.level, flatten = false, paintRadius = size, style = style });
            }
            for (int i = 0; i <= 12; i++) Spot(Mathf.Lerp(-runwayHalf + 4f, runwayHalf - 4f, i / 12f), runwayZ, 8.4f, GroundStyle.Road);
            for (int i = 0; i < 4; i++) Spot(Mathf.Lerp(-51f, 22f, i / 3f), -3f, 16f, GroundStyle.Concrete);
            for (int i = 0; i < 3; i++) Spot(Mathf.Lerp(-38f, 10f, i / 2f), -3f, 16f, GroundStyle.Concrete);
            for (int i = 0; i < 3; i++) Spot(i == 0 ? -44f : i == 1 ? -20f : 14.5f, 22f, i == 0 ? 13f : 8f, GroundStyle.Concrete);
            Spot(44f, 1f, 7f, GroundStyle.Concrete);
            Spot(61f, 0f, 9.4f, GroundStyle.Concrete);
            for (int i = 0; i < 4; i++)
            {
                float x = (i & 1) == 0 ? -1f : 1f;
                float z = (i & 2) == 0 ? -1f : 1f;
                Spot(44f + x * 4.1f, 1f + z * 4.1f, 3f, GroundStyle.Concrete);
                Spot(61f + x * 5.85f, z * 5.85f, 3f, GroundStyle.Concrete);
            }
            Spot(-46f, -22f, 7f, GroundStyle.Concrete);
            Spot(18f, -22f, 6f, GroundStyle.Concrete);
            for (int i = 0; i < 5; i++) Spot(0f, 16f + i * 6f, 4.4f, GroundStyle.Road);
        }

        public static IEnumerator<LoadPause> Steps(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            PoiLayouts.Home(b, site);
            bool desert = b.biome == Biome.Desert;
            bool tundra = b.biome == Biome.Tundra;
            Swatch shell = desert ? Swatch.ClothKhaki : tundra ? Swatch.MetalPlate : Swatch.ClothOlive;
            Swatch wall = desert ? Swatch.Sandstone : Swatch.Concrete;
            Swatch cloth = desert ? Swatch.ClothKhaki : tundra ? Swatch.ClothWhite : Swatch.ClothOlive;
            Runway(b, owner);
            yield return LoadPause.slice;
            Apron(b);
            yield return LoadPause.slice;
            Hangar(b, owner, V(-44f, 0f, 22f), 20f, 14f, 7.2f, shell, wall, "3");
            yield return LoadPause.slice;
            Hangar(b, owner, V(-20f, 0f, 21.5f), 13.6f, 16f, 6.4f, shell, wall, "2");
            yield return LoadPause.slice;
            Hangar(b, owner, V(14.5f, 0f, 21.5f), 13.6f, 16f, 6.4f, shell, wall, "1");
            b.Reserve(V(-44f, 0f, 22f), new Vector2(11.4f, 8.5f), 0f);
            b.Reserve(V(-20f, 0f, 21.5f), new Vector2(7.8f, 9f), 0f);
            b.Reserve(V(14.5f, 0f, 21.5f), new Vector2(7.8f, 9f), 0f);
            b.Reserve(V(0f, 0f, runwayZ), new Vector2(runwayHalf + 4f, runwayWidth * 0.5f + 5f), 0f);
            b.Reserve(V(-15f, 0f, -3f), new Vector2(49f, 17f), 0f);
            b.Reserve(V(0f, 0f, 28f), new Vector2(3.6f, 14.6f), 0f);
            yield return LoadPause.slice;
            Tower(b, owner, V(31f, 0f, 23f), wall, tundra);
            b.Reserve(V(31f, 0f, 23f), new Vector2(5f, 5f), 0f);
            yield return LoadPause.slice;
            yield return LoadPause.Run(Barracks(b, site, desert, tundra));
            PoiLayouts.Home(b, site);
            Pad(b, V(44f, 0f, 1f), 11f);
            Pad(b, V(61f, 0f, 0f), 14.5f);
            b.Reserve(V(44f, 0f, 1f), new Vector2(6.6f, 6.6f), 0f);
            b.Reserve(V(61f, 0f, 0f), new Vector2(8.4f, 8.4f), 0f);
            yield return LoadPause.slice;
            Planes(b);
            Fuel(b, cloth);
            yield return LoadPause.slice;
            Yard(b, site, owner, wall, cloth, desert, tundra);
            yield return LoadPause.slice;
            Perimeter(b, owner, wall, desert);
        }

        static void Slab(PoiBuild b, Vector3 center, Vector2 size, Swatch top, Swatch side, float lift)
        {
            Vector3 middle = V(center.x, b.GroundAt(center.x, center.z) + lift * 0.5f - 0.06f, center.z);
            b.Box6(middle, Quaternion.identity, V(size.x, lift + 0.12f, size.y), PoiBuild.faceAll & ~PoiBuild.faceBottom, side, side, top, side, side, side);
        }

        static void Floor(PoiBuild b, Vector3 center, Vector2 size, float top)
        {
            float ground = b.GroundAt(center.x, center.z);
            b.Collide(V(center.x, ground + top - 0.15f, center.z), V(size.x, 0.3f, size.y));
        }

        static void Line(PoiBuild b, Vector3 center, Vector2 size, float yaw, Swatch swatch, float lift)
        {
            Vector3 at = V(center.x, b.GroundAt(center.x, center.z) + lift, center.z);
            Quaternion turn = PoiShapes.Yaw(yaw);
            Vector3 x = turn * Vector3.right * size.x * 0.5f;
            Vector3 z = turn * Vector3.forward * size.y * 0.5f;
            b.Quad(at - x - z, at + x - z, at + x + z, at - x + z, Vector3.up, swatch);
        }

        static void Numeral(PoiBuild b, Vector3 center, float ahead, Vector2[] path, bool closed, float lift)
        {
            const float wide = 2.1f;
            const float tall = 6f;
            const float half = 0.31f;
            Vector3 at = V(center.x, b.GroundAt(center.x, center.z) + lift, center.z);
            int count = path.Length;
            Vector2 Spot(int i) => Vector2.Scale(path[(i + count) % count] - new Vector2(0.5f, 0.5f), new Vector2(wide, tall));
            Vector2 Side(int i)
            {
                Vector2 way = (Spot(i + 1) - Spot(i)).normalized;
                return new Vector2(way.y, -way.x);
            }
            Vector2 Miter(int i)
            {
                Vector2 before = closed || i > 0 ? Side(i - 1) : Side(i);
                Vector2 after = closed || i < count - 1 ? Side(i) : before;
                Vector2 middle = (before + after).normalized;
                return middle * (half / Mathf.Max(0.4f, Vector2.Dot(middle, before)));
            }
            Vector3 World(Vector2 spot) => at + V(spot.y * ahead, 0f, -spot.x * ahead);
            for (int i = 0; i < (closed ? count : count - 1); i++)
            {
                Vector2 from = Miter(i);
                Vector2 to = Miter(closed ? (i + 1) % count : i + 1);
                b.Quad(World(Spot(i) - from), World(Spot(i) + from), World(Spot(i + 1) + to), World(Spot(i + 1) - to), Vector3.up, Swatch.White);
            }
        }

        static void Runway(PoiBuild b, PoiGenerator owner)
        {
            using (b.Group("Pista", PartRole.Ground))
            {
                for (int i = 0; i < 8; i++) Slab(b, V(Mathf.Lerp(-runwayHalf, runwayHalf, (i + 0.5f) / 8f), 0f, runwayZ), new Vector2(runwayHalf * 0.25f, runwayWidth), Swatch.Asphalt, Swatch.StoneBlockDark, laid);
                Floor(b, V(0f, 0f, runwayZ), new Vector2(runwayHalf * 2f, runwayWidth), laid);
                float top = laid + painted;
                for (int side = -1; side <= 1; side += 2)
                {
                    Line(b, V(0f, 0f, runwayZ + side * (runwayWidth * 0.5f - 0.45f)), new Vector2(runwayHalf * 2f - 1.4f, 0.28f), 0f, Swatch.White, top);
                    for (int k = 0; k < 8; k++) Line(b, V(side * (runwayHalf - 5f), 0f, runwayZ + (k < 4 ? -5.6f + k * 1.35f : 1.55f + (k - 4) * 1.35f)), new Vector2(6f, 0.7f), 0f, Swatch.White, top);
                    for (int k = -1; k <= 1; k += 2) Line(b, V(side * (runwayHalf - 25f), 0f, runwayZ + k * 3.4f), new Vector2(7f, 1.5f), 0f, Swatch.White, top);
                    for (int k = 0; k < 2; k++) Numeral(b, V(side * (runwayHalf - 14.6f), 0f, runwayZ + side * (k * 2 - 1) * 1.85f), -side, numerals[side < 0 ? k : k + 2], k == 0 && side < 0, top);
                }
                for (int i = 0; i < 9; i++) Line(b, V(-36f + i * 9f, 0f, runwayZ), new Vector2(4.6f, 0.34f), 0f, Swatch.White, top);
                for (int side = -1; side <= 1; side += 2)
                {
                    for (int i = 0; i <= 11; i++) Beacon(b, V(Mathf.Lerp(-runwayHalf + 1f, runwayHalf - 1f, i / 11f), 0f, runwayZ + side * (runwayWidth * 0.5f + 0.7f)), Swatch.Flash);
                    for (int i = 0; i < 6; i++) Beacon(b, V(side * (runwayHalf + 0.8f), 0f, runwayZ - 5.5f + i * 2.2f), i % 2 == 0 ? Swatch.Red : Swatch.LeafLight);
                }
            }
            b.Mark(V(0f, 0f, runwayZ), runwayHalf * 2f, runwayWidth, Swatch.Asphalt);
            if (PoiBuild.recordAll) return;
            AirStrip.Add(b.World(b.OnGround(-runwayHalf + 6f, runwayZ)), b.World(b.OnGround(runwayHalf - 6f, runwayZ)), runwayWidth);
        }

        static void Beacon(PoiBuild b, Vector3 at, Swatch color)
        {
            Vector3 foot = b.OnGround(at.x, at.z);
            var f = new ItemFrame(b, foot, 0f);
            using (f.Round(Swatch.MetalDark)) f.Lathe(V(0f, -0.04f, 0f), 6, stackalloc Spin[] { new Spin(0.13f, 0f, Swatch.MetalDark), new Spin(0.11f, 0.09f, Swatch.MetalPlateDark), new Spin(0.05f, 0.12f, Swatch.MetalPlateDark), new Spin(0.05f, 0.16f, Swatch.MetalPlateDark), new Spin(0f, 0.17f, Swatch.MetalPlateDark) });
            f.Glow(V(0f, 0.2f, 0f), V(0.2f, 0.16f, 0.2f), color);
        }

        static void Apron(PoiBuild b)
        {
            using (b.Group("Patio", PartRole.Ground))
            {
                const int columns = 12;
                const int rows = 4;
                Slab(b, V((apronLeft + apronRight) * 0.5f, 0f, (apronBack + apronFront) * 0.5f), new Vector2(apronRight - apronLeft, apronFront - apronBack), Swatch.ConcreteDark, Swatch.ConcreteDark, laid - 0.014f);
                var size = new Vector2((apronRight - apronLeft) / columns, (apronFront - apronBack) / rows);
                for (int i = 0; i < columns; i++)
                {
                    for (int j = 0; j < rows; j++) Slab(b, V(apronLeft + (i + 0.5f) * size.x, 0f, apronBack + (j + 0.5f) * size.y), size - new Vector2(0.07f, 0.07f), (i * 7 + j * 5) % 6 == 0 ? Swatch.StoneBlock : (i + j) % 2 == 0 ? Swatch.Concrete : Swatch.StoneDust, Swatch.ConcreteDark, laid);
                }
                Slab(b, V(-46f, 0f, -22.3f), new Vector2(14f, 8.7f), Swatch.Asphalt, Swatch.ConcreteDark, laid - 0.004f);
                Slab(b, V(18f, 0f, -22.3f), new Vector2(11f, 8.7f), Swatch.Asphalt, Swatch.ConcreteDark, laid - 0.004f);
                for (int i = 0; i < 4; i++) Slab(b, V(0f, 0f, apronFront + 3.5f + i * 7f), new Vector2(6.4f, 7f), Swatch.Asphalt, Swatch.ConcreteDark, laid - 0.004f);
                Floor(b, V((apronLeft + apronRight) * 0.5f, 0f, (apronBack + apronFront) * 0.5f), new Vector2(apronRight - apronLeft, apronFront - apronBack), laid);
                Floor(b, V(-46f, 0f, -22.3f), new Vector2(14f, 8.7f), laid - 0.004f);
                Floor(b, V(18f, 0f, -22.3f), new Vector2(11f, 8.7f), laid - 0.004f);
                Floor(b, V(0f, 0f, apronFront + 14f), new Vector2(6.4f, 28f), laid - 0.004f);
                float top = laid + painted;
                Line(b, V(-14f, 0f, -11.6f), new Vector2(64f, 0.26f), 0f, Swatch.Hazard, top);
                Line(b, V(-46f, 0f, -18.6f), new Vector2(0.26f, 14.2f), 0f, Swatch.Hazard, top);
                Line(b, V(18f, 0f, -18.6f), new Vector2(0.26f, 14.2f), 0f, Swatch.Hazard, top);
                float[] doors = { -44f, -20f, 14.5f };
                for (int i = 0; i < doors.Length; i++) Line(b, V(doors[i], 0f, 0.7f), new Vector2(0.26f, 24.6f), 0f, Swatch.Hazard, top);
                for (int side = -1; side <= 1; side += 2)
                {
                    for (int k = 0; k < 8; k++) Line(b, V((side < 0 ? -46f : 18f) + (k - 3.5f) * 1.1f, 0f, -25.4f), new Vector2(0.6f, 0.34f), 0f, Swatch.Hazard, top);
                }
                for (int k = 0; k < 6; k++) Line(b, V(-3f + k * 1.5f, 0f, 11.6f), new Vector2(0.9f, 0.4f), 45f, Swatch.Hazard, top);
            }
            b.Mark(V((apronLeft + apronRight) * 0.5f, 0f, (apronBack + apronFront) * 0.5f), apronRight - apronLeft, apronFront - apronBack, Swatch.Concrete);
            b.Mark(V(-46f, 0f, -22f), 14f, 9f, Swatch.Asphalt);
            b.Mark(V(18f, 0f, -22f), 11f, 9f, Swatch.Asphalt);
        }

        static void Pad(PoiBuild b, Vector3 center, float size)
        {
            using (b.Group("Heliponto", PartRole.Ground))
            {
                Slab(b, center, new Vector2(size + 0.8f, size + 0.8f), Swatch.Hazard, Swatch.ConcreteDark, laid);
                Slab(b, center, new Vector2(size, size), Swatch.ConcreteDark, Swatch.ConcreteDark, laid + 0.012f);
                Floor(b, center, new Vector2(size + 0.8f, size + 0.8f), laid + 0.012f);
                float top = laid + 0.012f + painted;
                float reach = size * 0.36f;
                const int arcs = 24;
                for (int i = 0; i < arcs; i++)
                {
                    float a = i * 360f / arcs;
                    Line(b, center + PoiShapes.Yaw(a) * V(0f, 0f, reach), new Vector2(reach * 2f * Mathf.PI / arcs * 0.86f, 0.3f), a, Swatch.White, top);
                }
                float tall = reach * 0.95f;
                for (int side = -1; side <= 1; side += 2) Line(b, center + V(side * reach * 0.34f, 0f, 0f), new Vector2(0.42f, tall), 0f, Swatch.White, top);
                Line(b, center, new Vector2(reach * 0.68f, 0.42f), 0f, Swatch.White, top);
                for (int k = 0; k < 4; k++) Beacon(b, center + PoiShapes.Yaw(k * 90f + 45f) * V(0f, 0f, size * 0.5f * 1.36f), k % 2 == 0 ? Swatch.Red : Swatch.LeafLight);
            }
            b.Mark(center, size, size, Swatch.ConcreteDark);
        }

        static void Hangar(PoiBuild b, PoiGenerator owner, Vector3 center, float width, float depth, float height, Swatch shell, Swatch wall, string number)
        {
            const int parts = 12;
            const float thick = 0.18f;
            float ground = b.GroundAt(center.x, center.z);
            var f = new ItemFrame(b, V(center.x, ground, center.z), 180f);
            float half = width * 0.5f;
            const float knee = 1.5f;
            Swatch dark = PoiTones.Dark(shell);
            Vector3 Rim(int i, float inset)
            {
                float a = Mathf.PI * i / parts;
                return V(-Mathf.Cos(a) * (half - inset), knee + Mathf.Sin(a) * (height - knee - inset), 0f);
            }
            using (b.Group("Hangar", PartRole.Structure))
            {
                using (b.Role(PartRole.Floor)) f.Faces(V(0f, laid - 0.056f, 0f), V(width + 0.6f, 0.12f, depth + 0.6f), Swatch.Concrete, PoiBuild.faceAll & ~PoiBuild.faceBottom);
                Floor(b, center, new Vector2(width + 0.6f, depth + 0.6f), laid + 0.004f);
                for (int side = -1; side <= 1; side += 2)
                {
                    f.Box(V(side * (half + 0.02f), knee * 0.5f, 0f), V(0.34f, knee, depth), wall);
                    f.Solid(V(side * (half + 0.02f), knee * 0.5f, 0f), V(0.34f, knee, depth));
                }
                for (int i = 0; i < parts; i++)
                {
                    Vector3 from = Rim(i, 0f);
                    Vector3 to = Rim(i + 1, 0f);
                    Vector3 way = to - from;
                    float length = way.magnitude;
                    Quaternion lean = PoiShapes.Roll(Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg);
                    Vector3 middle = (from + to) * 0.5f;
                    f.Box(middle, lean, V(length + 0.07f, thick, depth), i % 2 == 0 ? shell : PoiTones.Light(shell));
                    f.Solid(middle, lean, V(length + 0.07f, thick, depth));
                    int ribs = Mathf.Max(3, Mathf.RoundToInt(depth / 4f));
                    Vector3 low = Rim(i, 0.2f);
                    Vector3 high = Rim(i + 1, 0.2f);
                    for (int k = 0; k <= ribs; k++)
                    {
                        float z = Mathf.Lerp(-depth * 0.5f + 0.12f, depth * 0.5f - 0.12f, k / (float)ribs);
                        f.Box((low + high) * 0.5f + V(0f, 0f, z), lean, V((high - low).magnitude + 0.05f, 0.22f, 0.16f), Swatch.MetalPlateDark);
                    }
                    f.Box(middle + V(0f, 0f, depth * 0.5f + 0.05f), lean, V(length + 0.09f, 0.4f, 0.18f), dark);
                }
                float backZ = -depth * 0.5f + 0.1f;
                var outline = new Vector3[parts + 3];
                outline[0] = f.At(V(half + 0.02f, 0f, backZ - 0.07f));
                outline[1] = f.At(V(-half - 0.02f, 0f, backZ - 0.07f));
                for (int i = 0; i <= parts; i++) outline[i + 2] = f.At(Rim(i, 0f) + V(0f, 0f, backZ - 0.07f));
                b.Extrude(outline, parts + 3, f.rotation * V(0f, 0f, 0.14f), PoiTones.Light(shell), shell, dark);
                int columns = Mathf.RoundToInt(width / 1.7f);
                for (int i = 1; i < columns; i++)
                {
                    float x = Mathf.Lerp(-half, half, i / (float)columns);
                    float share = Mathf.Clamp01(Mathf.Abs(x) / half);
                    float top = knee + Mathf.Sqrt(Mathf.Max(0f, 1f - share * share)) * (height - knee) * 0.97f - 0.12f;
                    f.Box(V(x, top * 0.5f, backZ + 0.1f), V(0.2f, top, 0.1f), Swatch.MetalPlateDark);
                    f.Box(V(x, top * 0.5f, backZ - 0.1f), V(0.2f, top, 0.1f), dark);
                }
                for (int i = 1; i <= 2; i++)
                {
                    float share = i * 0.36f;
                    f.Box(V(0f, knee + (height - knee) * share, backZ + 0.09f), V(half * 2f * Mathf.Sqrt(1f - share * share) - 0.3f, 0.16f, 0.08f), Swatch.MetalPlateDark);
                }
                for (int i = 0; i < 3; i++)
                {
                    float share = (i + 1f) / 3f;
                    float wide = half * Mathf.Sqrt(Mathf.Max(0.05f, 1f - share * share * 0.92f)) * 2f;
                    float tall = knee + (height - knee) * share;
                    f.Solid(V(0f, tall * 0.5f, backZ), V(wide, tall, 0.2f));
                }
                f.Solid(V(0f, knee * 0.5f, backZ), V(width, knee, 0.2f));
                for (int side = -1; side <= 1; side += 2)
                {
                    float leaf = width > 20f ? 1.2f : 0.95f;
                    float x = side * (half - leaf * 0.5f + 0.2f);
                    float share = Mathf.Clamp01((half - leaf) / half);
                    float top = knee + Mathf.Sqrt(Mathf.Max(0f, 1f - share * share)) * (height - knee) * 0.72f;
                    f.Box(V(x, top * 0.5f, depth * 0.5f + 0.24f), V(leaf, top, 0.16f), dark);
                    f.Solid(V(x, top * 0.5f, depth * 0.5f + 0.24f), V(leaf, top, 0.16f));
                    for (int k = 0; k < 4; k++) f.Box(V(x, 0.35f + k * 0.42f, depth * 0.5f + 0.335f), V(leaf * 0.94f, 0.2f, 0.03f), k % 2 == 0 ? Swatch.Hazard : Swatch.ClothBlack);
                }
                f.Lathe(V(0f, height - 0.72f, depth * 0.5f + 0.15f), PoiShapes.toFront, 18, stackalloc Spin[] { new Spin(0.72f, 0f, Swatch.MetalDark), new Spin(0.72f, 0.07f, Swatch.White), new Spin(0.6f, 0.08f, Swatch.White), new Spin(0.6f, 0.085f, Swatch.ClothNavy), new Spin(0f, 0.085f, Swatch.ClothNavy) });
                PoiLetters.Write(f, V(0f, height - 0.72f, depth * 0.5f + 0.245f), 0.11f, number, Swatch.White);
                for (int k = 0; k < 2; k++)
                {
                    float z = Mathf.Lerp(-depth * 0.26f, depth * 0.26f, k);
                    if (owner.lampPrefab != null) b.Place(owner.lampPrefab, f.At(V(0f, height - 0.62f, z)), 0f);
                    f.Box(V(0f, height - 0.42f, z), V(0.9f, 0.1f, 0.5f), Swatch.MetalDark);
                    f.Glow(V(0f, height - 0.49f, z), V(0.76f, 0.05f, 0.36f), Swatch.Flash);
                }
            }
            for (int side = -1; side <= 1; side += 2)
            {
                b.ObstacleLine(V(center.x + side * half, 0f, center.z - depth * 0.5f), V(center.x + side * half, 0f, center.z + depth * 0.5f), 0.6f);
                Vector3 shelf = V(center.x + side * (half - 1.5f), 0f, center.z + depth * 0.5f - 1.3f);
                b.Crate(b.OnGround(shelf.x, shelf.z) + Vector3.up * laid, 180f, true);
            }
            b.ObstacleLine(V(center.x - half, 0f, center.z + depth * 0.5f), V(center.x + half, 0f, center.z + depth * 0.5f), 0.6f);
            PoiProps.Barrels(b, V(center.x + half - 1.5f, 0f, center.z + 1.2f), 3);
            PoiProps.CrateStack(b, V(center.x - half + 1.5f, 0f, center.z + 1.6f), 90f, Swatch.ClothOlive, 2);
            b.Mark(center, width, depth, shell);
        }

        static void Tower(PoiBuild b, PoiGenerator owner, Vector3 center, Swatch wall, bool snow)
        {
            const float half = 2.3f;
            const float flight = 2.8f;
            const float deck = flight * 3f;
            float ground = b.GroundAt(center.x, center.z);
            Vector3 foot = V(center.x, ground, center.z);
            var f = new ItemFrame(b, foot, 0f);
            Swatch steel = Swatch.MetalPlateDark;
            using (b.Group("TorreDeControle", PartRole.Structure))
            {
                f.Block(V(0f, 0.15f, 0f), V(half * 2f + 0.5f, 0.5f, half * 2f + 0.5f), 0.05f, Swatch.ConcreteDark);
                f.Block(V(0f, deck * 0.5f, 0f), V(half * 2f, deck, half * 2f), 0.06f, wall);
                f.Solid(V(0f, deck * 0.5f, 0f), V(half * 2f, deck, half * 2f));
                for (int k = 0; k < 2; k++) f.Block(V(0f, 2.6f + k * 3f, 0f), V(half * 2f + 0.05f, 0.34f, half * 2f + 0.05f), 0.02f, k == 0 ? Swatch.ClothRed : Swatch.White);
                for (int side = 0; side < 4; side++)
                {
                    ItemFrame g = f.Sub(Vector3.zero, PoiShapes.Yaw(side * 90f));
                    for (int k = 0; k < 2; k++) g.Panel(V(0f, 3.9f + k * 2.4f, half + 0.02f), V(1.2f, 0.8f, 0.04f), 0.05f, 0.02f, Swatch.CharLens, steel);
                }
                PoiStructures.Stairs(b, foot + V(half + 0.72f, 0f, -half), 0f, 1.2f, flight, half * 2f, steel, true);
                PoiStructures.Stairs(b, foot + V(half, flight, half + 0.72f), -90f, 1.2f, flight, half * 2f, steel, true);
                PoiStructures.Stairs(b, foot + V(-half - 0.72f, flight * 2f, half), 180f, 1.2f, flight, half * 2f, steel, true);
                Landing(f, V(half + 0.72f, flight, half + 0.72f), steel, 1, 1);
                Landing(f, V(-half - 0.72f, flight * 2f, half + 0.72f), steel, -1, 1);
                Landing(f, V(-half - 0.72f, deck, -half - 0.72f), steel, -1, -1);
                Cab(b, owner, f, deck, wall, steel, snow);
            }
            b.Obstacle(center, 4.2f);
            b.Mark(center, 6f, 6f, wall);
        }

        static void Landing(ItemFrame f, Vector3 at, Swatch steel, int sx, int sz)
        {
            const float size = 1.44f;
            f.Block(at + V(0f, -0.05f, 0f), V(size, 0.1f, size), 0.01f, steel);
            f.Solid(at + V(0f, -0.05f, 0f), V(size, 0.1f, size));
            f.Block(V(at.x + sx * 0.6f, at.y * 0.5f - 0.05f, at.z + sz * 0.6f), V(0.14f, at.y, 0.14f), 0.02f, PoiTones.Dark(steel));
            f.Block(at + V(sx * (size * 0.5f - 0.03f), 0.95f, 0f), V(0.06f, 0.07f, size), 0.012f, steel);
            f.Block(at + V(0f, 0.95f, sz * (size * 0.5f - 0.03f)), V(size, 0.07f, 0.06f), 0.012f, steel);
            f.Solid(at + V(sx * (size * 0.5f - 0.03f), 0.5f, 0f), V(0.08f, 1f, size));
            f.Solid(at + V(0f, 0.5f, sz * (size * 0.5f - 0.03f)), V(size, 1f, 0.08f));
            for (int k = -1; k <= 1; k++)
            {
                f.Block(at + V(sx * (size * 0.5f - 0.03f), 0.46f, k * 0.66f), V(0.05f, 0.94f, 0.05f), 0.01f, PoiTones.Dark(steel));
                f.Block(at + V(k * 0.66f, 0.46f, sz * (size * 0.5f - 0.03f)), V(0.05f, 0.94f, 0.05f), 0.01f, PoiTones.Dark(steel));
            }
        }

        static void Cab(PoiBuild b, PoiGenerator owner, ItemFrame f, float deck, Swatch wall, Swatch steel, bool snow)
        {
            const float left = -2.3f;
            const float right = 3.9f;
            const float back = -3.9f;
            const float front = 3.9f;
            const float sill = 1f;
            const float tall = 2.7f;
            float midX = (left + right) * 0.5f;
            float midZ = (back + front) * 0.5f;
            float wide = right - left;
            float deep = front - back;
            using (b.Role(PartRole.Floor))
            {
                f.Block(V(midX, deck - 0.11f, midZ), V(wide + 0.3f, 0.22f, deep + 0.3f), 0.04f, Swatch.ConcreteDark);
                f.Solid(V(midX, deck - 0.11f, midZ), V(wide + 0.3f, 0.22f, deep + 0.3f));
            }
            f.Block(V(midX, deck + tall + 0.14f, midZ), V(wide + 0.9f, 0.28f, deep + 0.9f), 0.06f, snow ? Swatch.Snow : Swatch.ConcreteDark);
            f.Solid(V(midX, deck + tall + 0.14f, midZ), V(wide + 0.9f, 0.28f, deep + 0.9f));
            void Wall(Vector3 from, Vector3 to)
            {
                Vector3 way = to - from;
                float length = way.magnitude;
                Vector3 middle = (from + to) * 0.5f;
                bool along = Mathf.Abs(way.x) > Mathf.Abs(way.z);
                Vector3 size = along ? V(length, sill, 0.16f) : V(0.16f, sill, length);
                f.Block(middle + V(0f, deck + sill * 0.5f, 0f), size, 0.02f, wall);
                Vector3 full = along ? V(length, tall, 0.14f) : V(0.14f, tall, length);
                f.Solid(middle + V(0f, deck + tall * 0.5f, 0f), full);
                Vector3 band = along ? V(length, 0.14f, 0.18f) : V(0.18f, 0.14f, length);
                f.Block(middle + V(0f, deck + tall - 0.07f, 0f), band, 0.02f, steel);
                int panes = Mathf.Max(1, Mathf.RoundToInt(length / 1.6f));
                for (int i = 0; i <= panes; i++) f.Block(Vector3.Lerp(from, to, i / (float)panes) + V(0f, deck + (sill + tall) * 0.5f, 0f), V(0.12f, tall - sill, 0.12f), 0.02f, steel);
                Quaternion face = f.rotation * (along ? Quaternion.identity : PoiShapes.Yaw(90f));
                for (int flip = 0; flip < 2; flip++) b.Glass(f.At(middle + V(0f, deck + (sill + tall) * 0.5f, 0f)), face * PoiShapes.Yaw(flip * 180f), V(length, tall - sill, 0.02f), Swatch.Glass);
            }
            Wall(V(right, 0f, back), V(right, 0f, front));
            Wall(V(left, 0f, front), V(right, 0f, front));
            Wall(V(left, 0f, back), V(right, 0f, back));
            Wall(V(left, 0f, -2.2f), V(left, 0f, front));
            f.Block(V(left, deck + tall - 0.2f, (back - 2.2f) * 0.5f), V(0.18f, 0.4f, back + 2.2f > 0f ? 0.1f : -(back + 2.2f)), 0.02f, steel);
            f.Block(V(right - 0.5f, deck + 0.42f, 0f), V(0.7f, 0.84f, 5.4f), 0.03f, Swatch.MetalPlateDark);
            f.Solid(V(right - 0.5f, deck + 0.42f, 0f), V(0.7f, 0.84f, 5.4f));
            for (int i = 0; i < 4; i++)
            {
                Vector3 spot = V(right - 0.5f, deck + 1.02f, -2f + i * 1.34f);
                f.Block(spot, PoiShapes.Roll(14f), V(0.08f, 0.36f, 0.56f), 0.02f, Swatch.ClothBlack);
                f.Glow(spot + V(-0.05f, 0f, 0f), V(0.02f, 0.26f, 0.44f), i % 2 == 0 ? Swatch.LeafLight : Swatch.Electric);
            }
            for (int i = 0; i < 2; i++)
            {
                Vector3 chair = V(right - 1.5f, deck, -1.4f + i * 2.7f);
                f.Lathe(chair, 8, stackalloc Spin[] { new Spin(0.26f, 0f, Swatch.MetalDark), new Spin(0.24f, 0.05f, Swatch.MetalDark), new Spin(0.04f, 0.08f, Swatch.MetalLight), new Spin(0.04f, 0.42f, Swatch.MetalLight), new Spin(0f, 0.43f, Swatch.MetalLight) });
                f.Cushion(chair + V(0f, 0.48f, 0f), V(0.48f, 0.1f, 0.48f), 0.04f, Swatch.ClothNavy);
                f.Cushion(chair + V(-0.23f, 0.78f, 0f), V(0.09f, 0.5f, 0.44f), 0.04f, Swatch.ClothNavy);
            }
            b.Crate(f.At(V(1.2f, deck + 0.01f, front - 0.7f)), 180f, true);
            b.Crate(f.At(V(1.4f, deck + 0.01f, back + 0.7f)), 0f, true);
            if (owner.lampPrefab != null) b.Place(owner.lampPrefab, f.At(V(midX, deck + tall - 0.15f, midZ)), 0f);
            f.Glow(V(midX, deck + tall - 0.03f, midZ), V(0.6f, 0.05f, 0.6f), Swatch.Flash);
            f.Pipe(0.05f, 6, Swatch.MetalLight, true, stackalloc Vector3[] { V(midX, deck + tall + 0.2f, midZ), V(midX, deck + tall + 3.2f, midZ) });
            f.Glow(V(midX, deck + tall + 3.28f, midZ), V(0.22f, 0.22f, 0.22f), Swatch.Red);
            f.Lathe(V(midX + 1.6f, deck + tall + 0.28f, midZ - 1.6f), 14, stackalloc Spin[] { new Spin(0.12f, 0f, Swatch.MetalDark), new Spin(0.1f, 0.6f, Swatch.MetalDark), new Spin(0.72f, 0.72f, Swatch.White), new Spin(0.78f, 0.98f, Swatch.White), new Spin(0.5f, 1.2f, Swatch.White), new Spin(0f, 1.3f, Swatch.White) });
        }

        static IEnumerator<LoadPause> Barracks(PoiBuild b, PoiSite site, bool desert, bool tundra)
        {
            var spec = new BuildingSpec { kind = BuildingKind.Barracks, width = 12f, depth = 6.8f, crates = 2, military = true };
            spec.style = PoiStyles.Civic(b, desert ? Swatch.Sandstone : tundra ? Swatch.TimberRed : Swatch.MetalPlate, Swatch.White, desert ? Swatch.SandstoneDark : Swatch.MetalPlateDark);
            spec.style.finish = desert ? WallFinish.Adobe : tundra ? WallFinish.Siding : WallFinish.Metal;
            spec.style.roofKind = desert ? RoofKind.Flat : RoofKind.Gable;
            spec.style.pitch = 24f;
            spec.style.snow = tundra;
            spec.style.floor = Swatch.PlankDark;
            spec.style.floorAlt = Swatch.WoodDark;
            yield return LoadPause.Run(PoiLayouts.PlaceSteps(b, site, V(51f, 0f, 26f), 180f, spec, new BuildingResult()));
        }

        static void Planes(PoiBuild b)
        {
            Swatch jet = b.biome == Biome.Desert ? Swatch.ClothKhaki : b.biome == Biome.Tundra ? Swatch.ClothWhite : Swatch.MetalPlate;
            PoiVehicles.Aircraft(b, "b2", b.OnGround(-44f, 21f) + Vector3.up * laid, 180f, Swatch.LeadGray);
            PoiVehicles.Aircraft(b, "f16", b.OnGround(-20f, 20.4f) + Vector3.up * laid, 180f, jet);
            PoiVehicles.Aircraft(b, "f18", b.OnGround(14.5f, 20.2f) + Vector3.up * laid, 180f, jet == Swatch.MetalPlate ? Swatch.RockLight : jet);
            PoiVehicles.Aircraft(b, "heli_militar", b.OnGround(44f, 1.6f) + Vector3.up * (laid + 0.02f), 180f, b.biome == Biome.Desert ? Swatch.ClothKhaki : b.biome == Biome.Tundra ? Swatch.ClothWhite : Swatch.ClothOlive);
            PoiVehicles.Aircraft(b, "heli_carga", b.OnGround(61f, 1.4f) + Vector3.up * (laid + 0.02f), 180f, b.biome == Biome.Desert ? Swatch.ClothYellow : b.biome == Biome.Tundra ? Swatch.ClothRed : Swatch.ClothOrange);
        }

        static void Fuel(PoiBuild b, Swatch cloth)
        {
            for (int k = 0; k < 2; k++) PoiStructures.Pump(b, b.OnGround(29.6f, 5f + k * 2.6f), 90f);
            b.Reserve(V(29.6f, 0f, 6.3f), new Vector2(0.8f, 2.4f), 0f);
            Vector3 tank = V(37f, 0f, 12.6f);
            if (b.TryReserve(tank, new Vector2(2.1f, 0.9f), 0f, 0.3f)) PoiStructures.FuelTank(b, tank, 90f, cloth);
        }

        static void Yard(PoiBuild b, PoiSite site, PoiGenerator owner, Swatch wall, Swatch cloth, bool desert, bool tundra)
        {
            Windsock(b, V(-14f, 0f, -22.4f));
            Vector3 truck = V(39f, 0f, 33f);
            if (b.TryReserve(truck, new Vector2(1.3f, 3.4f), 90f, 0.3f)) PoiVehicles.Truck(b, truck, 90f, cloth, true);
            string[] heavy = { "tanque", "apc", "caminhao_misseis" };
            PoiVehicles.Aircraft(b, heavy[Mathf.Abs(site.seed) % heavy.Length], b.OnGround(68f, 20f), 180f, cloth);
            b.Reserve(V(68f, 0f, 20f), new Vector2(2.6f, 5f), 0f);
            Vector3 dish = V(-68f, 0f, 14f);
            if (b.TryReserve(dish, new Vector2(2.2f, 2.2f), 0f, 0.2f)) PoiStructures.RadarDish(b, dish, 120f);
            Vector3 generator = V(24.6f, 0f, 30f);
            if (b.TryReserve(generator, new Vector2(1.2f, 0.8f), 0f, 0.3f)) PoiStructures.Generator(b, generator, 0f);
            PoiProps.Flag(b, V(6.4f, 0f, 33f), 9f, desert ? Swatch.ClothGreen : tundra ? Swatch.ClothRed : Swatch.ClothBlue);
            for (int side = -1; side <= 1; side += 2) PoiProps.Sandbags(b, V(side * 7.4f, 0f, 38f), V(side * 7.4f, 0f, 34f), 3, cloth);
            PoiProps.Sandbags(b, V(25f, 0f, -14f), V(25f, 0f, -10f), 3, cloth);
            PoiProps.Sandbags(b, V(-60f, 0f, -14f), V(-60f, 0f, -9f), 3, cloth);
            Vector3 tent = V(-8.4f, 0f, 28f);
            if (b.TryReserve(tent, new Vector2(2.3f, 3f), 0f, 0.2f)) PoiProps.BigTent(b, tent, 0f, cloth);
            float[] lamps = { -60.5f, -28.4f, -6.4f, 5.6f, 24.6f };
            for (int i = 0; i < lamps.Length; i++) PoiProps.LampPost(b, V(lamps[i], 0f, i == 2 || i == 3 ? 15.5f : 13.8f), 180f, owner.lampPrefab);
            PoiProps.LampPost(b, V(52.4f, 0f, 8.6f), 180f, owner.lampPrefab);
            b.Crate(b.OnGround(-9.6f, 27f), 90f, true);
            b.Crate(b.OnGround(36.4f, 7.4f), 270f, true);
        }

        static void Windsock(PoiBuild b, Vector3 at)
        {
            Vector3 foot = b.OnGround(at.x, at.z);
            var f = new ItemFrame(b, foot, 38f);
            using (b.Group("Biruta", PartRole.Prop))
            {
                f.Lathe(V(0f, -0.1f, 0f), 8, stackalloc Spin[] { new Spin(0.4f, 0f, Swatch.ConcreteDark), new Spin(0.38f, 0.22f, Swatch.ConcreteDark), new Spin(0.08f, 0.24f, Swatch.White), new Spin(0.06f, 5.4f, Swatch.White), new Spin(0f, 5.5f, Swatch.Red) });
                Quaternion lean = PoiShapes.Pitch(98f);
                f.Lathe(V(0f, 5.1f, 0.12f), lean, 10, stackalloc Spin[] { new Spin(0.42f, 0f, Swatch.ClothOrange), new Spin(0.38f, 0.5f, Swatch.ClothOrange), new Spin(0.38f, 0.5f, Swatch.White), new Spin(0.33f, 1f, Swatch.White), new Spin(0.33f, 1f, Swatch.ClothOrange), new Spin(0.28f, 1.5f, Swatch.ClothOrange), new Spin(0.28f, 1.5f, Swatch.White), new Spin(0.23f, 2f, Swatch.White), new Spin(0.23f, 2f, Swatch.ClothOrange), new Spin(0.18f, 2.5f, Swatch.ClothOrange), new Spin(0f, 2.45f, Swatch.TimberRed) });
                f.Solid(V(0f, 2.6f, 0f), V(0.2f, 5.2f, 0.2f));
            }
            b.Obstacle(foot, 0.5f);
        }

        static void Perimeter(PoiBuild b, PoiGenerator owner, Swatch wall, bool desert)
        {
            const float line = 42f;
            Swatch post = desert ? Swatch.WoodDark : Swatch.MetalPlateDark;
            PoiProps.Fence(b, V(-66f, 0f, line), V(-6.4f, 0f, line), FenceKind.Wire, post);
            PoiProps.Fence(b, V(6.4f, 0f, line), V(66f, 0f, line), FenceKind.Wire, post);
            PoiProps.Fence(b, V(-66f, 0f, line), V(-77f, 0f, 6f), FenceKind.Wire, post);
            PoiProps.Fence(b, V(66f, 0f, line), V(77f, 0f, 6f), FenceKind.Wire, post);
            PoiStructures.GuardBooth(b, V(7f, 0f, line + 3.4f), 180f, desert ? Swatch.Sandstone : Swatch.Concrete, Swatch.MetalPlateDark);
            b.Reserve(V(7f, 0f, line + 3.4f), new Vector2(1.3f, 1.3f), 0f);
            RoadDressing.RaisedGate(b, V(-3.5f, 0f, line + 4.4f), 0f, 5.6f);
            var f = new ItemFrame(b, b.OnGround(-10.6f, line + 1f), 0f);
            using (b.Group("Placa", PartRole.Prop))
            {
                for (int side = -1; side <= 1; side += 2) f.Block(V(side * 2.3f, 1.1f, 0f), V(0.14f, 2.3f, 0.14f), 0.02f, Swatch.MetalDark);
                f.Block(V(0f, 1.75f, 0.02f), V(5f, 1f, 0.1f), 0.03f, Swatch.ClothNavy);
                PoiLetters.Write(f, V(0f, 1.75f, 0.078f), 0.075f, "AERÓDROMO", Swatch.White);
                f.Solid(V(0f, 1.2f, 0f), V(4.8f, 2.2f, 0.2f));
            }
        }
    }
}
