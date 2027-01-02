using Unity.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class AnimalScreen : UiScreen, IMenuFocus
    {
        const float windowWidth = 560f;
        const float windowHeight = 400f;
        const float inner = windowWidth - UiTheme.gapLarge * 2f;
        const float farthest = 9f;

        TMP_InputField field;
        TextMeshProUGUI story;
        Button orderButton;
        Button saddleButton;
        Button freeButton;
        UiCoreTween tween;
        AnimalBehaviour animal;
        bool asked;
        float refreshAt;

        protected override void Build()
        {
            UiKit.Stretch(rect);
            UiCoreStyle.Overlay(rect, UiTheme.overlay);
            RectTransform window = UiCoreStyle.Window(rect, "Window", "Cuidar", new Vector2(windowWidth, windowHeight), out RectTransform body, out _);
            field = UiKit.InputField(body, "Nome", "Dê um nome", UiTheme.headerSize);
            field.lineType = TMP_InputField.LineType.SingleLine;
            field.richText = false;
            field.characterLimit = NetText.maxPlayerNameLength;
            field.restoreOriginalTextOnEscape = false;
            field.onValidateInput = Allow;
            field.onSubmit.AddListener(_ => Save());
            UiCoreStyle.TopLeft((RectTransform)field.transform, 0f, 0f, inner, 52f);
            story = UiKit.Label(body, "Ficha", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.TopLeft);
            story.richText = false;
            UiCoreStyle.TopLeft(story.rectTransform, 2f, 66f, inner, 104f);
            float half = (inner - UiTheme.gapSmall) * 0.5f;
            orderButton = UiCoreStyle.Button(body, "Ordem", string.Empty, Order);
            UiCoreStyle.TopLeft((RectTransform)orderButton.transform, 0f, 180f, half, 42f);
            saddleButton = UiCoreStyle.Button(body, "Sela", "Tirar a sela", Unsaddle);
            UiCoreStyle.TopLeft((RectTransform)saddleButton.transform, half + UiTheme.gapSmall, 180f, half, 42f);
            freeButton = UiCoreStyle.Button(body, "Soltar", string.Empty, Free, UiTheme.smallSize);
            UiKit.Place((RectTransform)freeButton.transform, Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(190f, UiTheme.buttonHeight));
            Button done = UiCoreStyle.AccentButton(body, "Pronto", "Pronto", Save);
            UiKit.Place((RectTransform)done.transform, new Vector2(1f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(190f, UiTheme.buttonHeight));
            tween = UiCoreTween.Attach(window);
        }

        public void Show(AnimalBehaviour target)
        {
            if (target == null || isOpen) return;
            animal = target;
            Open();
        }

        protected override void OnOpened()
        {
            transform.SetAsLastSibling();
            field.text = animal.petName.Value.ToString();
            asked = false;
            Refresh();
            tween.In(new Vector2(0f, -14f));
            Sfx.Play(SfxId.UiOpen, 0.5f);
        }

        protected override void OnClosed()
        {
            animal = null;
            Sfx.Play(SfxId.UiClose, 0.4f);
        }

        public void FocusDefault() => UiCoreStyle.Select(field);

        static char Allow(string text, int index, char added)
        {
            if (!char.IsLetterOrDigit(added) && added != ' ' && added != '-' && added != '.') return '\0';
            return Encoding.UTF8.GetByteCount(text) + Encoding.UTF8.GetByteCount(added.ToString()) > NetText.maxPlayerNameBytes ? '\0' : added;
        }

        void Update()
        {
            if (!isOpen) return;
            PlayerAgent player = Game.localPlayer;
            if (animal == null || !animal.isAlive || player == null || !player.isAlive || (player.transform.position - animal.transform.position).sqrMagnitude > farthest * farthest)
            {
                Close();
                return;
            }
            if (Time.unscaledTime >= refreshAt) Refresh();
        }

        void Refresh()
        {
            refreshAt = Time.unscaledTime + 0.3f;
            AnimalKind kind = animal.kind;
            string mood = AnimalWords.Mood(kind, animal.isYoung, animal.fedNow, animal.joyNow, animal.isCarrying);
            string text = (animal.isYoung ? "Filhote de " + kind.name.ToLowerInvariant() : kind.name) + ", " + mood + ".\nGosta de " + AnimalWords.FoodList(kind) + ".";
            if (animal.owner.Length > 0) text += "\nDe " + animal.owner + ".";
            if (animal.hasProduct) text += "\n" + Harvest(kind);
            story.text = text;
            UiCoreStyle.Caption(orderButton).text = animal.follows ? "Ficar aqui" : "Vir comigo";
            UiCoreStyle.Caption(freeButton).text = asked ? "Soltar mesmo?" : "Soltar no mundo";
            saddleButton.gameObject.SetActive(animal.isSaddled);
        }

        static string Harvest(AnimalKind kind)
        {
            switch (kind.product)
            {
                case "leite": return "Tem leite: traga um balde.";
                case "la": return "A lã está no ponto: traga a tesoura.";
                case "ovo": return "Tem ovo.";
                default: return "Achou alguma coisa no chão.";
            }
        }

        void Order()
        {
            animal.OrderRpc(!animal.follows);
            Save();
        }

        void Unsaddle()
        {
            animal.UnsaddleRpc();
            Save();
        }

        void Free()
        {
            if (!asked)
            {
                asked = true;
                Refresh();
                return;
            }
            animal.ReleaseRpc();
            Close();
        }

        void Save()
        {
            if (!isOpen) return;
            string typed = field.text.Trim();
            if (animal != null && typed.Length > 0 && typed != animal.petName.Value.ToString()) animal.RenameRpc(BuildingSystem.ToFixed32(typed));
            Close();
        }
    }
}
