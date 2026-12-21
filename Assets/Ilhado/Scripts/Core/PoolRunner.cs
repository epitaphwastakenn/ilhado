using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public class PoolRunner : MonoBehaviour
    {
        struct Pending
        {
            public GameObject instance;
            public PoolMember member;
            public int generation;
            public float time;
        }

        readonly List<Pending> pending = new List<Pending>();

        public void Add(GameObject instance, PoolMember member, float delay)
        {
            var entry = new Pending { instance = instance, member = member, generation = member != null ? member.generation : 0, time = Time.time + delay };
            pending.Add(entry);
        }

        void Update()
        {
            float now = Time.time;
            for (int i = pending.Count - 1; i >= 0; i--)
            {
                if (i >= pending.Count) continue;
                Pending entry = pending[i];
                if (entry.instance == null)
                {
                    pending.RemoveAt(i);
                    continue;
                }
                if (now < entry.time) continue;
                pending.RemoveAt(i);
                if (entry.member == null || entry.member.generation == entry.generation) Pools.Despawn(entry.instance);
            }
        }
    }
}
