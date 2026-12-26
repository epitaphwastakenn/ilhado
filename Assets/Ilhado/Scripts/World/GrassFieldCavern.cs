using UnityEngine;

namespace Ilhado
{
    public partial class GrassField
    {
        static readonly Vector4 lakeGlow = new Vector4(0.16f, 0.72f, 0.92f, 0.62f);
        static readonly Vector4 fungusGlow = new Vector4(0.2f, 0.95f, 0.6f, 0.72f);
        static readonly Vector4 geodeGlow = new Vector4(0.72f, 0.3f, 0.92f, 0.7f);

        void Breathe(ref Vector2 way, ref float power)
        {
            float t = Time.time;
            float turn = Mathf.Sin(t * 0.031f) * 2.4f;
            way = new Vector2(Mathf.Cos(turn), Mathf.Sin(turn));
            power = 0.24f + 0.1f * Mathf.Sin(t * 0.21f);
            windClock -= Time.deltaTime * 0.45f;
        }

        static Vector4 GlowOf(TerrainGenerator terrain, float x, float z)
        {
            TerrainShape shape = terrain.shape;
            float nadir = shape.NadirAt(x, z);
            Vector4 glow = Vector4.Lerp(lakeGlow, fungusGlow, shape.FungusAt(x, z));
            glow = Vector4.Lerp(glow, geodeGlow, shape.GeodeAt(x, z));
            glow.w *= 1f - Mathf.SmoothStep(0f, 1f, nadir * 1.5f);
            return glow;
        }
    }
}
