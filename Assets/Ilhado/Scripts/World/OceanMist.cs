using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class OceanMist : MonoBehaviour
    {
        const int columns = 120;
        const int rows = 6;
        const float seen = 1130f;
        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");

        Material skin;
        Mesh mesh;
        MeshRenderer look;

        public static void Raise(Transform parent, float sea, int seed)
        {
            DayNightCycle cycle = Game.dayNight;
            if (cycle == null || cycle.hazeMaterials.Length == 0 || cycle.hazeMaterials[0] == null) return;
            var holder = new GameObject("NevoaDaBorda") { layer = Layers.world };
            holder.transform.SetParent(parent, false);
            OceanMist mist = holder.AddComponent<OceanMist>();
            mist.skin = new Material(cycle.hazeMaterials[0]) { name = "NevoaDaBorda" };
            mist.mesh = Bank(sea, seed);
            holder.AddComponent<MeshFilter>().sharedMesh = mist.mesh;
            mist.look = holder.AddComponent<MeshRenderer>();
            mist.look.sharedMaterial = mist.skin;
            mist.look.shadowCastingMode = ShadowCastingMode.Off;
            mist.look.receiveShadows = false;
            mist.look.enabled = false;
        }

        static Mesh Bank(float sea, int seed)
        {
            var noise = new WorldNoise(WorldNoise.Combine(seed, 70950));
            int width = columns + 1;
            var points = new Vector3[width * (rows + 1) * 3];
            var colors = new Color[points.Length];
            var uvs = new Vector2[points.Length];
            var indices = new int[columns * rows * 18];
            int k = 0;
            for (int layer = 0; layer < 3; layer++)
            {
                float away = OceanShape.reach + 190f - layer * 55f;
                int first = layer * width * (rows + 1);
                for (int row = 0; row <= rows; row++)
                {
                    float lift = row / (float)rows;
                    for (int column = 0; column <= columns; column++)
                    {
                        float angle = (column % columns) * Mathf.PI * 2f / columns;
                        float cos = Mathf.Cos(angle);
                        float sin = Mathf.Sin(angle);
                        float crest = (150f - layer * 42f) * (0.55f + 0.9f * noise.Sample01(cos * 6f + layer * 9f + 40f, sin * 6f + 40f));
                        int index = first + row * width + column;
                        points[index] = new Vector3(cos * away, sea - 2f + crest * lift, sin * away);
                        colors[index] = new Color(1f, 1f, 1f, Mathf.Pow(1f - lift, 1.3f) * (layer == 0 ? 0.95f : 0.55f));
                        uvs[index] = new Vector2(0.5f, 0.5f);
                        if (row == rows || column == columns) continue;
                        indices[k++] = index;
                        indices[k++] = index + 1;
                        indices[k++] = index + width;
                        indices[k++] = index + 1;
                        indices[k++] = index + width + 1;
                        indices[k++] = index + width;
                    }
                }
            }
            var mesh = new Mesh { name = "NevoaDaBorda" };
            mesh.SetVertices(points);
            mesh.SetColors(colors);
            mesh.SetUVs(0, uvs);
            mesh.SetIndices(indices, MeshTopology.Triangles, 0, true);
            mesh.RecalculateNormals();
            return mesh;
        }

        void LateUpdate()
        {
            Camera view = Game.localPlayer != null && Game.localPlayer.cameraRig != null ? Game.localPlayer.cameraRig.worldCamera : null;
            if (view == null) return;
            Vector3 eye = view.transform.position;
            float share = TerrainShape.SmoothStep01((new Vector2(eye.x, eye.z).magnitude - seen) / 220f);
            look.enabled = share > 0.01f && eye.y > WaterSurface.level - 0.5f;
            if (!look.enabled) return;
            Color tone = RenderSettings.fogColor;
            tone.a = share;
            skin.SetColor(baseColorId, tone);
        }

        void OnDestroy()
        {
            if (skin != null) Destroy(skin);
            if (mesh != null) Destroy(mesh);
        }
    }
}
