using UnityEngine;

namespace Ilhado
{
    public class MedusaArms : MonoBehaviour
    {
        const int nodes = 24;
        const int most = 6;

        static readonly int nodesId = Shader.PropertyToID("_Nodes");
        static readonly int moodId = Shader.PropertyToID("_Mood");

        public Renderer body;
        public ParticleSystem sparks;

        readonly Vector4[] packed = new Vector4[MedusaStrands.capacity];
        MaterialPropertyBlock block;
        ParticleSystem.EmitParams spark;
        float owed;
        bool shown;

        void Awake()
        {
            block = new MaterialPropertyBlock();
            Hide();
        }

        public void Hide()
        {
            shown = false;
            if (body != null) body.enabled = false;
        }

        public void Draw(MedusaDance plan, MedusaCarousel carousel, float elapsed, Vector3[] rims, float spin, float fury, float dt)
        {
            float born = MedusaShape.Ease(-0.22f, 0.24f, elapsed);
            float gone = MedusaShape.Ease(plan.seconds - 0.1f, plan.seconds + 0.45f, elapsed);
            float length = born * (1f - gone);
            if (length <= 0.01f)
            {
                if (shown) Hide();
                return;
            }
            transform.SetPositionAndRotation(plan.center, Quaternion.identity);
            float far = Mathf.Lerp(MedusaCarousel.hub, MedusaCarousel.reach, length);
            for (int a = 0; a < most; a++)
            {
                int first = a * nodes;
                if (a >= plan.arms)
                {
                    for (int n = 0; n < nodes; n++) packed[first + n] = new Vector4(0f, -50f - n, 0f, 0f);
                    continue;
                }
                float angle = carousel.Angle(a, elapsed) * Mathf.Deg2Rad;
                float gap = carousel.Gap(a, elapsed);
                Vector3 way = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
                Vector3 side = new Vector3(way.z, 0f, -way.x);
                int nearest = Mathf.RoundToInt(Mathf.Repeat(carousel.Angle(a, elapsed) - spin, 360f) / 360f * rims.Length) % rims.Length;
                Vector3 root = rims[nearest] - plan.center;
                Vector3 foot = way * (MedusaCarousel.hub - 1.4f) + Vector3.up * (MedusaCarousel.bed + 0.5f);
                packed[first] = Pack(root, 0.34f);
                packed[first + 1] = Pack(Vector3.Lerp(root, foot, 0.5f) + way * 0.9f, 0.5f);
                for (int n = 2; n < nodes; n++)
                {
                    float t = (n - 2) / (nodes - 3f);
                    float radius = Mathf.Lerp(MedusaCarousel.hub - 1f, far, t);
                    Vector3 point = way * radius + side * (Mathf.Sin(radius * 0.62f - elapsed * 4.4f + a) * 0.24f * t);
                    float floor = Floor(plan.center + point, plan.center.y) - plan.center.y;
                    point.y = floor + MedusaCarousel.bed + MedusaCarousel.Arch(radius, gap) * born;
                    float wide = Mathf.Lerp(1f, 0.55f, Mathf.InverseLerp(0.82f, 1f, t)) * length;
                    packed[first + n] = Pack(point, wide);
                }
            }
            block.SetVectorArray(nodesId, packed);
            block.SetVector(moodId, new Vector4(1.1f + 0.12f * Mathf.Sin(elapsed * 9f), fury, 1f, 0f));
            body.SetPropertyBlock(block);
            if (!shown)
            {
                shown = true;
                body.enabled = true;
            }
            Spark(plan, carousel, elapsed, far, dt);
        }

        static Vector4 Pack(Vector3 point, float wide) => new Vector4(point.x, point.y, point.z, wide);

        static float Floor(Vector3 point, float fallback)
        {
            TerrainGenerator terrain = Game.terrain;
            return terrain != null && terrain.isGenerated ? terrain.GetHeight(point.x, point.z) : fallback;
        }

        void Spark(MedusaDance plan, MedusaCarousel carousel, float elapsed, float far, float dt)
        {
            if (sparks == null) return;
            owed += dt * 46f;
            while (owed >= 1f)
            {
                owed -= 1f;
                int arm = Random.Range(0, plan.arms);
                float radius = Random.Range(MedusaCarousel.hub, far);
                if (MedusaCarousel.Arch(radius, carousel.Gap(arm, elapsed)) > 0.3f) continue;
                float angle = carousel.Angle(arm, elapsed) * Mathf.Deg2Rad;
                Vector3 way = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
                Vector3 side = new Vector3(way.z, 0f, -way.x) * carousel.Heading(elapsed);
                Vector3 point = plan.center + way * radius;
                point.y = Floor(point, plan.center.y) + 0.15f;
                spark.position = point + side * 0.5f;
                spark.velocity = side * Random.Range(1.5f, 4.5f) + Vector3.up * Random.Range(1.5f, 4.5f) + way * Random.Range(-1f, 1f);
                sparks.Emit(spark, 1);
            }
        }
    }
}
