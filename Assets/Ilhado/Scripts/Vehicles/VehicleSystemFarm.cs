using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class VehicleSystem
    {
        const int smashedLimit = 1500;

        public readonly NetworkList<int> smashed = new NetworkList<int>();

        void SpawnSmashed()
        {
            smashed.OnListChanged += OnSmashed;
            ShowSmashed();
        }

        void DespawnSmashed() => smashed.OnListChanged -= OnSmashed;

        void ForgetSmashed()
        {
            if (IsServer && IsSpawned && smashed.Count > 0) smashed.Clear();
        }

        public void ShowSmashed()
        {
            if (!IsSpawned) return;
            for (int i = 0; i < smashed.Count; i++) FarmFence.Smash(smashed[i], false);
        }

        void OnSmashed(NetworkListEvent<int> change)
        {
            if (change.Type == NetworkListEvent<int>.EventType.Add) FarmFence.Smash(change.Value, true);
            else if (change.Type == NetworkListEvent<int>.EventType.Full) ShowSmashed();
        }

        public bool ServerSmash(int packed)
        {
            if (!IsServer || !IsSpawned || smashed.Count >= smashedLimit) return false;
            int panel = FarmFence.PanelOf(packed);
            for (int i = 0; i < smashed.Count; i++)
            {
                if (FarmFence.PanelOf(smashed[i]) == panel) return false;
            }
            smashed.Add(packed);
            return true;
        }

        bool Crowded(Entry entry, Vector3 position, Quaternion rotation)
        {
            if (entry.kind != "colheitadeira") return false;
            return Physics.CheckBox(position + rotation * new Vector3(0f, 2.1f, 0.8f), new Vector3(2.4f, 1.1f, 4.2f), rotation, Layers.worldMask | Layers.structureMask | Layers.vehicleMask, QueryTriggerInteraction.Ignore);
        }
    }
}
