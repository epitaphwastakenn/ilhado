using UnityEngine;

namespace Ilhado
{
    public partial class CharacterModel
    {
        public bool mirrored { get; private set; }

        bool flipping;

        public void SetMirrored(bool value)
        {
            if (mirrored == value) return;
            mirrored = value;
            if (!value) StraightenHold();
            if (viewWanted) QueueLook();
        }

        AvatarAction HandedAction(AvatarAction action)
        {
            if (!mirrored) return action;
            if (action == AvatarAction.PunchLeft) return AvatarAction.PunchRight;
            return action == AvatarAction.PunchRight ? AvatarAction.PunchLeft : action;
        }

        void BeginMirror(ref Vector3 localVelocity)
        {
            StraightenHold();
            flipping = mirrored && (!seated || SeatHolds());
            if (!flipping) return;
            localVelocity.x = -localVelocity.x;
            FlipInputs();
        }

        void FlipInputs()
        {
            lean = -lean;
            seatAim = -seatAim;
            seatSway.x = -seatSway.x;
        }

        void EndMirror()
        {
            if (!flipping) return;
            FlipInputs();
            Reflect(hips);
            Reflect(torso);
            Reflect(head);
            Reflect(ponytail);
            Trade(armLeft, armRight);
            Trade(forearmLeft, forearmRight);
            Trade(handLeft, handRight);
            Trade(legLeft, legRight);
            Trade(shinLeft, shinRight);
            Trade(footLeft, footRight);
            if (holdPoint != null)
            {
                Reflect(holdPoint);
                Vector3 scale = holdPoint.localScale;
                holdPoint.localScale = new Vector3(-Mathf.Abs(scale.x), scale.y, scale.z);
            }
            if (flashlight != null && flashlight.enabled) flashlight.transform.rotation = transform.rotation * Quaternion.Euler(pitchSmoothed, 0f, 0f);
        }

        void StraightenHold()
        {
            if (holdPoint == null) return;
            Vector3 scale = holdPoint.localScale;
            if (scale.x < 0f) holdPoint.localScale = new Vector3(-scale.x, scale.y, scale.z);
        }

        static void Reflect(Transform bone)
        {
            if (bone == null) return;
            Vector3 position = bone.localPosition;
            bone.SetLocalPositionAndRotation(new Vector3(-position.x, position.y, position.z), Reflected(bone.localRotation));
        }

        static void Trade(Transform left, Transform right)
        {
            if (left == null || right == null) return;
            Quaternion kept = left.localRotation;
            left.localRotation = Reflected(right.localRotation);
            right.localRotation = Reflected(kept);
        }

        static Quaternion Reflected(Quaternion value) => new Quaternion(value.x, -value.y, -value.z, value.w);
    }

    public sealed partial class CharacterAssembly
    {
        public CharacterAssembly Flipped()
        {
            for (int i = 0; i < vertexCount; i++)
            {
                positions[i].x = -positions[i].x;
                normals[i].x = -normals[i].x;
            }
            for (int i = 0; i < indexCount; i += 3) (indices[i], indices[i + 1]) = (indices[i + 1], indices[i]);
            return this;
        }
    }
}
