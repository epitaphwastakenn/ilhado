using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

namespace Ilhado
{
    public class EnemyBehaviourSeer : EnemyBehaviourAlien
    {
        const byte charging = 1;
        const byte casting = 2;
        const byte leaving = 3;
        const byte arriving = 4;
        const byte stunned = 5;
        const byte pulsing = 6;
        const int spotTries = 16;
        const int routeTries = 3;
        const float routeSlack = 2.2f;
        const float longestBlink = 14f;
        const float burstTime = 0.96f;

        public float castRange = 19f;
        public Vector2 keepRange = new Vector2(7f, 12f);
        public Vector2 castPause = new Vector2(1.5f, 2.6f);
        public float chargeTime = 1.2f;
        public float volleyGap = 0.42f;
        public float castRest = 0.75f;
        public float boltSpeed = 16f;
        public float boltDamage = 23f;
        public float boltRadius = 1.6f;
        public float boltKnock = 4f;
        public float leaveTime = 0.36f;
        public float arriveTime = 0.6f;
        public Vector2 blinkReach = new Vector2(4.5f, 12f);
        public float blinkPause = 4.5f;
        public float blinkHurt = 0.13f;
        public float pulseRange = 3f;
        public float pulseRadius = 3.4f;
        public float pulseDamage = 14f;
        public float pulseKnock = 7f;
        public float pulseTime = 1.1f;
        public float pulseContact = 0.57f;
        public float stunTime = 1.9f;
        public float breakHurt = 0.09f;
        public GameObject boltPrefab;
        public GameObject castVfx;
        public GameObject blinkVfx;
        public GameObject pulseVfx;
        public GameObject shatterVfx;
        public GameObject chargeVfx;
        public Transform orb;
        public Light lamp;
        public Color tone = Color.white;

        NetworkTransform mover;
        float wait = 1.4f;
        float blinkWait = 2f;
        float pulseWait;
        float heat;
        float cracked;
        float strafe;
        float strafeSide = 1f;
        int volley;
        float volleyClock;
        bool pulsed;
        Vector3 goal;
        readonly Vector3[] picks = new Vector3[routeTries];
        readonly float[] worths = new float[routeTries];
        float lampPower;

        public override bool isBusy => phase.Value != 0;
        public override bool passesPlayers => phase.Value == leaving || phase.Value == arriving;

        protected override void Awake()
        {
            base.Awake();
            mover = GetComponent<NetworkTransform>();
            if (lamp != null) lampPower = lamp.intensity;
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (wait > 0f) wait -= dt;
            if (blinkWait > 0f) blinkWait -= dt;
            if (pulseWait > 0f) pulseWait -= dt;
            heat = Mathf.Max(0f, heat - dt * enemy.healthMax.Value * 0.05f);
            PlayerAgent target = enemy.target;
            if (phase.Value != 0)
            {
                Act(dt, target, position);
                return true;
            }
            if (target == null) return false;
            enemy.HoldAttack(1f);
            if (!enemy.isGrounded || enemy.isStaggered) return false;
            Vector3 offset = target.transform.position - position;
            float distance = Flat(offset).magnitude;
            bool sees = distance < castRange && Clear(Eye(position), target);
            if (sees && distance < pulseRange && Mathf.Abs(offset.y) < 2f && pulseWait <= 0f)
            {
                pulsed = false;
                Enter(pulsing);
                CryRpc(SfxId.SeerCharge, 0.7f, 1.5f);
                return true;
            }
            if (blinkWait <= 0f && (heat > enemy.healthMax.Value * blinkHurt || distance < pulseRange * 1.2f) && Blink(target, position)) return true;
            if (!sees) return false;
            enemy.Face(offset);
            if (wait <= 0f)
            {
                cracked = 0f;
                Enter(charging);
                return true;
            }
            strafe -= dt;
            if (strafe <= 0f)
            {
                strafe = Random.Range(0.9f, 2f);
                strafeSide = Random.value < 0.5f ? -1f : 1f;
            }
            Vector3 way = Flat(offset).normalized;
            Vector3 side = new Vector3(way.z, 0f, -way.x) * strafeSide;
            if (distance > keepRange.y) desired = (way + side * 0.35f).normalized * enemy.moveSpeed;
            else if (distance < keepRange.x) desired = (side - way * 0.7f).normalized * (enemy.moveSpeed * 0.8f);
            else desired = side * (enemy.moveSpeed * 0.45f);
            return true;
        }

        static Vector3 Eye(Vector3 position) => position + Vector3.up * 1.75f;

        static bool Clear(Vector3 eye, PlayerAgent target) => !Physics.Linecast(eye, target.transform.position + Vector3.up * 1.1f, Layers.worldMask | Layers.structureMask | Layers.defaultMask, QueryTriggerInteraction.Ignore);

        void Act(float dt, PlayerAgent target, Vector3 position)
        {
            if (target != null && phase.Value != stunned && phase.Value != leaving) enemy.Face(target.transform.position - position);
            switch (phase.Value)
            {
                case charging:
                    if (target == null || phaseClock > 0.35f && phaseClock < chargeTime * 0.6f && !Clear(Eye(position), target))
                    {
                        Enter(0);
                        wait = 0.6f;
                        return;
                    }
                    if (phaseClock < chargeTime) return;
                    volley = enemy.health01 < 0.5f ? 3 : 1;
                    volleyClock = 0f;
                    Enter(casting);
                    return;
                case casting:
                    volleyClock -= dt;
                    if (volley > 0 && volleyClock <= 0f)
                    {
                        volley--;
                        volleyClock = volleyGap;
                        phaseClock = 0f;
                        if (target != null) Cast(target, position);
                    }
                    if (volley > 0 || phaseClock < castRest) return;
                    Enter(0);
                    wait = Random.Range(castPause.x, castPause.y);
                    if (blinkWait <= 0f && target != null && Random.value < 0.6f) Blink(target, position);
                    return;
                case leaving:
                    if (phaseClock < leaveTime) return;
                    enemy.Halt();
                    enemy.Relocate(goal);
                    if (target != null) enemy.FaceNow(target.transform.position - goal);
                    if (mover != null) mover.Teleport(transform.position, transform.rotation, transform.localScale);
                    Enter(arriving);
                    return;
                case arriving:
                    if (phaseClock < arriveTime) return;
                    Enter(0);
                    wait = Mathf.Clamp(wait, 0.25f, 0.8f);
                    return;
                case stunned:
                    if (phaseClock < stunTime) return;
                    Enter(0);
                    wait = 1f;
                    blinkWait = Mathf.Min(blinkWait, 0.3f);
                    return;
                case pulsing:
                    if (!pulsed && phaseClock >= pulseTime * pulseContact) Pulse(position);
                    if (phaseClock < pulseTime) return;
                    Enter(0);
                    pulseWait = 5f;
                    blinkWait = 0f;
                    heat = enemy.healthMax.Value;
                    return;
            }
        }

        void Cast(PlayerAgent target, Vector3 position)
        {
            Vector3 start = orb != null ? orb.position : Eye(position) + enemy.facing * 0.3f;
            if (Physics.Linecast(Eye(position), start, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) start = Eye(position);
            Vector3 feet = target.transform.position;
            float flight = Vector3.Distance(start, feet) / boltSpeed;
            Vector3 aim = GroundBelow(feet + Vector3.ClampMagnitude(Flat(PlayerVelocity(target)) * (flight * 0.5f), 3f)) + Vector3.up * 0.25f;
            if (Physics.Linecast(start, aim, out RaycastHit wall, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) aim = wall.point + wall.normal * 0.15f;
            var path = new EnemyLobPath { from = start, to = aim, arch = 0f, seconds = Mathf.Max(0.18f, Vector3.Distance(start, aim) / boltSpeed) };
            EnemyLob.ServerQueue(aim, path.seconds, new EnemyLobImpact { radius = boltRadius, damage = boltDamage, knockback = boltKnock, source = DamageSource.Lightning, attackerId = enemy.attackerId });
            CastRpc(path);
        }

        void Pulse(Vector3 position)
        {
            pulsed = true;
            PulseRpc();
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (IsSheltered(player) || !player.isAlive) continue;
                Vector3 offset = player.transform.position - position;
                if (Flat(offset).magnitude > pulseRadius || Mathf.Abs(offset.y) > 2f || !enemy.Reaches(player)) continue;
                Vector3 push = Flat(offset).sqrMagnitude > 0.01f ? Flat(offset).normalized : enemy.facing;
                if (enemy.Hurt(player, pulseDamage, push, DamageSource.Lightning) && player.motor != null) player.motor.ServerKnock(push * pulseKnock + Vector3.up * 1.5f);
            }
        }

        bool Blink(PlayerAgent target, Vector3 position)
        {
            blinkWait = 1.2f;
            EnemyNav nav = Game.enemies.nav;
            if (!nav.Ready(position, enemy.bodySize)) return false;
            Vector3 prey = target.transform.position;
            for (int i = 0; i < routeTries; i++) worths[i] = float.MinValue;
            for (int i = 0; i < spotTries; i++)
            {
                Vector2 ring = Random.insideUnitCircle.normalized * Random.Range(blinkReach.x, blinkReach.y);
                Vector3 candidate = (i % 3 == 0 ? position : prey) + new Vector3(ring.x, 0f, ring.y);
                if (!nav.Sample(candidate, 1.4f, enemy.bodySize, out candidate)) continue;
                float gap = Planar(candidate, prey);
                float moved = Planar(candidate, position);
                if (gap < blinkReach.x || gap > castRange * 0.8f || moved < 3.5f || moved > longestBlink || Mathf.Abs(candidate.y - position.y) > 1.2f || NearestPlayer(candidate, blinkReach.x) != null || Sealed(candidate)) continue;
                if (!Clear(Eye(candidate), target) || Physics.CheckCapsule(candidate + Vector3.up * 0.7f, candidate + Vector3.up * 1.6f, 0.32f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) continue;
                Keep(candidate, moved * 0.3f - Vector3.Angle(target.transform.forward, Flat(candidate - prey)) * 0.02f - Mathf.Abs(gap - keepRange.y * 0.8f) + Random.Range(0f, 2f));
            }
            bool found = false;
            for (int i = 0; i < routeTries && worths[i] > float.MinValue && !found; i++)
            {
                NavRoute route = Walks(position, picks[i], Planar(position, picks[i]) * routeSlack + 6f);
                if (route == NavRoute.Busy)
                {
                    blinkWait = 0.06f;
                    return false;
                }
                found = route == NavRoute.Complete;
                if (found) goal = picks[i] + Vector3.up * 0.05f;
            }
            if (!found) return false;
            heat = 0f;
            blinkWait = blinkPause * Random.Range(0.85f, 1.3f);
            Enter(leaving);
            BlinkRpc(position, goal);
            return true;
        }

        void Keep(Vector3 candidate, float worth)
        {
            for (int i = 0; i < routeTries; i++)
            {
                if (worth <= worths[i]) continue;
                for (int k = routeTries - 1; k > i; k--)
                {
                    worths[k] = worths[k - 1];
                    picks[k] = picks[k - 1];
                }
                worths[i] = worth;
                picks[i] = candidate;
                return;
            }
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            amount = base.ServerFilterDamage(info, amount);
            if (phase.Value == leaving) return amount * 0.35f;
            if (phase.Value == stunned) return amount * 1.35f;
            heat += amount;
            if (phase.Value != charging || !info.critical && !enemy.IsHeadshot(info.point)) return amount;
            cracked += amount;
            if (cracked < enemy.healthMax.Value * breakHurt || amount >= enemy.health.Value) return amount;
            Enter(stunned);
            ShatterRpc();
            return amount * 1.35f;
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void CastRpc(EnemyLobPath path)
        {
            if (castVfx != null) Vfx.Spawn(castVfx, path.from, Quaternion.LookRotation(path.to - path.from));
            Sfx.PlayAt(SfxId.SeerCast, path.from, 1f, Random.Range(0.96f, 1.05f));
            Telegraph(BossTelegraphShape.Circle, path.to, boltRadius, path.seconds, tone);
            if (body != null) body.Play("disparo", 0.05f);
            if (boltPrefab == null) return;
            GameObject bolt = Pools.Spawn(boltPrefab, path.from, Quaternion.identity);
            if (bolt != null && bolt.TryGetComponent(out EnemyLobVisual visual)) visual.Launch(path);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void BlinkRpc(Vector3 from, Vector3 to)
        {
            if (blinkVfx != null)
            {
                Vfx.Spawn(blinkVfx, from + Vector3.up * 1.15f, transform.rotation);
                Vfx.Spawn(blinkVfx, to + Vector3.up * 1.15f, transform.rotation);
            }
            Sfx.PlayAt(SfxId.SeerBlink, from + Vector3.up, 0.8f, Random.Range(0.95f, 1.05f));
            Sfx.PlayAt(SfxId.SeerBlink, to + Vector3.up, 1f, Random.Range(1.05f, 1.15f));
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void PulseRpc()
        {
            if (pulseVfx != null) Vfx.Spawn(pulseVfx, transform.position + Vector3.up * 0.9f, Quaternion.identity);
            Sfx.PlayAt(SfxId.SeerBurst, enemy.center, 1f, 0.85f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void ShatterRpc()
        {
            Vector3 at = orb != null ? orb.position : enemy.center;
            if (shatterVfx != null) Vfx.Spawn(shatterVfx, at, Quaternion.identity);
            Sfx.PlayAt(SfxId.SeerBurst, at, 1f, 1.25f);
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => phase.Value != 0 ? EnemyAnim.Idle : next;

        protected override void ShowPhase(byte value)
        {
            if (look.isDead) return;
            switch (value)
            {
                case charging:
                    body.Play("carga", 0.12f, body.Length("carga") / chargeTime);
                    if (orb != null) Sfx.PlayAt(SfxId.SeerCharge, orb.position, 0.9f, 1.2f / chargeTime);
                    if (chargeVfx != null && orb != null) Vfx.Spawn(chargeVfx, orb.position, Quaternion.identity, 1f, orb);
                    break;
                case leaving:
                    body.Play("sumir", 0.05f, body.Length("sumir") / leaveTime);
                    break;
                case arriving:
                    body.Play("surgir", 0f, body.Length("surgir") / arriveTime);
                    body.Untangle();
                    break;
                case stunned:
                    body.Play("tonto", 0.06f, body.Length("tonto") / stunTime);
                    break;
                case pulsing:
                    body.Play("pulso", 0.08f, body.Length("pulso") / pulseTime);
                    break;
                case 0:
                    if (!body.Plays("disparo")) body.Stop(0.18f);
                    break;
            }
        }

        protected override void Behold(float dt)
        {
            PlayerAgent near = NearestPlayer(transform.position, 24f);
            byte now = phase.Value;
            body.gazeWeight = near != null && (now == 0 || now == charging || now == casting) ? now == 0 ? 1f : 0.6f : 0f;
            if (near != null) body.gazePoint = near.eyePosition;
        }

        protected override void Move(float dt)
        {
            byte now = phase.Value;
            float gone = now == leaving ? Mathf.Clamp01((phaseAge / leaveTime - 0.35f) / 0.6f) : now == arriving ? 1f - Mathf.Clamp01(phaseAge / (arriveTime * 0.45f)) : 0f;
            gone *= gone;
            look.poseScale = new Vector3(Mathf.Lerp(1f, 0.02f, gone), Mathf.Lerp(1f, 1.25f, gone), Mathf.Lerp(1f, 0.02f, gone));
            float power = now == charging ? 1f + 1.5f * Mathf.Clamp01(phaseAge / chargeTime) + Mathf.Sin(Time.time * 42f) * 0.12f : now == stunned ? 0.35f + Mathf.PerlinNoise(Time.time * 14f, 3f) * 0.6f : now == leaving || now == arriving ? 1.8f : 1f + Mathf.Sin(Time.time * 2.6f) * 0.12f;
            body.shine = power;
            if (lamp != null) lamp.intensity = lampPower * power * (1f - gone * 0.6f);
            if (body.Plays("disparo") && body.actTime01 >= 1f) body.Stop(0.15f);
            if (orb != null) TrackHead(orb, Vector3.zero);
        }

        protected override void Marked(string mark)
        {
            if (mark == "joelho") Sfx.PlayAt(fallSound, transform.position, 0.45f, 1.2f);
            else base.Marked(mark);
        }

        protected override float DyingShine() => look.deathSeconds < burstTime ? 1f + look.deathSeconds / burstTime * 2f : Mathf.Clamp01(0.5f - (look.deathSeconds - burstTime) * 0.4f);

        protected override void Perish(float dt)
        {
            base.Perish(dt);
            float left = 1f - Mathf.Clamp01(look.deathSeconds / burstTime);
            if (lamp == null || !lamp.enabled) return;
            lamp.intensity = lampPower * (1f + (1f - left) * 1.6f);
            if (left > 0f) return;
            lamp.enabled = false;
            if (shatterVfx != null && orb != null) Vfx.Spawn(shatterVfx, orb.position, Quaternion.identity, 1.5f);
        }
    }
}
