using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    [DisallowMultipleComponent]
    public sealed class MenuStage : MonoBehaviour
    {
        public const float warmth = 0.92f;
        public const float phase = 0.075f;
        public static readonly Color shade = new Color(0.9f, 0.98f, 1.12f, 1f);
        const float dissolve = 2.6f;
        const float arrival = 1.8f;
        const float orbitShare = 0.5f;
        const float floating = 0.05f;

        readonly List<MenuView> views = new List<MenuView>();
        readonly List<MenuBeach> beaches = new List<MenuBeach>();
        MenuCamp camp;
        ResourceRequest request;
        RawImage veil;
        RenderTexture frozen;
        Vector3 campSpot;
        Vector3 campFacing;
        bool campPlanned;
        int sights;
        int composed = -1;
        int index;
        float clock;
        float orbit;
        float fading;

        public static MenuStage current { get; private set; }
        public static float orbitSpeed => Game.session != null ? Game.session.menuOrbitSpeed * orbitShare : 0f;

        public IReadOnlyList<MenuView> all => views;
        public IReadOnlyList<MenuBeach> shores => beaches;
        public bool isReady => views.Count > 0;
        public bool isAloft => views.Count == 0 || views[index].aloft;
        public MenuView now => views[index];
        public bool held { get; set; }
        public bool hurried { get; set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => current = null;

        void Awake()
        {
            current = this;
            if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null) request = Resources.LoadAsync<MenuCamp>(MenuCamp.resourcePath);
        }

        void OnDestroy()
        {
            Rest();
            if (current == this) current = null;
        }

        public float SunAzimuth(float dayT, float arc) => views[index].sun + 180f - (dayT - 0.5f) * arc;

        public void Rest()
        {
            views.Clear();
            composed = -1;
            index = 0;
            held = false;
            campPlanned = false;
            if (camp != null) Destroy(camp.gameObject);
            camp = null;
            DropVeil();
        }

        public void Drive(Camera view, float deltaTime)
        {
            TerrainGenerator terrain = Game.terrain;
            bool ready = terrain != null && terrain.isGenerated && terrain.map != null;
            if (sights == 0) sights = view.cullingMask;
            int mask = ready ? sights : 0;
            if (view.cullingMask != mask) view.cullingMask = mask;
            if (ready && terrain.generation != composed && Game.world == null && Game.session.state == SessionState.Menu) Compose(terrain);
            else if (views.Count > 0 && (!ready || terrain.generation != composed)) Rest();
            if (views.Count == 0) return;
            float step = Mathf.Min(deltaTime, 0.1f);
            clock += step;
            orbit = Mathf.Repeat(orbit + orbitSpeed * step, 360f);
            if (clock > Length(views[index]) && !held) Show(Following(), dissolve);
            Fade(deltaTime);
            RaiseCamp(terrain);
            Pose(view, terrain);
        }

        float Length(MenuView view) => hurried && !view.aloft ? 15f : view.seconds;

        int Following()
        {
            for (int i = 0; hurried && i < views.Count; i++) if (views[i].aloft) return i;
            return (index + 1) % views.Count;
        }

        public void Show(int next, float seconds)
        {
            if (seconds > 0f) Freeze(seconds);
            else DropVeil();
            index = Mathf.Clamp(next, 0, views.Count - 1);
            clock = 0f;
            if (views[index].aloft)
            {
                MenuView above = views[index];
                above.sun = orbit + orbitSpeed * above.seconds * 0.5f + 180f - 80f;
                views[index] = above;
                hurried = false;
            }
            if (camp != null) camp.Visit(views[index]);
            if (Game.dayNight != null) Game.dayNight.Refresh();
        }

        public void Adopt(MenuBeach beach)
        {
            views[0] = beach.view;
            if (camp != null) camp.Settle(Game.terrain, beach.camp, beach.facing);
            Show(0, 0f);
        }

        void Compose(TerrainGenerator terrain)
        {
            Rest();
            composed = terrain.generation;
            IReadOnlyList<PoiInfo> pois = Game.pois != null ? Game.pois.pois : new PoiInfo[0];
            MenuSpots.Beaches(terrain, pois, beaches);
            campPlanned = beaches.Count > 0;
            if (campPlanned)
            {
                campSpot = beaches[0].camp;
                campFacing = beaches[0].facing;
                views.Add(beaches[0].view);
            }
            views.Add(Aloft());
            for (int i = 0; i < pois.Count; i++) if (pois[i].kind == PoiKind.Landmark && pois[i].name == "Farol" && MenuSpots.TryPlace(terrain, pois[i], 60f, 11f, 8.5f, 46f, out MenuView tower)) views.Add(tower);
            float far = 0f;
            var pier = default(MenuView);
            for (int i = 0; i < pois.Count; i++)
            {
                float gap = campPlanned ? (pois[i].position - campSpot).magnitude : 1f;
                if (pois[i].kind != PoiKind.FishingCamp || gap <= far || !MenuSpots.TryPlace(terrain, pois[i], 46f, 20f, 3.4f, 41f, out MenuView found)) continue;
                far = gap;
                pier = found;
            }
            if (far > 90f) views.Add(pier);
            orbit = 38f;
            Show(0, arrival);
        }

        static MenuView Aloft() => new MenuView { name = "alto", lens = 46f, seconds = 36f, elevation = 15f, gain = 1.25f, ambient = 0.86f, air = 0.3f, aloft = true };

        void RaiseCamp(TerrainGenerator terrain)
        {
            if (!campPlanned || camp != null || request == null || !request.isDone) return;
            var source = request.asset as MenuCamp;
            if (source == null)
            {
                campPlanned = false;
                return;
            }
            camp = Instantiate(source);
            camp.Settle(terrain, campSpot, campFacing);
            camp.Visit(views[index]);
        }

        void Pose(Camera view, TerrainGenerator terrain)
        {
            MenuView now = views[index];
            if (!Mathf.Approximately(view.fieldOfView, now.lens)) view.fieldOfView = now.lens;
            if (now.aloft)
            {
                float radians = orbit * Mathf.Deg2Rad;
                float radius = terrain.islandRadius * 1.24f;
                var place = new Vector3(Mathf.Sin(radians) * radius, Mathf.Max(28f, terrain.maxHeight * 2.05f), Mathf.Cos(radians) * radius);
                view.transform.SetPositionAndRotation(place, Quaternion.LookRotation(Quaternion.Euler(0f, -16f, 0f) * (new Vector3(0f, terrain.maxHeight * -0.1f, 0f) - place)));
                return;
            }
            float along = clock / now.seconds - 0.5f;
            float swell = Time.unscaledTime * 0.9f;
            Vector3 eye = now.eye + now.drift * along + Vector3.up * (Mathf.Sin(swell) * floating);
            view.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(now.target + now.drift * (along * 0.55f) - eye) * Quaternion.Euler(0f, 0f, Mathf.Sin(swell * 0.71f) * 0.22f));
        }

        void Freeze(float seconds)
        {
            PixelRenderer pixels = Game.pixels;
            if (pixels == null || pixels.target == null || pixels.display == null || !pixels.display.isActiveAndEnabled) return;
            DropVeil();
            frozen = new RenderTexture(pixels.target.descriptor) { name = "MenuVeu", filterMode = pixels.target.filterMode, wrapMode = TextureWrapMode.Clamp };
            Graphics.CopyTexture(pixels.target, frozen);
            veil = Instantiate(pixels.display, pixels.display.transform.parent);
            veil.name = "MenuVeu";
            veil.transform.SetSiblingIndex(pixels.display.transform.GetSiblingIndex() + 1);
            veil.texture = frozen;
            fading = seconds;
        }

        void Fade(float deltaTime)
        {
            if (veil == null) return;
            float left = veil.color.a - Mathf.Min(deltaTime, 0.1f) / Mathf.Max(0.1f, fading);
            if (left <= 0f || Game.pixels == null || frozen.width != Game.pixels.renderWidth || frozen.height != Game.pixels.renderHeight)
            {
                DropVeil();
                return;
            }
            veil.color = new Color(1f, 1f, 1f, left);
        }

        void DropVeil()
        {
            if (veil != null) Destroy(veil.gameObject);
            veil = null;
            if (frozen == null) return;
            frozen.Release();
            Destroy(frozen);
            frozen = null;
        }
    }
}
