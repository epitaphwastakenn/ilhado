using System.IO;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class GasMaskBuilder
    {
        const string brokenModel = "JOGADOR/mascara_quebrada";
        const string crackData = "JOGADOR/mascara_trincas";
        const string libraryPath = AssetPaths.root + "/Resources/" + GasMaskLibrary.resourcePath + ".asset";
        const string meshFolder = AssetPaths.meshes + "/Mascara";
        const float wornScale = 1.56f;
        const float burstTime = 9f;

        public static void Run()
        {
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(AssetPaths.root + "/Resources");
            var library = ScriptableObject.CreateInstance<GasMaskLibrary>();
            library.name = GasMaskLibrary.resourcePath;
            library.visor = Visor();
            library.burst = Burst();
            BuildKit.SaveAsset(library, libraryPath);
            AssetDatabase.SaveAssets();
        }

        static Material Visor()
        {
            var material = new Material(Shader.Find("Ilhado/GasVisor")) { name = "VisorMascara" };
            material.SetTexture("_Cracks", Cracks());
            return BuildKit.SaveAsset(material, AssetPaths.materials + "/VisorMascara.mat");
        }

        static Texture2D Cracks()
        {
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false, true) { name = "TrincasDoVisor" };
            if (!texture.LoadImage(File.ReadAllBytes(BlenderModel.folder + "/" + crackData + ".bytes"))) throw new System.InvalidOperationException("[Builder] Trincas do visor ilegíveis");
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;
            string path = AssetPaths.materials + "/TrincasDoVisor.asset";
            if (AssetDatabase.LoadMainAssetAtPath(path) != null) AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(texture, path);
            return texture;
        }

        static GameObject Burst()
        {
            BlenderModel model = BlenderModel.Load(brokenModel);
            GameObject root = BuildKit.NewObject("MascaraQuebrada");
            Mesh body = BuildKit.SaveMesh(Centered(model.Part("mascara").ToMesh("MascaraQuebrada")), meshFolder + "/quebrada.asset");
            GameObject husk = BuildKit.NewObject("Mascara", root.transform, Layers.item);
            husk.transform.localScale = Vector3.one * wornScale;
            BuildKit.AddMesh(husk, body, BuildKit.Load<Material>(AssetPaths.paletteLitMaterial), true);
            var box = husk.AddComponent<BoxCollider>();
            box.center = body.bounds.center;
            box.size = body.bounds.size * 0.84f;
            var weight = husk.AddComponent<Rigidbody>();
            weight.mass = 0.6f;
            weight.angularDamping = 1.6f;
            weight.interpolation = RigidbodyInterpolation.Interpolate;
            weight.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            weight.excludeLayers = ~Layers.groundMask;
            var fall = husk.AddComponent<BrokenMask>();
            fall.body = weight;
            fall.lifetime = burstTime;
            for (int i = 0; i < 3; i++)
            {
                Mesh shard = BuildKit.SaveMesh(model.Part("caco" + i).ToMesh("CacoDoVisor" + i), meshFolder + "/caco" + i + ".asset");
                FxParticles.Add(root.transform, new FxSpec { name = "Cacos" + i, kind = FxKind.Chunk, material = BuildKit.Load<Material>(AssetPaths.materials + "/Fx/FxChunk.mat"), mesh = shard, count = 7 + i, play = true, duration = 3f, life = new Vector2(1.6f, 3f), speed = new Vector2(0.9f, 3.4f), size = new Vector2(0.022f, 0.062f), shape = ParticleSystemShapeType.Cone, angle = 46f, radius = 0.09f, shapeScale = new Vector3(1.6f, 0.7f, 1f), gravity = 1.5f, spin = new Vector2(-620f, 620f), collide = true, bounce = 0.3f, colorA = new Color(0.62f, 0.8f, 0.8f, 0f), colorB = new Color(0.24f, 0.36f, 0.38f, 0f), grow = FxParticles.Curve((0f, 1f), (0.8f, 1f), (1f, 0f)) });
            }
            FxParticles.Add(root.transform, new FxSpec { name = "Ar", kind = FxKind.Volume, material = BuildKit.Load<Material>(AssetPaths.materials + "/Fx/FxSmokeDrift.mat"), count = 6, play = true, duration = 2f, life = new Vector2(0.5f, 1f), speed = new Vector2(0.5f, 1.3f), size = new Vector2(0.14f, 0.34f), shape = ParticleSystemShapeType.Cone, angle = 38f, radius = 0.08f, drag = 2.4f, turn = new Vector2(-180f, 180f), colorA = new Color(0.86f, 0.92f, 0.9f, 1f), colorB = new Color(0.7f, 0.78f, 0.74f, 1f), fade = FxParticles.Alpha((0f, 0.4f), (0.3f, 0.26f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.5f), (1f, 1.7f)), fireLight = 0f });
            root.AddComponent<VfxPlayer>().lifetime = burstTime;
            return BuildKit.SavePrefab(root, AssetPaths.localPrefabs + "/MascaraQuebrada.prefab");
        }

        static Mesh Centered(Mesh mesh)
        {
            Vector3[] points = mesh.vertices;
            Vector3 center = mesh.bounds.center;
            Quaternion turn = Quaternion.Euler(0f, 180f, 0f);
            for (int i = 0; i < points.Length; i++) points[i] = turn * (points[i] - center);
            Vector3[] normals = mesh.normals;
            for (int i = 0; i < normals.Length; i++) normals[i] = turn * normals[i];
            mesh.vertices = points;
            mesh.normals = normals;
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
