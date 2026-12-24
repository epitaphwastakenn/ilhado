using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(60)]
    public class EnemyBehaviourCrowFlock : EnemyBehaviour
    {
        const byte perched = 0;
        const byte rising = 1;
        const byte circling = 2;
        const byte gathering = 3;
        const byte diving = 4;
        const byte scattering = 5;
        const byte landing = 6;
        const float probeInterval = 0.18f;
        const float bodyLift = 0.158f;
        const float duckHeight = 0.95f;
        const float duckHold = 0.7f;

        [System.Serializable]
        public struct Crow
        {
            public Transform body;
            public Transform head;
            public Transform beak;
            public Transform feet;
            public Transform folded;
            public Transform tail;
            public Transform wingL;
            public Transform tipL;
            public Transform wingR;
            public Transform tipR;
            public SphereCollider hit;
        }

        struct Flier
        {
            public Vector3 position;
            public Vector3 velocity;
            public Quaternion turn;
            public Vector3 rest;
            public Vector3 spot;
            public bool seated;
            public float restYaw;
            public float flap;
            public float open;
            public float seed;
            public float reach;
            public float fallSpeed;
            public bool fallen;
            public float roll;
        }

        public Crow[] crows = new Crow[0];
        public float altitude = 2.35f;
        public float orbit = 2.6f;
        public float diveSpeed = 9.2f;
        public float gatherTime = 0.9f;
        public float scatterTime = 1f;
        public float riseTime = 0.7f;
        public Vector2 divePause = new Vector2(1.2f, 2.3f);
        public float peckTick = 0.15f;
        public float peckRange = 1.7f;
        public float peckBase = 2f;
        public float peckEach = 0.5f;
        public float calmSeconds = 6f;
        public float blastWeakness = 2.4f;
        public float swatWeakness = 1.7f;
        public Renderer shown;
        public GameObject featherVfx;

        public readonly NetworkVariable<ushort> living = new NetworkVariable<ushort>(0);

        Flier[] fliers;
        Vector3 velocity;
        Vector3 diveWay;
        float diveWait;
        float peckWait;
        float side = 1f;
        float calm;
        float floor;
        float roof;
        float probeTimer;
        int probeTurn;
        float duck;
        Vector3 course;
        float cawWait;
        float cry;
        ushort shownLiving;
        bool placed;

        public override bool isBusy => phase.Value != perched;
        public override bool passesPlayers => phase.Value != perched;
        public int livingCount => Count(living.Value);

        protected override void Awake()
        {
            base.Awake();
            look.frozen = true;
            fliers = new Flier[crows.Length];
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            var random = new System.Random(enemy.lookSeed);
            float Next(float a, float b) => Mathf.Lerp(a, b, (float)random.NextDouble());
            for (int i = 0; i < fliers.Length; i++)
            {
                float angle = (i + Next(-0.3f, 0.3f)) * Mathf.PI * 2f / fliers.Length;
                float away = Next(0.35f, 1.15f);
                fliers[i] = new Flier { rest = new Vector3(Mathf.Sin(angle) * away, 0f, Mathf.Cos(angle) * away), restYaw = Next(0f, 360f), seed = Next(0f, 40f), reach = Next(0.75f, 1.25f), roll = Next(-1f, 1f), turn = Quaternion.identity };
            }
            shownLiving = living.Value;
            placed = false;
            if (!IsServer) return;
            living.Value = (ushort)((1 << crows.Length) - 1);
            shownLiving = living.Value;
        }

        public override void Enlarge(float scale)
        {
            altitude += 0.6f;
            orbit *= 1.3f;
            peckRange *= 1.3f;
        }

        public override void ServerBegin()
        {
            side = Random.value < 0.5f ? -1f : 1f;
            diveWait = Random.Range(0.8f, 1.6f);
            calm = 0f;
        }

        static int Count(int mask)
        {
            int count = 0;
            for (; mask != 0; mask &= mask - 1) count++;
            return count;
        }

        bool Lives(int index) => (living.Value & 1 << index) != 0;

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (cry > 0f) cry -= dt;
            return true;
        }

        void Feel(Vector3 position, float dt)
        {
            if (duck > 0f) duck -= dt;
            probeTimer -= dt;
            if (probeTimer > 0f) return;
            probeTimer = probeInterval;
            floor = Physics.Raycast(position + Vector3.up * 0.3f, Vector3.down, out RaycastHit ground, 12f, Layers.groundMask, QueryTriggerInteraction.Ignore) ? ground.point.y : SurfaceAt(position);
            roof = Physics.Raycast(position, Vector3.up, out RaycastHit top, 6f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore) ? top.point.y : position.y + 6f;
            if (course.sqrMagnitude < 0.01f || !Blocked(position.y + 0.45f)) return;
            if (!Blocked(floor + duckHeight + 0.45f)) duck = duckHold;

            bool Blocked(float level) => Physics.SphereCast(new Vector3(position.x, level, position.z), 0.38f, course, out RaycastHit wall, 1.8f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore) && wall.normal.y < 0.6f;
        }

        public override bool ServerMove(float dt, Vector3 position, Vector3 desired)
        {
            PlayerAgent target = enemy.target;
            Feel(position, dt);
            Vector3 wanted = Vector3.zero;
            float agility = 4f;
            switch (phase.Value)
            {
                case perched:
                    if (target != null || enemy.isAlerted)
                    {
                        Enter(rising);
                        CryRpc(SfxId.CrowFlurry, 1f, Random.Range(0.95f, 1.05f));
                        break;
                    }
                    wanted = Vector3.down * 3f;
                    break;
                case rising:
                    wanted = Vector3.up * Hover(position, floor);
                    if (phaseClock >= riseTime) Enter(circling);
                    break;
                case gathering:
                    if (target == null)
                    {
                        Enter(circling);
                        break;
                    }
                    enemy.Face(target.transform.position - position);
                    wanted = Vector3.up * Hover(position, floor);
                    if (phaseClock >= gatherTime) BeginDive(target, position);
                    break;
                case diving:
                    wanted = diveWay * diveSpeed;
                    agility = 16f;
                    enemy.Face(diveWay);
                    Peck(dt, position);
                    if (phaseClock > 1.5f || target == null || Vector3.Dot(target.transform.position + Vector3.up * 1.3f - position, diveWay) < -2.6f) Enter(scattering);
                    break;
                case scattering:
                    wanted = Flat(diveWay) * 2.5f + Vector3.up * Hover(position, floor);
                    if (phaseClock >= scatterTime) Enter(circling);
                    break;
                case landing:
                    wanted = Vector3.down * 2.4f;
                    if (target != null) Enter(rising);
                    else if (position.y < floor + 0.4f || phaseClock > 4f) Enter(perched);
                    break;
                default:
                    wanted = target != null ? Hunt(target, position, dt) : Roam(position, dt);
                    break;
            }
            velocity = Vector3.Lerp(velocity, wanted * enemy.speedScale, 1f - Mathf.Exp(-agility * dt));
            CollisionFlags touched = enemy.Glide(velocity, dt);
            if (phase.Value == diving && phaseClock > 0.15f && (touched & CollisionFlags.Below) != 0) Enter(scattering);
            if ((touched & CollisionFlags.Sides) == 0) return true;
            if (phase.Value == diving && phaseClock > 0.15f) Enter(scattering);
            else side = -side;
            return true;
        }

        float Hover(Vector3 position, float ground)
        {
            float goal = duck > 0f ? floor + duckHeight : Mathf.Min(ground + altitude, roof - 1.05f);
            return Mathf.Clamp((Mathf.Max(goal, ground + 0.9f) - position.y) * 3f, -4f, 4f);
        }

        Vector3 Hunt(PlayerAgent target, Vector3 position, float dt)
        {
            calm = 0f;
            Vector3 prey = target.transform.position;
            Vector3 offset = Flat(position - prey);
            float distance = offset.magnitude;
            Vector3 outward = distance > 0.1f ? offset / distance : enemy.facing;
            Vector3 goal = distance > orbit * 2.2f || !enemy.Reaches(target) ? prey : prey + Quaternion.Euler(0f, side * 55f, 0f) * outward * orbit;
            Vector3 way = enemy.Guide(new Vector3(position.x, floor, position.z), goal, dt);
            course = Flat(way).normalized;
            enemy.Face(prey - position);
            diveWait -= dt;
            if (diveWait <= 0f && distance < orbit * 2.4f && Mathf.Abs(prey.y - floor) < 2.4f && enemy.Reaches(target) && !IsSheltered(target))
            {
                Enter(gathering);
                CryRpc(SfxId.CrowCaw, 1f, Random.Range(0.92f, 1f));
            }
            return way * enemy.moveSpeed + Vector3.up * Hover(position, Mathf.Max(floor, Mathf.Min(prey.y, floor + 1.5f)));
        }

        Vector3 Roam(Vector3 position, float dt)
        {
            calm += dt;
            Vector3 back = Flat(enemy.home - position);
            if (calm > calmSeconds && back.magnitude < 1.4f)
            {
                Enter(landing);
                return Vector3.zero;
            }
            Vector3 way = back.magnitude > 1f ? enemy.Guide(new Vector3(position.x, floor, position.z), enemy.home, dt) : Vector3.zero;
            course = Flat(way).normalized;
            enemy.Face(way);
            return way * (enemy.moveSpeed * 0.6f) + Vector3.up * Hover(position, floor);
        }

        void BeginDive(PlayerAgent target, Vector3 position)
        {
            diveWait = Random.Range(divePause.x, divePause.y);
            if (!enemy.Reaches(target))
            {
                Enter(circling);
                return;
            }
            Vector3 aim = target.transform.position + Vector3.up * 1.35f + Vector3.ClampMagnitude(Flat(PlayerVelocity(target)) * 0.28f, 1.8f);
            diveWay = (aim - position).normalized;
            peckWait = 0f;
            Enter(diving);
            CryRpc(SfxId.CrowFlurry, 1f, 1.15f);
        }

        void Peck(float dt, Vector3 position)
        {
            peckWait -= dt;
            if (peckWait > 0f) return;
            peckWait = peckTick;
            float amount = peckBase + peckEach * livingCount;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player)) continue;
                if ((player.transform.position + Vector3.up * 1.2f - position).sqrMagnitude > peckRange * peckRange || !enemy.Reaches(player)) continue;
                enemy.Hurt(player, amount, diveWay, DamageSource.Melee);
            }
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            quietHit = true;
            if (info.source == DamageSource.Explosion || info.source == DamageSource.Fire) amount *= blastWeakness;
            else if (info.source == DamageSource.Melee) amount *= swatWeakness;
            if (phase.Value == perched || phase.Value == landing) Enter(rising);
            Cull(enemy.health.Value - amount, info.point);
            return amount;
        }

        void Cull(float left, Vector3 point)
        {
            int keep = left <= 0f ? 0 : Mathf.CeilToInt(left / enemy.healthMax.Value * crows.Length);
            ushort mask = living.Value;
            int excess = Count(mask) - keep;
            for (; excess > 0; excess--)
            {
                int choice = -1;
                float best = float.MaxValue;
                for (int i = 0; i < crows.Length; i++)
                {
                    if ((mask & 1 << i) == 0) continue;
                    float distance = (fliers[i].position - point).sqrMagnitude;
                    if (distance >= best) continue;
                    best = distance;
                    choice = i;
                }
                if (choice < 0) break;
                mask = (ushort)(mask & ~(1 << choice));
            }
            if (mask == living.Value) return;
            living.Value = mask;
            if (cry > 0f) return;
            cry = 0.5f;
            CryRpc(SfxId.CrowCaw, 0.9f, Random.Range(1.15f, 1.3f));
        }

        public override void ServerDied(DamageInfo info) => living.Value = 0;

        public override EnemyAnim ServerPose(EnemyAnim next) => EnemyAnim.Idle;

        protected override void Animate(float dt)
        {
            if (look.isDead || !LocalNear(40f)) return;
            cawWait -= dt;
            if (cawWait > 0f) return;
            cawWait = phase.Value == perched ? Random.Range(5f, 11f) : Random.Range(1.6f, 3.4f);
            Sfx.PlayAt(SfxId.CrowCaw, enemy.center, phase.Value == perched ? 0.45f : 0.75f, Random.Range(0.9f, 1.12f));
        }

        void LateUpdate()
        {
            if (!IsSpawned) return;
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            if (dt <= 0f) return;
            Vector3 center = transform.position;
            if (!placed)
            {
                placed = true;
                for (int i = 0; i < fliers.Length; i++) fliers[i].position = center + fliers[i].rest;
            }
            byte now = phase.Value;
            float clock = Time.time;
            probeTurn = (probeTurn + 1) % Mathf.Max(1, crows.Length);
            bool gone = look.isDead;
            for (int i = 0; i < crows.Length; i++)
            {
                if (gone || !Lives(i)) Drop(i, dt);
                else if (now == perched) Sit(i, center, dt, clock);
                else Fly(i, center, now, dt, clock);
            }
            int fallen = shownLiving & ~living.Value;
            for (int i = 0; i < crows.Length; i++) if ((fallen & 1 << i) != 0) BossFx.Spawn(featherVfx, fliers[i].position, Quaternion.identity, 1f);
            shownLiving = living.Value;
        }

        void Sit(int i, Vector3 center, float dt, float clock)
        {
            ref Flier flier = ref fliers[i];
            Crow crow = crows[i];
            if (i == probeTurn || !flier.seated)
            {
                flier.seated = true;
                Vector3 spot = center + flier.rest;
                if (Physics.Linecast(center + Vector3.up * 0.5f, spot + Vector3.up * 0.5f, out RaycastHit wall, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) spot = wall.point + Flat(center - wall.point).normalized * 0.25f;
                flier.spot = GroundBelow(spot);
            }
            float hop = Mathf.Max(0f, Mathf.Sin(clock * 5f + flier.seed) - 0.86f) * Mathf.Max(0f, Mathf.Sin(clock * 0.7f + flier.seed));
            Vector3 goal = flier.spot + Vector3.up * ((bodyLift + hop * 0.5f) * transform.localScale.x);
            flier.position = Vector3.Lerp(flier.position, goal, 1f - Mathf.Exp(-9f * dt));
            PlayerAgent near = NearestPlayer(center, 13f);
            float peck = near == null ? Mathf.Clamp01(Mathf.Sin(clock * 1.3f + flier.seed * 3f) * 3f - 1.6f) : 0f;
            float tilt = Mathf.Lerp(-24f, 26f, peck);
            Vector3 toward = near != null ? Flat(near.transform.position - flier.position) : Quaternion.Euler(0f, flier.restYaw + Mathf.Sin(clock * 0.3f + flier.seed) * 40f, 0f) * Vector3.forward;
            float yaw = toward.sqrMagnitude > 0.01f ? Mathf.Atan2(toward.x, toward.z) * Mathf.Rad2Deg : flier.restYaw;
            flier.turn = Quaternion.Slerp(flier.turn, Quaternion.Euler(tilt, yaw, 0f), 1f - Mathf.Exp(-7f * dt));
            flier.open = Mathf.MoveTowards(flier.open, 0f, dt * 6f);
            crow.head.localRotation = Quaternion.Slerp(crow.head.localRotation, Quaternion.Euler(-tilt * 0.6f + peck * Mathf.Abs(Mathf.Sin(clock * 9f + flier.seed)) * 46f, near != null ? 0f : Mathf.Sin(clock * 0.9f + flier.seed) * 34f, near != null ? flier.roll * 26f : Mathf.Sin(clock * 1.1f + flier.seed) * 12f), 1f - Mathf.Exp(-10f * dt));
            crow.feet.localRotation = Quaternion.Euler(-tilt, 0f, 0f);
            crow.beak.localRotation = Quaternion.identity;
            Place(i, crow, flier);
        }

        void Fly(int i, Vector3 center, byte now, float dt, float clock)
        {
            ref Flier flier = ref fliers[i];
            Crow crow = crows[i];
            if (flier.seated)
            {
                flier.seated = false;
                flier.velocity = Vector3.up * 2f;
            }
            float spread = now == gathering ? 0.42f : now == diving ? 0.3f : now == scattering ? 1.5f : now == landing ? 1f : 0.95f;
            float spin = clock * (now == gathering ? 5.2f : 2.3f) * (i % 2 == 0 ? 1f : 0.86f) + flier.seed;
            Vector3 orbiting = new Vector3(Mathf.Sin(spin), Mathf.Sin(clock * 1.9f + flier.seed * 2.1f) * 0.42f, Mathf.Cos(spin)) * (flier.reach * spread);
            Vector3 goal = center + orbiting;
            if (now == diving) goal -= transform.forward * (i * 0.24f - 0.5f);
            Vector3 pull = (goal - flier.position) * (now == diving ? 90f : 34f) - flier.velocity * (now == diving ? 12f : 7f);
            flier.velocity = Vector3.ClampMagnitude(flier.velocity + pull * dt, 15f);
            Vector3 next = flier.position + flier.velocity * dt;
            if (i == probeTurn && Physics.Linecast(center, next, out RaycastHit wall, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore))
            {
                next = wall.point + (center - wall.point).normalized * 0.3f;
                flier.velocity = Vector3.Reflect(flier.velocity, wall.normal) * 0.5f;
            }
            flier.position = next;
            Vector3 heading = Flat(flier.velocity).sqrMagnitude > 0.2f ? flier.velocity : transform.forward;
            float climb = Mathf.Clamp(flier.velocity.y / 5f, -1f, 1f);
            Vector3 aside = Vector3.Cross(Vector3.up, Flat(heading).normalized);
            float bank = Mathf.Clamp(Vector3.Dot(pull, aside) * -0.9f, -46f, 46f);
            Quaternion facing = Quaternion.LookRotation(new Vector3(heading.x, heading.y * 0.55f, heading.z)) * Quaternion.Euler(0f, 0f, bank);
            flier.turn = Quaternion.Slerp(flier.turn, facing, 1f - Mathf.Exp(-9f * dt));
            flier.open = Mathf.MoveTowards(flier.open, 1f, dt * 7f);
            flier.flap += dt * (now == rising || now == gathering ? 24f : 13f + climb * 8f);
            float glide = now == diving ? 0.85f : Mathf.Clamp01(-climb) * 0.6f;
            float beat = Mathf.Sin(flier.flap + flier.seed) * Mathf.Lerp(48f, 7f, glide);
            float follow = Mathf.Sin(flier.flap + flier.seed - 0.95f) * Mathf.Lerp(38f, 6f, glide);
            float sweep = now == diving ? 38f : 0f;
            crow.wingL.localRotation = Quaternion.Euler(0f, -sweep, -beat);
            crow.wingR.localRotation = Quaternion.Euler(0f, sweep, beat);
            crow.tipL.localRotation = Quaternion.Euler(0f, -sweep * 1.1f, -follow);
            crow.tipR.localRotation = Quaternion.Euler(0f, sweep * 1.1f, follow);
            crow.tail.localRotation = Quaternion.Euler(-climb * 18f, 0f, bank * 0.3f);
            crow.head.localRotation = Quaternion.Euler(-climb * 14f, Mathf.Sin(clock * 2.7f + flier.seed) * 14f, 0f);
            crow.beak.localRotation = Quaternion.Euler(now == gathering || now == diving ? 24f + Mathf.Sin(clock * 30f + flier.seed) * 12f : 0f, 0f, 0f);
            crow.feet.localRotation = Quaternion.Euler(now == diving ? -36f : 66f, 0f, 0f);
            flier.position += flier.turn * Vector3.up * (-Mathf.Cos(flier.flap + flier.seed) * 0.006f);
            Place(i, crow, flier);
        }

        void Drop(int i, float dt)
        {
            ref Flier flier = ref fliers[i];
            Crow crow = crows[i];
            if (crow.hit != null && crow.hit.enabled) crow.hit.enabled = false;
            if (flier.seated)
            {
                flier.seated = false;
                flier.velocity = Vector3.zero;
            }
            if (!flier.fallen)
            {
                flier.fallSpeed += 15f * dt;
                Vector3 step = Flat(flier.velocity) * (dt * 0.35f) + Vector3.down * (flier.fallSpeed * dt);
                if (Physics.Raycast(flier.position + Vector3.up * 0.25f, Vector3.down, out RaycastHit ground, 0.3f + flier.fallSpeed * dt, Layers.groundMask, QueryTriggerInteraction.Ignore))
                {
                    flier.fallen = true;
                    flier.position = ground.point + Vector3.up * (0.06f * transform.localScale.x);
                    flier.turn = Quaternion.FromToRotation(Vector3.up, ground.normal) * Quaternion.Euler(0f, flier.turn.eulerAngles.y, 168f);
                    if (LocalNear(24f)) Sfx.PlayAt(SfxId.ImpactFlesh, flier.position, 0.5f, 1.3f);
                }
                else
                {
                    flier.position += step;
                    flier.turn = Quaternion.Euler(260f * dt * flier.roll, 90f * dt, 420f * dt * (flier.roll > 0f ? 1f : -1f)) * flier.turn;
                }
                flier.open = Mathf.MoveTowards(flier.open, 0.999f, dt * 3f);
                Turn(crow, -18f, 26f);
            }
            else Turn(crow, 14f, 42f);
            crow.head.localRotation = Quaternion.Slerp(crow.head.localRotation, Quaternion.Euler(34f, 40f * flier.roll, 30f), 1f - Mathf.Exp(-8f * dt));
            crow.beak.localRotation = Quaternion.Euler(20f, 0f, 0f);
            Place(i, crow, flier);
        }

        static void Turn(Crow crow, float lift, float fold)
        {
            crow.wingL.localRotation = Quaternion.Euler(0f, -fold, -lift);
            crow.wingR.localRotation = Quaternion.Euler(0f, fold, lift);
            crow.tipL.localRotation = Quaternion.Euler(0f, -fold * 1.4f, -lift * 0.6f);
            crow.tipR.localRotation = Quaternion.Euler(0f, fold * 1.4f, lift * 0.6f);
        }

        void Place(int i, Crow crow, in Flier flier)
        {
            crow.body.SetPositionAndRotation(flier.position, flier.turn);
            bool open = flier.open > 0.35f;
            Vector3 wings = open ? Vector3.one * Mathf.Lerp(0.5f, 1f, (flier.open - 0.35f) / 0.65f) : Vector3.one * 0.0001f;
            crow.wingL.localScale = crow.wingR.localScale = wings;
            crow.folded.localScale = open ? Vector3.one * 0.0001f : Vector3.one;
            if (crow.hit == null) return;
            if (!crow.hit.enabled && !look.isDead && Lives(i)) crow.hit.enabled = true;
            crow.hit.center = crow.hit.transform.InverseTransformPoint(flier.position);
        }
    }
}
