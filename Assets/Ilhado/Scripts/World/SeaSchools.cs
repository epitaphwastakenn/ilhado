using UnityEngine;

namespace Ilhado
{
    public partial class SeaLife
    {
        const float schoolCell = 17f;
        const int schoolRing = 2;
        const int maxSchools = (schoolRing * 2 + 1) * (schoolRing * 2 + 1);
        const float openShare = 0.5f;
        const float reefSchools = 0.96f;
        const float schoolReach = 40f;
        const float scareReach = 5.5f;

        struct School
        {
            public long key;
            public int kind;
            public int count;
            public uint seed;
            public Vector3 home;
            public float loop;
            public float turn;
            public float size;
            public float fear;
            public Vector3 shove;
            public Vector3 shoveSpeed;
        }

        readonly School[] schools = new School[maxSchools];
        readonly School[] kept = new School[maxSchools];
        int schoolCount;
        int schoolX = int.MinValue;
        int schoolZ;
        float swimClock;
        Vector3 watcher;
        Matrix4x4[][] shoals = new Matrix4x4[0][];
        RenderParams[] shoalLooks = new RenderParams[0];
        int[] shoalCounts = new int[0];
        readonly Vector4[] threats = new Vector4[16];
        int threatCount;

        void RestartSchools()
        {
            schoolCount = 0;
            schoolX = int.MinValue;
            shoals = new Matrix4x4[active.fish.Length][];
            shoalCounts = new int[active.fish.Length];
            shoalLooks = new RenderParams[active.fish.Length];
            for (int i = 0; i < shoals.Length; i++)
            {
                shoals[i] = new Matrix4x4[batch];
                shoalLooks[i] = Style(active.fish[i].material);
            }
        }

        void Swim(Vector3 eye, float dt)
        {
            if (active.fish.Length == 0) return;
            swimClock += dt;
            watcher = eye;
            int x = Mathf.FloorToInt(eye.x / schoolCell);
            int z = Mathf.FloorToInt(eye.z / schoolCell);
            if (x != schoolX || z != schoolZ) Recruit(x, z);
            for (int i = 0; i < shoalCounts.Length; i++) shoalCounts[i] = 0;
            FindThreats();
            for (int i = 0; i < schoolCount; i++) Move(ref schools[i], dt);
            int total = 0;
            for (int i = 0; i < shoalCounts.Length; i++)
            {
                DrawAll(in shoalLooks[i], active.fish[i].mesh, shoals[i], shoalCounts[i]);
                total += shoalCounts[i];
            }
            fishCount = total;
        }

        void FindThreats()
        {
            threatCount = 0;
            for (int i = 0; i < SeaAnimal.all.Count && threatCount < threats.Length; i++)
            {
                SeaAnimal animal = SeaAnimal.all[i];
                if (animal.threat <= 0f || (animal.position - watcher).sqrMagnitude > schoolReach * schoolReach * 1.5f) continue;
                Vector3 spot = animal.middle;
                threats[threatCount++] = new Vector4(spot.x, spot.y, spot.z, animal.threat);
            }
            for (int i = 0; i < Vehicle.all.Count && threatCount < threats.Length; i++)
            {
                Vehicle boat = Vehicle.all[i];
                if (boat == null || boat.velocity.sqrMagnitude < 2f || (boat.transform.position - watcher).sqrMagnitude > schoolReach * schoolReach * 1.5f || !SeaRoom.IsAfloat(boat)) continue;
                Vector3 spot = boat.transform.position;
                threats[threatCount++] = new Vector4(spot.x, spot.y, spot.z, 8f);
            }
        }

        void Recruit(int x, int z)
        {
            schoolX = x;
            schoolZ = z;
            int before = schoolCount;
            for (int i = 0; i < before; i++) kept[i] = schools[i];
            schoolCount = 0;
            for (int dz = -schoolRing; dz <= schoolRing; dz++)
            {
                for (int dx = -schoolRing; dx <= schoolRing; dx++)
                {
                    long key = Key(x + dx, z + dz);
                    int known = -1;
                    for (int i = 0; i < before && known < 0; i++)
                    {
                        if (kept[i].key == key) known = i;
                    }
                    if (known >= 0) schools[schoolCount++] = kept[known];
                    else if (Hatch(x + dx, z + dz, key, out School school)) schools[schoolCount++] = school;
                }
            }
        }

        bool Hatch(int x, int z, long key, out School school)
        {
            school = default;
            float px = (x + 0.2f + Unit(x, z, 102) * 0.6f) * schoolCell;
            float pz = (z + 0.2f + Unit(x, z, 103) * 0.6f) * schoolCell;
            if (Unit(x, z, 101) > (Noise(px * 0.075f, pz * 0.075f, 31) > reefShare - 0.05f ? reefSchools : openShare)) return false;
            TerrainGenerator terrain = Game.terrain;
            float ground = terrain.GetHeight(px, pz);
            float depth = terrain.seaLevel - ground;
            bool fresh = WaterSystem.FreshAt(WaterSurface.map.Sample(px, pz).open) > 0.5f;
            float total = 0f;
            for (int i = 0; i < active.fish.Length; i++)
            {
                if (Lives(active.fish[i], depth, fresh)) total += active.fish[i].share;
            }
            if (total <= 0f) return false;
            float pick = Unit(x, z, 104) * total;
            int kind = -1;
            for (int i = 0; i < active.fish.Length && kind < 0; i++)
            {
                if (!Lives(active.fish[i], depth, fresh)) continue;
                pick -= active.fish[i].share;
                if (pick <= 0f) kind = i;
            }
            if (kind < 0) return false;
            SeaFishKind fish = active.fish[kind];
            school.key = key;
            school.kind = kind;
            school.count = Mathf.RoundToInt(Mathf.Lerp(fish.count.x, fish.count.y, Unit(x, z, 105)));
            school.seed = Mix(x, z, 106);
            float low = Mathf.Min(ground + 0.7f + fish.spread * 0.4f, terrain.seaLevel - 0.7f);
            school.home = new Vector3(px, Mathf.Lerp(low, terrain.seaLevel - 0.8f, Unit(x, z, 107) * 0.6f), pz);
            school.loop = Mathf.Lerp(3.2f, 6.5f, Unit(x, z, 108));
            school.turn = (Unit(x, z, 109) < 0.5f ? -1f : 1f) * fish.speed / school.loop;
            school.size = Mathf.Lerp(fish.size.x, fish.size.y, Unit(x, z, 110));
            return true;
        }

        static bool Lives(SeaFishKind fish, float depth, bool fresh) => fish.fresh == fresh && depth >= fish.depth.x && depth <= fish.depth.y;

        void Move(ref School school, float dt)
        {
            SeaFishKind fish = active.fish[school.kind];
            Vector3 center = Track(school, swimClock, out Vector3 course) + school.shove;
            if ((center - watcher).sqrMagnitude > schoolReach * schoolReach) return;
            Vector3 away = Vector3.zero;
            float nearest = scareReach;
            foreach (PlayerAgent player in Game.players)
            {
                if (player == null || !player.isAlive) continue;
                Vector3 gap = center - player.eyePosition;
                float distance = gap.magnitude;
                if (distance >= nearest || distance < 0.01f) continue;
                nearest = distance;
                away = gap / distance;
            }
            for (int i = 0; i < threatCount; i++)
            {
                Vector3 gap = center - new Vector3(threats[i].x, threats[i].y, threats[i].z);
                float distance = gap.magnitude * scareReach / threats[i].w;
                if (distance >= nearest || distance < 0.01f) continue;
                nearest = distance;
                away = gap.normalized;
            }
            float wanted = Mathf.Clamp01((scareReach - nearest) / (scareReach * 0.6f));
            school.fear = Mathf.MoveTowards(school.fear, wanted, dt * (wanted > school.fear ? 5f : 0.4f));
            Vector3 target = wanted > 0f ? school.shove + new Vector3(away.x, away.y * 0.35f, away.z) * (3.2f * wanted) : Vector3.zero;
            target = Vector3.ClampMagnitude(target, 9f);
            school.shove = Vector3.SmoothDamp(school.shove, target, ref school.shoveSpeed, wanted > 0f ? 0.32f : 2.6f, 7f, Mathf.Max(dt, 0.0001f));
            Matrix4x4[] poses = shoals[school.kind];
            TerrainGenerator terrain = Game.terrain;
            float spread = fish.spread * (1f + school.fear * 0.75f);
            for (int i = 0; i < school.count; i++)
            {
                int slot = shoalCounts[school.kind];
                if (slot >= poses.Length) return;
                float a = Fraction(school.seed, i, 0);
                float b = Fraction(school.seed, i, 1);
                float c = Fraction(school.seed, i, 2);
                float angle = a * Mathf.PI * 2f;
                float reach = spread * Mathf.Sqrt(0.12f + 0.88f * b);
                float drift = swimClock * (0.35f + 0.3f * c) + a * 6.28f;
                var offset = new Vector3(Mathf.Cos(angle) * reach + Mathf.Sin(drift) * 0.16f, (c - 0.5f) * spread * 0.95f + Mathf.Sin(drift * 1.3f) * 0.1f, Mathf.Sin(angle) * reach * 1.35f + Mathf.Cos(drift * 0.9f) * 0.16f);
                float lag = offset.z / Mathf.Max(0.3f, fish.speed);
                Vector3 position = Track(school, swimClock + lag, out course) + school.shove;
                var side = new Vector3(course.z, 0f, -course.x);
                position += side * offset.x;
                position.y += offset.y;
                float floor = terrain.GetHeight(position.x, position.z) + 0.25f;
                float top = terrain.seaLevel - 0.45f;
                if (floor > top - 0.1f) continue;
                position.y = Mathf.Clamp(position.y, floor, top);
                Vector3 heading = course * fish.speed + school.shoveSpeed * 0.9f + side * (Mathf.Cos(drift) * 0.14f);
                heading.y = Mathf.Clamp(heading.y + Mathf.Cos(drift * 1.3f) * 0.06f, -0.6f, 0.6f);
                float size = school.size * (0.82f + 0.36f * b);
                poses[slot] = Matrix4x4.TRS(position, Quaternion.LookRotation(heading.sqrMagnitude > 0.0001f ? heading : Vector3.forward), new Vector3(size, size, size));
                shoalCounts[school.kind] = slot + 1;
            }
        }

        static Vector3 Track(in School school, float time, out Vector3 course)
        {
            float phase = time * school.turn + (school.seed & 1023) * 0.00614f;
            float sin = Mathf.Sin(phase);
            float cos = Mathf.Cos(phase);
            float wave = Mathf.Sin(phase * 2f);
            course = new Vector3(-sin, 0f, cos * 0.78f) * Mathf.Sign(school.turn);
            course.Normalize();
            return school.home + new Vector3(cos * school.loop, wave * 0.28f, sin * school.loop * 0.78f);
        }

        static float Fraction(uint seed, int index, uint salt) => (Mix(index, (int)(seed & 0xffff), seed + salt) & 0xffff) / 65536f;
    }
}
