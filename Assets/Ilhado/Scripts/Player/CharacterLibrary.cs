using System.Collections.Generic;
using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public sealed class CharacterPiece
    {
        public Vector3[] positions;
        public Vector3[] normals;
        public Vector2[] uvs;
        public byte[] bones;
        public float[] weights;
        public ushort[] indices;

        public int vertexCount => positions.Length;
    }

    [NoAutoStaticsCleanup]
    public static class CharacterLibrary
    {
        public const int magic = 0x32504843;
        public const float positionScale = 12000f;
        public const int vertexBytes = 21;

        struct Entry
        {
            public int offset;
            public int vertices;
            public int indices;
            public CharacterPiece piece;
        }

        static readonly Dictionary<int, Entry> entries = new Dictionary<int, Entry>();
        static readonly Dictionary<Mesh, CharacterPiece> foreign = new Dictionary<Mesh, CharacterPiece>();
        static TextAsset source;
        static byte[] data;
        static Vector3[] lobes = new Vector3[0];
        static Vector3[] nostrils = new Vector3[0];
        static Vector3[] septums = new Vector3[0];

        public static bool isLoaded => data != null;
        public static int count => entries.Count;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            entries.Clear();
            foreign.Clear();
            source = null;
            data = null;
            lobes = new Vector3[0];
            nostrils = new Vector3[0];
            septums = new Vector3[0];
        }

        static int Key(CharacterPartGroup group, int variant) => (int)group << 8 | variant;

        public static void Load(TextAsset asset)
        {
            if (asset == null || asset == source && data != null) return;
            source = asset;
            Load(asset.bytes);
        }

        public static void Load(byte[] bytes)
        {
            entries.Clear();
            data = bytes;
            using var reader = new BinaryReader(new MemoryStream(bytes, false));
            if (reader.ReadInt32() != magic)
            {
                data = null;
                Debug.LogError("Biblioteca de personagens inválida");
                return;
            }
            lobes = ReadTable(reader);
            nostrils = ReadTable(reader);
            septums = ReadTable(reader);
            int pieces = reader.ReadInt32();
            for (int i = 0; i < pieces; i++)
            {
                int group = reader.ReadByte();
                int variant = reader.ReadByte();
                int vertices = reader.ReadInt32();
                int indices = reader.ReadInt32();
                entries[group << 8 | variant] = new Entry { offset = reader.ReadInt32(), vertices = vertices, indices = indices };
            }
        }

        static Vector3[] ReadTable(BinaryReader reader)
        {
            var table = new Vector3[reader.ReadInt32()];
            for (int i = 0; i < table.Length; i++) table[i] = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
            return table;
        }

        public static Vector3 LobeOffset(int ear) => ear >= 0 && ear < lobes.Length ? lobes[ear] : Vector3.zero;

        public static Vector3 NostrilOffset(int nose) => nose >= 0 && nose < nostrils.Length ? nostrils[nose] : Vector3.zero;

        public static Vector3 SeptumOffset(int nose) => nose >= 0 && nose < septums.Length ? septums[nose] : Vector3.zero;

        public static bool Has(CharacterPartGroup group, int variant) => data != null && entries.ContainsKey(Key(group, variant));

        public static CharacterPiece Find(CharacterPartGroup group, int variant)
        {
            int key = Key(group, variant);
            if (data == null || !entries.TryGetValue(key, out Entry entry)) return null;
            if (entry.piece == null)
            {
                entry.piece = Decode(entry);
                entries[key] = entry;
            }
            return entry.piece;
        }

        public static bool Uses(CharacterPartGroup group, int variant, int slot, int otherSlot)
        {
            CharacterPiece piece = Find(group, variant);
            if (piece == null) return false;
            Vector2 first = CharacterLook.Uv(slot);
            Vector2 second = CharacterLook.Uv(otherSlot);
            for (int i = 0; i < piece.uvs.Length; i++)
            {
                if ((piece.uvs[i] - first).sqrMagnitude < 1e-7f || (piece.uvs[i] - second).sqrMagnitude < 1e-7f) return true;
            }
            return false;
        }

        static CharacterPiece Decode(Entry entry)
        {
            int count = entry.vertices;
            var piece = new CharacterPiece { positions = new Vector3[count], normals = new Vector3[count], uvs = new Vector2[count], bones = new byte[count * 4], weights = new float[count * 4], indices = new ushort[entry.indices] };
            int at = entry.offset;
            for (int i = 0; i < count; i++)
            {
                piece.positions[i] = new Vector3(Short(at) / positionScale, Short(at + 2) / positionScale, Short(at + 4) / positionScale);
                piece.normals[i] = new Vector3((sbyte)data[at + 6], (sbyte)data[at + 7], (sbyte)data[at + 8]).normalized;
                piece.uvs[i] = new Vector2((ushort)Short(at + 9) / 65535f, (ushort)Short(at + 11) / 65535f);
                int total = data[at + 17] + data[at + 18] + data[at + 19] + data[at + 20];
                for (int k = 0; k < 4; k++)
                {
                    piece.bones[i * 4 + k] = data[at + 13 + k];
                    piece.weights[i * 4 + k] = data[at + 17 + k] / (float)Mathf.Max(1, total);
                }
                at += vertexBytes;
            }
            for (int i = 0; i < entry.indices; i++)
            {
                piece.indices[i] = (ushort)Short(at);
                at += 2;
            }
            return piece;
        }

        static short Short(int at) => (short)(data[at] | data[at + 1] << 8);

        public static CharacterPiece FromMesh(Mesh mesh)
        {
            if (mesh == null || !mesh.isReadable) return null;
            if (foreign.TryGetValue(mesh, out CharacterPiece cached)) return cached;
            BoneWeight[] skin = mesh.boneWeights;
            var piece = new CharacterPiece { positions = mesh.vertices, normals = mesh.normals, uvs = mesh.uv, bones = new byte[skin.Length * 4], weights = new float[skin.Length * 4] };
            for (int i = 0; i < skin.Length; i++)
            {
                BoneWeight w = skin[i];
                piece.bones[i * 4] = (byte)w.boneIndex0;
                piece.bones[i * 4 + 1] = (byte)w.boneIndex1;
                piece.bones[i * 4 + 2] = (byte)w.boneIndex2;
                piece.bones[i * 4 + 3] = (byte)w.boneIndex3;
                piece.weights[i * 4] = w.weight0;
                piece.weights[i * 4 + 1] = w.weight1;
                piece.weights[i * 4 + 2] = w.weight2;
                piece.weights[i * 4 + 3] = w.weight3;
            }
            int[] triangles = mesh.triangles;
            piece.indices = new ushort[triangles.Length];
            for (int i = 0; i < triangles.Length; i++) piece.indices[i] = (ushort)triangles[i];
            foreign[mesh] = piece;
            return piece;
        }
    }
}
