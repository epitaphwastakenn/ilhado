using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static partial class EnemyBuilder
    {
        const string shardMesh = AssetPaths.meshes + "/Fogo/Lasca.asset";
        const string clodMesh = AssetPaths.meshes + "/Fogo/Torrao.asset";

        static readonly Color geodeRose = new Color(1f, 0.46f, 0.82f);
        static readonly Color geodeViolet = new Color(0.52f, 0.3f, 0.96f);
        static readonly Color lumeCyan = new Color(0.32f, 0.9f, 1f);
        static readonly Color lumeDeep = new Color(0.12f, 0.36f, 1f);
        static readonly Color sporeGlow = new Color(0.42f, 1f, 0.76f);
        static readonly Color sporeHaze = new Color(0.86f, 0.4f, 0.72f);
        static readonly Color cavernDust = new Color(0.5f, 0.57f, 0.68f);

        static Color Hue(Swatch swatch) => Palette.ColorOf(swatch);

        static Material LivingCrystal()
        {
            var material = new Material(glow) { name = "BichoCristal" };
            material.SetColor("_EmissionColor", glow.GetColor("_EmissionColor") * 0.3f);
            material.SetFloat("_Smoothness", 0.78f);
            material.SetFloat("_SpecularHighlights", 1f);
            material.DisableKeyword("_SPECULARHIGHLIGHTS_OFF");
            return BuildKit.SaveAsset(material, AssetPaths.materials + "/BichoCristal.mat");
        }

        static Material WebSilk()
        {
            var material = new Material(BuildKit.Load<Material>(AssetPaths.paletteGlassMaterial)) { name = "TeiaLume" };
            material.SetTexture("_BaseMap", null);
            material.SetColor("_BaseColor", Color.white);
            material.SetFloat("_Cull", (float)CullMode.Off);
            return BuildKit.SaveAsset(material, AssetPaths.materials + "/TeiaLume.mat");
        }

        static ParticleSystem Splinters(Transform parent, string name, int count, float speed, float size, Color light, Color dark, float gravity, float radius, bool rock = false)
        {
            return FxParticles.Add(parent, new FxSpec
            {
                name = name,
                kind = FxKind.Chunk,
                material = BuildKit.Load<Material>(BossPuffs.chunkPath),
                mesh = BuildKit.Load<Mesh>(rock ? clodMesh : shardMesh),
                count = count,
                life = new Vector2(0.7f, 1.5f),
                speed = new Vector2(speed * 0.4f, speed),
                size = new Vector2(size * 0.45f, size),
                colorA = light,
                colorB = dark,
                gravity = gravity,
                shape = ParticleSystemShapeType.Hemisphere,
                shapeTurn = new Vector3(-90f, 0f, 0f),
                radius = radius,
                spin = new Vector2(-520f, 520f),
                grow = FxParticles.Curve((0f, 1f), (0.75f, 1f), (1f, 0f)),
                collide = true,
                bounce = 0.32f
            });
        }

        static ParticleSystem Glints(Transform parent, string name, int count, float speed, float size, Color light, Color dark, float gravity, float radius, bool streaks, float life = 0.8f)
        {
            return FxParticles.Add(parent, new FxSpec
            {
                name = name,
                kind = FxKind.Glow,
                material = MoteMaterial(),
                count = count,
                life = new Vector2(life * 0.4f, life),
                speed = new Vector2(speed * 0.3f, speed),
                size = new Vector2(size * 0.45f, size),
                colorA = light,
                colorB = dark,
                gravity = gravity,
                radius = radius,
                stretch = streaks,
                lengthScale = 1.3f,
                velocityScale = 0.04f,
                fade = FxParticles.Alpha((0f, 1f), (0.55f, 0.85f), (1f, 0f)),
                grow = FxParticles.Curve((0f, 0.9f), (0.4f, 1f), (1f, 0.1f)),
                fudge = -2f
            });
        }

        static ParticleSystem Flare(Transform parent, Color tone, float size, float life = 0.22f)
        {
            return FxParticles.Add(parent, new FxSpec
            {
                name = "Clarao",
                kind = FxKind.Glow,
                material = MoteMaterial(),
                count = 2,
                life = new Vector2(life * 0.7f, life),
                speed = Vector2.zero,
                size = new Vector2(size * 0.7f, size),
                colorA = tone,
                colorB = Color.Lerp(tone, Color.white, 0.4f),
                radius = 0.02f,
                fade = FxParticles.Alpha((0f, 0.85f), (0.3f, 0.55f), (1f, 0f)),
                grow = FxParticles.Curve((0f, 0.35f), (0.35f, 1f), (1f, 1.25f)),
                fudge = -3f
            });
        }

        static ParticleSystem Mist(Transform parent, string name, int count, float speed, Vector2 size, Color tone, float alpha, float radius, float rise, Vector2 life)
        {
            return FxParticles.Add(parent, new FxSpec
            {
                name = name,
                kind = FxKind.Volume,
                material = HazeMaterial(),
                count = count,
                life = life,
                speed = new Vector2(speed * 0.4f, speed),
                size = size,
                colorA = tone,
                colorB = Color.Lerp(tone, Color.white, 0.3f),
                turn = new Vector2(0f, 360f),
                spin = new Vector2(-22f, 22f),
                mirror = true,
                shape = ParticleSystemShapeType.Hemisphere,
                shapeTurn = new Vector3(-90f, 0f, 0f),
                radius = radius,
                framePower = 0.74f,
                fade = FxParticles.Alpha((0f, 0f), (0.08f, alpha), (0.45f, alpha * 0.65f), (1f, 0f)),
                grow = FxParticles.Curve((0f, 0.55f), (0.25f, 1.3f), (1f, 2.2f)),
                drag = 0.09f,
                dragSpeed = 0.5f,
                gravity = -rise,
                fudge = 1.5f
            });
        }

        static void Silent(ParticleSystem system, float rate, int most)
        {
            system.gameObject.layer = Layers.enemy;
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.duration = 1f;
            main.playOnAwake = false;
            main.maxParticles = most;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.SetBursts(new ParticleSystem.Burst[0]);
            emission.rateOverTime = rate;
        }

        static Mesh SpikeMesh(string name, Swatch bright, Swatch deep, float length, float radius)
        {
            var kit = new MeshKit { matrix = Matrix4x4.TRS(new Vector3(0f, 0f, -length * 0.42f), Quaternion.Euler(90f, 0f, 0f), Vector3.one) };
            kit.Prism(Vector3.zero, radius * 0.4f, radius, length * 0.34f, 6, deep);
            kit.Prism(Vector3.up * (length * 0.34f), radius, 0f, length * 0.66f, 6, bright);
            return SaveMesh(kit, name);
        }

        static EnemyDart ShardDart()
        {
            GameObject root = BuildKit.NewObject("CristalinoCaco");
            GameObject spike = BuildKit.NewObject("Ponta", root.transform);
            var dart = root.AddComponent<EnemyDart>();
            dart.body = BuildKit.AddMesh(spike, SpikeMesh("CristalinoCaco", Swatch.GeodePink, Swatch.LumeWhite, 0.62f, 0.085f), glow, false);
            var trail = root.AddComponent<TrailRenderer>();
            trail.sharedMaterial = WeaponFxMaterials.BladeHalo();
            trail.time = 0.16f;
            trail.minVertexDistance = 0.12f;
            trail.widthCurve = new AnimationCurve(new Keyframe(0f, 0.2f), new Keyframe(1f, 0.02f));
            trail.shadowCastingMode = ShadowCastingMode.Off;
            trail.receiveShadows = false;
            trail.lightProbeUsage = LightProbeUsage.Off;
            trail.reflectionProbeUsage = ReflectionProbeUsage.Off;
            dart.trail = trail;
            dart.tone = geodeRose;
            GameObject end = BuildKit.NewObject("CristalinoCacoQuebra");
            Splinters(end.transform, "Lascas", 7, 4.2f, 0.12f, geodeRose, geodeViolet, 1.5f, 0.05f);
            Glints(end.transform, "Brilhos", 8, 4f, 0.08f, Color.white, geodeRose, 0.8f, 0.04f, true, 0.4f);
            dart.endVfx = SaveVfx(end, 1f);
            return BuildKit.SavePrefab(root, vfxFolder + "/CristalinoCaco.prefab").GetComponent<EnemyDart>();
        }

        static Mesh WebMesh()
        {
            const int spokes = 11;
            float[] rings = { 0.2f, 0.38f, 0.56f, 0.73f, 0.88f };
            var random = new System.Random(31);
            var points = new List<Vector3>();
            var faces = new List<int>();
            var ends = new Vector3[spokes];
            for (int i = 0; i < spokes; i++)
            {
                float angle = (i + (float)random.NextDouble() * 0.45f) * Mathf.PI * 2f / spokes;
                ends[i] = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * (0.86f + (float)random.NextDouble() * 0.2f);
            }
            void Strand(Vector3 a, Vector3 b, float from, float to)
            {
                Vector3 side = Vector3.Cross(b - a, Vector3.up).normalized;
                int first = points.Count;
                points.AddRange(new[] { a - side * from, a + side * from, b - side * to, b + side * to });
                faces.AddRange(new[] { first, first + 2, first + 1, first + 1, first + 2, first + 3 });
            }
            for (int i = 0; i < spokes; i++)
            {
                Strand(Vector3.zero, ends[i], 0.017f, 0.007f);
                Vector3 next = ends[(i + 1) % spokes];
                foreach (float ring in rings)
                {
                    float wobble = ring + (float)random.NextDouble() * 0.04f;
                    Vector3 a = ends[i] * wobble;
                    Vector3 b = next * wobble;
                    Vector3 middle = (a + b) * 0.5f * 0.9f;
                    Strand(a, middle, 0.0085f, 0.0085f);
                    Strand(middle, b, 0.0085f, 0.0085f);
                }
            }
            for (int i = 0; i < 9; i++)
            {
                float angle = i * 2.4f;
                Vector3 at = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * (0.06f + i * 0.012f);
                Strand(at, at + new Vector3(Mathf.Cos(angle + 1.9f), 0f, Mathf.Sin(angle + 1.9f)) * 0.14f, 0.022f, 0.012f);
            }
            var mesh = new Mesh { name = "Teia" };
            mesh.SetVertices(points);
            mesh.SetNormals(points.ConvertAll(point => Vector3.up));
            mesh.SetUVs(0, points.ConvertAll(point => new Vector2(0.5f, 0.5f)));
            mesh.SetTriangles(faces, 0);
            mesh.RecalculateBounds();
            return BuildKit.SaveMesh(mesh, meshFolder + "/Teia.asset");
        }

        static EnemyWeb WebPrefab()
        {
            GameObject root = BuildKit.NewObject("TeiaChao");
            var web = root.AddComponent<EnemyWeb>();
            web.surface = BuildKit.AddMesh(root, WebMesh(), WebSilk(), false);
            web.tone = new Color(0.86f, 0.92f, 1f, 0.82f);
            return BuildKit.SavePrefab(root, vfxFolder + "/TeiaChao.prefab").GetComponent<EnemyWeb>();
        }

        static SporeCloud CloudPrefab()
        {
            GameObject root = BuildKit.NewObject("NuvemEsporos");
            ParticleSystem haze = FxParticles.Add(root.transform, new FxSpec
            {
                name = "Nevoa",
                kind = FxKind.Volume,
                material = HazeMaterial(),
                loop = true,
                rate = 20f,
                limit = 60,
                life = new Vector2(2f, 3.2f),
                speed = new Vector2(0.05f, 0.35f),
                size = new Vector2(1.5f, 2.6f),
                colorA = sporeHaze,
                colorB = Color.Lerp(sporeHaze, geodeViolet, 0.4f),
                turn = new Vector2(0f, 360f),
                spin = new Vector2(-14f, 14f),
                mirror = true,
                shape = ParticleSystemShapeType.Sphere,
                shapeTurn = new Vector3(-90f, 0f, 0f),
                radius = 0.82f,
                framePower = 0.74f,
                fade = FxParticles.Alpha((0f, 0f), (0.18f, 0.4f), (0.6f, 0.34f), (1f, 0f)),
                grow = FxParticles.Curve((0f, 0.7f), (0.4f, 1.1f), (1f, 1.35f)),
                noise = 0.25f,
                noiseScale = 0.35f,
                fudge = 1.5f
            });
            ParticleSystem motes = FxParticles.Add(root.transform, new FxSpec
            {
                name = "Esporos",
                kind = FxKind.Glow,
                material = MoteMaterial(),
                loop = true,
                rate = 34f,
                limit = 110,
                life = new Vector2(1.6f, 3f),
                speed = new Vector2(0.05f, 0.4f),
                size = new Vector2(0.035f, 0.095f),
                colorA = sporeGlow,
                colorB = geodeRose,
                shape = ParticleSystemShapeType.Sphere,
                shapeTurn = new Vector3(-90f, 0f, 0f),
                radius = 0.92f,
                gravity = -0.015f,
                noise = 0.55f,
                noiseScale = 0.6f,
                fade = FxParticles.Alpha((0f, 0f), (0.2f, 1f), (0.7f, 0.8f), (1f, 0f)),
                fudge = -2f
            });
            var cloud = root.AddComponent<SporeCloud>();
            cloud.systems = new[] { haze, motes };
            FxParticles.Add(root.transform, new FxSpec
            {
                name = "Borda",
                kind = FxKind.Glow,
                material = MoteMaterial(),
                loop = true,
                rate = 70f,
                limit = 170,
                life = new Vector2(0.9f, 1.7f),
                speed = Vector2.zero,
                size = new Vector2(0.07f, 0.17f),
                colorA = geodeRose,
                colorB = sporeGlow,
                shape = ParticleSystemShapeType.Circle,
                shapeTurn = new Vector3(-90f, 0f, 0f),
                radius = 1f,
                thickness = 0.03f,
                rise = new Vector2(0.12f, 0.5f),
                fade = FxParticles.Alpha((0f, 0f), (0.2f, 1f), (0.6f, 0.8f), (1f, 0f)),
                fudge = -2f
            });
            return BuildKit.SavePrefab(root, vfxFolder + "/NuvemEsporos.prefab").GetComponent<SporeCloud>();
        }

        static LineRenderer ThreadLine(Transform parent, string name, Material material, Color head, Color tail)
        {
            LineRenderer line = BuildKit.NewObject(name, parent, Layers.enemy).AddComponent<LineRenderer>();
            line.sharedMaterial = material;
            line.useWorldSpace = true;
            line.positionCount = 18;
            line.numCapVertices = 2;
            line.alignment = LineAlignment.View;
            line.textureMode = LineTextureMode.Stretch;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.lightProbeUsage = LightProbeUsage.Off;
            line.reflectionProbeUsage = ReflectionProbeUsage.Off;
            line.widthCurve = new AnimationCurve(new Keyframe(0f, 0.8f), new Keyframe(0.5f, 1f), new Keyframe(1f, 1.5f));
            line.startColor = head;
            line.endColor = tail;
            line.enabled = false;
            return line;
        }

        static EnemyThread HealingThread(Transform parent)
        {
            GameObject root = BuildKit.NewObject("Fio", parent, Layers.enemy);
            var thread = root.AddComponent<EnemyThread>();
            thread.core = ThreadLine(root.transform, "Nucleo", WeaponFxMaterials.TracerCore(), new Color(0.75f, 1f, 0.92f, 1f), new Color(0.75f, 1f, 0.92f, 1f));
            thread.haze = ThreadLine(root.transform, "Halo", WeaponFxMaterials.BladeHalo(), new Color(0.2f, 1f, 0.66f, 0.42f), new Color(0.2f, 1f, 0.66f, 0.55f));
            thread.motes = FxParticles.Add(root.transform, new FxSpec
            {
                name = "Pulsos",
                kind = FxKind.Glow,
                material = MoteMaterial(),
                loop = true,
                rate = 16f,
                limit = 30,
                life = new Vector2(0.75f, 0.75f),
                speed = new Vector2(8f, 8f),
                size = new Vector2(0.1f, 0.2f),
                colorA = sporeGlow,
                colorB = Color.white,
                shape = ParticleSystemShapeType.Cone,
                angle = 0.4f,
                radius = 0.05f,
                fade = FxParticles.Alpha((0f, 0f), (0.1f, 1f), (0.9f, 1f), (1f, 0f)),
                fudge = -3f,
                layer = Layers.enemy
            });
            thread.balm = FxParticles.Add(root.transform, new FxSpec
            {
                name = "Balsamo",
                kind = FxKind.Glow,
                material = MoteMaterial(),
                loop = true,
                rate = 15f,
                limit = 34,
                life = new Vector2(0.8f, 1.5f),
                speed = new Vector2(0.05f, 0.25f),
                size = new Vector2(0.06f, 0.15f),
                colorA = sporeGlow,
                colorB = new Color(0.8f, 1f, 0.9f),
                shape = ParticleSystemShapeType.Circle,
                shapeTurn = new Vector3(-90f, 0f, 0f),
                radius = 0.6f,
                thickness = 0.4f,
                rise = new Vector2(0.9f, 1.7f),
                noise = 0.2f,
                fade = FxParticles.Alpha((0f, 0f), (0.15f, 1f), (0.6f, 0.8f), (1f, 0f)),
                fudge = -2f,
                layer = Layers.enemy
            });
            return thread;
        }
    }
}
