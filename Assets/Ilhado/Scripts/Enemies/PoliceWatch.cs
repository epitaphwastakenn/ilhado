using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class PoliceWatch
    {
        public const float calmSeconds = 90f;
        const float fightSeconds = 45f;
        const float witnessRange = 40f;
        const float witnessNight = 18f;
        const float witnessFlash = 32f;
        const float joinRange = 45f;

        struct Fight
        {
            public ulong starter;
            public float last;
        }

        struct Wanted
        {
            public ulong clientId;
            public float lastSeen;
        }

        static readonly Dictionary<(ulong, ulong), Fight> fights = new Dictionary<(ulong, ulong), Fight>();
        static readonly List<Wanted> wanted = new List<Wanted>();

        public static int wantedCount => wanted.Count;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetSession()
        {
            fights.Clear();
            wanted.Clear();
        }

        public static bool IsWanted(ulong clientId)
        {
            for (int i = 0; i < wanted.Count; i++)
            {
                if (wanted[i].clientId == clientId) return true;
            }
            return false;
        }

        public static bool Spares(DamageInfo info, PlayerAgent victim)
        {
            if (victim == null || IsWanted(victim.OwnerClientId)) return false;
            Enemy officer = Enemy.FromAttacker(info);
            return officer != null && officer.isPolice;
        }

        public static void MarkSeen(ulong clientId)
        {
            for (int i = 0; i < wanted.Count; i++)
            {
                if (wanted[i].clientId != clientId) continue;
                wanted[i] = new Wanted { clientId = clientId, lastSeen = Time.time };
                return;
            }
        }

        public static void Tick()
        {
            for (int i = wanted.Count - 1; i >= 0; i--)
            {
                ulong clientId = wanted[i].clientId;
                PlayerAgent player = Game.FindPlayer(clientId);
                bool gone = player == null || !player.isAlive;
                if (!gone && Time.time - wanted[i].lastSeen < calmSeconds) continue;
                wanted.RemoveAt(i);
                if (!gone && Game.chat != null) Game.chat.ServerNotify(clientId, "A polícia desistiu de procurar você.", UiTheme.good);
            }
        }

        public static void ReportHurt(DamageInfo info, PlayerAgent victim, Component target)
        {
            if (!info.fromPlayer) return;
            PlayerAgent attacker = Game.FindPlayer(info.attackerClientId);
            if (attacker == null) return;
            if (victim != null)
            {
                if (victim == attacker || !Aggressor(attacker.OwnerClientId, victim.OwnerClientId) || IsWanted(victim.OwnerClientId)) return;
                Enemy witness = FindWitness(attacker, victim.transform.position);
                if (witness != null) Accuse(attacker, victim.transform.position, witness);
                return;
            }
            Enemy officer = target as Enemy;
            if (officer != null && officer.isPolice) Accuse(attacker, officer.transform.position, officer);
        }

        static bool Aggressor(ulong attacker, ulong victim)
        {
            (ulong, ulong) key = attacker < victim ? (attacker, victim) : (victim, attacker);
            float now = Time.time;
            if (!fights.TryGetValue(key, out Fight fight) || now - fight.last > fightSeconds) fight = new Fight { starter = attacker };
            fight.last = now;
            fights[key] = fight;
            return fight.starter == attacker;
        }

        static Enemy FindWitness(PlayerAgent attacker, Vector3 victimPosition)
        {
            if (Game.enemies == null) return null;
            PlayerTrace trace = Game.enemies.TraceOf(attacker);
            bool night = Game.world != null && Game.world.isNight;
            float range = !night ? witnessRange : trace != null && (trace.flashed || trace.lit) ? witnessFlash : witnessNight;
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = 0; i < all.Count; i++)
            {
                Enemy officer = all[i];
                if (officer == null || !officer.isPolice || !officer.isAlive) continue;
                if (officer.Witnesses(attacker.transform.position, range) || officer.Witnesses(victimPosition, range)) return officer;
            }
            return null;
        }

        static void Accuse(PlayerAgent attacker, Vector3 place, Enemy witness)
        {
            ulong clientId = attacker.OwnerClientId;
            if (IsWanted(clientId))
            {
                MarkSeen(clientId);
                return;
            }
            wanted.Add(new Wanted { clientId = clientId, lastSeen = Time.time });
            if (Game.chat != null) Game.chat.ServerNotify(clientId, "A polícia viu isso e está atrás de você!", UiTheme.bad);
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = 0; i < all.Count; i++)
            {
                Enemy officer = all[i];
                if (officer == null || !officer.isPolice || !officer.isAlive) continue;
                if ((officer.transform.position - witness.transform.position).sqrMagnitude > joinRange * joinRange) continue;
                officer.Investigate(officer == witness ? attacker.transform.position : place, true);
            }
        }
    }
}
