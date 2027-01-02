using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class SignScreen : UiScreen
    {
        const float windowWidth = 600f;
        const float maxDistance = 6.5f;

        TMP_InputField field;
        FarmSign sign;

        protected override void Build()
        {
            UiKit.Stretch(rect);
            UiCoreStyle.Overlay(rect, UiTheme.overlay);
            UiCoreStyle.Window(rect, "Window", "O que a placa diz?", new Vector2(windowWidth, 270f), out RectTransform body, out TextMeshProUGUI title);
            UiCoreStyle.CloseButton((RectTransform)title.transform.parent, Close);
            field = UiKit.InputField(body, "Texto", "Cuidado com o galo", UiTheme.headerSize);
            field.lineType = TMP_InputField.LineType.SingleLine;
            field.richText = false;
            field.characterLimit = FarmSign.longest;
            field.onSubmit.AddListener(_ => Confirm());
            UiCoreStyle.TopLeft((RectTransform)field.transform, 0f, 10f, windowWidth - UiTheme.gapLarge * 2f, 56f);
            Button confirm = UiCoreStyle.AccentButton(body, "Confirm", "Escrever", Confirm);
            UiKit.Place((RectTransform)confirm.transform, new Vector2(1f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(190f, UiTheme.buttonHeight));
        }

        public void Ask(FarmSign target)
        {
            sign = target;
            Open();
        }

        protected override void OnOpened()
        {
            field.text = sign != null ? sign.written : string.Empty;
            UiCoreStyle.Select(field);
            field.ActivateInputField();
            Sfx.Play(SfxId.UiOpen, 0.5f);
        }

        protected override void OnClosed()
        {
            sign = null;
            Sfx.Play(SfxId.UiClose, 0.4f);
        }

        void Update()
        {
            if (!isOpen) return;
            PlayerAgent player = Game.localPlayer;
            if (sign == null || !sign.isUsable || player == null || !player.isAlive || Vector3.Distance(player.eyePosition, sign.transform.position) > maxDistance) Close();
        }

        void Confirm()
        {
            if (!isOpen || sign == null) return;
            sign.AskWrite(field.text);
            Sfx.Play(SfxId.UiConfirm, 0.6f);
            Close();
        }
    }
}
