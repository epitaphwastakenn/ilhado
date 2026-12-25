using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CharacterWardrobe
    {
        const string model = BlenderModel.folder + "/CORPO/roupas.bytes";
        const float crease = 50f;

        static readonly Action<Sculpt, float>[] shoes =
        {
            CharacterShoes.Sneaker,
            CharacterShoes.Sandal,
            CharacterShoes.Boot,
            CharacterShoes.CombatBoot,
            CharacterShoes.DarkSneaker,
            CharacterShoes.DressShoe,
            CharacterShoes.WorkBoot,
            CharacterShoes.Sneaker,
            CharacterShoes.BuckleShoe
        };

        public static void Collect(Matrix4x4[] bindposes, Action<CharacterPartGroup, int, Mesh> add)
        {
            if (!File.Exists(model)) throw new FileNotFoundException("Modelo ausente: " + model);
            byte[] data = File.ReadAllBytes(model);
            using var reader = new BinaryReader(new MemoryStream(data, false));
            int count = reader.ReadInt32();
            for (int i = 0; i < count; i++)
            {
                var group = (CharacterPartGroup)reader.ReadByte();
                int variant = reader.ReadByte();
                int vertices = reader.ReadInt32();
                int corners = reader.ReadInt32();
                add(group, variant, Read(data, reader.ReadInt32(), vertices, corners, group, variant, bindposes));
            }
        }

        static Mesh Read(byte[] data, int offset, int vertices, int corners, CharacterPartGroup group, int variant, Matrix4x4[] bindposes)
        {
            using var reader = new BinaryReader(new MemoryStream(data, offset, vertices * CharacterLibrary.vertexBytes + corners * 2, false));
            var points = new List<Vector3>(vertices);
            var normals = new List<Vector3>(vertices);
            var uvs = new List<Vector2>(vertices);
            var skin = new List<BoneWeight>(vertices);
            var triangles = new List<int>(corners);
            for (int i = 0; i < vertices; i++)
            {
                points.Add(new Vector3(reader.ReadInt16(), reader.ReadInt16(), reader.ReadInt16()) / CharacterLibrary.positionScale);
                normals.Add(new Vector3(reader.ReadSByte(), reader.ReadSByte(), reader.ReadSByte()).normalized);
                uvs.Add(new Vector2(reader.ReadUInt16(), reader.ReadUInt16()) / 65535f);
                skin.Add(new BoneWeight { boneIndex0 = reader.ReadByte(), boneIndex1 = reader.ReadByte(), boneIndex2 = reader.ReadByte(), boneIndex3 = reader.ReadByte(), weight0 = reader.ReadByte() / 255f, weight1 = reader.ReadByte() / 255f, weight2 = reader.ReadByte() / 255f, weight3 = reader.ReadByte() / 255f });
            }
            for (int i = 0; i < corners; i++) triangles.Add(reader.ReadUInt16());
            if (group == CharacterPartGroup.Pants) AddShoes(variant % CharacterGarments.covered, bindposes, points, normals, uvs, skin, triangles);
            var mesh = new Mesh { name = group + variant.ToString() };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.boneWeights = skin.ToArray();
            mesh.bindposes = bindposes;
            return mesh;
        }

        static void AddShoes(
            int pants,
            Matrix4x4[] bindposes,
            List<Vector3> points,
            List<Vector3> normals,
            List<Vector2> uvs,
            List<BoneWeight> skin,
            List<int> triangles
        )
        {
            var sculpt = new Sculpt();
            for (int side = -1; side <= 1; side += 2) shoes[pants](sculpt, side);
            Mesh pair = sculpt.ToMesh("Calcado", bindposes, true, crease);
            int start = points.Count;
            points.AddRange(pair.vertices);
            normals.AddRange(pair.normals);
            uvs.AddRange(pair.uv);
            skin.AddRange(pair.boneWeights);
            foreach (int corner in pair.triangles) triangles.Add(start + corner);
            UnityEngine.Object.DestroyImmediate(pair);
        }
    }
}
