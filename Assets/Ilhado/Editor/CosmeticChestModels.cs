using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CosmeticChestModels
    {
        public static Mesh Build(int variant)
        {
            if (variant < 1 || variant >= CosmeticChests.names.Length) return null;
            return BlenderModel.Load("COSM/peito_" + variant.ToString("00")).parts[0].ToMesh("CosmeticChest" + variant);
        }
    }
}
