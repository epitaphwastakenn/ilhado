using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class BuildingBuilder
    {
        const string fxMaterials = AssetPaths.materials + "/Fx/";
        const float dustFrames = 0.74f;

        sealed class Rubble
        {
            public Mesh mesh;
            public Vector2 grain;
            public Color light;
            public Color dark;
            public Color dust;
            public bool sparks;
        }

        static void LoadRubble(Context context)
        {
            context.chunk = BuildKit.SaveMesh(ChunkKit(), meshFolder + "/lasca.asset");
            context.plank = BuildKit.SaveMesh(SliverKit(0.045f, 0.11f), meshFolder + "/lasca_tabua.asset");
            context.plate = BuildKit.SaveMesh(SliverKit(0.028f, 0.36f), meshFolder + "/lasca_chapa.asset");
            context.dust = BuildKit.Load<Material>(fxMaterials + "FxDustLit.mat");
            context.rubble = BuildKit.Load<Material>(fxMaterials + "FxChunk.mat");
            context.spark = BuildKit.Load<Material>(fxMaterials + "FxSparkHot.mat");
            context.glint = BuildKit.Load<Material>(fxMaterials + "FxEmberHot.mat");
        }

        static MeshKit ChunkKit()
        {
            var kit = new MeshKit();
            kit.Blob(Vector3.zero, new Vector3(0.5f, 0.42f, 0.46f), 0, 0.25f, 5, Swatch.White);
            return kit;
        }

        static MeshKit SliverKit(float height, float depth)
        {
            var kit = new MeshKit();
            var edge = new[] { new Vector3(-0.5f, 0f, -depth), new Vector3(0.36f, 0f, -depth), new Vector3(0.5f, 0f, depth * -0.2f), new Vector3(0.3f, 0f, depth), new Vector3(-0.38f, 0f, depth), new Vector3(-0.5f, 0f, depth * 0.35f) };
            Vector3 up = Vector3.up * height;
            for (int i = 0; i < edge.Length; i++)
            {
                Vector3 a = edge[i];
                Vector3 b = edge[(i + 1) % edge.Length];
                kit.QuadFacing(a - up, b - up, b + up, a + up, (a + b) * 0.5f, Swatch.White);
                if (i == 0 || i == edge.Length - 1) continue;
                kit.TriangleFacing(edge[0] + up, a + up, b + up, Vector3.up, Swatch.White);
                kit.TriangleFacing(edge[0] - up, a - up, b - up, Vector3.down, Swatch.White);
            }
            return kit;
        }

        static Rubble TierRubble(Context context, BuildTier tier)
        {
            switch (tier)
            {
                case BuildTier.Stone: return new Rubble { mesh = context.chunk, grain = new Vector2(0.12f, 0.36f), light = Palette.ColorOf(Swatch.StoneBlock), dark = Palette.ColorOf(Swatch.StoneBlockDark), dust = new Color(0.66f, 0.63f, 0.58f) };
                case BuildTier.Metal: return new Rubble { mesh = context.plate, grain = new Vector2(0.16f, 0.5f), light = Palette.ColorOf(Swatch.MetalPlate), dark = Palette.ColorOf(Swatch.Rust), dust = new Color(0.52f, 0.51f, 0.5f), sparks = true };
                default: return new Rubble { mesh = context.plank, grain = new Vector2(0.22f, 0.7f), light = Palette.ColorOf(Swatch.PlankLight), dark = Palette.ColorOf(Swatch.PlankDark), dust = new Color(0.66f, 0.55f, 0.42f) };
            }
        }

        static Rubble LevelRubble(Context context, int level)
        {
            Color light = Palette.ColorOf(level == 1 ? Swatch.MetalPlate : Swatch.SlateDark);
            Color dark = Palette.ColorOf(level == 1 ? Swatch.MechaGray : Swatch.BrassDark);
            return new Rubble { mesh = context.plate, grain = new Vector2(0.18f, 0.56f), light = light, dark = dark, dust = new Color(0.46f, 0.46f, 0.47f), sparks = true };
        }

        static Color Cold(Color color) => new Color(color.r, color.g, color.b, 0f);

        static Color Dim(Color color) => new Color(color.r * 0.72f, color.g * 0.72f, color.b * 0.72f, color.a);

        static FxSpec DustSpec(Context context, int count, Vector3 center, Vector3 size, Vector2 grain, Color tone)
        {
            return new FxSpec { name = "Poeira", kind = FxKind.Volume, material = context.dust, count = count, life = new Vector2(0.8f, 1.7f), speed = new Vector2(0.3f, 1.3f), size = grain, turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-28f, 28f), shape = ParticleSystemShapeType.Box, shapePosition = center, shapeScale = size, scatter = 1f, drag = 0.12f, dragSpeed = 0.35f, rise = new Vector2(0.05f, 0.4f), colorA = tone, colorB = Dim(tone), framePower = dustFrames, fade = FxParticles.Alpha((0f, 0f), (0.08f, 0.62f), (0.4f, 0.4f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.4f), (0.25f, 0.9f), (1f, 1.6f)), fudge = 2f };
        }

        static FxSpec SparkSpec(Context context, int count, Vector3 center, Vector3 size, float power)
        {
            Gradient fade = FxParticles.Fade((0f, new Color(1f, 0.86f, 0.58f), 1f), (0.4f, new Color(1f, 0.58f, 0.2f), 0.9f), (1f, new Color(0.8f, 0.2f, 0.05f), 0f));
            return new FxSpec { name = "Faiscas", kind = FxKind.Glow, material = context.spark, count = count, life = new Vector2(0.25f, 0.9f), speed = new Vector2(1.6f, power), size = new Vector2(0.03f, 0.055f), shape = ParticleSystemShapeType.Box, shapePosition = center, shapeScale = size, scatter = 1f, gravity = 1.6f, drag = 0.045f, dragSpeed = 2f, stretch = true, lengthScale = 1.6f, velocityScale = 0.035f, fade = fade, fudge = -4f };
        }

        static GameObject DebrisPrefab(Context context, Rubble rubble, string name, Vector3 center, Vector3 size, int count)
        {
            float scale = Mathf.Clamp(size.magnitude / 4.2f, 0.6f, 1f);
            GameObject root = BuildKit.NewObject(name);
            root.AddComponent<VfxPlayer>().lifetime = 3.6f;
            FxParticles.Add(root.transform, new FxSpec { name = "Pedacos", kind = FxKind.Chunk, material = context.rubble, mesh = rubble.mesh, count = count, life = new Vector2(1.7f, 3.2f), speed = new Vector2(0.8f, 5f), size = rubble.grain * scale, shape = ParticleSystemShapeType.Box, shapePosition = center, shapeScale = size, scatter = 1f, gravity = 1.7f, spin = new Vector2(-420f, 420f), collide = true, bounce = 0.25f, colorA = Cold(rubble.light), colorB = Cold(rubble.dark), grow = FxParticles.Curve((0f, 1f), (0.82f, 1f), (1f, 0f)) });
            FxParticles.Add(root.transform, DustSpec(context, Mathf.Max(6, count / 3), center, size, new Vector2(0.9f, 1.7f) * scale, rubble.dust));
            if (rubble.sparks) FxParticles.Add(root.transform, SparkSpec(context, Mathf.RoundToInt(count * 0.6f), center, size, 8f));
            return BuildKit.SavePrefab(root, vfxFolder + "/" + name + ".prefab");
        }

        static GameObject PuffPrefab(Context context, string name, Vector3 size, int count)
        {
            GameObject root = BuildKit.NewObject(name);
            root.AddComponent<VfxPlayer>().lifetime = 1.8f;
            FxSpec dust = DustSpec(context, count, new Vector3(0f, 0.1f, 0f), size, new Vector2(0.4f, 0.75f), new Color(0.64f, 0.6f, 0.54f));
            dust.life = new Vector2(0.5f, 1.2f);
            dust.speed = new Vector2(0.4f, 1.5f);
            FxParticles.Add(root.transform, dust);
            return BuildKit.SavePrefab(root, vfxFolder + "/" + name + ".prefab");
        }
    }
}
