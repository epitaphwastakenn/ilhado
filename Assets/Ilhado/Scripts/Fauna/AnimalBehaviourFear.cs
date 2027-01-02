using UnityEngine;

namespace Ilhado
{
    public partial class AnimalBehaviour
    {
        protected PlayerAgent minded;
        protected float closeness = 9f;
        Vector3 fearPoint;
        float fearUntil;
        float panicAt;
        Vector3 panicFrom;
        float panicSeconds;
        float fleeStart;
        float patience;
        float peaceUntil;
        float trust;
        float zigzag;
        float zigzagAt;
        Vector3 liftSpot;
        float liftAt;
        float liftUntil;

        protected float AlertRange(PlayerAgent player, float distance, Vector3 position)
        {
            PlayerTrace trace = Game.enemies.TraceOf(player);
            if (trace == null) return 0f;
            float range = kind.alert;
            if (player.seat != null && player.seat.isSeated) return player.seat.vehicle.engineOn ? Mathf.Max(20f, range * 1.5f) : range * 0.8f;
            range *= trace.prone ? 0.4f : trace.crouched ? 0.6f : trace.running ? 1.4f : trace.speed < 0.4f ? 0.75f : 1f;
            if (state == AnimalState.Sleep) range *= 0.5f;
            range *= 1f - trust * 0.55f;
            range *= Mathf.Lerp(1f, Weather.visionScale, 0.6f);
            if (!trace.running && Vector3.Angle(enemy.facing, Flat(player.transform.position - position)) > 110f) range *= 0.65f;
            return range;
        }

        protected virtual void Sense(Vector3 position)
        {
            if (panicAt > 0f && Time.time >= panicAt)
            {
                panicAt = 0f;
                ServerScare(panicFrom, panicSeconds);
            }
            LiftHead();
            minded = null;
            closeness = 9f;
            if (isTamed || state == AnimalState.Attack) return;
            if (state == AnimalState.Flee)
            {
                if (kind.id == "tatu" && NearestPlayer(position, 2.6f) != null) Curl(5f);
                return;
            }
            float gap = 0f;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || !player.IsSpawned || !player.isAlive || player.vitals.isAway) continue;
                float distance = Vector3.Distance(player.transform.position, position);
                if (distance > 70f) continue;
                float range = AlertRange(player, distance, position);
                if (range <= 0f || distance / range >= closeness) continue;
                if (distance < range * 1.1f && distance > 3f && !Spots(player, position)) continue;
                closeness = distance / range;
                minded = player;
                gap = distance;
            }
            bool quiet = minded != null && closeness < 1.4f && Game.enemies.TraceOf(minded).speed < 1.6f;
            trust = Mathf.MoveTowards(trust, quiet ? 1f : 0f, quiet ? 0.012f : 0.006f);
            if (state == AnimalState.Chase || state == AnimalState.Stalk || state == AnimalState.Feed && closeness > 0.5f) return;
            if (SenseHunter(position)) return;
            if ((kind.temper == AnimalTemper.Hunter || AnimalRoster.Scavenges(kind.id) || AnimalRoster.PreyOf(kind.id).Length > 0) && !isYoung && TryHunt(position)) return;
            if (minded == null || closeness > 1f) return;
            React(position, gap);
        }

        bool SenseHunter(Vector3 position)
        {
            if (kind.temper == AnimalTemper.Hunter) return false;
            AnimalSystem.Query(position, 18f, around);
            for (int i = 0; i < around.Count; i++)
            {
                AnimalBehaviour other = around[i];
                if (other.kind.temper != AnimalTemper.Hunter && other.state != AnimalState.Chase && other.state != AnimalState.Stalk || !AnimalRoster.Hunts(other.kind.id, kind.id) || other.state == AnimalState.Sleep || other.state == AnimalState.Feed) continue;
                float reach = other.state == AnimalState.Chase ? 17f : other.state == AnimalState.Stalk ? 6f : 11f;
                if (Planar(other.transform.position, position) > reach) continue;
                ServerScare(other.transform.position, 6f);
                return true;
            }
            return false;
        }

        protected virtual void React(Vector3 position, float gap)
        {
            bool charging = Game.enemies.TraceOf(minded).running && closeness < 0.8f;
            if (kind.id == "tatu" && (gap < 3f || closeness < 0.4f || charging && gap < 5f))
            {
                Curl(5f);
                return;
            }
            switch (kind.temper)
            {
                case AnimalTemper.Shy:
                    if (closeness < 0.5f || charging) ServerScare(minded.transform.position, Random.Range(4f, 6.5f));
                    else if (isCalm && state != AnimalState.Alert && Time.time > peaceUntil) BeginAlert();
                    return;
                case AnimalTemper.Calm:
                    if (charging && gap < 3.5f) ServerScare(minded.transform.position, 2.2f);
                    else if (isCalm && state != AnimalState.Curious && state != AnimalState.Sleep && Time.time > curiousAt) BeginCurious();
                    return;
                case AnimalTemper.Guard:
                    if (Time.time < peaceUntil || state == AnimalState.Warn) return;
                    patience = closeness < 0.4f ? 1.1f : 3.2f;
                    Enter(AnimalState.Warn);
                    return;
                default:
                    if (isCalm && state != AnimalState.Alert && Time.time > peaceUntil) BeginAlert();
                    return;
            }
        }

        static bool Blocked(Vector3 from, Vector3 to) => Physics.Linecast(from, to, Layers.worldMask | Layers.structureMask | Layers.defaultMask, QueryTriggerInteraction.Ignore);

        protected bool Spots(PlayerAgent player, Vector3 position)
        {
            Vector3 eye = position + Vector3.up * Mathf.Max(0.55f, enemy.height * 0.95f);
            Vector3 feet = player.transform.position;
            return !Blocked(eye, feet + Vector3.up * 1.1f) || !Blocked(eye, feet + Vector3.up * 1.6f);
        }

        void Curl(float seconds)
        {
            hasGoal = false;
            Enter(AnimalState.Ball);
            holdUntil = Time.time + seconds;
        }

        void BeginAlert()
        {
            Enter(AnimalState.Alert);
            hasGoal = false;
            patience = Random.Range(3.5f, 6.5f);
            liftUntil = 0f;
            if (minded == null || herd == null) return;
            for (int i = 0; i < herd.members.Count; i++) if (herd.members[i] != this) herd.members[i].Notice(minded.transform.position, transform.position);
        }

        void Notice(Vector3 threat, Vector3 friend)
        {
            if (!isCalm || state == AnimalState.Sleep || state == AnimalState.Alert || liftAt > 0f || Time.time < peaceUntil) return;
            float gap = Planar(friend, transform.position);
            if (gap > 16f) return;
            liftSpot = threat;
            liftAt = Time.time + Random.Range(0.15f, 0.5f) + gap * 0.04f;
        }

        void LiftHead()
        {
            if (liftAt <= 0f || Time.time < liftAt) return;
            liftAt = 0f;
            if (!isCalm) return;
            hasGoal = false;
            patience = 9f;
            liftUntil = Time.time + Random.Range(2f, 4f);
            Enter(AnimalState.Alert);
        }

        void BeginCurious()
        {
            Enter(AnimalState.Curious);
            hasGoal = false;
            holdUntil = Time.time + Random.Range(5f, 9f);
        }

        Vector3 StayAlert(Vector3 position)
        {
            if (minded != null) enemy.Face(minded.transform.position - position);
            if (minded == null && Time.time < liftUntil)
            {
                enemy.Face(liftSpot - position);
                return Vector3.zero;
            }
            if (minded == null && phaseClock > 1.5f || closeness > 1.3f && phaseClock > 2f)
            {
                peaceUntil = Time.time + Random.Range(2f, 5f);
                Hold(AnimalState.Idle, 0.4f, 1.5f);
                return Vector3.zero;
            }
            if (phaseClock < patience) return Vector3.zero;
            if (trust > 0.25f || kind.temper == AnimalTemper.Hunter)
            {
                peaceUntil = Time.time + Random.Range(5f, 10f);
                Hold(AnimalState.Graze, 4f, 8f);
                return Vector3.zero;
            }
            if (minded != null) ServerScare(minded.transform.position, 2.5f);
            return Vector3.zero;
        }

        Vector3 GiveWarning(Vector3 position)
        {
            if (minded == null || closeness > 1.25f)
            {
                if (phaseClock < 1.2f) return Vector3.zero;
                peaceUntil = Time.time + 2.5f;
                Hold(AnimalState.Idle, 1.5f, 4f);
                return Vector3.zero;
            }
            Vector3 toward = Flat(minded.transform.position - position);
            enemy.Face(toward);
            bool backing = Vector3.Dot(PlayerVelocity(minded), toward) > 0.6f;
            if (closeness < 0.75f && !backing) patience -= Time.deltaTime * (closeness < 0.4f ? 2.2f : 1f);
            else patience = Mathf.Min(3.2f, patience + Time.deltaTime * 0.6f);
            if (patience > 0f || phaseClock < 0.9f) return Vector3.zero;
            ServerAnger(minded, 5.5f, kind.id == "galo" ? 3 : 2);
            return Vector3.zero;
        }

        Vector3 StayCurled(Vector3 position)
        {
            PlayerAgent near = NearestPlayer(position, 7f);
            if (near != null) holdUntil = Mathf.Max(holdUntil, Time.time + 1.8f);
            if (Time.time < holdUntil || phaseClock < 2f) return Vector3.zero;
            peaceUntil = Time.time + 4f;
            if (near != null || NearestPlayer(position, 14f) != null) ServerScare(NearestPlayer(position, 14f).transform.position, 4f);
            else Hold(AnimalState.Idle, 1f, 3f);
            return Vector3.zero;
        }

        public void ServerPanic(Vector3 from, float seconds, float delay)
        {
            if (!IsServer || isTamed || state == AnimalState.Flee || state == AnimalState.Chase || state == AnimalState.Attack) return;
            panicAt = Time.time + delay;
            panicFrom = from;
            panicSeconds = seconds;
            senseTimer = Mathf.Min(senseTimer, delay);
        }

        public virtual void ServerScare(Vector3 from, float seconds)
        {
            if (!IsServer || !isAlive || kind == null || state == AnimalState.Led || state == AnimalState.Ridden) return;
            bool fresh = state != AnimalState.Flee;
            fearPoint = from;
            fearUntil = Time.time + seconds;
            if (!fresh) return;
            fleeStart = Time.time;
            hasGoal = false;
            quarry = null;
            prey = null;
            courseTimer = 0f;
            Enter(AnimalState.Flee);
            if (herd == null || herd.isScared) return;
            herd.heading = Flat(transform.position - from).normalized;
            herd.Startle(this, from, seconds);
        }

        Vector3 RunAway(float dt, Vector3 position)
        {
            Vector3 away = Flat(position - fearPoint);
            float distance = away.magnitude;
            away = distance > 0.1f ? away / distance : enemy.facing;
            if (Time.time > fearUntil && distance > kind.alert * 0.9f || Time.time - fleeStart > 14f)
            {
                if (herd != null && herd.leader == this && !isTamed) herd.Settle(position);
                patience = Random.Range(1.5f, 3.5f);
                peaceUntil = Time.time + 1f;
                hasGoal = false;
                Enter(kind.alert > 5f ? AnimalState.Alert : AnimalState.Idle);
                holdUntil = Time.time + patience;
                return Vector3.zero;
            }
            Vector3 way = away;
            if (herd != null && herd.members.Count > 1)
            {
                Vector3 middle = Vector3.zero;
                for (int i = 0; i < herd.members.Count; i++) middle += herd.members[i].transform.position;
                middle /= herd.members.Count;
                Vector3 join = Flat(middle - position);
                way = away + herd.heading * 0.7f + (join.magnitude > herd.spread ? join.normalized * 0.45f : Vector3.zero);
            }
            if (Time.time > zigzagAt)
            {
                zigzagAt = Time.time + Random.Range(0.5f, 1.1f);
                zigzag = Random.Range(18f, 42f) * (zigzag > 0f ? -1f : 1f) * (kind.length < 0.8f ? 1f : 0.35f);
            }
            way = Quaternion.Euler(0f, zigzag, 0f) * (way.sqrMagnitude > 0.01f ? way.normalized : away);
            float tired = Mathf.Lerp(1f, 0.72f, Mathf.InverseLerp(6f, 12f, Time.time - fleeStart));
            Vector3 run = Course(position, way, kind.run * tired, dt);
            if (run.sqrMagnitude > 0.01f) return run;
            if (kind.damage > 0f && minded != null && distance < 4f) ServerAnger(minded, 3f, 1);
            return Vector3.zero;
        }

        public void ServerHear(Vector3 origin, float radius)
        {
            if (!IsServer || !isAlive || isTamed || state == AnimalState.Chase || state == AnimalState.Attack || state == AnimalState.Ball) return;
            float distance = Vector3.Distance(origin, transform.position);
            if (distance > radius) return;
            if (kind.temper == AnimalTemper.Hunter && distance > radius * 0.5f || distance > radius * 0.75f)
            {
                if (isCalm && state != AnimalState.Alert) BeginAlert();
                return;
            }
            ServerPanic(origin + Random.insideUnitSphere * 3f, Random.Range(5f, 9f), Random.Range(0.05f, 0.4f));
        }

        public void ServerDodge(Vector3 from, Vector3 velocity)
        {
            if (!IsServer || !isAlive || state == AnimalState.Ridden || state == AnimalState.Led) return;
            Vector3 side = Vector3.Cross(Vector3.up, Flat(velocity).normalized);
            if (Vector3.Dot(side, transform.position - from) < 0f) side = -side;
            bool fresh = state != AnimalState.Flee;
            ServerScare(transform.position - side * 8f - Flat(velocity).normalized * 3f, 2.5f);
            if (fresh && enemy.jumpSpeed > 0f && kind.length > 0.4f) enemy.Leap(enemy.jumpSpeed * 0.6f);
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (info.source == DamageSource.Poison || info.source == DamageSource.Fire)
            {
                if (state != AnimalState.Flee) ServerScare(transform.position + Random.onUnitSphere, 4f);
                return amount;
            }
            PlayerAgent attacker = info.fromPlayer ? Game.FindPlayer(info.attackerClientId) : null;
            if (kind.id == "tatu" && state == AnimalState.Ball && (info.source == DamageSource.Bullet || info.source == DamageSource.Melee))
            {
                enemy.Shove(Flat(info.direction).normalized * 7f);
                holdUntil = Time.time + 4f;
                return amount * 0.15f;
            }
            if (amount >= enemy.health.Value) return amount;
            OnHurt(attacker, info, amount);
            return amount;
        }

        protected virtual void OnHurt(PlayerAgent attacker, DamageInfo info, float amount)
        {
            trust = 0f;
            Vector3 from = attacker != null ? attacker.transform.position : info.point - info.direction * 3f;
            if (kind.id == "tatu")
            {
                Curl(6f);
                return;
            }
            float left = (enemy.health.Value - amount) / Mathf.Max(1f, enemy.healthMax.Value);
            bool brave = kind.damage > 0f && !isYoung && !isTamed && (kind.temper == AnimalTemper.Guard || kind.temper == AnimalTemper.Hunter) && left > 0.3f;
            if (brave && attacker != null && Planar(attacker.transform.position, transform.position) < 34f)
            {
                ServerAnger(attacker, 9f, 4);
                if (herd == null) return;
                int helpers = 0;
                for (int i = 0; i < herd.members.Count && helpers < 2; i++)
                {
                    AnimalBehaviour other = herd.members[i];
                    if (other == this || !other.isCalm || Planar(other.transform.position, transform.position) > 14f) continue;
                    other.ServerAnger(attacker, 7f, 2);
                    helpers++;
                }
                return;
            }
            ServerScare(from, Random.Range(6f, 10f));
        }
    }
}
