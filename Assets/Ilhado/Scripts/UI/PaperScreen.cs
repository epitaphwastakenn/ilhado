using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class PaperScreen : UiScreen
    {
        const float riseSeconds = 0.34f;
        const float backReach = 96f;
        const float frameReach = 84f;

        RectTransform stage;
        PaperSheet sheet;
        TextMeshProUGUI hint;
        CanvasGroup hintGroup;
        Image shade;
        PaperInfo info;
        bool fresh;
        float shown;
        float tilt;

        public PaperSheet current => sheet;
        public string paperId => info != null ? info.id : null;

        protected override void Build()
        {
            UiKit.Stretch(rect);
            shade = UiCoreStyle.Overlay(rect, new Color(0.015f, 0.018f, 0.024f, 0.95f));
            shade.gameObject.AddComponent<Button>().onClick.AddListener(Close);
            shade.GetComponent<Button>().transition = Selectable.Transition.None;
            shade.GetComponent<Button>().navigation = new Navigation { mode = Navigation.Mode.None };
            Image edge = UiKit.Panel(rect, "Vinheta", new Color(0f, 0f, 0f, 0.8f), false);
            edge.sprite = UiCoreStyle.radialSprite;
            UiKit.Stretch(edge.rectTransform);
            stage = UiKit.CreateRect("Mesa", rect);
            UiKit.Place(stage, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 22f), Vector2.zero);
            hint = UiCoreStyle.Line(UiCoreStyle.Text(rect, "Dica", string.Empty, UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Center));
            UiKit.Place(hint.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 16f), new Vector2(1500f, 28f));
            hintGroup = hint.gameObject.AddComponent<CanvasGroup>();
            GameEvents.localDamaged += OnLocalDamaged;
            GameEvents.guardStruck += OnGuardStruck;
        }

        protected override void OnDestroy()
        {
            GameEvents.localDamaged -= OnLocalDamaged;
            GameEvents.guardStruck -= OnGuardStruck;
            base.OnDestroy();
        }

        void OnLocalDamaged(DamageInfo damage)
        {
            if (isOpen && (damage.attackerKind == AttackerKind.Enemy || damage.attackerKind == AttackerKind.Player)) Close();
        }

        void OnGuardStruck(Vector3 direction, HollowGuardEvent what)
        {
            if (isOpen && what != HollowGuardEvent.Ready) Close();
        }

        public void Show(string id, bool isFresh)
        {
            PaperInfo found = SecretPapers.Find(id);
            if (found == null) return;
            if (isOpen) Close();
            info = found;
            fresh = isFresh;
            Open();
        }

        protected override void OnOpened()
        {
            transform.SetAsLastSibling();
            Clear();
            if (info == null) return;
            sheet = PaperSheet.Build(stage, info);
            tilt = info.style == PaperStyle.Note ? 2.2f : info.style == PaperStyle.Label ? -1.6f : info.style == PaperStyle.Letter || info.style == PaperStyle.Transcript ? -1.1f : 0.5f;
            hint.text = UiKit.Colored("<b>" + info.title + "</b>", UiTheme.text) + "      " + (fresh ? "Guardado em Arquivos      " : string.Empty) + (GameInput.usingPad ? "Voltar: fechar" : "Clique ou Esc: fechar");
            shown = 0f;
            Pose();
            Sfx.Play(SfxId.PaperOpen);
            if (fresh) Sfx.Play(SfxId.PaperFound);
        }

        protected override void OnClosed()
        {
            Sfx.Play(SfxId.PaperClose);
            Clear();
        }

        void Clear()
        {
            if (sheet != null && sheet.rect != null) Destroy(sheet.rect.gameObject);
            sheet = null;
        }

        void Update()
        {
            if (shown >= 1f) return;
            shown = Mathf.Min(1f, shown + Mathf.Min(Time.unscaledDeltaTime, 0.05f) / riseSeconds);
            Pose();
        }

        void Pose()
        {
            if (sheet == null) return;
            float inverse = 1f - shown;
            float eased = 1f - inverse * inverse * inverse;
            sheet.rect.anchoredPosition = new Vector2(0f, Mathf.Lerp(-520f, sheet.backed ? -14f : 0f, eased));
            sheet.rect.localEulerAngles = new Vector3(0f, 0f, Mathf.Lerp(-7f, tilt, eased));
            float natural = sheet.backed ? 0.94f : 1f;
            float tall = (sheet.rect.sizeDelta.y + (sheet.backed ? backReach : info.style == PaperStyle.Contract ? 60f : 0f)) * natural;
            float fit = Mathf.Min(1f, Mathf.Max(200f, rect.rect.height - frameReach) / tall);
            sheet.rect.localScale = Vector3.one * Mathf.Lerp(0.82f, 1f, eased) * natural * fit;
            Color color = shade.color;
            color.a = 0.95f * eased;
            shade.color = color;
            hintGroup.alpha = Mathf.InverseLerp(0.6f, 1f, shown);
        }
    }
}
