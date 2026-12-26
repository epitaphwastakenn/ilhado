using UnityEngine;

namespace Ilhado
{
    public static class CosmeticWaists
    {
        public static readonly string[] names = { "Nenhum", "Cauda de raposa", "Boia de patinho", "Coelho de pelúcia", "Granadas e abacate", "Coldres duplos", "Cantil e pá", "Caveira coroada", "Grimório faminto", "Pergaminho ninja", "Camisa xadrez amarrada", "Gato e rato", "Cauda de dragão", "Cinturão de campeão", "Laço encantado", "Corda dos sinos", "Máscara de gás raivosa", "Polvo abraçador", "Lanterna do fantasma", "Munição de giz de cera", "Tutu de bailarina" };

        public static readonly float[] sways = { 0f, 1f, 0f, 1f, 0f, 0f, 0f, 0.6f, 0.6f, 0f, 0f, 1f, 0.6f, 0f, 0.4f, 0f, 0.6f, 0f, 0.6f, 0f, -0.2f };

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
            Vector3.zero,
            new Vector3(0f, 0.905f, -0.165f),
            new Vector3(0f, 0.895f, -0.15f),
            Vector3.zero,
            new Vector3(0f, 0.95f, -0.2f),
            Vector3.zero,
            new Vector3(0.15f, 0.945f, -0.19f),
            Vector3.zero,
            new Vector3(-0.178f, 0.935f, -0.185f),
            Vector3.zero,
            new Vector3(0f, 0.95f, 0f)
        };
    }
}
