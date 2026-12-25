using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CharacterPartsBuilder
    {
        const float bodyCrease = 50f;
        const float skinCrease = 84f;
        const float viewCrease = 55f;

        sealed class Piece
        {
            public CharacterPartGroup group;
            public int variant;
            public Mesh mesh;
        }

        public static byte[] Serialize(out string summary)
        {
            List<Piece> pieces = Collect();
            var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);
            writer.Write(CharacterLibrary.magic);
            WriteTable(writer, CharacterTraits.CountOf(Trait.Ears), CharacterAccessories.LobeOffset);
            WriteTable(writer, CharacterTraits.CountOf(Trait.Nose), nose => CharacterAccessories.NoseOffset(nose, false));
            WriteTable(writer, CharacterTraits.CountOf(Trait.Nose), nose => CharacterAccessories.NoseOffset(nose, true));
            writer.Write(pieces.Count);
            int offset = (int)stream.Length + pieces.Count * 14;
            int triangles = 0;
            foreach (Piece piece in pieces)
            {
                int vertices = piece.mesh.vertices.Length;
                int indices = piece.mesh.triangles.Length;
                if (vertices > 65535) throw new InvalidOperationException("[Builder] Peça grande demais: " + piece.group + piece.variant);
                writer.Write((byte)piece.group);
                writer.Write((byte)piece.variant);
                writer.Write(vertices);
                writer.Write(indices);
                writer.Write(offset);
                offset += vertices * CharacterLibrary.vertexBytes + indices * 2;
                triangles += indices / 3;
            }
            foreach (Piece piece in pieces) WritePiece(writer, piece);
            writer.Flush();
            summary = pieces.Count + " peças, " + triangles + " triângulos, " + stream.Length / 1024 + " KB";
            return stream.ToArray();
        }

        static void WriteTable(BinaryWriter writer, int count, Func<int, Vector3> value)
        {
            writer.Write(count);
            for (int i = 0; i < count; i++)
            {
                Vector3 v = value(i);
                writer.Write(v.x);
                writer.Write(v.y);
                writer.Write(v.z);
            }
        }

        static void WritePiece(BinaryWriter writer, Piece piece)
        {
            Vector3[] positions = piece.mesh.vertices;
            Vector3[] normals = piece.mesh.normals;
            Vector2[] uvs = piece.mesh.uv;
            BoneWeight[] skin = piece.mesh.boneWeights;
            for (int i = 0; i < positions.Length; i++)
            {
                Vector3 p = positions[i];
                if (float.IsNaN(p.x) || float.IsNaN(p.y) || float.IsNaN(p.z)) throw new InvalidOperationException("[Builder] Vértice inválido em " + piece.group + piece.variant);
                if (normals[i].sqrMagnitude < 0.5f) throw new InvalidOperationException("[Builder] Normal inválida em " + piece.group + piece.variant + " " + p);
                writer.Write((short)Mathf.RoundToInt(p.x * CharacterLibrary.positionScale));
                writer.Write((short)Mathf.RoundToInt(p.y * CharacterLibrary.positionScale));
                writer.Write((short)Mathf.RoundToInt(p.z * CharacterLibrary.positionScale));
                writer.Write((sbyte)Mathf.RoundToInt(normals[i].x * 127f));
                writer.Write((sbyte)Mathf.RoundToInt(normals[i].y * 127f));
                writer.Write((sbyte)Mathf.RoundToInt(normals[i].z * 127f));
                writer.Write((ushort)Mathf.RoundToInt(Mathf.Clamp01(uvs[i].x) * 65535f));
                writer.Write((ushort)Mathf.RoundToInt(Mathf.Clamp01(uvs[i].y) * 65535f));
                BoneWeight w = skin.Length > i ? skin[i] : new BoneWeight { weight0 = 1f };
                writer.Write((byte)w.boneIndex0);
                writer.Write((byte)w.boneIndex1);
                writer.Write((byte)w.boneIndex2);
                writer.Write((byte)w.boneIndex3);
                writer.Write((byte)Mathf.RoundToInt(w.weight0 * 255f));
                writer.Write((byte)Mathf.RoundToInt(w.weight1 * 255f));
                writer.Write((byte)Mathf.RoundToInt(w.weight2 * 255f));
                writer.Write((byte)Mathf.RoundToInt(w.weight3 * 255f));
            }
            foreach (int index in piece.mesh.triangles) writer.Write((ushort)index);
        }

        static List<Piece> Collect()
        {
            var pieces = new List<Piece>();
            Matrix4x4[] bindposes = CharacterBody.Bindposes();

            void Put(CharacterPartGroup group, int variant, Action<Sculpt> build, float crease = bodyCrease)
            {
                var sculpt = new Sculpt();
                build(sculpt);
                if (sculpt.triangleCount == 0) return;
                pieces.Add(new Piece { group = group, variant = variant, mesh = sculpt.ToMesh(group + variant.ToString(), bindposes, true, crease) });
            }

            void Each(CharacterPartGroup group, int from, int count, Action<Sculpt, int> build, float crease = bodyCrease)
            {
                for (int i = from; i < count; i++)
                {
                    int variant = i;
                    Put(group, variant, s => build(s, variant), crease);
                }
            }

            Put(CharacterPartGroup.Body, 0, CharacterBody.Build, skinCrease);
            Put(CharacterPartGroup.FootRight, 0, s => CharacterBody.BuildFoot(s, false, 1f));
            Put(CharacterPartGroup.FootLeft, 0, s => CharacterBody.BuildFoot(s, false, -1f));
            Put(CharacterPartGroup.SockRight, 0, s => CharacterBody.BuildFoot(s, true, 1f));
            Put(CharacterPartGroup.SockLeft, 0, s => CharacterBody.BuildFoot(s, true, -1f));
            Each(CharacterPartGroup.EyeRight, 0, CharacterTraits.CountOf(Trait.Eyes), (s, i) => CharacterFace.BuildEye(s, i, 1f));
            Each(CharacterPartGroup.EyeLeft, 0, CharacterTraits.CountOf(Trait.Eyes), (s, i) => CharacterFace.BuildEye(s, i, -1f));
            Each(CharacterPartGroup.Brows, 0, CharacterTraits.CountOf(Trait.Brows), CharacterFace.BuildBrows);
            Each(CharacterPartGroup.Nose, 0, CharacterTraits.CountOf(Trait.Nose), CharacterFace.BuildNose);
            Each(CharacterPartGroup.Mouth, 0, CharacterTraits.CountOf(Trait.Mouth), CharacterFace.BuildMouth);
            Each(CharacterPartGroup.Ears, 0, CharacterTraits.CountOf(Trait.Ears), (s, i) => CharacterFace.BuildEars(s, i, false));
            Each(CharacterPartGroup.EarsUnderHat, 0, CharacterTraits.CountOf(Trait.Ears), (s, i) => CharacterFace.BuildEars(s, i, true));
            Each(CharacterPartGroup.Hair, 1, CharacterTraits.CountOf(Trait.Hair), (s, i) => CharacterHair.Build(s, i, false));
            Each(CharacterPartGroup.HairUnderHat, 1, CharacterTraits.CountOf(Trait.Hair), (s, i) => CharacterHair.Build(s, i, true));
            Each(CharacterPartGroup.HairUnderFlaps, 1, CharacterTraits.CountOf(Trait.Hair), (s, i) => CharacterHair.Build(s, i, true, true));
            Each(CharacterPartGroup.CosmeticHair, 1, CharacterSpecialHair.styleCount + 1, (s, i) => CharacterSpecialHair.Build(s, i, false));
            Each(CharacterPartGroup.CosmeticHairUnderHat, 1, CharacterSpecialHair.styleCount + 1, (s, i) => CharacterSpecialHair.Build(s, i, true));
            Each(CharacterPartGroup.Beard, 1, CharacterTraits.CountOf(Trait.Beard), (s, i) => CharacterHair.BuildBeard(s, i));
            Each(CharacterPartGroup.BeardUnderCloth, 1, CharacterTraits.CountOf(Trait.Beard), (s, i) => CharacterHair.BuildBeard(s, i, 1));
            Each(CharacterPartGroup.BeardUnderGas, 1, CharacterTraits.CountOf(Trait.Beard), (s, i) => CharacterHair.BuildBeard(s, i, 2));
            Each(CharacterPartGroup.Underwear, 0, CharacterTraits.CountOf(Trait.Underwear), CharacterAccessories.BuildUnderwear);
            Each(CharacterPartGroup.Earrings, 1, CharacterTraits.CountOf(Trait.Earrings), CharacterAccessories.BuildEarrings);
            Each(CharacterPartGroup.Piercing, 1, CharacterTraits.CountOf(Trait.Piercing), CharacterAccessories.BuildPiercing);
            Each(CharacterPartGroup.FaceGear, 1, CharacterTraits.CountOf(Trait.FaceGear), CharacterAccessories.BuildFaceGear);
            Each(CharacterPartGroup.Necklace, 1, CharacterTraits.CountOf(Trait.Necklace), CharacterAccessories.BuildNecklace);
            Each(CharacterPartGroup.WristRight, 1, CharacterTraits.CountOf(Trait.WristRight), (s, i) => CharacterAccessories.BuildWrist(s, i, CharacterAccessories.BodyArm(1f)));
            Each(CharacterPartGroup.WristLeft, 1, CharacterTraits.CountOf(Trait.WristLeft), (s, i) => CharacterAccessories.BuildWrist(s, i, CharacterAccessories.BodyArm(-1f)));
            Each(CharacterPartGroup.Ring, 1, CharacterTraits.CountOf(Trait.Ring), CharacterAccessories.BuildBodyRing);
            CharacterWardrobe.Collect(bindposes, (group, variant, mesh) => pieces.Add(new Piece { group = group, variant = variant, mesh = mesh }));
            Each(CharacterPartGroup.Shirt, CharacterGarments.costume, CharacterGarments.costume + CharacterClothes.costumeShirts, (s, i) => CharacterClothes.BuildCostumeShirt(s, i - CharacterGarments.costume));
            Each(CharacterPartGroup.Pants, CharacterGarments.costume, CharacterGarments.costume + CharacterClothes.costumePants, (s, i) => CharacterClothes.BuildCostumePants(s, i - CharacterGarments.costume));
            CharacterGearModels.Collect(bindposes, (group, variant, mesh) => pieces.Add(new Piece { group = group, variant = variant, mesh = mesh }), (group, variant, build) => Put(group, variant, build));
            for (int i = 0; i < CharacterGasMask.count; i++) pieces.Add(new Piece { group = CharacterPartGroup.Mask, variant = i + 1, mesh = CharacterGasMask.Build(i, bindposes) });
            Put(CharacterPartGroup.ViewArmRight, 0, s => CharacterArms.BuildArm(s, 1f), viewCrease);
            Put(CharacterPartGroup.ViewArmLeft, 0, s => CharacterArms.BuildArm(s, -1f), viewCrease);
            Each(CharacterPartGroup.ViewWristRight, 1, CharacterTraits.CountOf(Trait.WristRight), (s, i) => CharacterAccessories.BuildWrist(s, i, CharacterArms.Frame(1f)), viewCrease);
            Each(CharacterPartGroup.ViewWristLeft, 1, CharacterTraits.CountOf(Trait.WristLeft), (s, i) => CharacterAccessories.BuildWrist(s, i, CharacterArms.Frame(-1f)), viewCrease);
            foreach (OutfitMesh outfit in CharacterOutfits.Load(bindposes)) pieces.Add(new Piece { group = outfit.group, variant = outfit.variant, mesh = outfit.mesh });
            return pieces;
        }
    }
}
