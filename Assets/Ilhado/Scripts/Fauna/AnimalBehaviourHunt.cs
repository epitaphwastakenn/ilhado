using UnityEngine;

namespace Ilhado
{
    public partial class AnimalBehaviour
    {
        protected PlayerAgent quarry;
        protected AnimalBehaviour prey;
        protected float huntWait;
        float chaseUntil;
        Vector3 chaseStart;
        int bitesLeft;
        bool struck;
        float strikeWait;
        float watchedFor;
        Vector3 carcass;
        float carcassUntil;

        public PlayerAgent hunting => quarry;
        public AnimalBehaviour hunted => prey;
        protected float reach => enemy.attackRange;

        public void ServerAnger(PlayerAgent player, float seconds, int bites)
        {
            if (!IsServer || !isAlive || player == null || kind.damage <= 0f || IsSheltered(player)) return;
            quarry = player;
            prey = null;
            bitesLeft = Mathf.Max(bitesLeft, bites);
            chaseUntil = Time.time + seconds;
            chaseStart = transform.position;
            strikeWait = Mathf.Max(strikeWait, 0.35f);
            hasGoal = false;
            if (state != AnimalState.Attack) Enter(AnimalState.Chase);
        }

        public void ServerStarve()
        {
            hunger = 1f;
            huntWait = 0f;
        }

        bool TryHunt(Vector3 position)
        {
            if (!isCalm && state != AnimalState.Alert || Time.time < huntWait || hunger < 0.45f || state == AnimalState.Sleep) return false;
            huntWait = Time.time + 0.8f;
            string[] menu = AnimalRoster.PreyOf(kind.id);
            if (menu.Length > 0)
            {
                AnimalSystem.Query(position, 36f, around);
                AnimalBehaviour best = null;
                float near = float.MaxValue;
                for (int i = 0; i < around.Count; i++)
                {
                    AnimalBehaviour other = around[i];
                    float distance = Planar(other.transform.position, position);
                    if (other.isTamed || distance >= near || System.Array.IndexOf(menu, other.kind.id) < 0) continue;
                    near = distance;
                    best = other;
                }
                if (best != null)
                {
                    BeginStalk(null, best);
                    return true;
                }
            }
            if (AnimalRoster.Scavenges(kind.id) && hunger > 0.5f && AnimalSystem.TryCarcass(position, 70f, out Vector3 meat))
            {
                BeginFeast(meat);
                return true;
            }
            if (kind.damage <= 0f || minded == null || closeness > 1f && !Smells(minded, position) || !AnimalSystem.ServerMayHunt(minded, this)) return false;
            BeginStalk(minded, null);
            AnimalSystem.ServerMarkHunt(minded, herd);
            if (herd == null) return true;
            for (int i = 0; i < herd.members.Count; i++) if (herd.members[i] != this && herd.members[i].isCalm) herd.members[i].BeginStalk(minded, null);
            return true;
        }

        bool Smells(PlayerAgent player, Vector3 position) => Planar(player.transform.position, position) < kind.alert * 0.85f && Spots(player, position);

        void BeginStalk(PlayerAgent player, AnimalBehaviour other)
        {
            quarry = player;
            prey = other;
            watchedFor = 0f;
            hasGoal = false;
            bitesLeft = other != null ? 3 : herd != null && herd.members.Count > 2 ? Random.Range(1, 3) : 2;
            chaseStart = transform.position;
            Enter(AnimalState.Stalk);
        }

        bool Lost(Vector3 position)
        {
            if (prey != null) return !prey.isAlive || !prey.IsSpawned;
            return quarry == null || !quarry.IsSpawned || !quarry.isAlive || IsSheltered(quarry) || quarry.seat != null && quarry.seat.isSeated;
        }

        Vector3 QuarryPoint() => prey != null ? prey.transform.position : quarry.transform.position;

        protected void GiveUp(float rest)
        {
            quarry = null;
            prey = null;
            bitesLeft = 0;
            huntWait = Time.time + rest;
            peaceUntil = Time.time + 9f;
            hasGoal = false;
            if (herd != null && herd.leader == this) herd.Hold(AnimalState.Graze, Vector3.Lerp(chaseStart, herd.home, 0.5f), 20f);
            Hold(AnimalState.Idle, 0.8f, 2f);
        }

        Vector3 StalkQuarry(float dt, Vector3 position)
        {
            if (Lost(position) || phaseClock > 32f)
            {
                GiveUp(40f);
                return Vector3.zero;
            }
            Vector3 offset = Flat(QuarryPoint() - position);
            float distance = offset.magnitude;
            enemy.Face(offset);
            float pounce = Mathf.Clamp(kind.run * 1.05f, 4f, 11f) * (kind.id == "jacare" ? 0.7f : 1f);
            if (distance > 60f)
            {
                GiveUp(30f);
                return Vector3.zero;
            }
            if (prey != null)
            {
                if (distance < pounce)
                {
                    BeginChase(8f);
                    return Vector3.zero;
                }
                return Go(position, prey.transform.position, kind.walk * 1.5f, dt);
            }
            Vector3 gaze = quarry.transform.forward;
            bool watched = distance < 26f && Vector3.Angle(gaze, -offset) < 32f;
            if (watched)
            {
                watchedFor += dt;
                if (distance < pounce * 1.25f || herd != null && herd.members.Count > 2 && watchedFor > 2f)
                {
                    BeginChase(7f);
                    return Vector3.zero;
                }
                if (watchedFor < 5f) return Vector3.zero;
                AnimalSystem.ServerCoolHunt(quarry, 90f);
                Vector3 from = quarry.transform.position;
                GiveUp(70f);
                ServerScare(from, 3f);
                return Vector3.zero;
            }
            watchedFor = Mathf.Max(0f, watchedFor - dt * 0.4f);
            if (distance < pounce)
            {
                BeginChase(7f);
                return Vector3.zero;
            }
            return Go(position, quarry.transform.position, kind.walk * (distance > 20f ? 2f : 1.4f), dt);
        }

        void BeginChase(float seconds)
        {
            chaseUntil = Time.time + seconds;
            chaseStart = transform.position;
            strikeWait = 0.25f;
            Enter(AnimalState.Chase);
        }

        Vector3 ChaseQuarry(float dt, Vector3 position)
        {
            strikeWait -= dt;
            bool weak = enemy.health01 < 0.3f;
            if (Lost(position) || Time.time > chaseUntil || Planar(position, chaseStart) > 45f || bitesLeft <= 0 || weak && quarry != null)
            {
                Vector3 from = quarry != null ? quarry.transform.position : position;
                bool retreat = quarry != null && (weak || bitesLeft <= 0);
                if (quarry != null) AnimalSystem.ServerCoolHunt(quarry, 150f);
                GiveUp(prey != null ? 25f : 90f);
                if (retreat) ServerScare(from, weak ? 9f : 4f);
                return Vector3.zero;
            }
            Vector3 target = QuarryPoint();
            Vector3 offset = Flat(target - position);
            float distance = offset.magnitude;
            enemy.Face(offset);
            float bodyGap = prey != null ? prey.enemyBody.radius : kind.id == "cascavel" ? 0.75f : 0.3f;
            if (distance < reach + bodyGap && Mathf.Abs(target.y - position.y) < enemy.height + 1.2f)
            {
                if (strikeWait > 0f) return Vector3.zero;
                struck = false;
                Enter(AnimalState.Attack);
                return Vector3.zero;
            }
            if (kind.id == "cascavel")
            {
                quarry = null;
                prey = null;
                bitesLeft = 0;
                patience = 1.2f;
                Enter(AnimalState.Warn);
                return Vector3.zero;
            }
            if (phaseClock < 0.45f) return Vector3.zero;
            Vector3 lead = prey != null ? Flat(prey.enemyBody.velocity) * 0.25f : Vector3.zero;
            if (distance < 5f) return Course(position, (offset + lead).normalized, kind.run, dt, distance);
            Vector3 way = enemy.Guide(position, target + lead, dt);
            return way.sqrMagnitude > 0.01f ? way * kind.run : Course(position, offset / distance, kind.run, dt, distance);
        }

        Vector3 StrikeQuarry(Vector3 position)
        {
            if (quarry == null && prey == null)
            {
                Hold(AnimalState.Idle, 0.5f, 1f);
                return Vector3.zero;
            }
            Vector3 target = QuarryPoint();
            Vector3 offset = Flat(target - position);
            float distance = offset.magnitude;
            if (phaseClock < strikeMark)
            {
                enemy.Face(offset);
                if (kind.id == "cascavel") return distance > 0.7f ? offset.normalized * 3.6f : Vector3.zero;
                return distance > reach * 0.8f ? offset.normalized * (kind.run * 0.45f) : Vector3.zero;
            }
            if (!struck)
            {
                struck = true;
                bitesLeft--;
                Bite(distance, offset);
            }
            if (phaseClock < strikeSeconds) return Vector3.zero;
            strikeWait = Random.Range(0.6f, 1.1f);
            if (prey != null && !prey.isAlive || prey == null && quarry == null)
            {
                if (state == AnimalState.Attack) GiveUp(60f);
                return Vector3.zero;
            }
            Enter(AnimalState.Chase);
            return Vector3.zero;
        }

        void Bite(float distance, Vector3 offset)
        {
            Vector3 direction = offset.sqrMagnitude > 0.001f ? offset.normalized : enemy.facing;
            if (prey != null)
            {
                if (distance > reach + prey.enemyBody.radius + 0.9f || !prey.isAlive) return;
                Vector3 place = prey.transform.position;
                DamageSystem.Apply(prey.enemyBody, new DamageInfo(Mathf.Max(18f, kind.damage * 1.8f), prey.enemyBody.center, direction, DamageSource.Melee).WithAttacker(AttackerKind.Enemy, enemy.attackerId, 0));
                if (!prey.isAlive) BeginFeast(place);
                return;
            }
            if (quarry == null || distance > reach + 0.55f || Vector3.Angle(enemy.facing, direction) > 65f || IsSheltered(quarry) || !enemy.Reaches(quarry)) return;
            PlayerAgent victim = quarry;
            if (!enemy.Hurt(victim, kind.damage, direction, DamageSource.Melee) || victim.vitals == null || !victim.vitals.isAlive) return;
            if (enemy.hitKnockback > 0f && victim.motor != null) victim.motor.ServerKnock(direction * enemy.hitKnockback + Vector3.up * (enemy.hitKnockback * 0.3f));
            if (enemy.poisonDps > 0f) victim.vitals.ApplyPoison(enemy.poisonDps, enemy.poisonSeconds);
        }

        protected void BeginFeast(Vector3 place)
        {
            prey = null;
            quarry = null;
            hunger = 0f;
            carcass = place;
            carcassUntil = Time.time + Random.Range(12f, 18f);
            huntWait = Time.time + 120f;
            Enter(AnimalState.Feed);
        }

        Vector3 EatCarcass(float dt, Vector3 position)
        {
            if (Time.time > carcassUntil)
            {
                Hold(AnimalState.Rest, 15f, 30f);
                return Vector3.zero;
            }
            Vector3 offset = Flat(carcass - position);
            float distance = offset.magnitude;
            if (distance > kind.length * 0.5f + 0.5f)
            {
                carcassUntil += dt;
                if (phaseClock < 25f) return Go(position, carcass, distance > 8f ? kind.run * 0.45f : kind.walk, dt);
                Hold(AnimalState.Idle, 1f, 3f);
                return Vector3.zero;
            }
            enemy.Face(offset);
            return Vector3.zero;
        }
    }
}
