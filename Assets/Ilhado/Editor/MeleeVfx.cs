using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static partial class ArsenalVfx
    {
        public static Material BladeMaterial() => Lamps("Laminas", 0.5f, 1f, Swatch.CoreBlue, Swatch.ToxicGlow, Swatch.LightBlade, Swatch.LightBladeGreen, Swatch.LightBladeRed);
    }

    public static partial class MeleeVfx
    {
        const string folder = WeaponVfx.vfxFolder + "/Laminas";
        const string libraryPath = AssetPaths.root + "/Resources/" + MeleeLibrary.resourcePath + ".asset";

        static readonly Color blue = new Color(0.16f, 0.4f, 1f, 1f);
        static readonly Color green = new Color(0.14f, 0.95f, 0.3f, 1f);
        static readonly Color red = new Color(1f, 0.12f, 0.08f, 1f);
        static readonly Color hero = new Color(0.45f, 0.86f, 1f, 1f);

        public static void Run()
        {
            Material particle = BuildKit.Load<Material>(AssetPaths.particleMaterial);
            var library = ScriptableObject.CreateInstance<MeleeLibrary>();
            library.name = MeleeLibrary.resourcePath;
            library.ribbon = Ribbon();
            library.glows = new[] { Glow("Azul", "lamina_azul", blue), Glow("Verde", "lamina_verde", green), Glow("Vermelha", "lamina_vermelha", red), HeroGlow() };
            library.cutSpark = CutSpark();
            library.lightSpark = LightSpark();
            library.parrySpark = ParrySpark();
            library.blockSpark = BlockSpark();
            library.chargeGlint = ChargeGlint();
            library.slamDust = SlamDust(particle);
            library.lightRing = LightRing();
            library.venomHit = VenomHit(particle);
            library.venomBurst = VenomBurst(particle);
            library.venomCloud = VenomCloud(particle);
            library.wave = Wave(particle);
            BuildKit.SaveAsset(library, libraryPath);
        }

        static GameObject Root(string name, float lifetime)
        {
            GameObject root = BuildKit.NewObject(name);
            if (lifetime > 0f) root.AddComponent<VfxPlayer>().lifetime = lifetime;
            return root;
        }

        static GameObject Save(GameObject root, string name) => BuildKit.SavePrefab(root, folder + "/" + name + ".prefab");

        static SlashRibbon Ribbon()
        {
            GameObject root = Root("Rastro", 0f);
            MeshRenderer body = BuildKit.AddMesh(root, null, WeaponFxMaterials.BladeTrail(), false);
            body.lightProbeUsage = LightProbeUsage.Off;
            body.reflectionProbeUsage = ReflectionProbeUsage.Off;
            var ribbon = root.AddComponent<SlashRibbon>();
            ribbon.body = body;
            ribbon.filter = root.GetComponent<MeshFilter>();
            return Save(root, "Rastro").GetComponent<SlashRibbon>();
        }

        static LineRenderer Line(Transform parent, string name, Color color, float low, float high)
        {
            GameObject host = BuildKit.NewObject(name, parent);
            var line = host.AddComponent<LineRenderer>();
            line.sharedMaterial = WeaponFxMaterials.BladeHalo();
            line.useWorldSpace = false;
            line.positionCount = 2;
            line.SetPosition(0, new Vector3(0f, low, 0f));
            line.SetPosition(1, new Vector3(0f, high, 0f));
            line.widthCurve = AnimationCurve.Constant(0f, 1f, 1f);
            line.numCapVertices = 0;
            line.alignment = LineAlignment.View;
            line.textureMode = LineTextureMode.Stretch;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.lightProbeUsage = LightProbeUsage.Off;
            line.reflectionProbeUsage = ReflectionProbeUsage.Off;
            var tint = new Gradient();
            tint.SetKeys(new[] { new GradientColorKey(color, 0f), new GradientColorKey(color, 1f) }, new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(color.a, 0.07f), new GradientAlphaKey(color.a, 0.95f), new GradientAlphaKey(0f, 1f) });
            line.colorGradient = tint;
            line.positionCount = BladeGlow.stops;
            for (int i = 0; i < BladeGlow.stops; i++) line.SetPosition(i, new Vector3(0f, Mathf.Lerp(low, high, BladeGlow.Stops(i)), 0f));
            return line;
        }

        static Light Lamp(Transform parent, Color color, float height, float range, float power)
        {
            GameObject host = BuildKit.NewObject("Luz", parent);
            host.transform.localPosition = new Vector3(0f, height, 0f);
            var lamp = host.AddComponent<Light>();
            lamp.type = LightType.Point;
            lamp.color = color;
            lamp.range = range;
            lamp.intensity = power;
            lamp.shadows = LightShadows.None;
            return lamp;
        }

        static Material Core(string name, Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null) throw new System.InvalidOperationException("[Builder] Shader URP Unlit ausente para " + name);
            var material = new Material(shader) { name = name };
            Color hot = Color.Lerp(color, Color.white, 0.68f) * 2f;
            hot.a = 1f;
            material.SetColor("_BaseColor", hot);
            return BuildKit.SaveAsset(material, WeaponFxMaterials.folder + "/" + name + ".mat");
        }

        static SoundLoop Hum(GameObject root, float pitch)
        {
            GameObject host = BuildKit.NewObject("Zumbido", root.transform);
            host.transform.localPosition = new Vector3(0f, 0.4f, 0f);
            var hum = host.AddComponent<SoundLoop>();
            hum.sound = SfxId.LightHum;
            hum.pitch = pitch;
            hum.volume = 0.5f;
            hum.fadeIn = 0.2f;
            return hum;
        }

        static BladeGlow Glow(string label, string id, Color color)
        {
            GameObject root = Root("Brilho" + label, 0f);
            var glow = root.AddComponent<BladeGlow>();
            BlenderPart blade = BlenderModel.Load("MELEE/" + id).Part("Fio");
            Mesh mesh = BuildKit.SaveMesh(blade.ToMesh(id + "_fio"), WeaponBuilder.meshFolder + "/" + id + "_fio.asset");
            GameObject core = BuildKit.NewObject("Fio", root.transform);
            core.transform.localPosition = blade.pivot;
            glow.coreBody = BuildKit.AddMesh(core, mesh, Core("LaminaNucleo" + label, color), false);
            glow.core = core.transform;
            glow.from = blade.pivot.y;
            glow.to = 0.985f;
            Color near = color;
            near.a = 0.95f;
            Color far = color;
            far.a = 0.26f;
            glow.halo = Line(root.transform, "Halo", near, glow.from, glow.to);
            glow.haze = Line(root.transform, "Nevoa", far, glow.from, glow.to);
            glow.haloWidth = 0.105f;
            glow.hazeWidth = 0.32f;
            glow.lamp = Lamp(root.transform, color, 0.72f, 6f, 0.8f);
            glow.brightness = 0.8f;
            glow.hum = Hum(root, 1f);
            return Save(root, "Brilho" + label).GetComponent<BladeGlow>();
        }

        static BladeGlow HeroGlow()
        {
            GameObject root = Root("BrilhoHeroi", 0f);
            var glow = root.AddComponent<BladeGlow>();
            glow.extends = false;
            glow.from = 0.16f;
            glow.to = 0.95f;
            Color near = hero;
            near.a = 0.26f;
            glow.halo = Line(root.transform, "Halo", near, glow.from, glow.to);
            glow.haloWidth = 0.2f;
            glow.lamp = Lamp(root.transform, hero, 0.55f, 4f, 0.9f);
            glow.brightness = 0.9f;
            Material add = WeaponFxMaterials.Glow();
            ParticleSystem motes = WeaponVfx.Burst(root.transform, add, new WeaponBurst { name = "Fagulhas", material = add, loop = true, rate = 14f, count = 1, lifetime = new Vector2(0.5f, 0.9f), speed = new Vector2(0.02f, 0.12f), size = new Vector2(0.014f, 0.03f), colorA = Swatch.CoreBlue, colorB = Swatch.White, gravity = -0.03f, shape = ParticleSystemShapeType.Box, shapeRadius = 0.05f, position = new Vector3(0f, 0.55f, 0f), fadeOut = true, maxSize = 0.03f });
            ParticleSystem.ShapeModule shape = motes.shape;
            shape.scale = new Vector3(0.05f, 0.75f, 0.08f);
            ParticleSystem.MainModule main = motes.main;
            main.playOnAwake = true;
            glow.motes = motes;
            return Save(root, "BrilhoHeroi").GetComponent<BladeGlow>();
        }

        static WeaponBurst Streaks(int count, Vector2 speed, Vector2 size, Swatch a, Swatch b, float angle, Vector2 life) => new WeaponBurst { name = "Riscos", material = WeaponFxMaterials.Additive(), count = count, lifetime = life, speed = speed, size = size, colorA = a, colorB = b, gravity = 0.9f, shape = ParticleSystemShapeType.Cone, shapeAngle = angle, shapeRadius = 0.02f, stretch = true, lengthScale = 2.8f, velocityScale = 0.03f, fadeOut = true, maxSize = 0.09f };

        static WeaponBurst Flash(Vector2 size, Swatch a, Swatch b, Vector2 life, float most) => new WeaponBurst { name = "Clarao", material = WeaponFxMaterials.Glow(), count = 1, lifetime = life, speed = Vector2.zero, size = size, colorA = a, colorB = b, shapeRadius = 0.001f, fadeOut = true, maxSize = most };

        static void Add(GameObject root, WeaponBurst burst) => WeaponVfx.Burst(root.transform, burst.material, burst);

        static GameObject CutSpark()
        {
            GameObject root = Root("Corte", 0.5f);
            Add(root, Streaks(7, new Vector2(2.5f, 6.5f), new Vector2(0.012f, 0.02f), Swatch.White, Swatch.SnowShadow, 65f, new Vector2(0.07f, 0.17f)));
            Add(root, Flash(new Vector2(0.24f, 0.34f), Swatch.White, Swatch.Flash, new Vector2(0.04f, 0.06f), 0.2f));
            return Save(root, "Corte");
        }

        static GameObject LightSpark()
        {
            GameObject root = Root("CorteLuz", 0.7f);
            Add(root, Streaks(18, new Vector2(3f, 9f), new Vector2(0.01f, 0.018f), Swatch.HotSpark, Swatch.White, 70f, new Vector2(0.12f, 0.36f)));
            Add(root, Flash(new Vector2(0.4f, 0.55f), Swatch.White, Swatch.Flash, new Vector2(0.05f, 0.08f), 0.28f));
            WeaponVfx.FlashLight(root.transform, 4.5f, 5f, new Color(1f, 0.85f, 0.6f, 1f), 0.12f);
            return Save(root, "CorteLuz");
        }

        static GameObject ParrySpark()
        {
            GameObject root = Root("Aparar", 0.8f);
            Add(root, Streaks(30, new Vector2(4f, 12f), new Vector2(0.012f, 0.024f), Swatch.Gold, Swatch.White, 80f, new Vector2(0.14f, 0.42f)));
            Add(root, Flash(new Vector2(0.9f, 1.1f), Swatch.Flash, Swatch.White, new Vector2(0.09f, 0.12f), 0.5f));
            WeaponVfx.FlashLight(root.transform, 7f, 9f, new Color(1f, 0.88f, 0.55f, 1f), 0.2f);
            return Save(root, "Aparar");
        }

        static GameObject BlockSpark()
        {
            GameObject root = Root("Bloqueio", 0.6f);
            Add(root, Streaks(12, new Vector2(2.5f, 7f), new Vector2(0.01f, 0.018f), Swatch.HotSpark, Swatch.Flash, 60f, new Vector2(0.1f, 0.26f)));
            Add(root, Flash(new Vector2(0.3f, 0.4f), Swatch.Flash, Swatch.White, new Vector2(0.04f, 0.06f), 0.24f));
            return Save(root, "Bloqueio");
        }

        static GameObject ChargeGlint()
        {
            GameObject root = Root("Carregado", 0.6f);
            WeaponBurst star = Flash(new Vector2(0.34f, 0.4f), Swatch.White, Swatch.Flash, new Vector2(0.16f, 0.2f), 0.3f);
            star.local = true;
            Add(root, star);
            WeaponBurst motes = Streaks(12, new Vector2(1.2f, 2.6f), new Vector2(0.008f, 0.013f), Swatch.White, Swatch.CoreBlue, 180f, new Vector2(0.14f, 0.26f));
            motes.shape = ParticleSystemShapeType.Sphere;
            motes.gravity = 0f;
            motes.local = true;
            Add(root, motes);
            return Save(root, "Carregado");
        }

        static GameObject SlamDust(Material particle)
        {
            GameObject root = Root("Impacto", 1.6f);
            WeaponVfx.Burst(root.transform, particle, new WeaponBurst { name = "Dust", material = WeaponFxMaterials.Smoke(), haze = true, spin = true, count = 26, lifetime = new Vector2(0.45f, 0.95f), speed = new Vector2(3f, 6.5f), size = new Vector2(0.5f, 0.95f), colorA = Swatch.Dirt, colorB = Swatch.StoneDust, gravity = -0.02f, shape = ParticleSystemShapeType.Circle, shapeRadius = 0.5f, hazeAlpha = 0.5f, grow = 1.9f, maxSize = 0.35f });
            WeaponVfx.Burst(root.transform, particle, new WeaponBurst { name = "Pedras", count = 18, lifetime = new Vector2(0.5f, 0.9f), speed = new Vector2(3f, 7f), size = new Vector2(0.06f, 0.15f), colorA = Swatch.RockMid, colorB = Swatch.Dirt, gravity = 2.2f, shape = ParticleSystemShapeType.Cone, shapeAngle = 52f, shapeRadius = 0.6f, spin = true, maxSize = 0.1f });
            WeaponBurst ring = Streaks(34, new Vector2(8f, 11f), new Vector2(0.03f, 0.05f), Swatch.Flash, Swatch.StoneDust, 4f, new Vector2(0.14f, 0.24f));
            ring.shape = ParticleSystemShapeType.Circle;
            ring.shapeRadius = 0.6f;
            ring.gravity = 0f;
            Add(root, ring);
            return Save(root, "Impacto");
        }

        static GameObject LightRing()
        {
            GameObject root = Root("AnelLuz", 0.9f);
            WeaponBurst ring = Streaks(90, new Vector2(12f, 15f), new Vector2(0.018f, 0.034f), Swatch.CoreBlue, Swatch.LightBlade, 4f, new Vector2(0.2f, 0.32f));
            ring.material = WeaponFxMaterials.BladeTrail();
            ring.shape = ParticleSystemShapeType.Circle;
            ring.shapeRadius = 0.7f;
            ring.gravity = 0f;
            ring.lengthScale = 3.6f;
            Add(root, ring);
            WeaponVfx.FlashLight(root.transform, 8f, 7f, hero, 0.26f);
            return Save(root, "AnelLuz");
        }

        static GameObject VenomHit(Material particle)
        {
            GameObject root = Root("Veneno", 0.8f);
            WeaponVfx.Burst(root.transform, particle, new WeaponBurst { name = "Gotas", count = 10, lifetime = new Vector2(0.2f, 0.45f), speed = new Vector2(1.5f, 4f), size = new Vector2(0.03f, 0.06f), colorA = Swatch.ToxicGlow, colorB = Swatch.ToxicDark, gravity = 1.7f, shape = ParticleSystemShapeType.Cone, shapeAngle = 55f, shapeRadius = 0.03f, spin = true, maxSize = 0.08f });
            Add(root, Flash(new Vector2(0.24f, 0.32f), Swatch.ToxicGlow, Swatch.ToxicLight, new Vector2(0.06f, 0.09f), 0.2f));
            return Save(root, "Veneno");
        }

        static GameObject VenomBurst(Material particle)
        {
            GameObject root = Root("Estouro", 1.8f);
            WeaponVfx.Burst(root.transform, particle, new WeaponBurst { name = "Nuvem", material = WeaponFxMaterials.Smoke(), haze = true, spin = true, count = 16, lifetime = new Vector2(0.6f, 1.3f), speed = new Vector2(1f, 3.2f), size = new Vector2(0.6f, 1.1f), colorA = Swatch.ToxicGlow, colorB = Swatch.ToxicDark, gravity = -0.04f, shapeRadius = 0.3f, hazeAlpha = 0.6f, grow = 1.8f, maxSize = 0.4f });
            WeaponVfx.Burst(root.transform, particle, new WeaponBurst { name = "Gotas", count = 30, lifetime = new Vector2(0.4f, 0.8f), speed = new Vector2(3f, 7f), size = new Vector2(0.05f, 0.11f), colorA = Swatch.ToxicGlow, colorB = Swatch.ToxicLight, gravity = 1.9f, shapeRadius = 0.2f, spin = true, maxSize = 0.1f });
            Add(root, Flash(new Vector2(1.2f, 1.5f), Swatch.ToxicGlow, Swatch.ToxicLight, new Vector2(0.1f, 0.14f), 0.5f));
            WeaponVfx.FlashLight(root.transform, 6f, 6f, new Color(0.5f, 1f, 0.3f, 1f), 0.25f);
            return Save(root, "Estouro");
        }

        static GameObject VenomCloud(Material particle)
        {
            GameObject root = Root("Poca", 5.2f);
            for (int i = 0; i < 3; i++) WeaponVfx.Burst(root.transform, particle, new WeaponBurst { name = "Bafo" + i, material = WeaponFxMaterials.Smoke(), haze = true, spin = true, count = 4, delay = i * 1.35f, lifetime = new Vector2(1.5f, 2.1f), speed = new Vector2(0.05f, 0.22f), size = new Vector2(0.7f, 1.15f), colorA = Swatch.ToxicGlow, colorB = Swatch.ToxicDark, gravity = -0.012f, shape = ParticleSystemShapeType.Circle, shapeRadius = 0.7f, shapeRotation = new Vector3(90f, 0f, 0f), position = new Vector3(0f, 0.2f, 0f), hazeAlpha = 0.4f, grow = 1.5f, maxSize = 0.4f });
            for (int i = 0; i < 3; i++) WeaponVfx.Burst(root.transform, particle, new WeaponBurst { name = "Bolhas" + i, count = 5, delay = 0.2f + i * 1.3f, lifetime = new Vector2(0.6f, 1.1f), speed = new Vector2(0.2f, 0.6f), size = new Vector2(0.03f, 0.07f), colorA = Swatch.ToxicGlow, colorB = Swatch.ToxicLight, gravity = -0.12f, shape = ParticleSystemShapeType.Circle, shapeRadius = 0.6f, shapeRotation = new Vector3(90f, 0f, 0f), maxSize = 0.05f });
            return Save(root, "Poca");
        }

        static Mesh Crescent()
        {
            const int steps = 26;
            const float spread = 78f;
            var points = new Vector3[(steps + 1) * 4];
            var colors = new Color[points.Length];
            var triangles = new int[steps * 24];
            int index = 0;
            for (int i = 0; i <= steps; i++)
            {
                float k = i / (float)steps * 2f - 1f;
                float angle = k * spread * Mathf.Deg2Rad;
                float body = Mathf.Sqrt(Mathf.Max(0f, 1f - k * k));
                var ray = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
                Vector3 back = Vector3.back * 0.45f;
                points[i * 4] = ray * 1.02f + back;
                points[i * 4 + 1] = ray * (1.02f - 0.13f * body) + back + Vector3.up * (0.06f * body);
                points[i * 4 + 2] = ray * (1.02f - 0.5f * body) + back;
                points[i * 4 + 3] = ray * (1.02f - 0.13f * body) + back + Vector3.down * (0.06f * body);
                colors[i * 4] = new Color(0.82f, 0.97f, 1f, 1f);
                colors[i * 4 + 1] = colors[i * 4 + 3] = new Color(0.34f, 0.74f, 1f, 0.9f);
                colors[i * 4 + 2] = new Color(0.1f, 0.34f, 1f, 0f);
                if (i == steps) break;
                for (int side = 0; side < 4; side++)
                {
                    int a = i * 4 + side, b = i * 4 + (side + 1) % 4;
                    triangles[index++] = a;
                    triangles[index++] = b;
                    triangles[index++] = a + 4;
                    triangles[index++] = b;
                    triangles[index++] = b + 4;
                    triangles[index++] = a + 4;
                }
            }
            var mesh = new Mesh { name = "MeiaLua", vertices = points, colors = colors, triangles = triangles };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return BuildKit.SaveMesh(mesh, WeaponFxMaterials.meshFolder + "/MeiaLua.asset");
        }

        static BladeWave Wave(Material particle)
        {
            GameObject root = Root("MeiaLua", 0f);
            var wave = root.AddComponent<BladeWave>();
            GameObject body = BuildKit.NewObject("Corpo", root.transform);
            BuildKit.AddMesh(body, Crescent(), WeaponFxMaterials.BladeTrail(), false);
            wave.crescent = body.transform;
            Material glow = WeaponFxMaterials.Glow();
            ParticleSystem dust = WeaponVfx.Burst(root.transform, glow, new WeaponBurst { name = "Fagulhas", material = glow, loop = true, rate = 70f, count = 1, lifetime = new Vector2(0.18f, 0.4f), speed = new Vector2(0.1f, 0.9f), size = new Vector2(0.03f, 0.07f), colorA = Swatch.CoreBlue, colorB = Swatch.White, shapeRadius = 0.6f, fadeOut = true, maxSize = 0.05f });
            wave.systems = new[] { dust };
            wave.lamp = Lamp(root.transform, hero, 0f, 6f, 2.4f);
            wave.burst = LightBurst();
            return Save(root, "MeiaLua").GetComponent<BladeWave>();
        }

        static GameObject LightBurst()
        {
            GameObject root = Root("MeiaLuaFim", 0.7f);
            Add(root, Streaks(22, new Vector2(3f, 9f), new Vector2(0.02f, 0.035f), Swatch.CoreBlue, Swatch.White, 75f, new Vector2(0.14f, 0.34f)));
            Add(root, Flash(new Vector2(0.9f, 1.1f), Swatch.CoreBlue, Swatch.White, new Vector2(0.08f, 0.11f), 0.4f));
            return Save(root, "MeiaLuaFim");
        }
    }
}
