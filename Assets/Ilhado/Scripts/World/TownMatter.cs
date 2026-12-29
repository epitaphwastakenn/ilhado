using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class TownMatter
    {
        public const string resourcePath = "MateriaCasas";

        static Material skin;
        static bool searched;

        public static bool hidden;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            skin = null;
            searched = false;
            hidden = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-materiaVelha") >= 0;
        }

        public static void Wear(Material other)
        {
            skin = other;
            searched = true;
        }

        public static IEnumerator<LoadPause> Prepare()
        {
            if (searched || hidden) yield break;
            yield return LoadPause.Run(LoadAssets.Urgent<Material>(resourcePath, found => skin = found));
            searched = true;
        }

        public static Material For(Biome biome)
        {
            if (hidden || biome == Biome.Cavern || PoiBuild.recordAll) return null;
            if (!searched)
            {
                searched = true;
                skin = Resources.Load<Material>(resourcePath);
            }
            return skin;
        }
    }
}
