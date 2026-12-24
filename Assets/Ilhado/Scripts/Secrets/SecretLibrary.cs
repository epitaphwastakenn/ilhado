using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class SecretLibrary : ScriptableObject
    {
        public const string resourcePath = "Segredos";

        static SecretLibrary cached;
        static bool searched;

        public GameObject[] doors = new GameObject[0];
        public Paper[] papers = new Paper[0];

        [Serializable]
        public struct Paper
        {
            public string model;
            public GameObject prefab;
        }

        public static SecretLibrary instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<SecretLibrary>(resourcePath);
                }
                return cached;
            }
        }

        public GameObject DoorFor(string tone)
        {
            int index = Array.IndexOf(SecretVault.tones, tone);
            return index >= 0 && index < doors.Length ? doors[index] : null;
        }

        public GameObject PaperFor(string model)
        {
            for (int i = 0; i < papers.Length; i++) if (papers[i].model == model) return papers[i].prefab;
            return null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            cached = null;
            searched = false;
        }
    }
}
