using UnityEngine;

namespace Ilhado
{
    public sealed class DolphinManner : SeaManner
    {
        const float playSeconds = 75f;

        Vehicle boat;
        PlayerAgent friend;
        float playClock;
        float tiredUntil;
        float lookClock;
        float leapClock = 4f;
        float greetClock;
        float side;

        public override void Begin()
        {
            base.Begin();
            side = Random.value < 0.5f ? -1f : 1f;
        }

        protected override bool Live(float dt)
        {
            lookClock -= dt;
            leapClock -= dt;
            if (lookClock <= 0f)
            {
                lookClock = 0.7f;
                bool rested = Time.time > tiredUntil;
                boat = rested ? SeaRoom.NearestBoat(at, 75f, 4.5f) : null;
                friend = rested && boat == null ? SeaRoom.NearestSwimmer(at, 38f) : null;
            }
            if (boat == null && friend == null)
            {
                playClock = Mathf.Max(0f, playClock - dt * 0.5f);
                if (leads && leapClock <= 0f && breathStage == 0 && animal.pace > 2f) Hop(7f, 5.4f, 9f, 20f);
                else if (!leads && leapClock <= 0f && pod.leader.isLeaping) Hop(7f, 5.2f, 6f, 14f);
                return false;
            }
            playClock += dt;
            breath = Mathf.Max(breath, 2f);
            if (playClock > playSeconds)
            {
                playClock = 0f;
                tiredUntil = Time.time + Random.Range(60f, 110f);
                if (pod != null) pod.home = at + Flat(animal.bearing) * 60f;
                boat = null;
                friend = null;
                return false;
            }
            if (boat != null) Ride();
            else Play(dt);
            return true;
        }

        void Ride()
        {
            int index = pod != null ? pod.IndexOf(animal) : 0;
            Vector3 course = Flat(boat.velocity);
            float speed = course.magnitude;
            course = speed > 0.5f ? course / speed : boat.transform.forward;
            var across = new Vector3(course.z, 0f, -course.x);
            float lane = (index % 2 == 0 ? 1f : -1f) * (2.2f + index / 2 * 1.9f);
            Vector3 seat = boat.transform.position + course * (5.5f - index / 2 * 1.6f) + across * lane;
            float behind = Vector3.Dot(seat - at, course);
            Vector3 point = seat + course * Mathf.Max(3f, speed * 0.8f);
            point.y = animal.Surface(0.12f + 0.16f * Mathf.Sin(Time.time * 1.9f + index));
            animal.crest = animal.self.height * 0.66f;
            animal.Show(SeaAnimal.swimming);
            Swim(point, Mathf.Clamp(speed + behind * 0.9f, 2f, kind.run * 1.45f));
            if (leapClock <= 0f && Mathf.Abs(behind) < 7f && speed > 5f) Hop(Mathf.Max(6f, speed * 1.02f), 5.6f, 3.5f, 8f);
        }

        void Play(float dt)
        {
            int index = pod != null ? pod.IndexOf(animal) : 0;
            Vector3 center = friend.transform.position + Vector3.up * 0.6f;
            Vector3 flat = Flat(at - center);
            float gap = flat.magnitude;
            greetClock -= dt;
            if (animal.phase.Value == SeaAnimal.peeking)
            {
                animal.held = true;
                animal.crest = animal.self.height * 0.2f;
                animal.aim = new Vector3(at.x, animal.Surface(0.55f), at.z);
                animal.face = center - at;
                if (greetClock <= 0f)
                {
                    animal.Show(SeaAnimal.swimming);
                    greetClock = Random.Range(14f, 24f);
                }
                return;
            }
            if (greetClock <= 0f && gap < 5.5f && gap > 2.2f && SeaRoom.Depth(at) > 2.4f)
            {
                animal.Show(SeaAnimal.peeking);
                animal.Cry(SfxId.DolphinBlow, 0.6f, 1.2f);
                AnimalVoice.Play(kind.id, AnimalMood.Calm, animal.middle);
                greetClock = Random.Range(3f, 4.5f);
                return;
            }
            float ring = 4.2f + index * 0.9f + Mathf.Sin(Time.time * 0.5f + index) * 1.1f;
            Vector3 way = gap > 0.1f ? flat / gap : Vector3.forward;
            Vector3 ahead = Quaternion.Euler(0f, side * (gap < ring * 2f ? 55f : 18f), 0f) * way * ring;
            Vector3 point = center + ahead;
            point.y = Mathf.Min(center.y + Mathf.Sin(Time.time * 0.8f + index * 2f) * 1.4f, animal.Under(0f));
            animal.Show(SeaAnimal.swimming);
            Swim(point, gap > 14f ? kind.run * 0.8f : kind.walk * 1.15f);
            if (leapClock <= 0f && gap > 5f && Vector3.Dot(Flat(animal.bearing), way) > -0.2f) Hop(5.5f, 6.2f, 9f, 18f);
        }

        void Hop(float forward, float up, float soonest, float latest)
        {
            bool near = at.y + animal.self.height > SeaRoom.Top(at) - 1.6f;
            leapClock = near && animal.Launch(forward, up) ? Random.Range(soonest, latest) : 0.8f;
        }
    }

    public sealed class ManateeManner : SeaManner
    {
        PlayerAgent visitor;
        float lookClock;
        float patience;

        protected override float cruise => 0.15f;
        protected override float blowGap => 3.5f;

        protected override bool Live(float dt)
        {
            lookClock -= dt;
            if (lookClock <= 0f)
            {
                lookClock = 1f;
                visitor = SeaRoom.NearestSwimmer(at, 13f);
            }
            if (visitor == null || breath <= 0f || breathStage > 0)
            {
                patience = Mathf.Min(40f, patience + dt);
                return false;
            }
            patience -= dt;
            if (patience <= 0f)
            {
                if (patience < -25f) patience = 40f;
                return false;
            }
            Vector3 center = visitor.transform.position + Vector3.up * 0.5f;
            Vector3 flat = Flat(center - at);
            float stop = kind.length * 0.5f + 0.9f;
            animal.face = flat;
            if (flat.magnitude < stop + 0.4f)
            {
                animal.held = true;
                animal.aim = new Vector3(at.x, Mathf.Min(center.y - 0.5f, animal.Under(0f)), at.z);
                return true;
            }
            Vector3 point = center - flat.normalized * stop;
            point.y = Mathf.Min(center.y - 0.5f, animal.Under(0f));
            Swim(point, kind.walk * 0.7f);
            return true;
        }
    }

    public sealed class MantaManner : SeaManner
    {
        float act = 12f;
        float loopClock;

        protected override float cruise => 0.55f;

        protected override bool Live(float dt)
        {
            act -= dt;
            if (loopClock > 0f)
            {
                loopClock -= dt;
                float sway = Mathf.Sin(stageClock * 1.5f);
                Vector3 point = at + Quaternion.Euler(0f, 28f, 0f) * Flat(animal.bearing) * 5f;
                point.y = Mathf.Lerp(SeaRoom.Floor(at.x, at.z) + 1f, animal.Under(0.3f), 0.5f + 0.5f * sway);
                Swim(point, kind.walk);
                if (loopClock <= 0f) animal.Show(SeaAnimal.swimming);
                return true;
            }
            if (act > 0f) return false;
            act = Random.Range(18f, 34f);
            if (pod != null && pod.rare || Random.value < 0.4f)
            {
                animal.Turn(Flat(animal.bearing) + Vector3.up * 0.5f);
                if (animal.Launch(4.5f, 6.4f)) return true;
            }
            if (SeaRoom.Depth(at) < 4f) return false;
            loopClock = 9f;
            stageClock = 0f;
            animal.Show(SeaAnimal.rolling);
            return true;
        }
    }
}
