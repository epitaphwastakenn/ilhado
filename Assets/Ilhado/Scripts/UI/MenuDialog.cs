using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class MenuDialog : UiScreen, IMenuFocus
    {
        const float windowWidth = 580f;

        RectTransform window;
        TextMeshProUGUI titleLabel;
        TextMeshProUGUI messageLabel;
        Button confirmButton;
        Button cancelButton;
        UiCoreTween tween;
        Action pending;

        protected override void Build()
        {
            UiKit.Stretch(rect);
            UiCoreStyle.Overlay(rect, UiTheme.overlay);
            window = UiCoreStyle.Window(rect, "Window", "Confirmar", new Vector2(windowWidth, 260f), out RectTransform body, out titleLabel);
            messageLabel = UiKit.Label(body, "Message", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.TopLeft);
            UiKit.Stretch(messageLabel.rectTransform, 0f, 0f, 0f, UiTheme.buttonHeight + UiTheme.gapLarge);
            confirmButton = UiCoreStyle.AccentButton(body, "Confirm", "Confirmar", Confirm);
            UiKit.Place((RectTransform)confirmButton.transform, new Vector2(1f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(190f, UiTheme.buttonHeight));
            cancelButton = UiCoreStyle.Button(body, "Cancel", "Cancelar", Close);
            UiKit.Place((RectTransform)cancelButton.transform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-202f, 0f), new Vector2(160f, UiTheme.buttonHeight));
            tween = UiCoreTween.Attach(window);
        }

        public void Show(string title, string message, string confirmLabel, Action onConfirm)
        {
            titleLabel.text = title;
            messageLabel.text = message;
            UiCoreStyle.SetCaption(confirmButton, string.IsNullOrEmpty(confirmLabel) ? "Confirmar" : confirmLabel);
            if (isOpen) Close();
            pending = onConfirm;
            Open();
        }

        protected override void OnOpened()
        {
            transform.SetAsLastSibling();
            float height = UiCoreStyle.Measure(messageLabel, messageLabel.text, windowWidth - UiTheme.gapLarge * 2f).y;
            window.sizeDelta = new Vector2(windowWidth, UiCoreStyle.headerHeight + UiTheme.gapLarge * 2f + height + UiTheme.gapHuge + UiTheme.buttonHeight);
            tween.In(new Vector2(0f, -16f));
            FocusDefault();
            Sfx.Play(SfxId.UiOpen, 0.5f);
        }

        public void FocusDefault()
        {
            UiCoreStyle.Select(cancelButton);
        }

        protected override void OnClosed()
        {
            pending = null;
            Sfx.Play(SfxId.UiClose, 0.4f);
        }

        void Confirm()
        {
            Action action = pending;
            pending = null;
            Close();
            action?.Invoke();
        }
    }
}
