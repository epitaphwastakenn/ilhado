using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class BossBuilderRei
    {
        public const string meshFolder = AssetPaths.meshes + "/Bosses/Rei";
        public const string vfxFolder = AssetPaths.localPrefabs + "/Bosses/Rei";
        public const string materialFolder = AssetPaths.materials + "/Bosses/Rei";
        public const string clipPath = "Assets/Ilhado/Modelos/CHEFOES/rei_oco_anima.bytes";

        struct Tongue
        {
            public Vector3 root;
            public float height;
            public float girth;
            public float seed;

            public Tongue(Vector3 root, float height, float girth, float seed)
            {
                this.root = root;
                this.height = height;
                this.girth = girth;
                this.seed = seed;
            }
        }

        struct Puff
        {
            public int count;
            public float lifetime;
            public float speed;
            public float size;
            public float gravity;
            public float cone;
            public float radius;
            public float streak;
            public Swatch light;
            public Swatch dark;
        }

        static readonly string[] boneNames = { "Quadril", "Peito", "Elmo", "Coroa", "OmbroE", "OmbroD", "BracoE", "BracoD", "AntebracoE", "AntebracoD", "MaoE", "MaoD", "Espada", "PeE", "PeD", "CoxaE", "CoxaD", "CanelaE", "CanelaD" };

        static Material lit => AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.paletteLitMaterial);
        static Material particle => AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.particleMaterial);

        public static void Run()
        {
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(vfxFolder);
            BuildKit.EnsureFolder(materialFolder);
            Build();
            BuildGuard();
            AssetDatabase.SaveAssets();
            Debug.Log("[Builder] Rei Oco pronto.");
        }

        static Material Make(string name, string shader, System.Action<Material> dress = null)
        {
            var material = new Material(Shader.Find("Ilhado/" + shader)) { name = name };
            dress?.Invoke(material);
            return BuildKit.SaveAsset(material, materialFolder + "/" + name + ".mat");
        }

        static void Build()
        {
            BlenderModel model = BossShapes.Load("rei_oco");
            Material flame = Make("ReiChama", "HollowFlame");
            Material strings = Make("ReiFios", "HollowThread");
            Material links = Make("ReiCorrente", "HollowChain");
            GameObject root = BuildKit.NewObject("ReiOco", null, Layers.boss);
            root.AddComponent<NetworkObject>();
            ReiOco boss = root.AddComponent<ReiOco>();
            AddSync(root);
            GameObject rig = BuildKit.NewObject("Rig", root.transform, Layers.boss);
            Rigidbody body = rig.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            body.interpolation = RigidbodyInterpolation.None;
            GameObject visual = BuildKit.NewObject("Visual", rig.transform, Layers.boss);
            boss.rig = rig.transform;
            boss.visual = visual.transform;
            boss.clipData = AssetDatabase.LoadAssetAtPath<TextAsset>(clipPath);
            if (boss.clipData == null) Debug.LogError("[Builder] Animações do Rei Oco ausentes: " + clipPath);
            var glows = new List<Renderer>();
            var bones = new Transform[boneNames.Length];
            for (int i = 0; i < boneNames.Length; i++) bones[i] = Dressed(boneNames[i], visual.transform, Vector3.zero, model, glows);
            Rest(bones);
            boss.bones = bones;
            var fingers = new Transform[6];
            for (int side = 0; side < 2; side++)
            {
                string tag = side == 0 ? "E" : "D";
                float mirror = side == 0 ? -1f : 1f;
                Transform hand = bones[ReiOco.boneHand + side];
                fingers[side * 3] = Dressed("Dedos" + tag, hand, new Vector3(0f, -0.82f, 0.04f), model, glows);
                fingers[side * 3 + 1] = Dressed("Pontas" + tag, fingers[side * 3], new Vector3(0f, -0.42f, 0f), model, glows);
                fingers[side * 3 + 2] = Dressed("Polegar" + tag, hand, new Vector3(mirror * 0.3f, -0.3f, 0.1f), model, glows);
            }
            boss.fingers = fingers;
            var strips = new Transform[3];
            Vector3 pivot = model.Part("Quadril").pivot;
            Transform parent = bones[ReiOco.boneHips];
            for (int i = 0; i < strips.Length; i++)
            {
                Vector3 next = model.Part("Pano" + i).pivot;
                strips[i] = parent = Dressed("Pano" + i, parent, next - pivot, model, glows);
                pivot = next;
            }
            boss.strips = strips;
            boss.shackle = Dressed("Corrente", bones[ReiOco.boneLower], new Vector3(-0.45f, -1.2f, -0.32f), model, glows);
            boss.glowParts = glows.ToArray();
            Flames(boss, bones, model, flame);
            boss.threads = Loose("Fios", root.transform, Strings(), strings);
            Mesh chain = Links();
            boss.chains = new Renderer[3];
            for (int i = 0; i < 3; i++) boss.chains[i] = Loose("CorrenteDeLume" + i, root.transform, chain, links);
            boss.wheel = Loose("Roda", root.transform, Wheel(), Make("ReiRoda", "HollowDisc", material =>
            {
                material.SetColor("_Tone", new Color(0.12f, 0.5f, 0.75f, 1f));
                material.SetColor("_Blade", new Color(0.35f, 1.15f, 1.5f, 1f));
                material.SetFloat("_Film", 0f);
                material.SetFloat("_Streak", 0.1f);
                material.SetFloat("_Trail", 150f);
            }));
            boss.boardPrefab = Board();
            boss.discPrefab = Disc();
            Cape(boss, root.transform);
            GameObject seat = BuildKit.NewObject("Assento", bones[ReiOco.boneChest], Layers.boss);
            seat.transform.localPosition = new Vector3(0f, -0.46f, -0.1f);
            boss.captiveSeat = seat.transform;
            Collide(boss, bones);
            boss.motes = Drift(root.transform, "Fagulhas", new Puff { count = 60, lifetime = 3.2f, speed = 0.9f, size = 0.11f, gravity = -0.06f, cone = 60f, radius = 3f, light = Swatch.Crystal, dark = Swatch.LumeBlue }, 9f, new Vector3(0f, 2.5f, 0f));
            boss.scrapes = Drift(root.transform, "Arrasto", new Puff { count = 60, lifetime = 0.45f, speed = 6f, size = 0.16f, gravity = 1.1f, cone = 38f, radius = 0.15f, light = Swatch.Flash, dark = Swatch.Fire }, 46f, Vector3.zero);
            ParticleSystem.MainModule drag = boss.scrapes.main;
            drag.playOnAwake = false;
            ParticleSystem.EmissionModule dragging = boss.scrapes.emission;
            dragging.enabled = false;
            GameObject lamp = BuildKit.NewObject("Clarao", bones[ReiOco.boneHelm], Layers.boss);
            lamp.transform.localPosition = new Vector3(0f, 1.1f, 2.9f);
            var light = lamp.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(0.66f, 0.87f, 1f, 1f);
            light.range = 17f;
            light.intensity = 9f;
            light.shadows = LightShadows.None;
            boss.aura = light;
            Tune(boss);
            boss.fx = Effects();
            BuildKit.SetLayerRecursively(root, Layers.boss);
            BuildKit.SavePrefab(root, BossBuilder.bossFolder + "/ReiOco.prefab");
        }

        static void Tune(ReiOco boss)
        {
            boss.bossId = "rei_oco";
            boss.displayName = "O Rei Oco";
            boss.chestTitle = "Baú do Rei Oco";
            boss.relicItemId = "reliquia_rei_oco";
            boss.baseHealth = 5600f;
            boss.baseDamage = 30f;
            boss.moveSpeed = 4.4f;
            boss.turnSpeed = 88f;
            boss.radius = 2.7f;
            boss.height = 11.6f;
            boss.headCenter = new Vector3(0f, 9.6f, 0.1f);
            boss.headRadius = 1.2f;
            boss.introDuration = 6.3f;
            boss.deathDuration = 9.4f;
            boss.contactPush = 7f;
            boss.maxSummons = 0;
            boss.roarSound = SfxId.KingRoar;
            boss.roarPitch = 0.8f;
            boss.roarDuration = 1.6f;
            boss.telegraphSound = SfxId.HollowSwing;
            boss.telegraphPitch = 0.72f;
            boss.telegraphColor = new Color(1f, 0.62f, 0.16f, 1f);
            boss.deathFxIndex = ReiOco.fxDeath;
        }

        static Transform Dressed(string name, Transform parent, Vector3 position, BlenderModel model, List<Renderer> glows)
        {
            GameObject node = BuildKit.NewObject(name, parent, Layers.boss);
            node.transform.localPosition = position;
            BossShapes.Dress(node, model, name, meshFolder + "/" + name, glows);
            return node.transform;
        }

        static void Rest(Transform[] bones)
        {
            AlienClips clips = AlienClips.Of(AssetDatabase.LoadAssetAtPath<TextAsset>(clipPath));
            AlienClips.Clip guard = clips?.Find("guarda");
            if (guard == null) return;
            for (int i = 0; i < 15; i++)
            {
                int track = System.Array.IndexOf(clips.bones, boneNames[i]);
                bones[i].SetLocalPositionAndRotation(guard.moves[track][0], guard.turns[track][0]);
            }
            for (int side = 0; side < 2; side++)
            {
                Vector3 joint = bones[ReiOco.boneHips].localPosition + bones[ReiOco.boneHips].localRotation * new Vector3(side == 0 ? -1f : 1f, -0.3f, 0f);
                Vector3 ankle = bones[ReiOco.boneFoot + side].localPosition;
                Vector3 knee = Vector3.Lerp(joint, ankle, 0.49f) + Vector3.forward * 0.3f;
                bones[ReiOco.boneThigh + side].SetLocalPositionAndRotation(joint, Quaternion.FromToRotation(Vector3.up, joint - knee));
                bones[ReiOco.boneShin + side].SetLocalPositionAndRotation(knee, Quaternion.FromToRotation(Vector3.up, knee - ankle));
            }
        }

        static void Flames(ReiOco boss, Transform[] bones, BlenderModel model, Material flame)
        {
            boss.faceFlame = Burn("Chama", bones[ReiOco.boneHelm], new Vector3(0f, 0.12f, 0.12f), flame, new Tongue(new Vector3(0f, 0f, -0.06f), 2.2f, 0.36f, 0.13f), new Tongue(new Vector3(0.2f, 0f, 0.1f), 1.3f, 0.2f, 0.57f), new Tongue(new Vector3(-0.22f, 0.02f, 0.06f), 1.55f, 0.2f, 0.81f), new Tongue(new Vector3(0.04f, -0.02f, 0.26f), 0.95f, 0.17f, 0.37f));
            boss.emberFlame = Burn("Brasa", bones[ReiOco.boneChest], new Vector3(0f, 0.2f, -0.1f), flame, new Tongue(new Vector3(0.05f, 0f, -0.05f), 1.3f, 0.45f, 0.31f), new Tongue(new Vector3(0.31f, -0.02f, 0.02f), 0.74f, 0.27f, 0.47f), new Tongue(new Vector3(-0.3f, -0.02f, 0.06f), 0.92f, 0.29f, 0.69f), new Tongue(new Vector3(-0.04f, -0.04f, 0.22f), 0.56f, 0.24f, 0.91f));
            Vector3 crown = model.Part("Coroa").pivot;
            var ring = new List<Tongue>();
            var shoulder = new List<Tongue>();
            foreach (BlenderPart part in model.parts)
            {
                float seed = Mathf.Repeat(part.pivot.x * 3.7f + part.pivot.z * 5.1f + part.pivot.y, 1f);
                if (part.name.StartsWith("VelaC")) ring.Add(new Tongue(part.pivot - crown, 0.5f, 0.095f, seed));
                else if (part.name.StartsWith("VelaE")) shoulder.Add(new Tongue(part.pivot, 0.56f, 0.11f, seed));
            }
            if (ring.Count == 0 || shoulder.Count == 0) Debug.LogError("[Builder] Velas do Rei Oco sem marcador no modelo.");
            boss.candleFlames = new[]
            {
                Burn("VelasDaCoroa", bones[ReiOco.boneCrown], Vector3.zero, flame, ring.ToArray()),
                Burn("VelasDoOmbro", bones[ReiOco.boneShoulder], Vector3.zero, flame, shoulder.ToArray()),
                Burn("Pomo", bones[ReiOco.boneSword], new Vector3(0f, -1.78f, 0f), flame, new Tongue(Vector3.zero, 0.62f, 0.15f, 0.37f))
            };
            boss.pieceFlames = new[]
            {
                Burn("TochaPeito", bones[ReiOco.boneChest], new Vector3(0f, 2.2f, -0.05f), flame, new Tongue(Vector3.zero, 2.1f, 0.62f, 0.21f), new Tongue(new Vector3(0.3f, -0.1f, 0.2f), 1.3f, 0.32f, 0.63f)),
                Burn("TochaBracoE", bones[ReiOco.boneUpper], new Vector3(0f, -0.1f, 0f), flame, new Tongue(Vector3.zero, 1.9f, 0.42f, 0.17f)),
                Burn("TochaBracoD", bones[ReiOco.boneUpper + 1], new Vector3(0f, -0.1f, 0f), flame, new Tongue(Vector3.zero, 1.9f, 0.42f, 0.53f)),
                Burn("TochaPernaE", bones[ReiOco.boneThigh], new Vector3(0f, -0.1f, 0f), flame, new Tongue(Vector3.zero, 2f, 0.5f, 0.29f)),
                Burn("TochaPernaD", bones[ReiOco.boneThigh + 1], new Vector3(0f, -0.1f, 0f), flame, new Tongue(Vector3.zero, 2f, 0.5f, 0.77f))
            };
        }

        static Renderer Burn(string name, Transform parent, Vector3 position, Material flame, params Tongue[] tongues)
        {
            GameObject node = BuildKit.NewObject(name, parent, Layers.boss);
            node.transform.localPosition = position;
            return BuildKit.AddMesh(node, BuildKit.SaveMesh(FlameMesh(tongues), meshFolder + "/Chama_" + name + ".asset"), flame, false);
        }

        static Mesh FlameMesh(Tongue[] tongues)
        {
            const int sides = 12;
            const int rings = 13;
            var points = new List<Vector3>();
            var normals = new List<Vector3>();
            var shapes = new List<Vector4>();
            var anchors = new List<Vector4>();
            var triangles = new List<int>();
            foreach (Tongue tongue in tongues)
            {
                int first = points.Count;
                for (int r = 0; r <= rings; r++)
                {
                    float h = r / (float)rings;
                    float wide = FlameWidth(h) * tongue.girth;
                    float slope = (FlameWidth(Mathf.Min(1f, h + 0.02f)) - FlameWidth(Mathf.Max(0f, h - 0.02f))) / 0.04f * tongue.girth / tongue.height;
                    for (int s = 0; s <= sides; s++)
                    {
                        float angle = s / (float)sides * Mathf.PI * 2f;
                        var way = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
                        points.Add(tongue.root + way * wide + Vector3.up * (h * tongue.height));
                        normals.Add((way - Vector3.up * slope).normalized);
                        shapes.Add(new Vector4(s / (float)sides, h, tongue.height, tongue.girth));
                        anchors.Add(new Vector4(tongue.root.x, tongue.root.y, tongue.root.z, tongue.seed));
                    }
                }
                for (int r = 0; r < rings; r++)
                {
                    for (int s = 0; s < sides; s++)
                    {
                        int a = first + r * (sides + 1) + s;
                        int b = a + sides + 1;
                        triangles.AddRange(new[] { a, a + 1, b + 1, a, b + 1, b });
                    }
                }
            }
            var mesh = new Mesh();
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, shapes);
            mesh.SetUVs(1, anchors);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        static float FlameWidth(float h)
        {
            if (h < 0.2f) return Mathf.Sqrt(Mathf.Clamp01(h / 0.2f)) * (1f - 0.12f * (1f - h / 0.2f) * (1f - h / 0.2f));
            float t = (h - 0.2f) / 0.8f;
            return Mathf.Pow(Mathf.Max(0f, 1f - t), 1.18f) * (1f + 0.55f * t * (1f - t));
        }

        static Renderer Loose(string name, Transform parent, Mesh mesh, Material material)
        {
            GameObject node = BuildKit.NewObject(name, parent, Layers.boss);
            return BuildKit.AddMesh(node, mesh, material, false);
        }

        static Mesh Strings()
        {
            const int parts = 12;
            var points = new List<Vector3>();
            var from = new List<Vector4>();
            var to = new List<Vector4>();
            var triangles = new List<int>();

            void Strand(int joint, Vector3 a, Vector3 b)
            {
                int first = points.Count;
                float seed = Mathf.Repeat(points.Count * 0.618f, 1f);
                for (int i = 0; i <= parts; i++)
                {
                    for (int side = -1; side <= 1; side += 2)
                    {
                        points.Add(new Vector3(i / (float)parts, side, seed));
                        from.Add(new Vector4(a.x, a.y, a.z, joint));
                        to.Add(new Vector4(b.x, b.y, b.z, 0f));
                    }
                }
                for (int i = 0; i < parts; i++)
                {
                    int k = first + i * 2;
                    triangles.AddRange(new[] { k, k + 1, k + 3, k, k + 3, k + 2 });
                }
            }

            void Ring(int joint, int count, Vector3 a, float ra, Vector3 b, float rb)
            {
                for (int i = 0; i < count; i++)
                {
                    float angle = (i + 0.35f) * Mathf.PI * 2f / count;
                    var way = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
                    Strand(joint, a + way * ra, b + way * rb);
                }
            }

            Ring(0, 7, new Vector3(0f, 0.12f, 0f), 0.86f, new Vector3(0f, 0.5f, 0f), 0.84f);
            for (int side = 0; side < 2; side++)
            {
                float mirror = side == 0 ? -1f : 1f;
                Ring(1 + side, 4, new Vector3(0f, -1.22f, 0f), 0.3f, new Vector3(0f, 0.22f, -0.06f), 0.24f);
                Ring(3 + side, 3, new Vector3(mirror * 1.9f, 1.72f, -0.05f), 0.34f, Vector3.zero, 0.24f);
                Ring(5 + side, 4, new Vector3(0f, -1.34f, 0f), 0.36f, new Vector3(0f, 0.36f, 0.04f), 0.3f);
            }
            Ring(7, 5, new Vector3(0f, 1.4f, -0.05f), 0.6f, new Vector3(0f, 0.06f, 0f), 0.84f);
            Vector3 heart = new Vector3(0f, 1.1f, 0f);
            Ring(8, 4, heart, 0.24f, new Vector3(0f, 2.3f, -0.05f), 0.55f);
            Ring(9, 3, heart, 0.24f, new Vector3(0f, 0.05f, 0f), 0.3f);
            Ring(10, 3, heart, 0.24f, new Vector3(0f, 0.05f, 0f), 0.3f);
            Ring(11, 3, heart, 0.24f, new Vector3(0f, 0f, 0f), 0.34f);
            Ring(12, 3, heart, 0.24f, new Vector3(0f, 0f, 0f), 0.34f);
            Ring(13, 2, heart, 0.24f, new Vector3(0f, -1.95f, 0f), 0.05f);
            var mesh = new Mesh();
            mesh.SetVertices(points);
            mesh.SetUVs(0, from);
            mesh.SetUVs(1, to);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return BuildKit.SaveMesh(mesh, meshFolder + "/Fios.asset");
        }

        static Mesh Links()
        {
            const int count = 64;
            const int around = 10;
            const int cross = 5;
            var points = new List<Vector3>();
            var normals = new List<Vector3>();
            var links = new List<Vector2>();
            var triangles = new List<int>();
            for (int n = 0; n < count; n++)
            {
                int first = points.Count;
                Quaternion roll = Quaternion.Euler(0f, 0f, n % 2 == 0 ? 38f : -52f);
                for (int i = 0; i <= around; i++)
                {
                    float a = i / (float)around * Mathf.PI * 2f;
                    var middle = new Vector3(Mathf.Sin(a) * 0.27f, 0f, Mathf.Cos(a) * 0.46f);
                    Vector3 outward = new Vector3(Mathf.Sin(a) * 0.46f, 0f, Mathf.Cos(a) * 0.27f).normalized;
                    for (int s = 0; s <= cross; s++)
                    {
                        float b = s / (float)cross * Mathf.PI * 2f;
                        Vector3 normal = outward * Mathf.Cos(b) + Vector3.up * Mathf.Sin(b);
                        points.Add(roll * (middle + normal * 0.085f));
                        normals.Add(roll * normal);
                        links.Add(new Vector2(n, 0f));
                    }
                }
                for (int i = 0; i < around; i++)
                {
                    for (int s = 0; s < cross; s++)
                    {
                        int a = first + i * (cross + 1) + s;
                        int b = a + cross + 1;
                        triangles.AddRange(new[] { a, a + 1, b + 1, a, b + 1, b });
                    }
                }
            }
            var mesh = new Mesh();
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, links);
            mesh.SetTriangles(triangles, 0);
            FaceOut(mesh);
            return BuildKit.SaveMesh(mesh, meshFolder + "/Elos.asset");
        }

        static void FaceOut(Mesh mesh)
        {
            Vector3[] points = mesh.vertices;
            Vector3[] normals = mesh.normals;
            int[] triangles = mesh.triangles;
            for (int i = 0; i < triangles.Length; i += 3)
            {
                Vector3 face = Vector3.Cross(points[triangles[i + 1]] - points[triangles[i]], points[triangles[i + 2]] - points[triangles[i]]);
                if (Vector3.Dot(face, normals[triangles[i]]) >= 0f) continue;
                (triangles[i + 1], triangles[i + 2]) = (triangles[i + 2], triangles[i + 1]);
            }
            mesh.triangles = triangles;
        }

        static Mesh Wheel()
        {
            const int spokes = 48;
            var points = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();
            for (int s = 0; s <= spokes; s++)
            {
                float share = s / (float)spokes;
                var way = new Vector3(Mathf.Sin(share * Mathf.PI * 2f), 0f, Mathf.Cos(share * Mathf.PI * 2f));
                points.Add(way * 0.1f);
                points.Add(way);
                uvs.Add(new Vector2(share, 0.1f));
                uvs.Add(new Vector2(share, 1f));
            }
            for (int s = 0; s < spokes; s++)
            {
                int a = s * 2;
                triangles.AddRange(new[] { a, a + 1, a + 3, a, a + 3, a + 2 });
            }
            var mesh = new Mesh();
            mesh.SetVertices(points);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return BuildKit.SaveMesh(mesh, meshFolder + "/Roda.asset");
        }

        static GameObject Board()
        {
            GameObject root = BuildKit.NewObject("ReiTabuleiro");
            var filter = root.AddComponent<MeshFilter>();
            var renderer = root.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = Make("ReiTabuleiro", "HollowBoard");
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            var board = root.AddComponent<HollowBoard>();
            board.filter = filter;
            board.board = renderer;
            return BuildKit.SavePrefab(root, vfxFolder + "/ReiTabuleiro.prefab");
        }

        static GameObject Disc()
        {
            GameObject root = BuildKit.NewObject("ReiPlano");
            var filter = root.AddComponent<MeshFilter>();
            var renderer = root.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = Make("ReiPlano", "HollowDisc", material =>
            {
                material.SetFloat("_Seal", 1f);
                material.SetFloat("_Film", 0.07f);
            });
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            var disc = root.AddComponent<HollowDisc>();
            disc.filter = filter;
            disc.disc = renderer;
            return BuildKit.SavePrefab(root, vfxFolder + "/ReiPlano.prefab");
        }

        static void Cape(ReiOco boss, Transform root)
        {
            GameObject node = BuildKit.NewObject("Capa", root, Layers.boss);
            var filter = node.AddComponent<MeshFilter>();
            var renderer = node.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = lit;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            var cape = node.AddComponent<HollowCape>();
            cape.filter = filter;
            cape.cloth = renderer;
            boss.cape = cape;
        }

        static void Collide(ReiOco boss, Transform[] bones)
        {
            var solids = new List<GameObject>();
            var plates = new List<GameObject>();
            int[] piece = { 1, 1, 0, 0, 2, 3, 2, 3, 2, 3, 2, 3, 6, 4, 5, 4, 5, 4, 5 };
            for (int i = 0; i < bones.Length; i++)
            {
                if (i == ReiOco.boneSword) continue;
                bool always = piece[i] == 0;
                GameObject solid = BuildKit.NewObject("Corpo", bones[i], Layers.boss);
                Shape(solid, i);
                if (always) continue;
                solids.Add(solid);
                GameObject plate = BuildKit.NewObject("Peca", bones[i], Layers.boss);
                Shape(plate, i);
                var part = plate.AddComponent<HollowPlate>();
                part.king = boss;
                part.piece = (byte)piece[i];
                plate.SetActive(false);
                plates.Add(plate);
            }
            GameObject heart = BuildKit.NewObject("Coracao", bones[ReiOco.boneChest], Layers.boss);
            Sphere(heart, new Vector3(0f, 1.05f, 0.72f), 0.72f);
            heart.AddComponent<MeshCollider>().sharedMesh = InnerShell(new Vector3(0f, 1.05f, -0.05f), 1.3f);
            var core = heart.AddComponent<HollowPlate>();
            core.king = boss;
            core.piece = ReiOco.pieceHeart;
            heart.SetActive(false);
            boss.heartPart = heart;
            boss.solidParts = solids.ToArray();
            boss.plateParts = plates.ToArray();
        }

        static Mesh InnerShell(Vector3 middle, float radius)
        {
            const int around = 10;
            const int rings = 6;
            var points = new List<Vector3>();
            var triangles = new List<int>();
            for (int r = 0; r <= rings; r++)
            {
                float tilt = r / (float)rings * Mathf.PI;
                for (int s = 0; s < around; s++)
                {
                    float angle = s / (float)around * Mathf.PI * 2f;
                    points.Add(middle + new Vector3(Mathf.Sin(tilt) * Mathf.Sin(angle), Mathf.Cos(tilt), Mathf.Sin(tilt) * Mathf.Cos(angle)) * radius);
                }
            }
            for (int r = 0; r < rings; r++)
            {
                for (int s = 0; s < around; s++)
                {
                    int next = (s + 1) % around;
                    AddInward(points, triangles, middle, r * around + s, r * around + next, (r + 1) * around + next);
                    AddInward(points, triangles, middle, r * around + s, (r + 1) * around + next, (r + 1) * around + s);
                }
            }
            var mesh = new Mesh();
            mesh.SetVertices(points);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return BuildKit.SaveMesh(mesh, meshFolder + "/CascaDeDentro.asset");
        }

        static void AddInward(List<Vector3> points, List<int> triangles, Vector3 middle, int a, int b, int c)
        {
            Vector3 face = Vector3.Cross(points[b] - points[a], points[c] - points[a]);
            if (face.sqrMagnitude < 0.000001f) return;
            bool inward = Vector3.Dot(face, middle - points[a]) > 0f;
            triangles.Add(a);
            triangles.Add(inward ? b : c);
            triangles.Add(inward ? c : b);
        }

        static void Shape(GameObject target, int bone)
        {
            switch (bone)
            {
                case ReiOco.boneHips:
                    Box(target, new Vector3(0f, -0.35f, 0f), new Vector3(2.9f, 2f, 2.7f));
                    break;
                case ReiOco.boneChest:
                    Box(target, new Vector3(0f, 1.2f, 0f), new Vector3(3.5f, 2.5f, 2.3f));
                    break;
                case ReiOco.boneHelm:
                    Sphere(target, new Vector3(0f, 0.75f, 0f), 1f);
                    break;
                case ReiOco.boneCrown:
                    Box(target, new Vector3(0f, 0.6f, 0f), new Vector3(2.1f, 1.3f, 2.1f));
                    break;
                case ReiOco.boneShoulder:
                case ReiOco.boneShoulder + 1:
                    Sphere(target, new Vector3(bone == ReiOco.boneShoulder ? -0.35f : 0.35f, 0f, 0f), 1.35f);
                    break;
                case ReiOco.boneUpper:
                case ReiOco.boneUpper + 1:
                    Capsule(target, new Vector3(0f, -0.6f, 0f), 0.55f, 1.7f);
                    break;
                case ReiOco.boneLower:
                case ReiOco.boneLower + 1:
                    Capsule(target, new Vector3(0f, -0.85f, 0f), 0.66f, 2.5f);
                    break;
                case ReiOco.boneHand:
                case ReiOco.boneHand + 1:
                    Box(target, new Vector3(0f, -0.7f, 0.1f), new Vector3(0.95f, 1.6f, 0.8f));
                    break;
                case ReiOco.boneFoot:
                case ReiOco.boneFoot + 1:
                    Box(target, new Vector3(0f, -0.08f, 0.6f), new Vector3(1.15f, 0.9f, 2.9f));
                    break;
                case ReiOco.boneThigh:
                case ReiOco.boneThigh + 1:
                    Capsule(target, new Vector3(0f, -0.75f, 0f), 0.72f, 2f);
                    break;
                default:
                    Capsule(target, new Vector3(0f, -0.85f, 0f), 0.64f, 2.8f);
                    break;
            }
        }

        static void Box(GameObject target, Vector3 center, Vector3 size)
        {
            BoxCollider box = target.AddComponent<BoxCollider>();
            box.center = center;
            box.size = size;
        }

        static void Sphere(GameObject target, Vector3 center, float radius)
        {
            SphereCollider sphere = target.AddComponent<SphereCollider>();
            sphere.center = center;
            sphere.radius = radius;
        }

        static void Capsule(GameObject target, Vector3 center, float radius, float height)
        {
            CapsuleCollider capsule = target.AddComponent<CapsuleCollider>();
            capsule.center = center;
            capsule.radius = radius;
            capsule.height = height;
            capsule.direction = 1;
        }

        static GameObject[] Effects()
        {
            var made = new GameObject[ReiOco.fxCount];
            made[ReiOco.fxSpark] = Burst("ReiFaisca", 0.8f, new Puff { count = 27, lifetime = 0.5f, speed = 9f, size = 0.1f, gravity = 1.2f, cone = 75f, radius = 0.2f, streak = 2.8f, light = Swatch.Gold, dark = Swatch.Flash }, new Puff { count = 15, lifetime = 0.45f, speed = 5f, size = 0.12f, gravity = 0f, cone = 85f, radius = 0.2f, light = Swatch.Crystal, dark = Swatch.LumeBlue });
            made[ReiOco.fxSlam] = Burst("ReiImpacto", 1.6f, new Puff { count = 34, lifetime = 1.1f, speed = 11f, size = 1.3f, gravity = 0.25f, cone = 88f, radius = 1.6f, light = Swatch.Smoke, dark = Swatch.CavernRockLight }, new Puff { count = 20, lifetime = 1.1f, speed = 12f, size = 0.55f, gravity = 2.1f, cone = 45f, radius = 1f, light = Swatch.CavernRockLight, dark = Swatch.CavernRockDark }, new Puff { count = 39, lifetime = 0.8f, speed = 13f, size = 0.12f, gravity = 0.7f, cone = 70f, radius = 0.8f, streak = 2.8f, light = Swatch.Crystal, dark = Swatch.LumeBlue });
            made[ReiOco.fxStep] = Burst("ReiPasso", 1f, new Puff { count = 16, lifetime = 0.9f, speed = 5f, size = 1f, gravity = 0.1f, cone = 88f, radius = 1f, light = Swatch.Smoke, dark = Swatch.CavernRockLight }, new Puff { count = 6, lifetime = 0.7f, speed = 5f, size = 0.28f, gravity = 2f, cone = 50f, radius = 0.8f, light = Swatch.CavernRockLight, dark = Swatch.CavernRockDark });
            made[ReiOco.fxFlare] = Burst("ReiClarao", 1.2f, new Puff { count = 69, lifetime = 0.9f, speed = 13f, size = 0.22f, gravity = 0f, cone = 89f, radius = 0.8f, streak = 2.8f, light = Swatch.Crystal, dark = Swatch.LumeBlue }, new Puff { count = 39, lifetime = 1.1f, speed = 6f, size = 0.14f, gravity = -0.35f, cone = 60f, radius = 0.8f, streak = 2.2f, light = Swatch.Crystal, dark = Swatch.LumeCyan });
            made[ReiOco.fxShatter] = Burst("ReiEstilhaco", 1.4f, new Puff { count = 20, lifetime = 1.1f, speed = 11f, size = 0.6f, gravity = 1.9f, cone = 80f, radius = 0.6f, light = Swatch.HollowSteel, dark = Swatch.HollowSteelDark }, new Puff { count = 9, lifetime = 1f, speed = 9f, size = 0.4f, gravity = 1.8f, cone = 75f, radius = 0.4f, light = Swatch.AgedGold, dark = Swatch.AgedGoldDark }, new Puff { count = 48, lifetime = 0.8f, speed = 11f, size = 0.15f, gravity = 0.3f, cone = 85f, radius = 0.5f, streak = 2.8f, light = Swatch.Crystal, dark = Swatch.LumeBlue });
            made[ReiOco.fxIgnite] = Burst("ReiAcende", 1.6f, new Puff { count = 60, lifetime = 1.3f, speed = 4.5f, size = 0.15f, gravity = -0.5f, cone = 50f, radius = 0.6f, light = Swatch.Crystal, dark = Swatch.LumeBlue }, new Puff { count = 45, lifetime = 0.8f, speed = 12f, size = 0.18f, gravity = 0f, cone = 89f, radius = 0.6f, streak = 2.8f, light = Swatch.Crystal, dark = Swatch.LumeCyan });
            made[ReiOco.fxDeath] = Burst("ReiMorte", 2.4f, new Puff { count = 105, lifetime = 2f, speed = 7f, size = 0.14f, gravity = -0.35f, cone = 80f, radius = 2f, streak = 2.2f, light = Swatch.Crystal, dark = Swatch.LumeBlue });
            made[ReiOco.fxSnuff] = Burst("ReiApaga", 1.6f, new Puff { count = 14, lifetime = 1.3f, speed = 2.6f, size = 1f, gravity = -0.25f, cone = 40f, radius = 0.4f, light = Swatch.Smoke, dark = Swatch.HollowSteelDark });
            return made;
        }

        static GameObject Burst(string name, float lifetime, params Puff[] puffs)
        {
            GameObject root = BuildKit.NewObject(name);
            for (int i = 0; i < puffs.Length; i++) AddPuff(root, "Parte" + i, puffs[i]);
            root.AddComponent<VfxPlayer>().lifetime = BossPuffs.Span(root, lifetime);
            return BuildKit.SavePrefab(root, vfxFolder + "/" + name + ".prefab");
        }

        static ParticleSystem AddPuff(GameObject parent, string name, Puff puff)
        {
            GameObject node = BuildKit.NewObject(name, parent.transform, parent.layer);
            ParticleSystem system = BuildKit.AddBurstParticles(node, particle, Mathf.Max(1, puff.count), puff.lifetime, puff.speed, puff.size);
            ParticleSystem.MainModule main = system.main;
            main.startColor = new ParticleSystem.MinMaxGradient((Color)Palette.ColorOf(puff.light), (Color)Palette.ColorOf(puff.dark));
            main.gravityModifier = puff.gravity;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            shape.angle = puff.cone;
            shape.radius = Mathf.Max(0.01f, puff.radius);
            BossPuffs.Dress(system, puff.light, puff.dark);
            if (puff.streak <= 0f) return system;
            var trail = system.GetComponent<ParticleSystemRenderer>();
            trail.renderMode = ParticleSystemRenderMode.Stretch;
            trail.lengthScale = puff.streak;
            trail.velocityScale = 0.03f;
            return system;
        }

        static ParticleSystem Drift(Transform parent, string name, Puff puff, float rate, Vector3 position)
        {
            ParticleSystem system = AddPuff(parent.gameObject, name, puff);
            system.transform.localPosition = position;
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.playOnAwake = true;
            main.duration = 1f;
            main.maxParticles = Mathf.Max(32, puff.count);
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = rate;
            emission.SetBursts(new ParticleSystem.Burst[0]);
            return system;
        }

        static void AddSync(GameObject root)
        {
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
            sync.RotAngleThreshold = 0.5f;
        }

        static void BuildGuard()
        {
            BlenderPart part = BlenderModel.Load("CHEFOES/guarda_oca").Part("Guarda");
            Vector2 trim = Palette.Uv(Swatch.AgedGold);
            var points = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var shards = new List<Vector4>();
            var triangles = new List<int>();
            var middle = new Vector3(0f, 1.2f, 0f);
            for (int i = 0; i < part.triangles.Length; i += 3)
            {
                Vector3 centre = (part.points[part.triangles[i]] + part.points[part.triangles[i + 1]] + part.points[part.triangles[i + 2]]) / 3f;
                Vector3 cell = new Vector3(Mathf.Floor(centre.x * 7f), Mathf.Floor(centre.y * 7f), Mathf.Floor(centre.z * 7f));
                float chance = Mathf.Repeat(Mathf.Sin(Vector3.Dot(cell, new Vector3(12.9898f, 78.233f, 37.719f))) * 43758.547f, 1f);
                Vector3 way = ((cell + Vector3.one * 0.5f) / 7f - middle).normalized;
                for (int k = 0; k < 3; k++)
                {
                    int corner = part.triangles[i + k];
                    triangles.Add(points.Count);
                    points.Add(part.points[corner]);
                    normals.Add(part.normals[corner]);
                    uvs.Add(new Vector2((part.uvs[corner] - trim).sqrMagnitude < 0.0001f ? 1f : 0f, 0f));
                    shards.Add(new Vector4(way.x, way.y, way.z, chance));
                }
            }
            var mesh = new Mesh();
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetUVs(1, shards);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            GameObject root = BuildKit.NewObject(HollowGuardView.resourcePath);
            GameObject shell = BuildKit.NewObject("Armadura", root.transform);
            var view = root.AddComponent<HollowGuardView>();
            view.shell = BuildKit.AddMesh(shell, BuildKit.SaveMesh(mesh, meshFolder + "/GuardaOca.asset"), Make("GuardaOca", "HollowGhost"), false);
            view.shatter = Burst("GuardaEstilhaco", 1f, new Puff { count = 39, lifetime = 0.7f, speed = 8f, size = 0.15f, gravity = 0.8f, cone = 85f, radius = 0.4f, streak = 2.2f, light = Swatch.Crystal, dark = Swatch.LumeBlue }, new Puff { count = 15, lifetime = 0.6f, speed = 6f, size = 0.11f, gravity = 1.2f, cone = 80f, radius = 0.3f, streak = 2.2f, light = Swatch.Gold, dark = Swatch.Flash });
            view.spark = Burst("GuardaFaisca", 0.6f, new Puff { count = 18, lifetime = 0.4f, speed = 6f, size = 0.11f, gravity = 0.4f, cone = 80f, radius = 0.1f, streak = 2.2f, light = Swatch.Crystal, dark = Swatch.LumeCyan });
            BuildKit.EnsureFolder(BossBuilder.resourcesFolder);
            BuildKit.SavePrefab(root, BossBuilder.resourcesFolder + "/" + HollowGuardView.resourcePath + ".prefab");
        }
    }
}
