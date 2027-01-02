using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public enum MinimapMode
    {
        Rotating,
        North,
        Off
    }

    public partial class HudMinimap : MonoBehaviour, IHudElement
    {
        const string modeKey = "minimapMode";
        static readonly string[] modeNames = { "Gira com você", "Norte fixo", "Desligado" };

        public float diameter = 236f;
        public float margin = 24f;
        public float viewRadius = 85f;

        public static readonly Color bedColor = new Color(0.45f, 0.7f, 1f, 1f);
        public static readonly Color allyBedColor = new Color(0.36f, 0.56f, 0.8f, 0.85f);
        public static readonly Color flagColor = new Color(1f, 0.86f, 0.4f, 1f);
        public static readonly Color bagColor = new Color(1f, 0.62f, 0.32f, 1f);
        public static readonly Color bossColor = new Color(0.95f, 0.16f, 0.18f, 1f);

        class Blip
        {
            public RectTransform rect;
            public Image icon;
            public RectTransform pointer;
            public Image pointerIcon;
            public TextMeshProUGUI glyph;
            public string shownGlyph;
            public Color shownColor;
            public bool shown = true;
            public bool pointing = true;
            public Vector2 place;
            public float turn;
        }

        class Reach
        {
            public Image area;
            public Vector2 place;
            public float size;
        }

        Hud hud;
        RectTransform root;
        RectTransform mapRect;
        RawImage mapImage;
        RawImage chartImage;
        RectTransform overlay;
        RectTransform north;
        RectTransform arrow;
        readonly List<Blip> places = new List<Blip>();
        readonly List<Blip> allies = new List<Blip>();
        readonly List<Blip> homes = new List<Blip>();
        readonly List<Blip> bags = new List<Blip>();
        readonly List<Blip> altars = new List<Blip>();
        readonly List<Blip> bosses = new List<Blip>();
        readonly List<Reach> reaches = new List<Reach>();
        Vector2 northPlace;
        float mapTurn;
        float arrowTurn;
        MapDefinition builtMap;
        int builtSeed = int.MinValue;
        MinimapMode mode;
        float heading;
        float cosine = 1f;
        float sine;
        Vector3 origin;
        float scale;
        float clock;
        bool shown = true;

        public static MinimapMode savedMode
        {
            get => (MinimapMode)Mathf.Clamp(Prefs.GetInt(modeKey, 0), 0, modeNames.Length - 1);
            set => Prefs.SetInt(modeKey, (int)value);
        }

        public static string ModeName(MinimapMode value) => modeNames[(int)value];
        public bool isShown => shown;
        public int visibleAllies { get; private set; }
        public int edgeAllies { get; private set; }

        public void Build(Hud owner)
        {
            hud = owner;
            mode = savedMode;
            var middle = new Vector2(0.5f, 0.5f);
            root = UiKit.CreateRect("Root", transform);
            UiKit.Place(root, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(margin, -margin), new Vector2(diameter, diameter));
            Image disc = UiKit.Panel(root, "Disc", new Color(0.1f, 0.24f, 0.32f, 1f), false);
            disc.sprite = MapIcons.circleSprite;
            UiKit.Stretch(disc.rectTransform);
            disc.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            RectTransform chartRect = UiKit.CreateRect("Chart", disc.transform);
            UiKit.Place(chartRect, middle, middle, Vector2.zero, new Vector2(diameter, diameter));
            chartImage = chartRect.gameObject.AddComponent<RawImage>();
            chartImage.raycastTarget = false;
            chartImage.enabled = false;
            mapRect = UiKit.CreateRect("Map", disc.transform);
            UiKit.Place(mapRect, middle, middle, Vector2.zero, new Vector2(diameter, diameter));
            mapImage = mapRect.gameObject.AddComponent<RawImage>();
            mapImage.raycastTarget = false;
            mapImage.enabled = false;
            Image frame = UiKit.Panel(root, "Frame", new Color(0.07f, 0.08f, 0.1f, 1f), false);
            frame.sprite = MapIcons.frameSprite;
            UiKit.Stretch(frame.rectTransform, -3f, -3f, -3f, -3f);
            overlay = UiKit.CreateRect("Blips", root);
            UiKit.Stretch(overlay);
            TextMeshProUGUI letter = UiCoreStyle.OutlinedText(root, "North", "N", UiTheme.smallSize, UiTheme.accent, TextAlignmentOptions.Center);
            letter.fontStyle = FontStyles.Bold;
            north = letter.rectTransform;
            UiKit.Place(north, middle, middle, Vector2.zero, new Vector2(24f, 22f));
            north.SetSiblingIndex(overlay.GetSiblingIndex());
            Image self = UiKit.Panel(root, "Self", UiTheme.accent, false);
            self.sprite = MapIcons.arrowSprite;
            arrow = self.rectTransform;
            UiKit.Place(arrow, middle, middle, Vector2.zero, new Vector2(20f, 20f));
        }

        public void SetMode(MinimapMode value)
        {
            mode = value;
            savedMode = value;
        }

        Blip CreateBlip(Sprite sprite, float size, Color color, string glyph)
        {
            var middle = new Vector2(0.5f, 0.5f);
            var blip = new Blip { shownColor = color, shownGlyph = glyph };
            blip.rect = UiKit.CreateRect("Blip", overlay);
            UiKit.Place(blip.rect, middle, middle, Vector2.zero, new Vector2(size, size));
            blip.pointer = UiKit.CreateRect("Pointer", blip.rect);
            UiKit.Place(blip.pointer, middle, middle, Vector2.zero, new Vector2(size, size));
            blip.pointerIcon = UiKit.Panel(blip.pointer, "Tip", color, false);
            blip.pointerIcon.sprite = MapIcons.arrowSprite;
            UiKit.Place(blip.pointerIcon.rectTransform, middle, middle, new Vector2(0f, size * 0.62f), new Vector2(size * 0.62f, size * 0.62f));
            Image back = UiKit.Panel(blip.rect, "Back", new Color(0f, 0f, 0f, 0.6f), false);
            back.sprite = sprite;
            UiKit.Stretch(back.rectTransform, -1.5f, -1.5f, -1.5f, -1.5f);
            blip.icon = UiKit.Panel(blip.rect, "Icon", color, false);
            blip.icon.sprite = sprite;
            UiKit.Stretch(blip.icon.rectTransform);
            blip.glyph = UiKit.Label(blip.rect, "Glyph", glyph, Mathf.Max(9f, size * 0.62f), new Color(0.06f, 0.06f, 0.08f, 1f), TextAlignmentOptions.Midline);
            blip.glyph.fontStyle = FontStyles.Bold;
            blip.glyph.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.Stretch(blip.glyph.rectTransform);
            Hide(blip);
            Point(blip, false, 0f);
            return blip;
        }

        Blip BlipAt(List<Blip> list, int index, Sprite sprite, float size, Color color, string glyph)
        {
            while (list.Count <= index) list.Add(CreateBlip(sprite, size, color, glyph));
            return list[index];
        }

        static void Style(Blip blip, Color color, string glyph)
        {
            if (blip.shownColor != color)
            {
                blip.shownColor = color;
                blip.icon.color = color;
                blip.pointerIcon.color = color;
            }
            if (blip.shownGlyph == glyph) return;
            blip.shownGlyph = glyph;
            blip.glyph.text = glyph;
        }

        static void Hide(Blip blip)
        {
            if (!blip.shown) return;
            blip.shown = false;
            blip.rect.gameObject.SetActive(false);
        }

        static void HideFrom(List<Blip> list, int start)
        {
            for (int i = start; i < list.Count; i++) Hide(list[i]);
        }

        static void Point(Blip blip, bool pointing, float angle)
        {
            if (blip.pointing != pointing)
            {
                blip.pointing = pointing;
                blip.pointer.gameObject.SetActive(pointing);
            }
            if (pointing) Turn(blip.pointer, ref blip.turn, angle);
        }

        static void Turn(RectTransform rect, ref float shown, float angle)
        {
            if (Mathf.Abs(shown - angle) < 0.01f) return;
            shown = angle;
            rect.localRotation = Quaternion.Euler(0f, 0f, angle);
        }

        void Update()
        {
            PlayerAgent local = Game.localPlayer;
            TerrainGenerator terrain = Game.terrain;
            bool show = mode != MinimapMode.Off && hud != null && hud.isVisible && local != null && terrain != null && terrain.isGenerated;
            if (show != shown)
            {
                shown = show;
                root.gameObject.SetActive(show);
            }
            if (!show) return;
            clock += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (terrain.map != builtMap || terrain.seed != builtSeed || mapImage.texture == null) Bind(terrain);
            float facing = HudProjection.Heading(HudProjection.LocalCamera(), local);
            heading = mode == MinimapMode.Rotating ? facing : 0f;
            float radians = heading * Mathf.Deg2Rad;
            cosine = Mathf.Cos(radians);
            sine = Mathf.Sin(radians);
            origin = local.transform.position;
            scale = diameter * 0.5f / viewRadius;
            Vector2 center = terrain.WorldToMap01(origin);
            Vector2 edge = terrain.WorldToMap01(origin + Vector3.right * viewRadius);
            float half = edge.x - center.x;
            chartImage.uvRect = new Rect(center.x - half, center.y - half, half * 2f, half * 2f);
            mapImage.uvRect = terrain.LandCrop(chartImage.uvRect);
            Turn(mapRect, ref mapTurn, heading);
            chartImage.rectTransform.localRotation = mapRect.localRotation;
            Turn(arrow, ref arrowTurn, heading - facing);
            float ring = diameter * 0.5f - 11f;
            UiKit.Move(north, ref northPlace, new Vector2(-sine * ring, cosine * ring));
            UpdatePlaces();
            UpdateAltars();
            UpdateHomes(local);
            UpdateBags(local);
            UpdateMarks();
            UpdateAllies(local);
            UpdateBoss();
            UpdateSupplies();
            UpdateAurora();
        }

        void Bind(TerrainGenerator terrain)
        {
            builtMap = terrain.map;
            builtSeed = terrain.seed;
            mapImage.texture = terrain.BuildMapTexture(TerrainGenerator.mapResolution);
            mapImage.enabled = mapImage.texture != null;
            chartImage.texture = terrain.chartTexture;
            chartImage.enabled = chartImage.texture != null;
        }

        bool Place(Blip blip, Vector3 world, bool clamp, out float angle)
        {
            float dx = world.x - origin.x;
            float dz = world.z - origin.z;
            float x = (dx * cosine - dz * sine) * scale;
            float y = (dx * sine + dz * cosine) * scale;
            float limit = diameter * 0.5f - 12f;
            float distance = Mathf.Sqrt(x * x + y * y);
            bool outside = distance > limit;
            angle = 0f;
            if (outside && !clamp)
            {
                Hide(blip);
                return false;
            }
            if (outside)
            {
                float factor = limit / distance;
                x *= factor;
                y *= factor;
                angle = Mathf.Atan2(-x, y) * Mathf.Rad2Deg;
            }
            if (!blip.shown)
            {
                blip.shown = true;
                blip.rect.gameObject.SetActive(true);
            }
            UiKit.Move(blip.rect, ref blip.place, new Vector2(x, y));
            return outside;
        }

        void Track(Blip blip, Vector3 world)
        {
            bool outside = Place(blip, world, true, out float angle);
            Point(blip, outside, angle);
        }

        void UpdatePlaces()
        {
            IReadOnlyList<PoiInfo> pois = Game.pois != null ? Game.pois.pois : null;
            int count = pois != null ? pois.Count : 0;
            for (int i = 0; i < count; i++)
            {
                PoiInfo poi = pois[i];
                Blip blip = BlipAt(places, i, MapIcons.circleSprite, 15f, MapIntel.KindColor(poi), MapIntel.KindGlyph(poi));
                Style(blip, MapIntel.KindColor(poi), MapIntel.KindGlyph(poi));
                Place(blip, poi.position, false, out _);
            }
            HideFrom(places, count);
        }

        void ShowReach(int index, ClaimFlag flag)
        {
            var middle = new Vector2(0.5f, 0.5f);
            while (reaches.Count <= index)
            {
                Image area = UiKit.Panel(mapRect.parent, "Reach", new Color(flagColor.r, flagColor.g, flagColor.b, 0.8f), false);
                area.sprite = MapIcons.reachSprite;
                UiKit.Place(area.rectTransform, middle, middle, Vector2.zero, Vector2.zero);
                reaches.Add(new Reach { area = area });
            }
            float dx = flag.transform.position.x - origin.x;
            float dz = flag.transform.position.z - origin.z;
            var place = new Vector2(dx * cosine - dz * sine, dx * sine + dz * cosine) * scale;
            float size = flag.radius * 2f * scale;
            bool near = place.magnitude < (diameter + size) * 0.5f;
            Reach reach = reaches[index];
            UiKit.SetActive(reach.area, near);
            if (!near) return;
            UiKit.Move(reach.area.rectTransform, ref reach.place, place);
            if (reach.size == size) return;
            reach.size = size;
            reach.area.rectTransform.sizeDelta = new Vector2(size, size);
        }

        void UpdateHomes(PlayerAgent local)
        {
            int used = 0;
            int claimed = 0;
            BuildingSystem building = Game.building;
            if (building != null)
            {
                IReadOnlyList<ClaimFlag> flags = building.claimFlags;
                for (int i = 0; i < flags.Count; i++)
                {
                    ClaimFlag flag = flags[i];
                    if (flag == null || !flag.isActiveClaim || !BuildingSystem.IsAlly(flag.structure, local)) continue;
                    Home(used++, flag.transform.position, flagColor, "▲", false);
                    ShowReach(claimed++, flag);
                }
                IReadOnlyList<Bed> beds = building.allBeds;
                for (int i = 0; i < beds.Count; i++)
                {
                    Bed bed = beds[i];
                    if (bed == null || !bed.isUsable || !NetText.SameName(bed.assignedName, local.displayName)) continue;
                    Home(used++, bed.transform.position, bedColor, "⌂", true);
                }
            }
            HideFrom(homes, used);
            for (int i = claimed; i < reaches.Count; i++) UiKit.SetActive(reaches[i].area, false);
        }

        void Home(int index, Vector3 position, Color color, string glyph, bool tracked)
        {
            Blip blip = BlipAt(homes, index, MapIcons.diamondSprite, 20f, color, glyph);
            Style(blip, color, glyph);
            if (tracked) Track(blip, position);
            else
            {
                Place(blip, position, false, out _);
                Point(blip, false, 0f);
            }
        }

        void UpdateBags(PlayerAgent local)
        {
            int used = 0;
            IReadOnlyList<DeathBag> all = DeathBag.all;
            for (int i = 0; i < all.Count; i++)
            {
                DeathBag bag = all[i];
                if (bag == null || !bag.BelongsTo(local)) continue;
                Track(BlipAt(bags, used, MapIcons.circleSprite, 18f, bagColor, "×"), bag.transform.position);
                used++;
            }
            HideFrom(bags, used);
        }

        void UpdateAllies(PlayerAgent local)
        {
            int used = 0;
            int outsideCount = 0;
            GroupManager groups = Game.groups;
            if (groups != null)
            {
                for (int i = 0; i < Game.players.Count; i++)
                {
                    PlayerAgent player = Game.players[i];
                    if (player == null || player == local || !player.IsSpawned || !groups.AreAllies(local, player)) continue;
                    Blip blip = BlipAt(allies, used, MapIcons.circleSprite, 20f, UiTheme.good, string.Empty);
                    Style(blip, player.isAlive ? groups.ColorOf(player) : UiTheme.textDim, player.isAlive ? InitialOf(player) : "†");
                    bool outside = Place(blip, player.transform.position, true, out float angle);
                    if (outside) outsideCount++;
                    float turn = outside ? angle : heading - player.transform.eulerAngles.y;
                    Point(blip, outside || player.isAlive, turn);
                    used++;
                }
            }
            visibleAllies = used;
            edgeAllies = outsideCount;
            HideFrom(allies, used);
        }

        readonly Dictionary<char, string> initials = new Dictionary<char, string>();

        string InitialOf(PlayerAgent player)
        {
            string name = player.displayName;
            char letter = char.ToUpperInvariant(string.IsNullOrEmpty(name) ? '?' : name[0]);
            if (!initials.TryGetValue(letter, out string text))
            {
                text = letter.ToString();
                initials.Add(letter, text);
            }
            return text;
        }

        void UpdateBoss()
        {
            IReadOnlyList<BossBase> list = BossBase.all;
            int used = 0;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] == null || !list[i].IsSpawned || !list[i].isAlive || list[i].unmarked) continue;
                Blip blip = BlipAt(bosses, used++, MapIcons.circleSprite, 26f, bossColor, "!");
                Track(blip, list[i].transform.position);
                blip.icon.rectTransform.localScale = Vector3.one * (1f + 0.12f * Mathf.Sin(clock * 5f));
            }
            if (BossDirector.TryShowDom(Game.localPlayer, out Enemy dom))
            {
                Blip blip = BlipAt(bosses, used++, MapIcons.circleSprite, 26f, bossColor, "!");
                Track(blip, dom.transform.position);
            }
            HideFrom(bosses, used);
        }

        void UpdateAltars()
        {
            IReadOnlyList<ChallengeAltar> list = ChallengeAltar.all;
            for (int i = 0; i < list.Count; i++)
            {
                Blip blip = BlipAt(altars, i, MapIcons.diamondSprite, 18f, MapIntel.altarColor, "3");
                Style(blip, list[i].phase == AltarState.Cooling ? MapIntel.altarDimColor : MapIntel.altarColor, "3");
                Place(blip, list[i].transform.position, false, out _);
            }
            HideFrom(altars, list.Count);
        }
    }
}
