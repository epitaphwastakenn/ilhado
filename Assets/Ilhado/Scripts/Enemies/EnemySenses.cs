using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public enum EnemyMood : byte
    {
        Patrol,
        Suspicious,
        Combat,
        Search,
        Return
    }

    public partial class Enemy
    {
        public const float dayVision = 35f;
        public const float nightVision = 14f;
        public const float coneHalfAngle = 60f;
        const float trackingHalfAngle = 100f;
        const float litVision = 28f;
        const float flashVision = 26f;
        const float runVision = 18f;
        const float touchRange = 1.4f;
        const float senseLimit = 60f;
        const float reactionTime = 0.4f;
        const float chaseMemory = 4.5f;
        const float siegeMemory = 14f;
        const float restRange = 62f;
        const float restInterval = 0.05f;

        float lastThink;
        float suspicion;
        PlayerAgent suspect;
        float lastSensed = -100f;
        Vector3 lastKnown;
        Vector3 lastKnownVelocity;
        Vector3 interest;
        bool rushing;
        float interestUntil;
        float reactTimer;
        float lookTimer;
        float lookYaw;
        int searchLeft;
        Vector3 idleLook;
        float idleLookTimer;
        Vector3 prowlPoint;
        float prowlUntil;
        bool resting;
        float rested;

        public EnemyMood mood { get; private set; }
        public bool isAwake => !sleeping && lastThink > 0f;
        public bool knowsPrey => target == null || Time.time - lastSensed < 0.7f;
        public Vector3 believedPosition => target == null ? transform.position : knowsPrey ? target.transform.position : lastKnown;
        public Vector3 interestPoint => interest;
        public bool isAlerted => mood == EnemyMood.Suspicious || mood == EnemyMood.Search;
        bool engaged => target != null || foe != null;

        void Think()
        {
            Vector3 position = transform.position;
            float now = Time.time;
            float elapsed = lastThink > 0f ? Mathf.Clamp(now - lastThink, 0f, 0.6f) : thinkInterval;
            lastThink = now;
            FeelWard(position);
            if (hunted != null && (!hunted.IsSpawned || !hunted.isAlive)) hunted = null;
            if (target != null && (!target.IsSpawned || !target.isAlive || target.vitals.isAway || IsSafe(target.transform.position) || IsWarded(target.transform.position))) LoseTarget();
            nearestPlayerDistance = float.MaxValue;
            PlayerAgent best = null;
            float bestScore = float.MaxValue;
            bool noticed = false;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.IsSpawned || !player.isAlive || !player.isIdentified || player.vitals.isAway) continue;
                Vector3 playerPosition = player.transform.position;
                float distance = Vector3.Distance(position, playerPosition);
                if (distance < nearestPlayerDistance)
                {
                    nearestPlayerDistance = distance;
                    nearestPlayerPosition = playerPosition;
                    nearestPlayer = player;
                }
                bool ordered = player == hunted && distance <= huntRange;
                if (!ordered && (aggroRange <= 0f || distance > senseLimit)) continue;
                if (returning || dismissed || IsSafe(playerPosition) || IsWarded(playerPosition) || OutsideTrial(playerPosition)) continue;
                if (isPolice && !PoliceWatch.Knows(this, player)) continue;
                if (player != target && Spared(player)) continue;
                bool provoked = player.OwnerClientId == lastAttackerClientId && now - lastAttackedTime < provokeMemory;
                if (now < ignoreUntil && !provoked) continue;
                if (!ordered && !provoked && leashRange > 0f && !(isFamily && family.anchored) && Flat(playerPosition - home).magnitude > leashRange + 5f) continue;
                bool tracked = player == target;
                PlayerTrace trace = Game.enemies.TraceOf(player);
                bool seen = ordered || Sees(player, trace, distance, tracked);
                if (!seen && !Hears(player, trace, distance)) continue;
                noticed = true;
                if (isPolice) PoliceWatch.MarkSeen(player.OwnerClientId);
                if (tracked) Remember(player, trace);
                else if (seen)
                {
                    if (suspect != player)
                    {
                        suspect = player;
                        suspicion = Mathf.Min(suspicion, 0.4f);
                    }
                    suspicion = Mathf.Min(1f, suspicion + (ordered || provoked || isPolice ? 1f : NoticeRate(distance, trace) * elapsed));
                    if (suspicion < 1f)
                    {
                        Investigate(playerPosition, false);
                        continue;
                    }
                }
                else
                {
                    if (distance < 3f) suspicion = Mathf.Max(suspicion, 0.6f);
                    Investigate(playerPosition, distance < 9f);
                    continue;
                }
                float score = distance;
                if (tracked) score -= 6f;
                if (provoked) score -= 8f;
                if (ordered) score -= 12f;
                if (score >= bestScore) continue;
                bestScore = score;
                best = player;
            }
            if (!noticed) suspicion = Mathf.MoveTowards(suspicion, 0f, elapsed * 0.2f);
            if (best != null && best != target) SetTarget(best, true);
            if (bashTarget != null) lastSensed = Mathf.Max(lastSensed, now - 1f);
            if (target != null && target != hunted && now - lastSensed > Memory(position)) BeginSearch();
            if (leashRange > 0f && hunted == null && !returning && Flat(position - home).magnitude > leashRange + (isPolice ? 10f : 0f))
            {
                returning = true;
                LoseTarget();
                foe = null;
            }
            if (returning && Flat(position - home).magnitude < Mathf.Max(3f, patrolRadius * 0.5f)) returning = false;
            ShunZone(position);
            ThinkFoe(position, now);
            if (isPolice) ThinkWatch(position, now, elapsed);
            targetReachable = engaged && !isRanged && knowsPrey && CanReachPrey();
            if (!engaged || isRanged || targetReachable || route == NavRoute.Complete || Flat(PreyFeet() - blockedAnchor).sqrMagnitude > 9f)
            {
                blockedTime = 0f;
                if (engaged) blockedAnchor = PreyFeet();
            }
            mood = returning ? EnemyMood.Return : engaged ? EnemyMood.Combat : mood == EnemyMood.Combat || mood == EnemyMood.Return ? EnemyMood.Patrol : mood;
            bool wasSleeping = sleeping;
            sleeping = !engaged && hunted == null && !isRoamer && !returning && !dismissed && nearestPlayerDistance > sleepDistance && !(behaviour != null && behaviour.ownsSpace);
            if (!sleeping || wasSleeping) return;
            planarVelocity = Vector3.zero;
            knockback = Vector3.zero;
            hasPatrolPoint = false;
            moving = false;
            mood = EnemyMood.Patrol;
            suspicion = 0f;
            RefreshStatus();
            if (animState.Value != (byte)EnemyAnim.Idle) animState.Value = (byte)EnemyAnim.Idle;
        }

        bool SleepsOn(float dt)
        {
            if (thinkTimer <= dt || dismissed || pendingHit || slowTimer > 0f || frostTimer > 0f || poisonTimer > 0f || !isAlive) return false;
            thinkTimer -= dt;
            return true;
        }

        float Memory(Vector3 position)
        {
            if (!isRanged && navEnded && route == NavRoute.Partial && Flat(lastKnown - position).sqrMagnitude < 144f) return siegeMemory;
            return chaseMemory;
        }

        void Remember(PlayerAgent player, PlayerTrace trace)
        {
            lastSensed = Time.time;
            lastKnown = player.transform.position;
            lastKnownVelocity = trace != null ? trace.velocity : Vector3.zero;
        }

        public float VisionRange(PlayerTrace trace)
        {
            float day = Mathf.Min(isFamily ? Mathf.Max(dayVision, family.sight) : dayVision, aggroRange * 1.17f);
            float range = day;
            if (Game.world != null && Game.world.isNight)
            {
                range = Mathf.Min(isFamily ? family.nightSight : nightVision, day);
                if (trace.running) range = Mathf.Max(range, runVision);
                if (trace.flashed) range = Mathf.Max(range, flashVision);
                if (trace.lit) range = Mathf.Max(range, litVision);
                range = Mathf.Min(range, day);
            }
            return range * Weather.visionScale * (trace.prone ? 0.4f : trace.crouched ? 0.65f : 1f);
        }

        public bool Sees(PlayerAgent player, PlayerTrace trace, float distance, bool tracked)
        {
            if (trace == null) return false;
            if (distance > touchRange)
            {
                float range = VisionRange(trace) * (tracked ? 1.15f : 1f);
                if (distance > range) return false;
                Vector3 toward = Flat(player.transform.position - transform.position);
                if (Vector3.Angle(Forward(), toward) > (tracked ? trackingHalfAngle : coneHalfAngle)) return false;
            }
            return HasView(player);
        }

        public bool Hears(PlayerAgent player, PlayerTrace trace, float distance)
        {
            if (trace == null || trace.noise <= 0f || distance > trace.noise) return false;
            return !Physics.Linecast(EyePoint(), AimPoint(player), blockMask, QueryTriggerInteraction.Ignore);
        }

        bool HasView(PlayerAgent player)
        {
            Vector3 eye = EyePoint();
            if (!Physics.Linecast(eye, HeadPoint(player), blockMask, QueryTriggerInteraction.Ignore)) return true;
            return !Physics.Linecast(eye, AimPoint(player), blockMask, QueryTriggerInteraction.Ignore);
        }

        float NoticeRate(float distance, PlayerTrace trace)
        {
            float closeness = 1f - Mathf.Clamp01(distance / Mathf.Max(1f, VisionRange(trace)));
            float rate = Mathf.Lerp(1.1f, 6f, closeness);
            return mood == EnemyMood.Search || mood == EnemyMood.Suspicious ? rate * 1.8f : rate;
        }

        public void Investigate(Vector3 point, bool urgent)
        {
            if (!IsServer || isAnimal || !isAlive || engaged || returning || dismissed || IsForbidden(point)) return;
            bool fresh = mood == EnemyMood.Patrol;
            mood = EnemyMood.Suspicious;
            sleeping = false;
            interest = point;
            rushing = urgent || rushing && !fresh;
            searchLeft = 1;
            lookTimer = 0f;
            interestUntil = Time.time + 7f + Flat(point - transform.position).magnitude / Mathf.Max(1f, moveSpeed * 0.5f);
            hasPatrolPoint = false;
            if (fresh) reactTimer = reactionTime * Random.Range(0.8f, 1.6f);
        }

        void BeginSearch()
        {
            Vector3 goal = lastKnown + Vector3.ClampMagnitude(Flat(lastKnownVelocity) * 0.7f, 5f);
            LoseTarget();
            mood = EnemyMood.Search;
            interest = isRanged ? Spread(goal) : goal;
            rushing = true;
            searchLeft = 3;
            lookTimer = 0f;
            reactTimer = 0f;
            interestUntil = Time.time + 20f;
            suspicion = 0.5f;
        }

        Vector3 Spread(Vector3 goal)
        {
            Vector3 aside = goal + Quaternion.Euler(0f, NetworkObjectId * 137f % 360f, 0f) * Vector3.forward * (1.2f + NetworkObjectId * 7 % 10 * 0.2f);
            if (!Game.enemies.nav.Sample(aside, 0.8f, bodySize, out Vector3 snapped)) return goal;
            return Physics.Linecast(goal + Vector3.up, snapped + Vector3.up, blockMask, QueryTriggerInteraction.Ignore) ? goal : snapped;
        }

        void EndInterest()
        {
            mood = EnemyMood.Patrol;
            suspicion = 0f;
            rushing = false;
            hasPatrolPoint = false;
            patrolTimer = Random.Range(0.4f, 1.6f);
            if (isRoamer || leashRange <= 0f) home = transform.position;
        }

        public void HearShot(Vector3 origin, bool muffled, float loudness = 1f)
        {
            if (!IsServer || !isAlive || sleeping || aggroRange <= 0f) return;
            float distance = Vector3.Distance(origin, transform.position);
            if (distance > (muffled ? EnemyManager.shotRangeMuffled : EnemyManager.shotRange) * loudness * Weather.noiseScale) return;
            Vector2 error = Random.insideUnitCircle * (1.5f + distance * 0.12f);
            Investigate(origin + new Vector3(error.x, 0f, error.y), true);
        }

        Vector3 FollowInterest(float dt, Vector3 position)
        {
            Vector3 toward = Flat(interest - position);
            float distance = toward.magnitude;
            if (Time.time > interestUntil)
            {
                EndInterest();
                return Vector3.zero;
            }
            if (reactTimer > 0f)
            {
                reactTimer -= dt;
                if (distance > 0.3f) faceDirection = toward / distance;
                return Vector3.zero;
            }
            bool tooFar = leashRange > 0f && Flat(interest - home).magnitude > leashRange || isFamily && family.anchored;
            if (lookTimer <= 0f && !tooFar && distance > 1.5f)
            {
                Vector3 direction = Travel(position, interest, dt);
                if (!navEnded || !navigating)
                {
                    faceDirection = direction;
                    return direction * (moveSpeed * (rushing ? 0.95f : 0.6f));
                }
            }
            if (lookTimer <= 0f)
            {
                lookTimer = Random.Range(1.6f, 2.6f);
                lookYaw = distance > 0.6f ? Mathf.Atan2(toward.x, toward.z) * Mathf.Rad2Deg : yaw;
            }
            lookTimer -= dt;
            faceDirection = Quaternion.Euler(0f, lookYaw + Mathf.Sin(lookTimer * 2.6f) * 75f, 0f) * Vector3.forward;
            if (lookTimer > 0f) return Vector3.zero;
            if (searchLeft-- <= 0 || tooFar)
            {
                EndInterest();
                return Vector3.zero;
            }
            Vector2 around = Random.insideUnitCircle.normalized * Random.Range(4f, 9f);
            Vector3 next = interest + new Vector3(around.x, 0f, around.y);
            EnemyNav nav = Game.enemies.nav;
            if (nav.Sample(next, 3f, bodySize, out Vector3 snapped)) next = snapped;
            interest = next;
            return Vector3.zero;
        }

        Vector3 Prowl(float dt, Vector3 position)
        {
            Vector3 direction = Travel(position, NextProwl(position), dt);
            faceDirection = direction;
            return direction * (moveSpeed * 0.7f);
        }

        Vector3 NextProwl(Vector3 position)
        {
            float now = Time.time;
            if (now > prowlUntil || Flat(prowlPoint - position).sqrMagnitude < 9f || navigating && navEnded)
            {
                prowlUntil = now + Random.Range(16f, 28f);
                Vector2 blur = Random.insideUnitCircle.normalized * Random.Range(10f, 24f);
                Vector3 around = nearestPlayer != null && nearestPlayer.isAlive && !IsSafe(nearestPlayer.transform.position) && !IsForbidden(nearestPlayer.transform.position) ? nearestPlayer.transform.position : position;
                prowlPoint = around + new Vector3(blur.x, 0f, blur.y);
                home = position;
            }
            return prowlPoint;
        }

        public bool Trail(Vector3 position, out Vector3 goal)
        {
            goal = position;
            if (dismissed) return false;
            if (returning) goal = home;
            else if (target != null) goal = believedPosition;
            else if (hunted != null) goal = hunted.transform.position;
            else if (isAlerted && Time.time < interestUntil && Flat(interest - position).sqrMagnitude > 4f) goal = interest;
            else
            {
                if (isAlerted) EndInterest();
                if (!isRoamer || Time.time < ignoreUntil) return false;
                goal = NextProwl(position);
            }
            return !IsSafe(goal);
        }

        bool RestsOn(ref float dt)
        {
            if (IsUntouched())
            {
                rested += dt;
                if (rested < restInterval) return true;
                dt = rested;
            }
            resting = false;
            rested = 0f;
            return false;
        }

        bool CanRest(Vector3 position)
        {
            if (nearestPlayerDistance <= restRange || lastThink <= 0f || isChampion || passing || !IsUntouched()) return false;
            if (moving || windupTimer > 0f || attackHold > 0f || shotsLeft > 0 || staggerTimer > 0f || dodgeTimer > 0f || planarVelocity.sqrMagnitude > 0.0001f) return false;
            return controller != null && controller.enabled && controller.isGrounded && Flat(transform.position - position).sqrMagnitude < 0.000001f;
        }

        bool IsUntouched()
        {
            if (mood != EnemyMood.Patrol || sleeping || returning || dismissed || pendingHit || isTossed || slowTimer > 0f || frostTimer > 0f || poisonTimer > 0f) return false;
            return target is null && foe is null && hunted is null && watched is null && bashTarget is null && grudge is null && knockback.sqrMagnitude < 0.0001f && isAlive;
        }

        void LookAround(float dt)
        {
            idleLookTimer -= dt;
            if (idleLookTimer <= 0f)
            {
                idleLookTimer = Random.Range(1.4f, 3.2f);
                idleLook = Quaternion.Euler(0f, yaw + Random.Range(-95f, 95f), 0f) * Vector3.forward;
            }
            faceDirection = idleLook;
            calmTurn = true;
        }

        static Vector3 HeadPoint(PlayerAgent player)
        {
            PlayerMotor motor = player.motor;
            byte flags = motor != null ? motor.moveFlags.Value : (byte)0;
            float head = (flags & PlayerMotor.flagProne) != 0 ? 0.38f : (flags & PlayerMotor.flagSliding) != 0 ? 0.8f : (flags & PlayerMotor.flagCrouching) != 0 ? 1.12f : 1.6f;
            return player.transform.position + Vector3.up * head;
        }
    }
}
