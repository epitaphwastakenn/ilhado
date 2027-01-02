using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public class FarmGlow : MonoBehaviour
    {
        public Light lamp;
        public float intensity = 2.6f;
        public float range = 8f;

        LampShade shade;
        StructurePiece piece;
        float seed;

        void Awake()
        {
            piece = GetComponent<StructurePiece>();
            if (lamp == null || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                if (lamp != null) lamp.enabled = false;
                enabled = false;
                return;
            }
            shade = LampShade.Of(lamp, transform);
            seed = Random.Range(0f, 90f);
        }

        void Update()
        {
            bool alive = piece == null || piece.isAlive;
            if (lamp.enabled != alive) lamp.enabled = alive;
            if (!alive) return;
            float glow = 0.82f + Mathf.PerlinNoise(Time.time * 2.4f, seed) * 0.28f + Mathf.PerlinNoise(Time.time * 7f, seed + 17f) * 0.1f;
            shade.Shine(intensity * glow, range);
        }
    }
}
