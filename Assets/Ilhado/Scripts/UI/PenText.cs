using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public sealed class PenText : MaskableGraphic
    {
        struct Mark
        {
            public PenGlyphs.Glyph glyph;
            public char accent;
            public bool tall;
            public float x;
            public float y;
        }

        const int vertexLimit = 63000;

        static readonly Dictionary<char, Vector2[][]> accents = new Dictionary<char, Vector2[][]>
        {
            { '´', new[] { Line(27, 54, 38, 67) } },
            { '`', new[] { Line(34, 54, 24, 67) } },
            { '^', new[] { Line(19, 54, 30, 66, 41, 54) } },
            { '~', new[] { PenGlyphs.Curve(Line(16, 56, 24, 63, 34, 57, 43, 64)) } },
            { '¨', new[] { Line(20, 60, 21, 61), Line(39, 60, 40, 61) } },
            { 'ç', new[] { PenGlyphs.Curve(Line(30, 0, 35, -6, 31, -15, 21, -14)) } },
            { '.', new[] { Line(30, 62, 31, 63) } }
        };

        readonly List<Mark> marks = new List<Mark>();
        readonly List<Vector2> path = new List<Vector2>();
        string content = string.Empty;
        float em = 40f;
        float step = 1.2f;
        float weight = 0.07f;
        float slant;
        float wobble;
        bool machine;
        int align;
        float paragraph;
        float column;
        float start;
        int seed = 1;

        public float textHeight { get; private set; }
        public int lineCount { get; private set; }
        public bool typed => machine;
        public float size => em;

        static Vector2[] Line(params int[] values)
        {
            var points = new Vector2[values.Length / 2];
            for (int i = 0; i < points.Length; i++) points[i] = new Vector2(values[i * 2], values[i * 2 + 1]) * 0.01f;
            return points;
        }

        public static PenText Create(Transform parent, string name, bool byMachine, float size, Color ink)
        {
            RectTransform rect = UiKit.CreateRect(name, parent);
            var pen = rect.gameObject.AddComponent<PenText>();
            pen.raycastTarget = false;
            pen.color = ink;
            pen.machine = byMachine;
            pen.em = size;
            pen.weight = byMachine ? 0.078f : 0.064f;
            pen.slant = byMachine ? 0f : 0.15f;
            pen.wobble = byMachine ? 0.012f : 0.024f;
            pen.step = byMachine ? 1.18f : 1.12f;
            return pen;
        }

        public PenText Heavy(float factor)
        {
            weight *= factor;
            return this;
        }

        public PenText Spread(float lines)
        {
            step = lines;
            return this;
        }

        public PenText Size(float value)
        {
            em = value;
            return this;
        }

        public PenText Gap(float lines)
        {
            paragraph = lines;
            return this;
        }

        public PenText Times(float width)
        {
            column = width;
            return this;
        }

        public PenText Align(int side)
        {
            align = side;
            return this;
        }

        public float Write(string text, float x, float y, float width)
        {
            content = text ?? string.Empty;
            seed = content.Length * 31 + Mathf.RoundToInt(em);
            Arrange(width);
            UiCoreStyle.TopLeft(rectTransform, x, y, width, textHeight);
            SetVerticesDirty();
            return textHeight;
        }

        public static bool Readable(string text, bool typed)
        {
            for (int i = 0; i < text.Length; i++) if (text[i] != '\n' && text[i] != SecretPapers.rightMark && !PenGlyphs.Has(text[i], typed)) return false;
            return true;
        }

        float Advance(char letter)
        {
            if (letter == ' ') return machine ? 0.6f : 0.27f;
            return PenGlyphs.TryFind(letter, machine, out PenGlyphs.Glyph glyph, out _) ? glyph.width : 0.6f;
        }

        void Arrange(float width)
        {
            marks.Clear();
            float room = width / em;
            float x = 0f;
            int line = 0;
            int first = 0;
            int at = 0;
            float drop = 0f;
            int side = Opening(ref at);
            while (at < content.Length)
            {
                if (content[at] == '\n' || content[at] == ' ')
                {
                    if (content[at] == '\n')
                    {
                        at++;
                        if (at > 1 && content[at - 2] == '\n')
                        {
                            drop += paragraph;
                            side = Opening(ref at);
                            continue;
                        }
                        Settle(first, x, room, side);
                        first = marks.Count;
                        x = 0f;
                        line++;
                        side = Opening(ref at);
                        continue;
                    }
                    bool stamp = start > 0f && x > 0f && x < start;
                    if (stamp) x = start;
                    else if (x > start) x += Advance(' ');
                    at++;
                    continue;
                }
                int end = at;
                float length = 0f;
                while (end < content.Length && content[end] != ' ' && content[end] != '\n') length += Advance(content[end++]);
                if (x > start && x + length > room)
                {
                    Settle(first, x - Advance(' '), room, side);
                    first = marks.Count;
                    x = start;
                    line++;
                }
                for (; at < end; at++)
                {
                    char letter = content[at];
                    if (PenGlyphs.TryFind(letter, machine, out PenGlyphs.Glyph glyph, out char accent)) marks.Add(new Mark { glyph = glyph, accent = accent, tall = char.IsUpper(letter), x = x, y = -line * step - drop });
                    x += Advance(letter);
                }
            }
            Settle(first, x, room, side);
            lineCount = line + 1;
            textHeight = (lineCount * step + drop - (step - 1f) * 0.5f) * em;
        }

        int Opening(ref int at)
        {
            start = column > 0f && at + 4 < content.Length && char.IsDigit(content[at]) && char.IsDigit(content[at + 1]) && content.IndexOf(' ', at) is int gap && gap > at && gap < at + 10 && (content[at + 2] == ':' || content[gap - 1] == ',') ? column : 0f;
            if (at >= content.Length || content[at] != SecretPapers.rightMark) return align;
            at++;
            return 2;
        }

        void Settle(int first, float length, float room, int side)
        {
            if (side == 0) return;
            float shift = side == 1 ? (room - length) * 0.5f : room - length;
            for (int i = first; i < marks.Count; i++)
            {
                Mark mark = marks[i];
                mark.x += shift;
                marks[i] = mark;
            }
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect rect = rectTransform.rect;
            var random = new System.Random(seed);
            for (int i = 0; i < marks.Count && mesh.currentVertCount < vertexLimit; i++)
            {
                Mark mark = marks[i];
                float lift = ((float)random.NextDouble() - 0.5f) * wobble;
                float turn = ((float)random.NextDouble() - 0.5f) * wobble * 1.6f;
                Color ink = color;
                float worn = (float)random.NextDouble();
                ink = Color.Lerp(ink, new Color(0.5f, 0.5f, 0.5f, ink.a), worn * worn * 0.2f);
                float thick = em * weight * (0.92f + 0.22f * (float)random.NextDouble());
                var origin = new Vector2(rect.xMin + mark.x * em, rect.yMax + (mark.y - 0.78f + lift) * em);
                for (int s = 0; s < mark.glyph.strokes.Count; s++) Stroke(mesh, mark.glyph.strokes[s], origin, Vector2.zero, turn, thick, ink);
                if (mark.accent == '\0' || !accents.TryGetValue(mark.accent, out Vector2[][] strokes)) continue;
                bool below = mark.accent == 'ç';
                var offset = new Vector2(mark.glyph.width * 0.5f - 0.3f + (below ? 0f : machine ? 0.01f : 0.04f), below || !mark.tall ? 0f : 0.18f);
                for (int s = 0; s < strokes.Length; s++) Stroke(mesh, strokes[s], origin, offset, turn, thick, ink);
            }
        }

        void Stroke(VertexHelper mesh, Vector2[] points, Vector2 origin, Vector2 offset, float turn, float thick, Color ink)
        {
            path.Clear();
            for (int i = 0; i < points.Length; i++)
            {
                Vector2 p = points[i] + offset;
                path.Add(origin + new Vector2(p.x + p.y * (slant + turn), p.y - p.x * turn * 0.5f) * em);
            }
            bool dot = points.Length == 2 && (points[1] - points[0]).sqrMagnitude < 0.001f;
            float half = thick * (dot ? 0.68f : 0.5f);
            const float feather = 0.8f;
            int last = path.Count - 1;
            Vector2 lead = (path[1] - path[0]).normalized;
            Vector2 tail = (path[last] - path[last - 1]).normalized;
            path[0] -= lead * half * 0.7f;
            path[last] += tail * half * 0.7f;
            Color clear = ink;
            clear.a = 0f;
            int start = mesh.currentVertCount;
            for (int i = 0; i <= last; i++)
            {
                Vector2 before = i > 0 ? (path[i] - path[i - 1]).normalized : lead;
                Vector2 after = i < last ? (path[i + 1] - path[i]).normalized : tail;
                Vector2 way = before + after;
                way = way.sqrMagnitude < 0.01f ? after : way.normalized;
                var side = new Vector2(-way.y, way.x);
                float miter = 1f / Mathf.Max(0.5f, Vector2.Dot(side, new Vector2(-after.y, after.x)));
                float taper = !machine && !dot && (i == 0 || i == last) ? 0.72f : 1f;
                Vector2 core = side * (Mathf.Max(0.2f, half * taper - feather * 0.5f) * miter);
                Vector2 edge = core + side * (feather * miter);
                mesh.AddVert(path[i] - edge, clear, Vector4.zero);
                mesh.AddVert(path[i] - core, ink, Vector4.zero);
                mesh.AddVert(path[i] + core, ink, Vector4.zero);
                mesh.AddVert(path[i] + edge, clear, Vector4.zero);
                if (i == 0) continue;
                int a = start + (i - 1) * 4;
                for (int k = 0; k < 3; k++)
                {
                    mesh.AddTriangle(a + k, a + k + 1, a + k + 5);
                    mesh.AddTriangle(a + k, a + k + 5, a + k + 4);
                }
            }
        }
    }
}
