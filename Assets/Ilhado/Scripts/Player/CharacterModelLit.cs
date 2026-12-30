using UnityEngine;

namespace Ilhado
{
    public partial class CharacterModel
    {
        const float litPower = 1.25f;

        static readonly int emissionMapId = Shader.PropertyToID("_EmissionMap");
        static readonly int emissionColorId = Shader.PropertyToID("_EmissionColor");

        public bool litClothes { get; private set; }

        static bool IsLit(in CharacterWear wear)
        {
            const int nadirHat = 13;
            const int nadirVest = 7;
            const int nadirPants = 10;
            return CharacterGarments.CastGlows(wear) || wear.hat == nadirHat || wear.shirt == CharacterGarments.nadirShirt || wear.vest == nadirVest || wear.pants == nadirPants;
        }

        void Kindle(in CharacterWear wear)
        {
            litClothes = IsLit(wear);
            Kindle(lookMaterial);
            Kindle(viewMaterial);
        }

        void Kindle(Material material)
        {
            if (material == null) return;
            if (!litClothes)
            {
                material.DisableKeyword("_EMISSION");
                return;
            }
            material.EnableKeyword("_EMISSION");
            material.SetTexture(emissionMapId, CharacterLook.LitMap());
            material.SetColor(emissionColorId, new Color(litPower, litPower, litPower, 1f));
        }
    }
}
