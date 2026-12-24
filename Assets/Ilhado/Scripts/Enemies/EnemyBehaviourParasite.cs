using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class EnemyBehaviourParasite : EnemyBehaviourAlien
    {
        const byte crouching = 1;
        const byte leaping = 2;
        const byte latched = 3;
        const byte dazed = 4;
        const float tugRest = 0.11f;
        const float backTime = 0.55f;

        static readonly Dictionary<ulong, float> immune = new Dictionary<ulong, float>();
        static readonly List<EnemyBehaviourParasite> all = new List<EnemyBehaviourParasite>();

        public NetworkVariable<ulong> victimId = new NetworkVariable<ulong>(DamageInfo.noClient);
        public Vector2 leapRange = new Vector2(2.4f, 7.5f);
        public Vector2 leapPause = new Vector2(1.6f, 3f);
        public float crouchTime = 0.5f;
        public float leapSpeed = 11f;
        public float leapArch = 0.75f;
        public float grabRange = 0.95f;
        public float latchTime = 4.6f;
        public float biteInterval = 0.55f;
        public float biteDamage = 3.5f;
        public float drainHeal = 1.6f;
        public float latchSlow = 18f;
        public float knockOff = 9f;
        public float tugStrength = 0.17f;
        public float swingStrength = 0.6f;
        public float dazeTime = 1.5f;
        public float victimRest = 5f;
        public GameObject drainVfx;
        public GameObject tearVfx;
        public Transform sac;
        public Transform mouth;

        Vector3 from;
        Vector3 to;
        float seconds;
        float wait = 0.4f;
        float bite;
        float grip;
        float nextTug;
        float tugged;
        float backing;
        float fill;
        PlayerAgent victim;
        Vector3 refuge;

        Transform skull;
        Vector3 skullOffset;

        protected override void Awake()
        {
            base.Awake();
            enemy.headRadius = Mathf.Max(enemy.headRadius, 0.3f);
            skull = mouth != null ? mouth.parent : null;
            if (skull != null) skullOffset = skull.InverseTransformPoint(transform.TransformPoint(enemy.headCenter));
        }

        public override bool passesPlayers => phase.Value == leaping || phase.Value == latched;

        void OnEnable() => all.Add(this);

        void OnDisable() => all.Remove(this);

        static EnemyBehaviourParasite On(PlayerAgent player)
        {
            if (player == null) return null;
            for (int i = 0; i < all.Count; i++)
            {
                EnemyBehaviourParasite parasite = all[i];
                if (parasite.IsSpawned && parasite.phase.Value == latched && parasite.victimId.Value == player.OwnerClientId && parasite.enemy.isAlive) return parasite;
            }
            return null;
        }

        public static string Prompt(PlayerAgent player) => On(player) != null ? "[E] Aperte várias vezes ou golpeie para arrancar!" : null;

        public static bool ServerSwing(PlayerAgent player)
        {
            EnemyBehaviourParasite parasite = On(player);
            if (parasite == null || !parasite.IsServer) return false;
            parasite.Loosen(parasite.swingStrength);
            return true;
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            fill = 0f;
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (wait > 0f) wait -= dt;
            PlayerAgent target = enemy.target;
            switch (phase.Value)
            {
                case crouching:
                    if (target == null || enemy.isStaggered)
                    {
                        Enter(0);
                        wait = 0.8f;
                        return true;
                    }
                    enemy.Face(target.transform.position - position);
                    if (phaseClock >= crouchTime) Launch(target, position);
                    return true;
                case leaping:
                case latched:
                    return true;
                case dazed:
                    if (phaseClock >= dazeTime) Enter(0);
                    return true;
            }
            if (target == null || wait > 0f || enemy.isStaggered || !enemy.isGrounded || !Tasty(target)) return false;
            Vector3 offset = target.transform.position - position;
            float distance = Flat(offset).magnitude;
            if (distance > leapRange.y || Mathf.Abs(offset.y) > 2.2f || !enemy.Reaches(target)) return false;
            if (distance < leapRange.x && backing < backTime)
            {
                backing += dt;
                enemy.Face(offset);
                desired = Flat(offset).normalized * -enemy.moveSpeed;
                return true;
            }
            backing = 0f;
            Enter(crouching);
            CryRpc(SfxId.ParasiteCall, 0.95f, Random.Range(1.12f, 1.25f));
            return true;
        }

        static bool Tasty(PlayerAgent player)
        {
            if (player == null || !player.isAlive || IsSheltered(player) || player.seat != null && player.seat.isSeated || On(player) != null || Sealed(player.transform.position)) return false;
            return !immune.TryGetValue(player.OwnerClientId, out float until) || Time.time >= until;
        }

        void Launch(PlayerAgent target, Vector3 position)
        {
            from = position;
            Vector3 feet = target.transform.position;
            seconds = Mathf.Clamp(Vector3.Distance(feet, from) / leapSpeed, 0.3f, 0.75f);
            Vector3 lead = Vector3.ClampMagnitude(Flat(PlayerVelocity(target)) * (seconds * 0.45f), 2f);
            to = Landing(position, feet, feet + lead + Flat(feet - from).normalized * 0.8f);
            wait = Random.Range(leapPause.x, leapPause.y);
            Enter(leaping);
            CryRpc(SfxId.ParasiteLeap, 1f, Random.Range(0.95f, 1.08f));
        }

        static Vector3 Landing(Vector3 start, Vector3 feet, Vector3 wanted)
        {
            Vector3 chest = feet + Vector3.up * 0.7f;
            Vector3 beyond = Flat(wanted - feet);
            if (Physics.SphereCast(chest, 0.25f, beyond.normalized, out RaycastHit wall, beyond.magnitude, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) wanted = feet + beyond.normalized * Mathf.Max(0f, wall.distance - 0.1f);
            Vector3 ground = GroundBelow(new Vector3(wanted.x, feet.y, wanted.z));
            bool lost = Mathf.Abs(ground.y - feet.y) > 1.2f || Sealed(ground);
            return (lost ? Vector3.Lerp(feet, start, 0.1f) : ground) + Vector3.up * 0.06f;
        }

        public override bool ServerMove(float dt, Vector3 position, Vector3 desired)
        {
            if (phase.Value == leaping) Fly(position, dt);
            else if (phase.Value == latched) Drain(dt);
            else return false;
            return true;
        }

        void Fly(Vector3 position, float dt)
        {
            float t = Mathf.Clamp01(phaseClock / seconds);
            Vector3 goal = Vector3.Lerp(from, to, t) + Vector3.up * (4f * leapArch * t * (1f - t));
            enemy.Face(to - from);
            CollisionFlags touched = enemy.Glide((goal - position) / Mathf.Max(dt, 0.0001f), dt);
            PlayerAgent near = NearestPlayer(transform.position, 2.4f);
            if (near != null && Tasty(near))
            {
                Vector3 offset = near.transform.position + Vector3.up * 1.05f - enemy.center;
                if (Flat(offset).magnitude < grabRange && Mathf.Abs(offset.y) < 1.25f && enemy.Reaches(near))
                {
                    Latch(near);
                    return;
                }
            }
            if (t < 1f && ((touched & CollisionFlags.Sides) == 0 || phaseClock < 0.12f)) return;
            Enter(dazed);
            phaseClock = dazeTime * 0.35f;
            enemy.Shove(Flat(to - from).normalized * 2f);
        }

        void Latch(PlayerAgent player)
        {
            victim = player;
            refuge = player.transform.position;
            victimId.Value = player.OwnerClientId;
            immune[victimId.Value] = Time.time + latchTime + victimRest;
            grip = 1f;
            bite = 0.3f;
            Enter(latched);
            CryRpc(SfxId.ParasiteLatch, 1f, Random.Range(0.96f, 1.05f));
        }

        void Drain(float dt)
        {
            if (victim == null || !victim.IsSpawned || !victim.isAlive || IsSheltered(victim) || victim.seat != null && victim.seat.isSeated || phaseClock >= latchTime)
            {
                Release(1.8f, false);
                return;
            }
            if (Sealed(victim.transform.position))
            {
                Release(0f, true);
                return;
            }
            refuge = victim.transform.position;
            Vector3 ahead = Flat(victim.transform.forward).normalized;
            transform.position = victim.eyePosition + ahead * 0.42f + Vector3.down * 0.95f;
            enemy.FaceNow(-ahead);
            grip = Mathf.Min(1f, grip + dt * 0.12f);
            bite -= dt;
            if (bite > 0f) return;
            bite = biteInterval;
            if (!enemy.Hurt(victim, biteDamage, -ahead, DamageSource.Melee)) return;
            enemy.health.Value = Mathf.Min(enemy.healthMax.Value, enemy.health.Value + biteDamage * drainHeal);
            if (victim.vitals != null) victim.vitals.ApplySlow(latchSlow, biteInterval + 0.15f);
        }

        void Loosen(float amount)
        {
            if (phase.Value != latched) return;
            grip -= amount;
            TuggedRpc();
            if (grip <= 0f) Release(5f, true);
        }

        void Release(float speed, bool torn)
        {
            Vector3 way = victim != null ? Flat(victim.transform.forward).normalized : enemy.facing;
            Vector3 start = refuge + Vector3.up * 0.5f;
            float room = Physics.SphereCast(start, enemy.radius * 0.8f, way, out RaycastHit wall, 1.1f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore) ? Mathf.Max(0f, wall.distance - 0.05f) : 0.9f;
            Vector3 spot = GroundBelow(start + way * room);
            if (Sealed(spot) || Mathf.Abs(spot.y - refuge.y) > 1.2f) spot = GroundBelow(start);
            victim = null;
            enemy.Relocate(new Vector3(spot.x, Mathf.Clamp(transform.position.y, spot.y + 0.05f, spot.y + 0.9f), spot.z));
            enemy.Halt();
            Enter(dazed);
            enemy.Shove(way * speed);
            wait = Random.Range(leapPause.x, leapPause.y) + 0.8f;
            if (torn) TornRpc(transform.position + Vector3.up * 0.4f);
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            amount = base.ServerFilterDamage(info, amount);
            if (phase.Value == latched && amount >= knockOff && enemy.health.Value > amount) Release(5f, true);
            else if (phase.Value == dazed) amount *= 1.35f;
            return amount;
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        void TugRpc(RpcParams rpcParams = default)
        {
            if (phase.Value != latched || rpcParams.Receive.SenderClientId != victimId.Value || Time.time < nextTug) return;
            nextTug = Time.time + tugRest;
            Loosen(tugStrength);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
        void TuggedRpc() => tugged = 1f;

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void TornRpc(Vector3 point)
        {
            if (tearVfx != null) Vfx.Spawn(tearVfx, point, Quaternion.identity);
            Sfx.PlayAt(SfxId.ParasiteTear, point, 1f, Random.Range(0.95f, 1.06f));
        }

        public override EnemyAnim ServerPose(EnemyAnim next)
        {
            if (phase.Value == crouching) return EnemyAnim.Windup;
            if (phase.Value == leaping || phase.Value == latched) return EnemyAnim.Attack;
            return phase.Value == dazed ? EnemyAnim.Idle : next;
        }

        protected override void ShowPhase(byte value)
        {
            if (look.isDead) return;
            if (value == crouching) body.Play("bote", 0.05f, body.Length("bote") / crouchTime);
            else if (value == leaping) body.Play("voo", 0.06f);
            else if (value == latched) body.Play("preso", 0.1f);
            else if (value == dazed) body.Play("tonto", 0.08f, body.Length("tonto") / dazeTime);
            else body.Stop(0.14f);
            if (value != latched) body.Untangle();
        }

        protected override void Marked(string mark)
        {
            if (mark != "suga")
            {
                base.Marked(mark);
                return;
            }
            Sfx.PlayAt(SfxId.ParasiteDrain, enemy.center, 0.8f, Random.Range(0.94f, 1.06f));
            if (drainVfx != null && mouth != null) Vfx.Spawn(drainVfx, mouth.position, mouth.rotation, look.poseScale.x);
        }

        protected override void Move(float dt)
        {
            bool full = phase.Value == latched;
            fill = Mathf.MoveTowards(fill, full ? 1f : 0f, dt * (full ? 0.3f : 0.06f));
            tugged = Mathf.MoveTowards(tugged, 0f, dt * 5f);
            body.shine = 1f + fill * 0.7f + (phase.Value == crouching ? Mathf.PingPong(phaseAge * 9f, 0.9f) : 0f);
            if (full && Pin(dt)) return;
            if (skull != null) TrackHead(skull, skullOffset);
            float blend = 1f - Mathf.Exp(-14f * dt);
            Quaternion lean = body.Lean(dt);
            float rise = phase.Value == leaping ? 0.16f : 0f;
            look.poseTilt = Quaternion.Slerp(look.poseTilt, phase.Value == leaping ? Quaternion.identity : lean, blend);
            look.poseOffset = Vector3.Lerp(look.poseOffset, Vector3.up * rise, blend);
            look.poseScale = Vector3.Lerp(look.poseScale, Vector3.one, blend);
        }

        public override void OnNetworkDespawn()
        {
            base.OnNetworkDespawn();
            victim = null;
        }

        bool Pin(float dt)
        {
            PlayerAgent holder = Game.FindPlayer(victimId.Value);
            if (holder == null) return false;
            if (holder.isLocal && GameInput.interactPressed)
            {
                GameInput.SpendInteract();
                TugRpc();
            }
            bool own = holder.isLocal && holder.cameraRig != null && holder.cameraRig.isActive && !holder.cameraRig.isThirdPerson;
            float shake = Mathf.Sin(Time.time * 43f) * (0.006f + 0.03f * tugged);
            Vector3 at;
            Quaternion facing;
            float size;
            if (own)
            {
                Transform view = holder.cameraRig.worldCamera.transform;
                float enter = 1f - Mathf.Clamp01(phaseAge / 0.18f);
                size = 0.74f;
                Vector3 lips = view.position + view.forward * (0.56f + enter * 0.5f + tugged * 0.07f) - view.up * (0.235f + shake) + view.right * (0.03f + shake);
                Vector3 local = look.visual.InverseTransformPoint(mouth.position);
                Quaternion bite = Quaternion.Inverse(look.visual.rotation) * mouth.rotation;
                facing = Quaternion.LookRotation(view.position - view.up * 0.03f - lips, view.up) * Quaternion.Inverse(bite);
                at = lips - facing * (local * size);
            }
            else
            {
                Vector3 ahead = Flat(holder.transform.forward).normalized;
                size = 0.86f;
                facing = Quaternion.LookRotation((Vector3.up * 0.84f - ahead * 0.54f).normalized, ahead);
                at = holder.eyePosition + ahead * (0.2f + tugged * 0.06f) + Vector3.down * (0.3f + shake) - facing * (new Vector3(0f, 0.53f, 0.42f) * size);
            }
            Quaternion inverse = Quaternion.Inverse(transform.rotation);
            look.poseOffset = inverse * (at - transform.position);
            look.poseTilt = inverse * facing;
            look.poseScale = Vector3.one * size;
            return true;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            immune.Clear();
            all.Clear();
        }
    }
}
