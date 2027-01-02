using UnityEngine;

namespace Ilhado
{
    public partial class AnimalBehaviour
    {
        PlayerAgent guide;

        public PlayerAgent leadBy => guide;

        public bool ServerTame(PlayerAgent owner)
        {
            if (!IsServer || !isAlive || kind == null || !kind.farmed && !kind.rides) return false;
            ServerMark(tamedTrait, true);
            ServerJoin(new AnimalHerd(transform.position));
            ServerStay(AnimalState.Idle, 2f);
            return true;
        }

        public bool ServerLead(PlayerAgent leader)
        {
            if (!IsServer || !isAlive) return false;
            guide = leader;
            if (leader == null && herd != null) herd.Settle(transform.position);
            ServerStay(leader != null ? AnimalState.Led : AnimalState.Idle, 1f);
            return true;
        }

        public bool ServerMount(PlayerAgent rider) => false;

        bool TendServer(float dt, Vector3 position, ref Vector3 desired)
        {
            if (guide == null) return false;
            if (!guide.IsSpawned || !guide.isAlive)
            {
                ServerLead(null);
                return false;
            }
            Enter(AnimalState.Led);
            Vector3 offset = Flat(guide.transform.position - position);
            float distance = offset.magnitude;
            enemy.Face(offset);
            if (distance > 2.4f) desired = Go(position, guide.transform.position, Mathf.Lerp(kind.walk, kind.run * 0.8f, Mathf.InverseLerp(2.4f, 7f, distance)), dt);
            return true;
        }

        void TendSpawned() { }

        void TendDespawned() => guide = null;

        void TendLook(float dt) { }
    }
}
