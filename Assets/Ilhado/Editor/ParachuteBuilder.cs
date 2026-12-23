using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class ParachuteBuilder
    {
        const string folder = AssetPaths.localPrefabs + "/Player";
        const string meshFolder = "Assets/Ilhado/Meshes/Parachute";

        public static GameObject Build()
        {
            BuildKit.EnsureFolder(folder);
            BuildKit.EnsureFolder(meshFolder);
            BlenderModel model = BlenderModel.Load("PARAQUEDAS/velame");
            Material lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            GameObject root = BuildKit.NewObject("Paraquedas", null, Layers.player);
            var canopy = root.AddComponent<ParachuteCanopy>();
            canopy.cloth = Part(model, "velame", "Velame", root.transform, lit).GetComponent<MeshFilter>();
            canopy.clothRenderer = canopy.cloth.GetComponent<MeshRenderer>();
            canopy.slider = Part(model, "corredica", "Corredica", root.transform, lit).transform;
            canopy.drogue = Part(model, "extrator", "Extrator", root.transform, lit).transform;
            canopy.toggleLeft = Part(model, "punho", "PunhoEsquerdo", root.transform, lit).transform;
            canopy.toggleRight = Part(model, "punho", "PunhoDireito", root.transform, lit).transform;
            canopy.cordLeft = Part(model, "cordao", "CordaoEsquerdo", root.transform, lit).transform;
            canopy.cordRight = Part(model, "cordao", "CordaoDireito", root.transform, lit).transform;
            canopy.targets = new Collider[] { Panel(root.transform, 0f, 2.9f), Panel(root.transform, -25f, 2.5f), Panel(root.transform, 25f, 2.5f) };
            return BuildKit.SavePrefab(root, folder + "/Paraquedas.prefab");
        }

        static GameObject Part(BlenderModel model, string part, string name, Transform parent, Material material)
        {
            GameObject target = BuildKit.NewObject(name, parent, Layers.player);
            BuildKit.AddMesh(target, BuildKit.SaveMesh(model.Part(part).ToMesh(part), meshFolder + "/" + part + ".asset"), material);
            return target;
        }

        static Collider Panel(Transform parent, float angle, float width)
        {
            GameObject target = BuildKit.NewObject("Alvo", parent, Layers.player);
            target.transform.localRotation = Quaternion.Euler(0f, 0f, -angle);
            target.transform.localPosition = target.transform.localRotation * new Vector3(0f, 5.9f, 0.05f);
            var box = target.AddComponent<BoxCollider>();
            box.size = new Vector3(width, 0.5f, 2.7f);
            box.excludeLayers = ~0;
            box.enabled = false;
            return box;
        }
    }
}
