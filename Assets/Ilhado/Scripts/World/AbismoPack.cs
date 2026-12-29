using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Collections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AbismoPack
    {
        sealed class Load
        {
            public AbismoSet set;
            public AbismoMatter.Bale[] bales;
            public Task work;
            public int raised;

            public void Next()
            {
                MeshFilter filter = set.woven[raised];
                Mesh mesh = bales[raised].Raise(filter.name);
                raised++;
                filter.sharedMesh = mesh;
                living.Add(mesh);
            }
        }

        static readonly Dictionary<AbismoSet, Load> loads = new Dictionary<AbismoSet, Load>();
        static readonly List<Mesh> living = new List<Mesh>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            loads.Clear();
            living.Clear();
        }

        public static void Begin(GameObject prefab)
        {
            if (prefab != null && prefab.TryGetComponent(out AbismoSet set)) Open(set);
        }

        static Load Open(AbismoSet set)
        {
            if (set.weave == null) return null;
            if (loads.TryGetValue(set, out Load load)) return load;
            NativeArray<byte> source = set.weave.GetData<byte>();
            AbismoMatter.Bale[] bales = AbismoMatter.Bale.Open(source);
            var tasks = new Task[bales.Length];
            for (int i = 0; i < bales.Length; i++)
            {
                AbismoMatter.Bale bale = bales[i];
                bale.Prepare();
                tasks[i] = Task.Run(() => bale.Unroll(source));
            }
            load = new Load { set = set, bales = bales, work = Task.WhenAll(tasks) };
            loads.Add(set, load);
            return load;
        }

        public static IEnumerator<LoadPause> Ready(GameObject prefab)
        {
            Load load = prefab != null && prefab.TryGetComponent(out AbismoSet set) ? Open(set) : null;
            if (load == null) yield break;
            if (!load.work.IsCompleted) yield return LoadPause.Wait(load.work);
            load.work.GetAwaiter().GetResult();
            while (load.raised < load.bales.Length)
            {
                load.Next();
                if (load.raised % 8 == 0) yield return LoadPause.slice;
            }
        }

        public static void Fill(GameObject prefab)
        {
            Load load = prefab != null && prefab.TryGetComponent(out AbismoSet set) ? Open(set) : null;
            if (load == null || load.raised == load.bales.Length) return;
            load.work.GetAwaiter().GetResult();
            while (load.raised < load.bales.Length) load.Next();
        }

        public static IEnumerator<LoadPause> Release(Transform world, HashSet<MeshRenderer> joined, List<Object> owned)
        {
            if (living.Count == 0 || AbismoJoin.apart || PoiBuild.recordAll || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) yield break;
            var shown = new HashSet<Mesh>();
            foreach (MeshRenderer renderer in world.GetComponentsInChildren<MeshRenderer>(true)) if (!joined.Contains(renderer) && renderer.TryGetComponent(out MeshFilter filter) && filter.sharedMesh != null) shown.Add(filter.sharedMesh);
            var spare = new List<Mesh>(living);
            Forget();
            living.Clear();
            for (int i = 0; i < spare.Count; i++) owned.Add(spare[i]);
            yield return LoadPause.slice;
            for (int i = 0; i < spare.Count; i++)
            {
                Mesh mesh = spare[i];
                if (!shown.Contains(mesh))
                {
                    Bounds room = mesh.bounds;
                    mesh.Clear(true);
                    mesh.bounds = room;
                }
                mesh.UploadMeshData(true);
                if (i % 16 == 0) yield return LoadPause.slice;
            }
        }

        public static void Drop()
        {
            Forget();
            for (int i = 0; i < living.Count; i++)
            {
                if (living[i] == null) continue;
                if (Application.isPlaying) Object.Destroy(living[i]);
                else Object.DestroyImmediate(living[i]);
            }
            living.Clear();
        }

        static void Forget()
        {
            foreach (Load load in loads.Values)
            {
                try
                {
                    load.work.Wait();
                }
                catch (System.AggregateException error)
                {
                    Debug.LogException(error);
                }
                for (int i = load.raised; i < load.bales.Length; i++) load.bales[i].Free();
                if (load.set == null) continue;
                foreach (MeshFilter filter in load.set.woven) if (filter != null) filter.sharedMesh = null;
            }
            loads.Clear();
            AbismoMatter.ForgetRolls();
        }
    }
}
