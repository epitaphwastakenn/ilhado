using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum TooltipContext
    {
        Inventory,
        Equipped,
        Container,
        Shop,
        Plain,
        Ground
    }

    [NoAutoStaticsCleanup]
    public static class InventoryText
    {
        static readonly StringBuilder builder = new StringBuilder(1024);
        static readonly StringBuilder listBuilder = new StringBuilder(256);
        static readonly string dimHex = InventoryUi.Hex(UiTheme.textDim);
        static readonly string goodHex = InventoryUi.Hex(UiTheme.good);
        static readonly string badHex = InventoryUi.Hex(UiTheme.bad);
        static readonly string accentHex = InventoryUi.Hex(UiTheme.accent);
        static readonly string coinHex = InventoryUi.Hex(InventoryUi.coinColor);
        static readonly string relicHex = InventoryUi.Hex(ItemRules.RarityColor(Rarity.Relic));
        static readonly string infoHex = InventoryUi.Hex(UiTheme.info);

        public static string CategoryName(ItemCategory category)
        {
            switch (category)
            {
                case ItemCategory.Weapon: return "Arma";
                case ItemCategory.Ammo: return "Munição";
                case ItemCategory.Melee: return "Arma branca";
                case ItemCategory.Tool: return "Ferramenta";
                case ItemCategory.Clothing: return "Roupa";
                case ItemCategory.Food: return "Comida";
                case ItemCategory.Drink: return "Bebida";
                case ItemCategory.Medical: return "Medicamento";
                case ItemCategory.Material: return "Material";
                case ItemCategory.Placeable: return "Construção";
                case ItemCategory.Explosive: return "Explosivo";
                case ItemCategory.Mod: return "Melhoria";
                case ItemCategory.Relic: return "Relíquia";
                case ItemCategory.Currency: return "Moeda";
                default: return "Diversos";
            }
        }

        public static string ClothingSlotName(ClothingSlot slot)
        {
            switch (slot)
            {
                case ClothingSlot.Hat: return "Chapéu";
                case ClothingSlot.Glasses: return "Óculos";
                case ClothingSlot.Mask: return "Máscara";
                case ClothingSlot.Shirt: return "Camisa";
                case ClothingSlot.Vest: return "Colete";
                case ClothingSlot.Backpack: return "Mochila";
                case ClothingSlot.Pants: return "Calça";
                default: return "Roupa";
            }
        }

        public static string EquipSlotName(EquipSlot slot)
        {
            switch (slot)
            {
                case EquipSlot.Hat: return "Chapéu";
                case EquipSlot.Glasses: return "Óculos";
                case EquipSlot.Mask: return "Máscara";
                case EquipSlot.Shirt: return "Camisa";
                case EquipSlot.Vest: return "Colete";
                case EquipSlot.Backpack: return "Mochila";
                case EquipSlot.Pants: return "Calça";
                case EquipSlot.Primary: return "Primária";
                case EquipSlot.Secondary: return "Secundária";
                case EquipSlot.Mod1: return "Mod 1";
                case EquipSlot.Mod2: return "Mod 2";
                case EquipSlot.Mod3: return "Mod 3";
                default: return "Relíquia";
            }
        }

        public static string PageName(InventoryPage page)
        {
            switch (page)
            {
                case InventoryPage.Shirt: return "Camisa";
                case InventoryPage.Pants: return "Calça";
                case InventoryPage.Vest: return "Colete";
                case InventoryPage.Backpack: return "Mochila";
                default: return "Mãos";
            }
        }

        public static string WeaponClassName(WeaponClass weaponClass)
        {
            switch (weaponClass)
            {
                case WeaponClass.Pistol: return "Pistola";
                case WeaponClass.Smg: return "Submetralhadora";
                case WeaponClass.Rifle: return "Fuzil";
                case WeaponClass.Shotgun: return "Escopeta";
                case WeaponClass.Sniper: return "Rifle de precisão";
                case WeaponClass.Lmg: return "Metralhadora";
                case WeaponClass.Bow: return "Besta";
                case WeaponClass.Melee: return "Corpo a corpo";
                case WeaponClass.Tool: return "Ferramenta";
                case WeaponClass.Cannon: return "Canhão de braço";
                default: return "Arremessável";
            }
        }

        public static string WeaponOriginName(WeaponOrigin origin)
        {
            switch (origin)
            {
                case WeaponOrigin.Civilian: return "Civil";
                case WeaponOrigin.Hunter: return "Caçador";
                case WeaponOrigin.Police: return "Policial";
                case WeaponOrigin.Military: return "Militar";
                default: return "";
            }
        }

        public static string FireModeName(FireMode mode)
        {
            switch (mode)
            {
                case FireMode.Auto: return "Automática";
                case FireMode.Burst: return "Rajada";
                case FireMode.Pump: return "Pump";
                case FireMode.Bolt: return "Ferrolho";
                default: return "Semiautomática";
            }
        }

        public static string Size(int width, int height) => width + "×" + height;

        public static string Signed(float value) => value >= 0f ? "+" + InventoryUi.Number(value) : "−" + InventoryUi.Number(-value);

        public static string Effect(ModEffect effect)
        {
            float v = effect.value;
            string n = InventoryUi.Number(Mathf.Abs(v));
            switch (effect.stat)
            {
                case StatId.DamagePercent: return Signed(v) + "% de dano";
                case StatId.FireRatePercent: return Signed(v) + "% de cadência de tiro";
                case StatId.MagazinePercent: return Signed(v) + "% de capacidade do pente";
                case StatId.ReloadSpeedPercent: return Signed(v) + "% de velocidade de recarga";
                case StatId.RecoilReductionPercent: return "−" + n + "% de recuo";
                case StatId.SpreadReductionPercent: return "−" + n + "% de dispersão";
                case StatId.ProjectileSpeedPercent: return Signed(v) + "% de velocidade das balas";
                case StatId.HeadshotDamagePercent: return Signed(v) + "% de dano na cabeça";
                case StatId.StructureDamagePercent: return Signed(v) + "% de dano em construções";
                case StatId.ExtraPellets: return "+" + n + " projéteis por disparo";
                case StatId.Pierce: return "Balas atravessam " + n + (Mathf.Approximately(v, 1f) ? " alvo" : " alvos");
                case StatId.Ricochet: return "Balas ricocheteiam em até " + n + (Mathf.Approximately(v, 1f) ? " alvo" : " alvos");
                case StatId.BouncyBullets: return "Balas quicam " + n + (Mathf.Approximately(v, 1f) ? " vez" : " vezes") + " no cenário";
                case StatId.ExplosionRadius: return "Explosão de " + n + " m no impacto";
                case StatId.ExplosionDamagePercent: return "Explosão causa " + n + "% do dano";
                case StatId.MagneticStrength: return "Balas magnéticas fazem curva até o alvo (força " + n + ")";
                case StatId.MagneticRange: return "Atração magnética de até " + n + " m";
                case StatId.Boomerang: return "As balas voltam como bumerangue";
                case StatId.SeedBulletChance: return n + "% de chance de plantar frutinhas";
                case StatId.RecoilRocket: return "Atirar te empurra para trás (força " + n + ")";
                case StatId.GooSlowPercent: return "Deixa os alvos " + n + "% mais lentos";
                case StatId.DoubleShotEvery: return "Tiro duplo a cada " + n + " disparos";
                case StatId.FreeAmmoChance: return n + "% de chance de não gastar munição";
                case StatId.SplitShot: return "O tiro se divide em " + n;
                case StatId.PoisonDps: return "Envenena: " + n + " de dano por segundo";
                case StatId.FrostSlowPercent: return "Congela: " + n + "% de lentidão";
                case StatId.ChainLightning: return "Raio encadeia em " + n + (Mathf.Approximately(v, 1f) ? " alvo" : " alvos");
                case StatId.AutoFire: return "Transforma a arma em automática";
                case StatId.LifeOnHit: return "+" + n + " de vida por acerto";
                case StatId.LifeOnKill: return "+" + n + " de vida por abate";
                case StatId.MaxHealth: return Signed(v) + " de vida máxima";
                case StatId.HealthRegen: return "+" + n + " de vida por segundo";
                case StatId.DamageReductionPercent: return "−" + n + "% de dano recebido";
                case StatId.MoveSpeedPercent: return Signed(v) + "% de velocidade de movimento";
                case StatId.JumpHeightPercent: return Signed(v) + "% de altura do pulo";
                case StatId.ExtraJumps: return "+" + n + (Mathf.Approximately(v, 1f) ? " pulo no ar" : " pulos no ar");
                case StatId.Glide: return "Planar: segure " + GameInput.KeyLabel(GameButton.Jump) + " enquanto cai";
                case StatId.HungerReductionPercent: return "−" + n + "% de fome";
                case StatId.ThirstReductionPercent: return "−" + n + "% de sede";
                case StatId.StaminaPercent: return Signed(v) + "% de estamina";
                case StatId.CoinLuckPercent: return Signed(v) + "% de moedas dos inimigos";
                case StatId.LootLuckPercent: return Signed(v) + "% de sorte no saque";
                case StatId.XRayRange: return "Vê inimigos através das paredes até " + n + " m";
                case StatId.ThornsPercent: return "Devolve " + n + "% do dano corpo a corpo";
                case StatId.NoFallDamage: return "Sem dano de queda";
                case StatId.GatherPercent: return Signed(v) + "% de coleta de recursos";
                case StatId.ElectricBullets: return "O choque salta para até " + n + (Mathf.Approximately(v, 1f) ? " alvo" : " alvos") + " e deixa lento";
                case StatId.FireBullets: return "Incendeia: " + n + " de dano por segundo durante 4 s";
                default: return effect.stat + " " + Signed(v);
            }
        }

        public static string Tooltip(ItemDefinition definition, ItemStack stack, TooltipContext context)
        {
            StringBuilder sb = builder;
            sb.Clear();
            if (definition == null)
            {
                sb.Append("<b>Item desconhecido</b>");
                return sb.ToString();
            }
            Color rarityColor = ItemRules.RarityColor(definition.rarity);
            sb.Append("<size=25><b><color=").Append(InventoryUi.Hex(rarityColor)).Append('>').Append(definition.displayName).Append("</color></b></size>\n");
            sb.Append("<color=").Append(dimHex).Append('>').Append(ItemRules.RarityName(definition.rarity)).Append(" · ").Append(Subtitle(definition));
            sb.Append(" · ").Append(Size(Mathf.Max(1, definition.width), Mathf.Max(1, definition.height))).Append("</color>\n");
            if (!string.IsNullOrEmpty(definition.description))
            {
                sb.Append("<size=6>\n</size><color=").Append(dimHex).Append("><i>").Append(definition.description).Append("</i></color>\n");
            }
            sb.Append("<size=8>\n</size>");
            AppendStats(sb, definition, stack, context);
            if (definition.maxStack > 1 && !stack.isEmpty) Line(sb, "Quantidade", stack.amount + " / " + definition.maxStack);
            if (definition.price > 0) Line(sb, "Valor", "<color=" + coinHex + ">" + InventoryUi.Coins(definition.price) + "</color>");
            AppendHints(sb, definition, context);
            return sb.ToString().TrimEnd('\n');
        }

        public static string Stats(ItemDefinition definition)
        {
            StringBuilder sb = builder;
            sb.Clear();
            if (definition != null) AppendStats(sb, definition, ItemStack.empty, TooltipContext.Shop);
            return sb.ToString().TrimEnd('\n');
        }

        static string Subtitle(ItemDefinition definition)
        {
            if (definition.weapon != null && definition.weapon.origin != WeaponOrigin.None) return WeaponOriginName(definition.weapon.origin) + " · " + WeaponClassName(definition.weapon.weaponClass);
            if (definition.weapon != null) return WeaponClassName(definition.weapon.weaponClass);
            if (definition.isClothing) return ClothingSlotName(definition.clothingSlot);
            return CategoryName(definition.category);
        }

        static void Line(StringBuilder sb, string label, string value)
        {
            sb.Append("<color=").Append(dimHex).Append('>').Append(label).Append("</color><pos=46%>").Append(value).Append('\n');
        }

        static void Bullet(StringBuilder sb, string text, string hex)
        {
            sb.Append("<color=").Append(hex).Append(">• ").Append(text).Append("</color>\n");
        }

        static void AppendStats(StringBuilder sb, ItemDefinition definition, ItemStack stack, TooltipContext context)
        {
            WeaponDefinition weapon = definition.weapon;
            if (weapon != null)
            {
                if (weapon.isEnergy) AppendEnergy(sb, weapon);
                else if (weapon.isGun) AppendGun(sb, weapon, stack);
                else if (weapon.weaponClass == WeaponClass.Throwable) AppendThrowable(sb, weapon);
                else AppendMelee(sb, weapon);
            }
            else if (definition.category == ItemCategory.Explosive)
            {
                Line(sb, "Uso", AirstrikeRadio.Holds(definition) ? "Mire no chão e clique" : "Arremesse com o botão esquerdo");
            }
            if (definition.isClothing) AppendClothing(sb, definition);
            if (definition.isConsumable || definition.food != 0f || definition.water != 0f || definition.health != 0f || definition.stamina != 0f) AppendConsumable(sb, definition);
            if (definition.effects != null && definition.effects.Length > 0)
            {
                string hex = definition.category == ItemCategory.Relic ? relicHex : goodHex;
                foreach (ModEffect effect in definition.effects) Bullet(sb, Effect(effect), hex);
            }
            switch (definition.category)
            {
                case ItemCategory.Ammo:
                    string users = WeaponsUsing(definition);
                    if (users.Length > 0) Line(sb, "Usada em", users);
                    if (context != TooltipContext.Shop) Line(sb, "Você tem", InventoryBridge.LocalCount(definition).ToString());
                    break;
                case ItemCategory.Material:
                    string recipes = RecipesUsing(definition);
                    if (recipes.Length > 0) Line(sb, "Usado em", recipes);
                    break;
                case ItemCategory.Placeable:
                    Line(sb, "Uso", "Segure na mão e clique para posicionar");
                    break;
                case ItemCategory.Currency:
                    Line(sb, "Uso", "Compre itens no comerciante");
                    break;
                case ItemCategory.Mod:
                    Line(sb, "Equipar", "Em um dos 3 espaços de melhoria");
                    break;
                case ItemCategory.Relic:
                    sb.Append("<color=").Append(relicHex).Append("><b>Revela sua posição no mapa de todos a cada 2 minutos!</b></color>\n");
                    break;
            }
        }

        static void AppendGun(StringBuilder sb, WeaponDefinition weapon, ItemStack stack)
        {
            string damage = InventoryUi.Number(weapon.damage);
            if (weapon.pellets > 1) damage += " × " + weapon.pellets + " projéteis";
            Line(sb, "Dano", "<b>" + damage + "</b>");
            string rate = weapon.fireMode == FireMode.Auto || weapon.fireMode == FireMode.Burst ? InventoryUi.Number(weapon.fireRate) + " tiros/s" : "até " + InventoryUi.Number(weapon.fireRate) + " tiros/s";
            Line(sb, "Disparo", FireModeName(weapon.fireMode) + " · " + rate);
            string magazine = weapon.magazineSize.ToString();
            if (!stack.isEmpty) magazine = "<b>" + stack.data + "</b> / " + weapon.magazineSize + " no pente";
            Line(sb, "Pente", magazine);
            if (weapon.ammoItem != null) Line(sb, "Munição", weapon.ammoItem.displayName + " <color=" + dimHex + ">(você tem " + InventoryBridge.LocalCount(weapon.ammoItem) + ")</color>");
            Line(sb, "Recarga", InventoryUi.Number(weapon.reloadTime) + " s");
            Line(sb, "Alcance", InventoryUi.Number(weapon.range) + " m");
            if (weapon.headshotMultiplier > 1f) Line(sb, "Na cabeça", "×" + InventoryUi.Number(weapon.headshotMultiplier));
            if (weapon.structureDamage > 0f) Line(sb, "Em construções", InventoryUi.Number(weapon.structureDamage * 100f) + "%");
            if (weapon.scoped) Line(sb, "Mira", "Luneta");
            if (weapon.hitscan) Line(sb, "Projétil", "Instantâneo, sempre reto");
        }

        static void AppendEnergy(StringBuilder sb, WeaponDefinition weapon)
        {
            Line(sb, "Dano", "<b>" + InventoryUi.Number(weapon.damage) + "</b>");
            Line(sb, "Carga 1", "<b>" + InventoryUi.Number(weapon.damage * weapon.chargeDamage.x) + "</b> (segure " + InventoryUi.Number(weapon.chargeTimes.x) + " s)");
            Line(sb, "Carga máxima", "<b>" + InventoryUi.Number(weapon.damage * weapon.chargeDamage.y) + "</b> (segure " + InventoryUi.Number(weapon.chargeTimes.y) + " s), atravessa alvos");
            Line(sb, "Disparo", "até " + InventoryUi.Number(weapon.fireRate) + " tiros/s, esquenta");
            Line(sb, "Munição", "Infinita");
            Line(sb, "Alcance", InventoryUi.Number(weapon.range) + " m");
            if (weapon.headshotMultiplier > 1f) Line(sb, "Na cabeça", "×" + InventoryUi.Number(weapon.headshotMultiplier));
            if (weapon.structureDamage > 0f) Line(sb, "Em construções", InventoryUi.Number(weapon.structureDamage * 100f) + "%");
        }

        static void AppendMelee(StringBuilder sb, WeaponDefinition weapon)
        {
            Line(sb, "Dano", "<b>" + InventoryUi.Number(weapon.meleeDamage) + "</b>");
            Line(sb, "Golpes", InventoryUi.Number(weapon.meleeRate) + " por segundo");
            Line(sb, "Alcance", InventoryUi.Number(weapon.meleeRange) + " m");
            if (weapon.gatherWood > 0f) Line(sb, "Madeira", "×" + InventoryUi.Number(weapon.gatherWood));
            if (weapon.gatherStone > 0f) Line(sb, "Pedra", "×" + InventoryUi.Number(weapon.gatherStone));
            if (weapon.gatherMetal > 0f) Line(sb, "Metal", "×" + InventoryUi.Number(weapon.gatherMetal));
            for (BuildTier tier = BuildTier.Wood; tier <= BuildTier.Metal; tier++)
            {
                float hit = BuildingSystem.ToolDamage(tier, weapon);
                if (hit > 0f) Line(sb, "Construções de " + BuildText.TierName(tier).ToLowerInvariant(), InventoryUi.Number(hit) + " por golpe");
            }
            if (weapon.repairsStructures) Bullet(sb, "Repara construções (gasta material)", infoHex);
        }

        static void AppendThrowable(StringBuilder sb, WeaponDefinition weapon)
        {
            if (weapon.explosionDamage > 0f) Line(sb, "Dano da explosão", "<b>" + InventoryUi.Number(weapon.explosionDamage) + "</b>");
            if (weapon.explosionRadius > 0f) Line(sb, "Raio", InventoryUi.Number(weapon.explosionRadius) + " m");
            if (weapon.explosionStructureDamage > 0f) Line(sb, "Em construções", InventoryUi.Number(weapon.explosionStructureDamage));
            if (weapon.fuseTime > 0f) Line(sb, "Pavio", InventoryUi.Number(weapon.fuseTime) + " s");
        }

        static void AppendClothing(StringBuilder sb, ItemDefinition definition)
        {
            Line(sb, "Vestir em", ClothingSlotName(definition.clothingSlot));
            if (definition.armor > 0f) Line(sb, "Proteção", "<b>" + InventoryUi.Number(definition.armor) + "%</b>");
            if (definition.hasStorage) Line(sb, "Espaço", "<b>" + Size(definition.storageWidth, definition.storageHeight) + "</b> <color=" + dimHex + ">(" + definition.storageWidth * definition.storageHeight + " casas)</color>");
        }

        static void AppendConsumable(StringBuilder sb, ItemDefinition definition)
        {
            Vital(sb, "Comida", definition.food);
            Vital(sb, "Água", definition.water);
            Vital(sb, "Vida", definition.health);
            Vital(sb, "Estamina", definition.stamina);
            if (definition.isConsumable && definition.useTime > 0f) Line(sb, "Tempo de uso", InventoryUi.Number(definition.useTime) + " s");
        }

        static void Vital(StringBuilder sb, string label, float value)
        {
            if (Mathf.Approximately(value, 0f)) return;
            Line(sb, label, "<color=" + (value > 0f ? goodHex : badHex) + "><b>" + Signed(value) + "</b></color>");
        }

        static void AppendHints(StringBuilder sb, ItemDefinition definition, TooltipContext context)
        {
            string hint = null;
            switch (context)
            {
                case TooltipContext.Inventory:
                    if (definition.isConsumable) hint = "Duplo clique: usar · Ctrl+clique: largar · 3–9: atalho";
                    else if (InventoryRules.IsEquippable(definition)) hint = "Duplo clique: equipar · Ctrl+clique: largar";
                    else hint = "Arraste para mover · Ctrl+clique: largar";
                    break;
                case TooltipContext.Equipped:
                    hint = "Duplo clique: tirar · Ctrl+clique: largar";
                    break;
                case TooltipContext.Container:
                case TooltipContext.Ground:
                    hint = "Duplo clique ou Shift+clique: pegar";
                    break;
            }
            if (hint == null) return;
            sb.Append("<size=6>\n</size><size=14><color=").Append(accentHex).Append('>').Append(hint).Append("</color></size>\n");
        }

        static string WeaponsUsing(ItemDefinition ammo)
        {
            ItemDatabase items = Game.items;
            if (items == null || items.items == null) return "";
            StringBuilder list = listBuilder;
            list.Clear();
            int shown = 0;
            int extra = 0;
            for (int i = 1; i < items.items.Length; i++)
            {
                ItemDefinition candidate = items.items[i];
                if (candidate == null || candidate.weapon == null || candidate.weapon.ammoItem != ammo) continue;
                if (shown >= 4)
                {
                    extra++;
                    continue;
                }
                if (shown > 0) list.Append(", ");
                list.Append(candidate.displayName);
                shown++;
            }
            if (extra > 0) list.Append(" e mais ").Append(extra);
            return list.ToString();
        }

        static string RecipesUsing(ItemDefinition material)
        {
            CraftingDatabase crafting = Game.data != null ? Game.data.crafting : null;
            if (crafting == null || crafting.recipes == null) return "";
            StringBuilder list = listBuilder;
            list.Clear();
            int shown = 0;
            int extra = 0;
            foreach (var recipe in crafting.recipes)
            {
                if (InventoryBridge.Missing(recipe) || recipe.result == null || recipe.ingredients == null) continue;
                bool uses = false;
                foreach (var ingredient in recipe.ingredients)
                {
                    if (!InventoryBridge.Missing(ingredient) && ingredient.item == material) uses = true;
                }
                if (!uses) continue;
                if (shown >= 4)
                {
                    extra++;
                    continue;
                }
                if (shown > 0) list.Append(", ");
                list.Append(recipe.result.displayName);
                shown++;
            }
            if (extra > 0) list.Append(" e mais ").Append(extra);
            return list.ToString();
        }
    }
}
