using UnityEngine;

namespace Ilhado
{
    [CreateAssetMenu(menuName = "Ilhado/Item")]
    public class ItemDefinition : ScriptableObject
    {
        public string id;
        public string displayName;
        [TextArea] public string description;
        public ItemCategory category;
        public Rarity rarity;
        public int width = 1;
        public int height = 1;
        public int maxStack = 1;
        public int price;
        public Sprite icon;
        public Mesh mesh;
        public Material material;
        public Vector3 iconEuler = new Vector3(20f, -35f, 0f);
        public Vector3 holdOffset;
        public Vector3 holdEuler;
        public float gripSize;
        public Vector3 gripOffset;
        public Vector3 gripEuler;

        public ClothingSlot clothingSlot;
        public int storageWidth;
        public int storageHeight;
        public int reservedCells;
        public float armor;
        public Color32 tint = new Color32(255, 255, 255, 255);
        public int wornStyle;
        public Mesh wornMesh;

        public WeaponDefinition weapon;

        public float food;
        public float water;
        public float health;
        public float stamina;
        public float useTime = 1f;
        public float temporaryHealth;
        public float numbSeconds;
        public MealEffect mealEffect;
        public float mealSeconds;
        public int portions = 1;
        public Mesh[] portionMeshes = new Mesh[0];

        public GameObject spawnPrefab;
        public string placeKey;

        public ModEffect[] effects = new ModEffect[0];

        public bool isStackable => maxStack > 1;
        public bool isClothing => category == ItemCategory.Clothing && clothingSlot != ClothingSlot.None;
        public bool isWeapon => weapon != null;
        public bool isConsumable => category == ItemCategory.Food || category == ItemCategory.Drink || category == ItemCategory.Medical;
        public bool isUpgrade => category == ItemCategory.Mod || category == ItemCategory.Relic;
        public bool isSuperRelic => category == ItemCategory.Relic && wornMesh != null;
        public bool hasStorage => isClothing && storageWidth > 0 && storageHeight > 0;
        public bool hasParachute => clothingSlot == ClothingSlot.Backpack && reservedCells > 0;
        public int storageCells => Mathf.Max(0, storageWidth * storageHeight - reservedCells);

        public Vector2Int Size(bool rotated) => rotated ? new Vector2Int(height, width) : new Vector2Int(width, height);
    }
}
