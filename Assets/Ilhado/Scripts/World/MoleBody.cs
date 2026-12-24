using UnityEngine;

namespace Ilhado
{
    public class MoleBody : MonoBehaviour, IDamageable
    {
        public int seed;
        public ulong caller;
        public Transform head;
        public Transform middle;
        public Vector3 velocity;
        public bool exposed;

        public bool isAlive
        {
            get
            {
                MoleSystem system = MoleSystem.instance;
                if (system == null || !exposed) return false;
                return !system.IsServer || system.HullOf(seed) > 0f;
            }
        }

        public Vector3 center => middle != null ? middle.position : transform.position;

        public void ApplyDamage(DamageInfo info)
        {
            MoleSystem system = MoleSystem.instance;
            if (system == null) return;
            bool front = head != null && (info.point - head.position).sqrMagnitude < 4f * transform.localScale.x * transform.localScale.x;
            system.ServerHurt(seed, info, front);
        }
    }
}
