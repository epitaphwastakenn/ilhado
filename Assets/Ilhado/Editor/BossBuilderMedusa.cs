using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static class BossBuilderMedusa
    {
        const string meshFolder = AssetPaths.meshes + "/Bosses/Medusa";
        const string localFolder = AssetPaths.localPrefabs + "/Bosses/Medusa";
        const string materialFolder = AssetPaths.materials + "/Bosses/Medusa";
        const string netFolder = AssetPaths.netPrefabs + "/Bosses";
        const string libraryPath = AssetPaths.root + "/Resources/" + LumeLibrary.resourcePath + ".asset";
        const int backCull = (int)CullMode.Back;
        const int threadCount = MedusaShape.lobes * 2;

        static readonly Vector3 towerPivot = new Vector3(0f, 2f, 0f);
        static readonly Vector3 bellPivot = new Vector3(0f, 1.5f, 0f);
        static readonly Vector3 lumePivot = new Vector3(0f, -2.55f, 0f);

        static Material lit => AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.paletteLitMaterial);
        static Material glow => AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.paletteGlowMaterial);
        static Texture palette => AssetDatabase.LoadAssetAtPath<Texture2D>(AssetPaths.paletteTexture);

        public static void Run()
        {
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(localFolder);
            BuildKit.EnsureFolder(materialFolder);
            BuildKit.EnsureFolder(netFolder + "/Extras");
            GameObject arc = Arc();
            GameObject[] effects = Effects();
            GameObject floor = Floor(false);
            GameObject sheet = Floor(true);
            GameObject arms = Arms();
            GameObject spawnling = Spawnling();
            GameObject mirror = Mirror();
            Boss(arc, effects, floor, sheet, arms, spawnling, mirror);
            Library(arc);
            AssetDatabase.SaveAssets();
            Debug.Log("[Builder] Chefe Medusa do Lume pronto.");
        }

        static Material Fresh(string shaderName, string name)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader == null) throw new System.InvalidOperationException("[Builder] Shader ausente: " + shaderName);
            var material = new Material(shader) { name = name };
            if (material.HasProperty("_BaseMap")) material.SetTexture("_BaseMap", palette);
            return material;
        }

        static Material Keep(Material material) => BuildKit.SaveAsset(material, materialFolder + "/" + material.name + ".mat");

        static Material Jelly(string name, int queue, params (string key, float value)[] values)
        {
            Material material = Fresh("Ilhado/LumeBell", name);
            material.SetFloat("_Cull", backCull);
            foreach ((string key, float value) in values) material.SetFloat(key, value);
            material.renderQueue = (int)RenderQueue.Transparent + queue;
            return Keep(material);
        }

        static Material Strand(string name, int queue, params (string key, float value)[] values)
        {
            Material material = Fresh("Ilhado/LumeStrand", name);
            foreach ((string key, float value) in values) material.SetFloat(key, value);
            material.renderQueue = (int)RenderQueue.Transparent + queue;
            return Keep(material);
        }

        static Material DomeMaterial() => Jelly("MedusaVidro", -10, ("_Clear", 0.2f), ("_Edge", 0.88f), ("_Power", 1.7f), ("_Shine", 0.5f), ("_Lit", 0.8f), ("_Glint", 1f), ("_Rim", 0.95f), ("_Wave", 1.1f), ("_Lip", 0.55f), ("_Ember", 0.16f), ("_EmberReach", 2.2f));

        static Material LiningMaterial() => Jelly("MedusaForro", -14, ("_Clear", 0.6f), ("_Edge", 0.95f), ("_Power", 1.4f), ("_Shine", 0.4f), ("_Lit", 0.6f), ("_Glint", 0.3f), ("_Rim", 0.5f), ("_Wave", 0.8f), ("_Lip", 0.4f), ("_Ember", 0.3f), ("_EmberReach", 3.4f), ("_ZWrite", 0f));

        static Material TraceMaterial() => Jelly("MedusaTraco", -11, ("_Clear", 1f), ("_Edge", 1f), ("_Shine", 1.7f), ("_Lit", 0.3f), ("_Glint", 0.2f), ("_Rim", 0.3f), ("_Wave", 2.4f), ("_Hot", 3.4f), ("_Ember", 0f));

        static Material VeinMaterial() => Jelly("MedusaCanais", -13, ("_Clear", 1f), ("_Edge", 1f), ("_Shine", 1f), ("_Lit", 0.3f), ("_Glint", 0.2f), ("_Rim", 0.2f), ("_Wave", 1.6f), ("_Hot", 3f), ("_Ember", 0.1f), ("_EmberReach", 2f));

        static Material VeilMaterial() => Strand("MedusaVeus", -12, ("_Clear", 0.36f), ("_Edge", 0.82f), ("_Power", 1.3f), ("_Shine", 0.75f), ("_Lit", 0.5f), ("_Glint", 0.35f), ("_Rim", 0.7f), ("_Flow", 0.9f), ("_FlowSpan", 1.3f), ("_FlowSpeed", 0.45f), ("_TipFade", 0.3f), ("_Count", MedusaStrands.nodes), ("_Waves", 5f), ("_WaveSpeed", 2f), ("_Twist", 2.4f));

        static Material ThreadMaterial() => Strand("MedusaFios", -12, ("_Clear", 0.9f), ("_Edge", 1f), ("_Power", 1.2f), ("_Shine", 1.1f), ("_Lit", 0.4f), ("_Glint", 0.3f), ("_Rim", 0.3f), ("_Hot", 5f), ("_Flow", 2f), ("_FlowSpan", 1.2f), ("_FlowSpeed", 0.6f), ("_TipFade", 0.08f), ("_Count", MedusaStrands.nodes));

        static Material RayMaterial()
        {
            Material material = Fresh("Ilhado/LumeRay", "MedusaRaios");
            material.renderQueue = (int)RenderQueue.Transparent - 20;
            return Keep(material);
        }

        static Mesh Rays()
        {
            const int sides = 48;
            float[] rings = { 0f, 0.12f, 0.4f, 1f };
            var points = new List<Vector3>();
            var normals = new List<Vector3>();
            var triangles = new List<int>();
            for (int r = 0; r < rings.Length; r++)
            {
                for (int k = 0; k <= sides; k++)
                {
                    points.Add(Around(1f, rings[r], k, sides));
                    normals.Add(Vector3.up);
                }
            }
            for (int r = 0; r < rings.Length - 1; r++)
            {
                for (int k = 0; k < sides; k++)
                {
                    int a = r * (sides + 1) + k;
                    int b = a + sides + 1;
                    triangles.AddRange(new[] { a, b, a + 1, a + 1, b, b + 1 });
                }
            }
            var mesh = new Mesh { name = "MedusaRaios" };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetTriangles(triangles, 0);
            return Stretch(BuildKit.SaveMesh(mesh, meshFolder + "/MedusaRaios.asset"), new Vector3(0f, -5f, 0f), new Vector3(72f, 24f, 72f));
        }

        static Material Lantern(string name, Material source, Color strength)
        {
            var material = new Material(source) { name = name };
            material.SetTexture("_EmissionMap", palette);
            material.SetColor("_EmissionColor", strength);
            material.EnableKeyword("_EMISSION");
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeDirectEmission;
            return Keep(material);
        }

        static Mesh Stretch(Mesh mesh, Vector3 center, Vector3 size)
        {
            mesh.bounds = new Bounds(center, size);
            EditorUtility.SetDirty(mesh);
            return mesh;
        }

        static Mesh Shell(BlenderModel model, string part, float room) => Shell(model, part, part, room);

        static Mesh Shell(BlenderModel model, string part, string file, float room)
        {
            Mesh mesh = BuildKit.SaveMesh(model.Part(part).ToMesh(part), meshFolder + "/" + file + ".asset");
            Bounds bounds = mesh.bounds;
            bounds.Expand(room);
            return Stretch(mesh, bounds.center, bounds.size);
        }

        static float Shine(Vector2 uv)
        {
            if (Same(uv, Swatch.LumeWhite) || Same(uv, Swatch.TorchGlow)) return 1f;
            return Same(uv, Swatch.LumeCyan) || Same(uv, Swatch.GeodePink) ? 0.6f : 0.25f;
        }

        static bool Same(Vector2 uv, Swatch swatch) => (Palette.Uv(swatch) - uv).sqrMagnitude < 0.0000001f;

        static void Weave(List<Vector3> points, List<Vector2> paints, List<Vector4> strands, List<int> triangles, BlenderPart part, int count, int first)
        {
            for (int k = 0; k < count; k++)
            {
                int start = points.Count;
                for (int i = 0; i < part.points.Length; i++)
                {
                    points.Add(part.points[i]);
                    paints.Add(part.uvs[i]);
                    strands.Add(new Vector4(k + first, (k + first) * 1.9f % 6.28f, Shine(part.uvs[i]), 0f));
                }
                for (int i = 0; i < part.triangles.Length; i++) triangles.Add(start + part.triangles[i]);
            }
        }

        static Mesh Threads(string file, Vector3 center, Vector3 size, params (BlenderPart part, int count)[] groups)
        {
            var points = new List<Vector3>();
            var paints = new List<Vector2>();
            var strands = new List<Vector4>();
            var triangles = new List<int>();
            int first = 0;
            foreach ((BlenderPart part, int count) in groups)
            {
                Weave(points, paints, strands, triangles, part, count, first);
                first += count;
            }
            var normals = new List<Vector3>(points.Count);
            for (int i = 0; i < points.Count; i++) normals.Add(Vector3.up);
            var mesh = new Mesh { name = file, indexFormat = points.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, paints);
            mesh.SetUVs(1, strands);
            mesh.SetTriangles(triangles, 0);
            return Stretch(BuildKit.SaveMesh(mesh, meshFolder + "/" + file + ".asset"), center, size);
        }

        static Renderer Place(string name, Transform parent, Mesh mesh, Material material, bool shadows)
        {
            GameObject node = BuildKit.NewObject(name, parent, parent.gameObject.layer);
            MeshRenderer renderer = BuildKit.AddMesh(node, mesh, material, shadows);
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return renderer;
        }

        static void Solid(List<Renderer> list, Transform parent, BlenderModel model, string part, Material plain, Material polished, bool shadows)
        {
            if (Filled(model, part)) list.Add(Place(part, parent, Shell(model, part, 0.1f), plain, shadows));
            if (Filled(model, part + "_Polido")) list.Add(Place(part + "Polido", parent, Shell(model, part + "_Polido", 0.1f), polished, shadows));
            if (Filled(model, part + "_Brilho")) list.Add(Place(part + "Brilho", parent, Shell(model, part + "_Brilho", 0.1f), glow, false));
        }

        static bool Filled(BlenderModel model, string part) => model.Has(part) && model.Part(part).points.Length > 0;

        static MedusaSkin Dress(Transform visual, List<Collider> hulls, bool real)
        {
            BlenderModel model = BossShapes.Load("medusa_lume");
            MedusaSkin skin = visual.gameObject.AddComponent<MedusaSkin>();
            Material plain = Lantern("MedusaPedra", lit, new Color(0.5f, 0.45f, 0.42f, 1f));
            Material polished = Lantern("MedusaBronze", AssetDatabase.LoadAssetAtPath<Material>(BossShapes.polishedPath), new Color(0.46f, 0.38f, 0.3f, 1f));
            var frame = new Bounds(new Vector3(0f, -2f, 0f), new Vector3(34f, 30f, 34f));
            skin.threads = Place("Fios", visual, Threads("MedusaFios", frame.center, frame.size, (model.Part("Fio"), threadCount)), ThreadMaterial(), false);
            skin.veils = Place("Veus", visual, Threads("MedusaVeus", frame.center, frame.size, (model.Part("Veu"), 5), (model.Part("Renda"), 5)), VeilMaterial(), false);
            skin.rays = Place("Raios", visual, Rays(), RayMaterial(), false);
            Transform bulk = BuildKit.NewObject("Corpo", visual, Layers.boss).transform;
            skin.bulk = bulk;
            skin.jellies = new[]
            {
                Place("Sino", bulk, Shell(model, "Sino_Gel", 4f), DomeMaterial(), false),
                Place("Traco", bulk, Shell(model, "Sino_Brilho", 4f), TraceMaterial(), false),
                Place("Forro", bulk, Shell(model, "Dentro_Gel", 4f), LiningMaterial(), false),
                Place("Canais", bulk, Shell(model, "Dentro_Brilho", 4f), VeinMaterial(), false)
            };
            var stones = new List<Renderer>();
            var metal = new List<Renderer>();
            Transform tower = BuildKit.NewObject("Torre", bulk, Layers.boss).transform;
            tower.localPosition = towerPivot;
            Solid(stones, tower, model, "Torre", plain, polished, real);
            Transform bell = BuildKit.NewObject("Sineta", bulk, Layers.boss).transform;
            bell.localPosition = bellPivot;
            Solid(metal, bell, model, "Sineta", plain, polished, real);
            Transform lume = BuildKit.NewObject("Lume", bell, Layers.boss).transform;
            lume.localPosition = lumePivot;
            Solid(metal, lume, model, "Lume", plain, polished, false);
            skin.tower = tower;
            skin.bell = bell;
            skin.lume = lume;
            skin.solids = stones.ToArray();
            skin.bellSolids = metal.ToArray();
            skin.halo = Lamp(bulk, new Vector3(0f, -1.6f, 0f), new Color(0.44f, 0.66f, 1f), 30f, 5f);
            skin.haloPower = 5f;
            skin.ember = Lamp(bell, new Vector3(0f, -1.5f, 0f), new Color(1f, 0.72f, 0.38f), 12f, 14f);
            skin.emberPower = 14f;
            skin.motes = Motes(bulk);
            var hull = bulk.gameObject.AddComponent<MeshCollider>();
            hull.convex = true;
            hull.sharedMesh = Hull();
            hulls.Add(hull);
            var ball = bell.gameObject.AddComponent<SphereCollider>();
            ball.center = new Vector3(0f, -1.95f, 0f);
            ball.radius = 1.32f;
            hulls.Add(ball);
            return skin;
        }

        static Light Lamp(Transform parent, Vector3 position, Color color, float range, float intensity)
        {
            GameObject node = BuildKit.NewObject("Luz", parent, parent.gameObject.layer);
            node.transform.localPosition = position;
            var lamp = node.AddComponent<Light>();
            lamp.type = LightType.Point;
            lamp.color = color;
            lamp.range = range;
            lamp.intensity = intensity;
            lamp.shadows = LightShadows.None;
            return lamp;
        }

        static Mesh Hull()
        {
            var kit = new MeshKit();
            float[] radii = { 5.4f, 5.1f, 4.5f, 3.1f, 1f };
            float[] heights = { -0.6f, 1.2f, 4f, 6f, 6.95f };
            const int sides = 14;
            for (int r = 0; r < radii.Length - 1; r++)
            {
                for (int k = 0; k < sides; k++) kit.QuadFacing(Around(radii[r], heights[r], k, sides), Around(radii[r], heights[r], k + 1, sides), Around(radii[r + 1], heights[r + 1], k + 1, sides), Around(radii[r + 1], heights[r + 1], k, sides), Around(1f, 0.3f, k, sides), Swatch.White);
            }
            for (int k = 0; k < sides; k++)
            {
                kit.TriangleFacing(new Vector3(0f, heights[0], 0f), Around(radii[0], heights[0], k, sides), Around(radii[0], heights[0], k + 1, sides), Vector3.down, Swatch.White);
                kit.TriangleFacing(new Vector3(0f, 7.05f, 0f), Around(1f, 6.95f, k, sides), Around(1f, 6.95f, k + 1, sides), Vector3.up, Swatch.White);
            }
            return BuildKit.SaveMesh(kit, meshFolder + "/MedusaCasco.asset");
        }

        static Vector3 Around(float radius, float y, int index, int sides)
        {
            float angle = index * Mathf.PI * 2f / sides;
            return new Vector3(Mathf.Sin(angle) * radius, y, Mathf.Cos(angle) * radius);
        }

        static NetworkTransform Sync(GameObject root, bool turns)
        {
            NetworkTransform sync = root.AddComponent<NetworkTransform>();
            sync.AuthorityMode = NetworkTransform.AuthorityModes.Server;
            sync.SyncPositionX = true;
            sync.SyncPositionY = true;
            sync.SyncPositionZ = true;
            sync.SyncRotAngleX = false;
            sync.SyncRotAngleY = turns;
            sync.SyncRotAngleZ = false;
            sync.SyncScaleX = false;
            sync.SyncScaleY = false;
            sync.SyncScaleZ = false;
            sync.InLocalSpace = false;
            sync.Interpolate = true;
            sync.UseHalfFloatPrecision = true;
            sync.UseUnreliableDeltas = true;
            sync.PositionThreshold = 0.01f;
            sync.RotAngleThreshold = 0.5f;
            return sync;
        }

        static void Boss(GameObject arc, GameObject[] effects, GameObject floor, GameObject sheet, GameObject arms, GameObject spawnling, GameObject mirror)
        {
            GameObject root = BuildKit.NewObject("MedusaLume", null, Layers.boss);
            root.AddComponent<NetworkObject>();
            Sync(root, true);
            var body = root.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            body.interpolation = RigidbodyInterpolation.None;
            MedusaLume boss = root.AddComponent<MedusaLume>();
            GameObject rig = BuildKit.NewObject("Rig", root.transform, Layers.boss);
            GameObject visual = BuildKit.NewObject("Visual", rig.transform, Layers.boss);
            boss.rig = rig.transform;
            boss.visual = visual.transform;
            boss.skin = Dress(visual.transform, new List<Collider>(), true);
            boss.bossId = "medusa_lume";
            boss.displayName = "Medusa do Lume";
            boss.relicItemId = "reliquia_medusa_lume";
            boss.chestTitle = "Baú da Medusa do Lume";
            boss.baseHealth = 5200f;
            boss.baseDamage = 28f;
            boss.moveSpeed = 4.6f;
            boss.turnSpeed = 90f;
            boss.radius = 4.6f;
            boss.height = 7.6f;
            boss.hoverHeight = 7.8f;
            boss.headCenter = new Vector3(0f, -0.4f, 0f);
            boss.headRadius = 1.75f;
            boss.introDuration = 6f;
            boss.deathDuration = 8f;
            boss.contactPush = 0f;
            boss.roarSound = SfxId.MedusaCall;
            boss.roarPitch = 1f;
            boss.telegraphSound = SfxId.MedusaPulse;
            boss.telegraphPitch = 1.5f;
            boss.telegraphColor = new Color(1f, 0.38f, 0.74f, 1f);
            boss.mirrorPrefab = mirror;
            boss.floorPrefab = floor;
            boss.sheetPrefab = sheet;
            boss.armsPrefab = arms;
            boss.arcPrefab = arc;
            boss.spawnlingPrefab = spawnling;
            boss.fx = effects;
            boss.deathFxIndex = MedusaLume.fxDeath;
            BuildKit.SetLayerRecursively(root, Layers.boss);
            BuildKit.SavePrefab(root, netFolder + "/MedusaLume.prefab");
        }

        static GameObject Mirror()
        {
            GameObject root = BuildKit.NewObject("MedusaReflexo", null, Layers.boss);
            var body = root.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            MedusaMirror mirror = root.AddComponent<MedusaMirror>();
            GameObject visual = BuildKit.NewObject("Visual", root.transform, Layers.boss);
            var hulls = new List<Collider>();
            mirror.skin = Dress(visual.transform, hulls, false);
            mirror.hulls = hulls.ToArray();
            BuildKit.SetLayerRecursively(root, Layers.boss);
            return BuildKit.SavePrefab(root, localFolder + "/MedusaReflexo.prefab");
        }

        static GameObject Floor(bool sheet)
        {
            string name = sheet ? "MedusaLencol" : "MedusaChao";
            Material material = Fresh("Ilhado/LumeFloor", name);
            material.SetFloat("_Own", sheet ? 1f : 0f);
            material.SetFloat("_Cull", (float)(sheet ? CullMode.Off : CullMode.Front));
            material.SetFloat("_ZTest", (float)(sheet ? CompareFunction.LessEqual : CompareFunction.Always));
            material.renderQueue = (int)RenderQueue.Transparent + (sheet ? -8 : -60);
            Keep(material);
            material = AssetDatabase.LoadAssetAtPath<Material>(materialFolder + "/" + name + ".mat");
            GameObject root = BuildKit.NewObject(name);
            GameObject volume = BuildKit.NewObject("Volume", root.transform);
            BuildKit.AddMesh(volume, sheet ? Disc() : Drum(), material, false);
            LumeFloor floor = root.AddComponent<LumeFloor>();
            floor.body = volume.GetComponent<Renderer>();
            floor.volume = volume.transform;
            floor.ownMesh = sheet;
            return BuildKit.SavePrefab(root, localFolder + "/" + name + ".prefab");
        }

        static Mesh Drum()
        {
            var kit = new MeshKit();
            const int sides = 28;
            float wide = 1f / Mathf.Cos(Mathf.PI / sides);
            for (int k = 0; k < sides; k++)
            {
                Vector3 a = Around(wide, -0.5f, k, sides);
                Vector3 b = Around(wide, -0.5f, k + 1, sides);
                kit.QuadFacing(a, b, b + Vector3.up, a + Vector3.up, Around(1f, 0f, k, sides), Swatch.White);
                kit.TriangleFacing(new Vector3(0f, 0.5f, 0f), a + Vector3.up, b + Vector3.up, Vector3.up, Swatch.White);
                kit.TriangleFacing(new Vector3(0f, -0.5f, 0f), a, b, Vector3.down, Swatch.White);
            }
            return BuildKit.SaveMesh(kit, meshFolder + "/MedusaTambor.asset");
        }

        static Mesh Disc()
        {
            var kit = new MeshKit();
            const int sides = 32;
            for (int k = 0; k < sides; k++) kit.TriangleFacing(Vector3.zero, Around(1f, 0f, k, sides), Around(1f, 0f, k + 1, sides), Vector3.up, Swatch.White);
            return BuildKit.SaveMesh(kit, meshFolder + "/MedusaDisco.asset");
        }

        static GameObject Arms()
        {
            const int count = 6;
            const int segments = 108;
            const int sides = 3;
            const int cords = 3;
            const float turns = 8.5f;
            Swatch[] colors = { Swatch.LumeWhite, Swatch.LumeCyan, Swatch.LumeViolet };
            float[] shines = { 1f, 0.5f, 0.35f };
            var points = new List<Vector3>();
            var normals = new List<Vector3>();
            var paints = new List<Vector2>();
            var strands = new List<Vector4>();
            var triangles = new List<int>();
            for (int arm = 0; arm < count; arm++)
            {
                for (int cord = 0; cord < cords; cord++)
                {
                    int start = points.Count;
                    for (int i = 0; i <= segments; i++)
                    {
                        float t = i / (float)segments;
                        float wide = 1f - 0.35f * t;
                        float turn = Mathf.PI * 2f * (turns * t + cord / (float)cords);
                        Vector2 middle = i < segments ? new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * (0.25f * wide) : Vector2.zero;
                        float radius = (0.17f + 0.02f * cord) * wide * (cord == 0 && i % 12 == 6 ? 1.55f : 1f);
                        for (int s = 0; s < sides; s++)
                        {
                            float angle = turn + s * Mathf.PI * 2f / sides;
                            points.Add(new Vector3(middle.x + Mathf.Cos(angle) * radius, t, middle.y + Mathf.Sin(angle) * radius));
                            normals.Add(Vector3.up);
                            paints.Add(Palette.Uv(colors[cord]));
                            strands.Add(new Vector4(arm, arm * 1.7f + cord, shines[cord], 0f));
                        }
                    }
                    for (int i = 0; i < segments; i++)
                    {
                        for (int s = 0; s < sides; s++)
                        {
                            int n = (s + 1) % sides;
                            int a = start + i * sides + s;
                            int b = start + i * sides + n;
                            int c = start + (i + 1) * sides + n;
                            int d = start + (i + 1) * sides + s;
                            triangles.AddRange(new[] { a, d, b, b, d, c });
                        }
                    }
                }
            }
            var mesh = new Mesh { name = "MedusaBracos" };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, paints);
            mesh.SetUVs(1, strands);
            mesh.SetTriangles(triangles, 0);
            Mesh saved = Stretch(BuildKit.SaveMesh(mesh, meshFolder + "/MedusaBracos.asset"), new Vector3(0f, 4f, 0f), new Vector3(62f, 30f, 62f));
            Material material = Strand("MedusaBracos", -9, ("_Clear", 0.95f), ("_Edge", 1f), ("_Power", 1.2f), ("_Shine", 1.7f), ("_Lit", 0.3f), ("_Glint", 0.3f), ("_Rim", 0.8f), ("_Hot", 4f), ("_Flow", 3.4f), ("_FlowSpan", 5f), ("_FlowSpeed", 1.5f), ("_TipFade", 0.03f), ("_Count", 24f));
            GameObject root = BuildKit.NewObject("MedusaBracos");
            MedusaArms arms = root.AddComponent<MedusaArms>();
            arms.body = Place("Luz", root.transform, saved, material, false);
            arms.sparks = Sparks(root.transform);
            return BuildKit.SavePrefab(root, localFolder + "/MedusaBracos.prefab");
        }

        static GameObject Arc()
        {
            GameObject root = BuildKit.NewObject("MedusaArco");
            LumeArc arc = root.AddComponent<LumeArc>();
            Material core = Hot("MedusaRaioMiolo", WeaponFxMaterials.TracerCore(), 5f);
            arc.glow = Line(root.transform, "Aura", Hot("MedusaRaioAura", WeaponFxMaterials.TracerGlow(), 1.9f));
            arc.core = Line(root.transform, "Miolo", core);
            arc.twigs = new[] { Line(root.transform, "Galho0", core), Line(root.transform, "Galho1", core) };
            foreach (LineRenderer twig in arc.twigs) twig.widthCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0f));
            return BuildKit.SavePrefab(root, localFolder + "/MedusaArco.prefab");
        }

        static Material Hot(string name, Material source, float power)
        {
            var material = new Material(source) { name = name };
            material.SetColor("_BaseColor", new Color(power, power, power, 1f));
            return Keep(material);
        }

        static LineRenderer Line(Transform parent, string name, Material material)
        {
            var line = BuildKit.NewObject(name, parent).AddComponent<LineRenderer>();
            line.sharedMaterial = material;
            line.useWorldSpace = true;
            line.positionCount = 2;
            line.numCornerVertices = 1;
            line.numCapVertices = 1;
            line.alignment = LineAlignment.View;
            line.textureMode = LineTextureMode.Stretch;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.lightProbeUsage = LightProbeUsage.Off;
            line.reflectionProbeUsage = ReflectionProbeUsage.Off;
            line.enabled = false;
            return line;
        }

        static Material SmallJelly(string name, int queue, params (string key, float value)[] values)
        {
            Material material = Jelly(name, queue, values);
            material.SetFloat("_Top", 0.616f);
            material.SetFloat("_Low", -0.026f);
            material.SetFloat("_Grain", 0.8f);
            EditorUtility.SetDirty(material);
            return material;
        }

        static Renderer[] Baby(Transform bulk, BlenderModel model)
        {
            Material dome = SmallJelly("FilhoteVidro", -10, ("_Clear", 0.34f), ("_Edge", 0.92f), ("_Power", 1.6f), ("_Shine", 0.7f), ("_Lit", 0.7f), ("_Glint", 0.9f), ("_Rim", 0.9f), ("_Wave", 1f), ("_Lip", 0.5f), ("_Ember", 0.5f), ("_EmberReach", 0.24f));
            Material trace = SmallJelly("FilhoteTraco", -11, ("_Clear", 1f), ("_Edge", 1f), ("_Hot", 3f), ("_Shine", 1.7f), ("_Lit", 0.3f), ("_Glint", 0.2f), ("_Rim", 0.4f), ("_Wave", 1.6f), ("_Ember", 0f));
            Material lining = SmallJelly("FilhoteForro", -14, ("_Clear", 0.6f), ("_Edge", 0.95f), ("_Shine", 0.6f), ("_Lit", 0.6f), ("_Glint", 0.2f), ("_Rim", 0.6f), ("_Wave", 0.8f), ("_Ember", 0.6f), ("_EmberReach", 0.3f), ("_ZWrite", 0f));
            return new[] { Place("Sino", bulk, Shell(model, "Sino_Gel", "FilhoteSino", 0.4f), dome, false), Place("Traco", bulk, Shell(model, "Sino_Brilho", "FilhoteTraco", 0.4f), trace, false), Place("Forro", bulk, Shell(model, "Dentro_Gel", "FilhoteForro", 0.4f), lining, false) };
        }

        static Renderer BabyThreads(Transform root, BlenderModel model, int count, string file)
        {
            Material material = Strand("FilhoteFios", -12, ("_Clear", 0.9f), ("_Edge", 1f), ("_Shine", 1f), ("_Lit", 0.4f), ("_Glint", 0.2f), ("_Rim", 0.3f), ("_Flow", 1.6f), ("_FlowSpan", 1f), ("_FlowSpeed", 0.8f), ("_TipFade", 0.1f), ("_Count", MedusaStrands.nodes));
            return Place("Fios", root, Threads(file, Vector3.zero, Vector3.one * 5f, (model.Part("Fio"), count)), material, false);
        }

        static GameObject Spawnling()
        {
            BlenderModel model = BossShapes.Load("medusa_filhote");
            GameObject root = BuildKit.NewObject("FilhoteMedusa", null, Layers.boss);
            root.AddComponent<NetworkObject>();
            Sync(root, false);
            var body = root.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            MedusaSpawnling spawnling = root.AddComponent<MedusaSpawnling>();
            Transform bulk = BuildKit.NewObject("Corpo", root.transform, Layers.boss).transform;
            spawnling.bulk = bulk;
            spawnling.jellies = Baby(bulk, model);
            Place("Miolo", bulk, Shell(model, "Miolo_Brilho", "FilhoteMiolo", 0.05f), glow, false).transform.localPosition = model.Part("Miolo_Brilho").pivot;
            spawnling.strands = BabyThreads(root.transform, model, 6, "FilhoteFios");
            Lamp(bulk, new Vector3(0f, 0.1f, 0f), new Color(0.6f, 0.75f, 1f), 5f, 1.4f);
            var ball = root.AddComponent<SphereCollider>();
            ball.center = new Vector3(0f, 0.26f, 0f);
            ball.radius = 0.62f;
            BuildKit.SetLayerRecursively(root, Layers.boss);
            return BuildKit.SavePrefab(root, netFolder + "/Extras/FilhoteMedusa.prefab");
        }

        static void Library(GameObject arc)
        {
            BlenderModel model = BossShapes.Load("medusa_filhote");
            GameObject root = BuildKit.NewObject("SinoDePluma");
            JellyBell bell = root.AddComponent<JellyBell>();
            Transform bulk = BuildKit.NewObject("Corpo", root.transform).transform;
            bell.bulk = bulk;
            bell.jellies = Baby(bulk, model);
            bell.strands = BabyThreads(root.transform, model, 8, "PlumaFios");
            bell.glow = Lamp(bulk, new Vector3(0f, 0.1f, 0f), new Color(0.6f, 0.78f, 1f), 5f, 1f);
            var library = ScriptableObject.CreateInstance<LumeLibrary>();
            library.name = LumeLibrary.resourcePath;
            library.jellyBell = BuildKit.SavePrefab(root, localFolder + "/SinoDePluma.prefab");
            library.arc = arc;
            library.spark = Burst("MedusaFaisca", 0.7f, Mote(16, new Vector2(0.2f, 0.45f), new Vector2(2f, 6f), new Vector2(0.05f, 0.12f), Swatch.LumeWhite, Swatch.LumeViolet), Flash(0.9f, Swatch.LumeCyan));
            BuildKit.SaveAsset(library, libraryPath);
        }

        static Material SparkMaterial() => BuildKit.Load<Material>(BossPuffs.sparkPath);

        static Material ChunkMaterial() => BuildKit.Load<Material>(BossPuffs.chunkPath);

        static Color Of(Swatch swatch) => Palette.ColorOf(swatch);

        static FxSpec Mote(int count, Vector2 life, Vector2 speed, Vector2 size, Swatch a, Swatch b)
        {
            return new FxSpec { name = "Lume", kind = FxKind.Glow, material = SparkMaterial(), count = count, life = life, speed = speed, size = size, colorA = Of(a), colorB = Of(b), radius = 0.3f, drag = 0.12f, dragSpeed = 0.6f, fade = FxParticles.Alpha((0f, 1f), (0.6f, 0.85f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.6f), (0.15f, 1f), (1f, 0.2f)), fudge = -2f };
        }

        static FxSpec Flash(float size, Swatch swatch)
        {
            return new FxSpec { name = "Clarao", kind = FxKind.Glow, material = SparkMaterial(), count = 1, life = new Vector2(0.12f, 0.16f), speed = Vector2.zero, size = new Vector2(size, size * 1.15f), colorA = Of(swatch), colorB = Of(Swatch.LumeWhite), radius = 0.01f, fade = FxParticles.Alpha((0f, 0.9f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.5f), (0.3f, 1f), (1f, 0.7f)), fudge = -4f, maxSize = 1.2f };
        }

        static GameObject Burst(string name, float lifetime, params FxSpec[] specs)
        {
            GameObject root = BuildKit.NewObject(name);
            foreach (FxSpec spec in specs) FxParticles.Add(root.transform, spec);
            return Finish(root, lifetime);
        }

        static GameObject Finish(GameObject root, float lifetime)
        {
            root.AddComponent<VfxPlayer>().lifetime = BossPuffs.Span(root, lifetime);
            return BuildKit.SavePrefab(root, localFolder + "/" + root.name + ".prefab");
        }

        static ParticleSystem Motes(Transform parent)
        {
            FxSpec spec = Mote(0, new Vector2(2.6f, 5f), new Vector2(0.1f, 0.5f), new Vector2(0.07f, 0.2f), Swatch.LumeCyan, Swatch.LumeViolet);
            spec.name = "Particulas";
            spec.loop = true;
            spec.play = true;
            spec.rate = 20f;
            spec.radius = 6.5f;
            spec.thickness = 0.5f;
            spec.shapePosition = new Vector3(0f, -3f, 0f);
            spec.shapeScale = new Vector3(1f, 0.9f, 1f);
            spec.rise = new Vector2(0.25f, 0.9f);
            spec.noise = 0.5f;
            spec.drag = 0f;
            spec.fade = FxParticles.Alpha((0f, 0f), (0.2f, 0.9f), (0.7f, 0.7f), (1f, 0f));
            return FxParticles.Add(parent, spec);
        }

        static ParticleSystem Sparks(Transform parent)
        {
            FxSpec spec = Mote(0, new Vector2(0.35f, 0.8f), Vector2.zero, new Vector2(0.07f, 0.18f), Swatch.LumeWhite, Swatch.LumeCyan);
            spec.name = "Faiscas";
            spec.loop = true;
            spec.limit = 90;
            spec.gravity = 0.7f;
            spec.drag = 0f;
            return FxParticles.Add(parent, spec);
        }

        static GameObject Ripple(string name, float lifetime, float from, float to, float seconds, FxSpec[] specs)
        {
            GameObject root = BuildKit.NewObject(name);
            foreach (FxSpec spec in specs) FxParticles.Add(root.transform, spec);
            GameObject shell = BuildKit.NewObject("Casca", root.transform);
            Material material = Jelly("MedusaCasca", -6, ("_Clear", 0f), ("_Edge", 0.16f), ("_Power", 5f), ("_Shine", 1f), ("_Lit", 0f), ("_Glint", 0f), ("_Rim", 1.8f), ("_Wave", 0f), ("_Ember", 0f), ("_Round", 1f), ("_ZWrite", 0f), ("_Top", 1f), ("_Low", -1f));
            Renderer body = BuildKit.AddMesh(shell, Bubble(), material, false);
            LumeShell wave = root.AddComponent<LumeShell>();
            wave.body = body;
            wave.from = from;
            wave.to = to;
            wave.seconds = seconds;
            return Finish(root, Mathf.Max(lifetime, seconds + 0.1f));
        }

        static Mesh Bubble()
        {
            var kit = new MeshKit();
            kit.Blob(Vector3.zero, Vector3.one, 3, 0f, 7, Swatch.LumeCyan);
            return BuildKit.SaveMesh(kit, meshFolder + "/MedusaBolha.asset");
        }

        static FxSpec Ring(int count, float speed, Swatch a, Swatch b)
        {
            FxSpec spec = Mote(count, new Vector2(0.7f, 1.3f), new Vector2(speed * 0.8f, speed), new Vector2(0.16f, 0.36f), a, b);
            spec.name = "Anel";
            spec.shape = ParticleSystemShapeType.Circle;
            spec.shapeTurn = new Vector3(90f, 0f, 0f);
            spec.radius = 1.4f;
            spec.thickness = 0f;
            spec.drag = 0.05f;
            return spec;
        }

        static FxSpec Shards(int count, float speed, float size, Swatch a, Swatch b)
        {
            return new FxSpec { name = "Lascas", kind = FxKind.Chunk, material = ChunkMaterial(), mesh = BuildKit.Load<Mesh>(AssetPaths.meshes + "/Fogo/Lasca.asset"), count = count, life = new Vector2(1.1f, 2.2f), speed = new Vector2(speed * 0.4f, speed), size = new Vector2(size * 0.5f, size), colorA = Of(a), colorB = Of(b), radius = 3f, gravity = 1f, spin = new Vector2(-360f, 360f), grow = FxParticles.Curve((0f, 0.7f), (0.8f, 0.7f), (1f, 0f)), collide = true, bounce = 0.3f };
        }

        static FxSpec Pebbles()
        {
            return new FxSpec { name = "Pedrinhas", kind = FxKind.Chunk, material = ChunkMaterial(), mesh = BuildKit.Load<Mesh>(AssetPaths.meshes + "/Fogo/Torrao.asset"), count = 90, life = new Vector2(2f, 2.9f), speed = new Vector2(5f, 9.5f), size = new Vector2(0.16f, 0.5f), colorA = Of(Swatch.CavernRockLight), colorB = Of(Swatch.CavernRockDark), shape = ParticleSystemShapeType.Circle, shapeTurn = new Vector3(-90f, 0f, 0f), radius = 30f, thickness = 1f, gravity = 0.42f, rise = new Vector2(4f, 9f), spin = new Vector2(-120f, 120f), drag = 0.1f, dragSpeed = 1.4f, grow = FxParticles.Curve((0f, 0.4f), (0.1f, 1f), (0.85f, 1f), (1f, 0f)) };
        }

        static GameObject[] Effects()
        {
            var made = new GameObject[MedusaLume.fxCount];
            made[MedusaLume.fxToll] = Ripple("MedusaToque", 1.4f, 1f, 15f, 0.75f, new[] { Ring(40, 15f, Swatch.LumeWhite, Swatch.LumeCyan), Flash(3f, Swatch.TorchGlow) });
            FxSpec wide = Ring(90, 34f, Swatch.LumeCyan, Swatch.LumeViolet);
            FxSpec rising = Mote(120, new Vector2(1.4f, 2.8f), new Vector2(0.2f, 1f), new Vector2(0.12f, 0.3f), Swatch.LumeWhite, Swatch.LumeCyan);
            rising.name = "Subida";
            rising.shape = ParticleSystemShapeType.Circle;
            rising.shapeTurn = new Vector3(90f, 0f, 0f);
            rising.radius = 30f;
            rising.rise = new Vector2(1.5f, 5f);
            rising.drag = 0f;
            made[MedusaLume.fxPulse] = Ripple("MedusaPulso", 3f, 3f, 36f, 0.85f, new[] { wide, rising, Pebbles() });
            made[MedusaLume.fxBolt] = Burst("MedusaRaio", 0.9f, Mote(20, new Vector2(0.25f, 0.6f), new Vector2(4f, 11f), new Vector2(0.1f, 0.22f), Swatch.LumeWhite, Swatch.LumeCyan), Flash(2.4f, Swatch.LumeCyan));
            FxSpec drops = Shards(9, 5f, 0.3f, Swatch.LumeCyan, Swatch.LumeViolet);
            drops.radius = 0.3f;
            made[MedusaLume.fxPop] = Burst("MedusaEstouro", 1.2f, Mote(26, new Vector2(0.4f, 0.9f), new Vector2(2f, 7f), new Vector2(0.09f, 0.22f), Swatch.LumeWhite, Swatch.GeodePink), drops, Flash(1.8f, Swatch.LumeWhite));
            made[MedusaLume.fxShed] = Burst("MedusaBroto", 1f, Mote(16, new Vector2(0.5f, 1f), new Vector2(1f, 3.5f), new Vector2(0.09f, 0.2f), Swatch.LumeCyan, Swatch.LumeViolet));
            FxSpec rage = Mote(150, new Vector2(0.8f, 1.8f), new Vector2(8f, 22f), new Vector2(0.16f, 0.42f), Swatch.GeodePink, Swatch.LumeViolet);
            rage.radius = 3.5f;
            made[MedusaLume.fxFury] = Ripple("MedusaFuria", 2f, 4f, 26f, 1f, new[] { rage, Ring(70, 24f, Swatch.GeodePink, Swatch.LumeWhite) });
            FxSpec freed = Mote(110, new Vector2(1.4f, 3f), new Vector2(3f, 12f), new Vector2(0.12f, 0.36f), Swatch.LumeWhite, Swatch.LumeCyan);
            freed.radius = 4f;
            freed.rise = new Vector2(0.4f, 2.4f);
            made[MedusaLume.fxBreak] = Burst("MedusaQuebra", 3f, freed, Shards(46, 14f, 0.8f, Swatch.LumeCyan, Swatch.LumeViolet), Flash(7f, Swatch.LumeWhite));
            FxSpec souls = Mote(0, new Vector2(4.5f, 7.5f), new Vector2(0.2f, 1.1f), new Vector2(0.12f, 0.46f), Swatch.LumeCyan, Swatch.GeodePink);
            souls.name = "Almas";
            souls.rate = 85f;
            souls.duration = 4.5f;
            souls.delay = 1.6f;
            souls.radius = 4.6f;
            souls.rise = new Vector2(0.8f, 3f);
            souls.noise = 1.1f;
            souls.drag = 0f;
            souls.limit = 460;
            souls.fade = FxParticles.Alpha((0f, 0f), (0.12f, 1f), (0.75f, 0.8f), (1f, 0f));
            made[MedusaLume.fxDeath] = Burst("MedusaMorte", 12f, souls);
            return made;
        }
    }
}
