using UnityEngine;

namespace Ilhado
{
    public class LumeArc : MonoBehaviour, IPoolable
    {
        const int most = 44;
        const int twigMost = 7;
        const int bendEvery = 4;

        public LineRenderer glow;
        public LineRenderer core;
        public LineRenderer[] twigs = new LineRenderer[0];
        public float refresh = 0.045f;

        readonly Vector3[] points = new Vector3[most];
        readonly Vector3[] twigPoints = new Vector3[twigMost];
        readonly Vector2[] bends = new Vector2[most / bendEvery + 2];
        Vector3 from;
        Vector3 to;
        Transform tail;
        Transform head;
        float width;
        float rough;
        float life;
        float age;
        float nextShape;
        float grow;
        int count;
        bool alive;

        public bool isAlive => alive;

        public void OnSpawned() => Show(false);

        public void OnDespawned()
        {
            tail = null;
            head = null;
            Show(false);
        }

        void Show(bool visible)
        {
            alive = visible;
            if (glow != null) glow.enabled = visible;
            if (core != null) core.enabled = visible;
            for (int i = 0; i < twigs.Length; i++) twigs[i].enabled = visible;
        }

        public void Strike(Vector3 start, Vector3 end, Color color, float thickness, float seconds, float roughness, float swell = 0f)
        {
            from = start;
            to = end;
            width = thickness;
            life = Mathf.Max(0.05f, seconds);
            rough = roughness;
            grow = swell;
            age = 0f;
            nextShape = 0f;
            Color inner = Color.Lerp(color, Color.white, 0.78f);
            color.a = 0.85f;
            inner.a = 1f;
            Tint(glow, color);
            Tint(core, inner);
            for (int i = 0; i < twigs.Length; i++) Tint(twigs[i], Color.Lerp(color, inner, 0.4f));
            Shape();
            Show(true);
            Fade();
        }

        public void Tie(Transform start, Transform end)
        {
            tail = start;
            head = end;
        }

        public void Aim(Vector3 start, Vector3 end)
        {
            from = start;
            to = end;
        }

        static void Tint(LineRenderer line, Color color)
        {
            line.startColor = color;
            line.endColor = color;
        }

        void LateUpdate()
        {
            if (!alive) return;
            age += Time.deltaTime;
            if (age >= life)
            {
                Pools.Despawn(gameObject);
                return;
            }
            if (tail != null) from = tail.position;
            if (head != null) to = head.position;
            if (age >= nextShape || tail != null) Shape();
            Fade();
        }

        void Fade()
        {
            float left = 1f - age / life;
            float strength = grow > 0f ? Mathf.Lerp(1f, 1f + grow, age / life) : Mathf.Sqrt(left);
            float flicker = Random.Range(0.82f, 1.1f) * strength;
            float near = Pixel(points[count / 2]);
            glow.widthMultiplier = Mathf.Max(width * 6f, near * 6f) * flicker;
            core.widthMultiplier = Mathf.Max(width, near * 1.5f) * strength;
            for (int i = 0; i < twigs.Length; i++) twigs[i].widthMultiplier = Mathf.Max(width * 0.6f, near * 1.2f) * flicker;
        }

        void Shape()
        {
            if (age >= nextShape) nextShape = age + refresh;
            Vector3 along = to - from;
            float length = along.magnitude;
            count = Mathf.Clamp(Mathf.RoundToInt(length * 2f) + 5, 8, most);
            if (length < 0.01f) return;
            ShotPattern.Basis(along / length, out Vector3 right, out Vector3 up);
            float reach = length * rough;
            float jag = Mathf.Min(0.24f, reach * 0.22f);
            Vector2 bow = Random.insideUnitCircle * (reach * 0.45f);
            for (int i = 0; i < bends.Length; i++) bends[i] = Random.insideUnitCircle * (reach * 0.55f);
            for (int i = 0; i < count; i++)
            {
                float t = i / (count - 1f);
                float swell = Mathf.Sin(t * Mathf.PI);
                int k = i / bendEvery;
                Vector2 kink = Vector2.Lerp(bends[k], bends[k + 1], i / (float)bendEvery - k) + Random.insideUnitCircle * jag;
                points[i] = from + along * t + (right * (bow.x * swell + kink.x) + up * (bow.y * swell + kink.y)) * Mathf.Sqrt(Mathf.Max(0f, swell));
            }
            glow.positionCount = count;
            core.positionCount = count;
            glow.SetPositions(points);
            core.SetPositions(points);
            for (int k = 0; k < twigs.Length; k++)
            {
                Vector3 root = points[Random.Range(1, count - 1)];
                Vector3 way = (along / length * Random.Range(0.2f, 1f) + right * Random.Range(-1f, 1f) + up * Random.Range(-1f, 1f)).normalized;
                float reachTwig = Mathf.Min(length * 0.3f, 3.2f) * Random.Range(0.4f, 1f);
                for (int i = 0; i < twigMost; i++) twigPoints[i] = root + way * (reachTwig * i / (twigMost - 1f)) + Random.insideUnitSphere * (i == 0 ? 0f : reachTwig * 0.09f);
                twigs[k].positionCount = twigMost;
                twigs[k].SetPositions(twigPoints);
            }
        }

        static float Pixel(Vector3 point)
        {
            PlayerAgent player = Game.localPlayer;
            Camera view = player != null && player.cameraRig != null ? player.cameraRig.worldCamera : null;
            if (view == null) return 0f;
            int height = Game.pixels != null && Game.pixels.renderHeight > 1 ? Game.pixels.renderHeight : 720;
            return Vector3.Distance(view.transform.position, point) * 2f * Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad) / height;
        }
    }
}
