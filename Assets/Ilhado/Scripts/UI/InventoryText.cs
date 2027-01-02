using System.Collections.Generic;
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
    public static partial class InventoryText
    {
        static readonly StringBuilder builder = new StringBuilder(1024);
        static readonly StringBuilder listBuilder = new StringBuilder(256);
        static readonly List<ModEffect> effectBuffer = new List<ModEffect>();
        static readonly List<ModEffect> nextBuffer = new List<ModEffect>();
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
                case ItemCategory.Attachment: return "Acessório de arma";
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

        public static string WeaponName(WeaponDefinition weapon)
        {
            if (weapon.isMagic) return "Arma mágica";
            if (weapon.magic == MagicKind.Shard) return "Arcabuz";
            if (weapon.magic == MagicKind.Quarrel) return "Besta de cerco";
            switch (weapon.action)
            {
                case WeaponAction.Beam:
                case WeaponAction.Charge: return "Energia";
                case WeaponAction.Stream: return "Incendiária";
                case WeaponAction.Rocket: return "Lança-foguetes";
                default: return WeaponClassName(weapon.weaponClass);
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
                case WeaponClass.Magic: return "Arma mágica";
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

        static bool relicSteadies => Game.localPlayer != null && Game.localPlayer.stats != null && Game.localPlayer.stats.steadyMagnet;

        public static string Effect(ModEffect effect, bool steadyMagnet = false)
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
                case StatId.MagneticStrength: return "Balas fazem curva até o alvo (força " + n + ")" + (steadyMagnet ? ", sem perder dano" : relicSteadies ? ", sem perder dano graças à sua relíquia" : ", com −" + InventoryUi.Number((1f - WeaponController.MagneticDamage(v)) * 100f) + "% de dano");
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
                case StatId.JellyFloat: return "Flutuar: segure " + GameInput.KeyLabel(GameButton.Jump) + " no ar. Tiros e golpes dados no ar soltam faísca em até 3 inimigos";
                case StatId.HungerReductionPercent: return "−" + n + "% de fome";
                case StatId.ThirstReductionPercent: return "−" + n + "% de sede";
                case StatId.MagicDamagePercent: return Signed(v) + "% de dano mágico";
                case StatId.MagicEnergyPercent: return Signed(v) + "% de energia mágica";
                case StatId.MagicRegenPercent: return Signed(v) + "% de recuperação de magia";
                case StatId.StaminaPercent: return Signed(v) + "% de estamina";
                case StatId.CoinLuckPercent: return Signed(v) + "% de moedas dos inimigos";
                case StatId.LootLuckPercent: return Signed(v) + "% de sorte no saque";
                case StatId.XRayRange: return "Vê inimigos através das paredes até " + n + " m";
                case StatId.ThornsPercent: return "Devolve " + n + "% do dano corpo a corpo";
                case StatId.NoFallDamage: return "Sem dano de queda";
                case StatId.GatherPercent: return Signed(v) + "% de coleta de recursos";
                case StatId.ElectricBullets: return "O choque salta para até " + n + (Mathf.Approximately(v, 1f) ? " alvo" : " alvos") + " e deixa lento";
                case StatId.GeodeBurst: return "Crava um cristal por acerto; o 5º estoura todos com " + n + "% do dano somado, em 4 m";
                case StatId.FireBullets: return "Incendeia: " + n + " de dano por segundo durante 4 s";
                case StatId.EchoShot: return "Cada tiro ou golpe se repete 0,4 s depois com " + n + "% do dano";
                case StatId.GhostCannon: return "A cada " + WeaponController.cannonEvery + " acertos, um canhão fantasma dispara no alvo (" + n + " de dano ou mais)";
                case StatId.HollowGuard: return "Escudo de " + n + " que volta após " + InventoryUi.Number(PlayerVitals.hollowDelay) + " s sem levar dano";
                case StatId.BellToll: return "A cada " + InventoryUi.Number(BellToll.rest) + " s, seu próximo acerto dobra um sino: onda de " + InventoryUi.Number(BellToll.reach) + " m que empurra e causa " + n + " de dano";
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
            sb.Append("<size=25><b><color=").Append(InventoryUi.Hex(rarityColor)).Append('>').Append(definition.displayName);
            int level = ItemLevels.Level(definition, stack);
            if (level > 1) sb.Append(" · Nível ").Append(level);
            sb.Append("</color></b></size>\n");
            sb.Append("<color=").Append(dimHex).Append('>').Append(ItemRules.RarityName(definition.rarity)).Append(" · ").Append(Subtitle(definition));
            sb.Append(" · ").Append(Size(Mathf.Max(1, definition.width), Mathf.Max(1, definition.height))).Append("</color>\n");
            if (!string.IsNullOrEmpty(definition.description) && (level <= 1 || !HasDigit(definition.description)))
            {
                sb.Append("<size=6>\n</size><color=").Append(dimHex).Append("><i>").Append(definition.description).Append("</i></color>\n");
            }
            sb.Append("<size=8>\n</size>");
            AppendStats(sb, definition, stack, context);
            if (definition.maxStack > 1 && !stack.isEmpty) Line(sb, "Quantidade", stack.amount + " / " + definition.maxStack);
            if (definition.price > 0) Line(sb, "Valor", "<color=" + coinHex + ">" + InventoryUi.Coins((stack.isEmpty ? definition.price : Mathf.CeilToInt(definition.price * GasMask.Worth(definition, stack) * FuelCan.Worth(definition, stack) * OverCrystal.Worth(definition, stack))) * ItemLevels.Copies(definition, stack) + Attachments.ValueOf(definition, stack.extra)) + "</color>");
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
            if (definition.weapon != null && definition.weapon.origin != WeaponOrigin.None) return WeaponOriginName(definition.weapon.origin) + " · " + WeaponName(definition.weapon);
            if (definition.weapon != null) return WeaponName(definition.weapon);
            if (definition.isClothing) return ClothingSlotName(definition.clothingSlot);
            return CategoryName(definition.category);
        }

        static void Line(StringBuilder sb, string label, string value)
        {
            sb.Append("<color=").Append(dimHex).Append('>').Append(label).Append("</color><indent=46%>").Append(value).Append("</indent>\n");
        }

        static string ShortAmmo(string name) => name.StartsWith("Munição ") ? name.Substring(8) : name;

        static void Bullet(StringBuilder sb, string text, string hex)
        {
            sb.Append("<color=").Append(hex).Append(">• ").Append(text).Append("</color>\n");
        }

        static bool HasDigit(string text)
        {
            foreach (char character in text)
            {
                if (char.IsDigit(character)) return true;
            }
            return false;
        }

        static void AppendLevel(StringBuilder sb, ItemDefinition definition, ItemStack stack)
        {
            int highest = ItemLevels.MaxLevel(definition);
            if (highest <= 1) return;
            int level = ItemLevels.Level(definition, stack);
            Line(sb, "Nível", level >= highest ? level + " (máximo)" : level + " de " + highest);
            if (level >= highest) return;
            sb.Append("<size=6>\n</size><color=").Append(accentHex).Append(">Junte com outra igual do mesmo nível:</color>\n");
            ItemLevels.Collect(definition, level, effectBuffer);
            ItemLevels.Collect(definition, level + 1, nextBuffer);
            for (int i = 0; i < nextBuffer.Count; i++)
            {
                if (i < effectBuffer.Count && Mathf.Approximately(effectBuffer[i].value, nextBuffer[i].value)) continue;
                Bullet(sb, Effect(nextBuffer[i]), dimHex);
            }
        }

        static void AppendStats(StringBuilder sb, ItemDefinition definition, ItemStack stack, TooltipContext context)
        {
            WeaponDefinition weapon = definition.weapon;
            if (weapon != null)
            {
                if (weapon.isMagic) AppendMagic(sb, weapon);
                else if (weapon.isEnergy) AppendEnergy(sb, weapon);
                else if (weapon.isGun)
                {
                    AppendGun(sb, WeaponFit.Of(definition, stack.extra), stack);
                    AppendAttachments(sb, definition, stack);
                }
                else if (weapon.weaponClass == WeaponClass.Throwable) AppendThrowable(sb, weapon);
                else if (MeleeArts.Of(definition) != null) AppendArt(sb, weapon, MeleeArts.Of(definition));
                else
                {
                    AppendMelee(sb, weapon);
                    if (Obsidian.IsDagger(definition))
                    {
                        Line(sb, "Corte", InventoryUi.Number(Obsidian.bleedDps * Obsidian.bleedSeconds) + " de sangramento em " + InventoryUi.Number(Obsidian.bleedSeconds) + " s");
                        Line(sb, "Fio", stack.isEmpty ? "100%" : Obsidian.IsBlunt(stack) ? "Lascado: menos da metade do dano" : Mathf.CeilToInt(Obsidian.Left01(stack) * 100f) + "%");
                        Bullet(sb, "Aperte R com a adaga na mão para afiar. Cada obsidiana devolve metade do fio", infoHex);
                    }
                }
            }
            else if (definition.category == ItemCategory.Explosive)
            {
                Line(sb, "Uso", SupplyFlare.Holds(definition) ? "Fique a céu aberto e clique" : MoleAim.Holds(definition) ? "Mire dentro da caverna e clique" : AirstrikeRadio.Holds(definition) ? "Mire no chão e clique" : "Arremesse com o botão esquerdo");
            }
            if (FishingRod.Holds(definition))
            {
                Line(sb, "Uso", "Na mão, olhando para a água");
                Line(sb, "Fisgar", "Clique quando a boia afundar");
                Line(sb, "Puxar", "Segure e solte para ficar na zona verde. Se ele correr, solte");
            }
            if (GasMask.Is(definition)) Line(sb, "Vida", stack.isEmpty ? GasMask.Clock(GasMask.life) : "<color=" + InventoryUi.Hex(GasMask.Tone(GasMask.Left01(stack))) + ">" + GasMask.Clock(GasMask.Left(stack)) + "</color> de " + GasMask.Clock(GasMask.life));
            if (Meals.Shares(definition) && !stack.isEmpty) Line(sb, "Sobram", "<b>" + Meals.Left(definition, stack) + "</b> de " + definition.portions + " porções");
            if (FarmRules.IsCan(definition))
            {
                Line(sb, "Água", FarmRules.CanLeft(stack) + " de " + FarmRules.canUses + " regadas");
                Line(sb, "Encher", "Na água, no poço ou na neve");
            }
            CropPlant sown = FarmRules.SeedOf(definition);
            if (sown != null)
            {
                float minutes = sown.days * (Game.world != null ? Game.world.cycleLength : 1800f) / 60f;
                Line(sb, "Cresce em", "uns " + Mathf.RoundToInt(minutes) + " min, se regada");
                Line(sb, "Rende", sown.yield.x + " a " + sown.yield.y + " por quadrado" + (sown.regrows ? ", várias vezes" : string.Empty));
            }
            if (FuelCan.Is(definition))
            {
                Line(sb, "Gasolina", stack.isEmpty ? Mathf.RoundToInt(FuelCan.Capacity(definition)) + " L" : "<color=" + InventoryUi.Hex(FuelCan.Tone(FuelCan.Left01(definition, stack))) + "><b>" + FuelCan.Whole(FuelCan.Left(definition, stack)) + "</b></color> de " + Mathf.RoundToInt(FuelCan.Capacity(definition)) + " L");
                Line(sb, "Encher", "De graça, na bomba de um posto");
                Line(sb, "Uso", "Na mão, em um veículo ou gerador");
            }
            if (definition.isClothing) AppendClothing(sb, definition);
            if (definition.isConsumable || definition.food != 0f || definition.water != 0f || definition.health != 0f || definition.stamina != 0f) AppendConsumable(sb, definition);
            if (definition.effects != null && definition.effects.Length > 0)
            {
                string hex = definition.category == ItemCategory.Relic ? relicHex : goodHex;
                ItemLevels.Collect(definition, ItemLevels.Level(definition, stack), effectBuffer);
                foreach (ModEffect effect in effectBuffer) Bullet(sb, Effect(effect, definition.category == ItemCategory.Relic), definition.isClothing ? effect.value < 0f ? badHex : goodHex : hex);
                if (definition.isUpgrade && HelpsMelee(definition)) Bullet(sb, "Também vale nos golpes corpo a corpo", infoHex);
            }
            if (definition.isClothing) AppendSet(sb, definition);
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
                case ItemCategory.Attachment:
                    AppendAttachment(sb, definition);
                    if (OverCrystal.Is(definition)) AppendCrystal(sb, stack);
                    break;
                case ItemCategory.Currency:
                    Line(sb, "Uso", "Compre itens no comerciante");
                    break;
                case ItemCategory.Mod:
                    Line(sb, "Equipar", "Em um espaço Mod");
                    AppendLevel(sb, definition, stack);
                    break;
                case ItemCategory.Relic:
                    Line(sb, "Equipar", "No espaço de relíquia");
                    string merged = RecipesUsing(definition);
                    if (merged.Length > 0) Line(sb, "Junte todas", "Na bancada, com as outras do mapa: " + merged);
                    break;
            }
        }

        static void AppendAttachments(StringBuilder sb, ItemDefinition gun, ItemStack stack)
        {
            if (stack.isEmpty || stack.extra == 0) return;
            for (int i = 0; i < Attachments.slotCount; i++)
            {
                AttachmentInfo info = Attachments.Installed(gun, stack.extra, (AttachSlot)i);
                ItemDefinition part = info != null && Game.items != null ? Game.items.Find(info.id) : null;
                if (part != null) Bullet(sb, part.displayName + (OverCrystal.Is(part) ? " (" + CrystalState(OverCrystal.WearOf(stack.extra)) + ")" : string.Empty), goodHex);
            }
        }

        static void AppendAttachment(StringBuilder sb, ItemDefinition definition)
        {
            AttachmentInfo info = Attachments.Find(definition);
            if (info == null) return;
            Bullet(sb, info.effect, goodHex);
            Line(sb, "Encaixa em", GunsTaking(info));
            Line(sb, "Uso", "Monte na bancada de armas");
            if (info.slot == AttachSlot.Under && info.code == Attachments.launcher) Line(sb, "Disparo", GameInput.KeyLabel(GameButton.Launcher));
        }

        static string GunsTaking(AttachmentInfo info)
        {
            if (info.slot == AttachSlot.Under && info.code == Attachments.launcher) return "Todas as armas de fogo";
            StringBuilder list = listBuilder;
            list.Clear();
            int total = 0;
            foreach (string id in WeaponMounts.ids)
            {
                ItemDefinition gun = Game.items != null ? Game.items.Find(id) : null;
                if (gun == null || !Attachments.Fits(gun, info)) continue;
                total++;
                if (total > 4) continue;
                if (total > 1) list.Append(", ");
                list.Append(gun.displayName);
            }
            if (total > 4) list.Append(" e mais ").Append(total - 4);
            return list.ToString();
        }

        static void AppendHeavy(StringBuilder sb, WeaponDefinition weapon, ItemStack stack)
        {
            string held = stack.isEmpty ? weapon.magazineSize.ToString() : "<b>" + stack.data + "</b> / " + weapon.magazineSize;
            switch (weapon.action)
            {
                case WeaponAction.Beam:
                    Line(sb, "Dano", "<b>" + InventoryUi.Number(weapon.damage * weapon.fireRate) + "</b> por segundo, atravessa todos");
                    Line(sb, "Disparo", "Feixe contínuo");
                    Line(sb, "Cargas", held);
                    Line(sb, "Gasto", InventoryUi.Number(weapon.fireRate) + " por segundo");
                    Line(sb, "Recarga", "Nunca");
                    break;
                case WeaponAction.Stream:
                    Line(sb, "Dano", "<b>" + InventoryUi.Number(weapon.damage * weapon.fireRate) + "</b> por segundo, mais " + InventoryUi.Number(weapon.burnDps) + " da queimadura");
                    Line(sb, "Disparo", "Jato de fogo contínuo");
                    Line(sb, "Tanque", held);
                    break;
                case WeaponAction.Rocket:
                    Line(sb, "Dano da explosão", "<b>" + InventoryUi.Number(weapon.explosionDamage) + "</b>");
                    Line(sb, "Raio", InventoryUi.Number(weapon.explosionRadius) + " m");
                    Line(sb, "Em construções", InventoryUi.Number(weapon.explosionStructureDamage) + " por foguete");
                    Line(sb, "Foguetes", held);
                    break;
                case WeaponAction.Charge:
                    Line(sb, "Dano", "<b>" + InventoryUi.Number(weapon.damage) + "</b>, atravessa todos");
                    Line(sb, "Disparo", "Segure " + InventoryUi.Number(weapon.spinTime) + " s e solte");
                    Line(sb, "Carregador", held);
                    break;
            }
            if (weapon.ammoItem != null)
            {
                Line(sb, "Munição", weapon.ammoItem.displayName + " <color=" + dimHex + "><nobr>(você tem " + InventoryBridge.LocalCount(weapon.ammoItem) + ")</nobr></color>");
                Line(sb, "Recarga", ReloadText(weapon));
            }
            Line(sb, "Alcance", InventoryUi.Number(Mathf.Round(weapon.range)) + " m");
            if (weapon.action == WeaponAction.Charge && weapon.headshotMultiplier > 1f) Line(sb, "Na cabeça", "×" + InventoryUi.Number(weapon.headshotMultiplier));
            if (weapon.action != WeaponAction.Rocket && weapon.structureDamage > 0f) Line(sb, "Em construções", InventoryUi.Number(weapon.structureDamage * 100f) + "%");
            if (weapon.ignoresMods) Bullet(sb, "Melhorias não mudam nada nesta arma", infoHex);
        }

        static void AppendMagic(StringBuilder sb, WeaponDefinition weapon)
        {
            PlayerStats worn = Game.localPlayer != null ? Game.localPlayer.stats : null;
            int casts = MagicRules.CastsIn(weapon, 1f, worn);
            string whole = InventoryUi.Number(Mathf.Round(10f / (weapon.energyRate * MagicRules.Pace(worn))) * 0.1f) + " s";
            switch (weapon.magic)
            {
                case MagicKind.Lume:
                    Line(sb, "Dano", "<b>" + InventoryUi.Number(weapon.damage) + "</b> por lume, ou <b>" + InventoryUi.Number(weapon.damage * weapon.chargeDamage.x) + " × 3</b> segurando");
                    Line(sb, "Disparo", "Toque para um, segure para juntar até três");
                    Line(sb, "Voo", "Curva atrás do que está na mira");
                    break;
                case MagicKind.Fall:
                    Line(sb, "Dano", "<b>" + InventoryUi.Number(weapon.damage) + "</b> no meio do círculo");
                    Line(sb, "Raio", InventoryUi.Number(weapon.explosionRadius) + " m");
                    Line(sb, "Disparo", "Segure para marcar o chão e solte. Cai em " + InventoryUi.Number(MagicRules.fallSeconds) + " s");
                    break;
                case MagicKind.Void:
                    Line(sb, "Dano", "<b>" + InventoryUi.Number(weapon.damage) + "</b> quando se fecha");
                    Line(sb, "Puxa", "A até " + InventoryUi.Number(MagicRules.voidReach) + " m, por " + InventoryUi.Number(MagicRules.voidSeconds) + " s");
                    Line(sb, "Raio", InventoryUi.Number(weapon.explosionRadius) + " m");
                    Line(sb, "Disparo", "Segure e solte. Toque de novo para abrir no ar");
                    break;
            }
            Line(sb, "Energia", casts + " usos, cheia de novo em " + whole);
            Line(sb, "Munição", "Nenhuma, enche sozinha");
            Line(sb, "Alcance", InventoryUi.Number(Mathf.Round(weapon.range)) + " m");
            if (weapon.magic == MagicKind.Lume && weapon.headshotMultiplier > 1f) Line(sb, "Na cabeça", "×" + InventoryUi.Number(weapon.headshotMultiplier));
            Bullet(sb, "Não machuca construções", infoHex);
            Bullet(sb, "Não serve em sentinela", infoHex);
        }

        static string ReloadText(WeaponDefinition weapon)
        {
            string time = InventoryUi.Number(weapon.reloadTime) + " s";
            return weapon.magazineSize > 1 && ReloadPace.Singles(weapon) ? time + " <color=" + dimHex + "><nobr>(" + (weapon.reloadStyle is ReloadStyle.Rockets or ReloadStyle.Pour ? "um" : "uma") + " por vez)</nobr></color>" : time;
        }

        static void AppendGun(StringBuilder sb, WeaponDefinition weapon, ItemStack stack)
        {
            if (weapon.isHeavy && weapon.action != WeaponAction.Spin)
            {
                AppendHeavy(sb, weapon, stack);
                return;
            }
            string damage = InventoryUi.Number(weapon.damage);
            if (weapon.pellets > 1) damage += " × " + weapon.pellets + " projéteis";
            Line(sb, "Dano", "<b>" + damage + "</b>");
            if (weapon.magic == MagicKind.Quarrel) Line(sb, "Estouro de luz", "<b>" + InventoryUi.Number(weapon.explosionDamage) + "</b> em " + InventoryUi.Number(weapon.explosionRadius) + " m, um instante depois de cravar");
            if (weapon.rebounds > 0) Line(sb, "Quique", weapon.rebounds == 1 ? "Uma vez em pedra e parede" : weapon.rebounds + " vezes em pedra e parede");
            string rate = weapon.fireMode == FireMode.Auto || weapon.fireMode == FireMode.Burst ? InventoryUi.Number(weapon.fireRate) + " tiros/s" : "até " + InventoryUi.Number(weapon.fireRate) + " tiros/s";
            Line(sb, "Disparo", FireModeName(weapon.fireMode) + " · " + rate);
            string magazine = weapon.magazineSize.ToString();
            if (!stack.isEmpty) magazine = "<b>" + stack.data + "</b> / " + weapon.magazineSize + " no pente";
            Line(sb, "Pente", magazine);
            if (weapon.ammoItem != null) Line(sb, "Munição", ShortAmmo(weapon.ammoItem.displayName) + " <color=" + dimHex + "><nobr>(você tem " + InventoryBridge.LocalCount(weapon.ammoItem) + ")</nobr></color>");
            Line(sb, "Recarga", ReloadText(weapon));
            Line(sb, "Alcance", InventoryUi.Number(Mathf.Round(weapon.range)) + " m");
            if (weapon.headshotMultiplier > 1f) Line(sb, "Na cabeça", "×" + InventoryUi.Number(weapon.headshotMultiplier));
            if (weapon.structureDamage > 0f) Line(sb, "Em construções", InventoryUi.Number(weapon.structureDamage * 100f) + "%");
            if (weapon.scoped) Line(sb, "Mira", "Luneta de 2x a 8x");
            if (weapon.hitscan) Line(sb, "Projétil", "Instantâneo, sempre reto");
        }

        static void AppendEnergy(StringBuilder sb, WeaponDefinition weapon)
        {
            Line(sb, "Dano", "<b>" + InventoryUi.Number(weapon.damage) + "</b>");
            Line(sb, "Carga 1", "<b>" + InventoryUi.Number(weapon.damage * weapon.chargeDamage.x) + "</b> (segure " + InventoryUi.Number(weapon.chargeTimes.x) + " s)");
            Line(sb, "Carga máxima", "<b>" + InventoryUi.Number(weapon.damage * weapon.chargeDamage.y) + "</b> (segure " + InventoryUi.Number(weapon.chargeTimes.y) + " s), atravessa alvos");
            Line(sb, "Disparo", "até " + InventoryUi.Number(weapon.fireRate) + " tiros/s, esquenta");
            Line(sb, "Munição", "Infinita");
            Line(sb, "Alcance", InventoryUi.Number(Mathf.Round(weapon.range)) + " m");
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
            if (weapon.repairsStructures) Bullet(sb, "Segure " + GameInput.AimLabel() + " numa peça de metal para subir o nível dela (até o 3)", infoHex);
        }

        static void AppendArt(StringBuilder sb, WeaponDefinition weapon, MeleeArt art)
        {
            Line(sb, "Dano", "<b>" + InventoryUi.Number(weapon.meleeDamage) + "</b> por golpe");
            Line(sb, "Alcance", InventoryUi.Number(art.combo[0].range) + " m");
            Line(sb, "Combo", art.combo.Length + " golpes");
            Line(sb, "Segurar o ataque", art.heavy.title + " (até <b>" + InventoryUi.Number(Mathf.Round(weapon.meleeDamage * art.heavy.damage * art.heavy.hits)) + "</b>)");
            Line(sb, "Correndo", art.sprint.title);
            Line(sb, "No ar", art.air.title);
            Line(sb, "Guarda (" + GameInput.AimLabel() + ")", "Segura " + InventoryUi.Number(art.block * 100f) + "% das pancadas" + (art.deflects ? " e devolve balas" : art.shotBlock > 0f ? " e " + InventoryUi.Number(art.shotBlock * 100f) + "% das balas" : string.Empty));
            Bullet(sb, "Levante a guarda na hora da pancada para aparar: o inimigo fica tonto e seu próximo golpe dói mais", infoHex);
            if (art.hint != null) Bullet(sb, art.hint, goodHex);
        }

        static bool HelpsMelee(ItemDefinition definition)
        {
            foreach (ModEffect effect in definition.effects)
            {
                if (MeleeArts.Rewards(effect.stat)) return true;
            }
            return false;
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
            if (definition.hasStorage) Line(sb, "Espaço", "<b>" + Size(definition.storageWidth, definition.storageHeight) + "</b> <color=" + dimHex + ">(" + definition.storageCells + " casas)</color>");
            if (definition.hasParachute) Bullet(sb, "Caindo de muito alto, aperte " + GameInput.KeyLabel(GameButton.Jump) + " para abrir o paraquedas", infoHex);
        }

        static void AppendConsumable(StringBuilder sb, ItemDefinition definition)
        {
            Vital(sb, "Comida", definition.food);
            Vital(sb, "Água", definition.water);
            Vital(sb, "Vida", definition.health);
            Vital(sb, "Vida temporária", definition.temporaryHealth);
            Vital(sb, "Estamina", definition.stamina);
            if (definition.portions > 1) Line(sb, "Serve", "<b>" + definition.portions + "</b> porções, valores de cada uma");
            if (definition.mealEffect != MealEffect.None) Line(sb, Meals.NameOf(definition.mealEffect), Meals.Explain(definition.mealEffect) + " por " + InventoryUi.Number(definition.mealSeconds / 60f) + " min");
            if (definition.numbSeconds > 0f) Line(sb, "Sem dor na perna", InventoryUi.Number(definition.numbSeconds) + " s");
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
