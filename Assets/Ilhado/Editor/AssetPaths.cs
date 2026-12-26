namespace Ilhado.EditorTools
{
    public static class AssetPaths
    {
        public const string root = "Assets/Ilhado";
        public const string art = root + "/Art";
        public const string icons = art + "/Icons";
        public const string meshes = root + "/Meshes";
        public const string materials = root + "/Materials";
        public const string prefabs = root + "/Prefabs";
        public const string netPrefabs = prefabs + "/Net";
        public const string localPrefabs = prefabs + "/Local";
        public const string data = root + "/Data";
        public const string settings = root + "/Settings";
        public const string scenes = root + "/Scenes";

        public const string paletteTexture = art + "/Palette.png";
        public const string uiWhiteSprite = art + "/UiWhite.png";
        public const string uiPanelSprite = art + "/UiPanel.png";

        public const string paletteLitMaterial = materials + "/PaletteLit.mat";
        public const string paletteGlowMaterial = materials + "/PaletteGlow.mat";
        public const string paletteGlassMaterial = materials + "/PaletteGlass.mat";
        public const string paletteUnlitMaterial = materials + "/PaletteUnlit.mat";
        public const string flashMaterial = materials + "/Flash.mat";
        public const string waterMaterial = materials + "/Water.mat";
        public const string particleMaterial = materials + "/Particle.mat";
        public const string skyboxMaterial = materials + "/Skybox.mat";
        public const string hazeMaterial = materials + "/Haze.mat";
        public const string eyeMaterial = materials + "/OlhosNoite.mat";
        public const string ghostValidMaterial = materials + "/GhostValid.mat";
        public const string ghostInvalidMaterial = materials + "/GhostInvalid.mat";

        public const string pipelineAsset = "Assets/Settings/PC_RPAsset.asset";
        public const string rendererAsset = "Assets/Settings/PC_Renderer.asset";
        public const string mobilePipelineAsset = "Assets/Settings/Mobile_RPAsset.asset";
        public const string volumeProfile = settings + "/PostProfile.asset";

        public const string itemsFolder = data + "/Items";
        public const string weaponsFolder = data + "/Weapons";
        public const string mapsFolder = data + "/Maps";
        public const string lootFolder = data + "/Loot";
        public const string shopsFolder = data + "/Shops";
        public const string itemDatabase = data + "/ItemDatabase.asset";
        public const string craftingDatabase = data + "/Crafting.asset";
        public const string buildCatalog = data + "/BuildCatalog.asset";
        public const string networkPrefabsList = data + "/NetworkPrefabs.asset";
        public const string mapIlha = mapsFolder + "/Ilha.asset";
        public const string mapTundra = mapsFolder + "/Tundra.asset";
        public const string mapDeserto = mapsFolder + "/Deserto.asset";
        public const string mapAbismo = mapsFolder + "/Abismo.asset";

        public const string playerPrefab = netPrefabs + "/Player.prefab";
        public const string worldStatePrefab = netPrefabs + "/WorldState.prefab";
        public const string worldItemPrefab = netPrefabs + "/Items/WorldItem.prefab";
        public const string deathBagPrefab = netPrefabs + "/Items/DeathBag.prefab";
        public const string lootCratePrefab = netPrefabs + "/Items/LootCrate.prefab";
        public const string militaryCratePrefab = netPrefabs + "/Items/MilitaryCrate.prefab";
        public const string traderPrefab = netPrefabs + "/Npc/Trader.prefab";
        public const string bossChestPrefab = netPrefabs + "/Bosses/BossChest.prefab";

        public const string characterPreviewPrefab = localPrefabs + "/Player/CharacterPreview.prefab";
        public const string pixelDisplayPrefab = localPrefabs + "/UI/PixelDisplay.prefab";
        public const string groundLootPrefab = localPrefabs + "/Items/GroundLoot.prefab";

        public const string gameScene = scenes + "/Game.unity";
    }
}
