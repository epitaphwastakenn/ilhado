using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class MenuDialog : UiScreen, IMenuFocus
    {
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
            UiCoreStyle.Overlay(rect, new Color(0f, 0f, 0f, 0.62f));
            window = UiCoreStyle.Window(rect, "Window", "Confirmar", new Vector2(620f, 280f), out RectTransform body, out titleLabel);
            messageLabel = UiKit.Label(body, "Message", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.TopLeft);
            UiKit.Stretch(messageLabel.rectTransform, 0f, 0f, 0f, 64f);
            confirmButton = UiCoreStyle.AccentButton(body, "Confirm", "Confirmar", Confirm);
            UiKit.Place((RectTransform)confirmButton.transform, new Vector2(1f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(200f, 50f));
            cancelButton = UiCoreStyle.Button(body, "Cancel", "Cancelar", Close);
            UiKit.Place((RectTransform)cancelButton.transform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-212f, 0f), new Vector2(180f, 50f));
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
