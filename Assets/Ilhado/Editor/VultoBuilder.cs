using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static class VultoBuilder
    {
        const string models = AssetPaths.root + "/Modelos/VULTO/";
        const string meshFolder = AssetPaths.meshes + "/Vulto/";
        const string materialFolder = AssetPaths.materials + "/Vulto/";
        const string shaderFolder = AssetPaths.root + "/ShadersFx/";
        const int cleanQueue = 2695;
        const string prefabPath = AssetPaths.root + "/Resources/Vulto.prefab";

        sealed class Model
        {
            public readonly List<string> names = new List<string>();
            public readonly List<string> parents = new List<string>();
            public readonly List<Vector3> pivots = new List<Vector3>();
            public readonly Dictionary<string, Vector3> marks = new Dictionary<string, Vector3>();
            public Mesh mesh;
        }

        [MenuItem("Ilhado/Montar Vulto")]
        public static void Run()
        {
            Build(string.Empty);
        }

        static void Build(string mark)
        {
            Model figure = Load("figura" + mark);
            Model cover = Load("guarda_chuva");
            Material[] skin = { Paint("Vulto" + mark, "VultoFigure", 0f), Paint("VultoLimpo" + mark, "VultoFigure", 0f, cleanQueue) };
            if (mark.Length == 0)
            {
                Texture2D tint = Picture("figura_cor", true);
                Texture2D relief = Picture("figura_relevo", false);
                foreach (Material one in skin)
                {
                    one.SetFloat("_Baked", 1f);
                    one.SetTexture("_Tint", tint);
                    one.SetTexture("_Relief", relief);
                    EditorUtility.SetDirty(one);
                }
            }
            Material[] cloth = { Paint("VultoPano", "VultoFigure", 1f), Paint("VultoPanoLimpo", "VultoFigure", 1f, cleanQueue) };
            Material shade = Paint("VultoSombra", "VultoShade", 0f);
            GameObject root = BuildKit.NewObject("Vulto", null, Layers.world);
            var bones = new Dictionary<string, Transform>();
            for (int i = 0; i < figure.names.Count; i++)
            {
                string parent = figure.parents[i];
                GameObject bone = BuildKit.NewObject(figure.names[i], parent.Length > 0 ? bones[parent] : root.transform, Layers.world);
                bone.transform.position = figure.pivots[i];
                bones[figure.names[i]] = bone.transform;
            }
            if (figure.names.Count != VultoActor.jointCount) throw new System.InvalidOperationException("[Builder] Ossos do vulto: " + figure.names.Count);
            figure.mesh.bounds = new Bounds(Vector3.zero, new Vector3(2.2f, 2.4f, 2.2f));
            GameObject body = BuildKit.NewObject("Corpo", root.transform, Layers.world);
            MeshRenderer flesh = Solid(body, Save(figure.mesh, "Corpo" + mark), skin);
            GameObject umbrella = BuildKit.NewObject("GuardaChuva", root.transform, Layers.world);
            umbrella.transform.position = figure.marks["mao"];
            MeshRenderer canopy = Solid(umbrella, Save(cover.mesh, "GuardaChuva"), cloth);
            GameObject ground = BuildKit.NewObject("Sombra", root.transform, Layers.world);
            MeshRenderer stain = Solid(ground, Box(), shade);
            GameObject veil = BuildKit.NewObject("Escuro", root.transform, Layers.world);
            MeshRenderer night = Solid(veil, Box(), Paint("VultoEscuro", "VultoDark", 0f));
            var darkness = veil.AddComponent<VultoDark>();
            darkness.skin = night;
            veil.SetActive(false);
            GameObject drops = BuildKit.NewObject("Garoa", root.transform, Layers.world);
            MeshRenderer rain = Solid(drops, Drops(), Paint("VultoGaroa", "VultoRain", 0f));
            var figureBody = root.AddComponent<VultoActor>();
            figureBody.skins = new Renderer[] { flesh, canopy };
            figureBody.joints = figure.names.ConvertAll(name => bones[name]).ToArray();
            figureBody.pivots = figure.pivots.ToArray();
            figureBody.shadeSkin = stain;
            figureBody.rainSkin = rain;
            figureBody.darkness = darkness;
            Vector3 tip = cover.marks["copa"];
            Vector3 edge = cover.marks["borda"];
            figureBody.rig = new VultoActor.Rig
            {
                hips = bones["quadril"],
                spine = bones["coluna"],
                chest = bones["peito"],
                neck = bones["pescoco"],
                head = bones["cabeca"],
                freeArm = bones["bracoE"],
                freeFore = bones["antebracoE"],
                freeHand = bones["maoE"],
                arm = bones["bracoD"],
                fore = bones["antebracoD"],
                hand = bones["maoD"],
                thighL = bones["coxaE"],
                shinL = bones["canelaE"],
                footL = bones["peE"],
                thighR = bones["coxaD"],
                shinR = bones["canelaD"],
                footR = bones["peD"],
                umbrella = umbrella.transform,
                shade = ground.transform,
                rain = drops.transform,
                grip = figure.marks["mao"],
                shaft = (figure.marks["haste"] - figure.marks["mao"]).normalized,
                eyes = figure.marks["olhos"],
                rim = new Vector3(0f, Mathf.Lerp(edge.y, tip.y, 0.25f), 0f),
                rimRadius = edge.x,
                tip = tip + Vector3.up * 0.06f
            };
            BuildKit.SavePrefab(root, prefabPath.Replace(".prefab", mark + ".prefab"));
        }

        public static void RebuildWindows()
        {
            Run();
            AssetDatabase.SaveAssets();
            BuildTools.BuildWindows();
        }

        static MeshRenderer Solid(GameObject holder, Mesh mesh, params Material[] materials)
        {
            holder.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = holder.AddComponent<MeshRenderer>();
            renderer.sharedMaterials = materials;
            Plain(renderer);
            return renderer;
        }

        static void Plain(Renderer renderer)
        {
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            renderer.motionVectorGenerationMode = MotionVectorGenerationMode.Camera;
            renderer.enabled = false;
        }

        static Material Paint(string name, string shaderName, float canopy, int queue = -1)
        {
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(shaderFolder + shaderName + ".shader");
            if (shader == null) throw new System.InvalidOperationException("[Builder] Shader ausente: " + shaderName);
            var material = new Material(shader) { name = name };
            if (material.HasProperty("_Canopy")) material.SetFloat("_Canopy", canopy);
            if (queue > 0) material.renderQueue = queue;
            return BuildKit.SaveAsset(material, materialFolder + name + ".mat");
        }

        static Texture2D Picture(string name, bool colored)
        {
            string path = models + name + ".png";
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Default;
            importer.sRGBTexture = colored;
            importer.alphaSource = colored ? TextureImporterAlphaSource.FromInput : TextureImporterAlphaSource.None;
            importer.alphaIsTransparency = false;
            importer.mipmapEnabled = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Trilinear;
            importer.anisoLevel = 8;
            importer.maxTextureSize = 2048;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static Mesh Save(Mesh mesh, string name)
        {
            mesh.name = name;
            return BuildKit.SaveAsset(mesh, meshFolder + name + ".asset");
        }

        static Mesh Box()
        {
            var mesh = new Mesh();
            var points = new Vector3[8];
            for (int i = 0; i < 8; i++) points[i] = new Vector3((i & 1) - 0.5f, (i >> 1 & 1) - 0.5f, (i >> 2 & 1) - 0.5f);
            mesh.vertices = points;
            mesh.triangles = new[] { 0, 2, 1, 1, 2, 3, 4, 5, 6, 5, 7, 6, 0, 1, 4, 1, 5, 4, 2, 6, 3, 3, 6, 7, 0, 4, 2, 2, 4, 6, 1, 3, 5, 3, 7, 5 };
            mesh.RecalculateBounds();
            return Save(mesh, "Sombra");
        }

        static Mesh Drops()
        {
            const int falling = 84;
            const int dripping = 32;
            const int splashing = 26;
            var points = new List<Vector3>();
            var corners = new List<Vector2>();
            var seeds = new List<Vector4>();
            var triangles = new List<int>();
            var random = new System.Random(907);
            for (int i = 0; i < falling + dripping + splashing; i++)
            {
                bool splash = i >= falling + dripping;
                bool drip = i >= falling && !splash;
                float place = drip ? (i - falling + 0.5f) / dripping : (float)random.NextDouble();
                var seed = new Vector4(place, (float)random.NextDouble(), (float)random.NextDouble(), splash ? 2f : drip ? 1f : 0f);
                for (int k = 0; k < 4; k++)
                {
                    points.Add(Vector3.zero);
                    corners.Add(new Vector2((k & 1) * 2f - 1f, k >> 1));
                    seeds.Add(seed);
                }
                int first = i * 4;
                triangles.AddRange(new[] { first, first + 2, first + 1, first + 1, first + 2, first + 3 });
            }
            var mesh = new Mesh();
            mesh.SetVertices(points);
            mesh.SetUVs(0, corners);
            mesh.SetUVs(1, seeds);
            mesh.SetTriangles(triangles, 0);
            mesh.bounds = new Bounds(Vector3.zero, new Vector3(2.4f, 5f, 2.4f));
            return Save(mesh, "Garoa");
        }

        static Model Load(string file)
        {
            string path = models + file + ".bytes";
            if (!File.Exists(path)) throw new FileNotFoundException("Modelo ausente: " + path);
            var model = new Model();
            using (var reader = new BinaryReader(File.OpenRead(path)))
            {
                if (Encoding.ASCII.GetString(reader.ReadBytes(4)) != "VULT" || reader.ReadInt32() != 3) throw new InvalidDataException("Modelo inválido: " + path);
                int boneCount = reader.ReadInt32();
                for (int i = 0; i < boneCount; i++)
                {
                    model.names.Add(ReadText(reader));
                    model.parents.Add(ReadText(reader));
                    model.pivots.Add(ReadPoint(reader));
                }
                int markCount = reader.ReadInt32();
                for (int i = 0; i < markCount; i++) model.marks[ReadText(reader)] = ReadPoint(reader);
                reader.ReadInt32();
                ReadText(reader);
                model.mesh = ReadMesh(reader, boneCount);
            }
            return model;
        }

        static Mesh ReadMesh(BinaryReader reader, int boneCount)
        {
            int count = reader.ReadInt32();
            int corners = reader.ReadInt32();
            var points = new Vector3[count];
            var normals = new Vector3[count];
            var colors = new Vector4[count];
            var looks = new Vector3[count];
            for (int i = 0; i < count; i++)
            {
                points[i] = ReadPoint(reader);
                normals[i] = ReadPoint(reader);
                colors[i] = new Vector4(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
                looks[i] = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
            }
            var tangents = new Vector4[count];
            var places = new Vector2[count];
            for (int i = 0; i < count; i++)
            {
                tangents[i] = new Vector4(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
                places[i] = new Vector2(reader.ReadSingle(), reader.ReadSingle());
            }
            var joints = new Vector4[count];
            var shares = new Vector4[count];
            for (int i = 0; i < count; i++) joints[i] = new Vector4(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
            for (int i = 0; i < count; i++)
            {
                var share = new Vector4(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
                float whole = share.x + share.y + share.z + share.w;
                shares[i] = whole > 0f ? share / whole : new Vector4(1f, 0f, 0f, 0f);
            }
            var triangles = new int[corners];
            for (int i = 0; i < corners; i++) triangles[i] = reader.ReadInt32();
            var mesh = new Mesh { indexFormat = count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, looks);
            mesh.SetUVs(1, colors);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            if (boneCount < 2) return mesh;
            mesh.SetUVs(2, joints);
            mesh.SetUVs(3, shares);
            mesh.SetTangents(tangents);
            mesh.SetUVs(4, places);
            return mesh;
        }

        static Vector3 ReadPoint(BinaryReader reader) => new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());

        static string ReadText(BinaryReader reader) => Encoding.UTF8.GetString(reader.ReadBytes(reader.ReadInt32()));
    }
}
