using UnityEngine;

namespace Ilhado
{
    public partial class VehicleBoat
    {
        const float guardRise = 0.7f;
        const float guardGirth = 0.06f;

        void RaiseGuards()
        {
            if (!spec.deck || hull == null) return;
            MeshCollider[] parts = hull.GetComponentsInChildren<MeshCollider>(true);
            for (int i = 0; i < parts.Length; i++)
            {
                Mesh mesh = parts[i].sharedMesh;
                if (mesh == null || !parts[i].name.StartsWith("Borda")) continue;
                Bounds edge = mesh.bounds;
                if (edge.max.y < spec.board - 0.05f) continue;
                bool cross = Mathf.Abs(edge.center.x) < 0.02f;
                float side = Mathf.Sign(edge.center.x);
                float outer = side > 0f ? edge.max.x : edge.min.x;
                Vector3 center = cross ? new Vector3(0f, edge.max.y, edge.min.z + guardGirth * 0.5f) : new Vector3(outer - side * guardGirth * 0.5f, edge.max.y, edge.center.z);
                Guard(center, cross ? new Vector3(edge.size.x, 0f, guardGirth) : new Vector3(guardGirth, 0f, edge.size.z));
            }
            if (!isSail || parts.Length == 0) return;
            for (int side = -1; side <= 1; side += 2)
            {
                Guard(new Vector3(side * 1.07f, 1.03f, -4.04f), new Vector3(guardGirth, 0f, 0.5f));
                Guard(new Vector3(side * 0.65f, 1.28f, 3.95f), new Vector3(guardGirth, 0f, 0.85f));
            }
            Guard(new Vector3(0f, 1.03f, -4.25f), new Vector3(2.2f, 0f, guardGirth));
            Guard(new Vector3(0f, 1.28f, 4.34f), new Vector3(1.3f, 0f, guardGirth));
        }

        void Guard(Vector3 foot, Vector3 size)
        {
            var holder = new GameObject("Guarda") { layer = Layers.stage };
            holder.transform.SetParent(hull.transform, false);
            var wall = holder.AddComponent<BoxCollider>();
            wall.center = foot + Vector3.up * (guardRise * 0.5f - 0.05f);
            wall.size = new Vector3(size.x, guardRise, size.z);
        }
    }
}
