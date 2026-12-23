using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class GridView : MonoBehaviour
    {
        static readonly Color reservedColor = new Color(0.16f, 0.2f, 0.13f, 1f);

        readonly List<Image> cells = new List<Image>();
        readonly List<ItemView> views = new List<ItemView>();
        readonly List<ItemView> spare = new List<ItemView>();
        RectTransform cellLayer;
        RectTransform itemLayer;
        Image preview;
        Image previewFrame;
        InventoryScreen screen;
        int shownWidth = -1;
        int shownHeight = -1;
        int shownReserved = -1;
        Image reservedStrip;

        public RectTransform rectTransform { get; private set; }
        public InventoryGridData data { get; private set; }
        public InventoryArea area { get; private set; }
        public InventoryPage page { get; private set; }
        public IReadOnlyList<ItemView> itemViews => views;
        public Vector2 size => new Vector2(Extent(data.width), Extent(data.height));

        public static float Extent(int count) => count > 0 ? count * InventoryUi.pitch - UiTheme.slotSpacing : 0f;

        public static GridView Create(Transform parent, string name, InventoryScreen owner, InventoryGridData source, InventoryArea area, InventoryPage page)
        {
            RectTransform rect = UiKit.CreateRect(name, parent);
            var topLeft = new Vector2(0f, 1f);
            rect.anchorMin = topLeft;
            rect.anchorMax = topLeft;
            rect.pivot = topLeft;
            var view = rect.gameObject.AddComponent<GridView>();
            view.rectTransform = rect;
            view.screen = owner;
            view.data = source;
            view.area = area;
            view.page = page;
            view.cellLayer = view.Layer("Casas");
            view.itemLayer = view.Layer("Itens");
            view.preview = UiKit.Panel(rect, "Previa", Color.clear, false);
            view.preview.rectTransform.anchorMin = topLeft;
            view.preview.rectTransform.anchorMax = topLeft;
            view.preview.rectTransform.pivot = topLeft;
            view.previewFrame = InventoryUi.Frame(view.preview.rectTransform, Color.white, 2f);
            view.preview.gameObject.SetActive(false);
            return view;
        }

        RectTransform Layer(string name)
        {
            RectTransform layer = UiKit.CreateRect(name, rectTransform);
            UiKit.Stretch(layer);
            return layer;
        }

        public InventoryRef Ref(int x, int y) => area == InventoryArea.Page ? InventoryRef.AtPage(page, x, y) : area == InventoryArea.Ground ? InventoryRef.AtGround(x, y) : InventoryRef.AtContainer(x, y);

        public void Render()
        {
            EnsureCells();
            int used = 0;
            for (int i = 0; i < data.entries.Count; i++)
            {
                InventoryEntry entry = data.entries[i];
                if (entry.isEmpty) continue;
                ItemView view;
                if (used < views.Count)
                {
                    view = views[used];
                }
                else
                {
                    view = Rent();
                    views.Add(view);
                }
                used++;
                view.entryIndex = i;
                view.Bind(Ref(entry.x, entry.y), entry.stack, entry.rotated, new Vector2(Extent(entry.width), Extent(entry.height)));
                view.rectTransform.anchoredPosition = new Vector2(entry.x * InventoryUi.pitch, -entry.y * InventoryUi.pitch);
                screen.DecorateView(view);
            }
            for (int i = views.Count - 1; i >= used; i--)
            {
                ItemView view = views[i];
                views.RemoveAt(i);
                Return(view);
            }
        }

        ItemView Rent()
        {
            ItemView view;
            int last = spare.Count - 1;
            if (last >= 0)
            {
                view = spare[last];
                spare.RemoveAt(last);
            }
            else
            {
                view = ItemView.Create(itemLayer, "Item");
            }
            view.screen = screen;
            if (!view.gameObject.activeSelf) view.gameObject.SetActive(true);
            return view;
        }

        void Return(ItemView view)
        {
            if (view.gameObject.activeSelf) view.gameObject.SetActive(false);
            view.Clear();
            spare.Add(view);
        }

        public void Decorate()
        {
            for (int i = 0; i < views.Count; i++) screen.DecorateView(views[i]);
        }

        public void ReleaseAll()
        {
            for (int i = views.Count - 1; i >= 0; i--) Return(views[i]);
            views.Clear();
        }

        void EnsureCells()
        {
            int w = data.width;
            int h = data.height;
            if (w == shownWidth && h == shownHeight && data.reserved == shownReserved) return;
            shownWidth = w;
            shownHeight = h;
            shownReserved = data.reserved;
            ShowReserved();
            rectTransform.sizeDelta = new Vector2(Extent(w), Extent(h));
            int count = w * h;
            var topLeft = new Vector2(0f, 1f);
            while (cells.Count < count)
            {
                Image cell = UiKit.Panel(cellLayer, "Casa", InventoryUi.cellColor);
                cell.rectTransform.anchorMin = topLeft;
                cell.rectTransform.anchorMax = topLeft;
                cell.rectTransform.pivot = topLeft;
                cell.rectTransform.sizeDelta = new Vector2(UiTheme.slotSize, UiTheme.slotSize);
                cells.Add(cell);
            }
            for (int i = 0; i < cells.Count; i++)
            {
                bool active = i < count - shownReserved;
                if (cells[i].gameObject.activeSelf != active) cells[i].gameObject.SetActive(active);
                if (!active) continue;
                cells[i].rectTransform.anchoredPosition = new Vector2(i % w * InventoryUi.pitch, -(i / w) * InventoryUi.pitch);
            }
        }

        void ShowReserved()
        {
            bool show = shownReserved > 0 && shownReserved <= shownWidth;
            if (reservedStrip == null)
            {
                if (!show) return;
                reservedStrip = UiKit.Panel(cellLayer, "Paraquedas", reservedColor, false);
                var topLeft = new Vector2(0f, 1f);
                reservedStrip.rectTransform.anchorMin = topLeft;
                reservedStrip.rectTransform.anchorMax = topLeft;
                reservedStrip.rectTransform.pivot = topLeft;
                InventoryUi.Frame(reservedStrip.rectTransform, UiTheme.border, 1f);
                TMPro.TextMeshProUGUI label = UiCoreStyle.Line(UiKit.Label(reservedStrip.rectTransform, "Nome", "Paraquedas dobrado", UiTheme.smallSize, UiTheme.textDim, TMPro.TextAlignmentOptions.Center));
                UiKit.Stretch(label.rectTransform);
            }
            if (reservedStrip.gameObject.activeSelf != show) reservedStrip.gameObject.SetActive(show);
            if (!show) return;
            reservedStrip.rectTransform.anchoredPosition = new Vector2((shownWidth - shownReserved) * InventoryUi.pitch, -(shownHeight - 1) * InventoryUi.pitch);
            reservedStrip.rectTransform.sizeDelta = new Vector2(Extent(shownReserved), UiTheme.slotSize);
        }

        public bool TryGetCell(Vector2 screenPosition, Camera eventCamera, out Vector2Int cell)
        {
            cell = new Vector2Int(-1, -1);
            if (!InventoryUi.ScreenToLocal(rectTransform, screenPosition, eventCamera, out Vector2 local)) return false;
            int x = Mathf.FloorToInt(local.x / InventoryUi.pitch);
            int y = Mathf.FloorToInt(-local.y / InventoryUi.pitch);
            if (x < 0 || y < 0 || x >= data.width || y >= data.height) return false;
            cell = new Vector2Int(x, y);
            return true;
        }

        public Vector2Int TopLeftFor(Vector2 screenPosition, Camera eventCamera, int width, int height)
        {
            InventoryUi.ScreenToLocal(rectTransform, screenPosition, eventCamera, out Vector2 local);
            float left = local.x - Extent(width) * 0.5f;
            float top = -local.y - Extent(height) * 0.5f;
            int x = Mathf.RoundToInt(left / InventoryUi.pitch);
            int y = Mathf.RoundToInt(top / InventoryUi.pitch);
            x = Mathf.Clamp(x, 0, Mathf.Max(0, data.width - width));
            y = Mathf.Clamp(y, 0, Mathf.Max(0, data.height - height));
            return new Vector2Int(x, y);
        }

        public void ShowPreview(int x, int y, int width, int height, bool valid)
        {
            int x0 = Mathf.Max(0, x);
            int y0 = Mathf.Max(0, y);
            int x1 = Mathf.Min(data.width, x + width);
            int y1 = Mathf.Min(data.height, y + height);
            if (x1 <= x0 || y1 <= y0)
            {
                HidePreview();
                return;
            }
            if (!preview.gameObject.activeSelf) preview.gameObject.SetActive(true);
            Color color = valid ? UiTheme.good : UiTheme.bad;
            preview.color = InventoryUi.WithAlpha(color, 0.26f);
            previewFrame.color = InventoryUi.WithAlpha(color, 0.95f);
            preview.rectTransform.anchoredPosition = new Vector2(x0 * InventoryUi.pitch, -y0 * InventoryUi.pitch);
            preview.rectTransform.sizeDelta = new Vector2(Extent(x1 - x0), Extent(y1 - y0));
        }

        public void HidePreview()
        {
            if (preview != null && preview.gameObject.activeSelf) preview.gameObject.SetActive(false);
        }
    }
}
