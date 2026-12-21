using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class Nameplates : MonoBehaviour, IHudElement
    {
        public float strangerRange = 60f;
        public float allyRange = 600f;
        public float distanceLabelFrom = 25f;
        public float fadeSpeed = 6f;
        public float aimLinger = 0.6f;

        static readonly Color allyColor = new Color(0.55f, 1f, 0.55f, 1f);
        static readonly Color strangerColor = new Color(1f, 1f, 1f, 1f);

        class Plate
        {
            public RectTransform rect;
            public CanvasGroup group;
            public TextMeshProUGUI nameLabel;
            public TextMeshProUGUI distanceLabel;
            public Image healthBack;
            public Image healthFill;
            public PlayerAgent player;
            public string shownName;
            public int shownDistance = int.MinValue;
            public float alpha;
            public float linger;
            public bool ally;
            public bool styled;
            public bool seen;
        }

        Hud hud;
        RectTransform space;
        readonly List<Plate> plates = new List<Plate>();

        public void Build(Hud owner)
        {
            hud = owner;
            space = (RectTransform)transform;
        }

        Plate Create()
        {
            var plate = new Plate();
            plate.rect = UiKit.CreateRect("Plate", space);
            UiKit.Place(plate.rect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(260f, 44f));
            plate.group = plate.rect.gameObject.AddComponent<CanvasGroup>();
            plate.group.blocksRaycasts = false;
            plate.group.alpha = 0f;
            plate.nameLabel = UiCoreStyle.Line(UiCoreStyle.OutlinedText(plate.rect, "Name", string.Empty, UiTheme.smallSize + 2f, Color.white, TextAlignmentOptions.Bottom));
            plate.nameLabel.fontStyle = FontStyles.Bold;
            UiKit.Place(plate.nameLabel.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 12f), new Vector2(260f, 26f));
            plate.distanceLabel = UiCoreStyle.Line(UiCoreStyle.OutlinedText(plate.rect, "Distance", string.Empty, UiTheme.tinySize, UiTheme.textDim, TextAlignmentOptions.Bottom));
            UiKit.Place(plate.distanceLabel.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0f), new Vector2(0f, -2f), new Vector2(120f, 18f));
            plate.healthBack = UiKit.Bar(plate.rect, "Health", UiTheme.good, out plate.healthFill);
            UiKit.Place(plate.healthBack.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 2f), new Vector2(76f, 7f));
            plate.rect.gameObject.SetActive(false);
            plates.Add(plate);
            return plate;
        }

        Plate PlateFor(PlayerAgent player)
        {
            Plate unused = null;
            for (int i = 0; i < plates.Count; i++)
            {
                Plate plate = plates[i];
                if (plate.player == player) return plate;
                if (unused == null && plate.player == null) unused = plate;
            }
            return unused != null ? unused : Create();
        }

        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            PlayerAgent local = Game.localPlayer;
            Camera camera = HudProjection.LocalCamera();
            bool active = hud != null && hud.showGameplay && local != null && camera != null;
            for (int i = 0; i < plates.Count; i++) plates[i].seen = false;
            if (active) Gather(local, camera, dt);
            for (int i = 0; i < plates.Count; i++)
            {
                Plate plate = plates[i];
                if (plate.player == null) continue;
                if (!plate.seen || !active) Fade(plate, 0f, dt);
                if (plate.alpha <= 0.001f && !plate.seen) Release(plate);
            }
        }

        void Gather(PlayerAgent local, Camera camera, float dt)
        {
            Vector3 eye = camera.transform.position;
            Vector3 forward = camera.transform.forward;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || player == local || !player.isAlive) continue;
                bool ally = Game.groups != null && Game.groups.AreAllies(local, player);
                Vector3 anchor = Anchor(player);
                float distance = Vector3.Distance(eye, anchor);
                if (distance > (ally ? allyRange : strangerRange)) continue;
                Plate existing = Find(player);
                bool aimed = !ally && IsAimed(eye, forward, player, distance);
                if (!ally && !aimed && (existing == null || existing.linger <= 0f)) continue;
                if (!HudProjection.WorldToLocal(camera, space, anchor, out Vector2 position)) continue;
                Plate plate = existing != null ? existing : PlateFor(player);
                plate.seen = true;
                if (plate.player != player) Bind(plate, player);
                if (aimed) plate.linger = aimLinger;
                else if (!ally) plate.linger -= dt;
                SetAlly(plate, ally);
                Present(plate, player, position, distance);
                Fade(plate, 1f, dt);
            }
        }

        Plate Find(PlayerAgent player)
        {
            for (int i = 0; i < plates.Count; i++)
            {
                if (plates[i].player == player) return plates[i];
            }
            return null;
        }

        static Vector3 Anchor(PlayerAgent player)
        {
            PlayerAvatar avatar = player.avatar;
            if (avatar != null && avatar.nameAnchor != null) return avatar.nameAnchor.position;
            return player.transform.position + Vector3.up * 2.05f;
        }

        static bool IsAimed(Vector3 eye, Vector3 forward, PlayerAgent player, float distance)
        {
            Vector3 chest = player.transform.position + Vector3.up * 1.1f;
            Vector3 toTarget = chest - eye;
            float tolerance = Mathf.Max(2f, Mathf.Atan2(0.75f, Mathf.Max(0.1f, distance)) * Mathf.Rad2Deg);
            if (Vector3.Angle(forward, toTarget) > tolerance) return false;
            return !Physics.Linecast(eye, chest, Layers.cameraBlockMask, QueryTriggerInteraction.Ignore);
        }

        void Bind(Plate plate, PlayerAgent player)
        {
            plate.player = player;
            plate.shownName = null;
            plate.shownDistance = int.MinValue;
            plate.alpha = 0f;
            plate.linger = 0f;
            plate.group.alpha = 0f;
            plate.styled = false;
            if (!plate.rect.gameObject.activeSelf) plate.rect.gameObject.SetActive(true);
        }

        void SetAlly(Plate plate, bool ally)
        {
            if (plate.styled && plate.ally == ally) return;
            plate.styled = true;
            plate.ally = ally;
            plate.nameLabel.color = ally ? allyColor : strangerColor;
            plate.healthBack.gameObject.SetActive(ally);
            plate.distanceLabel.gameObject.SetActive(ally);
            plate.shownDistance = int.MinValue;
        }

        void Present(Plate plate, PlayerAgent player, Vector2 position, float distance)
        {
            string name = player.displayName;
            if (name != plate.shownName)
            {
                plate.shownName = name;
                plate.nameLabel.text = UiCoreStyle.Escape(name);
            }
            plate.rect.anchoredPosition = position;
            float scale = Mathf.Lerp(1f, 0.7f, Mathf.InverseLerp(20f, 200f, distance));
            plate.rect.localScale = new Vector3(scale, scale, 1f);
            if (!plate.ally) return;
            PlayerVitals vitals = player.vitals;
            if (vitals != null) plate.healthFill.fillAmount = Mathf.Clamp01(vitals.health.Value / Mathf.Max(1f, vitals.maxHealth));
            int meters = distance >= distanceLabelFrom ? Mathf.RoundToInt(distance) : -1;
            if (meters == plate.shownDistance) return;
            plate.shownDistance = meters;
            if (meters < 0) plate.distanceLabel.text = string.Empty;
            else plate.distanceLabel.SetText("{0}m", meters);
        }

        void Fade(Plate plate, float target, float dt)
        {
            plate.alpha = Mathf.MoveTowards(plate.alpha, target, dt * fadeSpeed);
            if (!Mathf.Approximately(plate.group.alpha, plate.alpha)) plate.group.alpha = plate.alpha;
        }

        void Release(Plate plate)
        {
            plate.player = null;
            plate.alpha = 0f;
            plate.group.alpha = 0f;
            if (plate.rect.gameObject.activeSelf) plate.rect.gameObject.SetActive(false);
        }
    }
}
