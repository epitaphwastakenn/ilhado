using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class HudXRay : MonoBehaviour, IHudElement, IHudLayer
    {
        public int maxMarkers = 16;
        public float scanInterval = 0.12f;
        public float fadeSpeed = 7f;
        public float lineWidth = 2f;
        public float minWidth = 12f;
        public float minHeight = 16f;
        public float maxSize = 900f;
        public float playerHeight = 1.85f;
        public float playerWidth = 0.75f;

        static readonly Color enemyColor = new Color(1f, 0.34f, 0.3f, 1f);
        static readonly Color bossColor = new Color(1f, 0.78f, 0.22f, 1f);
        static readonly Color playerColor = new Color(1f, 0.52f, 0.95f, 1f);

        enum TargetKind : byte
        {
            Enemy,
            Boss,
            Player
        }

        struct Candidate
        {
            public Component target;
            public TargetKind kind;
            public float distance;
        }

        class Marker
        {
            public RectTransform rect;
            public CanvasGroup group;
            public Image glow;
            public Image[] edges;
            public Component target;
            public TargetKind kind;
            public float alpha;
            public bool seen;
        }

        Hud hud;
        RectTransform space;
        Candidate[] candidates;
        int candidateCount;
        float scanTimer;
        bool anyActive;
        readonly List<Marker> markers = new List<Marker>();
        readonly List<Enemy> enemyBuffer = new List<Enemy>(64);

        public bool isEmpty => !anyActive;

        public void Build(Hud owner)
        {
            hud = owner;
            space = (RectTransform)transform;
            candidates = new Candidate[64];
        }

        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            PlayerAgent local = Game.localPlayer;
            Camera camera = HudProjection.LocalCamera();
            float range = local != null && local.stats != null ? local.stats.Get(StatId.XRayRange) : 0f;
            bool active = range > 0f && hud != null && hud.showGameplay && camera != null && local.isAlive;
            if (!active && !anyActive) return;
            if (active)
            {
                scanTimer -= dt;
                if (scanTimer <= 0f)
                {
                    scanTimer = scanInterval;
                    Scan(local, camera, range);
                }
            }
            anyActive = false;
            for (int i = 0; i < markers.Count; i++)
            {
                Marker marker = markers[i];
                if (marker.target == null)
                {
                    if (marker.alpha > 0f) Release(marker);
                    continue;
                }
                bool visible = active && marker.seen && IsAlive(marker) && Present(marker, camera);
                Fade(marker, visible ? 1f : 0f, dt);
                if (!visible && marker.alpha <= 0.001f)
                {
                    Release(marker);
                    continue;
                }
                anyActive = true;
            }
        }

        void Scan(PlayerAgent local, Camera camera, float range)
        {
            candidateCount = 0;
            Vector3 origin = local.transform.position;
            if (Game.enemies != null)
            {
                Game.enemies.QueryRadius(origin, range, enemyBuffer);
                for (int i = 0; i < enemyBuffer.Count; i++)
                {
                    Enemy enemy = enemyBuffer[i];
                    if (enemy != null && enemy.isAlive) Consider(enemy, TargetKind.Enemy, Vector3.Distance(origin, enemy.transform.position));
                }
                enemyBuffer.Clear();
            }
            IReadOnlyList<BossBase> bosses = BossBase.all;
            for (int i = 0; bosses != null && i < bosses.Count; i++)
            {
                BossBase boss = bosses[i];
                if (boss == null || !boss.IsSpawned || !boss.isAlive || boss.unmarked) continue;
                float distance = Mathf.Max(0f, Vector3.Distance(origin, boss.transform.position) - boss.radius);
                if (distance <= range) Consider(boss, TargetKind.Boss, distance);
            }
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || player == local || !player.isAlive || !DamageSystem.PlayersHostile(local, player)) continue;
                float distance = Vector3.Distance(origin, player.transform.position);
                if (distance <= range) Consider(player, TargetKind.Player, distance);
            }
            for (int i = 0; i < markers.Count; i++) markers[i].seen = false;
            Vector3 eye = camera.transform.position;
            int shown = 0;
            for (int i = 0; i < candidateCount && shown < maxMarkers; i++)
            {
                Candidate candidate = candidates[i];
                Vector3 center = Center(candidate.target, candidate.kind);
                if (!Physics.Linecast(eye, center, Layers.cameraBlockMask, QueryTriggerInteraction.Ignore)) continue;
                Marker marker = MarkerFor(candidate.target, candidate.kind);
                marker.seen = true;
                shown++;
            }
            for (int i = 0; i < candidateCount; i++) candidates[i].target = null;
        }

        void Consider(Component target, TargetKind kind, float distance)
        {
            int index = candidateCount;
            if (index >= candidates.Length)
            {
                if (distance >= candidates[candidates.Length - 1].distance) return;
                index = candidates.Length - 1;
            }
            else
            {
                candidateCount++;
            }
            while (index > 0 && candidates[index - 1].distance > distance)
            {
                candidates[index] = candidates[index - 1];
                index--;
            }
            candidates[index] = new Candidate { target = target, kind = kind, distance = distance };
        }

        static bool IsAlive(Marker marker)
        {
            switch (marker.kind)
            {
                case TargetKind.Enemy: return ((Enemy)marker.target).isAlive;
                case TargetKind.Boss: return ((BossBase)marker.target).isAlive;
                default: return ((PlayerAgent)marker.target).isAlive;
            }
        }

        Vector3 Center(Component target, TargetKind kind)
        {
            switch (kind)
            {
                case TargetKind.Enemy: return ((Enemy)target).center;
                case TargetKind.Boss: return ((BossBase)target).center;
                default: return target.transform.position + Vector3.up * (playerHeight * 0.55f);
            }
        }

        void Dimensions(Marker marker, out float height, out float width)
        {
            switch (marker.kind)
            {
                case TargetKind.Enemy:
                    Enemy enemy = (Enemy)marker.target;
                    height = Mathf.Max(0.3f, enemy.height);
                    width = Mathf.Max(0.3f, enemy.radius * 2f);
                    return;
                case TargetKind.Boss:
                    BossBase boss = (BossBase)marker.target;
                    height = Mathf.Max(0.5f, boss.height);
                    width = Mathf.Max(0.5f, boss.radius * 2f);
                    return;
                default:
                    height = playerHeight;
                    width = playerWidth;
                    return;
            }
        }

        bool Present(Marker marker, Camera camera)
        {
            Dimensions(marker, out float height, out float width);
            Vector3 foot = marker.target.transform.position;
            if (!HudProjection.WorldToLocal(camera, space, foot, out Vector2 bottom)) return false;
            if (!HudProjection.WorldToLocal(camera, space, foot + Vector3.up * height, out Vector2 top)) return false;
            float pixels = Mathf.Abs(top.y - bottom.y);
            float sizeY = Mathf.Clamp(pixels, minHeight, maxSize);
            float sizeX = Mathf.Clamp(pixels * width / height, minWidth, maxSize);
            marker.rect.anchoredPosition = new Vector2((top.x + bottom.x) * 0.5f, Mathf.Min(top.y, bottom.y));
            marker.rect.sizeDelta = new Vector2(sizeX, sizeY);
            return true;
        }

        Marker MarkerFor(Component target, TargetKind kind)
        {
            Marker unused = null;
            for (int i = 0; i < markers.Count; i++)
            {
                Marker marker = markers[i];
                if (marker.target == target) return marker;
                if (unused == null && marker.target == null) unused = marker;
            }
            Marker result = unused != null ? unused : Create();
            Bind(result, target, kind);
            return result;
        }

        Marker Create()
        {
            var marker = new Marker();
            marker.rect = UiKit.CreateRect("XRay", space);
            UiKit.Place(marker.rect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(minWidth, minHeight));
            marker.group = marker.rect.gameObject.AddComponent<CanvasGroup>();
            marker.group.blocksRaycasts = false;
            marker.group.interactable = false;
            marker.group.alpha = 0f;
            marker.glow = UiKit.Panel(marker.rect, "Glow", Color.clear, false);
            marker.glow.sprite = UiCoreStyle.radialSprite;
            UiKit.Stretch(marker.glow.rectTransform);
            marker.edges = new Image[4];
            marker.edges[0] = Edge(marker.rect, "Top", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, lineWidth));
            marker.edges[1] = Edge(marker.rect, "Bottom", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, lineWidth));
            marker.edges[2] = Edge(marker.rect, "Left", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(lineWidth, 0f));
            marker.edges[3] = Edge(marker.rect, "Right", new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(lineWidth, 0f));
            marker.rect.gameObject.SetActive(false);
            markers.Add(marker);
            return marker;
        }

        static Image Edge(RectTransform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 size)
        {
            Image edge = UiKit.Panel(parent, name, Color.white, false);
            RectTransform rect = edge.rectTransform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;
            return edge;
        }

        void Bind(Marker marker, Component target, TargetKind kind)
        {
            marker.target = target;
            marker.kind = kind;
            marker.alpha = 0f;
            marker.group.alpha = 0f;
            Color color = kind == TargetKind.Boss ? bossColor : kind == TargetKind.Player ? playerColor : enemyColor;
            for (int i = 0; i < marker.edges.Length; i++) marker.edges[i].color = new Color(color.r, color.g, color.b, 0.9f);
            marker.glow.color = new Color(color.r, color.g, color.b, 0.22f);
            if (!marker.rect.gameObject.activeSelf) marker.rect.gameObject.SetActive(true);
        }

        void Fade(Marker marker, float target, float dt)
        {
            marker.alpha = Mathf.MoveTowards(marker.alpha, target, dt * fadeSpeed);
            if (!Mathf.Approximately(marker.group.alpha, marker.alpha)) marker.group.alpha = marker.alpha;
        }

        void Release(Marker marker)
        {
            marker.target = null;
            marker.seen = false;
            marker.alpha = 0f;
            marker.group.alpha = 0f;
            if (marker.rect.gameObject.activeSelf) marker.rect.gameObject.SetActive(false);
        }

        public void Clear()
        {
            for (int i = 0; i < markers.Count; i++)
            {
                if (markers[i].target != null) Release(markers[i]);
            }
            anyActive = false;
        }
    }
}
