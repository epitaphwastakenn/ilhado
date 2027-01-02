using UnityEngine;

namespace Ilhado
{
    public sealed class ShoreManner : SeaManner
    {
        enum Trip
        {
            Ashore,
            Entering,
            Bathing,
            Landing,
            Climbing
        }

        const float seekRest = 6f;

        Trip trip;
        float clock;
        float stay;
        float bath;
        float seek;
        float leapClock;
        float side = 1f;
        float scared;
        Vector3 wet;
        Vector3 dry;

        bool isPenguin => kind.id == "pinguim";
        protected override float cruise => 0.55f;
        protected override float blowGap => 2.6f;

        public override void Begin()
        {
            base.Begin();
            stay = Random.Range(18f, 110f);
            side = Random.value < 0.5f ? -1f : 1f;
        }

        void Set(Trip next)
        {
            trip = next;
            clock = 0f;
        }

        public void Scare(Vector3 from)
        {
            scared = Time.time + 9f;
            route = at + Flat(at - from).normalized * 14f;
            route.y = Middle(route);
            routed = true;
            bath = Mathf.Max(bath, 25f);
            if (trip == Trip.Landing) Set(Trip.Bathing);
        }

        public void BatheNow() => stay = 0f;

        public void LandNow() => bath = 0f;

        protected override bool Escape() => false;

        public override bool LeavesLand(float dt)
        {
            if (animal.isTamed) return false;
            if (animal.state >= AnimalState.Led) return false;
            bool deep = SeaRoom.Depth(at) > animal.self.height * 0.9f && at.y < SeaRoom.Level(at.x, at.z) - animal.self.height * 0.3f;
            if (deep)
            {
                Enter();
                return true;
            }
            stay -= dt;
            seek -= dt;
            bool flees = animal.state == AnimalState.Flee;
            bool fights = animal.state == AnimalState.Chase || animal.state == AnimalState.Attack || animal.state == AnimalState.Warn;
            if (seek > 0f || fights || !flees && stay > 0f) return false;
            seek = seekRest;
            if (!SeaRoom.FindEntry(at, flees ? 45f : 60f, animal.self.height + 0.7f, out wet))
            {
                stay = Random.Range(20f, 60f);
                return false;
            }
            animal.Show(SeaAnimal.crawling);
            animal.crawlGoal = wet;
            animal.crawlSpeed = flees || isPenguin ? kind.run : kind.walk * 1.15f;
            Set(Trip.Entering);
            return true;
        }

        void Enter()
        {
            animal.SetWet(true);
            bath = Random.Range(45f, 120f);
            leapClock = Random.Range(3f, 9f);
            Lost();
            Set(Trip.Bathing);
        }

        protected override bool Live(float dt)
        {
            clock += dt;
            switch (trip)
            {
                case Trip.Entering:
                    if (SeaRoom.Depth(at) > animal.self.height * 0.85f + 0.1f)
                    {
                        Enter();
                        return true;
                    }
                    animal.crawlSpeed = Mathf.Max(animal.crawlSpeed, SeaRoom.Depth(at) > 0.1f ? kind.run * 0.7f : 0f);
                    if (clock < 30f) return true;
                    stay = Random.Range(30f, 70f);
                    Settle();
                    return true;
                case Trip.Climbing:
                    if (!animal.crawlDone && clock < 30f) return true;
                    stay = Random.Range(60f, 200f);
                    Settle();
                    return true;
                case Trip.Landing:
                    wet.y = animal.Under(-animal.self.height * 0.3f);
                    animal.crest = animal.self.height * 0.7f;
                    animal.shoal = true;
                    animal.Show(SeaAnimal.swimming);
                    Swim(wet + (dry - wet).normalized * 4f, kind.walk * 2.2f);
                    if (SeaRoom.Depth(at) < animal.self.height + 0.35f || Gap(wet) < 1f)
                    {
                        animal.SetWet(false);
                        animal.Show(SeaAnimal.crawling);
                        animal.crawlGoal = dry;
                        animal.crawlSpeed = kind.walk * 1.3f;
                        Set(Trip.Climbing);
                    }
                    else if (clock > 45f) Set(Trip.Bathing);
                    return true;
                case Trip.Bathing: return Bathe(dt);
                default: return false;
            }
        }

        void Settle()
        {
            Set(Trip.Ashore);
            animal.Show(0);
        }

        bool Bathe(float dt)
        {
            bath -= dt;
            leapClock -= dt;
            animal.shoal = clock < 4f;
            bool hunted = Time.time < scared || Chased();
            if (bath <= 0f && !hunted)
            {
                bath = 20f;
                Vector3 near = animal.herd != null && Gap(animal.herd.home) < 80f ? Vector3.MoveTowards(at, animal.herd.home, 8f) : at;
                near = SeaRoom.Depth(near) > 1f ? near : at;
                if (SeaRoom.FindShore(near, 90f, out wet, out dry))
                {
                    Set(Trip.Landing);
                    return true;
                }
            }
            if (!hunted && breathStage > 0) return false;
            float speed = hunted ? kind.run * (isPenguin ? 3f : 2.4f) : kind.walk * (isPenguin ? 3.2f : 2.6f);
            if (leapClock <= 0f && isPenguin)
            {
                leapClock = animal.Launch(4.6f, 3.3f) ? Random.Range(1.6f, 5f) : 0.7f;
                return true;
            }
            PlayerAgent swimmer = !hunted && !isPenguin ? SeaRoom.NearestSwimmer(at, 16f) : null;
            if (swimmer != null && kind.id == "leao_marinho")
            {
                Vector3 center = swimmer.transform.position + Vector3.up * 0.5f;
                Vector3 way = Flat(at - center);
                way = way.sqrMagnitude > 0.1f ? way.normalized : Vector3.forward;
                Vector3 point = center + Quaternion.Euler(0f, side * 52f, 0f) * way * 5f;
                point.y = Mathf.Min(center.y + Mathf.Sin(Time.time) * 1.2f, animal.Under(0f));
                Swim(point, speed);
                return true;
            }
            if (swimmer != null) speed = kind.run * 1.6f;
            if (!routed || Gap(route) < 2f || Gap(route) > 60f) Plot();
            Swim(route, speed);
            animal.Show(SeaAnimal.swimming);
            return hunted || breath > 0f;
        }

        bool Chased()
        {
            for (int i = 0; i < SeaAnimal.all.Count; i++)
            {
                SeaAnimal other = SeaAnimal.all[i];
                if (other.pod != null && other.pod.prey == animal) return true;
            }
            return false;
        }

        protected override void Plot()
        {
            routed = SeaRoom.FindWater(at, 6f, 22f, animal.Column() + 0.4f, 500f, out route);
            if (!routed) route = at + animal.bearing * 6f;
            routed = true;
            route.y = Middle(route);
        }
    }
}
