using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot71BILHA
    {
        sealed class Record
        {
            public readonly HashSet<int> phases = new HashSet<int>();
            public float lost;
            public int hits;
            public float farthest;
            public float seconds;
        }

        static PlayerAgent Guest()
        {
            foreach (PlayerAgent other in Game.players) if (other != null && !other.isLocal) return other;
            return null;
        }

        static IEnumerator Proof()
        {
            if (!Game.isHost)
            {
                yield return Watch();
                yield break;
            }
            yield return Prepare(false);
            if (!Open()) pilot.Note("sem campo aberto fora da Zona Morta; prova na radiação");
            yield return Stand(player, EnemyManager.GroundAt(center + ahead * 14f), center);
            bool paired = Option("bilhaDupla") != null;
            PlayerAgent prey = player;
            if (paired)
            {
                float end = Time.time + 60f;
                while (Guest() == null && Time.time < end) yield return null;
                prey = Guest();
                Check(prey != null, "convidado entrou");
                if (prey == null) yield break;
                yield return new WaitForSeconds(4f);
                yield return Stand(player, EnemyManager.GroundAt(center + ahead * 24f), center);
            }
            foreach (string id in ids)
            {
                if (!Wanted(id)) continue;
                yield return Fight(prey, id, paired ? "convidado" : "anfitrião");
            }
        }

        static bool Open()
        {
            TerrainGenerator terrain = Game.terrain;
            for (int ring = 0; ring < 14; ring++)
            {
                for (int i = 0; i < 40; i++)
                {
                    float angle = i * 9f * Mathf.Deg2Rad;
                    var way = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
                    Vector3 spot = Deadzone.World(way * (Deadzone.radius + 45f + ring * 14f));
                    spot.y = terrain.GetHeight(spot.x, spot.z);
                    if (spot.y < terrain.seaLevel + 2.5f || terrain.IsCaveFootprint(spot.x, spot.z) || Game.pois.IsSafeZone(spot) || Mathf.Abs(terrain.WaterLevelAt(spot.x, spot.z) - terrain.seaLevel) > 0.1f && terrain.WaterLevelAt(spot.x, spot.z) > spot.y - 1f) continue;
                    float worst = 0f;
                    for (int k = 0; k < 12; k++)
                    {
                        Vector3 rim = spot + Quaternion.Euler(0f, k * 30f, 0f) * Vector3.forward * 13f;
                        worst = Mathf.Max(worst, Mathf.Abs(terrain.GetHeight(rim.x, rim.z) - spot.y));
                    }
                    if (worst > 1.6f || Physics.CheckSphere(spot + Vector3.up * 15f, 12.5f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) continue;
                    center = EnemyManager.GroundAt(spot);
                    ahead = -way;
                    right = Vector3.Cross(Vector3.up, ahead);
                    return true;
                }
            }
            return false;
        }

        static IEnumerator Watch()
        {
            var seen = new Dictionary<string, HashSet<int>>();
            var hidden = new HashSet<string>();
            bool slow = false;
            float end = Time.time + 400f;
            float next = Time.time + 20f;
            while (Time.time < end)
            {
                IReadOnlyList<Enemy> all = Game.enemies != null ? Game.enemies.active : null;
                for (int i = 0; all != null && i < all.Count; i++)
                {
                    Enemy enemy = all[i];
                    if (enemy == null || enemy.special == null || System.Array.IndexOf(ids, enemy.enemyId) < 0) continue;
                    if (!seen.TryGetValue(enemy.enemyId, out HashSet<int> phases)) seen[enemy.enemyId] = phases = new HashSet<int>();
                    phases.Add(enemy.special.phase.Value);
                    if (enemy.passesPlayers) hidden.Add(enemy.enemyId);
                }
                slow |= player.motor.slowMultiplier < 0.95f;
                if (Time.time > next)
                {
                    next = Time.time + 20f;
                    foreach (KeyValuePair<string, HashSet<int>> entry in seen) Debug.Log($"convidado viu {entry.Key}: fases {string.Join(" ", entry.Value)}, atravessa {hidden.Contains(entry.Key)}, já ficou lento {slow}, clarão {HudGlare.latest:0.00}");
                }
                yield return null;
            }
        }

        static IEnumerator Fight(PlayerAgent prey, string id, string label)
        {
            Vector3 spot = EnemyManager.GroundAt(center);
            Vector3 place = EnemyManager.GroundAt(center + ahead * 9f);
            yield return Stand(prey, place, center);
            prey.vitals.godMode = false;
            Enemy enemy = Game.enemies.ServerSpawn(id, spot, 1f);
            if (enemy == null)
            {
                Check(false, label + ": sem " + id);
                yield break;
            }
            enemy.ServerFace(ahead);
            var record = new Record();
            yield return Opening(prey, enemy, id, label);
            enemy.ServerHunt(prey);
            float health = prey.vitals.health.Value;
            Vector3 mark = prey.transform.position;
            float window = 0f;
            float limit = Time.time + 34f;
            while (Time.time < limit && enemy != null && enemy.isAlive && prey.isAlive)
            {
                yield return null;
                record.seconds += Time.deltaTime;
                record.phases.Add(enemy.special.phase.Value);
                Observe(prey, enemy, id);
                float now = prey.vitals.health.Value;
                if (now < health - 0.5f)
                {
                    record.hits++;
                    record.lost += health - now;
                }
                health = now;
                if (now < 60f) prey.vitals.health.Value = health = prey.vitals.maxHealth;
                window += Time.deltaTime;
                if (window < 1.2f) continue;
                window = 0f;
                record.farthest = Mathf.Max(record.farthest, new Vector2(prey.transform.position.x - mark.x, prey.transform.position.z - mark.z).magnitude);
                mark = prey.transform.position;
                if ((mark - place).magnitude <= 12f) continue;
                yield return Stand(prey, place, center);
                mark = prey.transform.position;
            }
            Check(record.hits > 0 && record.lost < 34f * 22f, $"{label} contra {id}: {record.hits} golpes, {record.lost:0} de dano em {record.seconds:0} s");
            Check(record.farthest < 6f, $"{label} contra {id}: empurrão maior {record.farthest:0.0} m em 1,2 s");
            pilot.Note($"{id}: fases {string.Join(" ", record.phases)}");
            Closing(id, label, record);
            if (id == "caranguejo_broca" && enemy != null && enemy.isAlive) yield return Trap(prey, enemy, label);
            if (enemy != null && enemy.isAlive)
            {
                int before = Object.FindObjectsByType<WorldItem>().Length;
                enemy.ServerKill();
                yield return new WaitForSeconds(1f);
                int after = Object.FindObjectsByType<WorldItem>().Length;
                Check(after > before, $"{id}: morreu e largou {after - before} itens");
                yield return new WaitForSeconds(enemy != null ? enemy.corpseTime + 2.5f : 0f);
                Check(enemy == null || !enemy.IsSpawned, id + ": corpo some depois");
            }
            prey.vitals.godMode = true;
            yield return new WaitForSeconds(1f);
        }

        static float doorMiss;
        static bool slowed;

        static IEnumerator Opening(PlayerAgent prey, Enemy enemy, string id, string label)
        {
            doorMiss = -1f;
            slowed = false;
            if (id == "lanterna") yield return Lamp(prey, enemy, label);
            if (id == "caranguejo_broca") yield return Crab(prey, enemy, label);
            if (id == "mergulhador") yield return Suit(prey, enemy, label);
            if (id != "afogado") yield break;
            yield return new WaitForSeconds(0.6f);
            var controller = enemy.GetComponent<CharacterController>();
            Check(enemy.special.phase.Value == 1 && controller.height < 1f && enemy.passesPlayers, $"{label}: afogado nasce deitado na água, colisor de {controller.height:0.0} m");
            yield return new WaitForSeconds(1.2f);
            Check(enemy.special.phase.Value == 1, label + ": a 9 m continua deitado");
            yield return Stand(prey, EnemyManager.GroundAt(center + ahead * 5f), center);
            yield return new WaitForSeconds(0.6f);
            Check(enemy.special.phase.Value != 1, label + ": a 5 m levanta");
            yield return Stand(prey, EnemyManager.GroundAt(center + ahead * 9f), center);
        }

        static IEnumerator Lamp(PlayerAgent prey, Enemy enemy, string label)
        {
            var lure = (EnemyBehaviourLure)enemy.special;
            yield return Stand(prey, EnemyManager.GroundAt(center + ahead * 13f), center);
            yield return new WaitForSeconds(1.2f);
            Check((lure.phase.Value & 15) == 1 && lure.glow.enabled, $"{label}: lanterna espera de lâmpada acesa, a {Vector3.Distance(prey.transform.position, enemy.transform.position):0} m");
            Vector3 lamp = lure.lamp.position;
            Check(enemy.IsHeadshot(lamp), "o ponto fraco é a lâmpada acesa");
            float health = enemy.health.Value;
            var shot = new DamageInfo(20f, lamp, -ahead, DamageSource.Bullet).WithAttacker(AttackerKind.Player, prey.OwnerClientId, 0);
            shot.critical = true;
            enemy.ApplyDamage(shot);
            yield return new WaitForSeconds(0.3f);
            Check((lure.phase.Value & 15) == 6 && health - enemy.health.Value > 35f, $"tiro na lâmpada tira {health - enemy.health.Value:0} (tiro de 20) e deixa tonta");
            yield return new WaitForSeconds(2.8f);
            Check((lure.phase.Value & 15) != 6 && lure.phase.Value < 16, "primeiro tiro não quebra a lâmpada");
            lure.ServerStage(1);
            yield return new WaitForSeconds(0.2f);
            shot.point = lure.lamp.position;
            enemy.ApplyDamage(shot);
            yield return new WaitForSeconds(0.4f);
            Check(lure.phase.Value >= 16 && !enemy.IsHeadshot(lure.lamp.position + Vector3.up), "segundo tiro quebra a lâmpada");
            enemy.health.Value = enemy.healthMax.Value;
            lure.ServerStage(5);
            yield return Stand(prey, EnemyManager.GroundAt(center + ahead * 8f), center);
            yield return new WaitForSeconds(1.8f);
            if (prey.isLocal) Check(HudGlare.latest > 0.4f, $"clarão a 8 m cega com força {HudGlare.latest:0.00}");
            enemy.health.Value = enemy.healthMax.Value;
        }

        static float Wound(Enemy enemy, Vector3 direction, bool critical)
        {
            float before = enemy.health.Value;
            var shot = new DamageInfo(40f, enemy.center, direction, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0);
            shot.critical = critical;
            enemy.ApplyDamage(shot);
            float lost = before - enemy.health.Value;
            enemy.health.Value = enemy.healthMax.Value;
            return lost;
        }

        static IEnumerator Suit(PlayerAgent prey, Enemy enemy, string label)
        {
            var diver = (EnemyBehaviourSuitDiver)enemy.special;
            yield return Stand(prey, EnemyManager.GroundAt(center + ahead * 14f), center);
            yield return new WaitForSeconds(0.6f);
            Vector3 window = enemy.transform.TransformPoint(enemy.headCenter);
            Check(enemy.IsHeadshot(window) && !enemy.IsHeadshot(window - enemy.facing * 0.6f), "ponto fraco é só a janela da frente, a " + enemy.headCenter.ToString("F2"));
            float cloth = Wound(enemy, -ahead, false);
            var stages = new List<int>();
            for (int i = 0; i < 14 && diver.glassStage < 3; i++)
            {
                Wound(enemy, -ahead, true);
                stages.Add(diver.glassStage);
                yield return null;
            }
            yield return new WaitForSeconds(0.4f);
            Check(diver.glassStage == 3 && (diver.phase.Value & 15) == 6, $"{label}: vidro trinca e quebra ({string.Join(" ", stages)}) e ele ajoelha");
            yield return new WaitForSeconds(3.4f);
            float eye = Wound(enemy, -ahead, true);
            Check(eye > cloth * 2f, $"tiro de 40: {cloth:0} na roupa, {eye:0} no olho com o vidro quebrado");
            yield return Stand(prey, EnemyManager.GroundAt(center + ahead * 9f), center);
            enemy.Relocate(EnemyManager.GroundAt(center));
            enemy.ServerFace(ahead);
            enemy.ServerHunt(prey);
            prey.vitals.health.Value = prey.vitals.maxHealth;
            float health = prey.vitals.health.Value;
            float gap = Vector3.Distance(prey.transform.position, enemy.transform.position);
            diver.ServerStage(20);
            yield return new WaitForSeconds(3.2f);
            float closer = gap - Vector3.Distance(prey.transform.position, enemy.transform.position);
            Check(prey.vitals.health.Value < health && closer > 1.5f && closer < 7.5f, $"{label}: âncora fisga e puxa {closer:0.0} m (estava a {gap:0.0} m), tira {health - prey.vitals.health.Value:0}");
        }

        static IEnumerator Crab(PlayerAgent prey, Enemy enemy, string label)
        {
            var crab = (EnemyBehaviourDrillCrab)enemy.special;
            yield return Stand(prey, EnemyManager.GroundAt(center + ahead * 13f), center);
            yield return new WaitForSeconds(0.8f);
            Check(crab.isBuried && Wound(enemy, -ahead, false) <= 0f, $"{label}: caranguejo espera enterrado e não leva tiro");
            float end = Time.time + 6f;
            while (crab.phase.Value != 5 && Time.time < end) yield return null;
            Check(crab.phase.Value == 5, label + ": tiro no chão ou passo perto acorda e ele irrompe");
            yield return new WaitForSeconds(1.2f);
            enemy.ServerFace(ahead);
            crab.ServerStage(0);
            float front = Wound(enemy, -enemy.facing, false);
            float back = Wound(enemy, enemy.facing, false);
            crab.ServerStage(8);
            float jammed = Wound(enemy, -enemy.facing, false);
            Check(front < back && jammed > back, $"tiro de 40: {front:0} de frente, {back:0} por trás, {jammed:0} com a broca presa");
            crab.ServerStage(0);
        }

        static IEnumerator Trap(PlayerAgent prey, Enemy enemy, string label)
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.layer = Layers.world;
            wall.transform.position = center + ahead * 9f + Vector3.up * 1.5f;
            wall.transform.rotation = Quaternion.LookRotation(ahead);
            wall.transform.localScale = new Vector3(9f, 5f, 0.4f);
            yield return Stand(prey, EnemyManager.GroundAt(center + ahead * 7.5f), center);
            enemy.Relocate(EnemyManager.GroundAt(center));
            enemy.ServerFace(ahead);
            enemy.special.ServerStage(6);
            bool jammed = false;
            float end = Time.time + 4f;
            while (Time.time < end)
            {
                if (enemy != null && enemy.special.phase.Value == 8) jammed = true;
                yield return null;
            }
            Check(jammed, label + ": investida contra a parede prende a broca");
            Object.Destroy(wall);
        }

        static void Observe(PlayerAgent prey, Enemy enemy, string id)
        {
            if (!prey.isLocal || prey.motor.slowMultiplier < 0.95f) slowed = true;
            if (id == "afogado" && enemy.special.phase.Value == 6 && enemy.special is EnemyBehaviourDrowned drowned) doorMiss = Vector3.Distance(enemy.transform.position, drowned.doorPoint);
        }

        static bool Any(Record record, int act)
        {
            foreach (int seen in record.phases) if ((seen & 15) == act) return true;
            return false;
        }

        static void Closing(string id, string label, Record record)
        {
            if (id == "lanterna") Check(record.phases.Contains(3), label + ": lanterna saltou");
            if (id == "mergulhador") Check(Any(record, 1) && Any(record, 3), label + ": mergulhador bateu e girou a âncora");
            if (id == "caranguejo_broca") Check(record.phases.Contains(3) && record.phases.Contains(5) && record.phases.Contains(7), label + ": caranguejo cavou, irrompeu e investiu");
            if (id != "afogado") return;
            Check(record.phases.Contains(3), label + ": afogado cuspiu água negra");
            Check(slowed, label + ": água negra deixa lento");
            Check(record.phases.Contains(6) && doorMiss >= 0f && doorMiss < 0.8f, $"{label}: derreteu e saiu da poça, a {doorMiss:0.00} m do centro dela");
        }
    }
}
