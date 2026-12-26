using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class BellToll
    {
        public const float rest = 12f;
        public const float reach = 4f;
        const float shove = 8f;
        const float lift = 4.5f;
        const int touchMask = Layers.enemyMask | Layers.bossMask | Layers.playerMask;

        static readonly Dictionary<ulong, float> readyAt = new Dictionary<ulong, float>();
        static readonly Collider[] near = new Collider[64];
        static readonly List<Component> struck = new List<Component>(16);
        static bool ringing;

        public static bool IsReady(ulong clientId) => !readyAt.TryGetValue(clientId, out float at) || Time.time >= at;

        public static void ServerStrike(PlayerAgent attacker, Component target, DamageInfo info)
        {
            if (ringing || attacker == null || attacker.stats == null || !attacker.isAlive || info.source != DamageSource.Bullet && info.source != DamageSource.Melee) return;
            float power = attacker.stats.Get(StatId.BellToll);
            if (power <= 0f || !IsReady(attacker.OwnerClientId) || Enemy.IsBystander(target)) return;
            readyAt[attacker.OwnerClientId] = Time.time + rest;
            ringing = true;
            try
            {
                Ring(attacker, target, info, power);
            }
            finally
            {
                ringing = false;
                struck.Clear();
            }
            if (Game.projectiles != null) Game.projectiles.ServerToll(info.point, attacker.OwnerClientId);
        }

        static void Ring(PlayerAgent attacker, Component target, DamageInfo info, float power)
        {
            struck.Clear();
            Strike(attacker, target, info, power);
            int count = Physics.OverlapSphereNonAlloc(info.point, reach, near, touchMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Component body = near[i] != null ? near[i].GetComponentInParent<IDamageable>() as Component : null;
                near[i] = null;
                if (body != null) Strike(attacker, body, info, power);
            }
        }

        static void Strike(PlayerAgent attacker, Component body, DamageInfo info, float power)
        {
            if (struck.Contains(body) || body is StructurePiece || body is WorldDoor || !(body is IDamageable life) || !life.isAlive) return;
            struck.Add(body);
            PlayerAgent victim = body.GetComponentInParent<PlayerAgent>();
            if (victim == attacker || victim != null && !DamageSystem.PlayersHostile(attacker, victim) || victim == null && Enemy.IsBystander(body)) return;
            Vector3 away = body.transform.position - info.point;
            away.y = 0f;
            if (away.sqrMagnitude < 0.05f) away = new Vector3(info.direction.x, 0f, info.direction.z);
            away = away.sqrMagnitude > 0.0001f ? away.normalized : attacker.transform.forward;
            var wave = new DamageInfo(power, body.transform.position + Vector3.up, away, DamageSource.Explosion).WithAttacker(AttackerKind.Player, attacker.OwnerClientId, info.weaponItem);
            if (!DamageSystem.Apply(life, wave) || !life.isAlive) return;
            if (victim != null)
            {
                if (victim.motor != null) victim.motor.ServerKnock(away * shove + Vector3.up * (lift * 0.7f));
                return;
            }
            Enemy enemy = body as Enemy;
            if (enemy != null) enemy.ServerToss(away * shove + Vector3.up * lift);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            readyAt.Clear();
            struck.Clear();
            ringing = false;
        }
    }
}
