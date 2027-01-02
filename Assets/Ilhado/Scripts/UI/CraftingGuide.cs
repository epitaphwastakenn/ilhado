using System.Collections.Generic;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum CraftingCategory
    {
        All,
        Weapons,
        Tools,
        Building,
        Storage,
        Medicine,
        Clothing,
        Food,
        Explosives,
        Materials,
        Decoration,
        Defense,
        Relics
    }

    [NoAutoStaticsCleanup]
    public static class CraftingGuide
    {
        public const int categoryCount = 13;
        const float worthyShare = 0.05f;

        static Sprite cachedArrow;

        public static Sprite arrowSprite
        {
            get
            {
                if (cachedArrow == null) cachedArrow = CreateArrow();
                return cachedArrow;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            cachedArrow = null;
        }

        public static string NameOf(CraftingCategory category)
        {
            switch (category)
            {
                case CraftingCategory.Weapons: return "Armas e munição";
                case CraftingCategory.Tools: return "Ferramentas";
                case CraftingCategory.Building: return "Construção";
                case CraftingCategory.Storage: return "Armazenamento";
                case CraftingCategory.Medicine: return "Medicina";
                case CraftingCategory.Clothing: return "Roupas e mochilas";
                case CraftingCategory.Food: return "Comida";
                case CraftingCategory.Explosives: return "Explosivos";
                case CraftingCategory.Materials: return "Materiais";
                case CraftingCategory.Decoration: return "Decoração";
                case CraftingCategory.Defense: return "Defesa";
                case CraftingCategory.Relics: return "Super relíquias";
                default: return "Tudo";
            }
        }

        public static string IconItemOf(CraftingCategory category)
        {
            switch (category)
            {
                case CraftingCategory.Weapons: return "municao_9mm";
                case CraftingCategory.Tools: return "picareta";
                case CraftingCategory.Building: return "bancada";
                case CraftingCategory.Storage: return "caixa_madeira";
                case CraftingCategory.Medicine: return "bandagem";
                case CraftingCategory.Clothing: return "mochila_pequena";
                case CraftingCategory.Food: return "pizza_queijo";
                case CraftingCategory.Explosives: return "granada";
                case CraftingCategory.Materials: return "corda";
                case CraftingCategory.Decoration: return "poltrona";
                case CraftingCategory.Defense: return "sentinela";
                case CraftingCategory.Relics: return "super_reliquia_ilha";
                default: return "martelo";
            }
        }

        public static CraftingCategory CategoryOf(CraftingRecipe recipe)
        {
            BuildPiece piece = PieceOf(recipe.result);
            if (piece != null && piece.group == BuildGroup.Decoration) return CraftingCategory.Decoration;
            if (piece != null && piece.group == BuildGroup.Defense) return CraftingCategory.Defense;
            if (StorageOf(recipe.result) != null) return CraftingCategory.Storage;
            switch (recipe.category)
            {
                case "Armas":
                case "Munição": return CraftingCategory.Weapons;
                case "Ferramentas": return CraftingCategory.Tools;
                case "Construção": return CraftingCategory.Building;
                case "Decoração": return CraftingCategory.Decoration;
                case "Defesa": return CraftingCategory.Defense;
                case "Armazenamento": return CraftingCategory.Storage;
                case "Médico":
                case "Medicina": return CraftingCategory.Medicine;
                case "Roupas": return CraftingCategory.Clothing;
                case "Comida": return CraftingCategory.Food;
                case "Explosivos": return CraftingCategory.Explosives;
                case "Materiais": return CraftingCategory.Materials;
                case "Relíquias": return CraftingCategory.Relics;
            }
            switch (recipe.result.category)
            {
                case ItemCategory.Weapon:
                case ItemCategory.Ammo:
                case ItemCategory.Melee:
                case ItemCategory.Attachment:
                case ItemCategory.Mod: return CraftingCategory.Weapons;
                case ItemCategory.Tool: return CraftingCategory.Tools;
                case ItemCategory.Placeable: return CraftingCategory.Building;
                case ItemCategory.Medical: return CraftingCategory.Medicine;
                case ItemCategory.Clothing: return CraftingCategory.Clothing;
                case ItemCategory.Food:
                case ItemCategory.Drink: return CraftingCategory.Food;
                case ItemCategory.Explosive: return CraftingCategory.Explosives;
                default: return CraftingCategory.Materials;
            }
        }

        public static BuildPiece PieceOf(ItemDefinition item)
        {
            BuildCatalog catalog = Game.data != null ? Game.data.buildCatalog : null;
            return catalog != null && item != null ? catalog.Get(catalog.IndexOfItem(item)) : null;
        }

        public static StorageBox StorageOf(ItemDefinition item)
        {
            BuildPiece piece = PieceOf(item);
            return piece != null && piece.prefab != null ? piece.prefab.GetComponent<StorageBox>() : null;
        }

        public static Material MaterialOf(ItemDefinition item)
        {
            if (item == null || item.material != null || Game.items == null) return item != null ? item.material : null;
            ItemDefinition plain = Game.items.Find("madeira");
            return plain != null ? plain.material : null;
        }

        public static void Tilt(RectTransform picture, ItemDefinition item, float grow)
        {
            if (picture == null || item == null || item.weapon == null || item.icon == null || item.icon.rect.width > item.icon.rect.height * 0.7f) return;
            picture.localRotation = Quaternion.Euler(0f, 0f, -45f);
            picture.localScale = Vector3.one * grow;
        }

        public static string StationShort(CraftingStationKind station)
        {
            switch (station)
            {
                case CraftingStationKind.Bench: return "Bancada";
                case CraftingStationKind.WeaponBench: return "B. de Armas";
                case CraftingStationKind.Anvil: return "Bigorna";
                case CraftingStationKind.Campfire: return "Fogueira";
                case CraftingStationKind.Oven: return "Forno";
                case CraftingStationKind.PrepTable: return "M. de Preparo";
                case CraftingStationKind.Mill: return "Moinho";
                case CraftingStationKind.Churn: return "Batedeira";
                default: return "À mão";
            }
        }

        public static bool Cooks(CraftingRecipe recipe) => recipe.seconds > 0f && CookSpot.Nearest(recipe.station, Game.localPlayer) != null;

        public static string OnStation(CraftingStationKind station) => station == CraftingStationKind.Hand ? "à mão" : (CraftingStation.Article(station) == "um" ? "no " : "na ") + CraftingStation.NameOf(station);

        public static ItemDefinition StationItem(CraftingStationKind station)
        {
            string id = CraftingStation.ItemIdOf(station);
            ItemDefinition item = id != null && Game.items != null ? Game.items.Find(id) : null;
            if (item != null || id == null) return item;
            if (pieceItems.TryGetValue(id, out item) && item != null) return item;
            BuildPiece piece = StationPiece(station);
            if (piece == null || piece.icon == null) return null;
            item = ScriptableObject.CreateInstance<ItemDefinition>();
            item.hideFlags = HideFlags.DontSave;
            item.id = id;
            item.displayName = piece.displayName;
            item.description = piece.description;
            item.icon = piece.icon;
            pieceItems[id] = item;
            return item;
        }

        static readonly Dictionary<string, ItemDefinition> pieceItems = new Dictionary<string, ItemDefinition>();

        public static BuildPiece StationPiece(CraftingStationKind station)
        {
            BuildCatalog catalog = Game.data != null ? Game.data.buildCatalog : null;
            string id = CraftingStation.ItemIdOf(station);
            return catalog != null && id != null ? catalog.Find(id) : null;
        }

        public static string Normalize(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            var builder = new StringBuilder(text.Length);
            foreach (char c in text.Trim().ToLowerInvariant()) builder.Append(Plain(c));
            return builder.ToString();
        }

        static char Plain(char c)
        {
            switch (c)
            {
                case 'á':
                case 'à':
                case 'â':
                case 'ã':
                case 'ä': return 'a';
                case 'é':
                case 'è':
                case 'ê':
                case 'ë': return 'e';
                case 'í':
                case 'ì':
                case 'î':
                case 'ï': return 'i';
                case 'ó':
                case 'ò':
                case 'ô':
                case 'õ':
                case 'ö': return 'o';
                case 'ú':
                case 'ù':
                case 'û':
                case 'ü': return 'u';
                case 'ç': return 'c';
                case 'ñ': return 'n';
                default: return c;
            }
        }

        public static int RecipeFor(ItemDefinition item)
        {
            CraftingDatabase crafting = Game.data != null ? Game.data.crafting : null;
            if (crafting == null || item == null) return -1;
            for (int i = 0; i < crafting.count; i++)
            {
                CraftingRecipe recipe = crafting.Get(i);
                if (recipe != null && recipe.result == item) return i;
            }
            return -1;
        }

        public static string Sources(ItemDefinition item)
        {
            if (item == null) return "";
            var parts = new List<string>();
            string boss = BossOf(item);
            if (boss != null) return "Baú de chefe: " + boss;
            string gathered = Gathered(item.id);
            if (gathered != null) parts.Add(gathered);
            int recipe = RecipeFor(item);
            if (recipe >= 0) parts.Add("Fabrique " + OnStation(Game.data.crafting.Get(recipe).station));
            string places = GasMask.Is(item) ? "Bases militares, raramente" : LootPlaces(item);
            if (places != null) parts.Add(places);
            if (SoldHere(item)) parts.Add("Comerciante");
            return parts.Count > 0 ? string.Join(" · ", parts) : "Saque pelo mapa";
        }

        public static bool BelongsHere(CraftingRecipe recipe)
        {
            MapDefinition map = Game.world != null ? Game.world.map : null;
            if (map != null && map.id != CavernMap.id && (recipe.result.id == "virote_lume" || recipe.result.id == "estilhaco_geodo")) return false;
            if (map != null && recipe.ingredients[0].item.id == VolcanoDeposit.itemId && !WeatherSystem.canErupt) return false;
            if (recipe.result.category != ItemCategory.Relic || map == null || map.bosses == null) return true;
            string piece = recipe.ingredients[0].item.id;
            return System.Array.Exists(map.bosses, boss => "reliquia_" + boss == piece);
        }

        static string BossOf(ItemDefinition item)
        {
            GameObject[] prefabs = item.category == ItemCategory.Relic && Game.data != null ? Game.data.bossPrefabs : null;
            for (int i = 0; prefabs != null && i < prefabs.Length; i++)
            {
                BossBase boss = prefabs[i] != null ? prefabs[i].GetComponent<BossBase>() : null;
                if (boss != null && boss.relicItemId == item.id) return boss.displayName;
            }
            return null;
        }

        static string Gathered(string id)
        {
            if (id == VolcanoDeposit.itemId) return "Beira da lava do vulcão, depois da erupção";
            switch (id)
            {
                case "madeira": return "Derrube árvores";
                case "pedra": return "Quebre pedras";
                case "metal": return "Minério, com picareta";
                default: return null;
            }
        }

        static bool SoldHere(ItemDefinition item)
        {
            MapDefinition map = Game.world != null ? Game.world.map : null;
            ShopCatalog shop = map != null && Game.data != null ? Game.data.FindShop(map.shopId) : null;
            return shop != null && shop.Sells(item);
        }

        static string LootPlaces(ItemDefinition item)
        {
            MapDefinition map = Game.world != null ? Game.world.map : null;
            if (map == null || Game.data == null) return null;
            LootTag first = LootTag.General;
            LootTag second = LootTag.General;
            float firstShare = 0f;
            float secondShare = 0f;
            bool cavern = map.id == CavernMap.id;
            for (LootTag tag = LootTag.Kitchen; tag <= (cavern ? LootTag.Armory : LootTag.Deadzone); tag++)
            {
                if (tag == LootTag.Church || tag == LootTag.Outdoor) continue;
                float share = ShareIn(Game.data.FindLoot(GroundLoot.TableId(map.id, tag)), item);
                if (share > firstShare)
                {
                    second = first;
                    secondShare = firstShare;
                    first = tag;
                    firstShare = share;
                }
                else if (share > secondShare)
                {
                    second = tag;
                    secondShare = share;
                }
            }
            if (firstShare <= 0f) return null;
            string text = secondShare >= worthyShare ? PlaceName(first, cavern) + " e " + PlaceName(second, cavern) : PlaceName(first, cavern);
            return char.ToUpperInvariant(text[0]) + text.Substring(1);
        }

        static float ShareIn(LootTable table, ItemDefinition item)
        {
            if (table == null || table.entries == null) return 0f;
            float total = 0f;
            float found = 0f;
            foreach (LootEntry entry in table.entries)
            {
                if (entry == null) continue;
                total += entry.weight;
                if (entry.item == item) found += entry.weight;
            }
            return total > 0f ? found / total : 0f;
        }

        static string PlaceName(LootTag tag, bool cavern)
        {
            if (cavern && CavernPlace(tag) is string place) return place;
            switch (tag)
            {
                case LootTag.Kitchen: return "cozinhas";
                case LootTag.Bedroom: return "quartos";
                case LootTag.Living: return "salas";
                case LootTag.Bathroom: return "banheiros";
                case LootTag.Pharmacy: return "farmácias";
                case LootTag.Market: return "mercados";
                case LootTag.Clothing: return "lojas de roupa";
                case LootTag.Police: return "delegacias";
                case LootTag.Military: return "bases militares";
                case LootTag.Deadzone: return "Zona Morta";
                case LootTag.Hunting: return "cabanas de caça";
                case LootTag.Tools: return "galpões";
                case LootTag.Garage: return "garagens";
                case LootTag.Office: return "escritórios";
                case LootTag.Farm: return "fazendas";
                case LootTag.Fishing: return "vilas de pesca";
                case LootTag.Bar: return "bares";
                case LootTag.Camp: return "acampamentos";
                default: return "casas";
            }
        }

        static string CavernPlace(LootTag tag)
        {
            switch (tag)
            {
                case LootTag.Armory: return "arsenais dos castelos";
                case LootTag.Police: return "casa da guarda";
                case LootTag.Military: return "Terraço de Ferro";
                case LootTag.Deadzone: return "Estação Nadir";
                case LootTag.Pharmacy: return "boticas";
                case LootTag.Market: return "feira da vila";
                case LootTag.Office: return "bibliotecas dos castelos";
                case LootTag.Tools: return "minas e oficinas";
                case LootTag.Camp: return "acampamentos de escavadores";
                default: return null;
            }
        }

        static Sprite CreateArrow()
        {
            const int width = 64;
            const int height = 48;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.name = "CraftingArrow";
            texture.wrapMode = TextureWrapMode.Clamp;
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float off = Mathf.Abs(y + 0.5f - height * 0.5f);
                    float shaft = Mathf.Min(7f - off, Mathf.Min(x - 2f, 40f - x));
                    float head = Mathf.Min((62f - x) * 0.72f - off, x - 34f);
                    pixels[y * width + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(Mathf.Clamp01(Mathf.Max(shaft, head) + 0.5f) * 255f));
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
