using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ilhado.EditorTools
{
    public static class CaveBuilder
    {
        const string materialPath = AssetPaths.materials + "/Caverna.mat";
        const string rocksPath = AssetPaths.data + "/RochasCaverna.asset";

        public static void Run()
        {
            Shader shader = Shader.Find("Ilhado/Cave");
            if (shader == null) throw new System.InvalidOperationException("[Builder] Shader \"Ilhado/Cave\" não encontrado para Caverna.mat");
            BuildKit.SaveAsset(new Material(shader) { name = "Caverna" }, materialPath);
            BuildRocks();
        }

        static void BuildRocks()
        {
            BlenderModel model = BlenderModel.Load("CAVERNAS/rochas");
            var kit = ScriptableObject.CreateInstance<CaveRockKit>();
            kit.name = "RochasCaverna";
            kit.shapes = new CaveRockShape[model.parts.Count];
            for (int i = 0; i < kit.shapes.Length; i++)
            {
                BlenderPart part = model.parts[i];
                var bounds = new Bounds(part.points[0], Vector3.zero);
                foreach (Vector3 point in part.points) bounds.Encapsulate(point);
                var points = new Vector3[part.points.Length];
                for (int p = 0; p < points.Length; p++) points[p] = part.points[p] - bounds.center;
                kit.shapes[i] = new CaveRockShape { name = part.name, form = FormOf(part.name), half = bounds.extents, points = points, normals = part.normals, triangles = part.triangles };
            }
            BuildKit.SaveAsset(kit, rocksPath);
        }

        static CaveRockForm FormOf(string name) => name.StartsWith("Laje") ? CaveRockForm.Slab : name.StartsWith("Pilar") ? CaveRockForm.Pillar : name.StartsWith("Lasca") ? CaveRockForm.Shard : name.StartsWith("Seixo") ? CaveRockForm.Pebble : CaveRockForm.Block;

        public static void Configure(TerrainGenerator terrain)
        {
            terrain.caveMaterial = BuildKit.Load<Material>(materialPath);
            terrain.caveRocks = BuildKit.Load<CaveRockKit>(rocksPath);
        }

        [MenuItem("Ilhado/Atualizar cavernas")]
        public static void Refresh()
        {
            Run();
            Scene scene = EditorSceneManager.OpenScene(AssetPaths.gameScene, OpenSceneMode.Single);
            var terrain = Object.FindAnyObjectByType<TerrainGenerator>();
            Configure(terrain);
            EditorUtility.SetDirty(terrain);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        public static void RefreshAndBuild()
        {
            Refresh();
            BuildTools.BuildWindows();
        }
    }
}
