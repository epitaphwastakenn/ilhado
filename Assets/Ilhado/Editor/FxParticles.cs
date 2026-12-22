using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public enum FxKind
    {
        Volume,
        Flame,
        Glow,
        Chunk
    }

    public sealed class FxSpec
    {
        public string name = "Efeito";
        public FxKind kind;
        public Material material;
        public Mesh mesh;
        public Vector3 position;
        public bool loop;
        public bool world = true;
        public bool prewarm;
        public bool play;
        public float duration = 1f;
        public float delay;
        public int count;
        public int waves = 1;
        public float waveGap = 0.1f;
        public float rate;
        public float ratePerMeter;
        public int limit;
        public Vector2 life = new Vector2(0.5f, 1f);
        public Vector2 speed;
        public Vector2 size = Vector2.one;
        public float aspect = 1f;
        public Vector2 turn;
        public Vector2 spin;
        public bool mirror;
        public Color colorA = Color.white;
        public Color colorB = Color.white;
        public Gradient fade;
        public AnimationCurve grow;
        public float drag;
        public float dragSpeed = 0.5f;
        public float gravity;
        public Vector2 rise;
        public ParticleSystemShapeType shape = ParticleSystemShapeType.Sphere;
        public float radius = 0.1f;
        public float thickness = 1f;
        public float angle = 25f;
        public float length = 1f;
        public Vector3 shapeTurn;
        public Vector3 shapeScale = Vector3.one;
        public Vector3 shapePosition;
        public float scatter;
        public float frameRate;
        public float framePower = 1f;
        public Vector2 startFrame;
        public float frameSpan = 1f;
        public AnimationCurve glow;
        public AnimationCurve erode;
        public float fireLight = 1f;
        public float smoke = 1f;
        public float noise;
        public float noiseScale = 0.5f;
        public float noiseSpeed = 0.4f;
        public bool collide;
        public float bounce = 0.3f;
        public bool stretch;
        public float lengthScale = 1f;
        public float velocityScale = 0.02f;
        public bool upright;
        public bool rooted;
        public bool flat;
        public float tail;
        public float tailWidth = 0.2f;
        public Material tailMaterial;
        public Gradient tailFade;
        public float fudge;
        public float maxSize = 3f;
        public int layer;
    }

    [NoAutoStaticsCleanup]
    public static class FxParticles
    {
        static readonly List<ParticleSystemVertexStream> volumeStreams = new List<ParticleSystemVertexStream>
        {
            ParticleSystemVertexStream.Position,
            ParticleSystemVertexStream.Normal,
            ParticleSystemVertexStream.Color,
            ParticleSystemVertexStream.Tangent,
            ParticleSystemVertexStream.UV,
            ParticleSystemVertexStream.UV2,
            ParticleSystemVertexStream.AnimBlend,
            ParticleSystemVertexStream.AgePercent,
            ParticleSystemVertexStream.StableRandomXY,
            ParticleSystemVertexStream.Custom1XYZW,
            ParticleSystemVertexStream.Center
        };

        static readonly List<ParticleSystemVertexStream> flameStreams = new List<ParticleSystemVertexStream>
        {
            ParticleSystemVertexStream.Position,
            ParticleSystemVertexStream.Color,
            ParticleSystemVertexStream.UV,
            ParticleSystemVertexStream.UV2,
            ParticleSystemVertexStream.AnimBlend,
            ParticleSystemVertexStream.AgePercent,
            ParticleSystemVertexStream.StableRandomXY,
            ParticleSystemVertexStream.Custom1XYZW,
            ParticleSystemVertexStream.Center
        };

        static readonly List<ParticleSystemVertexStream> glowStreams = new List<ParticleSystemVertexStream> { ParticleSystemVertexStream.Position, ParticleSystemVertexStream.Color, ParticleSystemVertexStream.UV };

        static readonly List<ParticleSystemVertexStream> chunkStreams = new List<ParticleSystemVertexStream> { ParticleSystemVertexStream.Position, ParticleSystemVertexStream.Normal, ParticleSystemVertexStream.Color };

        public static ParticleSystem Add(Transform parent, FxSpec spec)
        {
            GameObject go = BuildKit.NewObject(spec.name, parent, spec.layer);
            go.transform.localPosition = spec.position;
            var system = go.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            Main(system, spec);
            Emission(system, spec);
            Shape(system, spec);
            Life(system, spec);
            Frames(system, spec);
            Forces(system, spec);
            Draw(system, spec);
            if (spec.tail > 0f) Tail(system, spec);
            return system;
        }

        public static void Restyle(ParticleSystem system, FxSpec spec)
        {
            Life(system, spec);
            Frames(system, spec);
            Forces(system, spec);
            Draw(system, spec);
        }

        static void Tail(ParticleSystem system, FxSpec spec)
        {
            ParticleSystem.TrailModule trails = system.trails;
            trails.enabled = true;
            trails.mode = ParticleSystemTrailMode.PerParticle;
            trails.ratio = 1f;
            trails.lifetime = spec.tail;
            trails.minVertexDistance = 0.2f;
            trails.worldSpace = true;
            trails.dieWithParticles = true;
            trails.sizeAffectsWidth = false;
            trails.sizeAffectsLifetime = false;
            trails.inheritParticleColor = false;
            trails.textureMode = ParticleSystemTrailTextureMode.Stretch;
            trails.widthOverTrail = new ParticleSystem.MinMaxCurve(spec.tailWidth, Curve((0f, 1f), (0.35f, 0.62f), (1f, 0.05f)));
            if (spec.tailFade != null) trails.colorOverTrail = spec.tailFade;
            trails.colorOverLifetime = Alpha((0f, 1f), (0.6f, 0.8f), (1f, 0f));
            var renderer = system.GetComponent<ParticleSystemRenderer>();
            renderer.trailMaterial = spec.tailMaterial;
            renderer.SetActiveTrailVertexStreams(glowStreams);
        }

        static ParticleSystem.MinMaxCurve Between(Vector2 range) => Mathf.Approximately(range.x, range.y) ? new ParticleSystem.MinMaxCurve(range.x) : new ParticleSystem.MinMaxCurve(range.x, range.y);

        static ParticleSystem.MinMaxCurve Between(Vector2 range, float scale) => Between(range * scale);

        static void Main(ParticleSystem system, FxSpec spec)
        {
            ParticleSystem.MainModule main = system.main;
            main.playOnAwake = spec.play;
            main.loop = spec.loop;
            main.prewarm = spec.loop && spec.prewarm;
            main.duration = Mathf.Max(0.05f, spec.duration);
            main.startDelay = spec.delay;
            main.startLifetime = Between(spec.life);
            main.startSpeed = Between(spec.speed);
            if (Mathf.Approximately(spec.aspect, 1f))
            {
                main.startSize = Between(spec.size);
            }
            else
            {
                main.startSize3D = true;
                main.startSizeX = Between(spec.size);
                main.startSizeY = Between(spec.size, spec.aspect);
                main.startSizeZ = Between(spec.size);
            }
            main.startRotation = Between(spec.turn, Mathf.Deg2Rad);
            if (spec.mirror) main.flipRotation = 0.5f;
            main.startColor = new ParticleSystem.MinMaxGradient(spec.colorA, spec.colorB);
            main.gravityModifier = spec.gravity;
            main.simulationSpace = spec.world ? ParticleSystemSimulationSpace.World : ParticleSystemSimulationSpace.Local;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            float alive = spec.count * spec.waves + (spec.loop ? spec.rate * spec.life.y : spec.rate * Mathf.Min(spec.duration, spec.life.y)) * 1.25f + 2f;
            main.maxParticles = spec.limit > 0 ? spec.limit : Mathf.CeilToInt(alive);
        }

        static void Emission(ParticleSystem system, FxSpec spec)
        {
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = spec.rate;
            emission.rateOverDistance = spec.ratePerMeter;
            if (spec.count > 0) emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)spec.count, (short)spec.count, spec.waves, spec.waveGap) });
            else emission.SetBursts(new ParticleSystem.Burst[0]);
        }

        static void Shape(ParticleSystem system, FxSpec spec)
        {
            ParticleSystem.ShapeModule shape = system.shape;
            shape.enabled = true;
            shape.shapeType = spec.shape;
            shape.radius = Mathf.Max(0.0001f, spec.radius);
            shape.radiusThickness = spec.thickness;
            shape.angle = spec.angle;
            shape.length = spec.length;
            shape.rotation = spec.shapeTurn;
            shape.scale = spec.shapeScale;
            shape.position = spec.shapePosition;
            shape.randomDirectionAmount = spec.scatter;
        }

        static void Life(ParticleSystem system, FxSpec spec)
        {
            if (spec.fade != null)
            {
                ParticleSystem.ColorOverLifetimeModule color = system.colorOverLifetime;
                color.enabled = true;
                color.color = spec.fade;
            }
            if (spec.grow != null)
            {
                ParticleSystem.SizeOverLifetimeModule size = system.sizeOverLifetime;
                size.enabled = true;
                size.size = new ParticleSystem.MinMaxCurve(1f, spec.grow);
            }
            if (spec.spin != Vector2.zero)
            {
                ParticleSystem.RotationOverLifetimeModule turn = system.rotationOverLifetime;
                turn.enabled = true;
                if (spec.kind == FxKind.Chunk)
                {
                    turn.separateAxes = true;
                    turn.x = Between(spec.spin, Mathf.Deg2Rad);
                    turn.y = Between(spec.spin, Mathf.Deg2Rad);
                    turn.z = Between(spec.spin, Mathf.Deg2Rad);
                }
                else
                {
                    turn.z = Between(spec.spin, Mathf.Deg2Rad);
                }
            }
            if (spec.kind != FxKind.Volume && spec.kind != FxKind.Flame) return;
            ParticleSystem.CustomDataModule custom = system.customData;
            custom.enabled = true;
            custom.SetMode(ParticleSystemCustomData.Custom1, ParticleSystemCustomDataMode.Vector);
            custom.SetVectorComponentCount(ParticleSystemCustomData.Custom1, 4);
            custom.SetVector(ParticleSystemCustomData.Custom1, 0, spec.glow != null ? new ParticleSystem.MinMaxCurve(1f, spec.glow) : new ParticleSystem.MinMaxCurve(1f));
            custom.SetVector(ParticleSystemCustomData.Custom1, 1, spec.erode != null ? new ParticleSystem.MinMaxCurve(1f, spec.erode) : new ParticleSystem.MinMaxCurve(0f));
            custom.SetVector(ParticleSystemCustomData.Custom1, 2, new ParticleSystem.MinMaxCurve(spec.kind == FxKind.Volume ? spec.fireLight : spec.smoke));
            custom.SetVector(ParticleSystemCustomData.Custom1, 3, new ParticleSystem.MinMaxCurve(1f));
        }

        static void Frames(ParticleSystem system, FxSpec spec)
        {
            if (spec.kind != FxKind.Volume && spec.kind != FxKind.Flame) return;
            ParticleSystem.TextureSheetAnimationModule sheet = system.textureSheetAnimation;
            sheet.enabled = true;
            sheet.mode = ParticleSystemAnimationMode.Grid;
            sheet.numTilesX = FxTextures.tiles;
            sheet.numTilesY = FxTextures.tiles;
            sheet.animation = ParticleSystemAnimationType.WholeSheet;
            sheet.startFrame = Between(spec.startFrame);
            if (spec.frameRate > 0f)
            {
                sheet.timeMode = ParticleSystemAnimationTimeMode.FPS;
                sheet.fps = spec.frameRate;
                return;
            }
            sheet.timeMode = ParticleSystemAnimationTimeMode.Lifetime;
            sheet.frameOverTime = new ParticleSystem.MinMaxCurve(spec.frameSpan, Power(spec.framePower));
        }

        public static AnimationCurve Power(float power)
        {
            const int steps = 14;
            var keys = new Keyframe[steps + 1];
            for (int i = 0; i <= steps; i++)
            {
                float t = Mathf.Pow(i / (float)steps, 1.6f);
                keys[i] = new Keyframe(t, Mathf.Pow(t, power) * 0.999f);
            }
            var curve = new AnimationCurve(keys);
            for (int i = 0; i <= steps; i++) curve.SmoothTangents(i, 0f);
            return curve;
        }

        static void Forces(ParticleSystem system, FxSpec spec)
        {
            if (spec.drag > 0f)
            {
                ParticleSystem.LimitVelocityOverLifetimeModule limit = system.limitVelocityOverLifetime;
                limit.enabled = true;
                limit.limit = spec.dragSpeed;
                limit.dampen = Mathf.Clamp01(spec.drag);
            }
            if (spec.rise != Vector2.zero)
            {
                ParticleSystem.VelocityOverLifetimeModule velocity = system.velocityOverLifetime;
                velocity.enabled = true;
                velocity.space = ParticleSystemSimulationSpace.World;
                velocity.x = new ParticleSystem.MinMaxCurve(0f, 0f);
                velocity.y = new ParticleSystem.MinMaxCurve(spec.rise.x, spec.rise.y);
                velocity.z = new ParticleSystem.MinMaxCurve(0f, 0f);
            }
            if (spec.noise > 0f)
            {
                ParticleSystem.NoiseModule noise = system.noise;
                noise.enabled = true;
                noise.strength = spec.noise;
                noise.frequency = spec.noiseScale;
                noise.scrollSpeed = spec.noiseSpeed;
                noise.quality = ParticleSystemNoiseQuality.Medium;
            }
            if (!spec.collide) return;
            ParticleSystem.CollisionModule collision = system.collision;
            collision.enabled = true;
            collision.type = ParticleSystemCollisionType.World;
            collision.mode = ParticleSystemCollisionMode.Collision3D;
            collision.collidesWith = Layers.groundMask;
            collision.dampen = 0.4f;
            collision.bounce = spec.bounce;
            collision.lifetimeLoss = 0f;
            collision.radiusScale = 0.4f;
            collision.quality = ParticleSystemCollisionQuality.Medium;
            collision.enableDynamicColliders = false;
        }

        static void Draw(ParticleSystem system, FxSpec spec)
        {
            var renderer = system.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = spec.material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            renderer.sortMode = ParticleSystemSortMode.Distance;
            renderer.sortingFudge = spec.fudge;
            renderer.maxParticleSize = spec.maxSize;
            renderer.normalDirection = 1f;
            renderer.enableGPUInstancing = false;
            if (spec.mirror && spec.kind == FxKind.Volume) renderer.flip = new Vector3(0.5f, 0f, 0f);
            if (spec.mirror && spec.kind == FxKind.Flame) renderer.flip = new Vector3(0.5f, 0f, 0f);
            if (spec.kind == FxKind.Chunk)
            {
                renderer.renderMode = ParticleSystemRenderMode.Mesh;
                renderer.mesh = spec.mesh;
                renderer.alignment = ParticleSystemRenderSpace.World;
                ParticleSystem.MainModule main = system.main;
                main.startRotation3D = true;
                main.startRotationX = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
                main.startRotationY = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
                main.startRotationZ = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
                renderer.SetActiveVertexStreams(chunkStreams);
                return;
            }
            if (spec.stretch)
            {
                renderer.renderMode = ParticleSystemRenderMode.Stretch;
                renderer.lengthScale = spec.lengthScale;
                renderer.velocityScale = spec.velocityScale;
            }
            else
            {
                renderer.renderMode = spec.flat ? ParticleSystemRenderMode.HorizontalBillboard : spec.upright ? ParticleSystemRenderMode.VerticalBillboard : ParticleSystemRenderMode.Billboard;
            }
            if (spec.rooted) renderer.pivot = new Vector3(0f, 0.5f, 0f);
            renderer.SetActiveVertexStreams(spec.kind == FxKind.Volume ? volumeStreams : spec.kind == FxKind.Flame ? flameStreams : glowStreams);
        }

        public static Gradient Fade(params (float time, Color color, float alpha)[] keys)
        {
            var colors = new GradientColorKey[keys.Length];
            var alphas = new GradientAlphaKey[keys.Length];
            for (int i = 0; i < keys.Length; i++)
            {
                colors[i] = new GradientColorKey(keys[i].color, keys[i].time);
                alphas[i] = new GradientAlphaKey(keys[i].alpha, keys[i].time);
            }
            var gradient = new Gradient();
            gradient.SetKeys(colors, alphas);
            return gradient;
        }

        public static Gradient Alpha(params (float time, float alpha)[] keys)
        {
            var alphas = new GradientAlphaKey[keys.Length];
            for (int i = 0; i < keys.Length; i++) alphas[i] = new GradientAlphaKey(keys[i].alpha, keys[i].time);
            var gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, alphas);
            return gradient;
        }

        public static AnimationCurve Curve(params (float time, float value)[] keys)
        {
            var frames = new Keyframe[keys.Length];
            for (int i = 0; i < keys.Length; i++) frames[i] = new Keyframe(keys[i].time, keys[i].value);
            var curve = new AnimationCurve(frames);
            for (int i = 0; i < keys.Length; i++) curve.SmoothTangents(i, 0f);
            return curve;
        }
    }
}
