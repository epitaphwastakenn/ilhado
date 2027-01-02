using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot89MARE
    {
        static AutoPilot pilot;
        static PlayerAgent me;
        static int passed;
        static int failed;
        static bool puppets;
        static Vector2 stick;

        public static void Register()
        {
            passed = failed = 0;
            puppets = false;
            Mode("mareProva", Prove, false);
            Mode("mareFilme", Film, false);
            Mode("mareRede", Pair, true);
        }

        static void Mode(string flag, System.Func<IEnumerator> run, bool shared)
        {
            AutoPilot.RegisterMode(flag, (owner, player, t) =>
            {
                if (stick != Vector2.zero || flag == "mareProva") GameInput.simulatedMove = stick;
                if (t < 2f || !owner.Once(flag)) return;
                pilot = owner;
                me = player;
                owner.Once("timeout");
                owner.StartCoroutine(run());
            });
            if (shared) AutoPilot.ShareMode(flag);
        }

        static void Say(string text)
        {
            pilot.Note(text);
            Debug.Log("[Mare] " + text);
        }

        static void Check(bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            Say((ok ? "OK    " : "FALHA ") + text);
        }

        static IEnumerator End(string name)
        {
            Say($"resultado {name}: {passed} OK, {failed} falhas");
            yield return new WaitForSecondsRealtime(0.5f);
            pilot.Leave();
        }

        static void Lungs() => me.GetComponent<PlayerBreath>().holdSeconds = 100000f;

        static int Map() => (int)Game.world.map.biome;

        static bool FindSea(float minimum, float maximum, out Vector3 spot)
        {
            var random = new System.Random(Game.world.seed.Value + 5);
            spot = Vector3.zero;
            float best = 0f;
            float reach = (minimum > 15f ? SeaMap.limit - 200f : Mathf.Min(SeaMap.limit, Game.terrain.boundaryRadius + 20f)) - 25f;
            for (int i = 0; i < 9000; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float far = Mathf.Sqrt((float)random.NextDouble()) * reach;
                var point = new Vector3(Mathf.Cos(angle) * far, 0f, Mathf.Sin(angle) * far);
                float depth = SeaRoom.Depth(point);
                if (depth < minimum || depth > maximum || !SeaRoom.IsSea(point) || Game.pois != null && Game.pois.IsSafeZone(point)) continue;
                float room = 0f;
                for (int k = 0; k < 8; k++)
                {
                    Vector3 side = point + Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * 16f;
                    if (SeaRoom.Depth(side) > minimum && SeaRoom.IsSea(side)) room += 1f;
                }
                room += Mathf.Min(depth, 14f) * 0.15f;
                if (room <= best) continue;
                best = room;
                spot = point;
            }
            return best > 0f;
        }

        static void Puppets()
        {
            if (Game.enemies.PrefabFor("golfinho") != null || Game.enemies.PrefabFor("enguia_lume") != null) return;
            puppets = true;
            GameObject source = Game.enemies.PrefabFor("urso_mutante");
            var map = (Dictionary<string, GameObject>)typeof(EnemyManager).GetField("prefabs", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(Game.enemies);
            var shelf = new GameObject("Estante");
            shelf.SetActive(false);
            for (int i = 0; i < AnimalBook.all.Count; i++)
            {
                AnimalKind kind = AnimalBook.all[i];
                System.Type type = AnimalRoster.TypeOf(kind);
                if (!typeof(SeaAnimal).IsAssignableFrom(type)) continue;
                GameObject copy = Object.Instantiate(source, shelf.transform);
                copy.name = "Boneco_" + kind.id;
                Object.DestroyImmediate(copy.GetComponent<EnemyBehaviour>());
                var enemy = copy.GetComponent<Enemy>();
                enemy.enemyId = kind.id;
                enemy.displayName = kind.name;
                enemy.maxHealth = kind.health;
                enemy.damage = kind.damage;
                enemy.moveSpeed = kind.walk;
                enemy.height = kind.height;
                enemy.radius = Mathf.Clamp(kind.height * 0.45f, 0.1f, 1.2f);
                enemy.drops = new EnemyDrop[0];
                enemy.lootTableId = null;
                enemy.moveStyle = AnimalRoster.IsSea(kind) ? MoveStyle.Fly : MoveStyle.Walk;
                var frame = copy.GetComponent<CharacterController>();
                frame.radius = enemy.radius;
                frame.height = Mathf.Max(enemy.radius * 2f, kind.height);
                frame.center = Vector3.up * (frame.height * 0.5f);
                copy.AddComponent(type);
                map[kind.id] = copy;
            }
            Say("bonecos no lugar dos modelos (build sem os bichos)");
        }

        static void Put(Vector3 spot, bool afloat)
        {
            Lungs();
            if (!me.isAlive) me.vitals.ServerReviveFull();
            spot.y = afloat ? SeaRoom.Level(spot.x, spot.z) - 1.2f : SeaRoom.Floor(spot.x, spot.z) + 0.1f;
            me.ServerTeleport(spot, 0f);
        }

        static IEnumerator Prove()
        {
            Time.timeScale = 2f;
            SeaSystem.paused = true;
            SeaSystem.instance.Clear();
            AnimalSystem.directing = false;
            Puppets();
            yield return new WaitForSeconds(12f);
            int map = Map();
            bool open = FindSea(SeaMap.isWide ? 22f : 5f, 400f, out Vector3 deep);
            bool near = FindSea(2f, 5f, out Vector3 shallow);
            Check(open && near, $"mar: fundo {SeaRoom.Depth(deep):0.0} m em {deep}, raso {SeaRoom.Depth(shallow):0.0} m em {shallow}, limite {SeaMap.limit:0}");
            float deepest = 0f;
            for (int i = 0; i < 3000; i++)
            {
                Vector2 flat = Random.insideUnitCircle * (SeaMap.limit - 20f);
                deepest = Mathf.Max(deepest, SeaRoom.Depth(flat.x, flat.y));
            }
            Say($"fundo maximo achado {deepest:0.0} m");
            bool quick = System.Environment.GetEnvironmentVariable("MARE_CURTA") != null;
            for (int i = 0; i < AnimalBook.all.Count && !quick; i++)
            {
                AnimalKind kind = AnimalBook.all[i];
                if (!AnimalRoster.IsSea(kind) || !AnimalBook.LivesIn(kind, map)) continue;
                yield return Watch(kind, kind.home == AnimalHome.Shallows ? shallow : deep);
            }
            if (System.Environment.GetEnvironmentVariable("MARE_SO") == "estrela")
            {
                yield return Star(deep);
                yield return End("mareProva");
                yield break;
            }
            else if (System.Environment.GetEnvironmentVariable("MARE_SO") == "proa")
            {
                yield return Bow(deep);
                yield return End("mareProva");
                yield break;
            }
            else if (System.Environment.GetEnvironmentVariable("MARE_SO") == "tartaruga")
            {
                yield return Turtle();
                yield return End("mareProva");
                yield break;
            }
            else if (map == 3) yield return Eel(shallow);
            else yield return Shark(deep, map == 0 ? "tubarao_tigre" : map == 2 ? "tubarao_martelo" : null);
            if (map == 0)
            {
                yield return Dolphin(deep);
                yield return Bow(deep);
                yield return Turtle();
            }
            if (map == 1)
            {
                yield return Shore("foca");
                yield return Shore("pinguim");
                yield return Shore("leao_marinho");
                yield return OrcaHunt(deep);
            }
            yield return Star(deep);
            yield return Director(deep);
            yield return End("mareProva");
        }

        static IEnumerator Watch(AnimalKind kind, Vector3 place)
        {
            SeaSystem.instance.Clear();
            Put(place + new Vector3(0f, 0f, 30f), true);
            SeaPod pod = SeaSystem.instance.Place(kind, place, Mathf.Min(3, kind.herd.y), false);
            if (pod == null)
            {
                Check(false, kind.id + ": nao nasceu");
                yield break;
            }
            yield return null;
            int count = pod.members.Count;
            var start = new Dictionary<SeaAnimal, Vector3>();
            var roads = new Dictionary<SeaAnimal, float>();
            foreach (SeaAnimal animal in pod.members) roads[animal] = 0f;
            foreach (SeaAnimal animal in pod.members) start[animal] = animal.position;
            float dry = 0f, sunk = 0f, blows = 0f, sharp = 0f;
            float since = Time.time;
            float span = kind.walk > 3f ? 32f : 45f;
            while (Time.time - since < span)
            {
                yield return null;
                foreach (SeaAnimal animal in pod.members)
                {
                    if (animal == null || !start.ContainsKey(animal)) continue;
                    Vector3 before = start[animal];
                    Vector3 step = animal.position - before;
                    roads[animal] += step.magnitude;
                    start[animal] = animal.position;
                    if (Time.deltaTime > 0f && step.magnitude / Time.deltaTime > kind.run * 2.2f + 6f) sharp += 1f;
                    if (!animal.isWet) continue;
                    float top = SeaRoom.Top(animal.position);
                    if (!animal.isLeaping) dry = Mathf.Max(dry, animal.position.y + kind.height * 0.5f - top);
                    sunk = Mathf.Max(sunk, SeaRoom.Floor(animal.position.x, animal.position.z) - animal.position.y);
                    if (animal.phase.Value == SeaAnimal.blowing) blows += Time.deltaTime;
                }
            }
            float road = float.MaxValue;
            foreach (float length in roads.Values) road = Mathf.Min(road, length);
            float need = kind.id == "agua_viva" ? 0.5f : kind.id == "arraia" || kind.id == "polvo" ? -1f : kind.walk * span * 0.3f;
            bool ok = pod.members.Count == count && dry < 0.35f && sunk < 0.5f && road > need && sharp == 0f;
            Check(ok, $"{kind.id}: {count} vivos {pod.members.Count}, andou {road:0} m (min {need:0}), fora d'agua {dry:0.00}, no fundo {sunk:0.00}, saltos de posicao {sharp:0}, soprando {blows:0.0} s");
        }

        static IEnumerator Shark(Vector3 deep, string id)
        {
            if (id == null) yield break;
            SeaSystem.instance.Clear();
            Put(deep, true);
            me.vitals.ServerHeal(500f);
            yield return new WaitForSeconds(1.5f);
            AnimalKind kind = AnimalBook.Find(id);
            SeaPod pod = SeaSystem.instance.Place(kind, deep + Vector3.forward * 22f, 1, false);
            SeaAnimal shark = pod.members[0];
            float health = me.vitals.health.Value;
            float began = 0f, bitten = 0f, since = Time.time;
            float ridge = 0f;
            while (Time.time - since < 60f && bitten <= 0f)
            {
                yield return null;
                Lungs();
                if (shark == null) break;
                if (shark.phase.Value == SeaAnimal.stalking)
                {
                    if (began <= 0f && (shark.position - me.transform.position).magnitude < 24f) began = Time.time;
                    ridge = Mathf.Max(ridge, shark.position.y + kind.height - SeaRoom.Top(shark.position));
                }
                if (me.vitals.health.Value < health - 10f) bitten = Time.time;
            }
            Check(began > 0f, $"{id}: ronda quem nada longe (shore {SeaMap.ShoreAt(me.transform.position):0} m, nadando {SeaRoom.Swims(me)})");
            Check(ridge > 0.1f, $"{id}: barbatana para fora {ridge:0.00} m");
            Check(bitten > 0f && bitten - began > 6f, $"{id}: aviso de {bitten - began:0.0} s antes da mordida, dano {health - me.vitals.health.Value:0}");
            if (shark == null || !me.isAlive) yield break;
            shark.self.ApplyDamage(new DamageInfo(40f, shark.middle, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, me.OwnerClientId, 0));
            float gap = (shark.position - me.transform.position).magnitude;
            me.vitals.ServerHeal(500f);
            health = me.vitals.health.Value;
            yield return new WaitForSeconds(9f);
            float later = shark != null ? (shark.position - me.transform.position).magnitude : 999f;
            Check(later > gap + 15f && me.vitals.health.Value >= health - 1f, $"{id}: apanhou e foi embora ({gap:0} para {later:0} m)");
        }

        static IEnumerator Eel(Vector3 deep)
        {
            SeaSystem.instance.Clear();
            Put(deep, true);
            yield return new WaitForSeconds(25f);
            SeaPod pod = SeaSystem.instance.Place(AnimalBook.Find("enguia_lume"), deep + Vector3.forward * 3f, 1, false);
            bool warned = false;
            byte seen = 0;
            float tell = 0f;
            float health = me.vitals.health.Value;
            float since = Time.time;
            float order = 0f;
            while (Time.time - since < 30f && me.vitals.health.Value > health - 10f)
            {
                yield return null;
                if (pod.members.Count > 0 && (pod.members[0].phase.Value != seen || seen == SeaAnimal.biting && Time.time > tell))
                {
                    seen = pod.members[0].phase.Value;
                    tell = Time.time + 0.4f;
                    Say($"enguia estado {seen} aos {Time.time - since:0.0} s, ela {pod.members[0].position} rumo {pod.members[0].bearing} a {pod.members[0].pace:0.0} m/s, eu {me.transform.position}, safe {Game.pois.IsSafeZone(me.transform.position)}");
                }
                if (pod.members.Count > 0 && pod.members[0].phase.Value == SeaAnimal.charging)
                {
                    if (!warned) order = Time.time;
                    warned = true;
                }
            }
            if (pod.members.Count > 0) Say($"enguia: a {(pod.members[0].position - me.transform.position).magnitude:0.0} m de mim, estado {pod.members[0].phase.Value}, eu nado {SeaRoom.Swims(me)}, vivo {me.isAlive}, longe {me.vitals.isAway}, motor {me.motor.isSwimming}/{me.motor.isDiving}, eu {me.transform.position}, ela {pod.members[0].position}, susto {pod.isAfraid}, respiro {me.vitals.godMode}");
            Check(warned && Time.time - order > 1.4f && me.vitals.health.Value < health - 10f, $"enguia: acende {Time.time - order:0.0} s antes do choque, dano {health - me.vitals.health.Value:0}");
        }

        static IEnumerator Dolphin(Vector3 deep)
        {
            SeaSystem.instance.Clear();
            Put(deep, true);
            yield return new WaitForSeconds(1f);
            SeaPod pod = SeaSystem.instance.Place(AnimalBook.Find("golfinho"), deep + Vector3.forward * 25f, 3, false);
            float close = 0f, hops = 0f, high = -9f;
            bool greeted = false;
            var was = new HashSet<SeaAnimal>();
            float since = Time.time;
            while (Time.time - since < 50f)
            {
                yield return null;
                Lungs();
                foreach (SeaAnimal animal in pod.members)
                {
                    if ((animal.position - me.transform.position).magnitude < 9f) close += Time.deltaTime;
                    greeted |= animal.phase.Value == SeaAnimal.peeking;
                    if (animal.isLeaping && was.Add(animal)) hops++;
                    if (!animal.isLeaping) was.Remove(animal);
                    else high = Mathf.Max(high, animal.position.y - SeaRoom.Top(animal.position));
                }
            }
            Check(close > 20f && greeted, $"golfinho brinca com nadador: {close:0} s perto somados, cumprimentou {greeted}");
            Check(hops > 1f && high > 0.3f, $"golfinho salta: {hops:0} saltos, {high:0.0} m acima da agua");
        }

        static IEnumerator Bow(Vector3 deep)
        {
            SeaSystem.instance.Clear();
            Put(deep, true);
            yield return new WaitForSeconds(0.5f);
            Vehicle boat = VehicleSystem.instance != null ? VehicleSystem.instance.ServerSpawnBoat(BoatBook.speed, new Vector3(deep.x + 4f, SeaMap.level, deep.z), 0f) : null;
            if (boat == null)
            {
                Say("sem barco na build para a prova da proa");
                yield break;
            }
            yield return new WaitForSeconds(2f);
            me.seat.ServerEnter(boat, 0);
            yield return new WaitForSeconds(1f);
            SeaPod pod = SeaSystem.instance.Place(AnimalBook.Find("golfinho"), deep + Vector3.forward * 30f, 4, false);
            float escort = 0f, fast = 0f, tell = 0f;
            int hops = 0;
            bool up = false;
            float since = Time.time;
            while (Time.time - since < 45f)
            {
                stick = new Vector2(0.5f, 0.5f);
                yield return null;
                if (Time.time > tell && pod.members.Count > 0)
                {
                    tell = Time.time + 6f;
                    SeaAnimal first = pod.members[0];
                    Say($"proa: barco {boat.transform.position} a {boat.velocity.magnitude:0.0} m/s, boiando {SeaRoom.IsAfloat(boat)}, golfinho {first.position} a {first.pace:0.0} m/s, quer {first.wantSpeed:0.0}, estado {first.phase.Value}, alvo {first.aim}");
                }
                fast = Mathf.Max(fast, boat.velocity.magnitude);
                bool now = false;
                foreach (SeaAnimal animal in pod.members)
                {
                    if ((animal.position - ((VehicleBoat)boat).Bow).magnitude < 12f) escort += Time.deltaTime;
                    now |= animal.isLeaping;
                }
                if (now && !up) hops++;
                up = now;
            }
            stick = Vector2.zero;
            Check(escort > 30f && hops > 1, $"golfinho na proa: {escort:0} s somados a menos de 12 m da proa, {hops} saltos, barco ate {fast:0} m/s");
            if (boat.IsSpawned) boat.NetworkObject.Despawn(true);
        }

        static IEnumerator Turtle()
        {
            SeaSystem.instance.Clear();
            Vector3 wet = default, dry = default;
            bool found = false;
            for (int i = 0; i < 40 && !found; i++) found = FindBeach(i, out wet, out dry);
            Check(found, "praia para a tartaruga " + dry);
            if (!found) yield break;
            if (!me.isAlive) me.vitals.ServerReviveFull();
            me.vitals.godMode = true;
            bool night = Game.world.isNight;
            if (!night) Game.world.SkipToNight();
            Vector3 sea = wet + (wet - dry).normalized * 9f;
            me.ServerTeleport(dry + (dry - wet).normalized * 9f + Vector3.up * 2f, 0f);
            yield return new WaitForSeconds(1f);
            SeaPod pod = SeaSystem.instance.Place(AnimalBook.Find("tartaruga_marinha"), sea, 1, false);
            SeaAnimal turtle = pod.members[0];
            ((TurtleManner)turtle.manner).Nesting();
            float highest = -9f;
            bool back = false;
            float since = Time.time;
            string plan = null;
            while (Time.time - since < 260f && !back && turtle != null)
            {
                yield return null;
                string now = ((TurtleManner)turtle.manner).plan;
                if (now != plan) Say($"tartaruga {now} aos {Time.time - since:0} s, fundo {SeaRoom.Depth(turtle.position):0.0}, {turtle.position}, alvo {turtle.crawlGoal}");
                plan = now;
                if (!turtle.isWet) highest = Mathf.Max(highest, turtle.position.y - SeaMap.level);
                back = highest > 0.2f && turtle.isWet;
            }
            if (turtle != null) Say($"tartaruga: fundo {SeaRoom.Depth(turtle.position):0.0} m, na agua {turtle.isWet}, estado {turtle.phase.Value}, noite {Game.world.isNight}, a {(turtle.position - dry).magnitude:0} m da areia");
            Check(highest > 0.2f, $"tartaruga sobe a praia ({highest:0.0} m acima do mar, {Time.time - since:0} s)");
            Check(back, "tartaruga volta ao mar");
            if (!night) Game.world.SkipToDay();
            me.vitals.godMode = false;
        }

        static bool FindBeach(int salt, out Vector3 wet, out Vector3 dry)
        {
            wet = dry = default;
            Random.InitState(300 + salt);
            return SeaRoom.FindWater(Vector3.zero, 60f, Game.terrain.boundaryRadius, 1.6f, 4f, out Vector3 spot) && SeaRoom.FindShore(spot, 60f, out wet, out dry) && !Deadzone.Contains(dry, 20f) && SeaRoom.FindEntry(dry, 45f, 2f, out _);
        }

        static IEnumerator Shore(string id)
        {
            SeaSystem.instance.Clear();
            Vector3 wet = default, dry = default;
            bool found = false;
            for (int i = 0; i < 40 && !found; i++) found = FindBeach(i + 50, out wet, out dry);
            if (!found)
            {
                Check(false, id + ": sem praia");
                yield break;
            }
            me.vitals.godMode = true;
            me.ServerTeleport(dry + (dry - wet).normalized * 22f + Vector3.up * 3f, 0f);
            yield return new WaitForSeconds(1f);
            Enemy enemy = Game.enemies.ServerSpawn(id, dry, 1f);
            var animal = (SeaAnimal)enemy.special;
            var manner = (ShoreManner)animal.manner;
            manner.BatheNow();
            float since = Time.time;
            while (Time.time - since < 45f && !animal.isWet) yield return null;
            float entered = Time.time - since;
            Check(animal.isWet, $"{id}: entra na agua em {entered:0.0} s");
            float road = 0f;
            Vector3 before = animal.position;
            since = Time.time;
            while (Time.time - since < 15f)
            {
                yield return null;
                road += (animal.position - before).magnitude;
                before = animal.position;
            }
            manner.LandNow();
            since = Time.time;
            while (Time.time - since < 90f && (animal.isWet || animal.phase.Value == SeaAnimal.crawling)) yield return null;
            float height = animal.position.y - SeaMap.level;
            Check(!animal.isWet && height > 0f, $"{id}: nadou {road:0} m e voltou a praia em {Time.time - since:0} s, {height:0.0} m acima do mar");
            animal.NetworkObject.Despawn(true);
        }

        static IEnumerator OrcaHunt(Vector3 deep)
        {
            SeaSystem.instance.Clear();
            Put(deep + Vector3.right * 45f, true);
            Enemy seal = Game.enemies.ServerSpawn("foca", new Vector3(deep.x, SeaMap.level - 2f, deep.z), 1f, true);
            var animal = (SeaAnimal)seal.special;
            SeaPod pod = SeaSystem.instance.Place(AnimalBook.Find("orca"), deep + Vector3.forward * 35f, 2, false);
            float since = Time.time;
            bool chased = false;
            while (Time.time - since < 80f && seal != null && seal.isAlive)
            {
                yield return null;
                chased |= pod.prey == animal;
            }
            Check(chased && (seal == null || !seal.isAlive), $"orcas cacam foca: perseguiu {chased}, pegou em {Time.time - since:0} s");
        }

        static IEnumerator Star(Vector3 deep)
        {
            SeaSystem.instance.Clear();
            Put(deep, true);
            yield return new WaitForSeconds(0.5f);
            SeaPod pod = SeaSystem.instance.ServerMoment(me);
            if (pod == null)
            {
                Check(false, "momento raro nao achou lugar");
                yield break;
            }
            string id = pod.members[0].kind.id;
            float high = -99f;
            int leaps = 0;
            bool up = false, act = false;
            string trace = null;
            float since = Time.time;
            while (Time.time - since < 75f)
            {
                yield return null;
                if (pod.members.Count > 0)
                {
                    SeaAnimal first = pod.members[0];
                    trace = $"ultimo visto aos {Time.time - since:0} s em {first.position}, estado {first.phase.Value}, recusa {first.refusal}, fundo {SeaRoom.Depth(first.position):0.0}, vida {first.self.health.Value:0}, leva embora {pod.leaving}";
                }
                bool now = false;
                foreach (SeaAnimal animal in pod.members)
                {
                    now |= animal.isLeaping;
                    act |= animal.phase.Value == SeaAnimal.leaping || animal.phase.Value == SeaAnimal.charging || animal.phase.Value == SeaAnimal.rolling;
                    if (animal.isLeaping) high = Mathf.Max(high, animal.position.y - SeaRoom.Top(animal.position));
                }
                if (now && !up) leaps++;
                up = now;
            }
            Check(act, $"momento raro {id}: {leaps} saltos, barriga a {high:0.0} m da agua, a {(pod.home - me.transform.position).magnitude:0} m do jogador, vivos {pod.members.Count}, {trace}");
        }

        static IEnumerator Director(Vector3 deep)
        {
            SeaSystem.instance.Clear();
            Put(deep, true);
            SeaSystem.paused = false;
            float closest = 999f;
            var known = new HashSet<SeaPod>();
            float since = Time.time;
            while (Time.time - since < 45f)
            {
                yield return null;
                foreach (SeaPod pod in SeaSystem.instance.groups)
                {
                    if (!known.Add(pod) || pod.members.Count == 0) continue;
                    closest = Mathf.Min(closest, (pod.members[0].position - me.transform.position).magnitude);
                }
            }
            var names = new List<string>();
            int total = 0;
            foreach (SeaPod pod in SeaSystem.instance.groups)
            {
                if (pod.members.Count == 0) continue;
                total += pod.members.Count;
                names.Add(pod.members[0].kind.id + " x" + pod.members.Count);
            }
            Check(names.Count >= (Map() == 3 ? 1 : 2) && total <= 20 && closest > 30f, $"diretor: {total} bichos ({string.Join(", ", names)}), nascem a {closest:0} m ou mais");
            SeaSystem.paused = true;
            Vector3 inland = Vector3.zero;
            inland.y = SeaRoom.Floor(0f, 0f) + 1f;
            me.ServerTeleport(inland, 0f);
            yield return new WaitForSeconds(6f);
            int left = 0;
            foreach (SeaPod pod in SeaSystem.instance.groups) if ((pod.home - inland).magnitude > 260f) left += pod.members.Count;
            Check(left == 0, $"longe do mar os bichos somem (sobraram {left})");
        }

        static IEnumerator Film()
        {
            SeaSystem.paused = true;
            SeaSystem.instance.Clear();
            AnimalSystem.directing = false;
            Puppets();
            yield return new WaitForSeconds(12f);
            FindSea(SeaMap.isWide ? 22f : 5f, 400f, out Vector3 deep);
            string only = System.Environment.GetEnvironmentVariable("MARE_BICHO");
            string[] cast = only != null ? only.Split(',') : Map() == 0 ? new[] { "golfinho", "tubarao_tigre", "baleia_jubarte" } : Map() == 1 ? new[] { "orca", "narval" } : Map() == 2 ? new[] { "jamanta", "peixe_boi", "tubarao_martelo" } : new[] { "enguia_lume" };
            foreach (string id in cast) yield return Reel(id, deep);
            yield return End("mareFilme");
        }

        static IEnumerator Reel(string id, Vector3 deep)
        {
            SeaSystem.instance.Clear();
            AnimalKind kind = AnimalBook.Find(id);
            bool hunts = kind.temper == AnimalTemper.Hunter;
            Put(deep, true);
            yield return new WaitForSeconds(1f);
            SeaPod pod = SeaSystem.instance.Place(kind, deep + Vector3.forward * (hunts ? 20f : 14f + kind.length), Mathf.Min(3, kind.herd.y), !hunts);
            float back = Mathf.Max(5f, kind.length * 1.5f);
            int frame = 0;
            int wanted = 24;
            float since = Time.time;
            bool rolling = false;
            while (frame < wanted && Time.time - since < 90f)
            {
                Lungs();
                if (me.vitals.health01 < 0.5f) me.vitals.ServerHeal(500f);
                SeaAnimal star = null;
                foreach (SeaAnimal animal in pod.members) if (star == null || animal.isLeaping || animal.phase.Value == SeaAnimal.peeking && !star.isLeaping) star = animal;
                if (star == null) yield break;
                byte now = star.phase.Value;
                rolling |= star.isLeaping || id != "golfinho" && (now == SeaAnimal.stalking || now == SeaAnimal.peeking || now == SeaAnimal.rolling || now == SeaAnimal.charging) || Time.time - since > 60f;
                if (!rolling)
                {
                    yield return new WaitForSeconds(0.05f);
                    continue;
                }
                Vector3 side = new Vector3(star.bearing.z, 0f, -star.bearing.x).normalized;
                Vector3 eye = star.middle + side * back + Vector3.up * (back * 0.16f);
                eye.y = Mathf.Max(eye.y, SeaRoom.Top(eye) + 0.9f);
                if (frame % 6 == 5) eye.y = SeaRoom.Level(eye.x, eye.z) - Mathf.Min(1.6f, SeaRoom.Depth(eye) * 0.5f);
                pilot.DroneShot($"{id}_{frame:00}_{now}", eye, star.middle, 52f, 400f);
                frame++;
                yield return new WaitForSeconds(hunts ? 0.7f : 0.3f);
            }
            Say($"{id}: {frame} quadros");
        }

        static IEnumerator Pair()
        {
            yield return new WaitForSeconds(3f);
            if (Game.isServer)
            {
                SeaSystem.paused = true;
                SeaSystem.instance.Clear();
                AnimalSystem.directing = false;
                FindSea(SeaMap.isWide ? 22f : 5f, 400f, out Vector3 deep);
                Put(deep, true);
                while (Game.players.Count < 2) yield return new WaitForSeconds(0.5f);
                yield return new WaitForSeconds(4f);
                foreach (PlayerAgent player in Game.players) if (player != me) player.ServerTeleport(new Vector3(deep.x + 4f, SeaMap.level - 1.2f, deep.z), 0f);
                int map = Map();
                string id = map == 0 ? "golfinho" : map == 1 ? "orca" : map == 2 ? "jamanta" : "enguia_lume";
                SeaPod pod = SeaSystem.instance.Place(AnimalBook.Find(id), deep + Vector3.forward * 16f, 2, true);
                float since = Time.time;
                int leaps = 0;
                bool up = false;
                while (Time.time - since < 40f)
                {
                    yield return null;
                    bool now = false;
                    foreach (SeaAnimal animal in pod.members) now |= animal.isLeaping;
                    if (now && !up) leaps++;
                    up = now;
                }
                Check(pod.members.Count > 0, $"dono: {id}, {leaps} saltos");
                yield return End("mareRede");
                yield break;
            }
            float clock = 0f, worst = 0f, still = 0f, moved = 0f;
            int frames = 0, jerks = 0, phases = 0;
            byte last = 0;
            SeaAnimal seen = null;
            Vector3 before = Vector3.zero;
            Vector3 speed = Vector3.zero;
            while (clock < 44f && Game.isOnline)
            {
                yield return null;
                clock += Time.deltaTime;
                if (seen == null)
                {
                    if (SeaAnimal.all.Count > 0)
                    {
                        seen = SeaAnimal.all[0];
                        before = seen.position;
                    }
                    continue;
                }
                frames++;
                Vector3 step = seen.position - before;
                before = seen.position;
                moved += step.magnitude;
                Vector3 now = step / Mathf.Max(0.001f, Time.deltaTime);
                if (frames > 30)
                {
                    worst = Mathf.Max(worst, step.magnitude);
                    if ((now - speed).magnitude > 14f) jerks++;
                    if (step.sqrMagnitude < 0.000001f) still += 1f;
                }
                speed = now;
                if (seen.phase.Value != last) phases++;
                last = seen.phase.Value;
            }
            Check(seen != null || moved > 5f, $"convidado ve o bicho, {moved:0} m, {phases} trocas de estado");
            Check(frames > 100 && jerks < frames * 0.03f && worst < 1.5f, $"convidado suave: {frames} quadros, {jerks} trancos, maior passo {worst:0.00} m, parados {still:0}");
            yield return End("mareRede");
        }
    }
}
