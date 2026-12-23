using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6CHEFES
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterAltar()
        {
            Mode("chAltar", Altar);
            Mode("chAltarFoto", AltarPhotos);
            Mode("chAltarChefes", AltarBosses);
            Mode("chLoot", Loot);
            Mode("chSalvo", Saved);
            AutoPilot.RegisterMode("chAltarRede", (current, agent, t) => AltarHost(current, agent, t));
            string[] args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-chAltarRede") < 0 || System.Array.IndexOf(args, "client") < 0) return;
            var watcher = new GameObject("[Cliente CHEFES]");
            Object.DontDestroyOnLoad(watcher);
            watcher.AddComponent<GuestWatch>();
        }

        static IEnumerator Hold(ChallengeAltar altar)
        {
            yield return Go(altar.transform.position + altar.transform.rotation * Quaternion.Euler(0f, 60f, 0f) * Vector3.forward * 2.7f + Vector3.up);
            altar.holdForTest = true;
            altar.Interact(player);
            yield return new WaitForSeconds(ChallengeAltar.holdSeconds + 0.4f);
            altar.holdForTest = false;
        }

        static IEnumerator Altar()
        {
            yield return new WaitForSeconds(1f);
            IReadOnlyList<ChallengeAltar> all = ChallengeAltar.all;
            Check(all.Count == AltarSystem.altarCount, $"{all.Count} altares no mapa");
            float closest = float.MaxValue;
            var kinds = new HashSet<string>();
            for (int i = 0; i < all.Count; i++)
            {
                kinds.Add(all[i].guardianId);
                Vector3 at = all[i].transform.position;
                pilot.Note($"altar {i}: {all[i].guardianName} em ({at.x:0},{at.z:0}) altura {at.y - Game.terrain.GetHeight(at.x, at.z):0.00}");
                for (int k = i + 1; k < all.Count; k++) closest = Mathf.Min(closest, BossBase.PlanarDistance(at, all[k].transform.position));
            }
            Check(kinds.Count == all.Count, "tipos todos diferentes");
            Check(closest >= 110f, $"altares a pelo menos {closest:0} m um do outro");
            player.vitals.godMode = true;
            for (int i = 0; i < Mathf.Min(all.Count, 3); i++) yield return Fight(all[i]);
            string json = null;
            var save = new WorldSave { day = Game.world.day.Value };
            typeof(AltarSystem).GetMethod("OnCapturing", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(AltarSystem.instance, new object[] { save });
            json = save.altarState;
            AltarSaveList back = JsonUtility.FromJson<AltarSaveList>(json);
            Check(back.altars.Count == all.Count && back.altars[0].readyDay == Game.world.day.Value + AltarSystem.cooldownDays, $"save guarda {back.altars.Count} altares, o primeiro volta no dia {back.altars[0].readyDay}");
            Check(ChallengeAltar.Near(all[0].transform.position + Vector3.right * 9f, ChallengeAltar.keepOut), "construção recusada perto do altar");
            Game.world.day.Value += AltarSystem.cooldownDays;
            yield return new WaitForSeconds(1f);
            Check(all[0].phase == AltarState.Idle, "altar reacende depois de 2 dias");
            AltarSystem.instance.forcedRoll = 0.5f;
            yield return Hold(all[0]);
            yield return new WaitForSeconds(all[0].summonTime + 1f);
            yield return Go(all[0].transform.position + (all[0].transform.position.x > 0f ? Vector3.left : Vector3.right) * 300f);
            float left = Time.time;
            Time.timeScale = 4f;
            while (all[0].phase == AltarState.Active && Time.time - left < 120f)
            {
                player.ServerTeleport(player.transform.position, 0f);
                yield return new WaitForSeconds(2f);
                Vector3 away = all[0].transform.position.normalized * -420f;
                if (Champions(all[0]).Exists(item => (item.transform.position - player.transform.position).magnitude < 70f)) yield return Go(away);
            }
            Time.timeScale = 1f;
            Check(all[0].phase == AltarState.Idle && Champions(all[0]).Count == 0, $"abandonado: gigantes somem e o altar volta em {Time.time - left:0} s");
        }

        static List<Enemy> Champions(ChallengeAltar altar)
        {
            var found = new List<Enemy>();
            IReadOnlyList<Enemy> list = Game.enemies.active;
            for (int i = 0; i < list.Count; i++) if (list[i] != null && list[i].isAlive && list[i].isChampion) found.Add(list[i]);
            return found;
        }

        static IEnumerator Fight(ChallengeAltar altar)
        {
            string id = altar.guardianId;
            AltarSystem.instance.forcedRoll = 0.5f;
            yield return Hold(altar);
            Check(altar.phase == AltarState.Summoning, id + ": segurar E começa a invocação");
            yield return new WaitForSeconds(altar.summonTime + 0.8f);
            List<Enemy> three = Champions(altar);
            Check(three.Count == 3 && altar.phase == AltarState.Active, $"{id}: {three.Count} gigantes vivos");
            if (three.Count == 0) yield break;
            Enemy template = Game.enemies.PrefabFor(id).GetComponent<Enemy>();
            Enemy first = three[0];
            Check(Mathf.Abs(first.healthMax.Value - Enemy.ChampionHealth(template.maxHealth, 1)) < 1f && Mathf.Approximately(first.transform.localScale.x, 2f), $"{id}: vida {template.maxHealth:0} para {first.healthMax.Value:0}, tamanho x{first.transform.localScale.x:0.0}");
            var info = new DamageInfo(10f, player.transform.position, Vector3.forward, DamageSource.Melee).WithAttacker(AttackerKind.Enemy, first.NetworkObjectId, 0);
            Check(Enemy.DamageScale(info) >= 1.6f, $"{id}: dano x{Enemy.DamageScale(info):0.0}");
            float moved = 0f;
            float hits = 0f;
            player.vitals.godMode = false;
            player.vitals.ServerHeal(500f);
            float before = player.vitals.health.Value;
            Vector3 start = first.transform.position;
            float until = Time.time + 9f;
            while (Time.time < until)
            {
                if (!player.isAlive) break;
                if (player.vitals.health.Value < before - 0.5f) hits += before - player.vitals.health.Value;
                player.vitals.ServerHeal(500f);
                before = player.vitals.health.Value;
                moved = Mathf.Max(moved, BossBase.PlanarDistance(first.transform.position, start));
                yield return null;
            }
            player.vitals.godMode = true;
            pilot.Note($"{id}: andou {moved:0.0} m e tirou {hits:0} de vida em 9 s");
            Check(hits > 0f, id + ": gigantes acertam o jogador");
            int loose = Object.FindObjectsByType<WorldItem>().Length;
            for (int i = 0; i < three.Count; i++)
            {
                if (three[i] == null || !three[i].isAlive) continue;
                three[i].ApplyDamage(new DamageInfo(99999f, three[i].center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
                yield return new WaitForSeconds(0.4f);
                if (i == 0) Check((altar.alive.Value & 1) == 0, id + ": cristal do morto se apaga");
            }
            yield return new WaitForSeconds(0.6f);
            Check(altar.phase == AltarState.Cooling, id + ": altar apagado depois da vitória");
            Check(Object.FindObjectsByType<WorldItem>().Length > loose, $"{id}: {Object.FindObjectsByType<WorldItem>().Length - loose} itens no chão");
        }

        static IEnumerator AltarBosses()
        {
            yield return new WaitForSeconds(1f);
            ChallengeAltar altar = ChallengeAltar.all[0];
            AltarSystem.instance.forcedRoll = 0.001f;
            yield return Hold(altar);
            yield return new WaitForSeconds(altar.summonTime + 1.5f);
            Check(BossBase.all.Count == 3, $"{BossBase.all.Count} chefes no altar");
            var ids = new HashSet<string>();
            for (int i = 0; i < BossBase.all.Count; i++)
            {
                ids.Add(BossBase.all[i].bossId);
                Check(BossBase.all[i].isEvent && !BossBase.all[i].marches, BossBase.all[i].bossId + " é do evento e não marcha");
            }
            Check(ids.Count == 3, "três chefes diferentes: " + string.Join(", ", ids));
            Check(Game.bosses.activeBoss == null, "chefe da noite não é bloqueado pelo evento");
            Check(!Game.bosses.CaptureState().Contains("\"activeBossId\":\"" + BossBase.all[0].bossId), "evento não entra no save do chefe");
            Check(altar.phase == AltarState.Cooling, "altar se apaga");
            yield return new WaitForSeconds(7f);
            Vector3 middle = altar.transform.position;
            pilot.Shot("tres_chefes_jogador");
            pilot.DroneShot("tres_chefes", middle + new Vector3(38f, 26f, -44f), middle + Vector3.up * 5f, 62f, 900f);
            yield return new WaitForSeconds(5f);
            pilot.DroneShot("tres_chefes_b", middle + new Vector3(-40f, 20f, -36f), middle + Vector3.up * 5f, 62f, 900f);
            int chests = Object.FindObjectsByType<BossChest>().Length;
            for (int i = BossBase.all.Count - 1; i >= 0; i--) BossBase.all[i].ServerKill();
            yield return new WaitForSeconds(7f);
            Check(Object.FindObjectsByType<BossChest>().Length - chests == 3, $"{Object.FindObjectsByType<BossChest>().Length - chests} baús de chefe");
        }

        static IEnumerator AltarPhotos()
        {
            yield return new WaitForSeconds(2f);
            WorldState world = Game.world;
            int index = int.Parse(Option("-chIndice", "0"));
            ChallengeAltar altar = ChallengeAltar.all[index];
            Vector3 middle = altar.transform.position;
            Vector3 side = altar.transform.rotation * Quaternion.Euler(0f, 60f, 0f) * Vector3.forward;
            foreach (string period in Option("-chHora", "dia,noite").Split(','))
            {
                bool night = period == "noite";
                world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - (night ? world.dayLength.Value + 0.4f * world.nightLength.Value : 0.35f * world.dayLength.Value);
                yield return Go(middle + side * 11f);
                yield return new WaitForSeconds(night ? 5f : 2.5f);
                Lens(period + "_perto", middle + side * 13f + Vector3.up * 3.2f, middle + Vector3.up * 3.6f, 60f);
                Lens(period + "_dentro", middle + side * 6.2f + Vector3.up * 2.4f, middle + Vector3.up * 2.9f, 66f);
                Lens(period + "_alto", middle + side * 13f + Vector3.up * 13f, middle + Vector3.up * 1f, 55f);
                foreach (float far in new[] { 70f, 170f })
                {
                    Vector3 from = middle - middle.normalized * far;
                    yield return Go(from);
                    yield return new WaitForSeconds(1.5f);
                    from.y = Game.terrain.GetHeight(from.x, from.z) + 2.4f;
                    Lens($"{period}_longe{far:0}", from, middle + Vector3.up * 9f, 60f);
                }
            }
            yield return Go(middle + side * 2.7f + Vector3.up);
            Game.ui.OpenMap();
            yield return new WaitForSeconds(1f);
            pilot.Shot("mapa");
            yield return new WaitForSeconds(0.3f);
            Game.ui.CloseAll();
            AltarSystem.instance.forcedRoll = Option("-chChefes", "nao") == "sim" ? 0.001f : 0.5f;
            yield return Go(middle + side * 2.7f + Vector3.up);
            player.ServerTeleport(player.transform.position, Quaternion.LookRotation(-side).eulerAngles.y);
            yield return new WaitForSeconds(0.8f);
            pilot.Shot("aviso");
            altar.holdForTest = true;
            altar.Interact(player);
            yield return new WaitForSeconds(ChallengeAltar.holdSeconds + 0.1f);
            altar.holdForTest = false;
            yield return Go(middle - side * 14f);
            float[] times = { 0.8f, 1.8f, 2.6f, 3.1f, 3.5f, 3.8f, 4.4f, 6f };
            for (int i = 0; i < times.Length; i++)
            {
                while (altar.phaseTime < times[i] && altar.phase == AltarState.Summoning) yield return null;
                if (times[i] > 3.4f) yield return new WaitForSeconds(0.25f);
                Lens($"invoca_{i}", middle + side * 17f + Vector3.up * 6f, middle + Vector3.up * 3f, 66f);
            }
            yield return new WaitForSeconds(2f);
            pilot.Shot("luta_jogador");
            List<Enemy> three = Champions(altar);
            for (int i = 0; i < three.Count; i++) three[i].ApplyDamage(new DamageInfo(99999f, three[i].center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
            yield return new WaitForSeconds(0.45f);
            Lens("vencido", middle + side * 13f + Vector3.up * 3.2f, middle + Vector3.up * 3.6f, 60f);
            yield return new WaitForSeconds(4f);
            Lens("apagado", middle + side * 13f + Vector3.up * 3.2f, middle + Vector3.up * 3.6f, 60f);
        }

        static void Lens(string name, Vector3 from, Vector3 to, float fieldOfView)
        {
            from.y = Mathf.Max(from.y, Game.terrain.GetHeight(from.x, from.z) + 1.2f);
            pilot.DroneShot(name, from, to, fieldOfView, 950f);
        }

        static IEnumerator Saved()
        {
            yield return new WaitForSeconds(1.5f);
            IReadOnlyList<ChallengeAltar> all = ChallengeAltar.all;
            for (int i = 0; i < all.Count; i++) pilot.Note($"altar {i}: {all[i].guardianId} ({all[i].transform.position.x:0.0},{all[i].transform.position.y:0.0},{all[i].transform.position.z:0.0}) {all[i].phase} dia {all[i].readyDay.Value}");
            BossBase boss = Game.bosses.activeBoss;
            if (boss != null)
            {
                Check(boss.marches && Mathf.Abs(boss.health01 - 0.6f) < 0.02f, $"chefe restaurado marcha com {boss.health01 * 100f:0}% da vida em ({boss.arena.x:0},{boss.arena.z:0})");
                Check(all[0].phase == AltarState.Cooling, "altar segue apagado depois de carregar");
                yield break;
            }
            yield return Hold(all[0]);
            yield return new WaitForSeconds(all[0].summonTime + 0.8f);
            foreach (Enemy giant in Champions(all[0])) giant.ServerKill();
            yield return new WaitForSeconds(1f);
            yield return Go(Game.pois.bossArena + new Vector3(230f, 0f, 60f));
            Game.bosses.SpawnBossNow();
            yield return new WaitForSeconds(5f);
            boss = Game.bosses.activeBoss;
            boss.ServerSetHealth01(0.6f);
            boss.ServerMarchNow();
            yield return new WaitForSeconds(14f);
            pilot.Note($"{boss.bossId} em ({boss.arena.x:0},{boss.arena.z:0}), arena em ({Game.pois.bossArena.x:0},{Game.pois.bossArena.z:0})");
            Game.save.SaveWorld();
            yield return new WaitForSeconds(1f);
        }

        static IEnumerator Loot()
        {
            var results = new List<ItemStack>();
            const int trials = 20000;
            foreach (string id in AltarSystem.GuardiansOf(Game.world.map.biome))
            {
                LootTable table = Game.data.FindLoot("champion_" + id);
                Check(table != null, "tabela champion_" + id);
                if (table == null) continue;
                int sniper = 0;
                int heavy = 0;
                int luckySniper = 0;
                int anyGun = 0;
                for (int i = 0; i < trials; i++)
                {
                    results.Clear();
                    for (int k = 0; k < 3; k++) table.Roll(results, 0f);
                    if (Has(results, "sniper_50")) sniper++;
                    if (Has(results, "metralhadora")) heavy++;
                    if (results.Exists(item => Game.items.Get(item.item).weapon != null)) anyGun++;
                    results.Clear();
                    for (int k = 0; k < 3; k++) table.Roll(results, 50f);
                    if (Has(results, "sniper_50")) luckySniper++;
                }
                pilot.Note($"{id}: por altar sniper militar {sniper * 100f / trials:0.0}% (com sorte 50: {luckySniper * 100f / trials:0.0}%), LMG {heavy * 100f / trials:0.0}%, alguma arma {anyGun * 100f / trials:0}%");
                yield return null;
            }
        }

        static bool Has(List<ItemStack> list, string id)
        {
            ushort wanted = Game.items.IndexOf(id);
            return list.Exists(item => item.item == wanted);
        }

        static float nextPull;

        static void AltarHost(AutoPilot current, PlayerAgent agent, float t)
        {
            agent.vitals.godMode = true;
            ChallengeAltar altar = ChallengeAltar.all.Count > 0 ? ChallengeAltar.all[0] : null;
            if (altar == null) return;
            AltarSystem.instance.forcedRoll = 0.5f;
            if (altar.phase == AltarState.Active && current.Once("chActive"))
            {
                current.Note($"OK anfitrião: o cliente ativou o altar, {Champions(altar).Count} gigantes");
                current.StartCoroutine(AltarShare(current, agent, altar));
            }
            if (altar.phase != AltarState.Idle || t < nextPull) return;
            nextPull = t + 6f;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent guest = Game.players[i];
                if (guest == null || guest == agent) continue;
                guest.vitals.godMode = true;
                guest.ServerTeleport(altar.transform.position + altar.transform.rotation * Quaternion.Euler(0f, 60f, 0f) * Vector3.forward * 2.7f + Vector3.up, 0f);
            }
        }

        static PlayerAgent Visitor(PlayerAgent agent)
        {
            for (int i = 0; i < Game.players.Count; i++) if (Game.players[i] != null && Game.players[i] != agent) return Game.players[i];
            return null;
        }

        static IEnumerator AltarShare(AutoPilot current, PlayerAgent agent, ChallengeAltar altar)
        {
            yield return new WaitForSeconds(9f);
            foreach (Enemy giant in Champions(altar)) giant.ApplyDamage(new DamageInfo(99999f, giant.center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, agent.OwnerClientId, 0));
            yield return new WaitForSeconds(6f);
            current.Note($"anfitrião: altar em {altar.phase}, {Object.FindObjectsByType<WorldItem>().Length} itens no chão");
            ChallengeAltar second = ChallengeAltar.all[1];
            PlayerAgent guest = Visitor(agent);
            if (guest == null) yield break;
            Vector3 middle = second.transform.position;
            guest.ServerTeleport(middle + second.transform.rotation * Vector3.forward * 9f + Vector3.up, 0f);
            agent.ServerTeleport(middle + second.transform.rotation * Vector3.back * 9f + Vector3.up, 0f);
            yield return new WaitForSeconds(3f);
            AltarSystem.instance.forcedRoll = 0.001f;
            AltarSystem.instance.ServerActivate(second, agent);
            yield return new WaitForSeconds(second.summonTime + 6f);
            current.Note($"anfitrião: {BossBase.all.Count} chefes do altar");
            for (int i = BossBase.all.Count - 1; i >= 0; i--) BossBase.all[i].ServerKill();
            yield return new WaitForSeconds(9f);
            BossChest[] chests = Object.FindObjectsByType<BossChest>();
            current.Note($"anfitrião: {chests.Length} baús de chefe");
            guest = Visitor(agent);
            if (chests.Length == 0 || guest == null) yield break;
            BossChest chest = chests[0];
            Vector3 stand = chest.transform.position + chest.transform.forward * 1.8f + Vector3.up * 0.4f;
            guest.ServerTeleport(stand, Quaternion.LookRotation(-chest.transform.forward).eulerAngles.y);
            yield return new WaitForSeconds(9f);
            current.Note((chest.opened.Value ? "OK " : "FALHA ") + "anfitrião: baú aberto pelo visitante");
            yield return new WaitForSeconds(6f);
            current.Leave();
        }

        class GuestWatch : MonoBehaviour
        {
            IEnumerator After(AutoPilot current, PlayerAgent agent)
            {
                current.enabled = false;
                GameInput.simulatedMove = Vector2.zero;
                GameEvents.notified += (text, tone) => current.Note("aviso ao visitante: " + text);
                Vector3 middle = near.transform.position;
                current.DroneShot("visitante_gigantes", middle + new Vector3(12f, 6f, -14f), middle + Vector3.up * 2.5f, 62f, 900f);
                float limit = Time.time + 30f;
                while (near.phase != AltarState.Cooling && Time.time < limit) yield return null;
                yield return new WaitForSeconds(0.6f);
                current.Note((near.phase == AltarState.Cooling ? "OK " : "FALHA ") + $"cliente vê o altar vencido, {Object.FindObjectsByType<WorldItem>().Length} itens no chão");
                current.DroneShot("visitante_vitoria", middle + new Vector3(9f, 5f, -10f), middle + Vector3.up * 2f, 62f, 900f);
                limit = Time.time + 40f;
                while (BossBase.all.Count < 3 && Time.time < limit) yield return null;
                yield return new WaitForSeconds(3f);
                current.Note((BossBase.all.Count == 3 ? "OK " : "FALHA ") + $"cliente vê {BossBase.all.Count} chefes do altar");
                current.Shot("visitante_chefes");
                limit = Time.time + 40f;
                while (Object.FindObjectsByType<BossChest>().Length < 3 && Time.time < limit) yield return null;
                yield return new WaitForSeconds(1f);
                BossChest[] chests = Object.FindObjectsByType<BossChest>();
                current.Note((chests.Length == 3 ? "OK " : "FALHA ") + $"cliente vê {chests.Length} baús de chefe");
                BossChest chest = null;
                limit = Time.time + 30f;
                while (chest == null && Time.time < limit)
                {
                    foreach (BossChest item in chests) if (item != null && Vector3.Distance(item.transform.position, agent.transform.position) < 3f) chest = item;
                    yield return null;
                }
                yield return new WaitForSeconds(1f);
                if (chest != null)
                {
                    current.Shot("visitante_bau");
                    yield return new WaitForSeconds(0.5f);
                    chest.Interact(agent);
                    limit = Time.time + 6f;
                    while ((!chest.isOpenLocally || chest.isEmpty) && Time.time < limit) yield return null;
                    current.Note((chest.isOpenLocally && !chest.isEmpty ? "OK " : "FALHA ") + $"cliente abriu {chest.displayTitle} e vê o conteúdo");
                    yield return new WaitForSeconds(1.2f);
                    current.Shot("visitante_bau_aberto");
                }
                else current.Note("FALHA cliente não chegou perto de um baú");
                yield return new WaitForSeconds(3f);
                current.enabled = true;
                current.Leave();
            }

            ChallengeAltar near;
            float since;
            bool done;

            void Update()
            {
                PlayerAgent agent = Game.localPlayer;
                AutoPilot current = Object.FindAnyObjectByType<AutoPilot>();
                if (done || agent == null || current == null || Game.isServer || ChallengeAltar.all.Count == 0) return;
                if (current.Once("chSeen")) current.Note($"cliente vê {ChallengeAltar.all.Count} altares, primeiro {ChallengeAltar.all[0].guardianName}");
                if (near == null)
                {
                    for (int i = 0; i < ChallengeAltar.all.Count; i++) if (BossBase.PlanarDistance(ChallengeAltar.all[i].transform.position, agent.transform.position) < 4f) near = ChallengeAltar.all[i];
                    since = Time.time;
                    return;
                }
                if (near.phase == AltarState.Idle && Time.time - since > 1f)
                {
                    since = Time.time + 2f;
                    near.holdForTest = true;
                    near.Interact(agent);
                }
                if (near.phase != AltarState.Active) return;
                List<Enemy> three = Champions(near);
                if (three.Count != 3) return;
                done = true;
                Enemy template = Game.enemies.PrefabFor(near.guardianId).GetComponent<Enemy>();
                bool right = three.TrueForAll(item => Mathf.Approximately(item.transform.localScale.x, 2f) && Mathf.Approximately(item.radius, template.radius * 2f) && Mathf.Approximately(item.healthMax.Value, template.maxHealth * 2f));
                StartCoroutine(After(current, agent));
                current.Note((right ? "OK " : "FALHA ") + $"cliente vê 3 {three[0].displayName} com escala {three[0].transform.localScale.x:0.0}, raio {three[0].radius:0.00}, vida {three[0].healthMax.Value:0}");
            }
        }
    }
}
