using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5F
    {
        static string Tally(MoleShow show) => $"{show.wreckage.brokenCount} enfeites, soma {show.wreckage.pieces.Select(piece => Mathf.RoundToInt(piece.bounds.center.x * 10f) + Mathf.RoundToInt(piece.bounds.center.z * 10f)).Sum()}";

        static IEnumerator MoleReviewNet()
        {
            if (Game.isServer) yield return ReviewHost();
            else yield return ReviewGuest();
        }

        static IEnumerator ReviewHost()
        {
            SetClock(false, 0.4f);
            List<DrillCase> cases = DrillCases();
            yield return Descend(cases[0].cave.mouths[0].position);
            MoleData old = drill.ServerLaunch(player.OwnerClientId, cases[0].cave, cases[0].floor, cases[0].route);
            Skip(old.seed, 60f);
            yield return new WaitForSeconds(1f);
            pilot.Note("anfitrião, a que já explodiu: " + Tally(ShowOfSeed(old.seed)));
            float begin = Time.time;
            while (Guest() == null && Time.time - begin < 200f) yield return null;
            PlayerAgent guest = Guest();
            Check(guest != null, "visitante entrou");
            if (guest == null) yield break;
            guest.vitals.godMode = true;
            while (guest != null && !guest.flashlight.Value && Time.time - begin < 260f) yield return null;
            string name = guest.displayName;
            MoleData live = drill.ServerLaunch(player.OwnerClientId, cases[1].cave, cases[1].floor, cases[1].route);
            while (drill.clock - live.time < MolePlan.BlastAt(drill.PathOf(live).run) + 3f) yield return null;
            pilot.Note("anfitrião, ao vivo: " + Tally(ShowOfSeed(live.seed)));
            StructurePiece wall = Game.building.ServerSpawnFor(PieceOf(PieceKind.Wall, BuildTier.Metal), cases[2].floor, Quaternion.identity, player);
            DebugCheats.Give(guest, MoleSystem.itemId, 1);
            int calls = drill.moles.Count;
            begin = Time.time;
            while (drill.moles.Count == calls && Time.time - begin < 90f) yield return null;
            Check(drill.moles.Count > calls, "visitante chamou a dele");
            if (drill.moles.Count == calls) yield break;
            MoleData last = drill.moles[drill.moles.Count - 1];
            begin = Time.time;
            while (Game.FindPlayer(last.caller) != null && Time.time - begin < 40f) yield return null;
            Check(Game.FindPlayer(last.caller) == null, $"visitante saiu aos {drill.clock - last.time:0.0} s da chamada");
            string saved = Captured();
            Check(saved.Contains(name) && saved.Contains("refunds"), "salvar no meio guarda o marcador de quem saiu");
            Check(drill.moles.Count == calls + 1, "a máquina continua sem o dono");
            while (drill.clock - last.time < MolePlan.BlastAt(drill.PathOf(last).run) + 2f) yield return null;
            Check(wall == null || !wall.isAlive, "com PvP a explosão vale mesmo com quem chamou fora do jogo");
            Check(!Captured().Contains(name), "depois da explosão não há devolução");
            yield return new WaitForSeconds(2f);
        }

        static IEnumerator ReviewGuest()
        {
            yield return new WaitForSeconds(3f);
            MoleShow old = drill.visible.FirstOrDefault();
            Check(old != null && old.phase.state == MoleState.Gone && old.wreckage.pieces.All(Gone), "quem chega depois: " + (old != null ? Tally(old) : "nada"));
            List<DrillCase> cases = DrillCases();
            DrillCase target = cases.FirstOrDefault(item => item.cave != cases[0].cave);
            Vector3 focus = target.floor + Vector3.up;
            Vector3 eye = CaveEye(new MoleSite { cave = target.cave }, focus, Vector3.forward, 13f);
            if (old != null)
            {
                CaveProp lost = old.wreckage.pieces.OrderByDescending(piece => piece.bounds.size.magnitude).First();
                Vector3 spot = CaveEye(new MoleSite { cave = cases[0].cave }, lost.bounds.center, old.route.direction, 9f);
                yield return Descend(spot - Vector3.up * 1.6f);
                yield return new WaitForSeconds(1f);
                Snap("tarde_a", spot, lost.bounds.center, 74f);
            }
            yield return Descend(eye - Vector3.up * 1.6f);
            yield return Face(focus);
            player.flashlight.Value = true;
            int before = old != null ? old.mole.seed : 0;
            float start = Time.time;
            MoleShow show = null;
            while (show == null && Time.time - start < 60f)
            {
                show = NewestShow(before);
                yield return null;
            }
            Check(show != null, "visitante vê a nova começar");
            if (show == null) yield break;
            float end = MolePlan.BlastAt(show.route.run);
            foreach (float stamp in new[] { 19f, 20.4f, 21.6f, 22.6f, 23.8f, 25f, end - 1f, end + 0.2f, end + 2.6f })
            {
                while (drill.clock - show.mole.time < stamp) yield return null;
                yield return new WaitForEndOfFrame();
                Snap("convidado_" + Mathf.RoundToInt(stamp * 10f).ToString("000"), eye, focus, 74f);
                pilot.Shot("tela_" + Mathf.RoundToInt(stamp * 10f).ToString("000"));
            }
            Check(show.wreckage.pieces.All(Gone), "visitante, ao vivo: " + Tally(show));
            yield return HoldMarker(cases[2]);
            int known = show.mole.seed;
            drill.RequestDrill(cases[2].floor, player.transform.position);
            start = Time.time;
            show = null;
            while (show == null && Time.time - start < 8f)
            {
                show = NewestShow(known);
                yield return null;
            }
            Check(show != null && show.mole.caller == player.OwnerClientId, "chamada do visitante aceita");
            yield return new WaitForSeconds(6f);
        }

        static IEnumerator HoldMarker(DrillCase target)
        {
            ushort item = Game.items.IndexOf(MoleSystem.itemId);
            float start = Time.time;
            while (Time.time - start < 60f && !MoleAim.Holds(player.weapon.heldItem))
            {
                if (player.inventory.model.Count(item) > 0 && pilot.Once("toupeira" + Mathf.FloorToInt((Time.time - start) / 2f)))
                {
                    player.inventory.RequestBindHotbarRpc(4, item);
                    player.inventory.RequestSelectRpc(4);
                }
                yield return null;
            }
            Vector3 aim = target.floor;
            Vector3 place = CaveEye(new MoleSite { cave = target.cave }, aim + Vector3.up * 0.4f, Vector3.forward, 12f);
            yield return Descend(place - Vector3.up * 1.6f);
            yield return new WaitForSeconds(1f);
        }

        static IEnumerator MoleReviewLast()
        {
            if (!Game.isServer)
            {
                yield return new WaitForSeconds(3f);
                List<DrillCase> known = DrillCases();
                yield return HoldMarker(known[2]);
                drill.RequestDrill(known[2].floor, player.transform.position);
                yield return new WaitForSeconds(6f);
                yield break;
            }
            SetClock(false, 0.4f);
            List<DrillCase> cases = DrillCases();
            float begin = Time.time;
            while ((Guest() == null || !Guest().isIdentified) && Time.time - begin < 120f) yield return null;
            PlayerAgent guest = Guest();
            Check(guest != null, "visitante entrou");
            if (guest != null)
            {
                guest.vitals.godMode = true;
                string name = guest.displayName;
                ulong client = guest.OwnerClientId;
                yield return new WaitForSeconds(2f);
                DebugCheats.Give(guest, MoleSystem.itemId, 1);
                begin = Time.time;
                while (Game.FindPlayer(client) != null && Time.time - begin < 90f) yield return null;
                yield return new WaitForSeconds(0.5f);
                string saved = Captured();
                Check(drill.moles.Count == 1 && Game.FindPlayer(client) == null && saved.Contains("\"refunds\":[\"" + name + "\"]"), $"{name} chamou e saiu, o salvamento guarda o marcador: {saved}");
                if (drill.moles.Count == 1) Skip(drill.moles[0].seed, 60f);
                yield return new WaitForSeconds(1f);
                Check(!Captured().Contains(name), "depois da explosão não há devolução");
                if (drill.moles.Count == 1) Skip(drill.moles[0].seed, 2000f);
                yield return new WaitForSeconds(3f);
            }
            yield return MoleReviewPhotos();
        }
    }
}
