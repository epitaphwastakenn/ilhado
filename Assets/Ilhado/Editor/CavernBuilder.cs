using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CavernBuilder
    {
        const string materialFolder = AssetPaths.materials + "/Fx";
        const string libraryPath = AssetPaths.root + "/Resources/" + CavernLibrary.resourcePath + ".asset";

        public static void Run()
        {
            BuildKit.EnsureFolder(materialFolder);
            BuildKit.EnsureFolder(AssetPaths.root + "/Resources");
            var library = ScriptableObject.CreateInstance<CavernLibrary>();
            library.name = CavernLibrary.resourcePath;
            library.air = Create("Hidden/Ilhado/CavernAir", "CavernaAr");
            library.stone = Create("Ilhado/CavernStone", "CavernaPedra");
            library.roof = Create("Ilhado/CavernStone", "CavernaTeto");
            library.roof.SetFloat("_Grain", 0.6f);
            library.veil = Create("Ilhado/CavernVeil", "CavernaVeu");
            library.veilCore = Create("Ilhado/CavernVeilCore", "CavernaVeuMiolo");
            library.star = Create("Ilhado/CavernStar", "CavernaEstrela");
            library.fall = Create("Ilhado/CavernFall", "CavernaQueda");
            library.mist = Create("Ilhado/CavernMist", "CavernaNevoa");
            library.shaft = Create("Ilhado/CavernShaft", "CavernaClaridade");
            library.draft = Create("Ilhado/CavernDraft", "CavernaCorrente");
            library.dust = Create("Ilhado/CavernDust", "CavernaPoeira");
            library.lens = Create("Ilhado/WetLens", "LenteMolhada");
            BuildKit.SaveAsset(library, libraryPath);
            AssetDatabase.SaveAssets();
            Debug.Log("[Builder] Caverna: materiais prontos.");
        }

        static Material Create(string shaderName, string name)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader == null) throw new System.InvalidOperationException($"[Builder] Shader \"{shaderName}\" não encontrado para {name}.mat");
            var material = new Material(shader) { name = name };
            return BuildKit.SaveAsset(material, materialFolder + "/" + name + ".mat");
        }
    }
}
