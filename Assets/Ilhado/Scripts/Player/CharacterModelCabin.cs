using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public partial class CharacterModel
    {
        const float cabinArmScale = 1.945f;
        const float cabinHidden = 0.001f;
        static readonly Vector3 cabinPalm = new Vector3(0.0026f, 0f, 0.012f);

        MeshRenderer cabinRight;
        MeshRenderer cabinLeft;
        bool cabinShown;

        bool wantsCabin => headless && seated && !isDead && !firstPerson;

        void OpenCabinArms()
        {
            if (!cabinShown) return;
            if (armRight != null) armRight.localScale = Vector3.one;
            if (armLeft != null) armLeft.localScale = Vector3.one;
            if (!wantsCabin) ShowCabin(false);
        }

        void ShowCabin(bool shown)
        {
            if (cabinShown == shown) return;
            cabinShown = shown;
            if (cabinRight != null) cabinRight.enabled = shown;
            if (cabinLeft != null) cabinLeft.enabled = shown;
        }

        void PoseCabinArms()
        {
            bool ready = wantsCabin && PrepareCabin();
            if (ready)
            {
                PlaceCabinArm(cabinRight, forearmRight, handRight, seat.place.handRight, 1f);
                PlaceCabinArm(cabinLeft, forearmLeft, handLeft, seat.place.handLeft, -1f);
                armRight.localScale = Vector3.one * cabinHidden;
                armLeft.localScale = Vector3.one * cabinHidden;
            }
            ShowCabin(ready);
        }

        bool PrepareCabin()
        {
            if (lookMaterial == null || armLeft == null || armRight == null || handLeft == null || handRight == null) return false;
            if (!viewWanted)
            {
                viewWanted = true;
                QueueLook();
            }
            if (viewMeshRight == null || viewMeshLeft == null || viewMaterial == null) return false;
            if (cabinRight == null) cabinRight = CabinArm();
            if (cabinLeft == null) cabinLeft = CabinArm();
            if (cabinRight == null || cabinLeft == null) return false;
            Wear(cabinRight, mirrored ? viewMeshLeft : viewMeshRight);
            Wear(cabinLeft, mirrored ? viewMeshRight : viewMeshLeft);
            return true;
        }

        MeshRenderer CabinArm()
        {
            PlayerAgent owner = GetComponentInParent<PlayerAgent>();
            ViewModel view = owner != null && owner.cameraRig != null ? owner.cameraRig.GetComponentInChildren<ViewModel>(true) : null;
            if (view == null || view.rightArmRenderer == null) return null;
            MeshRenderer arm = Instantiate(view.rightArmRenderer, transform);
            for (int i = arm.transform.childCount - 1; i >= 0; i--) Destroy(arm.transform.GetChild(i).gameObject);
            arm.gameObject.layer = skin.gameObject.layer;
            arm.shadowCastingMode = ShadowCastingMode.Off;
            arm.receiveShadows = true;
            arm.lightProbeUsage = skin.lightProbeUsage;
            arm.gameObject.SetActive(true);
            arm.enabled = false;
            return arm;
        }

        void Wear(MeshRenderer arm, Mesh mesh)
        {
            MeshFilter filter = arm.GetComponent<MeshFilter>();
            if (filter.sharedMesh != mesh) filter.sharedMesh = mesh;
            if (arm.sharedMaterial != viewMaterial) arm.sharedMaterial = viewMaterial;
        }

        void PlaceCabinArm(MeshRenderer arm, Transform forearm, Transform hand, Transform control, float side)
        {
            Vector3 elbow = forearm.position;
            Vector3 palm = control != null ? control.position : hand.position - hand.up * handLength;
            Vector3 axis = control != null ? (control.parent != null ? control.parent.up : control.up) : transform.TransformDirection(new Vector3(-side * 0.8f, 0.6f, 0f));
            Vector3 reach = (palm - elbow).normalized;
            var back = new Vector3(CharacterLook.viewElbow.x * side, CharacterLook.viewElbow.y, CharacterLook.viewElbow.z);
            Quaternion frame = Quaternion.LookRotation(reach, axis) * Quaternion.Inverse(Quaternion.LookRotation(-back, Vector3.up));
            float size = cabinArmScale * heightScale;
            Transform body = arm.transform;
            body.SetPositionAndRotation(palm - frame * (new Vector3(cabinPalm.x * side, cabinPalm.y, cabinPalm.z) * size), frame);
            Vector3 parent = transform.lossyScale;
            body.localScale = new Vector3((mirrored ? -size : size) / parent.x, size / parent.y, size / parent.z);
        }
    }
}
