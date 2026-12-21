using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class HudWeapon : MonoBehaviour, IHudElement
    {
        public float width = 330f;
        public float height = 108f;

        Hud hud;
        RectTransform panel;
        UiCoreTween tween;
        TextMeshProUGUI nameLabel;
        TextMeshProUGUI modeLabel;
        TextMeshProUGUI ammoLabel;
        TextMeshProUGUI reserveLabel;
        TextMeshProUGUI infoLabel;
        RectTransform ammoRect;
        Image reloadBack;
        Image reloadFill;
        ItemDefinition shownItem;
        ushort shownIndex;
        int shownAmmo = int.MinValue;
        int shownReserve = int.MinValue;
        int shownCount = int.MinValue;
        int shownState = -1;
        float punch;
        bool visible;

        public void Build(Hud owner)
        {
            hud = owner;
            Image background = UiKit.Panel(transform, "Panel", UiTheme.panel, false);
            panel = background.rectTransform;
            UiKit.Place(panel, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-24f, 24f), new Vector2(width, height));
            UiKit.Outline(panel, UiTheme.border);
            nameLabel = UiCoreStyle.Line(UiKit.Label(panel, "Name", string.Empty, UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.TopLeft));
            UiKit.Stretch(nameLabel.rectTransform, 14f, 14f, 10f, height - 36f);
            modeLabel = UiCoreStyle.Line(UiKit.Label(panel, "Mode", string.Empty, UiTheme.tinySize, UiTheme.accent, TextAlignmentOptions.BottomRight));
            modeLabel.fontStyle = FontStyles.Bold;
            modeLabel.characterSpacing = 2f;
            UiKit.Place(modeLabel.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-14f, 24f), new Vector2(170f, 24f));
            ammoLabel = UiCoreStyle.Line(UiKit.Label(panel, "Ammo", string.Empty, 48f, UiTheme.text, TextAlignmentOptions.BottomLeft));
            ammoLabel.fontStyle = FontStyles.Bold;
            ammoRect = ammoLabel.rectTransform;
            UiKit.Place(ammoRect, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(14f, 16f), new Vector2(120f, 56f));
            reserveLabel = UiCoreStyle.Line(UiKit.Label(panel, "Reserve", string.Empty, UiTheme.headerSize - 4f, UiTheme.textDim, TextAlignmentOptions.BottomLeft));
            UiKit.Place(reserveLabel.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(136f, 22f), new Vector2(180f, 36f));
            infoLabel = UiCoreStyle.Line(UiKit.Label(panel, "Info", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.BottomLeft));
            UiKit.Stretch(infoLabel.rectTransform, 14f, 14f, 40f, 18f);
            reloadBack = UiKit.Bar(panel, "Reload", UiTheme.accent, out reloadFill);
            RectTransform reloadRect = reloadBack.rectTransform;
            reloadRect.anchorMin = new Vector2(0f, 0f);
            reloadRect.anchorMax = new Vector2(1f, 0f);
            reloadRect.pivot = new Vector2(0.5f, 0f);
            reloadRect.anchoredPosition = new Vector2(0f, 6f);
            reloadRect.sizeDelta = new Vector2(-28f, 8f);
            reloadBack.gameObject.SetActive(false);
            tween = UiCoreTween.Attach(panel, 0.14f);
            tween.Hide();
        }

        void Update()
        {
            PlayerAgent player = Game.localPlayer;
            WeaponController weapon = player != null && hud != null && hud.isVisible ? player.weapon : null;
            ItemDefinition item = weapon != null && player.isAlive ? weapon.heldItem : null;
            SetVisible(item != null);
            if (item == null) return;
            if (item != shownItem) Bind(item);
            WeaponDefinition definition = item.weapon;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (definition != null && definition.isEnergy) UpdateEnergy(weapon, dt);
            else if (definition != null && definition.isGun) UpdateGun(weapon, definition, dt);
            else UpdateOther(player, item, weapon);
        }

        void SetVisible(bool show)
        {
            if (show == visible) return;
            visible = show;
            if (show) tween.In(new Vector2(30f, 0f));
            else
            {
                tween.Out(new Vector2(30f, 0f), true);
                shownItem = null;
            }
        }

        void Bind(ItemDefinition item)
        {
            shownItem = item;
            shownIndex = Game.items != null ? Game.items.IndexOf(item) : (ushort)0;
            shownAmmo = int.MinValue;
            shownReserve = int.MinValue;
            shownCount = int.MinValue;
            shownState = -1;
            nameLabel.text = item.displayName;
            nameLabel.color = item.rarity == Rarity.Common ? UiTheme.textDim : ItemRules.RarityColor(item.rarity);
            WeaponDefinition definition = item.weapon;
            bool gun = definition != null && definition.isGun;
            ammoLabel.gameObject.SetActive(gun);
            reserveLabel.gameObject.SetActive(gun);
            infoLabel.gameObject.SetActive(!gun);
            modeLabel.text = gun ? ModeName(definition.fireMode) : string.Empty;
            reloadBack.gameObject.SetActive(false);
            reloadFill.color = UiTheme.accent;
        }

        void UpdateGun(WeaponController weapon, WeaponDefinition definition, float dt)
        {
            int ammo = weapon.ammoInMagazine;
            int reserve = weapon.ammoInReserve;
            if (ammo != shownAmmo)
            {
                if (shownAmmo != int.MinValue && ammo < shownAmmo) punch = 1f;
                shownAmmo = ammo;
                ammoLabel.SetText("{0}", ammo);
            }
            if (reserve != shownReserve)
            {
                shownReserve = reserve;
                reserveLabel.SetText("/ {0}", reserve);
            }
            int lowThreshold = Mathf.Max(1, Mathf.CeilToInt(definition.magazineSize * 0.25f));
            Color color = weapon.isReloading ? UiTheme.textDim : ammo <= 0 ? UiTheme.bad : ammo <= lowThreshold ? UiTheme.food : UiTheme.text;
            if (ammoLabel.color != color) ammoLabel.color = color;
            Color reserveColor = reserve <= 0 && !weapon.isReloading ? UiTheme.bad : UiTheme.textDim;
            if (reserveLabel.color != reserveColor) reserveLabel.color = reserveColor;
            int state = weapon.isReloading ? 1 : ammo <= 0 ? (reserve > 0 ? 2 : 3) : 0;
            if (state != shownState)
            {
                shownState = state;
                reloadBack.gameObject.SetActive(state == 1);
                if (state == 1) modeLabel.text = "RECARREGANDO";
                else if (state == 2) modeLabel.text = "[" + GameInput.KeyLabel(GameButton.Reload) + "] RECARREGAR";
                else if (state == 3) modeLabel.text = "SEM MUNIÇÃO";
                else modeLabel.text = ModeName(definition.fireMode);
                modeLabel.color = state == 0 ? UiTheme.accent : state == 1 ? UiTheme.text : UiTheme.bad;
            }
            if (state == 1) reloadFill.fillAmount = Mathf.Clamp01(weapon.reloadProgress01);
            punch = Mathf.MoveTowards(punch, 0f, dt * 8f);
            float scale = 1f + punch * 0.12f;
            ammoRect.localScale = new Vector3(scale, scale, 1f);
        }

        void UpdateEnergy(WeaponController weapon, float dt)
        {
            bool venting = weapon.isVenting;
            int level = weapon.isCharging && weapon.charge01 > 0f ? weapon.chargeLevel + 1 : 0;
            int state = venting ? 10 : 11 + level;
            if (state != shownState)
            {
                if (shownState > 11 && state > shownState) punch = 1f;
                shownState = state;
                ammoLabel.text = "∞";
                reserveLabel.text = string.Empty;
                modeLabel.text = venting ? "SUPERAQUECEU" : level == 0 ? "PLASMA" : level == 1 ? "CARREGANDO" : level == 2 ? "CARGA 1" : "CARGA MÁXIMA";
                modeLabel.color = venting ? UiTheme.bad : level >= 2 ? UiTheme.good : UiTheme.accent;
                ammoLabel.color = venting ? UiTheme.bad : UiTheme.text;
            }
            float fill = venting ? weapon.vent01 : level > 0 ? weapon.charge01 : weapon.heat01;
            bool show = fill > 0.01f;
            if (reloadBack.gameObject.activeSelf != show) reloadBack.gameObject.SetActive(show);
            if (show)
            {
                reloadFill.fillAmount = fill;
                reloadFill.color = venting || level == 0 && fill > 0.75f ? UiTheme.bad : level > 0 ? UiTheme.good : UiTheme.food;
            }
            punch = Mathf.MoveTowards(punch, 0f, dt * 8f);
            float scale = 1f + punch * 0.12f;
            ammoRect.localScale = new Vector3(scale, scale, 1f);
        }

        void UpdateOther(PlayerAgent player, ItemDefinition item, WeaponController weapon)
        {
            PlayerInventory inventory = player.inventory;
            InventoryModel model = inventory != null ? inventory.model : null;
            int count = model != null && shownIndex != 0 ? model.Count(shownIndex) : 0;
            bool usingNow = weapon.useProgress01 > 0f;
            int state = usingNow ? 1 : 0;
            if (count == shownCount && state == shownState) return;
            shownCount = count;
            shownState = state;
            infoLabel.text = Describe(item, count, usingNow);
        }

        static string Describe(ItemDefinition item, int count, bool usingNow)
        {
            string amount = count > 1 ? "  " + UiKit.Colored("x" + count, UiTheme.textDim) : string.Empty;
            WeaponDefinition weapon = item.weapon;
            if (weapon != null)
            {
                if (weapon.weaponClass == WeaponClass.Throwable) return "Clique para arremessar" + amount;
                if (weapon.repairsStructures) return "Clique para consertar";
                if (weapon.gatherWood > 0f || weapon.gatherStone > 0f || weapon.gatherMetal > 0f) return "Corpo a corpo · coleta";
                return "Corpo a corpo";
            }
            if (item.isConsumable) return (usingNow ? "Usando..." : "Clique para usar") + amount;
            if (item.category == ItemCategory.Placeable || !string.IsNullOrEmpty(item.placeKey)) return "Clique para posicionar" + amount;
            return (AirstrikeRadio.Holds(item) ? "Clique para chamar" : item.displayName) + amount;
        }

        static string ModeName(FireMode mode)
        {
            switch (mode)
            {
                case FireMode.Auto: return "AUTOMÁTICA";
                case FireMode.Burst: return "RAJADA";
                case FireMode.Pump: return "PUMP";
                case FireMode.Bolt: return "FERROLHO";
                default: return "SEMI";
            }
        }
    }
}
