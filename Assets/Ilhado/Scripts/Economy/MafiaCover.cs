using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class MafiaRules
    {
        const float hearShot = 45f;
        const float watchRange = 16f;
        const float caughtSeconds = 6f;
        const float witnessRange = 26f;
        const float vaultMargin = 3f;
        const float estateMargin = 6f;

        public static bool InEstate(Vector3 point)
        {
            if (Game.pois == null) return false;
            IReadOnlyList<PoiSite> sites = Game.pois.siteList;
            for (int i = 0; i < sites.Count; i++)
            {
                if (string.IsNullOrEmpty(sites[i].piece) || !sites[i].piece.Contains("mansao")) continue;
                float reach = sites[i].info.radius + estateMargin;
                Vector3 offset = point - sites[i].info.position;
                if (offset.x * offset.x + offset.z * offset.z <= reach * reach) return true;
            }
            return PieceHooks.Inside(forbiddenHook, point);
        }

        public static void ReportShot(Vector3 origin, PlayerAgent shooter, float loudness)
        {
            if (shooter == null || !Disguised(shooter) || Game.enemies == null) return;
            float reach = hearShot * loudness;
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = 0; i < all.Count; i++)
            {
                Enemy guard = all[i];
                if (guard == null || !guard.isAlive || !IsFamily(guard.enemyId) || (guard.transform.position - origin).sqrMagnitude > reach * reach) continue;
                ServerBlow(shooter);
                return;
            }
        }

        public static void ReportHurt(PlayerAgent attacker, Component target)
        {
            if (!(target is Enemy enemy) || !IsFamily(enemy.enemyId)) return;
            if (enemy.isAlive || Watched(attacker, witnessRange)) ServerBlow(attacker);
        }

        public static void ReportTheft(PlayerAgent thief, Vector3 place)
        {
            if (!Disguised(thief)) return;
            IReadOnlyList<PieceHooks.Hook> hooks = PieceHooks.all;
            for (int i = 0; i < hooks.Count; i++)
            {
                if (hooks[i].tag != vaultHook) continue;
                Vector3 local = Quaternion.Euler(0f, -hooks[i].yaw, 0f) * (place - hooks[i].position);
                if (Mathf.Abs(local.x) > hooks[i].size.x + vaultMargin || Mathf.Abs(local.z) > hooks[i].size.y + vaultMargin || Mathf.Abs(local.y) > 3.6f) continue;
                ServerBlow(thief);
                return;
            }
        }

        public static void ServerVaultOpened(PlayerAgent player) => ServerBlow(player);

        public static void ServerTickCover(PlayerAgent player, FamilyRecord record, float dt)
        {
            bool inside = player.isAlive && Disguised(player) && PieceHooks.Inside(forbiddenHook, player.transform.position);
            if (!inside)
            {
                record.trespass = 0f;
                record.warnedRoom = false;
                return;
            }
            if (!record.warnedRoom)
            {
                record.warnedRoom = true;
                Tell(player, "Sala proibida. Se um capanga vir você aqui, o disfarce cai.", UiTheme.accent);
            }
            record.trespass = Watched(player, watchRange) ? record.trespass + dt : Mathf.Max(0f, record.trespass - dt * 0.5f);
            if (record.trespass < caughtSeconds) return;
            record.trespass = 0f;
            ServerBlow(player);
        }

        static bool Watched(PlayerAgent player, float range)
        {
            if (Game.enemies == null) return false;
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = 0; i < all.Count; i++)
            {
                Enemy guard = all[i];
                if (guard != null && guard.isAlive && IsFamily(guard.enemyId) && guard.Witnesses(player.transform.position, range)) return true;
            }
            return false;
        }
    }
}
