using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    [NoAutoStaticsCleanup]
    public static class BossBuilderCervo
    {
        const string meshFolder = AssetPaths.meshes + "/Bosses/Cervo";
        const string veilFolder = AssetPaths.meshes + "/Boreal";
        const string localFolder = AssetPaths.localPrefabs + "/Bosses/Cervo";
        const string materialFolder = AssetPaths.materials + "/Bosses";
        const string prefabPath = AssetPaths.netPrefabs + "/Bosses/CervoBoreal.prefab";
        const string libraryPath = "Assets/Ilhado/Resources/" + StagFx.resourcePath + ".asset";
        const string bossId = "cervo_boreal";
        const int veilColumns = 30;
        const int veilRows = 7;

        static readonly Color green = new Color(0.28f, 1f, 0.62f, 1f);
        static readonly Color cyan = new Color(0.32f, 0.86f, 1f, 1f);
        static readonly Color pink = new Color(0.94f, 0.42f, 1f, 1f);

        sealed class Rig
        {
            public Transform frame;
            public readonly Dictionary<string, Transform> bones = new Dictionary<string, Transform>();
            public readonly Dictionary<string, Vector3> pivots = new Dictionary<string, Vector3>();
            public readonly List<Renderer> veils = new List<Renderer>();
        }

        static Material lit;
        static Material glow;
        static Material particle;
        static Material horn;
        static Material veil;
        static Material mane;
        static Material wall;
        static Material beam;
        static Material ghost;
        static Material floor;
        static Material strip;
        static Material heaven;
        static BlenderModel model;

        public static void Run()
        {
            lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            glow = BuildKit.Load<Material>(AssetPaths.paletteGlowMaterial);
            particle = BuildKit.Load<Material>(AssetPaths.particleMaterial);
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(veilFolder);
            BuildKit.EnsureFolder(localFolder);
            BuildKit.EnsureFolder(materialFolder);
            model = BossShapes.Load(bossId);
            Materials();
            Library();
            Boss();
            AssetDatabase.SaveAssets();
            Debug.Log("[Builder] Cervo Boreal pronto.");
        }

        static Material Make(string shaderName, string name, System.Action<Material> look = null)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader == null) throw new System.InvalidOperationException("[Builder] Shader ausente: " + shaderName);
            var material = new Material(shader) { name = name };
            look?.Invoke(material);
            return BuildKit.SaveAsset(material, materialFolder + "/" + name + ".mat");
        }

        static void Materials()
        {
            horn = Make("Ilhado/BorealHorn", "CervoGalhada", material => material.SetVector("_Span", new Vector4(-0.4f, 7f, 0f, 0f)));
            veil = Make("Ilhado/BorealVeil", "CervoVeu", material =>
            {
                material.SetVector("_Wave", new Vector4(0.03f, 0.55f, 0.42f, 0.9f));
                material.SetVector("_Rise", new Vector4(0.04f, 0.5f, 1.05f, 1.2f));
                material.SetFloat("_Rays", 1.1f);
                material.SetFloat("_Foot", 0.35f);
                material.SetFloat("_Cover", 0.8f);
                material.SetFloat("_Intensity", 1.25f);
            });
            mane = Make("Ilhado/BorealVeil", "CervoCrina", material =>
            {
                material.SetVector("_Wave", new Vector4(0.02f, 0.3f, 0.6f, 1.2f));
                material.SetVector("_Rise", new Vector4(0.03f, 0.4f, 1f, 1.4f));
                material.SetFloat("_Rays", 2f);
                material.SetFloat("_Foot", 0.1f);
                material.SetFloat("_Cover", 0.55f);
                material.SetFloat("_Intensity", 0.9f);
                material.SetFloat("_Ends", 0.22f);
            });
            wall = Make("Ilhado/BorealVeil", "CervoCortina", material =>
            {
                material.SetColor("_Low", new Color(1.6f, 0.16f, 0.95f, 1f));
                material.SetColor("_Mid", new Color(0.55f, 0.3f, 1.55f, 1f));
                material.SetColor("_High", new Color(0.1f, 1.1f, 0.75f, 1f));
                material.SetVector("_Wave", new Vector4(0.12f, 1.1f, 0.2f, 0.8f));
                material.SetVector("_Rise", new Vector4(0.02f, 0.72f, 1.1f, 0.85f));
                material.SetFloat("_Rays", 0.75f);
                material.SetFloat("_Foot", 1.7f);
                material.SetFloat("_Cover", 0.85f);
                material.SetFloat("_Intensity", 1.35f);
                material.SetFloat("_Ends", 0.035f);
                material.SetFloat("_Softness", 0.35f);
                material.SetVector("_Near", new Vector4(0.2f, 0.9f, 0f, 0f));
            });
            beam = Make("Ilhado/BorealVeil", "CervoFeixe", material =>
            {
                material.SetColor("_Low", new Color(1.8f, 0.18f, 1.05f, 1f));
                material.SetColor("_Mid", new Color(1.05f, 0.24f, 1.6f, 1f));
                material.SetColor("_High", new Color(0.2f, 1.1f, 1.1f, 1f));
                material.SetVector("_Wave", new Vector4(0.06f, 0.5f, 0.3f, 1.4f));
                material.SetVector("_Rise", new Vector4(0.02f, 0.62f, 1.1f, 0.85f));
                material.SetFloat("_Rays", 1f);
                material.SetFloat("_Foot", 1.7f);
                material.SetFloat("_Cover", 0.5f);
                material.SetFloat("_Day", 0.8f);
                material.SetFloat("_Intensity", 1.15f);
                material.SetFloat("_Ends", 0.05f);
                material.SetFloat("_Softness", 0.35f);
                material.SetVector("_Near", new Vector4(-1.5f, 8f, 0f, 0f));
            });
            ghost = Make("Ilhado/BorealGhost", "CervoEco");
            floor = Make("Ilhado/BorealGround", "CervoCoroa", material => material.SetFloat("_Arms", 5f));
            strip = Make("Ilhado/BorealGround", "CervoTrilha", material => material.SetFloat("_Arms", 0f));
            heaven = Make("Ilhado/BorealSky", "CervoCeu");
        }

        static Rig BuildRig(Transform frame, int layer)
        {
            var rig = new Rig { frame = frame };
            foreach (BlenderPart part in model.parts)
            {
                if (part.triangles.Length > 0 || part.name.StartsWith("Veu")) continue;
                bool child = part.parent.Length > 0;
                GameObject bone = BuildKit.NewObject(part.name, child ? rig.bones[part.parent] : frame, layer);
                bone.transform.localPosition = child ? part.pivot - rig.pivots[part.parent] : part.pivot;
                rig.bones[part.name] = bone.transform;
                rig.pivots[part.name] = part.pivot;
            }
            return rig;
        }

        static SkinnedMeshRenderer Skin(Rig rig, string partName, Material material, bool shadows)
        {
            BlenderPart part = model.Part(partName);
            Mesh mesh = part.ToMesh("Cervo" + partName);
            mesh.bindposes = System.Array.ConvertAll(part.bones, bone => Matrix4x4.Translate(-rig.pivots[bone]));
            string path = meshFolder + "/Cervo" + partName + ".asset";
            if (AssetDatabase.LoadMainAssetAtPath(path) != null) AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(mesh, path);
            var skin = BuildKit.NewObject(partName, rig.frame, rig.frame.gameObject.layer).AddComponent<SkinnedMeshRenderer>();
            skin.sharedMesh = mesh;
            skin.sharedMaterial = material;
            skin.rootBone = rig.frame;
            skin.bones = System.Array.ConvertAll(part.bones, bone => rig.bones[bone]);
            skin.quality = SkinQuality.Bone4;
            skin.updateWhenOffscreen = false;
            skin.skinnedMotionVectors = false;
            skin.shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
            skin.receiveShadows = shadows;
            skin.localBounds = new Bounds(new Vector3(0f, 9f, 0.5f), new Vector3(16f, 22f, 22f));
            return skin;
        }

        static Renderer Plain(string name, Transform parent, Mesh mesh, Material material, bool shadows)
        {
            GameObject holder = BuildKit.NewObject(name, parent, parent != null ? parent.gameObject.layer : 0);
            MeshRenderer renderer = BuildKit.AddMesh(holder, mesh, material, shadows);
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return renderer;
        }

        static Vector3 Sample(List<Vector3> points, float t)
        {
            float x = t * (points.Count - 1);
            int i = Mathf.Clamp((int)x, 0, points.Count - 2);
            float u = x - i;
            Vector3 p0 = points[Mathf.Max(0, i - 1)];
            Vector3 p1 = points[i];
            Vector3 p2 = points[i + 1];
            Vector3 p3 = points[Mathf.Min(points.Count - 1, i + 2)];
            return 0.5f * (2f * p1 + (p2 - p0) * u + (2f * p0 - 5f * p1 + 4f * p2 - p3) * u * u + (3f * p1 - p0 - 3f * p2 + p3) * u * u * u);
        }

        static Mesh VeilMesh(string guide, string name, Vector3 origin, bool mirrored)
        {
            var low = new List<Vector3>();
            var high = new List<Vector3>();
            for (int i = 0; model.Has(guide + i + "B"); i++)
            {
                low.Add(Turn(model.Part(guide + i + "B").pivot, mirrored) - origin);
                high.Add(Turn(model.Part(guide + i + "T").pivot, mirrored) - origin);
            }
            var points = new List<Vector3>();
            var normals = new List<Vector3>();
            var uv = new List<Vector2>();
            var more = new List<Vector2>();
            var triangles = new List<int>();
            float along = 0f;
            Vector3 before = Sample(low, 0f);
            for (int c = 0; c <= veilColumns; c++)
            {
                float t = c / (float)veilColumns;
                Vector3 foot = Sample(low, t);
                Vector3 top = Sample(high, t);
                Vector3 next = Sample(low, Mathf.Min(1f, t + 0.02f)) - Sample(low, Mathf.Max(0f, t - 0.02f));
                Vector3 normal = Vector3.Cross(next, top - foot);
                normal = normal.sqrMagnitude > 0.000001f ? normal.normalized : Vector3.forward;
                along += Vector3.Distance(foot, before);
                before = foot;
                for (int r = 0; r <= veilRows; r++)
                {
                    points.Add(Vector3.Lerp(foot, top, r / (float)veilRows));
                    normals.Add(normal);
                    uv.Add(new Vector2(along, r / (float)veilRows));
                    more.Add(new Vector2(t, 0f));
                    if (c == veilColumns || r == veilRows) continue;
                    int i = c * (veilRows + 1) + r;
                    triangles.AddRange(new[] { i, i + 1, i + veilRows + 1, i + 1, i + veilRows + 2, i + veilRows + 1 });
                }
            }
            var mesh = new Mesh { name = name };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uv);
            mesh.SetUVs(1, more);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            Bounds bounds = mesh.bounds;
            bounds.Expand(9f);
            mesh.bounds = bounds;
            string path = veilFolder + "/" + name + ".asset";
            if (AssetDatabase.LoadMainAssetAtPath(path) != null) AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        static Vector3 Turn(Vector3 point, bool mirrored) => mirrored ? new Vector3(-point.x, point.y, point.z) : point;

        static void Veils(Rig rig, bool withMane)
        {
            Transform antlers = rig.bones["galhada"];
            Vector3 origin = rig.pivots["galhada"];
            foreach (string guide in new[] { "VeuPalma", "VeuCauda" })
            {
                for (int side = 0; side < 2; side++)
                {
                    string name = guide + (side == 0 ? "D" : "E");
                    Mesh mesh = VeilMesh(guide, name, origin, side == 1);
                    rig.veils.Add(Plain(name, antlers, mesh, veil, false));
                }
            }
            if (!withMane) return;
            rig.veils.Add(Plain("VeuCrina", rig.bones["pescoco1"], VeilMesh("VeuCrina", "VeuCrina", rig.pivots["pescoco1"], false), mane, false));
        }

        static StagBody Body(GameObject host, Rig rig)
        {
            var body = host.AddComponent<StagBody>();
            body.frame = rig.frame;
            body.core = rig.bones["corpo"];
            body.hips = rig.bones["quadril"];
            body.chest = rig.bones["peito"];
            body.neckLow = rig.bones["pescoco1"];
            body.neckHigh = rig.bones["pescoco2"];
            body.head = rig.bones["cabeca"];
            body.jaw = rig.bones["mandibula"];
            body.earLeft = rig.bones["orelhaE"];
            body.earRight = rig.bones["orelhaD"];
            body.tail = rig.bones["cauda"];
            body.antlers = rig.bones["galhada"];
            body.legs = new StagBody.Leg[4];
            for (int i = 0; i < 4; i++)
            {
                bool front = i < 2;
                string label = (front ? "F" : "T") + (i % 2 == 0 ? "E" : "D");
                Vector3 hoof = rig.pivots["casco" + label];
                body.legs[i] = new StagBody.Leg { upper = rig.bones["ombro" + label], middle = rig.bones["braco" + label], lower = rig.bones["canela" + label], hoof = rig.bones["casco" + label], front = front, side = i % 2 == 0 ? -1f : 1f, sole = new Vector3(hoof.x, 0f, front ? 1.75f : -2.55f) };
            }
            return body;
        }

        static void Library()
        {
            var library = ScriptableObject.CreateInstance<StagFx>();
            library.name = StagFx.resourcePath;
            library.ghost = Ghost();
            library.curtain = Curtain();
            library.crown = Crown();
            library.rod = Rod();
            library.bolt = Bolt();
            library.sky = Sky();
            library.print = Print();
            library.echoHit = EchoHit();
            library.echoShot = EchoShot();
            library.tunable = new[] { horn, veil, mane, wall, beam, ghost, floor, strip, heaven };
            BuildKit.EnsureParentFolder(libraryPath);
            BuildKit.SaveAsset(library, libraryPath);
        }

        static StagGhost Ghost()
        {
            GameObject root = BuildKit.NewObject("CervoEco");
            Transform frame = BuildKit.NewObject("Visual", root.transform).transform;
            Rig rig = BuildRig(frame, 0);
            Veils(rig, false);
            var look = root.AddComponent<StagLook>();
            look.spirit = Skin(rig, "Eco", ghost, false);
            look.veils = rig.veils.ToArray();
            look.crest = rig.bones["galhada"];
            var spirit = root.AddComponent<StagGhost>();
            spirit.body = Body(root, rig);
            spirit.look = look;
            ParticleSystem wake = Loop(BuildKit.NewObject("Rastro", rig.bones["corpo"]), 46f, 1.1f, 1.2f, 0.5f, pink, green);
            ParticleSystem.ShapeModule shape = wake.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(2f, 4f, 5f);
            spirit.wake = wake;
            return BuildKit.SavePrefab(root, localFolder + "/CervoEco.prefab").GetComponent<StagGhost>();
        }

        static StagCurtain Curtain()
        {
            GameObject root = BuildKit.NewObject("CervoCortina");
            var curtain = root.AddComponent<StagCurtain>();
            curtain.sheetRenderer = (MeshRenderer)Plain("Pano", root.transform, null, wall, false);
            curtain.sheet = curtain.sheetRenderer.GetComponent<MeshFilter>();
            curtain.trailRenderer = (MeshRenderer)Plain("Trilhas", root.transform, null, strip, false);
            curtain.trail = curtain.trailRenderer.GetComponent<MeshFilter>();
            curtain.voice = Voice(root.transform, 0.9f);
            return BuildKit.SavePrefab(root, localFolder + "/CervoCortina.prefab").GetComponent<StagCurtain>();
        }

        static StagCrown Crown()
        {
            GameObject root = BuildKit.NewObject("CervoCoroa");
            var crown = root.AddComponent<StagCrown>();
            crown.floorRenderer = (MeshRenderer)Plain("Chao", root.transform, null, floor, false);
            crown.floor = crown.floorRenderer.GetComponent<MeshFilter>();
            crown.armRenderer = (MeshRenderer)Plain("Feixes", root.transform, null, beam, false);
            crown.arms = crown.armRenderer.GetComponent<MeshFilter>();
            crown.voice = Voice(root.transform, 0.7f);
            return BuildKit.SavePrefab(root, localFolder + "/CervoCoroa.prefab").GetComponent<StagCrown>();
        }

        static SoundLoop Voice(Transform parent, float pitch)
        {
            GameObject holder = BuildKit.NewObject("Som", parent);
            holder.transform.localPosition = Vector3.up * 3f;
            var loop = holder.AddComponent<SoundLoop>();
            loop.sound = SfxId.StagAurora;
            loop.pitch = pitch;
            loop.range = 75f;
            loop.fadeIn = 0.5f;
            loop.fadeOut = 0.5f;
            return loop;
        }

        static StagRod Rod()
        {
            BlenderModel ice = BossShapes.Load("cervo_haste");
            GameObject root = BuildKit.NewObject("CervoHaste");
            BossShapes.Dress(root, ice, "Base", meshFolder + "/CervoHasteBase");
            GameObject body = BuildKit.NewObject("Corpo", root.transform);
            var shines = new List<Renderer>();
            BossShapes.Dress(body, ice, "Haste", meshFolder + "/CervoHaste", shines);
            var rod = root.AddComponent<StagRod>();
            rod.body = body.transform;
            rod.glows = shines.ToArray();
            rod.tip = BuildKit.NewObject("Ponta", body.transform).transform;
            rod.tip.localPosition = new Vector3(0f, 4.6f, 0f);
            rod.bursts = new[] { Burst(root, "Gelo", 18, 0.8f, 9f, 0.55f, Swatch.Ice, Swatch.GlacierIce, 2f, 40f, 0.9f), Burst(root, "Neve", 14, 1.1f, 4f, 2f, Swatch.Snow, Swatch.SnowShadow, 0.1f, 86f, 1.2f) };
            GameObject shards = BuildKit.NewObject("Quebra", root.transform);
            shards.transform.localPosition = Vector3.up * 2.4f;
            rod.shatter = Burst(shards, null, 26, 0.9f, 7f, 0.5f, Swatch.Ice, Swatch.GlacierBlue, 2f, 85f, 0.6f);
            Glitter(shards, 16, 1.1f, 5f, 0.4f, green, cyan, 85f, 0.6f);
            return BuildKit.SavePrefab(root, localFolder + "/CervoHaste.prefab").GetComponent<StagRod>();
        }

        static ElectricArc Bolt()
        {
            const string source = AssetPaths.localPrefabs + "/Bosses/Cervo/CervoRaio.prefab";
            GameObject original = FindArc();
            if (original == null)
            {
                Debug.LogError("[Builder] Cervo Boreal: raio elétrico ausente; rode o WeaponBuilder antes.");
                return null;
            }
            GameObject copy = Object.Instantiate(original);
            copy.name = "CervoRaio";
            var arc = copy.GetComponent<ElectricArc>();
            arc.maxOffset = 1.5f;
            arc.roughness = 0.16f;
            arc.refresh = 0.045f;
            return BuildKit.SavePrefab(copy, source).GetComponent<ElectricArc>();
        }

        static GameObject FindArc()
        {
            foreach (string guid in AssetDatabase.FindAssets("ElectricArc t:Prefab"))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                if (prefab != null && prefab.GetComponent<ElectricArc>() != null) return prefab;
            }
            return null;
        }

        static BorealSky Sky()
        {
            GameObject root = BuildKit.NewObject("CervoCeu");
            var sky = root.AddComponent<BorealSky>();
            var cube = new Mesh { name = "CuboBoreal" };
            cube.vertices = new[] { new Vector3(-1f, -1f, -1f), new Vector3(1f, -1f, -1f), new Vector3(1f, 1f, -1f), new Vector3(-1f, 1f, -1f), new Vector3(-1f, -1f, 1f), new Vector3(1f, -1f, 1f), new Vector3(1f, 1f, 1f), new Vector3(-1f, 1f, 1f) };
            cube.triangles = new[] { 0, 2, 1, 0, 3, 2, 4, 5, 6, 4, 6, 7, 0, 1, 5, 0, 5, 4, 3, 7, 6, 3, 6, 2, 0, 4, 7, 0, 7, 3, 1, 2, 6, 1, 6, 5 };
            cube.bounds = new Bounds(Vector3.zero, Vector3.one * 2f);
            sky.dome = Plain("Abobada", root.transform, BuildKit.SaveMesh(cube, veilFolder + "/CuboBoreal.asset"), heaven, false);
            return BuildKit.SavePrefab(root, localFolder + "/CervoCeu.prefab").GetComponent<BorealSky>();
        }

        static GameObject Print()
        {
            GameObject root = BuildKit.NewObject("CervoPasso");
            Burst(root, null, 9, 0.8f, 2.6f, 1f, Swatch.Snow, Swatch.SnowShadow, 0.4f, 84f, 0.5f);
            Glitter(root, 7, 1.5f, 1.3f, 0.2f, green, cyan, 60f, 0.5f);
            return Vfx(root, 1.2f);
        }

        static GameObject EchoHit()
        {
            GameObject root = BuildKit.NewObject("EcoGolpe");
            Glitter(root, 14, 0.45f, 4.5f, 0.09f, green, pink, 88f, 0.08f);
            Circle(root, 20, 0.35f, 3.4f, 0.07f, cyan, pink, 0.12f);
            return Vfx(root, 0.6f);
        }

        static GameObject EchoShot()
        {
            GameObject root = BuildKit.NewObject("EcoTiro");
            Circle(root, 14, 0.28f, 1.5f, 0.035f, green, pink, 0.05f);
            Glitter(root, 6, 0.3f, 2.2f, 0.03f, cyan, green, 22f, 0.02f);
            return Vfx(root, 0.45f);
        }

        static ParticleSystem Burst(GameObject host, string child, int count, float lifetime, float speed, float size, Swatch light, Swatch dark, float gravity, float cone, float radius)
        {
            GameObject holder = child != null || host.GetComponent<ParticleSystem>() != null ? BuildKit.NewObject(child ?? "Parte", host.transform) : host;
            ParticleSystem system = BuildKit.AddBurstParticles(holder, particle, count, lifetime, speed, size);
            ParticleSystem.MainModule main = system.main;
            main.startColor = new ParticleSystem.MinMaxGradient((Color)Palette.ColorOf(light), (Color)Palette.ColorOf(dark));
            main.gravityModifier = gravity;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            shape.angle = cone;
            shape.radius = radius;
            BossPuffs.Dress(system, light, dark);
            return system;
        }

        static ParticleSystem Glitter(GameObject host, int count, float lifetime, float speed, float size, Color a, Color b, float cone, float radius)
        {
            ParticleSystem system = Shine(BuildKit.NewObject("Brilho", host.transform), count, lifetime, speed, size, a, b);
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            shape.angle = cone;
            shape.radius = radius;
            return system;
        }

        static ParticleSystem Circle(GameObject host, int count, float lifetime, float speed, float size, Color a, Color b, float radius)
        {
            ParticleSystem system = Shine(BuildKit.NewObject("Anel", host.transform), count, lifetime, speed, size, a, b);
            ParticleSystem.MainModule main = system.main;
            main.startSpeed = speed;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = radius;
            shape.radiusThickness = 0f;
            return system;
        }

        static ParticleSystem Shine(GameObject holder, int count, float lifetime, float speed, float size, Color a, Color b)
        {
            ParticleSystem system = BuildKit.AddBurstParticles(holder, particle, count, lifetime, speed, size);
            ParticleSystem.MainModule main = system.main;
            main.gravityModifier = -0.12f;
            BossPuffs.Dress(system, Swatch.Crystal, Swatch.White);
            main.startColor = new ParticleSystem.MinMaxGradient(a, b);
            return system;
        }

        static ParticleSystem Loop(GameObject host, float rate, float lifetime, float speed, float size, Color a, Color b)
        {
            var system = host.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = system.main;
            main.playOnAwake = true;
            main.loop = true;
            main.duration = 1f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime * 0.6f, lifetime);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.3f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.4f, size);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = -0.05f;
            main.maxParticles = Mathf.CeilToInt(rate * lifetime * 2.5f) + 16;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = rate;
            var renderer = host.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = particle;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            BossPuffs.Dress(system, Swatch.Crystal, Swatch.White);
            main.startColor = new ParticleSystem.MinMaxGradient(a, b);
            return system;
        }

        static GameObject Vfx(GameObject root, float lifetime)
        {
            root.AddComponent<VfxPlayer>().lifetime = BossPuffs.Span(root, lifetime);
            return BuildKit.SavePrefab(root, localFolder + "/" + root.name + ".prefab");
        }

        static GameObject Impact()
        {
            GameObject root = BuildKit.NewObject("CervoImpacto");
            Burst(root, null, 26, 0.9f, 10f, 0.9f, Swatch.Snow, Swatch.SnowShadow, 1.5f, 56f, 1.2f);
            Glitter(root, 22, 1.2f, 9f, 0.4f, green, pink, 70f, 1.2f);
            return Vfx(root, 1.2f);
        }

        static GameObject StompBurst()
        {
            GameObject root = BuildKit.NewObject("CervoPisada");
            Burst(root, null, 18, 0.9f, 7f, 0.5f, Swatch.Ice, Swatch.GlacierBlue, 2f, 55f, 0.7f);
            Burst(root, "Neve", 16, 1.1f, 5f, 1.6f, Swatch.Snow, Swatch.SnowShadow, 0.2f, 85f, 1f);
            ParticleSystem ring = Circle(root, 46, 0.9f, 12f, 0.42f, green, cyan, 0.8f);
            ParticleSystem.ShapeModule shape = ring.shape;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            ring.transform.localPosition = Vector3.up * 0.4f;
            return Vfx(root, 1.2f);
        }

        static GameObject Flare()
        {
            GameObject root = BuildKit.NewObject("CervoClarao");
            Glitter(root, 40, 1.8f, 9f, 0.55f, green, pink, 88f, 1.8f);
            Circle(root, 40, 1f, 10f, 0.45f, cyan, pink, 1.5f);
            return Vfx(root, 1.9f);
        }

        static GameObject Fade()
        {
            GameObject root = BuildKit.NewObject("CervoMorte");
            Glitter(root, 70, 3.4f, 6f, 0.6f, green, pink, 60f, 3f);
            Burst(root, "Neve", 26, 1.6f, 6f, 1.6f, Swatch.Snow, Swatch.SnowShadow, 0.2f, 86f, 3f);
            return Vfx(root, 3.4f);
        }

        static void Boss()
        {
            GameObject root = BuildKit.NewObject("CervoBoreal", null, Layers.boss);
            root.AddComponent<NetworkObject>();
            NetworkTransform sync = root.AddComponent<NetworkTransform>();
            sync.AuthorityMode = NetworkTransform.AuthorityModes.Server;
            sync.SyncPositionX = true;
            sync.SyncPositionY = true;
            sync.SyncPositionZ = true;
            sync.SyncRotAngleX = false;
            sync.SyncRotAngleY = true;
            sync.SyncRotAngleZ = false;
            sync.SyncScaleX = false;
            sync.SyncScaleY = false;
            sync.SyncScaleZ = false;
            sync.InLocalSpace = false;
            sync.Interpolate = true;
            sync.UseHalfFloatPrecision = false;
            sync.UseUnreliableDeltas = false;
            sync.PositionThreshold = 0.01f;
            sync.RotAngleThreshold = 0.3f;
            var solid = root.AddComponent<Rigidbody>();
            solid.isKinematic = true;
            solid.useGravity = false;
            solid.interpolation = RigidbodyInterpolation.None;
            CervoBoreal stag = root.AddComponent<CervoBoreal>();
            Transform holder = BuildKit.NewObject("Rig", root.transform, Layers.boss).transform;
            Transform frame = BuildKit.NewObject("Visual", holder, Layers.boss).transform;
            Rig rig = BuildRig(frame, Layers.boss);
            Veils(rig, true);
            var look = root.AddComponent<StagLook>();
            look.body = Skin(rig, "Corpo", lit, true);
            look.marks = Skin(rig, "Brilho", glow, false);
            look.spirit = Skin(rig, "Eco", ghost, false);
            look.horns = Plain("Galhada", rig.bones["galhada"], BossShapes.Save(model, "Galhada", meshFolder + "/CervoGalhada"), horn, true);
            look.veils = rig.veils.ToArray();
            look.crest = BuildKit.NewObject("Coroa", rig.bones["galhada"], Layers.boss).transform;
            look.crest.localPosition = new Vector3(0f, 2.9f, 0.1f);
            look.halo = BuildKit.NewObject("Halo", look.crest, Layers.boss).AddComponent<Light>();
            look.halo.type = LightType.Point;
            look.halo.range = 34f;
            look.halo.intensity = 0f;
            look.halo.shadows = LightShadows.None;
            look.halo.enabled = false;
            look.motes = Loop(BuildKit.NewObject("Centelhas", look.crest, Layers.boss), 16f, 2.6f, 0.7f, 0.26f, green, pink);
            ParticleSystem.ShapeModule cloud = look.motes.shape;
            cloud.shapeType = ParticleSystemShapeType.Box;
            cloud.scale = new Vector3(7f, 5f, 3.5f);
            stag.body = Body(root, rig);
            stag.look = look;
            Hitboxes(rig);
            stag.fx = new[] { Impact(), StompBurst(), Flare(), Fade() };
            stag.deathFxIndex = 3;
            stag.bossId = bossId;
            stag.displayName = "Cervo Boreal";
            stag.relicItemId = "reliquia_" + bossId;
            stag.chestTitle = "Baú do Cervo Boreal";
            stag.baseHealth = 5400f;
            stag.baseDamage = 29f;
            stag.moveSpeed = 7f;
            stag.turnSpeed = 105f;
            stag.radius = 3.1f;
            stag.height = 13f;
            stag.contactPush = 5f;
            stag.aggroRange = 90f;
            stag.leashRange = 150f;
            stag.phaseTwoAt = 0.5f;
            stag.introDuration = 5f;
            stag.deathDuration = 7.5f;
            stag.headCenter = new Vector3(0f, 10.4f, 4.4f);
            stag.headRadius = 1.4f;
            stag.roarSound = SfxId.StagCall;
            stag.roarPitch = 0.8f;
            stag.roarDuration = 1.8f;
            stag.telegraphSound = SfxId.StagEcho;
            stag.telegraphPitch = 1.4f;
            stag.telegraphColor = new Color(1f, 0.16f, 0.6f, 1f);
            stag.rig = holder;
            stag.visual = frame;
            BuildKit.SavePrefab(root, prefabPath);
        }

        static void Hitboxes(Rig rig)
        {
            Capsule(rig.bones["corpo"], new Vector3(0f, 0.15f, -0.25f), 1.12f, 6.4f, 2);
            Capsule(rig.bones["peito"], new Vector3(0f, -0.1f, 0.35f), 1.3f, 3.6f, 1);
            Vector3 low = rig.pivots["pescoco2"] - rig.pivots["pescoco1"];
            Along(rig.bones["pescoco1"], Vector3.zero, low, 0.95f);
            Along(rig.bones["pescoco2"], Vector3.zero, rig.pivots["cabeca"] - rig.pivots["pescoco2"], 0.72f);
            Along(rig.bones["cabeca"], new Vector3(0f, 0.15f, -0.1f), new Vector3(0f, -0.75f, 1.75f), 0.62f);
            foreach (string label in new[] { "FE", "FD", "TE", "TD" })
            {
                Vector3 upper = rig.pivots["braco" + label] - rig.pivots["ombro" + label];
                Vector3 middle = rig.pivots["canela" + label] - rig.pivots["braco" + label];
                Vector3 lower = rig.pivots["casco" + label] - rig.pivots["canela" + label];
                Along(rig.bones["ombro" + label], Vector3.zero, upper, 0.55f);
                Along(rig.bones["braco" + label], Vector3.zero, middle, 0.42f);
                Along(rig.bones["canela" + label], Vector3.zero, lower + Vector3.down * 0.4f, 0.34f);
            }
        }

        static void Capsule(Transform bone, Vector3 center, float radius, float height, int direction)
        {
            var capsule = BuildKit.NewObject("Alvo", bone, Layers.boss).AddComponent<CapsuleCollider>();
            capsule.center = center;
            capsule.radius = radius;
            capsule.height = height;
            capsule.direction = direction;
        }

        static void Along(Transform bone, Vector3 from, Vector3 to, float radius)
        {
            GameObject holder = BuildKit.NewObject("Alvo", bone, Layers.boss);
            holder.transform.localPosition = (from + to) * 0.5f;
            holder.transform.localRotation = Quaternion.FromToRotation(Vector3.up, to - from);
            var capsule = holder.AddComponent<CapsuleCollider>();
            capsule.radius = radius;
            capsule.height = (to - from).magnitude + radius * 1.4f;
            capsule.direction = 1;
        }
    }
}
