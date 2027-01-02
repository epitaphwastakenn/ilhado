using System.Collections;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot89MATA
    {
        static readonly string[] everyone = { "onca", "capivara", "macaco", "tatu", "jacare", "tucano", "javali", "caranguejo", "tamandua", "lobo_guara" };

        public static void Register() => AutoPilot.RegisterMode("mataProva", (pilot, player, t) => { if (t > 1f && pilot.Once("mataProva")) pilot.StartCoroutine(Prove(pilot, player)); });

        static void Clear()
        {
            for (int i = AnimalSystem.all.Count - 1; i >= 0; i--) if (AnimalSystem.all[i] != null && AnimalSystem.all[i].IsSpawned) AnimalSystem.all[i].NetworkObject.Despawn(true);
        }

        static void Shoot(AutoPilot pilot, string name, AnimalBehaviour animal, float away, float yaw, float lift = 0.25f, float view = 45f)
        {
            Vector3 middle = animal.transform.position + Vector3.up * (animal.kind.height * 0.5f);
            Vector3 eye = middle + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, lift, -1f) * away;
            eye.y = Mathf.Max(eye.y, Game.terrain.GetHeight(eye.x, eye.z) + 0.35f);
            pilot.DroneShot(name, eye, middle, view, 600f);
        }

        static bool TryWater(float depth, out Vector3 spot)
        {
            var random = new System.Random(5);
            TerrainGenerator terrain = Game.terrain;
            for (int i = 0; i < 30000; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float away = Mathf.Sqrt((float)random.NextDouble()) * terrain.islandRadius * 0.8f;
                spot = new Vector3(Mathf.Cos(angle) * away, 0f, Mathf.Sin(angle) * away);
                float water = terrain.WaterLevelAt(spot.x, spot.z);
                if (water - terrain.GetHeight(spot.x, spot.z) < depth || Game.pois.IsInsidePoi(spot, 10f)) continue;
                spot.y = water - 0.3f;
                return true;
            }
            spot = Vector3.zero;
            return false;
        }

        static IEnumerator Move(PlayerAgent player, Vector3 spot, Vector3 look)
        {
            player.ServerTeleport(spot + Vector3.up * 0.1f, Mathf.Atan2(look.x - spot.x, look.z - spot.z) * Mathf.Rad2Deg);
            yield return new WaitForSeconds(0.2f);
        }

        static IEnumerator Prove(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            AutoPilot6BICHOS.Quiet();
            AutoPilot6BICHOS.SetClock(false, 0.3f);
            AnimalSystem.directing = false;
            bool brief = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-mataCurta") >= 0;
            GameSettings.thirdPerson = true;
            Vector3 flat = AutoPilot6BICHOS.FlatSpot(16f);
            yield return Move(player, AutoPilot6BICHOS.Ground(flat + new Vector3(0f, 0f, -2f)), flat);
            yield return new WaitForSeconds(4f);
            foreach (string id in everyone)
            {
                Clear();
                Vector3 beside = AutoPilot6BICHOS.Ground(flat + new Vector3(1.3f, 0f, -2f));
                AnimalBehaviour animal = AnimalSystem.ServerSpawn(id, beside, 0f);
                if (animal == null)
                {
                    pilot.Note("FALHA nao nasceu " + id);
                    continue;
                }
                animal.kept = true;
                float until = Time.time + 1.6f;
                while (Time.time < until)
                {
                    animal.ServerStay(AnimalState.Graze, 5f);
                    animal.transform.position = beside;
                    yield return null;
                }
                Vector3 middle = (player.transform.position + beside) * 0.5f + Vector3.up * 0.8f;
                pilot.DroneShot(id + "_1lado", middle + new Vector3(-0.6f, 0.25f, 3.9f), middle, 40f, 400f);
                yield return new WaitForSeconds(0.2f);
                if (brief) continue;
                Vector3 far = middle + new Vector3(3f, 0.7f, 15f);
                pilot.DroneShot(id + "_2longe", AutoPilot6BICHOS.Ground(far) + Vector3.up * 1.65f, middle, 30f, 400f);
                yield return new WaitForSeconds(0.2f);
            }
            foreach (string id in new[] { "jacare", "capivara" })
            {
                Clear();
                if (!TryWater(1.4f, out Vector3 water))
                {
                    pilot.Note("FALHA sem agua");
                    break;
                }
                yield return Move(player, AutoPilot6BICHOS.Ground(water + new Vector3(26f, 0f, 0f)), water);
                yield return new WaitForSeconds(4f);
                AnimalBehaviour swimmer = AnimalSystem.ServerSpawn(id, water, 20f);
                swimmer.kept = true;
                yield return new WaitForSeconds(3f);
                swimmer.ServerStay(AnimalState.Idle, 8f);
                yield return new WaitForSeconds(2.5f);
                Shoot(pilot, id + "_3agua", swimmer, 3.4f, 60f);
                pilot.Note($"{id} na agua: origem {Game.terrain.WaterLevelAt(swimmer.transform.position.x, swimmer.transform.position.z) - swimmer.transform.position.y:0.000} m abaixo, clipe {swimmer.GetComponent<BeastBody>().action}");
                yield return new WaitForSeconds(0.3f);
                swimmer.ServerScare(swimmer.transform.position + Vector3.left * 3f, 5f);
                yield return new WaitForSeconds(1.6f);
                Shoot(pilot, id + "_4nada", swimmer, 3.8f, 100f);
                pilot.Note($"{id} nadando: {swimmer.enemyBody.velocity.magnitude:0.0} m/s, clipe {swimmer.GetComponent<BeastBody>().action}");
                yield return new WaitForSeconds(0.3f);
            }
            foreach (string id in new[] { "macaco", "tucano" })
            {
                Clear();
                var random = new System.Random(4);
                Vector3 wood = flat;
                for (int i = 0; i < 9000; i++)
                {
                    float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                    float away = Mathf.Sqrt((float)random.NextDouble()) * Game.terrain.islandRadius * 0.85f;
                    wood = AutoPilot6BICHOS.Ground(new Vector3(Mathf.Cos(angle) * away, 0f, Mathf.Sin(angle) * away));
                    if (Game.terrain.ForestAt(wood.x, wood.z) > 0.45f && AnimalSystem.HomeAt(wood.x, wood.z, AnimalHome.Forest) && !Game.pois.IsInsidePoi(wood, 15f)) break;
                }
                yield return Move(player, AutoPilot6BICHOS.Ground(wood + new Vector3(0f, 0f, -34f)), wood);
                yield return new WaitForSeconds(5f);
                AnimalHerd herd = AnimalSystem.ServerSpawnHerd(id, wood, 4);
                int leaps = 0, aloft = 0, shot = 0;
                float stop = Time.time + 45f;
                while (Time.time < stop)
                {
                    foreach (AnimalBehaviour member in herd.members.ToArray())
                    {
                        if (member == null) continue;
                        bool sits = member.state == AnimalState.Perch, flies = member.state == AnimalState.Fly;
                        if (sits) aloft++;
                        if (flies) leaps++;
                        if (flies && shot < 4 && leaps % 9 == 4 || sits && shot >= 4 && shot < 6)
                        {
                            Shoot(pilot, id + "_5mata" + shot++, member, sits ? 4.5f : 3.6f, 40f + shot * 70f, sits ? 0.45f : 0.1f);
                            yield return new WaitForSeconds(1.2f);
                        }
                    }
                    if (Time.time > stop - 20f && leaps == 0 && herd.leader != null) herd.leader.ServerScare(herd.leader.transform.position + Vector3.left * 2f, 3f);
                    yield return null;
                }
                pilot.Note($"{id} na mata: quadros sentado {aloft}, no ar {leaps}, estados {string.Join(",", herd.members.Select(m => m.state + "@" + (m.transform.position.y - Game.terrain.GetHeight(m.transform.position.x, m.transform.position.z)).ToString("0.0")))}");
            }
            Clear();
            yield return Move(player, AutoPilot6BICHOS.Ground(flat + new Vector3(0f, 0f, -9f)), flat);
            yield return new WaitForSeconds(3f);
            AnimalBehaviour tatu = AnimalSystem.ServerSpawn("tatu", flat, 90f);
            tatu.kept = true;
            yield return new WaitForSeconds(1f);
            yield return Move(player, AutoPilot6BICHOS.Ground(flat + new Vector3(0f, 0f, -2f)), flat);
            for (int i = 0; i < 4; i++)
            {
                yield return new WaitForSeconds(i == 0 ? 0.35f : 0.8f);
                Shoot(pilot, "tatu_6bola" + i, tatu, 1.7f, 30f);
                pilot.Note($"tatu {tatu.state} clipe {tatu.GetComponent<BeastBody>().action}");
            }
            Clear();
            AutoPilot6BICHOS.SetClock(true, 0.12f);
            yield return new WaitForSeconds(2f);
            foreach (string id in new[] { "onca", "lobo_guara" })
            {
                AnimalBehaviour hunter = AnimalSystem.ServerSpawn(id, AutoPilot6BICHOS.Ground(flat + new Vector3(2f, 0f, 20f)), 180f);
                for (int i = 0; i < 4; i++)
                {
                    yield return new WaitForSeconds(2.2f);
                    if (hunter == null) break;
                    Shoot(pilot, id + "_7noite" + i, hunter, hunter.kind.length * 1.9f, 150f + i * 25f);
                    pilot.Note($"{id} noite {hunter.state} clipe {hunter.GetComponent<BeastBody>().action}");
                }
                Clear();
            }
            pilot.Leave();
        }
    }
}
