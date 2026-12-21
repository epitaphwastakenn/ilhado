using System;
using UnityEngine;

namespace Ilhado
{
    public enum SeaHabitat
    {
        Sand,
        Meadow,
        Reef
    }

    [Serializable]
    public class SeaPlantKind
    {
        public string name;
        public Mesh mesh;
        public Material material;
        public SeaHabitat habitat;
        public bool fresh;
        public Vector2 depth = new Vector2(1f, 12f);
        public Vector2 scale = new Vector2(0.8f, 1.2f);
        public float share = 1f;
        public float tall = 0.4f;
        public float tilt = 0.6f;
        public float bury = 0.03f;
    }

    [Serializable]
    public class SeaFishKind
    {
        public string name;
        public Mesh mesh;
        public Material material;
        public bool fresh;
        public Vector2 depth = new Vector2(2.2f, 12f);
        public Vector2Int count = new Vector2Int(8, 16);
        public Vector2 size = new Vector2(0.2f, 0.28f);
        public float spread = 1.1f;
        public float speed = 0.9f;
        public float share = 1f;
    }

    [Serializable]
    public class SeaLifeSet
    {
        public Biome biome;
        public SeaPlantKind[] plants = new SeaPlantKind[0];
        public SeaFishKind[] fish = new SeaFishKind[0];
    }
}
