using UnityEngine;

namespace Ilhado
{
    public partial class AnimalBehaviour
    {
        protected float hunger;
        float curiousAt;

        void Grow(float dt) => hunger = Mathf.Min(1f, hunger + dt / 240f);

        protected virtual Vector3 LiveCalm(float dt, Vector3 position)
        {
            if (herd == null) return Vector3.zero;
            if (herd.leader == this) herd.Plan(this);
            if (state == AnimalState.Sleep && herd.activity != AnimalState.Sleep && phaseClock > 2f) holdUntil = Mathf.Min(holdUntil, Time.time + Random.Range(0f, 3f));
            bool strayed = herd.leader != this && herd.leader != null && Planar(herd.leader.transform.position, position) > herd.spread + 7f;
            if (strayed && state != AnimalState.Sleep && Time.time < holdUntil && phaseClock > 1.5f) holdUntil = Time.time;
            if (strayed && hasGoal && Planar(goal, herd.spot) > herd.spread + 4f) hasGoal = false;
            if (Time.time < holdUntil && state != AnimalState.Roam) return Vector3.zero;
            if (!hasGoal)
            {
                Vector3 next = NextGoal(position);
                if (Flat(next - position).sqrMagnitude < 1f)
                {
                    Settle();
                    return Vector3.zero;
                }
                SetGoal(next, 16f);
            }
            float distance = Planar(goal, position);
            if (distance < Mathf.Max(0.6f, kind.length * 0.4f) || Time.time > goalUntil || enemy.stopsAtWall && phaseClock > 1.5f)
            {
                Settle();
                return Vector3.zero;
            }
            Enter(AnimalState.Roam);
            float speed = distance > 16f || strayed ? Mathf.Lerp(kind.walk, kind.run, 0.35f) : kind.walk;
            Vector3 way = Go(position, goal, speed, dt);
            if (way.sqrMagnitude < 0.01f) Settle();
            return way;
        }

        protected void SetGoal(Vector3 next, float seconds)
        {
            goal = next;
            hasGoal = true;
            goalUntil = Time.time + Mathf.Max(seconds, Planar(next, transform.position) / Mathf.Max(0.2f, kind.walk) * 1.6f);
        }

        protected virtual Vector3 NextGoal(Vector3 position)
        {
            bool still = herd.activity == AnimalState.Sleep || herd.activity == AnimalState.Rest;
            if (still && Planar(position, herd.spot) < herd.spread + 1f) return position;
            float spread = herd.activity == AnimalState.Drink ? 2.5f + herd.members.Count * 0.4f : herd.spread + 1.5f;
            for (int i = 0; i < 5; i++)
            {
                Vector2 offset = Random.insideUnitCircle * spread;
                Vector3 next = herd.spot + new Vector3(offset.x, 0f, offset.y);
                if (AnimalSystem.Stands(next, swims)) return next;
            }
            return position;
        }

        protected virtual void Settle()
        {
            hasGoal = false;
            float luck = Random.value;
            switch (herd.activity)
            {
                case AnimalState.Sleep:
                    Hold(herd.members.Count > 2 && herd.leader == this ? AnimalState.Rest : AnimalState.Sleep, 20f, 50f);
                    return;
                case AnimalState.Rest:
                    Hold(luck < 0.8f ? AnimalState.Rest : AnimalState.Idle, 8f, 22f);
                    return;
                case AnimalState.Drink:
                    if (luck < 0.7f) Hold(AnimalState.Drink, 5f, 11f);
                    else Hold(AnimalState.Idle, 2f, 5f);
                    return;
            }
            if (Sentinel()) Hold(AnimalState.Watch, 9f, 22f);
            else if (luck < 0.68f) Hold(AnimalState.Graze, 4f, 12f);
            else if (luck < 0.9f) Hold(AnimalState.Idle, 1.5f, 5f);
            else Hold(AnimalState.Rest, 8f, 16f);
        }

        bool Sentinel()
        {
            if (kind.id != "suricato" || herd.members.Count < 2) return false;
            for (int i = 0; i < herd.members.Count; i++) if (herd.members[i] != this && herd.members[i].state == AnimalState.Watch) return Random.value < 0.15f;
            return true;
        }

        public string Describe()
        {
            float lead = herd != null && herd.leader != null ? Planar(herd.leader.transform.position, transform.position) : -1f;
            float spot = herd != null ? Planar(herd.spot, transform.position) : -1f;
            return $"{id} {state} {phaseClock:0.0}s lider={lead:0} alvo={spot:0} ({herd?.activity}) meta={(hasGoal ? Planar(goal, transform.position) : -1f):0} espera={holdUntil - Time.time:0.0} perto={closeness:0.00} visto={minded != null} fome={hunger:0.0} caca={huntWait - Time.time:0.0} parede={enemy.stopsAtWall} vel={enemy.planarSpeed:0.0} clima={Weather.kind}/{Weather.visionScale:0.0}";
        }

        protected void Hold(AnimalState next, float least, float most)
        {
            Enter(next);
            holdUntil = Time.time + Random.Range(least, most);
        }

        Vector3 BeCurious(Vector3 position)
        {
            PlayerAgent seen = NearestPlayer(position, kind.alert * 1.6f + 4f);
            if (seen == null || Time.time > holdUntil)
            {
                curiousAt = Time.time + Random.Range(18f, 40f);
                Hold(AnimalState.Idle, 0.5f, 2f);
                return Vector3.zero;
            }
            Vector3 toward = Flat(seen.transform.position - position);
            enemy.Face(toward);
            float distance = toward.magnitude;
            return distance > 3.2f && distance < 12f && phaseClock > 1.4f && PlayerVelocity(seen).sqrMagnitude < 1f ? toward / distance * (kind.walk * 0.7f) : Vector3.zero;
        }
    }
}
