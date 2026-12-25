using UnityEngine;

namespace Ilhado
{
    public sealed partial class CharacterAssembly
    {
        static readonly int[] outfitGloves = { -1, -1, -1, -1, -1, CharacterLook.outfitInkSoft, CharacterLook.outfitInkSoft, CharacterLook.white, -1, CharacterLook.outfitSteelDeep, CharacterLook.outfitSuitShade };

        void GloveHands(int outfit)
        {
            if (outfit <= 0 || outfit >= outfitGloves.Length || outfitGloves[outfit] < 0) return;
            Vector2 skin = CharacterLook.Uv(CharacterLook.skin);
            Vector2 nail = CharacterLook.Uv(CharacterLook.nail);
            Vector2 glove = CharacterLook.Uv(outfitGloves[outfit]);
            for (int i = 0; i < vertexCount; i++)
            {
                Vector3 p = positions[i];
                if (p.y > 0.8f || p.y < 0.4f || Mathf.Abs(p.x) < 0.2f) continue;
                if ((uvs[i] - skin).sqrMagnitude < 1e-7f || (uvs[i] - nail).sqrMagnitude < 1e-7f) uvs[i] = glove;
            }
        }

        void AddSleeve(int outfit, bool right) => Add(right ? CharacterPartGroup.ViewSleeveRight : CharacterPartGroup.ViewSleeveLeft, outfit);
    }
}
