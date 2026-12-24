using System.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot71Pedidos
    {
        static void RunEnds(AutoPilot owner, PlayerAgent player, float t)
        {
            AutoPilot7APARECE.Push();
            if (Game.isHost)
            {
                foreach (PlayerAgent one in Game.players) if (one != null && one.vitals != null) one.vitals.godMode = true;
            }
            if (!started && t >= 3f) Begin(owner, Game.isHost ? Giver() : Taker());
        }

        static IEnumerator Taker()
        {
            pilot.StartCoroutine(AutoPilot7APARECE.Wander(pilot, Game.localPlayer));
            Mark("convidadoAnda");
            yield return Await("prazoCurto", 600f);
            VultoDirector.orderLimit = 12f;
            Mark("prazoPronto");
            yield return Await("fim", 200f);
            Check(WordsIn("pedido") == 0, "nada no chat nem nos avisos do convidado");
            pilot.Note("ultima figura: " + VultoMemory.lastKind + ", vezes " + VultoMemory.sightings);
            Total();
            Quit();
        }

        static IEnumerator ShowTab(string shot)
        {
            if (!panel.isOpen) Game.ui.ToggleAdmin();
            yield return new WaitForSecondsRealtime(0.4f);
            panel.ShowPage(AdminPage.Vulto);
            yield return new WaitForSecondsRealtime(0.6f);
            pilot.Shot(shot);
            yield return null;
        }

        static IEnumerator Giver()
        {
            ulong self = Game.localPlayer.OwnerClientId;
            MakePair("boa");
            yield return new WaitForSecondsRealtime(4f);
            Game.ui.ToggleAdmin();
            yield return new WaitForSecondsRealtime(0.5f);
            yield return Type(Word());
            yield return null;
            Check(VultoKey.unlocked, "a palavra mostra a página");
            yield return ShowTab("a_antes");
            VultoOrders.Ask(VultoAction.Force, VultoKind.Any, self);
            yield return Until(() => StateOf(self) == VultoState.Waiting, 6f);
            Check(StateOf(self) == VultoState.Waiting, "pedido para si: esperando");
            pilot.Shot("b_esperando");
            panel.Close();
            pilot.StartCoroutine(AutoPilot7APARECE.Wander(pilot, Game.localPlayer));
            float from = Time.realtimeSinceStartup;
            yield return Until(() => StateOf(self) != VultoState.Waiting, 240f);
            Check(StateOf(self) == VultoState.Happened, $"anfitrião: {StateOf(self)} em {Time.realtimeSinceStartup - from:0} s, tipo {VultoMemory.lastKind}");
            yield return ShowTab("c_aconteceu");
            yield return Await("convidadoAnda", 120f);
            ulong guest = Find("Visitante");
            Check(guest != ulong.MaxValue, "convidado no mundo");
            VultoOrders.Ask(VultoAction.Force, VultoKind.Any, guest);
            yield return Until(() => StateOf(guest) == VultoState.Waiting, 6f);
            Check(StateOf(guest) == VultoState.Waiting, "pedido para o convidado: esperando");
            yield return ShowTab("d_convidado_esperando");
            from = Time.realtimeSinceStartup;
            yield return Until(() => StateOf(guest) != VultoState.Waiting, 240f);
            Check(StateOf(guest) == VultoState.Happened, $"convidado: {StateOf(guest)} em {Time.realtimeSinceStartup - from:0} s");
            yield return ShowTab("e_convidado_aconteceu");
            Mark("prazoCurto");
            yield return Await("prazoPronto", 30f);
            VultoOrders.Ask(VultoAction.Force, VultoKind.Lightning, guest);
            yield return Until(() => StateOf(guest) == VultoState.Waiting, 6f);
            yield return Until(() => StateOf(guest) != VultoState.Waiting, 60f);
            Check(StateOf(guest) == VultoState.GaveUp, $"sem tempestade, raio desiste: {StateOf(guest)}");
            yield return ShowTab("f_desistiu");
            Check(WordsIn("pedido") == 0, "nada no chat nem nos avisos do anfitrião");
            Total();
            Mark("fim");
            yield return new WaitForSecondsRealtime(4f);
            Quit();
        }
    }
}
