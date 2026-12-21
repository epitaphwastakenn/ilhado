using System;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public struct CharacterProfile : INetworkSerializeByMemcpy, IEquatable<CharacterProfile>
    {
        public byte skinTone;
        public byte hairStyle;
        public byte hairColor;
        public byte eyeColor;
        public byte beard;
        public byte face;

        public static readonly Color32[] skinTones =
        {
            new Color32(255, 224, 196, 255),
            new Color32(244, 200, 160, 255),
            new Color32(226, 172, 128, 255),
            new Color32(198, 140, 96, 255),
            new Color32(160, 104, 68, 255),
            new Color32(120, 76, 50, 255),
            new Color32(88, 56, 38, 255),
            new Color32(132, 196, 120, 255),
        };

        public static readonly Color32[] hairColors =
        {
            new Color32(30, 26, 24, 255),
            new Color32(92, 60, 36, 255),
            new Color32(150, 100, 56, 255),
            new Color32(236, 204, 120, 255),
            new Color32(190, 76, 40, 255),
            new Color32(200, 200, 204, 255),
            new Color32(60, 110, 220, 255),
            new Color32(230, 90, 170, 255),
        };

        public static readonly Color32[] eyeColors =
        {
            new Color32(60, 40, 28, 255),
            new Color32(60, 120, 200, 255),
            new Color32(70, 150, 80, 255),
            new Color32(30, 30, 34, 255),
        };

        public static readonly string[] skinToneNames = { "Muito clara", "Clara", "Morena clara", "Morena", "Parda", "Negra", "Negra escura", "Alienígena" };
        public static readonly string[] hairStyleNames = { "Careca", "Curto", "Moicano", "Longo", "Rabo de cavalo", "Black power" };
        public static readonly string[] hairColorNames = { "Preto", "Castanho", "Ruivo escuro", "Loiro", "Ruivo", "Grisalho", "Azul", "Rosa" };
        public static readonly string[] eyeColorNames = { "Castanho", "Azul", "Verde", "Preto" };
        public static readonly string[] beardNames = { "Sem barba", "Bigode", "Barba cheia" };
        public static readonly string[] faceNames = { "Neutro", "Sorridente", "Bravo" };

        public Color skin => skinTones[Mathf.Clamp(skinTone, 0, skinTones.Length - 1)];
        public Color hair => hairColors[Mathf.Clamp(hairColor, 0, hairColors.Length - 1)];
        public Color eyes => eyeColors[Mathf.Clamp(eyeColor, 0, eyeColors.Length - 1)];

        public static CharacterProfile Default() => new CharacterProfile { skinTone = 2, hairStyle = 1, hairColor = 1, eyeColor = 0, beard = 0, face = 0 };

        public static CharacterProfile Random(System.Random random)
        {
            return new CharacterProfile
            {
                skinTone = (byte)random.Next(skinTones.Length - 1),
                hairStyle = (byte)random.Next(hairStyleNames.Length),
                hairColor = (byte)random.Next(hairColors.Length),
                eyeColor = (byte)random.Next(eyeColors.Length),
                beard = (byte)random.Next(beardNames.Length),
                face = (byte)random.Next(faceNames.Length)
            };
        }

        public CharacterProfile Sanitized()
        {
            CharacterProfile copy = this;
            copy.skinTone = (byte)Mathf.Clamp(skinTone, 0, skinTones.Length - 1);
            copy.hairStyle = (byte)Mathf.Clamp(hairStyle, 0, hairStyleNames.Length - 1);
            copy.hairColor = (byte)Mathf.Clamp(hairColor, 0, hairColors.Length - 1);
            copy.eyeColor = (byte)Mathf.Clamp(eyeColor, 0, eyeColors.Length - 1);
            copy.beard = (byte)Mathf.Clamp(beard, 0, beardNames.Length - 1);
            copy.face = (byte)Mathf.Clamp(face, 0, faceNames.Length - 1);
            return copy;
        }

        public int Pack() => skinTone | hairStyle << 4 | hairColor << 8 | eyeColor << 12 | beard << 16 | face << 20;

        public static CharacterProfile Unpack(int value)
        {
            var profile = new CharacterProfile
            {
                skinTone = (byte)(value & 15),
                hairStyle = (byte)(value >> 4 & 15),
                hairColor = (byte)(value >> 8 & 15),
                eyeColor = (byte)(value >> 12 & 15),
                beard = (byte)(value >> 16 & 15),
                face = (byte)(value >> 20 & 15)
            };
            return profile.Sanitized();
        }

        public bool Equals(CharacterProfile other) => Pack() == other.Pack();

        public override bool Equals(object obj) => obj is CharacterProfile other && Equals(other);

        public override int GetHashCode() => Pack();
    }
}
