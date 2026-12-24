using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class EnemyBehaviourDrillCrab : EnemyBehaviour
    {
        const byte dormant = 1;
        const byte sinking = 2;
        const byte tunnelling = 3;
        const byte warning = 4;
        const byte erupting = 5;
        const byte revving = 6;
        const byte charging = 7;
        const byte stuck = 8;
        const byte braking = 9;
        const int wallMask = Layers.worldMask | Layers.structureMask;

        public float wakeRange = 8.5f;
        public float sinkTime = 1f;
        public float tunnelSpeed = 5.6f;
        public float maxTunnel = 7f;
        public float triggerRange = 1.1f;
        public float warnTime = 1.05f;
        public float eruptTime = 0.9f;
        public float eruptRadius = 2.3f;
        public float eruptDamage = 34f;
        public Vector2 digRange = new Vector2(4.5f, 26f);
        public Vector2 digPause = new Vector2(11f, 16f);
        public Vector2 chargeRange = new Vector2(3.5f, 13f);
        public Vector2 chargePause = new Vector2(5f, 8f);
        public float revTime = 1.05f;
        public float chargeSpeed = 11.5f;
        public float chargeTime = 1.25f;
        public float chargeDamage = 40f;
        public float chargeTurn = 0.5f;
        public float stuckTime = 3.4f;
        public float brakeTime = 0.7f;
        public float armour = 0.5f;
        public float openWound = 1.45f;
        public float sinkDepth = 1.75f;
        public Color dangerColor = new Color(1f, 0.62f, 0.2f, 1f);
        public Vector3 drillAxis = Vector3.forward;
        public Transform drill;
        public Transform drillArm;
        public Transform drillFore;
        public Transform clawArm;
        public Transform clawFore;
        public Transform claw;
        public Transform shell;
        public Transform mound;
        public ParticleSystem trail;
        public ParticleSystem sparks;
        public ParticleSystem steam;
        public GameObject burstVfx;
        public GameObject crashVfx;
        public GameObject clangVfx;

        readonly HashSet<ulong> struck = new HashSet<ulong>();

        CharacterController controller;
        Collider[] shells;
        SoundLoop grind;
        Vector3 chargeDirection;
        float baseHeight;
        float baseRadius;
        float digWait = 5f;
        float chargeWait = 2f;
        float clangTimer;
        float spin;
        float spinAngle;
        float rumbleTimer;
        float calm;
        float crawlTimer;
        Vector3 crawlMark;
        bool woken;
        bool erupted;

        public bool isBuried => phase.Value == dormant || phase.Value == tunnelling || phase.Value == warning;
        public override bool passesPlayers => isBuried || phase.Value == sinking || phase.Value == erupting || phase.Value == charging;

        protected override void Awake()
        {
            base.Awake();
            controller = GetComponent<CharacterController>();
            Slim(0.54f, 1.75f);
            shells = GetComponentsInChildren<Collider>(true);
            baseHeight = controller.height;
            baseRadius = controller.radius;
        }

        public override void Enlarge(float scale)
        {
            eruptRadius *= scale * 0.85f;
            sinkDepth *= scale;
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            phase.OnValueChanged += OnPhase;
            Adapt(phase.Value);
            if (IsServer && Game.world != null && Game.world.map != null) enemy.lootTableId = Game.world.map.id + "_" + PoiDeadZone.caseTable;
        }

        public override void OnNetworkDespawn()
        {
            phase.OnValueChanged -= OnPhase;
            base.OnNetworkDespawn();
        }

        public override void ServerBegin()
        {
            woken = false;
            Enter(dormant);
        }

        void OnPhase(byte previous, byte current)
        {
            Adapt(current);
            if (current == sinking) Burst(burstVfx, 0.7f, 10f, 0.2f);
            if (current == erupting)
            {
                Burst(burstVfx, 1.15f, 24f, 0.55f);
                Sfx.PlayAt(SfxId.DrillBurst, transform.position, 1f, Random.Range(0.95f, 1.05f));
            }
            if (current != stuck) return;
            Vector3 tip = drill != null ? drill.position + transform.forward * 0.9f : transform.position + transform.forward + Vector3.up;
            Sfx.PlayAt(SfxId.DrillBurst, tip, 0.9f, 1.25f);
            Sfx.PlayAt(SfxId.AnchorSlam, tip, 0.7f, 1.3f);
            if (LocalNear(70f)) BossFx.Spawn(crashVfx, tip, transform.rotation, 1f);
            BossFx.Shake(tip, 24f, 0.45f);
        }

        void Burst(GameObject vfx, float scale, float reach, float shake)
        {
            if (LocalNear(70f)) BossFx.Spawn(vfx, transform.position + Vector3.up * 0.1f, Quaternion.identity, scale);
            BossFx.Shake(transform.position, reach, shake);
        }

        void Adapt(byte value)
        {
            if (!enemy.isAlive) return;
            bool buried = isBuried;
            for (int i = 0; i < shells.Length; i++) if (shells[i] != null && shells[i] != controller) shells[i].enabled = !buried;
            controller.radius = buried ? 0.3f : baseRadius;
            controller.height = buried ? 0.62f : baseHeight;
            controller.center = Vector3.up * (controller.height * 0.5f);
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (digWait > 0f) digWait -= dt;
            if (chargeWait > 0f) chargeWait -= dt;
            if (clangTimer > 0f) clangTimer -= dt;
            PlayerAgent target = enemy.target;
            switch (phase.Value)
            {
                case dormant:
                    Wait(position);
                    return true;
                case sinking:
                    enemy.Halt();
                    if (phaseClock < sinkTime) return true;
                    crawlTimer = 0f;
                    crawlMark = position;
                    Enter(target != null ? tunnelling : dormant);
                    return true;
                case tunnelling:
                    desired = Tunnel(target, position, dt);
                    return true;
                case warning:
                    if (phaseClock < warnTime) return true;
                    erupted = false;
                    Enter(erupting);
                    return true;
                case erupting:
                    if (target != null) enemy.Face(target.transform.position - position);
                    if (!erupted && phaseClock >= 0.06f) Erupt(position);
                    if (phaseClock < eruptTime) return true;
                    chargeWait = Mathf.Max(chargeWait, 1.2f);
                    Enter(0);
                    return true;
                case revving:
                    if (target != null) enemy.Face(target.transform.position - position);
                    if (phaseClock < revTime) return true;
                    chargeDirection = target != null ? Flat(target.transform.position + Flat(PlayerVelocity(target)) * 0.18f - position).normalized : enemy.facing;
                    struck.Clear();
                    Enter(charging);
                    return true;
                case charging:
                    Charge(dt, position);
                    return true;
                case stuck:
                    enemy.Halt();
                    if (phaseClock >= stuckTime) Enter(0);
                    return true;
                case braking:
                    if (phaseClock >= brakeTime) Enter(0);
                    return true;
            }
            calm = target == null && !enemy.isAlerted && !enemy.isLeaving ? calm + dt : 0f;
            if (calm > 9f)
            {
                calm = 0f;
                woken = false;
                Enter(sinking);
                return true;
            }
            if (target == null || enemy.isStaggered) return false;
            float distance = Planar(target.transform.position, position);
            bool sees = Mathf.Abs(target.transform.position.y - position.y) < 2.2f && enemy.Reaches(target);
            if (sees && chargeWait <= 0f && distance > chargeRange.x && distance < chargeRange.y && Clear(position, target.transform.position))
            {
                chargeWait = Random.Range(chargePause.x, chargePause.y);
                Enter(revving);
                Vector3 way = Flat(target.transform.position - position).normalized;
                LineRpc(position + Vector3.up * 0.06f, position + way * Mathf.Min(distance + 3f, 12f) + Vector3.up * 0.06f, revTime);
                CryRpc(SfxId.DrillSpin, 1f, Random.Range(0.96f, 1.04f));
                return true;
            }
            if (digWait > 0f || distance < digRange.x || distance > digRange.y || !enemy.isGrounded || OverRoom(position)) return false;
            digWait = Random.Range(digPause.x, digPause.y);
            Enter(sinking);
            CryRpc(SfxId.DrillSpin, 1f, 0.82f);
            return true;
        }

        static bool OverRoom(Vector3 position) => Physics.Raycast(position + Vector3.down * 1.4f, Vector3.up, 1.35f, Layers.groundMask, QueryTriggerInteraction.Ignore);

        void Wait(Vector3 position)
        {
            enemy.Halt();
            PlayerAgent near = NearestSeen(position, wakeRange, 2.8f);
            if (!woken && near == null) return;
            if (near != null)
            {
                enemy.ServerAlert(near);
                enemy.Pursue(near);
            }
            Warn(position);
        }

        Vector3 Tunnel(PlayerAgent target, Vector3 position, float dt)
        {
            crawlTimer += dt;
            bool halted = false;
            if (crawlTimer > 0.7f)
            {
                halted = Planar(position, crawlMark) < 0.5f;
                crawlTimer = 0f;
                crawlMark = position;
            }
            if (target == null || phaseClock > maxTunnel)
            {
                Warn(position);
                return Vector3.zero;
            }
            Vector3 goal = target.transform.position;
            float distance = Planar(goal, position);
            if (distance <= triggerRange && Mathf.Abs(goal.y - position.y) < 2f || halted)
            {
                Warn(position);
                return Vector3.zero;
            }
            Vector3 step = enemy.Guide(position, goal, dt);
            enemy.Face(step);
            return step * Mathf.Min(tunnelSpeed, Mathf.Max(2.5f, distance * 3f));
        }

        void Warn(Vector3 position)
        {
            enemy.Halt();
            Enter(warning);
            WarnRpc(GroundBelow(position) + Vector3.up * 0.05f, eruptRadius, warnTime, dangerColor);
            CryRpc(SfxId.DrillSpin, 1f, 0.7f);
        }

        void Erupt(Vector3 position)
        {
            erupted = true;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player) || Planar(player.transform.position, position) > eruptRadius || Mathf.Abs(player.transform.position.y - position.y) > 1.9f || !enemy.Reaches(player)) continue;
                Vector3 push = Flat(player.transform.position - position);
                push = push.sqrMagnitude > 0.01f ? push.normalized : enemy.facing;
                if (enemy.Hurt(player, eruptDamage, push, DamageSource.Melee) && player.motor != null) player.motor.ServerKnock(push * 4f + Vector3.up * 3.2f);
            }
        }

        bool Clear(Vector3 from, Vector3 to)
        {
            Vector3 offset = Flat(to - from);
            return !Physics.SphereCast(from + Vector3.up * 1.1f, 0.45f, offset.normalized, out RaycastHit hit, Mathf.Max(0f, offset.magnitude - 0.8f), wallMask, QueryTriggerInteraction.Ignore) || hit.normal.y > 0.6f;
        }

        public override bool ServerMove(float dt, Vector3 position, Vector3 desired)
        {
            if (phase.Value != charging) return false;
            Vector3 step = enemy.StayOnLand(position, chargeDirection * (chargeSpeed * enemy.speedScale * dt));
            enemy.Glide(step / Mathf.Max(dt, 0.0001f) + Vector3.down * 5f, dt);
            return true;
        }

        void Charge(float dt, Vector3 position)
        {
            PlayerAgent target = enemy.target;
            if (target != null)
            {
                Vector3 want = Flat(target.transform.position - position).normalized;
                if (Vector3.Dot(want, chargeDirection) > 0.3f) chargeDirection = Vector3.RotateTowards(chargeDirection, want, chargeTurn * dt, 0f);
            }
            enemy.Face(chargeDirection);
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || struck.Contains(player.OwnerClientId) || IsSheltered(player)) continue;
                Vector3 offset = player.transform.position - position;
                float along = Vector3.Dot(Flat(offset), chargeDirection);
                float aside = (Flat(offset) - chargeDirection * along).magnitude;
                if (Mathf.Abs(offset.y) > 1.9f || along < -0.4f || along > 2.3f || aside > enemy.radius + 0.35f || !enemy.Reaches(player)) continue;
                struck.Add(player.OwnerClientId);
                if (enemy.Hurt(player, chargeDamage, chargeDirection, DamageSource.Melee) && player.motor != null) player.motor.ServerKnock(chargeDirection * 5.5f + Vector3.up * 2.4f);
                CryRpc(SfxId.ImpactFlesh, 1f, 0.7f);
            }
            bool blocked = Physics.SphereCast(position + Vector3.up * 1.05f, 0.4f, chargeDirection, out RaycastHit hit, enemy.radius + 0.95f, wallMask, QueryTriggerInteraction.Ignore) && hit.normal.y < 0.55f;
            if (blocked && phaseClock > 0.16f)
            {
                enemy.Halt();
                Enter(stuck);
                CryRpc(SfxId.CrabVoice, 1f, 0.7f);
                return;
            }
            if (phaseClock >= chargeTime) Enter(braking);
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            woken = true;
            if (isBuried) return 0f;
            if (phase.Value == stuck) return amount * openWound;
            bool ahead = info.source == DamageSource.Bullet || info.source == DamageSource.Melee;
            if (!ahead || info.critical || Vector3.Dot(Flat(info.direction).normalized, enemy.facing) > -0.45f) return amount;
            quietHit = true;
            if (clangTimer <= 0f)
            {
                clangTimer = 0.09f;
                ClangRpc(info.point, info.direction);
            }
            return amount * armour;
        }

        public override EnemyAnim ServerPose(EnemyAnim next)
        {
            byte now = phase.Value;
            if (now == charging) return EnemyAnim.Move;
            return now == 0 ? next : EnemyAnim.Idle;
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
        void ClangRpc(Vector3 point, Vector3 direction)
        {
            if (!LocalNear(60f)) return;
            BossFx.Spawn(clangVfx, point, direction.sqrMagnitude > 0.01f ? Quaternion.LookRotation(-direction) : Quaternion.identity, 1f);
            Sfx.PlayAt(SfxId.ImpactMetal, point, 0.8f, Random.Range(0.9f, 1.1f));
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void LineRpc(Vector3 origin, Vector3 end, float seconds)
        {
            BossFx.ShowTelegraph(new BossTelegraphData { shape = BossTelegraphShape.Line, origin = origin, target = end, size = enemy.radius * 1.25f, seconds = seconds, color = dangerColor });
        }

        protected override void ShowPhase(byte value)
        {
            bool buried = isBuried;
            look.muted = buried;
            if (mound != null && mound.gameObject.activeSelf != buried) mound.gameObject.SetActive(buried);
            Blow(trail, value == tunnelling || value == warning || value == sinking);
            Blow(sparks, value == revving || value == charging || value == stuck || value == sinking);
            Blow(steam, value == stuck || value == braking);
        }

        static void Blow(ParticleSystem system, bool on)
        {
            if (system == null) return;
            if (on && !system.isPlaying) system.Play();
            else if (!on && system.isPlaying) system.Stop(false, ParticleSystemStopBehavior.StopEmitting);
        }

        protected override void Animate(float dt)
        {
            byte now = phase.Value;
            Vector3 offset = Vector3.zero;
            Quaternion tilt = Quaternion.identity;
            float shrink = 1f;
            float speed = 40f;
            var arm = new Vector3(Mathf.Sin(Time.time * 1.3f) * 3f, Mathf.Sin(Time.time * 0.9f) * 4f, 0f);
            var fore = Vector3.zero;
            var hook = new Vector3(Mathf.Sin(Time.time * 1.1f + 1f) * 3f, Mathf.Sin(Time.time * 0.8f) * -4f, 0f);
            float open = 12f + Mathf.Sin(Time.time * 1.9f) * 9f;
            float sharpness = 10f;
            look.hidden = isBuried && !look.isDead;
            if (look.isDead)
            {
                Blow(sparks, false);
                Blow(trail, false);
                Blow(steam, look.deathSeconds < 2.5f);
                Spin(0f, dt * 0.4f);
                Grind(false, 1f);
                Pose(new Vector3(9f, 16f, 0f), new Vector3(3f, 6f, 0f), new Vector3(11f, -18f, 0f), 30f, 6f, dt);
                look.poseOffset = Vector3.zero;
                look.poseTilt = Quaternion.identity;
                look.poseScale = Vector3.one;
                return;
            }
            float windup = look.windup01;
            float strike = look.strike01;
            hook += new Vector3(-26f * windup + 12f * strike, -34f * windup + 40f * strike, 0f);
            open += 34f * windup - 30f * strike;
            arm += new Vector3(-12f * windup + 4f * strike, 26f * windup - 30f * strike, 0f);
            if (windup > 0f || strike > 0f) speed = 900f;
            if (strike > 0f) sharpness = 26f;
            switch (now)
            {
                case sinking:
                    float down = Mathf.Clamp01(phaseAge / sinkTime);
                    float dig = Mathf.Clamp01((down - 0.3f) / 0.7f);
                    arm = new Vector3(62f, -18f, 0f);
                    fore = new Vector3(20f, -8f, 0f);
                    tilt = Quaternion.Euler(26f * Mathf.Sin(down * Mathf.PI * 0.7f), dig * dig * 150f, 0f);
                    offset = Vector3.down * (sinkDepth * dig * (0.35f + 0.65f * dig));
                    shrink = 1f - 0.3f * dig;
                    speed = 1500f;
                    sharpness = 14f;
                    break;
                case tunnelling:
                case warning:
                case dormant:
                    Rumble(dt, now);
                    speed = 1500f;
                    break;
                case erupting:
                    float up = Mathf.Clamp01(phaseAge / 0.3f);
                    float rise = 1f - (1f - up) * (1f - up);
                    float settle = Mathf.Clamp01((phaseAge - 0.3f) / (eruptTime - 0.3f));
                    offset = Vector3.up * (Mathf.Lerp(-sinkDepth, 0f, rise) + Mathf.Sin(Mathf.Clamp01(phaseAge / 0.55f) * Mathf.PI) * 0.75f);
                    tilt = Quaternion.Euler(Mathf.Lerp(-52f, 0f, Mathf.Clamp01(phaseAge / 0.6f)), Mathf.Lerp(-90f, 0f, rise), 0f);
                    shrink = Mathf.Lerp(0.68f, 1f, rise);
                    arm = new Vector3(Mathf.Lerp(-74f, 0f, settle), 0f, 0f);
                    hook = new Vector3(Mathf.Lerp(-58f, 0f, settle), -20f * (1f - settle), 0f);
                    open = 40f;
                    speed = 1500f;
                    sharpness = 24f;
                    break;
                case revving:
                    float charge = Mathf.Clamp01(phaseAge / revTime);
                    float shake = Mathf.Sin(Time.time * 52f) * 2f * charge;
                    arm = new Vector3(-10f * charge + shake, 30f * charge, 0f);
                    fore = new Vector3(4f, -26f * charge, shake);
                    hook = new Vector3(-20f, 26f * charge, 0f);
                    open = 44f * charge;
                    tilt = Quaternion.Euler(-9f * charge, 0f, shake * 0.4f);
                    offset = Vector3.back * (0.28f * charge);
                    speed = Mathf.Lerp(200f, 1700f, charge);
                    break;
                case charging:
                    arm = new Vector3(4f + Mathf.Sin(Time.time * 60f) * 1.6f, -14f, 0f);
                    fore = new Vector3(0f, 6f, 0f);
                    hook = new Vector3(-14f, 34f, 0f);
                    tilt = Quaternion.Euler(9f, 0f, Mathf.Sin(Time.time * 26f) * 2.5f);
                    speed = 1800f;
                    sharpness = 26f;
                    break;
                case stuck:
                    float loose = Mathf.Clamp01((phaseAge - stuckTime + 0.5f) / 0.5f);
                    float tug = Mathf.Sin(phaseAge * 8.5f);
                    arm = new Vector3(4f, -14f, 0f);
                    fore = new Vector3(0f, 6f, 0f);
                    hook = new Vector3(-8f + tug * 16f, tug * 18f, 0f);
                    open = 24f + tug * 20f;
                    offset = Vector3.back * (Mathf.Max(0f, tug) * 0.14f + loose * 0.4f) + Vector3.down * 0.16f * (1f - loose);
                    tilt = Quaternion.Euler(7f - loose * 12f, tug * 4f, Mathf.Sin(phaseAge * 5f) * 3f);
                    speed = phaseAge < 0.5f ? 500f : Mathf.PerlinNoise(phaseAge * 5f, 3f) > 0.62f ? 260f : 0f;
                    sharpness = 16f;
                    break;
                case braking:
                    speed = 260f;
                    offset = Vector3.forward * (0.12f * Mathf.Clamp01(1f - phaseAge * 3f));
                    tilt = Quaternion.Euler(6f * Mathf.Clamp01(1f - phaseAge * 2f), 0f, 0f);
                    break;
            }
            Spin(speed, dt);
            Grind(now == tunnelling || now == warning || now == charging || now == sinking, now == charging ? 1.18f : 0.85f);
            Pose(arm, fore, hook, open, sharpness, dt);
            look.poseOffset = offset;
            look.poseTilt = tilt;
            look.poseScale = Vector3.one * shrink;
            float pulse = 1f + Mathf.Sin(Time.time * (now == stuck ? 11f : 2.4f)) * (now == stuck ? 0.05f : 0.015f);
            shell.localScale = new Vector3(pulse, pulse, pulse);
        }

        void Pose(Vector3 arm, Vector3 fore, Vector3 hook, float open, float sharpness, float dt)
        {
            float blend = 1f - Mathf.Exp(-sharpness * dt);
            drillArm.localRotation = Quaternion.Slerp(drillArm.localRotation, Quaternion.Euler(arm), blend);
            drillFore.localRotation = Quaternion.Slerp(drillFore.localRotation, Quaternion.Euler(fore), blend);
            clawArm.localRotation = Quaternion.Slerp(clawArm.localRotation, Quaternion.Euler(hook), blend);
            clawFore.localRotation = Quaternion.Slerp(clawFore.localRotation, Quaternion.Euler(hook * 0.4f), blend);
            claw.localRotation = Quaternion.Slerp(claw.localRotation, Quaternion.Euler(-Mathf.Max(0f, open), 0f, 0f), blend);
        }

        void Spin(float goal, float dt)
        {
            spin = Mathf.MoveTowards(spin, goal, dt * (goal > spin ? 2600f : 1500f));
            spinAngle = Mathf.Repeat(spinAngle + spin * dt, 360f);
            drill.localRotation = Quaternion.AngleAxis(spinAngle, drillAxis);
        }

        void Grind(bool on, float pitch)
        {
            if (grind == null)
            {
                if (!on || !BossFx.canRender) return;
                grind = SoundLoop.Attach(transform, SfxId.DrillGrind, 34f, 0.9f);
            }
            grind.Set(on, 0.9f, pitch);
        }

        void Rumble(float dt, byte now)
        {
            if (mound == null) return;
            float heat = now == warning ? Mathf.Clamp01(phaseAge / warnTime) : now == dormant ? 0f : 0.35f;
            float size = 0.85f + heat * 0.4f;
            float shake = heat * 0.07f;
            mound.localScale = new Vector3(size, size * (0.75f + heat * 0.7f + Mathf.Sin(Time.time * 41f) * shake), size);
            mound.localRotation = Quaternion.Euler(Mathf.Sin(Time.time * 33f) * 3f * heat, 0f, Mathf.Sin(Time.time * 29f) * 3f * heat);
            rumbleTimer -= dt;
            if (rumbleTimer > 0f || heat <= 0f) return;
            rumbleTimer = 0.3f;
            BossFx.Shake(transform.position, 9f, 0.1f + heat * 0.12f);
        }
    }
}
