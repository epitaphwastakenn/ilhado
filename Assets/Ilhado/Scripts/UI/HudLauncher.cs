using System.Collections.Generic;
using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class HudLauncher : MonoBehaviour
    {
        enum Line : byte
        {
            None,
            Broken,
            Flying,
            Empty,
            Load,
            Aim,
            Assume,
            Wait,
            Towed,
            Tipped,
            Moving,
            Roof,
            Raising,
            Reloading,
            Ready,
            ReadyMate
        }

        const float width = 340f;
        const float height = 172f;
        const float stepTop = 50f;
        const float edgeRoom = 120f;
        const float topRoom = 150f;
        const float lowRoom = 190f;
        const float originRoom = 30f;
        const float circleReach = 420f;
        const int stepCount = 4;
        static readonly string[] stepNames = { "ALVO", "PARADO", "ERGUIDO", "LANÇAR" };

        static HudLauncher instance;
        static Sprite missileSprite;

        VehicleLauncher truck;
        VehicleMissile missile;
        RectTransform panel;
        UiCoreTween tween;
        HudSlot slot;
        readonly Image[] icons = new Image[2];
        readonly Image[] rings = new Image[stepCount];
        readonly Image[] links = new Image[stepCount - 1];
        readonly TextMeshProUGUI[] numbers = new TextMeshProUGUI[stepCount];
        readonly TextMeshProUGUI[] names = new TextMeshProUGUI[stepCount];
        TextMeshProUGUI reserveLabel;
        TextMeshProUGUI lineLabel;
        Image lineBack;
        RectTransform mark;
        CanvasGroup markGroup;
        Image markRing;
        TextMeshProUGUI markLabel;
        GroundCircle circle;
        Line shownLine;
        int shownNumber = -1;
        int shownBindings = -1;
        int shownLoaded = -1;
        int shownReserve = -1;
        int shownMark = -1;
        bool shownFlying;
        int reserve;
        float countTimer;
        bool visible;

        public static HudLauncher current => instance;
        public string lineText => lineLabel != null ? lineLabel.text : string.Empty;
        public string markText => markLabel != null && markGroup.alpha > 0f ? markLabel.text : string.Empty;

        public static void Show(VehicleLauncher source)
        {
            if (Game.ui == null || Game.ui.hud == null || Game.ui.hud.headless) return;
            if (instance == null)
            {
                RectTransform rect = UiKit.CreateRect("Launcher", Game.ui.hud.transform);
                UiKit.Stretch(rect);
                rect.gameObject.AddComponent<Canvas>();
                instance = rect.gameObject.AddComponent<HudLauncher>();
                instance.Build();
            }
            instance.truck = source;
            instance.missile = null;
            instance.countTimer = 0f;
            instance.shownLine = Line.None;
        }

        static Sprite Missile()
        {
            if (missileSprite != null) return missileSprite;
            const int wide = 48;
            const int tall = 128;
            const int samples = 4;
            var texture = new Texture2D(wide, tall, TextureFormat.RGBA32, false) { name = "IconeMissil", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[wide * tall];
            for (int i = 0; i < pixels.Length; i++)
            {
                int hits = 0;
                for (int s = 0; s < samples * samples; s++)
                {
                    float x = Mathf.Abs(i % wide + (s % samples + 0.5f) / samples - wide * 0.5f);
                    float y = i / wide + (s / samples + 0.5f) / samples;
                    float body = y > 86f ? 10f * Mathf.Sqrt(Mathf.Max(0f, 1f - (y - 86f) * (y - 86f) / 1600f)) : y > 8f ? 10f : 0f;
                    bool seam = y > 80f && y < 84f;
                    bool fin = y > 6f && y < 44f && x < Mathf.Lerp(22f, 9f, Mathf.InverseLerp(20f, 44f, y)) && y > 6f + (x - 10f) * 0.4f;
                    bool nozzle = y > 2f && y <= 8f && x < 7f;
                    if (!seam && x < body || fin && (x > 12f || y > 8f) || nozzle) hits++;
                }
                pixels[i] = new Color32(255, 255, 255, (byte)(255 * hits / (samples * samples)));
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            missileSprite = Sprite.Create(texture, new Rect(0f, 0f, wide, tall), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            return missileSprite;
        }

        void Build()
        {
            var middle = new Vector2(0.5f, 0.5f);
            var top = new Vector2(0f, 1f);
            mark = UiKit.CreateRect("Alvo", transform);
            UiKit.Place(mark, middle, middle, Vector2.zero, new Vector2(44f, 44f));
            markGroup = mark.gameObject.AddComponent<CanvasGroup>();
            markGroup.alpha = 0f;
            markRing = UiKit.Panel(mark, "Anel", UiTheme.bad, false);
            markRing.sprite = MapIcons.ringSprite;
            UiKit.Stretch(markRing.rectTransform);
            Image core = UiKit.Panel(mark, "Centro", UiTheme.bad, false);
            core.sprite = MapIcons.diamondSprite;
            UiKit.Place(core.rectTransform, middle, middle, Vector2.zero, new Vector2(16f, 16f));
            markLabel = UiCoreStyle.OutlinedText(mark, "Texto", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Center);
            markLabel.fontStyle = FontStyles.Bold;
            UiKit.Place(markLabel.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 1f), new Vector2(0f, -2f), new Vector2(220f, 24f));
            Image background = UiKit.Panel(transform, "Painel", UiTheme.panel, false);
            panel = background.rectTransform;
            UiKit.Place(panel, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-HudStack.edge, HudStack.edge), new Vector2(width, height));
            UiKit.Outline(panel, UiTheme.border);
            TextMeshProUGUI title = UiCoreStyle.Line(UiKit.Label(panel, "Nome", "Míssil Tático", UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Left));
            title.fontStyle = FontStyles.Bold;
            UiKit.Place(title.rectTransform, top, top, new Vector2(16f, -10f), new Vector2(170f, 28f));
            reserveLabel = UiCoreStyle.Line(UiKit.Label(panel, "Reserva", string.Empty, UiTheme.tinySize, UiTheme.textSoft, TextAlignmentOptions.Right));
            UiKit.Place(reserveLabel.rectTransform, Vector2.one, Vector2.one, new Vector2(-66f, -10f), new Vector2(130f, 28f));
            for (int i = 0; i < icons.Length; i++)
            {
                icons[i] = UiKit.Panel(panel, "Missil", UiTheme.accent, false);
                icons[i].sprite = Missile();
                UiKit.Place(icons[i].rectTransform, Vector2.one, Vector2.one, new Vector2(-16f - (1 - i) * 21f, -7f), new Vector2(13.5f, 36f));
            }
            float step = width / stepCount;
            for (int i = 0; i < stepCount; i++)
            {
                float x = step * (i + 0.5f);
                if (i > 0)
                {
                    links[i - 1] = UiKit.Panel(panel, "Ligacao", UiTheme.border, false);
                    UiKit.Place(links[i - 1].rectTransform, top, new Vector2(0.5f, 0.5f), new Vector2(x - step * 0.5f, -stepTop - 16f), new Vector2(step - 38f, 3f));
                }
                rings[i] = UiKit.Panel(panel, "Passo", UiTheme.border, false);
                rings[i].sprite = MapIcons.circleSprite;
                UiKit.Place(rings[i].rectTransform, top, new Vector2(0.5f, 0.5f), new Vector2(x, -stepTop - 16f), new Vector2(32f, 32f));
                numbers[i] = UiKit.Label(rings[i].rectTransform, "Numero", (i + 1).ToString(), UiTheme.smallSize, UiTheme.textDark, TextAlignmentOptions.Midline);
                numbers[i].fontStyle = FontStyles.Bold;
                UiKit.Stretch(numbers[i].rectTransform);
                names[i] = UiCoreStyle.Line(UiKit.Label(panel, "Nome", stepNames[i], UiTheme.tinySize, UiTheme.textDim, TextAlignmentOptions.Center));
                names[i].fontStyle = FontStyles.Bold;
                UiKit.Place(names[i].rectTransform, top, new Vector2(0.5f, 1f), new Vector2(x, -stepTop - 35f), new Vector2(step, 20f));
            }
            lineBack = UiKit.Panel(panel, "Agora", UiTheme.panelInset, false);
            UiKit.Place(lineBack.rectTransform, Vector2.zero, Vector2.zero, new Vector2(10f, 10f), new Vector2(width - 20f, 42f));
            lineLabel = UiCoreStyle.Line(UiKit.Label(lineBack.rectTransform, "Texto", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Center));
            lineLabel.fontStyle = FontStyles.Bold;
            lineLabel.enableAutoSizing = true;
            lineLabel.fontSizeMin = 12f;
            lineLabel.fontSizeMax = UiTheme.smallSize;
            UiKit.Stretch(lineLabel.rectTransform, 8f, 8f, 0f, 0f);
            tween = UiCoreTween.Attach(panel, 0.14f);
            tween.Hide();
            slot = Game.ui.hud.stack.Add(HudZone.Weapon, panel, 1, UiTheme.gapSmall, tween);
        }

        void OnDisable() => DropCircle();

        void DropCircle()
        {
            if (circle != null) Pools.Despawn(circle.gameObject);
            circle = null;
        }

        void LateUpdate()
        {
            Hud hud = Game.ui != null ? Game.ui.hud : null;
            int seat = truck != null && truck.IsSpawned && truck.armament != null && hud != null && hud.isVisible ? truck.armament.localSeat : -1;
            bool show = seat >= 0;
            if (show != visible)
            {
                visible = show;
                if (show) tween.In(new Vector2(30f, 0f));
                else tween.Out(new Vector2(30f, 0f), true);
            }
            slot.Show(show, height);
            if (!show)
            {
                markGroup.alpha = 0f;
                missile = null;
                DropCircle();
                return;
            }
            Track();
            Count();
            bool operates = truck.armament.Mans(seat);
            Steps();
            Write(Now(operates), operates);
            Mark(hud.showGameplay);
            Circle();
        }

        void Track()
        {
            if (missile != null && missile.IsSpawned) return;
            missile = null;
            IReadOnlyList<VehicleMissile> flying = VehicleMissile.flying;
            for (int i = 0; i < flying.Count; i++)
            {
                MissileFlight flight = flying[i].flight.Value;
                if (flight.kind != VehicleWeaponKind.BallisticMissile || flight.time <= 0d || (flight.origin - truck.transform.position).sqrMagnitude > originRoom * originRoom) continue;
                missile = flying[i];
            }
        }

        void Count()
        {
            countTimer -= Time.unscaledDeltaTime;
            if (countTimer <= 0f)
            {
                countTimer = 0.4f;
                PlayerAgent local = Game.localPlayer;
                reserve = local != null && local.inventory != null && local.inventory.model != null ? local.inventory.model.Count(VehicleArmament.AmmoIndex(truck.armament.stations[0])) : 0;
            }
            int loaded = truck.armament.RoundsLeft(0);
            if (loaded != shownLoaded)
            {
                shownLoaded = loaded;
                for (int i = 0; i < icons.Length; i++) icons[i].color = icons.Length - 1 - i < loaded ? UiTheme.accent : new Color(1f, 1f, 1f, 0.16f);
            }
            if (reserve == shownReserve) return;
            shownReserve = reserve;
            if (reserve > 0) reserveLabel.SetText("+{0} na mochila", reserve);
            else reserveLabel.text = string.Empty;
        }

        void Steps()
        {
            bool aimed = truck.aimed.Value;
            bool halted = truck.isHalted;
            bool erect = truck.isErect && truck.raised.Value;
            bool ready = erect && aimed && truck.hold == LaunchHold.None && truck.armament.RoundsLeft(0) > 0;
            int now = !aimed ? 0 : !halted ? 1 : !erect ? 2 : 3;
            for (int i = 0; i < stepCount; i++)
            {
                bool done = i == 0 ? aimed : i == 1 ? halted : i == 2 ? erect : false;
                bool lit = i == now;
                Color fill = i == 3 && ready ? UiTheme.bad : done ? UiTheme.good : lit ? UiTheme.accent : new Color(0.3f, 0.32f, 0.36f, 1f);
                if (rings[i].color != fill) rings[i].color = fill;
                Color name = i == 3 && ready ? UiTheme.bad : done ? UiTheme.good : lit ? UiTheme.accent : UiTheme.textDim;
                if (names[i].color != name) names[i].color = name;
                float size = lit ? 1f + Mathf.Sin(Time.unscaledTime * 5f) * 0.05f : 0.88f;
                rings[i].rectTransform.localScale = new Vector3(size, size, 1f);
                if (i >= stepCount - 1) continue;
                Color link = done ? UiTheme.good : new Color(0.3f, 0.32f, 0.36f, 1f);
                if (links[i].color != link) links[i].color = link;
            }
        }

        Line Now(bool operates)
        {
            if (!truck.isRunnable) return Line.Broken;
            if (missile != null) return Line.Flying;
            if (truck.armament.RoundsLeft(0) <= 0) return reserve <= 0 ? Line.Empty : operates ? Line.Load : AssumeOrWait();
            switch (truck.hold)
            {
                case LaunchHold.Towed: return Line.Towed;
                case LaunchHold.Target: return operates ? Line.Aim : AssumeOrWait();
                case LaunchHold.Roof: return Line.Roof;
                case LaunchHold.Tipped: return Line.Tipped;
                case LaunchHold.Moving: return Line.Moving;
                case LaunchHold.Raising: return Line.Raising;
            }
            if (truck.armament.Reload01(0) < 1f) return Line.Reloading;
            return operates ? Line.Ready : Line.ReadyMate;
        }

        Line AssumeOrWait() => truck.seats[truck.armament.stations[0].seat].isFree ? Line.Assume : Line.Wait;

        void Write(Line line, bool operates)
        {
            int number = line == Line.Flying ? Mathf.CeilToInt(missile.secondsLeft) : line == Line.Raising ? Mathf.RoundToInt(truck.lift01 * 100f) : 0;
            if (line == shownLine && number == shownNumber && shownBindings == GameInput.bindingsVersion) return;
            shownLine = line;
            shownNumber = number;
            shownBindings = GameInput.bindingsVersion;
            lineLabel.text = Words(line, number);
            lineLabel.color = line == Line.Ready || line == Line.Flying || line == Line.ReadyMate ? UiTheme.good : line == Line.Broken || line == Line.Empty || line == Line.Towed || line == Line.Tipped || line == Line.Roof ? UiTheme.bad : UiTheme.text;
        }

        static string Words(Line line, int number)
        {
            switch (line)
            {
                case Line.Broken: return "Lançador destruído";
                case Line.Flying: return number > 0 ? "Impacto em " + number + " s" : "Impacto!";
                case Line.Empty: return "Falta um Míssil Tático";
                case Line.Load: return Key(GameInput.KeyLabel(GameButton.Reload)) + " carregar o míssil";
                case Line.Aim: return Key(GameInput.AimLabel()) + " escolher o alvo no mapa";
                case Line.Assume: return Key(GameInput.AimLabel()) + " assumir os mísseis";
                case Line.Wait: return "O operador escolhe o alvo";
                case Line.Towed: return "Pendurado: solte o caminhão no chão";
                case Line.Tipped: return "O caminhão está tombado";
                case Line.Moving: return "Pare o caminhão";
                case Line.Roof: return "Tem algo em cima: saia para céu aberto";
                case Line.Raising: return "Erguendo o míssil: " + number + "%";
                case Line.Reloading: return "Preparando o próximo";
                case Line.Ready: return Key(GameInput.FireLabel()) + " lançar!";
                case Line.ReadyMate: return "Pronto: o operador pode lançar";
                default: return string.Empty;
            }
        }

        static string Key(string label) => UiKit.Colored("[" + label + "]", UiTheme.accent);

        void Mark(bool gameplay)
        {
            Camera camera = HudProjection.LocalCamera();
            bool flying = missile != null;
            bool wanted = gameplay && camera != null && (truck.aimed.Value || flying);
            markGroup.alpha = Mathf.MoveTowards(markGroup.alpha, wanted ? 0.95f : 0f, Time.unscaledDeltaTime * 6f);
            if (!wanted) return;
            Vector3 target = flying ? missile.flight.Value.target : truck.target.Value;
            int number = flying ? Mathf.CeilToInt(missile.secondsLeft) : Mathf.RoundToInt(truck.FlatDistance(target));
            if (number != shownMark || flying != shownFlying)
            {
                shownMark = number;
                shownFlying = flying;
                markLabel.SetText(flying ? "Impacto em {0} s" : "Alvo {0} m", number);
            }
            markRing.rectTransform.localScale = Vector3.one * (1f + (flying ? Mathf.Abs(Mathf.Sin(Time.unscaledTime * 6f)) * 0.3f : 0f));
            var space = (RectTransform)transform;
            Vector2 half = space.rect.size * 0.5f - new Vector2(edgeRoom, 0f);
            float high = half.y - topRoom;
            float low = half.y - lowRoom;
            if (!HudProjection.WorldToLocal(camera, space, target + Vector3.up * 2f, out Vector2 at))
            {
                Vector3 local = camera.transform.InverseTransformPoint(target);
                at = new Vector2(local.x, local.y) * 1000f;
                if (at.sqrMagnitude < 1f) at = Vector2.down * 1000f;
            }
            float over = Mathf.Max(Mathf.Abs(at.x) / Mathf.Max(1f, half.x), Mathf.Abs(at.y) / Mathf.Max(1f, at.y < 0f ? low : high));
            mark.anchoredPosition = over > 1f ? at / over : at;
        }

        void Circle()
        {
            bool wanted = truck.aimed.Value && missile == null && CombatLibrary.canRender && FireLibrary.instance != null && FireLibrary.instance.strikeCircle != null && truck.FlatDistance(truck.target.Value) < circleReach;
            if (!wanted)
            {
                DropCircle();
                return;
            }
            if (circle == null) circle = Pools.Spawn(FireLibrary.instance.strikeCircle, truck.target.Value, Quaternion.identity).GetComponent<GroundCircle>();
            circle.Place(truck.target.Value, truck.blastCircle);
            circle.Paint(UiTheme.bad, 1f, 0.12f, 0.8f, 0f);
        }
    }
}
