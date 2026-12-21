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
        public float hintRepeatSeconds = 240f;
        public float invitedSeconds = 6f;
        public float scanInterval = 0.12f;

        Hud hud;
        RectTransform invitePanel;
        UiCoreTween inviteTween;
        TextMeshProUGUI inviteTitle;
        TextMeshProUGUI inviteKeys;
        Image inviteTimer;
        RectTransform aimPanel;
        TextMeshProUGUI aimLabel;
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
        string aimName;
        float nextScan;
        float hintUntil;
        float joinedAt = -1f;
        bool aimShown;

        public PlayerAgent inviteTarget => aimed;
        public string shownInvite => shownGroup != 0 ? inviteTitle.text : string.Empty;
        public string shownHint => hintUntil > 0f ? hintLabel.text : string.Empty;

        public void Build(Hud owner)
        {
            hud = owner;
            var top = new Vector2(0.5f, 1f);
            Image invite = UiKit.Panel(transform, "Invite", new Color(UiTheme.panel.r, UiTheme.panel.g, UiTheme.panel.b, 0.94f), false);
            invitePanel = invite.rectTransform;
            UiKit.Place(invitePanel, top, top, new Vector2(0f, -244f), new Vector2(560f, 92f));
            UiKit.Outline(invitePanel, new Color(UiTheme.good.r, UiTheme.good.g, UiTheme.good.b, 0.65f), 2f);
            inviteTitle = UiCoreStyle.Line(UiKit.Label(invitePanel, "Title", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Center));
            inviteTitle.fontStyle = FontStyles.Bold;
            UiKit.Stretch(inviteTitle.rectTransform, 16f, 16f, 10f, 48f);
            inviteKeys = UiCoreStyle.Line(UiKit.Label(invitePanel, "Keys", string.Empty, UiTheme.bodySize - 1f, UiTheme.text, TextAlignmentOptions.Center));
            UiKit.Stretch(inviteKeys.rectTransform, 16f, 16f, 46f, 12f);
            inviteTimer = UiKit.Panel(invitePanel, "Timer", UiTheme.good, false);
            RectTransform timerRect = inviteTimer.rectTransform;
            timerRect.anchorMin = Vector2.zero;
            timerRect.anchorMax = new Vector2(1f, 0f);
            timerRect.pivot = Vector2.zero;
            timerRect.anchoredPosition = Vector2.zero;
            timerRect.sizeDelta = new Vector2(0f, 4f);
            inviteTween = UiCoreTween.Attach(invitePanel, 0.18f);
            inviteTween.Hide();
            var middle = new Vector2(0.5f, 0.5f);
            Image aim = UiKit.Panel(transform, "AimInvite", new Color(UiTheme.panel.r, UiTheme.panel.g, UiTheme.panel.b, 0.88f), false);
            aimPanel = aim.rectTransform;
            UiKit.Place(aimPanel, middle, new Vector2(0.5f, 1f), new Vector2(0f, -108f), new Vector2(360f, 38f));
            UiKit.Outline(aimPanel, UiTheme.border, 1f);
            aimLabel = UiCoreStyle.Line(UiKit.Label(aimPanel, "Text", string.Empty, UiTheme.bodySize - 1f, UiTheme.text, TextAlignmentOptions.Center));
            UiKit.Stretch(aimLabel.rectTransform, 14f, 14f, 0f, 0f);
            aimPanel.gameObject.SetActive(false);
            Image hint = UiKit.Panel(transform, "Hint", new Color(UiTheme.panel.r, UiTheme.panel.g, UiTheme.panel.b, 0.88f), false);
            hintPanel = hint.rectTransform;
            UiKit.Place(hintPanel, top, top, new Vector2(0f, -198f), new Vector2(620f, 38f));
            UiKit.Outline(hintPanel, UiTheme.border, 1f);
            hintLabel = UiCoreStyle.Line(UiKit.Label(hintPanel, "Text", string.Empty, UiTheme.smallSize + 1f, UiTheme.text, TextAlignmentOptions.Center));
            UiKit.Stretch(hintLabel.rectTransform, 14f, 14f, 0f, 0f);
            hintTween = UiCoreTween.Attach(hintPanel, 0.18f);
            hintTween.Hide();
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
            if (hintUntil > 0f && (Time.unscaledTime >= hintUntil || UiFocus.isActive)) HideHint();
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
            if (current != shownGroup)
            {
                shownGroup = current;
                if (current == 0) inviteTween.Out(new Vector2(0f, 20f), true);
                else
                {
                    shownGroupName = null;
                    inviteKeys.text = KeyText(GroupKeys.acceptLabel, UiTheme.good) + " Aceitar        " + KeyText(GroupKeys.declineLabel, UiTheme.bad) + " Recusar";
                    inviteTween.In(new Vector2(0f, 24f));
                }
            }
            if (current == 0) return;
            string groupName = groups.GroupName(current);
            if (groupName != shownGroupName)
            {
                shownGroupName = groupName;
                inviteTitle.text = UiCoreStyle.Escape(groups.PendingInviter(current)) + " te convidou para " + UiKit.Colored(UiCoreStyle.Escape(groupName), UiTheme.good);
            }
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
                string text = state == 2 ? "Convite enviado para " + UiCoreStyle.Escape(name) : KeyText(GameInput.KeyLabel(GameButton.Group), UiTheme.accent) + " Convidar " + UiCoreStyle.Escape(name) + " para o grupo";
                aimLabel.text = text;
                aimPanel.sizeDelta = new Vector2(Mathf.Clamp(aimLabel.GetPreferredValues(text).x + 32f, 160f, 720f), 38f);
            }
            ShowAim(true);
        }

        void ShowAim(bool show)
        {
            if (show == aimShown) return;
            aimShown = show;
            aimPanel.gameObject.SetActive(show);
        }

        void ScanHints(PlayerAgent local, GroupManager groups)
        {
            if (GroupManager.isCoop || shownGroup != 0 || hintUntil > 0f || Time.unscaledTime - joinedAt < 4f) return;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || player == local || !player.IsSpawned || !player.isIdentified || groups.AreAllies(local, player)) continue;
                bool seen = hintedAt.TryGetValue(player.OwnerClientId, out float at);
                bool near = (player.transform.position - local.transform.position).sqrMagnitude <= nearRange * nearRange;
                if (seen && (!near || Time.unscaledTime - at < hintRepeatSeconds)) continue;
                hintedAt[player.OwnerClientId] = Time.unscaledTime;
                string key = KeyText(GameInput.KeyLabel(GameButton.Group), UiTheme.accent);
                ShowHint(near ? UiCoreStyle.Escape(player.displayName) + " está perto. Olhe para ele e aperte " + key + " para convidar para o grupo" : UiCoreStyle.Escape(player.displayName) + " está no servidor. " + key + " abre o grupo: convide para jogarem juntos");
                return;
            }
        }

        void ShowHint(string text)
        {
            hintLabel.text = text;
            hintPanel.sizeDelta = new Vector2(Mathf.Clamp(hintLabel.GetPreferredValues(text).x + 32f, 240f, 980f), 38f);
            hintUntil = Time.unscaledTime + hintSeconds;
            hintTween.In(new Vector2(0f, 14f));
        }

        void HideHint()
        {
            hintUntil = 0f;
            hintTween.Out(new Vector2(0f, 14f), true);
        }

        static string KeyText(string key, Color color) => "<b>" + UiKit.Colored("[" + key + "]", color) + "</b>";
    }
}
