using System;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class NameScreen : UiScreen, IMenuFocus
    {
        public const int leastLetters = 3;
        const float windowWidth = 600f;
        const float windowHeight = 330f;

        TMP_InputField field;
        TextMeshProUGUI hint;
        Button confirmButton;
        UiCoreTween tween;
        Action pending;

        public override bool closeOnEscape => false;

        public static bool isNeeded => NetText.SameName(NetText.CleanPlayerName(GameSettings.playerName), NetText.defaultPlayerName);

        protected override void Build()
        {
            UiKit.Stretch(rect);
            UiCoreStyle.Overlay(rect, UiTheme.overlay);
            RectTransform window = UiCoreStyle.Window(rect, "Window", "Como quer ser chamado?", new Vector2(windowWidth, windowHeight), out RectTransform body, out _);
            TextMeshProUGUI message = UiKit.Label(body, "Message", "Escolha seu apelido. É com ele que seus amigos vão ver você na ilha.", UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.TopLeft);
            UiKit.Stretch(message.rectTransform);
            field = UiKit.InputField(body, "Name", "Seu apelido", UiTheme.headerSize);
            field.lineType = TMP_InputField.LineType.SingleLine;
            field.richText = false;
            field.characterLimit = NetText.maxPlayerNameLength;
            field.restoreOriginalTextOnEscape = false;
            field.onFocusSelectAll = false;
            field.onValidateInput = Allow;
            field.onValueChanged.AddListener(Check);
            field.onSubmit.AddListener(_ => Confirm());
            field.onEndEdit.AddListener(_ => Resume());
            UiCoreStyle.TopLeft((RectTransform)field.transform, 0f, 74f, windowWidth - UiTheme.gapLarge * 2f, 56f);
            hint = UiCoreStyle.Line(UiKit.Label(body, "Hint", string.Empty, UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.TopLeft));
            UiCoreStyle.TopLeft(hint.rectTransform, 2f, 138f, windowWidth - UiTheme.gapLarge * 2f, 28f);
            confirmButton = UiCoreStyle.AccentButton(body, "Confirm", "Pronto", Confirm);
            UiKit.Place((RectTransform)confirmButton.transform, new Vector2(1f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(190f, UiTheme.buttonHeight));
            tween = UiCoreTween.Attach(window);
        }

        public void Ask(Action onReady)
        {
            pending = onReady;
            Open();
        }

        protected override void OnOpened()
        {
            transform.SetAsLastSibling();
            field.text = string.Empty;
            Check(string.Empty);
            tween.In(new Vector2(0f, -16f));
            FocusDefault();
            Sfx.Play(SfxId.UiOpen, 0.5f);
        }

        public void FocusDefault()
        {
            UiCoreStyle.Select(field);
            field.ActivateInputField();
        }

        protected override void OnClosed()
        {
            pending = null;
            Sfx.Play(SfxId.UiClose, 0.4f);
        }

        void Resume()
        {
            if (isOpen && field.wasCanceled) field.ActivateInputField();
        }

        static char Allow(string text, int index, char added)
        {
            if (!char.IsLetterOrDigit(added) && added != ' ' && added != '_' && added != '-' && added != '.') return '\0';
            return Encoding.UTF8.GetByteCount(text) + Encoding.UTF8.GetByteCount(added.ToString()) > NetText.maxPlayerNameBytes ? '\0' : added;
        }

        static string Problem(string typed)
        {
            string name = typed != null ? typed.Trim() : string.Empty;
            if (name.Length < leastLetters) return "De 3 a 20 letras ou números.";
            return NetText.SameName(name, NetText.defaultPlayerName) ? "Esse todo mundo já tem. Escolha um só seu." : null;
        }

        void Check(string typed)
        {
            string problem = Problem(typed);
            hint.text = problem ?? "Você pode mudar depois em Personagem.";
            confirmButton.interactable = problem == null;
        }

        void Confirm()
        {
            if (!isOpen) return;
            string typed = field.text;
            if (Problem(typed) != null)
            {
                Sfx.Play(SfxId.UiError, 0.5f);
                FocusDefault();
                return;
            }
            GameSettings.playerName = typed.Trim();
            GameSettings.Save();
            Action action = pending;
            pending = null;
            Close();
            Sfx.Play(SfxId.UiConfirm, 0.6f);
            action?.Invoke();
        }
    }
}
