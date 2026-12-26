using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot80OCOS
    {
        static float taken;
        static int struckCount;
        static float worstBlow;
        static bool counting;

        static void Wounded(DamageInfo info)
        {
            if (!counting) return;
            taken += info.amount;
            struckCount++;
            worstBlow = Mathf.Max(worstBlow, info.amount);
        }

        static IEnumerator Fresh(PlayerAgent prey, Vector3 spot, float yaw)
        {
            if (!prey.isAlive)
            {
                Game.session.RespawnPlayer(prey, false);
                yield return Until(() => prey.isAlive, 6f);
            }
            prey.vitals.godMode = false;
            prey.ServerTeleport(spot + Vector3.up * 0.15f, yaw);
            yield return new WaitForSeconds(0.8f);
            yield return Until(() => !prey.vitals.isProtected, 40f);
            prey.vitals.health.Value = prey.vitals.maxHealth;
        }

        static List<Enemy> Bring(string[] ids, int count, Vector3 center, Vector3 toward, float spread)
        {
            var made = new List<Enemy>();
            Vector3 way = Flat(toward - center).normalized;
            Vector3 side = new Vector3(way.z, 0f, -way.x);
            for (int i = 0; i < count; i++)
            {
                Vector3 spot = Ground(center + side * ((i % 4 - 1.5f) * spread) - way * (i / 4 * 2.2f));
                Enemy enemy = Game.enemies.ServerSpawn(ids[i % ids.Length], spot + Vector3.up * 0.1f, 1f, true);
                if (enemy == null) continue;
                enemy.ServerFace(way);
                enemy.leashRange = 60f;
                enemy.patrolRadius = 0f;
                made.Add(enemy);
            }
            return made;
        }

        static string[] Squad(int count)
        {
            string wanted = Option("-ocos", null);
            if (wanted != null) return wanted.Split(',');
            if (count <= 1) return new[] { "armadura_oca" };
            if (count <= 3) return new[] { "armadura_oca", "armadura_oca", "lanceiro_oco" };
            return new[] { "armadura_oca", "armadura_oca", "armadura_oca", "lanceiro_oco", "lanceiro_oco", "capitao_oco" };
        }

        static IEnumerator Fights(bool blade)
        {
            yield return Stage(13f);
            GameEvents.localDamaged += Wounded;
            string gun = blade ? "espada_longa" : Option("-arma", "fuzil_assalto");
            foreach (string id in new[] { "camiseta", "calca_cargo", "mochila_militar", gun }) DebugCheats.Give(player, id, 1);
            yield return new WaitForSeconds(1f);
            pilot.EquipAll(player);
            yield return new WaitForSeconds(0.6f);
            if (blade)
            {
                player.inventory.RequestBindHotbarRpc(3, Game.items.IndexOf(Game.items.Find(gun)));
                yield return new WaitForSeconds(0.5f);
                player.inventory.RequestSelectRpc(3);
            }
            else GameInput.SimulatePress(GameButton.Hotbar1);
            yield return new WaitForSeconds(1.2f);
            string ammo = player.weapon != null && player.weapon.heldItem != null && player.weapon.heldItem.weapon != null && player.weapon.heldItem.weapon.ammoItem != null ? player.weapon.heldItem.weapon.ammoItem.id : null;
            pilot.Note("arma na mão: " + (player.weapon != null && player.weapon.heldItem != null ? player.weapon.heldItem.id : "nenhuma"));
            Time.captureDeltaTime = 1f / 60f;
            int rounds = int.Parse(Option("-lutas", "3"));
            foreach (string size in Option("-n", "1,3,6").Split(','))
            {
                int count = int.Parse(size);
                int wins = 0;
                float totalTime = 0f;
                float totalTaken = 0f;
                int totalHits = 0;
                for (int round = 0; round < rounds; round++)
                {
                    Clear();
                    if (ammo != null) DebugCheats.Give(player, ammo, 240);
                    yield return Fresh(player, Ground(stage + Vector3.back * 9f), 0f);
                    List<Enemy> foes = Bring(Squad(count), count, Ground(stage + Vector3.forward * 7f), player.transform.position, 1.6f);
                    yield return new WaitForSeconds(0.3f);
                    for (int i = 0; i < foes.Count; i++) foes[i].ServerHunt(player);
                    taken = 0f;
                    struckCount = 0;
                    worstBlow = 0f;
                    counting = true;
                    float start = Time.time;
                    float limit = 100f + count * 30f;
                    float nextShot = 0f;
                    int photo = 0;
                    while (Time.time - start < limit && player.isAlive && Alive(foes) > 0)
                    {
                        if (blade) Duel(foes);
                        else Bot(foes);
                        if (round == 0 && Time.time - start > nextShot && photo < 7)
                        {
                            nextShot = Time.time - start + 2.6f;
                            Watch($"luta{count}_{photo}", foes);
                            photo++;
                        }
                        yield return null;
                    }
                    counting = false;
                    GameInput.simulatedMove = Vector2.zero;
                    GameInput.simulatedFire = false;
                    GameInput.simulatedAim = false;
                    float seconds = Time.time - start;
                    bool won = player.isAlive && Alive(foes) == 0;
                    if (won) wins++;
                    totalTime += seconds;
                    totalTaken += taken;
                    totalHits += struckCount;
                    pilot.Note($"luta {count} rodada {round}: {(won ? "venceu" : "perdeu")} em {seconds:0} s, levou {struckCount} golpes, {taken:0} de dano, pior {worstBlow:0}, sobraram {Alive(foes)}");
                }
                Check(true, $"contra {count}: {wins}/{rounds} vitórias, {totalTime / rounds:0} s, {totalHits / (float)rounds:0.0} golpes e {totalTaken / rounds:0} de dano por luta");
            }
            Time.captureDeltaTime = 0f;
            GameEvents.localDamaged -= Wounded;
        }

        static int Alive(List<Enemy> foes)
        {
            int count = 0;
            for (int i = 0; i < foes.Count; i++) if (foes[i] != null && foes[i].IsSpawned && foes[i].isAlive) count++;
            return count;
        }

        static void Watch(string name, List<Enemy> foes)
        {
            Vector3 middle = player.transform.position;
            int count = 1;
            for (int i = 0; i < foes.Count; i++)
            {
                if (foes[i] == null || !foes[i].isAlive) continue;
                middle += foes[i].transform.position;
                count++;
            }
            middle /= count;
            Vector3 way = Flat(middle - player.transform.position).normalized;
            Vector3 eye = player.transform.position - way * 3.4f + Vector3.up * 2.5f + new Vector3(way.z, 0f, -way.x) * 1.4f;
            pilot.DroneShot(name, eye, middle + Vector3.up * 1f, 58f, 700f);
        }

        static float strafeUntil;
        static float strafeWay = 1f;
        static float dodgeUntil;
        static Vector2 dodge;
        static readonly Dictionary<Enemy, float> noticed = new Dictionary<Enemy, float>();

        static void Bot(List<Enemy> foes)
        {
            Enemy prey = null;
            float best = float.MaxValue;
            Vector3 here = player.transform.position;
            Vector3 press = Vector3.zero;
            float now = Time.time;
            for (int i = 0; i < foes.Count; i++)
            {
                Enemy foe = foes[i];
                if (foe == null || !foe.IsSpawned || !foe.isAlive) continue;
                var hollow = (EnemyBehaviourHollow)foe.special;
                Vector3 offset = Flat(foe.transform.position - here);
                float distance = offset.magnitude;
                byte phase = hollow.phase.Value;
                float worth = distance + (phase == EnemyBehaviourHollow.opened || phase == EnemyBehaviourHollow.dazed || hollow.striking ? -4f : 0f);
                if (worth < best)
                {
                    best = worth;
                    prey = foe;
                }
                if (distance < 5f) press -= offset.normalized * (5f - distance);
                if (!hollow.striking)
                {
                    noticed.Remove(foe);
                    continue;
                }
                if (!noticed.ContainsKey(foe)) noticed[foe] = now + Random.Range(0.28f, 0.5f);
                if (now < noticed[foe] || distance > 4.6f || now < dodgeUntil) continue;
                dodgeUntil = now + 0.55f;
                dodge = new Vector2(Random.value < 0.5f ? -1f : 1f, -0.7f);
            }
            if (prey == null)
            {
                GameInput.simulatedMove = Vector2.zero;
                GameInput.simulatedFire = false;
                return;
            }
            Vector3 aim = prey.transform.TransformPoint(prey.headCenter) - (here + Vector3.up * 1.6f);
            float wobble = Mathf.PerlinNoise(now * 1.7f, 3f) * 3.2f - 1.6f;
            float drop = Mathf.PerlinNoise(now * 1.3f, 9f) * 2.4f - 1.6f;
            player.motor.Face(Mathf.Atan2(aim.x, aim.z) * Mathf.Rad2Deg + wobble, -Mathf.Atan2(aim.y, Flat(aim).magnitude) * Mathf.Rad2Deg - drop);
            if (now > strafeUntil)
            {
                strafeUntil = now + Random.Range(0.8f, 1.8f);
                strafeWay = Random.value < 0.5f ? -1f : 1f;
            }
            Vector2 move = new Vector2(strafeWay * 0.7f, Flat(aim).magnitude > 11f ? 0.8f : press.sqrMagnitude > 1f ? -1f : 0f);
            if (Flat(here - stage).magnitude > 24f)
            {
                Vector3 home = Quaternion.Inverse(Quaternion.Euler(0f, player.transform.eulerAngles.y, 0f)) * Flat(stage - here).normalized;
                move = new Vector2(home.x, home.z);
            }
            GameInput.simulatedMove = now < dodgeUntil ? dodge.normalized : Vector2.ClampMagnitude(move, 1f);
            bool empty = player.weapon != null && player.weapon.ammoInMagazine <= 0;
            if (empty) GameInput.SimulatePress(GameButton.Reload);
            GameInput.simulatedFire = !empty && now % 0.9f < 0.5f;
        }

        static float guardFrom;
        static float guardUntil;
        static float stepUntil;
        static float swingAt;

        static void Duel(List<Enemy> foes)
        {
            Enemy prey = null;
            float best = float.MaxValue;
            Vector3 here = player.transform.position;
            float now = Time.time;
            bool danger = false;
            for (int i = 0; i < foes.Count; i++)
            {
                Enemy foe = foes[i];
                if (foe == null || !foe.IsSpawned || !foe.isAlive) continue;
                var hollow = (EnemyBehaviourHollow)foe.special;
                float distance = Flat(foe.transform.position - here).magnitude;
                byte phase = hollow.phase.Value;
                float worth = distance + (phase == EnemyBehaviourHollow.opened || phase == EnemyBehaviourHollow.dazed ? -3f : hollow.striking && distance < 4f ? -1.5f : 0f);
                if (worth < best)
                {
                    best = worth;
                    prey = foe;
                }
                if (!hollow.striking)
                {
                    noticed.Remove(foe);
                    continue;
                }
                danger |= distance < 4.2f;
                if (noticed.ContainsKey(foe)) continue;
                noticed[foe] = now;
                if (distance > 4.4f) continue;
                HollowBlow blow = hollow.blows[phase - EnemyBehaviourHollow.firstBlow];
                float contact = now + blow.seconds * blow.hit.x;
                float choice = Random.value;
                if (blow.quake || choice < 0.3f) stepUntil = contact + 0.15f;
                else if (choice < 0.85f)
                {
                    guardFrom = contact - Random.Range(0.05f, 0.5f);
                    guardUntil = contact + 0.25f;
                }
            }
            if (prey == null)
            {
                GameInput.simulatedMove = Vector2.zero;
                GameInput.simulatedFire = false;
                GameInput.simulatedAim = false;
                return;
            }
            Vector3 aim = prey.center - player.eyePosition;
            float range = Flat(aim).magnitude;
            player.motor.Face(Mathf.Atan2(aim.x, aim.z) * Mathf.Rad2Deg, -Mathf.Atan2(aim.y, range) * Mathf.Rad2Deg);
            bool guarding = now > guardFrom && now < guardUntil;
            bool stepping = now < stepUntil && now > stepUntil - 0.6f;
            GameInput.simulatedAim = guarding;
            byte state = prey.special.phase.Value;
            bool soft = state == EnemyBehaviourHollow.opened || state == EnemyBehaviourHollow.dazed;
            if (!guarding && !stepping && range < 2.5f && now > swingAt && (soft || !danger || Random.value < 0.01f)) swingAt = now + (soft ? 0.42f : 0.62f);
            GameInput.simulatedFire = swingAt - now > (soft ? 0.32f : 0.52f);
            GameInput.simulatedMove = stepping ? new Vector2(0.5f, -1f).normalized : range > 2.1f ? Vector2.up : range < 1.3f ? Vector2.down : new Vector2(Mathf.Sin(now * 0.8f) * 0.4f, 0f);
        }

        static IEnumerator Wall()
        {
            yield return Stage(13f);
            player.vitals.godMode = true;
            Time.captureDeltaTime = 1f / 60f;
            int count = int.Parse(Option("-n", "6"));
            Vector3 stand = Ground(stage + Vector3.back * 6f);
            player.ServerTeleport(stand + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(0.5f);
            List<Enemy> foes = Bring(Squad(count), count, Ground(stage + Vector3.forward * 6f), stand, 2.2f);
            yield return new WaitForSeconds(0.3f);
            for (int i = 0; i < foes.Count; i++) foes[i].ServerHunt(player);
            float formedAt = -1f;
            int formed = 0;
            int frames = 0;
            int photo = 0;
            for (float t = 0f; t < 22f; t += Time.deltaTime)
            {
                frames++;
                IReadOnlyList<HollowOrder.Line> lines = HollowOrder.active;
                bool holds = lines.Count > 0 && lines[0].formed;
                if (holds)
                {
                    formed++;
                    if (formedAt < 0f) formedAt = t;
                }
                if (t > photo * 1.6f + 1.2f && photo < 12)
                {
                    Vector3 front = lines.Count > 0 ? lines[0].front : Vector3.back;
                    Vector3 middle = lines.Count > 0 ? lines[0].middle : stage;
                    Vector3 side = new Vector3(front.z, 0f, -front.x);
                    if (photo % 3 == 0) pilot.DroneShot($"muro{photo}", player.transform.position - front * -1.2f + Vector3.up * 1.62f, middle + Vector3.up * 1.2f, 62f, 700f);
                    else if (photo % 3 == 1) pilot.DroneShot($"muro{photo}", middle + (side * 6f + front * 3f) + Vector3.up * 2.4f, middle + front * 1f + Vector3.up * 1f, 50f, 700f);
                    else pilot.DroneShot($"muro{photo}", middle + Vector3.up * 9f + front * 0.5f, middle + front * 1f, 55f, 700f);
                    photo++;
                }
                yield return null;
            }
            Check(formedAt >= 0f && formed > frames * 0.4f, $"muro formado em {formedAt:0.0} s, {formed * 100 / Mathf.Max(1, frames)}% do tempo");
            Time.captureDeltaTime = 0f;
        }
    }
}
