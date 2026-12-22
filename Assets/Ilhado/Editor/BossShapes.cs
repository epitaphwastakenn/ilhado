using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static class BossShapes
    {
        public const string materialFolder = AssetPaths.materials + "/Bosses";
        public const string polishedPath = materialFolder + "/ChefePolido.mat";
        public const string jellyPath = materialFolder + "/ChefeGelatina.mat";

        const string glowSuffix = "Brilho";
        const string polishedSuffix = "Polido";
        const string jellySuffix = "Gel";

        static Material lit => AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.paletteLitMaterial);
        static Material glow => AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.paletteGlowMaterial);
        static Material polished => AssetDatabase.LoadAssetAtPath<Material>(polishedPath);
        static Material jelly => AssetDatabase.LoadAssetAtPath<Material>(jellyPath);

        public static void BuildMaterials()
        {
            BuildKit.EnsureFolder(materialFolder);
            BuildKit.SaveAsset(Shiny("ChefePolido", 0.62f), polishedPath);
            Material goo = Shiny("ChefeGelatina", 0.86f);
            goo.SetColor("_BaseColor", new Color(1f, 1f, 1f, 0.6f));
            goo.SetFloat("_Surface", 1f);
            goo.SetFloat("_Blend", 0f);
            goo.SetFloat("_ZWrite", 1f);
            goo.SetFloat("_Cull", (float)CullMode.Back);
            goo.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            goo.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            goo.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            goo.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            goo.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            goo.SetOverrideTag("RenderType", "Transparent");
            goo.renderQueue = (int)RenderQueue.Transparent;
            goo.SetTexture("_EmissionMap", goo.GetTexture("_BaseMap"));
            goo.SetColor("_EmissionColor", new Color(0.16f, 0.16f, 0.16f, 1f));
            goo.EnableKeyword("_EMISSION");
            goo.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeDirectEmission;
            BuildKit.SaveAsset(goo, jellyPath);
        }

        static Material Shiny(string name, float smoothness)
        {
            var material = new Material(lit) { name = name };
            material.SetFloat("_Smoothness", smoothness);
            material.SetFloat("_SpecularHighlights", 1f);
            material.DisableKeyword("_SPECULARHIGHLIGHTS_OFF");
            return material;
        }

        public static void RebuildBosses()
        {
            BossBuilder.Run();
            BuildTools.BuildWindows();
        }

        public static BlenderModel Load(string bossId) => BlenderModel.Load("CHEFOES/" + bossId);

        public static Mesh Save(BlenderModel model, string part, string path) => BuildKit.SaveMesh(model.Part(part).ToMesh(part), path + ".asset");

        public static GameObject Bone(string name, Transform parent, Vector3 localPosition, BlenderModel model, string path) => Bone(name, parent, localPosition, model, name, path);

        public static GameObject Bone(string name, Transform parent, Vector3 localPosition, BlenderModel model, string part, string path)
        {
            GameObject node = BuildKit.NewObject(name, parent, parent != null ? parent.gameObject.layer : Layers.boss);
            node.transform.localPosition = localPosition;
            Dress(node, model, part, path);
            return node;
        }

        public static void Dress(GameObject node, BlenderModel model, string part, string path, List<Renderer> glows = null)
        {
            if (Filled(model, part)) BuildKit.AddMesh(node, Save(model, part, path), lit);
            Layer(node, model, part, path, polishedSuffix, polished, true);
            Layer(node, model, part, path, jellySuffix, jelly, true);
            MeshRenderer shine = Layer(node, model, part, path, glowSuffix, glow, false);
            if (shine != null && glows != null) glows.Add(shine);
        }

        public static Transform Loose(
            List<BossSway.Piece> pieces,
            Transform parent,
            Vector3 parentPivot,
            BlenderModel model,
            string part,
            string path,
            BossSway.Piece motion,
            List<Renderer> glows = null)
        {
            motion.bone = BuildKit.NewObject(part, parent, parent.gameObject.layer).transform;
            motion.bone.localPosition = model.Part(part).pivot - parentPivot;
            Dress(motion.bone.gameObject, model, part, path, glows);
            pieces.Add(motion);
            return motion.bone;
        }

        public static void Flag(List<BossSway.Piece> pieces, Transform parent, Vector3 parentPivot, BlenderModel model, string path)
        {
            for (int i = 0; i < 3; i++)
            {
                string part = "Bandeira" + i;
                parent = Loose(pieces, parent, parentPivot, model, part, path + i, new BossSway.Piece { swing = new Vector3(0f, 10f + 5f * i, 0f), speed = 4.2f, delay = i * 0.9f });
                parentPivot = model.Part(part).pivot;
            }
        }

        public static void Sway(BossBase boss, List<BossSway.Piece> pieces) => boss.gameObject.AddComponent<BossSway>().pieces = pieces.ToArray();

        static bool Filled(BlenderModel model, string part) => model.Has(part) && model.Part(part).points.Length > 0;

        static MeshRenderer Layer(GameObject node, BlenderModel model, string part, string path, string suffix, Material material, bool shadows)
        {
            string name = part + "_" + suffix;
            if (!Filled(model, name)) return null;
            GameObject child = BuildKit.NewObject(node.name + suffix, node.transform, node.layer);
            return BuildKit.AddMesh(child, Save(model, name, path + suffix), material, shadows);
        }
    }
}
