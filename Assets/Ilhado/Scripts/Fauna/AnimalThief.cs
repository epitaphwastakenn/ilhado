using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class AnimalThief : AnimalClimber
    {
        public NetworkVariable<ushort> loot = new NetworkVariable<ushort>(0);

        ItemStack held;
        WorldItem wanted;
        float stealAt;
        float eatAt;
        GameObject shown;

        public bool hasLoot => !held.isEmpty;

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            loot.OnValueChanged += OnLoot;
            ShowLoot(loot.Value);
        }

        public override void OnNetworkDespawn()
        {
            loot.OnValueChanged -= OnLoot;
            base.OnNetworkDespawn();
        }

        void OnLoot(ushort before, ushort now) => ShowLoot(now);

        void ShowLoot(ushort item)
        {
            if (shown != null) Destroy(shown);
            shown = null;
            ItemDefinition definition = item != 0 && Game.items != null ? Game.items.Get(item) : null;
            if (definition == null || definition.mesh == null) return;
            Transform hand = body != null ? body.Bone("mao") ?? body.Bone("boca") ?? body.Bone("cabeca") : look.visual;
            if (hand == null) return;
            shown = new GameObject("Roubo") { layer = Layers.enemy };
            shown.transform.SetParent(hand, false);
            var part = new GameObject("Item") { layer = Layers.enemy };
            part.transform.SetParent(shown.transform, false);
            part.AddComponent<MeshFilter>().sharedMesh = definition.mesh;
            part.AddComponent<MeshRenderer>().sharedMaterial = definition.material;
            ItemPose.Place(part.transform, definition, definition.mesh);
            shown.transform.localScale = Vector3.one * 0.7f;
        }

        protected override Vector3 ServerLive(float dt, Vector3 position)
        {
            if (hasLoot)
            {
                PlayerAgent near = NearestPlayer(position, 2.6f);
                if (near != null && phaseClock > 1f)
                {
                    DropLoot();
                    ServerScare(near.transform.position, 6f);
                }
                else if (Time.time > eatAt && NearestPlayer(position, 9f) == null)
                {
                    held = default;
                    loot.Value = 0;
                    ServerMark(carryingTrait, false);
                    Hold(AnimalState.Graze, 5f, 8f);
                }
            }
            if (isAloft || isLeaping) return base.ServerLive(dt, position);
            if (state == AnimalState.Steal) return Sneak(dt, position);
            if (!hasLoot && isCalm && state != AnimalState.Sleep && Time.time > stealAt && !isTamed)
            {
                stealAt = Time.time + 3f;
                wanted = FindFood(position);
                if (wanted != null)
                {
                    hasGoal = false;
                    Enter(AnimalState.Steal);
                }
            }
            return base.ServerLive(dt, position);
        }

        protected override void React(Vector3 position, float gap)
        {
            if (state == AnimalState.Steal && closeness > 0.3f) return;
            base.React(position, gap);
        }

        static WorldItem FindFood(Vector3 position)
        {
            WorldItem best = null;
            float near = 22f * 22f;
            for (int i = 0; i < WorldItem.all.Count; i++)
            {
                WorldItem item = WorldItem.all[i];
                if (item == null || !item.IsSpawned || item.stack.Value.isEmpty) continue;
                float distance = (item.transform.position - position).sqrMagnitude;
                if (distance >= near || item.definition == null || item.definition.category != ItemCategory.Food || PlayerBeside(item.transform.position, 2.2f)) continue;
                near = distance;
                best = item;
            }
            return best;
        }

        static bool PlayerBeside(Vector3 point, float range)
        {
            for (int i = 0; i < Game.players.Count; i++) if (Game.players[i] != null && Game.players[i].isAlive && (Game.players[i].transform.position - point).sqrMagnitude < range * range) return true;
            return false;
        }

        Vector3 Sneak(float dt, Vector3 position)
        {
            if (wanted == null || !wanted.IsSpawned || phaseClock > 14f || PlayerBeside(wanted.transform.position, 1.6f))
            {
                wanted = null;
                stealAt = Time.time + 12f;
                Hold(AnimalState.Idle, 1f, 2f);
                return Vector3.zero;
            }
            Vector3 offset = Flat(wanted.transform.position - position);
            enemy.Face(offset);
            if (offset.magnitude > 0.8f) return Go(position, wanted.transform.position, kind.run * 0.65f, dt);
            ItemStack pile = wanted.stack.Value;
            held = pile.WithAmount(1);
            wanted.ServerLeave(pile.amount - 1);
            wanted = null;
            loot.Value = held.item;
            ServerMark(carryingTrait, true);
            stealAt = Time.time + 90f;
            eatAt = Time.time + 14f;
            PlayerAgent near = NearestPlayer(position, 40f);
            ServerScare(near != null ? near.transform.position : position - enemy.facing, 7f);
            return Vector3.zero;
        }

        void DropLoot()
        {
            if (!hasLoot) return;
            WorldItem.ServerSpawn(held, transform.position + Vector3.up * 0.4f);
            held = default;
            loot.Value = 0;
            ServerMark(carryingTrait, false);
        }

        protected override void OnHurt(PlayerAgent attacker, DamageInfo info, float amount)
        {
            DropLoot();
            base.OnHurt(attacker, info, amount);
        }

        public override void ServerDied(DamageInfo info)
        {
            DropLoot();
            base.ServerDied(info);
        }
    }
}
