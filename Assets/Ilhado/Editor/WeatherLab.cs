using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Ilhado.EditorTools
{
    [InitializeOnLoad]
    [NoAutoStaticsCleanup]
    public static class WeatherLab
    {
        const string stageKey = "climaConstruir";
        const double patience = 12.0;
        const string packFlag = "-climaPacote";
        const string shaderFolder = "Assets/Ilhado/ShadersFx";

        static double quietSince;
        static double nextLook;

        static WeatherLab()
        {
            if (!Application.isBatchMode || !Flag("-climaOficina")) return;
            EditorApplication.update += Watch;
        }

        static bool Flag(string name) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), name) >= 0;

        static string Value(string name)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, name);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : null;
        }

        public static void Pack()
        {
            System.IO.Directory.CreateDirectory(Value(packFlag));
            EditorApplication.update += Serve;
            Debug.Log("[Clima] empacotador pronto");
        }

        static void Serve()
        {
            double now = EditorApplication.timeSinceStartup;
            if (now < nextLook) return;
            nextLook = now + 0.5;
            string folder = Value(packFlag);
            string order = folder + "/pedido.txt";
            if (!System.IO.File.Exists(order)) return;
            string name = System.IO.File.ReadAllText(order).Trim();
            System.IO.File.Delete(order);
            if (name == "sair") EditorApplication.Exit(0);
            else Bundle(folder, name);
        }

        static void Bundle(string folder, string name)
        {
            foreach (string path in System.IO.Directory.GetFiles(shaderFolder, "Weather*.hlsl")) AssetDatabase.ImportAsset(path.Replace('\\', '/'), ImportAssetOptions.ForceUpdate);
            string[] shaders = System.IO.Directory.GetFiles(shaderFolder, "Weather*.shader");
            for (int i = 0; i < shaders.Length; i++)
            {
                shaders[i] = shaders[i].Replace('\\', '/');
                AssetDatabase.ImportAsset(shaders[i], ImportAssetOptions.ForceUpdate);
            }
            var bundle = new AssetBundleBuild { assetBundleName = name, assetNames = shaders };
            AssetBundleManifest made = BuildPipeline.BuildAssetBundles(folder, new[] { bundle }, BuildAssetBundleOptions.ForceRebuildAssetBundle, BuildTarget.StandaloneWindows64);
            System.IO.File.WriteAllText(folder + "/" + name + ".txt", made != null ? "ok" : "falhou");
        }

        public static void Run()
        {
            UnityEditor.SessionState.SetInt(stageKey, 0);
            if (Flag("-climaTudo")) ProjectBuilder.BuildAll();
            else Refresh();
            Play();
        }

        static void Refresh()
        {
            WeatherBuilder.Run();
            NetworkBuilder.BuildWorldStatePrefab();
            if (Flag("-climaRede")) NetworkBuilder.RegisterNetworkPrefabs();
        }

        static void Play()
        {
            EditorSceneManager.OpenScene(AssetPaths.gameScene);
            EditorApplication.isPlaying = true;
        }

        static void Watch()
        {
            double now = EditorApplication.timeSinceStartup;
            int stage = UnityEditor.SessionState.GetInt(stageKey, 0);
            if (stage == 0 || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                quietSince = now;
                return;
            }
            if (stage < 10)
            {
                UnityEditor.SessionState.SetInt(stageKey, stage + 10);
                quietSince = now;
                AssetDatabase.Refresh();
                return;
            }
            if (now - quietSince < patience) return;
            quietSince = now;
            if (EditorUtility.scriptCompilationFailed) AssetDatabase.Refresh();
            else Finish(stage - 10);
        }

        static void Finish(int stage)
        {
            UnityEditor.SessionState.SetInt(stageKey, 0);
            bool failed = false;
            try
            {
                if (stage == 4) ProjectBuilder.BuildAll();
                if (stage == 3) Refresh();
                if (stage == 3 || stage == 4)
                {
                    Play();
                    return;
                }
                if (stage == 2) BuildTools.RebuildWindows();
                else WeatherBuilder.Rebuild();
            }
            catch (System.Exception exception)
            {
                failed = true;
                Debug.LogException(exception);
            }
            EditorApplication.Exit(failed ? 1 : 0);
        }
    }
}
