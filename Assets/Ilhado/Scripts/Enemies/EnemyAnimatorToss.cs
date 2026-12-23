using UnityEngine;

namespace Ilhado
{
    public partial class EnemyAnimator
    {
        TossSpin toss;

        public bool isTossed => toss.active;

        public void BeginToss(Vector3 velocity)
        {
            if (dead) return;
            toss.Begin(velocity);
            windingUp = false;
        }

        void TickToss(float dt)
        {
            if (!toss.active) return;
            float gap = transform.position.y - Floor(transform.position);
            toss.Tick(dt, gap < 0.22f && Mathf.Abs(velocity.y) < 2.5f);
            if (toss.active) return;
            visual.localPosition = basePosition;
            visual.localRotation = baseRotation;
        }

        void PoseToss()
        {
            if (!toss.active) return;
            if (model != null) visual.localPosition = basePosition;
            toss.Place(transform, visual, enemy.height * 0.5f, Mathf.Min(enemy.height * 0.5f, enemy.radius * 0.6f));
        }
    }
}
