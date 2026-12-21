using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public class ImportedWorld
    {
        public string source;
        public string stem;
        public string stamp;
    }

    [Serializable]
    public class ImportedWorlds
    {
        public List<ImportedWorld> worlds = new List<ImportedWorld>();
    }

    [NoAutoStaticsCleanup]
    public static class SaveFolders
    {
        const string worldsName = "Mundos";
        const string autopilotName = "MundosAutopilot";
        const string recordName = "importados.txt";
        const string worldExtension = ".json";
        const string backupExtension = ".json.bak";

        static readonly string[] oldFolders = { "SavesV4", "SavesV3" };

        static string cachedRoot;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => cachedRoot = overrideFolder ?? Application.persistentDataPath;

        public static string overrideFolder
        {
            get
            {
                string folder = Argument("-pastaDados");
                return string.IsNullOrWhiteSpace(folder) ? null : Path.GetFullPath(folder);
            }
        }

        public static string root => cachedRoot ??= overrideFolder ?? Application.persistentDataPath;

        public static bool isAutopilot => Array.IndexOf(Environment.GetCommandLineArgs(), "-autopilot") >= 0;

        public static string Worlds(bool autopilot) => Path.Combine(root, autopilot ? autopilotName : worldsName);

        public static string Argument(string key)
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, key);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
        }

        public static int ImportOldWorlds(string target)
        {
            string recordPath = Path.Combine(target, recordName);
            ImportedWorlds record = ReadRecord(recordPath);
            int imported = 0;
            bool changed = false;
            DateTime recorded = File.Exists(recordPath) ? File.GetLastWriteTimeUtc(recordPath) : DateTime.MinValue;
            foreach (string folder in oldFolders)
            {
                string source = Path.Combine(root, folder);
                if (!Directory.Exists(source)) continue;
                foreach (string stem in Stems(source))
                {
                    string key = folder + "/" + stem;
                    ImportedWorld known = record.worlds.Find(world => string.Equals(world.source, key, StringComparison.OrdinalIgnoreCase));
                    try
                    {
                        string stamp = Stamp(Path.Combine(source, stem), out DateTime written);
                        if (known != null && known.stamp == stamp) continue;
                        if (known != null && string.IsNullOrEmpty(known.stamp) && written <= recorded)
                        {
                            known.stamp = stamp;
                            changed = true;
                            continue;
                        }
                        Directory.CreateDirectory(target);
                        string name = Import(Path.Combine(source, stem), target, stem, out bool copied);
                        if (known == null) record.worlds.Add(known = new ImportedWorld { source = key });
                        known.stem = name;
                        known.stamp = stamp;
                        changed = true;
                        if (copied) imported++;
                        Debug.Log("[Save] Mundo antigo " + key + (copied ? " copiado como " : " já estava em ") + name);
                    }
                    catch (Exception exception)
                    {
                        Debug.LogWarning("[Save] Não deu para importar " + key + ": " + exception.Message);
                    }
                }
            }
            if (changed) WriteRecord(recordPath, record);
            return imported;
        }

        static string Stamp(string source, out DateTime written)
        {
            string path = source + (File.Exists(source + worldExtension) ? worldExtension : backupExtension);
            written = File.GetLastWriteTimeUtc(path);
            using (SHA256 hash = SHA256.Create())
            {
                return BitConverter.ToString(hash.ComputeHash(File.ReadAllBytes(path))).Replace("-", string.Empty);
            }
        }

        static string Import(string source, string target, string stem, out bool copied)
        {
            string name = stem;
            for (int index = 2; Taken(target, name); index++)
            {
                if (SameContent(source, Path.Combine(target, name)))
                {
                    copied = false;
                    return name;
                }
                name = stem + " (" + index + ")";
            }
            string destination = Path.Combine(target, name);
            if (File.Exists(source + backupExtension)) CopyWhole(source + backupExtension, destination + backupExtension);
            if (File.Exists(source + worldExtension)) CopyWhole(source + worldExtension, destination + worldExtension);
            copied = true;
            return name;
        }

        static bool Taken(string folder, string stem) => File.Exists(Path.Combine(folder, stem + worldExtension)) || File.Exists(Path.Combine(folder, stem + backupExtension));

        static bool SameContent(string source, string destination)
        {
            string extension = File.Exists(source + worldExtension) ? worldExtension : backupExtension;
            if (!File.Exists(source + extension) || !File.Exists(destination + extension)) return false;
            return File.ReadAllBytes(source + extension).AsSpan().SequenceEqual(File.ReadAllBytes(destination + extension));
        }

        static void CopyWhole(string source, string destination)
        {
            string temp = destination + ".tmp";
            File.Copy(source, temp, true);
            File.SetAttributes(temp, FileAttributes.Normal);
            if (File.Exists(destination)) File.Delete(destination);
            File.Move(temp, destination);
        }

        static List<string> Stems(string folder)
        {
            var stems = new List<string>();
            foreach (string file in Directory.GetFiles(folder))
            {
                string name = Path.GetFileName(file);
                string stem = null;
                if (name.EndsWith(backupExtension, StringComparison.OrdinalIgnoreCase)) stem = name.Substring(0, name.Length - backupExtension.Length);
                else if (name.EndsWith(worldExtension, StringComparison.OrdinalIgnoreCase)) stem = name.Substring(0, name.Length - worldExtension.Length);
                if (!string.IsNullOrEmpty(stem) && !stems.Exists(other => string.Equals(other, stem, StringComparison.OrdinalIgnoreCase))) stems.Add(stem);
            }
            stems.Sort(StringComparer.OrdinalIgnoreCase);
            return stems;
        }

        static ImportedWorlds ReadRecord(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    ImportedWorlds record = JsonUtility.FromJson<ImportedWorlds>(File.ReadAllText(path, Encoding.UTF8));
                    if (record != null && record.worlds != null) return record;
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Save] Lista de mundos importados ilegível: " + exception.Message);
            }
            return new ImportedWorlds();
        }

        static void WriteRecord(string path, ImportedWorlds record)
        {
            try
            {
                string temp = path + ".tmp";
                File.WriteAllText(temp, JsonUtility.ToJson(record, true), new UTF8Encoding(false));
                if (File.Exists(path)) File.Delete(path);
                File.Move(temp, path);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Save] Não deu para anotar os mundos importados: " + exception.Message);
            }
        }
    }
}
