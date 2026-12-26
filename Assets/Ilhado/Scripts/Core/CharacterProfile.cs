using System;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public struct CharacterProfile : INetworkSerializeByMemcpy, IEquatable<CharacterProfile>
    {
        public const byte formatVersion = 3;
        public const byte outfitVersion = 2;
        public const int capacity = 72;

        [SerializeField] ulong block0;
        [SerializeField] ulong block1;
        [SerializeField] ulong block2;
        [SerializeField] ulong block3;
        [SerializeField] ulong block4;
        [SerializeField] ulong block5;
        [SerializeField] ulong block6;
        [SerializeField] ulong block7;
        [SerializeField] ulong block8;

        public byte this[Trait trait]
        {
            get => Read((int)trait);
            set => Write((int)trait, value);
        }

        public byte skinTone { get => this[Trait.Skin]; set => this[Trait.Skin] = value; }
        public byte hairStyle { get => this[Trait.Hair]; set => this[Trait.Hair] = value; }
        public byte hairColor { get => this[Trait.HairColor]; set => this[Trait.HairColor] = value; }
        public byte eyeColor { get => this[Trait.EyeColor]; set => this[Trait.EyeColor] = value; }
        public byte beard { get => this[Trait.Beard]; set => this[Trait.Beard] = value; }

        public byte face
        {
            get => this[Trait.Mouth] == 1 ? (byte)1 : this[Trait.Mouth] == 2 ? (byte)2 : (byte)0;
            set
            {
                byte mood = value > 2 ? (byte)0 : value;
                this[Trait.Mouth] = mood;
                this[Trait.Brows] = mood;
                this[Trait.Blush] = mood == 1 ? (byte)1 : (byte)0;
            }
        }

        public Color skin => ColorOf(Trait.Skin);
        public Color hair => ColorOf(Trait.HairColor);
        public Color eyes => ColorOf(Trait.EyeColor);
        public Color eyesLeft => CharacterTraits.Of(Trait.EyeColorLeft).ColorAt(this[Trait.EyeColorLeft], eyes);
        public Color brows => CharacterTraits.Of(Trait.BrowColor).ColorAt(this[Trait.BrowColor], hair);
        public Color beardColor => CharacterTraits.Of(Trait.BeardColor).ColorAt(this[Trait.BeardColor], hair);
        public float voicePitch => CharacterTraits.VoicePitch(this[Trait.Voice]);
        public float heightScale => CharacterTraits.HeightScale(this[Trait.Height]);

        public Color ColorOf(Trait trait) => CharacterTraits.Of(trait).ColorAt(this[trait], Color.white);

        public static CharacterProfile Default() => new CharacterProfile { skinTone = 2, hairStyle = 1, hairColor = 1 };

        public CharacterProfile Sanitized()
        {
            CharacterProfile copy = this;
            for (int i = 0; i < capacity; i++)
            {
                if (i >= CharacterTraits.count) copy.Write(i, 0);
                else if (copy.Read(i) >= CharacterTraits.CountOf((Trait)i)) copy.Write(i, 0);
            }
            return copy;
        }

        public string Encode()
        {
            int length = CharacterTraits.count;
            while (length > 0 && Read(length - 1) == 0) length--;
            var bytes = new byte[length + 1];
            bytes[0] = formatVersion;
            for (int i = 0; i < length; i++) bytes[i + 1] = Read(i);
            return Convert.ToBase64String(bytes);
        }

        public static bool TryDecode(string text, out CharacterProfile profile)
        {
            profile = Default();
            if (string.IsNullOrEmpty(text) || text.Length > 128) return false;
            var bytes = new byte[96];
            if (!Convert.TryFromBase64String(text, bytes, out int written) || written < 1 || bytes[0] != formatVersion && bytes[0] != outfitVersion) return false;
            profile = default;
            for (int i = 0; i + 1 < written && i < CharacterTraits.count; i++) profile.Write(i, bytes[i + 1]);
            if (bytes[0] == outfitVersion) CosmeticMigration.Apply(ref profile);
            profile = profile.Sanitized();
            return true;
        }

        public static CharacterProfile FromLegacy(int packed)
        {
            var profile = default(CharacterProfile);
            profile.skinTone = (byte)Mathf.Min(packed & 15, 7);
            profile.hairStyle = (byte)Mathf.Min(packed >> 4 & 15, 5);
            profile.hairColor = (byte)Mathf.Min(packed >> 8 & 15, 7);
            profile.eyeColor = (byte)Mathf.Min(packed >> 12 & 15, 3);
            profile.beard = (byte)Mathf.Min(packed >> 16 & 15, 2);
            profile.face = (byte)Mathf.Min(packed >> 20 & 15, 2);
            return profile;
        }

        public bool Equals(CharacterProfile other)
        {
            return block0 == other.block0 && block1 == other.block1 && block2 == other.block2 && block3 == other.block3 && block4 == other.block4 && block5 == other.block5 && block6 == other.block6 && block7 == other.block7 && block8 == other.block8;
        }

        public override bool Equals(object obj) => obj is CharacterProfile other && Equals(other);

        public override int GetHashCode()
        {
            ulong hash = 14695981039346656037UL;
            hash = (hash ^ block0) * 1099511628211UL;
            hash = (hash ^ block1) * 1099511628211UL;
            hash = (hash ^ block2) * 1099511628211UL;
            hash = (hash ^ block3) * 1099511628211UL;
            hash = (hash ^ block4) * 1099511628211UL;
            hash = (hash ^ block5) * 1099511628211UL;
            hash = (hash ^ block6) * 1099511628211UL;
            hash = (hash ^ block7) * 1099511628211UL;
            hash = (hash ^ block8) * 1099511628211UL;
            return (int)(hash ^ hash >> 32);
        }

        byte Read(int index)
        {
            int shift = (index & 7) * 8;
            switch (index >> 3)
            {
                case 0: return (byte)(block0 >> shift);
                case 1: return (byte)(block1 >> shift);
                case 2: return (byte)(block2 >> shift);
                case 3: return (byte)(block3 >> shift);
                case 4: return (byte)(block4 >> shift);
                case 5: return (byte)(block5 >> shift);
                case 6: return (byte)(block6 >> shift);
                case 7: return (byte)(block7 >> shift);
                default: return (byte)(block8 >> shift);
            }
        }

        void Write(int index, byte value)
        {
            int shift = (index & 7) * 8;
            ulong clear = ~(255UL << shift);
            ulong bits = (ulong)value << shift;
            switch (index >> 3)
            {
                case 0:
                    block0 = block0 & clear | bits;
                    break;
                case 1:
                    block1 = block1 & clear | bits;
                    break;
                case 2:
                    block2 = block2 & clear | bits;
                    break;
                case 3:
                    block3 = block3 & clear | bits;
                    break;
                case 4:
                    block4 = block4 & clear | bits;
                    break;
                case 5:
                    block5 = block5 & clear | bits;
                    break;
                case 6:
                    block6 = block6 & clear | bits;
                    break;
                case 7:
                    block7 = block7 & clear | bits;
                    break;
                default:
                    block8 = block8 & clear | bits;
                    break;
            }
        }

        public static CharacterProfile Random(System.Random random)
        {
            CharacterProfile profile = default;
            int skin = random.Next(CharacterTraits.naturalSkins);
            profile[Trait.Skin] = (byte)(skin >= 7 ? skin + 1 : skin);
            profile[Trait.Body] = Sometimes(random, Trait.Body, 0.65f);
            profile[Trait.Height] = Sometimes(random, Trait.Height, 0.5f);
            profile[Trait.BodyHair] = Sometimes(random, Trait.BodyHair, 0.4f);
            profile[Trait.FaceShape] = Any(random, Trait.FaceShape);
            profile[Trait.Ears] = (byte)(random.NextDouble() < 0.35 ? 1 + random.Next(3) : 0);
            profile[Trait.Nose] = (byte)random.Next(8);
            profile[Trait.Mouth] = Pick(random, 0, 0, 2, 2, 3, 4, 5, 7, 8, 13, 15);
            profile[Trait.Eyes] = (byte)random.Next(10);
            profile[Trait.EyeColor] = (byte)random.Next(CharacterTraits.naturalEyeColors);
            profile[Trait.Brows] = (byte)random.Next(11);
            profile[Trait.Hair] = (byte)random.Next(CharacterTraits.plainHairs);
            profile[Trait.HairColor] = Pick(random, 0, 0, 0, 1, 1, 1, 2, 3, 4, 5, 8, 9, 9, 10, 11, 12, 14, 15, 16);
            profile[Trait.Beard] = Sometimes(random, Trait.Beard, 0.55f);
            profile[Trait.Freckles] = Sometimes(random, Trait.Freckles, 0.15f);
            profile[Trait.Scar] = Sometimes(random, Trait.Scar, 0.3f);
            profile[Trait.Mark] = Pick(random, 0, 0, 0, 0, 1, 2, 3, 5);
            profile[Trait.TattooArmRight] = Sometimes(random, Trait.TattooArmRight, 0.35f);
            profile[Trait.TattooArmLeft] = Sometimes(random, Trait.TattooArmLeft, 0.35f);
            profile[Trait.TattooChest] = Sometimes(random, Trait.TattooChest, 0.2f);
            profile[Trait.UnderwearColor] = Any(random, Trait.UnderwearColor);
            profile[Trait.Earrings] = Sometimes(random, Trait.Earrings, 0.3f);
            profile[Trait.Piercing] = Sometimes(random, Trait.Piercing, 0.12f);
            profile[Trait.FaceGear] = (byte)(random.NextDouble() < 0.08 ? 1 : 0);
            profile[Trait.Necklace] = Sometimes(random, Trait.Necklace, 0.3f);
            profile[Trait.WristRight] = Sometimes(random, Trait.WristRight, 0.25f);
            profile[Trait.WristLeft] = Sometimes(random, Trait.WristLeft, 0.35f);
            profile[Trait.Metal] = Any(random, Trait.Metal);
            profile[Trait.Pose] = (byte)random.Next(12);
            profile[Trait.Voice] = Pick(random, 0, 0, 2, 3, 3, 4);
            return profile;
        }

        public static CharacterProfile RandomStyle(System.Random random)
        {
            CharacterProfile profile = Random(random);
            bool wild = random.NextDouble() < 0.3;
            if (random.NextDouble() < 0.25) profile[Trait.Hair] = (byte)random.Next(CharacterTraits.plainHairs, CharacterTraits.CountOf(Trait.Hair));
            if (wild) profile[Trait.Skin] = Any(random, Trait.Skin);
            if (random.NextDouble() < 0.4) profile[Trait.HairColor] = Any(random, Trait.HairColor);
            if (random.NextDouble() < 0.45)
            {
                profile[Trait.Streaks] = (byte)(1 + random.Next(CharacterTraits.CountOf(Trait.Streaks) - 1));
                profile[Trait.StreakColor] = Any(random, Trait.StreakColor);
            }
            profile[Trait.Eyes] = wild ? Any(random, Trait.Eyes) : (byte)random.Next(13);
            if (random.NextDouble() < 0.3) profile[Trait.EyeColor] = Any(random, Trait.EyeColor);
            profile[Trait.EyeColorLeft] = Sometimes(random, Trait.EyeColorLeft, 0.08f);
            profile[Trait.EyeMakeup] = Sometimes(random, Trait.EyeMakeup, 0.15f);
            profile[Trait.Lips] = Sometimes(random, Trait.Lips, 0.15f);
            profile[Trait.Mouth] = Any(random, Trait.Mouth);
            profile[Trait.Nose] = Any(random, Trait.Nose);
            profile[Trait.Ears] = Sometimes(random, Trait.Ears, 0.4f);
            profile[Trait.Beard] = Sometimes(random, Trait.Beard, 0.4f);
            profile[Trait.Blush] = Sometimes(random, Trait.Blush, 0.35f);
            profile[Trait.FacePaint] = Sometimes(random, Trait.FacePaint, 0.15f);
            profile[Trait.PaintColor] = Any(random, Trait.PaintColor);
            profile[Trait.TattooBack] = Sometimes(random, Trait.TattooBack, 0.3f);
            profile[Trait.InkColor] = Sometimes(random, Trait.InkColor, 0.3f);
            profile[Trait.Underwear] = Sometimes(random, Trait.Underwear, 0.6f);
            profile[Trait.UnderwearPattern] = Sometimes(random, Trait.UnderwearPattern, 0.6f);
            profile[Trait.PatternColor] = Any(random, Trait.PatternColor);
            profile[Trait.Top] = Sometimes(random, Trait.Top, 0.25f);
            profile[Trait.Socks] = Sometimes(random, Trait.Socks, 0.5f);
            profile[Trait.SocksColor] = Any(random, Trait.SocksColor);
            profile[Trait.FaceGear] = Sometimes(random, Trait.FaceGear, 0.15f);
            profile[Trait.Ring] = Sometimes(random, Trait.Ring, 0.3f);
            profile[Trait.Voice] = Sometimes(random, Trait.Voice, 0.6f);
            CharacterSilhouette.Draw(ref profile, random);
            return profile;
        }

        static byte Any(System.Random random, Trait trait) => (byte)random.Next(CharacterTraits.CountOf(trait));

        static byte Sometimes(System.Random random, Trait trait, float chance)
        {
            int option = random.Next(1, CharacterTraits.CountOf(trait));
            return (byte)(random.NextDouble() < chance ? option : 0);
        }

        static byte Pick(System.Random random, params int[] options) => (byte)options[random.Next(options.Length)];
    }
}
