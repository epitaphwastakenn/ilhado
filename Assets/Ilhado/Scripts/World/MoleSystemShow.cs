using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class MoleSystem
    {
        readonly List<MoleShow> shows = new List<MoleShow>();
        readonly List<StructurePiece> nearby = new List<StructurePiece>();
        float nextRattle;
        float nextTone;

        public IReadOnlyList<MoleShow> visible => shows;

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void CallRpc(ulong client)
        {
            if (!CombatLibrary.canRender) return;
            PlayerAgent player = Game.FindPlayer(client);
            if (player != null) StrikeAudio.PlayCall(player.transform.position + Vector3.up * 1.5f, player == Game.localPlayer, true);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void CrushRpc(int seed, Vector3 point, bool metal, byte count)
        {
            if (CombatLibrary.canRender) ShowOf(seed)?.Crushed(point, metal, count);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
        void HurtRpc(int seed, Vector3 point, Vector3 direction, float amount)
        {
            if (CombatLibrary.canRender) ShowOf(seed)?.Hurt(point, direction, amount);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void StoppedRpc(int seed, ulong hero)
        {
            MoleShow show = ShowOf(seed);
            PlayerAgent local = Game.localPlayer;
            if (show == null || local == null) return;
            bool own = local.OwnerClientId == show.mole.caller;
            if (!own && Vector3.Distance(local.transform.position, show.mole.target) > 70f) return;
            PlayerAgent player = Game.FindPlayer(hero);
            string who = player != null ? player == local ? "Você destruiu" : player.displayName + " destruiu" : "Destruíram";
            GameEvents.Notify(who + " a Toupeira antes da explosão! Afaste-se: ela ainda vai estourar", own ? UiTheme.bad : UiTheme.good);
        }

        MoleShow ShowOf(int seed)
        {
            for (int i = 0; i < shows.Count; i++)
            {
                if (shows[i].mole.seed == seed) return shows[i];
            }
            return null;
        }

        void ClearShows()
        {
            for (int i = 0; i < shows.Count; i++) shows[i].Drop();
            shows.Clear();
            MoleWreck.Mend(true);
            MoleHoles.Clear();
            MoleHoles.Upload();
            MoleAim.Hide();
        }

        void UpdateShows(float now)
        {
            bool rendered = CombatLibrary.canRender;
            MoleWreck.Mend(false);
            if (rendered) MoleAim.Tidy();
            if (moles.Count == 0 && shows.Count == 0) return;
            for (int i = 0; i < shows.Count; i++) shows[i].seen = false;
            for (int i = 0; i < moles.Count; i++)
            {
                MoleData mole = moles[i];
                MoleShow show = ShowOf(mole.seed);
                if (show == null)
                {
                    MolePath path = PathOf(mole);
                    if (path == null) continue;
                    show = new MoleShow(mole, path);
                    shows.Add(show);
                }
                show.mole = mole;
                show.seen = true;
            }
            MoleTremor.Begin();
            MoleHoles.Clear();
            for (int i = shows.Count - 1; i >= 0; i--)
            {
                if (shows[i].seen)
                {
                    shows[i].Step(now - shows[i].mole.time, Time.deltaTime, rendered);
                    continue;
                }
                shows[i].Drop();
                paths.Remove(shows[i].mole.seed);
                shows.RemoveAt(i);
            }
            if (!rendered) return;
            MoleHoles.Upload();
            Tone();
            Rattle();
        }

        void Tone()
        {
            PlayerAgent local = Game.localPlayer;
            if (Time.time < nextTone || local == null) return;
            nextTone = Time.time + 0.5f;
            Vector3 eye = local.transform.position;
            float best = float.MaxValue;
            int nearest = -1;
            for (int i = 0; i < shows.Count; i++)
            {
                float distance = (shows[i].mole.breach - eye).sqrMagnitude;
                if (distance >= best) continue;
                best = distance;
                nearest = i;
            }
            if (nearest >= 0) MoleTone.Learn(shows[nearest].mole.breach);
        }

        void Rattle()
        {
            PlayerAgent local = Game.localPlayer;
            if (Time.time < nextRattle || local == null || Game.building == null || MoleTremor.At(local.transform.position) < 0.04f) return;
            nextRattle = Time.time + 0.25f;
            Game.building.QueryNearby(local.transform.position, 26f, nearby);
            for (int i = 0; i < nearby.Count; i++)
            {
                float felt = MoleTremor.At(nearby[i].center);
                if (felt > 0.05f && nearby[i].TryGetComponent(out Door door)) door.Rattle(felt);
            }
            nearby.Clear();
        }
    }
}
