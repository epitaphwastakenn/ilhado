using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class MoleTone
    {
        static readonly int darkId = Shader.PropertyToID("_MoleDark");
        static readonly int middleId = Shader.PropertyToID("_MoleMiddle");
        static readonly int lightId = Shader.PropertyToID("_MoleLight");

        public static Color dark = new Color(0.27f, 0.25f, 0.26f, 1f);
        public static Color middle = new Color(0.4f, 0.37f, 0.34f, 1f);
        public static Color light = new Color(0.55f, 0.52f, 0.47f, 1f);
        public static Color dust = new Color(0.46f, 0.43f, 0.39f, 1f);

        public static void Learn(Vector3 position)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null) return;
            CaveRock rock = terrain.biome == Biome.Tundra || terrain.biome == Biome.Cavern ? CaveRock.Slate : terrain.biome == Biome.Desert ? CaveRock.RedRock : CaveRock.Basalt;
            float best = 30f;
            for (int i = 0; i < terrain.caves.Count; i++)
            {
                CaveLayout cave = terrain.caves[i];
                float gap = Mathf.Max(0f, Mathf.Max(Mathf.Max(cave.minX - position.x, position.x - cave.maxX), Mathf.Max(cave.minZ - position.z, position.z - cave.maxZ)));
                if (gap >= best) continue;
                best = gap;
                rock = cave.rock;
            }
            TerrainGenerator.CaveTones(rock, terrain.biome == Biome.Cavern, out dark, out middle, out light);
            float level = Mathf.Max(0.34f, middle.maxColorComponent);
            dust = Color.Lerp(middle, new Color(level, level * 0.96f, level * 0.9f, 1f), 0.4f);
            Upload();
        }

        static void Upload()
        {
            Shader.SetGlobalVector(darkId, dark.linear);
            Shader.SetGlobalVector(middleId, middle.linear);
            Shader.SetGlobalVector(lightId, light.linear);
        }

        public static void Stain(ParticleSystem[] dusty)
        {
            Color pale = Color.Lerp(dust, Color.white, 0.24f);
            for (int i = 0; i < dusty.Length; i++) Tint(dusty[i], pale, dust);
        }

        static void Tint(ParticleSystem system, Color a, Color b)
        {
            if (system == null) return;
            a.a = 1f;
            b.a = 1f;
            ParticleSystem.MainModule main = system.main;
            main.startColor = new ParticleSystem.MinMaxGradient(a, b);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => Upload();
    }
}
