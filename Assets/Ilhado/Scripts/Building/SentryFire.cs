using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class Sentry
    {
        const float burstPause = 0.3f;
        const int burstLength = 7;
        const float energyRate = 0.7f;

        float nextShot;
        float reloadUntil = -1f;
        float chargedAt = -1f;
        float spin;
        float spinHold;
        int burst;
        float nextNoise;

        public float spinPower => spin;

        void ResetTrigger()
        {
            nextShot = 0f;
            reloadUntil = -1f;
            chargedAt = -1f;
            spin = 0f;
            burst = 0;
        }

        void Fight(float dt)
        {
            bool alive = target != null && targetLife != null && targetLife.isAlive;
            if (!alive) Forget();
            bool hot = alive && Time.time >= readyTime;
            bool loaded = Loaded();
            bool aimed = hot && loaded && OnTarget() && Time.time - seenTime < 0.6f;
            bool ready = Warm(hot && loaded, dt);
            SetState(!alive ? SentryState.Watching : gun.isHeavy && !gun.isChannelled ? hot ? SentryState.Firing : SentryState.Alert : aimed && ready ? SentryState.Firing : SentryState.Alert);
            if (!aimed || !ready || Time.time < nextShot) return;
            lastFight = Time.time;
            Shoot();
        }

        bool Loaded()
        {
            if (!gun.usesAmmo || gunStack.data > 0 || AdminSystem.endlessAmmo) return true;
            if (gun.ammoItem == null || reserve <= 0) return false;
            if (reloadUntil < 0f)
            {
                reloadUntil = Time.time + gun.reloadTime * 1.1f;
                chargedAt = -1f;
                ReloadFxRpc(gun.reloadTime * 1.1f);
                return false;
            }
            if (Time.time < reloadUntil) return false;
            reloadUntil = -1f;
            Refill();
            Stock();
            return gunStack.data > 0;
        }

        bool Warm(bool wanted, float dt)
        {
            if (wanted) spinHold = Time.time + 1.4f;
            switch (gun.action)
            {
                case WeaponAction.Spin:
                case WeaponAction.Beam:
                case WeaponAction.Stream:
                    float rise = Mathf.Max(0.05f, gun.spinTime);
                    spin = Mathf.MoveTowards(spin, Time.time < spinHold ? 1f : 0f, dt / rise);
                    return spin >= 0.99f;
                case WeaponAction.Charge:
                    if (!wanted)
                    {
                        chargedAt = -1f;
                        return false;
                    }
                    if (chargedAt < 0f && Time.time >= nextShot)
                    {
                        chargedAt = Time.time + Mathf.Max(0.6f, gun.spinTime);
                        ChargeFxRpc();
                    }
                    return chargedAt > 0f && Time.time >= chargedAt;
                default: return true;
            }
        }

        float Interval()
        {
            float rate = Mathf.Max(0.1f, gun.fireRate);
            if (gun.isEnergy) return 1f / (rate * energyRate);
            if (gun.fireMode == FireMode.Semi) rate = Mathf.Min(rate, 4.5f);
            float interval = 1f / rate;
            if (gun.isHeavy || gun.fireMode != FireMode.Auto || gun.weaponClass == WeaponClass.Lmg) return interval;
            burst = (burst + 1) % burstLength;
            return burst == 0 ? interval + burstPause : interval;
        }

        public Vector3 MuzzleOf(WeaponDefinition held) => gunHolder != null && held != null ? gunHolder.TransformPoint(held.action == WeaponAction.Beam ? held.muzzleLocal : held.muzzleTip) : pivot;

        void Shoot()
        {
            ProjectileSystem projectiles = Game.projectiles;
            if (projectiles == null) return;
            nextShot = Mathf.Max(nextShot, Time.time - 0.05f) + Interval();
            chargedAt = -1f;
            Vector3 direction = pitchPart.forward;
            Vector3 origin = MuzzleOf(gun);
            if (Physics.Linecast(pivot, origin, out RaycastHit block, sightMask, QueryTriggerInteraction.Ignore) && !block.collider.transform.IsChildOf(transform)) origin = pivot;
            ProjectileSpec spec = gun.isEnergy ? WeaponController.PlasmaSpec(gun, gunStack.item, null, origin, direction, NetworkObjectId, 0) : WeaponController.BuildSpec(gun, gunStack.item, null, origin, direction, NetworkObjectId);
            spec.attackerKind = AttackerKind.World;
            Spend();
            if (gun.isChannelled)
            {
                if (Time.time >= nextNoise)
                {
                    nextNoise = Time.time + 0.6f;
                    if (Game.enemies != null) Game.enemies.ReportShot(origin, AttackerKind.World, NetworkObjectId);
                }
                if (gun.action == WeaponAction.Stream)
                {
                    projectiles.ServerStream(gun, spec, transform);
                    return;
                }
                spec.shot = projectiles.NextShot();
                projectiles.SpawnServer(spec);
                return;
            }
            float spread = gun.weaponClass == WeaponClass.Shotgun ? gun.adsSpread : Mathf.Clamp(Mathf.Lerp(gun.adsSpread, gun.hipSpread, 0.22f), gun.adsSpread, 1.6f);
            ShotPattern pattern = WeaponController.BuildPattern(gun, null, Random.Range(int.MinValue, int.MaxValue), spread, 0f, false);
            spec.shot = projectiles.NextShot();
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
        void ReloadFxRpc(float seconds) => BeginReloadLook(seconds);

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void ChargeFxRpc() => Sfx.PlayAt(SfxId.RailCharge, pivot, 1f, 1.05f);
    }
}
