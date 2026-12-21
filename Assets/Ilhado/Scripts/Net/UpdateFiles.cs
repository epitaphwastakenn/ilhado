using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using UnityEngine;

namespace Ilhado
{
    public static class UpdateFiles
    {
        public const string manifestName = "files.json";
        public const string executableName = "Ilhado.exe";
        public const string dataName = "Ilhado_Data";
        public const string stagingName = "nova";
        public const string rollbackName = "anterior";
        public const string resultName = "resultado.json";
        public const string journalName = "instalando.json";
        public const string logName = "atualizacao.log";

        const long maximumUnpacked = 4L * 1024 * 1024 * 1024;
        const int maximumFiles = 20000;

        static readonly string[] reservedNames = { "CON", "PRN", "AUX", "NUL", "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9", "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9" };

        public static string downloads => Path.Combine(SaveFolders.root, updatesName);
        public static string folder => SaveFolders.Argument("-updateFolder") ?? (SaveFolders.overrideFolder != null ? Path.Combine(SaveFolders.root, "Preparo") : defaultFolder);
        public static string staging => Path.Combine(folder, stagingName);
        public static string rollback => Path.Combine(folder, rollbackName);
        static string updatesName => SaveFolders.isAutopilot ? "UpdatesAutopilot" : "Updates";

        public static string defaultFolder
        {
            get
            {
                string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                return Path.Combine(string.IsNullOrEmpty(local) ? Path.GetTempPath() : local, "Ilhado", updatesName);
            }
        }

        public static string installFolder => Path.GetDirectoryName(Path.GetFullPath(Application.dataPath));

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern bool GetDiskFreeSpaceExW(string folder, out ulong available, out ulong total, out ulong free);

        public static long FreeSpace(string path) => GetDiskFreeSpaceExW(path, out ulong available, out ulong _, out ulong _) ? (long)Math.Min(available, long.MaxValue) : long.MaxValue;

        public static bool IsWritable(string target, out string reason)
        {
            reason = null;
            string[] places = { target, Path.Combine(target, dataName) };
            foreach (string place in places)
            {
                if (!Directory.Exists(place)) continue;
                string probe = Path.Combine(place, "ilhado-teste-" + Guid.NewGuid().ToString("N") + ".tmp");
                try
                {
                    File.WriteAllText(probe, "ok");
                    File.Delete(probe);
                }
                catch (Exception exception)
                {
                    reason = exception.Message;
                    return false;
                }
            }
            return true;
        }

        public static string Hash(string path)
        {
            using (var algorithm = SHA256.Create())
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 20))
            {
                byte[] hash = algorithm.ComputeHash(stream);
                var builder = new StringBuilder(64);
                foreach (byte value in hash) builder.Append(value.ToString("x2"));
                return builder.ToString();
            }
        }

        public static bool Matches(string path, ManifestFile file)
        {
            var info = new FileInfo(path);
            return info.Exists && info.Length == file.size && string.Equals(Hash(path), file.sha256, StringComparison.OrdinalIgnoreCase);
        }

        public static string SafePath(string root, string relative)
        {
            if (string.IsNullOrEmpty(relative) || relative.Length > 200) throw new InvalidDataException("caminho inválido no pacote");
            string[] segments = relative.Replace('\\', '/').Split('/');
            foreach (string segment in segments)
            {
                bool bad = segment.Length == 0 || segment == "." || segment == ".." || segment.EndsWith(" ") || segment.EndsWith(".") || segment.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || segment.IndexOf(':') >= 0;
                int dot = segment.IndexOf('.');
                string stem = (dot > 0 ? segment.Substring(0, dot) : segment).ToUpperInvariant();
                if (bad || Array.IndexOf(reservedNames, stem) >= 0) throw new InvalidDataException("caminho proibido no pacote: " + relative);
            }
            string baseFolder = Path.GetFullPath(root).TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
            string full = Path.GetFullPath(Path.Combine(baseFolder, Path.Combine(segments)));
            if (!full.StartsWith(baseFolder, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("caminho fora da pasta: " + relative);
            return full;
        }

        public static void Extract(string zip, string target, Action<float> progress, CancellationToken token)
        {
            DeleteFolder(target);
            Directory.CreateDirectory(target);
            using (var stream = new FileStream(zip, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 20))
            using (var archive = new ZipArchive(stream, ZipArchiveMode.Read))
            {
                if (archive.Entries.Count > maximumFiles) throw new InvalidDataException("arquivos demais no pacote");
                long total = 0;
                foreach (ZipArchiveEntry entry in archive.Entries) total += entry.Length;
                if (total > maximumUnpacked) throw new InvalidDataException("pacote grande demais");
                var buffer = new byte[1 << 18];
                long done = 0;
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    token.ThrowIfCancellationRequested();
                    if (entry.FullName.EndsWith("/") || entry.FullName.EndsWith("\\")) continue;
                    string path = SafePath(target, entry.FullName);
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    long written = 0;
                    using (Stream input = entry.Open())
                    using (var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 1 << 18))
                    {
                        int read;
                        while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            written += read;
                            if (written > entry.Length) throw new InvalidDataException("arquivo maior que o declarado: " + entry.FullName);
                            output.Write(buffer, 0, read);
                            done += read;
                            progress?.Invoke(total > 0 ? (float)((double)done / total) : 1f);
                            token.ThrowIfCancellationRequested();
                        }
                    }
                }
            }
        }

        public static UpdateManifest ReadManifest(string root)
        {
            string path = Path.Combine(root, manifestName);
            if (!File.Exists(path)) return null;
            UpdateManifest manifest = JsonUtility.FromJson<UpdateManifest>(File.ReadAllText(path, Encoding.UTF8));
            return manifest != null && manifest.files != null && manifest.files.Count > 0 ? manifest : null;
        }

        public static string CheckTree(string root, string version, Action<float> progress)
        {
            UpdateManifest manifest = ReadManifest(root);
            if (manifest == null) return "o pacote não tem a lista de arquivos";
            if (version != null && manifest.version != version) return "o pacote é da versão " + manifest.version + ", não da " + version;
            var known = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < manifest.files.Count; i++)
            {
                ManifestFile file = manifest.files[i];
                if (!Matches(SafePath(root, file.path), file)) return "arquivo diferente do esperado: " + file.path;
                known.Add(file.path.Replace('\\', '/'));
                progress?.Invoke((i + 1f) / manifest.files.Count);
            }
            if (!known.Contains(executableName)) return "o pacote não tem o " + executableName;
            foreach (string path in Directory.GetFiles(root, "*", SearchOption.AllDirectories))
            {
                string relative = path.Substring(root.Length).TrimStart('\\', '/').Replace('\\', '/');
                if (relative != manifestName && !known.Contains(relative)) return "arquivo fora da lista: " + relative;
            }
            return null;
        }

        public static T ReadJson<T>(string path) where T : class
        {
            try
            {
                return File.Exists(path) ? JsonUtility.FromJson<T>(File.ReadAllText(path, Encoding.UTF8)) : null;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Atualização] " + Path.GetFileName(path) + " ilegível: " + exception.Message);
                return null;
            }
        }

        public static void WriteJson(string path, object value)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, JsonUtility.ToJson(value, true), new UTF8Encoding(false));
        }

        public static bool DeleteFile(string path)
        {
            try
            {
                if (File.Exists(path)) File.Delete(path);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static void DeleteFolder(string path)
        {
            if (!Directory.Exists(path)) return;
            foreach (string file in Directory.GetFiles(path, "*", SearchOption.AllDirectories)) File.SetAttributes(file, FileAttributes.Normal);
            Directory.Delete(path, true);
        }

        public static string Quote(string argument)
        {
            if (argument.Length > 0 && argument.IndexOfAny(new[] { ' ', '\t', '"' }) < 0) return argument;
            var builder = new StringBuilder("\"");
            int slashes = 0;
            foreach (char character in argument)
            {
                if (character == '\\')
                {
                    slashes++;
                    continue;
                }
                builder.Append('\\', character == '"' ? slashes * 2 + 1 : slashes).Append(character);
                slashes = 0;
            }
            return builder.Append('\\', slashes * 2).Append('"').ToString();
        }
    }
}
