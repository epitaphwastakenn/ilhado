using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class RecentServers
    {
        public const string placeholderAddress = "26.0.0.1";
        const string key = "recentServers";
        const int limit = 8;

        public static List<string> List()
        {
            var found = new List<string>();
            foreach (string address in PlayerPrefs.GetString(key, string.Empty).Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (found.Count < limit && !found.Contains(address)) found.Add(address);
            }
            return found;
        }

        public static void Remember(string address)
        {
            if (string.IsNullOrWhiteSpace(address) || address.StartsWith("127.", StringComparison.Ordinal) || address.IndexOf(';') >= 0) return;
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-autopilot") >= 0) return;
            List<string> found = List();
            found.Remove(address);
            found.Insert(0, address);
            if (found.Count > limit) found.RemoveRange(limit, found.Count - limit);
            PlayerPrefs.SetString(key, string.Join(";", found));
            PlayerPrefs.Save();
        }
    }
}
