using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CosmeticWaistModels
    {
        public static Mesh Build(int variant)
        {
            if (variant < 1 || variant >= CosmeticWaists.names.Length) return null;
            return BlenderModel.Load("COSM/cintura_" + variant.ToString("00")).parts[0].ToMesh("CosmeticWaist" + variant);
        }
    }
}
