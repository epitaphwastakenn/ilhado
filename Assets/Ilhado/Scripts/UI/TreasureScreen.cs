using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class TreasureScreen : UiScreen
    {
        const float riseSeconds = 0.38f;
        const float tilt = -1.3f;
        const float margin = 74f;

        static readonly Color handInk = new Color(0.2f, 0.11f, 0.06f, 0.94f);

        RectTransform sheet;
        RawImage paper;
        PenText note;
        TextMeshProUGUI hint;
        CanvasGroup hintGroup;
        Image shade;
        Texture2D texture;
        ushort shownId;
        ushort paintedId;
        Vector3 paintedAt;
        float shown;
        TreasureSystem heard;
        Task<Color32[]> painting;

        public string text { get; private set; } = string.Empty;
        public ushort mapId => shownId;

        protected override void Build()
        {
            UiKit.Stretch(rect);
            shade = UiCoreStyle.Overlay(rect, new Color(0.02f, 0.016f, 0.012f, 0.86f));
            var button = shade.gameObject.AddComponent<Button>();
            button.onClick.AddListener(Close);
            button.transition = Selectable.Transition.None;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            sheet = UiKit.CreateRect("Papel", rect);
            UiKit.Place(sheet, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(TreasurePainter.width, TreasurePainter.height));
            Image shadow = UiKit.Panel(sheet, "Sombra", new Color(0f, 0f, 0f, 0.5f), false);
            shadow.sprite = UiCoreStyle.shadowSprite;
            shadow.type = Image.Type.Sliced;
            UiKit.Stretch(shadow.rectTransform, -8f, -20f, 2f, -24f);
            RectTransform face = UiKit.CreateRect("Mapa", sheet);
            UiKit.Stretch(face);
            paper = face.gameObject.AddComponent<RawImage>();
            paper.raycastTarget = false;
            note = PenText.Create(sheet, "Dica", false, 38f, handInk).Heavy(1.15f).Spread(1.22f);
            hint = UiCoreStyle.Line(UiCoreStyle.Text(rect, "Ajuda", string.Empty, UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Center));
            UiKit.Place(hint.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 16f), new Vector2(1500f, 28f));
            hintGroup = hint.gameObject.AddComponent<CanvasGroup>();
            GameEvents.localDamaged += OnLocalDamaged;
        }

        protected override void OnDestroy()
        {
            GameEvents.localDamaged -= OnLocalDamaged;
            if (heard != null) heard.pitsChanged -= OnPitsChanged;
            if (texture != null) Destroy(texture);
            base.OnDestroy();
        }

        void OnLocalDamaged(DamageInfo damage)
        {
            if (isOpen && (damage.attackerKind == AttackerKind.Enemy || damage.attackerKind == AttackerKind.Player)) Close();
        }

        void OnPitsChanged()
        {
            if (isOpen && !Draw()) Close();
        }

        public void Show(ushort id)
        {
            TreasureSystem system = TreasureSystem.instance;
            if (system == null) return;
            if (isOpen) Close();
            shownId = id;
            if (!Draw())
            {
                GameEvents.Notify(Game.world != null && Game.world.map != null && Game.world.map.biome != Biome.Island ? "Esse mapa é da Ilha. Aqui ele só serve de guardanapo." : "A tinta ainda está aparecendo. Espere um instante.", UiTheme.bad);
                return;
            }
            Listen(system);
            Open();
        }

        void Listen(TreasureSystem system)
        {
            if (heard == system) return;
            if (heard != null) heard.pitsChanged -= OnPitsChanged;
            heard = system;
            heard.pitsChanged += OnPitsChanged;
        }

        bool Draw()
        {
            if (TreasureSystem.instance == null || !TreasureSystem.instance.TryPit(shownId, out TreasurePitState pit)) return false;
            if ((texture != null || painting != null) && paintedId == pit.id && paintedAt == pit.position) return true;
            if (texture != null) Destroy(texture);
            texture = null;
            paper.enabled = false;
            painting = TreasurePainter.Paint(pit.id, pit.position);
            shown = 0f;
            paintedId = pit.id;
            paintedAt = pit.position;
            text = TreasureHint.Write(pit.id, pit.position);
            note.Write(text, margin, TreasurePainter.height - 208f, TreasurePainter.width - margin * 2f);
            return true;
        }

        protected override void OnOpened()
        {
            transform.SetAsLastSibling();
            hint.text = UiKit.Colored("<b>Mapa do Tesouro</b>", UiTheme.text) + "      O norte é para cima      " + (GameInput.usingPad ? "Voltar: fechar" : "Clique ou Esc: fechar");
            shown = 0f;
            Pose();
            Sfx.Play(SfxId.PaperOpen);
        }

        protected override void OnClosed() => Sfx.Play(SfxId.PaperClose);

        bool Ready()
        {
            if (painting == null) return texture != null;
            if (!painting.IsCompleted) return false;
            if (painting.IsFaulted) Debug.LogException(painting.Exception);
            else texture = TreasurePainter.Upload(painting.Result);
            painting = null;
            paper.texture = texture;
            paper.enabled = texture != null;
            return texture != null;
        }

        void Update()
        {
            if (!Ready()) return;
            if (shown >= 1f) return;
            shown = Mathf.Min(1f, shown + Mathf.Min(Time.unscaledDeltaTime, 0.05f) / riseSeconds);
            Pose();
        }

        void Pose()
        {
            float inverse = 1f - shown;
            float eased = 1f - inverse * inverse * inverse;
            sheet.anchoredPosition = new Vector2(0f, Mathf.Lerp(-560f, 14f, eased));
            sheet.localEulerAngles = new Vector3(0f, 0f, Mathf.Lerp(-8f, tilt, eased));
            float fit = Mathf.Min(1.12f, Mathf.Max(200f, rect.rect.height - 96f) / TreasurePainter.height);
            sheet.localScale = new Vector3(Mathf.Lerp(0.35f, 1f, eased), Mathf.Lerp(0.86f, 1f, eased), 1f) * fit;
            Color color = shade.color;
            color.a = 0.86f * eased;
            shade.color = color;
            hintGroup.alpha = Mathf.InverseLerp(0.6f, 1f, shown);
        }
    }
}
