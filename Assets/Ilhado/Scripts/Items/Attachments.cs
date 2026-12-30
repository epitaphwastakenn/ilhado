using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum AttachSlot : byte
    {
        Sight,
        Muzzle,
        Under,
        Side
    }

    public sealed class AttachmentInfo
    {
        public string id;
        public AttachSlot slot;
        public byte code;
        public string effect;

        public AttachmentInfo(string id, AttachSlot slot, byte code, string effect)
        {
            this.id = id;
            this.slot = slot;
            this.code = code;
            this.effect = effect;
        }
    }

    [NoAutoStaticsCleanup]
    public static class Attachments
    {
        public const int slotCount = 4;
        public const byte factoryRemoved = 255;
        public const byte holo = 1;
        public const byte doubleSight = 2;
        public const byte scope = 3;
        public const byte suppressor = 1;
        public const byte brake = 2;
        public const byte compensator = 3;
        public const byte flashHider = 4;
        public const byte overcharge = 5;
        const byte muzzleCode = 7;
        public const byte launcher = 1;
        public const byte verticalGrip = 2;
        public const byte bipod = 3;
        public const byte angledGrip = 4;
        public const byte laser = 1;
        public const string scopeId = "luneta";

        public static readonly AttachmentInfo[] all =
        {
            new AttachmentInfo("mira_holografica", AttachSlot.Sight, holo, "Retículo limpo e mira mais rápida"),
            new AttachmentInfo("mira_2x", AttachSlot.Sight, doubleSight, "Aproxima a vista e aperta o tiro mirado"),
            new AttachmentInfo(scopeId, AttachSlot.Sight, scope, "Luneta de 2x a 8x, zoom na roda do mouse"),
            new AttachmentInfo("supressor", AttachSlot.Muzzle, suppressor, "Tiro abafado e sem clarão, com alcance um pouco menor"),
            new AttachmentInfo("freio_de_boca", AttachSlot.Muzzle, brake, "A arma sobe bem menos, mas faz mais barulho"),
            new AttachmentInfo("compensador", AttachSlot.Muzzle, compensator, "A arma quase não puxa para os lados"),
            new AttachmentInfo("quebra_chamas", AttachSlot.Muzzle, flashHider, "Apaga o clarão do tiro"),
            new AttachmentInfo(OverCrystal.itemId, AttachSlot.Muzzle, overcharge, "O tiro chega na hora e bate mais forte. A arma também"),
            new AttachmentInfo("lanca_granadas", AttachSlot.Under, launcher, "Dispara as granadas da mochila, que explodem ao tocar em algo"),
            new AttachmentInfo("empunhadura_vertical", AttachSlot.Under, verticalGrip, "Segura a subida da arma em rajadas"),
            new AttachmentInfo("bipe", AttachSlot.Under, bipod, "Deitado ou apoiado, quase zera o coice"),
            new AttachmentInfo("empunhadura_angular", AttachSlot.Under, angledGrip, "Mira bem mais rápido"),
            new AttachmentInfo("mira_laser", AttachSlot.Side, laser, "Ponto visível e tiro sem mirar mais preciso")
        };

        static readonly Dictionary<string, AttachmentInfo> byId = new Dictionary<string, AttachmentInfo>();

        public static byte Code(uint extra, AttachSlot slot) => (byte)(extra >> ((int)slot * 8) & (slot == AttachSlot.Muzzle ? muzzleCode : (byte)255));

        public static uint With(uint extra, AttachSlot slot, byte code)
        {
            int shift = (int)slot * 8;
            return extra & ~(0xFFu << shift) | (uint)code << shift;
        }

        public static bool Has(uint extra, AttachSlot slot, byte code) => Code(extra, slot) == code;

        public static AttachmentInfo Find(string itemId)
        {
            if (string.IsNullOrEmpty(itemId)) return null;
            if (byId.Count == 0)
            {
                foreach (AttachmentInfo info in all) byId[info.id] = info;
            }
            return byId.TryGetValue(itemId, out AttachmentInfo found) ? found : null;
        }

        public static AttachmentInfo Find(ItemDefinition item) => item != null ? Find(item.id) : null;

        public static AttachmentInfo Find(AttachSlot slot, byte code)
        {
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i].slot == slot && all[i].code == code) return all[i];
            }
            return null;
        }

        public static bool HasFactoryScope(ItemDefinition gun) => gun != null && gun.weapon != null && gun.weapon.scoped;

        public static bool Accepts(ItemDefinition gun, AttachSlot slot) => WeaponMounts.TryGet(gun, out WeaponMount mount) && mount.Mask(slot) != 0;

        public static bool Fits(ItemDefinition gun, AttachSlot slot, byte code)
        {
            if (code == 0) return true;
            if (slot == AttachSlot.Sight && code == factoryRemoved) return HasFactoryScope(gun);
            return code < 8 && WeaponMounts.TryGet(gun, out WeaponMount mount) && (mount.Mask(slot) & 1 << code) != 0;
        }

        public static bool Fits(ItemDefinition gun, AttachmentInfo info) => info != null && Fits(gun, info.slot, info.code);

        public static uint Clean(ItemDefinition gun, uint extra)
        {
            if (extra == 0) return 0;
            uint clean = 0;
            for (int i = 0; i < slotCount; i++)
            {
                var slot = (AttachSlot)i;
                byte code = Code(extra, slot);
                if (slot == AttachSlot.Sight && code == scope && HasFactoryScope(gun)) code = 0;
                if (code != 0 && Fits(gun, slot, code)) clean = With(clean, slot, code);
            }
            return OverCrystal.IsMounted(clean) ? OverCrystal.WithWear(clean, OverCrystal.WearOf(extra)) : clean;
        }

        public static AttachmentInfo Installed(ItemDefinition gun, uint extra, AttachSlot slot)
        {
            byte code = Code(Clean(gun, extra), slot);
            if (slot == AttachSlot.Sight && code == 0 && HasFactoryScope(gun)) return Find(scopeId);
            return code == 0 || code == factoryRemoved ? null : Find(slot, code);
        }

        public static uint Install(ItemDefinition gun, uint extra, AttachmentInfo info, int wear = 0)
        {
            uint fitted = With(extra, info.slot, info.code);
            return Clean(gun, info.code == overcharge && info.slot == AttachSlot.Muzzle ? OverCrystal.WithWear(fitted, wear) : fitted);
        }

        public static uint Remove(ItemDefinition gun, uint extra, AttachSlot slot) => Clean(gun, With(extra, slot, slot == AttachSlot.Sight && HasFactoryScope(gun) ? factoryRemoved : (byte)0));

        public static int ValueOf(ItemDefinition gun, uint extra)
        {
            if (extra == 0 || Game.items == null) return 0;
            int total = 0;
            for (int i = 0; i < slotCount; i++)
            {
                var slot = (AttachSlot)i;
                AttachmentInfo info = Installed(gun, extra, slot);
                ItemDefinition item = info != null ? Game.items.Find(info.id) : null;
                if (item != null) total += slot == AttachSlot.Muzzle && OverCrystal.IsMounted(extra) ? Mathf.RoundToInt(item.price * OverCrystal.Worth(OverCrystal.WearOf(extra))) : item.price;
            }
            if (!HasFactoryScope(gun)) return total;
            ItemDefinition factory = Game.items.Find(scopeId);
            return factory != null ? total - factory.price : total;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => byId.Clear();
    }
}
