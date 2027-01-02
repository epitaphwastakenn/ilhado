using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(-200)]
    public class GameDatabase : MonoBehaviour
    {
        public ItemDatabase items;
        public MapDefinition[] maps = new MapDefinition[0];
        public CraftingDatabase crafting;
        public BuildCatalog buildCatalog;
        public ShopCatalog[] shops = new ShopCatalog[0];
        public LootTable[] lootTables = new LootTable[0];
        public GameObject[] enemyPrefabs = new GameObject[0];
        public GameObject[] bossPrefabs = new GameObject[0];

        void Awake()
        {
            Game.data = this;
            Game.items = items;
            _ = CosmeticLibrary.instance;
            CavernMap.Ensure(this);
        }

        void OnDestroy()
        {
            if (Game.data != this) return;
            Game.data = null;
            Game.items = null;
        }

        public MapDefinition Map(int index)
        {
            if (maps == null || maps.Length == 0) return null;
            return maps[Mathf.Clamp(index, 0, maps.Length - 1)];
        }

        public LootTable FindLoot(string id)
        {
            if (lootTables == null) return null;
            if (DenLoot.IsGold(id)) return DenLoot.Table(this, id);
            foreach (LootTable table in lootTables)
            {
                if (table != null && table.id == id) return table;
            }
            return PieceLocals.Civil(this, id) ?? DenLoot.Table(this, id);
        }

        public ShopCatalog FindShop(string id)
        {
            if (shops == null) return null;
            foreach (ShopCatalog shop in shops)
            {
                if (shop != null && shop.id == id) return shop;
            }
            return null;
        }
    }
}
