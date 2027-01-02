using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class AnimalBehaviour : EnemyBehaviour
    {
        public const byte tamedTrait = 1;
        public const byte saddledTrait = 2;
        public const byte pennedTrait = 4;
        public const byte productTrait = 8;
        public const byte carryingTrait = 16;

        static readonly float[] courseAngles = { 0f, 28f, -28f, 56f, -56f, 88f, -88f, 125f, -125f, 180f };
        protected static readonly List<AnimalBehaviour> around = new List<AnimalBehaviour>(32);
        static readonly List<Obstacle> trunks = new List<Obstacle>(16);

        public NetworkVariable<byte> traits = new NetworkVariable<byte>(0);
        public NetworkVariable<FixedString32Bytes> petName = new NetworkVariable<FixedString32Bytes>();

        public bool standIn;

        protected BeastBody body;
        protected float holdUntil;
        protected Vector3 goal;
        protected bool hasGoal;
        float goalUntil;
        float senseTimer;
        float courseTimer;
        Vector3 courseShown;
        float courseSide = 1f;
        float callAt;
        float hurtAt;
        bool mourned;
        AnimalKind book;
        bool young;
        bool bookRead;

        public AnimalKind kind
        {
            get
            {
                if (bookRead) return book;
                if (enemy == null) enemy = GetComponent<Enemy>();
                book = AnimalRoster.KindOf(enemy.enemyId, out young);
                bookRead = true;
                return book;
            }
        }

        public bool isYoung => kind != null && young;
        public Enemy enemyBody => enemy;
        public string id => enemy != null ? enemy.enemyId : null;
        public AnimalState state => (AnimalState)phase.Value;
        public AnimalHerd herd { get; private set; }
        public bool isTamed => Has(tamedTrait);
        public bool isWild => !Has(tamedTrait);
        public bool isAlive => enemy != null && enemy.isAlive;
        public bool isCalm => state <= AnimalState.Curious || state == AnimalState.Perch;
        public bool kept { get; set; }
        public virtual bool swims => kind != null && kind.swims;
        public virtual float sleepRange => 130f;
        public override bool isBusy => false;
        public override bool passesPlayers => false;

        public bool Has(byte trait) => (traits.Value & trait) != 0;

        public void ServerMark(byte trait, bool on)
        {
            if (!IsServer) return;
            byte next = (byte)(on ? traits.Value | trait : traits.Value & ~trait);
            if (next != traits.Value) traits.Value = next;
        }

        protected override void Awake()
        {
            base.Awake();
            body = GetComponent<BeastBody>();
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            AnimalSystem.Register(this);
            if (body != null) body.Dress(enemy.lookSeed);
            shownClip = null;
            TendSpawned();
        }

        public override void OnNetworkDespawn()
        {
            TendDespawned();
            AnimalSystem.Unregister(this);
            if (herd != null) herd.Leave(this);
            herd = null;
            base.OnNetworkDespawn();
        }

        public override void OnDestroy()
        {
            AnimalSystem.Unregister(this);
            base.OnDestroy();
        }

        public void ServerJoin(AnimalHerd next)
        {
            if (herd == next) return;
            if (herd != null) herd.Leave(this);
            herd = next;
            if (next != null) next.Add(this);
        }

        public override void ServerBegin()
        {
            if (herd == null) ServerJoin(new AnimalHerd(transform.position));
            senseTimer = Random.Range(0f, 0.3f);
            hunger = Random.Range(0.2f, 0.9f);
            huntWait = Time.time + Random.Range(6f, 25f);
            holdUntil = Time.time + Random.Range(0.5f, 4f);
        }

        protected void Enter(AnimalState next)
        {
            if (phase.Value == (byte)next) return;
            phase.Value = (byte)next;
            phaseClock = 0f;
        }

        public void ServerStay(AnimalState next, float seconds)
        {
            if (!IsServer) return;
            Enter(next);
            hasGoal = false;
            holdUntil = Time.time + seconds;
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (kind == null || enemy.isStaggered) return true;
            if (TendServer(dt, position, ref desired)) return true;
            senseTimer -= dt;
            if (senseTimer <= 0f)
            {
                senseTimer = Random.Range(0.22f, 0.34f);
                Sense(position);
            }
            desired = ServerLive(dt, position);
            if (desired.sqrMagnitude > 0.01f) desired += Spacing(position);
            return true;
        }

        protected virtual Vector3 ServerLive(float dt, Vector3 position)
        {
            Grow(dt);
            switch (state)
            {
                case AnimalState.Curious: return BeCurious(position);
                case AnimalState.Alert: return StayAlert(position);
                case AnimalState.Flee: return RunAway(dt, position);
                case AnimalState.Warn: return GiveWarning(position);
                case AnimalState.Ball: return StayCurled(position);
                case AnimalState.Stalk: return StalkQuarry(dt, position);
                case AnimalState.Chase: return ChaseQuarry(dt, position);
                case AnimalState.Attack: return StrikeQuarry(position);
                case AnimalState.Feed: return EatCarcass(dt, position);
                default: return LiveCalm(dt, position);
            }
        }

        public override bool ServerMove(float dt, Vector3 position, Vector3 desired) => swims && Float(dt, position, desired);

        protected bool Float(float dt, Vector3 position, Vector3 desired)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return false;
            float water = terrain.WaterLevelAt(position.x, position.z);
            float wade = AnimalRoster.WaterlineOf(kind, enemy.height);
            if (terrain.GetHeight(position.x, position.z) > water - wade - 0.1f || position.y > water + 0.4f) return false;
            Vector3 velocity = Vector3.MoveTowards(Flat(enemy.velocity), Flat(desired) * 0.7f, 5f * dt);
            velocity.y = Mathf.Clamp((water - wade - position.y) * 3f, -2.5f, 2.5f);
            enemy.Glide(velocity, dt);
            return true;
        }

        public Vector3 Go(Vector3 position, Vector3 to, float speed, float dt)
        {
            Vector3 offset = Flat(to - position);
            float distance = offset.magnitude;
            if (distance < 0.25f) return Vector3.zero;
            return Course(position, offset / distance, speed, dt, distance);
        }

        public Vector3 Course(Vector3 position, Vector3 direction, float speed, float dt = 0.02f, float limit = 40f)
        {
            courseTimer -= dt;
            if (courseTimer <= 0f || courseShown.sqrMagnitude < 0.01f || Vector3.Dot(courseShown, direction) < -0.4f && courseTimer < 0.15f)
            {
                courseTimer = 0.3f;
                courseShown = BestCourse(position, direction, speed, limit);
            }
            return courseShown * speed;
        }

        Vector3 BestCourse(Vector3 position, Vector3 direction, float speed, float limit)
        {
            float far = Mathf.Min(limit, 2.2f + speed * 0.9f);
            float near = Mathf.Min(far, 1.1f + speed * 0.25f);
            Vector3 best = Vector3.zero;
            float bestCost = float.MaxValue;
            for (int i = 0; i < courseAngles.Length; i++)
            {
                float angle = courseAngles[i] * courseSide;
                float cost = Mathf.Abs(angle) * 0.01f;
                if (cost >= bestCost) break;
                Vector3 way = Quaternion.Euler(0f, angle, 0f) * direction;
                cost += Hardness(position, way, near) * 3f + Hardness(position, way, far);
                if (cost >= bestCost) continue;
                bestCost = cost;
                best = way;
                if (cost < 0.005f) break;
            }
            if (Vector3.Dot(Vector3.Cross(direction, best), Vector3.up) < 0f) courseSide = -1f;
            else if (best != direction) courseSide = 1f;
            return bestCost > 4.5f ? Vector3.zero : best;
        }

        float Hardness(Vector3 position, Vector3 way, float reach)
        {
            TerrainGenerator terrain = Game.terrain;
            Vector3 point = position + way * reach;
            if (!CanStand(terrain, position, point, reach)) return 1.6f;
            float cost = 0f;
            trunks.Clear();
            terrain.QueryObstacles(point, enemy.radius + 0.4f, trunks);
            if (trunks.Count > 0) cost += 0.5f;
            trunks.Clear();
            return cost;
        }

        protected virtual bool CanStand(TerrainGenerator terrain, Vector3 position, Vector3 point, float reach)
        {
            float ground = terrain.GetHeight(point.x, point.z);
            float water = terrain.WaterLevelAt(point.x, point.z);
            if (!swims && ground < water - Mathf.Min(0.35f, enemy.height * 0.4f)) return false;
            if (!isTamed && Game.pois != null && Game.pois.IsSafeZone(point) && !Game.pois.IsSafeZone(position)) return false;
            if (terrain.IsCaveFootprint(point.x, point.z) != terrain.IsCaveFootprint(position.x, position.z)) return false;
            if (Deadzone.Contains(point, 6f) && !Deadzone.Contains(position, 6f)) return false;
            float here = terrain.GetHeight(position.x, position.z);
            return Mathf.Abs(Mathf.Max(ground, water - 0.5f) - Mathf.Max(here, water - 0.5f)) < 0.35f + reach * 0.75f;
        }

        Vector3 Spacing(Vector3 position)
        {
            if (herd == null) return Vector3.zero;
            Vector3 push = Vector3.zero;
            for (int i = 0; i < herd.members.Count; i++)
            {
                AnimalBehaviour other = herd.members[i];
                if (other == this || other == null) continue;
                Vector3 offset = Flat(position - other.transform.position);
                float room = (kind.length + other.kind.length) * 0.6f;
                float distance = offset.magnitude;
                if (distance >= room || distance < 0.001f) continue;
                push += offset / distance * (1f - distance / room);
            }
            return Vector3.ClampMagnitude(push, 1f) * (kind.walk * 1.2f);
        }

        protected virtual string OutlookClip() => null;

        protected bool floating => swims && Game.worldReady && transform.position.y < Game.terrain.WaterLevelAt(transform.position.x, transform.position.z) - enemy.height * 0.55f;

        protected override void ShowPhase(byte value)
        {
            AnimalState next = (AnimalState)value;
            if (next == AnimalState.Warn || next == AnimalState.Chase) Cry(AnimalMood.Alert, 1f);
            else if (next == AnimalState.Attack) Cry(AnimalMood.Attack, 1f);
            else if (next == AnimalState.Flee && Random.value < 0.5f || next == AnimalState.Alert && Random.value < 0.35f) Cry(AnimalMood.Alert, 0.7f);
        }

        public Transform Bone(string boneName)
        {
            Transform found = body != null ? body.Bone(boneName) : null;
            if (found != null || look == null || look.visual == null) return found;
            foreach (Transform part in look.visual.GetComponentsInChildren<Transform>(true)) if (part.name == boneName) return part;
            return null;
        }

        protected void Cry(AnimalMood mood, float volume)
        {
            if (look.muted || !LocalNear(70f)) return;
            AnimalVoice.Play(id, mood, enemy.center, isYoung, volume);
            callAt = Time.time + AnimalVoice.NextCall(id);
        }

        void Speak()
        {
            if (look.isDead)
            {
                if (!mourned) Cry(AnimalMood.Death, 1f);
                mourned = true;
                return;
            }
            mourned = false;
            if (look.hurt01 > 0.6f && Time.time > hurtAt)
            {
                hurtAt = Time.time + 0.9f;
                Cry(AnimalMood.Hurt, 1f);
            }
            if (callAt <= 0f) callAt = Time.time + AnimalVoice.NextCall(id) * Random.Range(0.3f, 1f);
            if (Time.time < callAt) return;
            if (isCalm && state != AnimalState.Sleep && state != AnimalState.Alert) Cry(AnimalMood.Calm, 0.8f);
            else callAt = Time.time + 5f;
        }

        protected override void Animate(float dt)
        {
            TendLook(dt);
            Speak();
            if (body == null) return;
            if (look.isDead)
            {
                body.Fall(dt);
                return;
            }
            Act(dt);
            body.gazeWeight = Mathf.MoveTowards(body.gazeWeight, Attention(), dt * 2.5f);
            body.Tick(dt);
        }

        protected virtual float Attention()
        {
            switch (state)
            {
                case AnimalState.Alert:
                case AnimalState.Warn:
                case AnimalState.Stalk:
                case AnimalState.Curious: return 1f;
                case AnimalState.Watch:
                case AnimalState.Perch:
                case AnimalState.Chase:
                case AnimalState.Attack: return 0.6f;
                case AnimalState.Idle: return 0.35f;
                default: return 0f;
            }
        }

        public bool LeavesLoot(DamageInfo info) => info.attackerKind != AttackerKind.Enemy;

        public override void ServerDied(DamageInfo info)
        {
            TendDied();
            AnimalSystem.ServerReportDeath(this, info);
            AnimalSystem.ServerBury(this);
            if (herd != null)
            {
                herd.Startle(this, info.fromPlayer && Game.FindPlayer(info.attackerClientId) != null ? Game.FindPlayer(info.attackerClientId).transform.position : transform.position, 9f);
                herd.Leave(this);
                herd = null;
            }
        }
    }
}
