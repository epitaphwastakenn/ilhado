using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class HudGroup : MonoBehaviour, IHudElement
    {
        public float inviteRange = 14f;
        public float nearRange = 35f;
        public float hintSeconds = 9f;
        const float inviteWidth = 560f;
        const float inviteHeight = 96f;
        const float compactHeight = 40f;

        public float hintRepeatSeconds = 240f;
        public float invitedSeconds = 6f;
        public float scanInterval = 0.12f;

        Hud hud;
        RectTransform invitePanel;
        UiCoreTween inviteTween;
        TextMeshProUGUI inviteTitle;
        UiHints inviteKeys;
        Image inviteTimer;
        UiPrompt aim;
        RectTransform hintPanel;
        UiCoreTween hintTween;
        TextMeshProUGUI hintLabel;
        readonly Dictionary<ulong, float> invitedAt = new Dictionary<ulong, float>();
        readonly Dictionary<ulong, float> hintedAt = new Dictionary<ulong, float>();
        PlayerAgent aimed;
        int shownGroup;
        string shownGroupName;
        int shownAim;
        int aimBindings = -1;
        int inviteBindings = -1;
        string aimName;
        float nextScan;
        float hintLeft;
        float joinedAt = -1f;
        bool aimShown;
        HudSlot inviteSlot;
        HudSlot hintSlot;
        bool compact;

        public PlayerAgent inviteTarget => aimed;
        public string shownInvite => shownGroup != 0 ? inviteTitle.text : string.Empty;
        public string shownHint => hintLeft > 0f ? hintLabel.text : string.Empty;

        public void Build(Hud owner)
        {
            hud = owner;
            var top = new Vector2(0.5f, 1f);
            Image invite = UiKit.Panel(transform, "Invite", new Color(UiTheme.panel.r, UiTheme.panel.g, UiTheme.panel.b, 0.94f), false);
            invitePanel = invite.rectTransform;
            UiKit.Place(invitePanel, top, top, Vector2.zero, new Vector2(inviteWidth, inviteHeight));
            UiKit.Outline(invitePanel, new Color(UiTheme.good.r, UiTheme.good.g, UiTheme.good.b, 0.65f), 2f);
            inviteTitle = UiCoreStyle.Line(UiKit.Label(invitePanel, "Title", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Center));
            inviteTitle.fontStyle = FontStyles.Bold;
            inviteKeys = UiHints.Create(invitePanel);
            inviteTimer = UiKit.Panel(invitePanel, "Timer", UiTheme.good, false);
            RectTransform timerRect = inviteTimer.rectTransform;
            timerRect.anchorMin = Vector2.zero;
            timerRect.anchorMax = new Vector2(1f, 0f);
            timerRect.pivot = Vector2.zero;
            timerRect.anchoredPosition = Vector2.zero;
            timerRect.sizeDelta = new Vector2(0f, 4f);
            inviteTween = UiCoreTween.Attach(invitePanel, 0.18f);
            inviteTween.Hide();
            inviteSlot = hud.stack.AddAlert(invitePanel, 4, inviteTween);
            var middle = new Vector2(0.5f, 0.5f);
            aim = UiPrompt.Create(transform, "AimInvite");
            UiKit.Place(aim.rect, middle, new Vector2(0.5f, 1f), new Vector2(0f, -112f), aim.rect.sizeDelta);
            aim.rect.gameObject.SetActive(false);
            Image hint = UiKit.Panel(transform, "Hint", new Color(UiTheme.panel.r, UiTheme.panel.g, UiTheme.panel.b, 0.88f), false);
            hintPanel = hint.rectTransform;
            UiKit.Place(hintPanel, top, top, Vector2.zero, new Vector2(620f, 38f));
            UiKit.Outline(hintPanel, UiTheme.border, 1f);
            hintLabel = UiCoreStyle.Line(UiKit.Label(hintPanel, "Text", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Center));
            UiKit.Stretch(hintLabel.rectTransform, 14f, 14f, 0f, 0f);
            hintTween = UiCoreTween.Attach(hintPanel, 0.18f);
            hintTween.Hide();
            hintSlot = hud.stack.AddAlert(hintPanel, 1, hintTween);
            GameEvents.playerAdded += OnPlayerAdded;
            GameEvents.playerRemoved += OnPlayerRemoved;
            GameEvents.sessionEnded += ResetSession;
        }

        void OnDestroy()
        {
            GameEvents.playerAdded -= OnPlayerAdded;
            GameEvents.playerRemoved -= OnPlayerRemoved;
            GameEvents.sessionEnded -= ResetSession;
        }

        void ResetSession()
        {
            invitedAt.Clear();
            hintedAt.Clear();
            joinedAt = -1f;
            aimed = null;
            HideHint();
            shownGroup = 0;
            inviteTween.Hide();
            inviteSlot.Show(false, 0f);
            hud.stack.Claim(inviteSlot, false);
        }

        void OnPlayerAdded(PlayerAgent player)
        {
            if (player != null) hintedAt.Remove(player.OwnerClientId);
        }

        void OnPlayerRemoved(PlayerAgent player)
        {
            if (player == null) return;
            if (player == aimed) aimed = null;
            invitedAt.Remove(player.OwnerClientId);
            hintedAt.Remove(player.OwnerClientId);
        }

        void Update()
        {
            PlayerAgent local = Game.localPlayer;
            GroupManager groups = Game.groups;
            bool ready = hud != null && hud.root != null && hud.root.inGame && local != null && groups != null && groups.IsSpawned;
            if (!ready)
            {
                aimed = null;
                ShowAim(false);
                return;
            }
            if (joinedAt < 0f) joinedAt = Time.unscaledTime;
            UpdateInvite(groups, local);
            bool gameplay = !UiFocus.isActive && local.isAlive;
            if (Time.unscaledTime >= nextScan)
            {
                nextScan = Time.unscaledTime + scanInterval;
                aimed = gameplay && !GroupManager.isCoop ? FindAimed(local, groups) : null;
                if (gameplay) ScanHints(local, groups);
            }
            UpdateHint();
            UpdateAim();
        }

        void UpdateInvite(GroupManager groups, PlayerAgent local)
        {
            IReadOnlyList<int> pending = groups.pendingInvites;
            int current = 0;
            for (int i = 0; i < pending.Count && current == 0; i++)
            {
                if (pending[i] != local.groupId.Value) current = pending[i];
            }
            if (hud.root.group != null && hud.root.group.isOpen) current = 0;
            bool small = hud.root.anyScreenOpen;
            hud.stack.Claim(inviteSlot, current != 0 && !small);
            inviteSlot.Show(current != 0 && !small, inviteHeight);
            if (current != shownGroup || small != compact || current != 0 && inviteBindings != GameInput.bindingsVersion)
            {
                inviteBindings = GameInput.bindingsVersion;
                bool changed = current != shownGroup;
                shownGroup = current;
                compact = small;
                if (current == 0) inviteTween.Out(new Vector2(0f, 20f), true);
                else
                {
                    shownGroupName = null;
                    inviteKeys.Set(GroupKeys.acceptLabel, "Aceitar", GroupKeys.declineLabel, "Recusar");
                    if (changed) inviteTween.In(new Vector2(0f, 24f));
                }
            }
            if (current == 0) return;
            string groupName = groups.GroupName(current);
            if (groupName != shownGroupName)
            {
                shownGroupName = groupName;
                inviteTitle.text = UiCoreStyle.Escape(groups.PendingInviter(current)) + " te convidou para " + UiKit.Colored(UiCoreStyle.Escape(groupName), UiTheme.good);
                ShapeInvite();
            }
            if (compact) inviteTween.SetHome(new Vector2(hud.noticeCenter, -hud.noticeTop));
            float left = groups.PendingSecondsLeft(current);
            inviteTimer.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(left / Mathf.Max(1f, groups.inviteLifetime)), 0f);
            if (UiFocus.typing || UiCoreStyle.IsEditingText()) return;
            if (GroupKeys.acceptPressed)
            {
                groups.AcceptInvite(current);
                Sfx.Play(SfxId.UiConfirm, 0.6f);
            }
            else if (GroupKeys.declinePressed)
            {
                groups.DeclineInvite(current);
                Sfx.Play(SfxId.UiMove, 0.5f);
            }
        }

        void ShapeInvite()
        {
            RectTransform titleRect = inviteTitle.rectTransform;
            RectTransform keysRect = inviteKeys.rectTransform;
            if (!compact)
            {
                invitePanel.sizeDelta = new Vector2(inviteWidth, inviteHeight);
                UiKit.Stretch(titleRect, 16f, 16f, 12f, inviteHeight - 42f);
                UiCoreStyle.Bottom(keysRect, 28f).anchoredPosition = new Vector2(0f, 18f);
                return;
            }
            float words = UiCoreStyle.Measure(inviteTitle, inviteTitle.text).x + 4f;
            float keys = inviteKeys.width;
            invitePanel.sizeDelta = new Vector2(words + keys + 52f, compactHeight);
            var left = new Vector2(0f, 0.5f);
            var right = new Vector2(1f, 0.5f);
            UiKit.Place(titleRect, left, left, new Vector2(16f, 1f), new Vector2(words, compactHeight));
            UiKit.Place(keysRect, right, right, new Vector2(-16f, 1f), new Vector2(keys, 28f));
        }

        PlayerAgent FindAimed(PlayerAgent local, GroupManager groups)
        {
            Camera camera = HudProjection.LocalCamera();
            if (camera == null) return null;
            Vector3 eye = camera.transform.position;
            Vector3 forward = camera.transform.forward;
            PlayerAgent best = null;
            float bestAngle = float.MaxValue;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || player == local || !player.IsSpawned || !player.isAlive || !player.isIdentified || groups.AreAllies(local, player)) continue;
                float height = player.motor != null ? player.motor.currentEyeHeight : 1.6f;
                Vector3 chest = player.transform.position + Vector3.up * height * 0.7f;
                Vector3 head = player.transform.position + Vector3.up * height;
                float distance = Vector3.Distance(eye, chest);
                if (Vector3.Distance(local.transform.position, player.transform.position) > inviteRange) continue;
                float angle = Mathf.Min(Vector3.Angle(forward, chest - eye), Vector3.Angle(forward, head - eye));
                float tolerance = Mathf.Max(3f, Mathf.Atan2(0.9f, Mathf.Max(0.3f, distance)) * Mathf.Rad2Deg);
                if (angle > tolerance || angle >= bestAngle) continue;
                if (Physics.Linecast(eye, chest, Layers.cameraBlockMask, QueryTriggerInteraction.Ignore) && Physics.Linecast(eye, head, Layers.cameraBlockMask, QueryTriggerInteraction.Ignore)) continue;
                bestAngle = angle;
                best = player;
            }
            return best;
        }

        public bool HandleGroupKey()
        {
            if (aimed == null || Game.groups == null || RecentlyInvited(aimed)) return false;
            invitedAt[aimed.OwnerClientId] = Time.unscaledTime;
            Game.groups.RequestInviteRpc(aimed.OwnerClientId);
            Sfx.Play(SfxId.Notify, 0.55f);
            return true;
        }

        bool RecentlyInvited(PlayerAgent player) => invitedAt.TryGetValue(player.OwnerClientId, out float at) && Time.unscaledTime - at < invitedSeconds;

        void UpdateAim()
        {
            if (aimed == null)
            {
                ShowAim(false);
                return;
            }
            int state = RecentlyInvited(aimed) ? 2 : 1;
            string name = aimed.displayName;
            if (state != shownAim || name != aimName || GameInput.bindingsVersion != aimBindings)
            {
                shownAim = state;
                aimName = name;
                aimBindings = GameInput.bindingsVersion;
                if (state == 2) aim.Set(string.Empty, "Convite enviado para " + UiCoreStyle.Escape(name));
                else aim.Set(GameInput.KeyLabel(GameButton.Group), "Convidar " + UiCoreStyle.Escape(name) + " para o grupo");
            }
            ShowAim(true);
        }

        void ShowAim(bool show)
        {
            if (show == aimShown) return;
            aimShown = show;
            aim.rect.gameObject.SetActive(show);
        }

        void ScanHints(PlayerAgent local, GroupManager groups)
        {
            if (GroupManager.isCoop || shownGroup != 0 || hintLeft > 0f || Time.unscaledTime - joinedAt < 4f) return;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || player == local || !player.IsSpawned || !player.isIdentified || groups.AreAllies(local, player)) continue;
                bool seen = hintedAt.TryGetValue(player.OwnerClientId, out float at);
                bool near = (player.transform.position - local.transform.position).sqrMagnitude <= nearRange * nearRange;
                if (seen && (!near || Time.unscaledTime - at < hintRepeatSeconds)) continue;
                hintedAt[player.OwnerClientId] = Time.unscaledTime;
                string key = KeyText(GameInput.KeyLabel(GameButton.Group), UiTheme.accent);
                string name = "<b>" + UiCoreStyle.Escape(player.displayName) + "</b>";
                ShowHint(near ? name + " está perto: olhe e aperte " + key + " para convidar" : name + " está no servidor: " + key + " abre o grupo");
                return;
            }
        }

        void ShowHint(string text)
        {
            hintLabel.text = text;
            hintPanel.sizeDelta = new Vector2(Mathf.Clamp(UiCoreStyle.Measure(hintLabel, text).x + 32f, 240f, 980f), 38f);
            hintLeft = hintSeconds;
        }

        void UpdateHint()
        {
            if (hintLeft <= 0f) return;
            if (UiFocus.isActive)
            {
                HideHint();
                return;
            }
            bool turn = hud.stack.Claim(hintSlot, true);
            if (turn != hintSlot.shown)
            {
                hintSlot.Show(turn, 38f);
                if (turn) hintTween.In(new Vector2(0f, 14f));
                else hintTween.Out(Vector2.zero, true);
            }
            if (!turn) return;
            hintLeft -= Time.unscaledDeltaTime;
            if (hintLeft <= 0f) HideHint();
        }

        void HideHint()
        {
            hintLeft = 0f;
            hud.stack.Claim(hintSlot, false);
            if (!hintSlot.shown) return;
            hintSlot.Show(false, 0f);
            hintTween.Out(new Vector2(0f, 14f), true);
        }

        static string KeyText(string key, Color color) => "<b>" + UiKit.Colored("[" + key + "]", color) + "</b>";
    }
}
