using UnityEngine;

namespace Ilhado
{
    public static class CosmeticBacks
    {
        public static readonly string[] names = { "Nenhum", "Ursinho grudado", "Asas de anjo", "Asas de morcego", "Casco com ilhota", "Rádio de campanha", "Foguete de ventosa", "Espada do meteoro", "Katanas cruzadas", "Capa do lobo", "Violão de praia" };

        public static readonly float[] sways = { 0f, 0f, 0.5f, 0.5f, 0f, 0f, 0f, 0f, 0f, 0.3f, 0f };

        public static readonly Vector3[] pivots =
        {
            Vector3.zero,
            Vector3.zero,
            new Vector3(0f, 1.2f, -0.24f),
            new Vector3(0f, 1.17f, -0.22f),
            Vector3.zero,
            Vector3.zero,
            Vector3.zero,
            Vector3.zero,
            Vector3.zero,
            new Vector3(0f, 1.36f, -0.02f),
            Vector3.zero
        };
    }
}
