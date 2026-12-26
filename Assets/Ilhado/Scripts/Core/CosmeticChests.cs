using UnityEngine;

namespace Ilhado
{
    public static class CosmeticChests
    {
        public static readonly string[] names = { "Nenhum", "Gravata de palhaço", "Medalhas demais", "Colar havaiano", "Abacaxi ostentação", "Bandoleira do exagero", "Cachecol ao vento", "Gola do rei", "Capivara no canguru", "Coração de corda", "Gorjal da caveira", "Babador de lagosta", "Relógio cuco" };

        public static readonly float[] sways = { 0f, 0f, 0f, -0.12f, -0.25f, 0f, 0.3f, 0f, -0.15f, 0f, 0f, 0f, -0.2f };

        public static readonly CosmeticSway[] kinds = { CosmeticSway.None, CosmeticSway.None, CosmeticSway.None, CosmeticSway.Plush, CosmeticSway.Plush, CosmeticSway.None, CosmeticSway.Tail, CosmeticSway.None, CosmeticSway.Plush, CosmeticSway.None, CosmeticSway.None, CosmeticSway.None, CosmeticSway.Plush };

        public static readonly Vector3[] pivots =
        {
            Vector3.zero,
            Vector3.zero,
            Vector3.zero,
            new Vector3(0f, 1.37f, 0f),
            new Vector3(0f, 1.37f, 0f),
            Vector3.zero,
            new Vector3(0f, 1.36f, 0f),
            Vector3.zero,
            new Vector3(0f, 1.37f, 0f),
            Vector3.zero,
            Vector3.zero,
            Vector3.zero,
            new Vector3(0f, 1.37f, 0f)
        };
    }
}
