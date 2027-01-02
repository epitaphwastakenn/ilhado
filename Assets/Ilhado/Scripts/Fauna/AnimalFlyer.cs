using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class AnimalFlyer : AnimalBehaviour
    {
        static readonly List<Obstacle> branches = new List<Obstacle>(32);

        Vector3 flight;
        Vector3 landing;
        bool airborne;
        bool perched;
        bool diving;
        float circleAngle;
        float circleUntil;
        float climb;
        float climbTimer;
        float flightAge;
        Vector3 feast;
        float feastUntil;

        bool soars => kind.home == AnimalHome.Air;
        public bool isFlying => airborne;
        public override float sleepRange => 160f;

        public override void ServerBegin()
        {
            base.ServerBegin();
            circleAngle = Random.Range(0f, 360f);
            if (soars && !isTamed)
            {
                transform.position += Vector3.up * Random.Range(20f, 28f);
                circleUntil = Time.time + Random.Range(25f, 60f);
                TakeOff(transform.position + Vector3.forward * 10f);
                return;
            }
            if (!isTamed && TryPerch(transform.position, 14f, out Vector3 branch))
            {
                transform.position = branch;
                Sit();
            }
        }

        protected override bool inAir => airborne;

        protected override bool TendAir(Vector3 goal, float gap)
        {
            if (Caged(out FarmShelter cage))
            {
                if (!perched && !airborne) TakeOff(cage.Point(Random.Range(0, cage.points.Length)));
                return true;
            }
            if (!perched && gap < 7f) return false;
            TakeOff(goal);
            return true;
        }

        bool Caged(out FarmShelter cage)
        {
            cage = FarmShelter.AviaryAt(transform.position);
            return cage != null && cage.isShut;
        }

        protected override void TendLanded()
        {
            airborne = false;
            perched = false;
            diving = false;
            flight = Vector3.zero;
        }

        void Sit()
        {
            airborne = false;
            perched = true;
            flight = Vector3.zero;
            enemy.SetSolid(false);
            Hold(Dozing() ? AnimalState.Sleep : AnimalState.Perch, 9f, 24f);
        }

        void Touch()
        {
            airborne = false;
            perched = false;
            flight = Vector3.zero;
            enemy.SetSolid(true);
            enemy.Halt();
            hasGoal = false;
            if (Time.time < feastUntil) Enter(AnimalState.Feed);
            else Hold(AnimalState.Idle, 0.6f, 1.6f);
        }

        void TakeOff(Vector3 to)
        {
            landing = Caged(out FarmShelter cage) && !cage.Holds(to) ? cage.Point(Random.Range(0, cage.points.Length)) : to;
            airborne = true;
            perched = false;
            diving = false;
            flightAge = 0f;
            hasGoal = false;
            enemy.SetSolid(false);
            Enter(AnimalState.Fly);
        }

        bool Dozing() => Game.world != null && !AnimalRoster.IsActive(kind, Game.world.isNight);

        public static bool TryPerch(Vector3 near, float range, out Vector3 spot)
        {
            spot = near;
            TerrainGenerator terrain = Game.terrain;
            branches.Clear();
            terrain.QueryObstacles(near, range, branches);
            for (int attempt = 0; attempt < 6 && branches.Count > 0; attempt++)
            {
                Obstacle tree = branches[Random.Range(0, branches.Count)];
                float ground = terrain.GetHeight(tree.position.x, tree.position.z);
                var top = new Vector3(tree.position.x, ground + 24f, tree.position.z);
                if (!Physics.Raycast(top, Vector3.down, out RaycastHit hit, 23.5f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore) || hit.point.y < ground + 1.6f) continue;
                if (!TreeBoughs.TryPick(hit.collider, out spot))
                {
                    if (hit.normal.y < 0.3f) continue;
                    spot = hit.point;
                }
                branches.Clear();
                return true;
            }
            branches.Clear();
            return false;
        }

        protected override void Sense(Vector3 position)
        {
            if (airborne)
            {
                minded = null;
                closeness = 9f;
                return;
            }
            base.Sense(position);
        }

        protected override void React(Vector3 position, float gap)
        {
            float near = perched ? 0.35f : 0.6f;
            if (closeness < near) ServerScare(minded.transform.position, 3f);
        }

        public override void ServerScare(Vector3 from, float seconds)
        {
            if (!IsServer || !isAlive || kind == null || state == AnimalState.Led || airborne) return;
            Vector3 away = Flat(transform.position - from).normalized;
            if (away.sqrMagnitude < 0.1f) away = enemy.facing;
            feastUntil = 0f;
            if (isTamed)
            {
                TakeOff(transform.position + Quaternion.Euler(0f, Random.Range(-70f, 70f), 0f) * away * 6f);
                return;
            }
            Vector3 far = transform.position + Quaternion.Euler(0f, Random.Range(-35f, 35f), 0f) * away * Random.Range(30f, 48f);
            if (soars) circleUntil = Time.time + Random.Range(20f, 40f);
            TakeOff(Spot(far));
            if (herd != null && !herd.isScared) herd.Startle(this, from, seconds);
        }

        Vector3 Spot(Vector3 around)
        {
            if (TryPerch(around, 20f, out Vector3 branch)) return branch;
            for (int i = 0; i < 8; i++)
            {
                Vector2 offset = Random.insideUnitCircle * (4f + i * 3f);
                Vector3 next = around + new Vector3(offset.x, 0f, offset.y);
                if (AnimalSystem.Stands(next, false)) return new Vector3(next.x, SurfaceAt(next), next.z);
            }
            Vector3 back = herd != null ? herd.home : transform.position;
            return new Vector3(back.x, SurfaceAt(back), back.z);
        }

        protected override Vector3 ServerLive(float dt, Vector3 position)
        {
            if (airborne) return Vector3.zero;
            if (state == AnimalState.Feed) return Feast(dt, position);
            if (state == AnimalState.Flee || state == AnimalState.Chase || state == AnimalState.Stalk || state == AnimalState.Alert) Hold(AnimalState.Idle, 0.5f, 1f);
            hunger = Mathf.Min(1f, hunger + dt / 200f);
            if (Time.time >= holdUntil && herd != null && !isTamed)
            {
                bool doze = Dozing();
                if (perched && doze)
                {
                    Hold(AnimalState.Sleep, 15f, 30f);
                    return Vector3.zero;
                }
                if (TryDive(position)) return Vector3.zero;
                if (soars || perched || Random.value < 0.22f)
                {
                    if (soars) circleUntil = Time.time + Random.Range(30f, 70f);
                    Vector3 around = herd.leader == this || herd.leader == null ? herd.home + Flat(Random.insideUnitSphere) * 26f : herd.leader.transform.position + Flat(Random.insideUnitSphere) * 7f;
                    bool ground = !doze && !soars && kind.id != "coruja_neve" && Random.value < 0.45f;
                    Vector3 next = Spot(around);
                    if (ground && AnimalSystem.Stands(around, false)) next = new Vector3(around.x, SurfaceAt(around), around.z);
                    TakeOff(next);
                    return Vector3.zero;
                }
            }
            return perched ? Vector3.zero : base.ServerLive(dt, position);
        }

        bool TryDive(Vector3 position)
        {
            string[] menu = AnimalRoster.PreyOf(kind.id);
            if (menu.Length == 0 || hunger < 0.5f) return false;
            AnimalSystem.Query(position, 34f, around);
            for (int i = 0; i < around.Count; i++)
            {
                if (around[i].isTamed || System.Array.IndexOf(menu, around[i].kind.id) < 0) continue;
                prey = around[i];
                TakeOff(prey.transform.position);
                diving = true;
                return true;
            }
            return false;
        }

        Vector3 Feast(float dt, Vector3 position)
        {
            if (Time.time > feastUntil)
            {
                circleUntil = Time.time + Random.Range(30f, 60f);
                TakeOff(Spot(herd != null ? herd.home : position));
                return Vector3.zero;
            }
            Vector3 offset = Flat(feast - position);
            enemy.Face(offset);
            return offset.magnitude > 0.9f ? offset.normalized * kind.walk : Vector3.zero;
        }

        public override bool ServerMove(float dt, Vector3 position, Vector3 desired)
        {
            if (isPerched) return true;
            if (!airborne) return perched;
            flightAge += dt;
            bool circling = soars && Time.time < circleUntil && !isTamed;
            Vector3 aim = landing;
            if (circling)
            {
                Vector3 center = herd != null ? herd.home : position;
                circleAngle += dt * kind.run / 24f * Mathf.Rad2Deg * 0.8f;
                aim = center + Quaternion.Euler(0f, circleAngle, 0f) * Vector3.forward * 24f;
                aim.y = SurfaceAt(center) + 24f + Mathf.Sin(Time.time * 0.21f + circleAngle * 0.01f) * 4f;
                if (flightAge > 8f && AnimalSystem.TryCarcass(position, 110f, out Vector3 meat))
                {
                    feast = meat;
                    feastUntil = Time.time + 32f;
                    Vector2 beside = Random.insideUnitCircle.normalized * 1.3f;
                    landing = new Vector3(meat.x + beside.x, SurfaceAt(meat), meat.z + beside.y);
                    circleUntil = 0f;
                }
            }
            else if (diving && prey != null && prey.isAlive) aim = prey.transform.position;
            Vector3 offset = aim - position;
            float flat = Flat(offset).magnitude;
            if (diving && prey != null && offset.magnitude < 1.2f)
            {
                AnimalBehaviour caught = prey;
                prey = null;
                diving = false;
                Vector3 place = caught.transform.position;
                DamageSystem.Apply(caught.enemyBody, new DamageInfo(30f, caught.enemyBody.center, Flat(offset), DamageSource.Melee).WithAttacker(AttackerKind.Enemy, enemy.attackerId, 0));
                hunger = 0f;
                feast = place;
                feastUntil = Time.time + 16f;
                landing = new Vector3(place.x + 0.5f, SurfaceAt(place), place.z);
                return true;
            }
            if (!circling && offset.magnitude < 0.45f || !circling && flightAge > 26f && flat < 4f)
            {
                transform.position = landing;
                if (landing.y > Game.terrain.GetHeight(landing.x, landing.z) + 1.4f) Sit();
                else Touch();
                return true;
            }
            float cruise = circling ? aim.y : diving ? aim.y : Mathf.Lerp(aim.y, Mathf.Max(aim.y, SurfaceAt(position)) + 7f, Mathf.InverseLerp(3f, 16f, flat));
            climbTimer -= dt;
            if (climbTimer <= 0f && !diving)
            {
                climbTimer = 0.25f;
                Vector3 ahead = flight.sqrMagnitude > 0.5f ? flight.normalized : enemy.facing;
                bool blocked = flat > 5f && Physics.Raycast(position + Vector3.up * 0.2f, Flat(ahead).normalized, 7f, Layers.worldMask | Layers.structureMask | Layers.defaultMask, QueryTriggerInteraction.Ignore);
                climb = blocked ? Mathf.Min(12f, climb + 3f) : Mathf.Max(0f, climb - 1f);
            }
            float pace = kind.run * (circling ? 0.8f : Mathf.Lerp(0.35f, 1f, Mathf.InverseLerp(0.5f, 6f, offset.magnitude)));
            Vector3 want = Flat(offset).normalized * (flat > 0.3f ? pace : flat * 2f);
            want.y = Mathf.Clamp((cruise + climb - position.y) * 1.4f, -pace * 0.7f, pace * 0.6f);
            flight = Vector3.Lerp(flight, want, 1f - Mathf.Exp(-(flat < 6f ? 5f : 2.2f) * dt));
            float floor = SurfaceAt(position) + 0.02f;
            enemy.Drift(flight, dt);
            if (transform.position.y < floor) transform.position = new Vector3(transform.position.x, floor, transform.position.z);
            if (Flat(flight).sqrMagnitude > 0.2f) enemy.Face(flight);
            return true;
        }

        protected override void OnHurt(PlayerAgent attacker, DamageInfo info, float amount) => ServerScare(attacker != null ? attacker.transform.position : info.point, 6f);

        public override void ServerDied(DamageInfo info)
        {
            airborne = false;
            perched = false;
            base.ServerDied(info);
        }
    }
}
