using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum ShotSurface : byte
    {
        Dirt,
        Sand,
        Snow,
        Wood,
        Stone,
        Metal,
        Flesh,
        Creature,
        Foliage
    }

    [NoAutoStaticsCleanup]
    public static class ShotFx
    {
        const int holeCapacity = 64;

        static readonly Dictionary<Collider, ShotSurface> tags = new Dictionary<Collider, ShotSurface>(512);
        static readonly GameObject[] holes = new GameObject[holeCapacity];
        static readonly List<Collider> deadTags = new List<Collider>(64);
        static int holeCursor;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            tags.Clear();
            for (int i = 0; i < holes.Length; i++) holes[i] = null;
            holeCursor = 0;
        }

        public static void Tag(Collider collider, ShotSurface surface)
        {
            if (collider == null) return;
            if (tags.Count >= 8192) PruneTags();
            tags[collider] = surface;
        }

        static void PruneTags()
        {
            deadTags.Clear();
            foreach (KeyValuePair<Collider, ShotSurface> pair in tags)
            {
                if (pair.Key == null) deadTags.Add(pair.Key);
            }
            for (int i = 0; i < deadTags.Count; i++) tags.Remove(deadTags[i]);
            deadTags.Clear();
        }

        public static void Tag(Collider collider, Swatch swatch) => Tag(collider, SurfaceOf(swatch));

        public static ShotSurface SurfaceOf(Swatch swatch)
        {
            switch (swatch)
            {
                case Swatch.BarkLight:
                case Swatch.BarkDark:
                case Swatch.WoodLight:
                case Swatch.WoodDark:
                case Swatch.PlankLight:
                case Swatch.PlankDark:
                case Swatch.DeadWood:
                case Swatch.TreantBark:
                case Swatch.Paper: return ShotSurface.Wood;
                case Swatch.MetalLight:
                case Swatch.MetalDark:
                case Swatch.MetalPlate:
                case Swatch.MetalPlateDark:
                case Swatch.Rust:
                case Swatch.Gold:
                case Swatch.Coin:
                case Swatch.Hazard:
                case Swatch.MechaYellow:
                case Swatch.MechaGray: return ShotSurface.Metal;
                case Swatch.Sand:
                case Swatch.SandWet:
                case Swatch.DesertSand:
                case Swatch.DesertSandDark: return ShotSurface.Sand;
                case Swatch.Snow:
                case Swatch.SnowShadow:
                case Swatch.Ice:
                case Swatch.IceDark:
                case Swatch.FrozenGrass: return ShotSurface.Snow;
                case Swatch.GrassLight:
                case Swatch.GrassMid:
                case Swatch.GrassDark:
                case Swatch.CavernGrass:
                case Swatch.CavernGrassTip:
                case Swatch.CavernMoss:
                case Swatch.CavernMossDark:
                case Swatch.Dirt:
                case Swatch.Clay: return ShotSurface.Dirt;
                case Swatch.LeafLight:
                case Swatch.LeafMid:
                case Swatch.LeafDark:
                case Swatch.BushGreen:
                case Swatch.PalmLeaf:
                case Swatch.DryBush:
                case Swatch.Cactus:
                case Swatch.CactusDark:
                case Swatch.Tarp:
                case Swatch.ClothWhite:
                case Swatch.ClothGray:
                case Swatch.ClothBlack:
                case Swatch.ClothRed:
                case Swatch.ClothBlue:
                case Swatch.ClothNavy:
                case Swatch.ClothGreen:
                case Swatch.ClothOlive:
                case Swatch.ClothKhaki:
                case Swatch.ClothBrown:
                case Swatch.ClothYellow:
                case Swatch.ClothPink:
                case Swatch.ClothOrange:
                case Swatch.Leather: return ShotSurface.Foliage;
                default: return ShotSurface.Stone;
            }
        }

        public static ShotSurface Classify(Collider collider, StructurePiece piece, Vector3 point)
        {
            if (piece != null) return piece.tier == BuildTier.Wood ? ShotSurface.Wood : piece.tier == BuildTier.Metal ? ShotSurface.Metal : ShotSurface.Stone;
            if (collider != null && tags.Count > 0 && tags.TryGetValue(collider, out ShotSurface tagged)) return tagged;
            WorldDoor door = collider != null ? collider.GetComponentInParent<WorldDoor>() : null;
            if (door != null) return door.doorway.military ? ShotSurface.Metal : ShotSurface.Wood;
            ResourceNode node = collider != null ? collider.GetComponentInParent<ResourceNode>() : null;
            if (node != null)
            {
                switch (node.kind)
                {
                    case ResourceKind.Wood: return ShotSurface.Wood;
                    case ResourceKind.Berry: return ShotSurface.Foliage;
                    default: return ShotSurface.Stone;
                }
            }
            TerrainGenerator terrain = Game.terrain;
            if (terrain != null && terrain.isGenerated && Mathf.Abs(point.y - terrain.GetHeight(point.x, point.z)) < 0.35f) return Ground(terrain, point);
            return ShotSurface.Stone;
        }

        static ShotSurface Ground(TerrainGenerator terrain, Vector3 point)
        {
            if (!terrain.TrySwatchAt(point.x, point.z, out Swatch swatch)) return ShotSurface.Dirt;
            ShotSurface surface = SurfaceOf(swatch);
            return surface == ShotSurface.Foliage || surface == ShotSurface.Wood || surface == ShotSurface.Metal ? ShotSurface.Dirt : surface;
        }

        public static ShotSurface CreatureOf(Component target)
        {
            if (target == null) return ShotSurface.Creature;
            if (target.GetComponentInParent<PlayerAgent>() != null) return ShotSurface.Flesh;
            Enemy enemy = target as Enemy;
            if (enemy == null) enemy = target.GetComponentInParent<Enemy>();
            if (enemy != null) return enemy.guns != null && enemy.guns.Length > 0 ? ShotSurface.Flesh : ShotSurface.Creature;
            if (target is MechaBandido || target.GetComponentInParent<MechaBandido>() != null) return ShotSurface.Metal;
            if (target is GalleonAnchor || target.GetComponentInParent<GalleonAnchor>() != null) return ShotSurface.Metal;
            if (target is GaleaoMaldito || target.GetComponentInParent<GaleaoMaldito>() != null) return ShotSurface.Wood;
            if (target is ReiOco || target is HollowPlate || target.GetComponentInParent<ReiOco>() != null) return ShotSurface.Metal;
            if (target is ArvoreAncia || target.GetComponentInParent<ArvoreAncia>() != null) return ShotSurface.Wood;
            if (target is GolemCrystal || target is GolemGelo || target is FortalezaViva || target.GetComponentInParent<GolemCrystal>() != null || target.GetComponentInParent<GolemGelo>() != null) return ShotSurface.Stone;
            if (target is GeodeCrystal || target is DragaoGeodo || target.GetComponentInParent<GeodeCrystal>() != null || target.GetComponentInParent<DragaoGeodo>() != null) return ShotSurface.Stone;
            return ShotSurface.Creature;
        }

        public static GameObject ImpactPrefab(ShotSurface surface)
        {
            CombatLibrary lib = CombatLibrary.instance;
            ShotFxLibrary fx = ShotFxLibrary.instance;
            if (lib == null) return null;
            switch (surface)
            {
                case ShotSurface.Sand: return fx != null && fx.impactSand != null ? fx.impactSand : lib.impactDirt;
                case ShotSurface.Snow: return fx != null && fx.impactSnow != null ? fx.impactSnow : lib.impactDirt;
                case ShotSurface.Wood: return lib.impactWood;
                case ShotSurface.Stone: return fx != null && fx.impactStone != null ? fx.impactStone : lib.impactMetal;
                case ShotSurface.Metal: return lib.impactMetal;
                case ShotSurface.Flesh: return lib.impactFlesh;
                case ShotSurface.Creature: return fx != null && fx.impactCreature != null ? fx.impactCreature : lib.impactFlesh;
                default: return lib.impactDirt;
            }
        }

        public static SfxId ImpactSound(ShotSurface surface)
        {
            switch (surface)
            {
                case ShotSurface.Wood: return SfxId.ImpactWood;
                case ShotSurface.Stone: return SfxId.ImpactStone;
                case ShotSurface.Metal: return SfxId.ImpactMetal;
                case ShotSurface.Flesh: return SfxId.ImpactFlesh;
                case ShotSurface.Creature: return SfxId.ImpactCreature;
                default: return SfxId.ImpactDirt;
            }
        }

        public static void Impact(ShotSurface surface, Vector3 point, Vector3 normal, float damage, Collider collider, bool sound)
        {
            float caliber = Mathf.Clamp(0.75f + damage / 70f, 0.8f, 1.9f);
            ProjectileSystem.SpawnEffect(ImpactPrefab(surface), point, normal, caliber);
            if (sound)
            {
                float volume = Mathf.Clamp(0.55f + damage / 110f, 0.55f, 1f);
                float pitch = Random.Range(0.92f, 1.1f) * Mathf.Lerp(1.08f, 0.88f, Mathf.InverseLerp(15f, 120f, damage));
                Sfx.PlayAt(ImpactSound(surface), point, surface == ShotSurface.Foliage ? volume * 0.5f : volume, pitch);
            }
            if (surface == ShotSurface.Flesh || surface == ShotSurface.Creature || surface == ShotSurface.Snow || surface == ShotSurface.Sand || surface == ShotSurface.Foliage) return;
            if (collider != null && collider.GetComponentInParent<ResourceNode>() != null) return;
            Hole(point, normal, Mathf.Lerp(0.07f, 0.14f, Mathf.InverseLerp(15f, 160f, damage)), collider);
        }

        public static void Hole(Vector3 point, Vector3 normal, float size, Collider collider)
        {
            ShotFxLibrary fx = ShotFxLibrary.instance;
            if (fx == null || fx.bulletHole == null || !CombatLibrary.canRender) return;
            if (normal.sqrMagnitude < 0.0001f) return;
            normal.Normalize();
            GameObject previous = holes[holeCursor];
            if (previous != null && previous.activeInHierarchy) Pools.Despawn(previous);
            Transform parent = null;
            if (collider != null && (collider.GetComponentInParent<StructurePiece>() != null || collider.attachedRigidbody != null)) parent = collider.transform;
            Vector3 hint = Mathf.Abs(normal.y) > 0.95f ? Vector3.forward : Vector3.up;
            Quaternion rotation = Quaternion.LookRotation(normal, hint) * Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            GameObject hole = Pools.Spawn(fx.bulletHole, point + normal * 0.012f, rotation, parent);
            if (hole == null) return;
            Vector3 lossy = parent != null ? parent.lossyScale : Vector3.one;
            float uniform = Mathf.Max(0.001f, (Mathf.Abs(lossy.x) + Mathf.Abs(lossy.y) + Mathf.Abs(lossy.z)) / 3f);
            hole.transform.localScale = fx.bulletHole.transform.localScale * (size / uniform);
            holes[holeCursor] = hole;
            holeCursor = (holeCursor + 1) % holeCapacity;
        }

        public static GameObject FlashPrefab(WeaponDefinition weapon, bool view)
        {
            CombatLibrary lib = CombatLibrary.instance;
            ShotFxLibrary fx = ShotFxLibrary.instance;
            if (lib == null) return null;
            GameObject fallback = view ? lib.muzzleFlashView : lib.muzzleFlashWorld;
            if (weapon == null || fx == null) return fallback;
            CrystalLibrary crystal = OverCrystal.IsLit(weapon.fitted) ? CrystalLibrary.instance : null;
            if (crystal != null) return view ? crystal.flashView : crystal.flashWorld;
            GameObject conjured = weapon.magic != MagicKind.None && MagicLibrary.instance != null ? MagicLibrary.instance.FlashOf(weapon.magic, view) : null;
            if (conjured != null) return conjured;
            GunVoice voice = GunAudio.VoiceOf(weapon);
            GameObject special = null;
            if (voice == GunVoice.Shotgun) special = view ? fx.flashViewShotgun : fx.flashWorldShotgun;
            else if (voice == GunVoice.Fifty || voice == GunVoice.Hunting) special = view ? fx.flashViewBrake : fx.flashWorldBrake;
            return special != null ? special : fallback;
        }

        public static float FlashRoll(WeaponDefinition weapon)
        {
            GunVoice voice = weapon != null ? GunAudio.VoiceOf(weapon) : GunVoice.Rifle;
            return voice == GunVoice.Fifty || voice == GunVoice.Hunting ? Random.Range(-12f, 12f) : Random.Range(0f, 360f);
        }

        public static float ShellScale(WeaponDefinition weapon)
        {
            switch (GunAudio.VoiceOf(weapon))
            {
                case GunVoice.Pistol:
                case GunVoice.Smg: return 0.72f;
                case GunVoice.Revolver: return 0.85f;
                case GunVoice.Hunting: return 1.3f;
                case GunVoice.Fifty: return 1.9f;
                case GunVoice.Lmg:
                case GunVoice.Lever: return 1.12f;
                default: return 1f;
            }
        }
    }
}
