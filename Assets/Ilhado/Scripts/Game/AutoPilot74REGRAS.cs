using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot74REGRAS
    {
        const float labHeight = 300f;

        public static void Register()
        {
            AutoPilot76REPUTA.Register();
            Mode("regras74Cartoes", Cards);
            Mode("regras74Zona", Zone);
            Mode("regras74Saida", Exits);
            Mode("regras74Desafio", Trials);
            Mode("regras74Chefes", Bosses);
            AutoPilot.RegisterMode("regras74Rede", Share);
            AutoPilot.ShareMode("regras74Rede");
        }

        static void Mode(string flag, System.Func<AutoPilot, PlayerAgent, IEnumerator> run) => AutoPilot.RegisterMode(flag, (pilot, player, t) => { if (t > 1f && pilot.Once(flag)) pilot.StartCoroutine(run(pilot, player)); });

        static void Check(AutoPilot pilot, bool ok, string text) => pilot.Note((ok ? "OK    " : "FALHA ") + text);

        static List<(int index, int tone)> Laid(GroundLoot loot)
        {
            var found = new List<(int, int)>();
            for (int i = 0; i < loot.entries.Count; i++) if (SecretVault.IsCard(loot.entries[i].item)) found.Add((i, System.Array.FindIndex(SecretVault.tones, tone => Game.items.IndexOf(SecretVault.CardId(tone)) == loot.entries[i].item)));
            return found;
        }

        static IEnumerator Cards(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            while (SecretVault.instance == null || !SecretVault.instance.isRunning) yield return null;
            yield return new WaitForSeconds(0.5f);
            GroundLoot loot = GroundLoot.instance;
            pilot.Note($"pontos de cartão na zona {SecretSpots.cards.Count}, raio {Deadzone.radius:0}, vilas {Game.pois.siteList.Count(site => site.info.kind == PoiKind.Village)}, cidades {Game.pois.siteList.Count(site => site.info.kind == PoiKind.Town)}");
            Tally(pilot, loot, "mundo novo, primeiro sorteio", 1, false);
            Tally(pilot, loot, "jogador longe", 400, true);
            PoiSite town = Game.pois.siteList.First(site => site.info.kind == PoiKind.Town);
            player.motor.Teleport(town.info.position + Vector3.up * 40f, 0f);
            yield return null;
            for (int i = 0; i < 3; i++) loot.ServerUproot(Game.items.IndexOf(SecretVault.CardId(SecretVault.tones[i])), 0f);
            Tally(pilot, loot, "jogador no meio da cidade", 100, true);
            Reserve(pilot, loot);
            pilot.Leave();
        }

        static void Clear(GroundLoot loot)
        {
            foreach (string tone in SecretVault.tones) loot.ServerUproot(Game.items.IndexOf(SecretVault.CardId(tone)), 0f);
        }

        static void Reserve(AutoPilot pilot, GroundLoot loot)
        {
            SecretVault vault = SecretVault.instance;
            float usual = vault.cityQuiet;
            foreach (float quiet in new[] { 130f, 5000f })
            {
                vault.cityQuiet = quiet;
                var places = new Dictionary<string, int>();
                int placed = 0;
                for (int i = 0; i < 40; i++)
                {
                    Clear(loot);
                    if (!vault.PlantOutside(loot, SecretVault.tones[0])) continue;
                    foreach ((int index, int tone) in Laid(loot))
                    {
                        if (Deadzone.Contains(loot.entries[index].position, 0f)) continue;
                        placed++;
                        int poi = index < loot.serverSpots.Count ? loot.serverSpots[index].poiIndex : -1;
                        string place = poi >= 0 ? Game.pois.siteList[poi].info.kind.ToString() : "solto";
                        places[place] = places.TryGetValue(place, out int count) ? count + 1 : 1;
                    }
                }
                Check(pilot, placed == 40, $"cidade ocupada, distância pedida {quiet:0} m: {placed} de 40 fora da zona, onde: {string.Join(", ", places.Select(pair => pair.Key + " " + pair.Value))}");
            }
            vault.cityQuiet = usual;
            Clear(loot);
            int laid = 0;
            for (int i = 0; i < 40; i++) if (vault.PlantInZone(loot, SecretVault.tones[i % 3])) laid++;
            int strays = Laid(loot).Count(card => !Deadzone.Contains(loot.entries[card.index].position, 0f));
            Check(pilot, laid > SecretSpots.cards.Count && strays == 0, $"zona lotada: {laid} de 40 postos em {SecretSpots.cards.Count} pontos próprios e no saque da zona, fora dela {strays}");
            Clear(loot);
        }

        static void Tally(AutoPilot pilot, GroundLoot loot, string label, int rounds, bool renew)
        {
            int fewestOut = int.MaxValue;
            int mostOut = 0;
            int fewestIn = int.MaxValue;
            int mostIn = 0;
            int repeated = 0;
            var colors = new int[3];
            var places = new Dictionary<string, int>();
            for (int i = 0; i < rounds; i++)
            {
                if (renew) SecretVault.instance.ServerRenew();
                var outside = new List<int>();
                var inside = new List<int>();
                foreach ((int index, int tone) in Laid(loot))
                {
                    colors[tone]++;
                    if (Deadzone.Contains(loot.entries[index].position, 0f))
                    {
                        inside.Add(tone);
                        continue;
                    }
                    outside.Add(tone);
                    int poi = index < loot.serverSpots.Count ? loot.serverSpots[index].poiIndex : -1;
                    string place = poi >= 0 ? Game.pois.siteList[poi].info.kind.ToString() : "solto";
                    places[place] = places.TryGetValue(place, out int count) ? count + 1 : 1;
                }
                fewestOut = Mathf.Min(fewestOut, outside.Count);
                mostOut = Mathf.Max(mostOut, outside.Count);
                fewestIn = Mathf.Min(fewestIn, inside.Count);
                mostIn = Mathf.Max(mostIn, inside.Count);
                if (inside.Any(outside.Contains)) repeated++;
            }
            float total = Mathf.Max(1, colors.Sum());
            Check(pilot, fewestOut == 1 && mostOut == 1 && fewestIn >= 1 && mostIn <= 2, $"{label}: {rounds} sorteios, fora da zona {fewestOut} a {mostOut}, na zona {fewestIn} a {mostIn}, média {total / rounds:0.00} por sorteio, onde: {string.Join(", ", places.Select(pair => pair.Key + " " + pair.Value))}");
            Check(pilot, repeated == 0 && (rounds < 100 || colors[2] < colors[1] && colors[2] < colors[0]), $"{label}: azul {colors[0] * 100f / total:0.0}%, amarelo {colors[1] * 100f / total:0.0}%, vermelho {colors[2] * 100f / total:0.0}%, cor do garantido repetida {repeated}");
        }

        static bool Common(Enemy enemy) => enemy != null && enemy.isAlive && !enemy.isZoneNative && !enemy.isChampion;

        static void Sweep(float radius)
        {
            var all = new List<Enemy>(Game.enemies.active);
            foreach (Enemy enemy in all) if (Common(enemy) && enemy.camp == null && enemy.NetworkObject.IsSpawned) enemy.NetworkObject.Despawn(true);
        }

        static Vector3 Edge(float angle, float outside)
        {
            Vector3 way = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
            float far = 0f;
            while (Deadzone.Contains(Deadzone.center + way * far, 0f)) far += 1f;
            Vector3 point = Deadzone.center + way * (far + outside);
            point.y = Game.terrain.GetHeight(point.x, point.z);
            return point;
        }

        static float Dry(float outside)
        {
            for (float angle = 0f; angle < 360f; angle += 10f)
            {
                bool land = true;
                for (float step = -20f; step <= outside; step += 4f)
                {
                    Vector3 point = Edge(angle, step);
                    if (!Game.terrain.IsLand(point.x, point.z) || Physics.CheckSphere(point + Vector3.up * 1.6f, 1f, Layers.worldMask, QueryTriggerInteraction.Ignore)) land = false;
                }
                if (land) return angle;
            }
            return 0f;
        }

        static IEnumerator Zone(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            AutoPilot7ZONAS.SetClock(true, 0.4f);
            yield return new WaitForSeconds(3f);
            int near = Game.enemies.active.Count(enemy => Common(enemy) && Deadzone.Contains(enemy.transform.position, EnemyManager.zoneClearance));
            Check(pilot, near == 0, $"{Game.enemies.active.Count} inimigos no mundo, comuns na zona ou a 25 m dela: {near}");
            MethodInfo call = typeof(EnemyManager).GetMethod("SpawnRoamerGroup", BindingFlags.NonPublic | BindingFlags.Instance);
            int born = 0;
            int empty = 0;
            float closest = float.MaxValue;
            for (int i = 0; i < 72; i++)
            {
                player.motor.Teleport(Edge(i * 5f, 4f + i % 4 * 18f) + Vector3.up * 0.3f, 0f);
                call.Invoke(Game.enemies, new object[] { Game.world.map });
                int group = 0;
                foreach (Enemy enemy in Game.enemies.active)
                {
                    if (!Common(enemy) || !enemy.isRoamer) continue;
                    group++;
                    closest = Mathf.Min(closest, -Deadzone.Depth(enemy.transform.position));
                }
                born += group;
                if (group == 0) empty++;
                Sweep(0f);
            }
            Check(pilot, born > 0 && closest >= 25f, $"ronda com o jogador na beirada: {born} nascidos em 72 chamadas ({empty} sem lugar), o mais perto a {closest:0.0} m da zona");
            int called = 0;
            for (int i = 0; i < 60; i++)
            {
                player.motor.Teleport(Edge(i * 6f, -10f - i % 5 * 8f) + Vector3.up * 0.3f, 0f);
                call.Invoke(Game.enemies, new object[] { Game.world.map });
                called += Game.enemies.ServerRally(player.transform.position, 3);
                called += Game.enemies.active.Count(enemy => Common(enemy) && enemy.isRoamer);
                Sweep(0f);
            }
            Check(pilot, called == 0, $"jogador dentro da zona: {called} comuns em 60 rondas e 60 chamados");
            float angle = Dry(40f);
            foreach (bool camper in new[] { false, true })
            {
                player.motor.Teleport(Edge(angle, 2f) + Vector3.up * 0.3f, 0f);
                yield return new WaitForSeconds(0.5f);
                Enemy hunter = Game.enemies.ServerSpawn(Game.world.map.roamerEnemies[0], Edge(angle, 30f), 5f);
                Vector3 den = hunter.transform.position;
                if (camper) hunter.leashRange = 55f;
                else hunter.ServerMakeRoamer(player);
                hunter.ServerFace(player.transform.position - den);
                hunter.Pursue(player);
                for (float until = Time.time + 9f; Time.time < until && BossBase.PlanarDistance(hunter.transform.position, player.transform.position) > 4f; ) yield return null;
                bool chased = hunter.target == player;
                float moved = BossBase.PlanarDistance(hunter.transform.position, den);
                player.motor.Teleport(Edge(angle, -14f) + Vector3.up * 0.3f, 0f);
                float deepest = float.MinValue;
                float gaveUp = -1f;
                float start = Time.time;
                while (Time.time - start < 14f && hunter != null && hunter.isAlive)
                {
                    deepest = Mathf.Max(deepest, Deadzone.Depth(hunter.transform.position));
                    if (gaveUp < 0f && hunter.target == null) gaveUp = Time.time - start;
                    yield return null;
                }
                bool gone = hunter == null || !hunter.isAlive;
                Check(pilot, chased && gaveUp >= 0f && deepest <= 0f && (gone || BossBase.PlanarDistance(hunter.transform.position, den) < 14f || hunter.isDismissed), $"{(camper ? "de acampamento" : "da ronda")}: perseguia {chased} (andou {moved:0.0} m), desistiu em {gaveUp:0.0} s, chegou no máximo a {-deepest:0.0} m da zona, {(gone ? "sumiu" : "está a " + BossBase.PlanarDistance(hunter.transform.position, den).ToString("0") + " m de onde nasceu, saindo " + hunter.isDismissed)}");
                Sweep(0f);
            }
            DeadzoneHorde horde = Object.FindAnyObjectByType<DeadzoneHorde>();
            int visits = 0;
            int chases = 0;
            for (int i = 0; i < horde.places.Count && visits < 5; i += Mathf.Max(1, horde.places.Count / 5))
            {
                visits++;
                player.motor.Teleport(DeadzoneHorde.SpotNear(horde.places[i].den, 10f) + Vector3.up * 0.2f, 0f);
                yield return new WaitForSeconds(4f);
                Enemy local = Game.enemies.active.Where(enemy => enemy.isZoneNative && enemy.isAlive).OrderBy(enemy => (enemy.transform.position - player.transform.position).sqrMagnitude).FirstOrDefault();
                if (local == null) continue;
                player.motor.Teleport(local.transform.position + local.facing * 3f + Vector3.up * 0.2f, 0f);
                yield return new WaitForSeconds(3f);
                bool hunted = Game.enemies.active.Any(enemy => enemy.isZoneNative && enemy.target == player);
                if (hunted) chases++;
                pilot.Note($"lugar {i}: {local.enemyId}, humor {(local != null ? local.mood.ToString() : "sumiu")}, perseguido {hunted}, sala vedada {Deadzone.Sealed(player.transform.position, 0f)}");
            }
            int natives = Game.enemies.active.Count(enemy => enemy.isZoneNative && enemy.isAlive);
            Check(pilot, natives > 0 && chases > 0, $"horda da zona: {horde.seatCount} lugares, {natives} acordados, perseguiu o jogador em {chases} de {visits} lugares");
            pilot.Leave();
        }

        static void Floor()
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.layer = Layers.world;
            box.transform.position = new Vector3(0f, labHeight - 0.5f, 0f);
            box.transform.localScale = new Vector3(600f, 1f, 600f);
            Physics.SyncTransforms();
        }

        static IEnumerator Watch(PlayerAgent player, float seconds, System.Action<float> done)
        {
            float lost = 0f;
            float last = player.vitals.health.Value;
            for (float until = Time.time + seconds; Time.time < until; )
            {
                yield return null;
                float now = player.vitals.health.Value;
                if (now < last) lost += last - now;
                last = now;
            }
            done(lost);
        }

        static IEnumerator Jump(AutoPilot pilot, PlayerAgent player, string kind, int seat, float pace, float height, bool harmless)
        {
            if (VehicleSystem.instance.PrefabOf(kind) == null) yield break;
            Vehicle ride = VehicleSystem.instance.Spawn(kind, new Vector3(-200f, labHeight + 0.1f + height, -200f), Quaternion.identity, Swatch.ClothBlue);
            ride.ServerSetup(ride.maxHealth, ride.tankLiters);
            yield return new WaitForSeconds(height > 0f ? 0.1f : 1f);
            if (seat >= ride.seats.Length)
            {
                ride.NetworkObject.Despawn(true);
                yield break;
            }
            player.vitals.ServerHeal(500f);
            player.seat.ServerEnter(ride, seat);
            yield return new WaitForSeconds(0.5f);
            Rigidbody body = ride.GetComponent<Rigidbody>();
            body.isKinematic = false;
            body.WakeUp();
            body.linearVelocity = ride.transform.forward * pace;
            for (int i = 0; i < 4; i++) yield return new WaitForFixedUpdate();
            float speed = ride.speed;
            Vector3 point = player.seat.ServerLeave(ride.CurrentPose());
            float lost = 0f;
            yield return Watch(player, height > 0f ? 6f : 3f, value => lost = value);
            Check(pilot, harmless ? lost < 0.5f : lost > 5f, $"{kind}, assento {seat}, a {speed:0.0} m/s, {point.y - labHeight:0.0} m do chão: perdeu {lost:0.0} de vida, vivo {player.isAlive}");
            player.vitals.ServerHeal(500f);
            ride.NetworkObject.Despawn(true);
            yield return new WaitForSeconds(0.2f);
        }

        static IEnumerator Exits(AutoPilot pilot, PlayerAgent player)
        {
            yield return Unshielded(player);
            Floor();
            foreach (string kind in new[] { "carro", "caminhao", "tanque", "colheitadeira" })
            {
                yield return Jump(pilot, player, kind, 0, 24f, 0f, true);
                yield return Jump(pilot, player, kind, 1, 24f, 0f, true);
            }
            Vehicle car = VehicleSystem.instance.Spawn("carro", new Vector3(100f, labHeight + 0.1f, 0f), Quaternion.identity, Swatch.ClothBlue);
            car.ServerSetup(car.maxHealth, car.tankLiters);
            player.vitals.ServerHeal(500f);
            yield return new WaitForSeconds(1f);
            foreach (float wait in new[] { 0.3f, 1.5f, 4f })
            {
                Rigidbody body = car.GetComponent<Rigidbody>();
                player.seat.ServerEnter(car, 0);
                yield return new WaitForSeconds(0.5f);
                player.seat.ServerLeave(car.CurrentPose());
                yield return new WaitForSeconds(wait);
                player.motor.Teleport(car.transform.position + car.transform.forward * 4f, 0f);
                body.isKinematic = false;
                body.WakeUp();
                body.linearVelocity = car.transform.forward * 18f;
                float lost = 0f;
                yield return Watch(player, 0.45f, value => lost = value);
                Check(pilot, wait < 2f ? lost < 0.5f : lost > 1f, $"atropelado pelo carro largado há {wait:0.0} s: perdeu {lost:0.0}");
                player.vitals.ServerHeal(500f);
                yield return new WaitForSeconds(3f);
            }
            car.NetworkObject.Despawn(true);
            yield return Jump(pilot, player, "helicoptero", 0, 0f, 26f, false);
            pilot.Leave();
        }

        static void Share(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (pilot.Once("piso74")) Floor();
            if (!Game.isServer)
            {
                GameInput.simulatedMove = player.seat != null && player.seat.isDriver ? Vector2.up : Vector2.zero;
                if (player.seat != null && player.seat.isDriver && player.seat.vehicle.speed > 13f && Time.time - player.seat.since > 2f && pilot.Once("sair" + Mathf.FloorToInt(Time.time))) GameInput.SimulatePress(GameButton.Interact);
                return;
            }
            if (t > 1f && pilot.Once("regras74Rede")) pilot.StartCoroutine(Guest(pilot, player));
        }

        static IEnumerator Guest(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            while (Game.players.Count < 2 || !Game.players[1].isIdentified) yield return null;
            yield return new WaitForSeconds(4f);
            PlayerAgent guest = Game.players.First(agent => agent != player);
            yield return Unshielded(guest);
            guest.ServerTeleport(new Vector3(0f, labHeight + 0.2f, 0f), 0f);
            yield return new WaitForSeconds(2f);
            guest.vitals.ServerHeal(500f);
            foreach (int seat in new[] { 1, 0 })
            {
                Vehicle car = VehicleSystem.instance.Spawn("carro", new Vector3(20f, labHeight + 0.1f, -200f), Quaternion.identity, Swatch.ClothBlue);
                car.ServerSetup(car.maxHealth, car.tankLiters);
                yield return new WaitForSeconds(1.5f);
                guest.seat.ServerEnter(car, seat);
                yield return new WaitForSeconds(1.5f);
                if (seat > 0)
                {
                    Rigidbody body = car.GetComponent<Rigidbody>();
                    body.isKinematic = false;
                    body.WakeUp();
                    body.linearVelocity = car.transform.forward * 22f;
                    for (int i = 0; i < 6; i++) yield return new WaitForFixedUpdate();
                }
                float speed = car.speed;
                float limit = Time.time + 15f;
                if (seat > 0) guest.seat.ServerLeave(car.CurrentPose());
                while (guest.seat.isLinked && Time.time < limit)
                {
                    speed = car.speed;
                    yield return null;
                }
                bool left = !guest.seat.isLinked;
                float lost = 0f;
                yield return Watch(guest, 4f, value => lost = value);
                Check(pilot, left && speed > 6f && lost < 0.5f, $"convidado no assento {seat}: saiu {left} a {speed:0.0} m/s e perdeu {lost:0.0} de vida");
                car.NetworkObject.Despawn(true);
            }
            pilot.Leave();
        }

        sealed class Record
        {
            public readonly List<float> strikes = new List<float>();
            public readonly List<float> wounds = new List<float>();

            public float Interval() => strikes.Count > 1 ? (strikes[strikes.Count - 1] - strikes[0]) / (strikes.Count - 1) : 0f;

            public float Wound() => wounds.Count > 0 ? wounds.OrderBy(value => value).ElementAt(wounds.Count / 2) : 0f;
        }

        static float Dose(PlayerAgent player, ulong attacker, float amount, DamageSource source)
        {
            player.vitals.ServerHeal(500f);
            float before = player.vitals.health.Value;
            DamageSystem.Apply(player.vitals, new DamageInfo(amount, player.transform.position + Vector3.up, Vector3.forward, source).WithAttacker(AttackerKind.Enemy, attacker, 0));
            float lost = before - player.vitals.health.Value;
            player.vitals.ServerHeal(500f);
            return lost;
        }

        static IEnumerator Unshielded(PlayerAgent player)
        {
            player.vitals.godMode = false;
            while (player.vitals.isProtected) yield return null;
        }

        static IEnumerator Study(PlayerAgent player, Enemy enemy, Vector3 stand, float seconds, Record record)
        {
            EnemyAnim last = enemy.state;
            float health = player.vitals.health.Value;
            for (float until = Time.time + seconds; Time.time < until && enemy != null && enemy.isAlive; )
            {
                yield return null;
                if (enemy.state == EnemyAnim.Windup && last != EnemyAnim.Windup) record.strikes.Add(Time.time);
                last = enemy.state;
                float now = player.vitals.health.Value;
                if (now < health - 1f) record.wounds.Add(health - now);
                player.vitals.ServerHeal(500f);
                health = player.vitals.health.Value;
                if (BossBase.PlanarDistance(player.transform.position, stand) > 0.3f) player.motor.Teleport(stand, 0f);
            }
        }

        static IEnumerator Trials(AutoPilot pilot, PlayerAgent player)
        {
            yield return Unshielded(player);
            ChallengeAltar altar = ChallengeAltar.all[0];
            Vector3 middle = altar.transform.position;
            Vector3 stand = altar.SpawnSpot(0) + Vector3.up * 0.1f;
            player.motor.Teleport(stand, 0f);
            yield return new WaitForSeconds(2f);
            stand = player.transform.position;
            string only = AutoPilot7ZONAS.Argument("-regrasSo", "");
            float span = float.Parse(AutoPilot7ZONAS.Argument("-regrasTempo", "45"));
            foreach (string id in AltarSystem.GuardiansOf(Game.world.map.biome))
            {
                if (only.Length > 0 && System.Array.IndexOf(only.Split(','), id) < 0) continue;
                var records = new[] { new Record(), new Record() };
                var doses = new float[2, 2];
                Time.timeScale = 5f;
                for (int round = 0; round < 2; round++)
                {
                    Random.InitState(74);
                    Enemy enemy = Game.enemies.ServerSpawnChampion(id, stand + (middle - stand).normalized * 3f, player);
                    enemy.ServerBindTrial(middle, ChallengeAltar.arenaRadius);
                    if (round == 0) typeof(Enemy).GetProperty("isTrial").SetValue(enemy, false);
                    yield return null;
                    doses[round, 0] = Dose(player, enemy.attackerId, 10f, DamageSource.Melee);
                    doses[round, 1] = Dose(player, enemy.attackerId, 10f, DamageSource.Boss);
                    enemy.Pursue(player);
                    yield return Study(player, enemy, stand, span, records[round]);
                    if (enemy != null && enemy.IsSpawned) enemy.NetworkObject.Despawn(true);
                    yield return new WaitForSeconds(2f);
                }
                Time.timeScale = 1f;
                float slower = records[1].Interval() / Mathf.Max(0.01f, records[0].Interval());
                float softer = doses[1, 0] / Mathf.Max(0.01f, doses[0, 0]);
                Check(pilot, Mathf.Abs(softer - 0.85f) < 0.01f && Mathf.Abs(doses[1, 1] - doses[0, 1]) < 0.01f && slower > 1.12f && slower < 1.28f, $"{id}: dano {doses[0, 0]:0.0} para {doses[1, 0]:0.0} (x{softer:0.000}), raio {doses[0, 1]:0.0} para {doses[1, 1]:0.0}, golpe real {records[0].Wound():0.0} para {records[1].Wound():0.0}, intervalo {records[0].Interval():0.00} s para {records[1].Interval():0.00} s (x{slower:0.00}), golpes {records[0].strikes.Count} e {records[1].strikes.Count}");
            }
            Enemy plain = Game.enemies.ServerSpawn(Game.world.map.roamerEnemies[0], stand + Vector3.right * 20f, 1f);
            yield return null;
            Check(pilot, Mathf.Abs(Dose(player, plain.attackerId, 10f, DamageSource.Melee) - 10f) < 0.01f && !plain.isTrial, "inimigo comum continua com o dano inteiro");
            plain.NetworkObject.Despawn(true);
            pilot.Leave();
        }

        static IEnumerator Bosses(AutoPilot pilot, PlayerAgent player)
        {
            yield return Unshielded(player);
            Vector3 stand = ChallengeAltar.all[0].SpawnSpot(0) + Vector3.up * 0.1f;
            player.motor.Teleport(stand, 0f);
            yield return new WaitForSeconds(2f);
            stand = player.transform.position;
            string only = AutoPilot7ZONAS.Argument("-regrasSo", "");
            float span = float.Parse(AutoPilot7ZONAS.Argument("-regrasTempo", "80"));
            foreach (string id in Game.world.map.bosses)
            {
                if (only.Length > 0 && System.Array.IndexOf(only.Split(','), id) < 0) continue;
                var cycles = new[] { new Dictionary<string, List<float>>(), new Dictionary<string, List<float>>() };
                var pace = new float[2];
                var dose = new float[2];
                var moves = new int[2];
                Time.timeScale = 5f;
                for (int round = 0; round < 2; round++)
                {
                    Random.InitState(74);
                    BossBase boss = Game.bosses.ServerSpawnAdmin(id, stand + Vector3.forward * 12f, player);
                    if (round == 1) boss.ServerJoinTrial();
                    while (boss.moveCount == 0) yield return null;
                    dose[round] = Dose(player, boss.NetworkObjectId, 10f, DamageSource.Boss);
                    int first = boss.moveCount;
                    float began = Time.time;
                    float latest = began;
                    int seen = first;
                    string move = boss.currentMove;
                    while (Time.time - began < span && boss.isAlive)
                    {
                        if (boss.moveCount != seen)
                        {
                            seen = boss.moveCount;
                            if (!cycles[round].TryGetValue(move, out List<float> spent)) cycles[round][move] = spent = new List<float>();
                            spent.Add(Time.time - latest);
                            move = boss.currentMove;
                            latest = Time.time;
                        }
                        player.vitals.ServerHeal(500f);
                        if (BossBase.PlanarDistance(player.transform.position, stand) > 0.3f) player.motor.Teleport(stand, 0f);
                        yield return null;
                    }
                    moves[round] = seen - first;
                    pace[round] = (latest - began) / Mathf.Max(1, moves[round]);
                    boss.NetworkObject.Despawn(true);
                    foreach (Enemy left in new List<Enemy>(Game.enemies.active)) if (left.camp == null && left.IsSpawned) left.NetworkObject.Despawn(true);
                    yield return new WaitForSeconds(2f);
                }
                Time.timeScale = 1f;
                float before = 0f;
                float after = 0f;
                string detail = "";
                foreach (KeyValuePair<string, List<float>> pair in cycles[0])
                {
                    if (!cycles[1].TryGetValue(pair.Key, out List<float> later)) continue;
                    before += pair.Value.Average();
                    after += later.Average();
                    detail += $" {pair.Key} {pair.Value.Average():0.00}>{later.Average():0.00}";
                }
                float slower = after / Mathf.Max(0.01f, before);
                Check(pilot, Mathf.Abs(dose[1] / dose[0] - 0.85f) < 0.01f && slower > 1.08f && slower < 1.35f, $"{id}: dano {dose[0]:0.0} para {dose[1]:0.0}, intervalo entre golpes {pace[0]:0.00} s para {pace[1]:0.00} s (por tipo x{slower:0.00}), golpes {moves[0]} e {moves[1]}, por golpe:{detail}");
            }
            pilot.Leave();
        }
    }
}
