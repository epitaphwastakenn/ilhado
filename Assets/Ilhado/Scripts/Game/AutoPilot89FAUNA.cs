using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot89FAUNA
    {
        static readonly string[] shyOf = { "capivara", "rena", "feneco", "besouro_geodo" };
        static readonly string[][] guardsOf = { new[] { "javali", "galo" }, new[] { "urso_pardo" }, new[] { "orix", "cascavel" }, new string[0] };
        static readonly string[][] huntsOf = { new[] { "onca", "capivara" }, new[] { "urso_polar", "pinguim" }, new[] { "hiena", "orix" }, null };
        static readonly string[] flyers = { "tucano", "coruja_neve", "abutre", null };

        static int failures;
        static float worstFrame;
        static bool watching;

        public static void Register()
        {
            AnimalMolds.Boot();
            AutoPilot.RegisterMode("faunaProva", (pilot, player, t) => Begin(pilot, t, () => Prove(pilot, player)));
            AutoPilot.RegisterMode("faunaPovo", (pilot, player, t) => Begin(pilot, t, () => People(pilot, player)));
            AutoPilot.RegisterMode("faunaFotos", (pilot, player, t) => Begin(pilot, t, () => Photos(pilot, player)));
            AutoPilot.RegisterMode("faunaCena", (pilot, player, t) => Begin(pilot, t, () => Scenes(pilot, player)));
            AutoPilot.RegisterMode("faunaAtos", (pilot, player, t) => Begin(pilot, t, () => Acts(pilot, player)));
            AutoPilot.RegisterMode("faunaCaca", (pilot, player, t) => Begin(pilot, t, () => Chases(pilot, player)));
            AutoPilot.RegisterMode("faunaRede", (pilot, player, t) => Begin(pilot, t, () => Share(pilot, player)));
            AutoPilot.ShareMode("faunaRede");
        }

        static void Begin(AutoPilot pilot, float t, System.Func<IEnumerator> routine)
        {
            if (watching) worstFrame = Mathf.Max(worstFrame, Time.unscaledDeltaTime);
            if (t > 1f && pilot.Once("faunaStart")) pilot.StartCoroutine(routine());
        }

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (!ok) failures++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static IEnumerator Until(System.Func<bool> done, float seconds)
        {
            float limit = Time.time + seconds;
            while (!done() && Time.time < limit) yield return null;
        }

        static Vector3 At(Vector3 flat, float x, float z) => AutoPilot6BICHOS.Ground(flat + new Vector3(x, 0f, z));

        static void Clear()
        {
            for (int i = AnimalSystem.all.Count - 1; i >= 0; i--) if (AnimalSystem.all[i] != null && AnimalSystem.all[i].IsSpawned) AnimalSystem.all[i].NetworkObject.Despawn(true);
        }

        static void Start(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            failures = 0;
            player.vitals.godMode = true;
            AutoPilot6BICHOS.Quiet();
            AutoPilot6BICHOS.SetClock(false, 0.3f);
        }

        static IEnumerator Move(PlayerAgent player, Vector3 spot, Vector3 look)
        {
            player.ServerTeleport(spot + Vector3.up * 0.1f, Mathf.Atan2(look.x - spot.x, look.z - spot.z) * Mathf.Rad2Deg);
            yield return new WaitForSeconds(0.15f);
        }

        static IEnumerator Prove(AutoPilot pilot, PlayerAgent player)
        {
            Start(pilot, player);
            AnimalSystem.directing = false;
            int map = Mathf.Clamp(pilot.mapNumber, 0, 3);
            Vector3 flat = AutoPilot6BICHOS.FlatSpot(16f);
            yield return Move(player, At(flat, 0f, -30f), flat);
            yield return new WaitForSeconds(4f);
            yield return Calm(pilot, player, flat, map);
            yield return Fear(pilot, player, flat, map);
            foreach (string id in guardsOf[map]) yield return Guard(pilot, player, flat, id);
            if (huntsOf[map] != null) yield return Hunt(pilot, player, flat, huntsOf[map][0], huntsOf[map][1]);
            if (map < 3) yield return Ambush(pilot, player, flat, huntsOf[map][0]);
            if (flyers[map] != null) yield return Fly(pilot, player, flat, flyers[map]);
            if (map == 0) yield return Special(pilot, player, flat);
            if (map == 2) yield return Sentinel(pilot, player, flat);
            yield return Car(pilot, player, flat, map);
            yield return RealCar(pilot, player, flat, map);
            yield return Loot(pilot, player, flat, map);
            Clear();
            pilot.Note($"resultado faunaProva mapa {map}: {failures} falhas");
            pilot.Leave();
        }

        static IEnumerator Chases(AutoPilot pilot, PlayerAgent player)
        {
            Start(pilot, player);
            AnimalSystem.directing = false;
            int map = Mathf.Clamp(pilot.mapNumber, 0, 2);
            Vector3 flat = AutoPilot6BICHOS.FlatSpot(16f);
            yield return Move(player, At(flat, 0f, -30f), flat);
            yield return new WaitForSeconds(4f);
            for (int i = 0; i < 3; i++) yield return Ambush(pilot, player, flat, huntsOf[map][0]);
            if (map == 0) yield return Special(pilot, player, flat);
            Clear();
            pilot.Note($"resultado faunaCaca mapa {map}: {failures} falhas");
            pilot.Leave();
        }

        static IEnumerator Calm(AutoPilot pilot, PlayerAgent player, Vector3 flat, int map)
        {
            Clear();
            int enemies = Game.enemies.aliveCount;
            AnimalHerd herd = AnimalSystem.ServerSpawnHerd(shyOf[map], At(flat, 0f, 14f), 4);
            yield return Move(player, At(flat, 0f, -44f), flat);
            var seen = new HashSet<AnimalState>();
            float walked = 0f;
            Vector3 before = herd.leader != null ? herd.leader.transform.position : flat;
            float end = Time.time + 45f;
            while (Time.time < end)
            {
                foreach (AnimalBehaviour animal in herd.members) seen.Add(animal.state);
                if (herd.leader != null)
                {
                    walked += Vector3.Distance(before, herd.leader.transform.position);
                    before = herd.leader.transform.position;
                }
                yield return null;
            }
            Check(pilot, herd.members.Count == 4 && seen.Count >= 3, $"bando de {shyOf[map]} vivendo: {herd.members.Count} bichos, estados {string.Join(", ", seen)}, lider andou {walked:0.0} m");
            float wide = herd.members.Count > 1 ? herd.members.Max(a => herd.members.Max(b => AutoPilot6BICHOS.FlatGap(a.transform.position, b.transform.position))) : 99f;
            if (wide >= 30f) foreach (AnimalBehaviour animal in herd.members) pilot.Note("   " + animal.Describe());
            Check(pilot, wide < 30f, $"bando junto: {wide:0.0} m de ponta a ponta");
            Check(pilot, Game.enemies.active.All(enemy => enemy == null || !enemy.isAnimal) && Game.enemies.aliveCount <= Game.enemies.active.Count && (Game.enemies.FindNearest(before, 30f, null)?.isAnimal ?? false) == false, $"bicho fora da conta de inimigos ({enemies} inimigos antes, {Game.enemies.aliveCount} depois, {AnimalSystem.Count()} bichos)");
        }

        static IEnumerator Fear(AutoPilot pilot, PlayerAgent player, Vector3 flat, int map)
        {
            Clear();
            string id = map == 0 ? "ovelha" : shyOf[map];
            yield return Move(player, At(flat, 0f, -44f), flat);
            AnimalHerd herd = AnimalSystem.ServerSpawnHerd(id, flat, 4);
            yield return new WaitForSeconds(3f);
            Vector3 middle = Middle(herd);
            EnemyManagerShot(player, middle + new Vector3(0f, 1f, -18f));
            float fled = 0f;
            yield return Until(() => (fled = Mathf.Max(fled, herd.members.Count(a => a.state == AnimalState.Flee))) >= 3, 3f);
            yield return new WaitForSeconds(4f);
            float gone = AutoPilot6BICHOS.FlatGap(Middle(herd), middle);
            float away = AutoPilot6BICHOS.FlatGap(Middle(herd), middle + new Vector3(0f, 0f, -18f));
            float needed = herd.members.Count > 0 && herd.members[0].kind.run < 3f ? 2f : 8f;
            Check(pilot, fled >= 3 && away > 18f && gone > needed, $"tiro espanta {id}: {fled} de 4 fugiram, {gone:0.0} m dali, agora a {away:0.0} m do tiro");
            yield return Until(() => herd.members.All(a => a.state != AnimalState.Flee), 18f);
            Check(pilot, herd.members.All(a => a.state != AnimalState.Flee), $"{id} se acalma depois");
        }

        static void EnemyManagerShot(PlayerAgent player, Vector3 from) => Game.enemies.ReportShot(from, AttackerKind.Player, player.OwnerClientId);

        static Vector3 Middle(AnimalHerd herd)
        {
            Vector3 sum = Vector3.zero;
            foreach (AnimalBehaviour animal in herd.members) sum += animal.transform.position;
            return herd.members.Count > 0 ? sum / herd.members.Count : sum;
        }

        static IEnumerator Guard(AutoPilot pilot, PlayerAgent player, Vector3 flat, string id)
        {
            Clear();
            yield return Move(player, At(flat, 0f, -40f), flat);
            AnimalBehaviour beast = AnimalSystem.ServerSpawn(id, flat, 180f);
            if (beast == null)
            {
                Check(pilot, false, id + " nao nasceu");
                yield break;
            }
            yield return new WaitForSeconds(1f);
            float near = beast.kind.alert * 0.6f;
            yield return Move(player, beast.transform.position + Vector3.back * near, beast.transform.position);
            yield return Until(() => beast.state == AnimalState.Warn, 4f);
            bool warned = beast.state == AnimalState.Warn;
            player.ServerTeleport(beast.transform.position + Vector3.back * (beast.kind.alert * 2f + 6f), 0f);
            yield return Until(() => beast.state != AnimalState.Warn, 5f);
            bool spared = beast.hunting == null && beast.state != AnimalState.Chase;
            Check(pilot, warned && spared, $"{id} avisa ({warned}) e desiste quando eu recuo (estado {beast.state})");
            yield return new WaitForSeconds(3f);
            player.vitals.godMode = false;
            float health = player.vitals.health.Value;
            player.ServerTeleport(beast.transform.position + Vector3.back * (beast.kind.alert * 0.35f), 0f);
            bool charged = false;
            float lowest = health;
            float began = Time.time;
            yield return Until(() =>
            {
                charged |= beast.state == AnimalState.Attack;
                lowest = Mathf.Min(lowest, player.vitals.health.Value);
                return lowest < health - 1f;
            }, 12f);
            Check(pilot, charged && lowest < health, $"{id} ataca quem insiste: {health - lowest:0} de dano em {Time.time - began:0.0} s");
            yield return Until(() => beast.hunting == null, 14f);
            Check(pilot, beast.hunting == null && player.isAlive, $"{id} para sozinho, vida do jogador {player.vitals.health.Value:0}");
            player.vitals.godMode = true;
            player.vitals.health.Value = player.vitals.maxHealth;
        }

        static IEnumerator Hunt(AutoPilot pilot, PlayerAgent player, Vector3 flat, string hunter, string target)
        {
            Clear();
            yield return Move(player, At(flat, 0f, -50f), flat);
            int kills = 0;
            bool stalked = false;
            bool fled = false;
            bool ate = false;
            for (int round = 0; round < 3 && kills == 0; round++)
            {
                Clear();
                AnimalHerd prey = AnimalSystem.ServerSpawnHerd(target, At(flat, 0f, 9f), 3);
                AnimalBehaviour beast = AnimalSystem.ServerSpawn(hunter, At(flat, 0f, -9f), 0f);
                if (beast == null) break;
                beast.ServerStarve();
                float end = Time.time + 32f;
                while (Time.time < end && !ate)
                {
                    stalked |= beast.hunted != null;
                    fled |= prey.members.Any(a => a.state == AnimalState.Flee);
                    kills = Mathf.Max(kills, 3 - prey.members.Count);
                    ate |= beast.state == AnimalState.Feed;
                    yield return null;
                }
            }
            Check(pilot, stalked && fled, $"{hunter} persegue {target}: espreitou={stalked}, presa fugiu={fled}, abates={kills}, comeu={ate}");
        }

        static IEnumerator Ambush(AutoPilot pilot, PlayerAgent player, Vector3 flat, string hunter)
        {
            Clear();
            Vector3 spot = At(flat, 0f, 0f);
            yield return Move(player, spot, At(flat, 0f, -30f));
            AnimalBehaviour beast = AnimalSystem.ServerSpawn(hunter, At(flat, 0f, 16f), 180f);
            if (beast == null) yield break;
            if (Game.world.day.Value <= 1 && !Game.world.isNight) Game.world.SkipToNight();
            yield return null;
            AnimalSystem.ServerForgetHunts();
            beast.ServerStarve();
            player.vitals.godMode = false;
            float health = player.vitals.health.Value;
            bool stalked = false;
            bool chased = false;
            float lowest = health;
            float end = Time.time + 40f;
            float told = 0f;
            while (Time.time < end && !(chased && beast.hunting == null))
            {
                if (!stalked && Time.time > told)
                {
                    told = Time.time + 6f;
                    pilot.Note($"   a {Vector3.Distance(beast.transform.position, player.transform.position):0} m: {beast.Describe()} podeCacar={AnimalSystem.ServerMayHunt(player, beast)}");
                }
                stalked |= beast.state == AnimalState.Stalk;
                chased |= beast.state == AnimalState.Chase;
                lowest = Mathf.Min(lowest, player.vitals.health.Value);
                yield return null;
            }
            Check(pilot, stalked && chased && player.isAlive, $"{hunter} caca o jogador parado de costas: espreitou={stalked}, atacou={chased}, tirou {health - lowest:0}, desistiu={beast.hunting == null}");
            yield return new WaitForSeconds(3f);
            Check(pilot, !AnimalSystem.ServerMayHunt(player, AnimalSystem.ServerSpawn(hunter, At(flat, 0f, 60f))), "depois de um susto, folga antes do proximo");
            player.vitals.godMode = true;
            player.vitals.health.Value = player.vitals.maxHealth;
        }

        static IEnumerator Fly(AutoPilot pilot, PlayerAgent player, Vector3 flat, string id)
        {
            Clear();
            yield return Move(player, At(flat, 0f, -45f), flat);
            AnimalHerd flock = AnimalSystem.ServerSpawnHerd(id, At(flat, 0f, 10f), 2);
            bool flew = false;
            bool sat = false;
            float top = 0f;
            float end = Time.time + 55f;
            bool scared = false;
            while (Time.time < end && flock.leader != null)
            {
                AnimalBehaviour bird = flock.leader;
                float lift = bird.transform.position.y - Game.terrain.GetHeight(bird.transform.position.x, bird.transform.position.z);
                top = Mathf.Max(top, lift);
                flew |= bird.state == AnimalState.Fly && lift > 2f;
                sat |= bird.state != AnimalState.Fly;
                if (sat && !scared && Time.time > end - 40f)
                {
                    scared = true;
                    bird.ServerScare(bird.transform.position + Vector3.back * 3f, 3f);
                }
                yield return null;
            }
            Check(pilot, flew && (sat || id == "abutre"), $"{id} voa={flew} pousa={sat}, altura maxima {top:0.0} m");
            if (id != "abutre" || flock.leader == null) yield break;
            AnimalBehaviour dead = AnimalSystem.ServerSpawn("orix", At(flat, 0f, 5f));
            yield return new WaitForSeconds(0.5f);
            dead.enemyBody.ServerKill();
            yield return Until(() => flock.members.Any(a => a.state == AnimalState.Feed), 60f);
            Check(pilot, flock.members.Any(a => a.state == AnimalState.Feed), "abutre desce na carcaca");
        }

        static IEnumerator Special(AutoPilot pilot, PlayerAgent player, Vector3 flat)
        {
            Clear();
            yield return Move(player, At(flat, 0f, -35f), flat);
            WorldItem.ServerSpawn(Game.items.Create("carne_crua", 3), At(flat, 0f, 0f) + Vector3.up * 0.4f);
            var monkey = (AnimalThief)AnimalSystem.ServerSpawn("macaco", At(flat, 0f, 10f), 0f);
            yield return Until(() => monkey.hasLoot, 25f);
            bool took = monkey.hasLoot;
            yield return new WaitForSeconds(1f);
            monkey.enemyBody.ApplyDamage(new DamageInfo(2f, monkey.enemyBody.center, Vector3.forward, DamageSource.Melee).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
            yield return null;
            Check(pilot, took && !monkey.hasLoot, $"macaco rouba comida ({took}) e larga quando leva um tapa ({!monkey.hasLoot})");
            Clear();
            AnimalBehaviour tatu = AnimalSystem.ServerSpawn("tatu", flat, 0f);
            yield return new WaitForSeconds(0.5f);
            yield return Move(player, tatu.transform.position + Vector3.back * 1.6f, tatu.transform.position);
            yield return Until(() => tatu.state == AnimalState.Ball, 4f);
            bool ball = tatu.state == AnimalState.Ball;
            float before = tatu.enemyBody.health.Value;
            tatu.enemyBody.ApplyDamage(new DamageInfo(20f, tatu.enemyBody.center, Vector3.forward, DamageSource.Melee).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
            Check(pilot, ball && before - tatu.enemyBody.health.Value < 5f, $"tatu vira bola ({ball}) e o casco segura: {before - tatu.enemyBody.health.Value:0.0} de 20");
        }

        static IEnumerator Sentinel(AutoPilot pilot, PlayerAgent player, Vector3 flat)
        {
            Clear();
            yield return Move(player, At(flat, 0f, -42f), flat);
            AnimalHerd mob = AnimalSystem.ServerSpawnHerd("suricato", flat, 5);
            yield return Until(() => mob.members.Any(a => a.state == AnimalState.Watch), 50f);
            Check(pilot, mob.members.Any(a => a.state == AnimalState.Watch), $"suricato de vigia, {mob.members.Count(a => a.state == AnimalState.Watch)} de {mob.members.Count}");
        }

        static IEnumerator Car(AutoPilot pilot, PlayerAgent player, Vector3 flat, int map)
        {
            Clear();
            string id = map == 3 ? "besouro_geodo" : "vaca";
            yield return Move(player, At(flat, 0f, -42f), flat);
            AnimalBehaviour animal = AnimalSystem.ServerSpawn(id, flat, 0f);
            yield return new WaitForSeconds(1f);
            Vector3 from = animal.transform.position;
            animal.ServerDodge(from + Vector3.back * 12f, Vector3.forward * 14f);
            yield return new WaitForSeconds(1.4f);
            float side = Mathf.Abs(animal.transform.position.x - from.x);
            Check(pilot, side > (map == 3 ? 0.8f : 2.5f), $"{id} sai da frente do carro: {side:0.0} m de lado em 1,4 s");
        }

        static IEnumerator RealCar(AutoPilot pilot, PlayerAgent player, Vector3 flat, int map)
        {
            Clear();
            yield return Move(player, At(flat, 0f, -42f), flat);
            Vehicle car = VehicleSystem.instance.ServerSpawnAdmin("jipe", player.transform);
            if (car == null)
            {
                pilot.Note("sem jipe para a prova do carro");
                yield break;
            }
            yield return new WaitForSeconds(1f);
            player.ServerTeleport(car.transform.position + Vector3.right * 2.4f, 0f);
            yield return new WaitForSeconds(0.5f);
            player.seat.RequestEnterRpc(car.NetworkObjectId);
            yield return Until(() => player.seat.isDriver, 4f);
            yield return new WaitForSeconds(1f);
            Rigidbody frame = car.GetComponent<Rigidbody>();
            string id = map == 3 ? "besouro_geodo" : "vaca";
            int saved = 0;
            int runs = 0;
            float scared = 0f;
            float fastest = 0f;
            for (int i = 0; i < 4; i++)
            {
                Clear();
                Vector3 from = At(flat, 0f, -15f) + Vector3.up * 0.8f;
                frame.position = from;
                frame.rotation = Quaternion.identity;
                car.transform.SetPositionAndRotation(from, Quaternion.identity);
                frame.linearVelocity = Vector3.zero;
                frame.angularVelocity = Vector3.zero;
                AnimalBehaviour animal = AnimalSystem.ServerSpawn(id, At(flat, 0f, 5f), i * 90f);
                yield return new WaitForSeconds(0.8f);
                float end = Time.time + 2.6f;
                while (Time.time < end && animal != null && animal.isAlive)
                {
                    GameInput.simulatedMove = Vector2.up;
                    if (!frame.isKinematic) frame.linearVelocity = new Vector3(0f, frame.linearVelocity.y, 11f);
                    fastest = Mathf.Max(fastest, car.velocity.magnitude);
                    if (animal.state == AnimalState.Flee) scared++;
                    yield return new WaitForFixedUpdate();
                }
                runs++;
                if (animal != null && animal.isAlive && animal.enemyBody.health01 > 0.99f) saved++;
            }
            GameInput.simulatedMove = Vector2.zero;
            player.ServerTeleport(At(flat, 0f, -42f), 0f);
            yield return new WaitForSeconds(0.5f);
            if (car != null && car.IsSpawned) car.NetworkObject.Despawn(true);
            Check(pilot, scared > 0f && saved >= runs - 1, $"jipe a {fastest:0} m/s: {saved} de {runs} {id} escapou inteiro");
        }

        static IEnumerator Loot(AutoPilot pilot, PlayerAgent player, Vector3 flat, int map)
        {
            Clear();
            string id = new[] { "javali", "rena", "orix", "caracol_musgo" }[map];
            AnimalBehaviour animal = AnimalSystem.ServerSpawn(id, flat, 0f);
            yield return new WaitForSeconds(0.5f);
            int before = WorldItem.all.Count;
            Vector3 place = animal.transform.position;
            animal.enemyBody.ApplyDamage(new DamageInfo(9999f, animal.enemyBody.center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
            yield return new WaitForSeconds(0.3f);
            string found = string.Join(", ", WorldItem.all.Where(item => item != null && (item.transform.position - place).sqrMagnitude < 9f).Select(item => item.stack.Value.amount + " " + (item.definition != null ? item.definition.id : "?")));
            Check(pilot, found.Contains(AnimalBook.meatId), $"saque de {id}: {found}");
        }

        static IEnumerator People(AutoPilot pilot, PlayerAgent player)
        {
            Start(pilot, player);
            AnimalSystem.directing = true;
            yield return new WaitForSeconds(3f);
            int map = pilot.mapNumber;
            var total = new Dictionary<string, int>();
            var random = new System.Random(5);
            int most = 0;
            int wrong = 0;
            int close = 0;
            int town = 0;
            var known = new HashSet<AnimalBehaviour>();
            for (int stop = 0; stop < 9; stop++)
            {
                Vector3 spot = player.transform.position;
                for (int i = 0; i < 400; i++)
                {
                    float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                    float reach = Mathf.Sqrt((float)random.NextDouble()) * Game.terrain.islandRadius * (stop % 3 == 2 ? 1f : 0.8f);
                    spot = AutoPilot6BICHOS.Ground(new Vector3(Mathf.Cos(angle) * reach, 0f, Mathf.Sin(angle) * reach));
                    if (!AnimalSystem.Stands(spot, false) || Game.pois.IsInsidePoi(spot, 10f)) continue;
                    if (stop % 3 != 2 || AnimalSystem.HomeAt(spot.x, spot.z, AnimalHome.Beach)) break;
                }
                if (stop == 6) AutoPilot6BICHOS.SetClock(true, 0.3f);
                player.ServerTeleport(spot + Vector3.up * 0.2f, random.Next(360));
                yield return new WaitForSeconds(3f);
                watching = true;
                worstFrame = 0f;
                float end = Time.time + 22f;
                while (Time.time < end)
                {
                    foreach (AnimalBehaviour animal in AnimalSystem.all)
                    {
                        if (animal == null || !known.Add(animal)) continue;
                        total[animal.id] = total.TryGetValue(animal.id, out int count) ? count + 1 : 1;
                        if (!AnimalBook.LivesIn(animal.kind, map)) wrong++;
                        if ((animal.transform.position - player.transform.position).magnitude < 36f) close++;
                        if (Game.pois.IsInsidePoi(animal.transform.position, 2f) && !AnimalRoster.IsSea(animal.kind)) town++;
                    }
                    most = Mathf.Max(most, AnimalSystem.Count());
                    yield return null;
                }
                pilot.Note($"parada {stop} {(Game.world.isNight ? "noite" : "dia")} {spot:0}: {AnimalSystem.Count()} vivos [{string.Join(", ", AnimalSystem.all.Where(a => a != null).GroupBy(a => a.id).Select(g => g.Count() + " " + g.Key))}] pior quadro {worstFrame * 1000f:0} ms");
            }
            watching = false;
            pilot.Note($"especies: {string.Join(", ", total.OrderByDescending(pair => pair.Value).Select(pair => pair.Key + " " + pair.Value))}");
            Check(pilot, wrong == 0, $"{wrong} bichos no mapa errado");
            Check(pilot, close == 0, $"{close} nasceram a menos de 36 m do jogador");
            Check(pilot, town == 0, $"{town} nasceram dentro de lugar");
            Check(pilot, most <= AnimalSystem.cap && most > 5, $"no maximo {most} vivos de {AnimalSystem.cap}");
            pilot.Note($"pior nascimento {AnimalSystem.worstSpawnMilliseconds:0.0} ms, {AnimalSystem.slowSpawns.Count} de {AnimalSystem.spawnCount} acima de 8 ms [{string.Join(", ", AnimalSystem.slowSpawns)}]; resultado faunaPovo mapa {map}: {failures} falhas");
            pilot.Leave();
        }

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent player)
        {
            Start(pilot, player);
            AnimalSystem.directing = false;
            Vector3 flat = AutoPilot6BICHOS.FlatSpot(16f);
            yield return Move(player, At(flat, 0f, -30f), flat);
            yield return new WaitForSeconds(4f);
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, "-bichos");
            string[] ids = at >= 0 ? args[at + 1].Split(',') : AnimalBook.all.Where(kind => AnimalBook.LivesIn(kind, pilot.mapNumber) && !AnimalRoster.IsSea(kind)).Select(kind => kind.id).ToArray();
            foreach (string id in ids)
            {
                Clear();
                AnimalBehaviour animal = AnimalSystem.ServerSpawn(id, flat, 90f);
                if (animal == null) continue;
                float size = Mathf.Max(animal.kind.length, animal.kind.height);
                foreach ((AnimalState state, string label) in new[] { (AnimalState.Idle, "parado"), (AnimalState.Graze, "comer"), (AnimalState.Rest, "descansar"), (AnimalState.Flee, "correr") })
                {
                    animal.ServerStay(state == AnimalState.Flee ? AnimalState.Idle : state, 30f);
                    if (state == AnimalState.Flee) animal.ServerScare(animal.transform.position + Vector3.left * 4f, 6f);
                    yield return new WaitForSeconds(1.1f);
                    Vector3 middle = animal.transform.position + Vector3.up * (animal.kind.height * 0.5f);
                    pilot.DroneShot(id + "_" + label, middle + new Vector3(0.35f, 0.32f, -1f) * (size * 1.5f + 0.5f), middle, 45f, 400f);
                    yield return new WaitForSeconds(0.3f);
                }
            }
            Clear();
            pilot.Leave();
        }

        static bool TryHome(AnimalKind kind, System.Random random, out Vector3 spot)
        {
            spot = Vector3.zero;
            for (int i = 0; i < 6000; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float reach = Mathf.Sqrt((float)random.NextDouble()) * Game.terrain.islandRadius;
                spot = AutoPilot6BICHOS.Ground(new Vector3(Mathf.Cos(angle) * reach, 0f, Mathf.Sin(angle) * reach));
                if (!AnimalSystem.HomeAt(spot.x, spot.z, kind.home) || Game.pois.IsInsidePoi(spot, 15f) || Deadzone.Contains(spot, 20f)) continue;
                if (kind.home != AnimalHome.Forest || Game.terrain.ForestAt(spot.x, spot.z) < 0.7f) return true;
            }
            return false;
        }

        static IEnumerator Scenes(AutoPilot pilot, PlayerAgent player)
        {
            Start(pilot, player);
            AnimalSystem.directing = false;
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, "-bichos");
            string[] chosen = at >= 0 ? args[at + 1].Split(',') : null;
            var random = new System.Random(11);
            foreach (AnimalKind kind in AnimalBook.all)
            {
                if (!AnimalBook.LivesIn(kind, pilot.mapNumber) || AnimalRoster.IsSea(kind) || chosen != null && System.Array.IndexOf(chosen, kind.id) < 0) continue;
                Clear();
                if (!TryHome(kind, random, out Vector3 spot))
                {
                    pilot.Note("sem casa para " + kind.id);
                    continue;
                }
                AutoPilot6BICHOS.SetClock(kind.hours == AnimalHours.Night, kind.hours == AnimalHours.Night ? 0.12f : 0.32f);
                yield return Move(player, At(spot, 0f, -46f), spot);
                yield return new WaitForSeconds(4f);
                AnimalHerd herd = AnimalSystem.ServerSpawnHerd(kind.id, spot, kind.herd.y);
                yield return new WaitForSeconds(13f);
                for (int shot = 0; shot < 2 && herd.leader != null; shot++)
                {
                    Vector3 middle = herd.leader.transform.position + Vector3.up * (kind.height * 0.6f);
                    float away = kind.length * 1.6f + Mathf.Sqrt(herd.members.Count) * kind.length * 1.1f + 0.6f;
                    Vector3 eye = middle + Quaternion.Euler(0f, 35f + shot * 120f, 0f) * new Vector3(0f, 0.32f, -1f) * away;
                    eye.y = Mathf.Max(eye.y, Game.terrain.GetHeight(eye.x, eye.z) + 0.4f);
                    pilot.DroneShot(kind.id + "_cena" + shot, eye, middle, 50f, 600f);
                    yield return new WaitForSeconds(3.5f);
                }
                pilot.Note($"{kind.id} em {spot:0}: {string.Join(", ", herd.members.Select(a => a.id + "=" + a.state))}");
            }
            Clear();
            pilot.Leave();
        }

        static IEnumerator Acts(AutoPilot pilot, PlayerAgent player)
        {
            Start(pilot, player);
            AnimalSystem.directing = false;
            Vector3 flat = AutoPilot6BICHOS.FlatSpot(16f);
            yield return Move(player, At(flat, 0f, -30f), flat);
            yield return new WaitForSeconds(4f);
            string[] args = System.Environment.GetCommandLineArgs();
            string[] acts = args[System.Array.IndexOf(args, "-atos") + 1].Split(',');
            foreach (string wish in acts)
            {
                string[] parts = wish.Split(':', '@');
                Clear();
                AnimalBehaviour animal = AnimalSystem.ServerSpawn(parts[0], flat, 90f);
                if (animal == null) continue;
                BeastBody body = animal.GetComponent<BeastBody>();
                animal.ServerStay(AnimalState.Idle, 30f);
                yield return new WaitForSeconds(0.6f);
                if (parts[1] == "fuga") animal.ServerScare(animal.transform.position + Vector3.left * 4f, 8f);
                else animal.staged = parts[1];
                float clock = 0f;
                float size = Mathf.Max(animal.kind.length, animal.kind.height);
                foreach (string moment in parts[2].Split('+'))
                {
                    float when = float.Parse(moment, System.Globalization.CultureInfo.InvariantCulture);
                    while (clock < when)
                    {
                        yield return null;
                        clock += Time.deltaTime;
                    }
                    Vector3 middle = animal.transform.position + Vector3.up * (animal.kind.height * 0.6f);
                    pilot.DroneShot(parts[0] + "_" + parts[1] + "_" + moment, middle + new Vector3(0.75f, 0.24f, -1f) * (size * 1.25f + 0.4f), middle, 48f, 400f);
                    pilot.Note($"{wish} {moment}: {body.action}");
                }
            }
            Clear();
            pilot.Leave();
        }

        static IEnumerator Share(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            failures = 0;
            bool host = Game.isServer;
            string[] ids = { "vaca", "cavalo", "onca", "tucano", "macaco" };
            Vector3 flat = host ? AutoPilot6BICHOS.FlatSpot(16f) : Vector3.zero;
            if (host)
            {
                Start(pilot, player);
                AnimalSystem.directing = false;
                yield return Move(player, At(flat, 0f, -25f), flat);
                yield return Until(() => Game.players.Count > 1, 120f);
                yield return new WaitForSeconds(6f);
                foreach (PlayerAgent other in Game.players) if (other != player) other.ServerTeleport(At(flat, 5f, -25f) + Vector3.up * 0.1f, 0f);
                for (int i = 0; i < ids.Length; i++) AnimalSystem.ServerSpawnHerd(ids[i], At(flat, i * 5f - 10f, 8f), 2);
                yield return new WaitForSeconds(14f);
                pilot.Note("anfitriao: " + Summary());
                EnemyManagerShot(player, At(flat, 0f, -12f) + Vector3.up);
                yield return new WaitForSeconds(2.5f);
                pilot.Note("anfitriao depois do tiro: " + Summary());
                yield return new WaitForSeconds(20f);
                pilot.Leave();
                yield break;
            }
            yield return Until(() => AnimalSystem.Count() >= ids.Length * 2, 150f);
            Check(pilot, AnimalSystem.Count() >= ids.Length * 2, $"visitante ve {AnimalSystem.Count()} bichos: {Summary()}");
            float fled = 0f;
            float fastest = 0f;
            yield return Until(() =>
            {
                fled = Mathf.Max(fled, AnimalSystem.all.Count(a => a != null && (a.state == AnimalState.Flee || a.state == AnimalState.Fly)));
                fastest = Mathf.Max(fastest, AnimalSystem.all.Max(a => a != null ? a.GetComponent<EnemyAnimator>().planarVelocity.magnitude : 0f));
                return fled >= 6 && fastest > 4f;
            }, 40f);
            Check(pilot, fled >= 5 && fastest > 3f, $"visitante ve a fuga: {fled} fugindo, mais rapido {fastest:0.0} m/s");
            pilot.Note($"resultado faunaRede visitante: {failures} falhas");
        }

        static string Summary() => string.Join(", ", AnimalSystem.all.Where(a => a != null).Select(a => a.id + "=" + a.state));
    }
}
