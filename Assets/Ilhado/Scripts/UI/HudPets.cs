using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Ilhado
{
    public class HudPets : MonoBehaviour, IHudElement, IHudLayer
    {
        const int most = 6;
        const float nameRange = 11f;
        const float moodRange = 4.5f;
        const float scanEvery = 0.25f;
        const float lowest = 0.3f;

        class Tag
        {
            public RectTransform rect;
            public CanvasGroup group;
            public TextMeshProUGUI name;
            public TextMeshProUGUI mood;
            public AnimalBehaviour animal;
            public bool seen;
        }

        readonly Tag[] tags = new Tag[most];
        readonly List<AnimalBehaviour> near = new List<AnimalBehaviour>();
        Hud hud;
        RectTransform space;
        float scanAt;
        bool empty = true;

        public bool isEmpty => empty;

        public void Build(Hud owner)
        {
            hud = owner;
            space = (RectTransform)transform;
            for (int i = 0; i < most; i++)
            {
                var tag = new Tag();
                var middle = new Vector2(0.5f, 0.5f);
                tag.rect = UiKit.CreateRect("Bicho" + i, space);
                UiKit.Place(tag.rect, middle, new Vector2(0.5f, 0f), Vector2.zero, new Vector2(340f, 40f));
                tag.group = tag.rect.gameObject.AddComponent<CanvasGroup>();
                tag.group.alpha = 0f;
                tag.name = Line(tag.rect, "Nome", UiTheme.smallSize, new Color(1f, 0.95f, 0.84f), 18f);
                tag.mood = Line(tag.rect, "Humor", UiTheme.smallSize * 0.86f, UiTheme.textSoft, 0f);
                tag.mood.fontStyle = FontStyles.Italic;
                tags[i] = tag;
            }
        }

        static TextMeshProUGUI Line(RectTransform parent, string name, float size, Color color, float y)
        {
            TextMeshProUGUI label = UiCoreStyle.Line(UiKit.Label(parent, name, string.Empty, size, color, TextAlignmentOptions.Center));
            label.richText = false;
            UiKit.Place(label.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, y), new Vector2(340f, 20f));
            return label;
        }

        void Scan(PlayerAgent player)
        {
            near.Clear();
            Vector3 eye = player.eyePosition;
            IReadOnlyList<AnimalBehaviour> all = AnimalSystem.all;
            for (int i = 0; i < all.Count && near.Count < most; i++)
            {
                AnimalBehaviour animal = all[i];
                if (animal == null || !animal.isAlive || !animal.isTamed || animal.isRidden || animal.isPerched) continue;
                if ((animal.transform.position - eye).sqrMagnitude < nameRange * nameRange) near.Add(animal);
            }
            for (int i = 0; i < most; i++)
            {
                Tag tag = tags[i];
                tag.seen = tag.animal != null && near.Remove(tag.animal) && Visible(eye, tag.animal);
            }
            for (int i = 0; i < most && near.Count > 0; i++)
            {
                if (tags[i].seen || tags[i].group.alpha > 0f) continue;
                tags[i].animal = near[near.Count - 1];
                near.RemoveAt(near.Count - 1);
                tags[i].seen = Visible(eye, tags[i].animal);
            }
            for (int i = 0; i < most; i++)
            {
                if (!tags[i].seen) continue;
                AnimalBehaviour animal = tags[i].animal;
                tags[i].name.text = animal.shownName;
                bool close = (animal.transform.position - eye).sqrMagnitude < (moodRange + animal.kind.length) * (moodRange + animal.kind.length) && animal.IsMine(player);
                tags[i].mood.text = close ? AnimalWords.Mood(animal.kind, animal.isYoung, animal.fedNow, animal.joyNow, animal.isCarrying) : string.Empty;
            }
        }

        static bool Visible(Vector3 eye, AnimalBehaviour animal) => !Physics.Linecast(eye, animal.transform.position + Vector3.up * animal.kind.height, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore);

        void LateUpdate()
        {
            if (hud == null || !hud.isVisible) return;
            PlayerAgent player = Game.localPlayer;
            bool active = player != null && player.isAlive && player.cameraRig != null && player.cameraRig.worldCamera != null && (player.seat == null || !player.seat.isMounted);
            if (active && Time.time >= scanAt)
            {
                scanAt = Time.time + scanEvery;
                Scan(player);
            }
            empty = true;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            for (int i = 0; i < most; i++)
            {
                Tag tag = tags[i];
                Vector2 local = Vector2.zero;
                bool shown = active && tag.seen && tag.animal != null && tag.animal.isAlive && HudProjection.WorldToLocal(player.cameraRig.worldCamera, space, tag.animal.transform.position + Vector3.up * (tag.animal.kind.height * (tag.animal.isYoung ? 0.65f : 1f) + 0.28f), out local);
                if (shown && local.y < space.rect.height * -lowest) shown = false;
                float gap = shown ? Vector3.Distance(tag.animal.transform.position, player.eyePosition) : nameRange;
                float wanted = shown ? Mathf.Clamp01((nameRange - gap) * 0.35f) * 0.85f : 0f;
                float alpha = Mathf.MoveTowards(tag.group.alpha, wanted, dt * 4f);
                if (alpha != tag.group.alpha) tag.group.alpha = alpha;
                if (shown) tag.rect.anchoredPosition = local;
                if (alpha > 0f) empty = false;
            }
        }
    }
}
