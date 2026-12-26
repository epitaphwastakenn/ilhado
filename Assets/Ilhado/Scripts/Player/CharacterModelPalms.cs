using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class CharacterAssembly
    {
        void GlovePalm(int glove)
        {
            if (glove < 0) return;
            Vector2 skin = CharacterLook.Uv(CharacterLook.skin);
            Vector2 nail = CharacterLook.Uv(CharacterLook.nail);
            Vector2 cloth = CharacterLook.Uv(glove);
            for (int i = 0; i < vertexCount; i++)
            {
                if ((uvs[i] - skin).sqrMagnitude < 1e-7f || (uvs[i] - nail).sqrMagnitude < 1e-7f) uvs[i] = cloth;
            }
        }

        public Mesh ToPalm(string name, int side, Bounds bounds)
        {
            var corners = new List<int>(indexCount);
            for (int i = 0; i < indexCount; i++) corners.Add(indices[i]);
            var mesh = new Mesh { name = name };
            mesh.SetVertices(positions, 0, vertexCount);
            mesh.SetNormals(normals, 0, vertexCount);
            mesh.SetUVs(0, uvs, 0, vertexCount);
            mesh.SetTriangles(corners, 0);
            MeleeHand.Joint(mesh, new System.ArraySegment<Vector3>(positions, 0, vertexCount), side, viewArmCount);
            mesh.bounds = bounds;
            mesh.UploadMeshData(true);
            return mesh;
        }
    }

    public partial class CharacterModel
    {
        readonly Mesh[] palmMeshes = new Mesh[4];

        public Mesh ViewPalm(int side, int shape) => shape > 0 ? palmMeshes[(side > 0 ? 0 : 2) + Mathf.Min(shape, 2) - 1] : null;

        void TakePalms(CharacterTailor.Order order)
        {
            DropPalms();
            for (int i = 0; i < palmMeshes.Length; i++)
            {
                CharacterAssembly palm = order.palms[mirrored ? (i + 2) % 4 : i];
                if (palm != null && palm.vertexCount > 0) palmMeshes[i] = (mirrored ? palm.Flipped() : palm).ToPalm("MaoAberta" + i, i < 2 ? 1 : -1, viewBounds);
            }
        }

        void DropPalms()
        {
            for (int i = 0; i < palmMeshes.Length; i++)
            {
                Discard(palmMeshes[i]);
                palmMeshes[i] = null;
            }
        }
    }
}
