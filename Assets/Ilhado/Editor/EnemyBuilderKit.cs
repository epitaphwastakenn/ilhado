using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static partial class EnemyBuilder
    {
        class LimbKit
        {
            public string name;
            public string parent;
            public Vector3 pivot;
            public MeshKit body;
            public MeshKit shine;
            public MeshKit eyes;
        }

        static readonly List<LimbKit> limbs = new List<LimbKit>();

        static LimbKit AddLimb(string name, Vector3 pivot, string parent = null)
        {
            Matrix4x4 local = Matrix4x4.Translate(-pivot);
            var limb = new LimbKit { name = name, parent = parent, pivot = pivot, body = new MeshKit { matrix = local }, shine = new MeshKit { matrix = local }, eyes = new MeshKit { matrix = local } };
            limbs.Add(limb);
            return limb;
        }

        static MeshKit CrawlJoint(Vector3 pivot, int phase, float sweep)
        {
            var mesh = new MeshKit { matrix = Matrix4x4.Translate(-pivot) };
            joints.Add((mesh, pivot, phase, false, sweep));
            return mesh;
        }

        static void AddLimbs(EnemyAnimator animator, Transform visual, string meshName)
        {
            var bones = new Dictionary<string, (Transform bone, Vector3 pivot)>();
            animator.parts = new EnemyAnimator.Part[limbs.Count];
            for (int i = 0; i < limbs.Count; i++)
            {
                LimbKit limb = limbs[i];
                Transform parent = visual;
                Vector3 local = limb.pivot;
                if (limb.parent != null && bones.TryGetValue(limb.parent, out var owner))
                {
                    parent = owner.bone;
                    local -= owner.pivot;
                }
                GameObject bone = BuildKit.NewObject(limb.name, parent, Layers.enemy);
                bone.transform.localPosition = local;
                if (limb.body.triangleCount > 0) BuildKit.AddMesh(bone, SaveMesh(limb.body, meshName + "_" + limb.name), lit);
                if (limb.shine.triangleCount > 0) BuildKit.AddMesh(BuildKit.NewObject("Brilho", bone.transform, Layers.enemy), SaveMesh(limb.shine, meshName + "_" + limb.name + "Brilho"), glow, false);
                if (limb.eyes.triangleCount > 0) BuildKit.AddMesh(BuildKit.NewObject("Olhos", bone.transform, Layers.enemy), SaveMesh(limb.eyes, meshName + "_" + limb.name + "Olhos"), eyeMaterial, false);
                bones[limb.name] = (bone.transform, limb.pivot);
                animator.parts[i] = new EnemyAnimator.Part { name = limb.name, bone = bone.transform, pivot = local };
            }
            limbs.Clear();
        }

        static void Loft(MeshKit kit, Vector3[] centers, Vector2[] radii, int sides, Func<float, float, Swatch> paint) => Loft(kit, centers, radii, sides, Vector3.up, paint);

        static void Loft(MeshKit kit, Vector3[] centers, Vector2[] radii, int sides, Vector3 up, Func<float, float, Swatch> paint)
        {
            int count = centers.Length;
            var rings = new Vector3[count][];
            for (int i = 0; i < count; i++)
            {
                Vector3 tangent = (centers[Mathf.Min(count - 1, i + 1)] - centers[Mathf.Max(0, i - 1)]).normalized;
                Vector3 right = Vector3.Cross(up, tangent);
                if (right.sqrMagnitude < 0.0001f) right = Vector3.Cross(Vector3.forward, tangent);
                right.Normalize();
                Vector3 top = Vector3.Cross(tangent, right);
                rings[i] = new Vector3[sides];
                for (int s = 0; s < sides; s++)
                {
                    float angle = (s + (sides % 2 == 0 ? 0.5f : 0f)) * Mathf.PI * 2f / sides;
                    rings[i][s] = centers[i] + right * (Mathf.Cos(angle) * radii[i].x) + top * (Mathf.Sin(angle) * radii[i].y);
                }
            }
            for (int i = 0; i + 1 < count; i++)
            {
                Vector3 interior = (centers[i] + centers[i + 1]) * 0.5f;
                for (int s = 0; s < sides; s++)
                {
                    int next = (s + 1) % sides;
                    float angle = (s + (sides % 2 == 0 ? 1f : 0.5f)) * 360f / sides;
                    Swatch swatch = paint((i + 0.5f) / (count - 1), Mathf.Repeat(angle, 360f));
                    kit.QuadAround(rings[i][s], rings[i][next], rings[i + 1][next], rings[i + 1][s], interior, swatch);
                }
            }
            for (int s = 0; s < sides; s++)
            {
                int next = (s + 1) % sides;
                float angle = Mathf.Repeat((s + (sides % 2 == 0 ? 1f : 0.5f)) * 360f / sides, 360f);
                if (radii[0].x > 0.001f) kit.TriangleAround(centers[0], rings[0][s], rings[0][next], (centers[0] + centers[1]) * 0.5f, paint(0f, angle));
                if (radii[count - 1].x > 0.001f) kit.TriangleAround(centers[count - 1], rings[count - 1][s], rings[count - 1][next], (centers[count - 1] + centers[count - 2]) * 0.5f, paint(1f, angle));
            }
        }

        static void Tube(MeshKit kit, Vector3[] path, float from, float to, int sides, Swatch swatch)
        {
            var radii = new Vector2[path.Length];
            for (int i = 0; i < path.Length; i++)
            {
                float radius = Mathf.Lerp(from, to, i / (float)(path.Length - 1));
                radii[i] = new Vector2(radius, radius);
            }
            Loft(kit, path, radii, sides, (along, angle) => swatch);
        }

        static void Tapered(MeshKit kit, Vector3 from, Vector3 to, float start, float end, int sides, Swatch swatch) => BossModels.Tapered(kit, from, to, new Vector2(start, end), sides, swatch);

        static void Sheet(MeshKit kit, Swatch front, Swatch back, Vector3 normal, params Vector3[] fan)
        {
            Vector3 thickness = normal.normalized * 0.006f;
            for (int i = 1; i + 1 < fan.Length; i++)
            {
                kit.TriangleFacing(fan[0] + thickness, fan[i] + thickness, fan[i + 1] + thickness, normal, front);
                kit.TriangleFacing(fan[0] - thickness, fan[i] - thickness, fan[i + 1] - thickness, -normal, back);
            }
        }

        static void GlowEye(MeshKit eyes, MeshKit kit, Vector3 center, Vector3 radii, Vector3 forward, Swatch glowing)
        {
            eyes.Blob(center, radii, 1, 0f, 5, glowing);
            Vector3 front = forward.normalized;
            kit.Box(center + Vector3.Scale(front, radii) * 0.86f, Quaternion.LookRotation(front), new Vector3(radii.x * 0.42f, radii.y * 1.05f, radii.z * 0.4f), Swatch.EyeBlack);
        }

        static void Lathe(MeshKit kit, Vector3 origin, int sides, Vector2[] profile, Swatch[] bands)
        {
            for (int i = 0; i + 1 < profile.Length; i++)
            {
                Vector3 interior = origin + Vector3.up * ((profile[i].y + profile[i + 1].y) * 0.5f);
                for (int s = 0; s < sides; s++)
                {
                    float a = s * Mathf.PI * 2f / sides;
                    float b = (s + 1) * Mathf.PI * 2f / sides;
                    Vector3 low0 = origin + new Vector3(Mathf.Cos(a) * profile[i].x, profile[i].y, Mathf.Sin(a) * profile[i].x);
                    Vector3 low1 = origin + new Vector3(Mathf.Cos(b) * profile[i].x, profile[i].y, Mathf.Sin(b) * profile[i].x);
                    Vector3 high0 = origin + new Vector3(Mathf.Cos(a) * profile[i + 1].x, profile[i + 1].y, Mathf.Sin(a) * profile[i + 1].x);
                    Vector3 high1 = origin + new Vector3(Mathf.Cos(b) * profile[i + 1].x, profile[i + 1].y, Mathf.Sin(b) * profile[i + 1].x);
                    kit.QuadAround(low0, low1, high1, high0, interior, bands[i % bands.Length]);
                }
            }
            for (int s = 0; s < sides; s++)
            {
                float a = s * Mathf.PI * 2f / sides;
                float b = (s + 1) * Mathf.PI * 2f / sides;
                Vector3 bottom = origin + Vector3.up * profile[0].y;
                if (profile[0].x > 0.001f) kit.TriangleFacing(bottom, bottom + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * profile[0].x, bottom + new Vector3(Mathf.Cos(b), 0f, Mathf.Sin(b)) * profile[0].x, Vector3.down, bands[0]);
            }
        }

        static T Behave<T>(Enemy enemy) where T : EnemyBehaviour => enemy.gameObject.AddComponent<T>();

        static GameObject Burst(
            string name,
            float lifetime,
            int count,
            float speed,
            float size,
            Swatch light,
            Swatch dark,
            float gravity,
            float cone,
            float radius)
        {
            GameObject root = BuildKit.NewObject(name);
            ConfigureBurst(BuildKit.AddBurstParticles(root, particle, count, lifetime, speed, size), light, dark, gravity, cone, radius);
            return root;
        }

        static ParticleSystem Loop(
            Transform parent,
            string name,
            Swatch light,
            Swatch dark,
            float rate,
            float lifetime,
            float speed,
            float size,
            float radius,
            float gravity)
        {
            GameObject target = BuildKit.NewObject(name, parent, Layers.enemy);
            ParticleSystem system = BuildKit.AddBurstParticles(target, particle, 4, lifetime, speed, size);
            ConfigureBurst(system, light, dark, gravity, 40f, radius);
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.duration = 1f;
            main.maxParticles = 80;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.SetBursts(new ParticleSystem.Burst[0]);
            emission.rateOverTime = BossPuffs.IsDust(light, dark, size) ? rate * BossPuffs.dustShare : rate;
            return system;
        }

        static GameObject LobPrefab(
            string name,
            MeshKit kit,
            bool glowing,
            Swatch light,
            Swatch dark,
            GameObject splat,
            SfxId sound,
            float pitch)
        {
            GameObject root = BuildKit.NewObject(name);
            GameObject ball = BuildKit.NewObject("Bola", root.transform);
            BuildKit.AddMesh(ball, SaveMesh(kit, name), glowing ? glow : lit);
            ParticleSystem trail = Loop(root.transform, "Rastro", light, dark, 0f, 0.45f, 0.4f, 0.2f, 0.08f, 0.5f);
            ParticleSystem.MainModule main = trail.main;
            main.playOnAwake = true;
            ParticleSystem.EmissionModule emission = trail.emission;
            emission.rateOverDistance = 5f;
            EnemyLobVisual visual = root.AddComponent<EnemyLobVisual>();
            visual.ball = ball.transform;
            visual.splatPrefab = splat;
            visual.splatSound = sound;
            visual.splatPitch = pitch;
            BuildKit.SetLayerRecursively(root, 0);
            return BuildKit.SavePrefab(root, vfxFolder + "/" + name + ".prefab");
        }

        static Material GhostMaterial(string name, Color emission)
        {
            var material = new Material(lit) { name = name };
            material.SetColor("_BaseColor", Color.white);
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_ZWrite", 1f);
            material.SetFloat("_Cull", (float)CullMode.Back);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            material.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.SetOverrideTag("RenderType", "Transparent");
            material.renderQueue = (int)RenderQueue.Transparent;
            material.SetTexture("_EmissionMap", material.GetTexture("_BaseMap"));
            material.SetColor("_EmissionColor", emission);
            material.EnableKeyword("_EMISSION");
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeDirectEmission;
            return BuildKit.SaveAsset(material, AssetPaths.materials + "/" + name + ".mat");
        }
    }
}
