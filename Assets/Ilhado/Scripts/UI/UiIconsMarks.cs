using UnityEngine;

namespace Ilhado
{
    public static partial class UiIcons
    {
        const float pinHeadY = 0.28f;
        const float pinHeadRadius = 0.6f;
        const float pinTipY = -0.86f;

        static float Flag(Vector2 p) => Mathf.Min(Line(p, -0.5f, -0.8f, -0.5f, 0.8f) - 0.1f, Triangle(p, new Vector2(-0.46f, 0.8f), new Vector2(-0.46f, -0.08f), new Vector2(0.66f, 0.36f)) - 0.02f);

        static float House(Vector2 p)
        {
            float body = Mathf.Min(Triangle(p, new Vector2(0f, 0.82f), new Vector2(-0.84f, 0.02f), new Vector2(0.84f, 0.02f)) - 0.02f, Box(p, 0f, -0.3f, 0.56f, 0.42f, 0.04f));
            return Mathf.Max(body, -Box(p, 0f, -0.42f, 0.17f, 0.32f, 0.02f));
        }

        static float Loot(Vector2 p)
        {
            float lid = Mathf.Max(Box(p, 0f, 0.3f, 0.78f, 0.34f, 0.24f), 0.12f - p.y);
            float chest = Mathf.Min(lid, Box(p, 0f, -0.34f, 0.78f, 0.36f, 0.06f));
            return Mathf.Min(Mathf.Max(chest, -Box(p, 0f, 0f, 0.2f, 0.2f, 0.05f)), Box(p, 0f, -0.02f, 0.1f, 0.12f, 0.03f));
        }

        static float Car(Vector2 p)
        {
            float body = Mathf.Min(Box(p, 0f, -0.14f, 0.84f, 0.26f, 0.12f), Mathf.Max(Box(p, -0.06f, 0.24f, 0.52f, 0.32f, 0.18f), -p.y));
            body = Mathf.Max(body, -Mathf.Min(Box(p, -0.27f, 0.26f, 0.17f, 0.14f, 0.04f), Box(p, 0.15f, 0.26f, 0.17f, 0.14f, 0.04f)));
            float wheels = Mathf.Min(Circle(p, -0.44f, -0.42f, 0.23f), Circle(p, 0.44f, -0.42f, 0.23f));
            return Mathf.Min(Mathf.Max(body, 0.09f - wheels), wheels);
        }

        static float Pick(Vector2 p)
        {
            var from = new Vector2(p.x + 0.62f, p.y + 0.62f);
            float turn = Mathf.Abs(Mathf.Atan2(from.y, from.x) * Mathf.Rad2Deg - 45f);
            float head = turn < 38f ? Mathf.Abs(from.magnitude - 1.16f) - 0.13f * Mathf.Clamp01(1.15f - turn / 45f) : 1f;
            return Mathf.Min(Line(p, -0.66f, -0.66f, 0.3f, 0.3f) - 0.11f, head);
        }

        static float Target(Vector2 p)
        {
            float ring = Mathf.Min(Mathf.Abs(p.magnitude - 0.52f) - 0.1f, Circle(p, 0f, 0f, 0.15f));
            var side = new Vector2(Mathf.Abs(p.x), Mathf.Abs(p.y));
            return Mathf.Min(ring, Mathf.Min(Line(side, 0f, 0.5f, 0f, 0.86f), Line(side, 0.5f, 0f, 0.86f, 0f)) - 0.1f);
        }

        static float Alert(Vector2 p)
        {
            float bar = Mathf.Max(Mathf.Max(p.y - 0.84f, -0.3f - p.y), Mathf.Abs(p.x) - 0.15f - (p.y + 0.3f) * 0.1f);
            return Mathf.Min(bar, Circle(p, 0f, -0.64f, 0.2f));
        }

        static float Pin(Vector2 p)
        {
            float cosine = pinHeadRadius / (pinHeadY - pinTipY);
            float sine = Mathf.Sqrt(1f - cosine * cosine);
            var touch = new Vector2(pinHeadRadius * sine, pinHeadY - pinHeadRadius * cosine);
            return Mathf.Min(Circle(p, 0f, pinHeadY, pinHeadRadius), Triangle(p, new Vector2(0f, pinTipY), new Vector2(-touch.x, touch.y), touch));
        }

        static float Follow(Vector2 p) => Mathf.Min(Triangle(p, new Vector2(0f, 0.84f), new Vector2(-0.66f, -0.72f), new Vector2(0f, -0.36f)), Triangle(p, new Vector2(0f, 0.84f), new Vector2(0f, -0.36f), new Vector2(0.66f, -0.72f)));

        static float Share(Vector2 p)
        {
            float back = Mathf.Min(Person(p, -0.42f, 0.8f), Person(p, 0.42f, 0.8f));
            float front = Person(p, 0f, 1.05f);
            return Mathf.Min(Mathf.Max(back, 0.1f - front), front);
        }

        static float Person(Vector2 p, float x, float scale)
        {
            var q = new Vector2((p.x - x) / scale, p.y / scale);
            return Mathf.Min(Circle(q, 0f, 0.36f, 0.3f), Mathf.Max(Circle(q, 0f, -0.66f, 0.56f), -0.62f - q.y)) * scale;
        }

        static float Trash(Vector2 p)
        {
            float can = Mathf.Max(Mathf.Max(Mathf.Abs(p.x) - 0.5f - p.y * 0.08f, p.y - 0.38f), -0.8f - p.y);
            float all = Mathf.Min(can, Mathf.Min(Box(p, 0f, 0.58f, 0.64f, 0.1f, 0.04f), Box(p, 0f, 0.76f, 0.22f, 0.1f, 0.04f)));
            return Mathf.Max(all, 0.065f - Line(new Vector2(Mathf.Abs(p.x), p.y), 0.17f, 0.14f, 0.15f, -0.54f));
        }

        static float Edit(Vector2 p)
        {
            var q = new Vector2((p.x + p.y) * 0.7071f, (p.y - p.x) * 0.7071f);
            float body = Mathf.Max(Box(q, 0.16f, 0f, 0.68f, 0.2f, 0.05f), -Box(q, 0.5f, 0f, 0.045f, 0.4f, 0f));
            return Mathf.Min(body, Triangle(q, new Vector2(-0.94f, 0f), new Vector2(-0.6f, 0.2f), new Vector2(-0.6f, -0.2f)));
        }
    }
}
