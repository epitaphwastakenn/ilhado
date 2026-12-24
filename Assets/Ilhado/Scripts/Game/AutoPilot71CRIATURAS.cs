using System.Collections;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot71CRIATURAS
    {
        const float n2 = -8.85f;
        const float t0 = 0.15f;
        const float s1 = -4.4f;
        const float s2 = -8.6f;
        const float l1 = -5f;
        const float l2 = -10f;
        const float l3 = -15f;

        sealed class Aim
        {
            public int rays;
            public int crits;
            public int hits;
            public float drift;
        }

        static AutoPilot pilot;
        static PlayerAgent player;
        static bool running;
        static int good;
        static int bad;
        static float taken;
        static bool nursing;
        static int blows;
        static readonly Dictionary<string, Vector3> rests = new Dictionary<string, Vector3>();

        internal static void Register()
        {
            pilot = null;
            player = null;
            running = false;
            nursing = true;
            good = 0;
            bad = 0;
            taken = 0f;
            blows = 0;
            rests.Clear();
            AutoPilot.RegisterMode("criaturasRev", (current, agent, t) => Drive(current, agent, t, Game.isHost ? Whole() : Look()));
            AutoPilot.ShareMode("criaturasRev");
            AutoPilot.RegisterMode("criaturasRede", (current, agent, t) => Drive(current, agent, t, Safe(Game.isHost ? Share() : Look())));
            AutoPilot.ShareMode("criaturasRede");
        }

        static void Drive(AutoPilot current, PlayerAgent agent, float t, IEnumerator script)
        {
            if (t < 2f || running) return;
            running = true;
            pilot = current;
            player = agent;
            pilot.Once("timeout");
            GameEvents.localDamaged += Feel;
            if (Game.isHost) current.StartCoroutine(Nurse());
            current.StartCoroutine(script);
        }

        static IEnumerator Nurse()
        {
            while (Game.isHost && player != null && player.vitals != null)
            {
                if (nursing && player.isAlive) player.vitals.health.Value = player.vitals.maxHealth;
                else if (nursing) Game.session.RespawnPlayer(player, false);
                yield return null;
            }
        }

        static void Feel(DamageInfo info)
        {
            if (info.attackerKind != AttackerKind.Enemy) return;
            taken += info.amount;
            blows++;
        }

        static void Check(bool condition, string text)
        {
            if (condition) good++;
            else bad++;
            pilot.Note((condition ? "OK " : "FALHA ") + text);
        }

        static WaitForSeconds Wait(float seconds) => new WaitForSeconds(seconds);

        static Vector3 Flat(Vector3 value) => new Vector3(value.x, 0f, value.z);

        static Vector3 At(float x, float y, float z) => Deadzone.World(new Vector3(x, y, z));

        static void Quiet()
        {
            foreach (EnemyCamp camp in Object.FindObjectsByType<EnemyCamp>()) camp.enabled = false;
            foreach (DeadzoneHorde horde in Object.FindObjectsByType<DeadzoneHorde>()) horde.enabled = false;
            Game.enemies.roamerInterval = 100000f;
            Game.enemies.roamerFirstDelay = 100000f;
            Clear();
        }

        static void Clear()
        {
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = all.Count - 1; i >= 0; i--) if (i < all.Count && all[i] != null && all[i].IsSpawned) all[i].NetworkObject.Despawn(true);
        }

        static IEnumerator Stand(Vector3 feet, Vector3 toward)
        {
            Vector3 way = Flat(toward - feet);
            player.motor.Teleport(feet + Vector3.up * 0.12f, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
            yield return Wait(0.35f);
        }

        static Enemy Place(string id, Vector3 feet, Vector3 toward, bool hunts = true)
        {
            Enemy enemy = Game.enemies.ServerSpawn(id, feet + Vector3.up * 0.05f, 1f, true);
            if (enemy == null)
            {
                Check(false, "sem prefab: " + id);
                return null;
            }
            if (enemy.special is EnemyBehaviourDrowned || enemy.special is EnemyBehaviourDrillCrab || enemy.special is EnemyBehaviourLure || enemy.special is EnemyBehaviourZombie) enemy.special.ServerStage(0);
            enemy.ServerFace(toward - feet);
            enemy.leashRange = 0f;
            if (hunts)
            {
                enemy.ServerHunt(player);
                enemy.Pursue(player);
            }
            return enemy;
        }

        static IEnumerator NavReady(Vector3 point)
        {
            EnemyNav nav = Game.enemies.nav;
            nav.Ready(point, 0);
            nav.Ready(point, 1);
            nav.Ready(point, 2);
            for (float until = Time.time + 45f; Time.time < until && !(nav.idle && nav.Ready(point, 0) && nav.Ready(point, 2));) yield return null;
        }

        static bool Mark(Enemy enemy, out Vector3 spot, out string name)
        {
            spot = Vector3.zero;
            name = "cabeça";
            int act = enemy.special.phase.Value & 15;
            switch (enemy.enemyId)
            {
                case "alce_mutante":
                    spot = enemy.GetComponent<BeastBody>().Bone("cabeca").TransformPoint(new Vector3(0f, -0.04f, 0.2f));
                    return true;
                case "liquidador":
                    spot = enemy.GetComponent<BeastBody>().Bone("cabeca").TransformPoint(new Vector3(0f, 0.23f, 0.12f));
                    return true;
                case "urso_mutante":
                    bool vent = act == 6;
                    name = vent ? "fornalha" : "cabeça";
                    spot = vent ? enemy.GetComponent<BeastBody>().Bone("peito").TransformPoint(new Vector3(0f, 0.53f, -0.09f)) : enemy.GetComponent<BeastBody>().Bone("cabeca").TransformPoint(new Vector3(0f, -0.03f, 0.25f));
                    return true;
                case "lobo_mutante":
                    spot = enemy.GetComponent<BeastBody>().Bone("cabecaA").TransformPoint(new Vector3(-0.03f, -0.02f, 0.2f));
                    return true;
                case "lanterna":
                    var lure = (EnemyBehaviourLure)enemy.special;
                    bool lit = act == 1 || act == 5;
                    name = lit ? "lâmpada" : "cabeça";
                    spot = lit ? lure.lamp.position : enemy.GetComponent<UndeadBody>().head.TransformPoint(new Vector3(0f, 0.25f, 0.1f));
                    return true;
                case "parasita":
                    spot = ((EnemyBehaviourParasite)enemy.special).mouth.position;
                    return act != 3;
                case "cientista":
                    var host = (EnemyBehaviourHost)enemy.special;
                    name = "flor";
                    spot = host.bloom.TransformPoint(host.bloomForward);
                    return true;
                case "vidente":
                    name = "olho";
                    spot = ((EnemyBehaviourSeer)enemy.special).orb.position;
                    return act != 3 && act != 4;
                case "couracado":
                    name = "bolsas";
                    spot = ((EnemyBehaviourBulwark)enemy.special).sacs[0].position;
                    return true;
                case "caranguejo_broca":
                    return false;
                case "corvos_mutantes":
                    return false;
                case "mergulhador":
                    name = "janela";
                    spot = enemy.GetComponent<UndeadBody>().head.TransformPoint(new Vector3(0f, 0.31f, 0.3f));
                    return true;
            }
            UndeadBody body = enemy.GetComponent<UndeadBody>();
            if (body == null || body.weakSpot != null) return false;
            spot = body.head.TransformPoint(new Vector3(0f, 0.25f, 0.02f));
            return true;
        }

        static void Sight(Enemy enemy, Dictionary<string, Aim> book)
        {
            if (enemy == null || !enemy.isAlive || !Mark(enemy, out Vector3 spot, out string name)) return;
            if (!Application.isBatchMode && enemy.TryGetComponent(out BeastBody beast) && beast.shown != null && !beast.shown.isVisible) return;
            if (!rests.ContainsKey(enemy.enemyId)) rests[enemy.enemyId] = Game.enemies.PrefabFor(enemy.enemyId).GetComponent<Enemy>().headCenter;
            string key = name + " fase " + (enemy.special.phase.Value & 15);
            if (!book.TryGetValue(key, out Aim aim)) book[key] = aim = new Aim();
            float turn = name == "fornalha" ? 70f : name == "bolsas" ? 180f : 25f;
            Vector3 eye = enemy.transform.position + Quaternion.Euler(0f, turn, 0f) * enemy.transform.forward * 4.5f + Vector3.up * (name == "fornalha" ? 2f : 1.6f);
            aim.rays++;
            aim.drift += Vector3.Distance(spot, enemy.transform.TransformPoint(rests[enemy.enemyId]));
            Physics.SyncTransforms();
            if (!FirstHit(eye, (spot - eye).normalized, out RaycastHit hit) || hit.collider.GetComponentInParent<Enemy>() != enemy) return;
            aim.hits++;
            if (enemy.IsHeadshot(hit.point)) aim.crits++;
        }

        static bool FirstHit(Vector3 eye, Vector3 way, out RaycastHit hit)
        {
            RaycastHit[] hits = Physics.RaycastAll(eye, way, 7f, Layers.enemyMask, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            for (int i = 0; i < hits.Length; i++)
            {
                hit = hits[i];
                if (!Enemy.IsOuterFrame(hits, i, hits.Length)) return true;
            }
            hit = default;
            return false;
        }

        static void Tell(string id, Dictionary<string, Aim> book)
        {
            foreach (KeyValuePair<string, Aim> pair in book)
            {
                Aim aim = pair.Value;
                if (aim.rays < 12) continue;
                float share = aim.crits / (float)aim.rays;
                Check(share > 0.75f, $"{id}: mirar na {pair.Key} acerta o ponto fraco em {share * 100f:0}% ({aim.hits * 100 / aim.rays}% acertam o corpo; o ponto parado do modelo ficaria a {aim.drift / aim.rays:0.00} m)");
            }
        }

        static bool Buried(Enemy enemy)
        {
            if (enemy.special is EnemyBehaviourCrowFlock || enemy.height < 1f) return Physics.CheckSphere(enemy.center, 0.25f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore);
            Vector3 low = enemy.transform.position + Vector3.up * 0.7f;
            return Physics.CheckCapsule(low, low + Vector3.up * 0.6f, 0.3f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore);
        }

        static IEnumerator Fight(string id, int count, Vector3 spot, Vector3 from, float seconds)
        {
            Clear();
            yield return Stand(spot, from);
            yield return NavReady(from);
            var pack = new List<Enemy>();
            for (int i = 0; i < count; i++)
            {
                Enemy one = Place(id, DeadzoneHorde.SpotNear(from, count > 1 ? 2f : 0.6f), spot);
                if (one == null) yield break;
                pack.Add(one);
            }
            var book = new Dictionary<string, Aim>();
            float began = Time.time;
            float first = -1f;
            float walled = 0f;
            float far = 0f;
            float stuck = 0f;
            taken = 0f;
            blows = 0;
            while (Time.time < began + seconds)
            {
                player.vitals.health.Value = player.vitals.maxHealth;
                if (first < 0f && blows > 0) first = Time.time - began;
                far = Mathf.Max(far, Flat(player.transform.position - spot).magnitude);
                if (Flat(player.transform.position - spot).magnitude > 5f) player.motor.Teleport(spot + Vector3.up * 0.12f, player.transform.eulerAngles.y);
                foreach (Enemy one in pack)
                {
                    if (one == null || !one.isAlive) continue;
                    Sight(one, book);
                    if (Buried(one)) walled += Time.deltaTime;
                    stuck = Mathf.Max(stuck, one.stuckSeconds);
                }
                yield return null;
            }
            pilot.Note($"{id} x{count}: {taken:0} de dano em {seconds:0} s ({taken / seconds:0.0} por segundo), {blows} golpes, primeiro em {first:0.0} s, empurrado até {far:0.0} m, preso {stuck:0.0} s");
            Check(blows > 0 && walled < 0.5f, $"{id} luta na sala: acerta e não termina golpe dentro da parede ({walled:0.0} s)");
            Tell(id, book);
        }

        static IEnumerator Through(string id, Vector3 mine, Vector3 theirs, params int[] stages)
        {
            Clear();
            yield return Stand(mine, theirs);
            taken = 0f;
            bool walled = true;
            foreach (int stage in stages)
            {
                Clear();
                Enemy enemy = Place(id, theirs, mine);
                if (enemy == null) yield break;
                yield return null;
                walled &= player.isAlive && !enemy.Reaches(player);
                enemy.FaceNow(mine - theirs);
                enemy.special.ServerStage((byte)stage);
                for (float until = Time.time + 2.4f; Time.time < until;)
                {
                    if (Flat(enemy.transform.position - theirs).magnitude > 1.2f) enemy.Relocate(theirs + Vector3.up * 0.05f);
                    enemy.FaceNow(mine - theirs);
                    yield return null;
                }
            }
            Check(taken <= 0f && walled, $"{id} não fere através da parede, a {Flat(mine - theirs).magnitude:0.0} m (parede no meio: {walled}): {taken:0} de dano nos golpes {string.Join(" ", stages)}");
        }

        static IEnumerator Chase(string id, Vector3 from, Vector3 to, float seconds, string text, bool fits = true)
        {
            Clear();
            yield return Stand(to, from);
            yield return NavReady(from);
            Enemy enemy = Place(id, from, to);
            if (enemy == null) yield break;
            float nearest = float.MaxValue;
            float began = Time.time;
            while (Time.time < began + seconds && nearest > 3.6f)
            {
                player.vitals.health.Value = player.vitals.maxHealth;
                if (Flat(player.transform.position - to).magnitude > 1.5f) player.motor.Teleport(to + Vector3.up * 0.12f, 0f);
                nearest = Mathf.Min(nearest, Vector3.Distance(enemy.transform.position, player.transform.position));
                yield return null;
            }
            Vector3 stop = Quaternion.Euler(0f, -Deadzone.yaw, 0f) * (enemy.transform.position - Deadzone.center);
            bool waits = enemy.currentRoute == NavRoute.Partial && enemy.velocity.magnitude < 0.6f;
            Check(fits ? nearest <= 3.6f : waits, $"{id} {text}: chegou a {nearest:0.0} m em {Time.time - began:0.0} s, parou em {stop:0.0}, {enemy.Describe()}");
        }

        static IEnumerator Safe(IEnumerator script)
        {
            var stack = new Stack<IEnumerator>();
            stack.Push(script);
            while (stack.Count > 0)
            {
                object current = null;
                bool moved = false;
                try
                {
                    moved = stack.Peek().MoveNext();
                    if (moved) current = stack.Peek().Current;
                }
                catch (System.Exception error)
                {
                    Debug.LogException(error);
                    Check(false, "erro no roteiro: " + error.Message);
                    yield break;
                }
                if (!moved) stack.Pop();
                else if (current is IEnumerator inner) stack.Push(inner);
                else yield return current;
            }
        }

        static IEnumerator Whole()
        {
            player.vitals.godMode = false;
            Quiet();
            IEnumerator steps = Deadzone.biome == Biome.Tundra ? Tundra() : Deadzone.biome == Biome.Desert ? Desert() : Island();
            while (steps.MoveNext()) if (steps.Current is IEnumerator step) yield return Safe(step);
            Clear();
            pilot.Note($"CRIATURAS total: {good} OK, {bad} FALHA");
            yield return Wait(1f);
            pilot.Leave();
        }

        static IEnumerator Tundra()
        {
            yield return Fight("zumbi", 2, At(1f, t0, 12.5f), At(10f, t0, 12.5f), 10f);
            yield return Fight("zumbi_corredor", 1, At(1f, t0, 12.5f), At(10f, t0, 12.5f), 8f);
            yield return Fight("zumbi_inchado", 1, At(1f, t0, 12.5f), At(9f, t0, 12.5f), 10f);
            yield return Fight("lobo_mutante", 3, At(1f, t0, 12.5f), At(10f, t0, 12.5f), 16f);
            yield return Fight("corvos_mutantes", 1, At(1f, t0, 12.5f), At(9f, t0, 12.5f), 14f);
            yield return Fight("liquidador", 1, At(1f, t0, 12.5f), At(8f, t0, 12.5f), 12f);
            yield return Fight("alce_mutante", 1, At(-12.8f, t0, -2f), At(-12.8f, t0, -13f), 16f);
            yield return Fight("urso_mutante", 1, At(-14f, n2, 6f), At(-14f, n2, -1f), 28f);
            yield return Fight("mutante_brutal", 1, At(-12.8f, t0, -2f), At(-12.8f, t0, -13f), 14f);
            Vector3 back = At(-15.3f, t0, -5f);
            Vector3 start = At(-4.5f, t0, -5f);
            yield return Crash("alce_mutante", back, start, 1, 2, 3);
            yield return Crash("mutante_brutal", back, start, 3, 4, 5);
            yield return Chase("urso_mutante", At(-14f, n2, 0f), At(-10.5f, n2, -8f), 14f, "sai pela porta de 2,2 m para a galeria");
            yield return Chase("urso_mutante", At(-14f, n2, 6f), At(-27.7f, n2, 9.6f), 12f, "não cabe na porta de 1,6 m da escada e espera na sala dele", false);
            yield return Chase("mutante_brutal", At(-19f, t0, 6f), At(-19f, t0, 13f), 12f, "passa a porta de 2,2 m para o corredor");
            yield return Chase("mergulhador", At(-19f, t0, 6f), At(-19f, t0, 13f), 12f, "passa a porta de 2,2 m para o corredor");
            Vector3 room = At(-5.2f, t0, 10.1f);
            Vector3 hall = At(-5.2f, t0, 11.75f);
            yield return Through("lobo_mutante", room, hall, 5);
            yield return Through("alce_mutante", room, hall, 4, 5, 1);
            yield return Through("liquidador", room, hall, 3, 1);
            yield return Through("urso_mutante", room, hall, 2, 3, 4);
            yield return Through("mutante_brutal", room, hall, 1, 3, 7);
            yield return Through("caranguejo_broca", room, hall, 4, 6);
            yield return Through("mergulhador", room, hall, 1, 3, 4);
            yield return Corpse("lobo_mutante", At(1f, t0, 12.5f), At(7f, t0, 12.5f), 3);
            yield return CleanRoom(At(21f, t0, 8.4f), At(21f, t0, 12.5f), At(26.5f, t0, 8.4f), At(21f, t0, 10.85f), "lobo_mutante", "zumbi", "corvos_mutantes", "mutante_brutal");
            yield return SecretRoom();
            yield return AutoPilot71ZONA.Reach(pilot, player);
        }

        static IEnumerator Desert()
        {
            yield return Fight("parasita", 3, At(15.3f, l1, -14f), At(15.3f, l1, -6f), 18f);
            yield return Fight("cientista", 2, At(15.3f, l1, -14f), At(15.3f, l1, -6f), 16f);
            yield return Fight("vidente", 1, At(15.3f, l1, -14f), At(15.3f, l1, -5f), 18f);
            yield return Fight("couracado", 1, At(-6f, l3, -17f), At(3f, l3, -25f), 26f);
            yield return Fight("urso_mutante", 1, At(-6f, l3, -17f), At(3f, l3, -25f), 26f);
            yield return Fight("lobo_mutante", 3, At(15.3f, l1, -14f), At(15.3f, l1, -6f), 12f);
            yield return Fight("corvos_mutantes", 1, At(15.3f, l1, -14f), At(15.3f, l1, -6f), 14f);
            yield return Fight("zumbi_inchado", 1, At(15.3f, l1, -14f), At(15.3f, l1, -7f), 8f);
            yield return Fight("liquidador", 1, At(15.3f, l1, -14f), At(15.3f, l1, -9f), 9f);
            yield return Fight("mutante_brutal", 1, At(15.3f, l1, -14f), At(15.3f, l1, -8f), 9f);
            yield return Chase("corvos_mutantes", At(20f, l1, -17f), At(15.3f, l1, -11f), 12f, "passam a porta de 2,4 m de altura");
            yield return Crash("couracado", At(15.3f, l1, -35.3f), At(15.3f, l1, -26f), 2, 3, 4);
            yield return Chase("couracado", At(15.3f, l1, -12f), At(20f, l1, -17f), 16f, "passa a porta de 1,8 m para a contenção");
            yield return Chase("cientista", At(9f, l2, 2.6f), At(9f, l1, 2.6f), 30f, "sobe a escada leste de um andar para o outro");
            Vector3 room = At(18f, l1, -20f);
            Vector3 hall = At(16.2f, l1, -20f);
            yield return Through("couracado", room, hall, 1, 2, 5);
            yield return Through("vidente", room, hall, 6, 1);
            yield return Through("cientista", room, hall, 1);
            yield return Through("lobo_mutante", room, hall, 5);
            yield return Through("alce_mutante", room, hall, 4, 5, 1);
            yield return Through("liquidador", room, hall, 3, 1);
            yield return Through("urso_mutante", room, hall, 2, 3, 4);
            yield return Through("mutante_brutal", room, hall, 1, 3, 7);
            yield return Through("caranguejo_broca", room, hall, 4, 6);
            yield return Through("mergulhador", room, hall, 1, 3, 4);
            yield return Corpse("lobo_mutante", At(15.3f, l1, -14f), At(15.3f, l1, -8f), 3);
            yield return Corpse("parasita", At(15.3f, l1, -14f), At(15.3f, l1, -9f), 3);
            yield return Shed();
            yield return CleanRoom(At(0f, l1, 5.4f), At(0f, l1, 9.6f), At(0f, l1, -0.6f), At(0f, l1, 7.8f), "parasita", "cientista", "vidente", "couracado");
            yield return SecretRoom();
            yield return AutoPilot71ZONA.Reach(pilot, player);
        }

        static IEnumerator Corpse(string id, Vector3 spot, Vector3 from, int stage)
        {
            Clear();
            yield return Stand(spot, from);
            Enemy enemy = Place(id, from, spot);
            float until = Time.time + 16f;
            float lift = 0f;
            while (Time.time < until)
            {
                player.vitals.health.Value = player.vitals.maxHealth;
                lift = Above(enemy);
                if ((enemy.special.phase.Value & 15) == stage && lift > 0.3f) break;
                yield return null;
            }
            bool caught = (enemy.special.phase.Value & 15) == stage && lift > 0.3f;
            enemy.ServerKill();
            yield return Wait(1f);
            Check(caught && Above(enemy) < 0.08f, $"{id} morto no ar, a {lift:0.00} m do chão: o corpo cai e fica a {Above(enemy):0.00} m");
        }

        static float Above(Enemy enemy) => Physics.Raycast(enemy.transform.position + Vector3.up * 0.3f, Vector3.down, out RaycastHit hit, 12f, Layers.groundMask, QueryTriggerInteraction.Ignore) ? hit.distance - 0.3f : 99f;

        static IEnumerator Shed()
        {
            Clear();
            Vector3 outside = At(0f, l1, 10.5f);
            Vector3 inside = At(0f, l1, 5.4f);
            yield return Stand(outside, At(0f, l1, 14f));
            Enemy enemy = Place("parasita", At(0f, l1, 15.5f), outside);
            for (float until = Time.time + 14f; Time.time < until && enemy.special.phase.Value != 3;)
            {
                player.vitals.health.Value = player.vitals.maxHealth;
                yield return null;
            }
            bool latched = enemy.special.phase.Value == 3;
            yield return Wait(0.5f);
            player.motor.Teleport(inside + Vector3.up * 0.12f, 180f);
            yield return Wait(1.2f);
            Check(latched && enemy.special.phase.Value != 3 && !Deadzone.Sealed(enemy.transform.position + Vector3.up * 0.3f, 0f), $"parasita grudado ({latched}) larga quem entra na sala limpa e fica do lado de fora (fase {enemy.special.phase.Value})");
        }

        static IEnumerator Crash(string id, Vector3 back, Vector3 start, int charge, int run, int stunned)
        {
            Clear();
            yield return Stand(back, start);
            Enemy enemy = Place(id, start, back);
            if (enemy == null) yield break;
            enemy.special.ServerStage((byte)charge);
            for (float until = Time.time + 3f; Time.time < until && (enemy.special.phase.Value & 15) != run;) yield return null;
            taken = 0f;
            float aside = 0f;
            for (float until = Time.time + 3f; Time.time < until && (enemy.special.phase.Value & 15) == run;)
            {
                player.vitals.health.Value = player.vitals.maxHealth;
                Vector3 line = Flat(back - start).normalized;
                Vector3 off = Flat(enemy.transform.position - start);
                aside = Mathf.Max(aside, (off - line * Vector3.Dot(off, line)).magnitude);
                yield return null;
            }
            Check(taken > 20f && aside < 1.5f, $"{id} investe em quem está de costas para a parede: {taken:0} de dano, desviou {aside:0.0} m, fase final {enemy.special.phase.Value & 15} (tonto é {stunned}), dentro da parede: {Buried(enemy)}");
        }

        static IEnumerator CleanRoom(Vector3 inside, Vector3 north, Vector3 east, Vector3 gate, params string[] ids)
        {
            Clear();
            yield return Stand(inside, north);
            yield return NavReady(north);
            EnemyNav nav = Game.enemies.nav;
            var corners = new Vector3[64];
            for (int size = 0; size < 1; size++)
            {
                NavRoute route = NavRoute.Busy;
                int count = 0;
                for (int i = 0; i < 12 && route == NavRoute.Busy; i++)
                {
                    route = nav.FindRoute(east, north, size, corners, out count);
                    yield return null;
                }
                int crossing = 0;
                float length = 0f;
                for (int i = 1; i < count; i++)
                {
                    length += Vector3.Distance(corners[i], corners[i - 1]);
                    for (int k = 0; k <= 10; k++) if (Deadzone.Sealed(Vector3.Lerp(corners[i - 1], corners[i], k * 0.1f) + Vector3.up * 0.3f, 0f)) crossing++;
                }
                Check(route == NavRoute.Complete && crossing == 0, $"caminho das criaturas (tamanho {size}) de um lado ao outro da sala limpa: {route}, {length:0} m, pontos dentro dela {crossing}");
            }
            var pack = new List<Enemy>();
            for (int i = 0; i < ids.Length; i++) pack.Add(Place(ids[i], north + Vector3.right * (i - 1.5f) * 1.1f, inside));
            foreach (Enemy one in pack) one.leashRange = 46f;
            WorldDoor seal = null;
            foreach (int id in Doors()) if (seal == null || Vector3.Distance(Game.pois.doorways[id].position, gate) < Vector3.Distance(seal.doorway.position, gate)) seal = Game.pois.DoorAt(id);
            taken = 0f;
            int within = 0;
            float open = 0f;
            float press = 0f;
            for (float until = Time.time + 9f; Time.time < until;)
            {
                player.vitals.health.Value = player.vitals.maxHealth;
                if (seal.state == WorldDoors.opened) open += Time.deltaTime;
                else if (Time.time >= press)
                {
                    press = Time.time + 0.5f;
                    WorldDoors.instance.ServerToggle(seal.id, player);
                }
                foreach (Enemy one in pack) if (one != null && Deadzone.Sealed(one.transform.position + Vector3.up * 0.3f, 0f)) within++;
                yield return null;
            }
            int chasing = 0;
            foreach (Enemy one in pack) if (one != null && one.target != null) chasing++;
            Check(within == 0 && taken <= 0f && chasing == 0 && open > 3f, $"sala limpa com a porta aberta {open:0.0} s: nenhuma criatura entrou ({within}), {taken:0} de dano, ainda caçando {chasing}");
            pack[1].ApplyDamage(new DamageInfo(20f, pack[1].center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
            yield return Wait(0.6f);
            Check(pack[1].isLeaving || pack[1].target == null, "tiro de dentro da sala limpa: a criatura recua em vez de ficar parada na porta");
        }

        static IEnumerable<int> Doors()
        {
            for (int i = 0; i < Game.pois.doorways.Count; i++) if (Game.pois.doorways[i].airtight) yield return i;
        }

        static IEnumerator SecretRoom()
        {
            SecretDoor door = null;
            foreach (SecretDoor one in SecretVault.instance.doorList) if (one.place.tone == "amarelo") door = one;
            Vector3 ahead = door.transform.position + door.transform.forward * 3f;
            Vector3 deep = door.transform.position - door.transform.forward * 2f;
            Clear();
            yield return Stand(door.transform.position + door.transform.forward * 1.4f, door.transform.position);
            DebugCheats.Give(player, SecretVault.CardId("amarelo"), 1);
            bool opened = SecretVault.instance.ServerOpen(door.index, player);
            yield return Wait(7f);
            yield return Stand(deep, ahead);
            yield return NavReady(ahead);
            Enemy one2 = Place("zumbi_corredor", ahead, deep);
            Enemy wolf = Place("lobo_mutante", ahead + Vector3.up * 0.1f + door.transform.right, deep);
            int within = 0;
            for (float until = Time.time + 8f; Time.time < until;)
            {
                player.vitals.health.Value = player.vitals.maxHealth;
                if (Deadzone.Sealed(one2.transform.position + Vector3.up * 0.3f, 0f) || Deadzone.Sealed(wolf.transform.position + Vector3.up * 0.3f, 0f)) within++;
                yield return null;
            }
            Check(opened && door.isOpen && within == 0, $"sala secreta aberta ({opened}, {door.isOpen}): nenhuma criatura entrou ({within})");
        }

        static IEnumerator Island()
        {
            yield return Latecomer();
            yield return Fight("afogado", 2, At(12f, s2, 12.7f), At(4f, s2, 12.7f), 16f);
            yield return Fight("lanterna", 1, At(12f, s2, 12.7f), At(4f, s2, 12.7f), 16f);
            yield return Fight("caranguejo_broca", 1, At(-28f, s2 - 0.5f, -5f), At(-28f, s2 - 0.5f, 3f), 24f);
            yield return Fight("mergulhador", 1, At(8f, s2, -18.6f), At(1f, s2, -18.6f), 20f);
            yield return Fight("mutante_brutal", 1, At(3f, t0, -24f), At(12f, t0, -24f), 12f);
            yield return Fight("zumbi_inchado", 1, At(12f, s2, 12.7f), At(5f, s2, 12.7f), 8f);
            yield return Fight("liquidador", 1, At(12f, s2, 12.7f), At(7f, s2, 12.7f), 9f);
            yield return Lamp();
            yield return Beneath();
            yield return Asleep("afogado", 4f);
            yield return Asleep("caranguejo_broca", 4f);
            yield return Asleep("zumbi", 4f);
            yield return Chase("mergulhador", At(4f, s2, -17f), At(4f, s2, -12.7f), 14f, "sai da sala de mergulho");
            yield return Chase("caranguejo_broca", At(-24.5f, s2 - 0.5f, 0f), At(-15f, s2, 0f), 14f, "sai do salão das bombas");
            yield return Deaths();
            yield return AutoPilot71ZONA.Reach(pilot, player);
        }

        static IEnumerator Latecomer()
        {
            if (Unity.Netcode.NetworkManager.Singleton.ConnectedClientsIds.Count < 2 && System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-criaturasDupla") < 0) yield break;
            Enemy crab = Game.enemies.ServerSpawn("caranguejo_broca", At(0f, t0, 24f) + Vector3.up * 0.05f, 1f, true);
            Enemy diver = Game.enemies.ServerSpawn("mergulhador", At(3f, t0, 24f) + Vector3.up * 0.05f, 1f, true);
            for (int i = 0; i < 12 && ((EnemyBehaviourSuitDiver)diver.special).glassStage < 2; i++) diver.ApplyDamage(new DamageInfo(40f, diver.center, Vector3.forward, DamageSource.Bullet, true));
            pilot.Note($"antes do convidado: caranguejo fase {crab.special.phase.Value}, vidro {((EnemyBehaviourSuitDiver)diver.special).glassStage}");
            for (float until = Time.time + 90f; Time.time < until && Game.players.Count < 2;) yield return null;
            yield return Wait(16f);
            Check(Game.players.Count == 2, "convidado entrou com as criaturas já em cena");
        }

        static IEnumerator Beneath()
        {
            Clear();
            Vector3 above = At(-2f, s1, 11.2f);
            Vector3 below = At(-2f, s2, 11.5f);
            yield return Stand(above, below + Vector3.right);
            yield return NavReady(below);
            Enemy enemy = Place("zumbi", below, above);
            float walked = 0f;
            for (float until = Time.time + 9f; Time.time < until;)
            {
                walked = Mathf.Max(walked, Flat(enemy.transform.position - below).magnitude);
                yield return null;
            }
            Check(walked > 6f, $"zumbi bem embaixo do jogador, um andar abaixo, sai para procurar a escada: andou {walked:0.0} m em 9 s, {enemy.Describe()}");
        }

        static IEnumerator Lamp()
        {
            Clear();
            Vector3 spot = At(14f, s2, 12.7f);
            Vector3 from = At(4.5f, s2, 12.7f);
            yield return Stand(spot, from);
            Enemy enemy = Place("lanterna", from, spot, false);
            enemy.aggroRange = 0f;
            enemy.special.ServerStage(1);
            var book = new Dictionary<string, Aim>();
            for (float until = Time.time + 3f; Time.time < until;)
            {
                if ((enemy.special.phase.Value & 15) == 1) Sight(enemy, book);
                yield return null;
            }
            Tell("lanterna", book);
        }

        static IEnumerator Asleep(string id, float seconds)
        {
            Clear();
            Vector3 room = At(-4f, s2, 15.6f);
            Vector3 hall = At(-4f, s2, 13.2f);
            yield return Stand(hall, room);
            Enemy enemy = Game.enemies.ServerSpawn(id, room + Vector3.up * 0.05f, 1f, true);
            if (enemy == null) yield break;
            enemy.special.ServerStage(1);
            byte first = enemy.special.phase.Value;
            yield return Wait(seconds);
            bool walled = !enemy.Reaches(player);
            Check(walled && enemy.special.phase.Value == first, $"{id} deitado não acorda com quem passa do outro lado da parede, a {Vector3.Distance(room, hall):0.0} m (parede no meio: {walled}, fase {enemy.special.phase.Value})");
        }

        static IEnumerator Deaths()
        {
            Clear();
            nursing = false;
            HudGlare.Flash(1f);
            yield return Wait(0.25f);
            float lit = HudGlare.blindness;
            player.vitals.ApplyDamage(new DamageInfo(9999f, player.transform.position, Vector3.up, DamageSource.Debug));
            yield return Wait(0.2f);
            Game.session.RespawnPlayer(player, false);
            yield return Wait(0.3f);
            nursing = true;
            Check(lit > 0.4f && player.isAlive && HudGlare.blindness <= 0f, $"clarão some com a morte e não volta ao renascer: {lit:0.00} para {HudGlare.blindness:0.00}, vivo {player.isAlive}");
        }

        static IEnumerator Share()
        {
            Quiet();
            Enemy crab = Game.enemies.ServerSpawn("caranguejo_broca", At(6f, t0, 32f) + Vector3.up * 0.05f, 1f, true);
            Enemy diver = Game.enemies.ServerSpawn("mergulhador", At(-6f, t0, 32f) + Vector3.up * 0.05f, 1f, true);
            for (int i = 0; i < 12 && ((EnemyBehaviourSuitDiver)diver.special).glassStage < 2; i++) diver.ApplyDamage(new DamageInfo(40f, diver.center, Vector3.forward, DamageSource.Bullet, true));
            pilot.Note($"antes do convidado: caranguejo fase {crab.special.phase.Value}, vidro {((EnemyBehaviourSuitDiver)diver.special).glassStage}");
            PlayerAgent guest = null;
            for (float until = Time.time + 70f; Time.time < until && guest == null;)
            {
                foreach (PlayerAgent other in Game.players) if (other != null && !other.isLocal && other.isAlive) guest = other;
                yield return null;
            }
            Check(guest != null, "convidado entrou");
            if (guest == null) yield break;
            yield return Wait(9f);
            Clear();
            player.vitals.godMode = true;
            player.motor.Teleport(At(0f, t0, 28f) + Vector3.up * 0.2f, 0f);
            Vector3 spot = At(15.3f, l1, -14f);
            Vector3 from = At(15.3f, l1, -6f);
            foreach (string id in new[] { "alce_mutante", "liquidador", "lobo_mutante", "urso_mutante", "lanterna", "afogado", "zumbi", "zumbi_inchado", "cientista", "vidente", "parasita" })
            {
                Clear();
                guest.vitals.godMode = true;
                guest.ServerTeleport(spot + Vector3.up * 0.15f, Deadzone.yaw);
                yield return Wait(2f);
                Enemy enemy = Place(id, from, spot, false);
                if (enemy == null) continue;
                enemy.ServerHunt(guest);
                enemy.Pursue(guest);
                var book = new Dictionary<string, Aim>();
                for (float until = Time.time + 9f; Time.time < until;)
                {
                    Sight(enemy, book);
                    if (enemy != null && enemy.isAlive && Mark(enemy, out Vector3 head, out string name) && Time.frameCount % 30 == 0) pilot.Note($"posicao {id} {name} fase {enemy.special.phase.Value & 15} {enemy.transform.InverseTransformPoint(head):0.00}");
                    yield return null;
                }
                Tell(id + " no convidado", book);
            }
            Clear();
            guest.vitals.godMode = false;
            Enemy last = Place("lobo_mutante", from, spot, false);
            last.ServerHunt(guest);
            Enemy grabber = Place("mergulhador", from + Vector3.forward, spot, false);
            grabber.ServerHunt(guest);
            yield return Wait(3f);
            if (guest != null && guest.isAlive) guest.vitals.ApplyDamage(new DamageInfo(9999f, guest.transform.position, Vector3.up, DamageSource.Debug));
            yield return Wait(1.5f);
            Check(last.target == null && grabber.target == null, "vítima morta: as criaturas largam o alvo");
            if (guest != null && !guest.isAlive) Game.session.RespawnPlayer(guest, false);
            for (float until = Time.time + 70f; Time.time < until && Game.players.Count > 1;)
            {
                foreach (PlayerAgent other in Game.players)
                {
                    if (other == null || other.isLocal || !other.isAlive || last.target != null) continue;
                    last.ServerHunt(other);
                    grabber.ServerHunt(other);
                }
                yield return null;
            }
            yield return Wait(3f);
            Check(Game.players.Count == 1 && last != null && last.target == null, $"convidado saiu no meio da luta: jogadores {Game.players.Count}, criatura sem alvo");
            pilot.Note($"CRIATURAS total: {good} OK, {bad} FALHA");
            yield return Wait(1f);
            pilot.Leave();
        }

        static IEnumerator Look()
        {
            float next = 0f;
            bool told = false;
            bool dug = false;
            var pictured = new HashSet<string>();
            while (true)
            {
                IReadOnlyList<Enemy> all = Game.enemies.active;
                for (int i = 0; i < all.Count; i++)
                {
                    Enemy enemy = all[i];
                    if (enemy == null || !enemy.IsSpawned || enemy.special == null) continue;
                    if (!told && enemy.special is EnemyBehaviourSuitDiver diver)
                    {
                        told = true;
                        pilot.Note($"entrou depois: vidro {diver.glassStage}, trinca à mostra {diver.cracks[1].activeSelf}");
                    }
                    if (!dug && enemy.special is EnemyBehaviourDrillCrab crab)
                    {
                        dug = true;
                        pilot.Note($"entrou depois: caranguejo fase {crab.phase.Value}, enterrado {crab.isBuried}, piso rachado à mostra {crab.mound.gameObject.activeSelf}");
                    }
                    byte act = enemy.special.phase.Value;
                    bool close = player != null && (enemy.transform.position - player.transform.position).sqrMagnitude < 20f;
                    if (act != 0 && close && enemy.isAlive && pictured.Count < 14 && !pictured.Contains(enemy.enemyId + act))
                    {
                        pictured.Add(enemy.enemyId + act);
                        pilot.Shot($"convidado_{enemy.enemyId}_{act & 15}");
                    }
                    if (Time.time < next || !Mark(enemy, out Vector3 head, out string name)) continue;
                    pilot.Note($"posicao {enemy.enemyId} {name} fase {enemy.special.phase.Value & 15} {enemy.transform.InverseTransformPoint(head):0.00}");
                }
                if (Time.time >= next) next = Time.time + 0.5f;
                yield return null;
            }
        }
    }
}
