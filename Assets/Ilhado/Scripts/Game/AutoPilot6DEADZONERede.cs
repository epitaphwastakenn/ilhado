using System.Collections;
using System.Reflection;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class DeadzoneVisitor : MonoBehaviour
    {
        void Start() => StartCoroutine(AutoPilot6DEADZONE.Guest());

        void LateUpdate() => GameInput.simulatedMove = Vector2.zero;
    }

    public static partial class AutoPilot6DEADZONE
    {
        static void BootGuest()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-dzRede") < 0 || System.Array.IndexOf(args, "client") < 0) return;
            var holder = new GameObject("[ZonaConvidado]");
            Object.DontDestroyOnLoad(holder);
            holder.AddComponent<DeadzoneVisitor>();
        }

        static string ZoneMark() => $"existe={Deadzone.exists} centro={Deadzone.center:F2} giro={Deadzone.yaw:F1} cenário={(Deadzone.set != null ? Deadzone.set.name : "nenhum")} solo={Game.terrain.GetHeight(Deadzone.center.x, Deadzone.center.z):F2} caixas={Game.pois.crateSpots.Count}";

        static int ZoneEnemies()
        {
            int count = 0;
            foreach (Enemy enemy in Object.FindObjectsByType<Enemy>()) if (enemy.IsSpawned && Deadzone.Contains(enemy.transform.position, 0f)) count++;
            return count;
        }

        static LootCrate ZoneCrate()
        {
            LootCrate best = null;
            foreach (LootCrate crate in Object.FindObjectsByType<LootCrate>())
            {
                if (!Deadzone.Contains(crate.transform.position, 0f)) continue;
                if (best == null || crate.transform.position.x < best.transform.position.x) best = crate;
            }
            return best;
        }

        static IEnumerator Together(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            pilot.Note("ZONA " + ZoneMark());
            PlayerAgent guest = null;
            for (float left = 150f; left > 0f && guest == null; left -= 0.5f)
            {
                foreach (PlayerAgent agent in Game.players) if (agent != player && agent.isIdentified) guest = agent;
                yield return Wait(0.5f);
            }
            Check(pilot, guest != null, "convidado entrou");
            if (guest == null)
            {
                pilot.Leave();
                yield break;
            }
            guest.vitals.godMode = true;
            guest.ServerTeleport(Feet(new Vector3(0f, 0f, 90f)), Deadzone.yaw + 180f);
            yield return Wait(4f);
            guest.ServerTeleport(Feet(new Vector3(0f, 0f, 40f)), Deadzone.yaw + 180f);
            yield return Wait(5f);
            pilot.Note($"inimigos na zona vistos pelo servidor: {ZoneEnemies()}");
            foreach (Enemy enemy in Object.FindObjectsByType<Enemy>()) if (enemy.IsSpawned && Deadzone.Contains(enemy.transform.position, 40f)) enemy.ServerVanish();
            guest.vitals.health.Value = 100f;
            guest.vitals.godMode = false;
            float health = 100f;
            float dose = 0f;
            for (float until = Time.time + 9f; Time.time < until;)
            {
                dose = Mathf.Max(dose, guest.vitals.dose01);
                health = Mathf.Min(health, guest.vitals.health.Value);
                yield return null;
            }
            Check(pilot, dose > 0.99f && health < 97f, $"convidado sem máscara: dose {dose:0.00}, vida {health:0}");
            guest.inventory.ServerAdd(new ItemStack(Game.items.IndexOf(Deadzone.maskId), 1));
            for (float until = Time.time + 8f; Time.time < until && !Deadzone.Wearing(guest);) yield return null;
            Check(pilot, Deadzone.Wearing(guest), "convidado vestiu a máscara");
            yield return Wait(9f);
            health = guest.vitals.health.Value;
            Check(pilot, guest.vitals.dose01 < 0.05f, $"com a máscara a dose do convidado cai: {guest.vitals.dose01:0.00}, vida {health:0}");
            guest.vitals.godMode = true;
            LootCrate crate = ZoneCrate();
            if (crate != null) guest.ServerTeleport(crate.transform.position + crate.transform.forward * 1.2f + Vector3.up * 0.15f, crate.transform.eulerAngles.y + 180f);
            for (float until = Time.time + 12f; Time.time < until && crate != null && !crate.opened.Value;) yield return null;
            Check(pilot, crate != null && crate.opened.Value, $"convidado abriu a caixa da zona: {(crate != null ? crate.tableId : "sem caixa")}");
            yield return Wait(4f);
            Vector3 edge = Deadzone.center + Quaternion.Euler(0f, 45f, 0f) * Vector3.forward * (Deadzone.radius + Deadzone.buildMargin - 6f);
            edge.y = Game.terrain.GetHeight(edge.x, edge.z);
            guest.ServerTeleport(edge + Vector3.up * 0.3f, 0f);
            guest.inventory.ServerAdd(new ItemStack(Game.items.IndexOf("madeira"), 100));
            int before = Game.building.structures.Count;
            for (float until = Time.time + 40f; Time.time < until && Game.players.Count > 1;) yield return null;
            Check(pilot, Game.building.structures.Count == before, "servidor não deixou o convidado construir na beira");
            Summary(pilot, "dzRede");
            pilot.Leave();
        }

        internal static IEnumerator Guest()
        {
            AutoPilot pilot = null;
            while (pilot == null || Game.localPlayer == null || !Game.worldReady || !Game.localPlayer.IsSpawned)
            {
                pilot = Object.FindAnyObjectByType<AutoPilot>();
                yield return null;
            }
            PlayerAgent player = Game.localPlayer;
            pilot.Note("ZONA " + ZoneMark());
            yield return Until(() => Deadzone.Contains(player.transform.position, -10f), 60f);
            yield return Wait(4f);
            pilot.Note($"inimigos na zona vistos pelo convidado: {ZoneEnemies()}");
            yield return Until(() => player.vitals.dose01 > 0.99f, 14f);
            Check(pilot, player.vitals.dose01 > 0.99f, $"convidado vê a própria dose: {player.vitals.dose01:0.00}");
            ushort mask = Game.items.IndexOf(Deadzone.maskId);
            ItemLocation where = ItemLocation.none;
            yield return Until(() => player.inventory.model.TryFind(mask, out where, out _), 14f);
            player.inventory.RequestUseRpc(where);
            yield return Until(() => Deadzone.Wearing(player), 4f);
            Check(pilot, Deadzone.Wearing(player), "convidado se vê de máscara");
            yield return Wait(8f);
            Check(pilot, player.vitals.dose01 < 0.1f, $"dose cai na tela do convidado: {player.vitals.dose01:0.00}");
            LootCrate crate = ZoneCrate();
            yield return Until(() => crate != null && Vector3.Distance(crate.transform.position, player.transform.position) < 3f, 14f);
            yield return Wait(1f);
            if (crate != null) crate.Interact(player);
            yield return Until(() => crate != null && crate.isOpenLocally, 4f);
            Check(pilot, crate != null && crate.isOpenLocally && !crate.isEmpty, $"caixa aberta na tela do convidado: {(crate != null ? crate.displayTitle : "nenhuma")}");
            Game.ui.CloseAll();
            yield return Until(() => !Deadzone.Contains(player.transform.position, 0f), 14f);
            yield return Wait(1.5f);
            BuildPiece piece = Game.data.buildCatalog.Find("fundacao_madeira");
            Vector3 spot = player.transform.position + Vector3.right * 2.5f;
            spot.y = Game.terrain.GetHeight(spot.x, spot.z);
            bool allowed = Game.building.ValidatePlacement(piece, spot, Quaternion.identity, player, false, out string reason);
            typeof(BuildTool).GetMethod("PlaceRpc", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(player.buildTool, new object[] { Game.building.catalog.IndexOf("fundacao_madeira"), spot, Quaternion.identity, default(RpcParams) });
            yield return Wait(1.5f);
            Check(pilot, !allowed && reason.Contains("Zona Morta"), $"prévia recusada para o convidado: {reason}");
            Summary(pilot, "dzRede convidado");
            pilot.Leave();
        }

        static IEnumerator Until(System.Func<bool> done, float limit)
        {
            for (float until = Time.time + limit; Time.time < until && !done();) yield return null;
        }
    }
}
