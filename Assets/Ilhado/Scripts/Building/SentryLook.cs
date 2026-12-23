using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class Sentry : IHeavySource
    {
        const int beamCapacity = 8;
        const float narrowPad = 0.016f;
        const float widePad = 0.128f;
        const float laserSight = 60f;

        struct Seat
        {
            public Vector3 grip;
            public Quaternion turn;
            public float half;
        }

        static readonly Dictionary<Mesh, Seat> seats = new Dictionary<Mesh, Seat>();
        static readonly RaycastHit[] beamHits = new RaycastHit[24];

        readonly Collider[] beamColliders = new Collider[beamCapacity];
        readonly Vector3[] beamBodies = new Vector3[beamCapacity];

        WeaponDefinition shownWeapon;
        ItemDefinition shownItem;
        Vector3 holderRest;
        HeavyGear gear;
        JudgementBeam beam;
        FlameStream stream;
        LaserDot laser;
        MaterialPropertyBlock gunBlock;
        float leftRest;
        float padHalf;
        float kick;
        float reloadStart;
        float reloadLength;
        int reloadStep = 3;
        float shownPower;
        int lampShown = -1;
        bool heardSpin;
        bool heardFire;

        bool IHeavySource.beaming => stateValue.Value == (byte)SentryState.Firing && shownWeapon != null && shownWeapon.action == WeaponAction.Beam;
        bool IHeavySource.streaming => stateValue.Value == (byte)SentryState.Firing && shownWeapon != null && shownWeapon.action == WeaponAction.Stream;
        bool IHeavySource.inView => false;
        bool IHeavySource.owned => false;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetSeats() => seats.Clear();

        Collider IHeavySource.BeamCollider(int index) => beamColliders[index];

        Vector3 IHeavySource.BeamBody(int index) => beamBodies[index];

        void AwakeLook()
        {
            if (gunHolder != null) holderRest = gunHolder.localPosition;
            if (gunRenderer != null) gunRenderer.enabled = false;
            padHalf = narrowPad;
        }

        void OnGunShown(ItemStack previous, ItemStack next)
        {
            ShowGun(next);
            if (piece != null) piece.Nudge(0.1f);
            Sfx.PlayAt(next.isEmpty ? SfxId.AttachOff : SfxId.AttachOn, pivot, 0.8f, 0.85f, 18f);
        }

        void ShowGun(ItemStack stack)
        {
            DropLook();
            shownItem = stack.definition;
            shownWeapon = stack.isEmpty ? null : WeaponFit.Of(stack);
            if (gunRenderer == null) return;
            gunRenderer.enabled = shownWeapon != null && shownItem != null;
            padHalf = narrowPad;
            if (!gunRenderer.enabled) return;
            Mesh mesh = shownWeapon.isHeavy && shownWeapon.action != WeaponAction.Rocket && shownWeapon.worldMesh != null ? shownWeapon.worldMesh : WeaponFit.WholeMesh(stack);
            gunFilter.sharedMesh = mesh;
            if (shownItem.material != null) gunRenderer.sharedMaterial = shownItem.material;
            Seat seat = SeatOf(mesh, shownWeapon);
            holderRest = seat.turn * -seat.grip;
            gunHolder.SetLocalPositionAndRotation(holderRest, seat.turn);
            padHalf = seat.half;
            if (headless) return;
            ArsenalLibrary fx = ArsenalLibrary.instance;
            if (fx == null || !shownWeapon.isHeavy) return;
            HeavyGear prefab = fx.GearOf(shownWeapon, false);
            if (prefab != null) gear = Instantiate(prefab, gunHolder, false);
            if (shownWeapon.action == WeaponAction.Beam && fx.beam != null)
            {
                beam = Instantiate(fx.beam, transform, false);
                beam.Bind(this);
            }
            if (shownWeapon.action == WeaponAction.Stream && fx.stream != null)
            {
                stream = Instantiate(fx.stream, transform, false);
                stream.Bind(this);
            }
        }

        static Seat SeatOf(Mesh mesh, WeaponDefinition weapon)
        {
            if (seats.TryGetValue(mesh, out Seat known)) return known;
            if (weapon.action == WeaponAction.Beam)
            {
                Vector3 shaft = weapon.muzzleLocal.normalized;
                var staff = new Seat { grip = shaft * -0.1f, turn = Quaternion.FromToRotation(shaft, Vector3.forward), half = 0.02f };
                seats[mesh] = staff;
                return staff;
            }
            float height = weapon.muzzleLocal.y;
            float along = weapon.action == WeaponAction.Spin ? 0.12f : weapon.action == WeaponAction.Rocket ? 0.1f : weapon.weaponClass == WeaponClass.Pistol ? 0.04f : 0.06f;
            var seat = new Seat { grip = new Vector3(0f, height, along), turn = Quaternion.identity, half = 0.03f };
            if (mesh.isReadable)
            {
                float widest = 0f;
                Vector3[] points = mesh.vertices;
                for (int i = 0; i < points.Length; i++)
                {
                    if (Mathf.Abs(points[i].z - along) > 0.05f || Mathf.Abs(points[i].y - height) > 0.036f) continue;
                    widest = Mathf.Max(widest, Mathf.Abs(points[i].x));
                }
                if (widest > 0f) seat.half = widest;
            }
            seat.half = Mathf.Clamp(seat.half - 0.002f, narrowPad, widePad);
            seats[mesh] = seat;
            return seat;
        }

        void DropLook()
        {
            if (gear != null) Destroy(gear.gameObject);
            if (beam != null) Destroy(beam.gameObject);
            if (stream != null) Destroy(stream.gameObject);
            if (laser != null) Destroy(laser.gameObject);
            if (gunRenderer != null) gunRenderer.SetPropertyBlock(null);
            gear = null;
            beam = null;
            stream = null;
            laser = null;
            shownPower = 0f;
        }

        void OnState(byte previous, byte next)
        {
            var before = (SentryState)previous;
            var now = (SentryState)next;
            bool woke = before <= SentryState.NoPower && now > SentryState.NoPower;
            bool slept = before > SentryState.NoPower && now <= SentryState.NoPower;
            if (woke) Sfx.PlayAt(SfxId.SentryOn, pivot, 0.8f, 1f);
            else if (slept) Sfx.PlayAt(SfxId.SentryOn, pivot, 0.7f, 0.62f);
            else if (now == SentryState.NoAmmo && before > SentryState.NoAmmo) Sfx.PlayAt(SfxId.DryFire, pivot, 0.9f, 0.8f);
        }

        void BeginReloadLook(float seconds)
        {
            reloadStart = Time.time;
            reloadLength = Mathf.Max(0.4f, seconds);
            reloadStep = 0;
        }

        void Look(float dt)
        {
            MovePads(dt);
            ShowLamps();
            LookReload();
            kick = Mathf.MoveTowards(kick, 0f, dt * 9f);
            SentryState now = state;
            bool heavy = shownWeapon != null && shownWeapon.isHeavy;
            if (gunHolder != null && shownWeapon != null)
            {
                float push = shownWeapon.isChannelled ? 0f : Mathf.Lerp(0.02f, 0.06f, Mathf.InverseLerp(15f, 120f, shownWeapon.damage * Mathf.Max(1, shownWeapon.pellets)));
                Vector3 jitter = heavy && now == SentryState.Firing && (shownWeapon.isChannelled || shownWeapon.action == WeaponAction.Spin) ? Random.insideUnitSphere * 0.0025f : Vector3.zero;
                gunHolder.localPosition = holderRest + Vector3.back * (push * kick) + jitter;
            }
            if (servo != null)
            {
                float speed = Mathf.InverseLerp(4f, 150f, turnRate);
                servo.Set(now > SentryState.NoPower && turnRate > 5f, Mathf.Lerp(0.16f, 0.6f, speed), Mathf.Lerp(1.25f, 2f, speed));
            }
            if (heavy) LookHeavy(now, dt);
            LookLaser(now);
        }

        void MovePads(float dt)
        {
            leftRest = Mathf.MoveTowards(leftRest, padHalf, dt * 0.35f);
            if (leftPad != null) leftPad.localPosition = new Vector3(-leftRest, 0f, 0f);
            if (rightPad != null) rightPad.localPosition = new Vector3(leftRest, 0f, 0f);
        }

        void ShowLamps()
        {
            int wanted;
            float time = Time.time;
            switch (state)
            {
                case SentryState.Off: wanted = 0; break;
                case SentryState.NoPower: wanted = Mathf.Repeat(time, 1.8f) < 0.16f ? 3 : 0; break;
                case SentryState.NoGun:
                case SentryState.NoAmmo: wanted = Mathf.Repeat(time, 1f) < 0.6f ? 2 : 0; break;
                case SentryState.Watching: wanted = 1; break;
                default: wanted = Mathf.Repeat(time, 0.24f) < 0.15f ? 3 : 0; break;
            }
            if (piece != null && !piece.isAlive) wanted = 0;
            if (wanted == lampShown) return;
            lampShown = wanted;
            for (int i = 0; i < lamps.Length; i++)
            {
                if (i > 0 && state == SentryState.NoPower) lamps[i].filter.sharedMesh = lamps[i].meshes[0];
                else lamps[i].filter.sharedMesh = lamps[i].meshes[wanted];
            }
        }

        void LookReload()
        {
            if (reloadStep > 2) return;
            float t = (Time.time - reloadStart) / reloadLength;
            float due = reloadStep == 0 ? 0.05f : reloadStep == 1 ? 0.62f : 0.94f;
            if (t < due) return;
            SfxId sound = reloadStep == 0 ? SfxId.MagOut : reloadStep == 1 ? SfxId.MagIn : SfxId.SlideRack;
            if (shownWeapon != null && shownWeapon.weaponClass == WeaponClass.Shotgun && reloadStep < 2) sound = SfxId.ShellInsert;
            Sfx.PlayAt(sound, pivot, 0.8f, 0.95f, 22f);
            reloadStep++;
        }

        void LookHeavy(SentryState now, float dt)
        {
            bool live = now == SentryState.Firing;
            bool up = now >= SentryState.Alert;
            float rise = Mathf.Max(0.05f, shownWeapon.spinTime);
            shownPower = live && shownWeapon.isChannelled ? 1f : Mathf.MoveTowards(shownPower, up ? 1f : 0f, dt / (up ? rise : 1.4f));
            bool turning = shownPower > 0.02f;
            if (turning != heardSpin)
            {
                heardSpin = turning;
                HearHeavy(turning, true);
            }
            if (live != heardFire)
            {
                heardFire = live;
                HearHeavy(live, false);
            }
            if (gear == null) return;
            gear.Set(shownPower, live && shownWeapon.action != WeaponAction.Charge, dt);
            if (gunBlock == null) gunBlock = new MaterialPropertyBlock();
            gunBlock.SetColor("_EmissionColor", Color.white * gear.glow);
            gunRenderer.SetPropertyBlock(gunBlock);
        }

        void HearHeavy(bool on, bool power)
        {
            SfxId sound;
            switch (shownWeapon.action)
            {
                case WeaponAction.Spin when power: sound = on ? SfxId.MinigunSpinUp : SfxId.MinigunSpinDown; break;
                case WeaponAction.Stream when power == on: sound = on ? SfxId.FlamerStart : SfxId.FlamerStop; break;
                case WeaponAction.Beam when power == on: sound = on ? SfxId.BeamStart : SfxId.BeamStop; break;
                default: return;
            }
            Sfx.PlayAt(sound, pivot, 1f);
        }

        void LookLaser(SentryState now)
        {
            Camera view = Game.localPlayer != null && Game.localPlayer.cameraRig != null ? Game.localPlayer.cameraRig.worldCamera : null;
            bool on = shownWeapon != null && shownWeapon.hasLaser && now >= SentryState.Watching && view != null && (view.transform.position - transform.position).sqrMagnitude < laserSight * laserSight;
            if (!on || !WeaponMounts.TryGet(shownItem, out WeaponMount mount))
            {
                if (laser != null) laser.Hide();
                return;
            }
            if (laser == null)
            {
                AttachmentLibrary library = AttachmentLibrary.instance;
                if (library == null || library.laserDot == null) return;
                laser = Instantiate(library.laserDot);
            }
            Vector3 emitter = gunHolder.TransformPoint(mount.side + Vector3.forward * 0.06f);
            laser.Aim(MuzzleOf(shownWeapon), pitchPart.forward, emitter, transform, view);
        }

        public override Vector3 ShowShot(ProjectileSpec spec)
        {
            WeaponDefinition held = shownWeapon;
            if (held == null || gunHolder == null) return spec.origin;
            Vector3 muzzle = MuzzleOf(held);
            Quaternion facing = gunHolder.rotation;
            kick = 1f;
            if (spec.plasma > 0)
            {
                Sfx.PlayAt(SfxId.PlasmaShot, muzzle, 0.75f);
                SpecialShotLibrary special = SpecialShotLibrary.instance;
                if (special != null && special.plasmaFlashWorld.Length > 0) Vfx.Spawn(special.plasmaFlashWorld[0], muzzle, facing, 1f, gunHolder);
                return muzzle;
            }
            GunAudio.Remote(held, muzzle, GunAudio.EmitterOfObject(NetworkObjectId));
            if (held.action == WeaponAction.Charge || held.action == WeaponAction.Rocket)
            {
                ArsenalLibrary fx = ArsenalLibrary.instance;
                bool rail = held.action == WeaponAction.Charge;
                if (fx != null) Vfx.Spawn(rail ? fx.railFlashWorld : fx.rocketFlashWorld, muzzle, facing);
                if (fx != null && !rail && fx.backblast != null) Vfx.Spawn(fx.backblast, pivot - gunHolder.forward * 0.5f, Quaternion.LookRotation(-gunHolder.forward));
                return muzzle;
            }
            GameObject flash = ShotFx.FlashPrefab(held, false);
            float scale = WeaponController.FlashScale(held);
            if (flash != null && scale > 0f) Vfx.Spawn(flash, muzzle, facing * Quaternion.Euler(0f, 0f, ShotFx.FlashRoll(held)), scale, gunHolder);
            EjectShell(held, facing);
            return muzzle;
        }

        void EjectShell(WeaponDefinition held, Quaternion facing)
        {
            ShotFxLibrary fx = ShotFxLibrary.instance;
            if (fx == null || !WeaponController.EjectsShell(held)) return;
            bool hull = held.weaponClass == WeaponClass.Shotgun;
            GameObject shell = hull ? fx.shellWorldHull : fx.shellWorld;
            if (shell == null) return;
            Vfx.Spawn(shell, gunHolder.TransformPoint(held.muzzleLocal * 0.35f + Vector3.up * 0.05f), facing, hull ? 1f : ShotFx.ShellScale(held));
            GunAudio.Shell(transform.position + facing * Vector3.right * 0.7f, hull, Random.Range(0.42f, 0.58f), 0.45f);
        }

        BeamPath IHeavySource.TraceBeam()
        {
            var path = new BeamPath();
            Vector3 direction = pitchPart.forward;
            float range = shownWeapon != null ? shownWeapon.range : 60f;
            DamageSystem.SyncPhysics();
            path.from = MuzzleOf(shownWeapon);
            path.to = path.from + direction * range;
            path.normal = -direction;
            int count = Physics.RaycastNonAlloc(path.from, direction, beamHits, range, Layers.shootMask, QueryTriggerInteraction.Ignore);
            Array.Sort(beamHits, 0, count, HitOrder.instance);
            Component last = null;
            for (int i = 0; i < count; i++)
            {
                Collider collider = beamHits[i].collider;
                if (collider == null || collider.transform.IsChildOf(transform)) continue;
                var life = collider.GetComponentInParent<IDamageable>();
                var body = life as Component;
                DamageTargetKind kind = body != null ? DamageSystem.Classify(body, out _) : DamageTargetKind.None;
                if (kind == DamageTargetKind.Player || kind == DamageTargetKind.Creature)
                {
                    if (!life.isAlive || body == last || path.bodies >= beamCapacity || Defenses.PassesThrough(NetworkObjectId, body, kind)) continue;
                    last = body;
                    beamColliders[path.bodies] = collider;
                    beamBodies[path.bodies++] = beamHits[i].point;
                    continue;
                }
                path.to = beamHits[i].point;
                path.normal = beamHits[i].normal;
                path.surface = collider;
                path.touched = true;
                break;
            }
            return path;
        }

        void IHeavySource.AimStream(Transform mouth) => mouth.SetPositionAndRotation(MuzzleOf(shownWeapon), pitchPart.rotation);

        [NoAutoStaticsCleanup]
        sealed class HitOrder : IComparer<RaycastHit>
        {
            public static readonly HitOrder instance = new HitOrder();

            public int Compare(RaycastHit a, RaycastHit b) => a.distance.CompareTo(b.distance);
        }
    }
}
