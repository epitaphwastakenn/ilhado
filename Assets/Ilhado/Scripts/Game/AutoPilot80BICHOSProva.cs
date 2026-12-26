using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot80BICHOS
    {
        sealed class Toll
        {
            public float lost;
            public int hits;
            public float worst;
            public float farthest;
            float last;
            Vector3 start;

            public void Begin()
            {
                last = prey.vitals.health.Value;
                start = prey.transform.position;
            }

            public void Tick()
            {
                float now = prey.vitals.health.Value;
                if (now < last - 0.3f)
                {
                    lost += last - now;
                    worst = Mathf.Max(worst, last - now);
                    hits++;
                }
                if (now < prey.vitals.maxHealth * 0.55f && prey.isAlive) prey.vitals.health.Value = prey.vitals.maxHealth;
                last = prey.vitals.health.Value;
                farthest = Mathf.Max(farthest, Flat(prey.transform.position - start).magnitude);
            }
        }

        struct Threat
        {
            public BossTelegraphData data;
            public float until;
        }

        static readonly List<Threat> threats = new List<Threat>();
        static PlayerAgent prey;
        static float strafe = 1f;
        static float strafeTimer;
        static float nextShot;
        static int shots;

        static PlayerAgent Guest()
        {
            foreach (PlayerAgent other in Game.players) if (other != null && !other.isLocal) return other;
            return null;
        }

        static IEnumerator Watch()
        {
            var seen = new Dictionary<string, HashSet<byte>>();
            float end = Time.time + 330f;
            float next = 0f;
            float photo = 0f;
            int taken = 0;
            while (Time.time < end && Unity.Netcode.NetworkManager.Singleton != null && Unity.Netcode.NetworkManager.Singleton.IsConnectedClient)
            {
                IReadOnlyList<Enemy> all = Game.enemies.active;
                for (int i = 0; i < all.Count; i++)
                {
                    if (all[i] == null || all[i].special == null) continue;
                    if (!seen.TryGetValue(all[i].enemyId, out HashSet<byte> acts)) seen[all[i].enemyId] = acts = new HashSet<byte>();
                    acts.Add(all[i].special.phase.Value);
                    if (Has("-bcFotos") && Time.time > photo && taken < 60 && System.Array.IndexOf(ids, all[i].enemyId) >= 0 && all[i].special.phase.Value != 0)
                    {
                        photo = Time.time + 1.2f;
                        Vector3 at = all[i].center;
                        Vector3 eye = at + (player.transform.position + Vector3.up * 1.6f - at).normalized * Reach(all[i].enemyId) * 1.3f + Vector3.up * 0.5f;
                        pilot.DroneShot($"cliente_{taken++:00}_{all[i].enemyId}_{all[i].special.phase.Value}", eye, at, 60f, 300f);
                    }
                }
                if (Time.time >= next)
                {
                    next = Time.time + 25f;
                    foreach (KeyValuePair<string, HashSet<byte>> pair in seen) pilot.Note($"visto {pair.Key}: fases {string.Join(" ", pair.Value)}");
                }
                yield return null;
            }
        }

        static IEnumerator Proof()
        {
            if (!Game.isHost)
            {
                yield return Watch();
                yield break;
            }
            prey = player;
            if (Has("-bcDupla"))
            {
                yield return Until(() => Guest() != null && Guest().isAlive, 60f);
                yield return Wait(6f);
                prey = Guest() != null ? Guest() : player;
                Check(prey != player, "convidado entrou");
            }
            Quiet();
            field = FlatGround();
            ahead = Vector3.forward;
            right = Vector3.right;
            player.vitals.godMode = prey != player;
            if (prey != player) player.motor.Teleport(field + new Vector3(0f, 0.3f, -24f), 0f);
            if (Wanted("cristalino")) yield return ProveCrawler();
            if (Wanted("aranha_geodo")) yield return ProveSpider();
            if (Wanted("morcego_lume")) yield return ProveBats();
            if (Wanted("cogumelao")) yield return ProveBrute();
            if (Wanted("fungo_curandeiro")) yield return ProveHealer();
            if (Wanted("escavador")) yield return ProveDigger();
            Strike();
        }

        static IEnumerator Ready(Vector3 spot, float yaw)
        {
            Clear();
            if (!prey.isAlive)
            {
                Game.session.RespawnPlayer(prey, false);
                yield return Until(() => prey.isAlive, 5f);
                yield return Wait(1f);
            }
            prey.vitals.godMode = false;
            prey.vitals.health.Value = prey.vitals.maxHealth;
            for (int attempt = 0; attempt < 6; attempt++)
            {
                prey.ServerTeleport(EnemyManager.GroundAt(spot) + Vector3.up * 0.2f, yaw);
                yield return Until(() => Flat(prey.transform.position - spot).magnitude < 2f, 12f);
                yield return Wait(prey == player ? 0.7f : 2.2f);
                if (Flat(prey.transform.position - spot).magnitude < 2f) yield break;
            }
        }

        static void Shoot(Enemy enemy, Vector3 local, float amount, bool critical = false, string tool = null)
        {
            Vector3 at = enemy.transform.TransformPoint(local);
            ushort item = tool != null ? (ushort)Game.items.IndexOf(Game.items.Find(tool)) : (ushort)0;
            enemy.ApplyDamage(new DamageInfo(amount, at, (enemy.center - at).normalized, DamageSource.Bullet, critical).WithAttacker(AttackerKind.Player, prey.OwnerClientId, item));
        }

        static IEnumerator Track(Toll toll, float seconds, System.Action each = null)
        {
            toll.Begin();
            float end = Time.time + (prey != player && seconds > 10f ? seconds * 0.62f : seconds);
            while (Time.time < end)
            {
                toll.Tick();
                each?.Invoke();
                yield return null;
            }
        }

        static IEnumerator ProveCrawler()
        {
            yield return Wait(10f);
            yield return Ready(field + Vector3.forward * 5f, 180f);
            Enemy crab = Place("cristalino", field, Vector3.forward);
            if (crab == null) yield break;
            Calm(crab);
            var crawler = (EnemyBehaviourGeodeCrawler)crab.special;
            yield return Wait(0.6f);
            var straight = new Toll();
            crab.special.ServerStage(1);
            yield return Track(straight, 2.6f);
            Check(straight.hits == 1 && straight.lost > 8f, $"descarga acerta quem está na linha do caco: {straight.hits} golpe, {straight.lost:0} de dano");
            yield return Ready(field + Quaternion.Euler(0f, 22.5f, 0f) * Vector3.forward * 5f, 200f);
            crab = Place("cristalino", field, Vector3.forward);
            Calm(crab);
            yield return Wait(0.6f);
            var gap = new Toll();
            crab.special.ServerStage(1);
            yield return Track(gap, 2.6f);
            Check(gap.hits == 0, $"entre duas linhas é seguro: {gap.hits} golpes");
            yield return Ready(field + Vector3.forward * 5f, 180f);
            crab = Place("cristalino", field, Vector3.forward);
            Calm(crab);
            crawler = (EnemyBehaviourGeodeCrawler)crab.special;
            yield return Wait(0.6f);
            float before = crab.health.Value;
            Shoot(crab, crawler.shardHits[0].center, 20f);
            float leak = before - crab.health.Value;
            Shoot(crab, crawler.shardHits[0].center, 20f);
            Check(crawler.brokenCount == 1 && leak < 5f, $"dois tiros de 20 quebram o caco da frente ({crawler.brokenCount}), e só {leak:0.0} passou para o corpo");
            yield return Wait(0.8f);
            var open = new Toll();
            crab.special.ServerStage(1);
            yield return Track(open, 2.6f);
            Check(open.hits == 0, $"sem o caco da frente, a frente fica segura: {open.hits} golpes");
            Shoot(crab, crawler.shardHits[3].center, 8f, false, "picareta");
            Check(crawler.brokenCount == 2, $"picareta quebra um caco com um golpe fraco ({crawler.brokenCount})");
            before = crab.health.Value;
            Shoot(crab, new Vector3(0f, 0.6f, -0.6f), 20f);
            float body = before - crab.health.Value;
            crab.special.ServerStage(5);
            before = crab.health.Value;
            Shoot(crab, crab.headCenter, 20f, true);
            float core = before - crab.health.Value;
            Check(core > body * 1.8f, $"núcleo exposto leva {core:0}, rocha leva {body:0}, de um tiro de 20");
            crab.ServerKill();
            yield return Wait(0.5f);
            yield return Ready(field + Vector3.forward * 11f, 180f);
            crab = Place("cristalino", field, Vector3.forward);
            crab.ServerHunt(prey);
            var toll = new Toll();
            var acts = new HashSet<byte>();
            Enemy hunter = crab;
            yield return Track(toll, 24f, () => acts.Add(hunter.special.phase.Value));
            Check(acts.Contains(4) && acts.Contains(1), $"cristalino usa rolamento e descarga em 24 s: fases {string.Join(" ", acts)}");
            Check(toll.hits > 2 && toll.lost < 420f, $"parado contra o cristalino: {toll.hits} golpes, {toll.lost:0} de dano em 24 s, maior {toll.worst:0}");
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.layer = Layers.world;
            wall.transform.position = field + new Vector3(0f, 1.5f, 12f);
            wall.transform.localScale = new Vector3(20f, 5f, 1f);
            yield return Ready(field + Vector3.forward * 10f, 180f);
            Physics.SyncTransforms();
            crab = Place("cristalino", field, Vector3.forward);
            yield return Wait(0.6f);
            crab.ServerHunt(prey);
            Roll(crab);
            yield return Until(() => crab.special.phase.Value == 3, 14f);
            bool curled = crab.special.phase.Value == 3;
            yield return Wait(0.5f);
            prey.ServerTeleport(field + new Vector3(7f, 0.3f, 8f), 0f);
            yield return Until(() => crab.special.phase.Value == 5, 5f);
            float dazed = Time.time;
            float ran = crab.transform.position.z - field.z;
            bool hit = crab.special.phase.Value == 5 && ran > 8f;
            yield return Until(() => crab.special.phase.Value != 5, 6f);
            Check(hit && Time.time - dazed > 2.4f, $"rolando contra a parede ele se abre por {Time.time - dazed:0.0} s (enrolou {curled}, andou {ran:0.0} m)");
            Object.Destroy(wall);
        }

        static IEnumerator ProveSpider()
        {
            Hall(12f, 8f);
            yield return Ready(field, 0f);
            Enemy spider = Place("aranha_geodo", field + Vector3.forward * 7f, Vector3.back);
            if (spider == null) yield break;
            spider.ServerHunt(prey);
            var acts = new HashSet<byte>();
            float high = 0f;
            float snared = 0f;
            var toll = new Toll();
            yield return Track(toll, 34f, () =>
            {
                acts.Add(spider.special.phase.Value);
                high = Mathf.Max(high, spider.transform.position.y - field.y);
                if (EnemyLob.IsSnared(prey)) snared += Time.deltaTime;
            });
            Check(acts.Contains(4) && high > 2f, $"aranha sobe em parede ou teto: até {high:0.0} m, fases {string.Join(" ", acts)}");
            Check(snared > 2f, $"teia prende quem fica parado: {snared:0.0} s lento em 34 s");
            Check(toll.hits > 2 && toll.lost < 420f, $"parado contra a aranha: {toll.hits} golpes, {toll.lost:0} de dano em 34 s, maior {toll.worst:0}");
            yield return Until(() => spider.special.phase.Value == 4 && spider.transform.position.y - field.y > 1.6f, 25f);
            float before = spider.transform.position.y;
            bool perched = spider.special.phase.Value == 4;
            Shoot(spider, spider.headCenter, 34f);
            yield return Wait(1.4f);
            Check(perched && spider.special.phase.Value == 7 && before - spider.transform.position.y > 1f, $"dano na parede derruba a aranha: caiu {before - spider.transform.position.y:0.0} m, fase {spider.special.phase.Value}");
            float life = spider.health.Value;
            Shoot(spider, new Vector3(0f, 0.6f, 0f), 10f);
            Check(life - spider.health.Value > 14f, $"de barriga para cima leva mais: 10 viraram {life - spider.health.Value:0}");
            yield return Wait(3.5f);
            Check(spider.isAlive && spider.special.phase.Value != 7, "aranha se levanta depois da queda");
            Strike();
            yield return Wait(0.3f);
        }

        static IEnumerator ProveBats()
        {
            Hall(12f, 8f);
            yield return Ready(field + Vector3.back * 9f, 0f);
            var colony = new List<Enemy>();
            for (int i = 0; i < 4; i++) colony.Add(Place("morcego_lume", field + new Vector3((i - 1.5f) * 1.4f, 0f, 5f + i % 2), Vector3.back));
            yield return Wait(1f);
            int hung = 0;
            float roof = field.y + 8f;
            foreach (Enemy bat in colony) if (bat.special.phase.Value == 1 && Mathf.Abs(roof - bat.transform.position.y - 0.98f) < 0.3f) hung++;
            Check(hung == 4, $"colônia pendurada no teto de verdade: {hung} de 4");
            foreach (Enemy bat in colony) bat.aggroRange = 0f;
            yield return Wait(2f);
            int calm = 0;
            foreach (Enemy bat in colony) if (bat.special.phase.Value == 1) calm++;
            Check(calm == 4, $"de longe eles não acordam: {calm} de 4 dormindo");
            foreach (Enemy bat in colony) bat.aggroRange = 26f;
            prey.ServerTeleport(field + new Vector3(0f, 0.2f, 5f), 0f);
            var acts = new HashSet<byte>();
            int dropped = 0;
            var falling = new HashSet<Enemy>();
            float worst = 0f;
            var toll = new Toll();
            yield return Track(toll, 26f, () =>
            {
                foreach (Enemy bat in colony)
                {
                    byte act = bat.special.phase.Value;
                    acts.Add(act);
                    if (act == 3 && falling.Add(bat)) dropped++;
                    if (act != 3) falling.Remove(bat);
                    worst = Mathf.Max(worst, bat.transform.position.y - field.y);
                }
            });
            Check(dropped >= 4, $"passar embaixo solta a colônia: {dropped} quedas em 26 s");
            Check(acts.Contains(5) && acts.Contains(6), $"morcegos também mordem e voltam ao teto: fases {string.Join(" ", acts)}");
            Check(toll.hits > 3 && toll.lost < 460f, $"parado contra quatro morcegos: {toll.hits} golpes, {toll.lost:0} de dano em 26 s, maior {toll.worst:0}");
            Check(worst < 8.6f, $"nenhum morcego atravessa o teto: até {worst:0.0} m");
            Strike();
            yield return Wait(0.3f);
            yield return Ready(field, 0f);
            Enemy lone = Place("morcego_lume", field + Vector3.forward * 9f, Vector3.back);
            lone.ServerHunt(prey);
            acts.Clear();
            var free = new Toll();
            yield return Track(free, 18f, () => acts.Add(lone.special.phase.Value));
            Check(acts.Contains(3) && free.hits > 0, $"sem teto ele sobe e se deixa cair do mesmo jeito: {free.hits} golpes, fases {string.Join(" ", acts)}");
        }

        static IEnumerator ProveBrute()
        {
            yield return Ready(field + Vector3.forward * 16f, 180f);
            Enemy brute = Place("cogumelao", field, Vector3.forward);
            if (brute == null) yield break;
            float sight = brute.aggroRange;
            brute.aggroRange = 0f;
            brute.special.ServerStage(1);
            yield return Wait(2f);
            Check(brute.special.phase.Value == 1, "cogumelão fica sentado de longe");
            brute.aggroRange = sight;
            prey.ServerTeleport(field + new Vector3(0f, 0.2f, 4.5f), 180f);
            yield return Until(() => brute.special.phase.Value == 2, 4f);
            Check(brute.special.phase.Value == 2, "chegar perto acorda o cogumelão");
            var acts = new HashSet<byte>();
            var toll = new Toll();
            yield return Track(toll, 30f, () => acts.Add(brute.special.phase.Value));
            Check(acts.Contains(3) && acts.Contains(6), $"golpe e nuvem de esporos em 30 s: fases {string.Join(" ", acts)}");
            Check(toll.hits > 3 && toll.lost < 640f, $"parado contra o cogumelão: {toll.hits} golpes, {toll.lost:0} de dano em 30 s, maior {toll.worst:0}");
            yield return Ready(field + Vector3.forward * 13f, 180f);
            brute = Place("cogumelao", field, Vector3.forward);
            brute.special.ServerStage(0);
            brute.moveSpeed = 0.01f;
            brute.ServerHunt(prey);
            acts.Clear();
            var far = new Toll();
            yield return Track(far, 14f, () => acts.Add(brute.special.phase.Value));
            Check(acts.Contains(7) && far.hits > 0, $"de longe ele arremessa: {far.hits} golpes, {far.lost:0} de dano em 14 s");
            yield return Until(() => brute.special.phase.Value == 0, 4f);
            Shoot(brute, new Vector3(0f, 1.2f, 0.4f), 112f);
            Check(brute.special.phase.Value == 8, $"dano pesado faz cambalear (fase {brute.special.phase.Value})");
        }

        static IEnumerator ProveHealer()
        {
            yield return Ready(field + Vector3.forward * 16f, 180f);
            Enemy brute = Place("cogumelao", field, Vector3.forward);
            Enemy healer = Place("fungo_curandeiro", field + new Vector3(0f, 0f, -7f), Vector3.forward);
            if (healer == null || brute == null) yield break;
            Calm(brute);
            Calm(healer);
            brute.special.ServerStage(1);
            brute.enabled = false;
            yield return Wait(0.5f);
            brute.health.Value = 150f;
            yield return Until(() => healer.special.phase.Value == 1, 6f);
            Check(healer.special.phase.Value == 1, "curandeiro liga o fio no aliado ferido");
            float before = brute.health.Value;
            yield return Wait(3f);
            float gained = brute.health.Value - before;
            Check(gained > 45f, $"cura {gained:0} de vida em 3 s");
            prey.ServerTeleport(field + new Vector3(0f, 0.2f, -3.5f), 180f);
            yield return Until(() => healer.special.phase.Value != 1, 3f);
            Check(healer.special.phase.Value != 1, "passar no meio do fio arrebenta");
            healer.aggroRange = 24f;
            healer.ServerHunt(prey);
            Vector3 origin = healer.transform.position;
            float far = 0f;
            float end = Time.time + 8f;
            bool ran = false;
            while (Time.time < end)
            {
                ran |= healer.special.phase.Value == 4;
                far = Mathf.Max(far, Planar(healer.transform.position, prey.transform.position));
                yield return null;
            }
            Check(ran && far > 7f, $"curandeiro foge de quem chega perto: até {far:0.0} m, andou {Planar(healer.transform.position, origin):0.0} m");
            yield return Until(() => healer.special.phase.Value == 1, 12f);
            bool again = healer.special.phase.Value == 1;
            if (again) Shoot(healer, new Vector3(0f, 0.5f, 0.2f), 12f);
            Check(again && healer.special.phase.Value != 1, $"volta a curar quando dá e um tiro corta o fio (curando {again}, fase {healer.special.phase.Value})");
        }

        static float Planar(Vector3 a, Vector3 b) => Flat(a - b).magnitude;

        static IEnumerator ProveDigger()
        {
            yield return Ready(field, 0f);
            var gang = new List<Enemy>();
            for (int i = 0; i < 3; i++) gang.Add(Place("escavador", field + new Vector3((i - 1) * 4f, 0f, 14f), Vector3.back));
            if (gang[0] == null) yield break;
            foreach (Enemy one in gang) one.ServerHunt(prey);
            var toll = new Toll();
            var weapons = new HashSet<string>();
            foreach (Enemy one in gang) weapons.Add(one.gun != null && one.gun.item != null ? one.gun.item.id : "nenhuma");
            yield return Track(toll, 16f);
            Check(toll.hits > 2, $"três escavadores: {toll.hits} golpes, {toll.lost:0} de dano em 16 s, armas {string.Join(" ", weapons)}");
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.layer = Layers.world;
            wall.transform.position = field + new Vector3(0f, 1f, 2.4f);
            wall.transform.localScale = new Vector3(9f, 2.4f, 0.6f);
            Physics.SyncTransforms();
            Clear();
            yield return Ready(field, 0f);
            Enemy bomber = Place("escavador", field + Vector3.forward * 13f, Vector3.back);
            bomber.moveSpeed = 0.01f;
            bomber.ServerHunt(prey);
            var digger = (EnemyBehaviourDigger)bomber.special;
            digger.throwPause = new Vector2(3f, 4f);
            bool threw = false;
            var blast = new Toll();
            yield return Track(blast, 24f, () =>
            {
                threw |= bomber.special.phase.Value == 1;
                bomber.ServerHunt(prey);
            });
            Check(threw, "escavador joga dinamite em quem se esconde");
            Check(blast.hits > 0, $"dinamite alcança atrás da mureta: {blast.hits} golpes, {blast.lost:0} de dano, maior {blast.worst:0}");
            Object.Destroy(wall);
        }

        static void OnTelegraph(BossTelegraphData data) => threats.Add(new Threat { data = data, until = Time.time + data.seconds + data.linger + 0.12f });

        static bool Danger(Vector3 point, float pad)
        {
            float now = Time.time;
            for (int i = threats.Count - 1; i >= 0; i--)
            {
                if (now > threats[i].until)
                {
                    threats.RemoveAt(i);
                    continue;
                }
                BossTelegraphData data = threats[i].data;
                if (Mathf.Abs(data.origin.y - point.y) > 4f) continue;
                if (data.shape != BossTelegraphShape.Line)
                {
                    if (Planar(point, data.origin) < data.size + pad) return true;
                    continue;
                }
                Vector3 way = Flat(data.target - data.origin);
                Vector3 off = Flat(point - data.origin);
                float along = Mathf.Clamp(Vector3.Dot(off, way.normalized), 0f, way.magnitude);
                if ((off - way.normalized * along).magnitude < data.size * 0.5f + pad) return true;
            }
            return false;
        }

        static IEnumerator Fights()
        {
            prey = player;
            Quiet();
            field = FlatGround();
            ahead = Vector3.forward;
            right = Vector3.right;
            BossFx.telegraphShown += OnTelegraph;
            string gun = Option("-bcArma") ?? "fuzil_ak";
            DebugCheats.Give(player, gun, 1);
            yield return Wait(1f);
            GameInput.SimulatePress(GameButton.Hotbar1);
            yield return Wait(1f);
            Hall(14f, 8f);
            int[] sizes = { 1, 3 };
            foreach (string id in ids)
            {
                if (!Wanted(id)) continue;
                foreach (int size in sizes)
                {
                    int count = id == "morcego_lume" ? size + 1 : size;
                    yield return Fight(id, count, true);
                    if (Has("-bcParado")) yield return Fight(id, count, false);
                }
            }
            if (Wanted("mistura")) yield return Fight("mistura", 4, true);
            BossFx.telegraphShown -= OnTelegraph;
            GameInput.simulatedMove = Vector2.zero;
            Strike();
        }

        static IEnumerator Fight(string id, int count, bool dodges)
        {
            yield return Ready(field + Vector3.back * 8f, 0f);
            player.vitals.godMode = false;
            threats.Clear();
            shots = 0;
            var gang = new List<Enemy>();
            string[] mixed = { "cristalino", "fungo_curandeiro", "cogumelao", "morcego_lume", "aranha_geodo" };
            for (int i = 0; i < count; i++)
            {
                Enemy enemy = Place(id == "mistura" ? mixed[i % mixed.Length] : id, field + new Vector3((i - (count - 1) * 0.5f) * 2.6f, 0f, 6f), Vector3.back);
                if (enemy == null) yield break;
                gang.Add(enemy);
            }
            foreach (Enemy enemy in gang) enemy.ServerHunt(player);
            var toll = new Toll();
            toll.Begin();
            float began = Time.time;
            float limit = began + 48f;
            int alive = count;
            while (alive > 0 && Time.time < limit)
            {
                toll.Tick();
                alive = 0;
                foreach (Enemy enemy in gang) if (enemy != null && enemy.isAlive) alive++;
                Play(gang, dodges);
                yield return null;
            }
            GameInput.simulatedMove = Vector2.zero;
            GameInput.simulatedSprint = false;
            float took = Time.time - began;
            pilot.Note($"LUTA {id} x{count} {(dodges ? "desviando" : "parado")}: {(alive == 0 ? "venceu" : "sobraram " + alive)} em {took:0} s, {shots} tiros, {toll.hits} golpes, {toll.lost:0} de dano ({toll.lost / Mathf.Max(1f, took):0.0} por s), maior {toll.worst:0}");
            yield return Wait(0.5f);
        }

        static void Play(List<Enemy> gang, bool dodges)
        {
            Vector3 feet = player.transform.position;
            Enemy goal = null;
            float best = float.MaxValue;
            foreach (Enemy enemy in gang)
            {
                if (enemy == null || !enemy.isAlive) continue;
                float weight = Vector3.Distance(enemy.center, feet) * (enemy.enemyId == "fungo_curandeiro" ? 0.45f : 1f);
                if (Physics.Linecast(feet + Vector3.up * 1.6f, enemy.center, Layers.worldMask, QueryTriggerInteraction.Ignore)) weight += 25f;
                if (weight >= best) continue;
                best = weight;
                goal = enemy;
            }
            if (goal == null || player.cameraRig == null) return;
            Vector3 move = Vector3.zero;
            bool danger = Danger(feet, 0.45f);
            strafeTimer -= Time.deltaTime;
            if (strafeTimer <= 0f)
            {
                strafeTimer = Random.Range(1.4f, 3.2f);
                strafe = -strafe;
            }
            if (dodges)
            {
                Vector3 offset = Flat(feet - goal.transform.position);
                Vector3 radial = offset.sqrMagnitude > 0.01f ? offset.normalized : Vector3.back;
                move = Vector3.Cross(Vector3.up, radial) * (strafe * 0.7f) + radial * Mathf.Clamp((8.5f - offset.magnitude) / 4f, -1f, 1f);
                Vector3 home = Flat(field - feet);
                if (home.magnitude > 10f) move += home.normalized * 1.6f;
                move = move.normalized;
                if (danger || Danger(feet + move * 1.1f, 0.4f)) move = Exit(feet, move);
            }
            Transform view = player.cameraRig.worldCamera.transform;
            Vector3 aim = goal.special is EnemyBehaviourGeodeCrawler ? goal.transform.TransformPoint(goal.headCenter) : goal.center;
            Vector3 toward = aim - view.position;
            float wobble = (Mathf.PerlinNoise(Time.time * 0.9f, 3.1f) - 0.5f) * 5f;
            float yaw = Mathf.DeltaAngle(player.motor.yaw, Mathf.Atan2(toward.x, toward.z) * Mathf.Rad2Deg + wobble);
            float pitch = Mathf.Asin(Mathf.Clamp(toward.normalized.y, -1f, 1f)) * Mathf.Rad2Deg + player.motor.pitch;
            float step = 1f - Mathf.Exp(-9f * Time.deltaTime);
            player.motor.AddRecoil(pitch * step, yaw * step);
            Vector3 local = Quaternion.Euler(0f, -player.motor.yaw, 0f) * move;
            GameInput.simulatedMove = new Vector2(local.x, local.z);
            GameInput.simulatedSprint = danger && local.z > 0.3f;
            if (Mathf.Abs(yaw) > 5f || Mathf.Abs(pitch) > 5f || player.weapon == null || player.weapon.isReloading || Time.time < nextShot) return;
            nextShot = Time.time + Random.Range(0.26f, 0.42f);
            GameInput.simulatedFireFrame = Time.frameCount;
            if (player.weapon.ammoInMagazine > 0) shots++;
            else GameInput.SimulatePress(GameButton.Reload);
            if (player.weapon.ammoInReserve < 40) DebugCheats.Give(player, "municao_762", 120);
        }

        static Vector3 Exit(Vector3 feet, Vector3 fallback)
        {
            Vector3 best = Danger(feet, 0.45f) ? fallback : Vector3.zero;
            float cost = float.MaxValue;
            for (int i = 0; i < 20; i++)
            {
                Vector3 way = Quaternion.Euler(0f, i * 18f, 0f) * Vector3.forward;
                for (float reach = 0.8f; reach <= 9f && reach < cost; reach += 0.8f)
                {
                    if (Physics.SphereCast(feet + Vector3.up, 0.35f, way, out _, reach, Layers.groundMask, QueryTriggerInteraction.Ignore)) break;
                    if (Danger(feet + way * reach, 0.5f)) continue;
                    cost = reach;
                    best = way;
                    break;
                }
            }
            return best;
        }
    }
}
