using UnityEngine;

namespace Ilhado
{
    public static class Knuckles
    {
        public static bool Are(ItemDefinition item) => item != null && item.id == MafiaRules.knuckleId;

        public static MeshRenderer Ring(Transform parent, int layer)
        {
            var holder = new GameObject("Soqueira", typeof(MeshFilter), typeof(MeshRenderer)) { layer = layer };
            holder.transform.SetParent(parent, false);
            return holder.GetComponent<MeshRenderer>();
        }
    }

    public partial class WeaponController
    {
        public bool knuckled => Knuckles.Are(heldItem);
    }

    public partial class ViewModel
    {
        static readonly Vector3 ringPlace = new Vector3(0f, 0f, -0.0025f);
        static readonly Vector3 ringScale = new Vector3(1.9f, 0.84f, 1f);

        readonly MeshRenderer[] knuckles = new MeshRenderer[2];

        void WearKnuckles(WeaponDefinition held)
        {
            bool worn = weapon.knuckled && held != null && held.viewMesh != null && held.worldMesh != null;
            for (int i = 0; i < 2; i++)
            {
                if (knuckles[i] == null)
                {
                    if (!worn) continue;
                    MeshRenderer rigid = i == 0 ? leftArmRenderer : rightArmRenderer;
                    knuckles[i] = Knuckles.Ring(i == 0 ? leftArm : rightArm, rigid.gameObject.layer);
                    knuckles[i].transform.localPosition = ringPlace;
                    knuckles[i].transform.localScale = ringScale;
                    knuckles[i].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    knuckles[i].renderingLayerMask = rigid.renderingLayerMask;
                }
                knuckles[i].GetComponent<MeshFilter>().sharedMesh = !worn ? null : i == 0 ? held.worldMesh : held.viewMesh;
                if (worn) knuckles[i].sharedMaterial = weapon.heldItem.material != null ? weapon.heldItem.material : defaultMaterial;
            }
        }

        void ShowKnuckles(bool right, bool left)
        {
            SetVisible(knuckles[0], left && weapon.knuckled);
            SetVisible(knuckles[1], right && weapon.knuckled);
        }
    }

    public partial class CharacterModel
    {
        static readonly Vector3 ringSpot = new Vector3(0.003f, 0f, 0.027f);

        readonly MeshRenderer[] knuckles = new MeshRenderer[2];
        bool knuckled;

        bool WearKnuckles(ItemDefinition item)
        {
            WeaponDefinition weapon = item != null ? item.weapon : null;
            knuckled = hasJoints && Knuckles.Are(item) && weapon != null && weapon.viewMesh != null && weapon.worldMesh != null;
            for (int i = 0; i < 2; i++)
            {
                if (knuckles[i] == null)
                {
                    if (!knuckled) continue;
                    int side = i == 0 ? -1 : 1;
                    Transform finger = joints[i == 0 ? leftHandJoint : rightHandJoint];
                    knuckles[i] = Knuckles.Ring(finger, heldRenderer != null ? heldRenderer.gameObject.layer : gameObject.layer);
                    Quaternion turn = Quaternion.LookRotation(Vector3.right * side, Vector3.forward);
                    Vector3 middle = joints[(i == 0 ? leftHandJoint : rightHandJoint) + 1].localPosition * 0.5f;
                    knuckles[i].transform.SetLocalPositionAndRotation(middle - turn * new Vector3(ringSpot.x * side, ringSpot.y, ringSpot.z), turn);
                    knuckles[i].transform.localScale = new Vector3(1.4f, 1f, 1f);
                }
                knuckles[i].GetComponent<MeshFilter>().sharedMesh = !knuckled ? null : i == 0 ? weapon.worldMesh : weapon.viewMesh;
                if (knuckled) knuckles[i].sharedMaterial = item.material != null ? item.material : heldMaterial;
            }
            return Knuckles.Are(item);
        }

        void ShowKnuckles()
        {
            foreach (MeshRenderer ring in knuckles)
            {
                if (ring == null) continue;
                if (ring.enabled != knuckled) ring.enabled = knuckled;
                if (heldRenderer != null && ring.shadowCastingMode != heldRenderer.shadowCastingMode) ring.shadowCastingMode = heldRenderer.shadowCastingMode;
            }
        }
    }
}
