using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public sealed partial class MeleeHand
    {
        const float paintShrink = 0.514f;

        static readonly Dictionary<int, Mesh> meshes = new Dictionary<int, Mesh>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ForgetMeshes()
        {
            foreach (Mesh mesh in meshes.Values) if (mesh != null) Object.Destroy(mesh);
            meshes.Clear();
        }

        public static Mesh Mesh(float handle, int side, bool mirrored)
        {
            int key = Mathf.RoundToInt(handle * 10000f) * 4 + (side > 0 ? 1 : 0) + (mirrored ? 2 : 0);
            if (meshes.TryGetValue(key, out Mesh known) && known != null) return known;
            var hand = new MeleeHand(handle, side);
            var uvs = new List<Vector2>(hand.points.Count);
            foreach (Vector3 point in hand.points) uvs.Add(Paint(point, side, mirrored));
            var mesh = new Mesh { name = "Punho" };
            mesh.SetVertices(hand.points);
            mesh.SetNormals(hand.normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(hand.corners, 0);
            Joint(mesh, hand.points, side, int.MaxValue);
            mesh.UploadMeshData(true);
            meshes[key] = mesh;
            return mesh;
        }

        public static void Joint(Mesh mesh, IReadOnlyList<Vector3> points, int side, int cloth)
        {
            var weights = new BoneWeight[points.Count];
            for (int i = 0; i < weights.Length; i++)
            {
                float bend = Bend(points[i], side, i >= cloth);
                weights[i] = new BoneWeight { boneIndex0 = 0, boneIndex1 = 1, weight0 = 1f - bend, weight1 = bend };
            }
            Vector3 wrist = CharacterLook.viewWrist;
            wrist.x *= side;
            mesh.boneWeights = weights;
            mesh.bindposes = new[] { Matrix4x4.identity, Matrix4x4.Translate(-wrist) };
        }

        static Vector2 Paint(Vector3 point, int side, bool mirrored)
        {
            int drawn = mirrored ? -side : side;
            if (mirrored) point.x = -point.x;
            Vector3 wrist = CharacterLook.viewWrist;
            Vector3 elbow = CharacterLook.viewElbow.normalized;
            wrist.x *= drawn;
            elbow.x *= drawn;
            float along = Vector3.Dot(point - wrist, elbow);
            Vector3 center = along > 0f ? wrist + elbow * along : new Vector3(wrist.x * 0.5f, 0f, point.z);
            Vector3 away = point - center;
            Vector3 across = Vector3.Cross(elbow, Vector3.up);
            var coord = new Vector2(Mathf.Atan2(Vector3.Dot(away, across), away.y) / (Mathf.PI * 2f), (along > 0f ? along : wrist.z - point.z) / paintShrink);
            return CharacterLook.MappedUv(drawn > 0 ? CharacterLook.viewArmRight : CharacterLook.viewArmLeft, coord);
        }
    }

    public sealed partial class CharacterAssembly
    {
        int viewArmCount;

        public Mesh ToSleeve(string name, int side, Bounds bounds)
        {
            var kept = new List<int>(indexCount);
            for (int i = 0; i < indexCount; i += 3)
            {
                bool fist = false;
                for (int k = 0; k < 3; k++) fist |= indices[i + k] < viewArmCount && MeleeHand.Fist(positions[indices[i + k]], side);
                if (fist) continue;
                for (int k = 0; k < 3; k++) kept.Add(indices[i + k]);
            }
            var mesh = new Mesh { name = name };
            mesh.SetVertices(positions, 0, vertexCount);
            mesh.SetNormals(normals, 0, vertexCount);
            mesh.SetUVs(0, uvs, 0, vertexCount);
            mesh.SetTriangles(kept, 0);
            MeleeHand.Joint(mesh, new System.ArraySegment<Vector3>(positions, 0, vertexCount), side, viewArmCount);
            mesh.bounds = bounds;
            mesh.UploadMeshData(true);
            return mesh;
        }
    }
}
