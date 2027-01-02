using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class FenceSection : FarmPart
    {
        public const float fullLength = 2.5f;
        public const float shortest = 1f;
        public const float longest = 3.2f;

        public FenceShape shape;
        public bool isGate;

        public NetworkVariable<float> length = new NetworkVariable<float>(fullLength);

        bool shown;

        public Door door => piece != null ? piece.door : null;
        public bool isShut => !isGate || door == null || !door.open.Value;

        public override void ServerPrepare(StructureSave state, bool fresh)
        {
            transform.localScale = Vector3.one;
            length.Value = isGate ? shape.length : Mathf.Clamp(state.scale.x, shortest, longest);
        }

        public override void ServerCapture(StructureSave save) => save.scale = new Vector3(length.Value, 1f, 1f);

        public Vector3 End(int side) => transform.position + transform.right * ((side == 0 ? -0.5f : 0.5f) * length.Value);

        public override void OnNetworkSpawn()
        {
            if (piece != null) piece.boundsSize.x = length.Value;
            TryShow();
            FarmFences.Changed(this);
        }

        public override void OnNetworkDespawn() => FarmFences.Changed(this);

        void Update()
        {
            TryShow();
            if (shown) enabled = false;
        }

        void TryShow()
        {
            if (shown || !Game.worldReady || shape == null) return;
            shown = true;
            shape.Show(length.Value);
            FarmFences.Elect(this);
            if (Game.building != null) Game.building.MarkPhysicsDirty();
        }
    }
}
