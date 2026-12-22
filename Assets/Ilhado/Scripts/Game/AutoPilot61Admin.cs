using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot61Admin
    {
        static bool started;
        static int passed;
        static int failed;
        static Vector2 pushing;
        static readonly List<string> chat = new List<string>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Register()
        {
            started = false;
            passed = 0;
            failed = 0;
            chat.Clear();
            pushing = Vector2.zero;
            AutoPilot.RegisterMode("adminTeste", Run);
            AutoPilot.ShareMode("adminTeste");
            AutoPilot.RegisterMode("adminVolta", Return);
        }

        static void Run(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (pushing != Vector2.zero) GameInput.simulatedMove = pushing;
            if (started || t < 4f) return;
            started = true;
            GameEvents.chatReceived += entry => chat.Add(entry.text.ToString());
            pilot.StartCoroutine(Game.isHost ? Host(pilot, player) : Guest(pilot, player));
        }

        static void Return(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (started || t < 2f) return;
            started = true;
            GameEvents.chatReceived += entry => chat.Add(entry.text.ToString());
            pilot.StartCoroutine(WaitReturn(pilot, player));
        }

        static PlayerAgent Visitor(PlayerAgent host) => Game.players.FirstOrDefault(one => one != null && one != host && one.IsSpawned && !string.IsNullOrEmpty(one.displayName) && !one.displayName.StartsWith("Jogador "));

        static IEnumerator WaitReturn(AutoPilot pilot, PlayerAgent player)
        {
            while (Visitor(player) == null) yield return new WaitForSecondsRealtime(0.5f);
            yield return new WaitForSecondsRealtime(3f);
            PlayerAgent guest = Visitor(player);
            string name = guest.displayName;
            ulong first = guest.OwnerClientId;
            AdminSystem.Ask(AdminAction.Grant, string.Empty, 1, first);
            yield return new WaitForSecondsRealtime(1f);
            Check(pilot, AdminSystem.IsAdmin(guest), "recebeu o painel");
            while (Visitor(player) != null) yield return new WaitForSecondsRealtime(0.5f);
            yield return new WaitForSecondsRealtime(4f);
            Game.save.SaveSilently();
            var save = (WorldSave)typeof(SaveSystem).GetField("lastWritten", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(Game.save);
            Check(pilot, save.players.Any(record => record.name == name && record.admin), "saiu e o save lembra que é admin");
            Check(pilot, AdminSystem.instance.entries.Count == 0, "marca da sessão anterior foi limpa");
            while (Visitor(player) == null) yield return new WaitForSecondsRealtime(0.5f);
            yield return new WaitForSecondsRealtime(3f);
            guest = Visitor(player);
            Check(pilot, guest.OwnerClientId != first && guest.displayName == name && AdminSystem.IsAdmin(guest) && Said("continua sendo admin"), "voltou e continua admin");
            Finish(pilot);
        }

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static bool Said(string part) => chat.Any(line => line.StartsWith("[Admin]") && line.Contains(part));

        static int CountOf(PlayerAgent player, string id) => player.inventory.model.Count(Game.items.IndexOf(Game.items.Find(id)));

        static IEnumerator Host(AutoPilot pilot, PlayerAgent player)
        {
            ulong self = player.OwnerClientId;
            Check(pilot, AdminSystem.localAdmin, "anfitrião é admin");
            Game.ui.ToggleAdmin();
            yield return new WaitForSecondsRealtime(1f);
            Check(pilot, Game.ui.admin.isOpen, "painel abre");
            foreach (AdminPage page in Enum.GetValues(typeof(AdminPage)))
            {
                Game.ui.admin.ShowPage(page);
                yield return new WaitForSecondsRealtime(0.8f);
                pilot.Shot("painel_" + page);
                yield return new WaitForSecondsRealtime(0.4f);
            }
            Game.ui.admin.Close();
            AdminSystem.Ask(AdminAction.God, string.Empty, 1, self);
            yield return new WaitForSecondsRealtime(0.4f);
            Check(pilot, player.vitals.godMode && Said("modo deus de si mesmo"), "modo deus liga e aparece no chat");
            AdminSystem.Ask(AdminAction.Item, "fuzil_ak", 1, self);
            yield return new WaitForSecondsRealtime(0.4f);
            Check(pilot, CountOf(player, "fuzil_ak") >= 1 && CountOf(player, "municao_762") >= 60 && Said("com munição"), "arma vem com munição");
            AdminSystem.Ask(AdminAction.InfiniteAmmo);
            yield return new WaitForSecondsRealtime(0.4f);
            Check(pilot, AdminSystem.endlessAmmo && Said("munição infinita"), "munição infinita liga");
            yield return Shoot(pilot, player);
            int enemies = Game.enemies.aliveCount;
            AdminSystem.Ask(AdminAction.Enemy, "gosma", 3);
            yield return new WaitForSecondsRealtime(0.6f);
            Check(pilot, Game.enemies.aliveCount >= enemies + 3 && Said("criou 3x"), "cria 3 criaturas");
            AdminSystem.Ask(AdminAction.Giant, "gosma", 1);
            yield return new WaitForSecondsRealtime(0.6f);
            Check(pilot, Said("gigante"), "cria gigante");
            foreach (Vehicle prefab in VehicleSystem.instance.prefabs)
            {
                int before = Vehicle.all.Count;
                AdminSystem.Ask(AdminAction.Vehicle, prefab.kind);
                yield return new WaitForSecondsRealtime(1f);
                Check(pilot, Vehicle.all.Count == before + 1, "cria veículo " + prefab.kind);
                pilot.Shot("veiculo_" + prefab.kind);
                yield return new WaitForSecondsRealtime(0.4f);
            }
            Vehicle near = Vehicle.all.OrderBy(one => (one.transform.position - player.transform.position).sqrMagnitude).First();
            near.health.Value = near.maxHealth * 0.5f;
            AdminSystem.Ask(AdminAction.Repair);
            yield return new WaitForSecondsRealtime(0.4f);
            Check(pilot, near.health01 > 0.99f, "conserta o veículo");
            string bossId = Game.data.bossPrefabs[0].GetComponent<BossBase>().bossId;
            string otherId = Game.data.bossPrefabs[4].GetComponent<BossBase>().bossId;
            AdminSystem.Ask(AdminAction.Boss, bossId);
            yield return new WaitForSecondsRealtime(1f);
            AdminSystem.Ask(AdminAction.Boss, otherId);
            yield return new WaitForSecondsRealtime(1.5f);
            Check(pilot, BossBase.all.Count(boss => boss.isAlive) == 2, "dois chefes ao mesmo tempo: " + string.Join(", ", BossBase.all.Select(boss => boss.displayName)));
            pilot.Shot("chefes");
            yield return new WaitForSecondsRealtime(0.5f);
            AdminSystem.Ask(AdminAction.ClearBosses);
            yield return new WaitForSecondsRealtime(0.6f);
            Check(pilot, BossBase.all.Count == 0, "remove os chefes");
            AdminSystem.Ask(AdminAction.ClearEnemies);
            yield return new WaitForSecondsRealtime(0.4f);
            Check(pilot, Said("eliminou"), "elimina criaturas");
            AdminSystem.Ask(AdminAction.Weather, "chuva");
            yield return new WaitForSecondsRealtime(0.4f);
            Check(pilot, WeatherSystem.instance.now.Value.kind == WeatherKind.Rain, "muda o clima");
            AdminSystem.Ask(AdminAction.Night);
            yield return new WaitForSecondsRealtime(0.5f);
            Check(pilot, Game.world.isNight, "vira noite");
            AdminSystem.Ask(AdminAction.Day);
            yield return new WaitForSecondsRealtime(0.5f);
            AdminSystem.Ask(AdminAction.Weather, "limpo");
            Check(pilot, !Game.world.isNight, "vira dia");
            yield return Fly(pilot, player, self);
            foreach (int index in new[] { 0, Game.pois.pois.Count / 2, Game.pois.pois.Count - 1 })
            {
                AdminSystem.Ask(AdminAction.Place, string.Empty, index);
                yield return new WaitForSecondsRealtime(1.5f);
                PoiInfo place = Game.pois.pois[index];
                Check(pilot, Vector3.Distance(player.transform.position, place.position) < place.radius * 1.2f + 12f, "vai para " + place.name);
                pilot.Shot("lugar_" + index);
                yield return new WaitForSecondsRealtime(0.4f);
            }
            float limit = Time.realtimeSinceStartup + 30f;
            PlayerAgent guest = null;
            while (guest == null && Time.realtimeSinceStartup < limit)
            {
                guest = Game.players.FirstOrDefault(one => one != null && one.OwnerClientId != self && !string.IsNullOrEmpty(one.displayName));
                yield return new WaitForSecondsRealtime(1f);
            }
            if (guest == null)
            {
                pilot.Note("sem convidado nesta rodada");
                Finish(pilot);
                yield break;
            }
            yield return new WaitForSecondsRealtime(12f);
            Check(pilot, CountOf(guest, "minigun") == 0 && !AdminSystem.IsAdmin(guest), "convidado sem acesso não consegue nada");
            AdminSystem.Ask(AdminAction.Grant, string.Empty, 1, guest.OwnerClientId);
            yield return new WaitForSecondsRealtime(1f);
            Check(pilot, AdminSystem.IsAdmin(guest) && Said("deu o painel de admin"), "dá o painel ao convidado");
            Game.ui.ToggleAdmin();
            Game.ui.admin.ShowPage(AdminPage.Players);
            yield return new WaitForSecondsRealtime(0.8f);
            pilot.Shot("painel_jogadores_convidado");
            yield return new WaitForSecondsRealtime(0.5f);
            Game.ui.admin.Close();
            AdminSystem.Ask(AdminAction.Bring, string.Empty, 1, guest.OwnerClientId);
            yield return new WaitForSecondsRealtime(2f);
            Check(pilot, Vector3.Distance(guest.transform.position, player.transform.position) < 5f, "traz o convidado");
            yield return new WaitForSecondsRealtime(20f);
            Check(pilot, CountOf(guest, "minigun") == 1 && Said("Minigun"), "convidado admin pega arma e o chat mostra");
            Game.save.SaveSilently();
            var save = (WorldSave)typeof(SaveSystem).GetField("lastWritten", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(Game.save);
            Check(pilot, save.players.Any(record => record.name == guest.displayName && record.admin), "o save guarda quem é admin");
            Check(pilot, save.vehicles.Count(vehicle => vehicle.spot != null && vehicle.spot.StartsWith("admin-")) >= VehicleSystem.instance.prefabs.Length - 1, "o save guarda os veículos criados");
            AdminSystem.Ask(AdminAction.Grant, string.Empty, 1, guest.OwnerClientId);
            yield return new WaitForSecondsRealtime(1f);
            Check(pilot, !AdminSystem.IsAdmin(guest), "tira o painel");
            Finish(pilot);
        }

        static IEnumerator Shoot(AutoPilot pilot, PlayerAgent player)
        {
            int slot = Enumerable.Range(1, 9).FirstOrDefault(index => player.inventory.model.TryResolveSlot(index, ItemLocation.none, out _, out ItemStack stack) && Game.items.Get(stack.item)?.weapon != null && Game.items.Get(stack.item).weapon.isGun);
            if (player.inventory.heldSlot.Value != slot) player.inventory.RequestSelectRpc((byte)slot);
            yield return new WaitForSecondsRealtime(1.5f);
            int before = player.weapon.ammoInMagazine;
            float end = Time.realtimeSinceStartup + 2f;
            GameInput.simulatedFire = true;
            while (Time.realtimeSinceStartup < end) yield return null;
            GameInput.simulatedFire = false;
            yield return new WaitForSecondsRealtime(0.5f);
            Check(pilot, before > 0 && player.weapon.ammoInMagazine == before && player.inventory.heldStack.data == before, $"atira 2 s sem gastar: {before} -> {player.weapon.ammoInMagazine}, servidor {player.inventory.heldStack.data}");
            pilot.Shot("municao");
        }

        static IEnumerator Fly(AutoPilot pilot, PlayerAgent player, ulong self)
        {
            AdminSystem.Ask(AdminAction.Fly, string.Empty, 1, self);
            yield return new WaitForSecondsRealtime(0.5f);
            float ground = player.transform.position.y;
            GameInput.simulatedRise = true;
            yield return new WaitForSecondsRealtime(2f);
            GameInput.simulatedRise = false;
            pushing = Vector2.up;
            Vector3 from = player.transform.position;
            yield return new WaitForSecondsRealtime(1.5f);
            pushing = Vector2.zero;
            pilot.Shot("voando");
            Check(pilot, player.motor.isFlying && player.transform.position.y > ground + 10f && Vector3.Distance(from, player.transform.position) > 8f, $"voa: subiu {player.transform.position.y - ground:0.0} m, andou {Vector3.Distance(from, player.transform.position):0.0} m");
            AdminSystem.Ask(AdminAction.Fly, string.Empty, 1, self);
            yield return new WaitForSecondsRealtime(6f);
            Check(pilot, !player.motor.isFlying && player.isAlive && player.motor.isGrounded, "para de voar e pousa vivo");
        }

        static IEnumerator Guest(AutoPilot pilot, PlayerAgent player)
        {
            AdminSystem.Ask(AdminAction.Item, "minigun", 1, player.OwnerClientId);
            AdminSystem.Ask(AdminAction.Grant, string.Empty, 1, player.OwnerClientId);
            Game.ui.ToggleAdmin();
            yield return new WaitForSecondsRealtime(2f);
            Check(pilot, !AdminSystem.localAdmin && !Game.ui.admin.isOpen && CountOf(player, "minigun") == 0, "sem acesso: painel não abre e pedido é negado");
            float limit = Time.realtimeSinceStartup + 200f;
            while (!AdminSystem.localAdmin && Time.realtimeSinceStartup < limit) yield return new WaitForSecondsRealtime(0.5f);
            Check(pilot, AdminSystem.localAdmin && Said("deu o painel de admin"), "recebe o painel e lê no chat");
            yield return new WaitForSecondsRealtime(4f);
            Game.ui.ToggleAdmin();
            yield return new WaitForSecondsRealtime(0.8f);
            Check(pilot, Game.ui.admin.isOpen, "painel abre para o convidado");
            pilot.Shot("painel_no_convidado");
            Game.ui.admin.Close();
            Check(pilot, AdminSystem.endlessAmmo, "convidado vê a munição infinita ligada");
            AdminSystem.Ask(AdminAction.Item, "minigun", 1, player.OwnerClientId);
            yield return new WaitForSecondsRealtime(1f);
            Check(pilot, CountOf(player, "minigun") == 1, "convidado pega a minigun");
            yield return Shoot(pilot, player);
            pilot.Note($"TOTAL OK={passed} FALHAS={failed}");
        }

        static void Finish(AutoPilot pilot)
        {
            foreach (string line in chat.Where(line => line.StartsWith("[Admin]"))) pilot.Note("chat: " + line);
            pilot.Note($"TOTAL OK={passed} FALHAS={failed}");
            pilot.Leave();
        }
    }
}
