using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class PlayerAgent
    {
        public NetworkVariable<bool> leftHanded = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

        public bool isLeftHanded => isLocal ? GameSettings.leftHanded : leftHanded.Value;

        void ShareHand()
        {
            if (leftHanded.Value != GameSettings.leftHanded) leftHanded.Value = GameSettings.leftHanded;
        }
    }
}
