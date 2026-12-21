using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Ilhado.EditorTools
{
    [InitializeOnLoad]
    [NoAutoStaticsCleanup]
    public static class PlaySmoke
    {
        const double timeout = 320;
        static double playStart = -1;

        static PlaySmoke()
        {
            if (!Application.isBatchMode || System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-autopilot") < 0) return;
            EditorApplication.update += Tick;
        }

        public static void RunFromCommandLine()
        {
            EditorSceneManager.OpenScene(AssetPaths.gameScene);
            EditorApplication.isPlaying = true;
        }

        static void Tick()
        {
            if (!EditorApplication.isPlaying) return;
            if (playStart < 0) playStart = EditorApplication.timeSinceStartup;
            if (AutoPilot.finished)
            {
                Debug.Log("[Smoke] Relatório\n" + AutoPilot.report);
                EditorApplication.Exit(AutoPilot.errorTotal > 0 ? 3 : 0);
            }
            else if (EditorApplication.timeSinceStartup - playStart > timeout)
            {
                Debug.LogError("[Smoke] Tempo esgotado sem o piloto automático terminar");
                EditorApplication.Exit(4);
            }
        }
    }
}
