using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class Enemy
    {
        enum SpotKind : byte
        {
            None,
            Attack,
            Cover,
            Flank
        }

        const float muzzleClearance = 0.05f;
        const int spotSamples = 12;
        const int spotsPerFrame = 2;

        static readonly RaycastHit[] lineHits = new RaycastHit[12];
        static int spotFrame = -1;
        static int spotCount;

        SpotKind spotKind;
        Vector3 spot;
        float spotUntil;
        float coverTimer;
        float maneuverTimer;
        float acquireTimer;
        float lastHurtTime = -100f;
        bool flanked;

        public bool holdsSpot => spotKind != SpotKind.None;
        public bool inCover => spotKind == SpotKind.Cover;
        public Vector3 claimedPosition => spotKind != SpotKind.None ? spot : transform.position;
        public int shotsFired { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetTactics()
        {
            spotFrame = -1;
            spotCount = 0;
        }

        Vector3 PreyFeet() => target != null ? target.transform.position : foe != null ? foe.transform.position : transform.position;

        Vector3 PreyHead() => target != null ? HeadPoint(target) : foe != null ? foe.transform.position + Vector3.up * (foe.height * 0.85f) : EyePoint();

        Vector3 PreyChest() => target != null ? AimPoint(target) : foe != null ? foe.center : EyePoint();

        Vector3 Shoot(float dt, Vector3 position)
        {
            Vector3 wish = Fight(dt, position);
            if (!isFamily || !family.anchored) return wish;
            spotKind = SpotKind.None;
            navigating = false;
            Vector3 toward = Flat((target != null ? believedPosition : PreyFeet()) - position);
            if (toward.sqrMagnitude > 0.01f) faceDirection = toward.normalized;
            return Vector3.zero;
        }

        Vector3 Fight(float dt, Vector3 position)
        {
            bool knows = knowsPrey;
            Vector3 believed = target != null ? believedPosition : PreyFeet();
            Vector3 offset = Flat(believed - position);
            float distance = offset.magnitude;
            Vector3 direction = distance > 0.001f ? offset / distance : Forward();
            faceDirection = direction;
            if (acquireTimer > 0f) acquireTimer -= dt;
            if (maneuverTimer > 0f) maneuverTimer -= dt;
            sightTimer -= dt;
            if (sightTimer <= 0f)
            {
                sightTimer = 0.18f;
                hasSight = knows && distance <= attackRange * 1.4f && FindAim(position, direction, out _);
            }
            if (shotsLeft > 0)
            {
                shotTimer -= dt;
                if (shotTimer <= 0f)
                {
                    shotTimer = burstInterval;
                    attackHold = attackHoldTime;
                    if (knows && FireShot(position, direction)) shotsLeft--;
                    else shotsLeft = 0;
                    if (shotsLeft <= 0) EndBurst();
                }
                return Vector3.zero;
            }
            if (windupTimer > 0f)
            {
                windupTimer -= dt * AttackSpeed();
                if (windupTimer > 0f) return Vector3.zero;
                windupTimer = 0f;
                if (knows && FindAim(position, direction, out _))
                {
                    shotsLeft = Mathf.Max(1, burstCount);
                    shotTimer = 0f;
                }
                else
                {
                    cooldownTimer = 0.4f;
                    sightTimer = 0f;
                }
                return Vector3.zero;
            }
            if (cooldownTimer > 0f) cooldownTimer -= dt * AttackSpeed();
            if (spotKind != SpotKind.None) return MoveToSpot(dt, position, direction);
            if (cooldownTimer <= 0f && hasSight && distance <= attackRange && staggerTimer <= 0f && acquireTimer <= 0f)
            {
                if (!AllyInLine(position, distance))
                {
                    windupTimer = Mathf.Max(0.1f, attackWindup);
                    return Vector3.zero;
                }
                if (maneuverTimer <= 0f)
                {
                    maneuverTimer = 0.8f;
                    if (TakeSpot(SpotKind.Attack, position)) return Vector3.zero;
                }
            }
            if (!hasSight) return Approach(dt, position, believed, knows, distance);
            if (distance > attackRange * 0.85f || isFamily && family.presses && distance > 3.2f) return Travel(position, believed, dt) * moveSpeed;
            navigating = false;
            if (maneuverTimer <= 0f && Crowded(position))
            {
                maneuverTimer = 1.5f;
                if (TakeSpot(SpotKind.Attack, position)) return Vector3.zero;
            }
            if (distance < Mathf.Min(attackRange * 0.3f, 7f) && !(isFamily && family.role == HenchmanRole.Heavy)) return -direction * (moveSpeed * 0.8f);
            strafeTimer -= dt;
            if (strafeTimer <= 0f)
            {
                strafeTimer = Random.Range(1.1f, 2.6f);
                strafeSign = Random.value < 0.5f ? -1f : 1f;
            }
            return new Vector3(direction.z, 0f, -direction.x) * (strafeSign * moveSpeed * 0.55f);
        }

        void EndBurst()
        {
            cooldownTimer = TrialRest(attackCooldown * Random.Range(0.85f, 1.25f), Mathf.Max(0.1f, attackWindup) + (Mathf.Max(1, burstCount) - 1) * burstInterval);
            if (maneuverTimer > 0f || !engaged || isFamily && (family.presses || family.anchored)) return;
            Vector3 position = transform.position;
            bool pressed = Time.time - lastHurtTime < 3f || health01 < 0.45f;
            float roll = Random.value;
            maneuverTimer = Random.Range(2.5f, 4.5f);
            if (roll < (pressed ? 0.7f : 0.25f)) TakeSpot(SpotKind.Cover, position);
            else if (roll < 0.75f) TakeSpot(Flanker() ? SpotKind.Flank : SpotKind.Attack, position);
        }

        bool Flanker() => (NetworkObjectId & 1UL) == 0UL;

        Vector3 Approach(float dt, Vector3 position, Vector3 believed, bool knows, float distance)
        {
            if (!flanked && Flanker() && distance > 9f && maneuverTimer <= 0f)
            {
                flanked = true;
                maneuverTimer = 2f;
                if (TakeSpot(SpotKind.Flank, position)) return Vector3.zero;
            }
            Vector3 direction = Travel(position, believed, dt);
            bool arrived = distance < 1.6f || navigating && navEnded;
            if (arrived)
            {
                if (!knows)
                {
                    if (target != null) BeginSearch();
                    return Vector3.zero;
                }
                if (maneuverTimer <= 0f)
                {
                    maneuverTimer = 1.2f;
                    TakeSpot(SpotKind.Attack, position);
                }
                blockedTime += dt;
                if (blockedTime > giveUpSeconds * 0.5f) GiveUp(position);
                return Vector3.zero;
            }
            if (direction.sqrMagnitude > 0.01f) faceDirection = direction;
            return direction * moveSpeed;
        }

        Vector3 MoveToSpot(float dt, Vector3 position, Vector3 direction)
        {
            if (Time.time > spotUntil)
            {
                spotKind = SpotKind.None;
                return Vector3.zero;
            }
            Vector3 offset = Flat(spot - position);
            bool reached = offset.sqrMagnitude < 0.36f;
            Vector3 step = reached ? Vector3.zero : Travel(position, spot, dt);
            reached |= navigating && navEnded;
            if (!reached)
            {
                if (!hasSight && step.sqrMagnitude > 0.01f) faceDirection = step;
                return step * moveSpeed;
            }
            navigating = false;
            if (spotKind != SpotKind.Cover)
            {
                spotKind = SpotKind.None;
                return Vector3.zero;
            }
            coverTimer -= dt;
            faceDirection = direction;
            if (coverTimer > 0f) return Vector3.zero;
            spotKind = SpotKind.None;
            sightTimer = 0f;
            if (!hasSight) TakeSpot(SpotKind.Attack, position);
            return Vector3.zero;
        }

        bool TakeSpot(SpotKind kind, Vector3 position)
        {
            EnemyNav nav = Game.enemies.nav;
            if (isFamily && family.anchored || !nav.Ready(position, bodySize)) return false;
            if (spotFrame != Time.frameCount)
            {
                spotFrame = Time.frameCount;
                spotCount = 0;
            }
            if (spotCount >= spotsPerFrame) return false;
            spotCount++;
            Vector3 prey = target != null ? believedPosition : PreyFeet();
            Vector3 chest = prey + (PreyChest() - PreyFeet());
            Vector3 fromPrey = Flat(position - prey);
            float current = fromPrey.magnitude;
            Vector3 outward = current > 0.1f ? fromPrey / current : -Forward();
            float side = Random.value < 0.5f ? -1f : 1f;
            float best = float.MaxValue;
            Vector3 choice = position;
            for (int i = 0; i < spotSamples; i++)
            {
                Vector3 candidate;
                if (kind == SpotKind.Flank)
                {
                    float angle = side * Random.Range(45f, 95f) * (i < spotSamples / 2 ? 1f : -1f);
                    candidate = prey + Quaternion.Euler(0f, angle, 0f) * outward * Mathf.Clamp(current * Random.Range(0.55f, 0.9f), 5f, attackRange * 0.75f);
                }
                else
                {
                    Vector2 ring = Random.insideUnitCircle.normalized * Random.Range(2.5f, kind == SpotKind.Cover ? 8f : 10f);
                    candidate = position + new Vector3(ring.x, 0f, ring.y);
                }
                if (!nav.Sample(candidate, 1.6f, bodySize, out candidate)) continue;
                float range = Flat(candidate - prey).magnitude;
                if (range > attackRange * 0.9f || range < 3f) continue;
                bool open = !Physics.Linecast(candidate + Vector3.up * (muzzleOffset.y * bodyScale), chest, blockMask, QueryTriggerInteraction.Ignore);
                if (open == (kind == SpotKind.Cover)) continue;
                float cost = Flat(candidate - position).magnitude + AllyCost(candidate) + Random.Range(0f, 1.5f);
                if (range < attackRange * 0.3f) cost += 4f;
                if (cost >= best) continue;
                best = cost;
                choice = candidate;
            }
            if (best >= float.MaxValue) return false;
            spot = choice;
            spotKind = kind;
            coverTimer = Random.Range(0.8f, 2f);
            spotUntil = Time.time + 1.5f + coverTimer + Flat(choice - position).magnitude / Mathf.Max(1f, moveSpeed) * 1.8f;
            routeTimer = 0f;
            return true;
        }

        float AllyCost(Vector3 candidate)
        {
            float cost = 0f;
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = 0; i < all.Count; i++)
            {
                Enemy other = all[i];
                if (other == null || other == this || !other.isAlive || other.isPolice != isPolice) continue;
                float gap = Flat(other.claimedPosition - candidate).magnitude;
                if (gap < 3.5f) cost += (3.5f - gap) * 4f;
            }
            return cost;
        }

        bool Crowded(Vector3 position)
        {
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = 0; i < all.Count; i++)
            {
                Enemy other = all[i];
                if (other == null || other == this || !other.isAlive || other.NetworkObjectId > NetworkObjectId) continue;
                if ((other.transform.position - position).sqrMagnitude < 4.8f) return true;
            }
            return false;
        }

        bool AllyInLine(Vector3 position, float distance)
        {
            Vector3 eye = position + Vector3.up * Mathf.Min(1.2f, muzzleOffset.y) * bodyScale;
            Vector3 toward = PreyChest() - eye;
            int count = Physics.RaycastNonAlloc(eye, toward.normalized, lineHits, Mathf.Min(distance, toward.magnitude), isPolice ? Layers.enemyMask | Layers.playerMask : Layers.enemyMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (isPolice && Innocent(lineHits[i].collider.GetComponentInParent<PlayerAgent>())) return true;
                Enemy other = lineHits[i].collider.GetComponentInParent<Enemy>();
                if (other != null && other != this && other != foe && other.isAlive && other.isPolice == isPolice) return true;
            }
            return false;
        }

        bool Innocent(PlayerAgent player) => player != null && player != target && player.isAlive && !PoliceWatch.IsWanted(player.OwnerClientId);

        Vector3 MuzzleAt(Vector3 position, Vector3 direction) => position + Quaternion.LookRotation(direction) * ((muzzleOffset + (isFamily && family.anchored ? new Vector3(0f, 0.2f, 0f) : Vector3.zero)) * bodyScale);

        bool FindAim(Vector3 position, Vector3 direction, out Vector3 aim)
        {
            Vector3 muzzle = MuzzleAt(position, direction);
            aim = PreyChest();
            if (Physics.Linecast(isFamily && family.anchored ? position + Vector3.up * 1.62f : EyePoint(), muzzle, blockMask, QueryTriggerInteraction.Ignore)) return false;
            if (ClearLine(muzzle, aim)) return true;
            aim = PreyHead() + Vector3.down * 0.06f;
            return ClearLine(muzzle, aim);
        }

        static bool ClearLine(Vector3 from, Vector3 to)
        {
            Vector3 offset = to - from;
            float distance = offset.magnitude;
            if (distance < 0.2f) return true;
            if (Physics.Linecast(from, to, blockMask, QueryTriggerInteraction.Ignore)) return false;
            return !Physics.SphereCast(from, muzzleClearance, offset / distance, out _, distance - 0.1f, blockMask, QueryTriggerInteraction.Ignore);
        }

        bool FireShot(Vector3 position, Vector3 direction)
        {
            ProjectileSystem projectiles = Game.projectiles;
            if (projectiles == null || !engaged || !FindAim(position, direction, out Vector3 aim) || isPolice && AllyInLine(position, 60f)) return false;
            Vector3 muzzle = MuzzleAt(position, direction);
            float flight = Vector3.Distance(muzzle, aim) / Mathf.Max(20f, projectileSpeed);
            Vector3 forward = (aim + Vector3.up * (0.5f * bulletGravity * flight * flight) - muzzle).normalized;
            int count = Mathf.Max(1, pellets);
            for (int i = 0; i < count; i++)
            {
                var spec = new ProjectileSpec
                {
                    origin = muzzle,
                    velocity = Spread(forward, spreadAngle) * projectileSpeed,
                    gravity = 1f,
                    range = Mathf.Max(40f, attackRange * 2.5f),
                    damage = projectileDamage,
                    headshotMultiplier = 1.5f,
                    structureMultiplier = 0.05f,
                    ownerClientId = NetworkObjectId,
                    attackerKind = AttackerKind.Enemy,
                    weaponItem = weaponItem,
                    tracerColor = tracerColor
                };
                projectiles.SpawnServer(spec);
                projectiles.BroadcastShot(spec, DamageInfo.noClient);
            }
            shotsFired++;
            MuzzleFxRpc();
            Game.enemies.ReportEnemyShot(this, muzzle, aim);
            return true;
        }

        Vector3 EyePoint() => transform.position + Vector3.up * Mathf.Min((muzzleOffset.y + 0.12f) * bodyScale, height * 0.9f);

        static Vector3 AimPoint(PlayerAgent player)
        {
            float chest = 1.15f;
            byte flags = player.motor != null ? player.motor.moveFlags.Value : (byte)0;
            if ((flags & PlayerMotor.flagCrouching) != 0) chest = 0.75f;
            if ((flags & PlayerMotor.flagProne) != 0) chest = 0.3f;
            if ((flags & PlayerMotor.flagSliding) != 0) chest = 0.5f;
            return player.transform.position + Vector3.up * chest;
        }
    }
}
