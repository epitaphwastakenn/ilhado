using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CosmeticHatModels
    {
        const int firstBatch = 10;

        public static Mesh Build(int variant)
        {
            if (variant <= 0 || variant >= CosmeticHats.names.Length) return null;
            return BlenderModel.Load(variant > firstBatch ? "COSM/chapeus2" : "COSM/chapeus").Part("chapeu" + variant).ToMesh("CosmeticHat" + variant.ToString("00"));
        }
    }
}
