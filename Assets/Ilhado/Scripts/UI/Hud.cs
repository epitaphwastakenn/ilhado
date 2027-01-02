using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public interface IHudElement
    {
        void Build(Hud hud);
    }

    public interface IHudLayer
    {
        bool isEmpty { get; }
    }

    [DisallowMultipleComponent]
    public class Hud : MonoBehaviour
    {
        public UiRoot root { get; private set; }
        public RectTransform rect { get; private set; }
        public HudVignette vignette { get; private set; }
        public HudXRay xray { get; private set; }
        public Nameplates nameplates { get; private set; }
        public DamageNumbers damageNumbers { get; private set; }
        public Crosshair crosshair { get; private set; }
        public HudPrompt prompt { get; private set; }
        public HudCompass compass { get; private set; }
        public HudBanner banner { get; private set; }
        public HudOmen omen { get; private set; }
        public KillFeed killFeed { get; private set; }
        public ChatBox chat { get; private set; }
        public HudBars bars { get; private set; }
        public Hotbar hotbar { get; private set; }
        public HudWeapon weaponPanel { get; private set; }
        public Notifications notifications { get; private set; }
        public HudStatus status { get; private set; }
        public HudMinimap minimap { get; private set; }
        public HudGroup groupHints { get; private set; }
        public HudBreath breath { get; private set; }
        public HudVehicle vehicle { get; private set; }
        public HudWeather weather { get; private set; }
        public HudAurora aurora { get; private set; }
        public HudStack stack { get; private set; }
        public HudHazard hazard { get; private set; }
        public HudBurn burn { get; private set; }
        public HudGains gains { get; private set; }

        class Layer
        {
            public Canvas canvas;
            public IHudLayer element;
            public bool status;
            public bool shown = true;
        }

        readonly List<Layer> layers = new List<Layer>();

        public bool headless => root != null && root.headless;
        public bool isVisible => root != null && root.inGame && !root.headless;
        public bool showGameplay => isVisible && !UiFocus.isActive && !UiFocus.captive;
        public bool canSpeak => isVisible && !root.anyScreenOpen;
        public bool tabbedScreen => root.inventory != null && root.inventory.isOpen || root.map != null && root.map.isOpen || root.group != null && root.group.isOpen;
        public float noticeCenter => tabbedScreen ? 150f : 0f;
        public float noticeTop => 11f;

        public void Build(UiRoot owner)
        {
            root = owner;
            rect = (RectTransform)transform;
            layers.Clear();
            stack = gameObject.AddComponent<HudStack>();
            stack.Build(this);
            Add<HudGlare>("Glare", rect);
            Add<HudPassage>("Passage", rect);
            vignette = Add<HudVignette>("Vignette", rect);
            xray = Add<HudXRay>("XRay", rect);
            gameObject.AddComponent<QuickMark>().Build(this);
            nameplates = Add<Nameplates>("Nameplates", rect);
            Add<SpeechBubbles>("Falas", rect);
            damageNumbers = Add<DamageNumbers>("DamageNumbers", rect);
            crosshair = Add<Crosshair>("Crosshair", rect);
            Add<HudGrenade>("Grenade", rect);
            prompt = Add<HudPrompt>("Prompt", rect);
            compass = Add<HudCompass>("Compass", rect);
            banner = Add<HudBanner>("Banner", rect);
            omen = Add<HudOmen>("Omen", rect);
            Add<HudDecree>("Decree", rect);
            Add<HudCaptive>("Captive", rect);
            killFeed = Add<KillFeed>("KillFeed", rect);
            chat = Add<ChatBox>("Chat", rect);
            bars = Add<HudBars>("Vitals", rect);
            hotbar = Add<Hotbar>("Hotbar", rect);
            weaponPanel = Add<HudWeapon>("Weapon", rect);
            status = Add<HudStatus>("Status", rect);
            Add<HudMeal>("Refeicao", rect);
            HudBounty bounty = Add<HudBounty>("Bounty", rect);
            HudFamily family = Add<HudFamily>("Family", rect);
            minimap = Add<HudMinimap>("Minimap", rect);
            breath = Add<HudBreath>("Breath", rect);
            Add<HudParachute>("Parachute", rect);
            Add<HudFishing>("Fishing", rect);
            Add<HudMount>("Mount", rect);
            Add<HudPets>("Pets", rect);
            aurora = Add<HudAurora>("Aurora", rect);
            vehicle = Add<HudVehicle>("Vehicle", rect);
            weather = Add<HudWeather>("Weather", rect);
            hazard = Add<HudHazard>("Hazard", rect);
            burn = Add<HudBurn>("Burn", rect);
            gains = Add<HudGains>("Gains", rect);
            groupHints = Add<HudGroup>("GroupHints", owner.noticesCanvas != null ? owner.noticesCanvas.transform : rect);
            Transform noticeLayer = owner.noticesCanvas != null ? owner.noticesCanvas.transform : rect;
            notifications = Add<Notifications>("Notifications", noticeLayer);
            AddStatusCanvas(bars);
            AddStatusCanvas(hotbar);
            AddStatusCanvas(weaponPanel);
            AddStatusCanvas(status);
            AddStatusCanvas(bounty);
            AddStatusCanvas(family);
            AddStatusCanvas(compass);
            AddStatusCanvas(minimap);
            AddStatusCanvas(breath);
            AddStatusCanvas(vehicle);
            AddStatusCanvas(weather);
            AddStatusCanvas(gains);
        }

        void AddStatusCanvas(MonoBehaviour element)
        {
            if (element == null || !element.TryGetComponent(out Canvas canvas)) return;
            for (int i = 0; i < layers.Count; i++)
            {
                if (layers[i].canvas != canvas) continue;
                layers[i].status = true;
                return;
            }
            layers.Add(new Layer { canvas = canvas, status = true });
        }

        void LateUpdate()
        {
            bool hide = root != null && root.anyScreenOpen;
            for (int i = 0; i < layers.Count; i++)
            {
                Layer layer = layers[i];
                bool show = !(hide && layer.status) && (layer.element == null || !layer.element.isEmpty);
                if (show == layer.shown) continue;
                layer.shown = show;
                if (layer.canvas != null) layer.canvas.enabled = show;
            }
        }

        public void SetVisible(bool visible)
        {
            if (gameObject.activeSelf != visible) gameObject.SetActive(visible);
        }

        public void Notify(string text, Color color)
        {
            if (notifications != null) notifications.Show(text, color);
        }

        public void ResetTransient()
        {
            if (damageNumbers != null) damageNumbers.Clear();
            if (vignette != null) vignette.Clear();
            if (crosshair != null) crosshair.Clear();
            if (xray != null) xray.Clear();
            if (gains != null) gains.Clear();
        }

        T Add<T>(string name, Transform parent) where T : MonoBehaviour, IHudElement
        {
            RectTransform child = UiKit.CreateRect(name, parent);
            UiKit.Stretch(child);
            Canvas canvas = child.gameObject.AddComponent<Canvas>();
            T element = child.gameObject.AddComponent<T>();
            element.Build(this);
            if (parent == rect && element is IHudLayer layer) layers.Add(new Layer { canvas = canvas, element = layer });
            return element;
        }
    }
}
