using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static class ScopeGlareBuilder
    {
        const string shaderPath = AssetPaths.root + "/Shaders/ScopeGlare.shader";
        const string materialPath = WeaponFxMaterials.folder + "/ScopeGlare.mat";

        public static void ConfigurePlayer(GameObject player)
        {
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(shaderPath);
            if (shader == null) throw new System.InvalidOperationException($"[Builder] Shader do reflexo da luneta não encontrado em {shaderPath}");
            Material material = BuildKit.SaveAsset(new Material(shader) { name = "ScopeGlare" }, materialPath);
            GameObject holder = BuildKit.NewObject("ScopeGlare", player.transform);
            GameObject quad = BuildKit.NewObject("Flare", holder.transform);
            MeshRenderer flare = BuildKit.AddMesh(quad, WeaponFxMaterials.QuadMesh(), material, false);
            flare.receiveShadows = false;
            flare.lightProbeUsage = LightProbeUsage.Off;
            flare.reflectionProbeUsage = ReflectionProbeUsage.Off;
            flare.enabled = false;
            holder.AddComponent<ScopeGlare>().flare = flare;
        }
    }
}
