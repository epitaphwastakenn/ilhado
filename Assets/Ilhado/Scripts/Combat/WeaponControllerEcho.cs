using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class WeaponController
    {
        const float echoWait = 0.4f;
        const int echoLimit = 32;
        const float echoReach = 9f;
        const float echoCurve = 3f;
        const float echoSearch = 7f;
        const float echoShowGap = 0.07f;

        struct ShotEcho
        {
            public float at;
            public WeaponDefinition weapon;
            public ProjectileSpec spec;
            public ShotPattern pattern;
        }

        struct BlowEcho
        {
            public float at;
            public Component target;
            public Vector3 place;
            public Vector3 direction;
            public float amount;
            public ushort item;
        }

        static readonly Color echoLow = new Color(0.32f, 1f, 0.66f, 1f);
        static readonly Color echoHigh = new Color(0.9f, 0.46f, 1f, 1f);

        readonly List<ShotEcho> shotEchoes = new List<ShotEcho>();
        readonly List<BlowEcho> blowEchoes = new List<BlowEcho>();
        bool echoTurn;
        float nextEchoShow;

        public int echoCount { get; private set; }

        float EchoShare(WeaponDefinition weapon)
        {
            PlayerStats bonus = StatsFor(weapon);
            return bonus != null ? Mathf.Clamp(bonus.Get(StatId.EchoShot), 0f, 60f) / 100f : 0f;
        }

        void ServerEchoShot(WeaponDefinition weapon, ProjectileSpec spec, ShotPattern pattern)
        {
            float share = EchoShare(weapon);
            if (share <= 0f || shotEchoes.Count >= echoLimit) return;
            spec.damage *= share;
            spec.explosionDamage *= share;
            spec.lifeOnHit *= share;
            spec.poisonDps = 0f;
            spec.burnDps = 0f;
            spec.slowPercent = 0f;
            spec.frostPercent = 0f;
            spec.chain = 0;
            spec.electric = 0;
            spec.seed = false;
            echoTurn = !echoTurn;
            spec.tracerColor = echoTurn ? echoLow : echoHigh;
            if (!spec.hitscan && spec.heavy == 0)
            {
                spec.homingStrength = Mathf.Max(spec.homingStrength, echoCurve);
                spec.homingRange = Mathf.Max(spec.homingRange, echoSearch);
            }
            pattern.seedChance = 0;
            shotEchoes.Add(new ShotEcho { at = Time.time + echoWait, weapon = weapon, spec = spec, pattern = pattern });
        }

        void ServerEchoBlow(Component target, Vector3 point, float amount)
        {
            float share = EchoShare(activeMelee);
            if (share <= 0f || blowEchoes.Count >= echoLimit || target == null || target is Vehicle || target is StructurePiece || target is WorldDoor) return;
            Vector3 direction = Vector3.ProjectOnPlane(point - player.eyePosition, Vector3.up);
            blowEchoes.Add(new BlowEcho { at = Time.time + echoWait, target = target, place = target.transform.InverseTransformPoint(point), direction = direction.sqrMagnitude > 0.001f ? direction.normalized : transform.forward, amount = amount * share, item = heldIndex });
        }

        void ServerEchoes()
        {
            float now = Time.time;
            for (int i = 0; i < shotEchoes.Count; i++)
            {
                ShotEcho echo = shotEchoes[i];
                if (echo.at > now) continue;
                shotEchoes.RemoveAt(i--);
                Repeat(echo);
            }
            for (int i = 0; i < blowEchoes.Count; i++)
            {
                BlowEcho echo = blowEchoes[i];
                if (echo.at > now) continue;
                blowEchoes.RemoveAt(i--);
                Repeat(echo);
            }
        }

        void Repeat(ShotEcho echo)
        {
            ProjectileSystem projectiles = Game.projectiles;
            if (projectiles == null || player == null) return;
            DamageSystem.SyncPhysics();
            echoCount++;
            if (echo.weapon.isChannelled)
            {
                echo.spec.shot = projectiles.NextShot();
                if (echo.weapon.action == WeaponAction.Beam) projectiles.SpawnServer(echo.spec);
                else projectiles.ServerStream(echo.weapon, echo.spec, transform);
                return;
            }
            SpawnServerPattern(echo.spec, echo.pattern, 0f);
            EchoShotRpc(echo.spec, echo.pattern);
        }

        void Repeat(BlowEcho echo)
        {
            if (echo.target == null || player == null) return;
            var damageable = echo.target as IDamageable;
            Vector3 point = echo.target.transform.TransformPoint(echo.place);
            if (damageable == null || !damageable.isAlive || (point - transform.position).sqrMagnitude > echoReach * echoReach) return;
            var info = new DamageInfo(echo.amount, point, echo.direction, DamageSource.Melee).WithAttacker(AttackerKind.Player, OwnerClientId, echo.item);
            if (!DamageSystem.Apply(damageable, info, 0f)) return;
            echoCount++;
            EchoBlowRpc(point, echo.direction);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
        void EchoShotRpc(ProjectileSpec spec, ShotPattern pattern)
        {
            if (!CombatLibrary.canRender || Game.projectiles == null || spec.velocity.sqrMagnitude < 0.01f) return;
            Vector3 forward = spec.velocity.normalized;
            ShotPattern.Basis(forward, out Vector3 right, out Vector3 up);
            Vector3 muzzle = spec.origin + forward * 0.75f + right * 0.2f - up * 0.14f;
            Game.projectiles.SpawnVisualPattern(spec, pattern, muzzle);
            float now = Time.time;
            if (now < nextEchoShow) return;
            nextEchoShow = now + echoShowGap;
            StagFx library = StagFx.instance;
            if (library != null && library.echoShot != null) Vfx.Spawn(library.echoShot, muzzle, Quaternion.LookRotation(forward));
            Sfx.PlayAt(SfxId.RelicEcho, muzzle, 0.7f, Random.Range(0.95f, 1.1f));
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void EchoBlowRpc(Vector3 point, Vector3 direction)
        {
            if (!CombatLibrary.canRender) return;
            StagFx library = StagFx.instance;
            if (library != null && library.echoHit != null) Vfx.Spawn(library.echoHit, point, Quaternion.LookRotation(direction));
            Sfx.PlayAt(SfxId.RelicEcho, point, 0.9f, Random.Range(0.8f, 0.9f));
        }
    }
}
