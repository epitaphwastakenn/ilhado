using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public sealed class MoleWreck
    {
        struct Hit
        {
            public CaveProp prop;
            public float along;
        }

        const float reach = 0.35f;
        const float blastReach = 4.5f;
        const float weakReach = 2.6f;
        const float spacing = 0.4f;

        static readonly List<CaveProp> mending = new List<CaveProp>();
        static readonly Collider[] caught = new Collider[64];
        static GameObject splinters;
        static float nextMend;

        readonly MolePath path;
        readonly float scale;
        readonly List<Hit> ahead = new List<Hit>();
        readonly List<CaveProp> close = new List<CaveProp>();
        readonly List<CaveProp> broken = new List<CaveProp>();
        readonly List<Renderer> hidden = new List<Renderer>();
        readonly List<Collider> loose = new List<Collider>();
        readonly HashSet<LootCrate> crates = new HashSet<LootCrate>();
        float nextLook;
        int next;
        bool blasted;

        public int expected => ahead.Count;
        public int brokenCount => broken.Count;
        public int crateCount => crates.Count;
        public IReadOnlyList<CaveProp> pieces => broken;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            mending.Clear();
            splinters = null;
            nextMend = 0f;
        }

        public MoleWreck(MoleData mole, MolePath road)
        {
            path = road;
            scale = mole.scale;
            TerrainGenerator terrain = Game.terrain;
            int index = terrain.CaveIndexAt(mole.target + Vector3.up * 1.3f);
            IReadOnlyList<CaveProp> props = index >= 0 ? terrain.CavePropsOf(terrain.caves[index]) : null;
            if (props == null) return;
            float radius = MoleRig.radius * scale + 0.2f;
            for (int i = 0; i < props.Count; i++)
            {
                float along = Meets(props[i].bounds, radius);
                if (along < float.MaxValue) ahead.Add(new Hit { prop = props[i], along = along });
                else if (props[i].bounds.SqrDistance(road.end) < (blastReach + MoleRig.length) * (blastReach + MoleRig.length)) close.Add(props[i]);
            }
            ahead.Sort((a, b) => a.along.CompareTo(b.along));
        }

        float Meets(Bounds bounds, float radius)
        {
            if (bounds.SqrDistance(path.At(path.run * 0.5f)) > (path.run * 0.5f + radius + 2f) * (path.run * 0.5f + radius + 2f)) return float.MaxValue;
            for (float along = -0.4f; along <= path.run + reach; along += spacing)
            {
                if (bounds.SqrDistance(path.At(along)) < radius * radius) return along;
            }
            return float.MaxValue;
        }

        public void Step(MolePhase phase, MoleData mole, bool visible)
        {
            if (phase.state == MoleState.Bore) return;
            float tip = phase.tip + reach;
            bool live = phase.state < MoleState.Dead;
            while (next < ahead.Count && ahead[next].along <= tip)
            {
                Hit hit = ahead[next++];
                Smash(hit.prop, visible && live && tip - hit.along < 3f);
            }
            Vector3 core = path.At(Mathf.Max(0.5f, phase.tip - 1.6f * scale));
            if (phase.state == MoleState.Gone && !blasted)
            {
                blasted = true;
                float size = mole.stopped > 0f ? weakReach : blastReach;
                for (int i = 0; i < close.Count; i++)
                {
                    Bounds bounds = close[i].bounds;
                    if (bounds.SqrDistance(core) < size * size && MoleSound.Rock(core, bounds.center) < 1f) Smash(close[i], visible && phase.age < 1f);
                }
            }
            if (Time.time < nextLook) return;
            nextLook = Time.time + (phase.state == MoleState.Gone ? 2f : 0.15f);
            Look(phase, visible && live);
        }

        void Smash(CaveProp prop, bool loud)
        {
            broken.Add(prop);
            if (prop.Break() && loud) Burst(prop.kind, prop.bounds, prop.from, prop.to, path.direction);
        }

        void Look(MolePhase phase, bool loud)
        {
            float radius = MoleRig.radius * scale + 0.1f;
            for (float along = Mathf.Min(phase.tip, path.run); along > -0.5f; along -= loud ? 100f : 1.6f)
            {
                int count = Physics.OverlapSphereNonAlloc(path.At(along), radius, caught, Layers.defaultMask | Layers.worldMask | Layers.structureMask | Layers.itemMask, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < count; i++)
                {
                    LootCrate crate = caught[i].GetComponentInParent<LootCrate>();
                    if (crate == null || !crates.Add(crate)) continue;
                    Bounds bounds = caught[i].bounds;
                    foreach (Renderer part in crate.GetComponentsInChildren<Renderer>())
                    {
                        if (!part.enabled) continue;
                        part.enabled = false;
                        hidden.Add(part);
                    }
                    foreach (Collider part in crate.GetComponentsInChildren<Collider>())
                    {
                        if (!part.enabled) continue;
                        part.enabled = false;
                        loose.Add(part);
                    }
                    if (loud) Burst(CavePropKind.Wood, bounds, bounds.center, bounds.center, path.direction);
                }
            }
        }

        static void Burst(CavePropKind kind, Bounds bounds, Vector3 from, Vector3 to, Vector3 way)
        {
            MoleLibrary library = MoleLibrary.instance;
            if (kind == CavePropKind.Pebble || library == null) return;
            Vector3 center = bounds.center;
            float tall = Mathf.Max(bounds.size.y, 0.3f);
            if (kind == CavePropKind.Wood)
            {
                GameObject chips = Splinters();
                bool wide = (to - from).sqrMagnitude > 1f;
                Quaternion turn = wide ? Quaternion.LookRotation(Vector3.Cross(to - from, Vector3.up)) : Quaternion.LookRotation(way);
                float size = Mathf.Clamp(tall / 2.2f, 0.45f, 1.3f);
                var foot = new Vector3(center.x, bounds.min.y, center.z);
                for (int i = 0; chips != null && i < (wide ? 3 : 1); i++) Vfx.Spawn(chips, wide ? Vector3.Lerp(from, to, i * 0.5f) + Vector3.up * (i == 1 ? tall * 0.45f : 0f) : foot, turn, size);
                Sfx.PlayAt(SfxId.BuildBreak, center, wide ? 1f : 0.8f, wide ? 0.85f : Random.Range(1f, 1.15f));
                if (!wide && tall < 0.8f) return;
            }
            else
            {
                if (library.dustHeavy != null) Pools.DespawnAfter(Pools.Spawn(library.dustHeavy, new Vector3(center.x, Mathf.Min(bounds.max.y, bounds.min.y + 2f), center.z), Quaternion.identity), 5f);
                Sfx.PlayAt(SfxId.RockBreak, center, 0.9f, kind == CavePropKind.Crystal ? 1.3f : Random.Range(0.85f, 1f));
                if (kind == CavePropKind.Crystal) Sfx.PlayAt(SfxId.JarBreak, center, 0.7f, 1.35f);
            }
            if (library.crush == null) return;
            GameObject burst = Pools.Spawn(library.crush, center, Quaternion.LookRotation(way));
            burst.transform.localScale = library.crush.transform.localScale * Mathf.Clamp(bounds.size.magnitude / 3.4f, 0.4f, 1f);
            Pools.DespawnAfter(burst, 3f);
        }

        static GameObject Splinters()
        {
            if (splinters != null) return splinters;
            BuildCatalog catalog = Game.data != null ? Game.data.buildCatalog : null;
            BuildPiece piece = catalog != null ? catalog.Find("porta_madeira") : null;
            StructurePiece door = piece != null && piece.prefab != null ? piece.prefab.GetComponent<StructurePiece>() : null;
            splinters = door != null ? door.debrisPrefab : null;
            return splinters;
        }

        public void Restore()
        {
            MoleLibrary library = MoleLibrary.instance;
            PlayerAgent local = CombatLibrary.canRender ? Game.localPlayer : null;
            int puffs = 0;
            for (int i = 0; i < broken.Count; i++)
            {
                CaveProp prop = broken[i];
                prop.Release();
                if (!prop.TryMend(false)) mending.Add(prop);
                else if (!prop.isBroken && prop.kind != CavePropKind.Pebble && puffs < 8 && local != null && library != null && library.dustLight != null && prop.bounds.SqrDistance(local.transform.position) < 900f)
                {
                    puffs++;
                    Pools.DespawnAfter(Pools.Spawn(library.dustLight, prop.bounds.center + Vector3.up * prop.bounds.extents.y, Quaternion.identity), 5f);
                }
            }
            for (int i = 0; i < hidden.Count; i++)
            {
                if (hidden[i] != null) hidden[i].enabled = true;
            }
            for (int i = 0; i < loose.Count; i++)
            {
                if (loose[i] != null) loose[i].enabled = true;
            }
            broken.Clear();
            hidden.Clear();
            loose.Clear();
            crates.Clear();
        }

        public static void Mend(bool force)
        {
            if (mending.Count == 0 || !force && Time.time < nextMend) return;
            nextMend = Time.time + 2f;
            for (int i = mending.Count - 1; i >= 0; i--)
            {
                if (mending[i].TryMend(force)) mending.RemoveAt(i);
            }
        }
    }
}
