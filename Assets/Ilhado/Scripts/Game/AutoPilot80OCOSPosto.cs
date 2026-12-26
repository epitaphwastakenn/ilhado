using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot80OCOS
    {
        const float wallTop = 3.6f;
        const float wallNear = 4.4f;
        const float wallDepth = 3.4f;
        const float wallHalf = 6f;

        static readonly List<GameObject> stones = new List<GameObject>();

        static void Stone(Vector3 center, Vector3 size, Swatch swatch)
        {
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = "PedraDeProva";
            block.layer = Layers.world;
            block.transform.SetPositionAndRotation(center, Quaternion.identity);
            block.transform.localScale = size;
            Mesh mesh = block.GetComponent<MeshFilter>().mesh;
            var spots = new Vector2[mesh.vertexCount];
            for (int i = 0; i < spots.Length; i++) spots[i] = Palette.Uv(swatch);
            mesh.uv = spots;
            HollowGear gear = Game.enemies.PrefabFor(everyone[0]).GetComponent<HollowGear>();
            block.GetComponent<MeshRenderer>().sharedMaterial = gear.suits[0].plates[0].sharedMaterial;
            stones.Add(block);
        }

        static void Rampart(Vector3 foot)
        {
            float middle = wallNear + wallDepth * 0.5f;
            Stone(foot + new Vector3(0f, wallTop * 0.5f - 1f, middle), new Vector3(wallHalf * 2f, wallTop + 2f, wallDepth), Swatch.CastleStone);
            Stone(foot + new Vector3(0f, wallTop + 0.525f, wallNear + 0.25f), new Vector3(wallHalf * 2f, 1.05f, 0.5f), Swatch.CastleStoneDark);
            for (float x = -wallHalf + 0.63f; x < wallHalf; x += 2.05f) Stone(foot + new Vector3(x, wallTop + 1.525f, wallNear + 0.25f), new Vector3(1.25f, 0.95f, 0.5f), Swatch.CastleStone);
            const int steps = 18;
            for (int i = 0; i < steps; i++)
            {
                float height = wallTop - (i + 1) * (wallTop / (steps + 1));
                Stone(foot + new Vector3(wallHalf + 0.16f + i * 0.32f, height * 0.5f - 1f, middle), new Vector3(0.33f, height + 2f, 2.3f), i % 2 == 0 ? Swatch.CastleStone : Swatch.CastleStoneDark);
            }
        }

        static void Demolish()
        {
            for (int i = 0; i < stones.Count; i++) if (stones[i] != null) Object.Destroy(stones[i]);
            stones.Clear();
        }

        static Enemy Sentry(string id, Vector3 spot, float yaw, float leash)
        {
            Enemy enemy = Game.enemies.ServerSpawn(id, spot + Vector3.up * 0.05f, 1f, true);
            if (enemy == null) return null;
            enemy.ServerAssignCamp(null, spot, 3f);
            enemy.ServerFace(Quaternion.Euler(0f, yaw, 0f) * Vector3.forward);
            enemy.patrolRadius = Mathf.Clamp(leash * 0.12f, 0f, 5f);
            enemy.leashRange = Mathf.Max(8f, leash);
            return enemy;
        }

        static string Placing(List<Enemy> guards, out float worstGap, out float worstTurn)
        {
            worstGap = 0f;
            worstTurn = 0f;
            var text = new System.Text.StringBuilder();
            for (int i = 0; i < guards.Count; i++)
            {
                if (guards[i] == null || !guards[i].isAlive) continue;
                float gap = Vector3.Distance(guards[i].transform.position, guards[i].home);
                float turn = Vector3.Angle(guards[i].transform.forward, Vector3.back);
                worstGap = Mathf.Max(worstGap, gap);
                worstTurn = Mathf.Max(worstTurn, turn);
                text.Append($" {guards[i].enemyId} {gap:0.0}m {turn:0}g");
            }
            return text.ToString();
        }

        static IEnumerator Posts()
        {
            yield return Stage(15f);
            Time.captureDeltaTime = 1f / 60f;
            Rampart(stage);
            Physics.SyncTransforms();
            Game.enemies.nav.Clear();
            Vector3 top = stage + Vector3.up * wallTop;
            player.ServerTeleport(Ground(stage + Vector3.forward * 30f) + Vector3.up * 0.1f, 180f);
            yield return new WaitForSeconds(3f);
            yield return Until(() => Game.enemies.nav.idle, 30f);
            var guards = new List<Enemy>
            {
                Sentry("arqueiro_oco", top + new Vector3(-3.4f, 0f, wallNear + 0.9f), 180f, 8f),
                Sentry("arqueiro_oco", top + new Vector3(0.6f, 0f, wallNear + 0.9f), 180f, 8f),
                Sentry("armadura_oca", top + new Vector3(-1.4f, 0f, wallNear + 1.6f), 180f, 34f),
                Sentry("armadura_oca", top + new Vector3(3.6f, 0f, wallNear + 1.6f), 180f, 34f),
                Sentry("lanceiro_oco", Ground(stage + new Vector3(-2.4f, 0f, 2.2f)), 180f, 34f)
            };
            foreach (Enemy guard in guards) Check(guard != null && guard.special is EnemyBehaviourHollow, "posto ocupado " + (guard != null ? guard.enemyId : "vazio"));
            yield return new WaitForSeconds(6f);
            string places = Placing(guards, out float gapNow, out float turnNow);
            Check(gapNow < 2.9f, "guardam o posto em paz:" + places);
            pilot.DroneShot("posto_paz", stage + new Vector3(-7f, 4.2f, -8f), stage + new Vector3(0f, 2.4f, wallNear), 58f, 700f);

            Vector3 target = Ground(stage + Vector3.back * 19f);
            player.ServerTeleport(target + Vector3.up * 0.1f, 0f);
            int hits = HollowVolley.hits;
            int misses = HollowVolley.misses;
            float began = Time.time;
            float first = -1f;
            int photo = 0;
            while (Time.time - began < 14f)
            {
                bool aiming = guards[0].special.phase.Value == 6 || guards[1].special.phase.Value == 6;
                if (first < 0f && HollowVolley.hits + HollowVolley.misses > hits + misses) first = Time.time - began;
                if (aiming && photo < 2 && Time.time - began > 2f + photo * 4f)
                {
                    yield return new WaitForSeconds(0.9f);
                    pilot.DroneShot($"posto_mira{photo}", player.eyePosition, top + new Vector3(-1.4f, 1f, wallNear), 40f, 700f);
                    pilot.DroneShot($"posto_mira_perto{photo}", top + new Vector3(-6.4f, 2.2f, wallNear - 2.6f), top + new Vector3(-2.6f, 1.2f, wallNear + 1f), 50f, 700f);
                    photo++;
                }
                yield return null;
            }
            Check(HollowVolley.hits > hits, $"arqueiros parado a 24 m: {HollowVolley.hits - hits} acertos e {HollowVolley.misses - misses} erros em 14 s, primeiro em {first:0.0} s");

            hits = HollowVolley.hits;
            misses = HollowVolley.misses;
            player.ServerTeleport(target + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(0.4f);
            began = Time.time;
            while (Time.time - began < 14f)
            {
                GameInput.simulatedMove = new Vector2(Mathf.Repeat(Time.time - began, 3.2f) < 1.6f ? 1f : -1f, 0f);
                player.motor.Face(0f, 0f);
                yield return null;
            }
            GameInput.simulatedMove = Vector2.zero;
            Check(HollowVolley.misses > misses, $"arqueiros com o jogador andando de lado: {HollowVolley.hits - hits} acertos e {HollowVolley.misses - misses} erros em 14 s");

            yield return Shelter(guards);
            yield return Climb(guards, top);
            yield return Tether(guards);
            Clear();
            Demolish();
            yield return Cell();
            Time.captureDeltaTime = 0f;
        }

        static IEnumerator Shelter(List<Enemy> guards)
        {
            Vector3 cover = Ground(stage + Vector3.back * 17f);
            Stone(cover + Vector3.up * 1f, new Vector3(4f, 2.8f, 0.5f), Swatch.CastleStone);
            Physics.SyncTransforms();
            player.ServerTeleport(Ground(cover + Vector3.right * 5f) + Vector3.up * 0.1f, 0f);
            yield return Until(() => guards[0].target != null && guards[1].target != null, 12f);
            Check(guards[0].target != null, "arqueiro vê o jogador antes de ele se esconder");
            player.ServerTeleport(cover + Vector3.back * 1.3f + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(1.2f);
            int hits = HollowVolley.hits;
            int volleys = Volleys(guards);
            float began = Time.time;
            int lofted = 0;
            bool shown = false;
            while (Time.time - began < 16f)
            {
                for (int i = 0; i < 2; i++)
                {
                    if (guards[i] == null || !guards[i].isAlive || guards[i].special.phase.Value != 8) continue;
                    lofted++;
                    if (shown) continue;
                    shown = true;
                    yield return new WaitForSeconds(1.9f);
                    pilot.DroneShot("posto_arco_alto", player.transform.position + new Vector3(-4f, 3f, -5f), player.transform.position + Vector3.up * 1.4f, 60f, 700f);
                }
                yield return null;
            }
            Check(lofted > 0, $"atrás do muro: {Volleys(guards) - volleys} flechas, {(lofted > 0 ? "com" : "sem")} tiro por cima, {HollowVolley.hits - hits} acertos no jogador parado");
        }

        static int Volleys(List<Enemy> guards)
        {
            int count = 0;
            for (int i = 0; i < guards.Count; i++) if (guards[i] != null && guards[i].special is EnemyBehaviourHollowArcher archer) count += archer.volleys;
            return count;
        }

        static IEnumerator Climb(List<Enemy> guards, Vector3 top)
        {
            player.ServerTeleport(Ground(stage + Vector3.back * 1f) + Vector3.up * 0.1f, 0f);
            float began = Time.time;
            float down = -1f;
            float calls = 0f;
            int photo = 0;
            while (Time.time - began < 24f && down < 0f)
            {
                Rally(guards, ref calls);
                for (int i = 2; i < 4; i++)
                {
                    if (guards[i] == null || !guards[i].isAlive) continue;
                    Vector3 offset = guards[i].transform.position - player.transform.position;
                    if (offset.magnitude < 3.4f && Mathf.Abs(offset.y) < 1.1f) down = Time.time - began;
                    float high = guards[i].transform.position.y - stage.y;
                    if (photo == 0 && high > 0.9f && high < 2.6f)
                    {
                        photo++;
                        pilot.DroneShot("posto_escada", guards[i].transform.position + new Vector3(3.4f, 1.8f, -4.4f), guards[i].transform.position + Vector3.up, 55f, 700f);
                    }
                }
                yield return null;
            }
            Check(down >= 0f, $"descem a escada e chegam no jogador em {down:0.0} s");
            player.ServerTeleport(top + new Vector3(-3f, 0.15f, wallNear + 1.7f), 90f);
            began = Time.time;
            float up = -1f;
            while (Time.time - began < 26f && up < 0f)
            {
                Rally(guards, ref calls);
                for (int i = 2; i < 5; i++)
                {
                    if (guards[i] == null || !guards[i].isAlive || guards[i].transform.position.y < stage.y + wallTop - 0.6f) continue;
                    if (Vector3.Distance(guards[i].transform.position, player.transform.position) < 3.6f) up = Time.time - began;
                }
                yield return null;
            }
            Check(up >= 0f, $"sobem a escada e chegam no alto do muro em {up:0.0} s");
            if (up >= 0f) pilot.DroneShot("posto_alto", top + new Vector3(-6.5f, 2.6f, wallNear + 5f), top + new Vector3(0f, 0.8f, wallNear + 1.7f), 60f, 700f);
        }

        static void Rally(List<Enemy> guards, ref float next)
        {
            if (Time.time < next) return;
            next = Time.time + 1.5f;
            for (int i = 0; i < guards.Count; i++) if (guards[i] != null && guards[i].isAlive) guards[i].ServerAlert(player);
        }

        static IEnumerator Tether(List<Enemy> guards)
        {
            player.ServerTeleport(Ground(stage + Vector3.back * 62f) + Vector3.up * 0.1f, 180f);
            float began = Time.time;
            string places = string.Empty;
            float gap = 99f;
            float turn = 180f;
            while (Time.time - began < 60f)
            {
                places = Placing(guards, out gap, out turn);
                if (gap < 2.9f && turn < 40f) break;
                yield return null;
            }
            Check(gap < 2.9f && turn < 40f, $"soltam o jogador e voltam ao posto em {Time.time - began:0.0} s:" + places);
        }

        static IEnumerator Cell()
        {
            Vector3 heart = stage;
            for (int i = 0; i < 4; i++)
            {
                Vector3 way = Quaternion.Euler(0f, i * 90f, 0f) * Vector3.forward;
                Vector3 size = i % 2 == 0 ? new Vector3(2.8f, 5f, 0.4f) : new Vector3(0.4f, 5f, 2.8f);
                Stone(heart + way * 1.2f + Vector3.up * 1f, size, Swatch.CastleStoneDark);
            }
            Physics.SyncTransforms();
            Game.enemies.nav.Clear();
            GameEvents.localDamaged += Wounded;
            yield return Fresh(player, heart, 0f);
            List<Enemy> foes = Bring(new[] { "armadura_oca", "lanceiro_oco", "armadura_oca", "lanceiro_oco" }, 4, Ground(heart + Vector3.forward * 5f), heart, 1.8f);
            yield return new WaitForSeconds(0.3f);
            foreach (Enemy foe in foes) foe.ServerHunt(player);
            taken = 0f;
            struckCount = 0;
            counting = true;
            int strikes = 0;
            float began = Time.time;
            float closest = 99f;
            while (Time.time - began < 16f)
            {
                foreach (Enemy foe in foes)
                {
                    if (foe == null || !foe.isAlive) continue;
                    closest = Mathf.Min(closest, Flat(foe.transform.position - player.transform.position).magnitude);
                    if (((EnemyBehaviourHollow)foe.special).striking) strikes++;
                }
                yield return null;
            }
            counting = false;
            Check(taken <= 0f && closest < 2.8f, $"atrás de parede nada acerta: {taken:0} de dano, chegaram a {closest:0.0} m, quadros golpeando {strikes}");
            GameEvents.localDamaged -= Wounded;
            player.vitals.godMode = true;
            Clear();
            Demolish();
        }
    }
}
