using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot80NADIRBICHOS
    {
        static float Wound(Enemy enemy, float amount, bool precise, PlayerAgent shooter)
        {
            float before = enemy.health.Value;
            Vector3 at = precise ? enemy.transform.TransformPoint(enemy.headCenter) : enemy.center;
            Vector3 way = Flat(at - shooter.transform.position).normalized;
            enemy.ApplyDamage(new DamageInfo(amount, at, way, DamageSource.Bullet, precise).WithAttacker(AttackerKind.Player, shooter.OwnerClientId, 0));
            return before - enemy.health.Value;
        }

        static IEnumerator Fresh(PlayerAgent prey, Vector3 feet, Vector3 toward)
        {
            if (!prey.isAlive)
            {
                Game.session.RespawnPlayer(prey, false);
                yield return Until(() => prey.isAlive, 6f);
            }
            for (float end = Time.time + 12f; Time.time < end;)
            {
                yield return Stand(prey, feet, toward);
                if (Flat(prey.transform.position - feet).magnitude < 1.5f && Mathf.Abs(prey.transform.position.y - feet.y) < 1.5f) break;
            }
            yield return Until(() => !prey.vitals.isProtected, 40f);
            prey.vitals.health.Value = prey.vitals.maxHealth;
        }

        static int rays;
        static int touches;
        static int crits;
        static float nextRay;

        static Vector3 WeakSpot(Enemy enemy)
        {
            switch (enemy.special)
            {
                case EnemyBehaviourForeman foreman: return foreman.lampPoint;
                case EnemyBehaviourLightWorm worm: return worm.headPoint;
                case EnemyBehaviourEcho echo: return echo.model.head.position + echo.model.head.up * 0.13f;
                case EnemyBehaviourNadir other: return other.headBone.TransformPoint(other.headOffset);
                default: return enemy.transform.TransformPoint(enemy.headCenter);
            }
        }

        static void Sight(Enemy enemy, Vector3 eye)
        {
            if (Time.time < nextRay || enemy == null || !enemy.isAlive) return;
            nextRay = Time.time + 0.1f;
            Physics.SyncTransforms();
            Vector3 spot = WeakSpot(enemy);
            RaycastHit[] hits = Physics.RaycastAll(eye, (spot - eye).normalized, 40f, Layers.enemyMask, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            rays++;
            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i].collider.GetComponentInParent<Enemy>() != enemy || Enemy.IsOuterFrame(hits, i, hits.Length)) continue;
                touches++;
                if (enemy.IsHeadshot(hits[i].point)) crits++;
                return;
            }
        }

        static void SightStart()
        {
            rays = 0;
            touches = 0;
            crits = 0;
            nextRay = 0f;
        }

        static void SightTell(string id, float least)
        {
            if (rays < 20) return;
            Check(crits > rays * least, $"{id}: mirando no ponto fraco, {crits * 100 / rays}% dos tiros são críticos ({touches * 100 / rays}% acertam o corpo, {rays} medidas)");
        }

        static IEnumerator Phase(Enemy enemy, byte value, float limit) => Until(() => enemy == null || !enemy.IsSpawned || enemy.special.phase.Value == value, limit);

        static IEnumerator Proof()
        {
            bool pair = Has("-nbDupla");
            if (!Game.isHost)
            {
                yield return GuestSide();
                yield break;
            }
            yield return Open(false, new Vector3(0f, 0f, -5f), Vector3.zero);
            if (pair)
            {
                yield return Until(() => Guest() != null && Guest().isAlive && Guest().isIdentified, 90f);
                yield return new WaitForSeconds(5f);
            }
            nursing = false;
            PlayerAgent prey = pair ? Guest() : player;
            string who = pair ? "convidado" : "dono";
            if (pair) yield return Fresh(player, Inside(-12f, -12f), Inside(0f, 0f));
            if (Wants("mineiro_cristal")) yield return MinerProof(prey, who);
            if (Wants("verme_lume")) yield return WormProof(prey, who);
            if (Wants("eco_nadir")) yield return EchoProof(prey, who);
            if (Wants("capataz")) yield return ForemanProof(prey, who);
        }

        static IEnumerator MinerProof(PlayerAgent prey, string who)
        {
            Clear();
            yield return Fresh(prey, Inside(0f, -5f), Inside(0f, 5f));
            Enemy miner = Place("mineiro_cristal", Inside(0f, 1f), Inside(0f, -5f), prey);
            if (miner == null) yield break;
            float health = prey.vitals.health.Value;
            yield return Phase(miner, 1, 12f);
            Check(miner.special.phase.Value == 1, $"{who}: mineiro ergue a picareta");
            yield return Until(() => miner.special.phase.Value != 1, 3f);
            yield return new WaitForSeconds(0.3f);
            float lost = health - prey.vitals.health.Value;
            byte after = miner.special.phase.Value;
            Check(lost > 15f && lost < 55f, $"{who}: picareta tirou {lost:0} de vida");
            Check(after == 3 || after == 0, $"{who}: acertou, então solta a picareta (fase {after})");
            Vector3 aside = Inside(4f, -8f);
            bool stuckSeen = false;
            for (int i = 0; i < 4 && !stuckSeen; i++)
            {
                yield return Fresh(prey, Inside(i % 2 == 0 ? 0f : 4f, -6f), miner.transform.position);
                yield return Until(() => miner.special.phase.Value == 1, 9f);
                yield return new WaitForSeconds(0.7f);
                yield return Stand(prey, aside, miner.transform.position);
                yield return new WaitForSeconds(0.1f);
                stuckSeen = miner.special.phase.Value == 2;
            }
            Check(stuckSeen, $"{who}: errou o golpe e a picareta ficou presa");
            SightStart();
            for (float end = Time.time + 9f; Time.time < end;)
            {
                prey.vitals.health.Value = prey.vitals.maxHealth;
                Sight(miner, prey.eyePosition);
                yield return null;
            }
            SightTell($"{who}: mineiro", 0.6f);
            Clear();
            yield return Fresh(prey, Inside(0f, -5f), Inside(0f, 5f));
            miner = Place("mineiro_cristal", Inside(0f, 6f), Inside(0f, -5f));
            Enemy other = Place("mineiro_cristal", Inside(1.6f, 6.6f), Inside(0f, -5f));
            yield return new WaitForSeconds(0.6f);
            Wound(miner, 500f, false, prey);
            yield return new WaitForSeconds(1.6f);
            Check(!miner.isAlive && miner.special.phase.Value != 8 && other.isAlive && other.health01 > 0.99f, $"{who}: morto de longe não estoura");
            Clear();
            yield return new WaitForSeconds(0.3f);
            miner = Place("mineiro_cristal", Inside(0f, -2.4f), Inside(0f, -5f));
            other = Place("mineiro_cristal", Inside(1.7f, -1.4f), Inside(0f, -5f));
            health = prey.vitals.health.Value = prey.vitals.maxHealth;
            yield return new WaitForSeconds(0.4f);
            Wound(miner, 500f, false, prey);
            Check(miner.special.phase.Value == 8, $"{who}: morto de perto começa a rachar");
            yield return new WaitForSeconds(0.5f);
            bool early = prey.vitals.health.Value < health - 1f;
            yield return new WaitForSeconds(0.9f);
            lost = health - prey.vitals.health.Value;
            Check(!early && lost > 8f && lost < 40f, $"{who}: estouro avisa antes e tira {lost:0} de vida a 2,6 m");
            Check(other != null && other.health01 < 0.8f, $"estilhaços ferem o outro mineiro: sobrou {(other != null ? other.health01 * 100f : 0f):0}%");
        }

        static IEnumerator WormProof(PlayerAgent prey, string who)
        {
            Clear();
            yield return Fresh(prey, Inside(0f, -5f), Inside(0f, 5f));
            Enemy enemy = Place("verme_lume", Inside(0f, 5f), Inside(0f, -5f), prey);
            if (enemy == null) yield break;
            var worm = (EnemyBehaviourLightWorm)enemy.special;
            var seen = new HashSet<byte>();
            int floor = 0;
            int wall = 0;
            int roof = 0;
            int rises = 0;
            byte last = 0;
            float began = Time.time;
            float lost = 0f;
            float health = prey.vitals.health.Value;
            float hiddenWound = -1f;
            SightStart();
            while (Time.time - began < 60f && enemy.isAlive)
            {
                byte now = enemy.special.phase.Value;
                if (now >= 3 && now < 10) Sight(enemy, prey.eyePosition);
                if (now != last)
                {
                    seen.Add(now);
                    if (now == 2)
                    {
                        rises++;
                        if (worm.normal.y > 0.7f) floor++;
                        else if (worm.normal.y < -0.7f) roof++;
                        else wall++;
                    }
                    if (now == 1 && hiddenWound < 0f) hiddenWound = Wound(enemy, 40f, false, prey);
                    last = now;
                }
                float left = prey.vitals.health.Value;
                if (left < health) lost += health - left;
                health = prey.vitals.health.Value = prey.vitals.maxHealth;
                yield return null;
            }
            Check(rises >= 4 && floor > 0 && wall + roof > 0, $"{who}: verme brotou {rises} vezes em 60 s (chão {floor}, parede {wall}, teto {roof})");
            Check(seen.Contains(5) && lost > 20f, $"{who}: cospe lume e fere, {lost:0} de dano em 60 s");
            Check(hiddenWound <= 0f, $"debaixo da pedra não toma dano ({hiddenWound:0})");
            Check(seen.Contains(7), $"{who}: deu bote de perto");
            SightTell($"{who}: verme", 0.6f);
            Clear();
            yield return Fresh(prey, Inside(0f, -5f), Inside(0f, 5f));
            enemy = Place("verme_lume", Inside(0f, 2f), Inside(0f, -5f), prey);
            yield return Phase(enemy, 3, 20f);
            enemy.special.ServerStage(8);
            yield return null;
            Wound(enemy, 34f, true, prey);
            yield return new WaitForSeconds(0.2f);
            Check(enemy.special.phase.Value == 9, $"preso no chão e ferido, o verme é arrancado da toca (fase {enemy.special.phase.Value})");
            Wound(enemy, 900f, true, prey);
            yield return new WaitForSeconds(1f);
            Check(!enemy.isAlive, "verme morre fora da toca");
        }

        static IEnumerator EchoProof(PlayerAgent prey, string who)
        {
            Clear();
            yield return Fresh(prey, Inside(0f, -5f), Inside(0f, 5f));
            bool mine = prey == player;
            if (mine) yield return Stroll(4f);
            Enemy enemy = Place("eco_nadir", Inside(8f, 8f), Inside(0f, -5f), prey);
            if (enemy == null) yield break;
            var echo = (EnemyBehaviourEcho)enemy.special;
            float began = Time.time;
            float worst = 0f;
            float sum = 0f;
            int count = 0;
            var path = new List<(float time, Vector3 spot)>();
            var seen = new HashSet<byte>();
            float health = prey.vitals.health.Value;
            float lost = 0f;
            while (Time.time - began < 26f && enemy.isAlive)
            {
                if (mine) Walk(Time.time - began);
                path.Add((Time.time, prey.transform.position));
                byte now = enemy.special.phase.Value;
                seen.Add(now);
                if (now == 2)
                {
                    float at = Time.time - echo.currentLag;
                    float nearest = float.MaxValue;
                    for (int i = path.Count - 1; i >= 0 && path[i].time > at - 0.6f; i--) if (path[i].time < at + 0.6f) nearest = Mathf.Min(nearest, Vector3.Distance(path[i].spot, enemy.transform.position));
                    if (nearest < 100f)
                    {
                        worst = Mathf.Max(worst, nearest);
                        sum += nearest;
                        count++;
                    }
                }
                float left = prey.vitals.health.Value;
                if (left < health) lost += health - left;
                health = prey.vitals.health.Value = prey.vitals.maxHealth;
                yield return null;
            }
            GameInput.ClearSimulation();
            Check(count > 60 && sum / count < 0.35f, $"{who}: o eco repete o caminho com atraso; erro médio {(count > 0 ? sum / count : 99f):0.00} m, pior {worst:0.0} m, {count} medidas");
            Check(seen.Contains(3) && seen.Contains(4) && seen.Contains(5), $"{who}: rasga, ataca e fica exposto (fases {string.Join(" ", seen)}), dano {lost:0}");
            enemy.special.ServerStage(5);
            float open = Wound(enemy, 10f, false, prey);
            Check(open > 15f, $"exposto toma mais dano: 10 virou {open:0.0}");
            Wound(enemy, 900f, true, prey);
            yield return new WaitForSeconds(0.5f);
            Check(!enemy.isAlive, "eco se desfaz");
        }

        static IEnumerator ForemanProof(PlayerAgent prey, string who)
        {
            Clear();
            yield return Fresh(prey, Inside(0f, -5.5f), Inside(0f, 5f));
            Enemy enemy = Place("capataz", Inside(0f, 3f), Inside(0f, -5f), prey);
            Enemy sleeper = Place("mineiro_cristal", Inside(11f, 11f), Inside(0f, 0f));
            if (enemy == null) yield break;
            var foreman = (EnemyBehaviourForeman)enemy.special;
            SightStart();
            var harm = new Dictionary<byte, float>();
            var seen = new Dictionary<byte, int>();
            float began = Time.time;
            float health = prey.vitals.health.Value;
            byte last = 0;
            byte guilty = 0;
            bool woken = false;
            while (Time.time - began < 75f && enemy.isAlive)
            {
                byte now = enemy.special.phase.Value;
                if (now != last)
                {
                    if (now != 0) guilty = now;
                    seen.TryGetValue(now, out int times);
                    seen[now] = times + 1;
                    last = now;
                }
                Sight(enemy, prey.eyePosition);
                woken |= sleeper != null && sleeper.target != null;
                if (sleeper != null && sleeper.isAlive && sleeper.target != null) sleeper.NetworkObject.Despawn(true);
                float left = prey.vitals.health.Value;
                if (left < health)
                {
                    harm.TryGetValue(guilty, out float before);
                    harm[guilty] = before + health - left;
                }
                health = prey.vitals.health.Value = prey.vitals.maxHealth;
                if (Flat(prey.transform.position - Inside(0f, 0f)).magnitude > 9f) yield return Stand(prey, Inside(0f, -5.5f), enemy.transform.position);
                yield return null;
            }
            string deeds = string.Empty;
            foreach (KeyValuePair<byte, int> pair in seen) deeds += $" {pair.Key}:{pair.Value}x{(harm.TryGetValue(pair.Key, out float amount) ? $"({amount:0})" : "")}";
            Check(seen.ContainsKey(9) && woken, $"{who}: apito acorda o mineiro longe");
            Check(seen.ContainsKey(1) && seen.ContainsKey(2) && seen.ContainsKey(3) && seen.ContainsKey(5) && seen.ContainsKey(6), $"{who}: golpes em 75 s (fase:vezes(dano)):{deeds}");
            SightTell($"{who}: capataz", 0.6f);
            float shell = Wound(enemy, 20f, false, prey);
            float lamp = Wound(enemy, 20f, true, prey);
            Check(shell < 16f && lamp > 18f, $"casca {shell:0.0} e lampião {lamp:0.0} para 20 de dano");
            for (int i = 0; i < 40 && enemy.special.phase.Value != 10; i++)
            {
                Wound(enemy, 12f, true, prey);
                yield return null;
            }
            Check(enemy.special.phase.Value == 10 && foreman.glassStage == 3, $"vidro quebra e o lampião apaga (vidro {foreman.glassStage}, fase {enemy.special.phase.Value})");
            float dark = Wound(enemy, 20f, true, prey);
            Check(dark > 28f, $"apagado toma mais: 20 virou {dark:0.0}");
            yield return new WaitForSeconds(4f);
            while (enemy.isAlive && enemy.health01 > 0.49f)
            {
                Wound(enemy, 60f, false, prey);
                yield return null;
            }
            yield return Until(() => foreman.isOvertime, 15f);
            Check(foreman.isOvertime, "na metade da vida começa a hora extra");
            Wound(enemy, 5000f, true, prey);
            yield return new WaitForSeconds(1f);
            Check(!enemy.isAlive, "capataz cai");
        }

        static IEnumerator GuestSide()
        {
            yield return Until(() => Game.enemies != null && player != null && player.isAlive, 60f);
            BuildHall(false);
            var seen = new Dictionary<string, string>();
            float walk = 0f;
            for (float end = Time.time + 420f; Time.time < end;)
            {
                IReadOnlyList<Enemy> all = Game.enemies.active;
                bool echo = false;
                for (int i = 0; i < all.Count; i++)
                {
                    Enemy enemy = all[i];
                    if (enemy == null || enemy.special == null) continue;
                    string key = enemy.enemyId + " " + enemy.special.phase.Value;
                    if (!seen.ContainsKey(key))
                    {
                        seen[key] = key;
                        pilot.Note($"convidado viu {key} a {Vector3.Distance(enemy.transform.position, player.transform.position):0.0} m, vida {player.vitals.health.Value:0}");
                    }
                    echo |= enemy.enemyId == "eco_nadir" && enemy.isAlive;
                }
                if (echo)
                {
                    walk += Time.deltaTime;
                    Walk(walk);
                }
                else GameInput.simulatedMove = Vector2.zero;
                yield return null;
            }
        }

        static IEnumerator Fights()
        {
            yield return Open(Has("-nbPilares"), new Vector3(0f, 0f, -8f), Vector3.zero);
            nursing = false;
            int rounds = int.TryParse(Option("-nbVezes"), out int asked) ? asked : 3;
            foreach (string id in beasts)
            {
                if (!Wants(id)) continue;
                float time = 0f;
                float harm = 0f;
                int wins = 0;
                for (int i = 0; i < rounds; i++)
                {
                    yield return Duel(id);
                    time += duelTime;
                    harm += duelHarm;
                    if (duelWon) wins++;
                }
                pilot.Note($"LUTA {id}: venceu {wins} de {rounds}, {time / rounds:0.0} s, {harm / rounds:0} de dano recebido por luta");
            }
        }

        static float duelTime;
        static float duelHarm;
        static bool duelWon;

        static IEnumerator Duel(string id)
        {
            Clear();
            yield return Fresh(player, Inside(0f, -8f), Inside(0f, 5f));
            if (id == "eco_nadir") yield return Stroll(3f);
            Enemy enemy = Place(id, Inside(0f, 5f), Inside(0f, -8f), player);
            if (enemy == null) yield break;
            const float dps = 105f;
            const float shotGap = 0.12f;
            float began = Time.time;
            float nextShot = 0f;
            float health = player.vitals.health.Value;
            duelHarm = 0f;
            var random = new System.Random(id.GetHashCode() + Mathf.RoundToInt(Time.time));
            float side = 1f;
            float turn = 0f;
            while (Time.time - began < 90f && enemy != null && enemy.isAlive && player.isAlive)
            {
                float left = player.vitals.health.Value;
                if (left < health) duelHarm += health - left;
                health = left;
                Vector3 at = enemy.special is EnemyBehaviourLightWorm worm ? worm.headPoint : enemy.center;
                Aim(at);
                turn -= Time.deltaTime;
                if (turn <= 0f)
                {
                    turn = 0.6f + (float)random.NextDouble() * 1.2f;
                    side = random.Next(2) == 0 ? -1f : 1f;
                }
                float gap = Flat(at - player.transform.position).magnitude;
                float wish = id == "capataz" ? 7.5f : 6f;
                Vector3 local = new Vector3(side, 0f, gap > wish + 1.5f ? 1f : gap < wish ? -1f : 0f);
                Vector3 toCenter = Flat(stage - player.transform.position);
                if (toCenter.magnitude > 9.5f)
                {
                    Vector3 inward = Quaternion.Inverse(Quaternion.Euler(0f, player.transform.eulerAngles.y, 0f)) * toCenter.normalized;
                    local = inward;
                }
                GameInput.simulatedMove = new Vector2(local.x, local.z);
                GameInput.simulatedSprint = local.z > 0.5f;
                if (Time.time >= nextShot && Vector3.Distance(at, player.eyePosition) < 30f)
                {
                    nextShot = Time.time + shotGap;
                    if (random.NextDouble() < 0.62) Wound(enemy, dps * shotGap / 0.62f * 0.82f, random.NextDouble() < 0.18, player);
                }
                yield return null;
            }
            GameInput.ClearSimulation();
            duelTime = Time.time - began;
            duelWon = enemy == null || !enemy.isAlive;
            pilot.Note($"duelo {id}: {(duelWon ? "venceu" : player.isAlive ? "tempo esgotado" : "morreu")} em {duelTime:0.0} s, dano recebido {duelHarm:0}");
            yield return new WaitForSeconds(2.5f);
        }
    }
}
