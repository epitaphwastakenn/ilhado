using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CharacterGasMask
    {
        const string model = "JOGADOR/mascara_vestida";
        static readonly string[] pieces = { "rosto", "correias", "correias_baixas", "focinho", "filtro_esquerdo", "filtro_direito" };

        public static int count => pieces.Length;

        public static Mesh Build(int index, Matrix4x4[] bindposes)
        {
            var points = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();
            foreach (BlenderPart part in BlenderModel.Load(model).parts)
            {
                string[] fields = part.name.Split(';');
                if (fields[0] != pieces[index]) continue;
                Vector2 uv = CharacterLook.Uv(SlotOf(fields[1]));
                int start = points.Count;
                for (int i = 0; i < part.points.Length; i++)
                {
                    points.Add(part.points[i] + part.pivot);
                    normals.Add(part.normals[i].normalized);
                    uvs.Add(uv);
                }
                foreach (int corner in part.triangles) triangles.Add(start + corner);
            }
            if (triangles.Count == 0) throw new System.InvalidOperationException("[Builder] Máscara de gás sem a peça " + pieces[index]);
            var skin = new BoneWeight[points.Count];
            for (int i = 0; i < skin.Length; i++) skin[i] = new BoneWeight { boneIndex0 = CharacterBody.head, weight0 = 1f };
            var mesh = new Mesh { name = "MascaraGas_" + pieces[index] };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.boneWeights = skin;
            mesh.bindposes = bindposes;
            return mesh;
        }

        static int SlotOf(string name)
        {
            FieldInfo field = typeof(CharacterLook).GetField(name, BindingFlags.Public | BindingFlags.Static);
            if (field == null) throw new System.ArgumentException("[Builder] Cor de personagem inexistente: " + name);
            return (int)field.GetValue(null);
        }
    }
}
