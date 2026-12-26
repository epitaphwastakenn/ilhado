using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public sealed class MapAimLines : MaskableGraphic
    {
        const int ringSteps = 180;
        const float feather = 1.4f;
        const float dashLength = 13f;
        const float dashGap = 9f;
        const float dashPace = 26f;
        const int dashLimit = 240;

        Vector2 truck;
        Vector2 locked;
        Vector2 pointed;
        float reach;
        float near;
        float limit;
        bool hasLocked;
        bool hasPointed;
        Color pointedColor;

        protected override void Awake()
        {
            base.Awake();
            raycastTarget = false;
        }

        public void Set(Vector2 from, float reachRadius, float nearRadius, float viewLimit)
        {
            near = nearRadius;
            truck = from;
            reach = reachRadius;
            limit = viewLimit;
            hasLocked = false;
            hasPointed = false;
            SetVerticesDirty();
        }

        public void Lock(Vector2 target)
        {
            locked = target;
            hasLocked = true;
        }

        public void Point(Vector2 target, Color tint)
        {
            pointed = target;
            pointedColor = tint;
            hasPointed = true;
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (reach <= 0f) return;
            Ring(mesh, reach, UiTheme.accent, 3);
            Ring(mesh, near, UiTheme.bad, 0);
            if (hasPointed) Dashes(mesh, truck, pointed, 1.6f, pointedColor, 0f);
            if (hasLocked) Dashes(mesh, truck, locked, 2.4f, UiTheme.bad, Mathf.Repeat(Time.unscaledTime * dashPace, dashLength + dashGap));
        }

        void Ring(VertexHelper mesh, float radius, Color ring, int skip)
        {
            Vector2 before = truck + Vector2.up * radius;
            for (int i = 1; i <= ringSteps; i++)
            {
                float angle = i * Mathf.PI * 2f / ringSteps;
                Vector2 next = truck + new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * radius;
                if (skip == 0 || i % skip != 0) Segment(mesh, before, next, 2f, ring);
                before = next;
            }
        }

        void Dashes(VertexHelper mesh, Vector2 from, Vector2 to, float width, Color tint, float shift)
        {
            Vector2 way = to - from;
            float length = way.magnitude;
            if (length < 2f || !Cut(from, way / length, ref length, out float start)) return;
            way.Normalize();
            float stride = dashLength + dashGap;
            float at = Mathf.Floor(start / stride) * stride + shift - stride;
            for (int i = 0; i < dashLimit && at < length; i++, at += stride)
            {
                float head = Mathf.Max(start, at);
                float tail = Mathf.Min(length, at + dashLength);
                if (tail - head > 0.5f) Segment(mesh, from + way * head, from + way * tail, width, tint);
            }
        }

        bool Cut(Vector2 from, Vector2 way, ref float length, out float start)
        {
            start = 0f;
            for (int axis = 0; axis < 2; axis++)
            {
                if (Mathf.Abs(way[axis]) < 0.0001f)
                {
                    if (Mathf.Abs(from[axis]) > limit) return false;
                    continue;
                }
                float a = (-limit - from[axis]) / way[axis];
                float b = (limit - from[axis]) / way[axis];
                start = Mathf.Max(start, Mathf.Min(a, b));
                length = Mathf.Min(length, Mathf.Max(a, b));
            }
            return length > start;
        }

        void Segment(VertexHelper mesh, Vector2 from, Vector2 to, float width, Color tint)
        {
            if (Mathf.Max(from.x, to.x) < -limit || Mathf.Min(from.x, to.x) > limit || Mathf.Max(from.y, to.y) < -limit || Mathf.Min(from.y, to.y) > limit) return;
            Vector2 way = (to - from).normalized;
            var side = new Vector2(-way.y, way.x);
            Color clear = tint;
            clear.a = 0f;
            int first = mesh.currentVertCount;
            for (int i = 0; i < 4; i++)
            {
                float across = i == 0 ? -width * 0.5f - feather : i == 1 ? -width * 0.5f : i == 2 ? width * 0.5f : width * 0.5f + feather;
                Color shade = i == 0 || i == 3 ? clear : tint;
                mesh.AddVert(from + side * across, shade, Vector4.zero);
                mesh.AddVert(to + side * across, shade, Vector4.zero);
            }
            for (int i = 0; i < 3; i++)
            {
                int corner = first + i * 2;
                mesh.AddTriangle(corner, corner + 1, corner + 3);
                mesh.AddTriangle(corner, corner + 3, corner + 2);
            }
        }
    }
}
