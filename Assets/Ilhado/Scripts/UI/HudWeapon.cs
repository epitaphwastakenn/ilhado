using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public partial class HudWeapon : MonoBehaviour, IHudElement, IHudLayer
    {
        public float width = 340f;
        public float height = 106f;
        const float nameHeight = 38f;

        Hud hud;
        RectTransform panel;
        UiCoreTween tween;
        TextMeshProUGUI nameLabel;
        TextMeshProUGUI modeLabel;
        TextMeshProUGUI ammoLabel;
        TextMeshProUGUI reserveLabel;
        RectTransform ammoRect;
        Image reloadBack;
        Image reloadFill;
        ItemDefinition shownItem;
        int shownAmmo = int.MinValue;
        int shownReserve = int.MinValue;
        bool shownFree;
        int shownState = -1;
        int shownVersion = -1;
        float punch;
        float ammoScale = 1f;
        bool visible;
        RectTransform launcherRow;
        Image launcherIcon;
        Image launcherFill;
        TextMeshProUGUI launcherCount;
        TextMeshProUGUI launcherKey;
        int shownGrenades = -1;
        int launcherVersion = -1;
        bool shownBraced;

        const float launcherHeight = 40f;

        public float visibleHeight => visible ? panel.sizeDelta.y + (launcherRow.gameObject.activeSelf ? launcherHeight + 6f : 0f) : 0f;

        public bool isEmpty => !panel.gameObject.activeSelf;

        public void Build(Hud owner)
        {
            hud = owner;
            Image background = UiKit.Panel(transform, "Panel", UiTheme.panel, false);
            panel = background.rectTransform;
            UiKit.Place(panel, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-HudStack.edge, HudStack.edge), new Vector2(width, height));
            UiKit.Outline(panel, UiTheme.border);
            nameLabel = UiCoreStyle.Line(UiKit.Label(panel, "Name", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Left));
            nameLabel.fontStyle = FontStyles.Bold;
            UiCoreStyle.Top(nameLabel.rectTransform, nameHeight);
            nameLabel.rectTransform.offsetMin = new Vector2(16f, -nameHeight - 4f);
            nameLabel.rectTransform.offsetMax = new Vector2(-16f, -4f);
            modeLabel = UiCoreStyle.Line(UiKit.Label(panel, "Mode", string.Empty, UiTheme.tinySize, UiTheme.textDim, TextAlignmentOptions.BottomRight));
            modeLabel.fontStyle = FontStyles.Bold;
            modeLabel.characterSpacing = 2f;
            UiKit.Place(modeLabel.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-16f, 21f), new Vector2(190f, 24f));
            ammoLabel = UiCoreStyle.Line(UiKit.Label(panel, "Ammo", string.Empty, UiTheme.titleSize, UiTheme.text, TextAlignmentOptions.BottomLeft));
            ammoLabel.fontStyle = FontStyles.Bold;
            ammoLabel.overflowMode = TextOverflowModes.Overflow;
            ammoRect = ammoLabel.rectTransform;
            UiKit.Place(ammoRect, Vector2.zero, Vector2.zero, new Vector2(15f, 14f), new Vector2(120f, 52f));
            reserveLabel = UiCoreStyle.Line(UiKit.Label(panel, "Reserve", string.Empty, UiTheme.bodySize, UiTheme.textDim, TextAlignmentOptions.BottomLeft));
            UiKit.Place(reserveLabel.rectTransform, Vector2.zero, Vector2.zero, new Vector2(110f, 19f), new Vector2(120f, 32f));
            reloadBack = UiKit.Bar(panel, "Reload", UiTheme.accent, out reloadFill);
            RectTransform reloadRect = reloadBack.rectTransform;
            reloadRect.anchorMin = new Vector2(0f, 0f);
            reloadRect.anchorMax = new Vector2(1f, 0f);
            reloadRect.pivot = new Vector2(0.5f, 0f);
            reloadRect.anchoredPosition = new Vector2(0f, 6f);
            reloadRect.sizeDelta = new Vector2(-28f, 8f);
            reloadBack.gameObject.SetActive(false);
            BuildLauncher();
            BuildEnergy();
            BuildCrystal();
            tween = UiCoreTween.Attach(panel, 0.14f);
            tween.Hide();
        }

        void Update()
        {
            PlayerAgent player = Game.localPlayer;
            WeaponController weapon = player != null && hud != null && hud.isVisible ? player.weapon : null;
            ItemDefinition item = weapon != null && player.isAlive && !(player.seat != null && player.seat.isPosed && !player.seat.canShoot) ? weapon.heldItem : null;
            if (item != null && !FuelCan.Is(item) && (item.weapon == null || !item.weapon.isGun && !item.weapon.isEnergy)) item = null;
            SetVisible(item != null);
            if (item == null) return;
            if (item != shownItem) Bind(item);
            ShowLauncher(weapon);
            ShowCrystal(weapon);
            WeaponDefinition definition = item.weapon;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (definition == null) UpdateFuel(player.inventory, item);
            else if (definition.isMagic) UpdateMagic(weapon, definition, dt);
            else if (definition.isEnergy) UpdateEnergy(weapon, dt);
            else UpdateGun(weapon, definition, dt);
        }

        void BuildLauncher()
        {
            Image back = UiKit.Panel(panel, "LancaGranadas", UiTheme.panel, false);
            launcherRow = back.rectTransform;
            UiKit.Place(launcherRow, new Vector2(1f, 1f), new Vector2(1f, 0f), new Vector2(0f, 6f), new Vector2(188f, launcherHeight));
            UiKit.Outline(launcherRow, UiTheme.border);
            launcherIcon = UiKit.Icon(launcherRow, "Granada", null);
            UiKit.Place(launcherIcon.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(8f, 0f), new Vector2(32f, 32f));
            launcherIcon.preserveAspect = true;
            launcherCount = UiCoreStyle.Line(UiKit.Label(launcherRow, "Quantas", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Left));
            launcherCount.fontStyle = FontStyles.Bold;
            UiKit.Place(launcherCount.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(48f, 1f), new Vector2(50f, 32f));
            launcherKey = UiCoreStyle.Line(UiKit.Label(launcherRow, "Tecla", string.Empty, UiTheme.tinySize, UiTheme.textDim, TextAlignmentOptions.Right));
            launcherKey.fontStyle = FontStyles.Bold;
            UiKit.Place(launcherKey.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-12f, 1f), new Vector2(110f, 26f));
            launcherFill = UiKit.Panel(launcherRow, "Carga", UiTheme.accent, false);
            launcherRow.gameObject.SetActive(false);
        }

        void ShowLauncher(WeaponController weapon)
        {
            bool show = weapon.hasLauncher;
            if (launcherRow.gameObject.activeSelf != show) launcherRow.gameObject.SetActive(show);
            if (!show) return;
            float ready = weapon.launcherReady01;
            int grenades = weapon.grenadesLeft;
            if (grenades != shownGrenades || launcherVersion != GameInput.bindingsVersion)
            {
                shownGrenades = grenades;
                launcherVersion = GameInput.bindingsVersion;
                ItemDefinition grenade = Game.items != null ? Game.items.Find("granada") : null;
                launcherIcon.sprite = grenade != null ? grenade.icon : null;
                launcherIcon.enabled = launcherIcon.sprite != null;
                launcherIcon.color = grenades > 0 ? Color.white : new Color(1f, 1f, 1f, 0.35f);
                launcherCount.SetText("{0}", grenades);
                launcherCount.color = grenades > 0 ? UiTheme.text : UiTheme.bad;
                launcherKey.text = GameInput.KeyLabel(GameButton.Launcher) + " LANÇA";
            }
            bool loading = ready < 1f && grenades > 0;
            if (launcherFill.enabled != loading) launcherFill.enabled = loading;
            if (loading) UiKit.Place(launcherFill.rectTransform, Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(188f * ready, 3f));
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
            shownAmmo = int.MinValue;
            shownReserve = int.MinValue;
            shownState = -1;
            nameLabel.text = item.displayName;
            nameLabel.color = item.rarity == Rarity.Common ? UiTheme.text : ItemRules.RarityColor(item.rarity);
            modeLabel.text = item.weapon != null ? ModeName(item.weapon) : string.Empty;
            modeLabel.color = UiTheme.textDim;
            reloadBack.gameObject.SetActive(false);
            reloadFill.color = UiTheme.accent;
            notchedFor = null;
            if (item.weapon == null || !item.weapon.isMagic) HideEnergy();
        }

        void UpdateGun(WeaponController weapon, WeaponDefinition definition, float dt)
        {
            int ammo = weapon.ammoInMagazine;
            int reserve = weapon.ammoInReserve;
            if (ammo != shownAmmo)
            {
                if (shownAmmo != int.MinValue && (ammo < shownAmmo || weapon.isLoadingRounds)) punch = 1f;
                shownAmmo = ammo;
                ammoLabel.SetText("{0}", ammo);
                PlaceReserve();
            }
            bool endless = definition.ammoItem == null;
            bool free = !endless && AdminSystem.endlessAmmo;
            if (reserve != shownReserve || free != shownFree)
            {
                shownReserve = reserve;
                shownFree = free;
                if (endless) reserveLabel.text = string.Empty;
                else if (free) reserveLabel.text = "infinita";
                else reserveLabel.SetText("/ {0}", reserve);
            }
            int lowThreshold = Mathf.Max(1, Mathf.CeilToInt(definition.magazineSize * 0.25f));
            Color color = weapon.isReloading && !(weapon.isLoadingRounds && ammo > 0) ? UiTheme.textDim : ammo <= 0 ? UiTheme.bad : ammo <= lowThreshold ? UiTheme.food : UiTheme.text;
            if (ammoLabel.color != color) ammoLabel.color = color;
            Color reserveColor = reserve <= 0 && !weapon.isReloading ? UiTheme.bad : UiTheme.textDim;
            if (reserveLabel.color != reserveColor) reserveLabel.color = reserveColor;
            int state = weapon.isReloading ? 1 : ammo <= 0 ? (reserve > 0 ? 2 : 3) : 0;
            if (shownBraced != weapon.isBraced) shownState = -1;
            shownBraced = weapon.isBraced;
            if (state != shownState || shownVersion != GameInput.bindingsVersion)
            {
                shownState = state;
                shownVersion = GameInput.bindingsVersion;
                reloadBack.gameObject.SetActive(state == 1);
                reloadFill.color = UiTheme.accent;
                if (state == 1) modeLabel.text = "RECARREGANDO";
                else if (state == 2) modeLabel.text = GameInput.KeyLabel(GameButton.Reload) + " RECARREGA";
                else if (state == 3) modeLabel.text = endless ? "APAGADO" : "SEM MUNIÇÃO";
                else modeLabel.text = weapon.isBraced ? "APOIADA" : ModeName(definition);
                modeLabel.color = state == 0 && weapon.isBraced ? UiTheme.good : state == 0 ? UiTheme.textDim : state == 1 ? UiTheme.accent : UiTheme.bad;
            }
            if (state == 1) reloadFill.fillAmount = Mathf.Clamp01(weapon.isLoadingRounds ? weapon.reloadFill01 : weapon.reloadProgress01);
            else if (definition.action == WeaponAction.Charge || definition.action == WeaponAction.Spin) ShowPower(weapon, definition);
            Punch(dt);
        }

        void UpdateFuel(PlayerInventory inventory, ItemDefinition item)
        {
            if (inventory == null) return;
            ItemStack stack = inventory.heldStack;
            float left01 = FuelCan.Left01(item, stack);
            int liters = FuelCan.Whole(FuelCan.Left(item, stack));
            int capacity = Mathf.RoundToInt(FuelCan.Capacity(item));
            if (liters != shownAmmo || capacity != shownReserve)
            {
                shownAmmo = liters;
                shownReserve = capacity;
                ammoLabel.SetText("{0}", liters);
                reserveLabel.SetText("/ {0} L", capacity);
                PlaceReserve();
                ammoLabel.color = liters <= 0 ? UiTheme.bad : left01 <= 0.25f ? UiTheme.food : UiTheme.text;
                reserveLabel.color = UiTheme.textDim;
            }
            int state = inventory.isPouring ? 21 : inventory.isFillingCan ? 22 : liters <= 0 ? 23 : 24;
            if (state != shownState)
            {
                shownState = state;
                modeLabel.text = state == 21 ? "DESPEJANDO" : state == 22 ? "ENCHENDO" : state == 23 ? "VAZIO" : "GASOLINA";
                modeLabel.color = state == 23 ? UiTheme.bad : state == 24 ? UiTheme.textDim : UiTheme.accent;
            }
            if (!reloadBack.gameObject.activeSelf) reloadBack.gameObject.SetActive(true);
            reloadFill.fillAmount = left01;
            reloadFill.color = FuelCan.Tone(left01);
        }

        void Punch(float dt)
        {
            punch = Mathf.MoveTowards(punch, 0f, dt * 8f);
            float scale = 1f + punch * 0.12f;
            if (scale == ammoScale) return;
            ammoScale = scale;
            ammoRect.localScale = new Vector3(scale, scale, 1f);
        }

        void ShowPower(WeaponController weapon, WeaponDefinition definition)
        {
            float power = weapon.heavy01;
            bool show = power > 0.01f;
            if (reloadBack.gameObject.activeSelf != show) reloadBack.gameObject.SetActive(show);
            if (!show) return;
            reloadFill.fillAmount = power;
            reloadFill.color = weapon.isHeavyFull ? UiTheme.good : definition.action == WeaponAction.Charge ? UiTheme.info : UiTheme.food;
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
                modeLabel.color = venting ? UiTheme.bad : level >= 2 ? UiTheme.good : level == 1 ? UiTheme.accent : UiTheme.textDim;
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
            Punch(dt);
        }

        void PlaceReserve()
        {
            float right = 15f + UiCoreStyle.Measure(ammoLabel, ammoLabel.text).x + 10f;
            RectTransform reserve = reserveLabel.rectTransform;
            reserve.anchoredPosition = new Vector2(Mathf.Max(right, 76f), reserve.anchoredPosition.y);
        }

        static string ModeName(WeaponDefinition weapon)
        {
            switch (weapon.action)
            {
                case WeaponAction.Charge: return "SEGURE E SOLTE";
                case WeaponAction.Stream: return "JATO";
                case WeaponAction.Spin: return "GIRATÓRIA";
                case WeaponAction.Rocket: return "QUATRO TUBOS";
                case WeaponAction.Beam: return "NUNCA RECARREGA";
            }
            if (weapon.reloadStyle == ReloadStyle.Crank) return "MANIVELA";
            switch (weapon.fireMode)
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
