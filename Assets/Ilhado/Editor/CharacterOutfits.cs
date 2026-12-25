using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public struct OutfitMesh
    {
        public CharacterPartGroup group;
        public int variant;
        public Mesh mesh;
    }

    public static class CharacterOutfits
    {
        const string path = BlenderModel.folder + "/COSM/trajes.bytes";
        static readonly CharacterPartGroup[] groups = { CharacterPartGroup.CosmeticOutfit, CharacterPartGroup.ViewSleeveRight, CharacterPartGroup.ViewSleeveLeft };

        public static List<OutfitMesh> Load(Matrix4x4[] bindposes)
        {
            var outfits = new List<OutfitMesh>();
            using var reader = new BinaryReader(File.OpenRead(path));
            if (Encoding.ASCII.GetString(reader.ReadBytes(4)) != "ITRJ") throw new InvalidDataException("[Builder] Arquivo de trajes inválido: " + path);
            var tones = new Vector2[reader.ReadInt32()];
            for (int i = 0; i < tones.Length; i++) tones[i] = CharacterLook.Uv(SlotOf(Encoding.UTF8.GetString(reader.ReadBytes(reader.ReadInt32()))));
            int count = reader.ReadInt32();
            for (int i = 0; i < count; i++)
            {
                CharacterPartGroup group = groups[reader.ReadByte()];
                int variant = reader.ReadByte();
                outfits.Add(new OutfitMesh { group = group, variant = variant, mesh = ReadMesh(reader, tones, bindposes, group + variant.ToString()) });
            }
            return outfits;
        }

        static Mesh ReadMesh(BinaryReader reader, Vector2[] tones, Matrix4x4[] bindposes, string name)
        {
            var points = new Vector3[reader.ReadInt32()];
            var corners = new int[reader.ReadInt32()];
            var normals = new Vector3[points.Length];
            var uvs = new Vector2[points.Length];
            var skin = new BoneWeight[points.Length];
            for (int i = 0; i < points.Length; i++)
            {
                points[i] = new Vector3(reader.ReadInt16(), reader.ReadInt16(), reader.ReadInt16()) / CharacterLibrary.positionScale;
                normals[i] = new Vector3(reader.ReadSByte(), reader.ReadSByte(), reader.ReadSByte()).normalized;
                uvs[i] = tones[reader.ReadByte()];
                skin[i] = new BoneWeight { boneIndex0 = reader.ReadByte(), boneIndex1 = reader.ReadByte(), boneIndex2 = reader.ReadByte(), boneIndex3 = reader.ReadByte(), weight0 = reader.ReadByte() / 255f, weight1 = reader.ReadByte() / 255f, weight2 = reader.ReadByte() / 255f, weight3 = reader.ReadByte() / 255f };
            }
            for (int i = 0; i < corners.Length; i++) corners[i] = reader.ReadUInt16();
            var mesh = new Mesh { name = name };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(corners, 0);
            mesh.boneWeights = skin;
            mesh.bindposes = bindposes;
            return mesh;
        }

        static int SlotOf(string name)
        {
            FieldInfo field = typeof(CharacterLook).GetField(name, BindingFlags.Public | BindingFlags.Static);
            if (field == null) throw new ArgumentException("[Builder] Cor de personagem inexistente: " + name);
            return (int)field.GetValue(null);
        }
    }
}
