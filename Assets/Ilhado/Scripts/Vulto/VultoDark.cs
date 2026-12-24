using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(910)]
    [DisallowMultipleComponent]
    public sealed class VultoDark : MonoBehaviour
    {
        const int spokes = 24;
        const float farthest = 14f;
        const float openTime = 3.5f;
        const float closeTime = 10f;
        const float hastyTime = 1.4f;
        const float depth = 70f;

        static readonly int mouthId = Shader.PropertyToID("_DarkMouth");
        static readonly int inwardId = Shader.PropertyToID("_DarkInward");
        static readonly int spanId = Shader.PropertyToID("_DarkSpan");
        static readonly int ringId = Shader.PropertyToID("_DarkRing");

        public Renderer skin;

        readonly float[] ring = new float[spokes];
        readonly Plane[] planes = new Plane[6];
        MaterialPropertyBlock block;
        Vector3 center;
        Vector3 inward;
        float begin;
        float start;
        float full;
        float share;
        bool closing;
        float hold;
        bool held;

        public float strength => share;

        public void Open(Vector3 mouth, Vector3 way, float from, float to)
        {
            block = new MaterialPropertyBlock();
            inward = new Vector3(way.x, 0f, way.z).normalized;
            begin = 0f;
            start = from;
            full = Mathf.Max(1f, to - from);
            center = mouth + inward * from + Vector3.up * 1.6f;
            if (Physics.Raycast(center + Vector3.up * 0.4f, Vector3.down, out RaycastHit floor, 5f, Layers.groundMask, QueryTriggerInteraction.Ignore)) center = floor.point + Vector3.up * 1.5f;
            var side = new Vector3(inward.z, 0f, -inward.x);
            for (int i = 0; i < spokes; i++)
            {
                float angle = i * Mathf.PI * 2f / spokes;
                Vector3 ray = side * Mathf.Cos(angle) + Vector3.up * Mathf.Sin(angle);
                ring[i] = 0f;
                for (int k = 0; k < 3; k++) ring[i] = Mathf.Max(ring[i], Physics.Raycast(center + inward * (k * 0.7f), ray, out RaycastHit hit, farthest, Layers.groundMask, QueryTriggerInteraction.Ignore) ? hit.distance : farthest);
            }
            transform.SetPositionAndRotation(center + inward * (depth * 0.5f), Quaternion.LookRotation(inward));
            transform.localScale = new Vector3(farthest * 3f, farthest * 3f, depth);
            closing = false;
            share = Seen() ? 0f : 1f;
            Paint();
        }

        public void Close() => closing = true;

        public void Hold(bool on) => held |= on;

        public void Gather(float to) => full = Mathf.Max(1f, to - start);

        void LateUpdate()
        {
            bool seen = Seen();
            hold = Mathf.MoveTowards(hold, held ? 1f : 0f, Time.deltaTime / 0.35f);
            share = closing ? (seen ? share - Time.deltaTime / (held ? hastyTime : closeTime) : 0f) : seen ? Mathf.Min(1f, share + Time.deltaTime / openTime) : 1f;
            if (share <= 0f && closing)
            {
                Destroy(gameObject);
                return;
            }
            Paint();
        }

        bool Seen()
        {
            Camera view = Game.pixels != null ? Game.pixels.sourceCamera : Camera.main;
            if (view == null) return false;
            GeometryUtility.CalculateFrustumPlanes(view, planes);
            return GeometryUtility.TestPlanesAABB(planes, new Bounds(center + inward * 2f, Vector3.one * 12f));
        }

        void Paint()
        {
            block.SetVector(mouthId, new Vector4(center.x, center.y, center.z, Mathf.SmoothStep(0f, 1f, share)));
            block.SetVector(inwardId, inward);
            block.SetVector(spanId, new Vector4(begin, full, hold, 0f));
            block.SetFloatArray(ringId, ring);
            skin.SetPropertyBlock(block);
            skin.enabled = share > 0.001f;
        }
    }
}
