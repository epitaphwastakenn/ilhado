using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public class SeaBirds : MonoBehaviour
    {
        enum Mode
        {
            Soar,
            Follow,
            Land,
            Rest,
            Dive
        }

        sealed class Flier
        {
            public SeaBird look;
            public Mode mode;
            public Vector3 position;
            public Vector3 velocity;
            public Vector3 spot;
            public Vector3 center;
            public float ring;
            public float height;
            public float side;
            public float clock;
            public float phase;
            public bool water;
        }

        const int most = 7;
        const float far = 130f;

        readonly List<Flier> fliers = new List<Flier>();
        GameObject gull;
        GameObject albatross;
        bool loaded;
        float hatch = 2f;
        float boatCheck;
        float cryClock = 6f;
        Vehicle boat;

        public int count => fliers.Count;
        public int Resting()
        {
            int sum = 0;
            for (int i = 0; i < fliers.Count; i++) if (fliers[i].mode == Mode.Rest) sum++;
            return sum;
        }

        void Load()
        {
            loaded = true;
            gull = Resources.Load<GameObject>("Mar/Gaivota");
            albatross = Resources.Load<GameObject>("Mar/Albatroz");
        }

        void Update()
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null || !SeaRoom.isReady || Game.world == null || Game.world.map == null || Game.terrain.hasCeiling)
            {
                Clear();
                return;
            }
            Vector3 eye = player.transform.position;
            float shore = SeaMap.ShoreAt(eye);
            bool welcome = shore > -70f && !SeaMap.IsFresh(eye) && !Game.world.isNight && !(Weather.isRaining && Weather.intensity01 > 0.6f);
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            boatCheck -= dt;
            if (boatCheck <= 0f)
            {
                boatCheck = 1f;
                boat = SeaRoom.NearestBoat(eye, 90f, 1.2f);
            }
            if (!loaded) Load();
            hatch -= dt;
            if (welcome && gull != null && fliers.Count < most && hatch <= 0f) Hatch(eye);
            for (int i = fliers.Count - 1; i >= 0; i--)
            {
                Flier bird = fliers[i];
                if (bird.look == null || (bird.position - eye).sqrMagnitude > far * far || !welcome && bird.mode != Mode.Soar && Flee(bird, eye))
                {
                    if (bird.look != null) Destroy(bird.look.gameObject);
                    fliers.RemoveAt(i);
                    continue;
                }
                if (!welcome) bird.center += (bird.center - eye).normalized * (9f * dt);
                Think(bird, eye, dt);
                Move(bird, dt);
            }
            Cry(dt);
        }

        bool Flee(Flier bird, Vector3 eye)
        {
            bird.mode = Mode.Soar;
            bird.center = bird.position;
            return false;
        }

        void Clear()
        {
            for (int i = 0; i < fliers.Count; i++) if (fliers[i].look != null) Destroy(fliers[i].look.gameObject);
            fliers.Clear();
        }

        void Hatch(Vector3 eye)
        {
            hatch = Random.Range(1.5f, 6f);
            bool cold = Game.world.map.biome == Biome.Tundra;
            bool big = cold && albatross != null && fliers.FindAll(bird => bird.look.glides).Count < 2;
            if (!SeaRoom.FindWater(eye, 20f, 70f, 1f, 900f, out Vector3 center)) return;
            Vector3 away = center - eye;
            away.y = 0f;
            away = away.sqrMagnitude > 1f ? away.normalized : Vector3.forward;
            var bird = new Flier { ring = big ? Random.Range(22f, 36f) : Random.Range(8f, 18f), height = big ? Random.Range(5f, 14f) : Random.Range(8f, 20f), side = Random.value < 0.5f ? -1f : 1f, clock = Random.Range(8f, 30f), phase = Random.value * 10f, center = center };
            bird.position = eye + away * 112f + Vector3.up * 26f;
            bird.velocity = -away * 9f;
            bird.look = Instantiate(big ? albatross : gull, bird.position, Quaternion.LookRotation(-away), transform).GetComponent<SeaBird>();
            fliers.Add(bird);
        }

        void Think(Flier bird, Vector3 eye, float dt)
        {
            bird.clock -= dt;
            bool chases = boat != null && SeaRoom.IsAfloat(boat) && (boat.transform.position - bird.position).sqrMagnitude < 8100f;
            switch (bird.mode)
            {
                case Mode.Soar:
                    if (chases && !bird.look.glides) Begin(bird, Mode.Follow, Random.Range(20f, 45f));
                    else if (bird.clock <= 0f) Choose(bird, eye);
                    return;
                case Mode.Follow:
                    if (!chases || bird.clock <= 0f) Begin(bird, Mode.Soar, Random.Range(10f, 25f));
                    return;
                case Mode.Land:
                    if (bird.clock <= 0f || Scared(bird.spot)) Begin(bird, Mode.Soar, Random.Range(10f, 20f));
                    else if ((bird.spot - bird.position).sqrMagnitude < 0.09f)
                    {
                        Begin(bird, Mode.Rest, Random.Range(20f, 60f));
                        bird.position = bird.spot;
                    }
                    return;
                case Mode.Rest:
                    if (bird.clock > 0f && !Scared(bird.position)) return;
                    Begin(bird, Mode.Soar, Random.Range(12f, 30f));
                    bird.velocity = bird.look.transform.forward * 3f + Vector3.up * 3.5f;
                    return;
                case Mode.Dive:
                    if (bird.position.y > SeaRoom.Top(bird.position) + 0.25f && bird.clock > 0f) return;
                    WaterFx.Splash(bird.position, 0.35f);
                    Begin(bird, Mode.Soar, Random.Range(12f, 26f));
                    bird.velocity = new Vector3(bird.velocity.x * 0.5f, 4f, bird.velocity.z * 0.5f);
                    return;
            }
        }

        static void Begin(Flier bird, Mode mode, float seconds)
        {
            if (mode == Mode.Soar) bird.center = new Vector3(bird.position.x, 0f, bird.position.z) + Random.onUnitSphere * 8f;
            bird.mode = mode;
            bird.clock = seconds;
        }

        static bool Scared(Vector3 spot)
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                if (Game.players[i] != null && (Game.players[i].transform.position - spot).sqrMagnitude < 36f) return true;
            }
            return false;
        }

        void Choose(Flier bird, Vector3 eye)
        {
            float luck = Random.value;
            if (bird.look.glides || luck < 0.3f)
            {
                if (SeaRoom.FindWater(eye, 12f, 60f, 1f, 900f, out Vector3 center)) bird.center = center;
                bird.clock = Random.Range(12f, 30f);
                return;
            }
            if (luck < 0.5f && SeaRoom.Depth(bird.position) > 1.2f)
            {
                Begin(bird, Mode.Dive, 5f);
                return;
            }
            if (!Roost(bird, eye))
            {
                bird.clock = 6f;
                return;
            }
            Begin(bird, Mode.Land, 18f);
        }

        bool Roost(Flier bird, Vector3 eye)
        {
            bird.water = false;
            IReadOnlyList<SeaBerth> berths = SeaMap.berths;
            for (int i = 0; i < 4 && berths.Count > 0; i++)
            {
                SeaBerth berth = berths[Random.Range(0, berths.Count)];
                if ((berth.position - eye).sqrMagnitude > 7000f) continue;
                Vector3 from = Vector3.Lerp(berth.position, berth.ashore, Random.value) + new Vector3(Random.Range(-3f, 3f), 0f, Random.Range(-3f, 3f));
                from.y = SeaMap.level + 7f;
                if (!Physics.Raycast(from, Vector3.down, out RaycastHit hit, 7f, Layers.groundMask, QueryTriggerInteraction.Ignore) || hit.normal.y < 0.85f || hit.point.y < SeaMap.level + 0.35f || Taken(hit.point) || Scared(hit.point)) continue;
                bird.spot = hit.point + Vector3.up * (0.138f * bird.look.transform.localScale.y);
                return true;
            }
            if (!SeaRoom.FindWater(eye, 12f, 45f, 1.5f, 900f, out Vector3 calm)) return false;
            bird.water = true;
            bird.spot = calm;
            bird.spot.y = SeaRoom.Top(calm) + 0.03f;
            return !Scared(bird.spot);
        }

        bool Taken(Vector3 point)
        {
            for (int i = 0; i < fliers.Count; i++)
            {
                if (fliers[i].mode >= Mode.Land && (fliers[i].spot - point).sqrMagnitude < 0.6f) return true;
            }
            return false;
        }

        void Move(Flier bird, float dt)
        {
            SeaBird look = bird.look;
            look.floating = bird.water;
            look.resting = bird.mode == Mode.Rest;
            if (bird.mode == Mode.Rest)
            {
                bird.velocity = Vector3.zero;
                if (bird.water)
                {
                    float top = SeaRoom.Top(bird.position);
                    bird.position.y = Mathf.Lerp(bird.position.y, top + 0.03f, 1f - Mathf.Exp(-8f * dt));
                }
                float glance = Mathf.Sin(Time.time * 0.3f + bird.phase) * 12f * dt;
                look.transform.rotation = Quaternion.Euler(0f, look.transform.eulerAngles.y + glance, 0f);
                look.velocity = Vector3.zero;
                look.transform.position = bird.position;
                look.Tick(dt);
                return;
            }
            Vector3 wish = Wish(bird, out float speed, out float agility);
            Vector3 before = bird.velocity;
            bird.velocity = Vector3.RotateTowards(bird.velocity.sqrMagnitude > 0.01f ? bird.velocity : look.transform.forward, wish, agility * dt, 0f).normalized * Mathf.MoveTowards(before.magnitude, speed, 7f * dt);
            bird.position += bird.velocity * dt;
            float floor = Mathf.Max(SeaRoom.Top(bird.position), SeaRoom.Floor(bird.position.x, bird.position.z));
            if (bird.mode == Mode.Soar || bird.mode == Mode.Follow) bird.position.y = Mathf.Max(bird.position.y, floor + (look.glides ? 0.7f : 1.6f));
            look.effort = bird.mode == Mode.Land ? 1f : bird.mode == Mode.Dive ? 0f : Mathf.Clamp01((speed - 7f) * 0.15f + Mathf.Max(0f, Mathf.Sin(Time.time * 0.55f + bird.phase) - 0.35f));
            look.velocity = bird.velocity;
            Vector3 flat = new Vector3(bird.velocity.x, 0f, bird.velocity.z);
            if (flat.sqrMagnitude > 0.05f) look.transform.rotation = Quaternion.LookRotation(flat);
            look.transform.position = bird.position;
            look.Tick(dt);
        }

        Vector3 Wish(Flier bird, out float speed, out float agility)
        {
            agility = bird.look.glides ? 0.8f : 1.7f;
            speed = bird.look.glides ? 11f : 7.5f;
            switch (bird.mode)
            {
                case Mode.Land:
                {
                    Vector3 to = bird.spot - bird.position;
                    float gap = new Vector2(to.x, to.z).magnitude;
                    Vector3 point = bird.spot + Vector3.up * Mathf.Clamp(gap * 0.35f - 0.4f, 0f, 8f);
                    speed = Mathf.Clamp(to.magnitude * 0.9f, 0.7f, 8f);
                    agility = Mathf.Lerp(9f, 1.8f, Mathf.Clamp01(gap / 8f));
                    return point - bird.position;
                }
                case Mode.Dive:
                    speed = 13f;
                    agility = 2.6f;
                    return new Vector3(bird.velocity.x, 0f, bird.velocity.z).normalized * 0.5f + Vector3.down;
            }
            Vector3 center = bird.center;
            float ring = bird.ring;
            float height = bird.height;
            if (bird.mode == Mode.Follow && boat != null)
            {
                Vector3 course = boat.velocity;
                course.y = 0f;
                center = boat.transform.position + course * 0.6f;
                ring = 4f + bird.phase * 0.6f;
                height = 4.5f + bird.phase * 0.45f;
                speed = Mathf.Max(7f, course.magnitude * 1.25f + 2f);
                agility = 2.4f;
            }
            Vector3 flat = new Vector3(bird.position.x - center.x, 0f, bird.position.z - center.z);
            Vector3 way = flat.sqrMagnitude > 0.1f ? flat.normalized : Vector3.forward;
            Vector3 target = center + Quaternion.Euler(0f, bird.side * 50f, 0f) * way * ring;
            float bottom = Mathf.Max(SeaRoom.Level(target.x, target.z), SeaRoom.Floor(target.x, target.z));
            target.y = bottom + height + Mathf.Sin(Time.time * 0.35f + bird.phase) * (bird.look.glides ? height * 0.8f : 2f);
            return target - bird.position;
        }

        void Cry(float dt)
        {
            cryClock -= dt;
            if (cryClock > 0f || fliers.Count == 0) return;
            cryClock = Random.Range(boat != null ? 4f : 9f, boat != null ? 10f : 26f);
            Flier bird = fliers[Random.Range(0, fliers.Count)];
            if (!bird.look.glides) Sfx.PlayAt(SfxId.SeagullCry, bird.position, 0.5f, Random.Range(0.92f, 1.1f), 70f);
        }
    }
}
