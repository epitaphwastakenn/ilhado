using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    public partial class BossDirector
    {
        const int domRestDays = 3;
        const float domWake = 95f;
        const float domSleep = 135f;
        const float domCutChance = 0.4f;

        float domTimer;
        int domReadyDay;
        Enemy dom;

        public int domReturnDay => domReadyDay;
        public Enemy domBody => dom;

        void TickDom(WorldState world)
        {
            domTimer -= Time.deltaTime;
            if (domTimer > 0f) return;
            domTimer = 0.5f;
            if (!PieceHooks.TryFind(MafiaRules.bossHook, out PieceHooks.Hook hook)) return;
            int day = world.day.Value;
            if (domReadyDay > 0 && day >= domReadyDay)
            {
                domReadyDay = 0;
                if (Game.chat != null) Game.chat.ServerAnnounce("Dom Bellacorte voltou para a Villa e já mandou trocar a mesa.");
            }
            float near = DomDistance(hook.position);
            if (dom != null && dom.IsSpawned)
            {
                if (!dom.isAlive || near < domSleep || DomDistance(dom.transform.position) < domSleep) return;
                dom.NetworkObject.Despawn(true);
                dom = null;
                return;
            }
            dom = null;
            if (domReadyDay > 0 || near > domWake) return;
            ServerPlaceDom(hook.position, hook.yaw);
        }

        public Enemy ServerPlaceDom(Vector3 point, float yaw)
        {
            if (!IsServer || Game.enemies == null || Game.enemies.PrefabFor(MafiaRules.bossId) == null) return null;
            if (Physics.Raycast(point + Vector3.up * 1.2f, Vector3.down, out RaycastHit hit, 3f, Layers.groundMask, QueryTriggerInteraction.Ignore)) point = hit.point;
            dom = Game.enemies.ServerSpawn(MafiaRules.bossId, point, 1f + Mathf.Min(0.6f, 0.04f * Mathf.Max(0, Game.world.day.Value - 1)), true);
            if (dom != null && dom.special is EnemyBehaviourDom mind) mind.ServerSit(point, yaw);
            return dom;
        }

        static float DomDistance(Vector3 point)
        {
            float best = float.MaxValue;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++) if (players[i] != null && players[i].isAlive) best = Mathf.Min(best, Vector3.Distance(players[i].transform.position, point));
            return best;
        }

        public void ServerDomFell(EnemyBehaviourDom mind, DamageInfo info)
        {
            ItemDatabase items = Game.items;
            if (!IsServer || items == null) return;
            domReadyDay = Game.world.day.Value + domRestDays;
            PlayerAgent killer = info.fromPlayer ? Game.FindPlayer(info.attackerClientId) : null;
            DefeatedRpc(ItemText.Fixed64(mind.self.displayName), ItemText.Fixed64(killer != null ? killer.displayName : string.Empty), mind.transform.position);
            lootBuffer.Clear();
            AddDom(items, MafiaRules.vaultKeyId, 1);
            AddDom(items, "coin", Random.Range(260, 421));
            if (Random.value < domCutChance)
            {
                ItemDefinition cut = items.Get(items.IndexOf(MafiaRules.revolverId));
                if (cut != null && cut.weapon != null) AddDom(items, MafiaRules.revolverId, 1, cut.weapon.magazineSize);
            }
            AddRandom(items, ItemCategory.Mod, Rarity.Epic, 1, false);
            AddRandom(items, ItemCategory.Ammo, Rarity.Relic, 2, true);
            Vector3 at = mind.transform.position;
            for (int i = 0; i < 8; i++)
            {
                Vector3 side = mind.transform.position + Quaternion.Euler(0f, mind.transform.eulerAngles.y + 90f + i * 45f, 0f) * Vector3.forward * 1.9f;
                if (Physics.CheckSphere(side + Vector3.up * 0.9f, 0.6f, Layers.groundMask, QueryTriggerInteraction.Ignore) || !Physics.Raycast(side + Vector3.up, Vector3.down, 1.6f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                if (Physics.Linecast(mind.transform.position + Vector3.up, side + Vector3.up, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                at = side;
                break;
            }
            BossChest chest = lootBuffer.Count > 0 ? BossChest.ServerSpawn(ChestPrefab(), at, mind.transform.eulerAngles.y + 180f, "Baú do Dom", lootBuffer) : null;
            for (int i = 0; chest == null && i < lootBuffer.Count; i++) WorldItem.ServerSpawn(lootBuffer[i], at + new Vector3(Random.Range(-0.7f, 0.7f), 0.5f, Random.Range(-0.7f, 0.7f)));
            lootBuffer.Clear();
        }

        void AddDom(ItemDatabase items, string id, int amount, int rounds = 0)
        {
            ItemStack stack = items.Create(id, amount, rounds);
            if (!stack.isEmpty) lootBuffer.Add(stack);
            else Debug.LogWarning("[Dom] Item ausente na recompensa: " + id);
        }

        public static bool TryShowDom(PlayerAgent viewer, out Enemy body)
        {
            EnemyBehaviourDom mind = EnemyBehaviourDom.current;
            body = mind != null ? mind.self : null;
            return viewer != null && body != null && body.IsSpawned && mind.isFighting && Vector3.Distance(body.transform.position, viewer.transform.position) < EnemyBehaviourDom.hudRange;
        }
    }
}
