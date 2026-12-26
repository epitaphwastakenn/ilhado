using UnityEngine;

namespace Ilhado
{
    public struct StagReign
    {
        public const float ramp = 0.7f;
        public const float pause = 0.65f;

        public float angle;
        public float spin;
        public float first;
        public float second;

        public StagReign(Vector4 packed)
        {
            angle = packed.x;
            spin = packed.y;
            first = packed.z;
            second = packed.w;
        }

        public Vector4 packed => new Vector4(angle, spin, first, second);
        public float seconds => first + pause + second;

        static float Turned(float time, float length)
        {
            time = Mathf.Clamp(time, 0f, length);
            if (time < ramp) return time * time / (2f * ramp);
            if (time < length - ramp) return time - ramp * 0.5f;
            float left = length - time;
            return length - ramp - left * left / (2f * ramp);
        }

        public float Angle(float time) => angle + spin * Turned(time, first) - spin * Turned(time - first - pause, second);

        public float Way(float time) => time < first - ramp * 0.35f ? Mathf.Sign(spin) : -Mathf.Sign(spin);
    }

    public class StagCrown : MonoBehaviour
    {
        const int rings = 20;
        const int spokes = 72;
        const int columns = 14;
        const int rows = 5;

        static readonly int powerId = Shader.PropertyToID("_Power");
        static readonly int spinId = Shader.PropertyToID("_Spin");
        static readonly int wayId = Shader.PropertyToID("_Way");
        static readonly int armsId = Shader.PropertyToID("_Arms");
        static readonly int reachId = Shader.PropertyToID("_Reach");
        static readonly int warnId = Shader.PropertyToID("_Warn");
        static readonly int flareId = Shader.PropertyToID("_Flare");

        public MeshFilter floor;
        public MeshRenderer floorRenderer;
        public MeshFilter arms;
        public MeshRenderer armRenderer;
        public SoundLoop voice;
        public float tallNear = 13f;
        public float tallFar = 5.5f;

        Mesh floorMesh;
        Mesh armMesh;
        Vector3[] armPoints;
        Vector3[] armNormals;
        MaterialPropertyBlock floorBlock;
        MaterialPropertyBlock armBlock;
        int count;
        float inner;
        float outer;
        float wide;
        Vector3 middle;

        void OnDestroy()
        {
            if (floorMesh != null) Destroy(floorMesh);
            if (armMesh != null) Destroy(armMesh);
        }

        public void Begin(Vector3 center, int armCount, float near, float far, float halfWidth)
        {
            middle = center;
            count = armCount;
            inner = near;
            outer = far;
            wide = halfWidth;
            transform.SetPositionAndRotation(center, Quaternion.identity);
            LayFloor();
            BuildArms();
            floorBlock = new MaterialPropertyBlock();
            armBlock = new MaterialPropertyBlock();
            if (voice != null) voice.Play();
        }

        void LayFloor()
        {
            var points = new Vector3[(rings + 1) * (spokes + 1)];
            var uv = new Vector2[points.Length];
            var faces = new int[rings * spokes * 6];
            int t = 0;
            for (int r = 0; r <= rings; r++)
            {
                float radius = outer * r / rings;
                for (int s = 0; s <= spokes; s++)
                {
                    float angle = s * Mathf.PI * 2f / spokes;
                    var flat = new Vector3(Mathf.Sin(angle) * radius, 0f, Mathf.Cos(angle) * radius);
                    float level = BossWorld.TerrainHeight(middle + flat) + 0.12f - middle.y;
                    int i = r * (spokes + 1) + s;
                    points[i] = new Vector3(flat.x, level, flat.z);
                    uv[i] = new Vector2(flat.x, flat.z);
                    if (r == rings || s == spokes) continue;
                    faces[t++] = i;
                    faces[t++] = i + spokes + 1;
                    faces[t++] = i + 1;
                    faces[t++] = i + 1;
                    faces[t++] = i + spokes + 1;
                    faces[t++] = i + spokes + 2;
                }
            }
            floorMesh = new Mesh { name = "Coroa", vertices = points, uv = uv, triangles = faces };
            floorMesh.RecalculateBounds();
            floor.sharedMesh = floorMesh;
        }

        void BuildArms()
        {
            int each = (columns + 1) * (rows + 1);
            armPoints = new Vector3[count * each];
            armNormals = new Vector3[count * each];
            var uv = new Vector2[armPoints.Length];
            var more = new Vector2[armPoints.Length];
            var faces = new int[count * columns * rows * 6];
            int t = 0;
            for (int a = 0; a < count; a++)
            {
                for (int c = 0; c <= columns; c++)
                {
                    for (int r = 0; r <= rows; r++)
                    {
                        int i = a * each + c * (rows + 1) + r;
                        uv[i] = new Vector2(Mathf.Lerp(inner, outer, c / (float)columns) + a * 53f, r / (float)rows);
                        more[i] = new Vector2(Mathf.Lerp(0.12f, 0.99f, c / (float)columns), 0f);
                        if (c == columns || r == rows) continue;
                        faces[t++] = i;
                        faces[t++] = i + 1;
                        faces[t++] = i + rows + 1;
                        faces[t++] = i + 1;
                        faces[t++] = i + rows + 2;
                        faces[t++] = i + rows + 1;
                    }
                }
            }
            armMesh = new Mesh { name = "Feixes" };
            armMesh.MarkDynamic();
            armMesh.vertices = armPoints;
            armMesh.normals = armNormals;
            armMesh.uv = uv;
            armMesh.uv2 = more;
            armMesh.triangles = faces;
            arms.sharedMesh = armMesh;
        }

        public void Show(float angle, float way, float warn, float strength, Vector3 crest)
        {
            if (armMesh == null) return;
            Place(angle, crest, warn);
            floorBlock.SetFloat(armsId, count);
            floorBlock.SetFloat(spinId, angle);
            floorBlock.SetFloat(wayId, way);
            floorBlock.SetVector(reachId, new Vector4(inner, outer, wide, 15f));
            floorBlock.SetFloat(warnId, warn);
            floorBlock.SetFloat(powerId, Mathf.Clamp01(strength));
            floorRenderer.SetPropertyBlock(floorBlock);
            armBlock.SetFloat(powerId, strength * Mathf.Lerp(1f, 0.28f, warn));
            armBlock.SetFloat(flareId, Mathf.Clamp01(1f - warn) * 0.25f);
            armRenderer.SetPropertyBlock(armBlock);
            if (voice != null) voice.volume = strength * Mathf.Lerp(0.9f, 0.35f, warn);
        }

        void Place(float angle, Vector3 crest, float warn)
        {
            int each = (columns + 1) * (rows + 1);
            Vector3 top = crest - middle;
            for (int a = 0; a < count; a++)
            {
                Vector3 reachWay = Quaternion.Euler(0f, angle + a * 360f / count, 0f) * Vector3.forward;
                Vector3 side = Vector3.Cross(Vector3.up, reachWay);
                for (int c = 0; c <= columns; c++)
                {
                    float share = c / (float)columns;
                    Vector3 foot = reachWay * Mathf.Lerp(inner, outer, share);
                    foot.y = BossWorld.TerrainHeight(middle + foot) - middle.y;
                    float tall = Mathf.Lerp(tallNear, tallFar, Mathf.Pow(share, 0.6f)) * Mathf.Lerp(1f, 0.4f, warn);
                    float pull = Mathf.Pow(1f - share, 3f) * (1f - warn);
                    for (int r = 0; r <= rows; r++)
                    {
                        float up = r / (float)rows;
                        int i = a * each + c * (rows + 1) + r;
                        Vector3 point = foot + Vector3.up * (tall * up);
                        armPoints[i] = Vector3.Lerp(point, Vector3.Lerp(foot, top, up), pull);
                        armNormals[i] = side;
                    }
                }
            }
            armMesh.vertices = armPoints;
            armMesh.normals = armNormals;
            armMesh.RecalculateBounds();
        }
    }
}
