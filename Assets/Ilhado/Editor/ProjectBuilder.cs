using System.Diagnostics;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Ilhado.EditorTools
{
    public static class ProjectBuilder
    {
        [MenuItem("Ilhado/Montar Projeto")]
        public static void BuildAll()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("[Builder] Saia do modo Play antes de montar o projeto.");
                return;
            }
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var total = Stopwatch.StartNew();
            try
            {
                Step("SetupBuilder", SetupBuilder.Run);
                Step("BrandingBuilder", BrandingBuilder.Run);
                Step("ArtBuilder", ArtBuilder.Run);
                Step("ItemBuilder", ItemBuilder.Run);
                Step("FireBuilder", FireBuilder.Run);
                Step("MoleBuilder", MoleBuilder.Run);
                Step("SupplyBuilder", SupplyBuilder.Run);
                Step("WeatherBuilder", WeatherBuilder.Run);
                Step("VolcanoBuilder", VolcanoBuilder.Run);
                Step("SceneryBuilder", SceneryBuilder.Run);
                Step("CavernBuilder", CavernBuilder.Run);
                Step("WeaponBuilder", WeaponBuilder.Run);
                Step("BuildingBuilder", BuildingBuilder.Run);
                Step("BossBuilder", BossBuilder.Run);
                Step("SuperRelicBuilder", SuperRelicBuilder.Build);
                Step("ItemDatabaseBuilder", ItemDatabaseBuilder.Run);
                Step("IconBuilder", IconBuilder.Run);
                Step("LootBuilder", LootBuilder.Run);
                Step("CraftingBuilder", CraftingBuilder.Run);
                Step("WorldBuilder", WorldBuilder.Run);
                Step("DeadzoneBuilder", DeadzoneBuilder.Run);
                Step("AbismoBuilder", AbismoBuilder.Run);
                Step("GasMaskBuilder", GasMaskBuilder.Run);
                Step("SecretBuilder", SecretBuilder.Run);
                Step("MenuBuilder", MenuBuilder.Run);
                Step("PlayerBuilder", PlayerBuilder.Run);
                Step("CosmeticBuilder", CosmeticBuilder.Build);
                Step("EnemyBuilder", EnemyBuilder.Run);
                Step("VehicleBuilder", VehicleBuilder.Run);
                Step("RenderBuilder", RenderBuilder.Run);
                Step("AltarBuilder", AltarBuilder.Run);
                Step("TreasureBuilder", TreasureBuilder.Run);
                Step("FishingBuilder", FishingBuilder.Run);
                Step("SeaBuilder", SeaBuilder.Run);
                Step("FarmBuilder", FarmBuilder.Run);
                Step("VultoBuilder", VultoBuilder.Run);
                Step("NetworkBuilder.WorldState", NetworkBuilder.BuildWorldStatePrefab);
                Step("NetworkBuilder.Prefabs", NetworkBuilder.RegisterNetworkPrefabs);
                Step("SceneBuilder", SceneBuilder.Run);
            }
            finally
            {
                if (!Application.isBatchMode) EditorUtility.ClearProgressBar();
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[Builder] Projeto montado em {total.ElapsedMilliseconds} ms");
        }

        public static void BuildFromCommandLine() => BuildAll();

        [MenuItem("Ilhado/Abrir Cena do Jogo")]
        public static void OpenGameScene()
        {
            if (AssetDatabase.LoadMainAssetAtPath(AssetPaths.gameScene) == null)
            {
                Debug.LogWarning($"[Builder] Cena não encontrada: {AssetPaths.gameScene}. Use Ilhado/Montar Projeto primeiro.");
                return;
            }
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(AssetPaths.gameScene);
        }

        [MenuItem("Ilhado/Montar Projeto", true)]
        static bool CanBuildAll() => !EditorApplication.isPlayingOrWillChangePlaymode;

        static void Step(string name, System.Action action)
        {
            if (!Application.isBatchMode) EditorUtility.DisplayProgressBar("Ilhado", name, 0f);
            var watch = Stopwatch.StartNew();
            try
            {
                action();
            }
            catch
            {
                Debug.LogError($"[Builder] {name} falhou ({watch.ElapsedMilliseconds} ms)");
                throw;
            }
            Debug.Log($"[Builder] {name} ok ({watch.ElapsedMilliseconds} ms)");
        }
    }
}
