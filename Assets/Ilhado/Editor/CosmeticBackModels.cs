using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CosmeticBackModels
    {
        public static Mesh Build(int variant)
        {
            if (variant < 1 || variant >= CosmeticBacks.names.Length) return null;
            return BlenderModel.Load("COSM/costas_" + variant.ToString("00")).parts[0].ToMesh("CosmeticBack" + variant);
        }
    }
}
