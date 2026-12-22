using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot6JOGADORGains
    {
        static ResourceNode node;
        static float nextHit;
        static int hits;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            node = null;
            nextHit = 0f;
            hits = 0;
            AutoPilot.RegisterMode("jogGanhos", Run);
        }

        static void Run(AutoPilot pilot, PlayerAgent player, float t)
        {
            player.vitals.godMode = true;
            if (t > 1f && pilot.Once("machado"))
            {
                DebugCheats.Give(player, "machado", 1);
                DebugCheats.Give(player, "madeira", 36);
                Face(player, ResourceKind.Wood);
            }
            if (t > 3f && t < 5f) Hit(player, t);
            if (t > 3.2f && pilot.Once("foto1")) pilot.Shot("ganho_01");
            if (t > 4.15f && pilot.Once("foto2")) pilot.Shot("ganho_02");
            if (t > 6f && pilot.Once("pedra")) Face(player, ResourceKind.Stone);
            if (t > 7f && t < 9f) Hit(player, t);
            if (t > 8.2f && pilot.Once("foto3")) pilot.Shot("ganho_03");
            if (t > 9f && pilot.Once("frutas")) Face(player, ResourceKind.Berry);
            if (t > 9.6f && pilot.Once("colher")) Hit(player, 1000f);
            if (t > 9.9f && pilot.Once("foto4")) pilot.Shot("ganho_04");
            if (t > 11f && pilot.Once("cheia"))
            {
                AutoPilot6JOGADOR.Expect(pilot, Game.ui.hud.gains.rowCount > 0, "linhas de ganho na tela: " + Game.ui.hud.gains.rowCount);
                int before = player.inventory.model.Count(Game.items.IndexOf("madeira"));
                pilot.Note("golpes=" + hits + " madeira=" + before);
            }
            if (t > AutoPilot6JOGADOR.AutoPilotDuration() && pilot.Once("fim"))
            {
                AutoPilot6JOGADOR.Expect(pilot, Game.ui.hud.gains.rowCount == 0 && Game.ui.hud.gains.popCount == 0, "indicadores sumiram");
                Game.session.Leave();
            }
        }

        static void Hit(PlayerAgent player, float t)
        {
            if (node == null || t < nextHit && t < 500f) return;
            nextHit = t < 500f ? t + 0.55f : 0f;
            ItemDefinition tool = Game.items.Find(node.kind == ResourceKind.Wood ? "machado" : "picareta");
            if (Game.resources.ServerHit(node.nodeId, tool != null ? tool.weapon : null, player)) hits++;
        }

        static void Face(PlayerAgent player, ResourceKind kind)
        {
            node = null;
            nextHit = 0f;
            float best = float.MaxValue;
            IReadOnlyList<ResourceNode> all = Game.terrain.resourceNodes;
            for (int i = 0; i < all.Count; i++)
            {
                if (all[i] == null || all[i].kind != kind || all[i].isDepleted) continue;
                float distance = (all[i].transform.position - player.transform.position).sqrMagnitude;
                if (distance >= best) continue;
                best = distance;
                node = all[i];
            }
            if (node == null) return;
            Vector3 stand = node.transform.position + new Vector3(1.6f, 0f, 1.6f);
            stand.y = Game.terrain.GetHeight(stand.x, stand.z) + 0.1f;
            Vector3 look = node.transform.position - stand;
            player.ServerTeleport(stand, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
        }
    }
}
