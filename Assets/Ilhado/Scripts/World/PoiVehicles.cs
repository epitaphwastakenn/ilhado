using UnityEngine;

namespace Ilhado
{
    public static partial class PoiVehicles
    {
        const Swatch pane = Swatch.RoofSlateDark;
        const Swatch glint = Swatch.RoofSlate;

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        static Quaternion Pose(PoiBuild b, Vector3 position, float yaw, float halfWidth, float halfLength, out float baseY)
        {
            Quaternion heading = Quaternion.Euler(0f, yaw, 0f);
            Vector3 fl = position + heading * new Vector3(-halfWidth, 0f, halfLength);
            Vector3 fr = position + heading * new Vector3(halfWidth, 0f, halfLength);
            Vector3 bl = position + heading * new Vector3(-halfWidth, 0f, -halfLength);
            Vector3 br = position + heading * new Vector3(halfWidth, 0f, -halfLength);
            float hfl = b.GroundAt(fl.x, fl.z);
            float hfr = b.GroundAt(fr.x, fr.z);
            float hbl = b.GroundAt(bl.x, bl.z);
            float hbr = b.GroundAt(br.x, br.z);
            float front = (hfl + hfr) * 0.5f;
            float back = (hbl + hbr) * 0.5f;
            float left = (hfl + hbl) * 0.5f;
            float right = (hfr + hbr) * 0.5f;
            float pitch = -Mathf.Atan2(front - back, halfLength * 2f) * Mathf.Rad2Deg;
            float roll = Mathf.Atan2(left - right, halfWidth * 2f) * Mathf.Rad2Deg;
            baseY = (hfl + hfr + hbl + hbr) * 0.25f - 0.03f;
            return heading * Quaternion.Euler(Mathf.Clamp(pitch, -12f, 12f), 0f, Mathf.Clamp(roll, -10f, 10f));
        }

        static void Wheel(
            ItemFrame f,
            Vector3 center,
            int side,
            float radius,
            float width,
            Swatch rim,
            Swatch cap,
            int holes)
        {
            Quaternion turn = PoiShapes.Yaw(side * 90f) * PoiShapes.toFront;
            Vector3 foot = center - V(side * width * 0.5f, 0f, 0f);
            using (f.Sub(center).Piece(Swatch.Rubber))
            {
                f.Lathe(foot, turn, 14, stackalloc Spin[]
                {
                    new Spin(0f, 0.02f, Swatch.MetalDark),
                    new Spin(radius * 0.6f, 0.02f, Swatch.MetalDark),
                    new Spin(radius * 0.64f, 0f, Swatch.Rubber),
                    new Spin(radius * 0.9f, 0f, Swatch.Rubber),
                    new Spin(radius, width * 0.16f, Swatch.Rubber),
                    new Spin(radius, width * 0.84f, Swatch.ClothBlack),
                    new Spin(radius * 0.9f, width, Swatch.Rubber),
                    new Spin(radius * 0.66f, width, Swatch.ClothBlack),
                    new Spin(radius * 0.62f, width * 0.94f, rim),
                    new Spin(radius * 0.54f, width * 0.78f, PoiTones.Dark(rim)),
                    new Spin(radius * 0.32f, width * 0.92f, rim),
                    new Spin(radius * 0.2f, width * 0.98f, cap),
                    new Spin(0f, width * 1.0f, cap)
                });
                for (int i = 0; i < holes; i++)
                {
                    Quaternion spin = turn * PoiShapes.Yaw(i * 360f / holes);
                    f.Card(foot + spin * V(0f, width * 0.885f, radius * 0.43f), spin * PoiShapes.toBack, radius * 0.13f, radius * 0.13f, Swatch.Black);
                }
            }
        }

        static void Pane(
            ItemFrame f,
            Vector3 a,
            Vector3 b,
            Vector3 c,
            Vector3 d,
            Vector4 area,
            float lift,
            Swatch swatch)
        {
            Vector3 At(float u, float v) => Vector3.Lerp(Vector3.Lerp(a, b, u), Vector3.Lerp(d, c, u), v);
            Vector3 normal = Vector3.Cross(d - a, b - a).normalized;
            Vector3 up = normal * lift;
            f.b.kit.QuadFacing(f.At(At(area.x, area.y) + up), f.At(At(area.z, area.y) + up), f.At(At(area.z, area.w) + up), f.At(At(area.x, area.w) + up), f.rotation * normal, swatch);
        }

        static void Window(
            ItemFrame f,
            Vector3 a,
            Vector3 b,
            Vector3 c,
            Vector3 d,
            Vector4 area,
            bool broken)
        {
            Vector2 rim = new Vector2(0.035f / Mathf.Max(0.2f, (b - a).magnitude), 0.035f / Mathf.Max(0.2f, (d - a).magnitude));
            Pane(f, a, b, c, d, new Vector4(area.x - rim.x, area.y - rim.y, area.z + rim.x, area.w + rim.y), 0.005f, Swatch.Rubber);
            Pane(f, a, b, c, d, area, 0.01f, broken ? Swatch.Black : pane);
            Vector3 At(float u, float v) => Vector3.Lerp(Vector3.Lerp(a, b, Mathf.Lerp(area.x, area.z, u)), Vector3.Lerp(d, c, Mathf.Lerp(area.x, area.z, u)), Mathf.Lerp(area.y, area.w, v));
            Vector3 normal = Vector3.Cross(d - a, b - a).normalized;
            Vector3 up = normal * 0.0145f;
            if (broken)
            {
                f.b.kit.TriangleFacing(f.At(At(0f, 0f) + up), f.At(At(0.3f, 0f) + up), f.At(At(0f, 0.5f) + up), f.rotation * normal, glint);
                f.b.kit.TriangleFacing(f.At(At(1f, 1f) + up), f.At(At(0.62f, 1f) + up), f.At(At(1f, 0.6f) + up), f.rotation * normal, glint);
                f.b.kit.TriangleFacing(f.At(At(0.5f, 0f) + up), f.At(At(0.74f, 0f) + up), f.At(At(0.6f, 0.26f) + up), f.rotation * normal, glint);
                return;
            }
            f.b.kit.QuadFacing(f.At(At(0.12f, 0.08f) + up), f.At(At(0.3f, 0.08f) + up), f.At(At(0.52f, 0.92f) + up), f.At(At(0.34f, 0.92f) + up), f.rotation * normal, glint);
            f.b.kit.QuadFacing(f.At(At(0.37f, 0.08f) + up), f.At(At(0.43f, 0.08f) + up), f.At(At(0.65f, 0.92f) + up), f.At(At(0.59f, 0.92f) + up), f.rotation * normal, glint);
        }

        static void Lamp(ItemFrame f, Vector3 center, float radius, Swatch lens, bool back)
        {
            f.Lathe(center, back ? PoiShapes.Yaw(180f) * PoiShapes.toFront : PoiShapes.toFront, 9, stackalloc Spin[] { new Spin(radius, 0f, Swatch.MetalPlateDark), new Spin(radius, 0.022f, Swatch.RockLight), new Spin(radius * 0.84f, 0.026f, Swatch.RockLight), new Spin(radius * 0.8f, 0.012f, lens), new Spin(radius * 0.4f, 0.03f, PoiTones.Light(lens)), new Spin(0f, 0.034f, PoiTones.Light(lens)) });
        }

        static bool Drivable(PoiBuild b, string kind, Vector3 origin, Quaternion turn, Swatch paint, int seed)
        {
            if (PoiBuild.recordAll || b.owner == null || b.poiIndex < 0) return false;
            Vector3 world = b.World(origin);
            string key = kind + ":" + Mathf.RoundToInt(world.x * 10f) + ":" + Mathf.RoundToInt(world.z * 10f);
            b.owner.AddVehicleSpot(new VehicleSpot { kind = kind, key = key, position = world, rotation = b.rotation * turn, paint = paint, seed = seed, poi = b.poiIndex });
            return true;
        }

        public static bool Pad(PoiBuild b, Vector3 origin, float yaw) => Drivable(b, "helicoptero", origin + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, 0f, 0.9f), Quaternion.Euler(0f, yaw, 0f), b.biome == Biome.Desert ? Swatch.ClothOlive : b.biome == Biome.Tundra ? Swatch.ClothBlue : Swatch.ClothRed, PoiGoods.Seed(b, origin));

        public static void Car(PoiBuild b, Vector3 position, float yaw, Swatch paint, bool wreck)
        {
            Quaternion r = Pose(b, position, yaw, 0.8f, 1.35f, out float baseY);
            Vector3 o = new Vector3(position.x, baseY, position.z);
            int seed = PoiGoods.Seed(b, position);
            if (!wreck && Drivable(b, "carro", o, r, paint, seed))
            {
                b.Obstacle(position + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, 0f, 1.2f), 1.1f);
                b.Obstacle(position + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, 0f, -1.2f), 1.1f);
                return;
            }
            Swatch body = wreck ? Swatch.Rust : paint;
            Swatch dark = wreck ? Swatch.DesertVarnish : PoiTones.Dark(paint);
            Swatch light = wreck ? Swatch.Clay : PoiTones.Light(paint);
            float wheel = wreck ? 0.27f : 0.34f;
            float lift = wheel;
            float y0 = lift + 0.58f;
            var f = new ItemFrame(b, o, r);
            using (b.Group("Carro", PartRole.Prop))
            {
                bool lame = wreck && PoiGoods.Pick(seed, 1) < 0.6f;
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        if (lame && sx > 0 && sz > 0)
                        {
                            f.Block(V(0.72f, 0.13f, 1.32f), V(0.3f, 0.28f, 0.34f), 0.02f, Swatch.ConcreteDark);
                            continue;
                        }
                        Wheel(f, V(sx * 0.8f, lift, sz * 1.32f), sx, wheel, 0.24f, wreck ? Swatch.Rust : Swatch.MetalLight, wreck ? Swatch.DesertVarnish : Swatch.RockLight, 5);
                    }
                }
                ItemFrame g = f.Sub(V(0f, lift - 0.34f, 0f));
                using (g.Piece(body)) CarBody(g, body, dark, light, paint, wreck, seed);
                b.CollideRotated(o + r * new Vector3(0f, lift + 0.5f, 0f), r, new Vector3(1.78f, 1.0f, 4.2f));
                b.CollideRotated(o + r * new Vector3(0f, y0 + 0.25f, -0.15f), r, new Vector3(1.44f, 0.5f, 2.0f));
            }
            b.Obstacle(position + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, 0f, 1.2f), 1.1f);
            b.Obstacle(position + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, 0f, -1.2f), 1.1f);
        }

        static void CarBody(
            ItemFrame g,
            Swatch body,
            Swatch dark,
            Swatch light,
            Swatch paint,
            bool wreck,
            int seed)
        {
            g.Box(V(0f, 0.53f, 0f), V(1.46f, 0.4f, 3.7f), Swatch.Black);
            g.Shape(V(0f, 0f, 0f), PoiShapes.Yaw(-90f), 1.74f, 0.055f, dark, light, body, stackalloc Vector2[]
            {
                new Vector2(-2.02f, 0.4f), new Vector2(-1.76f, 0.36f), new Vector2(-1.7f, 0.54f), new Vector2(-1.55f, 0.7f), new Vector2(-1.32f, 0.77f),
                new Vector2(-1.09f, 0.7f), new Vector2(-0.94f, 0.54f), new Vector2(-0.88f, 0.33f), new Vector2(0.88f, 0.33f), new Vector2(0.94f, 0.54f),
                new Vector2(1.09f, 0.7f), new Vector2(1.32f, 0.77f), new Vector2(1.55f, 0.7f), new Vector2(1.7f, 0.54f), new Vector2(1.76f, 0.36f),
                new Vector2(2.02f, 0.4f), new Vector2(2.08f, 0.62f), new Vector2(2.02f, 0.82f), new Vector2(1.84f, 0.88f), new Vector2(1.02f, 0.95f),
                new Vector2(-1.3f, 0.95f), new Vector2(-1.94f, 0.91f), new Vector2(-2.06f, 0.8f), new Vector2(-2.07f, 0.6f)
            });
            float roll = PoiGoods.Pick(seed, 7);
            g.Loft(V(0f, 0.93f, 0f), Quaternion.identity, body, body, PoiShapes.capHigh, stackalloc Hoop[]
            {
                new Hoop(0f, 0.76f, 1.16f, 0.03f, body, body, 0f, -0.12f),
                new Hoop(0.44f, 0.63f, 0.62f, 0.03f, body, light, 0f, -0.27f),
                new Hoop(0.52f, 0.62f, 0.62f, 0.05f, body, light, 0f, -0.27f),
                new Hoop(0.56f, 0.54f, 0.54f, 0.05f, light, light, 0f, -0.27f)
            });
            Vector3 fl = V(-0.73f, 0.93f, 1.04f), fr = V(0.73f, 0.93f, 1.04f), tl = V(-0.6f, 1.37f, 0.35f), tr = V(0.6f, 1.37f, 0.35f);
            Vector3 rl = V(-0.73f, 0.93f, -1.28f), rr = V(0.73f, 0.93f, -1.28f), ul = V(-0.6f, 1.37f, -0.89f), ur = V(0.6f, 1.37f, -0.89f);
            Window(g, fr, fl, tl, tr, new Vector4(0.06f, 0.14f, 0.94f, 0.92f), wreck);
            Window(g, rl, rr, ur, ul, new Vector4(0.08f, 0.2f, 0.92f, 0.88f), wreck);
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 a = V(side * 0.76f, 0.93f, side > 0 ? -1.25f : 1.01f);
                Vector3 c = V(side * 0.76f, 0.93f, side > 0 ? 1.01f : -1.25f);
                Vector3 d = V(side * 0.63f, 1.37f, side > 0 ? 0.32f : -0.86f);
                Vector3 e = V(side * 0.63f, 1.37f, side > 0 ? -0.86f : 0.32f);
                Window(g, a, c, d, e, side > 0 ? new Vector4(0.08f, 0.12f, 0.46f, 0.9f) : new Vector4(0.54f, 0.12f, 0.92f, 0.9f), wreck);
                Window(g, a, c, d, e, side > 0 ? new Vector4(0.52f, 0.12f, 0.92f, 0.9f) : new Vector4(0.08f, 0.12f, 0.48f, 0.9f), wreck && side > 0);
                float x = side * 0.8715f;
                Quaternion face = PoiShapes.Yaw(side * 90f);
                if (wreck)
                {
                    g.Card(V(x + side * 0.003f, 0.66f, 0.24f), face, 0.76f, 0.42f, paint);
                    g.Card(V(x + side * 0.0055f, 0.56f, 0.46f), face * PoiShapes.Roll(24f), 0.2f, 0.12f, Swatch.DesertVarnish);
                    g.Card(V(x + side * 0.003f, 0.8f, -1.62f), face, 0.4f, 0.12f, paint);
                }
                else
                {
                    g.Box(V(x, 0.62f, 0f), V(0.03f, 0.05f, 1.66f), Swatch.Rubber);
                    g.Card(V(x + side * 0.003f, 0.905f, -0.2f), face, 2.9f, 0.018f, Swatch.RockLight);
                }
                g.Box(V(x, 0.64f, 0.66f), V(0.006f, 0.52f, 0.014f), dark);
                g.Box(V(x, 0.64f, -0.18f), V(0.006f, 0.52f, 0.014f), dark);
                g.Box(V(x, 0.7f, -0.86f), V(0.006f, 0.38f, 0.014f), dark);
                g.Box(V(x, 0.39f, 0f), V(0.03f, 0.08f, 1.72f), Swatch.ClothBlack);
                g.Block(V(x + side * 0.008f, 0.8f, -0.06f), V(0.03f, 0.03f, 0.13f), 0.008f, wreck ? Swatch.DesertVarnish : Swatch.RockLight);
                g.Block(V(x + side * 0.008f, 0.8f, -0.74f), V(0.03f, 0.03f, 0.13f), 0.008f, wreck ? Swatch.DesertVarnish : Swatch.RockLight);
                if (!wreck || side < 0)
                {
                    g.Leg(V(side * 0.78f, 0.97f, 0.8f), V(side * 0.88f, 1.02f, 0.78f), 0.03f, 0.03f, Swatch.ClothBlack);
                    g.Block(V(side * 0.93f, 1.05f, 0.77f), V(0.16f, 0.11f, 0.07f), 0.02f, body);
                    g.Card(V(side * 0.93f, 1.05f, 0.7315f), PoiShapes.Yaw(180f), 0.12f, 0.075f, glint);
                }
                Swatch lens = wreck && side > 0 ? Swatch.Black : Swatch.PlasterCream;
                Lamp(g, V(side * 0.63f, 0.71f, 2.05f), 0.105f, lens, false);
                g.Block(V(side * 0.8f, 0.71f, 2.045f), V(0.09f, 0.13f, 0.05f), 0.01f, Swatch.ClothOrange);
                g.Block(V(side * 0.66f, 0.74f, -2.06f), V(0.32f, 0.14f, 0.05f), 0.014f, wreck && side < 0 ? Swatch.ClothBlack : Swatch.Red);
                g.Box(V(side * 0.54f, 0.74f, -2.084f), V(0.07f, 0.1f, 0.012f), Swatch.White);
                g.Block(V(side * 0.86f, 0.496f, 2.0f), V(0.1f, 0.15f, 0.3f), 0.03f, wreck ? Swatch.DesertVarnish : Swatch.MetalPlateDark);
                g.Block(V(side * 0.86f, 0.496f, -2.0f), V(0.1f, 0.15f, 0.3f), 0.03f, wreck ? Swatch.DesertVarnish : Swatch.MetalPlateDark);
            }
            Swatch chrome = wreck ? Swatch.DesertVarnish : Swatch.MetalPlate;
            g.Block(V(0f, 0.5f, 2.12f), wreck ? PoiShapes.Roll(-3f) : Quaternion.identity, V(1.78f, 0.15f, 0.13f), 0.035f, chrome);
            g.Block(V(0f, 0.5f, -2.12f), V(1.78f, 0.15f, 0.13f), 0.035f, chrome);
            g.Louvres(V(0f, 0.71f, 2.062f), Quaternion.identity, new Vector2(0.94f, 0.17f), 4, 0.03f, wreck ? Swatch.DesertVarnish : Swatch.MetalPlateDark, Swatch.Black);
            g.Block(V(0f, 0.71f, 2.09f), V(0.1f, 0.1f, 0.03f), 0.02f, wreck ? Swatch.Rust : Swatch.RockLight);
            for (int end = -1; end <= 1; end += 2)
            {
                Quaternion face = PoiShapes.Yaw(end > 0 ? 0f : 180f);
                g.Block(V(0f, end > 0 ? 0.5f : 0.68f, end * (end > 0 ? 2.19f : 2.075f)), face, V(0.42f, 0.12f, 0.02f), 0.006f, Swatch.White);
                for (int i = 0; i < 5; i++) g.Card(V(end * (-0.13f + i * 0.065f), end > 0 ? 0.5f : 0.68f, end * (end > 0 ? 2.2045f : 2.0895f)), face, i == 2 ? 0.012f : 0.036f, i == 2 ? 0.012f : 0.065f, Swatch.ClothNavy);
            }
            g.Pipe(0.03f, 6, Swatch.MetalPlateDark, true, stackalloc Vector3[] { V(0.5f, 0.36f, -1.7f), V(0.5f, 0.34f, -2.22f) });
            g.Box(V(0f, 0.957f, 1.42f), PoiShapes.Pitch(4.7f), V(0.012f, 0.01f, 0.8f), dark);
            for (int side = -1; side <= 1; side += 2) g.Box(V(side * 0.56f, 0.932f, 1.42f), PoiShapes.Pitch(4.7f), V(0.012f, 0.022f, 0.8f), dark);
            if (wreck)
            {
                ItemFrame hood = g.Sub(V(0f, 0.97f, 1.02f), PoiShapes.Pitch(-34f));
                hood.Block(V(0f, 0.03f, 0.42f), V(1.1f, 0.04f, 0.84f), 0.012f, paint);
                hood.Card(V(0.2f, 0.054f, 0.5f), PoiShapes.toBack * PoiShapes.Roll(20f), 0.4f, 0.3f, Swatch.DesertVarnish);
                g.Block(V(0f, 0.93f, 1.42f), V(0.96f, 0.05f, 0.72f), 0.01f, Swatch.Black);
                g.Block(V(0.05f, 0.98f, 1.4f), V(0.44f, 0.16f, 0.4f), 0.03f, Swatch.MetalDark);
                g.Drum(V(-0.1f, 1.05f, 1.42f), 0.1f, 0.06f, 8, 0.01f, Swatch.MetalPlateDark);
                g.Leg(V(0.44f, 0.94f, 1.6f), V(0.42f, 1.32f, 1.46f), 0.02f, 0.02f, Swatch.MetalDark);
                Swatch growth = g.b.biome == Biome.Tundra ? Swatch.Snow : g.b.biome == Biome.Desert ? Swatch.DesertSand : Swatch.MossGreen;
                for (int i = 0; i < 5; i++) g.Lump(V((PoiGoods.Pick(seed, 30 + i) - 0.5f) * 1.0f, i < 3 ? 1.485f : 0.95f, i < 3 ? -0.27f + (PoiGoods.Pick(seed, 40 + i) - 0.5f) * 0.9f : -1.62f), Quaternion.identity, V(0.26f, 0.035f, 0.2f), 1, 0.16f, seed + i, growth);
                return;
            }
            for (int side = -1; side <= 1; side += 2) g.Leg(V(side * 0.4f - 0.02f, 0.965f, 1.05f), V(side * 0.4f - 0.34f, 1.0f, 0.99f), 0.016f, 0.012f, Swatch.ClothBlack);
            g.Pipe(0.006f, 3, Swatch.MetalDark, true, stackalloc Vector3[] { V(0.66f, 0.93f, 1.12f), V(0.7f, 1.56f, 0.9f) });
            if (roll > 0.36f) return;
            for (int k = -1; k <= 1; k += 2)
            {
                g.Pipe(0.018f, 5, Swatch.MetalDark, false, stackalloc Vector3[] { V(-0.56f, 1.47f, -0.27f + k * 0.4f), V(-0.54f, 1.58f, -0.27f + k * 0.4f), V(0.54f, 1.58f, -0.27f + k * 0.4f), V(0.56f, 1.47f, -0.27f + k * 0.4f) });
                g.Pipe(0.018f, 5, Swatch.MetalDark, true, stackalloc Vector3[] { V(k * 0.5f, 1.59f, -0.8f), V(k * 0.5f, 1.59f, 0.26f) });
            }
            g.Block(V(-0.12f, 1.72f, -0.24f), PoiShapes.Yaw(6f), V(0.7f, 0.22f, 0.5f), 0.03f, Swatch.Leather);
            for (int k = -1; k <= 1; k += 2) g.Block(V(-0.12f, 1.72f, -0.24f) + PoiShapes.Yaw(6f) * V(k * 0.2f, 0f, 0f), PoiShapes.Yaw(6f), V(0.05f, 0.23f, 0.51f), 0.01f, Swatch.CharLeatherDark);
            g.Cushion(V(0.34f, 1.68f, -0.24f), V(0.22f, 0.18f, 0.72f), 0.07f, Swatch.ClothOlive);
        }

        public static void Truck(PoiBuild b, Vector3 position, float yaw, Swatch paint, bool military)
        {
            Quaternion r = Pose(b, position, yaw, 1.0f, 2.3f, out float baseY);
            Vector3 o = new Vector3(position.x, baseY, position.z);
            int seed = PoiGoods.Seed(b, position);
            if (military && Drivable(b, "caminhao", o, r, paint, seed))
            {
                for (int k = -1; k <= 1; k++) b.Obstacle(position + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, 0f, k * 2.2f), 1.3f);
                return;
            }
            const float wheel = 0.48f;
            var f = new ItemFrame(b, o, r);
            Swatch dark = PoiTones.Dark(paint);
            Swatch light = PoiTones.Light(paint);
            using (b.Group("Caminhao", PartRole.Prop))
            {
                float[] axles = { 2.3f, -1.0f, -2.2f };
                for (int i = 0; i < axles.Length; i++)
                {
                    for (int side = -1; side <= 1; side += 2) Wheel(f, V(side * 1.0f, wheel, axles[i]), side, wheel, 0.32f, military ? dark : Swatch.MetalLight, Swatch.MetalPlateDark, 6);
                    f.Pipe(0.07f, 6, Swatch.MetalDark, false, stackalloc Vector3[] { V(-0.9f, wheel, axles[i]), V(0.9f, wheel, axles[i]) });
                }
                using (f.Piece(Swatch.MetalDark))
                {
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Block(V(side * 0.48f, wheel + 0.2f, -0.2f), V(0.14f, 0.22f, 6.0f), 0.014f, Swatch.MetalDark);
                        f.Lathe(V(side * 0.86f, wheel + 0.06f, 0.05f), PoiShapes.toFront, 10, stackalloc Spin[] { new Spin(0f, 0f, Swatch.MetalPlateDark), new Spin(0.2f, 0f, Swatch.MetalPlateDark), new Spin(0.225f, 0.03f, Swatch.MetalPlate), new Spin(0.225f, 0.72f, Swatch.MetalPlate), new Spin(0.2f, 0.75f, Swatch.MetalPlateDark), new Spin(0f, 0.75f, Swatch.MetalPlateDark) });
                        for (int k = 0; k < 2; k++) f.Box(V(side * 0.86f, wheel + 0.06f, 0.22f + k * 0.42f), V(0.47f, 0.47f, 0.04f), Swatch.MetalDark);
                        f.Block(V(side * 1.0f, wheel - 0.02f, -2.82f), V(0.34f, 0.5f, 0.02f), 0.004f, Swatch.ClothBlack);
                    }
                    for (int k = 0; k < 4; k++) f.Block(V(0f, wheel + 0.2f, -2.9f + k * 1.6f), V(0.9f, 0.14f, 0.1f), 0.01f, Swatch.MetalDark);
                    f.Block(V(0f, wheel + 0.02f, 3.3f), V(2.24f, 0.24f, 0.16f), 0.04f, military ? dark : Swatch.MetalPlate);
                    f.Block(V(0f, wheel + 0.06f, -3.22f), V(2.1f, 0.12f, 0.1f), 0.02f, Swatch.MetalDark);
                }
                using (f.Piece(paint)) Cab(f.Sub(V(0f, wheel, 0f)), paint, dark, light, military);
                using (f.Piece(paint)) Bed(f.Sub(V(0f, wheel, 0f)), paint, dark, light, military);
                if (military)
                {
                    using (f.Piece(Swatch.ClothOlive)) Canvas(f.Sub(V(0f, wheel, 0f)));
                }
                else
                {
                    using (b.Role(PartRole.Decor))
                    {
                        for (int i = 0; i < 3; i++) PoiProps.WoodCrate(b, o + r * new Vector3(-0.5f + i * 0.5f, wheel + 1.02f, -2.1f + i * 1.1f), r * Quaternion.Euler(0f, i * 17f, 0f), 0.8f, i == 1 ? Swatch.PlankDark : Swatch.PlankLight);
                        PoiFurniture.SackAt(f, V(0.62f, wheel + 0.62f, -2.3f), 1.15f, seed);
                        PoiFurniture.SackAt(f, V(-0.62f, wheel + 0.62f, -0.5f), 1.15f, seed + 3);
                        f.Upright("corda", V(-0.55f, wheel + 0.62f, 0.4f), 20f, 1.2f, PoiGoods.hideUnder);
                    }
                }
                b.CollideRotated(o + r * new Vector3(0f, wheel + 0.6f, -0.2f), r, new Vector3(2.3f, 1.2f, 6.6f));
                b.CollideRotated(o + r * new Vector3(0f, wheel + 1.4f, 2.35f), r, new Vector3(2.2f, 1.6f, 1.7f));
                if (military) b.CollideRotated(o + r * new Vector3(0f, wheel + 1.9f, -0.95f), r, new Vector3(2.3f, 1.6f, 4.4f));
            }
            for (int k = -1; k <= 1; k++) b.Obstacle(position + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, 0f, k * 2.2f), 1.3f);
        }

        static void Cab(ItemFrame f, Swatch paint, Swatch dark, Swatch light, bool military)
        {
            f.Box(V(0f, 0.3f, 2.33f), V(1.5f, 0.5f, 1.54f), Swatch.Black);
            f.Shape(V(0f, 0f, 0f), PoiShapes.Yaw(-90f), 2.2f, 0.06f, dark, light, paint, stackalloc Vector2[] { new Vector2(1.5f, 0.1f), new Vector2(1.72f, 0.1f), new Vector2(1.78f, 0.32f), new Vector2(1.96f, 0.5f), new Vector2(2.3f, 0.57f), new Vector2(2.64f, 0.5f), new Vector2(2.82f, 0.32f), new Vector2(2.88f, 0.08f), new Vector2(3.2f, 0.08f), new Vector2(3.24f, 0.4f), new Vector2(3.22f, 0.86f), new Vector2(1.5f, 0.86f) });
            f.Loft(V(0f, 0.84f, 0f), Quaternion.identity, paint, paint, PoiShapes.capHigh, stackalloc Hoop[]
            {
                new Hoop(0f, 1.09f, 0.85f, 0.05f, paint, paint, 0f, 2.36f),
                new Hoop(0.72f, 1.0f, 0.77f, 0.05f, paint, light, 0f, 2.29f),
                new Hoop(0.82f, 0.99f, 0.76f, 0.07f, paint, light, 0f, 2.29f),
                new Hoop(0.88f, 0.88f, 0.66f, 0.07f, light, light, 0f, 2.29f)
            });
            Window(f, V(1.04f, 0.84f, 3.21f), V(-1.04f, 0.84f, 3.21f), V(-0.95f, 1.56f, 3.06f), V(0.95f, 1.56f, 3.06f), new Vector4(0.05f, 0.14f, 0.485f, 0.92f), false);
            Window(f, V(1.04f, 0.84f, 3.21f), V(-1.04f, 0.84f, 3.21f), V(-0.95f, 1.56f, 3.06f), V(0.95f, 1.56f, 3.06f), new Vector4(0.515f, 0.14f, 0.95f, 0.92f), false);
            Window(f, V(-1.04f, 0.84f, 1.51f), V(1.04f, 0.84f, 1.51f), V(0.95f, 1.56f, 1.52f), V(-0.95f, 1.56f, 1.52f), new Vector4(0.28f, 0.3f, 0.72f, 0.88f), false);
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 a = V(side * 1.09f, 0.84f, side > 0 ? 1.56f : 3.16f);
                Vector3 c = V(side * 1.09f, 0.84f, side > 0 ? 3.16f : 1.56f);
                Vector3 d = V(side * 1.0f, 1.56f, side > 0 ? 3.01f : 1.57f);
                Vector3 e = V(side * 1.0f, 1.56f, side > 0 ? 1.57f : 3.01f);
                Window(f, a, c, d, e, side > 0 ? new Vector4(0.3f, 0.1f, 0.9f, 0.9f) : new Vector4(0.1f, 0.1f, 0.7f, 0.9f), false);
                float x = side * 1.103f;
                f.Box(V(x, 0.7f, 1.94f), V(0.008f, 0.3f, 0.016f), dark);
                f.Box(V(x, 0.7f, 3.05f), V(0.008f, 0.3f, 0.016f), dark);
                f.Block(V(x + side * 0.008f, 0.74f, 2.06f), V(0.03f, 0.04f, 0.16f), 0.01f, Swatch.MetalLight);
                f.Block(V(side * 1.02f, -0.14f, 1.6f), V(0.3f, 0.05f, 0.34f), 0.012f, Swatch.MetalDark);
                f.Block(V(side * 1.02f, 0.08f, 1.6f), V(0.26f, 0.05f, 0.24f), 0.012f, Swatch.MetalPlateDark);
                f.Pipe(0.016f, 5, Swatch.MetalDark, false, stackalloc Vector3[] { V(side * 1.02f, 1.5f, 3.06f), V(side * 1.24f, 1.42f, 3.2f), V(side * 1.24f, 0.98f, 3.2f), V(side * 1.08f, 0.92f, 3.14f) });
                f.Block(V(side * 1.26f, 1.2f, 3.2f), PoiShapes.Yaw(side * -12f), V(0.22f, 0.36f, 0.06f), 0.02f, Swatch.MetalDark);
                f.Card(V(side * 1.26f, 1.2f, 3.2f) + PoiShapes.Yaw(side * -12f) * V(0f, 0f, -0.0345f), PoiShapes.Yaw(180f - side * 12f), 0.17f, 0.3f, glint);
                Lamp(f, V(side * 0.86f, 0.44f, 3.23f), 0.13f, Swatch.PlasterCream, false);
                f.Block(V(side * 0.86f, 0.24f, 3.235f), V(0.2f, 0.07f, 0.04f), 0.01f, Swatch.ClothOrange);
                f.Lathe(V(side * 0.6f, 1.72f, 2.7f), 6, stackalloc Spin[] { new Spin(0.05f, 0f, Swatch.MetalDark), new Spin(0.045f, 0.05f, Swatch.ClothOrange), new Spin(0f, 0.07f, Swatch.Fire) });
            }
            f.Louvres(V(0f, 0.44f, 3.235f), Quaternion.identity, new Vector2(1.3f, 0.42f), 6, 0.04f, military ? dark : Swatch.MetalPlate, Swatch.Black);
            f.Block(V(0f, 0.76f, 3.235f), V(0.5f, 0.07f, 0.03f), 0.01f, military ? Swatch.ClothKhaki : Swatch.White);
            f.Card(V(0f, 0.02f, 3.3845f), 0.44f, 0.13f, Swatch.White);
            for (int i = 0; i < 5; i++) f.Card(V(-0.13f + i * 0.065f, 0.02f, 3.3885f), 0.036f, 0.07f, Swatch.ClothNavy);
            f.Pipe(0.055f, 7, Swatch.MetalPlate, false, stackalloc Vector3[] { V(-0.96f, 0.1f, 1.36f), V(-0.96f, 1.86f, 1.36f), V(-0.96f, 1.98f, 1.28f) });
            f.Drum(V(-0.96f, 0.7f, 1.36f), 0.085f, 0.7f, 8, 0.02f, Swatch.MetalPlateDark);
        }

        static void Bed(ItemFrame f, Swatch paint, Swatch dark, Swatch light, bool military)
        {
            Swatch plank = military ? Swatch.PlankDark : Swatch.PlankLight;
            for (int i = 0; i < 7; i++) f.Box(V((i - 3) * 0.312f, 0.565f, -0.95f), V(0.3f, 0.07f, 4.44f), (i & 1) == 0 ? plank : PoiTones.Dark(plank));
            f.Block(V(0f, 0.48f, -0.95f), V(2.24f, 0.12f, 4.5f), 0.02f, dark);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 1.12f;
                f.Block(V(x, 0.66f, -0.95f), V(0.06f, 0.2f, 4.5f), 0.012f, paint);
                f.Block(V(x, 0.88f, -0.95f), V(0.05f, 0.2f, 4.5f), 0.012f, dark);
                f.Block(V(x, 1.11f, -0.95f), V(0.06f, 0.2f, 4.5f), 0.012f, paint);
                f.Block(V(x, 1.235f, -0.95f), V(0.1f, 0.05f, 4.54f), 0.012f, light);
                for (int k = 0; k < 5; k++) f.Block(V(x + side * 0.045f, 0.86f, -3.05f + k * 1.05f), V(0.06f, 0.74f, 0.1f), 0.012f, Swatch.MetalPlateDark);
                f.Block(V(side * 0.82f, 0.3f, -3.2f), V(0.34f, 0.15f, 0.05f), 0.012f, Swatch.MetalDark);
                f.Box(V(side * 0.88f, 0.3f, -3.232f), V(0.13f, 0.1f, 0.02f), Swatch.Red);
                f.Box(V(side * 0.74f, 0.3f, -3.232f), V(0.1f, 0.1f, 0.02f), Swatch.ClothOrange);
            }
            for (int end = -1; end <= 1; end += 2)
            {
                float z = end < 0 ? -3.18f : 1.28f;
                f.Block(V(0f, 0.93f, z), V(2.2f, 0.62f, 0.06f), 0.014f, paint);
                Quaternion face = PoiShapes.Yaw(end < 0 ? 180f : 0f);
                for (int k = -1; k <= 1; k++) f.Panel(V(k * 0.7f, 0.93f, z + end * 0.032f), face, V(0.62f, 0.5f, 0.02f), 0.05f, 0.01f, light, paint);
            }
        }

        static void Canvas(ItemFrame f)
        {
            Swatch dark = PoiTones.Dark(Swatch.ClothOlive);
            Vector3 Skin(float u, float v)
            {
                float angle = Mathf.PI * v;
                float sag = Mathf.Abs(Mathf.Sin(u * Mathf.PI * 4f)) * 0.045f;
                float x = -Mathf.Cos(angle);
                float y = Mathf.Max(0f, Mathf.Sin(angle));
                float wide = Mathf.Sign(x) * Mathf.Pow(Mathf.Abs(x), 0.62f) * (1.16f - sag * 0.5f);
                return V(wide, 1.24f + Mathf.Pow(y, 0.62f) * (1.7f - sag), Mathf.Lerp(-3.2f, 1.3f, u));
            }
            for (int half = 0; half < 2; half++)
            {
                int h = half;
                f.Sheet(8, 6, V(0f, 1.6f, -0.95f), Swatch.ClothOlive, dark, Swatch.ClothOlive, (u, v) => h == 0 ? Skin(u, 0.5f - v * 0.5f) : Skin(u, 0.5f + v * 0.5f));
            }
            for (int k = 0; k < 5; k++)
            {
                System.Span<Vector3> hoop = stackalloc Vector3[9];
                for (int i = 0; i < 9; i++) hoop[i] = Vector3.Scale(Skin(k / 4f, i / 8f) - V(0f, 1.24f, 0f), V(1.012f, 1.008f, 1f)) + V(0f, 1.24f, 0f);
                f.Pipe(0.026f, 4, dark, false, hoop);
            }
            System.Span<Vector2> arch = stackalloc Vector2[11];
            for (int i = 0; i < 11; i++)
            {
                Vector3 point = Skin(0f, 1f - i / 10f);
                arch[i] = new Vector2(point.x * 0.98f, point.y - 0.04f);
            }
            f.Shape(V(0f, 0f, 1.262f), Quaternion.identity, 0.04f, 0f, dark, arch);
            f.Shape(V(0f, 0f, -3.0f), Quaternion.identity, 0.03f, 0f, Swatch.Black, arch);
            for (int side = -1; side <= 1; side += 2)
            {
                int s = side;
                f.Sheet(4, 4, V(0f, 1.8f, -2.0f), Swatch.ClothOlive, dark, dark, (u, v) =>
                {
                    Vector3 rim = Skin(0f, 0.5f + s * 0.5f * v);
                    float open = 0.34f + 0.36f * v;
                    return V(Mathf.Lerp(rim.x, s * 1.16f * open * 0.4f * (1f - v) + rim.x * (1f - u) * 0.2f, u * (0.55f - v * 0.24f)), rim.y, -3.21f - Mathf.Sin(u * Mathf.PI * 2f) * 0.03f);
                });
                Star(f, V(s * 1.178f, 1.96f, -0.9f), PoiShapes.Yaw(s * 90f), 0.34f);
                for (int k = 0; k < 7; k++)
                {
                    float z = -2.95f + k * 0.67f;
                    f.Lathe(V(s * 1.166f, 1.4f, z), PoiShapes.Yaw(s * 90f) * PoiShapes.toFront, 6, stackalloc Spin[] { new Spin(0.034f, 0f, Swatch.MetalDark), new Spin(0.03f, 0.012f, Swatch.MetalPlateDark), new Spin(0.014f, 0.012f, Swatch.Black), new Spin(0f, 0.008f, Swatch.Black) });
                    f.Pipe(0.009f, 4, Swatch.Rope, false, stackalloc Vector3[] { V(s * 1.172f, 1.4f, z), V(s * 1.186f, 1.27f, z + 0.06f), V(s * 1.186f, 1.1f, z + 0.14f) });
                }
            }
        }

        public static void Star(ItemFrame f, Vector3 center, Quaternion turn, float radius)
        {
            System.Span<Vector2> star = stackalloc Vector2[10];
            for (int i = 0; i < 10; i++)
            {
                float angle = (90f + i * 36f) * Mathf.Deg2Rad;
                float reach = i % 2 == 0 ? radius : radius * 0.42f;
                star[i] = new Vector2(Mathf.Cos(angle) * reach, Mathf.Sin(angle) * reach);
            }
            f.Shape(center, turn, 0.02f, 0f, Swatch.White, star);
        }

        public static void Cart(PoiBuild b, Vector3 position, float yaw, int cargo)
        {
            const float radius = 0.58f;
            const float track = 0.82f;
            const float bedHeight = 0.1f;
            const float shaft = 2.5f;
            Quaternion heading = Quaternion.Euler(0f, yaw, 0f);
            Vector3 leftWheel = position + heading * new Vector3(-track, 0f, 0f);
            Vector3 rightWheel = position + heading * new Vector3(track, 0f, 0f);
            float wheelGround = Mathf.Min(b.GroundAt(leftWheel.x, leftWheel.z), b.GroundAt(rightWheel.x, rightWheel.z));
            Vector3 axle = new Vector3(position.x, wheelGround + radius - 0.02f, position.z);
            float tipLength = 1.0f + shaft;
            Vector3 tip = position + heading * new Vector3(0f, 0f, tipLength);
            float tipGround = b.GroundAt(tip.x, tip.z) + 0.04f;
            float drop = axle.y + 0.11f - tipGround;
            float pitch = Mathf.Asin(Mathf.Clamp(drop / tipLength, -0.4f, 0.6f)) * Mathf.Rad2Deg;
            Quaternion r = heading * Quaternion.Euler(pitch, 0f, 0f);
            Vector3 right = heading * Vector3.right;
            int seed = PoiGoods.Seed(b, position);
            Swatch wood = b.biome == Biome.Tundra ? Swatch.WoodDark : Swatch.WoodLight;
            Swatch pale = b.biome == Biome.Tundra ? Swatch.BarkLight : Swatch.PlankLight;
            const Swatch dark = Swatch.WoodDark;
            using (b.Group("Carroca", PartRole.Prop))
            {
                for (int side = -1; side <= 1; side += 2) SpokedWheel(b, axle + right * (side * track), right, radius, dark, wood);
                b.Rod(axle - right * (track + 0.16f), axle + right * (track + 0.16f), 0.05f, 0.05f, 6, Swatch.MetalDark, 0f);
                Vector3 bedOrigin = axle + r * new Vector3(0f, 0.05f, 0f);
                var f = new ItemFrame(b, bedOrigin, r);
                using (f.Piece(wood))
                {
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Block(V(side * 0.36f, 0.08f, 0f), V(0.12f, 0.16f, 1.94f), 0.014f, dark);
                        for (int row = 0; row < 3; row++) f.Block(V(side * 0.66f, 0.34f + row * 0.15f, 0f), V(0.045f, 0.138f, 2.02f), 0.01f, row == 1 ? pale : wood);
                        for (int k = -1; k <= 1; k++) f.Block(V(side * 0.71f, 0.46f, k * 0.86f), PoiShapes.Roll(side * -4f), V(0.06f, 0.66f, 0.09f), 0.012f, dark);
                        f.Block(V(side * 0.665f, 0.735f, 0f), V(0.08f, 0.045f, 2.06f), 0.012f, dark);
                    }
                    for (int i = 0; i < 6; i++) f.Block(V((i - 2.5f) * 0.225f, 0.16f + bedHeight * 0.5f, 0f), V(0.219f, bedHeight, 2.0f), 0.01f, (i & 1) == 0 ? wood : pale);
                    for (int row = 0; row < 3; row++) f.Block(V(0f, 0.34f + row * 0.15f, -0.975f), V(1.27f, 0.138f, 0.045f), 0.01f, row == 1 ? pale : wood);
                    for (int row = 0; row < 2; row++) f.Block(V(0f, 0.32f + row * 0.13f, 0.975f), V(1.27f, 0.12f, 0.045f), 0.01f, row == 1 ? pale : wood);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Pipe(0.044f, 6, dark, true, stackalloc Vector3[] { V(side * 0.44f, 0.12f, 0.2f), V(side * 0.44f, 0.12f, 1.1f), V(side * 0.4f, 0.1f, 2.2f), V(side * 0.36f, 0.06f, 0.92f + shaft) });
                        f.Drum(V(side * 0.375f, 0.07f, 3.06f), PoiShapes.toFront, 0.054f, 0.16f, 7, 0.008f, Swatch.Leather);
                        f.Bolt(V(side * 0.44f, 0.165f, 0.9f), Quaternion.identity, 0.026f, 0.02f, Swatch.MetalDark);
                    }
                    f.Pipe(0.034f, 6, dark, true, stackalloc Vector3[] { V(-0.46f, 0.11f, 1.9f), V(0.46f, 0.11f, 1.9f) });
                    f.Leg(V(0f, 0.12f, 1.05f), V(0f, -0.38f, 1.2f), 0.06f, 0.05f, dark);
                }
                ItemFrame g = f.Sub(V(0f, 0.16f + bedHeight, 0f));
                using (b.Role(PartRole.Decor))
                {
                    switch (cargo)
                    {
                        case 1:
                            PoiProps.WoodCrate(b, g.At(V(-0.28f, 0.28f, -0.4f)), r, 0.56f, Swatch.PlankLight);
                            PoiProps.WoodCrate(b, g.At(V(0.3f, 0.25f, 0.1f)), r * Quaternion.Euler(0f, 20f, 0f), 0.5f, Swatch.PlankDark);
                            b.Skip(1);
                            PoiFurniture.SackAt(g, V(-0.28f, 0f, 0.42f), 1f, seed);
                            PoiFurniture.SackAt(g, V(0.34f, 0f, 0.68f), 0.86f, seed + 5);
                            break;
                        case 2:
                            for (int i = 0; i < 3; i++)
                            {
                                Swatch fruit = b.Pick(Swatch.ClothOrange, Swatch.Berry, Swatch.LeafLight, Swatch.ClothYellow);
                                b.Skip(1);
                                Harvest(g, V(0f, 0f, -0.62f + i * 0.62f), fruit, seed + i * 17);
                            }
                            break;
                        default:
                            b.Skip(1);
                            HayLoad(g, seed);
                            break;
                    }
                }
                b.CollideRotated(bedOrigin + r * new Vector3(0f, 0.3f, 0.3f), r, new Vector3(1.6f, 1.0f, 2.6f));
            }
            b.Obstacle(position, 1.3f);
            b.Obstacle(position + heading * new Vector3(0f, 0f, 2.0f), 0.6f);
        }

        static void Harvest(ItemFrame g, Vector3 foot, Swatch fruit, int seed)
        {
            using (g.Sub(foot).Piece(fruit))
            {
                g.Block(foot + V(0f, 0.2f, 0.305f), V(1.22f, 0.34f, 0.03f), 0.006f, Swatch.LogEnd);
                g.Block(foot + V(0f, 0.13f, 0f), V(1.24f, 0.26f, 0.58f), 0.02f, PoiTones.Dark(fruit));
                bool pumpkins = fruit == Swatch.ClothOrange;
                int columns = pumpkins ? 3 : 7;
                int rows = pumpkins ? 1 : 3;
                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < columns; c++)
                    {
                        int roll = seed + r * 11 + c;
                        Vector3 spot = foot + V(((c + 0.5f) / columns - 0.5f) * 1.18f, 0.24f + PoiGoods.Pick(roll, 1) * 0.03f, pumpkins ? (c % 2) * 0.1f - 0.05f : ((r + 0.5f) / rows - 0.5f) * 0.54f);
                        if (pumpkins) PoiCrops.Pumpkin(g.Sub(spot, Quaternion.Euler(PoiGoods.Pick(roll, 2) * 16f - 8f, roll * 31f, 0f)), 0.17f);
                        else g.Fruit(spot, 0.082f, PoiGoods.Pick(roll, 3) < 0.25f ? PoiTones.Light(fruit) : fruit, (r + c) % 2 == 0);
                    }
                }
            }
        }

        static void HayLoad(ItemFrame g, int seed)
        {
            using (g.Piece(Swatch.Hay))
            {
                g.Staves(V(0f, 0f, 0f), Quaternion.identity, 4, Swatch.Hay, Swatch.HayDark, stackalloc Spin[] { new Spin(0.1f, 0.0f, Swatch.HayDark), new Spin(0.12f, 0.02f, Swatch.HayDark) });
                g.Loft(Vector3.zero, Quaternion.identity, Swatch.BrassDark, Swatch.Hay, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.6f, 0.94f, 0.08f, Swatch.HayDark), new Hoop(0.44f, 0.62f, 0.95f, 0.12f, Swatch.HayDark), new Hoop(0.52f, 0.72f, 1.06f, 0.2f, Swatch.Hay, Swatch.HayDark), new Hoop(0.72f, 0.66f, 0.96f, 0.22f, Swatch.Hay, Swatch.HayDark), new Hoop(0.9f, 0.46f, 0.7f, 0.18f, Swatch.Hay, Swatch.DuneLight), new Hoop(0.99f, 0.18f, 0.32f, 0.08f, Swatch.DuneLight) });
                for (int i = 0; i < 46; i++)
                {
                    float angle = i * 2.4f;
                    float level = PoiGoods.Pick(seed, i);
                    Vector3 outward = V(Mathf.Cos(angle) * 0.66f, 0f, Mathf.Sin(angle) * 0.98f) * (1f - level * 0.42f);
                    Vector3 root = outward * 0.98f + V(0f, 0.52f + level * 0.42f, 0f);
                    PoiCrops.Straw(g, root, outward.normalized * (0.12f + PoiGoods.Pick(seed, i + 60) * 0.1f) - V(0f, 0.14f - level * 0.12f, 0f), 0.06f, i % 3 == 0 ? Swatch.DuneLight : i % 3 == 1 ? Swatch.Hay : Swatch.HayDark);
                }
                for (int k = -1; k <= 1; k += 2) g.Pipe(0.014f, 4, Swatch.Leather, false, stackalloc Vector3[] { V(-0.7f, 0.44f, k * 0.42f), V(-0.72f, 0.62f, k * 0.42f), V(-0.46f, 0.93f, k * 0.38f), V(0f, 1.0f, k * 0.36f), V(0.46f, 0.93f, k * 0.38f), V(0.72f, 0.62f, k * 0.42f), V(0.7f, 0.44f, k * 0.42f) });
            }
            PoiProps.Pitchfork(g, V(0.2f, 0.78f, -0.3f), V(0.72f, 1.62f, -0.92f));
        }

        public static void SpokedWheel(PoiBuild b, Vector3 hub, Vector3 axis, float radius, Swatch rim, Swatch spoke)
        {
            var f = new ItemFrame(b, hub, Quaternion.FromToRotation(Vector3.right, axis));
            using (b.Piece(PartShape.Box, hub, f.rotation, rim))
            {
                f.Staves(V(-0.045f, 0f, 0f), PoiShapes.toRight, 14, rim, PoiTones.Light(rim), stackalloc Spin[] { new Spin(radius - 0.1f, 0f, rim), new Spin(radius - 0.016f, 0f, rim), new Spin(radius, 0.004f, Swatch.MetalDark), new Spin(radius, 0.086f, Swatch.MetalDark), new Spin(radius - 0.016f, 0.09f, Swatch.MetalPlateDark), new Spin(radius - 0.1f, 0.09f, rim), new Spin(radius - 0.1f, 0f, PoiTones.Dark(rim)) });
                f.Lathe(V(-0.13f, 0f, 0f), PoiShapes.toRight, 9, stackalloc Spin[] { new Spin(0f, 0f, Swatch.MetalDark), new Spin(0.05f, 0f, Swatch.MetalDark), new Spin(0.06f, 0.03f, Swatch.MetalPlateDark), new Spin(0.08f, 0.035f, rim), new Spin(0.115f, 0.08f, spoke), new Spin(0.115f, 0.18f, spoke), new Spin(0.08f, 0.225f, rim), new Spin(0.06f, 0.23f, Swatch.MetalPlateDark), new Spin(0.05f, 0.26f, Swatch.MetalDark), new Spin(0f, 0.26f, Swatch.MetalDark) });
                for (int i = 0; i < 10; i++)
                {
                    Quaternion spin = PoiShapes.Pitch(i * 36f);
                    f.Leg(spin * V(0f, 0.09f, 0f), spin * V(0f, radius - 0.085f, 0f), new Vector2(0.055f, 0.05f), new Vector2(0.04f, 0.036f), spoke, PoiShapes.capNone);
                }
            }
        }

        public static void Harvester(PoiBuild b, Vector3 position, float yaw, bool clears)
        {
            Quaternion r = Pose(b, position, yaw, 1.15f, 1.7f, out float baseY);
            int seed = PoiGoods.Seed(b, position);
            Swatch paint = seed % 3 == 0 ? Swatch.ClothYellow : seed % 3 == 1 ? Swatch.ClothGreen : Swatch.ClothRed;
            if (!Drivable(b, "colheitadeira", new Vector3(position.x, baseY, position.z), r, paint, seed) || !clears) return;
            for (int k = -1; k <= 2; k++) b.Obstacle(position + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, 0f, k * 2.2f), k > 0 ? 2.6f : 1.8f);
        }

        public static void Tractor(PoiBuild b, Vector3 position, float yaw, Swatch paint) => Tractor(b, position, yaw, paint, position, yaw);

        public static void Tractor(PoiBuild b, Vector3 position, float yaw, Swatch paint, Vector3 parking, float parkingYaw)
        {
            Quaternion standing = Pose(b, parking, parkingYaw, 0.9f, 1.12f, out float parkingY);
            if (Drivable(b, "trator", new Vector3(parking.x, parkingY, parking.z), standing, paint, PoiGoods.Seed(b, position)))
            {
                b.Obstacle(position, 1.6f);
                return;
            }
            Quaternion r = Pose(b, position, yaw, 0.8f, 1.1f, out float baseY);
            Vector3 o = new Vector3(position.x, baseY, position.z);
            var f = new ItemFrame(b, o, r);
            Swatch dark = PoiTones.Dark(paint);
            Swatch light = PoiTones.Light(paint);
            Swatch rim = paint == Swatch.ClothYellow ? Swatch.ClothRed : Swatch.ClothYellow;
            using (b.Group("Trator", PartRole.Prop))
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    Wheel(f, V(side * 0.85f, 0.72f, -0.75f), side, 0.725f, 0.4f, rim, Swatch.MetalPlateDark, 8);
                    Wheel(f, V(side * 0.7f, 0.42f, 1.35f), side, 0.42f, 0.24f, rim, Swatch.MetalPlateDark, 5);
                    using (f.Sub(V(side * 0.85f, 0.72f, -0.75f)).Piece(Swatch.Rubber))
                    {
                        for (int i = 0; i < 16; i++)
                        {
                            Quaternion spin = PoiShapes.Pitch(i * 22.5f);
                            for (int half = -1; half <= 1; half += 2) b.Faces(f.At(V(side * 0.85f + half * 0.1f, 0.72f, -0.75f) + spin * V(0f, 0.722f, half * 0.03f)), r * spin * PoiShapes.Yaw(half * 24f), V(0.2f, 0.06f, 0.075f), Swatch.ClothBlack, PoiBuild.faceAll & ~PoiBuild.faceBottom);
                        }
                    }
                    using (f.Sub(V(side * 0.85f, 1.3f, -0.75f)).Piece(paint))
                    {
                        System.Span<Vector3> arc = stackalloc Vector3[7];
                        for (int i = 0; i < 7; i++)
                        {
                            float angle = Mathf.Lerp(18f, 168f, i / 6f) * Mathf.Deg2Rad;
                            arc[i] = V(side * 0.82f, 0.74f + Mathf.Sin(angle) * 0.83f, -0.75f + Mathf.Cos(angle) * 0.86f);
                        }
                        for (int i = 0; i < 6; i++)
                        {
                            Vector3 along = arc[i + 1] - arc[i];
                            Quaternion turn = Quaternion.LookRotation(along, Vector3.Cross(along, Vector3.right));
                            f.Box((arc[i] + arc[i + 1]) * 0.5f, turn, V(0.48f - (i & 1) * 0.008f, 0.035f, along.magnitude + 0.02f), i % 2 == 0 ? paint : light);
                            f.Box((arc[i] + arc[i + 1]) * 0.5f + V(side * -0.23f, 0f, 0f) + turn * V(0f, side * 0f, 0f), turn, V(0.03f, 0.1f, along.magnitude + 0.02f), dark);
                        }
                    }
                }
                using (f.Piece(Swatch.MetalDark))
                {
                    f.Pipe(0.08f, 7, Swatch.MetalDark, false, stackalloc Vector3[] { V(-0.72f, 0.72f, -0.75f), V(0.72f, 0.72f, -0.75f) });
                    f.Pipe(0.055f, 6, Swatch.MetalDark, false, stackalloc Vector3[] { V(-0.62f, 0.44f, 1.35f), V(0f, 0.52f, 1.35f), V(0.62f, 0.44f, 1.35f) });
                    f.Loft(V(0f, 0.42f, 0f), Quaternion.identity, Swatch.MetalDark, Swatch.MetalPlateDark, PoiShapes.capBoth, stackalloc Hoop[] { new Hoop(0f, 0.2f, 1.1f, 0.04f, Swatch.MetalDark, Swatch.MetalDark, 0f, 0.2f), new Hoop(0.12f, 0.3f, 1.22f, 0.05f, Swatch.MetalDark, Swatch.MetalPlateDark, 0f, 0.2f), new Hoop(0.36f, 0.3f, 1.22f, 0.05f, Swatch.MetalPlateDark, Swatch.MetalPlateDark, 0f, 0.2f) });
                    f.Block(V(0f, 0.72f, -0.75f), V(0.8f, 0.44f, 0.62f), 0.05f, Swatch.MetalPlateDark);
                    f.Block(V(0f, 0.44f, -1.4f), V(0.12f, 0.06f, 0.62f), 0.01f, Swatch.MetalDark);
                    f.Lathe(V(0f, 0.47f, -1.64f), 7, stackalloc Spin[] { new Spin(0.05f, 0f, Swatch.MetalDark), new Spin(0.02f, 0.03f, Swatch.MetalLight), new Spin(0.02f, 0.16f, Swatch.MetalLight), new Spin(0f, 0.17f, Swatch.MetalLight) });
                }
                using (f.Piece(paint))
                {
                    f.Loft(V(0f, 0.78f, 0f), Quaternion.identity, dark, light, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.36f, 0.82f, 0.04f, dark, dark, 0f, 0.77f), new Hoop(0.07f, 0.4f, 0.84f, 0.05f, paint, light, 0f, 0.77f), new Hoop(0.38f, 0.4f, 0.84f, 0.06f, paint, light, 0f, 0.77f), new Hoop(0.5f, 0.33f, 0.8f, 0.08f, paint, light, 0f, 0.75f), new Hoop(0.54f, 0.24f, 0.74f, 0.08f, light, light, 0f, 0.72f) });
                    f.Block(V(0f, 1.06f, 1.62f), V(0.7f, 0.5f, 0.05f), 0.04f, Swatch.MetalPlateDark);
                    f.Louvres(V(0f, 1.05f, 1.655f), Quaternion.identity, new Vector2(0.36f, 0.42f), 7, 0.03f, Swatch.MetalPlate, Swatch.Black);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        Lamp(f, V(side * 0.26f, 1.16f, 1.64f), 0.075f, Swatch.PlasterCream, false);
                        f.Louvres(V(side * 0.402f, 1.0f, 0.95f), PoiShapes.Yaw(side * 90f), new Vector2(0.62f, 0.2f), 4, 0.02f, dark, Swatch.Black);
                        f.Card(V(side * 0.4045f, 1.13f, 0.42f), PoiShapes.Yaw(side * 90f), 0.6f, 0.05f, Swatch.White);
                        f.Block(V(side * 0.42f, 0.62f, -0.12f), V(0.34f, 0.04f, 0.5f), 0.01f, Swatch.MetalPlateDark);
                    }
                    f.Block(V(0f, 1.02f, -0.06f), V(0.64f, 0.42f, 0.1f), 0.03f, dark);
                    for (int k = -1; k <= 1; k++) f.Lathe(V(k * 0.16f, 1.14f, -0.112f), PoiShapes.Yaw(180f) * PoiShapes.toFront, 8, stackalloc Spin[] { new Spin(0.055f, 0f, Swatch.MetalLight), new Spin(0.05f, 0.014f, Swatch.White), new Spin(0f, 0.014f, Swatch.White) });
                }
                using (f.Piece(Swatch.ClothBlack))
                {
                    f.Pipe(0.024f, 5, Swatch.MetalDark, false, stackalloc Vector3[] { V(0f, 1.12f, -0.1f), V(0f, 1.44f, -0.36f) });
                    f.Lathe(V(0f, 1.45f, -0.37f), PoiShapes.Pitch(-38f), 12, stackalloc Spin[] { new Spin(0.165f, 0f, Swatch.ClothBlack), new Spin(0.19f, 0.004f, Swatch.ClothBlack), new Spin(0.19f, 0.028f, Swatch.Rubber), new Spin(0.165f, 0.032f, Swatch.ClothBlack), new Spin(0.165f, 0f, Swatch.ClothBlack) });
                    for (int k = 0; k < 3; k++) f.Box(V(0f, 1.45f, -0.37f) + PoiShapes.Pitch(-38f) * PoiShapes.Yaw(k * 120f) * V(0f, 0.014f, 0.085f), PoiShapes.Pitch(-38f) * PoiShapes.Yaw(k * 120f), V(0.022f, 0.012f, 0.17f), Swatch.MetalDark);
                    f.Leg(V(0f, 0.92f, -0.9f), V(0f, 1.2f, -0.86f), 0.12f, 0.1f, Swatch.MetalDark);
                    f.Cushion(V(0f, 1.27f, -0.82f), V(0.52f, 0.12f, 0.46f), 0.05f, Swatch.ClothBlack);
                    f.Cushion(V(0f, 1.53f, -1.06f), PoiShapes.Pitch(-12f), V(0.5f, 0.42f, 0.11f), 0.05f, Swatch.ClothBlack);
                    f.Lathe(V(0.25f, 1.24f, 1.0f), 8, stackalloc Spin[] { new Spin(0.05f, 0f, Swatch.MetalDark), new Spin(0.05f, 0.14f, Swatch.MetalDark), new Spin(0.085f, 0.18f, Swatch.Rust), new Spin(0.085f, 0.52f, Swatch.Rust), new Spin(0.045f, 0.56f, Swatch.MetalDark), new Spin(0.045f, 0.94f, Swatch.MetalPlateDark), new Spin(0.03f, 0.94f, Swatch.Black), new Spin(0f, 0.92f, Swatch.Black) });
                    f.Block(V(0.25f, 2.19f, 0.99f), PoiShapes.Pitch(24f), V(0.1f, 0.014f, 0.1f), 0.004f, Swatch.MetalPlateDark);
                    f.Lathe(V(-0.22f, 1.28f, 0.92f), 8, stackalloc Spin[] { new Spin(0.05f, 0f, Swatch.MetalDark), new Spin(0.05f, 0.1f, Swatch.MetalDark), new Spin(0.09f, 0.1f, Swatch.MetalPlateDark), new Spin(0.08f, 0.2f, Swatch.MetalPlate), new Spin(0f, 0.22f, Swatch.MetalPlate) });
                    f.Pipe(0.012f, 4, Swatch.MetalDark, true, stackalloc Vector3[] { V(0.3f, 0.86f, -0.4f), V(0.34f, 1.24f, -0.52f) });
                    f.Ball(V(0.342f, 1.26f, -0.526f), Vector3.one * 0.032f, 0, Swatch.ClothRed);
                }
                b.CollideRotated(o + r * new Vector3(0f, 0.9f, 0.2f), r, new Vector3(1.9f, 1.8f, 3.0f));
            }
            b.Obstacle(position, 1.6f);
        }

        public static void Boat(PoiBuild b, Vector3 position, float yaw, Swatch paint, bool afloat)
        {
            float water = b.seaAt;
            Quaternion heading = Quaternion.Euler(0f, yaw, 0f);
            float ground = 0f;
            Quaternion r = afloat ? heading : Pose(b, position, yaw, 0.6f, 1.6f, out ground);
            float keel = afloat ? water - 0.22f : Mathf.Max(ground + 0.045f, b.GroundAt(position.x, position.z) - 0.03f);
            Vector3 o = new Vector3(position.x, keel, position.z);
            const float top = 0.66f;
            var f = new ItemFrame(b, o, r);
            int seed = PoiGoods.Seed(b, position);
            using (b.Group("Barco", afloat ? PartRole.Floating : PartRole.Prop))
            {
                using (f.Piece(paint)) Hull(f, paint, seed);
                using (f.Piece(Swatch.WoodLight))
                {
                    for (int k = 0; k < 2; k++)
                    {
                        float z = -0.55f + k * 1.0f;
                        for (int i = -1; i <= 1; i += 2) f.Block(V(0f, top - 0.16f, z + i * 0.075f), V(k == 0 ? 1.38f : 1.3f, 0.045f, 0.142f), 0.01f, i < 0 ? Swatch.WoodLight : Swatch.PlankLight);
                        f.Block(V(0f, top - 0.32f, z), V(0.07f, 0.28f, 0.1f), 0.012f, Swatch.WoodDark);
                    }
                    f.Block(V(0f, top - 0.14f, -1.36f), V(1.06f, 0.045f, 0.3f), 0.01f, Swatch.WoodLight);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Pipe(0.022f, 6, Swatch.WoodLight, true, stackalloc Vector3[] { V(side * 0.36f, top + 0.0f, -1.24f), V(side * 0.3f, top - 0.06f, 0.86f) });
                        f.Leg(V(side * 0.3f, top - 0.06f, 0.8f), V(side * 0.27f, top - 0.08f, 1.26f), new Vector2(0.03f, 0.05f), new Vector2(0.15f, 0.018f), Swatch.PlankLight, PoiShapes.capBoth);
                        f.Drum(V(side * 0.361f, top - 0.002f, -1.2f), PoiShapes.toFront, 0.028f, 0.16f, 6, 0.004f, Swatch.Leather);
                        f.Lathe(V(side * 0.75f, top + 0.02f, -0.1f), 6, stackalloc Spin[] { new Spin(0.02f, 0f, Swatch.MetalDark), new Spin(0.018f, 0.06f, Swatch.MetalLight), new Spin(0f, 0.065f, Swatch.MetalLight) });
                    }
                    f.Upright("corda", V(0f, 0.26f, 1.12f), seed % 360, 0.9f, PoiGoods.hideUnder);
                    PoiProps.Bucket(f, V(0.24f, 0.25f, -0.05f), 0.9f);
                }
                b.CollideRotated(o + r * new Vector3(0f, top * 0.5f, 0.1f), r, new Vector3(1.4f, top, 3.3f));
            }
            if (afloat && WaterFx.instance != null && WaterFx.instance.boatLid != null) b.Place(WaterFx.instance.boatLid, o + Vector3.up * (top - 0.03f), yaw);
            b.Obstacle(position, 1.4f);
        }

        static float HullWidth(float t) => t < 0.42f ? Mathf.Lerp(0.6f, 0.78f, Mathf.Sin(t / 0.42f * Mathf.PI * 0.5f)) : 0.78f * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow((t - 0.42f) / 0.58f, 2.4f)));

        static float HullBottom(float t) => t < 0.4f ? 0.16f * Mathf.Pow(1f - t / 0.4f, 1.6f) : 0.46f * Mathf.Pow((t - 0.4f) / 0.6f, 2.6f);

        static float HullTop(float t) => 0.64f + 0.16f * t * t;

        static Vector3 HullPoint(float t, float level, float inset)
        {
            float low = HullBottom(t);
            float high = HullTop(t);
            float wide = Mathf.Max(0f, HullWidth(t) - inset);
            float curve = Mathf.Sin(Mathf.Clamp01(level) * Mathf.PI * 0.5f);
            return V(wide * Mathf.Lerp(0.16f, 1f, curve), Mathf.Lerp(low + inset * 1.3f, high, level * level * 0.35f + level * 0.65f), Mathf.Lerp(-1.55f, 1.95f, t) - (1f - t) * level * 0.08f);
        }

        static void Hull(ItemFrame f, Swatch paint, int seed)
        {
            MeshKit kit = f.b.kit;
            Swatch dark = PoiTones.Dark(paint);
            const int stations = 9;
            const int strakes = 4;
            Vector3 Mirror(Vector3 p, int side) => V(p.x * side, p.y, p.z);
            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = 0; i < stations; i++)
                {
                    float t0 = i / (float)stations;
                    float t1 = (i + 1f) / stations;
                    for (int k = 0; k < strakes; k++)
                    {
                        float l0 = k / (float)strakes;
                        float l1 = (k + 1f) / strakes;
                        Vector3 lap = V(0.014f, -0.004f, 0f);
                        Vector3 a = f.At(Mirror(HullPoint(t0, l0, 0f) + lap, side));
                        Vector3 b = f.At(Mirror(HullPoint(t1, l0, 0f) + lap, side));
                        Vector3 c = f.At(Mirror(HullPoint(t1, l1, 0f), side));
                        Vector3 d = f.At(Mirror(HullPoint(t0, l1, 0f), side));
                        Vector3 outward = f.rotation * V(side, k == 0 ? -1f : -0.25f, 0f);
                        Swatch tone = k == strakes - 1 ? Swatch.White : k == 0 ? Swatch.WoodDark : k == 1 ? dark : paint;
                        kit.QuadFacing(a, b, c, d, outward, tone);
                        Vector3 e = f.At(Mirror(HullPoint(t0, l0, 0f), side));
                        Vector3 g = f.At(Mirror(HullPoint(t1, l0, 0f), side));
                        if (k > 0) kit.QuadFacing(a, b, g, e, f.rotation * Vector3.down, Swatch.RootDark);
                        if (i == stations - 1 && k < strakes - 1) continue;
                        Vector3 p = f.At(Mirror(HullPoint(t0, l0, 0.045f), side));
                        Vector3 q = f.At(Mirror(HullPoint(t1, l0, 0.045f), side));
                        Vector3 s = f.At(Mirror(HullPoint(t1, l1, 0.045f), side));
                        Vector3 u = f.At(Mirror(HullPoint(t0, l1, 0.045f), side));
                        kit.QuadFacing(p, q, s, u, f.rotation * V(-side, 0.6f, 0f), k % 2 == 0 ? Swatch.PlankLight : Swatch.WoodLight);
                    }
                    Vector3 r0 = HullPoint(t0, 1f, 0f) + V(0.03f, 0f, 0f);
                    Vector3 r1 = HullPoint(t1, 1f, 0f) + V(i == stations - 1 ? 0f : 0.03f, 0f, 0f);
                    Vector3 n0 = HullPoint(t0, 1f, 0.06f);
                    Vector3 n1 = HullPoint(t1, 1f, 0.06f);
                    Vector3 rise = V(0f, 0.03f, 0f);
                    Vector3 sink = V(0f, -0.025f, 0f);
                    kit.QuadFacing(f.At(Mirror(r0 + rise, side)), f.At(Mirror(r1 + rise, side)), f.At(Mirror(n1 + rise, side)), f.At(Mirror(n0 + rise, side)), f.rotation * Vector3.up, Swatch.BarkLight);
                    kit.QuadFacing(f.At(Mirror(r0 + rise, side)), f.At(Mirror(r1 + rise, side)), f.At(Mirror(r1 + sink, side)), f.At(Mirror(r0 + sink, side)), f.rotation * V(side, 0f, 0f), Swatch.WoodDark);
                    kit.QuadFacing(f.At(Mirror(n0 + rise, side)), f.At(Mirror(n1 + rise, side)), f.At(Mirror(n1 + sink, side)), f.At(Mirror(n0 + sink, side)), f.rotation * V(-side, 0f, 0f), Swatch.WoodDark);
                    if (i % 2 == 1 && i < stations - 1)
                    {
                        System.Span<Vector3> rib = stackalloc Vector3[5];
                        for (int k = 0; k < 5; k++) rib[k] = Mirror(HullPoint(t0, k / 4f, 0.052f), side);
                        f.Pipe(0.022f, 4, Swatch.WoodDark, false, rib);
                    }
                }
            }
            const float bilge = 0.25f;
            for (int i = 0; i < stations - 1; i++)
            {
                float t0 = i / (float)stations;
                float t1 = (i + 1f) / stations;
                float w0 = HullPoint(t0, 0.36f, 0.04f).x;
                float w1 = HullPoint(t1, 0.36f, 0.04f).x;
                float y0 = Mathf.Max(bilge, HullPoint(t0, 0.3f, 0.05f).y);
                float y1 = Mathf.Max(bilge, HullPoint(t1, 0.3f, 0.05f).y);
                float z0 = Mathf.Lerp(-1.55f, 1.95f, t0);
                float z1 = Mathf.Lerp(-1.55f, 1.95f, t1);
                for (int k = 0; k < 4; k++)
                {
                    float u0 = k * 0.5f - 1f;
                    float u1 = u0 + 0.5f;
                    kit.QuadFacing(f.At(V(w0 * u0, y0, z0)), f.At(V(w0 * u1, y0, z0)), f.At(V(w1 * u1, y1, z1)), f.At(V(w1 * u0, y1, z1)), f.rotation * Vector3.up, (k & 1) == 0 ? Swatch.PlankDark : Swatch.WoodLight);
                }
            }
            System.Span<Vector2> stern = stackalloc Vector2[10];
            for (int k = 0; k < 5; k++)
            {
                Vector3 p = HullPoint(0f, k / 4f, 0f);
                stern[k] = new Vector2(p.x, p.y);
                stern[9 - k] = new Vector2(-p.x, p.y);
            }
            f.Shape(V(0f, 0f, -1.58f), PoiShapes.Pitch(-7f), 0.07f, 0.012f, Swatch.WoodLight, Swatch.PlankLight, paint, stern);
            f.Block(V(0f, HullTop(0f) + 0.012f, -1.66f), V(1.26f, 0.05f, 0.1f), 0.014f, Swatch.WoodDark);
            System.Span<Vector3> stem = stackalloc Vector3[6];
            for (int i = 0; i < 6; i++)
            {
                float t = 0.62f + i * 0.076f;
                stem[i] = i == 5 ? V(0f, HullTop(1f) + 0.09f, 1.99f) : V(0f, HullBottom(t) - 0.01f, Mathf.Lerp(-1.55f, 1.95f, t));
            }
            f.Pipe(0.034f, 5, Swatch.WoodDark, true, stem);
            f.Pipe(0.03f, 4, Swatch.WoodDark, false, stackalloc Vector3[] { V(0f, HullBottom(0f) - 0.01f, -1.55f), V(0f, HullBottom(0.2f) - 0.01f, -0.85f), V(0f, HullBottom(0.4f) - 0.01f, -0.15f), V(0f, HullBottom(0.62f) - 0.01f, 0.62f) });
            f.Lathe(V(0f, HullTop(0.9f) + 0.02f, 1.6f), 6, stackalloc Spin[] { new Spin(0.03f, 0f, Swatch.MetalDark), new Spin(0.02f, 0.02f, Swatch.MetalDark), new Spin(0.02f, 0.07f, Swatch.MetalPlate), new Spin(0.045f, 0.075f, Swatch.MetalPlate), new Spin(0f, 0.1f, Swatch.MetalLight) });
            f.Block(V(0f, HullTop(0.9f) - 0.02f, 1.58f), V(0.36f, 0.04f, 0.34f), 0.01f, Swatch.WoodLight);
        }
    }
}
