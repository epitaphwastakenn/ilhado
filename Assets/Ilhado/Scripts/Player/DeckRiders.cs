using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class DeckRiders
    {
        struct Seat
        {
            public Transform frame;
            public Vector3 goal;
            public Vector3 local;
            public float heard;
            public Vector3 shift;
        }

        const float memory = 0.45f;
        const float farthest = 7f;

        static readonly Dictionary<ulong, Seat> seats = new Dictionary<ulong, Seat>();

        public static void Note(ulong clientId, Transform frame, Vector3 local)
        {
            seats.TryGetValue(clientId, out Seat seat);
            if (seat.frame != frame || Time.time - seat.heard > memory) seat.local = local;
            seat.frame = frame;
            seat.goal = local;
            seat.heard = Time.time;
            seats[clientId] = seat;
        }

        public static Vector3 Shift(PlayerAgent rider, float dt)
        {
            if (seats.Count == 0 || !seats.TryGetValue(rider.OwnerClientId, out Seat seat)) return Vector3.zero;
            bool fresh = seat.frame != null && Time.time - seat.heard < memory && rider.isAlive;
            if (fresh)
            {
                seat.local = Vector3.Lerp(seat.local, seat.goal, 1f - Mathf.Exp(-13f * dt));
                seat.shift = Vector3.ClampMagnitude(seat.frame.TransformPoint(seat.local) - rider.transform.position, farthest);
            }
            else seat.shift = Vector3.MoveTowards(seat.shift, Vector3.zero, dt * 9f);
            if (!fresh && seat.shift.sqrMagnitude < 0.0001f)
            {
                seats.Remove(rider.OwnerClientId);
                return Vector3.zero;
            }
            seats[rider.OwnerClientId] = seat;
            return seat.shift;
        }

        public static bool On(ulong clientId, Transform root, out Vector3 local)
        {
            bool found = seats.TryGetValue(clientId, out Seat seat) && seat.frame == root && Time.time - seat.heard < 0.7f;
            local = seat.goal;
            return found;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            seats.Clear();
        }
    }
}
