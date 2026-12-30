using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot85CARGA
    {
        const byte readySlot = 5;

        static int failures;

        static SupplyDropSystem supply => SupplyDropSystem.instance;

        public static void Register()
        {
            AutoPilot.RegisterMode("carga85", (pilot, player, t) => { if (t > 1.5f && pilot.Once("carga85")) pilot.StartCoroutine(Prove(pilot, player)); });
            AutoPilot.RegisterMode("carga85Fotos", (pilot, player, t) => { if (t > 1.5f && pilot.Once("carga85Fotos")) pilot.StartCoroutine(Photos(pilot, player)); });
            AutoPilot.RegisterMode("carga85Rede", (pilot, player, t) => { if (t > 1.5f && pilot.Once("carga85Rede")) pilot.StartCoroutine(player.IsServer ? NetHost(pilot, player) : NetGuest(pilot, player)); });
            AutoPilot.ShareMode("carga85Rede");
            AutoPilot.RegisterMode("carga85Guarda", (pilot, player, t) => { if (t > 1.5f && pilot.Once("carga85Guarda")) pilot.StartCoroutine(Keep(pilot, player)); });
            AutoPilot.RegisterMode("carga85Volta", (pilot, player, t) => { if (t > 1.5f && pilot.Once("carga85Volta")) pilot.StartCoroutine(Return(pilot)); });
        }

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (!ok) failures++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static IEnumerator Until(System.Func<bool> done, float seconds)
        {
            float limit = Time.time + seconds;
            while (!done() && Time.time < limit) yield return null;
        }

        static string State(Vector3 spot, float age, int origin, bool called = false)
        {
            float heading = SupplyPlan.ChooseHeading(spot, 77, out float altitude);
            var state = new SupplySave { nextDay = SupplyDropSystem.worldDays + 2f };
            state.drops.Add(new SupplyDropSave { origin = origin, called = called, target = spot, heading = heading, altitude = altitude, age = age });
            return JsonUtility.ToJson(state);
        }

        static void Jump(Vector3 spot, float age, int origin, bool called = false)
        {
            supply.ServerReset();
            supply.ServerRestore(State(spot, age, origin, called));
        }

        static string Contents(SupplyCrate crate) => string.Join(" ", crate.EnsureGrid().items.Select(entry => Game.items.Get(entry.stack.item).id + "x" + entry.stack.amount + ":" + entry.stack.data).OrderBy(text => text));

        static IEnumerator Prove(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            failures = 0;
            player.vitals.godMode = true;
            yield return Until(() => supply != null && Game.world.contentReady && supply.nextDay > 0f, 20f);
            Spots(pilot, player);
            if (pilot.mapNumber == 0) Rolls(pilot);
            yield return Clock(pilot);
            yield return Saves(pilot);
            yield return Refusals(pilot, player);
            pilot.Note($"FIM carga85 mapa {pilot.mapNumber}: {failures} falhas");
            pilot.Leave();
        }

        static void Spots(AutoPilot pilot, PlayerAgent player)
        {
            var people = new List<Vector3> { player.transform.position };
            var watch = System.Diagnostics.Stopwatch.StartNew();
            int found = 0;
            int bad = 0;
            float slowest = 0f;
            float nearest = float.MaxValue;
            float farthest = 0f;
            for (int i = 0; i < 30; i++)
            {
                watch.Restart();
                bool ok = SupplySpots.Choose(people, 140f, 420f, out Vector3 spot);
                slowest = Mathf.Max(slowest, (float)watch.Elapsed.TotalMilliseconds);
                if (!ok) continue;
                found++;
                string fault = Fault(spot);
                float away = Vector2.Distance(new Vector2(spot.x, spot.z), new Vector2(people[0].x, people[0].z));
                nearest = Mathf.Min(nearest, away);
                farthest = Mathf.Max(farthest, away);
                if (fault != null) bad++;
                if (fault != null || i < 3) pilot.Note($"  ponto {spot} {SupplySpots.Region(spot)} a {away:0} m{(fault != null ? " RUIM: " + fault : "")}");
            }
            Check(pilot, found == 30 && bad == 0, $"30 pontos sorteados: {found} achados, {bad} ruins, de {nearest:0} a {farthest:0} m do jogador, sorteio mais lento {slowest:0} ms");
        }

        static string Fault(Vector3 spot)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain.GetHeight(spot.x, spot.z) < terrain.WaterLevelAt(spot.x, spot.z) + 0.3f || WaterSpots.Wets(spot)) return "agua";
            if (Deadzone.Contains(spot, 5f)) return "zona morta";
            if (Vector3.Angle(terrain.GetNormal(spot.x, spot.z), Vector3.up) > 21f) return "ladeira";
            if (Game.pois.IsInsidePoi(spot, 2f)) return "dentro de lugar";
            float top = terrain.hasCeiling ? terrain.CeilingAt(spot.x, spot.z) - 1f : spot.y + 180f;
            if (Physics.SphereCast(new Vector3(spot.x, top, spot.z), 0.9f, Vector3.down, out RaycastHit hit, top - spot.y, Layers.groundMask, QueryTriggerInteraction.Ignore) && hit.point.y > spot.y + 1f) return "algo em cima: " + hit.collider.name + " a " + (hit.point.y - spot.y).ToString("0.0");
            if (Physics.CheckBox(spot + Vector3.up * 1.2f, new Vector3(1.1f, 0.6f, 0.8f), Quaternion.identity, Layers.groundMask, QueryTriggerInteraction.Ignore)) return "caixote preso";
            return null;
        }

        static void Rolls(AutoPilot pilot)
        {
            const int count = 2000;
            var rolled = new List<ItemStack>();
            var text = new StringBuilder();
            int banned = 0;
            int overflow = 0;
            int low = int.MaxValue;
            int high = 0;
            for (int origin = 0; origin < SupplyLoot.originCount; origin++)
            {
                var seen = new Dictionary<string, int>();
                var tiers = new int[6];
                for (int i = 0; i < count / SupplyLoot.originCount; i++)
                {
                    SupplyLoot.Roll(origin, rolled);
                    var grid = new InventoryModel.Grid(SupplyLoot.width, SupplyLoot.height, Game.items);
                    int best = 0;
                    var once = new HashSet<string>();
                    foreach (ItemStack stack in rolled)
                    {
                        ItemDefinition item = Game.items.Get(stack.item);
                        if (grid.Insert(stack) > 0) overflow++;
                        if (item.id.EndsWith("_nadir") || item.id.StartsWith("super_")) banned++;
                        best = Mathf.Max(best, (int)item.rarity);
                        once.Add(item.id);
                    }
                    foreach (string id in once) seen[id] = seen.TryGetValue(id, out int amount) ? amount + 1 : 1;
                    tiers[best]++;
                    int kinds = rolled.Count(stack => Game.items.Get(stack.item).category != ItemCategory.Ammo);
                    low = Mathf.Min(low, kinds);
                    high = Mathf.Max(high, kinds);
                }
                float share = 100f / (count / SupplyLoot.originCount);
                text.Clear().Append("  ").Append(SupplyLoot.OriginName(origin)).Append(" (% das cargas): ");
                foreach (KeyValuePair<string, int> entry in seen.OrderByDescending(entry => entry.Value)) text.Append(entry.Key).Append(' ').Append((entry.Value * share).ToString("0.0")).Append("; ");
                text.Append("| melhor item: incomum ").Append((tiers[1] * share).ToString("0.0")).Append(" raro ").Append((tiers[2] * share).ToString("0.0")).Append(" epico ").Append((tiers[3] * share).ToString("0.0")).Append(" lendario ").Append((tiers[4] * share).ToString("0.0")).Append(" reliquia ").Append((tiers[5] * share).ToString("0.0"));
                pilot.Note(text.ToString());
            }
            Check(pilot, banned == 0 && overflow == 0 && low >= 6 && high <= 9, $"{count} cargas sorteadas: {low} a {high} itens sem contar munição, {banned} proibidos, {overflow} sem caber");
        }

        static IEnumerator Clock(AutoPilot pilot)
        {
            supply.ServerReset();
            float start = SupplyDropSystem.worldDays;
            float due = supply.nextDay;
            Check(pilot, due > start && due <= start + SupplyPlan.intervalDays + 0.02f, $"primeira carga em {due - start:0.00} dias");
            Game.world.SkipToDay();
            yield return new WaitForSeconds(2.5f);
            Check(pilot, supply.drops.Count == 0, "um dia depois ainda não caiu nada");
            Game.world.SkipToDay();
            yield return new WaitForSeconds(2.5f);
            Check(pilot, supply.drops.Count == 0 == SupplyDropSystem.worldDays < due, $"dois dias depois: {SupplyDropSystem.worldDays - start:0.00} dias, {supply.drops.Count} cargas");
            for (int i = 0; i < 6; i++) Game.world.SkipToDay();
            yield return new WaitForSeconds(4f);
            Check(pilot, supply.drops.Count == 1, $"seis dias pulados de uma vez: {supply.drops.Count} carga no ar, sem acumular");
            float wait = supply.nextDay - SupplyDropSystem.worldDays;
            Check(pilot, wait > 2.4f && wait <= 2.51f, $"a seguinte ficou para {wait:0.00} dias");
            supply.ServerReset();
        }

        static IEnumerator Saves(AutoPilot pilot)
        {
            SupplySpots.Choose(out Vector3 spot);
            foreach ((string name, float age) in new[] { ("aviao", 30f), ("queda", 52f) })
            {
                Jump(spot, age, 3);
                yield return new WaitForSeconds(0.5f);
                Game.save.SaveSilently();
                string json = Game.save.current != null ? Game.save.current.supplyState : null;
                if (string.IsNullOrEmpty(json) || !json.Contains("\"age\"")) json = supply.ServerCapture();
                supply.ServerReset();
                supply.ServerRestore(json);
                yield return new WaitForSeconds(0.3f);
                bool kept = supply.drops.Count == 1 && Mathf.Abs(supply.clock - supply.drops[0].time - age) < 3f && supply.drops[0].target == spot && supply.drops[0].origin == 3;
                Check(pilot, kept, $"salvar com {name}: volta com a carga na idade {(supply.drops.Count > 0 ? supply.clock - supply.drops[0].time : -1f):0.0} s");
            }
            Jump(spot, SupplyPlan.land - 0.5f, 3);
            yield return Until(() => SupplyCrate.all.Count > 0, 5f);
            Check(pilot, SupplyCrate.all.Count == 1 && SupplyCrate.all[0].lockLeft > 70f, "pousou uma carga trancada");
            string before = Contents(SupplyCrate.all[0]);
            pilot.Note("  dentro: " + before);
            string locked = supply.ServerCapture();
            supply.ServerReset();
            supply.ServerRestore(locked);
            yield return new WaitForSeconds(0.5f);
            SupplyCrate crate = SupplyCrate.all.Count == 1 ? SupplyCrate.all[0] : null;
            Check(pilot, crate != null && crate.lockLeft > 60f && Contents(crate) == before, "salvar trancada: volta trancada e com os mesmos itens");
            Check(pilot, crate != null && !crate.CanAccess(Game.localPlayer), "ninguém abre antes da hora");
            crate.unlockAt.Value = supply.clock + 0.5f;
            yield return new WaitForSeconds(1.2f);
            Check(pilot, crate.CanAccess(Game.localPlayer), "destrancou na hora");
            Game.localPlayer.ServerTeleport(spot + new Vector3(0f, 0.4f, 2.6f), 180f);
            yield return new WaitForSeconds(1.5f);
            crate.RequestOpenRpc();
            yield return new WaitForSeconds(1f);
            Check(pilot, crate.opened.Value && ContainerBase.current == crate, "abriu como caixa de saque");
            string open = supply.ServerCapture();
            supply.ServerReset();
            supply.ServerRestore(open);
            yield return new WaitForSeconds(0.5f);
            crate = SupplyCrate.all.Count == 1 ? SupplyCrate.all[0] : null;
            Check(pilot, crate != null && crate.opened.Value && !crate.isLocked && Contents(crate) == before, "salvar aberta: volta aberta e com os mesmos itens");
            crate.leaveDay = SupplyDropSystem.worldDays - 0.01f;
            yield return new WaitForSeconds(0.5f);
            Check(pilot, SupplyCrate.all.Count == 0, "some depois de um dia de jogo");
            Jump(spot, SupplyPlan.land - 0.5f, 0);
            yield return Until(() => SupplyCrate.all.Count > 0, 5f);
            SupplyCrate.all[0].ServerClear();
            yield return new WaitForSeconds(17f);
            Check(pilot, SupplyCrate.all.Count == 0, "some depois de vazia");
            supply.ServerReset();
        }

        static IEnumerator Refusals(AutoPilot pilot, PlayerAgent player)
        {
            if (Game.pois.TryFind(PoiKind.Trader, out PoiInfo trader)) Check(pilot, SupplySpots.Refuse(trader.position, out _) != null, "comerciante: " + SupplySpots.Refuse(trader.position, out _));
            if (Deadzone.exists) Check(pilot, SupplySpots.Refuse(Deadzone.center, out _) != null, "Zona Morta: " + SupplySpots.Refuse(Deadzone.center, out _));
            SupplySpots.Choose(out Vector3 spot);
            player.ServerTeleport(spot + Vector3.up * 0.3f, 0f);
            yield return new WaitForSeconds(1.5f);
            Check(pilot, supply.ServerCall(player) != null, "sem sinalizador na mão não chama");
            DebugCheats.Give(player, SupplyDropSystem.itemId, 1);
            yield return new WaitForSeconds(0.5f);
            Wield(player);
            yield return new WaitForSeconds(1.5f);
            string refusal = supply.ServerCall(player);
            Check(pilot, refusal == null, "sinalizador na mão a céu aberto: " + (refusal ?? "aceito"));
            yield return new WaitForSeconds(2.5f);
            Check(pilot, supply.drops.Count == 1 && supply.drops[0].called && player.inventory.model.Count(Game.items.IndexOf(SupplyDropSystem.itemId)) == 0, "gastou o sinalizador e a carga vem");
            supply.ServerReset();
        }

        static void Wield(PlayerAgent player)
        {
            player.inventory.RequestBindHotbarRpc(4, Game.items.IndexOf(SupplyDropSystem.itemId));
            player.inventory.RequestSelectRpc(4);
        }

        static IEnumerator Look(AutoPilot pilot, string name, Vector3 from, Vector3 at, float fov)
        {
            yield return new WaitForEndOfFrame();
            pilot.DroneShot(name, from, at, fov, 900f);
        }

        static Vector3 High(Vector3 point, float up)
        {
            point.y = Mathf.Max(Game.terrain.GetHeight(point.x, point.z), Game.terrain.seaLevel) + up;
            return point;
        }

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            yield return Until(() => supply != null && Game.world.contentReady && supply.nextDay > 0f, 20f);
            bool cavern = CavernSky.active;
            int origin = cavern ? 3 : pilot.mapNumber;
            AutoPilot6VEIC.CastleHour(0.4f);
            SupplySpots.Choose(new List<Vector3> { player.transform.position }, 60f, 300f, out Vector3 spot);
            pilot.Note("lugar " + spot + " " + SupplySpots.Region(spot));
            float heading = SupplyPlan.ChooseHeading(spot, 77, out float altitude);
            Vector3 forward = Quaternion.Euler(0f, heading, 0f) * Vector3.forward;
            Vector3 side = Quaternion.Euler(0f, heading, 0f) * Vector3.right;
            player.ServerTeleport(High(spot + side * 7f - forward * 3f, 0.3f), 0f);
            yield return new WaitForSeconds(2f);
            Jump(spot, 38f, origin);
            yield return Until(() => supply.drops.Count > 0 && supply.clock - supply.drops[0].time > 39.6f, 8f);
            if (!cavern)
            {
                Vector3 plane = Object.FindAnyObjectByType<SupplyPlane>() != null ? Object.FindAnyObjectByType<SupplyPlane>().transform.position : spot + Vector3.up * 80f;
                yield return Look(pilot, "01_rampa", plane - forward * 24f + side * 13f - Vector3.up * 7f, plane - Vector3.up * 1f, 52f);
                yield return Until(() => supply.clock - supply.drops[0].time > 41.1f, 8f);
                plane = Object.FindAnyObjectByType<SupplyPlane>().transform.position;
                yield return Look(pilot, "02_solta", plane - forward * 62f + side * 26f - Vector3.up * 12f, plane - forward * 28f - Vector3.up * 6f, 50f);
            }
            else
            {
                yield return Until(() => supply.clock - supply.drops[0].time > 43f, 8f);
                yield return Look(pilot, "01_boca", High(spot + forward * 34f + side * 12f, 4f), new Vector3(spot.x, Mathf.Lerp(spot.y, altitude, 0.55f), spot.z), 74f);
                yield return Look(pilot, "02_boca_perto", new Vector3(spot.x, altitude - 34f, spot.z) + forward * 26f, new Vector3(spot.x, altitude - 6f, spot.z), 60f);
            }
            SupplyParcel parcel = Object.FindAnyObjectByType<SupplyParcel>();
            yield return Until(() => supply.clock - supply.drops[0].time > 49f, 10f);
            parcel = Object.FindAnyObjectByType<SupplyParcel>();
            if (parcel != null) yield return Look(pilot, "03_descida_perto", parcel.transform.position + forward * 15f + side * 7f - Vector3.up * 1f, parcel.transform.position + Vector3.up * 4.4f, 58f);
            yield return Until(() => supply.clock - supply.drops[0].time > 55f, 10f);
            yield return Look(pilot, "04_descida", High(spot + forward * 30f - side * 16f, 2.2f), spot + Vector3.up * 19f, 62f);
            yield return Until(() => supply.clock - supply.drops[0].time > SupplyPlan.land + 0.55f, 14f);
            yield return Look(pilot, "05_pouso", High(spot + forward * 9f + side * 9f, 2.6f), spot + Vector3.up * 2f, 60f);
            yield return new WaitForSeconds(6f);
            SupplyCrate crate = SupplyCrate.all[0];
            Vector3 front = crate.transform.forward;
            yield return Look(pilot, "06_chao", High(spot + front * 4.2f + crate.transform.right * 2.2f, 2f), spot + Vector3.up * 0.75f, 52f);
            player.ServerTeleport(High(spot + front * 3.4f, 0.2f), crate.transform.eulerAngles.y + 180f);
            yield return new WaitForSeconds(1f);
            player.motor.Face(crate.transform.eulerAngles.y + 180f, 16f);
            yield return new WaitForSeconds(1.2f);
            pilot.Shot("07_tela_trancada");
            yield return new WaitForSeconds(0.6f);
            yield return Look(pilot, "08_longe", High(spot + forward * 95f + side * 30f, 16f), spot + Vector3.up * 14f, 46f);
            Game.ui.OpenMap();
            yield return new WaitForSeconds(1.2f);
            pilot.Shot("08b_mapa");
            yield return new WaitForSeconds(0.6f);
            Game.ui.CloseAll();
            Game.ui.ToggleAdmin();
            Game.ui.admin.ShowPage(AdminPage.Server);
            yield return new WaitForSeconds(1f);
            pilot.Shot("08c_admin");
            yield return new WaitForSeconds(0.6f);
            Game.ui.CloseAll();
            AutoPilot6VEIC.CastleHour(1.5f);
            yield return new WaitForSeconds(4f);
            for (int i = 0; i < 3; i++)
            {
                yield return Look(pilot, "09_noite_" + i, High(spot + front * 5f - crate.transform.right * 3f, 2.1f), spot + Vector3.up * 0.9f, 55f);
                yield return new WaitForSeconds(0.17f);
            }
            crate.unlockAt.Value = supply.clock + 0.2f;
            yield return new WaitForSeconds(2f);
            crate.RequestOpenRpc();
            yield return new WaitForSeconds(1.8f);
            pilot.Shot("10_tela_aberta");
            yield return new WaitForSeconds(0.6f);
            yield return Look(pilot, "11_aberta", High(spot + front * 3.4f - crate.transform.right * 2f, 2.5f), spot + Vector3.up * 0.8f, 55f);
            Game.ui.CloseAll();
            supply.ServerReset();
            Game.world.SkipToDay();
            AutoPilot6VEIC.CastleHour(0.4f);
            DebugCheats.Give(player, SupplyDropSystem.itemId, 1);
            yield return new WaitForSeconds(0.8f);
            Wield(player);
            yield return new WaitForSeconds(2.5f);
            player.motor.Face(0f, 2f);
            yield return new WaitForSeconds(0.5f);
            pilot.Shot("12_sinalizador");
            yield return new WaitForSeconds(0.6f);
            Jump(spot, SupplyPlan.calledAge + 2f, 2, true);
            yield return new WaitForSeconds(4.5f);
            yield return Look(pilot, "13_sinal", High(spot + forward * 60f, 6f), spot + Vector3.up * 24f, 62f);
            pilot.Note("FIM fotos");
            pilot.Leave();
        }

        static IEnumerator Keep(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            SupplySpots.Choose(out Vector3 spot);
            Jump(spot, SupplyPlan.land - 0.5f, 3);
            yield return Until(() => SupplyCrate.all.Count > 0, 6f);
            SupplySpots.Choose(out Vector3 other);
            supply.ServerLaunch(other, 1, false);
            supply.ServerSetNext(SupplyDropSystem.worldDays + 1.25f);
            yield return new WaitForSeconds(12f);
            Describe(pilot);
            pilot.Leave();
        }

        static IEnumerator Return(AutoPilot pilot)
        {
            pilot.Once("timeout");
            yield return Until(() => supply != null && supply.nextDay > 0f, 20f);
            Describe(pilot);
            yield return Until(() => SupplyCrate.all.Count > 1, 60f);
            Check(pilot, SupplyCrate.all.Count == 2, "a carga que estava no ar pousou depois de reabrir o mundo");
            pilot.Leave();
        }

        static void Describe(AutoPilot pilot)
        {
            foreach (SupplyCrate crate in SupplyCrate.all) pilot.Note($"  caixote em {crate.transform.position} origem {crate.origin.Value} tranca {crate.lockLeft:0.0} s: {Contents(crate)}");
            for (int i = 0; i < supply.drops.Count; i++) pilot.Note($"  no ar para {supply.drops[i].target} origem {supply.drops[i].origin} idade {supply.clock - supply.drops[i].time:0.0} s");
            pilot.Note($"  proxima em {supply.nextDay - SupplyDropSystem.worldDays:0.000} dias");
        }

        static PlayerAgent Guest()
        {
            for (int i = 0; i < Game.players.Count; i++) if (Game.players[i] != null && !Game.players[i].IsOwner) return Game.players[i];
            return null;
        }

        static IEnumerator NetHost(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            SupplySpots.Choose(out Vector3 spot);
            Jump(spot, SupplyPlan.land - 1f, 1);
            yield return Until(() => SupplyCrate.all.Count > 0, 6f);
            SupplyCrate.all[0].unlockAt.Value = supply.clock + 60f;
            yield return Until(() => Guest() != null && Guest().isIdentified, 80f);
            PlayerAgent guest = Guest();
            if (guest == null)
            {
                pilot.Note("FALHA sem convidado");
                pilot.Leave();
                yield break;
            }
            guest.vitals.godMode = true;
            DebugCheats.Give(guest, "bandagem", 1);
            yield return Until(() => guest.inventory != null && guest.inventory.heldSlot.Value == readySlot, 90f);
            Check(pilot, guest.inventory.heldSlot.Value == readySlot, "convidado terminou de carregar");
            SupplyCrate crate = SupplyCrate.all.Count > 0 ? SupplyCrate.all[0] : null;
            Check(pilot, crate != null, "carga pousada antes da entrada continua no chão");
            guest.ServerTeleport(spot + crate.transform.forward * 2.6f + Vector3.up * 0.3f, 0f);
            crate.unlockAt.Value = supply.clock + 9f;
            yield return new WaitForSeconds(14f);
            Check(pilot, crate.opened.Value, "o convidado abriu a carga");
            yield return new WaitForSeconds(3f);
            int left = crate.EnsureGrid().items.Count;
            pilot.Note("  sobrou na carga: " + left + " pilhas");
            supply.ServerReset();
            yield return new WaitForSeconds(1f);
            Jump(spot, 36f, 2);
            yield return new WaitForSeconds(39f);
            Check(pilot, SupplyCrate.all.Count == 1, "segunda carga pousou");
            yield return new WaitForSeconds(3f);
            pilot.Note($"FIM rede host: {failures} falhas");
            yield return new WaitForSeconds(4f);
            pilot.Leave();
        }

        static IEnumerator NetGuest(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            yield return Until(() => Game.worldReady && supply != null, 60f);
            yield return Until(() => SupplyCrate.all.Count > 0, 10f);
            SupplyCrate crate = SupplyCrate.all.Count > 0 ? SupplyCrate.all[0] : null;
            Check(pilot, crate != null && crate.origin.Value == 1 && crate.isLocked, $"entrou depois e vê a carga trancada, faltam {(crate != null ? crate.lockLeft : -1f):0.0} s");
            Check(pilot, SupplyDropSystem.visible.Count == 1, "marcador no mapa do convidado");
            yield return new WaitForSeconds(1f);
            ushort bandage = Game.items.IndexOf("bandagem");
            yield return Until(() => player.inventory.model.Count(bandage) > 0, 30f);
            player.inventory.RequestBindHotbarRpc(readySlot, bandage);
            player.inventory.RequestSelectRpc(readySlot);
            if (crate == null) yield break;
            yield return Until(() => (player.transform.position - crate.transform.position).magnitude < 4f, 40f);
            crate.RequestOpenRpc();
            yield return new WaitForSeconds(1.2f);
            Check(pilot, ContainerBase.current != crate, "servidor recusou abrir trancada");
            yield return Until(() => !crate.isLocked, 20f);
            yield return new WaitForSeconds(0.5f);
            crate.RequestOpenRpc();
            yield return Until(() => ContainerBase.current == crate, 4f);
            Check(pilot, ContainerBase.current == crate && !crate.localSnapshot.isEmpty, "abriu e vê os itens");
            yield return Until(() => supply.drops.Count > 0, 30f);
            float age = supply.drops.Count > 0 ? supply.clock - supply.drops[0].time : -1f;
            Check(pilot, supply.drops.Count > 0 && age > 30f, $"vê a segunda carga chegando, idade {age:0.0} s");
            yield return Until(() => SupplyCrate.all.Count > 0, 45f);
            Check(pilot, SupplyCrate.all.Count > 0 && SupplyCrate.all[0].origin.Value == 2 && SupplyCrate.all[0].isLocked, "vê a segunda carga pousada e trancada");
            pilot.Note($"FIM rede convidado: {failures} falhas");
        }
    }
}
