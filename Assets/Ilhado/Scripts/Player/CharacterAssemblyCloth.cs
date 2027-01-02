using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class CharacterAssembly
    {
        const float openHalf = 0.1f;
        const float hemRoom = 0.02f;
        const float bootHidden = 0.18f;
        const float chestRest = 0.003f;
        const float chestMost = 0.06f;

        readonly List<float> chestDepths = new List<float>();
        readonly List<float> flankDepths = new List<float>();

        public float chestLift { get; private set; }

        void AddCloth(in CharacterWear wear, bool geared)
        {
            int worn = vertexCount;
            int start = vertexCount;
            int first = indexCount;
            if (wear.cosmeticTop > 0) AddFirst(CharacterGarments.SnugTop(wear), CharacterPartGroup.CosmeticTopSnug, CharacterPartGroup.CosmeticTop, wear.cosmeticTop);
            else Add(CharacterPartGroup.Shirt, CharacterGarments.ShirtPiece(wear, geared));
            if (wear.cosmeticTop == 0 && wear.cosmeticJacket == 0 && wear.backpack < 0 && wear.tuckTop <= 0f && !CharacterGarments.WearsCoat(wear)) Add(CharacterPartGroup.Shirt, CharacterGarments.CapePiece(wear.shirt));
            if (CharacterGarments.WearsCoat(wear)) UnderCoat(start, first, wear);
            if (wear.cosmeticJacket > 0) CutTop(start, first, CosmeticFits.Jacket(wear.cosmeticJacket), CharacterGarments.JacketSleeve(wear.cosmeticJacket));
            start = vertexCount;
            first = indexCount;
            if (wear.cosmeticPants > 0) AddFirst(CharacterGarments.UnderHem(wear), CharacterPartGroup.CosmeticPantsSnug, CharacterPartGroup.CosmeticPants, wear.cosmeticPants);
            else Add(CharacterPartGroup.Pants, CharacterGarments.PantsPiece(wear, geared));
            if (CharacterGarments.Sweeps(wear)) Squeeze(start, CharacterGarments.arcanistHem, 0.88f);
            if (CharacterGarments.WearsCoat(wear)) Squeeze(start, CharacterGarments.coatHem, 0.94f, CharacterGarments.coatHip);
            if (wear.cosmeticJacket > 0) CutWaist(start, first, CosmeticFits.Jacket(wear.cosmeticJacket));
            if (wear.cosmeticJacket > 0 && wear.cosmeticPants > 0 && CosmeticFits.Pants(wear.cosmeticPants).loose) Squeeze(start, CosmeticFits.Jacket(wear.cosmeticJacket).low);
            start = vertexCount;
            first = indexCount;
            if (wear.cosmeticShoes > 0) Add(CharacterPartGroup.CosmeticShoes, wear.cosmeticShoes);
            else if (!CharacterGarments.IsCostume(wear, geared)) Add(CharacterPartGroup.Shoes, wear.shoes);
            if (wear.cosmeticPants > 0 && CosmeticFits.Pants(wear.cosmeticPants).coversBoots) Cut(start, first, index => positions[index].y > bootHidden);
            if (wear.cosmeticJacket > 0) Add(CharacterPartGroup.CosmeticJacket, wear.cosmeticJacket);
            Add(CharacterPartGroup.Vest, wear.vest);
            MeasureChest(worn);
        }

        static Vector3 ChestSize(float y)
        {
            float t = Mathf.InverseLerp(1.07f, 1.282f, y);
            return new Vector3(Mathf.Lerp(0.222f, 0.252f, t), Mathf.Lerp(0.016f, 0.002f, t), Mathf.Lerp(0.167f, 0.147f, t));
        }

        static float Bulge(float share) => Mathf.Pow(1f - Mathf.Pow(Mathf.Min(0.95f, Mathf.Abs(share)), 2.7f), 1f / 2.7f);

        void MeasureChest(int first)
        {
            chestDepths.Clear();
            flankDepths.Clear();
            for (int i = first; i < vertexCount; i++)
            {
                Vector3 p = positions[i];
                if (p.y < 1.06f || p.y > 1.29f) continue;
                Vector3 size = ChestSize(p.y);
                float across = Mathf.Abs(p.x);
                if (p.z > 0.05f && across < 0.13f && normals[i].z > 0.4f) chestDepths.Add(p.z - size.y - size.z * Bulge(across / size.x));
                else if (p.y < 1.17f && Mathf.Abs(p.z - size.y) < 0.1f && Mathf.Abs(normals[i].x) > 0.6f && normals[i].x * p.x > 0f && !OnArm(i)) flankDepths.Add(across - size.x * Bulge((p.z - size.y) / size.z));
            }
            chestLift = Mathf.Clamp(Mathf.Max(Thickest(chestDepths, 0.95f), Thickest(flankDepths, 0.85f)) - chestRest, 0f, chestMost);
        }

        static float Thickest(List<float> depths, float share)
        {
            if (depths.Count == 0) return 0f;
            depths.Sort();
            return depths[Mathf.FloorToInt((depths.Count - 1) * share)];
        }

        void AddFirst(bool snug, CharacterPartGroup tight, CharacterPartGroup usual, int variant) => Add(snug && CharacterLibrary.Has(tight, variant) ? tight : usual, variant);

        bool OnArm(int index)
        {
            float arm = 0f;
            for (int k = index * 4; k < index * 4 + 4; k++) if (CharacterGarments.IsArmBone(bones[k])) arm += weights[k];
            return arm > 0.5f;
        }

        static bool Beneath(Vector3 p, ClothFit jacket) => p.z < 0f || Mathf.Abs(p.x) > openHalf ? p.y < jacket.cut : p.y < jacket.cutFront;

        void CutTop(int start, int first, ClothFit jacket, bool sleeved)
        {
            bool Hidden(int index)
            {
                Vector3 p = positions[index];
                if (OnArm(index)) return sleeved && !jacket.keepSleeves && p.y < jacket.cut;
                return p.y > jacket.low + hemRoom && Beneath(p, jacket);
            }
            Cut(start, first, Hidden);
        }

        void CutWaist(int start, int first, ClothFit jacket)
        {
            const float waist = 0.9f;
            if (jacket.low > waist - hemRoom) return;
            Cut(start, first, index => positions[index].y > waist && Beneath(positions[index], jacket));
        }

        void Squeeze(int start, float hem, float girth = 1f, float top = 9f)
        {
            const float longFrom = 0.7f;
            const float width = 0.25f;
            const float depth = 0.168f;
            if (hem > longFrom) return;
            for (int i = start; i < vertexCount; i++)
            {
                Vector3 p = positions[i];
                if (p.y > top) continue;
                float hold = Mathf.InverseLerp(hem - 0.09f, hem + 0.01f, p.y);
                float reach = Mathf.Pow(Mathf.Pow(Mathf.Abs(p.x) / (width * girth), 2.7f) + Mathf.Pow(Mathf.Abs(p.z) / (depth * girth), 2.7f), 1f / 2.7f);
                if (hold <= 0f || reach <= 1f) continue;
                float scale = Mathf.Lerp(1f, 1f / reach, hold);
                positions[i] = new Vector3(p.x * scale, p.y, p.z * scale);
            }
        }

        void Cut(int start, int first, System.Func<int, bool> hidden)
        {
            int kept = first;
            for (int i = first; i < indexCount; i += 3)
            {
                if (hidden(indices[i]) && hidden(indices[i + 1]) && hidden(indices[i + 2])) continue;
                indices[kept] = indices[i];
                indices[kept + 1] = indices[i + 1];
                indices[kept + 2] = indices[i + 2];
                kept += 3;
            }
            indexCount = kept;
            DropUnused(start, first);
        }

        void GloveHands(int glove)
        {
            if (glove < 0) return;
            Vector2 skin = CharacterLook.Uv(CharacterLook.skin);
            Vector2 nail = CharacterLook.Uv(CharacterLook.nail);
            Vector2 cloth = CharacterLook.Uv(glove);
            for (int i = 0; i < vertexCount; i++)
            {
                Vector3 p = positions[i];
                if (p.y > 0.8f || p.y < 0.4f || Mathf.Abs(p.x) < 0.2f) continue;
                if ((uvs[i] - skin).sqrMagnitude < 1e-7f || (uvs[i] - nail).sqrMagnitude < 1e-7f) uvs[i] = cloth;
            }
        }

        void AddViewCloth(in CharacterProfile profile, in CharacterWear wear, bool right)
        {
            CharacterPartGroup sleeve = right ? CharacterPartGroup.ViewSleeveRight : CharacterPartGroup.ViewSleeveLeft;
            if (CharacterLibrary.Has(sleeve, CharacterGarments.JacketView(wear.cosmeticJacket))) Add(sleeve, CharacterGarments.JacketView(wear.cosmeticJacket));
            else if (AddCoatCuff(wear, right)) return;
            else if (wear.cosmeticTop > 0 && CharacterLibrary.Has(sleeve, wear.cosmeticTop)) Add(sleeve, wear.cosmeticTop);
            else if (!CharacterGarments.ShowsWrist(wear.shirt)) Add(right ? CharacterPartGroup.ViewCuffRight : CharacterPartGroup.ViewCuffLeft, wear.shirt);
            else Add(right ? CharacterPartGroup.ViewWristRight : CharacterPartGroup.ViewWristLeft, profile[right ? Trait.WristRight : Trait.WristLeft]);
        }
    }
}
