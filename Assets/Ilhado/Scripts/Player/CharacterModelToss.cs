using UnityEngine;

namespace Ilhado
{
    public partial class CharacterModel
    {
        const float tossMiddle = 0.95f;
        const float tossThickness = 0.24f;

        [System.NonSerialized] public TossSpin toss;

        bool tossPosed;

        void UndoToss()
        {
            if (!tossPosed) return;
            tossPosed = false;
            if (rig != null && !isDead) rig.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        }

        void PoseToss()
        {
            if (!toss.active || isDead || !renderingEnabled || rig == null) return;
            tossPosed = true;
            float weight = toss.flail;
            Flail(armLeft, new Vector3(-95f, 0f, -70f), 17f, 0f, weight);
            Flail(armRight, new Vector3(-95f, 0f, 70f), 17f, 2.1f, weight);
            Flail(legLeft, new Vector3(-28f, 0f, -20f), 14f, 1.2f, weight);
            Flail(legRight, new Vector3(18f, 0f, 20f), 14f, 3.6f, weight);
            toss.Place(transform, rig, tossMiddle, tossThickness);
        }

        void Flail(Transform limb, Vector3 pose, float pace, float phase, float weight)
        {
            if (limb == null) return;
            Quaternion wild = Quaternion.Euler(pose.x + Mathf.Sin(clock * pace + phase) * 38f, 0f, pose.z + Mathf.Cos(clock * pace * 0.8f + phase) * 18f);
            limb.localRotation = Quaternion.Slerp(limb.localRotation, wild, weight * 0.85f);
        }
    }
}
