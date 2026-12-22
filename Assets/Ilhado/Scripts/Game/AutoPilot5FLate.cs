using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5F
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterLate()
        {
            Mode("f5Late", Late);
            AutoPilot.ShareMode("f5Late");
        }

        static PlayerAgent Guest()
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                if (Game.players[i] != null && Game.players[i] != player) return Game.players[i];
            }
            return null;
        }

        static IEnumerator Late()
        {
            ResourceNode tree = Grove(0, out int _);
            Vector3 center = tree.transform.position;
            if (Game.isServer) yield return LateHost(tree, center);
            else yield return LateGuest(center);
        }

        static IEnumerator LateHost(ResourceNode tree, Vector3 center)
        {
            SetClock(false, 0.4f);
            fires.ServerIgniteArea(center + Vector3.up * 0.2f, 2.6f, DamageInfo.noClient);
            fires.ServerIgniteNode(tree);
            float begin = Time.time;
            while (Guest() == null && Time.time - begin < 90f) yield return null;
            Check(Guest() != null, $"visitante entrou {Time.time - begin:0} s depois do fogo");
            if (Guest() == null) yield break;
            pilot.Note($"na entrada: {fires.grounds.Count} focos no chão e {fires.trees.Count} plantas queimadas");
            yield return new WaitForSeconds(22f);
            Guest().vitals.godMode = false;
            float health = Guest().vitals.health.Value;
            Fire.ServerIgniteTarget(Guest().vitals, 5f, 4f, DamageInfo.noClient);
            yield return new WaitForSeconds(5f);
            Check(health - Guest().vitals.health.Value > 10f, $"visitante em chamas perdeu {health - Guest().vitals.health.Value:0.0} de vida");
            Guest().vitals.godMode = true;
            air.ServerLaunch(player.OwnerClientId, player.transform.position, Clearing(0));
            yield return new WaitForSeconds(StrikePlan.endTime + 6f);
        }

        static IEnumerator LateGuest(Vector3 center)
        {
            Vector3 near = OpenSide(center, 13f, 2.4f);
            Vector3 back = near - center;
            back.y = 0f;
            yield return MovePlayer(center + back * 1.4f);
            yield return new WaitForSeconds(3f);
            int shown = 0;
            for (int i = 0; i < fires.trees.Count; i++)
            {
                if (fires.plants.TryGet(fires.trees[i].nodeId, out BurnPlant plant) && (plant.node.isBurning || plant.node.isBurnt || plant.node.isDepleted)) shown++;
            }
            Check(fires.grounds.Count > 3, $"quem chega depois recebe {fires.grounds.Count} focos no chão");
            FireView view = FireView.current;
            if (view != null)
            {
                Check(fires.trees.Count > 0 && shown == fires.trees.Count, $"{shown} de {fires.trees.Count} plantas aparecem queimadas");
                Check(view.overlayCount > 0 && view.paintedTiles > 0, $"chão queimado desenhado: {view.overlayCount} placas, {view.paintedTiles} blocos");
                Snap("visitante_fogo", near, center + Vector3.up * 2.6f, 65f);
            }
            float begin = Time.time;
            while (!OnFire() && Time.time - begin < 45f) yield return null;
            Check(OnFire(), "visitante vê o próprio corpo em chamas");
            yield return new WaitForSeconds(0.7f);
            pilot.Shot("primeira_pessoa_em_chamas");
            begin = Time.time;
            while (air.strikes.Count == 0 && Time.time - begin < 40f) yield return null;
            Check(air.strikes.Count == 1, "visitante recebe o ataque aéreo");
            if (air.strikes.Count == 0) yield break;
            Vector3 site = air.strikes[0].target;
            yield return MovePlayer(site + new Vector3(0f, 0f, -45f));
            float[] times = { 2f, 5f, 6.2f, 7f, 9f };
            for (int i = 0; i < times.Length; i++)
            {
                while (air.strikes.Count > 0 && air.clock - air.strikes[0].time < times[i]) yield return null;
                yield return new WaitForEndOfFrame();
                Snap($"visitante_ataque_{i}", Grounded(site + new Vector3(10f, 0f, -52f)) + Vector3.up * 5f, site + Vector3.up * 16f, 70f);
            }
            yield return new WaitForSeconds(2f);
            int marks = 0;
            for (int i = 0; i < fires.grounds.Count; i++)
            {
                if (fires.grounds[i].kind == BurnKind.Scorch) marks++;
            }
            Check(marks >= 10, $"visitante vê {marks} marcas de bomba");
        }

        static bool OnFire()
        {
            for (int i = 0; i < fires.bodies.Count; i++)
            {
                if (fires.bodies[i].objectId == player.NetworkObjectId) return true;
            }
            return false;
        }
    }
}
