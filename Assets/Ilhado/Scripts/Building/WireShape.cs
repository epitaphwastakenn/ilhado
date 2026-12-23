using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class WireShape : MonoBehaviour
    {
        const float probe = 1.15f;
        const float steepest = 34f;

        public GameObject onGround;
        public GameObject onWall;
        public Transform tilt;
        public Transform[] coils = new Transform[0];

        static readonly RaycastHit[] hits = new RaycastHit[12];

        public bool isWall { get; private set; }

        public void Show(bool wall)
        {
            isWall = wall;
            if (onGround != null && onGround.activeSelf == wall) onGround.SetActive(!wall);
            if (onWall != null && onWall.activeSelf != wall) onWall.SetActive(wall);
            if (tilt != null) tilt.localRotation = wall ? Quaternion.identity : Quaternion.Euler(0f, 0f, Slope());
        }

        float Slope()
        {
            Transform root = transform;
            if (!Height(root.position + root.right * probe, out float right) || !Height(root.position - root.right * probe, out float left)) return 0f;
            return Mathf.Clamp(Mathf.Atan2(right - left, probe * 2f) * Mathf.Rad2Deg, -steepest, steepest);
        }

        bool Height(Vector3 point, out float height)
        {
            height = 0f;
            int count = Physics.RaycastNonAlloc(point + Vector3.up * 1.1f, Vector3.down, hits, 2.4f, Layers.groundMask, QueryTriggerInteraction.Ignore);
            float closest = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                if (hits[i].distance >= closest || hits[i].collider.transform.IsChildOf(transform)) continue;
                StructurePiece piece = hits[i].collider.GetComponentInParent<StructurePiece>();
                if (piece != null && piece.kind == PieceKind.Placeable) continue;
                closest = hits[i].distance;
                height = hits[i].point.y;
            }
            return closest < float.MaxValue;
        }
    }
}
