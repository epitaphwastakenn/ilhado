using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Ilhado
{
    [Serializable]
    public class UpdateInfo
    {
        const long maximumSize = 2L * 1024 * 1024 * 1024;

        public string version;
        public string file;
        public long size;
        public long unpacked;
        public string sha256;
        public string[] notes;

        public string Problem()
        {
            if (!GameVersion.IsValid(version)) return "versão inválida";
            if (string.IsNullOrEmpty(file) || file.Length > 120 || !Regex.IsMatch(file, "^[A-Za-z0-9][A-Za-z0-9._-]*\\.zip$")) return "nome de arquivo inválido";
            if (size <= 0 || size > maximumSize || unpacked < 0 || unpacked > maximumSize * 2) return "tamanho inválido";
            if (string.IsNullOrEmpty(sha256) || !Regex.IsMatch(sha256, "^[0-9a-fA-F]{64}$")) return "assinatura SHA-256 inválida";
            return null;
        }
    }

    [Serializable]
    public class ManifestFile
    {
        public string path;
        public long size;
        public string sha256;
    }

    [Serializable]
    public class UpdateManifest
    {
        public string version;
        public List<ManifestFile> files = new List<ManifestFile>();
    }

    [Serializable]
    public class UpdateResult
    {
        public bool ok;
        public bool damaged;
        public string from;
        public string to;
        public string message;
    }

    [Serializable]
    public class UpdateJournal
    {
        public string install;
        public string version;
        public int attempts;
    }

    public static class GameVersion
    {
        public static bool IsValid(string version) => !string.IsNullOrEmpty(version) && Regex.IsMatch(version, "^[0-9]{1,5}(\\.[0-9]{1,5}){1,3}$");

        public static bool IsNewer(string candidate, string current) => IsValid(candidate) && IsValid(current) && Compare(candidate, current) > 0;

        public static int Compare(string a, string b)
        {
            string[] left = a.Split('.');
            string[] right = b.Split('.');
            for (int i = 0; i < Math.Max(left.Length, right.Length); i++)
            {
                int first = i < left.Length ? int.Parse(left[i]) : 0;
                int second = i < right.Length ? int.Parse(right[i]) : 0;
                if (first != second) return first.CompareTo(second);
            }
            return 0;
        }
    }
}
