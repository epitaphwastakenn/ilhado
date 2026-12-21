using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class DeathScreen : UiScreen, IMenuFocus
    {
        public float respawnDelay = 5f;
        public float requestTimeout = 4f;

        RectTransform content;
        UiCoreTween tween;
        TextMeshProUGUI killerLabel;
        TextMeshProUGUI countdownLabel;
        Button bedButton;
        Button beachButton;
        TextMeshProUGUI bedCaption;
        float openTime;
        float requestTime;
        float bedCheck;
        int shownSeconds = int.MinValue;
        int shownBed = -1;
        bool sawDead;
        bool requested;
        bool hasBed;

        public override bool closeOnEscape => false;

        protected override void Build()
        {
            UiKit.Stretch(rect);
            UiCoreStyle.Overlay(rect, new Color(0.16f, 0.01f, 0.01f, 0.5f));
            Image edge = UiKit.Panel(rect, "Edge", new Color(0f, 0f, 0f, 0.85f), false);
            edge.sprite = UiCoreStyle.radialSprite;
            UiKit.Stretch(edge.rectTransform);
            content = UiKit.CreateRect("Content", rect);
            UiKit.Place(content, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(1000f, 460f));
            TextMeshProUGUI title = UiCoreStyle.Line(UiCoreStyle.Text(content, "Title", "VOCÊ MORREU", 96f, new Color(0.95f, 0.3f, 0.27f, 1f), TextAlignmentOptions.Center));
            title.fontStyle = FontStyles.Bold;
            title.characterSpacing = 8f;
            UiKit.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(1000f, 120f));
            killerLabel = UiCoreStyle.Line(UiCoreStyle.Text(content, "Killer", string.Empty, UiTheme.headerSize + 2f, UiTheme.text, TextAlignmentOptions.Center));
            UiKit.Place(killerLabel.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -124f), new Vector2(1000f, 40f));
            TextMeshProUGUI hint = UiCoreStyle.Text(content, "Hint", "Tudo o que você carregava ficou numa mochila onde você caiu.\nVolte rápido antes que alguém pegue!", UiTheme.bodySize - 1f, UiTheme.textDim, TextAlignmentOptions.Center);
            UiKit.Place(hint.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -176f), new Vector2(1000f, 64f));
            countdownLabel = UiCoreStyle.Line(UiCoreStyle.Text(content, "Countdown", string.Empty, UiTheme.bodySize + 1f, UiTheme.accent, TextAlignmentOptions.Center));
            UiKit.Place(countdownLabel.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -262f), new Vector2(1000f, 34f));
            bedButton = UiCoreStyle.Button(content, "Bed", "Renascer na cama", () => Respawn(true), UiTheme.bodySize + 1f);
            UiKit.Place((RectTransform)bedButton.transform, new Vector2(0.5f, 0f), new Vector2(1f, 0f), new Vector2(-10f, 40f), new Vector2(320f, 60f));
            bedCaption = UiCoreStyle.Caption(bedButton);
            beachButton = UiCoreStyle.AccentButton(content, "Beach", "Renascer na praia", () => Respawn(false), UiTheme.bodySize + 1f);
            UiKit.Place((RectTransform)beachButton.transform, new Vector2(0.5f, 0f), new Vector2(0f, 0f), new Vector2(10f, 40f), new Vector2(320f, 60f));
            tween = UiCoreTween.Attach(content, 0.35f);
            GameEvents.localRespawned += OnRespawned;
        }

        protected override void OnDestroy()
        {
            GameEvents.localRespawned -= OnRespawned;
            base.OnDestroy();
        }

        public void Show(string killer)
        {
            killerLabel.text = string.IsNullOrEmpty(killer) ? "Você não resistiu." : "Morto por " + UiKit.Colored(UiCoreStyle.Escape(killer), UiTheme.accent);
            if (isOpen) return;
            Open();
        }

        protected override void OnOpened()
        {
            transform.SetAsLastSibling();
            openTime = Time.unscaledTime;
            requested = false;
            sawDead = false;
            shownSeconds = int.MinValue;
            shownBed = -1;
            bedCheck = 0f;
            hasBed = false;
            tween.In(new Vector2(0f, -30f));
            Refresh();
        }

        public void FocusDefault()
        {
            if (bedButton.IsInteractable()) UiCoreStyle.Select(bedButton);
            else UiCoreStyle.Select(beachButton);
        }

        void OnRespawned()
        {
            if (isOpen) Close();
        }

        void Respawn(bool atBed)
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null || requested || Time.unscaledTime - openTime < respawnDelay) return;
            requested = true;
            requestTime = Time.unscaledTime;
            player.RequestRespawnRpc(atBed);
            countdownLabel.text = "Renascendo...";
            Refresh();
        }

        void Update()
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null)
            {
                Close();
                return;
            }
            if (!player.isAlive) sawDead = true;
            else if (sawDead)
            {
                Close();
                return;
            }
            if (requested && Time.unscaledTime - requestTime > requestTimeout)
            {
                requested = false;
                shownSeconds = int.MinValue;
            }
            bedCheck -= Time.unscaledDeltaTime;
            if (bedCheck <= 0f)
            {
                bedCheck = 0.5f;
                BuildingSystem building = Game.building;
                hasBed = building != null && building.FindBed(player.displayName).HasValue;
            }
            Refresh();
        }

        void Refresh()
        {
            float remaining = respawnDelay - (Time.unscaledTime - openTime);
            bool ready = remaining <= 0f && !requested;
            bool wasReady = beachButton.interactable;
            beachButton.interactable = ready;
            bedButton.interactable = ready && hasBed;
            int bedState = hasBed ? 1 : 0;
            if (bedState != shownBed && bedCaption != null)
            {
                shownBed = bedState;
                bedCaption.text = hasBed ? "Renascer na cama" : "Sem cama";
            }
            if (ready && !wasReady) FocusDefault();
            if (requested) return;
            int seconds = remaining > 0f ? Mathf.CeilToInt(remaining) : 0;
            if (seconds == shownSeconds) return;
            shownSeconds = seconds;
            if (seconds > 0) countdownLabel.SetText("Você pode renascer em {0}s", seconds);
            else countdownLabel.text = "Escolha onde renascer";
        }
    }
}
