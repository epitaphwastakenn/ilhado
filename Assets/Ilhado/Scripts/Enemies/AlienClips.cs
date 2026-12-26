using System.Collections.Generic;
using System.IO;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public sealed class AlienClips
    {
        public struct Mark
        {
            public float time;
            public string name;
        }

        public sealed class Clip
        {
            public string name;
            public float seconds;
            public bool loop;
            public float stride;
            public int frames;
            public Mark[] marks;
            public Quaternion[][] turns;
            public Vector3[][] moves;
            public Vector3[][] scales;
        }

        static readonly Dictionary<TextAsset, AlienClips> loaded = new Dictionary<TextAsset, AlienClips>();

        public string[] bones;
        public Clip[] clips;
        public bool[] moving;
        public bool[] growing;

        public static AlienClips Of(TextAsset asset)
        {
            if (asset == null) return null;
            if (loaded.TryGetValue(asset, out AlienClips known)) return known;
            AlienClips made = From(asset.bytes);
            loaded[asset] = made;
            return made;
        }

        public static AlienClips From(byte[] data)
        {
            var made = new AlienClips();
            using (var reader = new BinaryReader(new MemoryStream(data))) made.Read(reader);
            return made;
        }

        public Clip Find(string name)
        {
            for (int i = 0; i < clips.Length; i++) if (clips[i].name == name) return clips[i];
            return null;
        }

        void Read(BinaryReader reader)
        {
            if (Encoding.ASCII.GetString(reader.ReadBytes(4)) != "ILHA" || reader.ReadInt32() != 1) throw new InvalidDataException("Animação inválida");
            bones = new string[reader.ReadInt32()];
            for (int i = 0; i < bones.Length; i++) bones[i] = ReadText(reader);
            moving = new bool[bones.Length];
            growing = new bool[bones.Length];
            clips = new Clip[reader.ReadInt32()];
            for (int i = 0; i < clips.Length; i++) clips[i] = ReadClip(reader);
        }

        Clip ReadClip(BinaryReader reader)
        {
            var clip = new Clip { name = ReadText(reader), seconds = reader.ReadSingle(), loop = reader.ReadInt32() != 0, stride = reader.ReadSingle(), frames = reader.ReadInt32() };
            clip.marks = new Mark[reader.ReadInt32()];
            for (int i = 0; i < clip.marks.Length; i++) clip.marks[i] = new Mark { time = reader.ReadSingle(), name = ReadText(reader) };
            clip.turns = new Quaternion[bones.Length][];
            int turned = reader.ReadInt32();
            for (int i = 0; i < turned; i++)
            {
                var keys = new Quaternion[clip.frames];
                clip.turns[reader.ReadInt32()] = keys;
                for (int f = 0; f < keys.Length; f++) keys[f] = new Quaternion(reader.ReadInt16() / 32767f, reader.ReadInt16() / 32767f, reader.ReadInt16() / 32767f, reader.ReadInt16() / 32767f);
            }
            clip.moves = ReadPoints(reader, clip.frames, moving);
            clip.scales = ReadPoints(reader, clip.frames, growing);
            return clip;
        }

        Vector3[][] ReadPoints(BinaryReader reader, int frames, bool[] used)
        {
            var tracks = new Vector3[bones.Length][];
            int count = reader.ReadInt32();
            for (int i = 0; i < count; i++)
            {
                int bone = reader.ReadInt32();
                var keys = new Vector3[frames];
                for (int f = 0; f < frames; f++) keys[f] = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
                tracks[bone] = keys;
                used[bone] = true;
            }
            return tracks;
        }

        static string ReadText(BinaryReader reader) => Encoding.UTF8.GetString(reader.ReadBytes(reader.ReadInt32()));

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => loaded.Clear();
    }
}
