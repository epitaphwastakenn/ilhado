using System;
using System.Collections.Generic;
using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class VultoMemory
    {
        struct Track
        {
            public ulong world;
            public int consumed;
            public int visits;
            public bool died;
            public Vector3 grave;
        }

        const int version = 4;
        const int oldVersion = 3;
        const int kindCount = 8;
        const int trackLimit = 96;
        const int bedLimit = 24;
        const double restPlaySeconds = 3600.0;
        const double restDays = 4.0;
        const int patience = 3;
        const string folderName = "Perfil";
        const string fileName = "cenario.dat";
        const string testName = "cenario-teste.dat";
        const string spareTail = ".bak";

        static readonly List<Track> tracks = new List<Track>();
        static readonly List<Vector3> beds = new List<Vector3>();
        static bool loaded;
        static bool dirty;
        internal static bool unread { get; private set; }
        static readonly int[] seenAt = new int[kindCount];
        static ulong bedWorld;

        public static int launches { get; private set; }
        public static int sightings { get; private set; }
        public static VultoKind lastKind { get; private set; }
        public static long lastTicks { get; private set; }
        public static double playSeconds { get; private set; }
        public static double lastPlay { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            tracks.Clear();
            beds.Clear();
            loaded = false;
            dirty = false;
            unread = false;
            Array.Clear(seenAt, 0, kindCount);
            bedWorld = 0;
            launches = 0;
            sightings = 0;
            lastKind = VultoKind.Any;
            lastTicks = 0;
            playSeconds = 0.0;
            lastPlay = -restPlaySeconds;
        }

        static string filePath => Path.Combine(SaveFolders.root, folderName, SaveFolders.isAutopilot ? testName : fileName);

        sealed class Page
        {
            public int launches;
            public int sightings;
            public VultoKind lastKind;
            public long lastTicks;
            public double playSeconds;
            public double lastPlay = -restPlaySeconds;
            public readonly int[] seenAt = new int[kindCount];
            public readonly List<Track> tracks = new List<Track>();
        }

        enum Reading : byte { Missing, Good, Locked, Spoiled }

        static Reading Read(string path, out Page page)
        {
            page = new Page();
            try
            {
                if (!File.Exists(path)) return Reading.Missing;
                using (var reader = new BinaryReader(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)))
                {
                    int written = reader.ReadInt32();
                    if (written != version && written != oldVersion) return Reading.Spoiled;
                    page.launches = reader.ReadInt32();
                    page.sightings = reader.ReadInt32();
                    page.lastKind = (VultoKind)reader.ReadByte();
                    page.lastTicks = reader.ReadInt64();
                    page.playSeconds = reader.ReadDouble();
                    page.lastPlay = reader.ReadDouble();
                    for (int i = 0; written == version && i < kindCount; i++) page.seenAt[i] = reader.ReadInt32();
                    if (written == oldVersion && page.sightings > 0) page.seenAt[(int)page.lastKind % kindCount] = page.sightings;
                    int count = Mathf.Clamp(reader.ReadInt32(), 0, trackLimit);
                    for (int i = 0; i < count; i++) page.tracks.Add(new Track { world = reader.ReadUInt64(), consumed = reader.ReadInt32(), visits = reader.ReadInt32(), died = reader.ReadBoolean(), grave = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle()) });
                }
                return Reading.Good;
            }
            catch (EndOfStreamException)
            {
                return Reading.Spoiled;
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
            {
                return Reading.Locked;
            }
        }

        static bool Gather()
        {
            Reading state = Read(filePath, out Page page);
            if (state == Reading.Locked) return false;
            if (state == Reading.Spoiled) state = Read(filePath + spareTail, out page);
            if (state == Reading.Locked) return false;
            if (state == Reading.Good) Merge(page);
            return true;
        }

        static void Merge(Page page)
        {
            launches = Mathf.Max(launches, page.launches);
            if (page.lastTicks > lastTicks) lastKind = page.lastKind;
            lastTicks = Math.Max(lastTicks, page.lastTicks);
            sightings = Mathf.Max(sightings, page.sightings);
            playSeconds = Math.Max(playSeconds, page.playSeconds);
            lastPlay = Math.Max(lastPlay, page.lastPlay);
            for (int i = 0; i < kindCount; i++) seenAt[i] = Mathf.Max(seenAt[i], page.seenAt[i]);
            for (int i = 0; i < page.tracks.Count; i++)
            {
                Track other = page.tracks[i];
                int slot = Find(other.world);
                Track mine = tracks[slot];
                mine.consumed = Mathf.Max(mine.consumed, other.consumed);
                mine.visits = Mathf.Max(mine.visits, other.visits);
                if (!mine.died && other.died) mine.grave = other.grave;
                mine.died |= other.died;
                tracks[slot] = mine;
            }
        }

        public static void Load()
        {
            if (loaded) return;
            ResetStatics();
            loaded = true;
            unread = !Gather();
        }

        public static void Save()
        {
            if (!loaded || !dirty) return;
            if (!Gather())
            {
                unread = true;
                return;
            }
            unread = false;
            dirty = false;
            try
            {
                string path = filePath;
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                string temp = path + "." + System.Diagnostics.Process.GetCurrentProcess().Id + ".tmp";
                using (var writer = new BinaryWriter(File.Create(temp)))
                {
                    writer.Write(version);
                    writer.Write(launches);
                    writer.Write(sightings);
                    writer.Write((byte)lastKind);
                    writer.Write(lastTicks);
                    writer.Write(playSeconds);
                    writer.Write(lastPlay);
                    for (int i = 0; i < kindCount; i++) writer.Write(seenAt[i]);
                    writer.Write(tracks.Count);
                    for (int i = 0; i < tracks.Count; i++)
                    {
                        Track track = tracks[i];
                        writer.Write(track.world);
                        writer.Write(track.consumed);
                        writer.Write(track.visits);
                        writer.Write(track.died);
                        writer.Write(track.grave.x);
                        writer.Write(track.grave.y);
                        writer.Write(track.grave.z);
                    }
                }
                if (File.Exists(path)) File.Replace(temp, path, path + spareTail);
                else File.Move(temp, path);
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
            {
                dirty = true;
            }
        }

        public static int AgeOf(VultoKind kind)
        {
            int at = seenAt[(int)kind];
            return at == 0 ? 99 : sightings - at;
        }

        public static void CountLaunch()
        {
            Load();
            launches++;
            dirty = true;
            Save();
        }

        public static void AddPlay(double seconds)
        {
            playSeconds += seconds;
            dirty = true;
        }

        public static ulong Hash(string text)
        {
            ulong hash = 14695981039346656037UL;
            for (int i = 0; i < text.Length; i++) hash = (hash ^ text[i]) * 1099511628211UL;
            return Mix(hash);
        }

        static ulong Mix(ulong value)
        {
            value = (value ^ (value >> 30)) * 0xBF58476D1CE4E5B9UL;
            value = (value ^ (value >> 27)) * 0x94D049BB133111EBUL;
            return value ^ (value >> 31);
        }

        static int Draw(ulong world, int index, int low, int high) => low + (int)(Mix(world + (ulong)(index + 1) * 0x9E3779B97F4A7C15UL) % (ulong)(high - low + 1));

        public static int DayOf(ulong world, int index)
        {
            if (index == 0) return Draw(world, 0, 1, 3);
            if (index == 1) return Draw(world, 1, 7, 12);
            int day = Draw(world, 2, 20, 30);
            for (int i = 3; i <= index; i++) day += Draw(world, i, 15, 25);
            return day;
        }

        public static int WindowAt(ulong world, int day)
        {
            for (int index = 0; index < 4000; index++)
            {
                int start = DayOf(world, index);
                if (start > day) return -1;
                if (day <= start + patience) return index;
            }
            return -1;
        }

        static int Find(ulong world)
        {
            for (int i = 0; i < tracks.Count; i++)
            {
                if (tracks[i].world == world) return i;
            }
            if (tracks.Count >= trackLimit) tracks.RemoveAt(0);
            tracks.Add(new Track { world = world, consumed = -1 });
            return tracks.Count - 1;
        }

        public static bool IsDue(ulong world, int day)
        {
            Load();
            int window = WindowAt(world, day);
            if (window < 0 || window <= tracks[Find(world)].consumed) return false;
            if (playSeconds - lastPlay < restPlaySeconds) return false;
            return window > 0 || lastTicks == 0 || (DateTime.UtcNow.Ticks - lastTicks) / (double)TimeSpan.TicksPerDay >= restDays;
        }

        public static int VisitsIn(ulong world) => tracks[Find(world)].visits;

        public static void Record(ulong world, int day, VultoKind kind)
        {
            if ((int)kind >= kindCount) kind = VultoKind.Scope;
            Load();
            int slot = Find(world);
            Track track = tracks[slot];
            int window = 0;
            while (DayOf(world, window) + patience < day) window++;
            track.consumed = Mathf.Max(track.consumed, window);
            track.visits++;
            tracks[slot] = track;
            sightings++;
            seenAt[(int)kind] = sightings;
            lastKind = kind;
            lastTicks = DateTime.UtcNow.Ticks;
            lastPlay = playSeconds;
            dirty = true;
            Save();
        }

        public static void Died(ulong world, Vector3 where)
        {
            Load();
            int slot = Find(world);
            Track track = tracks[slot];
            track.died = true;
            track.grave = where;
            tracks[slot] = track;
            dirty = true;
        }

        public static bool Grave(ulong world, out Vector3 where)
        {
            Track track = tracks[Find(world)];
            where = track.grave;
            return track.died;
        }

        public static void Sleep(ulong world, Vector3 where)
        {
            if (bedWorld != world) beds.Clear();
            bedWorld = world;
            if (beds.Count >= bedLimit) beds.RemoveAt(0);
            beds.Add(where);
        }

        public static bool Slept(Vector3 mouth)
        {
            for (int i = 0; i < beds.Count; i++)
            {
                if ((beds[i] - mouth).sqrMagnitude < 90f * 90f) return true;
            }
            return false;
        }
    }
}
