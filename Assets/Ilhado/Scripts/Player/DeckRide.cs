using UnityEngine;

namespace Ilhado
{
    public sealed class DeckRide
    {
        const float probeRise = 0.7f;
        const float probeDrop = 0.5f;
        const float airReach = 4.5f;
        const float flatEnough = 0.5f;
        const float longestJump = 16f;

        static readonly RaycastHit[] hits = new RaycastHit[24];

        Transform part;
        Vector3 local;
        Vector3 held;
        Quaternion turn;
        int frame = -10;

        public bool riding => part != null && Time.frameCount - frame <= 2;
        public Transform surface => riding ? part : null;

        public void Follow(Transform root, float range, float depth = probeDrop)
        {
            PlayerAgent player = Game.localPlayer;
            PlayerMotor motor = player != null && player.isAlive ? player.motor : null;
            if (motor == null || !motor.canRideDeck || (player.transform.position - root.position).sqrMagnitude > range * range)
            {
                Release(motor);
                return;
            }
            Physics.SyncTransforms();
            Transform feet = player.transform;
            if (riding)
            {
                Vector3 shift = part.TransformPoint(local) - held;
                Quaternion change = part.rotation * Quaternion.Inverse(turn);
                float spin = Mathf.DeltaAngle(0f, 2f * Mathf.Atan2(change.y, change.w) * Mathf.Rad2Deg);
                if (shift.sqrMagnitude < longestJump * longestJump) motor.Carry(shift, Mathf.Abs(spin) < 40f ? spin : 0f);
            }
            Transform found = Probe(root, feet.position, riding && !motor.isGrounded ? Mathf.Max(airReach, depth) : depth);
            if (found == null)
            {
                Release(motor);
                return;
            }
            part = found;
            local = part.InverseTransformPoint(feet.position);
            held = feet.position;
            turn = part.rotation;
            frame = Time.frameCount;
            motor.HoldDeck();
        }

        public void Release(PlayerMotor motor)
        {
            if (part == null) return;
            if (motor != null && Time.frameCount - frame <= 2) motor.LeaveDeck();
            part = null;
            frame = -10;
        }

        public static Transform Probe(Transform root, Vector3 feet, float drop)
        {
            int count = Physics.RaycastNonAlloc(feet + Vector3.up * probeRise, Vector3.down, hits, probeRise + drop, Layers.vehicleHullMask, QueryTriggerInteraction.Ignore);
            Transform best = null;
            float nearest = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = hits[i];
                if (hit.distance >= nearest || hit.normal.y < flatEnough || !hit.collider.transform.IsChildOf(root)) continue;
                nearest = hit.distance;
                best = hit.collider.transform;
            }
            return best;
        }
    }
}
