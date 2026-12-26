using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum UiIcon
    {
        Close,
        Left,
        Right,
        Up,
        Down,
        Reset,
        Plus,
        Minus,
        Check,
        Warning,
        Player,
        Screen,
        Sound,
        Keyboard,
        Pad,
        Skull,
        Outfit,
        Hair,
        Hat,
        Back,
        Waist,
        Jacket,
        Pants,
        Shoes,
        Chest,
        Flag,
        House,
        Loot,
        Car,
        Pick,
        Target,
        Alert,
        Pin,
        PinEdge,
        Follow,
        Share,
        Trash,
        Edit
    }

    [NoAutoStaticsCleanup]
    public static partial class UiIcons
    {
        const int size = 64;

        static readonly Dictionary<UiIcon, Sprite> cache = new Dictionary<UiIcon, Sprite>();

        public static Sprite Get(UiIcon icon)
        {
            if (cache.TryGetValue(icon, out Sprite sprite) && sprite != null) return sprite;
            sprite = Draw(icon);
            cache[icon] = sprite;
            return sprite;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => cache.Clear();

        static Sprite Draw(UiIcon icon)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, true) { name = "Icone" + icon, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    var point = new Vector2((x + 0.5f) / size * 2f - 1f, (y + 0.5f) / size * 2f - 1f);
                    float alpha = Mathf.Clamp01(0.5f - Distance(icon, point) * size * 0.5f);
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(true, true);
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        static float Distance(UiIcon icon, Vector2 p)
        {
            switch (icon)
            {
                case UiIcon.Close: return Mathf.Min(Line(p, -0.5f, -0.5f, 0.5f, 0.5f), Line(p, -0.5f, 0.5f, 0.5f, -0.5f)) - 0.1f;
                case UiIcon.Left: return Chevron(new Vector2(-p.x, p.y));
                case UiIcon.Right: return Chevron(p);
                case UiIcon.Up: return Chevron(new Vector2(p.y, p.x));
                case UiIcon.Down: return Chevron(new Vector2(-p.y, p.x));
                case UiIcon.Reset: return Reset(p);
                case UiIcon.Plus: return Mathf.Min(Line(p, -0.55f, 0f, 0.55f, 0f), Line(p, 0f, -0.55f, 0f, 0.55f)) - 0.1f;
                case UiIcon.Minus: return Line(p, -0.55f, 0f, 0.55f, 0f) - 0.1f;
                case UiIcon.Check: return Mathf.Min(Line(p, -0.52f, 0.02f, -0.14f, -0.38f), Line(p, -0.14f, -0.38f, 0.56f, 0.42f)) - 0.11f;
                case UiIcon.Warning: return Warning(p);
                case UiIcon.Player: return Player(p);
                case UiIcon.Screen: return Screen(p);
                case UiIcon.Sound: return Sound(p);
                case UiIcon.Keyboard: return Keyboard(p);
                case UiIcon.Skull: return Skull(p);
                case UiIcon.Outfit: return Outfit(p);
                case UiIcon.Hair: return Hair(p);
                case UiIcon.Hat: return Hat(p);
                case UiIcon.Back: return Back(p);
                case UiIcon.Waist: return Waist(p);
                case UiIcon.Jacket: return Jacket(p);
                case UiIcon.Pants: return Pants(p);
                case UiIcon.Shoes: return Shoes(p);
                case UiIcon.Chest: return Chest(p);
                case UiIcon.Flag: return Flag(p);
                case UiIcon.House: return House(p);
                case UiIcon.Loot: return Loot(p);
                case UiIcon.Car: return Car(p);
                case UiIcon.Pick: return Pick(p);
                case UiIcon.Target: return Target(p);
                case UiIcon.Alert: return Alert(p);
                case UiIcon.Pin: return Pin(p);
                case UiIcon.PinEdge: return Pin(p) - 0.085f;
                case UiIcon.Follow: return Follow(p);
                case UiIcon.Share: return Share(p);
                case UiIcon.Trash: return Trash(p);
                case UiIcon.Edit: return Edit(p);
                default: return Pad(p);
            }
        }

        static float Chevron(Vector2 p) => Mathf.Min(Line(p, -0.22f, 0.5f, 0.3f, 0f), Line(p, 0.3f, 0f, -0.22f, -0.5f)) - 0.11f;

        static float Reset(Vector2 p)
        {
            float ring = Mathf.Abs(p.magnitude - 0.56f) - 0.1f;
            float angle = Mathf.Atan2(p.y, p.x) * Mathf.Rad2Deg;
            float arc = angle > 20f && angle < 88f ? 1f : ring;
            float head = Triangle(p, new Vector2(0.02f, 0.94f), new Vector2(0.02f, 0.2f), new Vector2(0.52f, 0.57f));
            return Mathf.Min(arc, head);
        }

        static float Warning(Vector2 p)
        {
            float body = Triangle(p, new Vector2(0f, 0.72f), new Vector2(-0.8f, -0.62f), new Vector2(0.8f, -0.62f)) - 0.08f;
            float mark = Mathf.Min(Line(p, 0f, 0.28f, 0f, -0.14f) - 0.09f, Circle(p, 0f, -0.42f, 0.1f));
            return Mathf.Max(body, -mark);
        }

        static float Player(Vector2 p)
        {
            float head = Circle(p, 0f, 0.42f, 0.32f);
            float shoulders = Mathf.Max(Circle(p, 0f, -0.72f, 0.7f), -0.72f - p.y);
            return Mathf.Min(head, shoulders);
        }

        static float Screen(Vector2 p)
        {
            float frame = Mathf.Abs(Box(p, 0f, 0.14f, 0.76f, 0.5f, 0.08f)) - 0.075f;
            float stand = Mathf.Min(Box(p, 0f, -0.54f, 0.1f, 0.14f, 0f), Box(p, 0f, -0.7f, 0.4f, 0.075f, 0.03f));
            return Mathf.Min(frame, stand);
        }

        static float Sound(Vector2 p)
        {
            float box = Box(p, -0.62f, 0f, 0.16f, 0.24f, 0.02f);
            float cone = Mathf.Max(Mathf.Max(-0.62f - p.x, p.x + 0.12f), Mathf.Abs(p.y) - Mathf.Lerp(0.2f, 0.64f, Mathf.InverseLerp(-0.56f, -0.12f, p.x)));
            float angle = Mathf.Abs(Mathf.Atan2(p.y, p.x + 0.12f)) * Mathf.Rad2Deg;
            float radius = Vector2.Distance(p, new Vector2(-0.12f, 0f));
            float waves = angle < 46f ? Mathf.Min(Mathf.Abs(radius - 0.42f), Mathf.Abs(radius - 0.78f)) - 0.075f : 1f;
            return Mathf.Min(Mathf.Min(box, cone), waves);
        }

        static float Keyboard(Vector2 p)
        {
            float frame = Mathf.Abs(Box(p, 0f, 0f, 0.84f, 0.5f, 0.1f)) - 0.07f;
            float keys = 1f;
            for (int i = 0; i < 4; i++) keys = Mathf.Min(keys, Mathf.Min(Box(p, -0.51f + i * 0.34f, 0.2f, 0.1f, 0.1f, 0.02f), Box(p, -0.51f + i * 0.34f, -0.2f, i == 1 || i == 2 ? 0.2f : 0.1f, 0.1f, 0.02f)));
            return Mathf.Min(frame, keys);
        }

        static float Skull(Vector2 p)
        {
            var side = new Vector2(Mathf.Abs(p.x), p.y);
            float head = Mathf.Min(Circle(new Vector2(p.x * 0.94f, p.y), 0f, 0.2f, 0.62f), Box(p, 0f, -0.48f, 0.36f, 0.3f, 0.12f));
            float holes = Mathf.Min(Circle(side, 0.27f, 0.08f, 0.18f), Triangle(p, new Vector2(0f, -0.1f), new Vector2(-0.1f, -0.29f), new Vector2(0.1f, -0.29f)));
            holes = Mathf.Min(holes, Line(side, 0.13f, -0.56f, 0.13f, -0.86f) - 0.045f);
            return Mathf.Max(head, -holes);
        }

        static float Pad(Vector2 p)
        {
            var side = new Vector2(Mathf.Abs(p.x), p.y);
            float grip = Capsule(side, new Vector2(0.5f, 0.12f), new Vector2(0.68f, -0.4f), 0.32f, 0.2f);
            float body = Box(p, 0f, 0.14f, 0.5f, 0.3f, 0.1f);
            float holes = Mathf.Min(Line(p, -0.6f, 0.14f, -0.28f, 0.14f), Line(p, -0.44f, 0.3f, -0.44f, -0.02f)) - 0.06f;
            holes = Mathf.Min(holes, Mathf.Min(Circle(p, 0.34f, 0.04f, 0.09f), Circle(p, 0.54f, 0.24f, 0.09f)));
            return Mathf.Max(Mathf.Min(grip, body), -holes);
        }

        public static float Line(Vector2 p, float ax, float ay, float bx, float by)
        {
            var a = new Vector2(ax, ay);
            var along = new Vector2(bx - ax, by - ay);
            float t = Mathf.Clamp01(Vector2.Dot(p - a, along) / Mathf.Max(0.0001f, along.sqrMagnitude));
            return Vector2.Distance(p, a + along * t);
        }

        static float Capsule(Vector2 p, Vector2 a, Vector2 b, float radiusA, float radiusB)
        {
            Vector2 along = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, along) / Mathf.Max(0.0001f, along.sqrMagnitude));
            return Vector2.Distance(p, a + along * t) - Mathf.Lerp(radiusA, radiusB, t);
        }

        static float Circle(Vector2 p, float x, float y, float radius) => Vector2.Distance(p, new Vector2(x, y)) - radius;

        static float Box(Vector2 p, float x, float y, float halfWidth, float halfHeight, float round)
        {
            float dx = Mathf.Abs(p.x - x) - halfWidth + round;
            float dy = Mathf.Abs(p.y - y) - halfHeight + round;
            return new Vector2(Mathf.Max(dx, 0f), Mathf.Max(dy, 0f)).magnitude + Mathf.Min(Mathf.Max(dx, dy), 0f) - round;
        }

        static float Triangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            float sign = Mathf.Sign(Cross(b - a, c - a));
            float edge = Mathf.Max(Mathf.Max(Side(p, a, b, sign), Side(p, b, c, sign)), Side(p, c, a, sign));
            return edge;
        }

        static float Side(Vector2 p, Vector2 a, Vector2 b, float sign) => -sign * Cross((b - a).normalized, p - a);

        static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;
    }
}
