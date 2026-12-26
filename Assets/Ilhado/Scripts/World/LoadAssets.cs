using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class LoadAssets
    {
        static readonly List<UnityEngine.Object> kept = new List<UnityEngine.Object>();
        static readonly Queue<Func<ResourceRequest>> waiting = new Queue<Func<ResourceRequest>>();
        static ResourceRequest current;
        static bool prepared;
        static bool hasPlaces;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            kept.Clear();
            waiting.Clear();
            current = null;
            prepared = false;
            hasPlaces = false;
        }

        public static void Prepare()
        {
            if (prepared) return;
            prepared = true;
            current = Resources.LoadAsync<DeadzoneLibrary>(DeadzoneLibrary.resourcePath);
            waiting.Enqueue(() => Resources.LoadAsync<FireLibrary>(FireLibrary.resourcePath));
            waiting.Enqueue(() => Resources.LoadAsync<WeatherLibrary>(WeatherLibrary.resourcePath));
            waiting.Enqueue(() => Resources.LoadAsync<GasMaskLibrary>(GasMaskLibrary.resourcePath));
            waiting.Enqueue(() => Resources.LoadAsync<SecretLibrary>(SecretLibrary.resourcePath));
            waiting.Enqueue(() => Resources.LoadAsync<MoleLibrary>(MoleLibrary.resourcePath));
            waiting.Enqueue(() => Resources.LoadAsync<OrbitalLibrary>(OrbitalLibrary.resourcePath));
        }

        public static void Pump()
        {
            if (current == null || !current.isDone) return;
            UnityEngine.Object asset = current.asset;
            kept.Add(asset);
            if (asset is DeadzoneLibrary places) DeadzoneLibrary.Keep(places);
            hasPlaces = true;
            current = waiting.Count > 0 ? waiting.Dequeue()() : null;
        }

        public static IEnumerator<LoadPause> Places()
        {
            Prepare();
            ThreadPriority before = Application.backgroundLoadingPriority;
            Application.backgroundLoadingPriority = ThreadPriority.High;
            while (!hasPlaces) yield return LoadPause.nextFrame;
            Application.backgroundLoadingPriority = before;
        }

        public static IEnumerator<LoadPause> Settle()
        {
            Prepare();
            while (current != null) yield return LoadPause.nextFrame;
        }
    }
}
