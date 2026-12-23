using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class Enemy
    {
        public const float championSize = 2f;
        const float championPoison = 1.3f;
        const float spectreShare = 0.65f;

        public NetworkVariable<byte> champion = new NetworkVariable<byte>(0);

        bool pendingChampion;
        bool enlarged;

        public bool isChampion => champion.Value != 0;
        public float championPower => isRanged ? 1.6f : Mathf.Clamp(34f * Mathf.Clamp(attackCooldown / 1.5f, 0.65f, 1f) / Mathf.Max(1f, damage), 2f, 4.5f) * (1f + rage * 0.15f) * (behaviour is EnemyBehaviourSpectre ? spectreShare : 1f);
        public float bodyScale => enlarged ? championSize : 1f;

        public static float ChampionHealth(float natural, int fighters) => (1000f + natural * 5f) * (1f + 0.5f * Mathf.Max(0, fighters - 1));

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
            if (current <= previous || previous == 0) return;
            if (AltarSystem.instance != null) AltarSystem.instance.Inflame(this);
            AltarRoar();
        }

        void AltarRoar() => Sfx.PlayAt(SfxId.BossRoar, center, 0.7f, 1.2f, 90f);

        void Enlarge()
        {
            if (enlarged) return;
            enlarged = true;
            transform.localScale = Vector3.one * championSize;
            radius *= championSize;
            height *= championSize;
            hitKnockback *= 1.5f;
            poisonDps *= championPoison;
            slowOnHit *= 0.5f;
            moveSpeed = Mathf.Max(moveSpeed * 1.2f, 4.8f);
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
            return source != null && source.isChampion ? source.championPower : 1f;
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
