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
        static bool urgent;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            kept.Clear();
            waiting.Clear();
            current = null;
            prepared = false;
            hasPlaces = false;
            urgent = false;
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
            if (current != null)
            {
                if (!current.isDone) return;
                UnityEngine.Object asset = current.asset;
                kept.Add(asset);
                if (asset is DeadzoneLibrary places) DeadzoneLibrary.Keep(places);
                current = null;
                hasPlaces = true;
            }
            if (!urgent && waiting.Count > 0) current = waiting.Dequeue()();
        }

        public static IEnumerator<LoadPause> Places()
        {
            Prepare();
            ThreadPriority before = Hurry();
            try
            {
                while (!hasPlaces) yield return LoadPause.nextFrame;
            }
            finally
            {
                Relax(before);
            }
        }

        public static IEnumerator<LoadPause> Urgent<T>(string path, Action<T> found) where T : UnityEngine.Object
        {
            ThreadPriority before = Hurry();
            try
            {
                while (current != null) yield return LoadPause.nextFrame;
                ResourceRequest request = Resources.LoadAsync<T>(path);
                while (!request.isDone) yield return LoadPause.nextFrame;
                found(request.asset as T);
            }
            finally
            {
                Relax(before);
            }
        }

        static ThreadPriority Hurry()
        {
            urgent = true;
            ThreadPriority before = Application.backgroundLoadingPriority;
            Application.backgroundLoadingPriority = ThreadPriority.High;
            return before;
        }

        static void Relax(ThreadPriority before)
        {
            urgent = false;
            Application.backgroundLoadingPriority = before;
        }

        public static IEnumerator<LoadPause> Settle()
        {
            Prepare();
            while (current != null || waiting.Count > 0) yield return LoadPause.nextFrame;
        }
    }
}
