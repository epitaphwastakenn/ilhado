using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    [NoAutoStaticsCleanup]
    public static class FireMaterials
    {
        const string folder = AssetPaths.materials + "/Fx";
        const float treeSway = 0.034f;

        public static Material blast;
        public static Material smoke;
        public static Material drift;
        public static Material dust;
        public static Material flame;
        public static Material wall;
        public static Material flash;
        public static Material spark;
        public static Material ember;
        public static Material shock;
        public static Material haze;
        public static Material chunk;
        public static Material scorch;
        public static Material ground;
        public static Material flora;
        public static Material floraWood;
        public static Material treeBurn;
        public static Material tree;
        public static Material circle;
        public static Material vapor;
        public static Material closeFlame;
        public static Material handFlame;
        public static Material burnScreen;
        public static Material hearth;
        public static Material hearthBed;
        public static Material blades;
        public static Material torch;

        public static void Run()
        {
            blast = Volume("FxBlast", FxTextures.blastA, FxTextures.blastB, new Color(0.3f, 0.28f, 0.27f));
            blast.SetFloat("_GlowGain", 1.15f);
            blast.SetFloat("_Softness", 1.1f);
            smoke = Volume("FxSmokeLit", FxTextures.puffA, FxTextures.puffB, Color.white);
            smoke.SetFloat("_GlowGain", 0f);
            smoke.SetFloat("_FireGain", 1.4f);
            smoke.SetFloat("_Softness", 1.4f);
            drift = Volume("FxSmokeDrift", FxTextures.puffA, FxTextures.puffB, Color.white);
            drift.SetFloat("_GlowGain", 0f);
            drift.SetFloat("_FireGain", 4f);
            drift.SetFloat("_Softness", 2.4f);
            drift.SetFloat("_Flat", 0.45f);
            dust = Volume("FxDustLit", FxTextures.puffA, FxTextures.puffB, Color.white);
            dust.SetFloat("_GlowGain", 0f);
            dust.SetFloat("_Softness", 0.5f);
            dust.SetFloat("_Contrast", 1f);
            flame = Flame("FxFlameTall", FxTextures.flame);
            wall = Flame("FxFlameWide", FxTextures.wall);
            flash = Glow("FxFlash", FxTextures.flare, 13f, 0.3f, 1.6f);
            flash.SetFloat("_FogShare", 0.3f);
            flash.SetFloat("_Fine", 1f);
            spark = Glow("FxSparkHot", FxTextures.spark, 7f, 0.7f, 0f);
            ember = Glow("FxEmberHot", FxTextures.dot, 6f, 0.6f, 0f);
            shock = Create("Ilhado/FxShock", "FxShockRing");
            shock.SetFloat("_Strength", 0.055f);
            shock.SetFloat("_Ring", 1f);
            haze = Create("Ilhado/FxShock", "FxHeatHaze");
            haze.SetFloat("_Strength", 0.0105f);
            haze.SetFloat("_Scale", 4.5f);
            haze.SetFloat("_Ring", 0f);
            haze.SetFloat("_Tint", 0f);
            chunk = Create("Ilhado/FxChunk", "FxChunk");
            scorch = Create("Ilhado/FxDecal", "FxScorch");
            scorch.SetTexture("_Map", FxTextures.scorch);
            ground = Create("Ilhado/FxGround", "FxGroundBurn");
            Texture2D palette = BuildKit.Load<Texture2D>(AssetPaths.paletteTexture);
            flora = Create("Ilhado/Flora", "Flora");
            flora.SetTexture("_BaseMap", palette);
            flora.enableInstancing = true;
            floraWood = Create("Ilhado/Flora", "FloraWood");
            floraWood.SetTexture("_BaseMap", palette);
            floraWood.SetFloat("_Sink", 0f);
            floraWood.SetFloat("_Keep", 1f);
            floraWood.enableInstancing = true;
            treeBurn = Create("Ilhado/TreeBurn", "TreeBurn");
            treeBurn.SetTexture("_BaseMap", palette);
            treeBurn.enableInstancing = true;
            treeBurn.SetFloat("_Sway", treeSway);
            tree = Create("Ilhado/Flora", "FloraArvore");
            tree.SetTexture("_BaseMap", palette);
            tree.SetFloat("_Sink", 0f);
            tree.SetFloat("_Keep", 1f);
            tree.SetFloat("_Sway", treeSway);
            tree.enableInstancing = true;
            circle = Create("Ilhado/FxCircle", "FxStrikeCircle");
            vapor = Glow("FxVapor", FxTextures.dot, 0.55f, 0.6f, 0f);
            blades = Glow("FxBlades", null, 0f, 0.16f, 0f);
            hearth = Hearth("FxFlameHearth", FxTextures.flame);
            hearthBed = Hearth("FxFlameHearthBed", FxTextures.wall);
            torch = Hearth("FxFlameTorch", FxTextures.flame);
            torch.SetFloat("_Ahead", 0.12f);
            torch.SetFloat("_GlowGain", 1.6f);
            torch.SetFloat("_Smoke", 0.1f);
            closeFlame = Flame("FxFlameClose", FxTextures.wall);
            closeFlame.SetFloat("_NearFrom", 0f);
            closeFlame.SetFloat("_NearTo", 0.01f);
            closeFlame.SetFloat("_Softness", 0.02f);
            closeFlame.SetFloat("_Ahead", 0f);
            handFlame = Flame("FxFlameHands", FxTextures.flame);
            handFlame.SetFloat("_NearFrom", 0.08f);
            handFlame.SetFloat("_NearTo", 0.2f);
            handFlame.SetFloat("_Ahead", 0.03f);
            handFlame.SetFloat("_Free", 1f);
            handFlame.SetFloat("_GlowGain", 1.35f);
            handFlame.SetFloat("_Smoke", 0.12f);
            burnScreen = Create("Ilhado/BurnScreen", "FxBurnScreen");
            burnScreen.SetTexture("_Tall", FxTextures.flame);
            burnScreen.SetTexture("_Wide", FxTextures.wall);
            blast = Save(blast);
            smoke = Save(smoke);
            drift = Save(drift);
            dust = Save(dust);
            flame = Save(flame);
            wall = Save(wall);
            flash = Save(flash);
            spark = Save(spark);
            ember = Save(ember);
            shock = Save(shock);
            haze = Save(haze);
            chunk = Save(chunk);
            scorch = Save(scorch);
            ground = Save(ground);
            flora = Save(flora);
            circle = Save(circle);
            vapor = Save(vapor);
            closeFlame = Save(closeFlame);
            handFlame = Save(handFlame);
            burnScreen = Save(burnScreen);
            hearth = Save(hearth);
            hearthBed = Save(hearthBed);
            torch = Save(torch);
            blades = Save(blades);
            floraWood = Save(floraWood);
            treeBurn = Save(treeBurn);
            tree = Save(tree);
            AssetDatabase.SaveAssets();
        }

        static Material Save(Material material) => BuildKit.SaveAsset(material, folder + "/" + material.name + ".mat");

        static Material Create(string shaderName, string name)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader == null) throw new System.InvalidOperationException($"[Builder] Shader \"{shaderName}\" não encontrado para {name}.mat");
            return new Material(shader) { name = name };
        }

        static Material Volume(string name, Texture2D a, Texture2D b, Color albedo)
        {
            Material material = Create("Ilhado/FxVolume", name);
            material.SetTexture("_MapA", a);
            material.SetTexture("_MapB", b);
            material.SetColor("_Albedo", albedo);
            return material;
        }

        static Material Flame(string name, Texture2D map)
        {
            Material material = Create("Ilhado/FxFlame", name);
            material.SetTexture("_Map", map);
            material.SetFloat("_GlowCover", 5f);
            return material;
        }

        static Material Hearth(string name, Texture2D map)
        {
            Material material = Flame(name, map);
            material.SetFloat("_Ahead", 0.4f);
            material.SetFloat("_Softness", 0.25f);
            material.SetFloat("_GlowGain", 1.35f);
            return material;
        }

        static Material Glow(string name, Texture2D map, float intensity, float cover, float softness)
        {
            Material material = Create("Ilhado/FxGlow", name);
            material.SetTexture("_Map", map);
            material.SetFloat("_Intensity", intensity);
            material.SetFloat("_Cover", cover);
            material.SetFloat("_Softness", softness);
            return material;
        }
    }
}
