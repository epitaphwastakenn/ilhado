using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class HudArmament : MonoBehaviour
    {
        const float width = 340f;
        const float height = 98f;
        const float settled = 1.1f;

        static HudArmament instance;

        VehicleArmament arms;
        RectTransform panel;
        UiCoreTween tween;
        HudSlot slot;
        TextMeshProUGUI nameLabel;
        TextMeshProUGUI ammoLabel;
        TextMeshProUGUI reserveLabel;
        TextMeshProUGUI modeLabel;
        Image reloadBack;
        Image reloadFill;
        RectTransform pipper;
        Image pipperRing;
        Image pipperDot;
        CanvasGroup pipperGroup;
        RectTransform lockMark;
        Image lockFrame;
        TextMeshProUGUI lockLabel;
        RectTransform bombMark;
        CanvasGroup optics;
        TextMeshProUGUI rangeLabel;
        int shownStation = -2;
        int shownAmmo = -1;
        int shownReserve = -1;
        int shownState = -1;
        string shownBlock;
        int shownRange = -1;
        float countTimer;
        int reserve;
        bool visible;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => instance = null;

        public static void Show(VehicleArmament source)
        {
            if (Game.ui == null || Game.ui.hud == null || Game.ui.hud.headless) return;
            if (instance == null)
            {
                RectTransform rect = UiKit.CreateRect("Armament", Game.ui.hud.transform);
                UiKit.Stretch(rect);
                rect.gameObject.AddComponent<Canvas>();
                instance = rect.gameObject.AddComponent<HudArmament>();
                instance.Build();
            }
            instance.arms = source;
            instance.shownStation = -2;
        }

        static Image Mark(RectTransform parent, string name, Color color, Vector2 at, Vector2 size)
        {
            Image back = UiKit.Panel(parent, name + "Sombra", new Color(0f, 0f, 0f, 0.5f), false);
            UiKit.Place(back.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), at, size + new Vector2(2f, 2f));
            Image mark = UiKit.Panel(parent, name, color, false);
            UiKit.Place(mark.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), at, size);
            return mark;
        }

        void Build()
        {
            var middle = new Vector2(0.5f, 0.5f);
            BuildOptics(middle);
            bombMark = UiKit.CreateRect("Queda", transform);
            UiKit.Place(bombMark, middle, middle, Vector2.zero, new Vector2(62f, 62f));
            Image bombRing = UiKit.Panel(bombMark, "Anel", UiTheme.bad, false);
            bombRing.sprite = MapIcons.ringSprite;
            UiKit.Stretch(bombRing.rectTransform);
            Mark(bombMark, "Ponto", UiTheme.bad, Vector2.zero, new Vector2(4f, 4f));
            pipper = UiKit.CreateRect("Cano", transform);
            UiKit.Place(pipper, middle, middle, Vector2.zero, new Vector2(34f, 34f));
            pipperGroup = pipper.gameObject.AddComponent<CanvasGroup>();
            pipperRing = UiKit.Panel(pipper, "Anel", UiTheme.text, false);
            pipperRing.sprite = MapIcons.ringSprite;
            UiKit.Stretch(pipperRing.rectTransform);
            pipperDot = UiKit.Panel(pipper, "Ponto", UiTheme.text, false);
            pipperDot.sprite = UiCoreStyle.circleSprite;
            UiKit.Place(pipperDot.rectTransform, middle, middle, Vector2.zero, new Vector2(5f, 5f));
            lockMark = UiKit.CreateRect("Alvo", transform);
            UiKit.Place(lockMark, middle, middle, Vector2.zero, new Vector2(58f, 58f));
            lockFrame = UiKit.Panel(lockMark, "Moldura", UiTheme.bad, false);
            lockFrame.sprite = MapIcons.frameSprite;
            UiKit.Stretch(lockFrame.rectTransform);
            lockLabel = UiCoreStyle.OutlinedText(lockMark, "Texto", "TRAVADO", UiTheme.tinySize, UiTheme.bad, TextAlignmentOptions.Center);
            UiKit.Place(lockLabel.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 1f), new Vector2(0f, -4f), new Vector2(160f, 20f));
            Image background = UiKit.Panel(transform, "Painel", UiTheme.panel, false);
            panel = background.rectTransform;
            UiKit.Place(panel, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-HudStack.edge, HudStack.edge), new Vector2(width, height));
            UiKit.Outline(panel, UiTheme.border);
            nameLabel = UiCoreStyle.Line(UiKit.Label(panel, "Nome", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.TopLeft));
            nameLabel.fontStyle = FontStyles.Bold;
            UiKit.Stretch(nameLabel.rectTransform, 16f, 16f, 9f, height - 36f);
            ammoLabel = UiCoreStyle.Line(UiKit.Label(panel, "Municao", "0", UiTheme.titleSize, UiTheme.text, TextAlignmentOptions.BottomLeft));
            ammoLabel.fontStyle = FontStyles.Bold;
            ammoLabel.overflowMode = TextOverflowModes.Overflow;
            UiKit.Place(ammoLabel.rectTransform, Vector2.zero, Vector2.zero, new Vector2(15f, 12f), new Vector2(120f, 50f));
            reserveLabel = UiCoreStyle.Line(UiKit.Label(panel, "Reserva", string.Empty, UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.BottomLeft));
            UiKit.Place(reserveLabel.rectTransform, Vector2.zero, Vector2.zero, new Vector2(104f, 18f), new Vector2(150f, 30f));
            modeLabel = UiCoreStyle.Line(UiKit.Label(panel, "Estado", string.Empty, UiTheme.tinySize, UiTheme.textDim, TextAlignmentOptions.BottomRight));
            modeLabel.fontStyle = FontStyles.Bold;
            UiKit.Place(modeLabel.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-16f, 20f), new Vector2(200f, 22f));
            reloadBack = UiKit.Bar(panel, "Recarga", UiTheme.accent, out reloadFill);
            RectTransform bar = reloadBack.rectTransform;
            bar.anchorMin = new Vector2(0f, 0f);
            bar.anchorMax = new Vector2(1f, 0f);
            bar.pivot = new Vector2(0.5f, 0f);
            bar.anchoredPosition = new Vector2(0f, 6f);
            bar.sizeDelta = new Vector2(-28f, 7f);
            reloadBack.gameObject.SetActive(false);
            tween = UiCoreTween.Attach(panel, 0.14f);
            tween.Hide();
            slot = Game.ui.hud.stack.Add(HudZone.Weapon, panel, 1, UiTheme.gapSmall, tween);
            Hide(pipper);
            Hide(lockMark);
            Hide(bombMark);
        }

        void BuildOptics(Vector2 middle)
        {
            RectTransform root = UiKit.CreateRect("Mira", transform);
            UiKit.Stretch(root);
            optics = root.gameObject.AddComponent<CanvasGroup>();
            optics.alpha = 0f;
            for (int side = -1; side <= 1; side += 2)
            {
                Image shade = UiKit.Panel(root, "Borda", new Color(0f, 0f, 0f, 0.92f), false);
                shade.sprite = UiCoreStyle.horizontalFadeSprite;
                RectTransform rect = shade.rectTransform;
                rect.anchorMin = new Vector2(side < 0 ? 0f : 1f, 0f);
                rect.anchorMax = new Vector2(side < 0 ? 0f : 1f, 1f);
                rect.pivot = new Vector2(0f, 0.5f);
                rect.sizeDelta = new Vector2(430f, 0f);
                rect.anchoredPosition = Vector2.zero;
                rect.localScale = new Vector3(side < 0 ? 1f : -1f, 1f, 1f);
            }
            RectTransform center = UiKit.CreateRect("Centro", root);
            UiKit.Place(center, middle, middle, Vector2.zero, Vector2.zero);
            Color line = new Color(1f, 1f, 1f, 0.82f);
            for (int side = -1; side <= 1; side += 2)
            {
                Mark(center, "Linha", line, new Vector2(side * 128f, 0f), new Vector2(150f, 2f));
                Mark(center, "Ponta", line, new Vector2(side * 204f, 0f), new Vector2(2f, 22f));
            }
            for (int i = 1; i <= 4; i++) Mark(center, "Marca", line, new Vector2(0f, -i * 34f), new Vector2(38f - i * 6f, 2f));
            Mark(center, "Haste", line, new Vector2(0f, 82f), new Vector2(2f, 70f));
            rangeLabel = UiCoreStyle.OutlinedText(center, "Distancia", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Left);
            UiKit.Place(rangeLabel.rectTransform, middle, new Vector2(0f, 0.5f), new Vector2(214f, -26f), new Vector2(170f, 30f));
        }

        static void Hide(RectTransform mark)
        {
            if (mark.gameObject.activeSelf) mark.gameObject.SetActive(false);
        }

        void LateUpdate()
        {
            Hud hud = Game.ui != null ? Game.ui.hud : null;
            VehicleStation station = arms != null && arms.IsSpawned && hud != null && hud.isVisible ? arms.current : null;
            bool show = station != null && station.kind != VehicleWeaponKind.BallisticMissile;
            if (show != visible)
            {
                visible = show;
                if (show) tween.In(new Vector2(30f, 0f));
                else tween.Out(new Vector2(30f, 0f), true);
            }
            slot.Show(show, height);
            bool marks = show && hud.showGameplay && arms.vehicle.isRunnable;
            if (show) UpdatePanel(station);
            UpdateMarks(marks ? station : null);
        }

        void UpdatePanel(VehicleStation station)
        {
            int index = arms.currentIndex;
            if (index != shownStation)
            {
                shownStation = index;
                shownAmmo = -1;
                shownReserve = -1;
                shownState = -1;
                countTimer = 0f;
                nameLabel.text = station.title;
            }
            int ammo = arms.RoundsLeft(index);
            if (ammo != shownAmmo)
            {
                shownAmmo = ammo;
                ammoLabel.SetText("{0}", ammo);
                ammoLabel.color = ammo == 0 ? UiTheme.bad : ammo <= Mathf.CeilToInt(station.capacity * 0.2f) ? UiTheme.food : UiTheme.text;
                shownReserve = -1;
            }
            countTimer -= Time.unscaledDeltaTime;
            if (countTimer <= 0f)
            {
                countTimer = 0.4f;
                PlayerAgent local = Game.localPlayer;
                reserve = local != null && local.inventory != null && local.inventory.model != null ? local.inventory.model.Count(VehicleArmament.AmmoIndex(station)) : 0;
            }
            if (reserve != shownReserve)
            {
                shownReserve = reserve;
                float right = 15f + UiCoreStyle.Measure(ammoLabel, ammoLabel.text).x + 10f;
                reserveLabel.rectTransform.anchoredPosition = new Vector2(Mathf.Max(right, 58f), 18f);
                if (reserve > 0) reserveLabel.SetText("de {0}   +{1}", station.capacity, reserve);
                else reserveLabel.SetText("de {0}", station.capacity);
            }
            string block = arms.BlockOf(index);
            float progress = arms.Reload01(index);
            int state = block != null ? 3 : ammo <= 0 ? reserve > 0 ? 2 : 1 : progress < 1f ? 4 : 0;
            if (state != shownState || !ReferenceEquals(block, shownBlock))
            {
                shownState = state;
                shownBlock = block;
                modeLabel.text = state == 1 ? "SEM MUNIÇÃO" : state == 2 ? arms.CountStations(station.seat) > 1 ? "DESÇA E CARREGUE" : GameInput.KeyLabel(GameButton.Reload) + " CARREGA" : state == 3 ? block.ToUpperInvariant() : state == 4 ? "RECARREGANDO" : arms.CountStations(station.seat) > 1 ? GameInput.KeyLabel(GameButton.Reload) + " TROCA" : string.Empty;
                modeLabel.color = state == 0 ? UiTheme.textDim : state == 4 ? UiTheme.accent : UiTheme.bad;
            }
            bool waiting = progress < 1f;
            if (reloadBack.gameObject.activeSelf != waiting) reloadBack.gameObject.SetActive(waiting);
            if (waiting) reloadFill.fillAmount = progress;
        }

        void UpdateMarks(VehicleStation station)
        {
            PlayerAgent local = Game.localPlayer;
            float zoom = station != null && local != null && local.cameraRig != null ? local.cameraRig.gunnerZoom : 0f;
            if (!Mathf.Approximately(optics.alpha, zoom)) optics.alpha = zoom;
            Camera camera = HudProjection.LocalCamera();
            if (station == null || camera == null || station.muzzles.Length == 0 || station.kind == VehicleWeaponKind.BallisticMissile)
            {
                Hide(pipper);
                Hide(lockMark);
                Hide(bombMark);
                return;
            }
            var space = (RectTransform)transform;
            VehicleTurret turret = station.turret >= 0 ? arms.turrets[station.turret] : null;
            Transform muzzle = station.muzzles[station.nextMuzzle % station.muzzles.Length];
            float reach = turret != null ? Mathf.Max(8f, turret.reach) : 320f;
            Vector3 point = turret != null ? turret.pivot.position + turret.pivot.forward * reach : station.lockByView ? arms.viewedPoint : muzzle.position + muzzle.forward * reach;
            if (station.isTraced)
            {
                float flight = reach / Mathf.Max(20f, station.speed);
                point.y -= 0.5f * 9.81f * station.gravity * flight * flight;
            }
            bool bombing = station.kind == VehicleWeaponKind.DumbBomb;
            Place(pipper, !bombing, camera, space, point);
            if (pipper.gameObject.activeSelf)
            {
                bool ready = arms.RoundsLeft(arms.currentIndex) > 0 && Time.time >= station.readyAt;
                bool still = turret == null || Vector3.Angle(turret.pivot.forward, turret.point - turret.pivot.position) < settled + 1.5f * station.gravity;
                Color tint = !ready ? UiTheme.bad : still ? UiTheme.good : UiTheme.accent;
                pipperRing.color = tint;
                pipperDot.color = tint;
                pipperGroup.alpha = 0.95f;
            }
            Vector3 fall = Vector3.zero;
            Place(bombMark, bombing && arms.PredictBomb(station, out fall), camera, space, fall);
            Vector3 center = Vector3.zero;
            bool found = arms.lockedTarget != 0 && VehicleArmament.TargetCenter(arms.lockedTarget, out center, out _);
            Place(lockMark, found, camera, space, center);
            if (found) lockMark.localScale = Vector3.one * Mathf.Lerp(1.9f, 1f, Mathf.Clamp01(arms.lockTime * 5f));
            if (zoom <= 0f || turret == null) return;
            int range = Mathf.RoundToInt(turret.reach);
            if (range == shownRange) return;
            shownRange = range;
            if (turret.reach >= VehicleArmament.aimRange - 1f) rangeLabel.text = "--- m";
            else rangeLabel.SetText("{0} m", range);
        }

        static void Place(RectTransform mark, bool wanted, Camera camera, RectTransform space, Vector3 world)
        {
            bool seen = HudProjection.WorldToLocal(camera, space, world, out Vector2 at);
            bool show = wanted && seen;
            if (mark.gameObject.activeSelf != show) mark.gameObject.SetActive(show);
            if (show) mark.anchoredPosition = at;
        }
    }
}
