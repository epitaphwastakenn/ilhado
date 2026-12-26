using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    [Serializable]
    public class SprigLight
    {
        public float raio;
        public float forca;
        public int tom;
    }

    [Serializable]
    public class SprigHalo
    {
        public float x;
        public float y;
        public float z;
        public float raio;
        public float forca;
        public int tom;
    }

    [Serializable]
    public class SprigInfo
    {
        public float altura;
        public float tronco;
        public float copa;
        public float vao;
        public float comprimento;
        public SprigLight luz = new SprigLight();
        public SprigHalo[] halos = new SprigHalo[0];
    }

    public sealed class AbismoSprigModel
    {
        public const string folder = "Assets/Ilhado/Modelos/ABISMOFLORA";
        const float lookScale = 40000f;
        const int version = 2;

        public string name;
        public SprigInfo info;
        public readonly Dictionary<string, Mesh> parts = new Dictionary<string, Mesh>();
        public readonly List<Mesh> hulls = new List<Mesh>();
        public Mesh shell;

        public static AbismoSprigModel Load(string name)
        {
            string path = folder + "/" + name + ".bytes";
            if (!File.Exists(path)) return null;
            var model = new AbismoSprigModel { name = name };
            using (var reader = new BinaryReader(File.OpenRead(path)))
            {
                if (Encoding.ASCII.GetString(reader.ReadBytes(4)) != "ABFL" || reader.ReadInt32() != version)
                {
                    Debug.LogWarning("[Builder] Modelo de flora em formato antigo, ignorado: " + path);
                    return null;
                }
                model.info = JsonUtility.FromJson<SprigInfo>(Text(reader));
                int count = reader.ReadInt32();
                for (int i = 0; i < count; i++)
                {
                    string label = Text(reader);
                    model.parts[label] = ReadPart(reader, name + " " + label);
                }
                int hullCount = reader.ReadInt32();
                for (int i = 0; i < hullCount; i++) model.hulls.Add(ReadHull(reader, name + " casco " + i));
                int points = reader.ReadInt32();
                int corners = reader.ReadInt32();
                if (points > 0) model.shell = ReadShell(reader, points, corners, name + " casca");
            }
            return model;
        }

        static Mesh ReadPart(BinaryReader reader, string name)
        {
            int count = reader.ReadInt32();
            int corners = reader.ReadInt32();
            var points = new Vector3[count];
            var normals = new Vector3[count];
            var looks = new Vector4[count];
            var colors = new Color32[count];
            var uvs = new Vector2[count];
            for (int i = 0; i < count; i++) points[i] = Point(reader);
            for (int i = 0; i < count; i++) normals[i] = new Vector3(reader.ReadInt16(), reader.ReadInt16(), reader.ReadInt16()).normalized;
            for (int i = 0; i < count; i++) looks[i] = new Vector4(reader.ReadUInt16() / lookScale, reader.ReadUInt16() / lookScale, Mathf.Min(1.4f, reader.ReadUInt16() / lookScale), Mathf.Min(0.95f, reader.ReadUInt16() / lookScale));
            for (int i = 0; i < count; i++)
            {
                colors[i] = new Color32(reader.ReadByte(), reader.ReadByte(), reader.ReadByte(), reader.ReadByte());
                looks[i].w += reader.ReadByte();
            }
            for (int i = 0; i < count; i++) uvs[i] = Palette.Uv((Swatch)reader.ReadInt16());
            var order = new int[corners];
            for (int i = 0; i < corners; i++) order[i] = count < 65536 ? reader.ReadUInt16() : reader.ReadInt32();
            var mesh = new Mesh { name = name, indexFormat = count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetColors(colors);
            mesh.SetUVs(0, uvs);
            mesh.SetUVs(1, looks);
            mesh.SetTriangles(order, 0);
            mesh.Optimize();
            mesh.RecalculateBounds();
            return mesh;
        }

        static Mesh ReadHull(BinaryReader reader, string name)
        {
            int count = reader.ReadInt32();
            var points = new Vector3[count];
            for (int i = 0; i < count; i++) points[i] = Point(reader);
            var order = new List<int>();
            for (int i = 1; i + 1 < count; i++) order.AddRange(new[] { 0, i, i + 1 });
            var mesh = new Mesh { name = name };
            mesh.SetVertices(points);
            mesh.SetTriangles(order, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        static Mesh ReadShell(BinaryReader reader, int count, int corners, string name)
        {
            var points = new Vector3[count];
            for (int i = 0; i < count; i++) points[i] = Point(reader);
            var order = new int[corners];
            for (int i = 0; i < corners; i++) order[i] = reader.ReadInt32();
            var mesh = new Mesh { name = name };
            mesh.SetVertices(points);
            mesh.SetTriangles(order, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        static Vector3 Point(BinaryReader reader) => new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());

        static string Text(BinaryReader reader) => Encoding.UTF8.GetString(reader.ReadBytes(reader.ReadInt32()));
    }

    public sealed class MeshShelf
    {
        const string mainKey = "*";

        readonly string path;
        readonly Dictionary<string, Mesh> kept = new Dictionary<string, Mesh>();
        readonly HashSet<string> used = new HashSet<string>();

        public MeshShelf(string path)
        {
            this.path = path;
            BuildKit.EnsureParentFolder(path);
            UnityEngine.Object main = AssetDatabase.LoadMainAssetAtPath(path);
            if (!(main is Mesh))
            {
                if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
                return;
            }
            foreach (UnityEngine.Object found in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                if (found is Mesh mesh) kept[found == main ? mainKey : mesh.name] = mesh;
            }
        }

        public Mesh Keep(Mesh fresh)
        {
            if (fresh == null) return null;
            string key = used.Count == 0 ? mainKey : fresh.name;
            used.Add(key);
            if (kept.TryGetValue(key, out Mesh old))
            {
                Pour(fresh, old);
                EditorUtility.SetDirty(old);
                UnityEngine.Object.DestroyImmediate(fresh);
                return old;
            }
            if (key == mainKey) AssetDatabase.CreateAsset(fresh, path);
            else AssetDatabase.AddObjectToAsset(fresh, kept[mainKey]);
            kept[key] = fresh;
            return fresh;
        }

        public void Close()
        {
            foreach (KeyValuePair<string, Mesh> pair in kept)
            {
                if (!used.Contains(pair.Key)) UnityEngine.Object.DestroyImmediate(pair.Value, true);
            }
        }

        static void Pour(Mesh from, Mesh to)
        {
            to.Clear();
            to.indexFormat = from.indexFormat;
            to.SetVertices(from.vertices);
            if (from.HasVertexAttribute(VertexAttribute.Normal)) to.SetNormals(from.normals);
            if (from.HasVertexAttribute(VertexAttribute.Color)) to.SetColors(from.colors32);
            if (from.HasVertexAttribute(VertexAttribute.TexCoord0)) to.SetUVs(0, from.uv);
            if (from.HasVertexAttribute(VertexAttribute.TexCoord1))
            {
                var looks = new List<Vector4>();
                from.GetUVs(1, looks);
                to.SetUVs(1, looks);
            }
            to.SetTriangles(from.triangles, 0);
            to.RecalculateBounds();
        }
    }
}
