using UnityEngine;

namespace Ilhado
{
    public class AnimalClimber : AnimalBehaviour
    {
        const float reach = 11f;

        bool aloft;
        bool leaping;
        Vector3 leapFrom;
        Vector3 leapTo;
        float leapAge;
        float leapSpan;
        float treeAt;

        public bool isAloft => aloft;
        public bool isLeaping => leaping;

        public override void ServerBegin()
        {
            base.ServerBegin();
            treeAt = Time.time + Random.Range(6f, 24f);
            if (isTamed || Random.value > 0.6f || !AnimalFlyer.TryPerch(transform.position, 12f, out Vector3 branch)) return;
            transform.position = branch;
            Sit();
        }

        void Sit()
        {
            leaping = false;
            aloft = true;
            enemy.SetSolid(false);
            enemy.Halt();
            hasGoal = false;
            bool doze = Game.world != null && !AnimalRoster.IsActive(kind, Game.world.isNight);
            Hold(doze ? AnimalState.Sleep : AnimalState.Perch, 5f, 14f);
        }

        void Land()
        {
            leaping = false;
            aloft = false;
            enemy.SetSolid(true);
            enemy.Halt();
            hasGoal = false;
            treeAt = Time.time + Random.Range(18f, 45f);
            Hold(AnimalState.Idle, 0.6f, 1.8f);
        }

        void Leap(Vector3 to)
        {
            leapFrom = transform.position;
            leapTo = to;
            leapAge = 0f;
            leapSpan = Mathf.Clamp((to - leapFrom).magnitude / 8f, 0.75f, 1.35f);
            leaping = true;
            aloft = false;
            enemy.SetSolid(false);
            Enter(AnimalState.Fly);
        }

        bool TryLeap(Vector3 around, float range)
        {
            for (int i = 0; i < 4; i++)
            {
                if (!AnimalFlyer.TryPerch(around, range, out Vector3 branch)) return false;
                Vector3 offset = branch - transform.position;
                float flat = Flat(offset).magnitude;
                if (flat < 1.6f || flat > reach + 3f || offset.y > 15f) continue;
                Leap(branch);
                return true;
            }
            return false;
        }

        bool TryDescend()
        {
            for (int i = 0; i < 8; i++)
            {
                Vector2 offset = Random.insideUnitCircle.normalized * Random.Range(2.5f, 5.5f);
                Vector3 next = transform.position + new Vector3(offset.x, 0f, offset.y);
                if (!AnimalSystem.Stands(next, false)) continue;
                Leap(new Vector3(next.x, SurfaceAt(next), next.z));
                return true;
            }
            return false;
        }

        protected override Vector3 ServerLive(float dt, Vector3 position)
        {
            if (leaping) return Vector3.zero;
            if (aloft)
            {
                if (state == AnimalState.Flee || state == AnimalState.Alert || state == AnimalState.Curious) Hold(AnimalState.Perch, 2f, 5f);
                if (Time.time < holdUntil) return Vector3.zero;
                if (Random.value < 0.6f && TryLeap(position, reach)) return Vector3.zero;
                if (Random.value < 0.5f && TryDescend()) return Vector3.zero;
                Sit();
                return Vector3.zero;
            }
            bool escaping = state == AnimalState.Flee && phaseClock > 0.5f;
            if (!isTamed && Time.time > treeAt && (escaping || isCalm && state != AnimalState.Steal))
            {
                treeAt = Time.time + (escaping ? 1.2f : Random.Range(12f, 30f));
                if (TryLeap(position, escaping ? 8f : 9f)) return Vector3.zero;
            }
            return base.ServerLive(dt, position);
        }

        public override bool ServerMove(float dt, Vector3 position, Vector3 desired)
        {
            if (!leaping) return aloft || base.ServerMove(dt, position, desired);
            leapAge += dt;
            float t = Mathf.Clamp01(leapAge / leapSpan);
            float arc = Mathf.Max(0.9f, Flat(leapTo - leapFrom).magnitude * 0.22f);
            Vector3 next = Vector3.Lerp(leapFrom, leapTo, t) + Vector3.up * (arc * 4f * t * (1f - t));
            enemy.Drift((next - position) / Mathf.Max(dt, 0.001f), dt);
            enemy.Face(leapTo - leapFrom);
            if (t < 1f) return true;
            transform.position = leapTo;
            if (leapTo.y > SurfaceAt(leapTo) + 1.2f) Sit();
            else Land();
            return true;
        }

        protected override void React(Vector3 position, float gap)
        {
            if (leaping) return;
            if (!aloft) base.React(position, gap);
            else if (closeness < 0.3f) ServerScare(minded.transform.position, 3f);
        }

        public override void ServerScare(Vector3 from, float seconds)
        {
            if (leaping) return;
            if (!aloft)
            {
                treeAt = Mathf.Min(treeAt, Time.time + Random.Range(0.4f, 1.4f));
                base.ServerScare(from, seconds);
                return;
            }
            if (!IsServer || !isAlive || kind == null) return;
            Vector3 away = Flat(transform.position - from).normalized;
            if (!TryLeap(transform.position + away * 6f, 7f)) Hold(AnimalState.Perch, 2f, 4f);
        }

        public override void ServerDied(DamageInfo info)
        {
            aloft = false;
            leaping = false;
            base.ServerDied(info);
        }
    }
}
