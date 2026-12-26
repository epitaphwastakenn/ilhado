using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public abstract partial class BossBase
    {
        const float rudderGain = 2.3f;
        const float sailHold = 1.4f;
        const float shoveRest = 0.45f;
        const float cliffRise = 7.5f;

        readonly List<StructurePiece> plowed = new List<StructurePiece>(12);
        readonly Dictionary<ulong, float> shoved = new Dictionary<ulong, float>();
        float keelRate;
        float keelSpeed;
        float keelAway;
        float keelStuck;
        float keelLevel;
        int keelSide = 1;
        int keelFrame = -10;
        float plowTimer;
        float shoveTimer;
        bool plowing;

        protected virtual bool keeled => false;
        protected virtual Vector2 keelHalf => new Vector2(footHalf.x, footHalf.y);
        protected virtual float keelThrust => 5f;
        protected float sailPace => keelSpeed;

        protected bool SailTowards(Vector3 point, float speedMultiplier, float dt)
        {
            Vector3 way = point - transform.position;
            way.y = 0f;
            float gap = way.magnitude;
            if (gap < 1.5f)
            {
                SailOn(forward, 0f, dt);
                return true;
            }
            SailOn(way / gap, moveSpeed * speedMultiplier * Mathf.Clamp01(gap / 6f + 0.2f), dt);
            return false;
        }

        protected void SailOn(Vector3 heading, float wanted, float dt)
        {
            if (!IsServer || dt <= 0f) return;
            keelFrame = Time.frameCount;
            if (keelAway > 0f)
            {
                keelAway -= dt;
                heading = Quaternion.Euler(0f, 78f * keelSide, 0f) * heading;
            }
            float angle = Vector3.SignedAngle(forward, heading, Vector3.up);
            float rate = Mathf.Clamp(angle * rudderGain, -turnSpeed, turnSpeed);
            float share = Mathf.Lerp(0.3f, 1f, Mathf.InverseLerp(110f, 25f, Mathf.Abs(angle)));
            Steady(rate, wanted * share, dt);
        }

        void Steady(float rate, float wanted, float dt)
        {
            keelRate = Mathf.MoveTowards(keelRate, rate, turnSpeed * 2.4f * dt);
            if (plowing) wanted = Mathf.Min(wanted, 1.3f);
            keelSpeed = Mathf.MoveTowards(keelSpeed, wanted, (keelSpeed > wanted ? keelThrust * 1.5f : keelThrust) * dt);
            if (Mathf.Abs(keelRate) > 0.01f) transform.rotation = Quaternion.AngleAxis(keelRate * dt, Vector3.up) * transform.rotation;
            Vector3 position = transform.position;
            Vector3 next = position + forward * (keelSpeed * dt);
            if (keelSpeed > 0.05f)
            {
                if (KeelBlocked(position, next))
                {
                    keelSpeed = 0f;
                    keelStuck += dt;
                    if (keelStuck > 0.35f)
                    {
                        if (keelAway <= 0f && Random.value < 0.35f) keelSide = -keelSide;
                        keelStuck = 0f;
                        keelAway = sailHold;
                    }
                    next = position;
                }
                else
                {
                    keelStuck = 0f;
                }
            }
            float level = KeelLevel(next);
            keelLevel = Mathf.Abs(level - keelLevel) > 12f ? level : Mathf.Lerp(keelLevel, level, 1f - Mathf.Exp(-4.5f * dt));
            next.y = keelLevel;
            transform.position = next;
            movedFrame = Time.frameCount;
        }

        bool KeelBlocked(Vector3 from, Vector3 to)
        {
            if (ZoneBlocked(from, to)) return true;
            Vector3 bow = to + forward * keelHalf.y;
            return SeaLevel(bow) - SeaLevel(to) > cliffRise;
        }

        protected float SeaLevel(Vector3 point)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return point.y;
            return Mathf.Max(terrain.GetHeight(point.x, point.z), terrain.seaLevel - 0.1f);
        }

        float KeelLevel(Vector3 at)
        {
            Vector3 along = forward * (keelHalf.y * 0.42f);
            return (SeaLevel(at) * 2f + SeaLevel(at + along) + SeaLevel(at - along) + SeaLevel(at + along * 2f) * 0.5f + SeaLevel(at - along * 2f) * 0.5f) / 5f;
        }

        protected void KeelSettle()
        {
            keelLevel = KeelLevel(transform.position);
            Vector3 place = transform.position;
            place.y = keelLevel;
            transform.position = place;
        }

        protected void KeelTick(float dt)
        {
            if (!IsServer || !isAlive || dt <= 0f) return;
            if (keelFrame < Time.frameCount - 1) Steady(0f, 0f, dt);
            plowTimer -= dt;
            if (plowTimer <= 0f)
            {
                plowTimer = crushInterval;
                Plow();
            }
            fellTimer -= dt;
            if (fellTimer <= 0f)
            {
                fellTimer = fellInterval;
                if (keelSpeed > 0.3f) FellTick();
            }
            shoveTimer -= dt;
            if (shoveTimer > 0f) return;
            shoveTimer = 0.1f;
            ShoveFromHull();
        }

        void Plow()
        {
            Vector2 half = keelHalf;
            Vector3 center = transform.position + Vector3.up * 3.4f + forward * (keelSpeed * 0.2f);
            int count = Physics.OverlapBoxNonAlloc(center, new Vector3(half.x, 3.8f, half.y), bodyHits, transform.rotation, Layers.structureMask, QueryTriggerInteraction.Ignore);
            plowed.Clear();
            for (int i = 0; i < count; i++)
            {
                if (BossWorld.Classify(bodyHits[i]) != BossSurface.Structure) continue;
                StructurePiece piece = BossWorld.PieceOf(bodyHits[i]);
                if (piece != null && piece.isAlive && !plowed.Contains(piece)) plowed.Add(piece);
            }
            plowing = plowed.Count > 0;
            float amount = crushRate * crushInterval * damageScale;
            Vector3 contact = Vector3.zero;
            int damaged = 0;
            struckPieces.Clear();
            for (int i = 0; i < plowed.Count; i++) damaged += Crush(plowed[i], amount, ref contact);
            struckPieces.Clear();
            CrushVehicles(center, new Vector3(half.x, 3f, half.y), amount);
            if (damaged == 0 || Time.time < nextCrushFx) return;
            nextCrushFx = Time.time + 0.55f;
            PlaySharedFx(BossSharedFx.Dust, contact, 1.8f);
            PlaySound(SfxId.HammerHit, contact, 0.85f, Random.Range(0.45f, 0.6f));
        }

        void ShoveFromHull()
        {
            if (introProgress < 1f) return;
            Vector2 half = keelHalf;
            float now = Time.time;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || player.motor == null) continue;
                Vector3 feet = player.transform.position;
                Vector3 local = transform.InverseTransformPoint(feet);
                if (Mathf.Abs(local.x) > half.x + 0.55f || Mathf.Abs(local.z) > half.y + 0.6f || local.y < -2f || local.y > height * 0.7f || InSafeZone(feet)) continue;
                ulong id = player.OwnerClientId;
                if (shoved.TryGetValue(id, out float until) && now < until) continue;
                shoved[id] = now + shoveRest;
                float side = Mathf.Abs(local.x) < 0.2f ? 1f : Mathf.Sign(local.x);
                bool aboard = local.y > 2.4f;
                Vector3 push = transform.right * side * (aboard ? 9f : 6f) + forward * (keelSpeed * 0.35f);
                player.motor.ServerKnock(push + Vector3.up * (aboard ? 4.5f : 1.8f));
            }
        }

        protected void Undertow(Vector3 center, float from, float to, float speed, float damage, Color color)
        {
            if (!IsServer || !IsSpawned || !isAlive) return;
            Vector3 grounded = Ground(center);
            UndertowRpc(grounded, from, speed, color);
            StartCoroutine(UndertowRoutine(grounded, from, to, Mathf.Max(1f, speed), damage * damageScale));
        }

        IEnumerator UndertowRoutine(Vector3 center, float from, float to, float speed, float amount)
        {
            var struck = new List<PlayerAgent>(4);
            float current = from;
            while (current > to && isAlive)
            {
                float previous = current;
                current = Mathf.Max(to, current - speed * Time.deltaTime);
                CopyPlayers();
                for (int i = 0; i < victims.Count; i++)
                {
                    PlayerAgent player = victims[i];
                    if (struck.Contains(player)) continue;
                    Vector3 feet = player.transform.position;
                    if (Mathf.Abs(feet.y - center.y) > 5f) continue;
                    float distance = PlanarDistance(feet, center);
                    if (distance > previous + 1.2f || distance < current - playerRadius) continue;
                    if (IsAirborne(player, 0.35f)) continue;
                    struck.Add(player);
                    ApplyHit(player, amount, center + (feet - center) * 2f, 5f);
                }
                victims.Clear();
                yield return null;
            }
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void UndertowRpc(Vector3 center, float from, float speed, Color color)
        {
            BossFx.LaunchShockwave(center, from, -speed, color);
        }
    }
}
