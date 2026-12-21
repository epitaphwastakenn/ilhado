using UnityEngine;

namespace Ilhado
{
    public static class Vfx
    {
        public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation, float scale = 1f, Transform parent = null)
        {
            GameObject instance = Pools.Spawn(prefab, position, rotation, parent);
            if (instance != null) instance.transform.localScale = prefab.transform.localScale * scale;
            return instance;
        }
    }
}
