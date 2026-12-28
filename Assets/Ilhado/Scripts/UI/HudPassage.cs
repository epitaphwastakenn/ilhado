using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class HudPassage : MonoBehaviour, IHudElement, IHudLayer
    {
        public const float rise = 0.16f;
        const float hold = 0.08f;
        const float fall = 0.72f;
        const float ringLife = 0.7f;
        const float ringDelay = 0.11f;
        const float ringSize = 2400f;
        const float beat = 1.5f;
        const int ringPixels = 256;

        static readonly Color edgeColor = new Color(0.3f, 0.86f, 0.98f, 1f);
        static readonly Color brightColor = new Color(0.86f, 0.99f, 1f, 1f);
        static readonly Color lateColor = new Color(0.42f, 0.62f, 1f, 1f);

        static float wanted;
        static bool struck;

        readonly Image[] rings = new Image[3];
        Hud hud;
        Image edge;
        Image veil;
        float near;
        float age = 10f;
        float clock;

        public static float strength { get; private set; }

        public bool isEmpty => !edge.enabled && !veil.enabled && !rings[0].enabled && !rings[1].enabled && !rings[2].enabled;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            wanted = 0f;
            struck = false;
            strength = 0f;
        }

        public static void Near(float share) => wanted = Mathf.Max(wanted, Mathf.Clamp01(share));

        public static void Cross() => struck = true;

        public void Build(Hud owner)
        {
            hud = owner;
            edge = UiKit.Panel(transform, "Edge", edgeColor, false);
            edge.sprite = UiCoreStyle.radialSprite;
            UiKit.Stretch(edge.rectTransform);
            edge.enabled = false;
            veil = UiKit.Panel(transform, "Veil", brightColor, false);
            UiKit.Stretch(veil.rectTransform);
            veil.enabled = false;
            Sprite sprite = RingSprite();
            for (int i = 0; i < rings.Length; i++)
            {
                rings[i] = UiKit.Panel(transform, "Ring" + i, i == 1 ? lateColor : brightColor, false);
                rings[i].sprite = sprite;
                UiKit.Place(rings[i].rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(ringSize, ringSize));
                rings[i].enabled = false;
            }
        }

        void OnDisable() => EarVeil.Dull(0f);

        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            if (struck) age = 0f;
            else age += dt;
            struck = false;
            near = Mathf.MoveTowards(near, wanted, dt * (wanted > near ? 2.5f : 1.6f));
            wanted = 0f;
            clock += dt * Mathf.Lerp(0.7f, beat, near);
            bool shown = hud != null && hud.isVisible && Game.localPlayer != null && Game.localPlayer.isAlive;
            float flash = age < rise ? Mathf.SmoothStep(0f, 1f, age / rise) : 1f - Mathf.SmoothStep(0f, 1f, (age - rise - hold) / fall);
            strength = shown ? flash : 0f;
            EarVeil.Dull(shown ? Mathf.Max(near * 0.85f, flash) : 0f);
            float pulse = 0.55f + 0.45f * Mathf.Sin(clock * Mathf.PI * 2f);
            Paint(edge, edgeColor, shown ? Mathf.Max(near * near * 0.5f * pulse, flash * 0.8f) : 0f);
            Paint(veil, Color.Lerp(lateColor, brightColor, flash), shown ? flash * flash * 0.94f : 0f);
            for (int i = 0; i < rings.Length; i++)
            {
                float t = (age - rise * 0.4f - i * ringDelay) / ringLife;
                bool alive = shown && t > 0f && t < 1f;
                if (alive) rings[i].rectTransform.localScale = Vector3.one * Mathf.Lerp(0.12f, 1.5f, 1f - (1f - t) * (1f - t));
                Paint(rings[i], i == 1 ? lateColor : brightColor, alive ? (1f - t) * 0.6f : 0f);
            }
        }

        static void Paint(Image image, Color color, float alpha)
        {
            bool visible = alpha > 0.004f;
            if (image.enabled != visible) image.enabled = visible;
            if (!visible) return;
            color.a = alpha;
            image.color = color;
        }

        static Sprite RingSprite()
        {
            var texture = new Texture2D(ringPixels, ringPixels, TextureFormat.RGBA32, false) { name = "UiRing", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var pixels = new Color32[ringPixels * ringPixels];
            float half = ringPixels * 0.5f;
            for (int y = 0; y < ringPixels; y++)
            {
                for (int x = 0; x < ringPixels; x++)
                {
                    float dx = (x + 0.5f - half) / half;
                    float dy = (y + 0.5f - half) / half;
                    float radius = Mathf.Sqrt(dx * dx + dy * dy);
                    float inner = Mathf.InverseLerp(0.62f, 0.93f, radius);
                    float outer = Mathf.InverseLerp(0.985f, 0.93f, radius);
                    pixels[y * ringPixels + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(inner * inner * inner * outer * 255f));
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0f, 0f, ringPixels, ringPixels), new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
