using UnityEngine;

namespace Ilhado
{
    public static partial class UiIcons
    {
        public static Sprite Of(CosmeticSlot slot) => Get(UiIcon.Outfit + (int)slot);

        static float Outfit(Vector2 p)
        {
            var side = new Vector2(Mathf.Abs(p.x), p.y);
            float shirt = Mathf.Min(Box(p, 0f, -0.12f, 0.42f, 0.6f, 0.06f), Capsule(side, new Vector2(0.34f, 0.32f), new Vector2(0.72f, -0.06f), 0.17f, 0.15f));
            return Mathf.Max(shirt, -Circle(p, 0f, 0.58f, 0.22f));
        }

        static float Jacket(Vector2 p)
        {
            var side = new Vector2(Mathf.Abs(p.x), p.y);
            float body = Mathf.Min(Box(p, 0f, -0.1f, 0.44f, 0.66f, 0.06f), Capsule(side, new Vector2(0.38f, 0.36f), new Vector2(0.72f, -0.56f), 0.17f, 0.14f));
            float gap = Triangle(p, new Vector2(-0.2f, 0.62f), new Vector2(0.2f, 0.62f), new Vector2(0f, 0.16f));
            float seam = Mathf.Min(Line(p, 0f, 0.2f, 0f, -0.8f) - 0.06f, Line(side, 0.16f, -0.36f, 0.32f, -0.3f) - 0.05f);
            return Mathf.Max(body, -Mathf.Min(gap, seam));
        }

        static float Pants(Vector2 p)
        {
            var side = new Vector2(Mathf.Abs(p.x), p.y);
            float legs = Capsule(side, new Vector2(0.22f, 0.4f), new Vector2(0.34f, -0.66f), 0.22f, 0.18f);
            float waist = Box(p, 0f, 0.58f, 0.44f, 0.22f, 0.04f);
            float belt = Box(p, 0f, 0.5f, 0.5f, 0.035f, 0f);
            float split = Triangle(p, new Vector2(0f, 0.2f), new Vector2(-0.14f, -0.95f), new Vector2(0.14f, -0.95f));
            return Mathf.Max(Mathf.Min(legs, waist), -Mathf.Min(belt, split));
        }

        static float Shoes(Vector2 p)
        {
            float ankle = Box(p, -0.38f, 0.2f, 0.3f, 0.42f, 0.08f);
            float toe = Mathf.Max(Capsule(p, new Vector2(-0.3f, -0.16f), new Vector2(0.52f, -0.24f), 0.3f, 0.24f), -0.42f - p.y);
            float sole = Box(p, 0.03f, -0.54f, 0.76f, 0.085f, 0.05f);
            float laces = Mathf.Min(Line(p, -0.06f, 0.12f, 0.1f, -0.06f), Line(p, 0.12f, 0.06f, 0.28f, -0.1f)) - 0.035f;
            return Mathf.Min(Mathf.Max(Mathf.Min(ankle, toe), -laces), sole);
        }

        static float Chest(Vector2 p)
        {
            var side = new Vector2(Mathf.Abs(p.x), p.y);
            float ribbon = Mathf.Max(Capsule(side, new Vector2(0.4f, 0.8f), new Vector2(0.06f, 0.02f), 0.17f, 0.17f), p.y - 0.82f);
            float medal = Mathf.Max(Circle(p, 0f, -0.36f, 0.46f), -(Mathf.Abs(Circle(p, 0f, -0.36f, 0.31f)) - 0.035f));
            return Mathf.Min(Mathf.Max(ribbon, -Circle(p, 0f, -0.36f, 0.55f)), medal);
        }

        static float Hair(Vector2 p)
        {
            var side = new Vector2(Mathf.Abs(p.x), p.y);
            float head = Mathf.Min(Circle(p, 0f, 0.14f, 0.62f), Capsule(side, new Vector2(0.5f, 0f), new Vector2(0.56f, -0.62f), 0.14f, 0.17f));
            float face = Mathf.Max(Circle(p, 0f, -0.2f, 0.42f), Mathf.Max(p.y - 0.06f - p.x * 0.3f, -0.9f - p.y));
            return Mathf.Max(head, -face);
        }

        static float Hat(Vector2 p)
        {
            float crown = Mathf.Max(Box(p, 0f, 0.12f, 0.44f, 0.44f, 0.14f), -Box(p, 0f, -0.14f, 0.6f, 0.045f, 0f));
            return Mathf.Min(crown, Box(p, 0f, -0.36f, 0.82f, 0.1f, 0.1f));
        }

        static float Back(Vector2 p)
        {
            float bag = Box(p, 0f, -0.14f, 0.5f, 0.6f, 0.2f);
            float handle = Mathf.Abs(Circle(p, 0f, 0.5f, 0.2f)) - 0.07f;
            float pocket = Mathf.Abs(Box(p, 0f, -0.36f, 0.3f, 0.2f, 0.06f)) - 0.04f;
            return Mathf.Max(Mathf.Min(bag, handle), -Mathf.Min(pocket, Box(p, 0f, 0.14f, 0.3f, 0.04f, 0f)));
        }

        static float Waist(Vector2 p)
        {
            float belt = Mathf.Max(Box(p, 0f, 0f, 0.88f, 0.2f, 0.05f), -Box(p, 0f, 0f, 0.42f, 0.5f, 0f));
            float buckle = Mathf.Abs(Box(p, 0f, 0f, 0.27f, 0.31f, 0.06f)) - 0.075f;
            return Mathf.Min(Mathf.Min(belt, buckle), Line(p, -0.05f, 0f, 0.4f, 0f) - 0.055f);
        }
    }
}
