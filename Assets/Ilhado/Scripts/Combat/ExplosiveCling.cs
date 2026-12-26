using UnityEngine;

namespace Ilhado
{
    public partial class Explosive
    {
        Transform clung;
        Vector3 clungPoint;
        Quaternion clungTurn;

        void Cling(Collider surface)
        {
            if (surface == null || surface.GetComponentInParent<BossBase>() == null) return;
            clung = surface.transform;
            clungPoint = clung.InverseTransformPoint(transform.position);
            clungTurn = Quaternion.Inverse(clung.rotation) * transform.rotation;
        }

        void LateUpdate()
        {
            if (clung == null || !IsServer || !IsSpawned || state.Value != stuck) return;
            transform.SetPositionAndRotation(clung.TransformPoint(clungPoint), clung.rotation * clungTurn);
        }
    }
}
