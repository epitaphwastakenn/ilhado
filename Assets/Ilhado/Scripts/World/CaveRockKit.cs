using UnityEngine;

namespace Ilhado
{
    public enum CaveRockForm
    {
        Block,
        Slab,
        Pillar,
        Shard,
        Pebble
    }

    [System.Serializable]
    public sealed class CaveRockShape
    {
        public string name;
        public CaveRockForm form;
        public Vector3 half;
        public Vector3[] points;
        public Vector3[] normals;
        public int[] triangles;
    }

    public sealed class CaveRockKit : ScriptableObject
    {
        public CaveRockShape[] shapes;
    }
}
