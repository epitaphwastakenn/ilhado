using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    [RequireComponent(typeof(UndeadBody))]
    public class EnemyBehaviourDrowned : EnemyBehaviourThrower
    {
        const byte submerged = 1;
        const byte rising = 2;
        const byte spewing = 3;
        const byte melting = 4;
        const byte travelling = 5;
        const byte emerging = 6;
        const float soakInterval = 0.35f;
        const float spewMoment = 0.62f;

        public float wakeRange = 6.5f;
        public float riseTime = 1.35f;
        public Vector2 spewRange = new Vector2(3.6f, 12f);
        public Vector2 spewPause = new Vector2(6f, 9f);
        public float spewTime = 1.05f;
        public float puddleRadius = 1.55f;
        public float puddleSeconds = 9f;
        public float puddleSlow = 32f;
        public float meltTime = 0.75f;
        public float travelTime = 0.6f;
        public float emergeTime = 1.2f;
        public float emergeRadius = 1.75f;
        public float emergeDamage = 22f;
        public float exposed = 1.5f;
        public Collider lieBox;
        public GameObject splashVfx;
        public GameObject puddlePrefab;
        public EnemyPuddle ownPuddle;
        public ParticleSystem drips;

        UndeadBody body;
        CharacterController controller;
        Collider[] shells;
        EnemyLobPath aim;
        Vector3 puddlePoint;
        Vector3 bodyScale = Vector3.one;
        float baseHeight;
        float puddleTimer;
        float puddleDelay;
        float soakTimer;
        float spewWait = 2f;
        float bubbleTimer;
        float anger;
        float hurtCry;
        float ownOpen;
        float calm;
        bool laid;
        bool woken;
        bool fired;
        bool grabbed;
        bool wantsDoor;
        EnemyPuddle shownPuddle;

        public Vector3 doorPoint => puddlePoint;
        public override bool passesPlayers => phase.Value == submerged || phase.Value == rising || phase.Value == melting || phase.Value == travelling || phase.Value == emerging;

        protected override void Awake()
        {
            base.Awake();
            body = GetComponent<UndeadBody>();
            controller = GetComponent<CharacterController>();
            shells = GetComponentsInChildren<Collider>(true);
            baseHeight = controller.height;
            if (body.skull == Vector3.zero) body.skull = new Vector3(0f, 0.27f, 0.03f);
        }

        public override void Enlarge(float scale)
        {
            base.Enlarge(scale);
            puddleRadius *= scale * 0.8f;
            emergeRadius *= scale * 0.85f;
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            phase.OnValueChanged += OnPhase;
            body.Dress(enemy);
            bodyScale = look.poseScale;
            Adapt(phase.Value);
        }

        public override void OnNetworkDespawn()
        {
            phase.OnValueChanged -= OnPhase;
            base.OnNetworkDespawn();
        }

        public override void ServerBegin()
        {
            woken = false;
            calm = 0f;
            Enter(submerged);
        }

        void OnPhase(byte previous, byte current)
        {
            Adapt(current);
            if (current == rising || current == emerging || current == travelling) Splash(current == travelling ? 0.7f : 1f);
        }

        void Splash(float scale)
        {
            if (LocalNear(60f)) BossFx.Spawn(splashVfx, transform.position + Vector3.up * 0.12f, Quaternion.identity, scale);
        }

        void Adapt(byte value)
        {
            if (!enemy.isAlive) return;
            bool flat = value == submerged;
            bool solid = value != travelling;
            for (int i = 0; i < shells.Length; i++) if (shells[i] != null) shells[i].enabled = solid && (shells[i] == lieBox ? flat : shells[i] != enemy.headHit || !flat);
            controller.height = flat ? controller.radius * 2f + 0.02f : baseHeight;
            controller.center = Vector3.up * (controller.height * 0.5f);
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (hurtCry > 0f) hurtCry -= dt;
            if (spewWait > 0f) spewWait -= dt;
            Soak(dt);
            PlayerAgent target = enemy.target;
            switch (phase.Value)
            {
                case submerged:
                    if (!Disturbed(position)) return true;
                    Enter(rising);
                    CryRpc(SfxId.DrownedRise, 1f, Random.Range(0.94f, 1.05f));
                    return true;
                case rising:
                    if (target != null && phaseClock > riseTime * 0.5f) enemy.Face(target.transform.position - position);
                    if (phaseClock >= riseTime) Enter(0);
                    return true;
                case spewing:
                    if (target != null && !fired) enemy.Face(target.transform.position - position);
                    if (!fired && phaseClock >= spewTime * spewMoment) Spew(target);
                    if (phaseClock >= spewTime) Enter(0);
                    return true;
                case melting:
                    enemy.Halt();
                    if (phaseClock < meltTime) return true;
                    enemy.Relocate(puddlePoint + Vector3.up * 0.04f);
                    Enter(travelling);
                    return true;
                case travelling:
                    if (target != null) enemy.FaceNow(target.transform.position - position);
                    if (phaseClock < travelTime) return true;
                    grabbed = false;
                    Enter(emerging);
                    CryRpc(SfxId.DrownedRise, 1f, Random.Range(1.12f, 1.2f));
                    return true;
                case emerging:
                    if (!grabbed && phaseClock >= 0.16f) Grab(position);
                    if (phaseClock >= emergeTime) Enter(0);
                    return true;
            }
            calm = target == null && !enemy.isAlerted && !enemy.isLeaving ? calm + dt : 0f;
            if (calm > 9f)
            {
                woken = false;
                calm = 0f;
                Enter(submerged);
                return true;
            }
            if (target == null || enemy.isStaggered) return false;
            float distance = Planar(target.transform.position, position);
            if (wantsDoor && puddleDelay <= 0f && puddleTimer > 1.5f) return Dive(target, position, distance);
            if (spewWait > 0f || distance < spewRange.x || distance > spewRange.y || Mathf.Abs(target.transform.position.y - position.y) > 2.4f || !enemy.Reaches(target) || !TryAim(target, out aim)) return false;
            fired = false;
            spewWait = Random.Range(spewPause.x, spewPause.y);
            Enter(spewing);
            CryRpc(SfxId.DrownedSpit, 1f, Random.Range(0.94f, 1.06f));
            return true;
        }

        bool Disturbed(Vector3 position)
        {
            if (woken) return true;
            PlayerAgent near = NearestSeen(position, wakeRange, 2.6f);
            if (near == null) return false;
            enemy.ServerAlert(near);
            return true;
        }

        void Spew(PlayerAgent target)
        {
            fired = true;
            if (target != null && TryAim(target, out EnemyLobPath fresh)) aim = fresh;
            if (aim.seconds <= 0f) return;
            aim.from = transform.TransformPoint(lobMuzzle);
            ServerLob(aim);
            puddlePoint = aim.to;
            puddleDelay = aim.seconds;
            puddleTimer = puddleSeconds;
            wantsDoor = Game.enemies.nav.Sample(puddlePoint, 1f, enemy.bodySize, out Vector3 snapped);
            if (wantsDoor) puddlePoint = GroundBelow(snapped);
            wantsDoor &= Mathf.Abs(puddlePoint.y - aim.to.y) < 0.5f;
            PuddleRpc(puddlePoint, aim.seconds);
        }

        bool Dive(PlayerAgent target, Vector3 position, float distance)
        {
            wantsDoor = false;
            if (distance < 3f || Planar(target.transform.position, puddlePoint) > 5.5f || Mathf.Abs(target.transform.position.y - puddlePoint.y) > 2.4f || Planar(position, puddlePoint) < 2f) return false;
            float warning = meltTime + travelTime;
            puddleTimer = Mathf.Max(puddleTimer, warning + 1f);
            Enter(melting);
            BoilRpc(warning + 0.2f);
            CryRpc(SfxId.DrownedDeath, 0.7f, 1.35f);
            return true;
        }

        void Soak(float dt)
        {
            if (puddleTimer <= 0f) return;
            if (puddleDelay > 0f)
            {
                puddleDelay -= dt;
                return;
            }
            puddleTimer -= dt;
            soakTimer -= dt;
            if (soakTimer > 0f) return;
            soakTimer = soakInterval;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || player.vitals == null || Planar(player.transform.position, puddlePoint) > puddleRadius || Mathf.Abs(player.transform.position.y - puddlePoint.y) > 0.6f) continue;
                player.vitals.ApplySlow(puddleSlow, soakInterval + 0.25f);
            }
        }

        void Grab(Vector3 position)
        {
            grabbed = true;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player) || Planar(player.transform.position, position) > emergeRadius || Mathf.Abs(player.transform.position.y - position.y) > 1.6f || !enemy.Reaches(player)) continue;
                Vector3 push = Flat(player.transform.position - position);
                push = push.sqrMagnitude > 0.01f ? push.normalized : enemy.facing;
                if (!enemy.Hurt(player, emergeDamage, push, DamageSource.Melee)) continue;
                player.vitals.ApplySlow(40f, 1.3f);
                if (player.motor != null) player.motor.ServerKnock(push * 2.5f + Vector3.up * 1.6f);
            }
        }

        public override bool ServerMove(float dt, Vector3 position, Vector3 desired) => phase.Value == travelling;

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            byte now = phase.Value;
            if (now == travelling) return 0f;
            woken = true;
            if (now == submerged || now == rising || now == emerging || now == melting) amount *= exposed;
            if (hurtCry <= 0f && enemy.health.Value > amount)
            {
                hurtCry = Random.Range(1.2f, 2.4f);
                CryRpc(SfxId.DrownedIdle, 0.9f, Random.Range(1.25f, 1.4f));
            }
            return amount;
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => phase.Value == 0 ? next : EnemyAnim.Idle;

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void PuddleRpc(Vector3 point, float delay)
        {
            if (BossFx.canRender && puddlePrefab != null && isActiveAndEnabled) StartCoroutine(OpenPuddle(point, delay));
        }

        System.Collections.IEnumerator OpenPuddle(Vector3 point, float delay)
        {
            yield return new WaitForSeconds(delay);
            GameObject spawned = Pools.Spawn(puddlePrefab, point + Vector3.up * 0.03f, Quaternion.identity);
            shownPuddle = spawned != null ? spawned.GetComponent<EnemyPuddle>() : null;
            if (shownPuddle != null) shownPuddle.Show(puddleRadius * 1.12f, puddleSeconds);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void BoilRpc(float seconds)
        {
            if (shownPuddle != null) shownPuddle.Boil(seconds);
        }

        protected override void ShowPhase(byte value)
        {
            look.muted = value == submerged || value == travelling;
            if (drips == null) return;
            bool wet = value != travelling && value != submerged;
            if (wet && !drips.isPlaying) drips.Play();
            else if (!wet && drips.isPlaying) drips.Stop(false, ParticleSystemStopBehavior.StopEmitting);
        }

        protected override void Animate(float dt)
        {
            byte now = phase.Value;
            float squash = 1f;
            look.hidden = now == travelling && !look.isDead;
            if (look.isDead)
            {
                look.poseScale = bodyScale;
                body.Fall(dt);
                if (drips != null && drips.isPlaying) drips.Stop(false, ParticleSystemStopBehavior.StopEmitting);
                Pool(Mathf.Clamp01(look.deathSeconds * 0.8f) * 0.85f, 0f, dt);
                return;
            }
            laid |= now != submerged;
            bool faceUp = (enemy.lookSeed / 3 & 1) == 0;
            float speed01 = Mathf.Clamp01(look.planarVelocity.magnitude / Mathf.Max(0.1f, enemy.moveSpeed));
            anger = Mathf.MoveTowards(anger, speed01 > 0.55f || look.windup01 > 0f || look.strike01 > 0.2f ? 1f : 0f, dt * (speed01 > 0.55f ? 2.5f : 0.6f));
            UndeadPose pose = body.Walk(speed01, 0.08f + anger * 0.42f);
            Wash(ref pose, speed01);
            float open = 0f;
            float boil = 0f;
            float sharpness = look.strike01 > 0f ? 28f : 11f;
            switch (now)
            {
                case submerged:
                    Float(ref pose, faceUp);
                    body.Doze();
                    open = 0.8f;
                    if (!laid)
                    {
                        laid = true;
                        body.Snap(pose);
                        ownOpen = open;
                    }
                    else body.Show(pose, phaseAge < 2f ? 3.5f : 8f, dt);
                    Pool(open, 0f, dt);
                    Bubble(dt);
                    return;
                case rising:
                    float up = phaseAge / riseTime;
                    UndeadPose risen = body.Rise(pose, faceUp, up);
                    risen.jaw.x = 52f * Mathf.Sin(Mathf.Clamp01(up * 1.2f) * Mathf.PI);
                    risen.head.z += Mathf.Sin(Time.time * 31f) * 5f * (1f - up);
                    body.Blaze(Mathf.Clamp01(1.2f - up));
                    body.Snap(risen);
                    Pool(0.8f * (1f - Mathf.Clamp01((up - 0.4f) / 0.6f)), 1f - up, dt);
                    return;
                case spewing:
                    Retch(ref pose, Mathf.Clamp01(phaseAge / spewTime));
                    sharpness = phaseAge > spewTime * spewMoment ? 30f : 12f;
                    break;
                case melting:
                    float gone = Mathf.Clamp01(phaseAge / meltTime);
                    Slump(ref pose, Mathf.Clamp01(gone * 1.8f));
                    squash = 1f - 0.95f * gone * gone;
                    open = Mathf.Clamp01(gone * 2f);
                    boil = 0.6f;
                    sharpness = 14f;
                    break;
                case travelling:
                    squash = 0.05f;
                    ownOpen = 0f;
                    break;
                case emerging:
                    float shot = Mathf.Clamp01(phaseAge / 0.18f);
                    float rest = Mathf.Clamp01((phaseAge - 0.42f) / (emergeTime - 0.42f));
                    squash = Mathf.Lerp(0.05f, 1f, 1f - (1f - shot) * (1f - shot)) + 0.12f * Mathf.Sin(shot * Mathf.PI);
                    Seize(ref pose, 1f - rest * rest * (3f - 2f * rest));
                    body.Blaze(1f - rest);
                    sharpness = 24f;
                    break;
            }
            if (now == 0)
            {
                body.Swipe(ref pose, look.windup01, look.strike01);
                body.Flinch(ref pose);
            }
            look.poseScale = new Vector3(bodyScale.x * (1f + (1f - squash) * 0.45f), bodyScale.y * squash, bodyScale.z * (1f + (1f - squash) * 0.45f));
            body.Show(pose, sharpness, dt);
            Pool(open, boil, dt);
        }

        void Pool(float open, float boil, float dt)
        {
            ownOpen = Mathf.MoveTowards(ownOpen, open, dt * 2.6f);
            if (ownPuddle != null) ownPuddle.Drive(ownOpen, boil);
        }

        void Bubble(float dt)
        {
            bubbleTimer -= dt;
            if (bubbleTimer > 0f) return;
            bubbleTimer = Random.Range(3.5f, 7.5f);
            if (LocalNear(13f)) Sfx.PlayAt(SfxId.DrownedIdle, transform.position, 0.4f, Random.Range(0.6f, 0.72f), 13f);
        }

        void Wash(ref UndeadPose pose, float speed01)
        {
            float tide = Mathf.Sin(Time.time * 1.15f + body.seed);
            float slack = Mathf.Sin(Time.time * 1.7f + body.seed * 2f);
            pose.torso.z += tide * 5f;
            pose.chest.z += tide * 6f;
            pose.head.z -= tide * 9f;
            pose.head.x += slack * 5f;
            pose.armL.x += slack * 7f;
            pose.armR.x -= slack * 7f;
            pose.armL.z -= 8f + tide * 4f;
            pose.armR.z += 8f - tide * 4f;
            pose.handL.x -= 16f + slack * 8f;
            pose.handR.x -= 16f - slack * 8f;
            pose.jaw.x += 10f + 6f * tide;
            float heave = Mathf.Sin(look.gait * Mathf.PI) * speed01;
            pose.hips.x += 6f * speed01;
            pose.chest.y += heave * 12f;
            pose.armL.x -= heave * 16f;
            pose.armR.x += heave * 16f;
            pose.legL.x -= 8f;
            pose.legR.x -= 8f;
            pose.shinL.x += 12f;
            pose.shinR.x += 12f;
        }

        void Float(ref UndeadPose pose, bool faceUp)
        {
            pose = UndeadPose.Lying(faceUp, body.side, body.hipHeight);
            float sway = Mathf.Sin(Time.time * 0.6f + body.seed);
            pose.armL.z -= 34f + sway * 5f;
            pose.armR.z += 30f - sway * 5f;
            pose.head.z += sway * 6f;
            pose.roll += sway * 2f;
            pose.gripL = pose.gripR = 0.25f;
        }

        void Retch(ref UndeadPose pose, float t)
        {
            float gulp = Mathf.Clamp01(t / 0.55f);
            float shot = Mathf.Clamp01((t - 0.58f) / 0.08f) * (1f - Mathf.Clamp01((t - 0.84f) / 0.16f));
            float shake = Mathf.Sin(Time.time * 46f) * 2.4f * gulp;
            float back = gulp * (1f - Mathf.Clamp01((t - 0.55f) / 0.08f));
            UndeadPose ready = pose;
            ready.hips.x = -4f;
            ready.torso = new Vector3(-16f, 0f, 0f);
            ready.chest = new Vector3(-26f + shake, 0f, shake);
            ready.head = new Vector3(-34f, 0f, 6f + shake);
            ready.jaw = new Vector3(20f, 0f, 0f);
            ready.armL = new Vector3(18f, 0f, -52f);
            ready.armR = new Vector3(18f, 0f, 52f);
            ready.foreL = ready.foreR = new Vector3(-46f, 0f, 0f);
            UndeadPose blow = pose;
            blow.hips.x = 20f;
            blow.torso = new Vector3(26f, 0f, 0f);
            blow.chest = new Vector3(28f, 0f, 0f);
            blow.head = new Vector3(-52f, 0f, 0f);
            blow.jaw = new Vector3(66f, 0f, 0f);
            blow.armL = new Vector3(34f, 0f, -44f);
            blow.armR = new Vector3(34f, 0f, 44f);
            blow.foreL = blow.foreR = new Vector3(-24f, 0f, 0f);
            pose = UndeadPose.Mix(UndeadPose.Mix(pose, ready, back), blow, shot);
            body.Blaze(back);
        }

        void Slump(ref UndeadPose pose, float w)
        {
            UndeadPose low = UndeadPose.Crouch(body.side);
            low.head = new Vector3(34f, 0f, 24f * body.side);
            low.armL = new Vector3(-20f, 0f, -28f);
            low.armR = new Vector3(-20f, 0f, 28f);
            low.jaw.x = 44f;
            pose = UndeadPose.Mix(pose, low, w);
        }

        void Seize(ref UndeadPose pose, float w)
        {
            UndeadPose reach = pose;
            float close = Mathf.Clamp01((phaseAge - 0.14f) / 0.14f);
            reach.hips = new Vector3(6f, 0f, 0f);
            reach.torso = new Vector3(Mathf.Lerp(-14f, 22f, close), 0f, 0f);
            reach.chest = new Vector3(Mathf.Lerp(-18f, 24f, close), 0f, 0f);
            reach.head = new Vector3(Mathf.Lerp(-20f, -46f, close), 0f, 0f);
            reach.jaw = new Vector3(60f, 0f, 0f);
            reach.armL = new Vector3(Mathf.Lerp(-166f, -82f, close), Mathf.Lerp(0f, 26f, close), Mathf.Lerp(-34f, 0f, close));
            reach.armR = new Vector3(Mathf.Lerp(-166f, -82f, close), Mathf.Lerp(0f, -26f, close), Mathf.Lerp(34f, 0f, close));
            reach.foreL = reach.foreR = new Vector3(-18f, 0f, 0f);
            reach.gripL = reach.gripR = Mathf.Lerp(-0.4f, 1f, close);
            pose = UndeadPose.Mix(pose, reach, w);
        }
    }
}
