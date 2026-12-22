using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class Enemy
    {
        public const float championSize = 2f;
        public const float championHealth = 2f;
        public const float championDamage = 2f;

        public NetworkVariable<byte> champion = new NetworkVariable<byte>(0);

        bool pendingChampion;
        bool enlarged;

        public bool isChampion => champion.Value != 0;
        public float bodyScale => enlarged ? championSize : 1f;

        public void ServerMakeChampion()
        {
            pendingChampion = true;
            transform.localScale = Vector3.one * championSize;
        }

        void BeginChampion()
        {
            if (IsServer && pendingChampion) champion.Value = 1;
            champion.OnValueChanged += OnChampionChanged;
            if (isChampion) Enlarge();
        }

        void OnChampionChanged(byte previous, byte current)
        {
            if (current != 0) Enlarge();
        }

        void Enlarge()
        {
            if (enlarged) return;
            enlarged = true;
            transform.localScale = Vector3.one * championSize;
            radius *= championSize;
            height *= championSize;
            hitKnockback *= 1.5f;
            poisonDps *= championDamage;
            knockbackScale *= 0.35f;
            aggroRange *= 1.5f;
            leashRange = 0f;
            if (!isRanged) attackRange *= championSize;
            displayName += " do altar";
            if (animator != null) animator.Enlarge(championSize);
            if (behaviour != null) behaviour.Enlarge(championSize);
            if (AltarSystem.instance != null) AltarSystem.instance.Adorn(this);
        }

        public static float DamageScale(DamageInfo info)
        {
            if (info.attackerKind != AttackerKind.Enemy || info.source == DamageSource.Boss) return 1f;
            Enemy source = FromAttacker(info);
            return source != null && source.isChampion ? championDamage : 1f;
        }

        void DropChampionPrize(ItemDatabase items, Vector3 origin, float luck, ref int index)
        {
            if (!isChampion || Game.data == null) return;
            LootTable prize = Game.data.FindLoot("champion_" + enemyId);
            if (prize == null) return;
            lootBuffer.Clear();
            prize.Roll(lootBuffer, luck);
            for (int i = 0; i < lootBuffer.Count; i++) Drop(lootBuffer[i], origin, index++);
            lootBuffer.Clear();
        }
    }
}
