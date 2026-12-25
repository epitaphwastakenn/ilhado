using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado.EditorTools
{
    [NoAutoStaticsCleanup]
    public static class CosmeticEffectModels
    {
        const string folder = AssetPaths.materials + "/Fx/Cosmetic";
        const float goldenStep = 0.381966f;

        static readonly List<ParticleSystemVertexStream> cardStreams = new List<ParticleSystemVertexStream>
        {
            ParticleSystemVertexStream.Position,
            ParticleSystemVertexStream.Color,
            ParticleSystemVertexStream.UV,
            ParticleSystemVertexStream.AgePercent,
            ParticleSystemVertexStream.StableRandomX
        };

        static readonly List<ParticleSystemVertexStream> boltStreams = new List<ParticleSystemVertexStream>
        {
            ParticleSystemVertexStream.Position,
            ParticleSystemVertexStream.Normal,
            ParticleSystemVertexStream.Color,
            ParticleSystemVertexStream.UV,
            ParticleSystemVertexStream.UV2,
            ParticleSystemVertexStream.AgePercent,
            ParticleSystemVertexStream.StableRandomXYZ,
            ParticleSystemVertexStream.Center
        };

        public static GameObject Build(int variant)
        {
            if (variant < 1 || variant >= CosmeticEffects.names.Length) return null;
            GameObject root = BuildKit.NewObject("Efeito" + variant);
            Transform air = BuildKit.NewObject("Ar", root.transform).transform;
            var layers = new List<DriftLayer>();
            if (variant == 1) Flames(air, layers);
            else if (variant == 2) Hearts(air, layers);
            else if (variant == 3) Stars(air, layers);
            else if (variant == 4) Bolts(air, layers);
            else if (variant == 5) Shadows(air, layers);
            else Petals(air, layers);
            var drift = root.AddComponent<EffectDrift>();
            drift.air = air;
            drift.layers = layers.ToArray();
            return root;
        }

        static void Flames(Transform air, List<DriftLayer> layers)
        {
            Material tongue = Wisp("Flame");
            Material coal = Charm("Coal", 1.7f, 0.2f);
            Layer(air, layers, 0.16f, 0.3f, new FxSpec
            {
                name = "Linguas",
                kind = FxKind.Glow,
                material = tongue,
                rate = 21f,
                life = new Vector2(0.5f, 0.85f),
                size = new Vector2(0.09f, 0.15f),
                aspect = 1.65f,
                shape = ParticleSystemShapeType.Circle,
                shapeTurn = new Vector3(90f, 0f, 0f),
                radius = 0.19f,
                thickness = 0.55f,
                position = new Vector3(0f, -0.03f, 0f),
                rise = new Vector2(0.06f, 0.2f),
                colorA = Color.white,
                colorB = new Color(1f, 0.86f, 0.8f),
                grow = FxParticles.Curve((0f, 0.55f), (0.3f, 1f), (1f, 0.72f)),
                upright = true,
                rooted = true
            }, card: true);
            Layer(air, layers, 0.3f, 0.5f, new FxSpec
            {
                name = "Brasas",
                kind = FxKind.Chunk,
                material = coal,
                mesh = CosmeticEffectShapes.Gem(),
                rate = 9f,
                life = new Vector2(0.8f, 1.3f),
                size = new Vector2(0.009f, 0.018f),
                shape = ParticleSystemShapeType.Circle,
                shapeTurn = new Vector3(90f, 0f, 0f),
                radius = 0.14f,
                position = new Vector3(0f, 0.01f, 0f),
                rise = new Vector2(0.18f, 0.36f),
                noise = 0.12f,
                noiseScale = 2.4f,
                spin = new Vector2(60f, 220f),
                colorA = new Color(1f, 0.62f, 0.12f),
                colorB = new Color(1f, 0.32f, 0.05f),
                grow = FxParticles.Curve((0f, 0f), (0.12f, 1f), (0.6f, 0.8f), (1f, 0f))
            });
        }

        static void Hearts(Transform air, List<DriftLayer> layers)
        {
            Material sweet = Charm("Heart", 0.22f, 0.5f, 2f, 0.45f);
            Mesh red = CosmeticEffectShapes.Heart("HeartRed", new Color(0.96f, 0.07f, 0.17f), new Color(1f, 0.82f, 0.86f));
            Mesh pink = CosmeticEffectShapes.Heart("HeartPink", new Color(1f, 0.27f, 0.5f), new Color(1f, 0.88f, 0.94f));
            ParticleSystem big = Layer(air, layers, 0.14f, 0.24f, new FxSpec
            {
                name = "Coracoes",
                kind = FxKind.Chunk,
                material = sweet,
                mesh = red,
                rate = 5.2f,
                life = new Vector2(1.5f, 2f),
                size = new Vector2(0.046f, 0.082f),
                shape = ParticleSystemShapeType.Circle,
                shapeTurn = new Vector3(90f, 0f, 0f),
                radius = 0.17f,
                thickness = 0.35f,
                position = new Vector3(0f, -0.06f, 0f),
                rise = new Vector2(0.1f, 0.17f),
                noise = 0.07f,
                noiseScale = 1.6f,
                fade = FxParticles.Alpha((0f, 1f), (0.82f, 1f), (1f, 0f)),
                grow = FxParticles.Curve((0f, 0f), (0.1f, 1.18f), (0.18f, 0.96f), (0.4f, 1f), (0.46f, 1.14f), (0.54f, 0.98f), (0.6f, 1.1f), (0.7f, 1f), (1f, 0.55f))
            });
            Face(big, 10f, 32f, 16f, 34f, new[] { red, pink });
            ParticleSystem small = Layer(air, layers, 0.22f, 0.34f, new FxSpec
            {
                name = "Miudos",
                kind = FxKind.Chunk,
                material = sweet,
                mesh = pink,
                rate = 6.5f,
                life = new Vector2(0.8f, 1.25f),
                size = new Vector2(0.018f, 0.03f),
                shape = ParticleSystemShapeType.Sphere,
                shapeScale = new Vector3(1f, 0.65f, 1f),
                position = new Vector3(0f, 0.05f, 0f),
                radius = 0.17f,
                thickness = 0.3f,
                rise = new Vector2(0.05f, 0.14f),
                noise = 0.1f,
                noiseScale = 2f,
                grow = FxParticles.Curve((0f, 0f), (0.18f, 1.1f), (0.7f, 0.9f), (1f, 0f))
            });
            Face(small, 10f, 30f, 24f, 50f, new[] { pink, red });
        }

        static void Stars(Transform air, List<DriftLayer> layers)
        {
            Material gold = Charm("Star", 0.34f, 0.4f, 2f, 2.6f);
            Material glint = Charm("Glint", 1.5f, 1f, 0f);
            Mesh star = CosmeticEffectShapes.Star();
            ParticleSystem ring = Layer(air, layers, 0.05f, 0.08f, new FxSpec
            {
                name = "Orbita",
                kind = FxKind.Chunk,
                material = gold,
                mesh = star,
                rate = 2.1f,
                life = new Vector2(3.3f, 3.5f),
                size = new Vector2(0.042f, 0.068f),
                shape = ParticleSystemShapeType.Circle,
                shapeTurn = new Vector3(90f, 0f, 0f),
                radius = 0.205f,
                thickness = 0.1f,
                rise = new Vector2(-0.02f, 0.03f),
                colorA = new Color(1f, 0.8f, 0.22f),
                colorB = new Color(1f, 0.62f, 0.12f),
                fade = FxParticles.Alpha((0f, 0f), (0.06f, 1f), (0.92f, 1f), (1f, 0f)),
                grow = FxParticles.Curve((0f, 0.2f), (0.08f, 1.12f), (0.14f, 1f), (0.88f, 1f), (1f, 0f)),
                tail = 0.13f,
                tailWidth = 0.022f,
                tailMaterial = Streak("StarTail", 1.5f, 0.85f),
                tailFade = FxParticles.Fade((0f, new Color(1f, 0.88f, 0.42f), 0.9f), (0.5f, new Color(1f, 0.72f, 0.2f), 0.45f), (1f, new Color(1f, 0.6f, 0.14f), 0f))
            });
            ring.transform.localRotation = Quaternion.Euler(13f, 0f, 9f);
            Spin(ring, 1.75f, 0.02f, ParticleSystemShapeMultiModeValue.Loop);
            Face(ring, 12f, 28f, 180f, 80f, null);
            ParticleSystem flash = Layer(air, layers, 0.2f, 0.3f, new FxSpec
            {
                name = "Cintilos",
                kind = FxKind.Chunk,
                material = glint,
                mesh = CosmeticEffectShapes.Glint(),
                rate = 12f,
                life = new Vector2(0.35f, 0.65f),
                size = new Vector2(0.03f, 0.085f),
                shape = ParticleSystemShapeType.Sphere,
                shapeScale = new Vector3(1f, 0.65f, 1f),
                position = new Vector3(0f, 0.05f, 0f),
                radius = 0.2f,
                thickness = 0.35f,
                rise = new Vector2(0f, 0.04f),
                colorA = new Color(1f, 0.93f, 0.62f),
                colorB = new Color(0.78f, 0.9f, 1f),
                grow = FxParticles.Curve((0f, 0f), (0.32f, 1f), (0.5f, 0.45f), (0.66f, 0.8f), (1f, 0f))
            });
            Face(flash, 0f, 0f, 8f, 0f, null);
        }

        static void Bolts(Transform air, List<DriftLayer> layers)
        {
            Material arc = Create("Ilhado/CosmeticBolt", "Bolt");
            arc.SetColor("_Core", new Color(1.25f, 1.5f, 1.85f, 1f));
            arc.SetColor("_Halo", new Color(0.02f, 0.2f, 1.4f, 1f));
            arc.SetFloat("_Cover", 1.8f);
            arc.SetFloat("_Slim", 0.25f);
            arc.SetFloat("_Pixels", 3f);
            Material spark = Charm("Spark", 1.9f, 0.2f);
            var shapes = new Mesh[4];
            for (int i = 0; i < shapes.Length; i++) shapes[i] = CosmeticEffectShapes.Bolt(i);
            ParticleSystem arcs = Layer(air, layers, 0f, 0f, new FxSpec
            {
                name = "Arcos",
                kind = FxKind.Chunk,
                material = Keep(arc),
                mesh = shapes[0],
                rate = 24f,
                life = new Vector2(0.18f, 0.34f),
                size = new Vector2(0.145f, 0.195f),
                position = new Vector3(0f, 0.045f, 0f),
                radius = 0.012f
            });
            var pen = arcs.GetComponent<ParticleSystemRenderer>();
            pen.SetMeshes(shapes);
            pen.SetActiveVertexStreams(boltStreams);
            ParticleSystem sparks = Layer(air, layers, 0.3f, 0.5f, new FxSpec
            {
                name = "Faiscas",
                kind = FxKind.Chunk,
                material = spark,
                mesh = CosmeticEffectShapes.Gem(),
                rate = 24f,
                life = new Vector2(0.22f, 0.5f),
                speed = new Vector2(0.2f, 0.65f),
                size = new Vector2(0.01f, 0.021f),
                shape = ParticleSystemShapeType.Sphere,
                shapeScale = new Vector3(1f, 0.65f, 1f),
                position = new Vector3(0f, 0.05f, 0f),
                radius = 0.17f,
                thickness = 0.1f,
                scatter = 0.35f,
                gravity = 0.09f,
                colorA = new Color(0.55f, 0.85f, 1f),
                colorB = new Color(0.3f, 0.55f, 1f),
                grow = FxParticles.Curve((0f, 1f), (0.5f, 0.8f), (1f, 0f))
            });
            var trail = sparks.GetComponent<ParticleSystemRenderer>();
            trail.alignment = ParticleSystemRenderSpace.Velocity;
            Stretch(sparks, new Vector2(0.01f, 0.021f), 2.6f);
        }

        static void Shadows(Transform air, List<DriftLayer> layers)
        {
            Material veil = Wisp("Shade");
            Material mote = Charm("Mote", 0.9f, 0.2f);
            ParticleSystem drips = Layer(air, layers, 0.2f, 0.36f, new FxSpec
            {
                name = "Fumaca",
                kind = FxKind.Glow,
                material = veil,
                rate = 15f,
                life = new Vector2(1.2f, 1.8f),
                size = new Vector2(0.14f, 0.21f),
                aspect = 1.2f,
                shape = ParticleSystemShapeType.Circle,
                shapeTurn = new Vector3(90f, 0f, 0f),
                radius = 0.19f,
                thickness = 0.6f,
                position = new Vector3(0f, 0.15f, 0f),
                rise = new Vector2(-0.1f, -0.04f),
                noise = 0.05f,
                noiseScale = 1.4f,
                fade = FxParticles.Alpha((0f, 0f), (0.18f, 0.88f), (0.7f, 0.82f), (1f, 0f)),
                grow = FxParticles.Curve((0f, 0.6f), (0.4f, 1f), (1f, 1.2f)),
                upright = true
            }, card: true);
            drips.GetComponent<ParticleSystemRenderer>().pivot = new Vector3(0f, -0.4f, 0f);
            ParticleSystem threads = Layer(air, layers, 0.12f, 0.2f, new FxSpec
            {
                name = "Fiapos",
                kind = FxKind.Chunk,
                material = mote,
                mesh = CosmeticEffectShapes.Gem(),
                rate = 3.4f,
                life = new Vector2(1.5f, 2.2f),
                size = new Vector2(0.008f, 0.016f),
                shape = ParticleSystemShapeType.Circle,
                shapeTurn = new Vector3(90f, 0f, 0f),
                radius = 0.18f,
                thickness = 0.2f,
                position = new Vector3(0f, -0.03f, 0f),
                rise = new Vector2(0.03f, 0.13f),
                noise = 0.16f,
                noiseScale = 2.2f,
                colorA = new Color(0.62f, 0.3f, 1f),
                colorB = new Color(0.42f, 0.16f, 0.85f),
                grow = FxParticles.Curve((0f, 0f), (0.15f, 1f), (0.8f, 0.9f), (1f, 0f)),
                tail = 0.42f,
                tailWidth = 0.02f,
                tailMaterial = Streak("ShadeTail", 0.5f, 0.85f),
                tailFade = FxParticles.Fade((0f, new Color(0.5f, 0.2f, 0.95f), 0.95f), (0.4f, new Color(0.24f, 0.08f, 0.5f), 0.75f), (1f, new Color(0.08f, 0.02f, 0.2f), 0f))
            });
            Spin(threads, 1.1f);
        }

        static void Petals(Transform air, List<DriftLayer> layers)
        {
            Material silk = Charm("Petal", 0.14f, 0.5f, 0f, 0f, 0.55f);
            Mesh petal = CosmeticEffectShapes.Petal();
            ParticleSystem fall = Layer(air, layers, 0.18f, 0.34f, new FxSpec
            {
                name = "Petalas",
                kind = FxKind.Chunk,
                material = silk,
                mesh = petal,
                rate = 6.8f,
                life = new Vector2(1.6f, 2.3f),
                size = new Vector2(0.036f, 0.06f),
                shape = ParticleSystemShapeType.Circle,
                shapeTurn = new Vector3(90f, 0f, 0f),
                radius = 0.2f,
                thickness = 0.45f,
                position = new Vector3(0f, 0.17f, 0f),
                rise = new Vector2(-0.19f, -0.11f),
                noise = 0.09f,
                noiseScale = 1.5f,
                spin = new Vector2(50f, 190f),
                colorA = new Color(1f, 0.56f, 0.72f),
                colorB = new Color(1f, 0.8f, 0.88f),
                fade = FxParticles.Alpha((0f, 0f), (0.1f, 1f), (0.8f, 1f), (1f, 0f)),
                grow = FxParticles.Curve((0f, 0.3f), (0.14f, 1f), (0.85f, 1f), (1f, 0.5f))
            });
            Spin(fall, 0.75f);
            ParticleSystem flowers = Layer(air, layers, 0.08f, 0.14f, new FxSpec
            {
                name = "Flores",
                kind = FxKind.Chunk,
                material = silk,
                mesh = CosmeticEffectShapes.Blossom(),
                rate = 1.5f,
                life = new Vector2(2.2f, 2.8f),
                size = new Vector2(0.06f, 0.085f),
                shape = ParticleSystemShapeType.Circle,
                shapeTurn = new Vector3(90f, 0f, 0f),
                radius = 0.19f,
                thickness = 0.1f,
                position = new Vector3(0f, 0.05f, 0f),
                rise = new Vector2(-0.05f, -0.01f),
                colorA = new Color(1f, 0.64f, 0.77f),
                colorB = new Color(1f, 0.84f, 0.9f),
                fade = FxParticles.Alpha((0f, 0f), (0.08f, 1f), (0.85f, 1f), (1f, 0f)),
                grow = FxParticles.Curve((0f, 0f), (0.14f, 1.12f), (0.22f, 1f), (0.86f, 1f), (1f, 0.2f))
            });
            Spin(flowers, 0.9f);
            Face(flowers, 24f, 30f, 180f, 60f, null);
        }

        static ParticleSystem Layer(Transform air, List<DriftLayer> layers, float share, float limit, FxSpec spec, bool card = false)
        {
            spec.loop = true;
            spec.prewarm = true;
            spec.play = true;
            spec.world = false;
            spec.duration = 4f;
            spec.maxSize = 1f;
            ParticleSystem system = FxParticles.Add(air, spec);
            ParticleSystem.MainModule main = system.main;
            main.cullingMode = ParticleSystemCullingMode.Pause;
            if (spec.shape == ParticleSystemShapeType.Circle)
            {
                ParticleSystem.ShapeModule shape = system.shape;
                shape.arcMode = ParticleSystemShapeMultiModeValue.Loop;
                shape.arcSpeed = spec.rate * goldenStep;
            }
            var renderer = system.GetComponent<ParticleSystemRenderer>();
            if (card) renderer.SetActiveVertexStreams(cardStreams);
            if (spec.tail > 0f)
            {
                ParticleSystem.TrailModule trails = system.trails;
                trails.worldSpace = false;
                trails.minVertexDistance = 0.012f;
            }
            ParticleSystem.VelocityOverLifetimeModule velocity = system.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.Local;
            velocity.x = new ParticleSystem.MinMaxCurve(0f, 0f);
            velocity.y = new ParticleSystem.MinMaxCurve(spec.rise.x, spec.rise.y);
            velocity.z = new ParticleSystem.MinMaxCurve(0f, 0f);
            layers.Add(new DriftLayer { system = system, share = share, limit = limit, rise = spec.rise });
            return system;
        }

        static void Spin(ParticleSystem system, float turn, float spread = 0.1f, ParticleSystemShapeMultiModeValue births = ParticleSystemShapeMultiModeValue.Random)
        {
            ParticleSystem.ShapeModule shape = system.shape;
            shape.arcMode = births;
            shape.arcSpeed = 0f;
            ParticleSystem.VelocityOverLifetimeModule velocity = system.velocityOverLifetime;
            velocity.orbitalX = new ParticleSystem.MinMaxCurve(0f, 0f);
            velocity.orbitalY = new ParticleSystem.MinMaxCurve(turn * (1f - spread), turn * (1f + spread));
            velocity.orbitalZ = new ParticleSystem.MinMaxCurve(0f, 0f);
        }

        static void Face(ParticleSystem system, float nod, float yaw, float roll, float turn, Mesh[] meshes)
        {
            var renderer = system.GetComponent<ParticleSystemRenderer>();
            renderer.alignment = ParticleSystemRenderSpace.Facing;
            if (meshes != null) renderer.SetMeshes(meshes);
            ParticleSystem.MainModule main = system.main;
            main.startRotationX = Around(nod);
            main.startRotationY = Around(yaw);
            main.startRotationZ = Around(roll);
            if (turn <= 0f) return;
            ParticleSystem.RotationOverLifetimeModule spin = system.rotationOverLifetime;
            spin.enabled = true;
            spin.separateAxes = true;
            spin.x = new ParticleSystem.MinMaxCurve(0f, 0f);
            spin.y = roll < 90f ? Around(turn) : new ParticleSystem.MinMaxCurve(0f, 0f);
            spin.z = roll < 90f ? new ParticleSystem.MinMaxCurve(0f, 0f) : Around(turn);
        }

        static ParticleSystem.MinMaxCurve Around(float degrees) => new ParticleSystem.MinMaxCurve(-degrees * Mathf.Deg2Rad, degrees * Mathf.Deg2Rad);

        static void Stretch(ParticleSystem system, Vector2 size, float length)
        {
            ParticleSystem.MainModule main = system.main;
            main.startSize3D = true;
            main.startSizeX = new ParticleSystem.MinMaxCurve(size.x, size.y);
            main.startSizeY = new ParticleSystem.MinMaxCurve(size.x, size.y);
            main.startSizeZ = new ParticleSystem.MinMaxCurve(size.x * length, size.y * length);
            main.startRotationX = main.startRotationY = main.startRotationZ = new ParticleSystem.MinMaxCurve(0f);
        }

        static Material Charm(string name, float self, float wrap, float cull = 2f, float gloss = 0f, float through = 0f)
        {
            Material material = Create("Ilhado/CosmeticCharm", name);
            material.SetFloat("_Self", self);
            material.SetFloat("_Wrap", wrap);
            material.SetFloat("_Cull", cull);
            material.SetFloat("_Gloss", gloss);
            material.SetFloat("_Through", through);
            return Keep(material);
        }

        static Material Wisp(string name)
        {
            Material material = Create("Ilhado/CosmeticWisp", name);
            if (name == "Shade")
            {
                material.SetColor("_Edge", new Color(0.19f, 0.04f, 0.43f, 0.42f));
                material.SetColor("_Body", new Color(0.065f, 0.016f, 0.16f, 0.76f));
                material.SetColor("_Core", new Color(0.014f, 0.005f, 0.045f, 0.92f));
                material.SetFloat("_BodyFrom", 0.3f);
                material.SetFloat("_CoreFrom", 0.7f);
                material.SetVector("_Climb", new Vector4(0.2f, 0.2f, 0f, 0f));
                material.SetVector("_Grain", new Vector4(2.6f, 2.6f, 0f, 0f));
                material.SetFloat("_Flow", 0.55f);
                material.SetFloat("_Ragged", 3.4f);
                material.SetFloat("_Lean", 1.8f);
                material.SetFloat("_Tip", 0.5f);
                material.SetFloat("_Girth", 1.1f);
                material.SetFloat("_Dies", 0.45f);
                material.SetFloat("_Blur", 0.45f);
                material.SetFloat("_Drop", 1f);
                material.SetFloat("_Ambient", 0.65f);
                material.SetFloat("_Softness", 0.09f);
                return Keep(material);
            }
            material.SetColor("_Edge", new Color(0.75f, 0.07f, 0.01f, 0.95f));
            material.SetColor("_Body", new Color(1.2f, 0.36f, 0.02f, 1f));
            material.SetColor("_Core", new Color(1.6f, 1.05f, 0.25f, 1f));
            return Keep(material);
        }

        static Material Streak(string name, float intensity, float cover)
        {
            Material material = Create("Ilhado/FxGlow", name);
            material.SetTexture("_Map", FxTextures.dot);
            material.SetFloat("_Intensity", intensity);
            material.SetFloat("_Cover", cover);
            material.SetFloat("_Softness", 0.03f);
            return Keep(material);
        }

        static Material Create(string shaderName, string name)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader == null) throw new System.InvalidOperationException($"[Builder] Shader \"{shaderName}\" não encontrado para {name}.mat");
            return new Material(shader) { name = "Cosmetic" + name };
        }

        static Material Keep(Material material) => BuildKit.SaveAsset(material, folder + material.name.Substring("Cosmetic".Length) + ".mat");
    }
}
