using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public struct MissileFlight : INetworkSerializable, IEquatable<MissileFlight>
    {
        public VehicleWeaponKind kind;
        public Vector3 origin;
        public Vector3 velocity;
        public Vector3 target;
        public double time;
        public float duration;
        public float apex;

        public bool Equals(MissileFlight other) => kind == other.kind && origin == other.origin && velocity == other.velocity && target == other.target && time == other.time && duration == other.duration && apex == other.apex;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref kind);
            serializer.SerializeValue(ref origin);
            serializer.SerializeValue(ref velocity);
            serializer.SerializeValue(ref target);
            serializer.SerializeValue(ref time);
            serializer.SerializeValue(ref duration);
            serializer.SerializeValue(ref apex);
        }

        public Vector3 At(double now, out Vector3 moving)
        {
            float age = Mathf.Max(0f, (float)(now - time));
            if (kind == VehicleWeaponKind.BallisticMissile) return Arc(age, out moving);
            Vector3 fall = kind == VehicleWeaponKind.DumbBomb ? Vector3.down * (9.81f * apex) : Vector3.zero;
            moving = velocity + fall * age;
            return origin + velocity * age + fall * (0.5f * age * age);
        }

        Vector3 Arc(float age, out Vector3 moving)
        {
            float u = Mathf.Clamp01(age / Mathf.Max(0.1f, duration));
            float eased = u * u * (1.9f - 0.9f * u);
            float slope = (3.8f * u - 2.7f * u * u) / Mathf.Max(0.1f, duration);
            Vector3 a = origin + velocity.normalized * (apex * 0.9f);
            Vector3 b = new Vector3(Mathf.Lerp(origin.x, target.x, 0.86f), Mathf.Max(origin.y, target.y) + apex * 1.25f, Mathf.Lerp(origin.z, target.z, 0.86f));
            float v = 1f - eased;
            moving = (3f * v * v * (a - origin) + 6f * v * eased * (b - a) + 3f * eased * eased * (target - b)) * slope;
            if (moving.sqrMagnitude < 0.01f) moving = velocity.normalized * 0.1f;
            return v * v * v * origin + 3f * v * v * eased * a + 3f * v * eased * eased * b + eased * eased * eased * target;
        }
    }

    [DisallowMultipleComponent]
    public class VehicleMissile : NetworkBehaviour
    {
        const float girth = 0.18f;
        const float guideDelay = 0.22f;
        const float thrust = 75f;
        const float fuse = 1.2f;
        const float warnLead = 8f;
        const float warnRange = 75f;
        static readonly Color danger = new Color(1f, 0.16f, 0.1f, 1f);

        public RocketWake wake;
        public ParticleSystem[] flames = new ParticleSystem[0];
        public AudioSource whistle;
        public Transform body;
        public float spin;
        public float lifetime = 14f;
        public float siegeRadius;
        public float siegeDamage;
        public float whistleLead;

        [NonSerialized] public NetworkVariable<MissileFlight> flight = new NetworkVariable<MissileFlight>();

        static readonly RaycastHit[] hits = new RaycastHit[16];
        static readonly List<VehicleMissile> airborne = new List<VehicleMissile>();

        VehicleArmament source;
        VehicleStation station;
        int stationIndex;
        PlayerAgent shooter;
        ulong shooterId;
        ulong target;
        MissileFlight wanted;
        Vector3 position;
        Vector3 moving;
        double born;
        float told;
        float gravity = 1f;
        bool ended;
        Vector3 shown;
        bool shownKnown;
        bool warned;
        bool whistling;
        float loudness;
        GroundCircle circle;

        public static IReadOnlyList<VehicleMissile> flying => airborne;
        public float secondsLeft => Mathf.Max(0f, flight.Value.duration - (float)(clock - flight.Value.time));

        public static float FlightSeconds(float distance) => Mathf.Clamp(6.5f + distance / 62f, 7.5f, 18f);

        double clock => NetworkManager != null ? NetworkManager.ServerTime.Time : 0d;

        public VehicleMissile ServerLaunch(
            VehicleArmament from,
            int index,
            PlayerAgent pilot,
            Vector3 origin,
            Vector3 direction,
            Vector3 point,
            ulong locked
        )
        {
            VehicleMissile made = Instantiate(this, origin, Quaternion.LookRotation(direction));
            made.source = from;
            made.stationIndex = index;
            made.station = from.stations[index];
            made.gravity = made.station.gravity;
            made.shooter = pilot;
            made.shooterId = pilot.OwnerClientId;
            made.target = locked;
            made.position = origin;
            made.born = from.NetworkManager.ServerTime.Time;
            Vector3 carried = from.vehicle.velocity;
            VehicleWeaponKind kind = made.station.kind;
            made.moving = kind == VehicleWeaponKind.DumbBomb ? carried : carried + direction * Mathf.Min(24f, made.station.speed);
            float distance = Vector3.Distance(origin, point);
            float apex = kind == VehicleWeaponKind.DumbBomb ? made.gravity : Mathf.Clamp(distance * 0.42f, 70f, 230f);
            float duration = FlightSeconds(distance);
            made.wanted = new MissileFlight { kind = kind, origin = origin, velocity = kind == VehicleWeaponKind.BallisticMissile ? direction : made.moving, target = point, time = made.born, duration = duration, apex = apex };
            made.NetworkObject.Spawn(true);
            if (kind == VehicleWeaponKind.GuidedMissile && locked != 0 && from.NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(locked, out NetworkObject hunted) && hunted.TryGetComponent(out Vehicle prey)) prey.WarnMissile();
            return made;
        }

        public override void OnNetworkSpawn()
        {
            if (IsServer) flight.Value = wanted;
            airborne.Add(this);
            shownKnown = false;
            if (!CombatLibrary.canRender) return;
            for (int i = 0; i < flames.Length; i++) flames[i].Play(false);
            if (wake != null) wake.OnSpawned();
            if (whistleLead <= 0f) Whistle();
        }

        void Whistle()
        {
            if (whistle == null || whistling) return;
            whistling = true;
            loudness = whistle.volume;
            whistle.clip = StrikeAudio.Whistle();
            whistle.Play();
        }

        public override void OnNetworkDespawn()
        {
            airborne.Remove(this);
            if (wake != null && CombatLibrary.canRender) wake.OnDespawned();
            if (circle != null) Pools.Despawn(circle.gameObject);
            circle = null;
        }

        void FixedUpdate()
        {
            if (!IsServer || !IsSpawned || ended) return;
            float step = Time.fixedDeltaTime;
            float age = (float)(clock - born);
            MissileFlight state = flight.Value;
            if (state.kind == VehicleWeaponKind.BallisticMissile)
            {
                position = state.At(clock, out moving);
                if (age >= state.duration) Detonate(state.target);
                return;
            }
            if (state.kind == VehicleWeaponKind.DumbBomb) moving += Vector3.down * (9.81f * gravity * step);
            else Guide(age, step);
            Vector3 next = position + moving * step;
            if (Meets(position, next, out Vector3 point))
            {
                Detonate(point);
                return;
            }
            position = next;
            transform.SetPositionAndRotation(position, Quaternion.LookRotation(moving));
            if (Game.terrain != null && position.y < Game.terrain.WaterLevelAt(position.x, position.z) - 0.3f || age > lifetime || Beyond())
            {
                Detonate(position);
                return;
            }
            if (state.kind == VehicleWeaponKind.DumbBomb || Time.time - told < 0.066f) return;
            told = Time.time;
            state.origin = position;
            state.velocity = moving;
            state.time = clock;
            flight.Value = state;
        }

        bool Beyond() => (position - wanted.origin).sqrMagnitude > station.range * station.range;

        void Guide(float age, float step)
        {
            float pace = Mathf.MoveTowards(moving.magnitude, station.speed, thrust * step);
            Vector3 heading = moving.sqrMagnitude > 0.01f ? moving.normalized : transform.forward;
            if (age > guideDelay)
            {
                Vector3 goal = Vector3.zero;
                bool known = VehicleArmament.TargetCenter(target, out Vector3 center, out Vector3 drift);
                if (known) goal = center + drift * Mathf.Min(1.2f, Vector3.Distance(center, position) / Mathf.Max(20f, pace));
                else if (source != null && shooter != null && shooter.seat != null && shooter.seat.vehicle == source.vehicle && shooter.isAlive)
                {
                    goal = source.ServerLaser(stationIndex);
                    known = true;
                }
                if (known && (goal - position).sqrMagnitude > 4f) heading = Vector3.RotateTowards(heading, (goal - position).normalized, station.turnRate * Mathf.Deg2Rad * step, 0f);
            }
            moving = heading * pace;
        }

        bool Meets(Vector3 from, Vector3 to, out Vector3 point)
        {
            point = to;
            Vector3 way = to - from;
            float length = way.magnitude;
            if (length < 0.0001f) return false;
            Vector3 heading = way / length;
            int count = Physics.SphereCastNonAlloc(from, girth, heading, hits, length, Layers.shootMask, QueryTriggerInteraction.Ignore);
            float best = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                Collider part = hits[i].collider;
                if (part == null || hits[i].distance >= best || source != null && source.IsOwn(part)) continue;
                best = hits[i].distance;
                point = hits[i].distance <= 0f ? from : hits[i].point;
            }
            if (best == float.MaxValue) return Grazes(from, heading, length, ref point);
            point -= heading * 0.15f;
            return true;
        }

        bool Grazes(Vector3 from, Vector3 heading, float length, ref Vector3 point)
        {
            if (wanted.kind != VehicleWeaponKind.GuidedMissile || clock - born < guideDelay) return false;
            IReadOnlyList<Vehicle> vehicles = Vehicle.all;
            for (int i = 0; i < vehicles.Count; i++)
            {
                Vehicle other = vehicles[i];
                if (other == null || !other.IsSpawned || !other.isRunnable || source != null && other == source.vehicle) continue;
                float along = Vector3.Dot(other.center - from, heading);
                if (along < 0f || along > length) continue;
                Vector3 near = from + heading * along;
                if (other.shape.SqrDistance(other.transform.InverseTransformPoint(near)) > fuse * fuse) continue;
                point = near;
                return true;
            }
            return false;
        }

        void Detonate(Vector3 point)
        {
            if (ended) return;
            ended = true;
            DamageInfo template = new DamageInfo(0f, point, Vector3.up, DamageSource.Explosion).WithAttacker(AttackerKind.Player, shooterId, VehicleArmament.AmmoIndex(station));
            bool siege = siegeRadius > 0f;
            DamageSystem.Explode(point + Vector3.up * 0.25f, station.blastRadius, station.blastDamage, station.structureDamage, template, true, siege);
            if (siege)
            {
                float reach = siegeRadius;
                DamageSystem.ServerSiege(point, reach, siegeDamage, template, piece => Mathf.Clamp01(1.35f - Vector3.Distance(piece.center, point) / reach));
                for (int i = 0; i < 5; i++)
                {
                    Vector3 around = Quaternion.Euler(0f, i * 72f + 20f, 0f) * Vector3.forward * (siegeRadius * 0.55f);
                    if (Game.projectiles != null) Game.projectiles.BroadcastExplosion(StrikePlan.Ground(point.x + around.x, point.z + around.z, point.y + 3f) + Vector3.up * 0.3f, 5f);
                }
                FireSystem.ServerBlaze(point, siegeRadius * 0.45f, 16f);
                FireSystem.ServerChar(point, siegeRadius * 0.7f);
            }
            NetworkObject.Despawn(true);
        }

        void Update()
        {
            if (!IsSpawned) return;
            MissileFlight state = flight.Value;
            if (state.time <= 0d) return;
            Vector3 place = state.At(clock, out Vector3 heading);
            bool guided = state.kind == VehicleWeaponKind.GuidedMissile;
            if (state.kind == VehicleWeaponKind.BallisticMissile && CombatLibrary.canRender) Warn(state);
            if (IsServer && guided) return;
            if (!shownKnown || (shown - place).sqrMagnitude > 400f)
            {
                shownKnown = true;
                shown = place;
            }
            shown = guided ? Vector3.Lerp(shown + heading * Time.deltaTime, place, 1f - Mathf.Exp(-10f * Time.deltaTime)) : place;
            if (whistling) whistle.volume = loudness * SoundSpace.Veil(shown);
            transform.SetPositionAndRotation(shown, heading.sqrMagnitude > 0.001f ? Quaternion.LookRotation(heading) : transform.rotation);
            if (body != null && spin != 0f) body.localRotation = Quaternion.Euler(0f, 0f, Time.time * spin);
        }

        void Warn(MissileFlight state)
        {
            float left = state.duration - (float)(clock - state.time);
            if (left < whistleLead) Whistle();
            PlayerAgent local = Game.localPlayer;
            if (local == null || left > warnLead) return;
            Vector3 way = local.transform.position - state.target;
            way.y = 0f;
            bool near = way.sqrMagnitude < warnRange * warnRange;
            if (circle == null && near && FireLibrary.instance != null && FireLibrary.instance.strikeCircle != null) circle = Pools.Spawn(FireLibrary.instance.strikeCircle, state.target, Quaternion.identity).GetComponent<GroundCircle>();
            if (circle != null)
            {
                circle.Place(state.target, siegeRadius);
                circle.Warn(danger, warnLead - left, warnLead, 0.3f);
            }
            if (warned || !near || !local.isAlive) return;
            warned = true;
            Sfx.PlayAt(SfxId.MissileAlarm, local.eyePosition, 0.9f, 1f);
            GameEvents.Notify(way.magnitude < siegeRadius * 1.3f ? "Míssil caindo em cima de você. Corra!" : "Míssil caindo a " + Mathf.RoundToInt(way.magnitude) + " m daqui", UiTheme.bad);
        }
    }
}
