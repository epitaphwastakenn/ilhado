using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public struct StagWall : INetworkSerializable
    {
        public Vector3 center;
        public float yaw;
        public float depart;
        public float speed;
        public float half;
        public Vector3 gaps;
        public float gapHalf;
        public float slide;
        public float warn;
        public double start;

        public const int gapCount = 3;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref center);
            serializer.SerializeValue(ref yaw);
            serializer.SerializeValue(ref depart);
            serializer.SerializeValue(ref speed);
            serializer.SerializeValue(ref half);
            serializer.SerializeValue(ref gaps);
            serializer.SerializeValue(ref gapHalf);
            serializer.SerializeValue(ref slide);
            serializer.SerializeValue(ref warn);
            serializer.SerializeValue(ref start);
        }

        public float travel => depart * 2f / Mathf.Max(0.1f, speed);
        public Vector3 heading => Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
        public Vector3 across => Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
        public float Place(float time) => -depart + speed * Mathf.Clamp(time, 0f, travel);
        public float Gap(int index, float time) => gaps[index] + slide * time;

        public bool Open(float side, float time, float margin)
        {
            if (Mathf.Abs(side) > half) return true;
            for (int i = 0; i < gapCount; i++)
            {
                if (Mathf.Abs(side - Gap(i, time)) < gapHalf - margin) return true;
            }
            return false;
        }

        public float NearestGap(float side, float time)
        {
            float best = float.MaxValue;
            float place = side;
            for (int i = 0; i < gapCount; i++)
            {
                float gap = Gap(i, time);
                if (Mathf.Abs(gap) > half - 1f || Mathf.Abs(gap - side) >= best) continue;
                best = Mathf.Abs(gap - side);
                place = gap;
            }
            return place;
        }
    }

    public class StagCurtain : MonoBehaviour, IPoolable
    {
        const int columns = 40;
        const int rows = 7;
        const int trailSteps = 26;

        static readonly int powerId = Shader.PropertyToID("_Power");
        static readonly int gapsId = Shader.PropertyToID("_Gaps");
        static readonly int gapCountId = Shader.PropertyToID("_GapCount");
        static readonly int seedId = Shader.PropertyToID("_Seed");
        static readonly int flareId = Shader.PropertyToID("_Flare");
        static readonly int trackId = Shader.PropertyToID("_Track");

        public MeshFilter sheet;
        public MeshRenderer sheetRenderer;
        public MeshFilter trail;
        public MeshRenderer trailRenderer;
        public SoundLoop voice;
        public float height = 9.5f;
        public float sunk = 1.2f;

        readonly Vector3[] sheetPoints = new Vector3[(columns + 1) * (rows + 1)];
        readonly Vector3[] sheetNormals = new Vector3[(columns + 1) * (rows + 1)];
        readonly Vector3[] trailPoints = new Vector3[StagWall.gapCount * (trailSteps + 1) * 2];
        readonly float[] ground = new float[columns + 1];
        Mesh sheetMesh;
        Mesh trailMesh;
        MaterialPropertyBlock block;
        MaterialPropertyBlock trailBlock;
        StagWall wall;
        float time;
        float seed;
        bool active;

        void Awake() => Build();

        void OnDestroy()
        {
            if (sheetMesh != null) Destroy(sheetMesh);
            if (trailMesh != null) Destroy(trailMesh);
        }

        void Build()
        {
            if (sheetMesh != null) return;
            sheetMesh = new Mesh { name = "Cortina" };
            sheetMesh.MarkDynamic();
            var uv = new Vector2[sheetPoints.Length];
            var more = new Vector2[sheetPoints.Length];
            var triangles = new int[columns * rows * 6];
            int t = 0;
            for (int c = 0; c <= columns; c++)
            {
                for (int r = 0; r <= rows; r++)
                {
                    int i = c * (rows + 1) + r;
                    uv[i] = new Vector2(c / (float)columns, r / (float)rows);
                    more[i] = new Vector2(c / (float)columns, 0f);
                    if (c == columns || r == rows) continue;
                    triangles[t++] = i;
                    triangles[t++] = i + 1;
                    triangles[t++] = i + rows + 1;
                    triangles[t++] = i + 1;
                    triangles[t++] = i + rows + 2;
                    triangles[t++] = i + rows + 1;
                }
            }
            sheetMesh.vertices = sheetPoints;
            sheetMesh.normals = sheetNormals;
            sheetMesh.uv = uv;
            sheetMesh.uv2 = more;
            sheetMesh.triangles = triangles;
            sheet.sharedMesh = sheetMesh;
            trailMesh = new Mesh { name = "Trilhas" };
            trailMesh.MarkDynamic();
            var place = new Vector2[trailPoints.Length];
            var faces = new int[StagWall.gapCount * trailSteps * 6];
            t = 0;
            for (int g = 0; g < StagWall.gapCount; g++)
            {
                for (int s = 0; s <= trailSteps; s++)
                {
                    int i = (g * (trailSteps + 1) + s) * 2;
                    place[i] = new Vector2(0f, s / (float)trailSteps);
                    place[i + 1] = new Vector2(1f, s / (float)trailSteps);
                    if (s == trailSteps) continue;
                    faces[t++] = i;
                    faces[t++] = i + 2;
                    faces[t++] = i + 1;
                    faces[t++] = i + 1;
                    faces[t++] = i + 2;
                    faces[t++] = i + 3;
                }
            }
            trailMesh.vertices = trailPoints;
            trailMesh.uv = place;
            trailMesh.triangles = faces;
            trail.sharedMesh = trailMesh;
        }

        public void OnSpawned()
        {
            Build();
            active = false;
            sheetRenderer.enabled = false;
            trailRenderer.enabled = false;
        }

        public void OnDespawned()
        {
            active = false;
            if (voice != null) voice.Stop();
        }

        public void Launch(StagWall data, float now)
        {
            wall = data;
            time = now;
            seed = Mathf.Repeat(data.yaw * 0.37f + data.gaps.x, 7f);
            active = true;
            transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            var uv = sheetMesh.uv;
            for (int c = 0; c <= columns; c++)
            {
                for (int r = 0; r <= rows; r++) uv[c * (rows + 1) + r].x = Mathf.Lerp(-wall.half, wall.half, c / (float)columns);
            }
            sheetMesh.uv = uv;
            LayTrail();
            Place();
            sheetRenderer.enabled = true;
            trailRenderer.enabled = true;
            if (voice != null) voice.Play();
        }

        void LayTrail()
        {
            Vector3 heading = wall.heading;
            Vector3 across = wall.across;
            for (int g = 0; g < StagWall.gapCount; g++)
            {
                for (int s = 0; s <= trailSteps; s++)
                {
                    float at = wall.travel * s / trailSteps;
                    float side = Mathf.Clamp(wall.Gap(g, at), -wall.half, wall.half);
                    float wide = Mathf.Abs(wall.Gap(g, at)) > wall.half ? 0.01f : wall.gapHalf;
                    Vector3 middle = wall.center + heading * wall.Place(at) + across * side;
                    int i = (g * (trailSteps + 1) + s) * 2;
                    trailPoints[i] = Drape(middle - across * wide);
                    trailPoints[i + 1] = Drape(middle + across * wide);
                }
            }
            trailMesh.vertices = trailPoints;
            trailMesh.RecalculateBounds();
        }

        static Vector3 Drape(Vector3 point)
        {
            point.y = BossWorld.TerrainHeight(point) + 0.12f;
            return point;
        }

        void Update()
        {
            if (!active) return;
            time += Time.deltaTime;
            Place();
            if (time < wall.travel + 0.9f) return;
            active = false;
            Pools.Despawn(gameObject);
        }

        void Place()
        {
            Vector3 heading = wall.heading;
            Vector3 across = wall.across;
            Vector3 middle = wall.center + heading * wall.Place(time);
            float grown = time < 0f ? Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(1f + time / Mathf.Max(0.1f, wall.warn))) : 1f;
            float gone = Mathf.Clamp01((time - wall.travel) / 0.8f);
            float tall = height * Mathf.Lerp(0.12f, 1f, grown) * (1f + gone * 0.5f);
            for (int c = 0; c <= columns; c++)
            {
                Vector3 foot = middle + across * Mathf.Lerp(-wall.half, wall.half, c / (float)columns);
                ground[c] = BossWorld.TerrainHeight(foot);
                for (int r = 0; r <= rows; r++)
                {
                    int i = c * (rows + 1) + r;
                    foot.y = ground[c] + tall * r / rows;
                    sheetPoints[i] = foot;
                    sheetNormals[i] = heading;
                }
            }
            sheetMesh.vertices = sheetPoints;
            sheetMesh.normals = sheetNormals;
            sheetMesh.RecalculateBounds();
            if (block == null)
            {
                block = new MaterialPropertyBlock();
                trailBlock = new MaterialPropertyBlock();
            }
            float now = Mathf.Max(0f, time);
            block.SetFloat(powerId, Mathf.Lerp(0.3f, 1f, grown) * (1f - gone));
            block.SetFloat(flareId, gone);
            block.SetFloat(seedId, seed);
            block.SetVector(gapsId, new Vector4(wall.Gap(0, now), wall.Gap(1, now), wall.Gap(2, now), wall.gapHalf));
            block.SetFloat(gapCountId, StagWall.gapCount);
            sheetRenderer.SetPropertyBlock(block);
            trailBlock.SetVector(trackId, new Vector4(Mathf.Clamp01(now / wall.travel), wall.depart * 2f, 0f, 0f));
            trailBlock.SetFloat(powerId, grown * (1f - gone));
            trailRenderer.SetPropertyBlock(trailBlock);
            if (voice == null) return;
            PlayerAgent local = Game.localPlayer;
            if (local == null) return;
            Vector3 ear = local.transform.position;
            float side = Mathf.Clamp(Vector3.Dot(ear - middle, across), -wall.half, wall.half);
            voice.transform.position = middle + across * side + Vector3.up * (ground[columns / 2] + 2f - middle.y);
            voice.volume = grown * (1f - gone) * 0.8f;
        }
    }
}
