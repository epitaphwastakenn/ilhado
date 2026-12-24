using System;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class ShotgunTrap : DefenseDevice
    {
        public const float reach = 6f;
        public const float halfAngle = 15f;
        const float lift = 24f;
        const float checkInterval = 0.08f;
        const float longRest = 2f;
        const float fuse = 0.12f;
        const float cooldown = 0.95f;
        const float spread = 4.6f;
        const float beamSight = 26f;
        const float beamWidth = 0.019f;
        const string gunId = "escopeta_dupla";
        const string shellId = "cartucho_12";
        const int catchMask = Layers.enemyMask | Layers.bossMask | Layers.playerMask;

        public Transform muzzle;
        public Transform barrels;
        public GameObject[] shells = new GameObject[0];
        public MeshFilter lens;
        public Mesh[] lensMeshes = new Mesh[0];
        public LineRenderer[] beams = new LineRenderer[0];

        [NonSerialized] public NetworkVariable<ushort> rounds = new NetworkVariable<ushort>();

        static readonly Collider[] caught = new Collider[48];

        DefenseBox box;
        ItemDefinition gunItem;
        int seenVersion = -1;
        float nextCheck;
        float phase;
        float readyAt;
        float firesAt = -1f;
        float nextBeam;
        float kick;
        bool headless;
        bool lit;
        int lensShown = -1;
        Vector3 barrelRest;
        MaterialPropertyBlock beamBlock;

        public override string killerName => "uma armadilha de escopeta";
        public override string refusal => "Aqui só cabem cartuchos calibre 12.";

        void Awake()
        {
            box = GetComponent<DefenseBox>();
            headless = SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null;
            if (barrels != null) barrelRest = barrels.localPosition;
            for (int i = 0; i < beams.Length; i++)
            {
                beams[i].enabled = false;
                beams[i].widthMultiplier = beamWidth;
            }
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            rounds.OnValueChanged += OnRounds;
            ShowShells();
            readyAt = Time.time + 1.5f;
            Vector3 place = transform.position;
            phase = Mathf.Repeat(place.x * 3.7f + place.y * 7.1f + place.z * 5.3f, 1f);
        }

        public override void OnNetworkDespawn()
        {
            base.OnNetworkDespawn();
            rounds.OnValueChanged -= OnRounds;
        }

        public override bool Takes(ItemDefinition item) => item != null && item.id == shellId;

        public override string Prompt(PlayerAgent viewer) => rounds.Value == 0 ? "[E] Abrir a armadilha, vazia: ponha cartuchos 12" : "[E] Abrir a armadilha, " + rounds.Value + (rounds.Value == 1 ? " cartucho" : " cartuchos");

        void OnRounds(ushort previous, ushort next)
        {
            ShowShells();
            if (previous == 0 && next > 0) Sfx.PlayAt(SfxId.ReloadEnd, muzzle.position, 0.8f, 0.9f, 16f);
            else if (next > previous) Sfx.PlayAt(SfxId.ShellInsert, muzzle.position, 0.7f, 1f, 14f);
        }

        void ShowShells()
        {
            for (int i = 0; i < shells.Length; i++)
            {
                bool shown = i < rounds.Value;
                if (shells[i] != null && shells[i].activeSelf != shown) shells[i].SetActive(shown);
            }
        }

        void Update()
        {
            if (!IsSpawned) return;
            Settle();
            if (IsServer) Watch();
            if (!headless) Look();
        }

        void Watch()
        {
            if (!isUsable) return;
            InventoryModel.Grid grid = box.grid ?? box.EnsureGrid();
            ushort shell = Game.items != null ? Game.items.IndexOf(shellId) : (ushort)0;
            if (grid.version != seenVersion)
            {
                seenVersion = grid.version;
                ushort count = (ushort)grid.Count(shell);
                if (rounds.Value != count) rounds.Value = count;
            }
            if (rounds.Value == 0 && !AdminSystem.endlessAmmo)
            {
                firesAt = -1f;
                return;
            }
            if (firesAt > 0f)
            {
                if (Time.time < firesAt) return;
                firesAt = -1f;
                Fire(box.EnsureGrid(), shell);
                return;
            }
            if (Time.time < readyAt || Time.time < nextCheck) return;
            nextCheck = Time.time + checkInterval + (Time.time - nextCheck > longRest ? phase * checkInterval : 0f);
            if (!Tripped()) return;
            firesAt = Time.time + fuse;
            TripRpc();
        }

        bool Tripped()
        {
            DamageSystem.SyncPhysics();
            Vector3 from = muzzle.position;
            int count = Physics.OverlapSphereNonAlloc(from, reach, caught, catchMask, QueryTriggerInteraction.Ignore);
            bool found = false;
            for (int i = 0; i < count; i++)
            {
                Collider body = caught[i];
                caught[i] = null;
                if (!found && body != null && Wanted(body) && Crosses(from, body)) found = true;
            }
            return found;
        }

        bool Wanted(Collider body)
        {
            var player = body.GetComponentInParent<PlayerAgent>();
            if (player != null) return Defenses.Hostile(piece, player);
            var enemy = body.GetComponentInParent<Enemy>();
            return enemy != null ? Defenses.Prey(enemy) : Defenses.Prey(body.GetComponentInParent<BossBase>());
        }

        bool Crosses(Vector3 from, Collider body)
        {
            Bounds bounds = body.bounds;
            Vector3 near = bounds.ClosestPoint(from + muzzle.forward * Mathf.Min(reach, Vector3.Distance(from, bounds.center)));
            Vector3 local = muzzle.InverseTransformDirection(near - from);
            float flat = new Vector2(local.x, local.z).magnitude;
            if (local.z < 0.05f || flat > reach) return false;
            if (Mathf.Abs(Mathf.Atan2(local.x, local.z)) * Mathf.Rad2Deg > halfAngle || Mathf.Abs(Mathf.Atan2(local.y, flat)) * Mathf.Rad2Deg > lift) return false;
            return !Physics.Linecast(from, near, out RaycastHit block, DamageSystem.coverMask, QueryTriggerInteraction.Ignore) || block.collider.transform.IsChildOf(transform);
        }

        void Fire(InventoryModel.Grid grid, ushort shell)
        {
            ProjectileSystem projectiles = Game.projectiles;
            if (gunItem == null && Game.items != null) gunItem = Game.items.Find(gunId);
            if (projectiles == null || gunItem == null || gunItem.weapon == null) return;
            if (!AdminSystem.endlessAmmo && grid.Remove(shell, 1) == 0) return;
            readyAt = Time.time + cooldown;
            Vector3 direction = muzzle.forward;
            ProjectileSpec spec = WeaponController.BuildSpec(gunItem.weapon, Game.items.IndexOf(gunItem), null, muzzle.position, direction, NetworkObjectId);
            spec.attackerKind = AttackerKind.World;
            spec.range = 14f;
            spec.shot = projectiles.NextShot();
            ShotPattern pattern = WeaponController.BuildPattern(gunItem.weapon, null, Random.Range(int.MinValue, int.MaxValue), spread, 0f, false);
            float speed = spec.velocity.magnitude;
            for (int i = 0; i < pattern.count; i++)
            {
                ProjectileSpec pellet = WeaponController.Pellet(spec, pattern, i, 1f);
                pellet.velocity = pattern.Direction(direction, i) * speed;
                projectiles.SpawnServer(pellet);
            }
            projectiles.BroadcastPattern(spec, pattern, DamageInfo.noClient);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void TripRpc() => Sfx.PlayAt(SfxId.DryFire, muzzle.position, 1f, 1.25f, 20f);

        public override Vector3 ShowShot(ProjectileSpec spec)
        {
            kick = 1f;
            if (gunItem == null && Game.items != null) gunItem = Game.items.Find(gunId);
            if (gunItem == null || gunItem.weapon == null) return muzzle.position;
            GunAudio.Remote(gunItem.weapon, muzzle.position, GunAudio.EmitterOfObject(NetworkObjectId));
            GameObject flash = ShotFx.FlashPrefab(gunItem.weapon, false);
            if (flash != null) Vfx.Spawn(flash, muzzle.position, muzzle.rotation * Quaternion.Euler(0f, 0f, ShotFx.FlashRoll(gunItem.weapon)), WeaponController.FlashScale(gunItem.weapon));
            return muzzle.position;
        }

        void Look()
        {
            if (kick > 0f)
            {
                kick = Mathf.MoveTowards(kick, 0f, Time.deltaTime * 5f);
                if (barrels != null) barrels.localPosition = barrelRest + Vector3.back * (0.07f * kick * kick);
            }
            bool armed = isUsable && rounds.Value > 0;
            int wanted = armed ? 1 : 0;
            if (lens != null && wanted != lensShown)
            {
                lensShown = wanted;
                lens.sharedMesh = lensMeshes[wanted];
            }
            Camera view = Game.localPlayer != null && Game.localPlayer.cameraRig != null ? Game.localPlayer.cameraRig.worldCamera : null;
            float distance = view != null ? Vector3.Distance(view.transform.position, muzzle.position) : float.MaxValue;
            bool shown = armed && distance < beamSight;
            if (shown != lit)
            {
                lit = shown;
                nextBeam = 0f;
                for (int i = 0; i < beams.Length; i++) beams[i].enabled = shown;
            }
            if (!shown || Time.time < nextBeam) return;
            nextBeam = Time.time + 0.1f;
            Vector3 from = lens != null ? lens.transform.position + muzzle.forward * 0.03f : muzzle.position;
            for (int i = 0; i < beams.Length; i++)
            {
                float side = beams.Length > 1 ? Mathf.Lerp(-halfAngle, halfAngle, i / (beams.Length - 1f)) : 0f;
                Vector3 heading = muzzle.rotation * Quaternion.Euler(4f, side, 0f) * Vector3.forward;
                float length = Physics.Raycast(from, heading, out RaycastHit hit, reach, Layers.shootMask, QueryTriggerInteraction.Ignore) ? hit.distance : reach;
                beams[i].SetPosition(0, from);
                beams[i].SetPosition(1, from + heading * length);
            }
        }
    }
}
