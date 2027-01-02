using UnityEngine;

namespace Ilhado
{
    public class BoatSkin : MonoBehaviour
    {
        public MeshFilter[] parts = new MeshFilter[0];
        public Mesh[] meshes = new Mesh[0];
        public int looks = 3;

        public void Show(Biome biome)
        {
            int look = biome == Biome.Tundra ? 1 : biome == Biome.Desert ? 2 : 0;
            for (int i = 0; i < parts.Length; i++)
            {
                int slot = i * looks + look;
                if (parts[i] != null && slot < meshes.Length && meshes[slot] != null) parts[i].sharedMesh = meshes[slot];
            }
        }
    }
}
