using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class BuildTools
    {
        public const string windowsBuildPath = "Builds/Expansao/Ilhado.exe";

        public static void RebuildDistribution()
        {
            ProjectBuilder.BuildAll();
            Distribution();
        }

        public static void RebuildWindows()
        {
            ProjectBuilder.BuildAll();
            MeshDetail.Run();
            ExpansionChecks.Run();
            StorageChecks.Check();
            BuildWindows();
        }

        [MenuItem("Ilhado/Build Windows (Dev)")]
        public static void BuildWindows()
        {
            MittenCheck.Run();
            Build(windowsBuildPath, BuildOptions.Development);
        }

        [MenuItem("Ilhado/Build Windows (Distribuição)")]
        public static void Distribution()
        {
            MeshDetail.Run();
            ExpansionChecks.Run();
            BuildDistribution(DistributionFolder(PlayerSettings.bundleVersion));
        }

        public static void ReleaseTestBuilds()
        {
            string original = PlayerSettings.bundleVersion;
            try
            {
                foreach (string version in Argument("-testVersions", "0.5.0,0.5.1").Split(','))
                {
                    PlayerSettings.bundleVersion = version;
                    string output = "Builds/Teste/" + version;
                    BuildDistribution(output);
                    Pack(output, "Builds/Teste/Release-" + version, version, Notes(original));
                }
            }
            finally
            {
                PlayerSettings.bundleVersion = original;
                AssetDatabase.SaveAssets();
            }
        }

        [MenuItem("Ilhado/Empacotar release")]
        public static void PackRelease()
        {
            string version = PlayerSettings.bundleVersion;
            string output = DistributionFolder(version);
            if (!File.Exists(output + "/Ilhado.exe")) Distribution();
            Pack(output, "Builds/Release", version, Notes(version));
        }

        static string DistributionFolder(string version) => "Builds/Ilhado-" + version;

        static void BuildDistribution(string output)
        {
            BuildWith(output, ScriptingImplementation.IL2CPP);
            File.Copy("AUDIO.txt", output + "/AUDIO.txt", true);
            WriteManifest(output);
        }

        static void WriteManifest(string output)
        {
            var manifest = new UpdateManifest { version = PlayerSettings.bundleVersion };
            foreach (string relative in ShippedFiles(output)) manifest.files.Add(new ManifestFile { path = relative, size = new FileInfo(Path.Combine(output, relative)).Length, sha256 = UpdateFiles.Hash(Path.Combine(output, relative)) });
            File.WriteAllText(Path.Combine(output, UpdateFiles.manifestName), JsonUtility.ToJson(manifest, true), new UTF8Encoding(false));
            Debug.Log($"[Build] {UpdateFiles.manifestName}: {manifest.files.Count} arquivos da {manifest.version}");
        }

        static List<string> ShippedFiles(string output)
        {
            var files = new List<string>();
            string root = Path.GetFullPath(output);
            foreach (string path in Directory.GetFiles(root, "*", SearchOption.AllDirectories))
            {
                string relative = path.Substring(root.Length + 1).Replace('\\', '/');
                bool internalFile = relative.IndexOf("DontShip", StringComparison.OrdinalIgnoreCase) >= 0 || relative.EndsWith(".pdb", StringComparison.OrdinalIgnoreCase);
                if (!internalFile && relative != UpdateFiles.manifestName) files.Add(relative);
            }
            files.Sort(StringComparer.Ordinal);
            return files;
        }

        static void Pack(string output, string release, string version, string[] notes)
        {
            string problem = CheckManifest(output, version);
            if (problem != null) throw new Exception("[Build] " + output + " não pode ser empacotada: " + problem + ". Rode a distribuição de novo.");
            Directory.CreateDirectory(release);
            string name = "Ilhado-" + version + "-Windows.zip";
            string zip = Path.Combine(release, name);
            if (File.Exists(zip)) File.Delete(zip);
            List<string> files = ShippedFiles(output);
            files.Insert(0, UpdateFiles.manifestName);
            long unpacked = 0;
            using (ZipArchive archive = ZipFile.Open(zip, ZipArchiveMode.Create))
            {
                foreach (string relative in files)
                {
                    string source = Path.Combine(output, relative);
                    unpacked += new FileInfo(source).Length;
                    archive.CreateEntryFromFile(source, relative, System.IO.Compression.CompressionLevel.Optimal);
                }
            }
            var info = new UpdateInfo { version = version, file = name, size = new FileInfo(zip).Length, unpacked = unpacked, sha256 = UpdateFiles.Hash(zip), notes = notes };
            problem = info.Problem();
            if (problem != null) throw new Exception("[Build] version.json inválido: " + problem);
            File.WriteAllText(Path.Combine(release, "version.json"), JsonUtility.ToJson(info, true), new UTF8Encoding(false));
            Debug.Log($"[Build] Release {version}: {zip} ({info.size / (1024 * 1024)} MB, {files.Count} arquivos, {info.notes.Length} notas)");
        }

        static string CheckManifest(string output, string version)
        {
            UpdateManifest manifest = UpdateFiles.ReadManifest(output);
            if (manifest == null) return "falta o " + UpdateFiles.manifestName;
            if (manifest.version != version) return "a lista de arquivos é da " + manifest.version;
            List<string> files = ShippedFiles(output);
            if (files.Count != manifest.files.Count) return "a pasta mudou depois da build";
            foreach (ManifestFile file in manifest.files)
            {
                if (!UpdateFiles.Matches(UpdateFiles.SafePath(output, file.path), file)) return file.path + " mudou depois da build";
            }
            return null;
        }

        static string[] Notes(string version)
        {
            var notes = new List<string>();
            bool reading = false;
            if (File.Exists("NOTAS.txt"))
            {
                foreach (string raw in File.ReadAllLines("NOTAS.txt", Encoding.UTF8))
                {
                    string line = raw.Trim();
                    if (line.StartsWith("#")) reading = line.TrimStart('#', ' ') == version;
                    else if (reading && line.StartsWith("- ")) notes.Add(line.Substring(2).Trim());
                }
            }
            if (notes.Count == 0) Debug.LogWarning("[Build] NOTAS.txt não tem notas da " + version + ".");
            return notes.ToArray();
        }

        static string Argument(string key, string fallback)
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, key);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : fallback;
        }

        public static void BuildPlain() => BuildWith("Builds/ParMono", ScriptingImplementation.Mono2x);

        public static void BuildNative() => BuildWith("Builds/ParCpp", ScriptingImplementation.IL2CPP);

        static void BuildWith(string folder, ScriptingImplementation backend)
        {
            var target = UnityEditor.Build.NamedBuildTarget.Standalone;
            ScriptingImplementation usual = PlayerSettings.GetScriptingBackend(target);
            ManagedStrippingLevel trimmed = PlayerSettings.GetManagedStrippingLevel(target);
            try
            {
                PlayerSettings.SetScriptingBackend(target, backend);
                if (backend == ScriptingImplementation.IL2CPP)
                {
                    PlayerSettings.SetIl2CppCompilerConfiguration(target, Il2CppCompilerConfiguration.Release);
                    PlayerSettings.SetManagedStrippingLevel(target, ManagedStrippingLevel.Minimal);
                }
                Build(folder + "/Ilhado.exe", BuildOptions.None);
                foreach (string spare in Directory.GetDirectories(folder, "*BackUpThisFolder*")) Directory.Delete(spare, true);
                foreach (string spare in Directory.GetDirectories(folder, "*DoNotShip*")) Directory.Delete(spare, true);
            }
            finally
            {
                PlayerSettings.SetScriptingBackend(target, usual);
                PlayerSettings.SetManagedStrippingLevel(target, trimmed);
                AssetDatabase.SaveAssets();
            }
        }

        static void Build(string destination, BuildOptions options)
        {
            if (Resources.Load<GameObject>("Vulto") == null) VultoBuilder.Run();
            var buildOptions = new BuildPlayerOptions { scenes = new[] { AssetPaths.gameScene }, locationPathName = destination, target = BuildTarget.StandaloneWindows64, options = options };
            BuildReport report = BuildPipeline.BuildPlayer(buildOptions);
            if (report.summary.result != BuildResult.Succeeded) throw new Exception($"[Build] Falhou: {report.summary.result} ({report.summary.totalErrors} erros)");
            Debug.Log($"[Build] OK: {destination} ({report.summary.totalSize / (1024 * 1024)} MB, {report.summary.totalTime.TotalSeconds:0}s)");
        }
    }
}
