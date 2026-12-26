using UnityEngine;

namespace Ilhado
{
    public sealed class DoorPass
    {
        public const float openerSeconds = 3f;
        public const float askWindow = 1.5f;
        const float clearMargin = 0.06f;

        static readonly Collider[] touching = new Collider[16];

        Collider[] leaves;
        CharacterController walker;
        float until;

        public bool isActive { get; private set; }

        public void Begin(Collider[] doorLeaves, float seconds)
        {
            if (doorLeaves == null || doorLeaves.Length == 0 || Game.localPlayer == null || Game.localPlayer.motor == null) return;
            if (isActive && leaves != doorLeaves) End();
            leaves = doorLeaves;
            until = Time.time + seconds;
            isActive = true;
            Apply();
        }

        public void Tick(bool moving)
        {
            if (!isActive) return;
            if (!moving && Time.time >= until && !Overlaps()) End();
            else Apply();
        }

        public void End()
        {
            if (!isActive) return;
            isActive = false;
            Ignore(false);
            walker = null;
        }

        void Apply()
        {
            CharacterController current = Game.localPlayer != null && Game.localPlayer.motor != null ? Game.localPlayer.motor.frame : null;
            if (current != walker)
            {
                Ignore(false);
                walker = current;
            }
            Ignore(true);
        }

        void Ignore(bool ignored)
        {
            if (walker == null || !walker.enabled || !walker.gameObject.activeInHierarchy) return;
            for (int i = 0; i < leaves.Length; i++)
            {
                Collider leaf = leaves[i];
                if (leaf != null && leaf.enabled && leaf.gameObject.activeInHierarchy) Physics.IgnoreCollision(walker, leaf, ignored);
            }
        }

        bool Overlaps()
        {
            if (walker == null) return false;
            for (int i = 0; i < leaves.Length; i++)
            {
                var box = leaves[i] as BoxCollider;
                if (box == null) continue;
                Transform at = box.transform;
                int count = Physics.OverlapBoxNonAlloc(at.TransformPoint(box.center), box.size * 0.5f + Vector3.one * clearMargin, touching, at.rotation, Layers.playerMask, QueryTriggerInteraction.Ignore);
                for (int k = 0; k < count; k++)
                {
                    if (touching[k] == walker) return true;
                }
            }
            return false;
        }
    }
}
