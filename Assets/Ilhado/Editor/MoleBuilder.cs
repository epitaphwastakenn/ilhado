using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    [NoAutoStaticsCleanup]
    public static partial class MoleBuilder
    {
        const string prefabFolder = AssetPaths.localPrefabs + "/Toupeira";
        const string meshFolder = AssetPaths.meshes + "/Toupeira";
        const string materialFolder = AssetPaths.materials + "/Fx";
        const float grow = 1.15f;
        const float tipZ = 4.86f;
        const float headZ = 0.87f;
        const float petalBase = 0.32f;
        const float hingeRadius = 0.62f;
        const float podRadius = 1.33f;
        const int petalCount = 6;
        public const string libraryPath = AssetPaths.root + "/Resources/" + MoleLibrary.resourcePath + ".asset";

        static readonly float[] places = { 2.55f, 0.5f, -1.42f, -3.34f };
        static readonly float[] cuts = { tipZ, 1.525f, -0.46f, -2.38f, tipZ - MoleRig.length / grow };
        static readonly Dictionary<int, Swatch> swatches = new Dictionary<int, Swatch>();

        static Material shellLook;
        static Material rockLook;

        public static void Run()
        {
            BuildKit.EnsureFolder(prefabFolder);
            BuildKit.EnsureFolder(meshFolder);
            Looks();
            var library = ScriptableObject.CreateInstance<MoleLibrary>();
            library.name = MoleLibrary.resourcePath;
            library.machine = Machine();
            library.breach = Breach();
            library.blast = Blast();
            library.marker = Marker();
            BlenderModel stones = BlenderModel.Load("TOUPEIRA/pedras");
            BlenderModel wreck = BlenderModel.Load("TOUPEIRA/sucata");
            library.rubble = Piles(stones, "Entulho", 5, rockLook, false);
            library.scrap = Piles(wreck, "Sucata", 6, WreckLook(), true);
            library.dustLight = FireBuilder.MoleDrizzle(prefabFolder, "PoeiraDoTeto", false);
            library.dustHeavy = FireBuilder.MoleDrizzle(prefabFolder, "PedrasDoTeto", true);
            library.crush = FireBuilder.MoleCrush(prefabFolder);
            library.mouthJet = FireBuilder.MoleMouthJet(prefabFolder);
            library.rut = Mark("SulcoDaToupeira", 2, new Vector2(1.25f, 1.08f), 10, 1.2f, 0.55f, 6f, false);
            library.scorch = Mark("QueimadoDaToupeira", 1, Vector2.one, 18, 0.55f, 0.72f, 24f, true);
            Sounds(library);
            BuildKit.SaveAsset(library, libraryPath);
            AssetDatabase.SaveAssets();
        }

        public static void Rebuild()
        {
            FireBuilder.Run();
            Run();
            BuildTools.BuildWindows();
        }

        static Material Look(string shaderName, string name, System.Action<Material> setup = null)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader == null) throw new System.InvalidOperationException($"[Builder] Shader \"{shaderName}\" não encontrado para {name}.mat");
            var material = new Material(shader) { name = name };
            setup?.Invoke(material);
            return BuildKit.SaveAsset(material, materialFolder + "/" + name + ".mat");
        }

        static void Looks()
        {
            swatches.Clear();
            for (int i = 0; i < Palette.count; i++) swatches[Key(Palette.Uv((Swatch)i))] = (Swatch)i;
            shellLook = Look("Ilhado/Mole", "Toupeira", material => material.SetTexture("_BaseMap", BuildKit.Load<Texture2D>(AssetPaths.paletteTexture)));
            rockLook = Look("Ilhado/MoleRock", "ToupeiraPedra");
            FireBuilder.moleRock = Look("Ilhado/MoleRock", "ToupeiraLasca", material =>
            {
                material.SetFloat("_Grain", 0f);
                material.SetFloat("_Loose", 1f);
            });
            BlenderModel stones = BlenderModel.Load("TOUPEIRA/pedras");
            FireBuilder.moleStones = new[] { ParticleStone(stones, "Pedra0"), ParticleStone(stones, "Pedra3"), ParticleStone(stones, "Pedra4"), ParticleStone(stones, "Pedra5") };
        }

        static Mesh ParticleStone(BlenderModel model, string name)
        {
            Mesh mesh = model.Part(name).ToMesh("Lasca" + name);
            mesh.uv = null;
            var white = new Color[mesh.vertexCount];
            for (int i = 0; i < white.Length; i++) white[i] = Color.white;
            mesh.colors = white;
            return BuildKit.SaveAsset(mesh, meshFolder + "/Lasca" + name + ".asset");
        }

        static Material WreckLook() => Look("Ilhado/Mole", "ToupeiraSucata", material =>
        {
            material.SetTexture("_BaseMap", BuildKit.Load<Texture2D>(AssetPaths.paletteTexture));
            material.SetFloat("_Dead", 0.42f);
            material.SetFloat("_Heat", 0f);
            material.SetFloat("_Lamp", 0f);
        });

        static int Key(Vector2 uv) => Mathf.RoundToInt(uv.x * 4096f) * 8192 + Mathf.RoundToInt(uv.y * 4096f);

        static Mesh Bake(BlenderPart part, bool rock, bool head, string prefix = "")
        {
            Mesh mesh = part.ToMesh(prefix + part.name);
            var colors = new Color[part.points.Length];
            for (int i = 0; i < colors.Length; i++)
            {
                Swatch swatch = swatches.TryGetValue(Key(part.uvs[i]), out Swatch found) ? found : Swatch.White;
                colors[i] = rock ? RockMask(swatch, part.points[i]) : ShellMask(swatch, head, part.name, part.points[i]);
            }
            mesh.colors = colors;
            return BuildKit.SaveAsset(mesh, meshFolder + "/" + prefix + part.name + ".asset");
        }

        static Color RockMask(Swatch swatch, Vector3 point)
        {
            float tone = swatch == Swatch.RockDark ? 0.14f : swatch == Swatch.RockMid ? 0.5f : swatch == Swatch.RockLight ? 0.86f : 0.3f;
            return new Color(tone, 0.5f, swatch == Swatch.DrillHot ? 1f : 0f, 1f);
        }

        static Color ShellMask(Swatch swatch, bool head, string part, Vector3 point)
        {
            float reach = new Vector2(point.x, point.y).magnitude / grow;
            float near = Mathf.Clamp01(1f - reach / 1.6f);
            float tip = part == "Petala" ? Mathf.Clamp01(point.z / (1.1f * grow)) : 0f;
            float warm = !head ? 0f : part == "Petala" ? Mathf.Lerp(0.05f, 0.3f, tip * tip) : 0.015f + 0.16f * near * near;
            switch (swatch)
            {
                case Swatch.DrillCore: return new Color(part == "Miolo" ? 1f : 0.86f, 0f, 0f, 0f);
                case Swatch.DrillHot: return new Color(part == "Fornalha" ? Mathf.Lerp(0.74f, 0.4f, Mathf.InverseLerp(0.6f, 1.24f, reach)) : part == "Petala" && tip < 0.98f ? 0.6f : 0.5f, 0f, 0f, 0f);
                case Swatch.DrillWorn: return new Color(head ? warm + 0.09f : 0f, 1f, 0f, 0f);
                case Swatch.DrillSteel: return new Color(warm, 0.8f, 0f, 0f);
                case Swatch.DrillSteelDark: return new Color(warm, 0.6f, 0f, 0f);
                case Swatch.DrillIron: return new Color(warm * 0.6f, 0.35f, 0f, 0f);
                case Swatch.CopperWorn: return new Color(0f, 0.7f, 0f, 0f);
                case Swatch.Rust: return new Color(0f, 0.25f, 0f, 0.4f);
                case Swatch.DrillPaint:
                case Swatch.DrillPaintDark:
                case Swatch.Hazard: return new Color(0f, 0.1f, 0f, 1f);
                case Swatch.Flash: return new Color(0f, 0f, 1f, 0f);
                case Swatch.Fire: return new Color(0f, 0f, 0.9f, 0f);
                case Swatch.Red: return new Color(0f, 0f, 0.8f, 0f);
                default: return new Color(0f, 0f, 0f, 0f);
            }
        }

        static Vector3 Polar(float angle, float radius, float z = 0f)
        {
            float a = angle * Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(a) * radius, Mathf.Cos(a) * radius, z) * grow;
        }

        static Transform Node(string name, Transform parent, Vector3 position, Quaternion rotation, int layer)
        {
            Transform node = BuildKit.NewObject(name, parent, layer).transform;
            node.localPosition = position;
            node.localRotation = rotation;
            return node;
        }

        static MoleRig Machine()
        {
            BlenderModel model = BlenderModel.Load("TOUPEIRA/maquina");
            int layer = Layers.enemy;
            GameObject root = BuildKit.NewObject("Toupeira", null, layer);
            root.AddComponent<Rigidbody>().isKinematic = true;
            var rig = root.AddComponent<MoleRig>();
            var skin = new List<Renderer>();

            Renderer Put(string name, Transform parent, bool head = false)
            {
                MeshRenderer renderer = BuildKit.AddMesh(parent.gameObject, Bake(model.Part(name), false, head), shellLook);
                skin.Add(renderer);
                return renderer;
            }

            Renderer Piece(string name, Transform parent, Vector3 position, bool head = false) => Put(name, Node(name, parent, position, Quaternion.identity, layer), head);

            rig.segments = new MoleSegment[places.Length];
            rig.hulls = new Transform[places.Length];
            string[] bodies = { "Escudo", "Tronco", "Motor", "Cauda" };
            for (int i = 0; i < places.Length; i++)
            {
                float middle = (cuts[i] + cuts[i + 1]) * 0.5f;
                Transform part = Node("Parte" + i, root.transform, new Vector3(0f, 0f, middle * grow), Quaternion.identity, layer);
                var hull = part.gameObject.AddComponent<CapsuleCollider>();
                hull.direction = 2;
                hull.radius = MoleRig.radius * 0.88f;
                hull.height = Mathf.Max((cuts[i] - cuts[i + 1]) * grow, hull.radius * 2f);
                rig.segments[i] = new MoleSegment { root = part, front = (tipZ - cuts[i]) * grow, back = (tipZ - cuts[i + 1]) * grow };
                rig.hulls[i] = Node("Casco" + i, part, new Vector3(0f, 0f, (places[i] - middle) * grow), Quaternion.identity, layer);
                Piece(bodies[i], rig.hulls[i], Vector3.zero);
            }
            Transform front = rig.hulls[0];
            Piece("Farois", front, Vector3.zero);
            Transform head = Node("Broca", front, new Vector3(0f, 0f, headZ * grow), Quaternion.identity, layer);
            Piece("Fornalha", head, new Vector3(0f, 0f, -0.1f * grow), true);
            rig.wheel = Node("Roda", head, Vector3.zero, Quaternion.identity, layer);
            Piece("RodaFora", rig.wheel, Vector3.zero, true);
            rig.coreRest = 0.7f * grow;
            rig.core = Node("Nucleo", head, new Vector3(0f, 0f, rig.coreRest), Quaternion.identity, layer);
            Piece("Miolo", rig.core, Vector3.zero, true);
            rig.cone = Node("Cone", head, new Vector3(0f, 0f, petalBase * grow), Quaternion.identity, layer);
            rig.petals = new Transform[petalCount];
            for (int k = 0; k < petalCount; k++)
            {
                Quaternion roll = Quaternion.Euler(0f, 0f, k * 360f / petalCount);
                rig.petals[k] = Node("Dobra" + k, rig.cone, roll * Vector3.up * (hingeRadius * grow), roll, layer);
                Piece("Petala", rig.petals[k], Vector3.down * (hingeRadius * grow), true);
            }
            rig.turbine = Node("Ventoinha", rig.hulls[3], new Vector3(0f, 0f, -0.74f * grow), Quaternion.identity, layer);
            Piece("Turbina", rig.turbine, Vector3.zero);
            Belts(rig, model, Put, layer);
            Limbs(rig, Piece, layer);
            Joints(rig, model, skin, layer);
            rig.skin = skin.ToArray();
            Lamps(rig, front, head);
            FireBuilder.MoleMachineFx(rig, front, head);
            BuildKit.SetLayerRecursively(root, layer);
            return BuildKit.SavePrefab(root, prefabFolder + "/Toupeira.prefab").GetComponent<MoleRig>();
        }

        delegate Renderer PutMesh(string name, Transform parent, bool head = false);

        delegate Renderer PutPiece(string name, Transform parent, Vector3 position, bool head = false);

        static void Belts(MoleRig rig, BlenderModel model, PutMesh put, int layer)
        {
            const int frames = 6;
            rig.beltFrames = new Mesh[frames];
            for (int i = 0; i < frames; i++) rig.beltFrames[i] = Bake(model.Part("Esteira" + i), false, false);
            rig.beltPitch = (2f * 1.02f + 2f * Mathf.PI * 0.19f) / 22f * grow;
            var belts = new List<MeshFilter>();
            for (int i = 1; i < places.Length; i++)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    float angle = 180f - side * 28f;
                    Transform pod = Node("Lagarta" + i + (side < 0 ? "E" : "D"), rig.hulls[i], Polar(angle, podRadius, i == 3 ? 0.3f : 0f), Quaternion.Euler(0f, 0f, 180f - angle), layer);
                    put("Lagarta", pod);
                    Transform belt = Node("Esteira", pod, Vector3.zero, Quaternion.identity, layer);
                    put("Esteira0", belt);
                    belts.Add(belt.GetComponent<MeshFilter>());
                }
            }
            rig.belts = belts.ToArray();
            rig.shoes = new Transform[2];
            for (int k = 0; k < 2; k++)
            {
                float angle = k == 0 ? 56f : -56f;
                rig.shoes[k] = Node("Sapata" + k, rig.hulls[1], Polar(angle, 1.32f), Quaternion.Euler(0f, 0f, -angle), layer);
                put("Sapata", rig.shoes[k]);
            }
        }

        static void Limbs(MoleRig rig, PutPiece piece, int layer)
        {
            rig.arms = new MoleArm[2];
            for (int k = 0; k < 2; k++)
            {
                float side = k == 0 ? 1f : -1f;
                Transform shoulder = Node("Ombro" + k, rig.hulls[0], new Vector3(side * 1.42f, 0f, 0.02f) * grow, Quaternion.Euler(0f, 180f, 0f), layer);
                shoulder.localScale = new Vector3(side, 1f, 1f);
                piece("Braco", shoulder, Vector3.zero);
                Transform elbow = Node("Cotovelo", shoulder, new Vector3(0f, 0f, 0.92f * grow), Quaternion.identity, layer);
                piece("Mao", elbow, Vector3.zero);
                Transform tip = Node("Ponta", elbow, new Vector3(0.25f, 0f, 1.24f) * grow, Quaternion.identity, layer);
                rig.arms[k] = new MoleArm { shoulder = shoulder, elbow = elbow, tip = tip, side = side, plant = FireBuilder.MolePlant(rig.transform, k) };
            }
        }

        static void Joints(MoleRig rig, BlenderModel model, List<Renderer> skin, int layer)
        {
            BlenderPart part = model.Part("Juntas");
            Mesh mesh = part.ToMesh("Juntas");
            var colors = new Color[part.points.Length];
            for (int i = 0; i < colors.Length; i++) colors[i] = ShellMask(swatches.TryGetValue(Key(part.uvs[i]), out Swatch found) ? found : Swatch.White, false, part.name, part.points[i]) * new Color(1f, 1f, 0f, 1f);
            mesh.colors = colors;
            var bones = new Transform[part.bones.Length];
            var poses = new Matrix4x4[part.bones.Length];
            for (int i = 0; i < bones.Length; i++)
            {
                int index = part.bones[i][3] - '0';
                bones[i] = rig.hulls[index];
                poses[i] = Matrix4x4.Translate(new Vector3(0f, 0f, -places[index] * grow));
            }
            mesh.bindposes = poses;
            mesh = BuildKit.SaveAsset(mesh, meshFolder + "/Juntas.asset");
            Transform holder = Node("Juntas", rig.transform, Vector3.zero, Quaternion.identity, layer);
            var renderer = holder.gameObject.AddComponent<SkinnedMeshRenderer>();
            renderer.sharedMesh = mesh;
            renderer.bones = bones;
            renderer.rootBone = bones[1];
            renderer.sharedMaterial = shellLook;
            renderer.updateWhenOffscreen = false;
            renderer.localBounds = new Bounds(Vector3.zero, new Vector3(5f, 5f, 12f));
            skin.Add(renderer);
        }

        static void Lamps(MoleRig rig, Transform front, Transform head)
        {
            var spot = Node("LuzDosFarois", front, new Vector3(0f, 1.7f, 0.8f) * grow, Quaternion.Euler(9f, 0f, 0f), 0).gameObject.AddComponent<Light>();
            spot.type = LightType.Spot;
            spot.range = 34f;
            spot.spotAngle = 74f;
            spot.innerSpotAngle = 30f;
            spot.color = new Color(1f, 0.9f, 0.7f, 1f);
            spot.shadows = LightShadows.None;
            spot.intensity = 0f;
            rig.headLight = spot;
            rig.headLightPeak = 70f;
            var glow = Node("LuzDaBrasa", head, new Vector3(0f, 0f, 1.5f) * grow, Quaternion.identity, 0).gameObject.AddComponent<Light>();
            glow.type = LightType.Point;
            glow.range = 17f;
            glow.color = rig.hotLight;
            glow.shadows = LightShadows.None;
            glow.intensity = 0f;
            rig.heatLight = glow;
            var amber = new Color(1f, 0.56f, 0.12f, 1f);
            rig.beacons = new Light[2];
            for (int k = 0; k < 2; k++)
            {
                var sweep = Node("Giroflex" + k, rig.hulls[k == 0 ? 1 : 3], new Vector3(0f, k == 0 ? 1.65f : 1.62f, k == 0 ? -0.46f : 0.3f) * grow, Quaternion.identity, 0).gameObject.AddComponent<Light>();
                sweep.type = LightType.Spot;
                sweep.range = 17f;
                sweep.spotAngle = 82f;
                sweep.innerSpotAngle = 24f;
                sweep.color = amber;
                sweep.shadows = LightShadows.None;
                sweep.intensity = 0f;
                rig.beacons[k] = sweep;
            }
            Material haze = Look("Ilhado/MoleBeam", "ToupeiraFacho", material =>
            {
                material.SetColor("_Color", new Color(0.05f, 0.041f, 0.027f, 1f));
                material.SetFloat("_Edge", 2.6f);
                material.SetFloat("_Drift", 0.9f);
            });
            Mesh cone = Cone();
            rig.beams = new Renderer[2];
            for (int k = 0; k < 2; k++)
            {
                float side = k == 0 ? 1f : -1f;
                Transform beam = Node("Facho" + k, front, Polar(side * 28f, 1.6f, 0.42f), Quaternion.Euler(6f, side * 5f, 0f), 0);
                beam.localScale = new Vector3(3.6f, 3.6f, 9.5f);
                rig.beams[k] = Ghost(beam, cone, haze);
            }
        }

        static Renderer Ghost(Transform holder, Mesh mesh, Material material)
        {
            MeshRenderer renderer = BuildKit.AddMesh(holder.gameObject, mesh, material, false);
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            renderer.enabled = false;
            return renderer;
        }

        static Mesh Cone()
        {
            const int sides = 24;
            var points = new List<Vector3>();
            var normals = new List<Vector3>();
            var triangles = new List<int>();
            for (int i = 0; i <= sides; i++)
            {
                float a = i * Mathf.PI * 2f / sides;
                var way = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
                points.Add(way * 0.05f);
                points.Add(way * 0.34f + Vector3.forward);
                normals.Add((way - Vector3.forward * 0.29f).normalized);
                normals.Add((way - Vector3.forward * 0.29f).normalized);
                if (i == sides) continue;
                int at = i * 2;
                triangles.AddRange(new[] { at, at + 1, at + 3, at, at + 3, at + 2 });
            }
            var mesh = new Mesh { name = "Facho" };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return BuildKit.SaveMesh(mesh, meshFolder + "/Facho.asset");
        }

        static Mesh Ball()
        {
            const int sides = 40;
            const int rows = 20;
            var points = new List<Vector3>();
            var triangles = new List<int>();
            for (int j = 0; j <= rows; j++)
            {
                float tilt = (j / (float)rows - 0.5f) * Mathf.PI;
                for (int i = 0; i <= sides; i++)
                {
                    float a = i * Mathf.PI * 2f / sides;
                    points.Add(new Vector3(Mathf.Cos(a) * Mathf.Cos(tilt), Mathf.Sin(tilt), Mathf.Sin(a) * Mathf.Cos(tilt)));
                    if (i == sides || j == rows) continue;
                    int at = j * (sides + 1) + i;
                    triangles.AddRange(new[] { at, at + sides + 1, at + sides + 2, at, at + sides + 2, at + 1 });
                }
            }
            var mesh = new Mesh { name = "Esfera" };
            mesh.SetVertices(points);
            mesh.SetNormals(points);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return BuildKit.SaveMesh(mesh, meshFolder + "/Esfera.asset");
        }

        static Mesh Cube()
        {
            var mesh = new Mesh { name = "Caixa" };
            mesh.vertices = new[] { new Vector3(-1f, -1f, -1f), new Vector3(1f, -1f, -1f), new Vector3(1f, 1f, -1f), new Vector3(-1f, 1f, -1f), new Vector3(-1f, -1f, 1f), new Vector3(1f, -1f, 1f), new Vector3(1f, 1f, 1f), new Vector3(-1f, 1f, 1f) };
            mesh.triangles = new[] { 0, 2, 1, 0, 3, 2, 4, 5, 6, 4, 6, 7, 0, 1, 5, 0, 5, 4, 3, 7, 6, 3, 6, 2, 0, 4, 7, 0, 7, 3, 1, 2, 6, 1, 6, 5 };
            mesh.RecalculateNormals();
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 2f);
            return BuildKit.SaveMesh(mesh, meshFolder + "/Caixa.asset");
        }

        static MoleProjector Projector(Transform holder, string material, int kind, float size, Vector2 half, int cells, float reach, bool wall)
        {
            Material look = Look("Ilhado/MoleMark", material, item =>
            {
                item.SetFloat("_Kind", kind);
                item.SetFloat("_Size", size);
            });
            MeshRenderer renderer = BuildKit.AddMesh(holder.gameObject, null, look, false);
            renderer.receiveShadows = true;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            renderer.enabled = false;
            var projector = holder.gameObject.AddComponent<MoleProjector>();
            projector.filter = holder.GetComponent<MeshFilter>();
            projector.body = renderer;
            projector.half = half;
            projector.cells = cells;
            projector.reach = reach;
            projector.wall = wall;
            return projector;
        }

        static GameObject Mark(string name, int kind, Vector2 half, int cells, float reach, float heat, float cool, bool round)
        {
            GameObject root = BuildKit.NewObject(name);
            MoleProjector projector = Projector(root.transform, name, kind, kind == 1 ? 5f : 1.6f, half, cells, reach, false);
            projector.heat = heat;
            projector.coolSeconds = cool;
            projector.round = round;
            return BuildKit.SavePrefab(root, prefabFolder + "/" + name + ".prefab");
        }

        static GameObject[] Piles(BlenderModel model, string name, int count, Material look, bool metal)
        {
            var list = new GameObject[count];
            for (int i = 0; i < count; i++)
            {
                GameObject root = BuildKit.NewObject(name + i);
                BuildKit.AddMesh(root, Bake(model.Part(name + i), !metal, false), look);
                list[i] = BuildKit.SavePrefab(root, prefabFolder + "/" + name + i + ".prefab");
            }
            return list;
        }

        static MoleBreach Breach()
        {
            BlenderModel model = BlenderModel.Load("TOUPEIRA/pedras");
            GameObject root = BuildKit.NewObject("Rombo");
            var breach = root.AddComponent<MoleBreach>();
            var rim = new List<Transform>();
            var stones = new List<Transform>();
            var rocks = new List<Renderer>();
            foreach (BlenderPart part in model.parts)
            {
                if (!part.name.StartsWith("Borda")) continue;
                Transform seat = Node(part.name, root.transform, part.pivot, Quaternion.identity, 0);
                Transform stone = Node("Pedra", seat, Vector3.zero, Quaternion.identity, 0);
                rocks.Add(BuildKit.AddMesh(stone.gameObject, Bake(part, true, false), rockLook));
                rim.Add(seat);
                stones.Add(stone);
            }
            breach.opening = BuildKit.NewObject("Tunel", root.transform);
            Material throat = Look("Ilhado/MoleRock", "ToupeiraTunel", material =>
            {
                material.SetFloat("_Depth", 11f);
                material.SetFloat("_Grooves", 1f);
            });
            MeshRenderer lining = BuildKit.AddMesh(breach.opening, Bake(model.Part("Tunel"), true, false), throat, false);
            lining.receiveShadows = true;
            breach.throat = breach.opening.GetComponent<MeshFilter>();
            breach.plug = BuildKit.NewObject("Tampao", root.transform);
            BuildKit.AddMesh(breach.plug, Bake(model.Part("Tampao"), true, false), rockLook);
            breach.rim = rim.ToArray();
            breach.stones = stones.ToArray();
            breach.rocks = rocks.ToArray();
            breach.cracks = Projector(Node("Rachaduras", root.transform, Vector3.zero, Quaternion.identity, 0), "ToupeiraRachadura", 0, 4.4f, Vector2.one * 4.4f, 24, 2.4f, true);
            breach.floorCracks = Projector(Node("RachadurasNoChao", root.transform, new Vector3(0f, -1.9f, 2.2f), Quaternion.identity, 0), "ToupeiraChaoRachado", 3, 3.8f, Vector2.one * 3.8f, 20, 1.3f, false);
            Material leak = Look("Ilhado/MoleBeam", "ToupeiraFresta", material =>
            {
                material.SetColor("_Color", new Color(1.9f, 0.52f, 0.1f, 1f));
                material.SetFloat("_Edge", 1.5f);
                material.SetFloat("_Drift", 0.7f);
            });
            Mesh cone = Cone();
            breach.shafts = new Renderer[11];
            for (int i = 0; i < breach.shafts.Length; i++)
            {
                float angle = i * 137.5f;
                float radius = 1.75f * Mathf.Sqrt((i + 0.5f) / breach.shafts.Length);
                Vector3 spot = Polar(angle, radius / grow, -0.35f / grow);
                Vector3 way = new Vector3(spot.x * 0.24f + Mathf.Sin(i * 2.1f) * 0.12f, spot.y * 0.2f + Mathf.Cos(i * 3.3f) * 0.1f, 1f);
                Transform shaft = Node("Fresta" + i, root.transform, spot, Quaternion.LookRotation(way), 0);
                float wide = 0.4f + 0.4f * Mathf.Abs(Mathf.Sin(i * 1.7f));
                shaft.localScale = new Vector3(wide, wide, 2.8f + 2.2f * Mathf.Abs(Mathf.Cos(i * 2.9f)));
                breach.shafts[i] = Ghost(shaft, cone, leak);
            }
            var light = Node("LuzDaFresta", root.transform, new Vector3(0f, 0f, 1.3f), Quaternion.identity, 0).gameObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 18f;
            light.color = new Color(1f, 0.45f, 0.15f, 1f);
            light.shadows = LightShadows.None;
            light.intensity = 0f;
            breach.crackLight = light;
            FireBuilder.MoleBreachFx(breach);
            return BuildKit.SavePrefab(root, prefabFolder + "/Rombo.prefab").GetComponent<MoleBreach>();
        }

        static MoleBlast Blast()
        {
            GameObject root = BuildKit.NewObject("EstouroDaToupeira");
            var blast = root.AddComponent<MoleBlast>();
            blast.shell = Ghost(Node("Onda", root.transform, Vector3.zero, Quaternion.identity, 0), Ball(), Look("Ilhado/MoleWave", "ToupeiraOnda"));
            FireBuilder.MoleBlastFx(blast);
            return BuildKit.SavePrefab(root, prefabFolder + "/EstouroDaToupeira.prefab").GetComponent<MoleBlast>();
        }

        static MoleMarker Marker()
        {
            GameObject root = BuildKit.NewObject("MarcadorDaToupeira");
            var marker = root.AddComponent<MoleMarker>();
            Mesh cube = Cube();
            var tinted = new List<Renderer>();

            Transform Guide(string name, int kind, Transform parent, float size)
            {
                Transform holder = Node(name, parent, Vector3.zero, Quaternion.identity, 0);
                holder.localScale = Vector3.one * size;
                Renderer renderer = Ghost(holder, cube, Look("Ilhado/MoleGuide", "ToupeiraGuia" + kind, material => material.SetFloat("_Kind", kind)));
                renderer.enabled = true;
                tinted.Add(renderer);
                return holder;
            }

            marker.ring = Guide("Anel", 0, root.transform, 1f);
            marker.entry = Node("Entrada", root.transform, Vector3.zero, Quaternion.identity, 0);
            Guide("Furo", 2, marker.entry, 2.2f);
            marker.dashes = new Transform[14];
            for (int i = 0; i < marker.dashes.Length; i++) marker.dashes[i] = Guide("Seta" + i, 1, root.transform, 0.62f);
            marker.tinted = tinted.ToArray();
            return BuildKit.SavePrefab(root, prefabFolder + "/MarcadorDaToupeira.prefab").GetComponent<MoleMarker>();
        }
    }
}
