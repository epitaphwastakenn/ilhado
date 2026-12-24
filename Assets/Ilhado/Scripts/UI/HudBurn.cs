using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class HudBurn : MonoBehaviour, IHudElement, IHudLayer
    {
        enum Advice
        {
            None,
            Drop,
            Roll,
            Rolling,
            Leave,
            Water
        }

        static readonly Color flameColor = new Color(1f, 0.47f, 0.1f, 1f);
        static readonly Color hotColor = new Color(1f, 0.86f, 0.42f, 1f);
        static readonly Color panelColor = new Color(0.07f, 0.018f, 0.008f, 0.97f);
        static readonly int sceneId = Shader.PropertyToID("_Scene");
        static readonly int seenId = Shader.PropertyToID("_Seen");
        static readonly int cropId = Shader.PropertyToID("_Crop");
        static readonly int aspectId = Shader.PropertyToID("_Aspect");
        static readonly int clockId = Shader.PropertyToID("_Clock");
        static readonly int powerId = Shader.PropertyToID("_Power");
        static readonly int flamesId = Shader.PropertyToID("_Flames");
        static readonly int pulseId = Shader.PropertyToID("_Pulse");
        static readonly int burstId = Shader.PropertyToID("_Burst");
        static readonly int calmId = Shader.PropertyToID("_Calm");
        static readonly int swayId = Shader.PropertyToID("_Sway");

        const float swayLimit = 0.5f;
        const float longest = 8f;
        const float hintScale = 1.08f;

        public Vector2 size = new Vector2(520f, 94f);

        Hud hud;
        HudSlot slot;
        CanvasGroup group;
        RectTransform panel;
        Image layer;
        Image fill;
        TextMeshProUGUI title;
        UiHints hints;
        Material material;
        readonly List<string> pairs = new List<string>(4);
        readonly List<Image> edges = new List<Image>();
        Advice advice = Advice.None;
        int adviceVersion = -1;
        float clock;
        float calm;
        float sway;
        float heading;
        float full;
        float shownLeft;
        int warmFrames = 2;
        bool headed;

        public bool isLayerShown => layer != null && layer.enabled;
        public bool isPanelShown => group != null && group.alpha > 0.5f;
        public string titleText => title != null ? title.text : string.Empty;
        public string adviceText => string.Join(" ", pairs);
        public float sway01 => sway;
        public float calm01 => calm;

        public bool isEmpty => !layer.enabled && !panel.gameObject.activeSelf;

        public void Build(Hud owner)
        {
            hud = owner;
            transform.SetAsFirstSibling();
            layer = UiKit.Panel(transform, "Flames", Color.white, false);
            layer.sprite = null;
            UiKit.Stretch(layer.rectTransform);
            layer.enabled = false;
            Image background = UiKit.Panel(transform, "Burning", panelColor, false);
            panel = background.rectTransform;
            UiKit.Place(panel, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, size);
            slot = hud.stack.Add(HudZone.Hotbar, panel, 8);
            UiKit.Outline(panel, flameColor, 2f);
            foreach (Transform edge in panel) edges.Add(edge.GetComponent<Image>());
            group = panel.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            title = UiCoreStyle.Line(UiKit.Label(panel, "Title", string.Empty, UiTheme.bodySize, hotColor, TextAlignmentOptions.Center));
            title.fontStyle = FontStyles.Bold;
            title.characterSpacing = 3f;
            UiKit.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -8f), new Vector2(size.x - 20f, 28f));
            hints = UiHints.Create(panel);
            hints.rectTransform.anchoredPosition = new Vector2(0f, 25f);
            hints.rectTransform.localScale = new Vector3(hintScale, hintScale, 1f);
            Image bar = UiKit.Bar(panel, "Bar", flameColor, out fill);
            RectTransform rect = bar.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = Vector2.zero;
            rect.offsetMin = new Vector2(12f, 7f);
            rect.offsetMax = new Vector2(-12f, 18f);
            panel.gameObject.SetActive(false);
        }

        void OnDestroy()
        {
            if (material != null) Destroy(material);
        }

        void Update()
        {
            FireView view = FireView.current;
            float power = view != null && hud != null && hud.isVisible ? view.selfPower : 0f;
            if (power <= 0f && group.alpha <= 0f && !layer.enabled && (warmFrames == 0 || view == null)) return;
            float dt = Mathf.Min(Time.deltaTime, 0.1f);
            PlayerAgent player = Game.localPlayer;
            ShowLayer(view, player, power, dt);
            ShowPanel(view, player, power, Mathf.Min(Time.unscaledDeltaTime, 0.1f));
        }

        void ShowLayer(FireView view, PlayerAgent player, float power, float dt)
        {
            bool warming = power <= 0f && view != null && warmFrames > 0 && player != null;
            bool shown = (power > 0f || warming) && Dress();
            if (layer.enabled != shown) layer.enabled = shown;
            if (!shown)
            {
                headed = false;
                return;
            }
            if (warming) warmFrames--;
            Follow(player, dt);
            PixelRenderer pixels = Game.pixels;
            RenderTexture scene = pixels != null ? pixels.target : null;
            bool seen = scene != null && scene.IsCreated();
            Rect crop = seen && pixels.display != null ? pixels.display.uvRect : new Rect(0f, 0f, 1f, 1f);
            Vector2 grid = seen ? new Vector2(scene.width, scene.height) : new Vector2(Mathf.Max(1, Screen.width), Mathf.Max(1, Screen.height));
            Rect area = layer.rectTransform.rect;
            if (seen) material.SetTexture(sceneId, scene);
            material.SetFloat(seenId, seen ? 1f : 0f);
            material.SetVector(cropId, new Vector4(crop.width, crop.height, grid.x, grid.y));
            material.SetFloat(aspectId, area.height > 1f ? area.width / area.height : 1.7778f);
            material.SetFloat(clockId, clock);
            material.SetFloat(powerId, power);
            material.SetFloat(flamesId, view.selfEyes01);
            material.SetFloat(pulseId, view.selfPulse);
            material.SetFloat(burstId, view.selfBurst * view.selfBurst);
            material.SetFloat(calmId, calm);
            material.SetVector(swayId, new Vector4(sway, 0f, 0f, 0f));
        }

        bool Dress()
        {
            if (material != null) return true;
            FireLibrary library = FireLibrary.instance;
            if (library == null || library.burnScreen == null) return false;
            material = new Material(library.burnScreen) { name = "FogoNaTela" };
            layer.material = material;
            return true;
        }

        void Follow(PlayerAgent player, float dt)
        {
            float pace = 0f;
            float lean = 0f;
            float aim = 0f;
            if (player != null && player.cameraRig != null && player.cameraRig.worldCamera != null)
            {
                Transform view = player.cameraRig.worldCamera.transform;
                float yaw = view.eulerAngles.y;
                float turn = headed && dt > 0.0001f ? Mathf.DeltaAngle(heading, yaw) / dt : 0f;
                heading = yaw;
                headed = true;
                bool seated = player.seat != null && player.seat.isSeated;
                Vector3 pull = player.motor != null && !seated ? view.InverseTransformDirection(player.motor.velocity) : Vector3.zero;
                pace = Mathf.Clamp01(pull.magnitude / 7f);
                lean = Mathf.Clamp(-turn * 0.0021f - pull.x * 0.06f, -swayLimit, swayLimit);
                if (player.weapon != null) aim = player.weapon.isScoped ? 1f : player.weapon.aimBlend * 0.6f;
            }
            clock = Mathf.Repeat(clock + dt * (1f + 0.4f * pace), 640f);
            sway = Mathf.Lerp(sway, lean, 1f - Mathf.Exp(-7f * dt));
            calm = Mathf.MoveTowards(calm, aim, dt * 5f);
        }

        void ShowPanel(FireView view, PlayerAgent player, float power, float dt)
        {
            bool burning = power > 0f && view.isSelfBurning && player != null && player.isAlive && !hud.root.anyScreenOpen;
            if (burning != panel.gameObject.activeSelf && (burning || group.alpha <= 0f)) panel.gameObject.SetActive(burning);
            group.alpha = Mathf.MoveTowards(group.alpha, burning ? 1f : 0f, dt * (burning ? 8f : 4f));
            slot.Show(group.alpha > 0f, size.y);
            if (!burning)
            {
                full = 0f;
                return;
            }
            Advise(Read(player));
            float left = view.selfRemaining;
            if (full <= 0f)
            {
                full = Mathf.Clamp(left, 2f, longest);
                shownLeft = left;
            }
            full = Mathf.Clamp(Mathf.Max(full, left), 2f, longest);
            shownLeft = left > shownLeft + 0.6f ? left : Mathf.MoveTowards(shownLeft, left, dt * Mathf.Max(1f, Mathf.Abs(left - shownLeft) * 5f));
            fill.fillAmount = Mathf.Clamp01(shownLeft / full);
            float glow = 0.5f + 0.5f * view.selfPulse;
            bool calming = advice == Advice.Rolling || advice == Advice.Water;
            Color tone = calming ? UiTheme.good : Color.Lerp(flameColor, hotColor, glow);
            title.color = calming ? UiTheme.good : Color.Lerp(hotColor, Color.white, glow);
            fill.color = tone;
            for (int i = 0; i < edges.Count; i++) edges[i].color = tone;
            float beat = calming ? 1f : 1f + 0.035f * glow;
            panel.localScale = new Vector3(beat, beat, 1f);
        }

        static Advice Read(PlayerAgent player)
        {
            if (player.seat != null && player.seat.isSeated) return Advice.Leave;
            PlayerMotor motor = player.motor;
            if (motor == null) return Advice.Drop;
            if (motor.isSwimming || motor.isDiving) return Advice.Water;
            if (!motor.isProne) return Advice.Drop;
            Vector3 pace = motor.velocity;
            pace.y = 0f;
            return pace.sqrMagnitude > 0.2f ? Advice.Rolling : Advice.Roll;
        }

        void Advise(Advice wanted)
        {
            if (wanted == advice && adviceVersion == GameInput.bindingsVersion) return;
            advice = wanted;
            adviceVersion = GameInput.bindingsVersion;
            title.text = wanted == Advice.Rolling || wanted == Advice.Water ? "APAGANDO O FOGO" : "VOCÊ ESTÁ PEGANDO FOGO!";
            pairs.Clear();
            switch (wanted)
            {
                case Advice.Leave: Pair(GameInput.KeyLabel(GameButton.Interact), "Saia e role no chão"); break;
                case Advice.Roll: Pair(GameInput.MoveKeys(), "Role no chão"); break;
                case Advice.Rolling: Pair(string.Empty, "Continue rolando"); break;
                case Advice.Water: Pair(string.Empty, "A água apaga"); break;
                default:
                    Pair(GameInput.KeyLabel(GameButton.Prone), "Deite e role no chão");
                    Pair(string.Empty, "ou entre na água");
                    break;
            }
            hints.Set(pairs);
            foreach (TextMeshProUGUI words in hints.rectTransform.GetComponentsInChildren<TextMeshProUGUI>(true)) words.color = Color.white;
        }

        void Pair(string key, string words)
        {
            pairs.Add(key);
            pairs.Add(words);
        }
    }
}
