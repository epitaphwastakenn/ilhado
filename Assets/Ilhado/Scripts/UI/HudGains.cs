using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class HudGains : MonoBehaviour, IHudElement, IHudLayer
    {
        const float rowHeight = 36f;
        const float rowGap = 4f;
        const float rowWidth = 262f;
        const float sideGap = 12f;
        const float weaponSide = 372f;
        const float sideBottom = 28f;
        const float raisedBottom = 184f;

        public int maxRows = 4;
        public int maxPops = 14;
        public float rowLife = 2.8f;
        public float popLife = 1.05f;
        public float popRise = 74f;
        public float popMergeTime = 0.15f;

        static readonly Color popColor = new Color(0.8f, 1f, 0.72f, 1f);

        class Row
        {
            public RectTransform rect;
            public CanvasGroup group;
            public Image icon;
            public TextMeshProUGUI amountLabel;
            public TextMeshProUGUI nameLabel;
            public TextMeshProUGUI totalLabel;
            public ushort item;
            public int amount;
            public float age;
            public float bump;
            public float y;
            public bool placed;
        }

        class Pop
        {
            public RectTransform rect;
            public CanvasGroup group;
            public Image icon;
            public TextMeshProUGUI label;
            public ushort item;
            public int amount;
            public Vector3 world;
            public float sway;
            public float age;
        }

        Hud hud;
        RectTransform space;
        RectTransform column;
        readonly List<Row> rows = new List<Row>();
        readonly Stack<Row> freeRows = new Stack<Row>();
        readonly List<Pop> pops = new List<Pop>();
        readonly Stack<Pop> freePops = new Stack<Pop>();

        public int rowCount => rows.Count;
        public int popCount => pops.Count;

        public bool isEmpty => rows.Count == 0 && pops.Count == 0;

        public void Build(Hud owner)
        {
            hud = owner;
            space = (RectTransform)transform;
            column = UiKit.CreateRect("Column", transform);
            UiKit.Place(column, new Vector2(0.5f, 0f), new Vector2(0f, 0f), Vector2.zero, new Vector2(rowWidth, 10f));
            GameEvents.resourceGained += Show;
        }

        void OnDestroy()
        {
            GameEvents.resourceGained -= Show;
        }

        public void Clear()
        {
            for (int i = rows.Count - 1; i >= 0; i--) ReleaseRow(i);
            for (int i = pops.Count - 1; i >= 0; i--) ReleasePop(i);
        }

        void Show(ushort item, int amount, int total, Vector3 point)
        {
            if (hud == null || !hud.isVisible || amount <= 0) return;
            ItemDefinition definition = Game.items != null ? Game.items.Get(item) : null;
            if (definition == null) return;
            AddRow(definition, item, amount, total);
            AddPop(definition, item, amount, point);
        }

        void AddRow(ItemDefinition definition, ushort item, int amount, int total)
        {
            Row row = null;
            for (int i = 0; i < rows.Count; i++)
            {
                if (rows[i].item == item) row = rows[i];
            }
            if (row == null)
            {
                while (rows.Count >= Mathf.Max(1, maxRows)) ReleaseRow(0);
                row = freeRows.Count > 0 ? freeRows.Pop() : CreateRow();
                row.item = item;
                row.amount = 0;
                row.age = 0f;
                row.placed = false;
                row.group.alpha = 0f;
                row.icon.sprite = definition.icon;
                row.icon.enabled = definition.icon != null;
                row.nameLabel.text = definition.displayName;
                row.rect.gameObject.SetActive(true);
                rows.Add(row);
            }
            row.amount += amount;
            row.age = Mathf.Min(row.age, 0.12f);
            row.bump = 1f;
            row.amountLabel.SetText("+{0}", row.amount);
            row.totalLabel.SetText("{0}", total);
            Arrange(row);
        }

        static void Arrange(Row row)
        {
            float amountWidth = Mathf.Ceil(row.amountLabel.GetPreferredValues().x);
            float totalWidth = Mathf.Ceil(row.totalLabel.GetPreferredValues().x);
            row.amountLabel.rectTransform.sizeDelta = new Vector2(amountWidth + 2f, rowHeight);
            row.totalLabel.rectTransform.sizeDelta = new Vector2(totalWidth + 2f, rowHeight);
            float left = 44f + amountWidth + 8f;
            row.nameLabel.rectTransform.anchoredPosition = new Vector2(left, 0f);
            row.nameLabel.rectTransform.sizeDelta = new Vector2(Mathf.Max(20f, rowWidth - left - totalWidth - 20f), rowHeight);
        }

        void AddPop(ItemDefinition definition, ushort item, int amount, Vector3 point)
        {
            Pop pop = null;
            for (int i = 0; i < pops.Count; i++)
            {
                if (pops[i].item == item && pops[i].age < popMergeTime && (pops[i].world - point).sqrMagnitude < 1f) pop = pops[i];
            }
            if (pop == null)
            {
                if (pops.Count >= Mathf.Max(2, maxPops)) ReleasePop(0);
                pop = freePops.Count > 0 ? freePops.Pop() : CreatePop();
                pop.item = item;
                pop.amount = 0;
                pop.sway = Random.Range(-26f, 26f);
                pop.icon.sprite = definition.icon;
                pop.icon.enabled = definition.icon != null;
                pop.rect.gameObject.SetActive(true);
                pops.Add(pop);
            }
            pop.world = point;
            pop.age = 0f;
            pop.amount += amount;
            pop.label.SetText("+{0}", pop.amount);
            float labelWidth = Mathf.Ceil(pop.label.GetPreferredValues().x);
            float total = 40f + labelWidth;
            pop.icon.rectTransform.anchoredPosition = new Vector2(-total * 0.5f, 0f);
            pop.label.rectTransform.anchoredPosition = new Vector2(-total * 0.5f + 40f, 0f);
            pop.rect.SetAsLastSibling();
            PlacePop(pop, HudProjection.LocalCamera());
        }

        Row CreateRow()
        {
            var row = new Row();
            Image background = UiKit.Panel(column, "Gain", new Color(UiTheme.panel.r, UiTheme.panel.g, UiTheme.panel.b, 0.82f), false);
            row.rect = background.rectTransform;
            UiKit.Place(row.rect, Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(rowWidth, rowHeight));
            row.group = row.rect.gameObject.AddComponent<CanvasGroup>();
            row.group.blocksRaycasts = false;
            row.group.interactable = false;
            row.icon = UiKit.Icon(row.rect, "Icon", null);
            UiKit.Place(row.icon.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(23f, 0f), new Vector2(30f, 30f));
            row.icon.preserveAspect = true;
            row.amountLabel = Label(row.rect, "Amount", UiTheme.bodySize, UiTheme.good, TextAlignmentOptions.Left);
            row.amountLabel.fontStyle = FontStyles.Bold;
            UiKit.Place(row.amountLabel.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(44f, 0f), new Vector2(60f, rowHeight));
            row.nameLabel = Label(row.rect, "Name", UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Left);
            row.nameLabel.overflowMode = TextOverflowModes.Ellipsis;
            row.nameLabel.enableAutoSizing = true;
            row.nameLabel.fontSizeMin = 13f;
            row.nameLabel.fontSizeMax = UiTheme.smallSize;
            UiKit.Place(row.nameLabel.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(96f, 0f), new Vector2(100f, rowHeight));
            row.totalLabel = Label(row.rect, "Total", UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Right);
            UiKit.Place(row.totalLabel.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-12f, 0f), new Vector2(50f, rowHeight));
            return row;
        }

        Pop CreatePop()
        {
            var pop = new Pop();
            pop.rect = UiKit.CreateRect("Pop", space);
            UiKit.Place(pop.rect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(10f, 10f));
            pop.group = pop.rect.gameObject.AddComponent<CanvasGroup>();
            pop.group.blocksRaycasts = false;
            pop.group.interactable = false;
            pop.icon = UiKit.Icon(pop.rect, "Icon", null);
            UiKit.Place(pop.icon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(36f, 36f));
            pop.icon.preserveAspect = true;
            pop.label = UiCoreStyle.OutlinedText(pop.rect, "Amount", string.Empty, 28f, popColor, TextAlignmentOptions.Left);
            pop.label.fontStyle = FontStyles.Bold;
            pop.label.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.Place(pop.label.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(120f, 40f));
            return pop;
        }

        static TextMeshProUGUI Label(Transform parent, string name, float size, Color color, TextAlignmentOptions alignment)
        {
            TextMeshProUGUI label = UiKit.Label(parent, name, string.Empty, size, color, alignment);
            label.textWrappingMode = TextWrappingModes.NoWrap;
            return label;
        }

        void ReleaseRow(int index)
        {
            Row row = rows[index];
            rows.RemoveAt(index);
            row.rect.gameObject.SetActive(false);
            freeRows.Push(row);
        }

        void ReleasePop(int index)
        {
            Pop pop = pops[index];
            pops.RemoveAt(index);
            pop.rect.gameObject.SetActive(false);
            freePops.Push(pop);
        }

        void Update()
        {
            if (rows.Count == 0 && pops.Count == 0) return;
            if (hud == null || !hud.isVisible)
            {
                Clear();
                return;
            }
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            UpdateRows(dt);
            UpdatePops(dt);
        }

        void UpdateRows(float dt)
        {
            if (rows.Count == 0) return;
            float hotbarHalf = (GameInput.hotbarCount * 70f - 6f) * 0.5f;
            bool fits = space.rect.width * 0.5f - hotbarHalf - weaponSide > rowWidth + sideGap;
            column.anchoredPosition = fits ? new Vector2(hotbarHalf + sideGap, sideBottom) : new Vector2(hotbarHalf - rowWidth, raisedBottom);
            for (int i = rows.Count - 1; i >= 0; i--)
            {
                rows[i].age += dt;
                if (rows[i].age >= rowLife) ReleaseRow(i);
            }
            float blend = 1f - Mathf.Exp(-16f * dt);
            float y = 0f;
            for (int i = rows.Count - 1; i >= 0; i--)
            {
                Row row = rows[i];
                if (!row.placed)
                {
                    row.placed = true;
                    row.y = y;
                }
                row.y = Mathf.Lerp(row.y, y, blend);
                float enter = Mathf.Clamp01(row.age / 0.12f);
                float exit = Mathf.Clamp01((rowLife - row.age) / 0.35f);
                row.bump = Mathf.MoveTowards(row.bump, 0f, dt / 0.22f);
                float grow = 1f + 0.22f * row.bump * row.bump;
                row.amountLabel.rectTransform.localScale = new Vector3(grow, grow, 1f);
                row.rect.anchoredPosition = new Vector2(-14f * (1f - enter) * (1f - enter), row.y);
                row.group.alpha = Mathf.Max(row.group.alpha * (exit >= 1f ? 1f : 0f), Mathf.Min(enter, exit));
                y += rowHeight + rowGap;
            }
        }

        void UpdatePops(float dt)
        {
            Camera camera = HudProjection.LocalCamera();
            for (int i = pops.Count - 1; i >= 0; i--)
            {
                pops[i].age += dt;
                if (pops[i].age >= popLife) ReleasePop(i);
                else PlacePop(pops[i], camera);
            }
        }

        void PlacePop(Pop pop, Camera camera)
        {
            if (!HudProjection.WorldToLocal(camera, space, pop.world, out Vector2 local))
            {
                pop.group.alpha = 0f;
                return;
            }
            float u = Mathf.Clamp01(pop.age / popLife);
            float inverse = 1f - u;
            float eased = 1f - inverse * inverse * inverse;
            pop.rect.anchoredPosition = local + new Vector2(pop.sway * eased, popRise * eased);
            float scale = pop.age < 0.1f ? Mathf.Lerp(1.45f, 1f, pop.age / 0.1f) : 1f;
            pop.rect.localScale = new Vector3(scale, scale, 1f);
            pop.group.alpha = u < 0.6f ? 1f : 1f - (u - 0.6f) / 0.4f;
        }
    }
}
