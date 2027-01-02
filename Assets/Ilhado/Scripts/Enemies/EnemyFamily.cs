using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class Enemy
    {
        EnemyBehaviourHenchman family;

        public bool isFamily => family != null;
        public bool carriesCalm => isPolice || isFamily;
        public bool isHostile => engaged;
        public bool fightsPolice => foe != null && foe.isPolice;
        public bool isCalm => IsServer && isAlive && !engaged && !returning && !dismissed;

        bool Spared(PlayerAgent player) => family != null && MafiaRules.Disguised(player);

        bool KeepsTruce(Enemy other) => isPolice && other.isFamily && !other.fightsPolice;

        bool IsStray(Enemy attacker) => isPolice && attacker.isFamily && !attacker.fightsPolice;

        public void ServerForgive()
        {
            if (!IsServer) return;
            LoseTarget();
            EndInterest();
        }

        public void GazeAt(Vector3 point)
        {
            faceDirection = Flat(point - transform.position).normalized;
            calmTurn = true;
            hasPatrolPoint = false;
            patrolTimer = Mathf.Max(patrolTimer, 0.8f);
        }

        public bool Notices(PlayerAgent player, float range)
        {
            if (player == null || !player.IsSpawned || !player.isAlive) return false;
            float distance = Vector3.Distance(player.transform.position, transform.position);
            return distance <= range && (distance <= touchRange * 2f || Vector3.Angle(Forward(), Flat(player.transform.position - transform.position)) <= trackingHalfAngle) && HasView(player);
        }

        public static void Rally(Enemy caller, PlayerAgent intruder, Vector3 point, float range, float storey)
        {
            if (Game.enemies == null) return;
            IReadOnlyList<Enemy> all = Game.enemies.active;
            Vector3 origin = caller.transform.position;
            for (int i = 0; i < all.Count; i++)
            {
                Enemy other = all[i];
                if (other == null || other == caller || !other.isFamily || !other.isAlive || other.engaged) continue;
                Vector3 offset = other.transform.position - origin;
                if (Mathf.Abs(offset.y) > storey || Flat(offset).sqrMagnitude > range * range) continue;
                if (intruder != null)
                {
                    other.ServerAlert(intruder);
                    continue;
                }
                Vector2 blur = Random.insideUnitCircle * 4f;
                other.Investigate(point + new Vector3(blur.x, 0f, blur.y), true);
            }
        }
    }
}
