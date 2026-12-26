using UnityEngine;

namespace Ilhado
{
    public sealed class MedusaStrands
    {
        public const int nodes = 10;
        public const int capacity = 240;

        public readonly int count;
        public readonly Vector4[] packed = new Vector4[capacity];
        public readonly Vector3[] roots;
        public readonly Vector3[] outward;
        public readonly float[] lengths;

        public float weight = 4.4f;
        public float drag = 2.3f;
        public float drift = 1.8f;
        public float guide;
        public float guideAngle;
        public float guideCurl;
        public float jet;
        public float stretch = 1f;
        public float floorGap = 0.12f;
        public float wakeSide = 0.6f;
        public float wakeFall = 0.86f;

        readonly Vector3[] place;
        readonly Vector3[] past;
        readonly float[] floors;
        readonly Vector3[] bodies = new Vector3[4];
        int bodyCount;
        int cursor;
        float clock;
        bool settled;
        bool tracked;
        Vector3 lastCenter;
        Vector3 wake;

        public MedusaStrands(int count)
        {
            this.count = Mathf.Min(count, capacity / nodes);
            roots = new Vector3[this.count];
            outward = new Vector3[this.count];
            lengths = new float[this.count];
            floors = new float[this.count];
            place = new Vector3[this.count * nodes];
            past = new Vector3[this.count * nodes];
            for (int i = 0; i < packed.Length; i++) packed[i] = new Vector4(0f, 0f, 0f, 1f);
        }

        public Vector3 Node(int strand, int node) => place[strand * nodes + node];

        public void Forget()
        {
            settled = false;
            tracked = false;
        }

        void Carry(Vector3 delta)
        {
            for (int i = 0; i < place.Length; i++)
            {
                place[i] += delta;
                past[i] += delta;
            }
        }

        void Hang()
        {
            settled = true;
            for (int s = 0; s < count; s++)
            {
                float step = lengths[s] / (nodes - 1);
                for (int n = 0; n < nodes; n++)
                {
                    int i = s * nodes + n;
                    place[i] = roots[s] + Vector3.down * (step * n) + outward[s] * (0.12f * n);
                    past[i] = place[i];
                }
                floors[s] = Floor(place[s * nodes + nodes - 1]);
            }
        }

        static float Floor(Vector3 point)
        {
            TerrainGenerator terrain = Game.terrain;
            return terrain != null && terrain.isGenerated ? terrain.GetHeight(point.x, point.z) : point.y - 100f;
        }

        void FindBodies(Vector3 center)
        {
            bodyCount = 0;
            for (int i = 0; i < Game.players.Count && bodyCount < bodies.Length; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || !player.isAlive) continue;
                Vector3 feet = player.transform.position;
                float x = feet.x - center.x;
                float z = feet.z - center.z;
                if (x * x + z * z < 196f) bodies[bodyCount++] = feet;
            }
        }

        public void Step(float dt, Vector3 center)
        {
            if (!settled) Hang();
            if (dt <= 0f) return;
            Follow(center, dt);
            FindBodies(center);
            int turns = dt > 0.022f ? 2 : 1;
            float slice = Mathf.Min(dt / turns, 0.025f);
            for (int i = 0; i < turns; i++) Slice(slice);
            for (int i = 0; i < 4 && count > 0; i++)
            {
                cursor = (cursor + 1) % count;
                floors[cursor] = Floor(place[cursor * nodes + nodes - 1]);
            }
        }

        void Follow(Vector3 center, float dt)
        {
            Vector3 way = tracked ? center - lastCenter : Vector3.zero;
            tracked = true;
            lastCenter = center;
            if (way.sqrMagnitude > 36f)
            {
                Carry(way);
                return;
            }
            way /= dt;
            wake = Vector3.Lerp(wake, new Vector3(way.x * wakeSide, way.y * wakeFall, way.z * wakeSide), 1f - Mathf.Exp(-14f * dt));
        }

        void Slice(float dt)
        {
            clock += dt;
            float keep = Mathf.Exp(-drag * dt);
            float square = dt * dt;
            Vector3 carried = wake * ((1f - keep) * dt);
            float lean = Mathf.Sin(guideAngle * Mathf.Deg2Rad);
            float fall = Mathf.Cos(guideAngle * Mathf.Deg2Rad);
            float pull = 1f - Mathf.Exp(-guide * dt);
            for (int s = 0; s < count; s++)
            {
                int first = s * nodes;
                Vector3 way = outward[s];
                Vector3 side = new Vector3(way.z, 0f, -way.x);
                float step = lengths[s] * stretch / (nodes - 1);
                float waveA = Mathf.Sin(clock * 0.93f + s * 1.7f);
                float waveB = Mathf.Cos(clock * 0.71f + s * 2.3f);
                place[first] = roots[s];
                past[first] = roots[s];
                Vector3 aim = roots[s];
                for (int n = 1; n < nodes; n++)
                {
                    int i = first + n;
                    float t = n / (nodes - 1f);
                    Vector3 now = place[i];
                    Vector3 flow = way * (Mathf.Sin(clock * 1.3f - t * 4.2f + s) * waveB) + side * (Mathf.Cos(clock * 1.1f - t * 3.6f + s * 0.7f) * waveA);
                    Vector3 force = flow * drift + Vector3.down * (weight + jet * (1f - t * 0.6f)) + way * (jet * 0.35f * (1f - t));
                    Vector3 next = now + (now - past[i]) * keep + carried + force * square;
                    if (pull > 0f)
                    {
                        float curl = guideCurl * t * Mathf.Deg2Rad;
                        float a = Mathf.Sin(guideAngle * Mathf.Deg2Rad + curl);
                        float b = Mathf.Cos(guideAngle * Mathf.Deg2Rad + curl);
                        aim += (way * (guideCurl == 0f ? lean : a) + Vector3.down * (guideCurl == 0f ? fall : b)) * step;
                        next += (aim - next) * pull;
                    }
                    past[i] = now;
                    place[i] = next;
                }
                for (int pass = 0; pass < 3; pass++)
                {
                    for (int n = 1; n < nodes; n++)
                    {
                        int i = first + n;
                        Vector3 link = place[i] - place[i - 1];
                        float length = link.magnitude;
                        if (length < 0.0001f) continue;
                        Vector3 fix = link * ((length - step) / length);
                        if (n == 1) place[i] -= fix;
                        else
                        {
                            place[i] -= fix * 0.55f;
                            place[i - 1] += fix * 0.45f;
                        }
                    }
                }
                float floor = floors[s] + floorGap;
                for (int n = 1; n < nodes; n++)
                {
                    int i = first + n;
                    if (bodyCount > 0) Part(ref place[i]);
                    if (place[i].y >= floor) continue;
                    place[i].y = floor;
                    past[i] = Vector3.Lerp(past[i], place[i], 0.35f);
                }
            }
        }

        void Part(ref Vector3 point)
        {
            for (int k = 0; k < bodyCount; k++)
            {
                float height = point.y - bodies[k].y;
                if (height < -0.2f || height > 2.2f) continue;
                float x = point.x - bodies[k].x;
                float z = point.z - bodies[k].z;
                float distance = x * x + z * z;
                if (distance > 0.5f || distance < 0.00001f) continue;
                float scale = 0.7071f / Mathf.Sqrt(distance);
                point.x = bodies[k].x + x * scale;
                point.z = bodies[k].z + z * scale;
            }
        }

        public void Pack(Matrix4x4 toLocal, float wide)
        {
            int total = count * nodes;
            for (int i = 0; i < total; i++)
            {
                Vector3 local = toLocal.MultiplyPoint3x4(place[i]);
                packed[i] = new Vector4(local.x, local.y, local.z, wide);
            }
        }
    }
}
