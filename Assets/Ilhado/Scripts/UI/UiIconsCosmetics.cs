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
