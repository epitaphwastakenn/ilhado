using UnityEngine;

namespace Ilhado
{
    public static class CosmeticWaists
    {
        public static readonly string[] names = { "Nenhum", "Cauda de raposa", "Boia de patinho", "Coelho de pelúcia", "Granadas e abacate", "Coldres duplos", "Cantil e pá", "Caveira coroada", "Grimório faminto", "Pergaminho ninja", "Camisa xadrez amarrada" };

        public static readonly float[] sways = { 0f, 1f, 0f, 1f, 0f, 0f, 0f, 0.6f, 0.6f, 0f, 0f };

        public static readonly Vector3[] pivots =
        {
            Vector3.zero,
            new Vector3(0f, 0.905f, -0.165f),
            Vector3.zero,
            new Vector3(-0.222f, 0.945f, -0.152f),
            Vector3.zero,
            Vector3.zero,
            Vector3.zero,
            new Vector3(0.16f, 0.935f, -0.13f),
            new Vector3(-0.225f, 0.94f, -0.12f),
            Vector3.zero,
            Vector3.zero
        };
    }
}
