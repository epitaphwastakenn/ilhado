using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot85TESOURO
    {
        const int samples = 200;

        static AutoPilot pilot;
        static PlayerAgent me;
        static int passed;
        static int failed;

        static TreasureSystem hunt => TreasureSystem.instance;
        static ushort mapIndex => Game.items.IndexOf(TreasureSystem.itemId);
        static string notePath => Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(pilot.shotFolder)), "tesouro_salvo.txt");

        public static void Register()
        {
            passed = 0;
            failed = 0;
            Mode("tesouroPontos85", Points, false);
            Mode("tesouro85", Cycle, false);
            Mode("tesouroVolta85", Back, false);
            Mode("tesouroRede85", Pair, true);
        }

        static void Mode(string flag, System.Func<IEnumerator> run, bool shared)
        {
            AutoPilot.RegisterMode(flag, (owner, player, t) =>
            {
                if (t < 2f || !owner.Once(flag)) return;
                pilot = owner;
                me = player;
                owner.Once("timeout");
                owner.StartCoroutine(run());
            });
            if (shared) AutoPilot.ShareMode(flag);
        }

        static void Check(bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static IEnumerator End(string name)
        {
            pilot.Note($"resultado {name}: {passed} OK, {failed} falhas");
            yield return Wait(0.5f);
            pilot.Leave();
        }

        static WaitForSecondsRealtime Wait(float seconds) => new WaitForSecondsRealtime(seconds);

        static IEnumerator Until(System.Func<bool> ready, float seconds)
        {
            for (float since = Time.realtimeSinceStartup; !ready() && Time.realtimeSinceStartup - since < seconds;) yield return null;
        }

        static List<ItemStack> Mine()
        {
            var found = new List<ItemStack>();
            for (int p = 0; p <= (int)InventoryPage.Backpack; p++)
            {
                InventoryModel.Grid page = me.inventory.model.Page((InventoryPage)p);
                if (page != null) found.AddRange(page.items.Where(item => item.stack.item == mapIndex).Select(item => item.stack));
            }
            return found;
        }

        static IEnumerator Go(Vector3 target, float away, float angle)
        {
            Vector3 point = target + Quaternion.Euler(0f, angle, 0f) * Vector3.forward * away;
            point.y = Mathf.Max(Game.terrain.GetHeight(point.x, point.z), Game.terrain.seaLevel - 0.6f) + 0.15f;
            me.motor.Teleport(point, 0f);
            yield return Wait(0.7f);
            Look(target);
            yield return Wait(0.25f);
        }

        static void Look(Vector3 target)
        {
            Vector3 way = target - me.eyePosition;
            me.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg);
        }

        static float OpenSide(Vector3 target, float away)
        {
            float best = 0f;
            float flattest = float.MaxValue;
            float height = Game.terrain.GetHeight(target.x, target.z);
            var found = new List<Obstacle>();
            for (int i = 0; i < 16; i++)
            {
                Vector3 point = target + Quaternion.Euler(0f, i * 22.5f, 0f) * Vector3.forward * away;
                float score = Mathf.Abs(Game.terrain.GetHeight(point.x, point.z) - height);
                Game.terrain.QueryObstacles(point, 1.2f, found);
                score += found.Count * 3f;
                if (score >= flattest) continue;
                flattest = score;
                best = i * 22.5f;
            }
            return best;
        }

        static void Drone(string name, Vector3 target, float angle, float away, float lift, float view = 42f)
        {
            Vector3 eye = target + Quaternion.Euler(0f, angle, 0f) * Vector3.forward * away;
            eye.y = Mathf.Max(target.y, Game.terrain.GetHeight(eye.x, eye.z)) + lift;
            pilot.DroneShot(name, eye, target + Vector3.up * 0.35f, view, 900f);
        }

        static string BadSpot(Vector3 spot, bool beach)
        {
            float ground = Game.terrain.GetHeight(spot.x, spot.z);
            float over = ground - Game.terrain.seaLevel;
            if (beach ? over < 0f || over > 0.45f : over < 1.3f) return "altura " + over.ToString("0.0");
            if (!Physics.Raycast(new Vector3(spot.x, ground + 90f, spot.z), Vector3.down, out RaycastHit hit, 100f, Layers.groundMask, QueryTriggerInteraction.Ignore) || Mathf.Abs(hit.point.y - ground) > 0.5f) return "algo por cima";
            if (Physics.CheckSphere(new Vector3(spot.x, ground + 1.3f, spot.z), beach ? 0.4f : 0.9f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return "encostado em algo";
            foreach (PoiInfo poi in Game.pois.pois) if (BossBase.PlanarDistance(poi.position, spot) < poi.radius) return "dentro de " + poi.name;
            foreach (RoadLine line in Game.pois.roadNetwork.lines) foreach (Vector2 point in line.points) if ((point - new Vector2(spot.x, spot.z)).magnitude < line.width * 0.5f + 1f) return "na estrada";
            return Deadzone.Contains(spot, 0f) ? "Zona Morta" : null;
        }

        static IEnumerator Points()
        {
            yield return Until(() => hunt != null && hunt.bottleCount > 0, 8f);
            var random = new System.Random(pilot.worldSeed * 31 + 5);
            var watch = new System.Diagnostics.Stopwatch();
            var bottles = new List<Vector3>();
            int broken = 0;
            double worst = 0d;
            for (int i = 0; i < samples; i++)
            {
                watch.Restart();
                bool found = TreasureSpots.FindBottle(random, new List<Vector3>(), out Vector3 spot, out float yaw);
                worst = System.Math.Max(worst, watch.Elapsed.TotalMilliseconds);
                string wrong = found ? BadSpot(spot, true) : "não achou";
                if (wrong != null)
                {
                    broken++;
                    pilot.Note($"garrafa {i} em ({spot.x:0},{spot.z:0}): {wrong}");
                }
                bottles.Add(spot);
                if (i % 10 == 9) yield return null;
            }
            Check(broken == 0, $"{samples} garrafas, {broken} inválidas, {bottles.Select(b => (Mathf.RoundToInt(b.x / 60f), Mathf.RoundToInt(b.z / 60f))).Distinct().Count()} trechos de praia, pior {worst:0} ms");
            var pits = new List<Vector3>();
            broken = 0;
            worst = 0d;
            var steps = new List<float>();
            for (int i = 0; i < samples; i++)
            {
                watch.Restart();
                bool found = TreasureSpots.FindPit(random, bottles[i], pits.Skip(Mathf.Max(0, pits.Count - 8)).ToList(), out Vector3 spot, out float yaw);
                worst = System.Math.Max(worst, watch.Elapsed.TotalMilliseconds);
                string wrong = !found ? "não achou" : BossBase.PlanarDistance(spot, bottles[i]) < TreasureSpots.farFromBottle ? "perto da garrafa" : BadSpot(spot, false);
                if (wrong != null)
                {
                    broken++;
                    pilot.Note($"tesouro {i} em ({spot.x:0},{spot.z:0}): {wrong}");
                }
                pits.Add(spot);
                if (TreasureHint.Landmark(spot, out PoiInfo poi)) steps.Add(BossBase.PlanarDistance(spot, poi.position));
                if (!PenText.Readable(TreasureHint.Write((ushort)(i + 1), spot), false)) Check(false, "letra sem desenho na dica: " + TreasureHint.Write((ushort)(i + 1), spot));
                if (i % 5 == 4) yield return null;
            }
            Check(broken == 0, $"{samples} tesouros, {broken} inválidos, pior {worst:0} ms, {pits.Select(b => (Mathf.RoundToInt(b.x / 60f), Mathf.RoundToInt(b.z / 60f))).Distinct().Count()} cantos diferentes, distância média da garrafa {pits.Select((p, i) => BossBase.PlanarDistance(p, bottles[i])).Average():0} m, do lugar citado {steps.Average():0} m (máximo {steps.Max():0})");
            for (int i = 0; i < 4; i++) pilot.Note("dica: " + TreasureHint.Write((ushort)(i + 1), pits[i]).Replace("\n", " / "));
            int coins = 0;
            int guns = 0;
            int value = 0;
            int full = 0;
            for (int i = 0; i < samples; i++)
            {
                List<ItemStack> loot = TreasureSystem.RollLoot();
                coins += loot.Where(stack => stack.definition.id == "coin").Sum(stack => stack.amount);
                guns += loot.Count(stack => stack.definition.weapon != null && stack.definition.weapon.isGun);
                value += loot.Sum(stack => stack.definition.price * stack.amount);
                var grid = new InventoryModel.Grid(8, 6);
                if (loot.Any(stack => grid.Insert(stack) > 0)) full++;
            }
            LootTable hoard = DenLoot.Table(Game.data, "ilha_" + DenLoot.hoard);
            int other = 0;
            var rolled = new List<ItemStack>();
            for (int i = 0; i < samples; i++) hoard.Roll(rolled, 0f);
            other = rolled.Sum(stack => stack.definition.price * stack.amount);
            Check(guns == samples && full <= 4, $"baú médio: {coins / samples} moedas, preço de tabela {value / samples} (caixa final da Gruta Verde: {other / samples}), {full} de {samples} não couberam inteiros");
            yield return End("pontos");
        }

        static IEnumerator Dig(TreasurePitState pit, System.Func<bool> done, float limit)
        {
            Look(pit.position + Vector3.up * 0.25f);
            yield return Wait(0.2f);
            GameInput.SimulateHold(GameButton.Interact, true);
            GameInput.SimulatePress(GameButton.Interact);
            yield return Until(done, limit);
            GameInput.SimulateHold(GameButton.Interact, false);
        }

        static bool Risen(ushort id) => hunt.TryPit(id, out TreasurePitState now) && now.risen;

        static byte Dug(ushort id) => hunt.TryPit(id, out TreasurePitState now) ? now.dug : (byte)0;

        static TreasureChest ChestNear(Vector3 at) => Object.FindObjectsByType<TreasureChest>().Where(one => one.IsSpawned && (one.transform.position - at).magnitude < 3f).FirstOrDefault();

        static int Corpses(Vector3 at) => Object.FindObjectsByType<Enemy>().Count(enemy => enemy.isAlive && enemy.enemyId == "zumbi" && (enemy.transform.position - at).magnitude < 14f);

        static IEnumerator Fetch(int index, bool photos)
        {
            TreasureBottleState bottle = hunt.BottleAt(index);
            int before = hunt.bottleCount;
            int maps = Mine().Count;
            if (photos)
            {
                yield return Go(bottle.position, 24f, OpenSide(bottle.position, 24f));
                yield return Wait(1.5f);
                pilot.Shot("03_garrafa_24m");
                yield return Wait(0.2f);
            }
            yield return Go(bottle.position, 2f, bottle.yaw + 90f);
            TreasureBottle view = hunt.BottleOf(bottle.id);
            Look(view.transform.position + view.transform.right * -0.2f + Vector3.up * 0.1f);
            yield return Wait(photos ? 1.6f : 0.4f);
            if (photos)
            {
                pilot.Shot("01_garrafa_perto");
                Drone("02_garrafa_detalhe", view.transform.position, bottle.yaw + 60f, 1.7f, 0.75f, 36f);
                yield return Wait(0.3f);
            }
            PlayerInteractor hand = me.GetComponent<PlayerInteractor>();
            Check(ReferenceEquals(hand.current, view), "a mira acha a garrafa: " + hand.currentPrompt);
            GameInput.SimulatePress(GameButton.Interact);
            yield return Until(() => Mine().Count > maps, 3f);
            List<ItemStack> now = Mine();
            Check(now.Count == maps + 1 && now.All(stack => stack.data != 0) && hunt.bottleCount == before - 1, $"garrafa vira mapa {now.LastOrDefault().data}, sobram {hunt.bottleCount} na praia");
            if (now.Count > 0 && hunt.TryPit(now.Last().data, out TreasurePitState pit)) Check(BossBase.PlanarDistance(pit.position, bottle.position) >= TreasureSpots.farFromBottle, $"tesouro a {BossBase.PlanarDistance(pit.position, bottle.position):0} m da garrafa");
        }

        static IEnumerator Cycle()
        {
            me.vitals.godMode = true;
            Game.world.SkipToDay();
            yield return Until(() => hunt != null && hunt.bottleCount >= 2, 10f);
            Check(hunt.bottleCount >= 2, $"{hunt.bottleCount} garrafas de manhã");
            DebugCheats.Give(me, "mochila_viagem", 1);
            DebugCheats.Give(me, "picareta", 1);
            yield return Wait(0.5f);
            Game.world.cycleAnchor.Value -= Game.world.dayLength.Value * 0.35f;
            yield return Wait(1f);
            yield return Fetch(0, true);
            yield return Fetch(0, false);
            Game.world.SkipToDay();
            yield return Wait(1.5f);
            Check(hunt.bottleCount == 4, $"manhã seguinte: {hunt.bottleCount} garrafas na praia");
            Game.world.SkipToDay();
            yield return Wait(1.5f);
            int full = hunt.bottleCount;
            Game.world.SkipToDay();
            yield return Wait(1.5f);
            Check(full == 4 && hunt.bottleCount == 4, $"com 3 ou mais na praia a maré não traz outra ({full} e {hunt.bottleCount})");
            DebugCheats.Give(me, TreasureSystem.itemId, 1);
            yield return Until(() => Mine().Count == 3 && Mine().All(stack => stack.data != 0), 4f);
            List<ushort> ids = Mine().Select(stack => stack.data).ToList();
            Check(ids.Count == 3 && ids.Distinct().Count() == 3 && ids.All(id => hunt.TryPit(id, out _)), "mapa achado em caixa também ganha lugar próprio: " + string.Join(", ", ids));
            if (ids.Count < 3)
            {
                yield return End("ciclo");
                yield break;
            }
            for (int i = 0; i < 3; i++)
            {
                var watch = System.Diagnostics.Stopwatch.StartNew();
                Game.ui.OpenTreasure(ids[i]);
                double spent = watch.Elapsed.TotalMilliseconds;
                yield return Wait(0.9f);
                Check(Game.ui.treasure.isOpen && Game.ui.treasure.mapId == ids[i], $"papel {ids[i]} aberto em {spent:0} ms: " + Game.ui.treasure.text.Replace("\n", " / "));
                pilot.Shot("04_papel_" + i);
                yield return Wait(0.2f);
                Game.ui.CloseAll();
                Game.ui.treasure.Close();
                yield return Wait(0.3f);
            }
            Game.world.cycleAnchor.Value -= Game.world.dayLength.Value * 0.35f;
            hunt.TryPit(ids[0], out TreasurePitState pit);
            float side = OpenSide(pit.position, 2.1f);
            yield return Go(pit.position, 2.1f, side);
            Look(pit.position);
            yield return Wait(0.4f);
            Check(hunt.MarkOf(ids[0]) != null, "quem tem o mapa vê o X: " + me.GetComponent<PlayerInteractor>().currentPrompt);
            pilot.Shot("05_marca");
            Drone("06_marca_detalhe", pit.position, side + 40f, 3.1f, 1.5f);
            Drone("06_marca_longe", pit.position, side + 40f, 16f, 2.2f, 50f);
            hunt.forcedAmbush = 1f;
            float since = Time.time;
            yield return Dig(pit, () => Dug(ids[0]) >= 24, 8f);
            Drone("07_cavando", pit.position, side + 60f, 4.2f, 1.6f);
            GameInput.SimulatePress(GameButton.Perspective);
            yield return Wait(0.5f);
            yield return Dig(pit, () => Dug(ids[0]) >= 48, 8f);
            pilot.Shot("07_cavando_eu");
            yield return Wait(0.2f);
            GameInput.SimulatePress(GameButton.Perspective);
            yield return Wait(0.6f);
            byte half = Dug(ids[0]);
            yield return Dig(pit, () => Risen(ids[0]), 8f);
            Check(half >= 48 && Risen(ids[0]), $"cavou em {Time.time - since:0.0} s com uma pausa no meio ({half}% guardado)");
            yield return Wait(0.75f);
            Drone("08_bau_subindo", pit.position, side + 25f, 4f, 1.5f);
            TreasureChest chest = ChestNear(pit.position);
            Check(chest != null && !chest.CanInteract(me) && Mine().Count == 3, "baú sobe trancado e o mapa ainda está na mochila");
            yield return Until(() => chest.isRisen, 5f);
            yield return Wait(0.5f);
            Drone("09_bau_fechado", pit.position, side + 25f, 3.4f, 1.35f);
            Look(chest.transform.position + Vector3.up * 0.45f);
            yield return Wait(0.3f);
            GameInput.SimulatePress(GameButton.Interact);
            yield return Until(() => chest.opened.Value, 3f);
            yield return Wait(1.6f);
            pilot.Shot("10_bau_janela");
            Check(chest.opened.Value && Mine().Count == 2 && !hunt.TryPit(ids[0], out _), "abrir gasta o mapa e apaga o ponto");
            pilot.Note("dentro do baú: " + string.Join(", ", chest.EnsureGrid().items.Select(item => item.stack.definition.id + " x" + item.stack.amount)));
            Game.ui.CloseAll();
            yield return Wait(0.5f);
            Drone("11_bau_aberto_dia", pit.position, side + 25f, 3f, 1.5f);
            pilot.Shot("11_bau_aberto_eu");
            Check(Corpses(pit.position) == 0, "sem emboscada quando a sorte ajuda");
            yield return MoveWhenBuilt(ids[1]);
            Game.world.SkipToNight();
            yield return Wait(1f);
            hunt.TryPit(ids[1], out pit);
            side = OpenSide(pit.position, 2.1f);
            yield return Go(pit.position, 2.1f, side);
            GameInput.SimulatePress(GameButton.Hotbar2);
            yield return Wait(1f);
            since = Time.time;
            yield return Dig(pit, () => Risen(ids[1]), 9f);
            Check(Risen(ids[1]), $"com {(me.inventory.heldItem != null ? me.inventory.heldItem.id : "mão vazia")} cavou em {Time.time - since:0.0} s");
            chest = ChestNear(pit.position);
            yield return Until(() => chest.isRisen, 5f);
            yield return Wait(0.3f);
            Look(chest.transform.position + Vector3.up * 0.45f);
            yield return Wait(0.3f);
            GameInput.SimulatePress(GameButton.Interact);
            yield return Until(() => chest.opened.Value, 3f);
            yield return Wait(1.7f);
            Game.ui.CloseAll();
            Drone("12_mortos_saindo", pit.position, side + 20f, 6.5f, 2.4f, 52f);
            yield return Wait(1.2f);
            Drone("13_bau_noite", pit.position, side + 25f, 3.4f, 1.5f);
            Drone("13_bau_noite_longe", pit.position, side + 25f, 8f, 2.6f, 50f);
            int dead = Corpses(pit.position);
            Check(dead >= 2 && dead <= 3, $"de noite saem {dead} mortos da terra");
            foreach (Enemy enemy in Object.FindObjectsByType<Enemy>()) if (enemy.isAlive && (enemy.transform.position - pit.position).magnitude < 20f) enemy.ServerKill();
            yield return Fetch(0, false);
            List<ushort> kept = Mine().Select(stack => stack.data).ToList();
            hunt.TryPit(kept[0], out pit);
            yield return Go(pit.position, 2.1f, OpenSide(pit.position, 2.1f));
            yield return Dig(pit, () => Risen(kept[0]), 9f);
            chest = ChestNear(pit.position);
            hunt.TryPit(kept[1], out pit);
            yield return Go(pit.position, 2.1f, OpenSide(pit.position, 2.1f));
            yield return Dig(pit, () => Dug(kept[1]) >= 32, 9f);
            yield return Wait(0.5f);
            File.WriteAllLines(notePath, State(chest));
            pilot.Note("guardado: " + string.Join(" | ", State(chest)));
            yield return End("ciclo");
        }

        static string[] State(TreasureChest chest)
        {
            var lines = new List<string> { "garrafas " + string.Join(" ", Enumerable.Range(0, hunt.bottleCount).Select(i => hunt.BottleAt(i)).Select(b => $"{b.id}:{b.position.x:0},{b.position.z:0}").OrderBy(text => text)) };
            lines.Add("buracos " + string.Join(" ", Enumerable.Range(0, hunt.pitCount).Select(i => hunt.PitAt(i)).Select(p => $"{p.id}:{p.position.x:0},{p.position.z:0}:{p.dug}:{p.risen}").OrderBy(text => text)));
            lines.Add("mapas " + string.Join(" ", Mine().Select(stack => stack.data).OrderBy(id => id)));
            lines.Add("bau " + (chest == null ? "nenhum" : $"{chest.pit}:{chest.opened.Value}:" + string.Join(" ", chest.EnsureGrid().items.Select(item => item.stack.definition.id + "x" + item.stack.amount).OrderBy(text => text))));
            return lines.ToArray();
        }

        static IEnumerator MoveWhenBuilt(ushort id)
        {
            hunt.TryPit(id, out TreasurePitState pit);
            Vector3 old = pit.position;
            yield return Go(old, 5f, OpenSide(old, 5f));
            DebugCheats.Give(me, "madeira", 200);
            yield return Wait(0.3f);
            BuildPiece piece = Game.building.catalog.Find("fundacao_madeira");
            string reason = null;
            bool built = false;
            for (int i = 0; i < 9 && !built && piece != null; i++) built = Game.building.ServerBuild(piece, old + new Vector3(0f, 0.1f + i * 0.15f, 0f), Quaternion.identity, me, out reason);
            Check(built, "fundação em cima do X " + reason);
            if (!built) yield break;
            yield return Until(() => hunt.TryPit(id, out TreasurePitState now) && now.position != old, 6f);
            hunt.TryPit(id, out pit);
            Check(pit.position != old && TreasureSpots.PitFits(pit.position), $"o X mudou para {BossBase.PlanarDistance(old, pit.position):0} m dali");
        }

        static IEnumerator Back()
        {
            me.vitals.godMode = true;
            yield return Until(() => hunt != null && hunt.pitCount > 0, 8f);
            yield return Wait(2f);
            TreasureChest chest = Object.FindObjectsByType<TreasureChest>().FirstOrDefault(one => one.IsSpawned && !one.opened.Value);
            string[] before = File.ReadAllLines(notePath);
            string[] now = State(chest);
            for (int i = 0; i < before.Length; i++) Check(before[i] == now[i], "voltou igual: " + now[i] + (before[i] == now[i] ? string.Empty : "   ANTES " + before[i]));
            Check(Object.FindObjectsByType<BossChest>().Count(one => !(one is TreasureChest)) == 0, "o baú salvo não volta em dobro");
            if (chest != null)
            {
                hunt.forcedAmbush = 1f;
                ushort id = chest.pit;
                yield return Go(chest.transform.position, 2.1f, chest.transform.eulerAngles.y);
                Look(chest.transform.position + Vector3.up * 0.45f);
                yield return Wait(0.4f);
                PlayerInteractor hand = me.GetComponent<PlayerInteractor>();
                pilot.Note($"mira: {(hand.current as Component)?.name} '{hand.currentPrompt}', distância {(me.transform.position - chest.transform.position).magnitude:0.0}, em pé {chest.isRisen}, visto {chest.Sees(me)}, caixa {chest.sightBox}, base {chest.transform.position} olho {me.eyePosition}");
                pilot.Shot("20_bau_salvo");
                GameInput.SimulatePress(GameButton.Interact);
                yield return Until(() => chest.opened.Value, 3f);
                yield return Wait(0.6f);
                Check(chest.opened.Value && Mine().All(stack => stack.data != id), "baú salvo abre e gasta o mapa dele");
            }
            yield return End("volta");
        }

        static IEnumerator Pair()
        {
            me.vitals.godMode = true;
            if (Game.isServer)
            {
                Game.world.SkipToDay();
                hunt.forcedAmbush = 0f;
                yield return Until(() => Game.players.Count > 1, 40f);
                foreach (PlayerAgent player in Game.players) player.vitals.godMode = true;
                yield return Until(() => Object.FindObjectsByType<TreasureChest>().Any(chest => chest.opened.Value), 45f);
                TreasureChest seen = Object.FindObjectsByType<TreasureChest>().FirstOrDefault();
                Check(seen != null && seen.opened.Value, "o servidor viu o convidado abrir o baú");
                yield return Wait(3f);
                int risen = Corpses(seen.transform.position);
                Check(risen >= 2 && risen <= 3, $"de dia, com azar, saem {risen} mortos");
                yield return Wait(5f);
                Check(Mine().Count == 0 && hunt.pitCount == 0, "nenhum ponto sobrando");
                yield return End("host");
                yield break;
            }
            yield return Until(() => hunt != null && hunt.bottleCount > 0, 15f);
            Check(hunt.bottleCount > 0, $"convidado vê {hunt.bottleCount} garrafas");
            yield return Fetch(0, false);
            ushort id = Mine().Select(stack => stack.data).FirstOrDefault();
            Game.ui.OpenTreasure(id);
            yield return Wait(0.6f);
            Check(Game.ui.treasure.isOpen, "convidado abre o papel: " + Game.ui.treasure.text.Replace("\n", " / "));
            Game.ui.treasure.Close();
            yield return Wait(0.4f);
            hunt.TryPit(id, out TreasurePitState pit);
            yield return Go(pit.position, 2.1f, OpenSide(pit.position, 2.1f));
            yield return Wait(1f);
            float since = Time.time;
            yield return Dig(pit, () => Risen(id), 12f);
            Check(Risen(id), $"convidado cavou em {Time.time - since:0.0} s");
            yield return Until(() => ChestNear(pit.position) != null && ChestNear(pit.position).isRisen, 6f);
            TreasureChest box = ChestNear(pit.position);
            yield return Wait(0.4f);
            Look(box.transform.position + Vector3.up * 0.45f);
            yield return Wait(0.4f);
            GameInput.SimulatePress(GameButton.Interact);
            yield return Until(() => box.opened.Value && Mine().Count == 0, 4f);
            Check(box.opened.Value && Mine().Count == 0 && ContainerBase.current == box, $"convidado abriu o baú com {(box.localSnapshot.isEmpty ? "nada" : "coisas")} dentro, mapa gasto");
            Game.ui.CloseAll();
            yield return Wait(3f);
            int walking = Corpses(pit.position);
            Check(walking >= 2, $"convidado vê {walking} mortos");
            yield return End("convidado");
        }
    }
}
