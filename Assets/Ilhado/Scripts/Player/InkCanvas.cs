using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public delegate Color32 InkDye(float across, float along, Color32 under);

    public sealed class InkCanvas
    {
        const int curveSteps = 12;

        readonly List<Vector2> scratch = new List<Vector2>(256);
        readonly List<Vector2> path = new List<Vector2>(256);
        readonly List<Vector2> edge = new List<Vector2>(128);
        float[] cover = new float[0];
        Color32[] pixels;
        int atlasWidth;
        int left;
        int bottom;
        int width;
        int height;
        int stride;
        LookRegion region;
        float inner;
        float unitY;
        float originX;
        float originY;
        int dirtyLow;
        int dirtyHigh;
        int dirtyLeft;
        int dirtyRight;
        int clipLow;
        int clipHigh;
        Vector2 anchor;
        Vector2 axisX;
        Vector2 axisY;
        float unit = 1f;

        public float girth { get; private set; }
        public float speck => 1f / inner;
        public float slide { get; set; }
        public float low => region.low;
        public float high => region.high;

        public void Begin(Color32[] target, int targetWidth, int targetHeight, LookRegion area)
        {
            region = area;
            pixels = target;
            atlasWidth = targetWidth;
            float scale = targetWidth / (float)CharacterLook.atlasWidth;
            left = Mathf.RoundToInt(region.x * scale);
            bottom = Mathf.RoundToInt(region.y * scale);
            width = Mathf.RoundToInt(region.width * scale);
            height = Mathf.RoundToInt(region.height * scale);
            stride = width + 2;
            girth = region.girth;
            float inset = CharacterLook.margin * scale;
            inner = width - inset * 2f;
            unitY = (height - inset * 2f) / (region.high - region.low);
            originX = inset;
            originY = inset - region.low * unitY;
            int needed = stride * height;
            if (cover.Length < needed) cover = new float[needed];
            else System.Array.Clear(cover, 0, needed);
            slide = 0f;
            Clean();
            ClearClip();
            Home();
        }

        public void ClearClip()
        {
            clipLow = 0;
            clipHigh = height;
        }

        public void Clip(float from, float to)
        {
            clipLow = Row(from);
            clipHigh = Row(to);
        }

        int Row(float y) => Mathf.Clamp(Mathf.RoundToInt(originY + y * unitY), 0, height);

        public void Home()
        {
            anchor = Vector2.zero;
            axisX = new Vector2(1f, 0f);
            axisY = new Vector2(0f, 1f);
            unit = 1f;
        }

        public void At(float x, float y, float scale = 0.01f, float degrees = 0f, bool mirror = false)
        {
            float radians = degrees * Mathf.Deg2Rad;
            float cosine = Mathf.Cos(radians) * scale;
            float sine = Mathf.Sin(radians) * scale;
            anchor = new Vector2(x, y);
            axisX = mirror ? new Vector2(-cosine, sine) : new Vector2(cosine, sine);
            axisY = mirror ? new Vector2(sine, cosine) : new Vector2(-sine, cosine);
            unit = scale;
        }

        Vector2 Pixel(Vector2 local)
        {
            float x = anchor.x + slide + axisX.x * local.x + axisY.x * local.y;
            float y = anchor.y + axisX.y * local.x + axisY.y * local.y;
            return new Vector2(originX + region.Across(-x / girth) * inner, originY + y * unitY);
        }

        public void Polygon(params float[] points)
        {
            path.Clear();
            for (int i = 0; i + 1 < points.Length; i += 2) path.Add(new Vector2(points[i], points[i + 1]));
            Close(path, true);
        }

        public void Hole(params float[] points)
        {
            path.Clear();
            for (int i = 0; i + 1 < points.Length; i += 2) path.Add(new Vector2(points[i], points[i + 1]));
            Close(path, false);
        }

        public void Smooth(params float[] points)
        {
            SmoothPath(points, true);
            Close(path, true);
        }

        public void SmoothHole(params float[] points)
        {
            SmoothPath(points, true);
            Close(path, false);
        }

        public void Line(float width, params float[] points) => Taper(width, width, points);

        public void Taper(float start, float end, params float[] points)
        {
            path.Clear();
            for (int i = 0; i + 1 < points.Length; i += 2) path.Add(new Vector2(points[i], points[i + 1]));
            StrokePath(start, end, 0f);
        }

        public void Curve(float start, float end, params float[] points)
        {
            SmoothPath(points, false);
            StrokePath(start, end, 0f);
        }

        public void Blade(float width, params float[] points)
        {
            SmoothPath(points, false);
            StrokePath(width * 0.08f, width * 0.08f, width);
        }

        public void Disc(float x, float y, float radius) => Oval(x, y, radius, radius, 0f);

        public void Oval(float x, float y, float radiusX, float radiusY, float degrees = 0f)
        {
            OvalPath(x, y, radiusX, radiusY, degrees);
            Close(path, true);
        }

        public void OvalHole(float x, float y, float radiusX, float radiusY, float degrees = 0f)
        {
            OvalPath(x, y, radiusX, radiusY, degrees);
            Close(path, false);
        }

        public void Hoop(float x, float y, float radius, float thickness)
        {
            OvalPath(x, y, radius + thickness * 0.5f, radius + thickness * 0.5f, 0f);
            Close(path, true);
            OvalPath(x, y, Mathf.Max(0f, radius - thickness * 0.5f), Mathf.Max(0f, radius - thickness * 0.5f), 0f);
            Close(path, false);
        }

        public void Star(float x, float y, float radius, float inner, int tips, float degrees = 90f)
        {
            path.Clear();
            for (int i = 0; i < tips * 2; i++)
            {
                float angle = (degrees + i * 180f / tips) * Mathf.Deg2Rad;
                float r = i % 2 == 0 ? radius : inner;
                path.Add(new Vector2(x + Mathf.Cos(angle) * r, y + Mathf.Sin(angle) * r));
            }
            Close(path, true);
        }

        public void Heart(float x, float y, float size)
        {
            HeartPath(x, y, size);
            Close(path, true);
        }

        public void HeartHole(float x, float y, float size)
        {
            HeartPath(x, y, size);
            Close(path, false);
        }

        void HeartPath(float x, float y, float size)
        {
            path.Clear();
            for (int i = 0; i < 40; i++)
            {
                float t = i / 40f * Mathf.PI * 2f;
                float s = Mathf.Sin(t);
                float px = 16f * s * s * s;
                float py = 13f * Mathf.Cos(t) - 5f * Mathf.Cos(2f * t) - 2f * Mathf.Cos(3f * t) - Mathf.Cos(4f * t);
                path.Add(new Vector2(x + px * size / 17f, y + (py + 2f) * size / 17f));
            }
        }

        void OvalPath(float x, float y, float radiusX, float radiusY, float degrees)
        {
            path.Clear();
            float pixels = Mathf.Max(radiusX, radiusY) * unit * Mathf.Abs(unitY);
            int count = Mathf.Clamp(Mathf.CeilToInt(pixels * 1.2f) + 8, 10, 48);
            float radians = degrees * Mathf.Deg2Rad;
            float cosine = Mathf.Cos(radians);
            float sine = Mathf.Sin(radians);
            for (int i = 0; i < count; i++)
            {
                float angle = i * Mathf.PI * 2f / count;
                float px = Mathf.Cos(angle) * radiusX;
                float py = Mathf.Sin(angle) * radiusY;
                path.Add(new Vector2(x + px * cosine - py * sine, y + px * sine + py * cosine));
            }
        }

        void SmoothPath(float[] points, bool closed)
        {
            path.Clear();
            int count = points.Length / 2;
            int spans = closed ? count : count - 1;
            for (int i = 0; i < spans; i++)
            {
                Vector2 a = Node(points, i - 1, count, closed);
                Vector2 b = Node(points, i, count, closed);
                Vector2 c = Node(points, i + 1, count, closed);
                Vector2 d = Node(points, i + 2, count, closed);
                for (int k = 0; k < curveSteps; k++) path.Add(Spline(a, b, c, d, k / (float)curveSteps));
            }
            if (!closed) path.Add(Node(points, count - 1, count, false));
        }

        static Vector2 Node(float[] points, int index, int count, bool closed)
        {
            int i = closed ? (index % count + count) % count : Mathf.Clamp(index, 0, count - 1);
            return new Vector2(points[i * 2], points[i * 2 + 1]);
        }

        static Vector2 Spline(Vector2 a, Vector2 b, Vector2 c, Vector2 d, float t)
        {
            float t2 = t * t;
            float t3 = t2 * t;
            return ((b * 2f) + (c - a) * t + (a * 2f - b * 5f + c * 4f - d) * t2 + (b * 3f - a - c * 3f + d) * t3) * 0.5f;
        }

        void StrokePath(float start, float end, float belly)
        {
            int count = path.Count;
            if (count < 2) return;
            float total = 0f;
            for (int i = 1; i < count; i++) total += Vector2.Distance(path[i - 1], path[i]);
            if (total <= 0f) return;
            float walked = 0f;
            scratch.Clear();
            edge.Clear();
            for (int i = 0; i < count; i++)
            {
                if (i > 0) walked += Vector2.Distance(path[i - 1], path[i]);
                Vector2 before = i > 0 ? path[i] - path[i - 1] : path[1] - path[0];
                Vector2 after = i + 1 < count ? path[i + 1] - path[i] : before;
                Vector2 direction = before.normalized + after.normalized;
                if (direction.sqrMagnitude < 0.0001f) direction = after;
                direction = direction.normalized;
                var normal = new Vector2(-direction.y, direction.x);
                float bend = Mathf.Max(0.45f, Vector2.Dot(normal, new Vector2(-after.y, after.x).normalized));
                float t = walked / total;
                float half = (Mathf.Lerp(start, end, t) + belly * Mathf.Sin(t * Mathf.PI)) * 0.5f / bend;
                scratch.Add(path[i] + normal * half);
                edge.Add(path[i] - normal * half);
            }
            Vector2 first = path[0];
            Vector2 last = path[count - 1];
            for (int i = edge.Count - 1; i >= 0; i--) scratch.Add(edge[i]);
            Close(scratch, true);
            if (belly > 0f) return;
            if (start > 0f) Disc(first.x, first.y, start * 0.5f);
            if (end > 0f) Disc(last.x, last.y, end * 0.5f);
        }

        void Close(List<Vector2> points, bool solid)
        {
            int count = points.Count;
            if (count < 3) return;
            float area = 0f;
            Vector2 previous = Pixel(points[count - 1]);
            for (int i = 0; i < count; i++)
            {
                Vector2 current = Pixel(points[i]);
                area += previous.x * current.y - current.x * previous.y;
                previous = current;
            }
            float direction = area >= 0f == solid ? 1f : -1f;
            previous = Pixel(points[count - 1]);
            for (int i = 0; i < count; i++)
            {
                Vector2 current = Pixel(points[i]);
                Edge(previous, current, direction);
                previous = current;
            }
        }

        void Edge(Vector2 from, Vector2 to, float direction)
        {
            if (from.y == to.y) return;
            if (from.y > to.y)
            {
                (from, to) = (to, from);
                direction = -direction;
            }
            if (to.y <= 0f || from.y >= height) return;
            float slope = (to.x - from.x) / (to.y - from.y);
            float x = from.x;
            float y0 = from.y;
            if (y0 < 0f)
            {
                x -= y0 * slope;
                y0 = 0f;
            }
            float y1 = Mathf.Min(to.y, height);
            int firstRow = (int)y0;
            int lastRow = Mathf.Min(height, Mathf.CeilToInt(y1));
            if (firstRow < dirtyLow) dirtyLow = firstRow;
            if (lastRow - 1 > dirtyHigh) dirtyHigh = lastRow - 1;
            for (int row = firstRow; row < lastRow; row++)
            {
                float dy = Mathf.Min(row + 1, y1) - Mathf.Max(row, y0);
                if (dy <= 0f) continue;
                float next = x + slope * dy;
                float d = dy * direction;
                float xa = Mathf.Clamp(Mathf.Min(x, next), 0f, width);
                float xb = Mathf.Clamp(Mathf.Max(x, next), 0f, width);
                x = next;
                int line = row * stride;
                int cellA = (int)xa;
                int cellB = Mathf.CeilToInt(xb);
                if (cellA < dirtyLeft) dirtyLeft = cellA;
                if (cellB > dirtyRight) dirtyRight = cellB;
                if (cellB <= cellA + 1)
                {
                    float middle = 0.5f * (xa + xb) - cellA;
                    cover[line + cellA] += d - d * middle;
                    cover[line + cellA + 1] += d * middle;
                    continue;
                }
                float s = 1f / (xb - xa);
                float startFraction = xa - cellA;
                float a0 = 0.5f * s * (1f - startFraction) * (1f - startFraction);
                float endFraction = xb - cellB + 1f;
                float am = 0.5f * s * endFraction * endFraction;
                cover[line + cellA] += d * a0;
                if (cellB == cellA + 2)
                {
                    cover[line + cellA + 1] += d * (1f - a0 - am);
                }
                else
                {
                    float a1 = s * (1.5f - startFraction);
                    cover[line + cellA + 1] += d * (a1 - a0);
                    for (int c = cellA + 2; c < cellB - 1; c++) cover[line + c] += d * s;
                    float a2 = a1 + (cellB - cellA - 3) * s;
                    cover[line + cellB - 1] += d * (1f - a2 - am);
                }
                cover[line + cellB] += d * am;
            }
        }

        public void Fill(Color color, float opacity = 1f)
        {
            Color32 ink = color;
            int strength = Mathf.RoundToInt(opacity * 256f);
            for (int row = dirtyLow; row <= dirtyHigh; row++)
            {
                int line = row * stride;
                int target = (bottom + row) * atlasWidth + left;
                float sum = 0f;
                int last = Mathf.Min(width, dirtyRight + 2);
                for (int c = dirtyLeft; c < last; c++)
                {
                    sum += cover[line + c];
                    cover[line + c] = 0f;
                    float amount = sum < 0f ? -sum : sum;
                    if (amount < 0.004f || row < clipLow || row >= clipHigh) continue;
                    int a = amount >= 1f ? strength : (int)(amount * strength);
                    Color32 under = pixels[target + c];
                    under.r = (byte)(under.r + (ink.r - under.r) * a / 256);
                    under.g = (byte)(under.g + (ink.g - under.g) * a / 256);
                    under.b = (byte)(under.b + (ink.b - under.b) * a / 256);
                    pixels[target + c] = under;
                }
                cover[line + width] = 0f;
                cover[line + width + 1] = 0f;
            }
            Clean();
        }

        void Clean()
        {
            dirtyLow = height;
            dirtyHigh = -1;
            dirtyLeft = width;
            dirtyRight = -1;
        }

        public void Flood(Color32 color, float from, float to)
        {
            int low = Row(from);
            int high = Row(to);
            for (int row = low; row < high; row++)
            {
                int start = (bottom + row) * atlasWidth + left;
                for (int i = start; i < start + width; i++) pixels[i] = color;
            }
        }

        public void Dye(InkDye dye, float from, float to, bool coarse = false)
        {
            int grain = coarse && atlasWidth >= CharacterLook.atlasWidth ? 2 : 1;
            int low = Row(from);
            int high = Row(to);
            for (int row = low; row < high; row += grain)
            {
                int start = (bottom + row) * atlasWidth + left;
                float along = (row + grain * 0.5f - originY) / unitY;
                for (int c = 0; c < width; c += grain)
                {
                    Color32 ink = dye((c + grain * 0.5f - originX) / inner - 0.5f, along, pixels[start + c]);
                    for (int i = 0; i < grain && row + i < high; i++)
                    {
                        for (int k = 0; k < grain && c + k < width; k++) pixels[start + i * atlasWidth + c + k] = ink;
                    }
                }
            }
        }

        public void Flood(Color32 color)
        {
            for (int row = 0; row < height; row++)
            {
                int start = (bottom + row) * atlasWidth + left;
                for (int i = start; i < start + width; i++) pixels[i] = color;
            }
        }
    }
}
