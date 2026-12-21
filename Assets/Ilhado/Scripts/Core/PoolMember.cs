using UnityEngine;

namespace Ilhado
{
    public class PoolMember : MonoBehaviour
    {
        public GameObject prefab;
        public bool inPool;
        public int generation;
        public IPoolable[] poolables = new IPoolable[0];
    }
}
