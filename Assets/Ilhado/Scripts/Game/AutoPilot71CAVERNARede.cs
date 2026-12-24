using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5F
    {
        static MoleShow NewestShow(int not)
        {
            if (drill == null) return null;
            for (int i = drill.visible.Count - 1; i >= 0; i--)
            {
                if (drill.visible[i].mole.seed != not && drill.clock - drill.visible[i].mole.time < MolePlan.warning) return drill.visible[i];
            }
            return null;
        }

        static IEnumerator MoleNet()
        {
            Check(drill != null, "sistema pronto");
            if (drill == null) yield break;
            if (Game.isServer) yield return MoleHost();
            else yield return MoleGuest();
        }

        static IEnumerator MoleHost()
        {
            SetClock(false, 0.4f);
            MoleSite first = SiteOf(0, false);
            MoleSite second = SiteOf(1, false);
            MoleSite third = SiteOf(2, false);
            yield return Descend(first.gate);
            if (!MoleScout.Find(first.cave, first.center, first.gate, out MoleRoute route)) yield break;
            drill.ServerLaunch(player.OwnerClientId, first.cave, first.center, route);
            List<StructurePiece> pieces = Hideout(second, BuildTier.Metal, 3500f, true);
            float begin = Time.time;
            while (Guest() == null && Time.time - begin < 200f) yield return null;
            PlayerAgent guest = Guest();
            Check(guest != null, "visitante entrou");
            if (guest == null) yield break;
            guest.vitals.godMode = true;
            while (guest != null && !guest.flashlight.Value && Time.time - begin < 260f) yield return null;
            yield return Descend(second.gate);
            if (!MoleScout.Find(second.cave, second.center, second.gate, out route)) yield break;
            MoleData mole = drill.ServerLaunch(player.OwnerClientId, second.cave, second.center, route);
            MolePath path = drill.PathOf(mole);
            pilot.Note($"anfitrião: rombo {mole.breach:0.00}, percurso {path.run:0.000}, fim {path.end:0.00}");
            while (drill.clock - mole.time < MolePlan.BlastAt(path.run) + 2f) yield return null;
            int alive = 0;
            foreach (StructurePiece piece in pieces) alive += piece != null && piece.isAlive ? 1 : 0;
            Check(alive <= pieces.Count / 6, $"base cai com visitante na sala: {alive} de {pieces.Count} de pé");
            DebugCheats.Give(guest, MoleSystem.itemId, 1);
            begin = Time.time;
            int calls = drill.moles.Count;
            while (drill.moles.Count == calls && Time.time - begin < 90f) yield return null;
            Check(drill.moles.Count > calls && drill.moles[drill.moles.Count - 1].caller == guest.OwnerClientId, "visitante chamou a dele");
            yield return new WaitForSeconds(4f);
            string saved = Captured();
            pilot.Note("salvo no meio: " + saved);
            Check(saved.Contains(guest.displayName) && saved.Contains("target"), "no salvamento: devolução para quem chamou e entulho das que já explodiram");
            Repaid(guest, saved);
            yield return new WaitForSeconds(4f);
            Check(guest.inventory.ServerCount(Game.items.IndexOf(MoleSystem.itemId)) == 1, "ao reabrir o mundo o marcador volta para o dono");
            Check(drill.moles.Count == calls, $"entulho das que explodiram volta com o mundo: {drill.moles.Count} marcas");
            yield return new WaitForSeconds(20f);
        }

        static string Captured()
        {
            var save = new WorldSave();
            typeof(MoleSystem).GetMethod("OnCapturing", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(drill, new object[] { save });
            return save.moleState ?? string.Empty;
        }

        static void Repaid(PlayerAgent guest, string saved)
        {
            for (int i = drill.moles.Count - 1; i >= 0; i--) drill.moles.RemoveAt(i);
            drill.ServerRestore(saved);
        }

        static IEnumerator MoleGuest()
        {
            yield return new WaitForSeconds(2f);
            Check(drill.moles.Count > 0, "quem chega depois recebe a Toupeira que já explodiu");
            if (drill.moles.Count > 0)
            {
                MoleData old = drill.moles[0];
                float age = drill.clock - old.time;
                MoleShow past = drill.visible.Count > 0 ? drill.visible[0] : null;
                Check(past != null && past.phase.state == MoleState.Gone && past.rig == null, $"aos {age:0} s só sobra entulho");
                MoleSite first = SiteOf(0, false);
                Vector3 eye = CaveEye(first, first.center + Vector3.up * 0.4f, (first.gate - first.center).normalized, 13f);
                yield return Descend(eye - Vector3.up * 1.6f);
                yield return new WaitForSeconds(1.5f);
                Snap("visitante_entulho", eye, first.center + Vector3.up * 0.6f, 72f);
                if (past != null) Snap("visitante_rombo", eye, past.route.start, 60f);
            }
            MoleSite second = SiteOf(1, false);
            Vector3 stand = CaveEye(second, second.center + Vector3.up * 0.4f, (second.gate - second.center).normalized, 15f);
            yield return Descend(stand - Vector3.up * 1.6f);
            int before = drill.moles.Count > 0 ? drill.moles[drill.moles.Count - 1].seed : 0;
            player.flashlight.Value = true;
            float start = Time.time;
            MoleShow show = null;
            while (show == null && Time.time - start < 60f)
            {
                show = NewestShow(before);
                yield return null;
            }
            Check(show != null, "visitante vê a Toupeira do anfitrião começar");
            if (show == null) yield break;
            pilot.Note($"visitante: rombo {show.mole.breach:0.00}, percurso {show.route.run:0.000}, fim {show.route.end:0.00}");
            float end = MolePlan.BlastAt(show.route.run);
            float farthest = 0f;
            bool rigged = false;
            bool opened = false;
            var stamps = new Queue<float>(new[] { 12f, 19f, 20.3f, 21.2f, 23f, end - 2f, end + 0.15f, end + 0.6f, end + 4f });
            while (drill.clock - show.mole.time < end + 5f)
            {
                float age = drill.clock - show.mole.time;
                if (show.rig != null && age > MolePlan.warning && age < end)
                {
                    rigged = true;
                    farthest = Mathf.Max(farthest, Vector3.Distance(show.rig.segments[0].root.position, show.route.At(show.phase.tip - 1.6f * show.mole.scale)));
                }
                opened |= show.breach != null && age > MolePlan.warning + 0.5f;
                if (stamps.Count > 0 && age >= stamps.Peek())
                {
                    float stamp = stamps.Dequeue();
                    Vector3 head = show.route.At(Mathf.Max(0f, show.phase.tip));
                    yield return new WaitForEndOfFrame();
                    Snap("visitante_" + Mathf.RoundToInt(stamp * 10f).ToString("000"), stand, Vector3.Lerp(head, second.center, 0.4f), 72f);
                }
                yield return null;
            }
            Check(rigged && farthest < 0.6f, $"máquina no lugar certo no visitante: {farthest:0.00} m de folga");
            Check(opened, "rombo aberto no visitante");
            Check(show.rig == null && show.phase.state == MoleState.Gone, "depois da explosão a máquina some e fica o entulho");
            ushort item = Game.items.IndexOf(MoleSystem.itemId);
            start = Time.time;
            while (Time.time - start < 60f && !MoleAim.Holds(player.weapon.heldItem))
            {
                if (player.inventory.model.Count(item) > 0 && pilot.Once("toupeira" + Mathf.FloorToInt((Time.time - start) / 2f)))
                {
                    player.inventory.RequestBindHotbarRpc(4, item);
                    player.inventory.RequestSelectRpc(4);
                }
                yield return null;
            }
            Check(MoleAim.Holds(player.weapon.heldItem), "visitante segura o marcador");
            MoleSite third = SiteOf(2, false);
            Vector3 spot = CaveEye(third, third.center + Vector3.up * 0.4f, (third.gate - third.center).normalized, 13f);
            yield return Descend(spot - Vector3.up * 1.6f);
            yield return Face(third.center + Vector3.up * 0.1f);
            yield return new WaitForSeconds(0.8f);
            Check(MoleAim.isValid, "mira do visitante vale: " + MoleAim.prompt);
            int known = show.mole.seed;
            GameInput.simulatedFireFrame = Time.frameCount;
            start = Time.time;
            show = null;
            while (show == null && Time.time - start < 8f)
            {
                show = NewestShow(known);
                yield return null;
            }
            Check(show != null && show.mole.caller == player.OwnerClientId, "chamada do visitante aceita pelo servidor");
            yield return new WaitForSeconds(20f);
        }
    }
}
