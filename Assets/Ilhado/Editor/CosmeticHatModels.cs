using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CosmeticHatModels
    {
        public static Mesh Build(int variant)
        {
            if (variant <= 0 || variant >= CosmeticHats.names.Length) return null;
            return BlenderModel.Load("COSM/chapeus").Part("chapeu" + variant).ToMesh("CosmeticHat" + variant.ToString("00"));
        }
    }
}
