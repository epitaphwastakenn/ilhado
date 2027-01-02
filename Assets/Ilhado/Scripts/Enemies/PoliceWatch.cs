using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class PoliceWatch
    {
        public const float calmSeconds = 90f;
        const string seenText = "A polícia viu isso e está atrás de você!";
        const float fightSeconds = 45f;
        const float witnessRange = 40f;
        const float witnessNight = 18f;
        const float witnessFlash = 32f;
        const float joinRange = 45f;
        const float theftRange = 16f;
        const float slyRange = 6f;
        const float proneRange = 3.5f;
        const float aimWidth = 0.75f;
        const float warnPause = 40f;
        public const int maxWatchers = 2;

        struct Fight
        {
            public ulong starter;
            public float last;
        }

        struct Wanted
        {
            public ulong clientId;
            public float lastSeen;
            public bool bySuit;
        }

        static readonly Dictionary<(ulong, ulong), Fight> fights = new Dictionary<(ulong, ulong), Fight>();
        static readonly List<Wanted> wanted = new List<Wanted>();
        static readonly HashSet<ulong> briefed = new HashSet<ulong>();
        static readonly Dictionary<ulong, float> warned = new Dictionary<ulong, float>();
        static float briefTimer;

        public static int wantedCount => wanted.Count;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetSession()
        {
            fights.Clear();
            wanted.Clear();
            briefed.Clear();
            warned.Clear();
            briefTimer = 0f;
            PolicePatrol.Forget();
            FamilyHunt.ResetSession();
            FamilyJobs.ResetSession();
            Reputation.ResetSession();
        }

        public static bool IsWanted(ulong clientId)
        {
            for (int i = 0; i < wanted.Count; i++)
            {
                if (wanted[i].clientId == clientId) return true;
            }
            return false;
        }

        public static float Unseen(ulong clientId)
        {
            for (int i = 0; i < wanted.Count; i++) if (wanted[i].clientId == clientId) return Time.time - wanted[i].lastSeen;
            return 0f;
        }

        public static void Recognize(PlayerAgent player, Enemy officer, string text) => Accuse(player, player.transform.position, officer, text, true);

        public static bool Knows(Enemy officer, PlayerAgent player)
        {
            for (int i = 0; i < wanted.Count; i++)
            {
                if (wanted[i].clientId != player.OwnerClientId) continue;
                return !wanted[i].bySuit || FamilyHunt.Marked(player) || officer.target == player || player.family.squad.Contains(officer);
            }
            return false;
        }

        public static void Forgive(ulong clientId) => wanted.RemoveAll(one => one.clientId == clientId);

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
                wanted[i] = new Wanted { clientId = clientId, lastSeen = Time.time, bySuit = wanted[i].bySuit };
                return;
            }
        }

        public static void Tick()
        {
            TickBriefing();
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
            if (victim == null) MafiaRules.ReportHurt(attacker, target);
            if (victim != null)
            {
                if (victim == attacker || !Aggressor(attacker.OwnerClientId, victim.OwnerClientId) || IsWanted(victim.OwnerClientId)) return;
                Enemy witness = FindWitness(attacker, victim.transform.position);
                if (witness != null) Accuse(attacker, victim.transform.position, witness, seenText);
                return;
            }
            Enemy officer = target as Enemy;
            if (officer != null && officer.isPolice) Accuse(attacker, officer.transform.position, officer, seenText);
        }

        public static bool IsArmed(PlayerAgent player)
        {
            if (player == null || player.inventory == null) return false;
            ItemDefinition item = player.inventory.heldItem;
            if (item == null) return false;
            if (player.seat != null && player.seat.isSeated) return player.seat.canShoot && item.weapon != null && item.weapon.isGun;
            if (item.weapon != null && item.weapon.weaponClass != WeaponClass.Tool) return true;
            return item.category == ItemCategory.Weapon || item.category == ItemCategory.Melee || item.category == ItemCategory.Explosive;
        }

        public static bool IsAimingAt(PlayerAgent player, Enemy officer)
        {
            if (player.motor == null || (player.motor.moveFlags.Value & PlayerMotor.flagAiming) == 0) return false;
            Ray ray = player.AimRay();
            Vector3 low = officer.transform.position + Vector3.up * 0.3f;
            Vector3 high = officer.transform.position + Vector3.up * Mathf.Max(0.5f, officer.height);
            Vector3 middle = (low + high) * 0.5f;
            float ahead = Vector3.Dot(middle - ray.origin, ray.direction);
            if (ahead < 0.2f) return false;
            Vector3 point = ray.origin + ray.direction * ahead;
            Vector3 body = new Vector3(middle.x, Mathf.Clamp(point.y, low.y, high.y), middle.z);
            return (point - body).sqrMagnitude <= aimWidth * aimWidth;
        }

        public static bool SeesAim(PlayerAgent player, Enemy officer)
        {
            float range = SightOf(player);
            if (officer.Witnesses(player.transform.position, range)) return true;
            if (Physics.Linecast(player.eyePosition, officer.center, Layers.worldMask | Layers.structureMask | Layers.defaultMask, QueryTriggerInteraction.Ignore)) return false;
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = 0; i < all.Count; i++)
            {
                Enemy other = all[i];
                if (other != null && other != officer && other.isPolice && other.isAlive && other.Witnesses(player.transform.position, range)) return true;
            }
            return false;
        }

        public static void ReportAim(PlayerAgent player, Enemy officer) => Accuse(player, officer.transform.position, officer, "Você apontou a arma para a polícia. Eles vão atirar!");

        public static int WatchersOf(PlayerAgent player)
        {
            int count = 0;
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = 0; i < all.Count; i++)
            {
                if (all[i] != null && all[i].isAlive && all[i].watchedPlayer == player) count++;
            }
            return count;
        }

        public static void WarnWatched(PlayerAgent player)
        {
            ulong clientId = player.OwnerClientId;
            if (warned.TryGetValue(clientId, out float last) && Time.time - last < warnPause) return;
            warned[clientId] = Time.time;
            if (Game.chat != null) Game.chat.ServerNotify(clientId, "A polícia está de olho em você. Guarde a arma.", UiTheme.accent);
        }

        public static void ReportTheft(PlayerAgent thief, Vector3 place)
        {
            if (!Game.isServer || thief == null || Game.enemies == null) return;
            MafiaRules.ReportTheft(thief, place);
            PolicePatrol station = PolicePatrol.StationAt(place);
            if (station == null) return;
            PlayerTrace trace = Game.enemies.TraceOf(thief);
            bool prone = trace != null && trace.prone;
            bool sly = prone || trace != null && trace.crouched;
            Vector3 position = thief.transform.position;
            Enemy witness = null;
            float nearest = float.MaxValue;
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = 0; i < all.Count; i++)
            {
                Enemy officer = all[i];
                if (officer == null || !officer.isPolice || !officer.isAlive) continue;
                bool notices = sly ? officer.Catches(thief, prone ? proneRange : slyRange) : station.Covers(officer.transform.position, 1.5f) || officer.Witnesses(position, theftRange);
                float distance = (officer.transform.position - position).sqrMagnitude;
                if (!notices || distance >= nearest) continue;
                nearest = distance;
                witness = officer;
            }
            if (witness != null) Accuse(thief, position, witness, "A polícia percebeu o roubo e está atrás de você!");
        }

        static void TickBriefing()
        {
            briefTimer -= Time.deltaTime;
            if (briefTimer > 0f) return;
            briefTimer = 1f;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player != null && player.IsSpawned) player.RefreshBountyRest();
                if (player == null || !player.IsSpawned || !player.isAlive || briefed.Contains(player.OwnerClientId) || PolicePatrol.StationAt(player.transform.position) == null) continue;
                briefed.Add(player.OwnerClientId);
                if (Game.chat != null) Game.chat.ServerNotify(player.OwnerClientId, "Delegacia: pegar coisas em pé chama a polícia. Agachado, só se alguém vir.", UiTheme.accent);
            }
        }

        static float SightOf(PlayerAgent player)
        {
            PlayerTrace trace = Game.enemies.TraceOf(player);
            bool night = Game.world != null && Game.world.isNight;
            return !night ? witnessRange : trace != null && (trace.flashed || trace.lit) ? witnessFlash : witnessNight;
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
            float range = SightOf(attacker);
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = 0; i < all.Count; i++)
            {
                Enemy officer = all[i];
                if (officer == null || !officer.isPolice || !officer.isAlive) continue;
                if (officer.Witnesses(attacker.transform.position, range) || officer.Witnesses(victimPosition, range)) return officer;
            }
            return null;
        }

        static void Accuse(PlayerAgent attacker, Vector3 place, Enemy witness, string text, bool bySuit = false)
        {
            ulong clientId = attacker.OwnerClientId;
            if (IsWanted(clientId))
            {
                if (!bySuit) wanted[wanted.FindIndex(one => one.clientId == clientId)] = new Wanted { clientId = clientId, lastSeen = Time.time };
                else MarkSeen(clientId);
                return;
            }
            wanted.Add(new Wanted { clientId = clientId, lastSeen = Time.time, bySuit = bySuit });
            if (Game.chat != null) Game.chat.ServerNotify(clientId, text, UiTheme.bad);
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
