using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public sealed class CosmeticEffectLab : IPostprocessBuildWithReport
    {
        const string folder = AssetPaths.root + "/Resources/EfeitosTeste";

        public int callbackOrder => 0;

        public static void Run()
        {
            for (int variant = 1; variant < CosmeticEffects.names.Length; variant++) BuildKit.SavePrefab(CosmeticEffectModels.Build(variant), folder + "/Efeito" + variant + ".prefab");
            AssetDatabase.SaveAssets();
            Debug.Log("[Builder] Efeitos cosméticos de teste prontos");
        }

        public void OnPostprocessBuild(BuildReport report)
        {
            if (AssetDatabase.IsValidFolder(folder)) AssetDatabase.DeleteAsset(folder);
        }
    }
}
