using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class WeaponFit
    {
        public const float holoZoom = 1.4f;
        public const float doubleZoom = 2.5f;
        public const float scopeRelief = 0.138f;
        public const float ironRelief = 0.17f;
        public const float bracedRecoil = 0.28f;
        public const float bracedSpread = 0.4f;
        const float legSide = 0.02f;
        const float legStart = 0.4f;
        const float legTop = 0.05f;
        const float axleHalf = 0.042f;

        sealed class Entry
        {
            public WeaponDefinition weapon;
            public Mesh whole;
        }

        static readonly Dictionary<(ItemDefinition, uint), Entry> entries = new Dictionary<(ItemDefinition, uint), Entry>();
        static readonly List<CombineInstance> pieces = new List<CombineInstance>(16);
        static readonly List<CombineInstance> fixtures = new List<CombineInstance>(8);

        public static WeaponDefinition Of(ItemStack stack) => Of(stack.definition, stack.extra);

        public static WeaponDefinition Of(ItemDefinition item, uint extra)
        {
            if (item == null || item.weapon == null || extra == 0) return item != null ? item.weapon : null;
            Entry entry = EntryOf(item, OverCrystal.Canonical(extra));
            return entry != null ? entry.weapon : item.weapon;
        }

        public static Mesh WholeMesh(ItemStack stack) => WholeMesh(stack.definition, stack.extra);

        public static Mesh WholeMesh(ItemDefinition item, uint extra)
        {
            if (item == null) return null;
            if (item.weapon == null || extra == 0) return item.mesh;
            Entry entry = EntryOf(item, OverCrystal.Canonical(extra));
            return entry != null && entry.whole != null ? entry.whole : item.mesh;
        }

        public static Mesh HeldMesh(ItemDefinition item, uint extra)
        {
            if (item == null) return null;
            WeaponDefinition weapon = Of(item, extra);
            if (weapon == null || weapon.fitted == 0) return item.mesh;
            return weapon.worldMesh != null ? weapon.worldMesh : weapon.viewMesh;
        }

        static Entry EntryOf(ItemDefinition item, uint extra)
        {
            if (entries.TryGetValue((item, extra), out Entry known)) return known;
            uint clean = Attachments.Clean(item, extra);
            Entry entry = clean == extra ? Build(item, clean) : clean == 0 ? null : EntryOf(item, clean);
            entries[(item, extra)] = entry;
            return entry;
        }

        static Entry Build(ItemDefinition item, uint extra)
        {
            WeaponMounts.TryGet(item, out WeaponMount mount);
            WeaponDefinition source = item.weapon;
            WeaponDefinition weapon = Object.Instantiate(source);
            weapon.name = source.name;
            weapon.hideFlags = HideFlags.DontSave;
            weapon.fitted = extra;
            weapon.source = source;
            Tune(weapon, mount, extra);
            var entry = new Entry { weapon = weapon, whole = item.mesh };
            AttachmentLibrary library = AttachmentLibrary.instance;
            if (library != null) Assemble(entry, item, mount, extra, library);
            return entry;
        }

        static void Tune(WeaponDefinition weapon, in WeaponMount mount, uint extra)
        {
            switch (Attachments.Code(extra, AttachSlot.Sight))
            {
                case Attachments.holo:
                    weapon.scoped = false;
                    weapon.sightZoom = holoZoom;
                    weapon.adsTime = Mathf.Min(weapon.adsTime * 0.8f, 0.22f);
                    weapon.adsSpread *= 0.85f;
                    weapon.adsMoveMultiplier = Mathf.Min(0.85f, weapon.adsMoveMultiplier * 1.08f);
                    break;
                case Attachments.doubleSight:
                    weapon.scoped = false;
                    weapon.sightZoom = doubleZoom;
                    weapon.adsTime = Mathf.Min(weapon.adsTime * 1.1f, 0.26f);
                    weapon.adsSpread *= 0.65f;
                    break;
                case Attachments.scope:
                    weapon.scoped = true;
                    weapon.scopeZoom = 4f;
                    weapon.adsTime = Mathf.Max(0.24f, weapon.adsTime * 1.35f);
                    weapon.adsSpread = Mathf.Min(weapon.adsSpread * 0.3f, 0.06f);
                    weapon.hipSpread *= 1.15f;
                    weapon.adsMoveMultiplier *= 0.85f;
                    break;
                case Attachments.factoryRemoved:
                    weapon.scoped = false;
                    weapon.adsFov = 50f;
                    weapon.adsTime *= 0.85f;
                    weapon.hipSpread *= 0.92f;
                    break;
            }
            float rise = 1f;
            float sway = 1f;
            switch (Attachments.Code(extra, AttachSlot.Muzzle))
            {
                case Attachments.suppressor:
                    rise = 0.93f;
                    sway = 0.93f;
                    weapon.voice = GunVoice.Suppressed;
                    weapon.voicePitch = SuppressedPitch(weapon.weaponClass);
                    weapon.voiceVolume = 1f;
                    weapon.layerVolume = 0f;
                    weapon.flashScale = 0f;
                    weapon.noise = 0.22f;
                    weapon.range *= 0.88f;
                    weapon.falloffStart *= 0.85f;
                    weapon.falloffEnd *= 0.85f;
                    weapon.adsTime *= 1.06f;
                    break;
                case Attachments.brake:
                    rise = 0.62f;
                    weapon.voiceVolume *= 1.12f;
                    weapon.flashScale = 1.25f;
                    weapon.noise = 1.2f;
                    break;
                case Attachments.compensator:
                    rise = 0.9f;
                    sway = 0.4f;
                    break;
                case Attachments.flashHider:
                    rise = 0.95f;
                    sway = 0.9f;
                    weapon.flashScale = 0f;
                    break;
                case Attachments.overcharge:
                    if (!OverCrystal.IsLit(extra)) break;
                    rise = OverCrystal.riseGain;
                    sway = OverCrystal.swayGain;
                    Overcharge(weapon);
                    break;
            }
            switch (Attachments.Code(extra, AttachSlot.Under))
            {
                case Attachments.launcher:
                    weapon.adsTime *= 1.1f;
                    weapon.hasLauncher = true;
                    weapon.launcherPoint = mount.under;
                    break;
                case Attachments.verticalGrip:
                    rise *= 0.8f;
                    weapon.bloomPerShot *= 0.8f;
                    weapon.maxBloom *= 0.85f;
                    break;
                case Attachments.angledGrip:
                    weapon.adsTime *= 0.7f;
                    sway *= 0.85f;
                    break;
                case Attachments.bipod:
                    weapon.hasBipod = true;
                    weapon.bipodStart = mount.grip.z;
                    weapon.adsTime *= 1.05f;
                    break;
            }
            if (Attachments.Has(extra, AttachSlot.Side, Attachments.laser))
            {
                weapon.hasLaser = true;
                weapon.hipSpread *= 0.6f;
                weapon.moveSpread *= 0.8f;
            }
            Soften(weapon, rise, sway);
        }

        static void Overcharge(WeaponDefinition weapon)
        {
            weapon.hitscan = true;
            weapon.damage *= OverCrystal.damageGain;
            weapon.range *= OverCrystal.reachGain;
            weapon.falloffStart *= OverCrystal.reachGain;
            weapon.falloffEnd *= OverCrystal.reachGain;
            weapon.tracerColor = OverCrystal.glow;
            if (weapon.layerVolume > 0f) return;
            weapon.layerVoice = GunVoice.Shards;
            weapon.layerPitch = 1.55f;
            weapon.layerVolume = 0.36f;
        }

        static float SuppressedPitch(WeaponClass weaponClass)
        {
            switch (weaponClass)
            {
                case WeaponClass.Pistol: return 1.12f;
                case WeaponClass.Smg: return 1.06f;
                case WeaponClass.Sniper: return 0.8f;
                case WeaponClass.Shotgun: return 0.74f;
                default: return 0.94f;
            }
        }

        static void Soften(WeaponDefinition weapon, float rise, float sway)
        {
            if (rise == 1f && sway == 1f) return;
            Vector2[] pattern = weapon.recoilPattern;
            if (pattern == null) return;
            var softened = new Vector2[pattern.Length];
            for (int i = 0; i < pattern.Length; i++) softened[i] = new Vector2(pattern[i].x * sway, pattern[i].y * rise);
            weapon.recoilPattern = softened;
            weapon.recoilJitter *= sway;
        }

        static void Assemble(Entry entry, ItemDefinition item, in WeaponMount mount, uint extra, AttachmentLibrary library)
        {
            WeaponDefinition weapon = entry.weapon;
            byte sight = Attachments.Code(extra, AttachSlot.Sight);
            bool bare = library.TryBare(item.id, out BareGun gun) && gun.body != null && sight != 0;
            Mesh body = bare ? gun.body : weapon.viewMesh != null ? weapon.viewMesh : item.mesh;
            bool replaced = mount.ownBipod && weapon.hasBipod;
            if (replaced) body = WithoutLegs(body);
            pieces.Clear();
            fixtures.Clear();
            Add(body, Matrix4x4.identity);
            if (sight == Attachments.factoryRemoved && bare)
            {
                Add(gun.irons, Matrix4x4.identity);
                weapon.adsPosition = new Vector3(0f, -gun.ironHeight, ironRelief - gun.irons.bounds.min.z);
            }
            if (bare) StripParts(weapon, gun);
            int cover = mount.onCover ? PartOf(weapon, PartKind.Cover) : -1;
            for (int i = 0; i < Attachments.slotCount; i++)
            {
                var slot = (AttachSlot)i;
                AttachmentInfo info = Attachments.Find(slot, Attachments.Code(extra, slot));
                if (info == null || !TryModel(library, info, mount, out AttachmentModel model)) continue;
                Matrix4x4 place = Place(mount, info, weapon);
                if (slot == AttachSlot.Sight)
                {
                    Seat(weapon, mount, model, info.code);
                    if (cover >= 0)
                    {
                        weapon.parts = (WeaponPart[])weapon.parts.Clone();
                        weapon.parts[cover].mesh = Join(item.id + "_tampa", weapon.parts[cover].mesh, model.mesh, place);
                        continue;
                    }
                    if (mount.sightRail) Fix(info.code == Attachments.scope ? library.longRail : library.rail, Matrix4x4.Translate(mount.sight));
                    if (mount.bridge) Fix(library.bridge, Matrix4x4.TRS(mount.sight, Quaternion.identity, new Vector3(mount.bridgeScale, 1f, 1f)));
                }
                if (slot == AttachSlot.Muzzle) weapon.muzzleReach = model.tip.z * mount.muzzleScale;
                if (slot == AttachSlot.Under && weapon.weaponClass != WeaponClass.Pistol && model.hold != Vector3.zero && mount.sights != 0 && weapon.reloadStyle != ReloadStyle.Shells && weapon.supportPoint == Vector3.zero)
                {
                    weapon.supportPoint = place.MultiplyPoint3x4(model.hold);
                    weapon.supportUp = Vector3.up;
                }
                Fix(model.mesh, place);
            }
            pieces.AddRange(fixtures);
            weapon.viewMesh = Combine(item.id + "_equipada");
            if (weapon.boltMesh != null) Add(weapon.boltMesh, Matrix4x4.identity);
            foreach (WeaponPart part in weapon.parts)
            {
                if (!part.loose) Add(part.mesh, Matrix4x4.identity);
            }
            Mesh held = weapon.boltMesh != null || weapon.parts.Length > 0 ? Combine(item.id + "_segurada") : weapon.viewMesh;
            weapon.worldMesh = weapon.boltMesh != null ? null : held;
            Mesh full = null;
            if (!bare)
            {
                full = replaced ? WithoutLegs(item.mesh) : item.mesh;
                pieces.Clear();
                Add(full, Matrix4x4.identity);
                pieces.AddRange(fixtures);
            }
            for (int i = 0; i < Attachments.slotCount; i++)
            {
                var slot = (AttachSlot)i;
                AttachmentInfo info = Attachments.Find(slot, Attachments.Code(extra, slot));
                if (info == null) continue;
                bool ashen = info.id == OverCrystal.itemId && !OverCrystal.IsLit(extra);
                if (ashen ? library.TryModel(OverCrystal.deadId, out AttachmentModel model) : TryModel(library, info, mount, out model)) Add(model.folded, Place(mount, info, weapon));
            }
            entry.whole = Combine(item.id + "_completa");
            pieces.Clear();
            if (!replaced) return;
            Object.Destroy(body);
            if (full != null) Object.Destroy(full);
        }

        static Mesh WithoutLegs(Mesh source)
        {
            Vector3[] vertices = source.vertices;
            int[] triangles = source.triangles;
            var group = new int[vertices.Length];
            var seen = new Dictionary<Vector3, int>(vertices.Length);
            for (int i = 0; i < group.Length; i++)
            {
                if (!seen.TryGetValue(vertices[i], out group[i])) seen[vertices[i]] = group[i] = i;
            }
            for (int i = 0; i < triangles.Length; i += 3)
            {
                int first = Root(group, triangles[i]);
                group[Root(group, triangles[i + 1])] = first;
                group[Root(group, triangles[i + 2])] = first;
            }
            var boxes = new Dictionary<int, Bounds>();
            foreach (int corner in triangles)
            {
                int root = Root(group, corner);
                if (!boxes.TryGetValue(root, out Bounds box)) box = new Bounds(vertices[corner], Vector3.zero);
                box.Encapsulate(vertices[corner]);
                boxes[root] = box;
            }
            var kept = new List<int>(triangles.Length);
            for (int i = 0; i < triangles.Length; i += 3)
            {
                Bounds box = boxes[Root(group, triangles[i])];
                bool aside = box.min.x > legSide || box.max.x < -legSide;
                bool axle = box.min.x < -axleHalf && box.max.x > axleHalf;
                if ((aside || axle) && box.min.z > legStart && box.max.y < legTop) continue;
                kept.Add(triangles[i]);
                kept.Add(triangles[i + 1]);
                kept.Add(triangles[i + 2]);
            }
            Mesh mesh = Object.Instantiate(source);
            mesh.triangles = kept.ToArray();
            return mesh;
        }

        static int Root(int[] group, int index)
        {
            while (group[index] != index) index = group[index] = group[group[index]];
            return index;
        }

        static void Seat(WeaponDefinition weapon, in WeaponMount mount, in AttachmentModel model, byte code)
        {
            float height = mount.sight.y + model.sightHeight * mount.sightScale;
            if (code == Attachments.scope)
            {
                weapon.adsPosition = new Vector3(0f, -height, scopeRelief - mount.sight.z - model.eyepiece * mount.sightScale);
                weapon.scopeLens = mount.sight + model.tip * mount.sightScale;
                return;
            }
            weapon.sightDepth = mount.sight.z;
            weapon.adsPosition = new Vector3(0f, -height, mount.relief - mount.sight.z - (code == Attachments.doubleSight ? 0.03f : 0f));
        }

        public static bool TryModel(AttachmentLibrary library, AttachmentInfo info, in WeaponMount mount, out AttachmentModel model) => library.TryModel(mount.compact && info.slot == AttachSlot.Under && info.code == Attachments.launcher ? AttachmentLibrary.compactLauncher : info.id, out model);

        public static Matrix4x4 Place(in WeaponMount mount, AttachmentInfo info, WeaponDefinition weapon)
        {
            switch (info.slot)
            {
                case AttachSlot.Sight: return Matrix4x4.TRS(mount.sight, Quaternion.identity, Vector3.one * mount.sightScale);
                case AttachSlot.Muzzle: return Matrix4x4.TRS(weapon.muzzleLocal, Quaternion.identity, Vector3.one * mount.muzzleScale);
                case AttachSlot.Under: return Matrix4x4.Translate(info.code == Attachments.launcher ? mount.under : mount.grip);
                default: return Matrix4x4.Translate(mount.side);
            }
        }

        static int PartOf(WeaponDefinition weapon, PartKind kind)
        {
            for (int i = 0; i < weapon.parts.Length; i++)
            {
                if (weapon.parts[i].kind == kind) return i;
            }
            return -1;
        }

        static void Add(Mesh mesh, Matrix4x4 place)
        {
            if (mesh != null) pieces.Add(new CombineInstance { mesh = mesh, transform = place });
        }

        static void StripParts(WeaponDefinition weapon, in BareGun gun)
        {
            if (gun.parts == null || gun.parts.Length == 0) return;
            weapon.parts = (WeaponPart[])weapon.parts.Clone();
            for (int i = 0; i < gun.parts.Length && i < weapon.parts.Length; i++)
            {
                if (gun.parts[i] != null) weapon.parts[i].mesh = gun.parts[i];
            }
        }

        static void Fix(Mesh mesh, Matrix4x4 place)
        {
            if (mesh != null) fixtures.Add(new CombineInstance { mesh = mesh, transform = place });
        }

        static Mesh Join(string name, Mesh first, Mesh second, Matrix4x4 place)
        {
            var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
            var both = new[] { new CombineInstance { mesh = first, transform = Matrix4x4.identity }, new CombineInstance { mesh = second, transform = place } };
            mesh.CombineMeshes(both, true, true);
            mesh.RecalculateBounds();
            return mesh;
        }

        static Mesh Combine(string name)
        {
            var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            mesh.CombineMeshes(pieces.ToArray(), true, true);
            mesh.RecalculateBounds();
            return mesh;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            entries.Clear();
            pieces.Clear();
            fixtures.Clear();
        }
    }
}
