using TMPro;
using UnityEngine;

namespace Ilhado
{
    public class HudBanner : MonoBehaviour, IHudElement, IHudLayer
    {
        public float duration = 3.6f;

        static readonly Color dayColor = new Color(1f, 0.85f, 0.45f, 1f);
        static readonly Color bossColor = new Color(1f, 0.38f, 0.32f, 1f);

        Hud hud;
        RectTransform root;
        CanvasGroup group;
        TextMeshProUGUI title;
        TextMeshProUGUI subtitle;
        HudSlot slot;
        float timer;
        float length;
        bool pendingWelcome;

        public bool isEmpty => !root.gameObject.activeSelf;

        public void Build(Hud owner)
        {
            hud = owner;
            root = UiKit.CreateRect("Root", transform);
            UiKit.Place(root, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(1080f, 96f));
            slot = hud.stack.AddAlert(root, 2);
            group = root.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            title = UiCoreStyle.Line(UiCoreStyle.Text(root, "Title", string.Empty, UiTheme.titleSize, UiTheme.text, TextAlignmentOptions.Center));
            title.fontStyle = FontStyles.Bold;
            title.characterSpacing = 4f;
            UiKit.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(1080f, 60f));
            subtitle = UiCoreStyle.Line(UiCoreStyle.Text(root, "Subtitle", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Center));
            UiKit.Place(subtitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -62f), new Vector2(1080f, 32f));
            root.gameObject.SetActive(false);
            GameEvents.bossAnnounced += OnBossAnnounced;
            GameEvents.bossDefeated += OnBossDefeated;
            GameEvents.localPlayerReady += OnLocalPlayerReady;
            Reputation.newsReceived += OnBountyNews;
        }

        void OnDestroy()
        {
            GameEvents.bossAnnounced -= OnBossAnnounced;
            GameEvents.bossDefeated -= OnBossDefeated;
            GameEvents.localPlayerReady -= OnLocalPlayerReady;
            Reputation.newsReceived -= OnBountyNews;
        }

        public void Show(string heading, string detail, Color color, float seconds = 0f)
        {
            title.text = heading;
            title.color = color;
            subtitle.text = detail;
            subtitle.color = Color.Lerp(color, Color.white, 0.55f);
            length = seconds > 0f ? seconds : duration;
            timer = length;
        }

        void OnLocalPlayerReady(PlayerAgent player)
        {
            pendingWelcome = true;
            CavernRegions.Forget();
        }

        void ShowWelcome()
        {
            pendingWelcome = false;
            WorldState world = Game.world;
            MapDefinition map = world != null ? world.map : null;
            string mapName = map != null && !string.IsNullOrEmpty(map.displayName) ? map.displayName : "Ilhado";
            string detail = world != null ? "Dia " + world.day.Value : string.Empty;
            Show(mapName.ToUpperInvariant(), detail, UiTheme.text);
        }

        void OnBossAnnounced(string bossName, Vector3 position)
        {
            if (hud == null || !hud.isVisible) return;
            Show((string.IsNullOrEmpty(bossName) ? "UM CHEFE" : bossName.ToUpperInvariant()) + " DESPERTOU", "Derrote-o para conseguir uma relíquia!", bossColor);
        }

        void OnBossDefeated(string bossName, string killer)
        {
            if (hud == null || !hud.isVisible) return;
            string detail = string.IsNullOrEmpty(killer) ? "O baú do chefe está esperando..." : "Golpe final de " + killer + ". O baú do chefe está esperando...";
            Show((string.IsNullOrEmpty(bossName) ? "CHEFE" : bossName.ToUpperInvariant()) + " FOI DERROTADO", detail, dayColor);
        }

        void OnBountyNews(BountyNews news)
        {
            if (hud == null || !hud.isVisible) return;
            string coins = InventoryUi.Thousands(news.amount) + " MOEDAS";
            string target = UiCoreStyle.Escape(news.target);
            if (!news.paid)
            {
                if (news.targetIsLocal) Show("SUA CABEÇA VALE " + coins, "Quem matar você recebe na hora. Cuidado com quem chega perto.", bossColor);
                else Show("RECOMPENSA: " + coins, "pela cabeça de " + target, UiTheme.accent);
                Sfx.Play(SfxId.Coin, 0.7f, 0.8f);
                return;
            }
            if (news.killerIsLocal) Show("VOCÊ RECEBEU " + coins, "pela cabeça de " + target, UiTheme.accent);
            else Show("RECOMPENSA PAGA", UiCoreStyle.Escape(news.killer) + " recebeu " + InventoryUi.Thousands(news.amount) + " moedas " + (news.targetIsLocal ? "pela sua cabeça" : "pela cabeça de " + target), UiTheme.accent);
            if (news.killerIsLocal) Sfx.Play(SfxId.Coin);
        }

        void Update()
        {
            if (pendingWelcome && hud != null && hud.isVisible) ShowWelcome();
            if (timer <= 0f && hud != null && hud.canSpeak && CavernSky.active && Game.localPlayer != null && Game.localPlayer.isAlive && CavernRegions.Greet(Game.localPlayer.transform.position, Time.deltaTime, out string region, out string about, out Color tone)) Show(region, about, tone);
            if (timer <= 0f || hud == null) return;
            bool turn = hud.stack.Claim(slot, hud.canSpeak);
            slot.Show(turn, 96f);
            if (root.gameObject.activeSelf != turn) root.gameObject.SetActive(turn);
            if (hud.isVisible && !turn) return;
            timer -= Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (timer <= 0f || !hud.isVisible)
            {
                timer = 0f;
                slot.Show(false, 0f);
                hud.stack.Claim(slot, false);
                root.gameObject.SetActive(false);
                return;
            }
            float elapsed = length - timer;
            float enter = Mathf.Clamp01(elapsed / 0.25f);
            float exit = Mathf.Clamp01(timer / 0.8f);
            group.alpha = Mathf.Min(enter, exit);
            float scale = Mathf.Lerp(1.08f, 1f, enter);
            root.localScale = new Vector3(scale, scale, 1f);
        }
    }
}
