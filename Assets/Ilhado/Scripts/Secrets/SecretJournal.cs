using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class SecretJournal
    {
        [Serializable]
        class Sheet
        {
            public List<string> read = new List<string>();
        }

        static Sheet sheet;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => sheet = null;

        static string path => Path.Combine(SaveFolders.root, SaveFolders.isAutopilot ? "ArquivosAutopilot.json" : "Arquivos.json");

        public static int foundCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < SecretPapers.all.Length; i++) if (SecretPapers.all[i].id != SecretPapers.lastId && Knows(SecretPapers.all[i].id)) count++;
                return count;
            }
        }

        public static bool isEmpty => foundCount == 0;
        public static IReadOnlyList<string> found => Load().read;
        public static bool isComplete
        {
            get
            {
                IReadOnlyList<string> core = SecretPapers.coreIds;
                for (int i = 0; i < core.Count; i++) if (!Knows(core[i])) return false;
                return true;
            }
        }

        public static bool Knows(string id)
        {
            if (id == SecretPapers.lastId) return isComplete;
            return Load().read.Contains(id);
        }

        public static bool Learn(string id)
        {
            if (id == SecretPapers.lastId || SecretPapers.IndexOf(id) < 0 || Load().read.Contains(id)) return false;
            Merge();
            sheet.read.Add(id);
            Store();
            return true;
        }

        public static void Forget()
        {
            Load().read.Clear();
            Store();
        }

        public static void Reload() => sheet = null;

        public static void Refresh()
        {
            Load();
            Merge();
        }

        static void Merge()
        {
            Sheet other = Read(path);
            for (int i = 0; other != null && other.read != null && i < other.read.Count; i++) if (!sheet.read.Contains(other.read[i])) sheet.read.Add(other.read[i]);
        }

        static Sheet Load()
        {
            if (sheet != null) return sheet;
            sheet = Read(path) ?? Read(path + ".bak") ?? new Sheet();
            if (sheet.read == null) sheet.read = new List<string>();
            return sheet;
        }

        static Sheet Read(string file)
        {
            try
            {
                return File.Exists(file) ? JsonUtility.FromJson<Sheet>(File.ReadAllText(file, Encoding.UTF8)) : null;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Arquivos] Leitura falhou: " + exception.Message);
                return null;
            }
        }

        static void Store()
        {
            try
            {
                Directory.CreateDirectory(SaveFolders.root);
                string temp = path + "." + System.Diagnostics.Process.GetCurrentProcess().Id + ".tmp";
                File.WriteAllText(temp, JsonUtility.ToJson(sheet, true), new UTF8Encoding(false));
                if (File.Exists(path))
                {
                    if (Read(path) != null) File.Copy(path, path + ".bak", true);
                    File.Delete(path);
                }
                File.Move(temp, path);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Arquivos] Não deu para guardar: " + exception.Message);
            }
        }
    }
}
