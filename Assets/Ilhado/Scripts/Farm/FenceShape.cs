using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public class FenceBend
    {
        public MeshFilter filter;
        public Mesh source;
        public float pivot;
        public bool stretches;
    }

    [NoAutoStaticsCleanup]
    public class FenceShape : MonoBehaviour
    {
        const int samples = 5;
        const float flatness = 0.012f;
        const float below = 0.35f;

        public float length = FenceSection.fullLength;
        public bool isGate;
        public float height = 1.2f;
        public float thickness = 0.16f;
        public FenceBend[] bends = new FenceBend[0];
        public Transform[] posts = new Transform[0];
        public GameObject[] corners = new GameObject[0];
        public GameObject[] plains = new GameObject[0];
        public BoxCollider[] barriers = new BoxCollider[0];
        public Transform[] leaves = new Transform[0];

        static readonly RaycastHit[] hits = new RaycastHit[16];
        readonly float[] profile = new float[samples];
        Mesh[] made;

        public float slope => (profile[samples - 1] - profile[0]) / Mathf.Max(0.1f, length);

        void OnDestroy()
        {
            if (made == null) return;
            for (int i = 0; i < made.Length; i++)
            {
                if (made[i] != null) Destroy(made[i]);
            }
        }

        public void Show(float wanted)
        {
            if (!isGate) length = wanted;
            bool level = Measure(transform.position, transform.right, length, profile);
            if (made == null) made = new Mesh[bends.Length];
            for (int i = 0; i < bends.Length; i++) Bend(i, level);
            for (int i = 0; i < posts.Length; i++)
            {
                float x = i == 0 ? -length * 0.5f : length * 0.5f;
                posts[i].localPosition = new Vector3(x, OffsetAt(x), 0f);
            }
            for (int i = 0; i < barriers.Length; i++) Block(i);
            for (int i = 0; i < leaves.Length; i++) leaves[i].SetLocalPositionAndRotation(Vector3.up * OffsetAt(leaves[i].parent.localPosition.x), Quaternion.Euler(0f, 0f, Mathf.Atan(slope) * Mathf.Rad2Deg));
        }

        public void ShowPost(int side, bool visible, bool corner)
        {
            if (side >= posts.Length) return;
            if (posts[side].gameObject.activeSelf != visible) posts[side].gameObject.SetActive(visible);
            if (side < corners.Length && corners[side] != null) corners[side].SetActive(corner);
            if (side < plains.Length && plains[side] != null) plains[side].SetActive(!corner);
        }

        public float OffsetAt(float x)
        {
            float t = Mathf.Clamp01(x / length + 0.5f);
            if (isGate) return Mathf.Lerp(profile[0], profile[samples - 1], t);
            float at = t * (samples - 1);
            int i = Mathf.Min(samples - 2, Mathf.FloorToInt(at));
            float k = at - i;
            float a = i > 0 ? profile[i - 1] : profile[i] * 2f - profile[i + 1];
            float b = profile[i];
            float c = profile[i + 1];
            float d = i < samples - 2 ? profile[i + 2] : c * 2f - b;
            return 0.5f * (2f * b + (c - a) * k + (2f * a - 5f * b + 4f * c - d) * k * k + (3f * b - a - 3f * c + d) * k * k * k);
        }

        void Bend(int index, bool level)
        {
            FenceBend bend = bends[index];
            if (bend.filter == null || bend.source == null) return;
            float stretch = bend.stretches ? length / FenceSection.fullLength : 1f;
            if (level && Mathf.Abs(stretch - 1f) < 0.004f)
            {
                bend.filter.sharedMesh = bend.source;
                return;
            }
            Mesh mesh = made[index];
            if (mesh == null) made[index] = mesh = Instantiate(bend.source);
            Vector3[] points = bend.source.vertices;
            for (int i = 0; i < points.Length; i++)
            {
                points[i].x *= stretch;
                points[i].y += OffsetAt(points[i].x + bend.pivot);
            }
            mesh.vertices = points;
            mesh.RecalculateBounds();
            bend.filter.sharedMesh = mesh;
        }

        void Block(int index)
        {
            float span = length / barriers.Length;
            float from = -length * 0.5f + span * index;
            float low = OffsetAt(from);
            float high = OffsetAt(from + span);
            Transform holder = barriers[index].transform;
            holder.localPosition = new Vector3(from + span * 0.5f, (low + high) * 0.5f, 0f);
            holder.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(high - low, span) * Mathf.Rad2Deg);
            barriers[index].size = new Vector3(Mathf.Sqrt(span * span + (high - low) * (high - low)) + 0.04f, height + below, thickness);
            barriers[index].center = new Vector3(0f, (height - below) * 0.5f, 0f);
        }

        static bool Measure(Vector3 middle, Vector3 along, float length, float[] into)
        {
            bool level = true;
            for (int i = 0; i < samples; i++)
            {
                Vector3 point = middle + along * ((i / (samples - 1f) - 0.5f) * length);
                into[i] = GroundAt(point) - middle.y;
                level &= Mathf.Abs(into[i]) < flatness;
            }
            return level;
        }

        public static float GroundAt(Vector3 point)
        {
            int count = Physics.RaycastNonAlloc(point + Vector3.up * 1.8f, Vector3.down, hits, 4.5f, Layers.groundMask, QueryTriggerInteraction.Ignore);
            TerrainGenerator terrain = Game.terrain;
            float best = terrain != null && terrain.isGenerated ? terrain.GroundHeight(point.x, point.z, point.y) : point.y;
            for (int i = 0; i < count; i++)
            {
                StructurePiece piece = hits[i].collider.GetComponentInParent<StructurePiece>();
                if (piece == null || !piece.isAlive || !BuildText.IsSurface(piece.kind) && piece.kind != PieceKind.Ramp) continue;
                if (hits[i].point.y > best && hits[i].point.y < point.y + 1.2f) best = hits[i].point.y;
            }
            return Mathf.Clamp(best, point.y - 2.6f, point.y + 2.6f);
        }

        public static float Steepness(Vector3 middle, Vector3 along, float length)
        {
            var heights = new float[samples];
            Measure(middle, along, length, heights);
            float worst = 0f;
            for (int i = 1; i < samples; i++) worst = Mathf.Max(worst, Mathf.Abs(heights[i] - heights[i - 1]) * (samples - 1) / length);
            return worst;
        }
    }
}
