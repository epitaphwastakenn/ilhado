using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class BannerCloth : MonoBehaviour
    {
        const int rows = 9;
        const int columns = 5;
        const int phases = 3;
        const float reach = 90f;

        sealed class Weave
        {
            public Mesh mesh;
            public Vector3[] rest;
            public Vector3[] shown;
            public float phase;
            public float height;
            public float width;
            public bool flag;
            public int frame;
        }

        static readonly Dictionary<string, Weave> weaves = new Dictionary<string, Weave>();

        Weave weave;
        Renderer cloth;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => weaves.Clear();

        public static BannerCloth Hang(Transform parent, Vector3 position, float yaw, string kind, Vector3 size, Material material)
        {
            bool flag = size.y <= 0.2f;
            float width = size.x > 0.2f ? size.x : flag ? 2.4f : 1.3f;
            float height = flag ? width * 0.52f : size.y;
            var host = new GameObject("Estandarte") { layer = Layers.world };
            host.transform.SetParent(parent, false);
            host.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            var banner = host.AddComponent<BannerCloth>();
            int phase = Mathf.Abs(Mathf.RoundToInt(position.x * 3.1f + position.z * 7.7f)) % phases;
            banner.weave = WeaveFor(kind, width, height, phase, flag);
            host.AddComponent<MeshFilter>().sharedMesh = banner.weave.mesh;
            var shown = host.AddComponent<MeshRenderer>();
            shown.sharedMaterial = material;
            shown.shadowCastingMode = ShadowCastingMode.TwoSided;
            banner.cloth = shown;
            banner.enabled = SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
            return banner;
        }

        static Weave WeaveFor(string kind, float width, float height, int phase, bool flag)
        {
            string key = (flag ? "flamula|" : string.Empty) + kind + "|" + width.ToString("0.0") + "|" + height.ToString("0.0") + "|" + phase;
            if (weaves.TryGetValue(key, out Weave found) && found.mesh != null) return found;
            Swatch main = kind == "azul" ? Swatch.CastleRoof : kind == "ouro" ? Swatch.AgedGold : kind == "violeta" ? Swatch.GeodePurple : Swatch.CastleBanner;
            Swatch dark = kind == "azul" ? Swatch.CastleRoofDark : kind == "ouro" ? Swatch.AgedGoldDark : kind == "violeta" ? Swatch.CastleRoofDark : Swatch.CastleBannerDark;
            Swatch trim = kind == "ouro" ? Swatch.CastleBanner : Swatch.AgedGold;
            var kit = new MeshKit();
            for (int side = 0; side < 2; side++)
            {
                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < columns; c++)
                    {
                        Vector3 a = Point(c, r, width, height, flag), b = Point(c + 1, r, width, height, flag), d = Point(c, r + 1, width, height, flag), e = Point(c + 1, r + 1, width, height, flag);
                        bool rim = flag ? c == 0 || c == columns - 1 : c == 0 || c == columns - 1;
                        Swatch tone = rim ? dark : r == 1 || r == (flag ? 7 : 6) ? trim : r >= 3 && r <= 4 && c == 2 ? trim : main;
                        kit.QuadFacing(a, b, e, d, side == 0 ? Vector3.forward : Vector3.back, tone);
                    }
                }
            }
            Mesh mesh = kit.ToMesh("Estandarte");
            mesh.MarkDynamic();
            mesh.bounds = new Bounds(new Vector3(flag ? width * 0.5f : 0f, -height * 0.5f, 0f), new Vector3(width + 0.6f, height + 0.6f, 1.8f));
            var woven = new Weave { mesh = mesh, rest = mesh.vertices, shown = mesh.vertices, phase = phase * 2.1f, height = height, width = width, flag = flag };
            weaves[key] = woven;
            return woven;
        }

        static Vector3 Point(int column, int row, float width, float height, bool flag)
        {
            float u = column / (float)columns;
            float v = row / (float)rows;
            if (flag) return new Vector3(0.05f + u * width, -v * height * (1f - u * 0.22f) - u * height * 0.11f, 0f);
            float tail = v > 0.86f ? Mathf.Abs(u * 2f - 1f) * height * 0.09f : 0f;
            return new Vector3((u - 0.5f) * width, -v * height - (row == rows ? height * 0.05f - tail : 0f), 0f);
        }

        void Update()
        {
            if (weave == null || weave.frame == Time.frameCount || !cloth.isVisible) return;
            Transform eye = Game.localPlayer != null ? Game.localPlayer.transform : null;
            if (eye == null || (eye.position - transform.position).sqrMagnitude > reach * reach) return;
            weave.frame = Time.frameCount;
            float time = Time.time * 1.35f + weave.phase;
            Vector3[] rest = weave.rest;
            for (int i = 0; i < rest.Length; i++)
            {
                Vector3 point = rest[i];
                if (weave.flag)
                {
                    float far = Mathf.Clamp01(point.x / weave.width);
                    float wave = Mathf.Sin(time * 2.4f - point.x * 2.7f + point.y * 0.7f) * 0.2f + Mathf.Sin(time * 1.3f - point.x * 1.4f) * 0.12f;
                    weave.shown[i] = new Vector3(point.x * (1f - 0.05f * far), point.y - far * far * (0.16f + 0.07f * Mathf.Sin(time * 0.9f)) * weave.height + wave * far * 0.22f, wave * far * weave.width * 0.42f);
                    continue;
                }
                float loose = Mathf.Clamp01(-point.y / weave.height);
                float swing = 0.1f + Mathf.Sin(time + point.x * 1.6f + loose * 2.6f) * 0.12f + Mathf.Sin(time * 0.43f + loose * 1.2f) * 0.08f;
                weave.shown[i] = new Vector3(point.x + Mathf.Sin(time * 0.6f) * 0.05f * loose, point.y + swing * swing * 0.12f, swing * loose * (0.5f + weave.height * 0.16f));
            }
            weave.mesh.SetVertices(weave.shown);
        }
    }
}
