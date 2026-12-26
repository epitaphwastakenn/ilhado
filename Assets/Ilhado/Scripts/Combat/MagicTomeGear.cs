using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class MagicTomeGear : MagicGear
    {
        struct Leaf
        {
            public float t;
            public float seconds;
            public float curl;
            public bool back;
            public bool live;
        }

        const float openSeconds = 0.62f;
        const float hingeSide = 0.024f;
        const float restTilt = 9f;
        const float shutTilt = 80f;
        const float sheetWidth = 0.158f;
        const int steps = 14;

        static readonly Vector2[] curve = new Vector2[steps + 1];
        static readonly Vector2[] above = new Vector2[steps + 1];

        public Transform coverLeft;
        public Transform coverRight;
        public Transform runes;
        public Transform star;
        public Transform mini;
        public Transform mark;
        public MeshFilter[] leaves = new MeshFilter[0];
        public Mesh sheet;
        public ParticleSystem[] landing = new ParticleSystem[0];
        public bool audible;

        Leaf[] turning;
        Mesh[] copies;
        Vector3[] flat;
        Vector3[] shaped;
        Vector3 miniRest;
        Quaternion markRest;
        float opened;
        float nextIdle;
        float ringTurn;
        float ringShown;
        float dropAge = 10f;
        float regrown = 1f;

        void Awake()
        {
            turning = new Leaf[leaves.Length];
            copies = new Mesh[leaves.Length];
            flat = sheet != null ? sheet.vertices : new Vector3[0];
            shaped = new Vector3[flat.Length];
            miniRest = mini.localPosition;
            markRest = mark != null ? mark.localRotation : Quaternion.identity;
            for (int i = 0; i < leaves.Length; i++)
            {
                copies[i] = Instantiate(sheet);
                copies[i].MarkDynamic();
                leaves[i].sharedMesh = copies[i];
                leaves[i].gameObject.SetActive(false);
            }
        }

        void OnDestroy()
        {
            for (int i = 0; copies != null && i < copies.Length; i++) Destroy(copies[i]);
        }

        protected override void Begin(in MagicState state)
        {
            opened = 0f;
            ringShown = 0f;
            dropAge = 10f;
            regrown = 0f;
            nextIdle = Time.time + 3.5f;
            for (int i = 0; i < turning.Length; i++)
            {
                turning[i].live = false;
                leaves[i].gameObject.SetActive(false);
            }
            if (audible) Sfx.Play(SfxId.TomeOpen, 0.8f, Random.Range(0.96f, 1.04f));
        }

        protected override void Struck(in MagicState state)
        {
            dropAge = 0f;
            for (int i = 0; i < turning.Length; i++) Flip(i, 0.34f + 0.1f * i, 62f, false, -0.16f * i);
            nextIdle = Time.time + Random.Range(5f, 8f);
            if (audible) Sfx.Play(SfxId.PaperOpen, 0.5f, Random.Range(1.15f, 1.3f));
        }

        void Flip(int index, float seconds, float curl, bool back, float delay)
        {
            turning[index] = new Leaf { t = delay / seconds, seconds = seconds, curl = curl, back = back, live = true };
        }

        protected override void Pose(in MagicState state, float dt)
        {
            float before = opened;
            opened = Mathf.MoveTowards(opened, 1f, dt / openSeconds);
            float open = Back(Mathf.Clamp01(opened * 1.15f));
            float breath = Mathf.Sin(Time.time * 1.5f) * 0.9f + state.power * 5f + flare * 7f;
            float shut = shutTilt * (1f - open);
            coverLeft.localRotation = Quaternion.Euler(0f, 0f, -shut - breath);
            coverRight.localRotation = Quaternion.Euler(0f, 0f, shut + breath);
            if (before < 0.55f && opened >= 0.55f && turning.Length > 1) Flip(1, 0.5f, 48f, false, 0f);
            if (opened >= 1f && Time.time > nextIdle && state.power < 0.05f)
            {
                nextIdle = Time.time + Random.Range(5f, 9.5f);
                Flip(0, 0.95f, 38f, Random.value < 0.35f, 0f);
                if (audible) Sfx.Play(SfxId.PaperOpen, 0.22f, Random.Range(0.9f, 1.1f));
            }
            for (int i = 0; i < turning.Length; i++) Turn(i, dt, breath);
            Circle(state, dt);
            Miniature(state, dt);
            if (mark != null) mark.localRotation = markRest * Quaternion.Euler(Mathf.Sin(Time.time * 1.7f) * 5f + flare * 24f, 0f, Mathf.Sin(Time.time * 1.1f) * 6f);
        }

        void Turn(int index, float dt, float breath)
        {
            Leaf leaf = turning[index];
            if (!leaf.live) return;
            leaf.t += dt / leaf.seconds;
            bool shown = leaf.t > 0f && leaf.t < 1f;
            if (leaves[index].gameObject.activeSelf != shown) leaves[index].gameObject.SetActive(shown);
            if (leaf.t >= 1f) leaf.live = false;
            turning[index] = leaf;
            if (!shown) return;
            Bend(copies[index], leaf, breath);
        }

        void Bend(Mesh mesh, in Leaf leaf, float breath)
        {
            float t = Smooth(leaf.back ? 1f - leaf.t : leaf.t);
            float lift = Mathf.Sin(t * Mathf.PI);
            float loose = Smooth(Mathf.Clamp01(t / 0.16f)) * Smooth(Mathf.Clamp01((1f - t) / 0.16f));
            float lean = Mathf.Lerp(restTilt + breath, 180f - restTilt - breath, t) * Mathf.Deg2Rad;
            float curl = leaf.curl * lift * (leaf.back ? 1f : -1f) * Mathf.Deg2Rad;
            const float piece = sheetWidth / steps;
            Vector2 at = new Vector2(0f, 0.009f + 0.01f * lift);
            curve[0] = at;
            above[0] = new Vector2(-Mathf.Sin(lean), Mathf.Cos(lean));
            for (int i = 1; i <= steps; i++)
            {
                float k = (i - 0.5f) / steps;
                float angle = lean + curl * k * k * 1.6f;
                var way = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                at += way * piece;
                curve[i] = at;
                above[i] = new Vector2(-way.y, way.x);
            }
            float side = t < 0.5f ? 1f : -1f;
            float tilt = restTilt + breath;
            for (int i = 0; i < flat.Length; i++)
            {
                Vector3 p = flat[i];
                float spot = Mathf.Clamp(p.x / piece, 0f, steps - 0.001f);
                int cell = (int)spot;
                Vector2 point = Vector2.Lerp(curve[cell], curve[cell + 1], spot - cell);
                Vector2 up = Vector2.Lerp(above[cell], above[cell + 1], spot - cell);
                Vector2 lying = Lying(p.x, side, tilt, out Vector2 rise);
                point = Vector2.Lerp(lying + rise * 0.0012f, point, loose);
                up = Vector2.Lerp(side > 0f ? rise : -rise, up, loose).normalized;
                shaped[i] = new Vector3(point.x + up.x * p.y, point.y + up.y * p.y, p.z);
            }
            mesh.SetVertices(shaped);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
        }

        static Vector2 Lying(float x, float side, float tilt, out Vector2 rise)
        {
            float mm = x * 1000f;
            float height = (3.5f + Smooth(mm / 30f) * (13.5f + 9.5f * Mathf.Exp(-(mm - 34f) * (mm - 34f) / 1600f) - 2.2f * Smooth((mm - 120f) / 44f))) * 0.001f;
            float radians = tilt * Mathf.Deg2Rad;
            float c = Mathf.Cos(radians);
            float s = Mathf.Sin(radians);
            float away = x - hingeSide;
            rise = new Vector2(-s * side, c);
            return new Vector2(side * (hingeSide + away * c - height * s), away * s + height * c);
        }

        void Circle(in MagicState state, float dt)
        {
            float wanted = Mathf.Max(Smooth(state.power), flare);
            ringShown = Mathf.Lerp(ringShown, wanted, 1f - Mathf.Exp(-11f * dt));
            ringTurn += dt * Mathf.Lerp(16f, 190f, ringShown);
            bool shown = ringShown > 0.02f;
            if (runes.gameObject.activeSelf != shown) runes.gameObject.SetActive(shown);
            if (star.gameObject.activeSelf != shown) star.gameObject.SetActive(shown);
            if (!shown) return;
            runes.localRotation = Quaternion.Euler(0f, ringTurn, 0f);
            star.localRotation = Quaternion.Euler(0f, -ringTurn * 1.5f, 0f);
            float size = Back(ringShown) * (1f + flare * 0.35f);
            runes.localScale = new Vector3(size, 1f, size);
            star.localScale = new Vector3(size, 1f, size);
            runes.localPosition = Vector3.up * (0.05f + 0.045f * ringShown + 0.03f * flare);
            star.localPosition = Vector3.up * (0.045f + 0.03f * ringShown);
        }

        void Miniature(in MagicState state, float dt)
        {
            const float dropSeconds = 0.2f;
            float previous = dropAge;
            dropAge += dt;
            if (dropAge < dropSeconds)
            {
                float k = dropAge / dropSeconds;
                mini.localPosition = Vector3.Lerp(miniRest + Vector3.up * 0.03f, new Vector3(miniRest.x, 0.036f, miniRest.z), k * k);
                mini.localScale = Vector3.one * 1.15f;
                return;
            }
            if (previous < dropSeconds)
            {
                regrown = 0f;
                for (int i = 0; i < landing.Length; i++) landing[i].Play(false);
            }
            regrown = Mathf.MoveTowards(regrown, state.dry ? 0.35f : 1f, dt * 1.3f);
            float size = Back(regrown) * Mathf.Lerp(0.72f, 1f, state.energy) * opened;
            mini.localPosition = miniRest + Vector3.up * (Mathf.Sin(Time.time * 1.9f) * 0.005f + 0.022f * state.power);
            mini.localRotation = Quaternion.Euler(0f, Time.time * Mathf.Lerp(38f, 330f, state.power), 0f);
            mini.localScale = Vector3.one * size;
        }
    }
}
