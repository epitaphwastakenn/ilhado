using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class AnimalSystem : MonoBehaviour
    {
        struct Carcass
        {
            public Vector3 position;
            public float until;
        }

        struct Hunted
        {
            public float until;
            public AnimalHerd by;
        }

        const float shotRadius = 75f;
        const float vehicleStep = 0.2f;

        static readonly List<AnimalBehaviour> animals = new List<AnimalBehaviour>(64);
        static readonly List<AnimalBehaviour> passersby = new List<AnimalBehaviour>(32);
        static readonly List<Carcass> carcasses = new List<Carcass>(16);
        static readonly Dictionary<ulong, Hunted> hunted = new Dictionary<ulong, Hunted>();

        public static AnimalSystem instance { get; private set; }
        public static IReadOnlyList<AnimalBehaviour> all => animals;
        public static bool allowStandIns { get; set; }

        float vehicleTimer;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            animals.Clear();
            carcasses.Clear();
            hunted.Clear();
            instance = null;
            allowStandIns = false;
        }

        void Awake() => instance = this;

        void OnDestroy()
        {
            if (instance == this) instance = null;
        }

        void OnEnable() => GameEvents.sessionEnded += Forget;

        void OnDisable() => GameEvents.sessionEnded -= Forget;

        void Forget()
        {
            carcasses.Clear();
            hunted.Clear();
            ForgetDirector();
        }

        void Update()
        {
            if (!Game.isServer || !Game.worldReady) return;
            TickVehicles();
            TickDirector(Time.deltaTime);
        }

        public static void Register(AnimalBehaviour animal)
        {
            if (!animals.Contains(animal)) animals.Add(animal);
        }

        public static void Unregister(AnimalBehaviour animal) => animals.Remove(animal);

        public static int Count(string id = null)
        {
            int count = 0;
            for (int i = 0; i < animals.Count; i++) if (animals[i] != null && animals[i].isAlive && (id == null || animals[i].id == id)) count++;
            return count;
        }

        public static void Query(Vector3 center, float radius, List<AnimalBehaviour> results)
        {
            results.Clear();
            for (int i = 0; i < animals.Count; i++)
            {
                AnimalBehaviour animal = animals[i];
                if (animal == null || !animal.isAlive || animal.kind == null) continue;
                Vector3 offset = animal.transform.position - center;
                if (offset.x * offset.x + offset.z * offset.z <= radius * radius) results.Add(animal);
            }
        }

        public static AnimalBehaviour Nearest(Vector3 center, float radius, string id = null)
        {
            AnimalBehaviour best = null;
            float limit = radius * radius;
            for (int i = 0; i < animals.Count; i++)
            {
                AnimalBehaviour animal = animals[i];
                if (animal == null || !animal.isAlive || id != null && animal.id != id) continue;
                float distance = (animal.transform.position - center).sqrMagnitude;
                if (distance > limit) continue;
                limit = distance;
                best = animal;
            }
            return best;
        }

        public static bool Exists(string id)
        {
            GameObject prefab = Game.enemies != null ? Game.enemies.PrefabFor(id) : null;
            return prefab != null && prefab.TryGetComponent(out AnimalBehaviour animal) && (!animal.standIn || allowStandIns);
        }

        public static AnimalBehaviour ServerSpawn(string id, Vector3 position, float yaw = -1f, AnimalHerd herd = null)
        {
            if (!Game.isServer || Game.enemies == null) return null;
            GameObject prefab = Game.enemies.PrefabFor(id);
            if (prefab == null || prefab.GetComponent<AnimalBehaviour>() == null)
            {
                Debug.LogWarning("[Bichos] Prefab de bicho não encontrado: " + id);
                return null;
            }
            AnimalKind kind = AnimalRoster.KindOf(id, out _);
            bool sea = kind != null && AnimalRoster.IsSea(kind);
            Vector3 spot = sea ? position : EnemyManager.GroundAt(position);
            GameObject made = Instantiate(prefab, spot, Quaternion.Euler(0f, yaw < 0f ? Random.Range(0f, 360f) : yaw, 0f));
            AnimalBehaviour animal = made.GetComponent<AnimalBehaviour>();
            made.GetComponent<Enemy>().ServerPrepare(1f, spot);
            if (herd != null) animal.ServerJoin(herd);
            made.GetComponent<NetworkObject>().Spawn(true);
            return animal;
        }

        public static AnimalHerd ServerSpawnHerd(string id, Vector3 center, int count)
        {
            var herd = new AnimalHerd(center);
            AnimalKind kind = AnimalRoster.KindOf(id, out _);
            if (kind == null) return herd;
            for (int i = 0; i < count; i++) ServerSpawn(id == kind.id ? AnimalRoster.MemberOf(kind, i, count) : id, Beside(center, kind, i), -1f, herd);
            return herd;
        }

        static Vector3 Beside(Vector3 center, AnimalKind kind, int index)
        {
            if (index == 0) return center;
            for (int i = 0; i < 6; i++)
            {
                Vector2 offset = Random.insideUnitCircle * (1.5f + kind.length * 1.3f * Mathf.Sqrt(index + 1));
                Vector3 next = center + new Vector3(offset.x, 0f, offset.y);
                if (AnimalRoster.IsSea(kind) || Stands(next, kind.swims)) return next;
            }
            return center;
        }

        public static void ReportShot(Vector3 origin, float loudness)
        {
            if (animals.Count > 0) ReportNoise(origin, shotRadius * Mathf.Clamp(loudness, 0.15f, 1.6f) * Weather.noiseScale);
        }

        public static void ReportNoise(Vector3 origin, float radius)
        {
            if (!Game.isServer) return;
            for (int i = animals.Count - 1; i >= 0; i--) if (i < animals.Count && animals[i] != null && animals[i].IsSpawned) animals[i].ServerHear(origin, radius);
        }

        public static void ServerReportDeath(AnimalBehaviour animal, DamageInfo info)
        {
            if (animal.kind == null || animal.kind.length < 0.5f) return;
            carcasses.Add(new Carcass { position = animal.transform.position, until = Time.time + 90f });
            if (carcasses.Count > 12) carcasses.RemoveAt(0);
        }

        public static bool TryCarcass(Vector3 from, float range, out Vector3 place)
        {
            place = from;
            for (int i = carcasses.Count - 1; i >= 0; i--)
            {
                if (Time.time > carcasses[i].until)
                {
                    carcasses.RemoveAt(i);
                    continue;
                }
                Vector3 offset = carcasses[i].position - from;
                if (offset.x * offset.x + offset.z * offset.z > range * range) continue;
                place = carcasses[i].position;
                bool free = true;
                for (int k = 0; k < Game.players.Count && free; k++) free = Game.players[k] == null || (Game.players[k].transform.position - place).sqrMagnitude > 144f;
                if (free) return true;
            }
            return false;
        }

        public static bool ServerMayHunt(PlayerAgent player, AnimalBehaviour hunter)
        {
            if (player == null || !player.isAlive || player.vitals == null || player.seat != null && player.seat.isSeated) return false;
            if (Game.world != null && Game.world.day.Value <= 1 && !Game.world.isNight && !allowStandIns) return false;
            Vector3 feet = player.transform.position;
            if (Game.pois != null && (Game.pois.IsSafeZone(feet) || Game.pois.IsInsidePoi(feet, 6f))) return false;
            if (Game.building != null && Game.building.IsBuiltNear(feet, 9f) || BossBase.IsFighting(player)) return false;
            return !hunted.TryGetValue(player.OwnerClientId, out Hunted last) || Time.time > last.until || last.by != null && last.by == hunter.herd;
        }

        public static void ServerMarkHunt(PlayerAgent player, AnimalHerd herd) => hunted[player.OwnerClientId] = new Hunted { until = Time.time + 60f, by = herd };

        public static void ServerCoolHunt(PlayerAgent player, float seconds) => hunted[player.OwnerClientId] = new Hunted { until = Time.time + seconds };

        public static void ServerForgetHunts()
        {
            hunted.Clear();
            carcasses.Clear();
        }

        void TickVehicles()
        {
            vehicleTimer -= Time.deltaTime;
            if (vehicleTimer > 0f || animals.Count == 0) return;
            vehicleTimer = vehicleStep;
            IReadOnlyList<Vehicle> vehicles = Vehicle.all;
            for (int i = 0; i < vehicles.Count; i++)
            {
                Vehicle vehicle = vehicles[i];
                if (vehicle == null || !vehicle.IsSpawned || vehicle.velocity.sqrMagnitude < 16f) continue;
                Vector3 position = vehicle.transform.position;
                Vector3 velocity = new Vector3(vehicle.velocity.x, 0f, vehicle.velocity.z);
                float pace = velocity.magnitude;
                if (pace < 3f) continue;
                Query(position, 10f + pace * 1.7f, passersby);
                for (int k = 0; k < passersby.Count; k++)
                {
                    AnimalBehaviour animal = passersby[k];
                    Vector3 offset = animal.transform.position - position;
                    if (Mathf.Abs(offset.y) > 9f) continue;
                    float ahead = Vector3.Dot(offset, velocity) / pace;
                    float side = Mathf.Abs(Vector3.Dot(offset, Vector3.Cross(Vector3.up, velocity) / pace));
                    if (ahead > -2f && ahead < pace * 1.7f + 5f && side < 4.5f) animal.ServerDodge(position, velocity);
                }
            }
        }
    }
}
