using System;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    [DefaultExecutionOrder(-65)]
    [DisallowMultipleComponent]
    public partial class VehicleArmament : NetworkBehaviour
    {
        public const float freshChance = 0.03f;
        public const float aimRange = 460f;
        const float aimGap = 0.05f;
        const float nearest = 7f;
        const float forgive = 20f;

        public Vehicle vehicle;
        public Transform rocker;
        public VehicleTurret[] turrets = new VehicleTurret[0];
        public VehicleStation[] stations = new VehicleStation[0];

        [NonSerialized] public NetworkVariable<VehicleRounds> rounds = new NetworkVariable<VehicleRounds>();
        [NonSerialized] public NetworkVariable<VehicleAims> aims = new NetworkVariable<VehicleAims>();

        static readonly RaycastHit[] rays = new RaycastHit[24];

        int chosen = -1;
        int chosenSeat = -1;
        float refusedAt = -10f;
        float lastHeading;
        bool headingKnown;
        Vector2 rockAngle;
        Vector2 rockSpeed;
        Quaternion rockRest = Quaternion.identity;
        readonly TurretAim[] aimTold = new TurretAim[VehicleAims.slots];
        readonly float[] aimSent = new float[VehicleAims.slots];

        public int localSeat
        {
            get
            {
                PlayerAgent local = Game.localPlayer;
                return local != null && local.isAlive && local.seat != null && local.seat.isSeated && local.seat.vehicle == vehicle ? local.seat.index : -1;
            }
        }

        public int currentIndex => chosen >= 0 && chosen < stations.Length && stations[chosen].seat == localSeat ? chosen : -1;
        public VehicleStation current => currentIndex >= 0 ? stations[chosen] : null;

        void Awake()
        {
            if (rocker != null) rockRest = rocker.localRotation;
            for (int i = 0; i < stations.Length; i++)
            {
                VehicleStation station = stations[i];
                station.barrelRest = new Vector3[station.barrels.Length];
                station.barrelBack = new float[station.barrels.Length];
                for (int k = 0; k < station.barrels.Length; k++)
                {
                    if (station.barrels[k] != null) station.barrelRest[k] = station.barrels[k].localPosition;
                }
            }
        }

        public override void OnNetworkSpawn()
        {
            rounds.OnValueChanged += OnRounds;
            for (int i = 0; i < turrets.Length && i < VehicleAims.slots; i++)
            {
                TurretAim state = aims.Value[i];
                if (state.steady) continue;
                turrets[i].yawNow = state.yaw01;
                turrets[i].pitchNow = state.pitch01;
            }
            ShowStores();
        }

        public override void OnNetworkDespawn() => rounds.OnValueChanged -= OnRounds;

        void OnRounds(VehicleRounds previous, VehicleRounds next)
        {
            for (int i = 0; i < stations.Length; i++) stations[i].pending = Mathf.Max(0, stations[i].pending - Mathf.Max(0, previous[i] - next[i]));
            ShowStores();
        }

        void ShowStores()
        {
            for (int i = 0; i < stations.Length; i++)
            {
                GameObject[] stores = stations[i].stores;
                for (int k = 0; k < stores.Length; k++)
                {
                    bool loaded = k < rounds.Value[i];
                    if (stores[k] != null && stores[k].activeSelf != loaded) stores[k].SetActive(loaded);
                }
            }
        }

        public bool Mans(int seat) => seat >= 0 && FirstStation(seat) >= 0;

        public int FirstStation(int seat)
        {
            for (int i = 0; i < stations.Length; i++)
            {
                if (stations[i].seat == seat) return i;
            }
            return -1;
        }

        public int CountStations(int seat)
        {
            int count = 0;
            for (int i = 0; i < stations.Length; i++) count += stations[i].seat == seat ? 1 : 0;
            return count;
        }

        public VehicleTurret TurretOf(int seat)
        {
            for (int i = 0; i < turrets.Length; i++)
            {
                if (turrets[i].seat == seat) return turrets[i];
            }
            return null;
        }

        public int RoundsLeft(int station)
        {
            if (station < 0 || station >= stations.Length) return 0;
            return AdminSystem.endlessAmmo ? stations[station].capacity : Mathf.Max(0, rounds.Value[station] - (IsServer ? 0 : stations[station].pending));
        }

        public string BlockOf(int station)
        {
            if (!vehicle.isRunnable) return "Destruído";
            return vehicle.WeaponBlock(station);
        }

        public float Reload01(int station)
        {
            VehicleStation held = stations[station];
            float span = held.readyAt - held.waitFrom;
            return span < 0.45f || Time.time >= held.readyAt ? 1f : Mathf.Clamp01((Time.time - held.waitFrom) / span);
        }

        void Choose(int seat)
        {
            chosen = -1;
            if (seat < 0) return;
            for (int i = 0; i < stations.Length; i++)
            {
                if (stations[i].seat != seat || chosen >= 0 && (RoundsLeft(chosen) > 0 || RoundsLeft(i) <= 0)) continue;
                chosen = i;
            }
        }

        public void Cycle()
        {
            if (current == null) return;
            for (int i = 1; i <= stations.Length; i++)
            {
                int next = (chosen + i) % stations.Length;
                if (stations[next].seat != stations[chosen].seat) continue;
                if (next != chosen) Sfx.Play(SfxId.UiMove, 0.7f, 1.1f);
                chosen = next;
                return;
            }
        }

        void Update()
        {
            if (!IsSpawned) return;
            if (IsServer) ReleaseTurrets();
            int seat = localSeat;
            if (seat != chosenSeat)
            {
                chosenSeat = seat;
                locked = 0;
                Choose(seat);
                if (Mans(seat)) HudArmament.Show(this);
            }
            VehicleStation station = current;
            if (station == null) return;
            if (!IsServer && station.pending > 0 && Time.time - station.lastShot > 1.2f) station.pending = 0;
            if (GameInput.reloadPressed)
            {
                if (CountStations(seat) > 1) Cycle();
                else LoadRpc();
                return;
            }
            SeekLock(station);
            if (station.lockByView) Designate(chosen, station);
            if (vehicle.TakesTrigger(chosen)) return;
            if (station.isAutomatic ? GameInput.fireHeld : GameInput.firePressed) Pull(chosen, station.turret >= 0 ? turrets[station.turret].point : station.lockByView ? viewedPoint : vehicle.AimedPoint(chosen));
        }

        public bool Pull(int index, Vector3 point)
        {
            VehicleStation station = stations[index];
            if (Time.time < station.readyAt || station.muzzles.Length == 0) return false;
            string block = BlockOf(index);
            if (block == null && RoundsLeft(index) <= 0) block = "Sem munição: " + AmmoName(station);
            if (block != null)
            {
                Refuse(block);
                return false;
            }
            bool racked = station.stores.Length > 0 && station.stores.Length == station.muzzles.Length;
            int barrel = racked ? Mathf.Clamp(RoundsLeft(index) - 1, 0, station.muzzles.Length - 1) : station.nextMuzzle % station.muzzles.Length;
            station.nextMuzzle++;
            Transform muzzle = station.muzzles[barrel];
            Vector3 direction = Scatter(muzzle.forward, station.spread);
            Vector3 origin = muzzle.position;
            Wait(station);
            ulong shooter = Game.localClientId;
            if (!IsServer) station.pending++;
            ShowShot(index, barrel, origin, direction, shooter);
            FireRpc((byte)index, (byte)barrel, origin, direction, point, locked);
            return true;
        }

        static void Wait(VehicleStation station)
        {
            if (Time.time - station.lastShot > station.reload) station.used = 0;
            station.lastShot = Time.time;
            station.waitFrom = Time.time;
            station.used++;
            bool spent = station.clip > 0 && station.used >= station.clip;
            if (spent) station.used = 0;
            station.readyAt = Time.time + (spent ? station.reload : station.interval);
        }

        void Refuse(string reason)
        {
            if (Time.time - refusedAt < 0.8f) return;
            refusedAt = Time.time;
            Sfx.Play(SfxId.DryFire, 0.8f, 0.8f);
            GameEvents.Notify(reason, UiTheme.bad);
        }

        static Vector3 Scatter(Vector3 forward, float degrees)
        {
            if (degrees <= 0f) return forward;
            Vector2 offset = Random.insideUnitCircle * Mathf.Tan(degrees * Mathf.Deg2Rad);
            ShotPattern.Basis(forward, out Vector3 right, out Vector3 up);
            return (forward + right * offset.x + up * offset.y).normalized;
        }

        [Rpc(SendTo.Server)]
        void FireRpc(
            byte index,
            byte barrel,
            Vector3 origin,
            Vector3 direction,
            Vector3 point,
            ulong target,
            RpcParams rpcParams = default
        )
        {
            ServerFire(Game.FindPlayer(rpcParams.Receive.SenderClientId), index, barrel, origin, direction, point, target);
        }

        bool ServerFire(
            PlayerAgent shooter,
            int index,
            int barrel,
            Vector3 origin,
            Vector3 direction,
            Vector3 point,
            ulong target
        )
        {
            if (index >= stations.Length || shooter == null || !shooter.isAlive || shooter.seat == null || shooter.seat.vehicle != vehicle) return false;
            VehicleStation station = stations[index];
            if (shooter.seat.index != station.seat || station.muzzles.Length == 0 || BlockOf(index) != null) return false;
            if (!Vehicle.IsFinite(origin) || !Vehicle.IsFinite(direction) || !Vehicle.IsFinite(point) || direction.sqrMagnitude < 0.5f) return false;
            double now = Time.timeAsDouble;
            if (now + 0.12 + station.interval * 0.2 < station.serverReady) return false;
            bool free = AdminSystem.endlessAmmo;
            if (!free && rounds.Value[index] <= 0) return false;
            Transform muzzle = station.muzzles[barrel % station.muzzles.Length];
            float drift = 2.5f + vehicle.speed * 0.5f;
            if ((origin - muzzle.position).sqrMagnitude > drift * drift) origin = muzzle.position;
            direction = Vector3.RotateTowards(muzzle.forward, direction.normalized, forgive * Mathf.Deg2Rad, 0f);
            Vector3 breech = station.turret >= 0 ? turrets[station.turret].pivot.position : vehicle.center;
            if (station.isTraced && Physics.Linecast(breech, origin, Layers.groundMask, QueryTriggerInteraction.Ignore)) origin = breech;
            if (station.kind == VehicleWeaponKind.BallisticMissile) point = vehicle.AimedPoint(index);
            if (station.lockByView) Guided(index, point);
            if (station.minRange > 0f && !vehicle.InRange(index, point)) return false;
            if (now - station.serverLast > station.reload) station.serverUsed = 0;
            station.serverLast = now;
            station.serverUsed++;
            bool spent = station.clip > 0 && station.serverUsed >= station.clip;
            if (spent) station.serverUsed = 0;
            station.serverReady = Math.Max(station.serverReady, now - 0.12) + (spent ? station.reload : station.interval);
            if (!free)
            {
                VehicleRounds left = rounds.Value;
                left[index] = left[index] - 1;
                rounds.Value = left;
            }
            Launch(shooter, station, index, origin, direction, point, target);
            if (Game.projectiles != null) Game.projectiles.ReportNoise(origin, shooter.OwnerClientId);
            FiredRpc((byte)index, (byte)barrel, origin, direction, shooter.OwnerClientId, RpcTarget.Not(shooter.OwnerClientId, RpcTargetUse.Temp));
            vehicle.OnServerFired(index);
            return true;
        }

        void Launch(
            PlayerAgent shooter,
            VehicleStation station,
            int index,
            Vector3 origin,
            Vector3 direction,
            Vector3 point,
            ulong target
        )
        {
            if (station.isTraced)
            {
                if (Game.projectiles != null) Game.projectiles.SpawnServer(SpecOf(station, origin, direction, shooter.OwnerClientId));
                return;
            }
            if (station.missile != null) station.missile.ServerLaunch(this, index, shooter, origin, direction, point, target);
        }

        public static ushort AmmoIndex(VehicleStation station) => Game.items != null ? Game.items.IndexOf(station.ammo) : (ushort)0;

        public static string AmmoName(VehicleStation station)
        {
            ItemDefinition item = Game.items != null ? Game.items.Find(station.ammo) : null;
            return item != null ? item.displayName : station.ammo;
        }

        static ProjectileSpec SpecOf(VehicleStation station, Vector3 origin, Vector3 direction, ulong clientId)
        {
            return new ProjectileSpec
            {
                origin = origin,
                velocity = direction * station.speed,
                gravity = station.gravity,
                range = station.range,
                damage = station.damage,
                headshotMultiplier = 1.4f,
                structureMultiplier = station.damage > 0f ? station.structureDamage / station.damage : 0f,
                ownerClientId = clientId,
                attackerKind = AttackerKind.Player,
                weaponItem = AmmoIndex(station),
                tracerColor = station.tracer,
                explosionRadius = station.blastRadius,
                explosionDamage = station.blastDamage,
                heavy = station.kind == VehicleWeaponKind.Cannon ? ProjectileSystem.shellShot : (byte)0
            };
        }

        [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
        void FiredRpc(byte index, byte barrel, Vector3 origin, Vector3 direction, ulong shooter, RpcParams rpcParams)
        {
            if (index < stations.Length) ShowShot(index, barrel, origin, direction, shooter);
        }

        void ShowShot(int index, int barrel, Vector3 origin, Vector3 direction, ulong shooter)
        {
            VehicleStation station = stations[index];
            Kick(station, barrel, direction);
            if (!CombatLibrary.canRender) return;
            Transform muzzle = station.muzzles[barrel % station.muzzles.Length];
            Vector3 shown = (muzzle.position - origin).sqrMagnitude < 25f ? muzzle.position : origin;
            if (station.isTraced && Game.projectiles != null) Game.projectiles.SpawnVisual(SpecOf(station, origin, direction, shooter), shown);
            GameObject flash = station.flashFx != null ? station.flashFx : CombatLibrary.instance != null ? CombatLibrary.instance.muzzleFlashWorld : null;
            if (flash != null && station.flash > 0f) Vfx.Spawn(flash, shown, Quaternion.LookRotation(direction) * Quaternion.Euler(0f, 0f, Random.Range(0f, 360f)), station.flash);
            GunAudio.Shot(station.voice, shown, station.voicePitch * Random.Range(0.97f, 1.03f), GunAudio.EmitterOfObject(NetworkObjectId) + index, station.voiceVolume);
            if (station.kind == VehicleWeaponKind.Cannon) loadSoundAt = Time.time + Mathf.Max(0.6f, station.interval - 1.3f);
            vehicle.OnShown(index, shown, direction);
        }

        void Kick(VehicleStation station, int barrel, Vector3 direction)
        {
            if (station.barrelBack != null && station.barrelBack.Length > 0) station.barrelBack[barrel % station.barrelBack.Length] = 1f;
            if (station.rock > 0f)
            {
                Vector3 local = transform.InverseTransformDirection(direction);
                rockSpeed += new Vector2(-local.z, local.x) * (station.rock * 11f);
            }
            vehicle.Jolt(station.shake);
        }

        void Recoil(float step)
        {
            for (int i = 0; i < stations.Length; i++)
            {
                VehicleStation station = stations[i];
                for (int k = 0; k < station.barrels.Length; k++)
                {
                    float back = station.barrelBack[k];
                    if (back <= 0f || station.barrels[k] == null) continue;
                    back = Mathf.MoveTowards(Mathf.Lerp(back, 0f, 1f - Mathf.Exp(-station.kickReturn * step)), 0f, step * 0.2f);
                    station.barrelBack[k] = back;
                    station.barrels[k].localPosition = station.barrelRest[k] + station.barrels[k].localRotation * Vector3.back * (back * station.kick);
                }
            }
            if (rocker == null || rockAngle == Vector2.zero && rockSpeed == Vector2.zero) return;
            float slice = Mathf.Min(step, 0.033f);
            rockSpeed += (-rockAngle * 90f - rockSpeed * 9f) * slice;
            rockAngle += rockSpeed * slice;
            if (rockAngle.sqrMagnitude < 0.0004f && rockSpeed.sqrMagnitude < 0.01f)
            {
                rockAngle = Vector2.zero;
                rockSpeed = Vector2.zero;
            }
            rocker.localRotation = Quaternion.Euler(rockAngle.x, 0f, rockAngle.y) * rockRest;
        }
    }
}
