using UnityEngine;

namespace Ilhado
{
    public partial class WeaponController
    {
        bool viewsRod => IsOwner && cameraRig != null && cameraRig.isActive && !cameraRig.isThirdPerson && viewModel != null && viewModel.weaponFilter != null;

        void UpdateRod(float dt, float time, bool blocked) => FishingRod.Tick(player, dt, blocked || time < drawUntil);

        public MeshFilter RodFilter(out bool viewed)
        {
            viewed = viewsRod;
            return viewed ? viewModel.weaponFilter : player != null && player.model != null ? player.model.heldFilter : null;
        }

        public Vector3 RodPointFromView(Vector3 point) => cameraRig != null && cameraRig.worldCamera != null ? ProjectFromView(point, cameraRig.worldCamera) : point;

        public Vector3 RodPointToView(MeshFilter filter, Vector3 point)
        {
            if (!viewsRod || filter != viewModel.weaponFilter || cameraRig.worldCamera == null) return point;
            Transform aim = cameraRig.worldCamera.transform;
            Vector3 local = aim.InverseTransformPoint(point);
            float modelFov = cameraRig.viewModelCamera != null ? cameraRig.viewModelCamera.fieldOfView : viewModelFov;
            float ratio = HalfTangent(modelFov) / HalfTangent(cameraRig.worldCamera.fieldOfView);
            return aim.TransformPoint(new Vector3(local.x * ratio, local.y * ratio, local.z));
        }
    }
}
