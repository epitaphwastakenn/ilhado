using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class HudGroup : MonoBehaviour, IHudElement
    {
        const float inviteWidth = 560f;
        const float inviteHeight = 96f;
        const float compactHeight = 40f;

        Hud hud;
        RectTransform invitePanel;
        UiCoreTween inviteTween;
        TextMeshProUGUI inviteTitle;
        UiHints inviteKeys;
        Image inviteTimer;
        int shownGroup;
        string shownGroupName;
        int inviteBindings = -1;
        HudSlot inviteSlot;
        bool compact;

        public string shownInvite => shownGroup != 0 ? inviteTitle.text : string.Empty;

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
            GameEvents.sessionEnded += ResetSession;
        }

        void OnDestroy()
        {
            GameEvents.sessionEnded -= ResetSession;
        }

        void ResetSession()
        {
            shownGroup = 0;
            inviteTween.Hide();
            inviteSlot.Show(false, 0f);
            hud.stack.Claim(inviteSlot, false);
        }

        void Update()
        {
            PlayerAgent local = Game.localPlayer;
            GroupManager groups = Game.groups;
            bool ready = hud != null && hud.root != null && hud.root.inGame && local != null && groups != null && groups.IsSpawned;
            if (!ready) return;
            UpdateInvite(groups, local);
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
    }
}
