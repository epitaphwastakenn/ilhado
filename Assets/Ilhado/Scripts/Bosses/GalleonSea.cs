using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class GalleonSea : MonoBehaviour
    {
        const int side = 46;
        const float cell = 1.15f;
        const float slice = 0.02f;
        const float waveSpeed = 5.2f;
        const float calm = 0.62f;
        const float pullBack = 0.55f;
        const float sunk = 0.15f;
        const float soilShare = 0.3f;
        const float viewRange = 150f;
        const int splashLimit = 24;
        const float highest = 2.4f;

        static readonly int soilId = Shader.PropertyToID("_Soil");
        static readonly int soilDeepId = Shader.PropertyToID("_SoilDeep");

        struct Splash
        {
            public Vector2 center;
            public float radius;
            public float force;
            public float foam;
        }

        public struct Hull
        {
            public Vector3 position;
            public Vector3 forward;
            public float speed;
            public float turn;
            public float press;
            public float swell;
            public float whirl;
            public Vector3 whirlCenter;
            public float whirlSpin;
        }

        readonly float[] height = new float[side * side];
        readonly float[] pace = new float[side * side];
        readonly float[] foam = new float[side * side];
        readonly float[] churn = new float[side * side];
        readonly float[] ground = new float[side * side];
        readonly float[] shown = new float[side * side];
        readonly float[] scratch = new float[side * side];
        readonly Vector3[] points = new Vector3[side * side];
        readonly Vector3[] normals = new Vector3[side * side];
        readonly Vector2[] uvs = new Vector2[side * side];
        readonly Vector4[] stirs = new Vector4[side * side];
        readonly int[] indices = new int[(side - 1) * (side - 1) * 6];
        readonly Splash[] splashes = new Splash[splashLimit];
        int splashCount;
        int indexCount;
        int cornerX;
        int cornerZ;
        bool placed;
        bool dressed;
        float pending;
        float clock;
        float strength = 1f;
        Mesh mesh;
        MeshRenderer body;
        Material source;
        Material water;

        public static GalleonSea Create(Material source)
        {
            var host = new GameObject("MarDeTerra");
            var sea = host.AddComponent<GalleonSea>();
            sea.source = source;
            sea.Prepare();
            return sea;
        }

        void Prepare()
        {
            mesh = new Mesh { name = "MarDeTerra" };
            mesh.MarkDynamic();
            gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            body = gameObject.AddComponent<MeshRenderer>();
            body.shadowCastingMode = ShadowCastingMode.Off;
            body.receiveShadows = true;
            body.enabled = false;
        }

        void OnDestroy()
        {
            if (mesh != null) Destroy(mesh);
            if (water != null) Destroy(water);
        }

        public void Kick(Vector3 point, float radius, float force, float foamShare = 0.6f)
        {
            if (splashCount >= splashLimit) return;
            splashes[splashCount++] = new Splash { center = new Vector2(point.x, point.z), radius = Mathf.Max(cell, radius), force = force, foam = foamShare };
        }

        public void Fade(float value) => strength = Mathf.Clamp01(value);

        public void Tick(Hull hull, float dt)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated || dt <= 0f || BossFx.ListenerDistance(hull.position) > viewRange)
            {
                if (body.enabled) body.enabled = false;
                splashCount = 0;
                return;
            }
            clock += dt;
            Follow(terrain, hull);
            pending = Mathf.Min(pending + dt, slice * 4f);
            while (pending >= slice)
            {
                pending -= slice;
                Press(hull, slice);
                Flow(slice);
            }
            Compose(hull);
            Build(terrain);
        }

        void Follow(TerrainGenerator terrain, Hull hull)
        {
            Vector3 middle = hull.position - hull.forward * (hull.whirl > 0.01f ? 0f : 3.5f);
            int x = Mathf.RoundToInt(middle.x / cell) - side / 2;
            int z = Mathf.RoundToInt(middle.z / cell) - side / 2;
            int moveX = x - cornerX;
            int moveZ = z - cornerZ;
            if (placed && moveX == 0 && moveZ == 0) return;
            bool fresh = !placed || Mathf.Abs(moveX) >= side || Mathf.Abs(moveZ) >= side;
            cornerX = x;
            cornerZ = z;
            placed = true;
            if (fresh)
            {
                Array.Clear(height, 0, height.Length);
                Array.Clear(pace, 0, pace.Length);
                Array.Clear(foam, 0, foam.Length);
                Array.Clear(churn, 0, churn.Length);
            }
            else
            {
                Shift(height, moveX, moveZ, 0f);
                Shift(pace, moveX, moveZ, 0f);
                Shift(foam, moveX, moveZ, 0f);
                Shift(churn, moveX, moveZ, 0f);
                Shift(ground, moveX, moveZ, float.NaN);
            }
            for (int j = 0; j < side; j++)
            {
                for (int i = 0; i < side; i++)
                {
                    int index = j * side + i;
                    if (!fresh && !float.IsNaN(ground[index])) continue;
                    ground[index] = Level(terrain, (cornerX + i) * cell, (cornerZ + j) * cell);
                }
            }
        }

        static float Level(TerrainGenerator terrain, float x, float z) => Mathf.Max(terrain.GetHeight(x, z), terrain.seaLevel - 0.05f);

        void Shift(float[] field, int moveX, int moveZ, float empty)
        {
            for (int j = 0; j < side; j++)
            {
                int fromZ = j + moveZ;
                for (int i = 0; i < side; i++)
                {
                    int fromX = i + moveX;
                    scratch[j * side + i] = fromX >= 0 && fromZ >= 0 && fromX < side && fromZ < side ? field[fromZ * side + fromX] : empty;
                }
            }
            Array.Copy(scratch, field, field.Length);
        }

        static float Beam(float z)
        {
            float s = Mathf.Clamp01((z + 10.8f) / 21.8f);
            if (s < 0.55f) return 3.7f * (0.72f + 0.28f * Mathf.Clamp01(s / 0.3f));
            float t = (s - 0.55f) / 0.45f;
            return 3.7f * Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Pow(t, 2.4f)), 0.8f);
        }

        void Press(Hull hull, float dt)
        {
            float ox = hull.position.x;
            float oz = hull.position.z;
            float fx = hull.forward.x;
            float fz = hull.forward.z;
            float drive = Mathf.Clamp01(hull.speed / 7f);
            for (int j = 0; j < side; j++)
            {
                float wz = (cornerZ + j) * cell - oz;
                for (int i = 0; i < side; i++)
                {
                    float wx = (cornerX + i) * cell - ox;
                    float along = wx * fx + wz * fz;
                    if (along < -15f || along > 14f) continue;
                    float across = wx * fz - wz * fx;
                    float reach = Mathf.Abs(across);
                    if (reach > 8f) continue;
                    float beam = along > 11f || along < -10.8f ? 0f : Beam(along);
                    float gap = along > 10.4f ? Mathf.Sqrt(reach * reach + (along - 10.4f) * (along - 10.4f)) : reach - beam;
                    int index = j * side + i;
                    if (gap < 0.4f && along > -10.8f && along < 10.8f)
                    {
                        height[index] = Mathf.Lerp(height[index], Mathf.Clamp01((along + 4f) / 9f) * 1.3f - 0.6f, 9f * dt);
                        pace[index] *= 1f - 6f * dt;
                        churn[index] = 1f;
                        continue;
                    }
                    if (gap > 3.4f) continue;
                    float near = 1f - Mathf.Clamp01(gap / 3.4f);
                    near *= near;
                    float bow = Mathf.Clamp01((along - 2.5f) / 6f);
                    float stern = Mathf.Clamp01((-along - 9f) / 3f);
                    float turning = hull.turn * across * along * 0.0016f;
                    pace[index] += near * dt * (drive * (62f * bow + 11f - 30f * stern * (1f - reach * 0.12f)) + Mathf.Clamp(turning, -7f, 7f) + hull.press * 22f);
                    churn[index] = Mathf.Max(churn[index], near * (0.3f + 0.9f * drive + Mathf.Abs(hull.press)));
                    float lather = near * drive * (0.14f + bow * 0.8f) + near * Mathf.Abs(hull.press) * 0.7f;
                    foam[index] = Mathf.Min(1.25f, foam[index] + lather * dt * 5.5f);
                }
            }
            for (int k = 0; k < splashCount; k++) Strike(splashes[k]);
            splashCount = 0;
        }

        void Strike(Splash splash)
        {
            int reach = Mathf.CeilToInt(splash.radius * 1.4f / cell);
            int ci = Mathf.RoundToInt(splash.center.x / cell) - cornerX;
            int cj = Mathf.RoundToInt(splash.center.y / cell) - cornerZ;
            for (int j = Mathf.Max(0, cj - reach); j <= Mathf.Min(side - 1, cj + reach); j++)
            {
                for (int i = Mathf.Max(0, ci - reach); i <= Mathf.Min(side - 1, ci + reach); i++)
                {
                    float dx = (cornerX + i) * cell - splash.center.x;
                    float dz = (cornerZ + j) * cell - splash.center.y;
                    float t = Mathf.Sqrt(dx * dx + dz * dz) / splash.radius;
                    if (t > 1.4f) continue;
                    float ring = Mathf.Exp(-(t - 0.75f) * (t - 0.75f) * 9f) - 0.35f * Mathf.Exp(-t * t * 6f);
                    int index = j * side + i;
                    pace[index] += ring * splash.force;
                    foam[index] = Mathf.Min(1.25f, foam[index] + Mathf.Abs(ring) * splash.foam);
                    churn[index] = Mathf.Max(churn[index], 1f - t * 0.6f);
                }
            }
        }

        void Flow(float dt)
        {
            float spread = waveSpeed * waveSpeed / (cell * cell) * dt;
            float keep = Mathf.Exp(-calm * dt);
            float foamKeep = Mathf.Exp(-0.85f * dt);
            float churnKeep = Mathf.Exp(-0.3f * dt);
            for (int j = 1; j < side - 1; j++)
            {
                int row = j * side;
                for (int i = 1; i < side - 1; i++)
                {
                    int index = row + i;
                    float here = height[index];
                    float pull = height[index - 1] + height[index + 1] + height[index - side] + height[index + side] - 4f * here;
                    pace[index] = (pace[index] + pull * spread - here * pullBack * dt) * keep;
                }
            }
            for (int index = 0; index < height.Length; index++)
            {
                float next = height[index] + pace[index] * dt;
                height[index] = Mathf.Clamp(next, -1.1f, highest);
                if (next > highest) pace[index] = Mathf.Min(0f, pace[index]);
                foam[index] = foam[index] * foamKeep + Mathf.Clamp01(next - 1f) * dt * 2.2f;
                churn[index] = Mathf.Max(churn[index] * churnKeep, next > 0.75f ? Mathf.Min(0.8f, next * 0.9f - 0.25f) : 0f);
            }
            for (int k = 0; k < side; k++)
            {
                Damp(k);
                Damp((side - 1) * side + k);
                Damp(k * side);
                Damp(k * side + side - 1);
            }
        }

        void Damp(int index)
        {
            height[index] = 0f;
            pace[index] = 0f;
        }

        void Compose(Hull hull)
        {
            float centerX = hull.whirlCenter.x;
            float centerZ = hull.whirlCenter.z;
            for (int j = 0; j < side; j++)
            {
                float edgeZ = Mathf.Min(j, side - 1 - j);
                for (int i = 0; i < side; i++)
                {
                    int index = j * side + i;
                    float x = (cornerX + i) * cell;
                    float z = (cornerZ + j) * cell;
                    float value = height[index];
                    float away = Vector2.Distance(new Vector2(x, z), new Vector2(hull.position.x, hull.position.z));
                    float near = Mathf.Clamp01(1.25f - away / 17f);
                    if (hull.swell > 0f && near > 0f) value += hull.swell * near * (0.62f * Mathf.Sin(x * 0.42f + z * 0.23f - clock * 2.1f) + 0.4f * Mathf.Sin(x * -0.31f + z * 0.55f - clock * 2.7f));
                    if (hull.whirl > 0.01f)
                    {
                        float dx = x - centerX;
                        float dz = z - centerZ;
                        float r = Mathf.Sqrt(dx * dx + dz * dz);
                        float angle = Mathf.Atan2(dz, dx);
                        float arm = Mathf.Cos(angle * 3f * hull.whirlSpin - clock * 3.4f - r * 0.5f);
                        float ridge = arm > 0f ? arm * arm * arm : 0f;
                        float band = Mathf.Clamp01((r - 4f) / 4f) * Mathf.Clamp01((25f - r) / 4f);
                        value = value * (1f - 0.75f * hull.whirl) + hull.whirl * band * (ridge * (0.5f + r * 0.02f) + 0.1f);
                        churn[index] = Mathf.Max(churn[index], hull.whirl * band * (0.62f + ridge * 0.5f));
                        foam[index] = Mathf.Max(foam[index], hull.whirl * band * (ridge * 1.25f - 0.12f));
                    }
                    float edge = Mathf.Clamp01(Mathf.Min(edgeZ, Mathf.Min(i, side - 1 - i)) / 5f);
                    float soilDepth = Mathf.Max(0f, churn[index] - soilShare) * 0.42f;
                    shown[index] = (Mathf.Max(value, -0.05f) + soilDepth) * edge * strength - sunk;
                }
            }
        }

        void Build(TerrainGenerator terrain)
        {
            for (int j = 0; j < side; j++)
            {
                for (int i = 0; i < side; i++)
                {
                    int index = j * side + i;
                    float x = (cornerX + i) * cell;
                    float z = (cornerZ + j) * cell;
                    float y = ground[index] + shown[index];
                    points[index] = new Vector3(x, y, z);
                    float left = i > 0 ? ground[index - 1] + shown[index - 1] : y;
                    float right = i < side - 1 ? ground[index + 1] + shown[index + 1] : y;
                    float down = j > 0 ? ground[index - side] + shown[index - side] : y;
                    float up = j < side - 1 ? ground[index + side] + shown[index + side] : y;
                    normals[index] = new Vector3(left - right, 2f * cell, down - up).normalized;
                    uvs[index] = terrain.WorldToGround01(points[index]);
                    stirs[index] = new Vector4(churn[index], foam[index], shown[index], 0f);
                }
            }
            indexCount = 0;
            for (int j = 0; j < side - 1; j++)
            {
                for (int i = 0; i < side - 1; i++)
                {
                    int a = j * side + i;
                    int b = a + 1;
                    int c = a + side;
                    int d = c + 1;
                    if (((i + cornerX + j + cornerZ) & 1) == 0)
                    {
                        Lay(a, c, b);
                        Lay(b, c, d);
                    }
                    else
                    {
                        Lay(a, c, d);
                        Lay(a, d, b);
                    }
                }
            }
            bool any = indexCount > 0;
            if (body.enabled != any) body.enabled = any;
            if (!any) return;
            if (!dressed) Dress(terrain);
            const MeshUpdateFlags quick = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices;
            mesh.Clear(true);
            mesh.SetVertices(points, 0, points.Length, quick);
            mesh.SetNormals(normals, 0, normals.Length, quick);
            mesh.SetUVs(0, uvs, 0, uvs.Length, quick);
            mesh.SetUVs(1, stirs, 0, stirs.Length, quick);
            mesh.SetIndices(indices, 0, indexCount, MeshTopology.Triangles, 0, false);
            mesh.bounds = new Bounds((points[0] + points[points.Length - 1]) * 0.5f, new Vector3(side * cell + 4f, 60f, side * cell + 4f));
        }

        void Dress(TerrainGenerator terrain)
        {
            dressed = true;
            water = new Material(source) { name = "MarDeTerra" };
            water.mainTexture = terrain.groundColorTexture;
            Swatch light = terrain.biome == Biome.Tundra ? Swatch.SnowShadow : terrain.biome == Biome.Desert ? Swatch.DesertSandDark : Swatch.Dirt;
            Swatch deep = terrain.biome == Biome.Tundra ? Swatch.TundraRock : terrain.biome == Biome.Desert ? Swatch.SandWet : Swatch.RootDark;
            water.SetColor(soilId, (Color)Palette.ColorOf(light) * 0.86f);
            water.SetColor(soilDeepId, (Color)Palette.ColorOf(deep) * 0.8f);
            body.sharedMaterial = water;
        }

        void Lay(int a, int b, int c)
        {
            if (Mathf.Max(shown[a], Mathf.Max(shown[b], shown[c])) <= 0f) return;
            indices[indexCount++] = a;
            indices[indexCount++] = b;
            indices[indexCount++] = c;
        }
    }
}
