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
            ExpansionChecks.Run();
            StorageChecks.Check();
            BuildWindows();
        }

        [MenuItem("Ilhado/Build Windows (Dev)")]
        public static void BuildWindows() => Build(windowsBuildPath, BuildOptions.Development);

        [MenuItem("Ilhado/Build Windows (Distribuição)")]
        public static void Distribution()
        {
            ExpansionChecks.Run();
            string output = "Builds/Ilhado-" + PlayerSettings.bundleVersion;
            Build(output + "/Ilhado.exe", BuildOptions.None);
            System.IO.File.Copy("AUDIO.txt", output + "/AUDIO.txt", true);
        }

        static void Build(string destination, BuildOptions options)
        {
            var buildOptions = new BuildPlayerOptions { scenes = new[] { AssetPaths.gameScene }, locationPathName = destination, target = BuildTarget.StandaloneWindows64, options = options };
            BuildReport report = BuildPipeline.BuildPlayer(buildOptions);
            if (report.summary.result != BuildResult.Succeeded) throw new System.Exception($"[Build] Falhou: {report.summary.result} ({report.summary.totalErrors} erros)");
            Debug.Log($"[Build] OK: {destination} ({report.summary.totalSize / (1024 * 1024)} MB, {report.summary.totalTime.TotalSeconds:0}s)");
        }
    }
}
