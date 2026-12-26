using System;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public struct LumeGlow
    {
        public Vector3 point;
        public float radius;
        public float power;
        public int tone;
    }

    [DisallowMultipleComponent]
    public class LumeBody : MonoBehaviour
    {
        public LumeGlow pool;
        public LumeGlow[] halos = new LumeGlow[0];
        public bool hums;
        public bool puffs;
    }
}
