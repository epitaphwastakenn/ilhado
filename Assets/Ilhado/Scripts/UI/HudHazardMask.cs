using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public partial class HudHazard
    {
        const float breakTime = 1.25f;
        const float breathTime = 3.2f;
        static readonly Color maskPanelColor = new Color(0.05f, 0.075f, 0.08f, 0.8f);
        static readonly int wearId = Shader.PropertyToID("_Wear");
        static readonly int breakId = Shader.PropertyToID("_Break");
        static readonly int breathId = Shader.PropertyToID("_Breath");
        static readonly int fogId = Shader.PropertyToID("_Fog");
        static readonly int gloomId = Shader.PropertyToID("_Gloom");
        static readonly int showId = Shader.PropertyToID("_Show");
        static readonly int aspectId = Shader.PropertyToID("_Aspect");
        static readonly Color glyphDark = new Color(0.05f, 0.075f, 0.08f, 1f);
        static readonly Vector2 half = new Vector2(0.5f, 0.5f);
        static readonly float[] cracks = { 0f, 0.3f, 0.62f, 0.86f };

        RectTransform maskPanel;
        CanvasGroup maskGroup;
        HudSlot maskSlot;
        Image maskFill;
        Image maskIcon;
        readonly Image[] filters = new Image[2];
        TextMeshProUGUI maskLabel;
        TextMeshProUGUI maskClock;
        Material visorMaterial;
        float wear;
        float left;
        float breaking = -1f;
        float fogged;
        int clockShown = -1;
        int labelShown = -1;
        int heardStage = -1;
        int heardSecond = int.MaxValue;

        public bool isMaskShown => maskGroup != null && maskGroup.alpha > 0.5f;
        public string maskText => maskClock != null ? maskClock.text : string.Empty;
        public string maskTitle => maskLabel != null ? maskLabel.text : string.Empty;
        public float maskFill01 => maskFill != null ? maskFill.fillAmount : 0f;
        public string adviceText => advice != null ? advice.text : string.Empty;
        public float wear01 => wear;
        public bool isBreaking => breaking >= 0f;

        void BuildMask()
        {
            Image background = UiKit.Panel(transform, "GasMask", maskPanelColor, false);
            maskPanel = background.rectTransform;
            UiKit.Place(maskPanel, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, size);
            maskSlot = hud.stack.Add(HudZone.Hotbar, maskPanel, 6);
            UiKit.Outline(maskPanel, new Color(1f, 1f, 1f, 0.16f), 1f);
            maskGroup = maskPanel.gameObject.AddComponent<CanvasGroup>();
            maskGroup.alpha = 0f;
            maskIcon = Glyph(maskPanel, "Icon", new Vector2(25f, 1f), new Vector2(29f, 32f), Color.white, new Vector2(0f, 0.5f));
            RectTransform face = maskIcon.rectTransform;
            Glyph(face, "Visor", new Vector2(0f, 4.5f), new Vector2(23f, 13f), glyphDark, half);
            Glyph(face, "Shine", new Vector2(5f, 6.5f), new Vector2(6f, 4f), new Color(1f, 1f, 1f, 0.55f), half);
            Glyph(face, "Valve", new Vector2(0f, -8.5f), new Vector2(9f, 9f), glyphDark, half);
            for (int side = -1; side <= 1; side += 2)
            {
                filters[(side + 1) / 2] = Glyph(face, "Filter", new Vector2(side * 13f, -8f), new Vector2(13f, 13f), Color.white, half);
                Glyph(face, "FilterHole", new Vector2(side * 13f, -8f), new Vector2(7f, 7f), glyphDark, half);
            }
            maskLabel = UiCoreStyle.Line(UiKit.Label(maskPanel, "Label", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Left));
            maskLabel.fontStyle = FontStyles.Bold;
            UiKit.Place(maskLabel.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(50f, -5f), new Vector2(200f, 22f));
            maskClock = UiCoreStyle.Line(UiKit.Label(maskPanel, "Clock", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Right));
            maskClock.fontStyle = FontStyles.Bold;
            UiKit.Place(maskClock.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-12f, -5f), new Vector2(80f, 22f));
            Image bar = UiKit.Bar(maskPanel, "Bar", UiTheme.good, out maskFill);
            RectTransform rect = bar.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = Vector2.zero;
            rect.offsetMin = new Vector2(50f, 7f);
            rect.offsetMax = new Vector2(-12f, 17f);
        }

        static Image Glyph(RectTransform parent, string name, Vector2 position, Vector2 size, Color color, Vector2 anchor)
        {
            Image image = UiKit.Panel(parent, name, color, false);
            image.sprite = UiCoreStyle.circleSprite;
            UiKit.Place(image.rectTransform, anchor, half, position, size);
            return image;
        }

        void DressVisor()
        {
            GasMaskLibrary library = GasMaskLibrary.instance;
            if (library == null || library.visor == null) return;
            visorMaterial = new Material(library.visor) { name = "VisorDaMascara" };
            visor.material = visorMaterial;
        }

        void OnDestroy()
        {
            if (visorMaterial != null) Destroy(visorMaterial);
        }

        public void Shatter()
        {
            breaking = 0f;
            heardStage = -1;
        }

        void ShowMask(ItemStack worn, bool near, bool exposed, bool clean, float dt)
        {
            bool wanted = near && !worn.isEmpty;
            float visible = Mathf.MoveTowards(maskGroup.alpha, wanted ? 1f : 0f, dt * (wanted ? 5f : 2f));
            if (visible != maskGroup.alpha) maskGroup.alpha = visible;
            maskSlot.Show(visible > 0f, size.y);
            if (!wanted)
            {
                heardStage = -1;
                return;
            }
            float real = GasMask.Left(worn);
            left = heardStage < 0 || real > left || left - real > 2f ? real : Mathf.Max(real - 0.5f, left - (exposed ? dt : 0f));
            float left01 = Mathf.Clamp01(left / GasMask.life);
            bool low = left <= GasMask.warning;
            bool blink = low && exposed && Mathf.Repeat(clock * (left < 10f ? 4f : 2.2f), 1f) < 0.5f;
            UiKit.Fill(maskFill, left01);
            maskFill.color = blink ? Color.white : GasMask.Tone(left01);
            maskLabel.color = low ? (blink ? Color.white : UiTheme.bad) : clean ? UiTheme.good : UiTheme.text;
            maskClock.color = maskLabel.color;
            int kind = clean ? 1 : low ? 2 : 0;
            if (kind != labelShown)
            {
                labelShown = kind;
                maskLabel.text = kind == 1 ? "Máscara parada" : kind == 2 ? "Máscara quebrando" : "Máscara de gás";
            }
            int second = Mathf.CeilToInt(left - 0.05f);
            if (second != clockShown)
            {
                clockShown = second;
                maskClock.text = GasMask.Clock(left);
            }
            maskIcon.color = maskFill.color;
            for (int i = 0; i < filters.Length; i++) filters[i].color = maskFill.color;
            Listen(GasMask.Stage(left), second, exposed);
        }

        void Listen(int stage, int second, bool exposed)
        {
            if (heardStage < 0)
            {
                heardStage = stage;
                heardSecond = second;
                return;
            }
            if (stage > heardStage)
            {
                Sfx.Play(SfxId.MaskCrack, 0.6f + 0.13f * stage);
                if (stage == GasMask.stages)
                {
                    Sfx.Play(SfxId.MaskWarning);
                    GameEvents.Notify("Máscara quebrando: 30 segundos.", UiTheme.bad);
                }
            }
            else if (exposed && second < heardSecond && (second == 10 || second == 5 || second == 2)) Sfx.Play(SfxId.MaskCrack, 0.7f, 1.12f);
            heardStage = stage;
            heardSecond = second;
        }

        void ShowVisor(PlayerAgent player, float dt)
        {
            if (breaking >= 0f)
            {
                breaking += dt / breakTime;
                if (breaking >= 1f || mask >= 0.99f && breaking > 0.6f)
                {
                    breaking = -1f;
                    wear = 0f;
                }
            }
            bool falling = breaking >= 0f && SeesVisor(player);
            bool shown = visorMaterial != null && player != null && (mask > 0.001f || falling);
            if (visor.enabled != shown) visor.enabled = shown;
            if (!shown) return;
            float target = falling ? 1f : WearOf(left);
            wear = mask < 0.05f && !falling ? target : Mathf.MoveTowards(wear, target, dt * 0.9f);
            float phase = Mathf.Repeat(clock / breathTime, 1f);
            float breath = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.44f, 0.72f, phase)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.78f, 1f, phase)));
            float effort = player.vitals != null ? 1f - player.vitals.stamina01 : 0f;
            fogged = Mathf.MoveTowards(fogged, Mathf.Lerp(0.22f, 0.5f, effort) + 0.4f * wear, dt * 0.2f);
            Rect screen = visor.rectTransform.rect;
            visorMaterial.SetFloat(showId, falling ? 1f : Mathf.SmoothStep(0f, 1f, mask));
            visorMaterial.SetFloat(breakId, falling ? breaking : 0f);
            visorMaterial.SetFloat(wearId, wear);
            visorMaterial.SetFloat(breathId, breath);
            visorMaterial.SetFloat(fogId, fogged);
            visorMaterial.SetFloat(gloomId, DeadzoneAtmosphere.GloomAt(player.transform.position));
            visorMaterial.SetFloat(aspectId, screen.height > 1f ? screen.width / screen.height : 1.7778f);
        }

        static bool SeesVisor(PlayerAgent player) => player != null && player.cameraRig != null && player.cameraRig.isActive && !player.cameraRig.isThirdPerson;

        static float WearOf(float seconds)
        {
            int stage = GasMask.Stage(seconds);
            float from = cracks[stage];
            if (stage < GasMask.stages) return from;
            return Mathf.Lerp(1f, from, seconds / GasMask.warning);
        }
    }
}
