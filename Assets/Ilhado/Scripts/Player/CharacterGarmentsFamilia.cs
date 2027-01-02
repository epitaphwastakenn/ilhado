using UnityEngine;

namespace Ilhado
{
    public static partial class CharacterGarments
    {
        public const int familyShirt = 24;
        public const int familyCoat = 18;
        public const int familyPants = 21;
        public const int familyCuff = 40;
        public const float coatHem = 0.43f;
        public const float coatHip = 0.8f;
        public const float coatCuff = 0.86f;

        public static bool WearsCoat(in CharacterWear wear) => wear.vest == familyCoat;
    }

    public static partial class CharacterHeadgear
    {
        public const int familyHat = firstCastHat + 2;
    }

    public static partial class ClothWeave
    {
        static readonly Vector3 chalk = new Vector3(206f, 212f, 224f);

        public static Color32 Pinstripe(float across, float girth, float speck, Vector3 cloth)
        {
            const float torsoGirth = 1f;
            const float ironed = 0.0047f;
            bool torso = girth > torsoGirth;
            float count = torso ? 63f : 27f;
            Vector3 tone = cloth;
            if (!torso && Mathf.Abs(across) < ironed) tone *= 1.32f;
            else if (!torso && across >= ironed && across < ironed * 2f) tone *= 0.8f;
            float half = Mathf.Min(0.49f, speck * count * 0.5f);
            float at = Mathf.Repeat(across * count + count * 0.5f + 0.5f + half, 1f) - half;
            float seen = Mathf.Max(0f, Mathf.Min(at + half, 0.125f) - Mathf.Max(at - half, 0f)) / (half * 2f);
            tone = Vector3.Lerp(tone, chalk, 0.5f * Mathf.Min(1f, seen));
            return new Color32((byte)Mathf.Clamp(tone.x, 0f, 255f), (byte)Mathf.Clamp(tone.y, 0f, 255f), (byte)Mathf.Clamp(tone.z, 0f, 255f), 255);
        }
    }

    public static partial class CharacterPaint
    {
        static void DyePinstripe(Color tint, float from, float to)
        {
            Vector3 cloth = ClothWeave.Tone(tint);
            float girth = canvas.girth;
            const float collarFrom = 1.3f;
            const float collarHalf = 0.04f;
            float speck = canvas.speck;
            canvas.Dye((across, along, under) => along > collarFrom && Mathf.Abs(across) * girth < collarHalf ? under : ClothWeave.Pinstripe(across, girth, speck, cloth), from, to);
        }

        static void CoatArm(in CharacterWear wear, bool view)
        {
            const float coatSleeve = 0.05f;
            if (CharacterGarments.WearsCoat(wear)) canvas.Flood(wear.vestTint, view ? viewCloth : coatSleeve, 2f);
        }
    }

    public sealed partial class CharacterAssembly
    {
        void UnderCoat(int start, int first, in CharacterWear wear)
        {
            const float shoulderLow = 1.2f;
            const float shoulderOut = 0.19f;
            float cuff = wear.shirt == CharacterGarments.familyShirt ? CharacterGarments.coatCuff : 0f;
            Cut(start, first, index => positions[index].y > cuff && OnArm(index) || positions[index].y > shoulderLow && Mathf.Abs(positions[index].x) > shoulderOut);
            if (wear.shirt == CharacterGarments.poncho) Cut(start, first, index => positions[index].y < 1.3f && (positions[index].z < 0f || Mathf.Abs(positions[index].x) > openHalf));
            Squeeze(start, CharacterGarments.coatHem, 0.94f, CharacterGarments.coatHip);
            for (int i = start; i < vertexCount; i++) Tighten(i);
        }

        void Tighten(int index)
        {
            const float room = 0.012f;
            const float low = 0.72f;
            const float high = 1.3f;
            Vector3 p = positions[index];
            if (p.y < low || p.y > high || p.z > 0f && Mathf.Abs(p.x) < openHalf || OnArm(index)) return;
            Vector3 size = p.y > 1.07f ? ChestSize(p.y) : new Vector3(Mathf.Lerp(0.234f, 0.222f, Mathf.InverseLerp(0.93f, 1f, p.y)), Mathf.Lerp(0f, 0.016f, Mathf.InverseLerp(0.86f, 1.02f, p.y)), Mathf.Lerp(0.16f, 0.167f, Mathf.InverseLerp(0.92f, 1.07f, p.y)));
            float ahead = p.z - size.y;
            float reach = Mathf.Pow(Mathf.Pow(Mathf.Abs(p.x) / (size.x + room), 2.7f) + Mathf.Pow(Mathf.Abs(ahead) / (size.z + room), 2.7f), 1f / 2.7f);
            if (reach > 1f) positions[index] = new Vector3(p.x / reach, p.y, size.y + ahead / reach);
        }

        bool AddCoatCuff(in CharacterWear wear, bool right)
        {
            if (!CharacterGarments.WearsCoat(wear)) return false;
            CharacterPartGroup cuff = right ? CharacterPartGroup.ViewCuffRight : CharacterPartGroup.ViewCuffLeft;
            if (wear.shirt == CharacterGarments.familyShirt) Add(cuff, wear.shirt);
            Add(cuff, CharacterGarments.familyCuff);
            return true;
        }
    }
}
