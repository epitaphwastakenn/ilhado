using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    [DefaultExecutionOrder(-40)]
    public abstract partial class SeaAnimal : AnimalBehaviour
    {
        public const byte swimming = 100;
        public const byte leaping = 101;
        public const byte blowing = 102;
        public const byte slapping = 103;
        public const byte biting = 104;
        public const byte buried = 105;
        public const byte inking = 106;
        public const byte peeking = 107;
        public const byte charging = 108;
        public const byte crawling = 109;
        public const byte stalking = 110;
        public const byte rolling = 111;
        const float gravity = 9.8f;
        const float probeStep = 0.22f;

        static readonly List<SeaAnimal> living = new List<SeaAnimal>(24);
        static readonly RaycastHit[] hits = new RaycastHit[12];

        public static IReadOnlyList<SeaAnimal> all => living;

        public SeaPod pod { get; set; }
        public Enemy self => enemy;
        public SeaManner manner { get; private set; }
        public bool isWet { get; private set; } = true;
        public bool isLeaping { get; private set; }
        public Vector3 bearing { get; private set; } = Vector3.forward;
        public float pace { get; private set; }
        public Vector3 aim { get; set; }
        public float wantSpeed { get; set; }
        public Vector3 face { get; set; }
        public float turnRate { get; set; } = 80f;
        public float crest { get; set; }
        public bool held { get; set; }
        public bool shoal { get; set; }
        public string refusal { get; private set; }
        public float lastHurt { get; private set; } = -100f;
        public float lostHealth { get; private set; }
        public Vector3 position => transform.position;
        public Vector3 middle => transform.position + Vector3.up * (enemy.height * 0.5f);
        public bool isMarine { get; private set; }
        public float threat { get; private set; }
        public override bool ownsSpace => isWet;
        public override bool holdsCourse => isWet;
        public override float sleepRange => isMarine ? 2000f : base.sleepRange;
        public override bool swims => true;

        float turning;
        float probeTimer;
        Vector3 shun;
        Vector3 leapVelocity;
        Vector3 flown;
        Vector3 stuckAnchor;
        float stuckTimer;
        float baseRadius;

        protected override void Awake()
        {
            base.Awake();
            isMarine = AnimalRoster.IsSea(kind);
            manner = SeaManner.For(kind);
            manner.animal = this;
            turnRate = Mathf.Clamp(170f / Mathf.Sqrt(Mathf.Max(0.3f, kind.length)), 26f, 200f);
            crest = enemy.height + 0.5f;
            threat = kind.home == AnimalHome.Shallows || kind.length < 1.3f ? 0f : Mathf.Clamp(4f + kind.length * 1.4f, 5f, 15f);
            baseRadius = Mathf.Clamp(kind.height * 0.42f, 0.12f, 1.2f);
            GetComponent<CharacterController>().minMoveDistance = 0f;
            if (isMarine) Shape();
            AwakeLook();
        }

        void Shape()
        {
            enemy.moveStyle = MoveStyle.Fly;
            enemy.radius = baseRadius;
            var frame = GetComponent<CharacterController>();
            frame.radius = baseRadius;
            frame.height = Mathf.Max(baseRadius * 2f, kind.height * 0.95f);
            frame.center = Vector3.up * (kind.height * 0.5f);
            frame.stepOffset = Mathf.Min(frame.stepOffset, frame.height * 0.3f);
            foreach (Collider part in GetComponentsInChildren<Collider>(true)) part.excludeLayers = part.excludeLayers | Layers.vehicleMask | Layers.vehicleHullMask;
        }

        void OnEnable() => living.Add(this);

        void OnDisable() => living.Remove(this);

        public override void ServerBegin()
        {
            base.ServerBegin();
            bearing = transform.forward;
            aim = position + bearing * 6f;
            stuckAnchor = position;
            isWet = isMarine;
            if (isMarine)
            {
                pod = SeaSystem.Claim(this);
                enemy.aggroRange = 0f;
                Enter(swimming);
            }
            manner.Begin();
        }

        public override void OnNetworkDespawn()
        {
            base.OnNetworkDespawn();
            if (pod != null) pod.members.Remove(this);
        }

        public void Show(byte value)
        {
            if (phase.Value != value) Enter(value);
        }

        public void SetWet(bool wet)
        {
            if (isWet == wet) return;
            isWet = wet;
            pace = enemy.planarSpeed;
            bearing = Flat(transform.forward).normalized;
            enemy.Halt();
            Enter(wet ? swimming : (byte)0);
        }

        public override bool ServerSteer(float dt, Vector3 at, out Vector3 desired)
        {
            desired = Vector3.zero;
            if (!SeaRoom.isReady) return true;
            if (isMarine || isWet || phase.Value == crawling)
            {
                phaseClock += dt;
                if (!isLeaping) manner.Tick(dt);
                return true;
            }
            if (manner.LeavesLand(dt)) return true;
            return base.ServerSteer(dt, at, out desired);
        }

        public override bool ServerMove(float dt, Vector3 at, Vector3 desired)
        {
            if (!SeaRoom.isReady) return true;
            if (!isWet && phase.Value != crawling) return base.ServerMove(dt, at, desired);
            if (isLeaping) Fly(dt, at);
            else if (phase.Value == crawling) Crawl(dt, at);
            else if (held) Hold(dt, at);
            else Swim(dt, at);
            return true;
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => isWet || phase.Value == crawling ? pace > 0.25f ? EnemyAnim.Move : EnemyAnim.Idle : base.ServerPose(next);

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (!isMarine && !isWet) amount = base.ServerFilterDamage(info, amount);
            if (isMarine && info.source == DamageSource.Vehicle) return 0f;
            if (amount <= 0f) return amount;
            lastHurt = Time.time;
            lostHealth += amount;
            manner.Hurt(info, amount);
            if (pod != null) pod.Alarm(this, info);
            return amount;
        }

        public override void ServerScare(Vector3 from, float seconds)
        {
            if (isMarine) return;
            if (isWet || phase.Value == crawling)
            {
                if (manner is ShoreManner shore) shore.Scare(from);
                return;
            }
            base.ServerScare(from, seconds);
        }

        public void WarnSwimmer(PlayerAgent player)
        {
            Cry(SfxId.SharkPass, 0.9f, 1f);
            WarnSwimmerRpc(RpcTarget.Single(player.OwnerClientId, RpcTargetUse.Temp));
        }

        [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
        void WarnSwimmerRpc(RpcParams rpcParams) => GameEvents.Notify(kind.name + " rondando você. Saia da água ou suba num barco!", UiTheme.bad);

        void Swim(float dt, Vector3 at)
        {
            Probe(dt, at);
            Vector3 toward = aim - at;
            float distance = toward.magnitude;
            float near = Mathf.Max(0.4f, kind.length * 0.35f);
            float want = wantSpeed * enemy.speedScale;
            if (distance < near * 2.5f) want *= Mathf.Clamp01((distance - near * 0.4f) / (near * 2.1f));
            Vector3 wish = distance > near ? toward / distance : face.sqrMagnitude > 0.01f ? face.normalized : bearing;
            wish = Bound(at, wish) + shun;
            float steepest = enemy.height > 2f ? 0.55f : 0.8f;
            float flat = Mathf.Max(0.05f, new Vector2(wish.x, wish.z).magnitude);
            wish.y = Mathf.Clamp(wish.y / flat, -steepest * 1.3f, steepest * 1.3f) * flat;
            if (wish.sqrMagnitude < 0.0001f) wish = bearing;
            float angle = Vector3.Angle(bearing, wish);
            float rate = turnRate * (pace > kind.walk * 1.6f ? 1.35f : 1f);
            turning = Mathf.MoveTowards(turning, Mathf.Min(rate, angle * 2.6f), rate * 2.4f * dt);
            bearing = Vector3.RotateTowards(bearing, wish.normalized, turning * Mathf.Deg2Rad * dt, 0f).normalized;
            float haste = Mathf.Max(1.2f, kind.run * (want > kind.run ? 1.5f : 0.75f));
            pace = Mathf.MoveTowards(pace, want * (angle > 100f ? 0.55f : 1f), haste * dt);
            Vector3 velocity = bearing * pace;
            velocity.y = Fit(at, velocity.y, dt);
            enemy.Glide(velocity, dt);
            enemy.ServerFace(bearing);
            Unstick(dt, at, want, distance);
        }

        float Fit(Vector3 at, float rise, float dt)
        {
            float low = SeaRoom.Floor(at.x, at.z) + Clearance();
            float high = SeaRoom.Top(at) - crest;
            if (high < low) high = low;
            float next = at.y + rise * dt;
            float limit = Mathf.Max(1.2f, kind.run * 0.5f);
            if (next > high) return Mathf.Clamp((high - at.y) * 3f, -limit, Mathf.Max(0f, rise));
            if (next < low) return Mathf.Clamp((low - at.y) * 4f, Mathf.Min(0f, rise), limit);
            return rise;
        }

        public float Clearance() => manner.hugsFloor ? 0.06f : Mathf.Min(0.7f, 0.2f + enemy.height * 0.25f);

        public float Column() => enemy.height + Clearance() + 0.35f;

        Vector3 Bound(Vector3 at, Vector3 wish)
        {
            float reach = Mathf.Clamp(kind.length * 0.7f + pace * 1.1f, 2f, 16f);
            float need = shoal ? enemy.height * 0.6f + 0.1f : Column();
            Vector3 flat = Flat(wish);
            if (flat.sqrMagnitude < 0.0001f) return wish;
            flat.Normalize();
            if (Flat(at).sqrMagnitude > SeaRoom.Reach() * SeaRoom.Reach()) return new Vector3(-at.x, 0f, -at.z).normalized;
            if (Roomy(at + flat * reach, need)) return wish;
            for (int i = 1; i <= 5; i++)
            {
                float angle = i * 32f;
                Vector3 left = Quaternion.Euler(0f, -angle, 0f) * flat;
                Vector3 right = Quaternion.Euler(0f, angle, 0f) * flat;
                bool first = Roomy(at + left * reach, need);
                bool second = Roomy(at + right * reach, need);
                if (!first && !second) continue;
                bool takesLeft = first && (!second || Vector3.Dot(left, bearing) >= Vector3.Dot(right, bearing));
                Vector3 way = takesLeft ? left : right;
                return new Vector3(way.x, wish.y * 0.3f, way.z);
            }
            return new Vector3(-flat.x, 0f, -flat.z);
        }

        static bool Roomy(Vector3 point, float column) => SeaRoom.Depth(point) > column && SeaRoom.IsSea(point);

        void Probe(float dt, Vector3 at)
        {
            probeTimer -= dt;
            if (probeTimer > 0f) return;
            probeTimer = probeStep + Random.value * 0.06f;
            shun = Vector3.zero;
            float reach = Mathf.Clamp(pace * 1.1f + kind.length * 0.6f, 1.5f, 14f);
            float girth = Mathf.Min(baseRadius, 1.2f);
            int count = Physics.SphereCastNonAlloc(middle, girth, bearing, hits, reach, Layers.groundMask | Layers.vehicleHullMask, QueryTriggerInteraction.Ignore);
            float nearest = float.MaxValue;
            int found = -1;
            for (int i = 0; i < count; i++)
            {
                if (hits[i].distance >= nearest || hits[i].distance <= 0f) continue;
                nearest = hits[i].distance;
                found = i;
            }
            if (found < 0) return;
            Vector3 normal = hits[found].normal;
            Vector3 slide = Vector3.ProjectOnPlane(bearing, normal);
            if (slide.sqrMagnitude < 0.04f) slide = Vector3.Cross(normal, Vector3.up);
            shun = (slide.normalized * 0.8f + normal * 0.9f) * Mathf.Lerp(2.2f, 0.6f, nearest / reach);
        }

        void Unstick(float dt, Vector3 at, float want, float distance)
        {
            stuckTimer += dt;
            if (want < 0.5f || distance < kind.length)
            {
                stuckTimer = 0f;
                stuckAnchor = at;
                return;
            }
            if (stuckTimer < 2.5f) return;
            bool stuck = (at - stuckAnchor).magnitude < Mathf.Min(0.6f, want * 0.5f);
            stuckTimer = 0f;
            stuckAnchor = at;
            if (!stuck) return;
            bearing = Quaternion.Euler(0f, Random.Range(120f, 240f), 0f) * Flat(bearing).normalized;
            manner.Lost();
        }

        void Hold(float dt, Vector3 at)
        {
            pace = Mathf.MoveTowards(pace, 0f, kind.run * dt);
            Vector3 way = bearing * pace;
            way.y = Mathf.Clamp((aim.y - at.y) * 2f, -1.2f, 1.2f);
            way.y = Fit(at, way.y, dt);
            enemy.Glide(way, dt);
            Vector3 turn = Flat(face);
            if (turn.sqrMagnitude > 0.01f) bearing = Vector3.RotateTowards(Flat(bearing).normalized, turn.normalized, turnRate * 0.6f * Mathf.Deg2Rad * dt, 0f);
            enemy.ServerFace(bearing);
        }

        public bool Launch(float forward, float up)
        {
            Vector3 flat = Flat(bearing).normalized;
            float seconds = up * 2f / gravity + 0.3f;
            Vector3 landing = position + flat * (forward * seconds);
            float need = enemy.height + Mathf.Min(1.5f, kind.length * 0.25f);
            refusal = "raso";
            if (!Roomy(position, need) || !Roomy(landing, need) || !Roomy(Vector3.Lerp(position, landing, 0.5f), enemy.height)) return false;
            refusal = "obstaculo";
            if (Physics.SphereCast(middle, Mathf.Min(baseRadius, 1f), flat + Vector3.up * 0.3f, out _, forward * seconds + kind.length * 0.5f, Layers.groundMask | Layers.vehicleHullMask, QueryTriggerInteraction.Ignore)) return false;
            refusal = "gente perto";
            if (kind.length > 5f && Crowded(landing, kind.length)) return false;
            refusal = null;
            flown = bearing * pace;
            leapVelocity = flat * forward + Vector3.up * up;
            isLeaping = true;
            held = false;
            Enter(leaping);
            return true;
        }

        static bool Crowded(Vector3 spot, float range)
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                if (Game.players[i] != null && Planar(Game.players[i].transform.position, spot) < range) return true;
            }
            IReadOnlyList<Vehicle> boats = Vehicle.all;
            for (int i = 0; i < boats.Count; i++)
            {
                if (boats[i] != null && Planar(boats[i].transform.position, spot) < range + 3f) return true;
            }
            return false;
        }

        void Fly(float dt, Vector3 at)
        {
            float top = SeaRoom.Top(at);
            float belly = at.y + enemy.height * 0.45f - top;
            if (belly <= 0f && leapVelocity.y > 0f) flown = Vector3.MoveTowards(flown, leapVelocity, 32f * dt);
            else
            {
                leapVelocity = flown;
                if (belly > 0f) leapVelocity.y -= gravity * dt;
                else leapVelocity *= Mathf.Exp(-2.2f * dt);
                flown = leapVelocity;
            }
            bool floored = at.y < SeaRoom.Floor(at.x, at.z) + Clearance() + 0.1f && leapVelocity.y < 0f;
            CollisionFlags touch = enemy.Glide(flown, dt);
            enemy.ServerFace(flown);
            pace = flown.magnitude;
            bool sunk = leapVelocity.y < 0f && at.y + enemy.height < top - 0.15f;
            if (!floored && !sunk && phaseClock < 6f && !((touch & CollisionFlags.Sides) != 0 && belly < 0f)) return;
            isLeaping = false;
            bearing = leapVelocity.sqrMagnitude > 0.1f ? leapVelocity.normalized : transform.forward;
            pace = Mathf.Min(pace, kind.run);
            Enter(swimming);
            manner.Landed();
        }

        public Vector3 crawlGoal { get; set; }
        public float crawlSpeed { get; set; } = 0.4f;

        void Crawl(float dt, Vector3 at)
        {
            Vector3 flat = Flat(crawlGoal - at);
            bool there = flat.magnitude < 0.5f;
            pace = Mathf.MoveTowards(pace, there ? 0f : crawlSpeed * enemy.speedScale, 2f * dt);
            if (!there) bearing = Vector3.RotateTowards(Flat(bearing).normalized, flat.normalized, 70f * Mathf.Deg2Rad * dt, 0f);
            Vector3 ground = GroundBelow(at);
            float floor = Mathf.Max(ground.y, SeaRoom.Floor(at.x, at.z));
            Vector3 velocity = bearing * pace;
            velocity.y = Mathf.Clamp((floor - at.y) * 6f, -3f, 3f);
            enemy.Glide(velocity, dt);
            enemy.ServerFace(bearing);
        }

        public bool crawlDone => Planar(crawlGoal, position) < 0.6f;

        public float Surface(float shown) => SeaRoom.Top(position) - enemy.height * (1f - shown);

        public float Under(float below) => SeaRoom.Level(position.x, position.z) - enemy.height - below;

        public bool Bite(PlayerAgent victim, float reach, float amount, bool drags)
        {
            if (victim == null || IsSheltered(victim) || !SeaRoom.Swims(victim)) return false;
            Vector3 mouth = middle + bearing * (kind.length * 0.42f);
            Vector3 gap = victim.transform.position + Vector3.up * 0.9f - mouth;
            Vector3 flank = victim.transform.position + Vector3.up * 0.9f - middle;
            if (gap.magnitude > reach && (kind.height > 0.5f || flank.magnitude > reach)) return false;
            Vector3 way = gap.sqrMagnitude > 0.01f ? gap.normalized : bearing;
            if (!enemy.Hurt(victim, amount, way, DamageSource.Melee)) return false;
            if (drags && victim.motor != null) victim.motor.ServerKnock(bearing * 3f + Vector3.down * 1.6f);
            return true;
        }

        public void Cry(SfxId sound, float volume, float pitch) => CryRpc(sound, volume, pitch);

        public void Turn(Vector3 way)
        {
            if (way.sqrMagnitude > 0.01f) bearing = way.normalized;
        }
    }
}
