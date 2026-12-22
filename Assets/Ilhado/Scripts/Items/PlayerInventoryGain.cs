using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class PlayerInventory
    {
        public void ServerShowGain(ushort item, int amount, Vector3 point)
        {
            if (!IsServer || !IsSpawned || item == 0 || amount <= 0) return;
            GainRpc(item, (ushort)Mathf.Min(amount, ushort.MaxValue), (ushort)Mathf.Min(model.Count(item), ushort.MaxValue), point);
        }

        [Rpc(SendTo.Owner)]
        void GainRpc(ushort item, ushort amount, ushort total, Vector3 point)
        {
            GameEvents.RaiseResourceGained(item, amount, total, point);
        }
    }
}
