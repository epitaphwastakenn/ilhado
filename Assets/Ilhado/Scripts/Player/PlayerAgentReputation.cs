using System;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class PlayerAgent
    {
        [NonSerialized] public NetworkVariable<int> reputation = new NetworkVariable<int>(0);
        [NonSerialized] public NetworkVariable<int> bounty = new NetworkVariable<int>(0);

        [NonSerialized] public NetworkVariable<bool> bountyRests = new NetworkVariable<bool>(false);

        float bountyRestUntil;

        public float bountyRest => Mathf.Max(0f, bountyRestUntil - Time.time);

        public void ServerSetReputation(int points)
        {
            if (IsServer) reputation.Value = Mathf.Clamp(points, -Reputation.limit, Reputation.limit);
        }

        public void ServerSetBounty(int amount, float rest)
        {
            if (!IsServer) return;
            bounty.Value = Mathf.Max(0, amount);
            bountyRestUntil = float.IsNaN(rest) || rest <= 0f ? 0f : Time.time + Mathf.Min(rest, Reputation.bountyRestSeconds);
            RefreshBountyRest();
        }

        public void RefreshBountyRest()
        {
            if (IsServer && bountyRests.Value != bountyRest > 0f) bountyRests.Value = bountyRest > 0f;
        }

        public void ServerRestoreReputation(PlayerSave save)
        {
            ServerSetReputation(save.reputation);
            ServerSetBounty(Mathf.Min(save.bounty, Reputation.BountyValue(-Reputation.limit)), save.bountyRest);
        }

        public void ServerSpreadNews(bool paid, int amount, PlayerAgent killer)
        {
            if (IsServer && IsSpawned) BountyNewsRpc(paid, amount, playerName.Value, killer != null ? killer.playerName.Value : default, killer != null ? killer.OwnerClientId : DamageInfo.noClient);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void BountyNewsRpc(bool paid, int amount, FixedString32Bytes target, FixedString32Bytes killer, ulong killerId)
        {
            PlayerAgent local = Game.localPlayer;
            Reputation.RaiseNews(new BountyNews { paid = paid, amount = amount, target = target.ToString(), killer = killer.ToString(), targetIsLocal = IsOwner, killerIsLocal = local != null && local.OwnerClientId == killerId });
        }
    }
}
