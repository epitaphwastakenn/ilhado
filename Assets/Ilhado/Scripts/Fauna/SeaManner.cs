using UnityEngine;

namespace Ilhado
{
    public class SeaManner
    {
        public SeaAnimal animal;

        protected float age;
        protected float breath;
        protected float breathEvery;
        protected float trail;
        protected float restless;
        protected Vector3 route;
        protected bool routed;
        protected int breathStage;
        protected float stageClock;
        float routeClock;

        public virtual bool hugsFloor => false;
        public virtual float peekPitch => 68f;
        protected virtual float cruise => 0.45f;
        protected AnimalKind kind => animal.kind;
        protected SeaPod pod => animal.pod;
        protected bool leads => pod == null || pod.leader == animal;
        protected Vector3 at => animal.position;

        public static SeaManner For(AnimalKind kind)
        {
            switch (kind.id)
            {
                case "golfinho": return new DolphinManner();
                case "tubarao_tigre":
                case "tubarao_martelo": return new SharkManner();
                case "baleia_jubarte": return new WhaleManner();
                case "orca": return new OrcaManner();
                case "narval": return new NarwhalManner();
                case "tartaruga_marinha": return new TurtleManner();
                case "arraia": return new RayManner();
                case "jamanta": return new MantaManner();
                case "agua_viva": return new JellyManner();
                case "polvo": return new OctopusManner();
                case "peixe_boi": return new ManateeManner();
                case "enguia_lume": return new EelManner();
                case "foca":
                case "leao_marinho":
                case "pinguim": return new ShoreManner();
                default: return new SeaManner();
            }
        }

        public virtual void Begin()
        {
            breathEvery = BreathFor(kind.id);
            breath = breathEvery * Random.Range(0.25f, 1f);
            restless = Random.Range(4f, 14f);
        }

        static float BreathFor(string id)
        {
            switch (id)
            {
                case "golfinho": return 24f;
                case "baleia_jubarte": return 46f;
                case "orca": return 32f;
                case "narval": return 36f;
                case "peixe_boi": return 34f;
                case "tartaruga_marinha": return 50f;
                case "foca":
                case "leao_marinho":
                case "pinguim": return 26f;
                default: return 0f;
            }
        }

        public void Tick(float dt)
        {
            age += dt;
            stageClock += dt;
            routeClock -= dt;
            restless -= dt;
            if (breathEvery > 0f) breath -= dt;
            animal.held = false;
            animal.shoal = false;
            animal.crest = animal.self.height + 0.5f;
            if (Escape()) return;
            if (Live(dt)) return;
            if (Breathe(dt)) return;
            Roam(kind.walk);
        }

        protected virtual bool Live(float dt) => false;

        public virtual bool LeavesLand(float dt) => false;

        public virtual void Hurt(DamageInfo info, float amount) { }

        public virtual void Landed() { }

        public void Lost()
        {
            routed = false;
            routeClock = 0f;
        }

        protected virtual bool Escape()
        {
            if (pod != null && pod.leaving)
            {
                Away(pod.home, kind.walk * 1.5f);
                return true;
            }
            bool afraid = pod != null ? pod.isAfraid : Time.time - animal.lastHurt < 12f;
            if (!afraid) return false;
            animal.Show(SeaAnimal.swimming);
            Away(pod != null ? pod.fearFrom : at - animal.bearing, kind.run);
            return true;
        }

        protected void Away(Vector3 from, float speed)
        {
            Vector3 way = at - from;
            way.y = 0f;
            if (way.sqrMagnitude < 0.5f) way = animal.bearing;
            way.y = 0f;
            way = Quaternion.Euler(0f, animal.self.lookSeed % 40 - 20f, 0f) * way.normalized;
            Vector3 point = at + way * 18f;
            point.y = Middle(point);
            Swim(point, speed);
        }

        protected void Swim(Vector3 point, float speed)
        {
            animal.aim = point;
            animal.wantSpeed = speed;
        }

        public static float DepthFor(AnimalKind kind) => 9f + Mathf.Min(kind.length, 13f) * 0.6f;

        protected float Middle(Vector3 point)
        {
            float low = SeaRoom.Floor(point.x, point.z) + animal.Clearance();
            float high = SeaRoom.Level(point.x, point.z) - animal.self.height - 0.6f;
            if (!hugsFloor) low = Mathf.Max(low, high - DepthFor(kind));
            return Mathf.Lerp(low, Mathf.Max(low, high), hugsFloor ? 0f : cruise + Mathf.Sin(Time.time * 0.13f + animal.self.lookSeed % 7) * 0.25f);
        }

        protected void Roam(float speed)
        {
            if (animal.phase.Value != SeaAnimal.swimming) animal.Show(SeaAnimal.swimming);
            if (!leads)
            {
                Vector3 seat = pod.Seat(animal);
                float gap = (seat - at).magnitude;
                Vector3 ahead = pod.leader.bearing * (kind.length * 2f + 2f);
                seat.y = Mathf.Lerp(seat.y, Middle(seat), 0.3f);
                Swim(seat + ahead, Mathf.Lerp(pod.leader.pace, kind.run * 0.8f, Mathf.InverseLerp(kind.length * 1.5f + 2f, 20f, gap)) + 0.2f);
                return;
            }
            if (!routed || routeClock <= 0f || Gap(route) < kind.length + 2f) Plot();
            Swim(route, speed);
        }

        float leash => pod == null ? 70f : pod.guards ? 14f : pod.rare ? 30f : 70f;

        protected Vector3 Onward()
        {
            Vector3 flat = Flat(animal.bearing).normalized;
            return pod == null || Gap(pod.home) < leash ? flat : Vector3.RotateTowards(flat, Flat(pod.home - at).normalized, 0.9f, 0f);
        }

        protected virtual void Plot()
        {
            Vector3 center = pod != null ? pod.home : at;
            float far = pod != null && pod.guards ? 16f : Mathf.Clamp(kind.length * 6f, 14f, 55f);
            routed = false;
            for (int i = 0; i < 5; i++)
            {
                Vector3 from = Gap(center) > leash ? Vector3.Lerp(at, center, 0.6f) : at;
                if (!SeaRoom.FindWater(from, far * 0.45f, far, animal.Column(), Deepest(), out Vector3 point)) continue;
                if (Vector3.Dot((point - at).normalized, animal.bearing) < -0.2f && i < 3) continue;
                route = point;
                route.y = Middle(point);
                routed = true;
                break;
            }
            if (!routed)
            {
                route = at + animal.bearing * 10f;
                route.y = Middle(route);
            }
            routeClock = Random.Range(14f, 26f);
        }

        protected virtual float Deepest() => kind.home == AnimalHome.Shallows ? 7f : 500f;

        protected float Gap(Vector3 point) => new Vector2(point.x - at.x, point.z - at.z).magnitude;

        protected virtual int blowsWanted => 1;

        protected virtual float blowGap => 4f;

        protected virtual bool Breathe(float dt)
        {
            if (breathEvery <= 0f || breath > 0f && breathStage == 0) return false;
            animal.crest = animal.self.height * 0.72f;
            Vector3 ahead = at + Onward() * Mathf.Max(4f, kind.length * 1.4f);
            ahead.y = animal.Surface(0.28f);
            Swim(ahead, kind.walk * 0.85f);
            if (breathStage == 0)
            {
                breathStage = 1;
                stageClock = 0f;
            }
            bool up = at.y + animal.self.height > SeaRoom.Top(at) + animal.self.height * 0.08f;
            if (!up && stageClock < 14f) return true;
            if (animal.phase.Value != SeaAnimal.blowing)
            {
                animal.Show(SeaAnimal.blowing);
                stageClock = 0f;
                return true;
            }
            if (stageClock < blowGap) return true;
            stageClock = 0f;
            animal.Show(SeaAnimal.swimming);
            if (breathStage++ < blowsWanted) return true;
            breathStage = 0;
            breath = breathEvery * Random.Range(0.8f, 1.25f);
            Breathed();
            return true;
        }

        protected virtual void Breathed() { }

        protected static Vector3 Flat(Vector3 value) => new Vector3(value.x, 0f, value.z);

        protected static bool isDark => Game.world != null && Game.world.isNight;
    }
}
