using UnityEngine;

namespace Ilhado
{
    public partial class Enemy
    {
        byte animalKnown;

        public bool isAnimal
        {
            get
            {
                if (animalKnown == 0) animalKnown = TryGetComponent(out AnimalBehaviour _) ? (byte)1 : (byte)2;
                return animalKnown == 1;
            }
        }

        bool roamsFree => animal != null && animal.isTamed;

        public AnimalBehaviour animal { get; private set; }
        public float playerDistance => nearestPlayerDistance;
        public PlayerAgent closestPlayer => nearestPlayerDistance < float.MaxValue ? nearestPlayer : null;
        public bool stopsAtWall => wallAhead;

        void ThinkAnimal()
        {
            Vector3 position = transform.position;
            lastThink = Time.time;
            FeelWard(position);
            nearestPlayerDistance = float.MaxValue;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || !player.IsSpawned || !player.isAlive || !player.isIdentified || player.vitals.isAway) continue;
                float distance = Vector3.Distance(position, player.transform.position);
                if (distance >= nearestPlayerDistance) continue;
                nearestPlayerDistance = distance;
                nearestPlayerPosition = player.transform.position;
                nearestPlayer = player;
            }
            bool wasSleeping = sleeping;
            sleeping = nearestPlayerDistance > animal.sleepRange;
            if (!sleeping || wasSleeping) return;
            planarVelocity = Vector3.zero;
            knockback = Vector3.zero;
            moving = false;
            if (animState.Value != (byte)EnemyAnim.Idle) animState.Value = (byte)EnemyAnim.Idle;
        }

        void NoteAttacker(DamageInfo info)
        {
            thinkTimer = Mathf.Min(thinkTimer, 0.05f);
            if (!info.fromPlayer) return;
            lastAttackerClientId = info.attackerClientId;
            lastAttackedTime = Time.time;
        }

        public void Leap(float speed)
        {
            if (controller != null && controller.enabled && controller.isGrounded) verticalSpeed = speed;
        }

        public void Drift(Vector3 velocity, float dt)
        {
            planarVelocity = Flat(velocity);
            verticalSpeed = 0f;
            transform.position += velocity * dt;
        }
    }
}
