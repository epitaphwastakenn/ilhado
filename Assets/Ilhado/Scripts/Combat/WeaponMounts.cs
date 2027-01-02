using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public struct WeaponMount
    {
        public byte sights;
        public byte muzzles;
        public byte unders;
        public byte sides;
        public Vector3 sight;
        public bool sightRail;
        public bool bridge;
        public bool onCover;
        public bool ownBipod;
        public bool compact;
        public float sightScale;
        public float bridgeScale;
        public float relief;
        public float muzzleScale;
        public Vector3 under;
        public Vector3 grip;
        public Vector3 side;

        public byte Mask(AttachSlot slot)
        {
            switch (slot)
            {
                case AttachSlot.Sight: return sights;
                case AttachSlot.Muzzle: return (muzzles & 1 << Attachments.suppressor) != 0 ? (byte)(muzzles | 1 << Attachments.overcharge) : muzzles;
                case AttachSlot.Under: return unders;
                default: return sides;
            }
        }
    }

    [NoAutoStaticsCleanup]
    public static class WeaponMounts
    {
        const byte holo = 1 << Attachments.holo;
        const byte doubled = 1 << Attachments.doubleSight;
        const byte scope = 1 << Attachments.scope;
        const byte glass = holo | doubled;
        const byte optics = glass | scope;
        const byte suppressor = 1 << Attachments.suppressor;
        const byte brake = 1 << Attachments.brake;
        const byte compensator = 1 << Attachments.compensator;
        const byte hider = 1 << Attachments.flashHider;
        const byte tips = suppressor | brake | compensator | hider;
        const byte launcher = 1 << Attachments.launcher;
        const byte vertical = 1 << Attachments.verticalGrip;
        const byte bipod = 1 << Attachments.bipod;
        const byte angled = 1 << Attachments.angledGrip;
        const byte grips = vertical | angled;
        const byte laser = 1 << Attachments.laser;

        static readonly Dictionary<string, WeaponMount> table = new Dictionary<string, WeaponMount>
        {
            { MafiaRules.drumId, Compact(Long(glass, suppressor | hider, 0, 82f, 6f, false, 1.35f, 22f, 256f, -26f, 44f, 150f), 22f, 256f) },
            { MafiaRules.revolverId, Strapped(Pistol(holo, brake | compensator, 89f, 40f, 1.05f, 22f, 200f, -13f, 36f, 210f)) },
            { MafiaRules.sawedId, Long(0, 0, 0, 72f, 30f, true, 1f, 0f, 200f, -34f, 34f, 84f) },
            { "revolver", Strapped(Pistol(holo, brake | compensator, 85f, 42f, 1f, 17f, 152f, -11f, 48f, 150f)) },
            { "pistola_22", Pistol(holo, suppressor | compensator, 78f, 34f, 0.8f, 33f, 142f, -13f, 46f, 110f) },
            { "pistola_45", Pistol(holo, suppressor | compensator, 86f, 40f, 0.95f, 13f, 142f, -17f, 34f, 112f) },
            { "pistola", Pistol(holo, suppressor | compensator, 87f, 40f, 0.95f, -9f, 140f, -18f, 34f, 82f) },
            { "carabina_22", Long(optics, suppressor | brake | hider, launcher | bipod, 64f, 40f, true, 0.8f, 7f, 290f, -20f, 24f, 300f) },
            { "escopeta_simples", Long(glass, brake | compensator, launcher, 70f, 110f, true, 1.15f, 5f, 270f, -22f, 28f, 300f) },
            { "escopeta_dupla", Long(glass, 0, launcher, 70f, 110f, true, 1f, 3f, 250f, -34f, 30f, 260f) },
            { "escopeta_pump", Compact(Long(glass, suppressor | brake | compensator, launcher, 80f, 60f, true, 1.15f, 1f, 490f, -24f, 40f, 160f), 1f, 200f) },
            { "rifle_caca", Long(optics, tips, launcher | bipod, 76f, 10f, true, 1f, 5f, 280f, -23f, 28f, 320f) },
            { "rifle_alavanca", Long(optics, suppressor | brake | compensator, launcher | bipod, 76f, 25f, true, 1.05f, 0f, 260f, -22f, 36f, 300f) },
            { "carabina_sks", Long(optics, tips, launcher | bipod, 77f, 15f, true, 1f, 4f, 300f, -23f, 28f, 330f) },
            { "besta", Long(optics, 0, launcher, 87f, -14f, true, 1f, -19f, 200f, -26f, 20f, 200f) },
            { "smg", Compact(Long(glass, tips, launcher | grips, 80f, 20f, false, 1.05f, 29f, 270f, -26f, 44f, 205f), 1f, 215f) },
            { "smg_militar", Compact(Long(glass, tips, launcher | grips, 83f, 40f, false, 1.2f, 22f, 272f, -31f, 30f, 200f), 22f, 272f) },
            { "carabina_9mm", Long(optics, tips, launcher | grips | bipod, 86f, 45f, true, 1f, 0f, 240f, -27f, 40f, 280f) },
            { "rifle_patrulha", Long(optics, tips, launcher | grips | bipod, 115f, 15f, true, 1f, 12f, 270f, -30f, 48f, 330f) },
            { "fuzil_ak", Long(optics, tips, launcher | grips | bipod, 89f, 20f, true, 1.05f, -6f, 310f, -31f, 28f, 340f) },
            { "fuzil_m4", Long(optics, tips, launcher | grips | bipod, 83f, 30f, false, 1f, 6f, 290f, -31f, 52f, 340f) },
            { "fuzil_dmr", Long(optics, tips, launcher | grips | bipod, 87f, 30f, false, 1.35f, 7f, 330f, -31f, 52f, 420f) },
            { "metralhadora", Cover(Long(glass, brake | compensator | hider, launcher | grips | bipod, 113f, 60f, false, 1.2f, 6f, 340f, -30f, 40f, 400f)) },
            { "awp", Legged(Long(optics, tips, launcher | bipod, 95f, 30f, false, 1.2f, 7f, 320f, -31f, 40f, 360f)) },
            { "sniper_50", Legged(Long(optics, tips, launcher | bipod, 101f, 30f, true, 1.6f, 19f, 340f, -33f, 50f, 360f)) },
            { "railgun", Long(optics, 0, launcher | bipod, 111f, 20f, false, 1f, 8f, 535f, -37f, 60f, 200f) },
            { "lanca_chamas", Heavy(-1f, 470f, -30f, 50f, 330f) },
            { "minigun", Heavy(-13f, 338f, -60f, 46f, 262f) },
            { "bazuca_quadrupla", Heavy(13f, 388f, -86f, 90f, 200f) }
        };

        public static IEnumerable<string> ids => table.Keys;

        public static bool TryGet(string id, out WeaponMount mount)
        {
            if (!string.IsNullOrEmpty(id)) return table.TryGetValue(id, out mount);
            mount = default;
            return false;
        }

        public static bool TryGet(ItemDefinition gun, out WeaponMount mount)
        {
            if (gun != null && gun.weapon != null && gun.weapon.usesAmmo) return TryGet(gun.id, out mount);
            mount = default;
            return false;
        }

        static WeaponMount Pistol(
            int sights,
            int muzzles,
            float irons,
            float sightZ,
            float muzzleScale,
            float underY,
            float underZ,
            float sideX,
            float sideY,
            float sideZ
        )
        {
            return new WeaponMount
            {
                sights = (byte)sights,
                muzzles = (byte)muzzles,
                unders = launcher,
                sides = laser,
                sight = Mm(0f, irons - 5f, sightZ),
                bridge = true,
                compact = true,
                sightScale = 0.8f,
                bridgeScale = 1f,
                relief = 0.27f,
                muzzleScale = muzzleScale,
                under = Mm(0f, underY, underZ),
                grip = Mm(0f, underY, underZ),
                side = Mm(sideX, sideY, sideZ)
            };
        }

        static WeaponMount Long(
            int sights,
            int muzzles,
            int unders,
            float sightY,
            float sightZ,
            bool rail,
            float muzzleScale,
            float underY,
            float underZ,
            float sideX,
            float sideY,
            float sideZ
        )
        {
            return new WeaponMount
            {
                sights = (byte)sights,
                muzzles = (byte)muzzles,
                unders = (byte)unders,
                sides = laser,
                sight = Mm(0f, rail ? sightY + 9f : sightY, sightZ),
                sightRail = rail,
                sightScale = 1f,
                relief = 0.2f,
                muzzleScale = muzzleScale,
                under = Mm(0f, underY, underZ),
                grip = Mm(0f, underY, underZ),
                side = Mm(sideX, sideY, sideZ)
            };
        }

        static WeaponMount Heavy(float underY, float underZ, float sideX, float sideY, float sideZ) => new WeaponMount { unders = launcher, sides = laser, muzzleScale = 1f, under = Mm(0f, underY, underZ), side = Mm(sideX, sideY, sideZ) };

        static WeaponMount Strapped(WeaponMount mount)
        {
            mount.bridge = false;
            mount.sightRail = true;
            mount.sight.y += 0.009f;
            return mount;
        }

        static WeaponMount Compact(WeaponMount mount, float gripY, float gripZ)
        {
            mount.compact = true;
            mount.grip = Mm(0f, gripY, gripZ);
            return mount;
        }

        static WeaponMount Cover(WeaponMount mount)
        {
            mount.onCover = true;
            return mount;
        }

        static WeaponMount Legged(WeaponMount mount)
        {
            mount.ownBipod = true;
            return mount;
        }

        static Vector3 Mm(float x, float y, float z) => new Vector3(x, y, z) * 0.001f;
    }
}
