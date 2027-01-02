using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class FamilyWatch
    {
        public sealed class Body
        {
            public Vector3 position;
            public float until;
            public bool found;
        }

        const float warnPatience = 4.5f;
        const float greetPause = 2.4f;

        sealed class Guest
        {
            public float greetedAt = -100f;
            public float warnedAt = -100f;
            public float trespass;
            public float seenInside = -100f;
        }

        static readonly List<Body> bodies = new List<Body>();
        static readonly Dictionary<ulong, Guest> guests = new Dictionary<ulong, Guest>();
        static float shoutedAt = -100f;
        static Vector3 shoutedFrom;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            bodies.Clear();
            guests.Clear();
            shoutedAt = -100f;
        }

        static Guest GuestOf(PlayerAgent player)
        {
            if (!guests.TryGetValue(player.OwnerClientId, out Guest guest)) guests[player.OwnerClientId] = guest = new Guest();
            if (guest.greetedAt > Time.time || guest.warnedAt > Time.time || guest.seenInside > Time.time) guests[player.OwnerClientId] = guest = new Guest();
            return guest;
        }

        public static void Leave(Vector3 position, float seconds) => bodies.Add(new Body { position = position, until = Time.time + seconds });

        public static Body Discover(Enemy finder, float range)
        {
            for (int i = bodies.Count - 1; i >= 0; i--)
            {
                Body body = bodies[i];
                if (Time.time > body.until || body.until > Time.time + 600f)
                {
                    bodies.RemoveAt(i);
                    continue;
                }
                if (body.found || (body.position - finder.transform.position).sqrMagnitude > range * range || !finder.Witnesses(body.position, range)) continue;
                body.found = true;
                return body;
            }
            return null;
        }

        public static bool TryShout(Vector3 origin)
        {
            if (Time.time >= shoutedAt && Time.time - shoutedAt < 5f && (origin - shoutedFrom).sqrMagnitude < 30f * 30f) return false;
            shoutedAt = Time.time;
            shoutedFrom = origin;
            return true;
        }

        public static bool TryGreet(PlayerAgent player)
        {
            Guest guest = GuestOf(player);
            if (Time.time - guest.greetedAt < greetPause) return false;
            guest.greetedAt = Time.time;
            return true;
        }

        public static bool NearForbidden(PlayerAgent player)
        {
            Vector3 place = player.transform.position;
            if (PieceHooks.Inside(MafiaRules.forbiddenHook, place)) return true;
            Vector3 ahead = Quaternion.Euler(0f, player.motor != null ? player.motor.yaw : player.transform.eulerAngles.y, 0f) * Vector3.forward;
            return PieceHooks.Inside(MafiaRules.forbiddenHook, place + ahead * 1.8f);
        }

        public static bool TryWarn(PlayerAgent player)
        {
            Guest guest = GuestOf(player);
            if (Time.time - guest.warnedAt < 9f) return false;
            guest.warnedAt = Time.time;
            guest.trespass = 0f;
            return true;
        }

        public static bool Trespasses(PlayerAgent player)
        {
            Guest guest = GuestOf(player);
            float gap = Time.time - guest.seenInside;
            guest.seenInside = Time.time;
            guest.trespass = gap > 2f ? 0f : guest.trespass + gap;
            return guest.trespass > warnPatience;
        }
    }
}
