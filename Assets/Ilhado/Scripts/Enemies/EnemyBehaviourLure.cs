using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    [RequireComponent(typeof(UndeadBody))]
    public class EnemyBehaviourLure : EnemyBehaviour
    {
        const byte luring = 1;
        const byte snuffing = 2;
        const byte leaping = 3;
        const byte landing = 4;
        const byte flaring = 5;
        const byte dazed = 6;
        const byte fleeing = 7;
        const byte shattered = 16;

        static readonly int emissionId = Shader.PropertyToID("_EmissionColor");

        public float springRange = 5.4f;
        public float backOffRange = 11.5f;
        public float backOffSpeed = 1.15f;
        public float snuffTime = 0.72f;
        public Vector2 leapRange = new Vector2(2.6f, 8.2f);
        public Vector2 leapPause = new Vector2(4.5f, 7f);
        public float leapSpeed = 13.5f;
        public float leapArch = 0.7f;
        public float leapDamage = 30f;
        public float landTime = 1.05f;
        public Vector2 huntTime = new Vector2(6f, 9f);
        public float flareTime = 1f;
        public float flareMoment = 0.78f;
        public float flareRange = 13f;
        public float fleeTime = 5.5f;
        public float fleeSpeed = 1.35f;
        public float dazeTime = 2.6f;
        public float lampWound = 2f;
        public float lampRadius = 0.3f;
        public Transform[] stalk = new Transform[0];
        public Transform lamp;
        public Renderer bulb;
        public Light glow;
        public ParticleSystem halo;
        public GameObject shatterVfx;
        public GameObject flareVfx;

        UndeadBody body;
        SphereCollider headShell;
        MaterialPropertyBlock block;
        static readonly Vector3 skull = new Vector3(0f, 0.25f, 0.1f);

        Vector3 swing;
        Vector3 swingSpeed;
        Vector3 lastVelocity;
        Vector3 from;
        Vector3 to;
        Vector3 hidePoint;
        float headRadius;
        float leapSeconds = 0.4f;
        float leapWait = 3f;
        float huntClock;
        float bored;
        float humTimer = 1.5f;
        float cryTimer;
        float power;
        float run;
        bool woken;
        bool flashed;
        bool wounded;

        byte act => (byte)(phase.Value & 15);
        bool broken => phase.Value >= shattered;

        public override bool isBusy => act != 0;
        public override bool passesPlayers => act == leaping;

        protected override void Awake()
        {
            base.Awake();
            body = GetComponent<UndeadBody>();
            headShell = enemy.headHit as SphereCollider;
            headRadius = enemy.headRadius;
            block = new MaterialPropertyBlock();
        }

        public override void Enlarge(float scale)
        {
            leapDamage *= scale * 0.8f;
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            phase.OnValueChanged += OnPhase;
            body.Dress(enemy);
            power = act == luring ? 1f : 0f;
        }

        public override void OnNetworkDespawn()
        {
            phase.OnValueChanged -= OnPhase;
            base.OnNetworkDespawn();
        }

        public override void ServerBegin()
        {
            woken = false;
            wounded = false;
            bored = 0f;
            Enter(luring);
        }

        void Step(byte value) => Enter((byte)(value | (broken ? shattered : 0)));

        void OnPhase(byte previous, byte current)
        {
            byte now = (byte)(current & 15);
            if (now == snuffing && (previous & 15) == luring) Sfx.PlayAt(SfxId.LureOut, lamp.position, 1f, Random.Range(0.95f, 1.05f));
            if (previous >= shattered || current < shattered) return;
            Sfx.PlayAt(SfxId.PortholeBreak, lamp.position, 0.8f, 1.35f);
            if (LocalNear(60f)) BossFx.Spawn(shatterVfx, lamp.position, Quaternion.identity, 1f);
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (leapWait > 0f) leapWait -= dt;
            if (cryTimer > 0f) cryTimer -= dt;
            PlayerAgent target = enemy.target;
            switch (act)
            {
                case luring:
                    desired = Lure(dt, position);
                    return true;
                case snuffing:
                    if (target != null) enemy.Face(target.transform.position - position);
                    if (phaseClock < snuffTime) return true;
                    if (target != null && Planar(target.transform.position, position) <= leapRange.y + 1.5f && enemy.Reaches(target)) Launch(target, position);
                    else Hunt();
                    return true;
                case leaping:
                    return true;
                case landing:
                    if (phaseClock >= landTime) Hunt();
                    return true;
                case flaring:
                    if (target != null) enemy.Face(target.transform.position - position);
                    if (!flashed && phaseClock >= flareTime * flareMoment) Flash();
                    if (phaseClock >= flareTime) Flee(position);
                    return true;
                case dazed:
                    if (phaseClock >= dazeTime) Hunt();
                    return true;
                case fleeing:
                    desired = Run(dt, position);
                    return true;
            }
            if (huntClock > 0f) huntClock -= dt;
            if (target == null)
            {
                if (!broken && huntClock <= 0f && !enemy.isAlerted && !enemy.isLeaving) Step(luring);
                return false;
            }
            if (enemy.isStaggered) return false;
            float distance = Planar(target.transform.position, position);
            bool sees = Mathf.Abs(target.transform.position.y - position.y) < 2.4f && enemy.Reaches(target);
            if (sees && leapWait <= 0f && distance > leapRange.x && distance < leapRange.y && enemy.isGrounded)
            {
                Step(snuffing);
                CryRpc(SfxId.LureScream, 0.9f, Random.Range(1f, 1.1f));
                return true;
            }
            if (broken || huntClock > 0f || !sees || distance < 2.2f || distance > flareRange) return false;
            flashed = false;
            Step(flaring);
            CryRpc(SfxId.LureHum, 1f, 1.7f);
            return true;
        }

        void Hunt()
        {
            huntClock = Random.Range(huntTime.x, huntTime.y);
            bored = 0f;
            Step(0);
        }

        Vector3 Lure(float dt, Vector3 position)
        {
            PlayerAgent near = NearestSeen(position, 22f, 2.4f);
            if (near == null) near = NearestPlayer(position, 22f);
            if (woken) near = enemy.target != null ? enemy.target : near;
            if (near == null || IsSheltered(near))
            {
                bored = 0f;
                return Vector3.zero;
            }
            Vector3 offset = near.transform.position - position;
            float distance = Flat(offset).magnitude;
            bool level = Mathf.Abs(offset.y) < 2.4f;
            bool sees = level && enemy.Reaches(near);
            if (sees) enemy.Face(offset);
            if (sees && (distance <= springRange || woken))
            {
                enemy.Pursue(near);
                woken = false;
                Step(snuffing);
                CryRpc(SfxId.LureScream, 1f, Random.Range(0.94f, 1.02f));
                return Vector3.zero;
            }
            if (enemy.target != null || woken) bored += dt;
            if (bored > 9f)
            {
                woken = false;
                Hunt();
                return Vector3.zero;
            }
            if (!sees || distance > backOffRange) return Vector3.zero;
            Vector3 away = -Flat(offset).normalized;
            if (!Game.enemies.nav.Sample(position + away * 2f, 0.7f, enemy.bodySize, out Vector3 behind) || Mathf.Abs(behind.y - position.y) > 0.8f) return Vector3.zero;
            return Flat(behind - position).normalized * backOffSpeed;
        }

        void Launch(PlayerAgent target, Vector3 position)
        {
            from = position;
            Vector3 feet = target.transform.position;
            leapSeconds = Mathf.Clamp(Vector3.Distance(feet, from) / leapSpeed, 0.26f, 0.7f);
            Vector3 lead = Vector3.ClampMagnitude(Flat(PlayerVelocity(target)) * (leapSeconds * 0.45f), 2f);
            to = GroundBelow(feet + lead + Flat(feet - from).normalized * 0.4f) + Vector3.up * 0.06f;
            leapWait = Random.Range(leapPause.x, leapPause.y);
            Step(leaping);
        }

        public override bool ServerMove(float dt, Vector3 position, Vector3 desired)
        {
            if (act != leaping) return false;
            float t = Mathf.Clamp01(phaseClock / leapSeconds);
            Vector3 goal = Vector3.Lerp(from, to, t) + Vector3.up * (4f * leapArch * t * (1f - t));
            enemy.Face(to - from);
            CollisionFlags touched = enemy.Glide((goal - position) / Mathf.Max(dt, 0.0001f), dt);
            PlayerAgent near = NearestPlayer(transform.position, 1.75f);
            if (near != null && !IsSheltered(near) && Mathf.Abs(near.transform.position.y - transform.position.y) < 1.8f && enemy.Reaches(near))
            {
                Vector3 push = Flat(to - from).normalized;
                if (enemy.Hurt(near, leapDamage, push, DamageSource.Melee))
                {
                    near.vitals.ApplySlow(35f, 1.2f);
                    if (near.motor != null) near.motor.ServerKnock(push * 3.5f + Vector3.up * 1.4f);
                }
                CryRpc(SfxId.DrownedAttack, 1f, 0.7f);
                Land();
                return true;
            }
            if (t >= 1f || (touched & CollisionFlags.Sides) != 0 && phaseClock > 0.12f) Land();
            return true;
        }

        void Land()
        {
            enemy.Halt();
            Step(landing);
        }

        void Flash()
        {
            flashed = true;
            Vector3 origin = enemy.center + Vector3.up * (enemy.height * 0.35f);
            FlareRpc();
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player)) continue;
                Vector3 offset = origin - player.eyePosition;
                float distance = offset.magnitude;
                if (distance > flareRange || Physics.Linecast(player.eyePosition, origin, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) continue;
                float angle = Vector3.Angle(Flat(player.transform.forward), Flat(offset));
                if (angle > 85f) continue;
                float amount = Mathf.Lerp(1f, 0.45f, distance / flareRange) * Mathf.Lerp(1f, 0.35f, Mathf.Clamp01((angle - 35f) / 50f));
                BlindRpc(amount, RpcTarget.Single(player.OwnerClientId, RpcTargetUse.Temp));
            }
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void FlareRpc()
        {
            power = 6f;
            Sfx.PlayAt(SfxId.LureOut, lamp.position, 1f, 1.5f);
            if (LocalNear(60f)) BossFx.Spawn(flareVfx, lamp.position, Quaternion.identity, 1f);
        }

        [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
        void BlindRpc(float amount, RpcParams rpcParams)
        {
            HudGlare.Flash(amount);
        }

        void Flee(Vector3 position)
        {
            hidePoint = position;
            float best = float.MinValue;
            for (int i = 0; i < 12; i++)
            {
                float angle = (i + Random.value) * 30f;
                Vector3 candidate = position + Quaternion.Euler(0f, angle, 0f) * Vector3.forward * Random.Range(8f, 15f);
                if (!Game.enemies.nav.Sample(candidate, 2f, enemy.bodySize, out Vector3 snapped) || Mathf.Abs(snapped.y - position.y) > 1.5f) continue;
                PlayerAgent near = NearestPlayer(snapped, 40f);
                float score = near != null ? Mathf.Min(Planar(near.transform.position, snapped), 18f) : 18f;
                if (near != null && Physics.Linecast(near.eyePosition, snapped + Vector3.up * 1.5f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) score += 7f;
                if (score <= best) continue;
                best = score;
                hidePoint = snapped;
            }
            Step(fleeing);
        }

        Vector3 Run(float dt, Vector3 position)
        {
            if (phaseClock < fleeTime && Planar(position, hidePoint) > 1.1f)
            {
                Vector3 step = enemy.Guide(position, hidePoint, dt);
                enemy.Face(step);
                return step * (enemy.moveSpeed * fleeSpeed);
            }
            woken = false;
            bored = 0f;
            leapWait = 0f;
            Step(luring);
            return Vector3.zero;
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            bool lit = act == luring || act == flaring;
            woken = true;
            if (cryTimer <= 0f && enemy.health.Value > amount)
            {
                cryTimer = Random.Range(1.4f, 2.6f);
                CryRpc(SfxId.DrownedIdle, 0.9f, Random.Range(0.72f, 0.82f));
            }
            if (!lit || !info.critical || broken) return amount;
            amount *= lampWound;
            if (enemy.health.Value <= amount) return amount;
            woken = false;
            bool last = wounded;
            wounded = true;
            Enter(last ? (byte)(dazed | shattered) : dazed);
            CryRpc(SfxId.PortholeCrack, 1f, 1.25f);
            CryRpc(SfxId.LureScream, 0.9f, 1.3f);
            return amount;
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => act == 0 || act == fleeing ? next : EnemyAnim.Idle;

        protected override void ShowPhase(byte value) => look.muted = (value & 15) == luring;

        protected override void Animate(float dt)
        {
            byte now = act;
            if (look.isDead)
            {
                body.Fall(dt);
                Light(0f, dt * 0.35f);
                Dangle(dt, new Vector3(-20f, 0f, 14f), new Vector3(30f, 0f, 20f), new Vector3(24f, 0f, 10f));
                return;
            }
            float speed01 = Mathf.Clamp01(look.planarVelocity.magnitude / Mathf.Max(0.1f, enemy.moveSpeed));
            run = Mathf.MoveTowards(run, speed01 > 0.5f ? 1f : 0f, dt * 3f);
            UndeadPose pose = body.Walk(speed01, 0.35f + run * 0.3f);
            pose.jaw.x += 6f;
            pose.head.z *= 0.4f;
            var first = new Vector3(-84f, 0f, 0f);
            var second = new Vector3(-54f, 0f, 0f);
            var third = new Vector3(-22f, 0f, 0f);
            float shine = 0f;
            float sharpness = look.strike01 > 0f ? 30f : 13f;
            switch (now)
            {
                case luring:
                    Bait(ref pose, speed01);
                    first = new Vector3(10f, Mathf.Sin(Time.time * 0.7f + body.seed) * 10f, 0f);
                    second = new Vector3(-4f, 0f, 0f);
                    third = new Vector3(-12f, 0f, 0f);
                    shine = 1f;
                    sharpness = 7f;
                    Hum(dt);
                    break;
                case snuffing:
                    Gape(ref pose, Mathf.Clamp01(phaseAge / snuffTime));
                    body.Blaze(Mathf.Clamp01(phaseAge / snuffTime * 2f));
                    sharpness = 16f;
                    break;
                case leaping:
                    Pounce(ref pose);
                    body.Blaze(1f);
                    first.x = -98f;
                    sharpness = 30f;
                    break;
                case landing:
                    float hold = Mathf.Clamp01(1.3f - phaseAge / landTime);
                    UndeadPose low = UndeadPose.Crouch(body.side);
                    low.jaw.x = phaseAge < 0.12f ? 50f : 2f;
                    pose = UndeadPose.Mix(pose, low, hold);
                    sharpness = phaseAge < 0.12f ? 40f : 11f;
                    break;
                case flaring:
                    float charge = Mathf.Clamp01(phaseAge / (flareTime * flareMoment));
                    Raise(ref pose, charge);
                    first = new Vector3(18f, 0f, 0f);
                    second = new Vector3(-10f + Mathf.Sin(Time.time * 41f) * 4f * charge, 0f, Mathf.Sin(Time.time * 37f) * 4f * charge);
                    third = new Vector3(14f, 0f, 0f);
                    shine = Mathf.Repeat(phaseAge * (4f + charge * 9f), 1f) < 0.45f ? 0.25f : 0.5f + charge * 1.2f;
                    sharpness = 14f;
                    break;
                case dazed:
                    Reel(ref pose);
                    first = new Vector3(34f, 0f, Mathf.Sin(Time.time * 9f) * 16f);
                    second = new Vector3(40f, 0f, 0f);
                    third = new Vector3(20f, 0f, 0f);
                    shine = !broken && Mathf.PerlinNoise(Time.time * 17f, body.seed) > 0.55f ? 0.7f : 0f;
                    sharpness = 12f;
                    break;
            }
            if (now == 0) body.Swipe(ref pose, look.windup01, look.strike01);
            body.Flinch(ref pose);
            if (now == luring || now == fleeing) body.Doze();
            body.Show(pose, sharpness, dt);
            Light(broken ? 0f : shine, dt);
            Dangle(dt, first, second, third);
            Target(now);
        }

        void Target(byte now)
        {
            bool lit = !broken && (now == luring || now == flaring);
            enemy.headCenter = lit ? transform.InverseTransformPoint(lamp.position) : transform.InverseTransformPoint(body.head.TransformPoint(skull));
            enemy.headRadius = lit ? lampRadius : headRadius;
            if (headShell == null) return;
            headShell.center = enemy.headCenter;
            headShell.radius = enemy.headRadius * 0.96f;
        }

        void Light(float goal, float dt)
        {
            float flicker = goal > 0f ? 0.9f + 0.1f * Mathf.PerlinNoise(Time.time * 3.1f, body.seed) - (Mathf.PerlinNoise(Time.time * 6f, body.seed + 9f) > 0.8f ? 0.35f : 0f) : 0f;
            power = Mathf.MoveTowards(power, goal * flicker, dt * (power > goal * flicker + 1f ? 14f : 9f));
            bool shown = power > 0.01f;
            if (glow.enabled != shown) glow.enabled = shown;
            glow.intensity = power * 4.2f;
            if (halo != null)
            {
                bool bright = power > 0.3f;
                if (bright && !halo.isPlaying) halo.Play();
                else if (!bright && halo.isPlaying) halo.Stop(false, ParticleSystemStopBehavior.StopEmitting);
            }
            bulb.GetPropertyBlock(block);
            block.SetColor(emissionId, Color.white * (power * 2.6f + 0.02f));
            bulb.SetPropertyBlock(block);
        }

        void Dangle(float dt, Vector3 first, Vector3 second, Vector3 third)
        {
            if (stalk.Length < 3) return;
            float step = Mathf.Min(dt, 0.04f);
            Vector3 velocity = transform.InverseTransformDirection(look.planarVelocity);
            Vector3 jolt = step > 0f ? Vector3.ClampMagnitude((velocity - lastVelocity) / step, 26f) : Vector3.zero;
            lastVelocity = velocity;
            swingSpeed += (-swing * 62f - swingSpeed * 6.5f + new Vector3(-jolt.z, 0f, jolt.x) * 12f) * step;
            swing = Vector3.ClampMagnitude(swing + swingSpeed * step, 34f);
            float blend = 1f - Mathf.Exp(-9f * dt);
            stalk[0].localRotation = Quaternion.Slerp(stalk[0].localRotation, Quaternion.Euler(first + swing * 0.3f), blend);
            stalk[1].localRotation = Quaternion.Slerp(stalk[1].localRotation, Quaternion.Euler(second + swing * 0.5f), blend);
            stalk[2].localRotation = Quaternion.Slerp(stalk[2].localRotation, Quaternion.Euler(third + swing * 0.8f), blend);
            lamp.rotation = Quaternion.Slerp(lamp.rotation, transform.rotation * Quaternion.Euler(swing * 1.2f), blend);
        }

        void Hum(float dt)
        {
            humTimer -= dt;
            if (humTimer > 0f) return;
            humTimer = Random.Range(6.5f, 11f);
            if (LocalNear(46f)) Sfx.PlayAt(SfxId.LureHum, lamp.position, 0.8f, Random.Range(0.97f, 1.03f));
        }

        void Bait(ref UndeadPose pose, float speed01)
        {
            float breath = Mathf.Sin(Time.time * 1.3f + body.seed);
            float sway = Mathf.Sin(Time.time * 0.55f + body.seed);
            UndeadPose still = pose;
            still.hips = new Vector3(24f, 0f, sway * 2f);
            still.torso = new Vector3(20f + breath, sway * 3f, 0f);
            still.chest = new Vector3(18f + breath * 1.5f, sway * 4f, 0f);
            still.head = new Vector3(-30f, sway * -6f, 6f * body.side);
            still.jaw = new Vector3(-15f, 0f, 0f);
            still.armL = new Vector3(-52f, 0f, -12f);
            still.armR = new Vector3(-48f, 0f, 12f);
            still.foreL = new Vector3(-88f - breath * 3f, 0f, 0f);
            still.foreR = new Vector3(-94f + breath * 3f, 0f, 0f);
            still.handL = still.handR = new Vector3(40f, 0f, 0f);
            still.gripL = 0.3f + breath * 0.15f;
            still.gripR = 0.3f - breath * 0.15f;
            if (speed01 < 0.05f)
            {
                still.legL = new Vector3(-66f, -6f, -6f);
                still.shinL = new Vector3(52f, 0f, 0f);
                still.footL = new Vector3(-10f, 0f, 0f);
                still.legR = new Vector3(-52f, 6f, 6f);
                still.shinR = new Vector3(56f, 0f, 0f);
                still.footR = new Vector3(-28f, 0f, 0f);
            }
            pose = still;
        }

        void Gape(ref UndeadPose pose, float t)
        {
            float w = 1f - (1f - t) * (1f - t);
            float shake = Mathf.Sin(Time.time * 44f) * 3f * t;
            UndeadPose open = pose;
            open.hips = new Vector3(34f, 0f, 0f);
            open.torso = new Vector3(4f, 0f, 0f);
            open.chest = new Vector3(-6f + shake, 0f, shake);
            open.head = new Vector3(-34f, 0f, shake);
            open.jaw = new Vector3(52f, 0f, 0f);
            open.armL = new Vector3(-70f, 0f, -62f);
            open.armR = new Vector3(-70f, 0f, 62f);
            open.foreL = open.foreR = new Vector3(-62f, 0f, 0f);
            open.gripL = open.gripR = -0.4f;
            open.legL = new Vector3(-92f, -6f, -8f);
            open.shinL = new Vector3(66f, 0f, 0f);
            open.footL = new Vector3(-10f, 0f, 0f);
            open.legR = new Vector3(-70f, 6f, 8f);
            open.shinR = new Vector3(72f, 0f, 0f);
            open.footR = new Vector3(-34f, 0f, 0f);
            pose = UndeadPose.Mix(pose, open, w);
        }

        void Pounce(ref UndeadPose pose)
        {
            pose.ground = 0f;
            pose.offset = Vector3.zero;
            pose.hips = new Vector3(58f, 0f, 0f);
            pose.torso = new Vector3(-4f, 0f, 0f);
            pose.chest = new Vector3(-10f, 0f, 0f);
            pose.head = new Vector3(-40f, 0f, 0f);
            pose.jaw = new Vector3(60f, 0f, 0f);
            pose.armL = new Vector3(-140f, 0f, -30f);
            pose.armR = new Vector3(-140f, 0f, 30f);
            pose.foreL = pose.foreR = new Vector3(-24f, 0f, 0f);
            pose.handL = pose.handR = new Vector3(24f, 0f, 0f);
            pose.gripL = pose.gripR = -0.4f;
            pose.legL = new Vector3(4f, 0f, -8f);
            pose.legR = new Vector3(-20f, 0f, 8f);
            pose.shinL = new Vector3(20f, 0f, 0f);
            pose.shinR = new Vector3(44f, 0f, 0f);
            pose.footL = pose.footR = new Vector3(30f, 0f, 0f);
        }

        void Raise(ref UndeadPose pose, float w)
        {
            float shake = Mathf.Sin(Time.time * 40f) * 2.4f * w;
            UndeadPose tall = pose;
            tall.hips = new Vector3(22f, 0f, 0f);
            tall.torso = new Vector3(6f, 0f, 0f);
            tall.chest = new Vector3(-4f + shake, 0f, shake);
            tall.head = new Vector3(-16f, 0f, 0f);
            tall.legL = new Vector3(-60f, -6f, -10f);
            tall.shinL = new Vector3(46f, 0f, 0f);
            tall.footL = new Vector3(-10f, 0f, 0f);
            tall.legR = new Vector3(-48f, 6f, 10f);
            tall.shinR = new Vector3(50f, 0f, 0f);
            tall.footR = new Vector3(-26f, 0f, 0f);
            tall.jaw = new Vector3(-10f + 40f * w, 0f, 0f);
            tall.armL = new Vector3(-20f, 0f, -70f);
            tall.armR = new Vector3(-20f, 0f, 70f);
            tall.foreL = tall.foreR = new Vector3(-50f, 0f, 0f);
            tall.gripL = tall.gripR = -0.3f;
            pose = UndeadPose.Mix(pose, tall, w);
        }

        void Reel(ref UndeadPose pose)
        {
            float sway = Mathf.Sin(Time.time * 5.2f);
            float w = Mathf.Clamp01(phaseAge * 6f) * Mathf.Clamp01((dazeTime - phaseAge) * 3f);
            UndeadPose hurt = UndeadPose.Crouch(body.side);
            hurt.chest = new Vector3(26f, sway * 14f, sway * 8f);
            hurt.head = new Vector3(20f, sway * 24f, 14f);
            hurt.jaw = new Vector3(26f + sway * 14f, 0f, 0f);
            hurt.armL = new Vector3(-128f, 40f, 10f);
            hurt.armR = new Vector3(-120f, -40f, -10f);
            hurt.foreL = hurt.foreR = new Vector3(-104f, 0f, 0f);
            hurt.gripL = hurt.gripR = 0.8f;
            pose = UndeadPose.Mix(pose, hurt, w);
        }
    }
}
