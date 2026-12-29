using System;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static class SaveMigration
    {
        public const int currentFormat = 7;
        public const int currentGeneration = 4;
        public const int adaptedGeneration = 1;
        public const string copiesFolder = "Copias";

        const int firstFormat = 3;

        public static void Identify(WorldSave save, string json)
        {
            if (save.saveFormat > 0) return;
            save.saveFormat = json.Contains("\"doorCount\"") ? 4 : firstFormat;
            save.gameVersion = save.saveFormat == 4 ? "0.4.0" : "0.3";
            save.worldGeneration = save.saveFormat == 4 ? 1 : 0;
            save.importedFrom = save.gameVersion;
        }

        public static bool IsNewer(WorldSave save) => save.saveFormat > currentFormat || save.worldGeneration > PieceCatalog.newest || save.version > WorldSave.currentVersion;

        public static bool IsOlder(WorldSave save) => save.saveFormat < currentFormat;

        public static void Upgrade(WorldSave save)
        {
            while (save.saveFormat < currentFormat)
            {
                if (save.saveFormat <= 3) FromThree(save);
                save.saveFormat = Mathf.Max(save.saveFormat, firstFormat) + 1;
            }
        }

        static void FromThree(WorldSave save)
        {
            ShortenOldDays(save);
            foreach (StructureSave structure in save.structures)
            {
                if (structure.scale.x < 0.1f || structure.scale.y < 0.1f || structure.scale.z < 0.1f) structure.scale = Vector3.one;
            }
            foreach (GroupSave group in save.groups)
            {
                if (string.IsNullOrEmpty(group.leader)) group.leader = group.creator;
            }
        }

        static void ShortenOldDays(WorldSave save)
        {
            const float oldDayLength = 480f;
            const float oldNightLength = 240f;
            if (!Mathf.Approximately(save.dayLength, oldDayLength) || !Mathf.Approximately(save.nightLength, oldNightLength)) return;
            save.cycleTime *= WorldConfig.defaultDayLength / oldDayLength;
            save.dayLength = WorldConfig.defaultDayLength;
            save.nightLength = WorldConfig.defaultNightLength;
        }

        public static bool KeepCopy(string source, string worldsFolder, string stem, int format, out string error)
        {
            error = null;
            try
            {
                string folder = Path.Combine(worldsFolder, copiesFolder);
                Directory.CreateDirectory(folder);
                byte[] content = File.ReadAllBytes(source);
                for (int index = 1; index < 1000; index++)
                {
                    string path = Path.Combine(folder, stem + ".formato" + format + (index > 1 ? "-" + index : string.Empty) + ".json");
                    if (File.Exists(path))
                    {
                        if (content.AsSpan().SequenceEqual(File.ReadAllBytes(path))) return true;
                        continue;
                    }
                    File.WriteAllBytes(path, content);
                    return true;
                }
                error = "cópias demais do mesmo mundo";
            }
            catch (Exception exception)
            {
                error = exception.Message;
            }
            return false;
        }
    }
}
