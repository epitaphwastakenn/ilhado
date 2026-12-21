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

        Canvas canvas;
        CanvasGroup group;
        TextMeshProUGUI title;
        TextMeshProUGUI amount;
        Image fill;
        StructurePiece shownPiece;
        string shownOwner;
        int shownHealth = -1;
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
            if (!built) return;
            group.alpha = alpha;
            bool visible = alpha > 0.001f;
            if (canvas.enabled != visible) canvas.enabled = visible;
            if (shownPiece != null && visible)
            {
                displayed = Mathf.MoveTowards(displayed, shownPiece.health01, Time.unscaledDeltaTime * 1.6f);
                fill.fillAmount = displayed;
                fill.color = HealthColor(displayed);
            }
        }

        StructurePiece FindTarget()
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null || !player.isAlive || !UiFocus.inGame || UiFocus.gameplayBlocked) return null;
            if (!StructurePiece.TryGetAimed(player.AimRay(), aimRange, out StructurePiece piece)) return null;
            if (piece.secondsSinceHit < hitMemory) return piece;
            bool tool = player.buildTool != null && player.buildTool.isActive;
            if (!tool && player.weapon != null && player.weapon.heldWeapon != null && player.weapon.heldWeapon.repairsStructures) tool = true;
            if (!tool) return null;
            return Vector3.Distance(player.eyePosition, piece.center) <= toolRange ? piece : null;
        }

        void Show(StructurePiece piece)
        {
            int health = Mathf.CeilToInt(piece.health.Value);
            string owner = piece.ownerDisplayName;
            if (piece != shownPiece)
            {
                shownPiece = piece;
                shownHealth = -1;
                shownOwner = null;
                displayed = piece.health01;
            }
            if (health == shownHealth && owner == shownOwner) return;
            shownHealth = health;
            shownOwner = owner;
            title.text = string.IsNullOrEmpty(owner) ? "<b>" + piece.displayName + "</b>" : "<b>" + piece.displayName + "</b>   ·   " + owner;
            amount.text = health + " / " + Mathf.RoundToInt(piece.maxHealth);
        }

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
            RectTransform panel = background.rectTransform;
            UiKit.Place(panel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 1f), offset, new Vector2(340f, 60f));
            UiKit.Outline(panel, UiTheme.border, 1f);
            title = UiKit.Label(panel, "Nome", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Center);
            title.textWrappingMode = TextWrappingModes.NoWrap;
            title.overflowMode = TextOverflowModes.Ellipsis;
            UiKit.Stretch(title.rectTransform, 10f, 10f, 5f, 30f);
            Image bar = UiKit.Bar(panel, "Barra", UiTheme.good, out fill);
            UiKit.Stretch(bar.rectTransform, 10f, 10f, 32f, 8f);
            amount = UiKit.Label(bar.transform, "Valor", string.Empty, UiTheme.tinySize, UiTheme.text, TextAlignmentOptions.Center);
            amount.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.Stretch(amount.rectTransform);
            canvas.enabled = false;
        }

        static Color HealthColor(float value)
        {
            if (value > 0.5f) return Color.Lerp(UiTheme.stamina, UiTheme.good, (value - 0.5f) * 2f);
            return Color.Lerp(UiTheme.bad, UiTheme.stamina, value * 2f);
        }
    }
}
