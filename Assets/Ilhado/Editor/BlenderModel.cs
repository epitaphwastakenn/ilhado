using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public sealed class BlenderPart
    {
        public string name;
        public string parent;
        public Vector3 pivot;
        public Vector3[] points = new Vector3[0];
        public Vector3[] normals = new Vector3[0];
        public Vector2[] uvs = new Vector2[0];
        public int[] triangles = new int[0];
        public string[] bones = new string[0];
        public BoneWeight[] weights = new BoneWeight[0];

        public Mesh ToMesh(string meshName)
        {
            var mesh = new Mesh { name = meshName, indexFormat = points.Length > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            if (weights.Length > 0) mesh.boneWeights = weights;
            mesh.RecalculateBounds();
            return mesh;
        }

        public void AddTo(MeshKit kit, Vector3 offset) => kit.Weave(points, normals, uvs, triangles, offset);
    }

    public sealed class BlenderModel
    {
        public const string folder = "Assets/Ilhado/Modelos";

        public readonly List<BlenderPart> parts = new List<BlenderPart>();

        public BlenderPart Part(string name)
        {
            BlenderPart found = parts.Find(part => part.name == name);
            if (found == null) throw new System.ArgumentException("Peça ausente no modelo: " + name);
            return found;
        }

        public bool Has(string name) => parts.Exists(part => part.name == name);

        public void AddTo(MeshKit kit)
        {
            foreach (BlenderPart part in parts) part.AddTo(kit, part.pivot);
        }

        public static BlenderModel Load(string name)
        {
            string path = folder + "/" + name + ".bytes";
            if (!File.Exists(path)) throw new FileNotFoundException("Modelo ausente: " + path);
            var model = new BlenderModel();
            using (var reader = new BinaryReader(File.OpenRead(path)))
            {
                string mark = Encoding.ASCII.GetString(reader.ReadBytes(4));
                int version = reader.ReadInt32();
                if (mark != "ILHM" || version < 1 || version > 2) throw new InvalidDataException("Modelo inválido: " + path);
                int count = reader.ReadInt32();
                for (int i = 0; i < count; i++) model.parts.Add(ReadPart(reader, version == 2));
            }
            return model;
        }

        static BlenderPart ReadPart(BinaryReader reader, bool painted)
        {
            var part = new BlenderPart { name = ReadText(reader), parent = ReadText(reader), pivot = ReadPoint(reader) };
            int pointCount = reader.ReadInt32();
            int cornerCount = reader.ReadInt32();
            int colorCount = reader.ReadInt32();
            int boneCount = reader.ReadInt32();
            var colors = new Vector2[colorCount];
            for (int i = 0; i < colorCount; i++) colors[i] = Palette.Uv((Swatch)System.Enum.Parse(typeof(Swatch), ReadText(reader)));
            part.bones = new string[boneCount];
            for (int i = 0; i < boneCount; i++) part.bones[i] = ReadText(reader);
            part.points = new Vector3[pointCount];
            part.normals = new Vector3[pointCount];
            part.uvs = new Vector2[pointCount];
            for (int i = 0; i < pointCount; i++)
            {
                part.points[i] = ReadPoint(reader);
                part.normals[i] = ReadPoint(reader);
                part.uvs[i] = painted ? new Vector2(reader.ReadSingle(), reader.ReadSingle()) : colors[reader.ReadInt32()];
            }
            part.triangles = new int[cornerCount];
            for (int i = 0; i < cornerCount; i++) part.triangles[i] = reader.ReadInt32();
            FaceOutwards(part);
            if (boneCount == 0) return part;
            part.weights = new BoneWeight[pointCount];
            for (int i = 0; i < pointCount; i++)
            {
                part.weights[i] = new BoneWeight { boneIndex0 = reader.ReadInt32(), boneIndex1 = reader.ReadInt32(), boneIndex2 = reader.ReadInt32(), boneIndex3 = reader.ReadInt32(), weight0 = reader.ReadSingle(), weight1 = reader.ReadSingle(), weight2 = reader.ReadSingle(), weight3 = reader.ReadSingle() };
            }
            return part;
        }

        static void FaceOutwards(BlenderPart part)
        {
            for (int i = 0; i + 2 < part.triangles.Length; i += 3)
            {
                int a = part.triangles[i], b = part.triangles[i + 1], c = part.triangles[i + 2];
                Vector3 side = Vector3.Cross(part.points[b] - part.points[a], part.points[c] - part.points[a]);
                if (Vector3.Dot(side, part.normals[a] + part.normals[b] + part.normals[c]) >= 0f) continue;
                part.triangles[i + 1] = c;
                part.triangles[i + 2] = b;
            }
        }

        static Vector3 ReadPoint(BinaryReader reader) => new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());

        static string ReadText(BinaryReader reader) => Encoding.UTF8.GetString(reader.ReadBytes(reader.ReadInt32()));
    }
}
