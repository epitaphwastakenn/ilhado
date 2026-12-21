using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class PoiVehicles
    {
        static readonly Vector3[] outline = new Vector3[8];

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
            PoiBuild b,
            Vector3 center,
            Vector3 axis,
            float radius,
            float width,
            Swatch tire,
            Swatch hub)
        {
            b.Rod(center - axis * (width * 0.5f), center + axis * (width * 0.5f), radius, radius, 10, tire, 0f);
            b.Rod(center + axis * (width * 0.5f - 0.01f), center + axis * (width * 0.5f + 0.03f), radius * 0.55f, radius * 0.5f, 8, hub, 0f);
            b.Rod(center - axis * (width * 0.5f - 0.01f), center - axis * (width * 0.5f + 0.03f), radius * 0.55f, radius * 0.5f, 8, hub, 0f);
        }

        public static void Car(PoiBuild b, Vector3 position, float yaw, Swatch paint, bool wreck)
        {
            Quaternion r = Pose(b, position, yaw, 0.8f, 1.35f, out float baseY);
            Vector3 o = new Vector3(position.x, baseY, position.z);
            Swatch body = wreck ? Swatch.Rust : paint;
            Swatch glass = wreck ? Swatch.ClothBlack : Swatch.Glass;
            float wheel = wreck ? 0.27f : 0.34f;
            float lift = wheel;
            using (b.Group("Carro", PartRole.Prop))
            {
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2) Wheel(b, o + r * new Vector3(sx * 0.8f, lift, sz * 1.32f), r * Vector3.right, wheel, 0.24f, Swatch.Rubber, wreck ? Swatch.Rust : Swatch.MetalLight);
                }
                b.Box(o + r * new Vector3(0f, lift + 0.3f, 0f), r, new Vector3(1.74f, 0.56f, 4.1f), body);
                b.Box(o + r * new Vector3(0f, lift + 0.36f, 2.065f), r, new Vector3(1.6f, 0.3f, 0.03f), Swatch.ClothBlack);
                for (int side = -1; side <= 1; side += 2)
                {
                    b.Box(o + r * new Vector3(side * 0.62f, lift + 0.42f, 2.105f), r, new Vector3(0.3f, 0.14f, 0.04f), wreck ? Swatch.ClothBlack : Swatch.PlasterCream);
                    b.Box(o + r * new Vector3(side * 0.62f, lift + 0.44f, -2.065f), r, new Vector3(0.3f, 0.12f, 0.04f), Swatch.Red);
                }
                for (int end = -1; end <= 1; end += 2) b.Box(o + r * new Vector3(0f, lift + 0.12f, end * 2.1f), r, new Vector3(1.84f, 0.16f, 0.14f), Swatch.MetalDark);
                float y0 = lift + 0.58f;
                float y1 = y0 + 0.5f;
                outline[0] = o + r * new Vector3(-0.72f, y0, -1.25f);
                outline[1] = o + r * new Vector3(-0.72f, y1, -0.85f);
                outline[2] = o + r * new Vector3(-0.72f, y1, 0.3f);
                outline[3] = o + r * new Vector3(-0.72f, y0, 0.95f);
                b.Extrude(outline, 4, r * Vector3.right * 1.44f, glass, glass, glass);
                b.Box(o + r * new Vector3(0f, y1 + 0.03f, -0.27f), r, new Vector3(1.5f, 0.06f, 1.24f), body);
                for (int side = -1; side <= 1; side += 2)
                {
                    float x = side * 0.745f;
                    b.Beam(o + r * new Vector3(x, y0, 0.95f), o + r * new Vector3(x, y1, 0.3f), 0.06f, 0.08f, body);
                    b.Beam(o + r * new Vector3(x, y0, -0.25f), o + r * new Vector3(x, y1, -0.25f), 0.06f, 0.1f, body);
                    b.Beam(o + r * new Vector3(x, y0, -1.25f), o + r * new Vector3(x, y1, -0.85f), 0.06f, 0.1f, body);
                    b.Box(o + r * new Vector3(side * 0.79f, y0 + 0.08f, 0.8f), r, new Vector3(0.1f, 0.08f, 0.06f), body);
                }
                if (wreck)
                {
                    b.Box(o + r * new Vector3(0.35f, lift + 0.6f, 1.5f), r * Quaternion.Euler(-8f, 0f, 0f), new Vector3(0.9f, 0.04f, 0.8f), Swatch.RockDark);
                }
                b.CollideRotated(o + r * new Vector3(0f, lift + 0.5f, 0f), r, new Vector3(1.78f, 1.0f, 4.2f));
                b.CollideRotated(o + r * new Vector3(0f, y0 + 0.25f, -0.15f), r, new Vector3(1.44f, 0.5f, 2.0f));
            }
            b.Obstacle(position + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, 0f, 1.2f), 1.1f);
            b.Obstacle(position + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, 0f, -1.2f), 1.1f);
        }

        public static void Truck(PoiBuild b, Vector3 position, float yaw, Swatch paint, bool military)
        {
            Quaternion r = Pose(b, position, yaw, 1.0f, 2.3f, out float baseY);
            Vector3 o = new Vector3(position.x, baseY, position.z);
            const float wheel = 0.48f;
            using (b.Group("Caminhao", PartRole.Prop))
            {
                float[] axles = { 2.3f, -1.0f, -2.2f };
                for (int i = 0; i < axles.Length; i++)
                {
                    for (int side = -1; side <= 1; side += 2) Wheel(b, o + r * new Vector3(side * 1.0f, wheel, axles[i]), r * Vector3.right, wheel, 0.32f, Swatch.Rubber, Swatch.MetalDark);
                }
                b.Box(o + r * new Vector3(0f, wheel + 0.18f, -0.2f), r, new Vector3(1.4f, 0.3f, 6.0f), Swatch.MetalDark);
                b.Box(o + r * new Vector3(0f, wheel + 0.95f, 2.35f), r, new Vector3(2.2f, 1.5f, 1.7f), paint);
                b.Box(o + r * new Vector3(0f, wheel + 1.32f, 3.215f), r, new Vector3(1.86f, 0.62f, 0.03f), Swatch.Glass);
                b.Box(o + r * new Vector3(0f, wheel + 0.5f, 3.25f), r, new Vector3(1.4f, 0.5f, 0.1f), Swatch.MetalDark);
                for (int side = -1; side <= 1; side += 2)
                {
                    b.Box(o + r * new Vector3(side * 0.9f, wheel + 0.55f, 3.215f), r, new Vector3(0.28f, 0.18f, 0.03f), Swatch.PlasterCream);
                    b.Box(o + r * new Vector3(side * 1.115f, wheel + 1.3f, 2.5f), r, new Vector3(0.03f, 0.5f, 0.7f), Swatch.Glass);
                    b.Box(o + r * new Vector3(side * 1.22f, wheel + 1.25f, 3.1f), r, new Vector3(0.24f, 0.3f, 0.08f), Swatch.MetalDark);
                }
                b.Box(o + r * new Vector3(0f, wheel + 0.52f, -0.95f), r, new Vector3(2.2f, 0.16f, 4.5f), paint);
                for (int side = -1; side <= 1; side += 2) b.Box(o + r * new Vector3(side * 1.12f, wheel + 0.92f, -0.95f), r, new Vector3(0.06f, 0.64f, 4.5f), paint);
                b.Box(o + r * new Vector3(0f, wheel + 0.92f, -3.17f), r, new Vector3(2.3f, 0.64f, 0.06f), paint);
                b.Box(o + r * new Vector3(0f, wheel + 0.92f, 1.27f), r, new Vector3(2.3f, 0.64f, 0.06f), paint);
                if (military)
                {
                    b.Box(o + r * new Vector3(0f, wheel + 1.75f, -0.95f), r, new Vector3(2.24f, 1.0f, 4.34f), Swatch.ClothOlive);
                    b.Rod(o + r * new Vector3(0f, wheel + 2.25f, -3.1f), o + r * new Vector3(0f, wheel + 2.25f, 1.2f), 1.12f, 1.12f, 10, Swatch.ClothOlive, 0f);
                }
                else
                {
                    using (b.Role(PartRole.Decor))
                    {
                        for (int i = 0; i < 3; i++) PoiProps.WoodCrate(b, o + r * new Vector3(-0.5f + i * 0.5f, wheel + 1.06f, -1.8f + i * 1.1f), r * Quaternion.Euler(0f, i * 17f, 0f), 0.8f, Swatch.PlankLight);
                    }
                }
                b.CollideRotated(o + r * new Vector3(0f, wheel + 0.6f, -0.2f), r, new Vector3(2.3f, 1.2f, 6.6f));
                b.CollideRotated(o + r * new Vector3(0f, wheel + 1.4f, 2.35f), r, new Vector3(2.2f, 1.6f, 1.7f));
                if (military) b.CollideRotated(o + r * new Vector3(0f, wheel + 1.9f, -0.95f), r, new Vector3(2.3f, 1.6f, 4.4f));
            }
            for (int k = -1; k <= 1; k++) b.Obstacle(position + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, 0f, k * 2.2f), 1.3f);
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
            Swatch wood = b.biome == Biome.Tundra ? Swatch.WoodDark : Swatch.WoodLight;
            Swatch dark = Swatch.WoodDark;
            using (b.Group("Carroca", PartRole.Prop))
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 hub = axle + right * (side * track);
                    SpokedWheel(b, hub, right, radius, dark, wood);
                }
                b.Rod(axle - right * (track + 0.12f), axle + right * (track + 0.12f), 0.05f, 0.05f, 6, Swatch.MetalDark, 0f);
                Vector3 bedOrigin = axle + r * new Vector3(0f, 0.05f, 0f);
                b.Box(bedOrigin + r * new Vector3(0f, 0.08f, 0f), r, new Vector3(0.24f, 0.16f, 1.9f), dark);
                b.Box(bedOrigin + r * new Vector3(0f, 0.16f + bedHeight * 0.5f, 0f), r, new Vector3(1.36f, bedHeight, 2.0f), wood);
                for (int side = -1; side <= 1; side += 2)
                {
                    b.Box(bedOrigin + r * new Vector3(side * 0.65f, 0.47f, 0f), r, new Vector3(0.06f, 0.42f, 2.0f), wood);
                    for (int k = -1; k <= 1; k++) b.Box(bedOrigin + r * new Vector3(side * 0.71f, 0.42f, k * 0.92f), r, new Vector3(0.06f, 0.56f, 0.08f), dark);
                }
                b.Box(bedOrigin + r * new Vector3(0f, 0.47f, -0.97f), r, new Vector3(1.24f, 0.42f, 0.06f), wood);
                b.Box(bedOrigin + r * new Vector3(0f, 0.38f, 0.97f), r, new Vector3(1.24f, 0.24f, 0.06f), wood);
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 from = bedOrigin + r * new Vector3(side * 0.44f, 0.22f, 0.7f);
                    Vector3 to = bedOrigin + r * new Vector3(side * 0.36f, 0.06f, 0.92f + shaft);
                    b.Rod(from, to, 0.05f, 0.04f, 6, dark, 0f);
                }
                b.Rod(bedOrigin + r * new Vector3(-0.42f, 0.14f, 1.9f), bedOrigin + r * new Vector3(0.42f, 0.14f, 1.9f), 0.035f, 0.035f, 6, dark, 0f);
                Vector3 floor = bedOrigin + r * new Vector3(0f, 0.16f + bedHeight, 0f);
                switch (cargo)
                {
                    case 1:
                        using (b.Role(PartRole.Decor))
                        {
                            PoiProps.WoodCrate(b, floor + r * new Vector3(-0.28f, 0.28f, -0.4f), r, 0.56f, Swatch.PlankLight);
                            PoiProps.WoodCrate(b, floor + r * new Vector3(0.3f, 0.25f, 0.1f), r * Quaternion.Euler(0f, 20f, 0f), 0.5f, Swatch.PlankDark);
                            b.Blob(floor + r * new Vector3(-0.2f, 0.2f, 0.55f), new Vector3(0.28f, 0.2f, 0.22f), 0.1f, Swatch.Canvas);
                        }
                        break;
                    case 2:
                        using (b.Role(PartRole.Decor))
                        {
                            for (int i = 0; i < 3; i++) b.Blob(floor + r * new Vector3(-0.3f + i * 0.3f, 0.15f, -0.5f + i * 0.42f), new Vector3(0.18f, 0.12f, 0.18f), 0.2f, b.Pick(Swatch.ClothOrange, Swatch.Berry, Swatch.LeafLight, Swatch.ClothYellow));
                            b.Box(floor + r * new Vector3(0f, 0.06f, 0f), r, new Vector3(1.16f, 0.12f, 1.8f), Swatch.Canvas);
                        }
                        break;
                    default:
                        using (b.Role(PartRole.Decor)) b.Box(floor + r * new Vector3(0f, 0.28f, 0f), r, new Vector3(1.18f, 0.56f, 1.84f), Swatch.Hay);
                        b.Blob(floor + r * new Vector3(0f, 0.58f, 0f), new Vector3(0.58f, 0.24f, 0.86f), 0.15f, Swatch.HayDark);
                        break;
                }
                b.CollideRotated(bedOrigin + r * new Vector3(0f, 0.3f, 0.3f), r, new Vector3(1.6f, 1.0f, 2.6f));
            }
            b.Obstacle(position, 1.3f);
            b.Obstacle(position + heading * new Vector3(0f, 0f, 2.0f), 0.6f);
        }

        public static void SpokedWheel(PoiBuild b, Vector3 hub, Vector3 axis, float radius, Swatch rim, Swatch spoke)
        {
            Vector3 up = Vector3.up;
            Vector3 forward = Vector3.Cross(axis, up).normalized;
            const int segments = 12;
            const float band = 0.09f;
            const float width = 0.09f;
            float chord = 2f * radius * Mathf.Sin(Mathf.PI / segments) + 0.02f;
            for (int i = 0; i < segments; i++)
            {
                float angle = (i + 0.5f) * Mathf.PI * 2f / segments;
                Vector3 radial = up * Mathf.Cos(angle) + forward * Mathf.Sin(angle);
                Vector3 tangent = Vector3.Cross(axis, radial).normalized;
                Quaternion rotation = Quaternion.LookRotation(tangent, radial);
                b.Box(hub + radial * (radius - band * 0.5f), rotation, new Vector3(width, band, chord), rim);
            }
            b.Rod(hub - axis * 0.11f, hub + axis * 0.11f, 0.11f, 0.11f, 8, rim, 0f);
            for (int i = 0; i < 8; i++)
            {
                float angle = i * Mathf.PI * 2f / 8f;
                Vector3 radial = up * Mathf.Cos(angle) + forward * Mathf.Sin(angle);
                b.Beam(hub + radial * 0.09f, hub + radial * (radius - band + 0.01f), 0.045f, 0.045f, spoke);
            }
        }

        public static void Tractor(PoiBuild b, Vector3 position, float yaw, Swatch paint)
        {
            Quaternion r = Pose(b, position, yaw, 0.8f, 1.1f, out float baseY);
            Vector3 o = new Vector3(position.x, baseY, position.z);
            using (b.Group("Trator", PartRole.Prop))
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    Wheel(b, o + r * new Vector3(side * 0.85f, 0.72f, -0.75f), r * Vector3.right, 0.72f, 0.42f, Swatch.Rubber, Swatch.ClothYellow);
                    Wheel(b, o + r * new Vector3(side * 0.7f, 0.42f, 1.35f), r * Vector3.right, 0.42f, 0.26f, Swatch.Rubber, Swatch.ClothYellow);
                }
                b.Box(o + r * new Vector3(0f, 0.95f, 0.75f), r, new Vector3(0.82f, 0.72f, 1.6f), paint);
                b.Box(o + r * new Vector3(0f, 0.6f, 0.2f), r, new Vector3(0.6f, 0.4f, 2.4f), Swatch.MetalDark);
                b.Rod(o + r * new Vector3(-0.86f, 0.72f, -0.75f), o + r * new Vector3(0.86f, 0.72f, -0.75f), 0.07f, 0.07f, 6, Swatch.MetalDark, 0f);
                b.Rod(o + r * new Vector3(-0.72f, 0.5f, 1.35f), o + r * new Vector3(0.72f, 0.5f, 1.35f), 0.06f, 0.06f, 6, Swatch.MetalDark, 0f);
                b.Box(o + r * new Vector3(0f, 0.97f, 1.575f), r, new Vector3(0.7f, 0.56f, 0.06f), Swatch.ClothBlack);
                b.Frustum(o + r * new Vector3(0.25f, 1.3f, 1.0f), 0.06f, 0.05f, 0.9f, 6, Swatch.MetalDark);
                b.Box(o + r * new Vector3(0f, 0.8f, -0.75f), r, new Vector3(1.18f, 0.52f, 0.9f), paint);
                b.Box(o + r * new Vector3(0f, 1.15f, -0.8f), r, new Vector3(0.18f, 0.2f, 0.18f), Swatch.MetalDark);
                b.Box(o + r * new Vector3(0f, 1.3f, -0.8f), r, new Vector3(0.52f, 0.12f, 0.46f), Swatch.ClothBlack);
                b.Box(o + r * new Vector3(0f, 1.56f, -1.0f), r, new Vector3(0.52f, 0.44f, 0.1f), Swatch.ClothBlack);
                b.Rod(o + r * new Vector3(0f, 1.2f, -0.05f), o + r * new Vector3(0f, 1.62f, -0.36f), 0.03f, 0.03f, 5, Swatch.MetalDark, 0f);
                b.Rod(o + r * new Vector3(-0.2f, 1.6f, -0.4f), o + r * new Vector3(0.2f, 1.6f, -0.3f), 0.025f, 0.025f, 6, Swatch.ClothBlack, 0f);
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
            float keel = afloat ? water - 0.22f : Mathf.Max(ground + 0.01f, b.GroundAt(position.x, position.z) - 0.06f);
            Vector3 o = new Vector3(position.x, keel, position.z);
            float[] z = { -1.55f, -0.9f, 0f, 0.9f, 1.55f, 1.95f };
            float[] half = { 0.6f, 0.74f, 0.78f, 0.66f, 0.38f, 0.02f };
            float[] bottom = { 0.18f, 0.04f, 0f, 0.06f, 0.2f, 0.42f };
            const float top = 0.66f;
            int start = b.triangleCursor;
            for (int i = 0; i + 1 < z.Length; i++)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 a0 = o + r * new Vector3(side * half[i], top, z[i]);
                    Vector3 a1 = o + r * new Vector3(side * half[i + 1], top, z[i + 1]);
                    Vector3 c0 = o + r * new Vector3(side * half[i] * 0.72f, bottom[i] + 0.12f, z[i]);
                    Vector3 c1 = o + r * new Vector3(side * half[i + 1] * 0.72f, bottom[i + 1] + 0.12f, z[i + 1]);
                    Vector3 k0 = o + r * new Vector3(0f, bottom[i], z[i]);
                    Vector3 k1 = o + r * new Vector3(0f, bottom[i + 1], z[i + 1]);
                    Vector3 outward = r * new Vector3(side, -0.3f, 0f);
                    b.kit.QuadFacing(a0, a1, c1, c0, outward, paint);
                    b.kit.QuadFacing(c0, c1, k1, k0, r * new Vector3(side * 0.4f, -1f, 0f), PoiStyles.Darker(paint) == paint ? Swatch.WoodDark : PoiStyles.Darker(paint));
                    Vector3 i0 = o + r * new Vector3(side * (half[i] - 0.06f), top, z[i]);
                    Vector3 i1 = o + r * new Vector3(side * (half[i + 1] - 0.06f), top, z[i + 1]);
                    Vector3 f0 = o + r * new Vector3(side * (half[i] - 0.08f) * 0.7f, bottom[i] + 0.2f, z[i]);
                    Vector3 f1 = o + r * new Vector3(side * (half[i + 1] - 0.08f) * 0.7f, bottom[i + 1] + 0.2f, z[i + 1]);
                    if (half[i + 1] > 0.1f) b.kit.QuadFacing(i0, i1, f1, f0, r * new Vector3(-side, 0.4f, 0f), Swatch.PlankLight);
                    b.kit.QuadFacing(a0, a1, i1, i0, r * Vector3.up, Swatch.WoodDark);
                }
                Vector3 l0 = o + r * new Vector3(-(half[i] - 0.08f) * 0.7f, bottom[i] + 0.2f, z[i]);
                Vector3 l1 = o + r * new Vector3(-(half[i + 1] - 0.08f) * 0.7f, bottom[i + 1] + 0.2f, z[i + 1]);
                Vector3 m0 = o + r * new Vector3((half[i] - 0.08f) * 0.7f, bottom[i] + 0.2f, z[i]);
                Vector3 m1 = o + r * new Vector3((half[i + 1] - 0.08f) * 0.7f, bottom[i + 1] + 0.2f, z[i + 1]);
                if (half[i + 1] > 0.1f) b.kit.QuadFacing(l0, l1, m1, m0, r * Vector3.up, Swatch.PlankDark);
            }
            outline[0] = o + r * new Vector3(-half[0] + 0.07f, top - 0.04f, z[0]);
            outline[1] = o + r * new Vector3(half[0] - 0.07f, top - 0.04f, z[0]);
            outline[2] = o + r * new Vector3(half[0] * 0.72f, bottom[0] + 0.12f, z[0]);
            outline[3] = o + r * new Vector3(0f, bottom[0], z[0]);
            outline[4] = o + r * new Vector3(-half[0] * 0.72f, bottom[0] + 0.12f, z[0]);
            using (b.Group("Barco", afloat ? PartRole.Floating : PartRole.Prop))
            {
                b.NoteRange(start, PartShape.Box, o + r * new Vector3(0f, top * 0.5f, 0.15f), r, new Vector3(0.7f, top * 0.5f, 1.75f), paint);
                b.Extrude(outline, 5, r * Vector3.forward * 0.06f, paint, Swatch.PlankLight, paint);
                for (int k = 0; k < 2; k++) b.Box(o + r * new Vector3(0f, top - 0.16f, -0.55f + k * 1.0f), r, new Vector3((k == 0 ? 1.36f : 1.4f), 0.05f, 0.28f), Swatch.WoodLight);
                for (int side = -1; side <= 1; side += 2) b.Rod(o + r * new Vector3(side * 0.42f, top + 0.03f, -1.2f), o + r * new Vector3(side * 0.25f, top - 0.02f, 1.3f), 0.03f, 0.03f, 5, Swatch.WoodLight, 0f);
                b.CollideRotated(o + r * new Vector3(0f, top * 0.5f, 0.1f), r, new Vector3(1.4f, top, 3.3f));
            }
            if (afloat && WaterFx.instance != null && WaterFx.instance.boatLid != null) b.Place(WaterFx.instance.boatLid, o + Vector3.up * (top - 0.03f), yaw);
            b.Obstacle(position, 1.4f);
        }
    }
}
