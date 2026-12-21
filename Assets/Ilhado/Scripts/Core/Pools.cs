using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public interface IPoolable
    {
        void OnSpawned();
        void OnDespawned();
    }

    [NoAutoStaticsCleanup]
    public static class Pools
    {
        static readonly Dictionary<GameObject, Stack<GameObject>> stacks = new Dictionary<GameObject, Stack<GameObject>>();
        static Transform root;
        static PoolRunner runner;

        public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null)
        {
            if (prefab == null) return null;
            if (!stacks.TryGetValue(prefab, out Stack<GameObject> stack))
            {
                stack = new Stack<GameObject>();
                stacks[prefab] = stack;
            }
            GameObject instance = null;
            while (stack.Count > 0 && instance == null) instance = stack.Pop();
            PoolMember member;
            if (instance == null)
            {
                instance = Object.Instantiate(prefab, position, rotation, parent);
                member = instance.GetComponent<PoolMember>();
                if (member == null) member = instance.AddComponent<PoolMember>();
                member.prefab = prefab;
                member.poolables = instance.GetComponentsInChildren<IPoolable>(true);
            }
            else
            {
                member = instance.GetComponent<PoolMember>();
                instance.transform.SetParent(parent, false);
                instance.transform.SetPositionAndRotation(position, rotation);
                instance.transform.localScale = prefab.transform.localScale;
                instance.SetActive(true);
            }
            member.inPool = false;
            member.generation++;
            foreach (IPoolable poolable in member.poolables) poolable.OnSpawned();
            return instance;
        }

        public static T Spawn<T>(T prefab, Vector3 position, Quaternion rotation, Transform parent = null) where T : Component
        {
            if (prefab == null) return null;
            GameObject instance = Spawn(prefab.gameObject, position, rotation, parent);
            return instance != null ? instance.GetComponent<T>() : null;
        }

        public static void Despawn(GameObject instance)
        {
            if (instance == null) return;
            var member = instance.GetComponent<PoolMember>();
            if (member == null || member.prefab == null)
            {
                Object.Destroy(instance);
                return;
            }
            if (member.inPool) return;
            member.inPool = true;
            foreach (IPoolable poolable in member.poolables) poolable.OnDespawned();
            instance.SetActive(false);
            instance.transform.SetParent(EnsureRoot(), false);
            if (!stacks.TryGetValue(member.prefab, out Stack<GameObject> stack))
            {
                stack = new Stack<GameObject>();
                stacks[member.prefab] = stack;
            }
            stack.Push(instance);
        }

        public static void DespawnAfter(GameObject instance, float delay)
        {
            if (instance == null) return;
            EnsureRoot();
            runner.Add(instance, instance.GetComponent<PoolMember>(), delay);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Clear()
        {
            stacks.Clear();
            root = null;
            runner = null;
        }

        static Transform EnsureRoot()
        {
            if (root == null || runner == null)
            {
                var host = new GameObject("[Pools]");
                root = host.transform;
                runner = host.AddComponent<PoolRunner>();
            }
            return root;
        }
    }
}
