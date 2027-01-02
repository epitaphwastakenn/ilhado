using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class Enemy
    {
        const float foeRange = 30f;
        const float foeForget = 5f;
        const float glanceRange = 7f;
        const byte alertFlag = 8;

        static readonly List<Enemy> threats = new List<Enemy>(32);
        static readonly HashSet<ulong> marksmen = new HashSet<ulong>();

        public bool isPolice;

        Enemy foe;
        float foeSeen;
        float foeTimer;
        PlayerAgent nearestPlayer;
        PolicePatrol patrol;
        Enemy leader;
        bool onBeat;
        int beat = -1;
        int previousBeat = -1;
        float pauseTimer;
        float glanceTimer;
        float glanceHold;

        public Enemy rival => foe;
        public Enemy patrolLeader => leader;
        public int patrolNode => beat;
        public bool walksBeat => onBeat;
        public bool isBystander => isAnimal || isPolice && (statusFlags.Value & alertFlag) == 0;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetMarksmen() => marksmen.Clear();

        public static bool ShootsCreatures(ulong attackerId) => marksmen.Contains(attackerId);

        public static bool IsBystander(Component component)
        {
            Enemy enemy = component as Enemy;
            if (enemy == null && component != null) enemy = component.GetComponentInParent<Enemy>();
            return enemy != null && enemy.isBystander;
        }

        public static bool CanHurtCreature(DamageInfo info, Component victim)
        {
            if (info.attackerKind != AttackerKind.Enemy) return true;
            Enemy attacker = FromAttacker(info);
            Enemy hurt = victim as Enemy;
            if (attacker == null || hurt == null) return false;
            if (attacker.isAnimal || hurt.isAnimal) return attacker.isAnimal && hurt.isAnimal || attacker.isPolice;
            return attacker.isPolice != hurt.isPolice;
        }

        void SetFoe(Enemy enemy)
        {
            if (enemy == foe) return;
            foe = enemy;
            foeSeen = Time.time;
            windupTimer = 0f;
            shotsLeft = 0;
            spotKind = SpotKind.None;
            bashTarget = null;
            if (enemy == null)
            {
                if (!isPolice) marksmen.Remove(NetworkObjectId);
                return;
            }
            if (isRanged) marksmen.Add(NetworkObjectId);
            sleeping = false;
            mood = EnemyMood.Combat;
            acquireTimer = Random.Range(0.3f, 0.6f);
        }

        void ThinkFoe(Vector3 position, float now)
        {
            if (target != null)
            {
                SetFoe(null);
                return;
            }
            if (foe != null)
            {
                bool gone = !foe.IsSpawned || !foe.isAlive || (foe.transform.position - position).sqrMagnitude > 45f * 45f;
                if (!gone && !Physics.Linecast(EyePoint(), foe.center, blockMask, QueryTriggerInteraction.Ignore)) foeSeen = now;
                if (gone || now - foeSeen > foeForget) SetFoe(null);
                return;
            }
            if (!isPolice || returning || dismissed || now < foeTimer) return;
            foeTimer = now + Random.Range(0.6f, 1f);
            Game.enemies.QueryRadius(position, foeRange, threats);
            Enemy best = null;
            float bestSqr = float.MaxValue;
            for (int i = 0; i < threats.Count; i++)
            {
                Enemy other = threats[i];
                if (other.isPolice || other.aggroRange <= 0f || KeepsTruce(other)) continue;
                if (patrol != null && Flat(other.transform.position - patrol.center).magnitude > patrol.guardRadius) continue;
                float sqr = (other.transform.position - position).sqrMagnitude;
                if (sqr >= bestSqr || Physics.Linecast(EyePoint(), other.center, blockMask, QueryTriggerInteraction.Ignore)) continue;
                bestSqr = sqr;
                best = other;
            }
            threats.Clear();
            if (best != null) SetFoe(best);
        }

        void ProvokeByCreature(Enemy attacker)
        {
            if (attacker == null || attacker.isPolice == isPolice || engaged || returning || dismissed || IsStray(attacker)) return;
            SetFoe(attacker);
        }

        bool CanReachPrey()
        {
            if (target != null) return CanReach(target);
            return foe != null && !Physics.Linecast(transform.position + Vector3.up * Mathf.Clamp(height * 0.6f, 0.3f, 1.5f), foe.center, blockMask, QueryTriggerInteraction.Ignore);
        }

        void StrikeFoe(float distance, float vertical, Vector3 direction)
        {
            if (foe == null || !foe.isAlive || distance > attackRange + foe.radius + 0.6f || Mathf.Abs(vertical) > height + 1.8f || !CanReachPrey()) return;
            var info = new DamageInfo(damage, foe.center, direction, DamageSource.Melee).WithAttacker(AttackerKind.Enemy, attackerId, 0);
            DamageSystem.Apply(foe, info);
        }

        public bool Witnesses(Vector3 point, float range)
        {
            Vector3 toward = Flat(point - transform.position);
            float distance = toward.magnitude;
            if (distance > range || distance > 6f && Vector3.Angle(Forward(), toward) > 90f) return false;
            Vector3 eye = EyePoint();
            if (!Physics.Linecast(eye, point + Vector3.up * 1.2f, blockMask, QueryTriggerInteraction.Ignore)) return true;
            return !Physics.Linecast(eye, point + Vector3.up * 1.65f, blockMask, QueryTriggerInteraction.Ignore);
        }

        public void ServerJoinPatrol(PolicePatrol owner, Enemy partner, int node)
        {
            patrol = owner;
            leader = partner;
            onBeat = node >= 0;
            beat = node;
            leashRange = owner.guardRadius + 25f;
            patrolRadius = owner.radius * 0.6f;
        }

        public void ServerGuard(PolicePatrol owner, Vector3 post)
        {
            patrol = owner;
            home = post;
            leashRange = owner.guardRadius + 25f;
            patrolRadius = 2.6f;
        }

        public void ServerSearch(Vector3 point)
        {
            leashRange = 0f;
            sleeping = false;
            thinkTimer = 0f;
            Investigate(point, true);
        }

        bool Glance(float dt, Vector3 position)
        {
            if (glanceHold > 0f)
            {
                glanceHold -= dt;
                if (nearestPlayer == null || nearestPlayerDistance > glanceRange * 1.5f) return false;
                faceDirection = Flat(nearestPlayer.transform.position - position);
                calmTurn = true;
                return true;
            }
            glanceTimer -= dt;
            if (glanceTimer > 0f || nearestPlayer == null || nearestPlayerDistance > glanceRange) return false;
            glanceTimer = Random.Range(9f, 18f);
            if (HasView(nearestPlayer)) glanceHold = Random.Range(1.4f, 2.6f);
            return false;
        }

        Vector3 WalkBeat(float dt, Vector3 position)
        {
            if (leader != null && (!leader.IsSpawned || !leader.isAlive)) leader = null;
            if (leader != null) return FollowLeader(dt, position);
            if (pauseTimer > 0f)
            {
                pauseTimer -= dt;
                LookAround(dt);
                return Vector3.zero;
            }
            Vector3 goal = patrol.Node(beat);
            Vector3 direction = Travel(position, goal, dt);
            if (Flat(goal - position).sqrMagnitude < 1.4f || navigating && navEnded)
            {
                int next = patrol.NextNode(beat, previousBeat, Forward());
                previousBeat = beat;
                beat = next;
                routeTimer = 0f;
                if (Random.value < 0.16f) pauseTimer = Random.Range(3f, 8f);
                return Vector3.zero;
            }
            faceDirection = direction;
            return direction * (moveSpeed * 0.42f);
        }

        Vector3 FollowLeader(float dt, Vector3 position)
        {
            beat = leader.beat;
            Transform lead = leader.transform;
            Vector3 goal = lead.position + lead.right * 1.05f - lead.forward * 0.35f;
            if (Game.enemies.nav.Sample(goal, 1.2f, bodySize, out Vector3 snapped)) goal = snapped;
            float gap = Flat(goal - position).magnitude;
            bool resting = leader.pauseTimer > 0f;
            if (resting && gap < 1.6f)
            {
                LookAround(dt);
                return Vector3.zero;
            }
            if (gap < 0.45f)
            {
                faceDirection = lead.forward;
                return Flat(leader.planarVelocity);
            }
            Vector3 direction = Travel(position, goal, dt);
            faceDirection = gap < 1.6f ? lead.forward : direction;
            return direction * (moveSpeed * Mathf.Clamp(0.3f + gap * 0.16f, 0.36f, 0.95f));
        }
    }
}
