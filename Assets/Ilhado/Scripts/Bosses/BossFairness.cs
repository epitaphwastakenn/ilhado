using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public abstract partial class BossBase
    {
        public const float reactionTime = 0.45f;
        public const float escapeSpeed = 5.2f;
        public const float escapeMargin = 0.2f;
        public const float slowCap = 30f;
        public const int maxRepeats = 2;

        public float hitGrace = 1f;
        public float summonGrace = 0.9f;
        public float maxHit = 38f;
        public float minRecovery = 1.6f;
        public float minRecoveryEnraged = 1.1f;

        public NetworkVariable<bool> exposed = new NetworkVariable<bool>(false);

        static readonly Dictionary<ulong, float> graceUntil = new Dictionary<ulong, float>();
        readonly Dictionary<ulong, float> summonGraceUntil = new Dictionary<ulong, float>();
        string lastMove;
        int moveStreak;
        BossWeakSpot weakSpot;
        const float longestCycle = 12f;
        float cycleFrom = -1f;

        public bool isTrial { get; private set; }

        public void ServerJoinTrial() => isTrial = true;

        public string currentMove => lastMove;
        public int currentStreak => moveStreak;
        public int moveCount { get; private set; }
        public Vector3 weakPoint => transform.TransformPoint(headCenter);

        public static float EscapeTime(float distance) => reactionTime + Mathf.Max(0f, distance) / escapeSpeed + escapeMargin;

        public static float CircleEscape(float circleRadius) => EscapeTime(circleRadius + playerRadius);

        public float BodyCircleEscape(float circleRadius, float offset) => EscapeTime(circleRadius + playerRadius - Mathf.Max(0f, radius - offset));

        public static float LineEscape(float width) => EscapeTime(width * 0.5f + playerRadius);

        public float ConeEscape(float angle, float range)
        {
            float half = Mathf.Clamp(angle * 0.5f, 1f, 180f) * Mathf.Deg2Rad;
            float worst = 0f;
            for (float d = radius; d < range; d += 0.25f)
            {
                float side = half >= Mathf.PI * 0.5f ? d * half : d * Mathf.Sin(half);
                worst = Mathf.Max(worst, Mathf.Min(range + playerRadius - d, side + playerRadius));
            }
            return EscapeTime(worst);
        }

        protected void BeginMove(string id)
        {
            moveStreak = lastMove == id ? moveStreak + 1 : 1;
            lastMove = id;
            moveCount++;
            if (cycleFrom < 0f) cycleFrom = Time.time;
        }

        protected bool CanRepeat(string id) => lastMove != id || moveStreak < maxRepeats;

        protected float Fresh(string id, float weight)
        {
            if (lastMove != id) return Mathf.Max(0f, weight);
            return moveStreak >= maxRepeats ? 0f : Mathf.Max(0f, weight) * 0.4f;
        }

        protected IEnumerator Recover(float seconds, float enragedSeconds)
        {
            exposed.Value = true;
            float rest = inPhaseTwo ? Mathf.Max(minRecoveryEnraged, enragedSeconds) : Mathf.Max(minRecovery, seconds);
            if (isTrial) rest += (Mathf.Min(longestCycle, Time.time - cycleFrom) + rest) * (Enemy.trialDelay - 1f);
            yield return Wait(rest);
            exposed.Value = false;
            cycleFrom = Time.time;
        }

        public static bool IsFighting(PlayerAgent player)
        {
            for (int i = 0; i < registry.Count; i++)
            {
                BossBase boss = registry[i];
                if (boss != null && boss.IsSpawned && boss.isAlive && boss.IsValidTarget(player)) return true;
            }
            return false;
        }

        public bool InGrace(PlayerAgent player) => player != null && graceUntil.TryGetValue(player.OwnerClientId, out float until) && Time.time < until;

        void GrantGrace(PlayerAgent player)
        {
            graceUntil[player.OwnerClientId] = Time.time + hitGrace;
        }

        public static bool AllowSummonHit(Enemy summon, PlayerAgent player)
        {
            for (int i = 0; i < registry.Count; i++)
            {
                BossBase boss = registry[i];
                if (boss == null || !boss.OwnsSummon(summon.NetworkObject)) continue;
                if (boss.InGrace(player) || boss.summonGraceUntil.TryGetValue(player.OwnerClientId, out float until) && Time.time < until) return false;
                boss.summonGraceUntil[player.OwnerClientId] = Time.time + boss.summonGrace;
                return true;
            }
            return true;
        }

        public bool BurnPlayer(PlayerAgent player, float damage, Vector3 from) => ApplyHit(player, damage * damageScale, from, 0f, true);

        public static bool HasLineOfFire(Vector3 from, PlayerAgent player)
        {
            return player != null && !Physics.Linecast(from, player.transform.position + Vector3.up * chestHeight, orbBlockMask, QueryTriggerInteraction.Ignore);
        }

        public void CopyOrbs(List<Vector3> positions, List<Vector3> velocities, List<float> sizes)
        {
            positions.Clear();
            velocities.Clear();
            sizes.Clear();
            for (int i = 0; i < serverOrbs.Count; i++)
            {
                positions.Add(serverOrbs[i].position);
                velocities.Add(serverOrbs[i].velocity);
                sizes.Add(serverOrbs[i].size);
            }
        }

        void UpdateWeakSpot()
        {
            if (!BossFx.canRender || headRadius <= 0f) return;
            BossFx library = BossFx.instance;
            if (library == null || library.weakSpot == null) return;
            Vector3 point = weakPoint;
            bool shown = isAlive && !isIntro && !invulnerable.Value && point.y > GroundHeight(point);
            if (!shown)
            {
                HideWeakSpot();
                return;
            }
            if (weakSpot == null)
            {
                GameObject mark = Pools.Spawn(library.weakSpot, point, Quaternion.identity);
                weakSpot = mark != null ? mark.GetComponent<BossWeakSpot>() : null;
                if (weakSpot == null) return;
            }
            weakSpot.Track(point, headRadius, exposed.Value);
        }

        void HideWeakSpot()
        {
            if (weakSpot == null) return;
            Pools.Despawn(weakSpot.gameObject);
            weakSpot = null;
        }
    }
}
