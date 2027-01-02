using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public partial class HudCompass : MonoBehaviour, IHudElement
    {
        public float stripWidth = 660f;
        public float stripHeight = 46f;
        public float visibleDegrees = 180f;
        public float poiRange = 150f;
        public float top = 14f;
        public float bossBarWidth = 720f;
        const float bossBarHeight = 30f;
        const float markSide = 8f;
        const float markSpan = 46f;
        const float labelStart = 54f;

        static readonly string[] directionNames = { "N", "NE", "L", "SE", "S", "SO", "O", "NO" };
        static readonly Color dayColor = new Color(1f, 0.8f, 0.3f, 1f);
        static readonly Color nightColor = new Color(0.72f, 0.8f, 1f, 1f);

        class Mark
        {
            public RectTransform rect;
            public bool shown;
            public float rise;
            public Vector2 place;
        }

        class PoiMark
        {
            public RectTransform rect;
            public Image diamond;
            public TextMeshProUGUI distance;
            public TextMeshProUGUI label;
            public PoiKind kind;
            public int shownMeters = int.MinValue;
            public bool focused;
            public bool shown;
            public bool compact;
            public bool flipped;
            public bool wanted;
            public float width;
            public float away;
            public string measured;
            public Vector2 place;
        }

        Hud hud;
        RectTransform strip;
        RectTransform track;
        readonly List<Mark> ticks = new List<Mark>();
        readonly List<float> tickAngles = new List<float>();
        readonly List<PoiMark> poiMarks = new List<PoiMark>();
        readonly List<PoiMark> allyMarks = new List<PoiMark>();
        readonly List<PoiMark> bossMarks = new List<PoiMark>();
        readonly List<Vector2> spans = new List<Vector2>();
        readonly List<int> nearby = new List<int>();
        BossBase shownBoss;
        RectTransform clockRow;
        TextMeshProUGUI clockLabel;
        RectTransform sunRect;
        Image sun;
        Image moonShadow;
        TextMeshProUGUI statusLabel;
        RectTransform bossRoot;
        UiCoreTween bossTween;
        HudSlot bossSlot;
        TextMeshProUGUI bossName;
        Image bossFill;
        Image bossTrail;
        int shownDay = int.MinValue;
        int shownMinute = int.MinValue;
        int shownNight = -1;
        int shownBossDays = int.MinValue;
        int shownSafe = -1;
        int shownPvp = -1;
        string shownLoose;
        bool bossShown;
        float bossTrailValue = 1f;
        float bossIntro;
        float safeTimer;
        bool safeZone;
        float clock;
        string shownBossName;
        bool visible = true;

        public void Build(Hud owner)
        {
            hud = owner;
            BuildStrip();
            BuildClock();
            BuildBoss();
        }

        void BuildStrip()
        {
            Image background = UiKit.Panel(transform, "Strip", new Color(0f, 0f, 0f, 0.42f), false);
            strip = background.rectTransform;
            UiKit.Place(strip, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -top), new Vector2(stripWidth, stripHeight));
            UiKit.Outline(strip, UiTheme.border, 1f);
            track = UiKit.CreateRect("Track", strip);
            UiKit.Stretch(track, 2f, 2f, 1f, 1f);
            track.gameObject.AddComponent<RectMask2D>();
            for (int i = 0; i < 24; i++)
            {
                float angle = i * 15f;
                bool cardinal = i % 6 == 0;
                bool named = i % 3 == 0;
                RectTransform tick;
                if (named)
                {
                    string text = directionNames[i / 3];
                    TextMeshProUGUI letter = UiCoreStyle.OutlinedText(track, "Dir" + text, text, cardinal ? UiTheme.bodySize : UiTheme.smallSize, i == 0 ? UiTheme.accent : cardinal ? UiTheme.text : UiTheme.textDim, TextAlignmentOptions.Center);
                    letter.fontStyle = FontStyles.Bold;
                    tick = letter.rectTransform;
                    UiKit.Place(tick, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(40f, 26f));
                }
                else
                {
                    Image line = UiKit.Panel(track, "Tick" + i, new Color(1f, 1f, 1f, 0.45f), false);
                    tick = line.rectTransform;
                    UiKit.Place(tick, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(2f, 8f));
                }
                ticks.Add(new Mark { rect = tick, shown = true, rise = named ? 3f : 0f });
                tickAngles.Add(angle);
            }
            Image bottomMarker = UiKit.Panel(strip, "CenterBottom", UiTheme.accent, false);
            UiKit.Place(bottomMarker.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(3f, 10f));
            Image topMarker = UiKit.Panel(strip, "CenterTop", UiTheme.accent, false);
            UiKit.Place(topMarker.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(3f, 6f));
        }

        void BuildClock()
        {
            clockRow = UiKit.CreateRect("Clock", transform);
            UiKit.Place(clockRow, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -top - stripHeight - 6f), new Vector2(520f, 30f));
            clockLabel = UiCoreStyle.Line(UiCoreStyle.Text(clockRow, "Text", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Center));
            clockLabel.fontStyle = FontStyles.Bold;
            UiKit.Stretch(clockLabel.rectTransform);
            sun = UiKit.Panel(clockRow, "Sun", dayColor, false);
            sun.sprite = UiCoreStyle.circleSprite;
            sunRect = sun.rectTransform;
            UiKit.Place(sunRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-90f, 0f), new Vector2(18f, 18f));
            moonShadow = UiKit.Panel(sunRect, "Shadow", new Color(0.07f, 0.08f, 0.1f, 1f), false);
            moonShadow.sprite = UiCoreStyle.circleSprite;
            UiKit.Place(moonShadow.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(5f, 4f), new Vector2(15f, 15f));
            moonShadow.enabled = false;
            statusLabel = UiCoreStyle.Line(UiCoreStyle.Text(transform, "Status", string.Empty, UiTheme.smallSize, UiTheme.textSoft, TextAlignmentOptions.Center));
            UiKit.Place(statusLabel.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -top - stripHeight - 36f), new Vector2(760f, 24f));
        }

        void BuildBoss()
        {
            bossRoot = UiKit.CreateRect("Boss", transform);
            UiKit.Place(bossRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(bossBarWidth, bossBarHeight));
            Image frame = UiKit.Panel(bossRoot, "Frame", new Color(0f, 0f, 0f, 0.62f), false);
            UiKit.Stretch(frame.rectTransform);
            UiKit.Outline(frame.rectTransform, new Color(1f, 0.4f, 0.35f, 0.5f), 1f);
            bossTrail = UiKit.Panel(frame.rectTransform, "Trail", new Color(1f, 0.85f, 0.75f, 0.8f), false);
            bossTrail.type = Image.Type.Filled;
            bossTrail.fillMethod = Image.FillMethod.Horizontal;
            UiKit.Stretch(bossTrail.rectTransform, 2f, 2f, 2f, 2f);
            bossFill = UiKit.Panel(frame.rectTransform, "Fill", new Color(0.72f, 0.14f, 0.13f, 1f), false);
            bossFill.type = Image.Type.Filled;
            bossFill.fillMethod = Image.FillMethod.Horizontal;
            UiKit.Stretch(bossFill.rectTransform, 2f, 2f, 2f, 2f);
            bossName = UiCoreStyle.Line(UiCoreStyle.OutlinedText(bossRoot, "Name", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Center));
            bossName.fontStyle = FontStyles.Bold;
            bossName.characterSpacing = 5f;
            UiKit.Stretch(bossName.rectTransform);
            bossTween = UiCoreTween.Attach(bossRoot, 0.25f);
            bossSlot = hud.stack.Add(HudZone.Alerts, bossRoot, 0, UiTheme.gapLarge, bossTween);
            bossTween.Hide();
        }

        void Update()
        {
            bool show = hud != null && hud.isVisible && Game.localPlayer != null;
            if (show != visible)
            {
                visible = show;
                strip.gameObject.SetActive(show);
                clockRow.gameObject.SetActive(show);
                statusLabel.gameObject.SetActive(show);
            }
            if (!show)
            {
                if (bossShown) SetBossShown(false);
                return;
            }
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            clock += dt;
            PlayerAgent player = Game.localPlayer;
            Camera camera = HudProjection.LocalCamera();
            float heading = HudProjection.Heading(camera, player);
            UpdateTicks(heading);
            spans.Clear();
            UpdateBossMarks(player, heading);
            UpdateSupplyMarks(player, heading);
            UpdateAllies(player, heading);
            UpdateMapMarks(player, heading);
            UpdatePois(player, heading);
            UpdateClock();
            UpdateStatus(player, dt);
            UpdateBoss(dt);
        }

        void UpdateTicks(float heading)
        {
            float pixels = stripWidth / visibleDegrees;
            float limit = stripWidth * 0.5f - 12f;
            for (int i = 0; i < ticks.Count; i++)
            {
                Mark mark = ticks[i];
                float x = Mathf.DeltaAngle(heading, tickAngles[i]) * pixels;
                bool show = Mathf.Abs(x) <= limit;
                if (show != mark.shown)
                {
                    mark.shown = show;
                    mark.rect.gameObject.SetActive(show);
                }
                if (show) UiKit.Move(mark.rect, ref mark.place, new Vector2(x, mark.rise));
            }
        }

        void UpdatePois(PlayerAgent player, float heading)
        {
            PoiGenerator generator = Game.pois;
            IReadOnlyList<PoiInfo> pois = generator != null && Game.worldReady ? generator.pois : null;
            int count = pois != null ? pois.Count : 0;
            while (poiMarks.Count < count) poiMarks.Add(CreatePoiMark());
            float pixels = stripWidth / visibleDegrees;
            float limit = stripWidth * 0.5f - 16f;
            Vector3 position = player.transform.position;
            nearby.Clear();
            for (int i = 0; i < poiMarks.Count; i++)
            {
                PoiMark mark = poiMarks[i];
                mark.wanted = false;
                if (i >= count) continue;
                PoiInfo poi = pois[i];
                float dx = poi.position.x - position.x;
                float dz = poi.position.z - position.z;
                mark.away = Mathf.Sqrt(dx * dx + dz * dz);
                if (mark.away > poiRange || mark.away <= Mathf.Max(8f, poi.radius * 0.5f)) continue;
                int at = nearby.Count;
                while (at > 0 && poiMarks[nearby[at - 1]].away > mark.away) at--;
                nearby.Insert(at, i);
            }
            int focus = -1;
            float best = 9f;
            for (int k = 0; k < nearby.Count; k++)
            {
                float delta = BearingTo(pois[nearby[k]].position, position, heading);
                if (Mathf.Abs(delta) >= best || Touches(delta * pixels, markSpan)) continue;
                best = Mathf.Abs(delta);
                focus = nearby[k];
            }
            if (focus >= 0)
            {
                PoiMark mark = poiMarks[focus];
                float x = BearingTo(pois[focus].position, position, heading) * pixels;
                if (mark.measured != pois[focus].name)
                {
                    mark.measured = pois[focus].name;
                    mark.width = UiCoreStyle.Measure(mark.label, mark.measured).x;
                }
                bool named = !Touches(x, labelStart + mark.width);
                ShowPoi(mark, pois[focus], x, named ? labelStart + mark.width : markSpan);
                if (!named) focus = -1;
            }
            for (int k = 0; k < nearby.Count; k++)
            {
                PoiMark mark = poiMarks[nearby[k]];
                PoiInfo poi = pois[nearby[k]];
                float x = BearingTo(poi.position, position, heading) * pixels;
                if (!mark.wanted && Mathf.Abs(x) <= limit && !Touches(x, markSpan)) ShowPoi(mark, poi, x, markSpan);
            }
            for (int i = 0; i < poiMarks.Count; i++)
            {
                PoiMark mark = poiMarks[i];
                if (mark.wanted != mark.shown)
                {
                    mark.shown = mark.wanted;
                    mark.rect.gameObject.SetActive(mark.shown);
                }
                bool focused = i == focus;
                if (focused == mark.focused) continue;
                mark.focused = focused;
                mark.label.text = focused ? pois[i].name : string.Empty;
            }
        }

        static float BearingTo(Vector3 target, Vector3 from, float heading) => Mathf.DeltaAngle(heading, Mathf.Atan2(target.x - from.x, target.z - from.z) * Mathf.Rad2Deg);

        void ShowPoi(PoiMark mark, PoiInfo poi, float x, float width)
        {
            if (mark.kind != poi.kind || !mark.shown) mark.diamond.color = MapIntel.KindColor(poi.kind);
            mark.kind = poi.kind;
            mark.wanted = true;
            UiKit.Move(mark.rect, ref mark.place, new Vector2(x, -2f));
            spans.Add(new Vector2(x - markSide, x + width));
            int meters = Mathf.RoundToInt(mark.away);
            if (meters == mark.shownMeters) return;
            mark.shownMeters = meters;
            mark.distance.SetText("{0}m", meters);
        }

        void UpdateBossMarks(PlayerAgent local, float heading)
        {
            IReadOnlyList<BossBase> bosses = BossBase.all;
            while (bossMarks.Count < bosses.Count)
            {
                PoiMark created = CreatePoiMark();
                created.diamond.color = UiTheme.bad;
                bossMarks.Add(created);
            }
            float pixels = stripWidth / visibleDegrees;
            float limit = stripWidth * 0.5f - 16f;
            for (int i = 0; i < bossMarks.Count; i++)
            {
                PoiMark mark = bossMarks[i];
                BossBase boss = i < bosses.Count ? bosses[i] : null;
                bool show = boss != null && boss.IsSpawned && boss.isAlive && !boss.unmarked;
                if (show)
                {
                    Vector3 offset = boss.transform.position - local.transform.position;
                    float x = Mathf.Clamp(BearingTo(boss.transform.position, local.transform.position, heading) * pixels, -limit, limit);
                    UiKit.Move(mark.rect, ref mark.place, new Vector2(x, -2f));
                    Flip(mark, x > limit - markSpan);
                    bool covered = Touches(mark.flipped ? x - markSpan : x, markSpan);
                    if (mark.compact != covered)
                    {
                        mark.compact = covered;
                        mark.distance.enabled = !covered;
                    }
                    spans.Add(covered ? new Vector2(x - markSide, x + markSide) : mark.flipped ? new Vector2(x - markSpan, x + markSide) : new Vector2(x - markSide, x + markSpan));
                    int meters = Mathf.RoundToInt(new Vector2(offset.x, offset.z).magnitude);
                    if (meters != mark.shownMeters)
                    {
                        mark.shownMeters = meters;
                        mark.distance.SetText("{0}m", meters);
                    }
                    mark.diamond.rectTransform.localScale = Vector3.one * (1.35f + 0.15f * Mathf.Sin(clock * 4f));
                }
                if (show == mark.shown) continue;
                mark.shown = show;
                mark.rect.gameObject.SetActive(show);
            }
        }

        void UpdateAllies(PlayerAgent local, float heading)
        {
            GroupManager groups = Game.groups;
            float pixels = stripWidth / visibleDegrees;
            float limit = stripWidth * 0.5f - 16f;
            Vector3 position = local.transform.position;
            int used = 0;
            for (int i = 0; groups != null && i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || player == local || !player.IsSpawned || !player.isAlive || !groups.AreAllies(local, player)) continue;
                Vector3 offset = player.transform.position - position;
                offset.y = 0f;
                float distance = offset.magnitude;
                float delta = Mathf.DeltaAngle(heading, Mathf.Atan2(offset.x, offset.z) * Mathf.Rad2Deg);
                float x = delta * pixels;
                if (distance < 3f || Mathf.Abs(x) > limit) continue;
                if (used >= allyMarks.Count) allyMarks.Add(CreateAllyMark());
                PoiMark mark = allyMarks[used++];
                UiKit.Move(mark.rect, ref mark.place, new Vector2(x, -2f));
                Color color = groups.ColorOf(player);
                if (mark.diamond.color != color)
                {
                    mark.diamond.color = color;
                    mark.label.color = color;
                }
                if (mark.label.text != player.displayName)
                {
                    mark.label.text = player.displayName;
                    mark.width = UiCoreStyle.Measure(mark.label, player.displayName).x;
                    mark.distance.rectTransform.anchoredPosition = new Vector2(mark.width + 9f, 0f);
                }
                bool compact = Touches(x, mark.width + 50f);
                if (mark.compact != compact)
                {
                    mark.compact = compact;
                    mark.label.enabled = !compact;
                    mark.distance.enabled = !compact;
                }
                spans.Add(new Vector2(x - 8f, x + (compact ? 8f : mark.width + 50f)));
                int meters = Mathf.RoundToInt(distance);
                if (meters != mark.shownMeters)
                {
                    mark.shownMeters = meters;
                    mark.distance.SetText("{0}m", meters);
                }
                if (mark.shown) continue;
                mark.shown = true;
                mark.rect.gameObject.SetActive(true);
            }
            for (int i = used; i < allyMarks.Count; i++)
            {
                if (!allyMarks[i].shown) continue;
                allyMarks[i].shown = false;
                allyMarks[i].rect.gameObject.SetActive(false);
            }
        }

        bool Touches(float x, float width)
        {
            for (int i = 0; i < spans.Count; i++)
            {
                if (x - 6f < spans[i].y && x + width > spans[i].x) return true;
            }
            return false;
        }

        static void Flip(PoiMark mark, bool left)
        {
            if (mark.flipped == left) return;
            mark.flipped = left;
            mark.distance.alignment = left ? TextAlignmentOptions.Right : TextAlignmentOptions.Left;
            UiKit.Place(mark.distance.rectTransform, new Vector2(left ? 0f : 1f, 0.5f), new Vector2(left ? 1f : 0f, 0.5f), new Vector2(left ? -3f : 3f, 0f), new Vector2(48f, 16f));
        }

        PoiMark CreateAllyMark()
        {
            PoiMark mark = CreatePoiMark();
            mark.label.rectTransform.anchoredPosition = new Vector2(4f, 0f);
            mark.diamond.sprite = UiCoreStyle.circleSprite;
            mark.diamond.rectTransform.sizeDelta = new Vector2(11f, 11f);
            mark.label.fontStyle = FontStyles.Bold;
            mark.label.richText = false;
            return mark;
        }

        PoiMark CreatePoiMark()
        {
            var mark = new PoiMark();
            mark.rect = UiKit.CreateRect("Poi", track);
            UiKit.Place(mark.rect, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(12f, 14f));
            mark.diamond = UiKit.Panel(mark.rect, "Diamond", Color.white, false);
            UiKit.Place(mark.diamond.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(8f, 8f));
            mark.diamond.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            mark.distance = UiCoreStyle.Line(UiCoreStyle.OutlinedText(mark.rect, "Distance", string.Empty, UiTheme.tinySize, UiTheme.text, TextAlignmentOptions.Left));
            UiKit.Place(mark.distance.rectTransform, new Vector2(1f, 0.5f), new Vector2(0f, 0.5f), new Vector2(3f, 0f), new Vector2(48f, 16f));
            mark.label = UiCoreStyle.Line(UiCoreStyle.OutlinedText(mark.rect, "Name", string.Empty, UiTheme.tinySize, UiTheme.accent, TextAlignmentOptions.Left));
            UiKit.Place(mark.label.rectTransform, new Vector2(1f, 0.5f), new Vector2(0f, 0.5f), new Vector2(48f, 0f), new Vector2(200f, 16f));
            mark.rect.gameObject.SetActive(false);
            return mark;
        }

        void UpdateClock()
        {
            WorldState world = Game.world;
            if (world == null)
            {
                if (shownDay != int.MinValue)
                {
                    shownDay = int.MinValue;
                    clockLabel.text = string.Empty;
                }
                return;
            }
            bool night = world.isNight;
            float minutes = (night ? 1080f : 360f) + Mathf.Clamp01(world.phase01) * 720f;
            int total = Mathf.FloorToInt(minutes) % 1440;
            int day = world.day.Value;
            if (day != shownDay || total != shownMinute)
            {
                shownDay = day;
                shownMinute = total;
                clockLabel.SetText("Dia {0}  ·  {1:00}:{2:00}", day, total / 60, total % 60);
                float textWidth = clockLabel.preferredWidth;
                sunRect.anchoredPosition = new Vector2(-textWidth * 0.5f - 16f, 0f);
            }
            int nightFlag = night ? 1 : 0;
            if (nightFlag == shownNight) return;
            shownNight = nightFlag;
            sun.color = night ? nightColor : dayColor;
            moonShadow.enabled = night;
        }

        void UpdateStatus(PlayerAgent player, float dt)
        {
            safeTimer -= dt;
            if (safeTimer <= 0f)
            {
                safeTimer = 0.25f;
                safeZone = Game.pois != null && Game.pois.IsSafeZone(player.transform.position);
            }
            WorldState world = Game.world;
            int bossDays = world != null ? world.daysUntilBoss : int.MinValue;
            int safe = safeZone ? 1 : 0;
            int pvp = world != null && world.pvp.Value ? 1 : 0;
            BossBase loose = Game.bosses != null ? Game.bosses.activeBoss : null;
            string looseName = loose == null ? null : loose == shownBoss ? string.Empty : loose.displayName;
            if (bossDays == shownBossDays && safe == shownSafe && pvp == shownPvp && looseName == shownLoose) return;
            shownLoose = looseName;
            shownBossDays = bossDays;
            shownSafe = safe;
            shownPvp = pvp;
            string text = string.Empty;
            if (world != null)
            {
                if (looseName != null) text = looseName.Length > 0 ? UiKit.Colored(looseName + " à solta", UiTheme.bad) : string.Empty;
                else if (bossDays <= 0) text = UiKit.Colored("Chefe hoje!", UiTheme.bad);
                else if (bossDays == 1) text = UiKit.Colored("Chefe amanhã!", new Color(1f, 0.6f, 0.45f, 1f));
                else text = "Chefe em " + bossDays + " dias";
            }
            if (safeZone) text = Join(text, UiKit.Colored("ZONA SEGURA", UiTheme.good));
            if (world != null && pvp == 0) text = Join(text, UiKit.Colored("PvP desligado", UiTheme.info));
            statusLabel.text = text;
        }

        static string Join(string a, string b) => string.IsNullOrEmpty(a) ? b : a + "   ·   " + b;

        void UpdateBoss(float dt)
        {
            BossDirector director = Game.bosses;
            var boss = director != null ? director.HudBoss(Game.localPlayer) : null;
            Enemy dom = null;
            bool active = boss != null || BossDirector.TryShowDom(Game.localPlayer, out dom);
            shownBoss = boss;
            if (active != bossShown) SetBossShown(active);
            if (!active) return;
            string title = boss != null ? boss.displayName : dom.displayName;
            if (title != shownBossName)
            {
                shownBossName = title;
                bossName.text = string.IsNullOrEmpty(title) ? "CHEFE" : title.ToUpperInvariant();
            }
            float health = Mathf.Clamp01(boss != null ? boss.health01 : dom.health01);
            bossIntro = Mathf.Min(1f, bossIntro + dt / 1.2f);
            float shown = Mathf.Min(health, 1f - (1f - bossIntro) * (1f - bossIntro));
            UiKit.Fill(bossFill, shown);
            if (shown >= bossTrailValue) bossTrailValue = shown;
            else bossTrailValue = Mathf.MoveTowards(bossTrailValue, shown, dt * 0.35f);
            UiKit.Fill(bossTrail, bossTrailValue);
        }

        void SetBossShown(bool show)
        {
            bossShown = show;
            bossSlot.Show(show, bossBarHeight);
            if (show)
            {
                bossIntro = 0f;
                bossTrailValue = 0f;
                shownBossName = null;
                bossTween.In(new Vector2(0f, 20f));
            }
            else
            {
                bossTween.Out(new Vector2(0f, 20f), true);
            }
        }
    }
}
