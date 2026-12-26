using UnityEngine;

namespace Ilhado
{
    public partial class PlayerMotor
    {
        const int deckMemory = 3;

        int deckFrame = -10;
        int dragFrame = -10;
        Vector3 drag;

        public bool canRideDeck => simulating && isPlaced && body != null && !isSeated && !flying && !localSwimming && !gliding && !isTossed && !heldNow && !detached && !pinned;
        public bool isOnDeck => Time.frameCount - deckFrame <= deckMemory;
        int footingMask => isOnDeck ? Layers.groundMask | Layers.vehicleHullMask : Layers.groundMask;

        public void Carry(Vector3 shift, float turn)
        {
            if (!simulating || body == null || !IsFinite(shift)) return;
            localYaw = Mathf.Repeat(localYaw + turn, 360f);
            transform.SetPositionAndRotation(transform.position + shift, Quaternion.Euler(0f, localYaw, 0f));
            fallPeak += shift.y;
            Physics.SyncTransforms();
        }

        public void HoldDeck() => deckFrame = Time.frameCount;

        public void LeaveDeck()
        {
            deckFrame = -10;
            if (simulating) softLanding = true;
        }

        public void Drag(Vector3 velocity)
        {
            if (!simulating || !IsFinite(velocity)) return;
            drag = velocity;
            dragFrame = Time.frameCount;
        }

        Vector3 DragStep(float dt) => Time.frameCount - dragFrame <= 1 ? drag * dt : Vector3.zero;
    }
}
