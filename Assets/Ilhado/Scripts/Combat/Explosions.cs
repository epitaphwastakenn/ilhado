using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class Explosions
    {
        const float probeDepth = 3.2f;
        const int scorchCapacity = 24;

        static readonly GameObject[] scorches = new GameObject[scorchCapacity];
        static int scorchCursor;

        public static void Show(Vector3 position, float radius, bool large, bool heavy)
        {
            if (!CombatLibrary.canRender) return;
            FireLibrary library = FireLibrary.instance;
            if (library == null) return;
            BlastGround ground = Probe(position);
            float scale = heavy ? Mathf.Clamp(radius / 4f, 1f, 2.4f) : large ? Mathf.Clamp(radius / 4.4f, 0.55f, 2f) : Mathf.Clamp(radius * 0.5f, 0.45f, 1.6f);
            GameObject prefab = heavy ? library.blastHeavy : large ? library.blastLarge : library.blastSmall;
            if (ground.water && library.blastWater != null && large) prefab = library.blastWater;
            Vector3 origin = ground.near ? Vector3.Lerp(position, ground.point + ground.normal * 0.15f, large ? 0.7f : 0f) : position;
            VultoDirector.Blast(position, radius);
            Vector3 up = ground.near && !ground.water ? Vector3.Slerp(Vector3.up, ground.normal, 0.6f) : Vector3.up;
            GameObject instance = Pools.Spawn(prefab, origin, Quaternion.FromToRotation(Vector3.up, up));
            if (instance == null) return;
            instance.transform.localScale = Vector3.one * scale;
            var effect = instance.GetComponent<ExplosionFx>();
            if (effect != null) effect.Play(ground, scale);
            if (large && ground.near && !ground.terrain && !ground.water) Scorch(library, ground, Mathf.Clamp(radius * 0.75f, 1.6f, 5.5f));
        }

        public static BlastGround Probe(Vector3 position)
        {
            var ground = new BlastGround { point = position, normal = Vector3.up, surface = ShotSurface.Dirt };
            TerrainGenerator terrain = Game.terrain;
            bool world = terrain != null && terrain.isGenerated;
            if (world && terrain.GetHeight(position.x, position.z) < terrain.WaterLevelAt(position.x, position.z) - 0.15f && position.y < terrain.seaLevel + 1.6f)
            {
                ground.near = true;
                ground.water = true;
                ground.point = new Vector3(position.x, terrain.seaLevel, position.z);
            }
            else if (Physics.Raycast(position + Vector3.up * 0.6f, Vector3.down, out RaycastHit hit, probeDepth + 0.6f, Layers.groundMask, QueryTriggerInteraction.Ignore))
            {
                ground.near = true;
                ground.point = hit.point;
                ground.normal = hit.normal;
                ground.collider = hit.collider;
                StructurePiece piece = hit.collider.GetComponentInParent<StructurePiece>();
                ground.terrain = piece == null && world && Mathf.Abs(hit.point.y - terrain.SurfaceHeight(hit.point.x, hit.point.z)) < 0.3f;
                ground.surface = ShotFx.Classify(hit.collider, piece, hit.point);
            }
            Colors(ref ground, world ? terrain : null);
            return ground;
        }

        static void Colors(ref BlastGround ground, TerrainGenerator terrain)
        {
            Color dirt = Palette.ColorOf(Swatch.Dirt);
            Color light;
            Color chunk;
            switch (ground.surface)
            {
                case ShotSurface.Sand:
                    light = Palette.ColorOf(Swatch.DuneLight);
                    chunk = Palette.ColorOf(Swatch.DesertSandDark);
                    break;
                case ShotSurface.Snow:
                    light = Palette.ColorOf(Swatch.Snow);
                    chunk = Palette.ColorOf(Swatch.SnowShadow);
                    break;
                case ShotSurface.Wood:
                    light = Palette.ColorOf(Swatch.PlankLight);
                    chunk = Palette.ColorOf(Swatch.PlankDark);
                    break;
                case ShotSurface.Metal:
                    light = Palette.ColorOf(Swatch.StoneDust);
                    chunk = Palette.ColorOf(Swatch.MetalPlateDark);
                    break;
                case ShotSurface.Stone:
                    light = Palette.ColorOf(Swatch.StoneDust);
                    chunk = Palette.ColorOf(Swatch.ConcreteDark);
                    break;
                default:
                    light = Color.Lerp(dirt, Palette.ColorOf(Swatch.StoneDust), 0.35f);
                    chunk = Color.Lerp(dirt, Palette.ColorOf(Swatch.Soil), 0.5f);
                    break;
            }
            if (ground.terrain && terrain != null && terrain.TryGroundColorAt(ground.point.x, ground.point.z, out Color soil) && ground.surface != ShotSurface.Dirt) light = Color.Lerp(light, soil, 0.5f);
            ground.dustLight = Color.Lerp(light, Color.white, 0.12f);
            ground.dustDark = Color.Lerp(light, chunk, 0.65f);
            ground.chunkLight = Color.Lerp(chunk, light, 0.4f);
            ground.chunkDark = Color.Lerp(chunk, Color.black, 0.35f);
        }

        public static void Scorch(FireLibrary library, BlastGround ground, float size)
        {
            if (library.scorch == null || ground.normal.sqrMagnitude < 0.01f) return;
            Vector3 hint = Mathf.Abs(ground.normal.y) > 0.95f ? Vector3.forward : Vector3.up;
            Quaternion rotation = Quaternion.LookRotation(ground.normal, hint) * Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            for (int attempt = 0; attempt < 4 && Overhang(ground.point, ground.normal, rotation, size * 0.36f); attempt++) size *= 0.68f;
            GameObject previous = scorches[scorchCursor];
            if (previous != null && previous.activeInHierarchy) Pools.Despawn(previous);
            Transform parent = null;
            if (ground.collider != null && (ground.collider.GetComponentInParent<StructurePiece>() != null || ground.collider.attachedRigidbody != null)) parent = ground.collider.transform;
            GameObject mark = Pools.Spawn(library.scorch, ground.point + ground.normal * 0.015f, rotation, parent);
            if (mark == null) return;
            Vector3 lossy = parent != null ? parent.lossyScale : Vector3.one;
            float uniform = Mathf.Max(0.001f, (Mathf.Abs(lossy.x) + Mathf.Abs(lossy.y) + Mathf.Abs(lossy.z)) / 3f);
            mark.transform.localScale = Vector3.one * (size / uniform);
            scorches[scorchCursor] = mark;
            scorchCursor = (scorchCursor + 1) % scorchCapacity;
        }

        static bool Overhang(Vector3 point, Vector3 normal, Quaternion rotation, float reach)
        {
            int misses = 0;
            for (int i = 0; i < 4; i++)
            {
                Vector3 corner = point + rotation * new Vector3(i < 2 ? -reach : reach, i % 2 == 0 ? -reach : reach, 0f);
                if (!Physics.Raycast(corner + normal * 0.25f, -normal, 0.45f, Layers.groundMask, QueryTriggerInteraction.Ignore)) misses++;
            }
            return misses > 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            for (int i = 0; i < scorches.Length; i++) scorches[i] = null;
            scorchCursor = 0;
        }
    }
}
