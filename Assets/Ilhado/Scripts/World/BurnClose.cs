using UnityEngine;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class BurnClose : MonoBehaviour
    {
        public ParticleSystem licks;
        public ParticleSystem sparks;
        public Light glow;
        public float glowPower = 1.1f;
    }
}
