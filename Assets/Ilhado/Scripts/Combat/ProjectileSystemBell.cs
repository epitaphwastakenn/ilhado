using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class ProjectileSystem
    {
        public void ServerToll(Vector3 point, ulong owner)
        {
            if (IsServer && IsSpawned) TollFxRpc(point, owner);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void TollFxRpc(Vector3 point, ulong owner)
        {
            BellTollView.Show(point, owner == Game.localClientId);
        }
    }
}
