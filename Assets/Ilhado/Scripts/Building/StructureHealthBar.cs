using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class StructureHealthBar : MonoBehaviour
    {
        public int sortingOrder = 11;
        public float aimRange = 40f;
        public float toolRange = 10f;
        public float hitMemory = 5f;
        public float fadeSpeed = 7f;
        public Vector2 offset = new Vector2(0f, -78f);
        public float promptGap = 38f;

        const float baseHeight = 56f;
        const float actionHeight = 34f;
        const float minimumWidth = 340f;
        const float side = 14f;
        const float gap = 28f;

        Canvas canvas;
        CanvasGroup group;
        RectTransform panel;
        TextMeshProUGUI title;
        TextMeshProUGUI amount;
        UiHints actions;
        Image fill;
        Image hold;
        readonly List<string> keys = new List<string>(4);
        StructurePiece shownPiece;
        string shownOwner;
        int shownHealth = -1;
        int shownLevel = -1;
        int shownMaterial = -1;
        int shownBindings = -1;
        bool shownHammer;
        string shownReason;
        float alpha;
        float displayed = 1f;
        bool built;
        bool headless;

        void Awake()
        {
            headless = SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null;
        }

        void LateUpdate()
        {
            if (headless) return;
            StructurePiece target = FindTarget();
            if (target != null)
            {
                EnsureBuilt();
                Show(target);
            }
            alpha = Mathf.MoveTowards(alpha, target != null ? 1f : 0f, Time.unscaledDeltaTime * fadeSpeed);
            bool visible = alpha > 0.001f;
            if (!built || !visible && !canvas.enabled) return;
            group.alpha = alpha;
            if (canvas.enabled != visible) canvas.enabled = visible;
            if (shownPiece == null || !visible) return;
            displayed = Mathf.MoveTowards(displayed, shownPiece.health01, Time.unscaledDeltaTime * 1.6f);
            fill.fillAmount = displayed;
            fill.color = HealthColor(displayed);
            PlayerAgent player = Game.localPlayer;
            hold.fillAmount = player != null && player.buildTool != null ? player.buildTool.upgradeProgress01 : 0f;
            bool prompt = player != null && player.interactor != null && !string.IsNullOrEmpty(player.interactor.currentPrompt);
            panel.anchoredPosition = new Vector2(offset.x, offset.y - (prompt ? promptGap : 0f));
        }

        StructurePiece FindTarget()
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null || !player.isAlive || !UiFocus.inGame || UiFocus.gameplayBlocked) return null;
            BuildTool tool = player.buildTool;
            StructurePiece piece = tool != null ? tool.hammerPiece : null;
            bool working = piece != null || tool != null && tool.isActive;
            if (!working && (Game.building == null || Time.time - Game.building.lastHitTime >= hitMemory)) return null;
            if (piece == null && !StructurePiece.TryGetAimed(player.AimRay(), aimRange, out piece)) return null;
            if (piece.secondsSinceHit < hitMemory) return piece;
            if (!working) return null;
            return Vector3.Distance(player.eyePosition, piece.center) <= toolRange ? piece : null;
        }

        void Show(StructurePiece piece)
        {
            int health = Mathf.CeilToInt(piece.health.Value);
            string owner = piece.ownerDisplayName;
            int level = piece.level.Value;
            PlayerAgent player = Game.localPlayer;
            BuildTool tool = player.buildTool;
            bool hammer = tool != null && tool.hammerPiece == piece;
            int material = hammer ? BuildingSystem.CountMaterial(player, piece.tier) : 0;
            string reason = hammer ? tool.upgradeReason : null;
            if (piece != shownPiece)
            {
                shownPiece = piece;
                shownHealth = -1;
                shownOwner = null;
                displayed = piece.health01;
            }
            if (health == shownHealth && owner == shownOwner && level == shownLevel && hammer == shownHammer && material == shownMaterial && reason == shownReason && GameInput.bindingsVersion == shownBindings) return;
            shownHealth = health;
            shownOwner = owner;
            shownLevel = level;
            shownHammer = hammer;
            shownMaterial = material;
            shownReason = reason;
            shownBindings = GameInput.bindingsVersion;
            string name = "<b>" + piece.displayName + "</b>" + (piece.hasLevels ? "  " + UiKit.Colored("Nível " + piece.shownLevel + (level >= StructurePiece.maxLevel ? " (máximo)" : string.Empty), UiTheme.accent) : string.Empty);
            title.text = string.IsNullOrEmpty(owner) ? name : name + "   ·   " + owner;
            amount.text = health + " / " + Mathf.RoundToInt(piece.fullHealth);
            keys.Clear();
            if (hammer && BuildingSystem.IsAlly(piece, player)) Actions(piece, material, reason);
            bool row = keys.Count > 0;
            UiKit.SetActive(actions.rectTransform, row);
            actions.Set(keys);
            float numbers = UiCoreStyle.Measure(amount, amount.text).x + 4f;
            float words = UiCoreStyle.Measure(title, title.text).x + 4f;
            float width = Mathf.Clamp(Mathf.Max(actions.width, words + gap + numbers) + side * 2f, minimumWidth, 820f);
            panel.sizeDelta = new Vector2(width, baseHeight + (row ? actionHeight : 0f));
            UiKit.Stretch(title.rectTransform, side, side + numbers + 8f, 8f, panel.sizeDelta.y - 32f);
            UiKit.Stretch(amount.rectTransform, width - side - numbers, side, 8f, panel.sizeDelta.y - 32f);
        }

        void Actions(StructurePiece piece, int material, string reason)
        {
            string unit = piece.tier == BuildTier.Metal ? " metal" : piece.tier == BuildTier.Stone ? " pedra" : " madeira";
            if (piece.health01 < 0.999f)
            {
                keys.Add(GameInput.FireLabel());
                keys.Add("Consertar  " + Price(piece.repairPrice + unit, material >= piece.repairPrice));
            }
            if (piece.furniture != null && piece.furniture.hasVariants)
            {
                keys.Add(GameInput.AimLabel());
                keys.Add(piece.furniture.variantAction);
            }
            if (!piece.hasLevels || piece.level.Value >= StructurePiece.maxLevel) return;
            int price = BuildText.UpgradeCost(piece.kind, piece.level.Value, piece.slanted);
            keys.Add("Segure " + GameInput.AimLabel());
            keys.Add("Nível " + (piece.shownLevel + 1) + "  " + Price(price + unit + " (" + material + ")", material >= price) + (reason != null && material >= price ? "  " + UiKit.Colored(reason, UiTheme.bad) : string.Empty));
        }

        static string Price(string text, bool affordable) => UiKit.Colored(text, affordable ? UiTheme.good : UiTheme.bad);

        void EnsureBuilt()
        {
            if (built) return;
            built = true;
            canvas = UiKit.CreateCanvas("BarraDeEstrutura", sortingOrder, transform);
            group = canvas.gameObject.AddComponent<CanvasGroup>();
            group.interactable = false;
            group.blocksRaycasts = false;
            group.alpha = 0f;
            Image background = UiKit.Panel(canvas.transform, "Painel", UiTheme.panel, false);
            panel = background.rectTransform;
            UiKit.Place(panel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 1f), offset, new Vector2(minimumWidth, baseHeight));
            UiKit.Outline(panel, UiTheme.border, 1f);
            title = UiCoreStyle.Line(UiKit.Label(panel, "Nome", string.Empty, UiTheme.smallSize, UiTheme.text));
            amount = UiCoreStyle.Line(UiKit.Label(panel, "Valor", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Right));
            Image bar = UiKit.Bar(panel, "Barra", UiTheme.good, out fill);
            RectTransform barRect = bar.rectTransform;
            barRect.anchorMin = new Vector2(0f, 1f);
            barRect.anchorMax = Vector2.one;
            barRect.pivot = new Vector2(0.5f, 1f);
            barRect.anchoredPosition = new Vector2(0f, -36f);
            barRect.sizeDelta = new Vector2(side * -2f, 10f);
            actions = UiHints.Create(panel);
            actions.rectTransform.anchoredPosition = new Vector2(0f, 9f);
            UiKit.SetActive(actions.rectTransform, false);
            hold = UiKit.Panel(panel, "Segurar", UiTheme.accent, false);
            hold.type = Image.Type.Filled;
            hold.sprite = UiKit.whiteSprite;
            hold.fillMethod = Image.FillMethod.Horizontal;
            hold.fillAmount = 0f;
            RectTransform strip = hold.rectTransform;
            strip.anchorMin = Vector2.zero;
            strip.anchorMax = new Vector2(1f, 0f);
            strip.pivot = new Vector2(0.5f, 0f);
            strip.anchoredPosition = Vector2.zero;
            strip.sizeDelta = new Vector2(0f, 4f);
            canvas.enabled = false;
        }

        static Color HealthColor(float value)
        {
            if (value > 0.5f) return Color.Lerp(UiTheme.stamina, UiTheme.good, (value - 0.5f) * 2f);
            return Color.Lerp(UiTheme.bad, UiTheme.stamina, value * 2f);
        }
    }
}
