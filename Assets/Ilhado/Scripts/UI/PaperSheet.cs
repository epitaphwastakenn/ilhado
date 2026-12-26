using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public sealed class PaperSheet
    {
        static readonly Color black = new Color(0.05f, 0.05f, 0.07f, 1f);
        static readonly Color blue = new Color(0.05f, 0.1f, 0.38f, 1f);
        static readonly Color pencil = new Color(0.17f, 0.17f, 0.2f, 0.95f);
        static readonly Color faint = new Color(0.12f, 0.12f, 0.16f, 0.4f);
        static readonly Color red = new Color(0.7f, 0.12f, 0.1f, 0.78f);
        static readonly Color teal = new Color(0.02f, 0.27f, 0.28f, 1f);
        static readonly Color navy = new Color(0.05f, 0.09f, 0.28f, 1f);

        const int longText = 380;
        const float smallest = 22f;
        const float contractGap = 44f;

        static readonly Vector2 contractPage = new Vector2(640f, 880f);

        RectTransform page;
        Vector2 size;

        public RectTransform rect { get; private set; }
        public bool backed { get; private set; }
        public bool crowded { get; private set; }
        public float textSize { get; private set; }

        public static Vector2 SizeOf(PaperStyle style)
        {
            switch (style)
            {
                case PaperStyle.Notice: return new Vector2(760f, 800f);
                case PaperStyle.Note: return new Vector2(700f, 700f);
                case PaperStyle.Label: return new Vector2(960f, 600f);
                case PaperStyle.Card: return new Vector2(980f, 680f);
                case PaperStyle.Bulletin: return new Vector2(700f, 900f);
                case PaperStyle.Diary: return new Vector2(700f, 900f);
                default: return new Vector2(720f, 930f);
            }
        }

        static PaperStock.Recipe Stock(PaperStyle style, int seed)
        {
            switch (style)
            {
                case PaperStyle.Notice: return Recipe(0.93f, 0.9f, 0.82f, 0.5f, 0.5f, 0f, 0f, seed);
                case PaperStyle.Diary: return Recipe(0.95f, 0.91f, 0.8f, 0.8f, 0.2f, 0f, 0f, seed);
                case PaperStyle.Letter: return Recipe(0.94f, 0.88f, 0.75f, 0.7f, 0.35f, 1f, 0f, seed);
                case PaperStyle.Report: return Recipe(0.93f, 0.92f, 0.88f, 0.5f, 0.15f, 0f, 1f, seed);
                case PaperStyle.Note: return Recipe(0.98f, 0.86f, 0.38f, 0.25f, 0f, 0f, 0f, seed);
                case PaperStyle.Memo: return Recipe(0.92f, 0.92f, 0.89f, 0.4f, 0.1f, 0.5f, 0f, seed);
                case PaperStyle.Chart: return Recipe(0.93f, 0.93f, 0.9f, 0.45f, 0.1f, 0f, 0f, seed);
                case PaperStyle.Minutes: return Recipe(0.94f, 0.91f, 0.83f, 0.6f, 0.15f, 0.4f, 0f, seed);
                case PaperStyle.Label: return Recipe(0.91f, 0.82f, 0.63f, 0.5f, 0f, 0f, 0.8f, seed);
                case PaperStyle.Log: return Recipe(0.94f, 0.94f, 0.9f, 0.3f, 0f, 0f, 0f, seed);
                case PaperStyle.Inventory: return Recipe(0.93f, 0.9f, 0.81f, 0.6f, 0.2f, 0f, 0f, seed);
                case PaperStyle.Contract: return Recipe(0.94f, 0.87f, 0.71f, 0.95f, 0.6f, 0f, 0.5f, seed);
                case PaperStyle.Transcript: return Recipe(0.94f, 0.91f, 0.82f, 0.6f, 0.12f, 0.3f, 0.35f, seed);
                case PaperStyle.Bulletin: return Recipe(0.91f, 0.89f, 0.83f, 0.7f, 0.4f, 0.9f, 0.5f, seed);
                default: return Recipe(0.92f, 0.88f, 0.76f, 0.55f, 0f, 0f, 0.6f, seed);
            }
        }

        static Vector2 SizeOf(PaperInfo info)
        {
            if (info.style == PaperStyle.Contract) return new Vector2(contractPage.x * 2f + contractGap, contractPage.y);
            Vector2 size = SizeOf(info.style);
            bool upright = size.y > size.x;
            return upright && info.text.Length > longText ? new Vector2(Mathf.Max(size.x, 850f), 930f) : size;
        }

        static readonly Vector2 folderSize = new Vector2(780f, 980f);
        static readonly Vector2 boardSize = new Vector2(800f, 1010f);

        static PaperStock.Recipe folderStock => Recipe(0.96f, 0.93f, 0.86f, 0.6f, 0f, 0f, 0f, 77);
        static readonly Vector2 rubbingSize = new Vector2(640f, 460f);
        static PaperStock.Recipe rubbingStock => new PaperStock.Recipe { tone = new Color(0.19f, 0.2f, 0.23f, 1f), rubbing = true, seed = 23 };
        static PaperStock.Recipe boardStock => Recipe(0.95f, 0.92f, 0.88f, 0.4f, 0f, 0f, 0f, 41);

        static bool OnBoard(PaperStyle style) => style == PaperStyle.Chart || style == PaperStyle.Log;

        static bool InFolder(PaperStyle style) => style == PaperStyle.Report || style == PaperStyle.Minutes;

        public static void Prepare(PaperInfo info)
        {
            if (info == null) return;
            if (OnBoard(info.style)) PaperStock.Prepare("madeira", boardSize, boardStock);
            if (InFolder(info.style)) PaperStock.Prepare("pasta", folderSize, folderStock);
            if (info.style == PaperStyle.Transcript) PaperStock.Prepare("decalque", rubbingSize, rubbingStock);
            if (info.style == PaperStyle.Contract) PaperStock.Prepare(info.id + "_verso", contractPage, Stock(info.style, 71));
            PaperStock.Prepare(info.id, info.style == PaperStyle.Contract ? contractPage : SizeOf(info), Stock(info.style, SecretPapers.IndexOf(info.id) + 5));
        }

        static PaperStock.Recipe Recipe(float r, float g, float b, float age, float ragged, float folds, float wet, int seed) => new PaperStock.Recipe { tone = new Color(r, g, b, 1f), age = age, ragged = ragged, folds = folds, wet = wet, grain = 1f, seed = seed };

        public static PaperSheet Build(Transform parent, PaperInfo info)
        {
            var sheet = new PaperSheet { size = SizeOf(info) };
            sheet.rect = UiKit.CreateRect("Folha", parent);
            UiKit.Place(sheet.rect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, sheet.size);
            sheet.Lay(info);
            sheet.Fill(info);
            return sheet;
        }

        public static RectTransform Thumb(Transform parent, PaperInfo info, float width)
        {
            var sheet = new PaperSheet { size = SizeOf(info) };
            sheet.rect = UiKit.CreateRect("Miniatura", parent);
            float scale = Mathf.Min(width / sheet.size.x, width * 1.2f / sheet.size.y);
            UiKit.Place(sheet.rect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, sheet.size);
            sheet.rect.localScale = Vector3.one * scale;
            sheet.Lay(info);
            sheet.Glimpse(info);
            return sheet.rect;
        }

        void Lay(PaperInfo info)
        {
            if (info.style == PaperStyle.Contract)
            {
                LayPair(info);
                return;
            }
            Image shadow = UiKit.Panel(rect, "Sombra", new Color(0f, 0f, 0f, 0.62f), false);
            shadow.sprite = UiCoreStyle.shadowSprite;
            shadow.type = Image.Type.Sliced;
            UiKit.Stretch(shadow.rectTransform, -26f, -34f, -18f, -40f);
            if (OnBoard(info.style)) Board();
            if (InFolder(info.style))
            {
                Image folder = UiKit.Panel(rect, "Pasta", new Color(0.74f, 0.63f, 0.42f, 1f), false);
                folder.sprite = PaperStock.Get("pasta", folderSize, folderStock);
                UiKit.Stretch(folder.rectTransform, -34f, -22f, -26f, -24f);
                Image tab = UiKit.Panel(rect, "Aba", new Color(0.74f, 0.63f, 0.42f, 1f), false);
                UiCoreStyle.TopLeft(tab.rectTransform, 40f, -52f, 210f, 28f);
            }
            backed = rect.childCount > 1;
            Image paper = UiKit.Panel(rect, "Papel", Color.white, false);
            paper.sprite = PaperStock.Get(info.id, size, Stock(info.style, SecretPapers.IndexOf(info.id) + 5));
            UiKit.Stretch(paper.rectTransform);
            page = paper.rectTransform;
        }

        void LayPair(PaperInfo info)
        {
            page = UiKit.CreateRect("Folhas", rect);
            UiKit.Stretch(page);
            for (int i = 0; i < 2; i++)
            {
                float x = i * (contractPage.x + contractGap);
                Image shadow = UiKit.Panel(page, "Sombra", new Color(0f, 0f, 0f, 0.62f), false);
                shadow.sprite = UiCoreStyle.shadowSprite;
                shadow.type = Image.Type.Sliced;
                UiCoreStyle.TopLeft(shadow.rectTransform, x - 26f, -18f, contractPage.x + 60f, contractPage.y + 58f);
                Image paper = UiKit.Panel(page, "Papel", Color.white, false);
                paper.sprite = PaperStock.Get(i == 0 ? info.id : info.id + "_verso", contractPage, Stock(info.style, i == 0 ? SecretPapers.IndexOf(info.id) + 5 : 71));
                UiCoreStyle.TopLeft(paper.rectTransform, x, 0f, contractPage.x, contractPage.y);
            }
        }

        void Board()
        {
            Image board = UiKit.Panel(rect, "Prancheta", new Color(0.6f, 0.39f, 0.22f, 1f), false);
            board.sprite = PaperStock.Get("madeira", boardSize, boardStock);
            UiKit.Stretch(board.rectTransform, -34f, -34f, -58f, -26f);
        }

        void Clamp()
        {
            Bar(size.x * 0.5f - 130f, -62f, 260f, 58f, new Color(0.36f, 0.38f, 0.42f, 1f));
            Bar(size.x * 0.5f - 130f, -62f, 260f, 5f, new Color(0.62f, 0.65f, 0.7f, 1f));
            Bar(size.x * 0.5f - 104f, -30f, 208f, 16f, new Color(0.24f, 0.25f, 0.28f, 1f));
            Bar(size.x * 0.5f - 104f, -30f, 208f, 3f, new Color(0.5f, 0.52f, 0.57f, 1f));
        }

        Image Bar(float x, float y, float width, float height, Color color)
        {
            Image bar = UiKit.Panel(page, "Traço", color, false);
            bar.sprite = PaperStock.ruleSprite;
            bar.type = Image.Type.Sliced;
            UiCoreStyle.TopLeft(bar.rectTransform, x - 0.75f, y - 0.75f, width + 1.5f, height + 1.5f);
            return bar;
        }

        void Frame(float x, float y, float width, float height, float thick, Color color)
        {
            Bar(x, y, width, thick, color);
            Bar(x, y + height - thick, width, thick, color);
            Bar(x, y + thick, thick, height - thick * 2f, color);
            Bar(x + width - thick, y + thick, thick, height - thick * 2f, color);
        }

        void Dot(float x, float y, float width, Color color)
        {
            Image dot = Bar(x - width * 0.5f, y - width * 0.5f, width, width, color);
            dot.sprite = UiCoreStyle.circleSprite;
            dot.type = Image.Type.Simple;
        }

        float Fit(PenText pen, string text, float most, float x, float y, float width, float bottom, bool middle = false)
        {
            if (!PenText.Readable(text, pen.typed)) return Printed(pen, text, x, y, width, bottom);
            float height = 0f;
            for (float em = most; em >= smallest; em -= 1f)
            {
                height = pen.Size(em).Write(text, x, y, width);
                if (height <= bottom - y) break;
            }
            Judge(pen, height > bottom - y + 0.5f);
            if (middle && height < bottom - y) pen.Write(text, x, y + (bottom - y - height) * 0.5f, width);
            return height;
        }

        void Judge(PenText pen, bool over)
        {
            crowded |= over;
            textSize = textSize > 0f ? Mathf.Min(textSize, pen.size) : pen.size;
        }

        float Printed(PenText pen, string text, float x, float y, float width, float bottom)
        {
            TextMeshProUGUI label = UiKit.Label(page, "Texto", text.Replace("\n" + SecretPapers.rightMark, "\n"), 34f, pen.color, TextAlignmentOptions.TopLeft);
            label.richText = false;
            label.enableAutoSizing = true;
            label.fontSizeMin = 14f;
            label.fontSizeMax = 34f;
            UiCoreStyle.TopLeft(label.rectTransform, x, y, width, bottom - y);
            UnityEngine.Object.Destroy(pen.gameObject);
            return bottom - y;
        }

        void Form(string text, float most, float lines, float x, float y, float width, float bottom, float times, Color frame)
        {
            int cut = text.IndexOf("\n\n", StringComparison.Ordinal);
            string head = cut > 0 ? text.Substring(0, cut) : string.Empty;
            string rest = cut > 0 ? text.Substring(cut + 2) : text;
            const float pad = 14f;
            PenText top = Pen(true, most, black).Spread(lines);
            PenText body = Pen(true, most, black).Spread(lines).Gap(0.5f).Times(times);
            float headed = 0f;
            float height = 0f;
            float from = y;
            for (float em = most; em >= smallest; em -= 1f)
            {
                headed = top.Size(em).Write(head, x + pad, y + pad, width - pad * 2f);
                from = y + headed + pad * 2f + em * 0.5f;
                height = body.Size(em).Write(rest, x, from, width);
                if (from + height <= bottom) break;
            }
            Judge(body, from + height > bottom + 0.5f);
            Frame(x - 4f, y, width + 8f, headed + pad * 2f - 4f, 2.4f, frame);
        }

        PenText Lined(Color ink, string text, float most, float ratio, float x, float top, float width, float bottom, float times, out float pitch)
        {
            PenText pen = Pen(false, most / ratio, ink).Spread(ratio).Times(times);
            for (pitch = most; pitch >= smallest * ratio; pitch -= 1f)
            {
                pen.Size(pitch / ratio).Gap(ratio).Write(text, x, top + pitch * 0.93f - pitch / ratio * 0.78f, width);
                if (top + pen.textHeight <= bottom) break;
            }
            Judge(pen, top + pen.textHeight > bottom + 2f);
            return pen;
        }

        PenText Pen(bool typed, float em, Color ink) => PenText.Create(page, "Texto", typed, em, ink);

        void Pin(float x, float y, Color color)
        {
            Dot(x + 4f, y + 7f, 34f, new Color(0f, 0f, 0f, 0.28f));
            Dot(x, y, 32f, color);
            Dot(x - 5f, y - 6f, 10f, new Color(1f, 1f, 1f, 0.5f));
        }

        float Headed(string house, string title, Color ink, float most)
        {
            float y = 36f;
            if (house != null)
            {
                Mark(50f, y - 8f, 42f, ink);
                Fitted(Pen(true, 28f, ink).Heavy(1.2f).Align(1), house, 28f, 100f, y, size.x - 200f);
                Bar(50f, y + 38f, size.x - 100f, 4f, ink);
                y += 52f;
            }
            y += Pen(true, most, ink).Heavy(1.3f).Align(house != null ? 1 : 0).Spread(1.12f).Write(title, 50f, y, size.x - 100f);
            return y + 12f;
        }

        void Mark(float x, float y, float width, Color ink)
        {
            Image mark = UiKit.Panel(page, "Marca", new Color(ink.r, ink.g, ink.b, 0.85f), false);
            mark.sprite = PaperStock.markSprite;
            UiCoreStyle.TopLeft(mark.rectTransform, x, y, width, width);
        }

        static float Fitted(PenText pen, string text, float most, float x, float y, float width)
        {
            float height = pen.Size(most).Write(text, x, y, width);
            for (float em = most - 1f; em >= 14f && pen.lineCount > 1; em -= 1f) height = pen.Size(em).Write(text, x, y, width);
            return height;
        }

        static string HouseOf(PaperInfo info)
        {
            if (!string.IsNullOrEmpty(info.house)) return info.house;
            switch (info.style)
            {
                case PaperStyle.Report: return "PERFURAÇÃO MARULHO";
                case PaperStyle.Memo:
                case PaperStyle.Minutes: return "USINA AURORA";
                case PaperStyle.Log: return "INSTITUTO MERIDIANO";
                case PaperStyle.Transcript: return "MERIDIANO S.A.";
                default: return null;
            }
        }

        static void Split(string text, string mark, out string head, out string rest)
        {
            int cut = text.IndexOf(mark, StringComparison.Ordinal);
            head = cut > 0 ? text.Substring(0, cut) : string.Empty;
            rest = cut > 0 ? text.Substring(cut + mark.Length) : text;
        }

        void Tape(float x, float y, float turn)
        {
            Image tape = UiKit.Panel(page, "Fita", new Color(0.9f, 0.84f, 0.62f, 0.72f), false);
            tape.sprite = PaperStock.ruleSprite;
            tape.type = Image.Type.Sliced;
            UiCoreStyle.TopLeft(tape.rectTransform, x, y, 104f, 30f);
            tape.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            tape.rectTransform.anchoredPosition = new Vector2(x, -y);
            tape.rectTransform.localEulerAngles = new Vector3(0f, 0f, turn);
        }

        void Rubbing(string text, float y, float wide, float bottom)
        {
            Split(text, "\n\n", out string head, out string rest);
            Split(rest, "\n\n", out string carved, out string note);
            if (carved.Length == 0)
            {
                carved = note;
                note = string.Empty;
            }
            const float side = 58f;
            const float pad = 42f;
            float width = wide - side * 2f;
            PenText top = Pen(true, 30f, black).Spread(1.24f);
            Image panel = UiKit.Panel(page, "Decalque", Color.white, false);
            panel.sprite = PaperStock.Get("decalque", rubbingSize, rubbingStock);
            PenText stone = Pen(true, 54f, new Color(0.95f, 0.92f, 0.84f, 1f)).Heavy(1.5f).Align(1).Spread(1.34f).Gap(0.4f);
            PenText hand = Pen(false, 50f, pencil).Heavy(1.1f).Spread(1.16f).Gap(0.35f);
            string carving = carved.ToUpperInvariant();
            float headed = 0f;
            float cut = 0f;
            float noted = 0f;
            float room = 0f;
            for (float scale = 1f; scale >= 0.5f; scale -= 0.025f)
            {
                headed = head.Length > 0 ? top.Size(Mathf.Max(smallest, 31f * scale)).Write(head, side, y, width) + 18f : 0f;
                cut = stone.Size(Mathf.Max(smallest, 54f * scale)).Write(carving, side + pad, 0f, width - pad * 2f);
                noted = note.Length > 0 ? hand.Size(Mathf.Max(smallest, 50f * scale)).Write(note, side, 0f, width) + 22f : 0f;
                room = bottom - y - headed - noted;
                if (cut + pad * 2f <= room) break;
            }
            Judge(top, cut + pad * 2f > room + 0.5f);
            Judge(hand, false);
            Judge(stone, false);
            float tall = Mathf.Min(room, cut + pad * 5.5f);
            float from = y + headed;
            UiCoreStyle.TopLeft(panel.rectTransform, side - 14f, from, width + 28f, tall);
            stone.Write(carving, side + pad, from + (tall - cut) * 0.5f, width - pad * 2f);
            if (note.Length > 0) hand.Write(note, side, from + tall + 22f, width);
            Tape(side + 4f, from + 10f, 38f);
            Tape(wide - side - 4f, from + 10f, -38f);
        }

        void Fill(PaperInfo info)
        {
            string house = HouseOf(info);
            string text = SecretPapers.TextOf(info);
            float wide = size.x;
            float tall = size.y;
            switch (info.style)
            {
                case PaperStyle.Notice:
                {
                    Split(text, "\n\n", out string head, out string rest);
                    if (house != null) Fitted(Pen(true, 24f, black).Heavy(1.15f).Align(1), house, 24f, 60f, 64f, wide - 120f);
                    float y = 92f + Pen(true, 78f, black).Heavy(1.7f).Align(1).Write(head, 60f, 92f, wide - 120f);
                    Bar(60f, y + 2f, wide - 120f, 5f, black);
                    Fit(Pen(true, 44f, black).Spread(1.3f).Gap(0.55f), rest, 44f, 58f, y + 28f, wide - 116f, tall - 44f);
                    Pin(wide * 0.5f, 42f, new Color(0.8f, 0.16f, 0.14f, 1f));
                    break;
                }
                case PaperStyle.Diary:
                {
                    for (int i = 0; i < 9; i++) Dot(34f, 84f + i * (tall - 168f) / 8f, 24f, new Color(0.05f, 0.05f, 0.06f, 0.92f));
                    Pen(true, 34f, black).Heavy(1.3f).Write(info.title, 76f, 34f, wide - 110f);
                    Bar(66f, 84f, wide - 96f, 3.5f, black);
                    PenText pen = Lined(blue, text, 52f, 1.1f, 78f, 88f, wide - 116f, tall - 24f, 2.35f, out float pitch);
                    for (float y = 88f + pitch; y < tall - 18f; y += pitch) Bar(66f, y, wide - 96f, 1.6f, new Color(0.3f, 0.46f, 0.68f, 0.45f));
                    Bar(78f + pen.size * 2.12f, 86f, 2f, tall - 112f, new Color(0.8f, 0.24f, 0.24f, 0.55f));
                    pen.transform.SetAsLastSibling();
                    break;
                }
                case PaperStyle.Letter:
                {
                    Fit(Pen(false, 57f, blue).Spread(1.16f).Gap(0.45f), text, 57f, 66f, 62f, wide - 130f, tall - 50f);
                    break;
                }
                case PaperStyle.Report:
                {
                    float y = Headed(house, info.title, black, 36f);
                    Form(text, 37f, 1.3f, 58f, y, wide - 116f, tall - 40f, 0f, black);
                    break;
                }
                case PaperStyle.Note:
                {
                    Fit(Pen(false, 66f, navy).Heavy(1.15f).Spread(1.18f).Gap(0.3f), text, 66f, 56f, 84f, wide - 108f, tall - 36f, true);
                    Pin(wide * 0.5f, 34f, new Color(0.8f, 0.16f, 0.14f, 1f));
                    break;
                }
                case PaperStyle.Memo:
                {
                    Bar(0f, 26f, wide, 78f, new Color(0.13f, 0.3f, 0.42f, 0.95f));
                    var pale = new Color(0.96f, 0.96f, 0.92f, 1f);
                    PenText banner = Pen(true, 40f, pale).Heavy(1.3f);
                    float high = Fitted(banner, house, 40f, 58f, 44f, wide - 186f);
                    banner.Write(house, 58f, 65f - high * 0.5f, wide - 186f);
                    Mark(wide - 112f, 38f, 54f, pale);
                    float y = 122f + Pen(true, 38f, black).Heavy(1.3f).Write(info.title, 58f, 122f, wide - 116f) + 12f;
                    Form(text, 37f, 1.3f, 58f, y, wide - 116f, tall - 40f, 0f, navy);
                    break;
                }
                case PaperStyle.Chart:
                {
                    Clamp();
                    Bar(40f, 34f, wide - 80f, 5f, teal);
                    float y = 54f;
                    if (house != null) y += Fitted(Pen(true, 26f, teal).Heavy(1.15f), house, 26f, 50f, y, wide - 170f) + 8f;
                    Mark(wide - 104f, 52f, 50f, teal);
                    y += Pen(true, 42f, teal).Heavy(1.35f).Write(info.title, 50f, y, wide - 170f) + 12f;
                    Form(text, 37f, 1.3f, 50f, y, wide - 100f, tall - 40f, 0f, teal);
                    break;
                }
                case PaperStyle.Minutes:
                {
                    float y = Headed(house, info.title, black, 34f);
                    Form(text, 36f, 1.3f, 58f, y, wide - 116f, tall - 40f, 0f, black);
                    break;
                }
                case PaperStyle.Label:
                {
                    Frame(138f, 30f, wide - 168f, tall - 60f, 4f, black);
                    Dot(70f, tall * 0.5f, 78f, new Color(0.62f, 0.2f, 0.15f, 1f));
                    Dot(70f, tall * 0.5f, 40f, new Color(0.03f, 0.03f, 0.04f, 1f));
                    float y = 48f;
                    if (house != null) y += Fitted(Pen(true, 25f, black).Heavy(1.15f), house, 25f, 160f, y, wide - 280f) + 6f;
                    Mark(wide - 100f, 44f, 48f, black);
                    y += Pen(true, 41f, black).Heavy(1.35f).Write(info.title, 160f, y, wide - 280f);
                    Bar(138f, y + 6f, wide - 168f, 3f, black);
                    Fit(Pen(true, 42f, black).Spread(1.28f), text, 42f, 160f, y + 20f, wide - 208f, tall - 42f, true);
                    break;
                }
                case PaperStyle.Log:
                {
                    Clamp();
                    float y = Headed(house, info.title, black, 34f);
                    Form(text, 36f, 1.26f, 50f, y, wide - 100f, tall - 34f, 5.6f, black);
                    break;
                }
                case PaperStyle.Inventory:
                {
                    PenText pen = Lined(blue, text, 58f, 1.12f, 96f, 66f, wide - 128f, tall - 24f, 0f, out float pitch);
                    for (float y = 66f + pitch; y < tall - 14f; y += pitch) Bar(20f, y, wide - 40f, 1.6f, new Color(0.3f, 0.46f, 0.68f, 0.45f));
                    Bar(80f, 10f, 2.4f, tall - 20f, new Color(0.8f, 0.24f, 0.24f, 0.55f));
                    for (int i = 0; i < 16; i++) Dot(30f, 40f + i * (tall - 80f) / 15f, 17f, new Color(0.05f, 0.05f, 0.06f, 0.92f));
                    pen.transform.SetAsLastSibling();
                    break;
                }
                case PaperStyle.Contract:
                {
                    var brown = new Color(0.36f, 0.22f, 0.1f, 0.85f);
                    wide = contractPage.x;
                    Frame(30f, 30f, wide - 60f, tall - 60f, 7f, brown);
                    Frame(44f, 44f, wide - 88f, tall - 88f, 2f, brown);
                    for (int i = 0; i < 4; i++) Dot(i % 2 == 0 ? 45f : wide - 45f, i < 2 ? 45f : tall - 45f, 30f, new Color(0.36f, 0.22f, 0.1f, 1f));
                    float y = 84f + Pen(true, 56f, black).Heavy(1.5f).Align(1).Write(info.title.ToUpperInvariant(), 70f, 84f, wide - 140f);
                    Bar(wide * 0.5f - 90f, y + 4f, 180f, 3f, black);
                    Split(text, SecretPapers.backMark, out string front, out string verso);
                    Mark(wide * 0.5f - 27f, tall - 128f, 54f, brown);
                    Fit(Pen(true, 32f, black).Spread(1.6f).Gap(0.8f), front, 32f, 74f, y + 44f, wide - 140f, tall - 140f);
                    float side = contractPage.x + contractGap;
                    Fit(Pen(false, 54f, pencil).Heavy(1.1f).Spread(1.18f), verso, 54f, side + 60f, 96f, wide - 116f, tall - 60f);
                    TextMeshProUGUI caption = UiCoreStyle.Line(UiKit.Label(page, "Verso", SecretPapers.backMark.Trim('\n'), 24f, new Color(0.8f, 0.8f, 0.8f, 1f), TextAlignmentOptions.Center));
                    UiCoreStyle.TopLeft(caption.rectTransform, side, tall + 8f, contractPage.x, 34f);
                    break;
                }
                case PaperStyle.Bulletin:
                {
                    float y = Headed(house, info.title, navy, 40f);
                    Bar(50f, y - 6f, wide - 100f, 4f, navy);
                    Form(text, 39f, 1.3f, 58f, y + 14f, wide - 116f, tall - 40f, 0f, navy);
                    break;
                }
                case PaperStyle.Transcript:
                {
                    Rubbing(text, Headed(house, info.title, black, 34f), wide, tall - 40f);
                    break;
                }
                default:
                {
                    Frame(26f, 26f, wide - 52f, tall - 52f, 3f, black);
                    Split(text, "\n\n", out string head, out string rest);
                    Mark(wide - 112f, 42f, 58f, black);
                    float y = 42f + Pen(true, 44f, black).Heavy(1.45f).Write(head, 50f, 42f, wide - 170f);
                    y += Pen(true, 31f, black).Heavy(1.1f).Write(info.title, 50f, y, wide - 170f);
                    Bar(26f, y + 4f, wide - 52f, 3f, black);
                    Bar(wide - 252f, y + 30f, 196f, 240f, new Color(0.86f, 0.86f, 0.84f, 1f));
                    Frame(wide - 252f, y + 30f, 196f, 240f, 3f, faint);
                    Bar(wide - 237f, y + 45f, 166f, 210f, new Color(0.62f, 0.63f, 0.65f, 0.8f));
                    Fit(Pen(true, 38f, black).Spread(1.34f), rest, 38f, 50f, y + 22f, wide - 322f, tall - 40f);
                    break;
                }
            }
        }

        void Glimpse(PaperInfo info)
        {
            Color ink = info.style == PaperStyle.Diary || info.style == PaperStyle.Letter || info.style == PaperStyle.Note ? new Color(0.1f, 0.16f, 0.44f, 0.6f) : new Color(0.14f, 0.13f, 0.16f, 0.62f);
            var random = new System.Random(info.id.Length * 7 + info.title.Length);
            float left = info.style == PaperStyle.Label ? 170f : 70f;
            float right = info.style == PaperStyle.Card ? 330f : 70f;
            if (info.style == PaperStyle.Contract) right = size.x - contractPage.x + 70f;
            Bar(left, 78f, (size.x - left - right) * 0.62f, 30f, ink);
            for (float y = 160f; y < size.y - 110f; y += 56f) Bar(left, y, (size.x - left - right) * Mathf.Lerp(0.62f, 1f, (float)random.NextDouble()), 17f, new Color(ink.r, ink.g, ink.b, 0.42f));
            if (info.style == PaperStyle.Transcript) Bar(48f, size.y * 0.3f, size.x - 96f, size.y * 0.36f, new Color(0.2f, 0.21f, 0.24f, 0.96f));
            if (info.style == PaperStyle.Card) Bar(size.x - 270f, 140f, 200f, 250f, new Color(0.62f, 0.63f, 0.65f, 0.8f));
            if (info.style == PaperStyle.Note) Pin(size.x * 0.5f, 34f, red);
        }
    }
}
