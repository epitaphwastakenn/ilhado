using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class FarmBuilder
    {
        const string source = "ROCA/";
        const string meshFolder = AssetPaths.meshes + "/Roca";
        const string prefabFolder = AssetPaths.localPrefabs + "/Roca";

        public static bool Has(string id) => File.Exists(BlenderModel.folder + "/" + source + id + ".bytes");

        public static MeshKit Item(string id)
        {
            var kit = new MeshKit();
            BlenderModel.Load(source + id).AddTo(kit);
            return kit;
        }

        public static void Run()
        {
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(prefabFolder);
            BuildKit.EnsureFolder(AssetPaths.root + "/Resources");
            var lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            var library = ScriptableObject.CreateInstance<FarmLibrary>();
            library.name = FarmLibrary.resourcePath;
            library.plant = lit;
            library.glow = BuildKit.Load<Material>(AssetPaths.paletteGlowMaterial);
            library.crops = new Mesh[CropBook.all.Count * CropBook.stages];
            library.glows = new Mesh[library.crops.Length];
            for (int i = 0; i < CropBook.all.Count; i++)
            {
                string id = CropBook.all[i].id;
                BlenderModel model = BlenderModel.Load(source + "planta_" + id);
                for (int s = 0; s < CropBook.stages; s++)
                {
                    library.crops[i * CropBook.stages + s] = Shape(model, model.Has("e" + s) ? "e" + s : "g" + s, id);
                    if (model.Has("g" + s)) library.glows[i * CropBook.stages + s] = Shape(model, "g" + s, id);
                }
            }
            BlenderModel soil = BlenderModel.Load(source + "terra");
            library.soilDry = Shape(soil, "seca", "terra");
            library.soilWet = Shape(soil, "molhada", "terra");
            library.frame = Shape(soil, "moldura", "terra");
            library.frameGood = Paint("RocaMolduraBoa", new Color(0.55f, 0.95f, 0.4f, 1f));
            library.frameBad = Paint("RocaMolduraRuim", new Color(0.95f, 0.3f, 0.25f, 1f));
            library.dirt = Spray("RocaTerra", 16, 0.8f, 2.9f, 0.1f, Swatch.Soil, Swatch.Dirt, 1.5f, 38f, 0.4f);
            library.water = Spray("RocaAgua", 34, 0.55f, 1.6f, 0.055f, Swatch.WaterShallow, Swatch.Glass, 1.4f, 62f, 0.75f);
            library.leaves = Spray("RocaFolhas", 20, 0.9f, 2.5f, 0.1f, Swatch.LeafLight, Swatch.Hay, 0.9f, 50f, 0.45f);
            library.crow = Pest("corvo", lit, "corpo", "cabeca", "esquerda", "direita");
            library.rabbit = Pest("coelho", lit, "corpo", "cabeca");
            BuildKit.SaveAsset(library, AssetPaths.root + "/Resources/" + FarmLibrary.resourcePath + ".asset");
            AssetDatabase.SaveAssets();
        }

        static Mesh Shape(BlenderModel model, string part, string id) => BuildKit.SaveMesh(model.Part(part).ToMesh("Roca_" + id + "_" + part), meshFolder + "/" + id + "_" + part + ".asset");

        static Material Paint(string name, Color color)
        {
            var material = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = name };
            material.SetColor("_BaseColor", color);
            return BuildKit.SaveAsset(material, AssetPaths.materials + "/" + name + ".mat");
        }

        static GameObject Spray(string name, int count, float lifetime, float speed, float size, Swatch light, Swatch dark, float gravity, float angle, float radius)
        {
            GameObject root = BuildKit.NewObject(name);
            TreasureBuilder.Burst(root, count, lifetime, speed, size, light, dark, gravity, angle, radius);
            root.AddComponent<VfxPlayer>().lifetime = BossPuffs.Span(root, lifetime + 0.3f);
            return BuildKit.SavePrefab(root, prefabFolder + "/" + name + ".prefab");
        }

        static GameObject Pest(string file, Material lit, params string[] parts)
        {
            BlenderModel model = BlenderModel.Load(source + file);
            GameObject root = BuildKit.NewObject("Roca_" + file, null, Layers.world);
            foreach (string name in parts)
            {
                BlenderPart part = model.Part(name);
                GameObject piece = BuildKit.NewObject(name, root.transform, Layers.world);
                piece.transform.localPosition = part.pivot;
                BuildKit.AddMesh(piece, Shape(model, name, file), lit);
            }
            return BuildKit.SavePrefab(root, prefabFolder + "/" + root.name + ".prefab");
        }

        public static string[] SeedsFor(int map, bool trees) => CropBook.all.Where(plant => plant.tree == trees && CropBook.GrowsIn(plant, map, false)).Select(plant => plant.seed).ToArray();

        public static string[] CropsFor(int map) => CropBook.all.Where(plant => CropBook.GrowsIn(plant, map, false)).Select(plant => plant.id).ToArray();

        public static int MapOf(string id) => id.Contains("tundra") ? CropBook.tundraMap : id.Contains("deserto") ? CropBook.desertMap : id.Contains("abismo") || id == CavernMap.id ? CropBook.caveMap : CropBook.islandMap;
    }
}
