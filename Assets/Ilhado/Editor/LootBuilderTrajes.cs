namespace Ilhado.EditorTools
{
    public static partial class LootBuilder
    {
        static void CastClothes(Draft t, string kind)
        {
            switch (kind)
            {
                case "castle":
                case "crate_castelo":
                    Add(t, "calca_arcanista", 1, 1, 1.5f);
                    Add(t, "cinto_arcanista", 1, 1, 1.3f);
                    Add(t, "capuz_arcanista", 1, 1, 0.6f);
                    Add(t, "manto_arcanista", 1, 1, 0.3f);
                    break;
                case "crate_nobre":
                    Add(t, "calca_arcanista", 1, 1, 2.4f);
                    Add(t, "cinto_arcanista", 1, 1, 2.2f);
                    Add(t, "capuz_arcanista", 1, 1, 1.3f);
                    Add(t, "manto_arcanista", 1, 1, 0.8f);
                    break;
                case "church":
                    Add(t, "calca_arcanista", 1, 1, 1.1f);
                    Add(t, "cinto_arcanista", 1, 1, 0.9f);
                    Add(t, "capuz_arcanista", 1, 1, 0.35f);
                    break;
                case "crate_mina":
                    Add(t, "capacete_artilheiro", 1, 1, 1.5f);
                    Add(t, "camisa_artilheiro", 1, 1, 1.4f);
                    Add(t, "calca_artilheiro", 1, 1, 1.4f);
                    Add(t, "cartucheira_artilheiro", 1, 1, 0.35f);
                    break;
                case "military":
                    Add(t, "capacete_artilheiro", 1, 1, 1f);
                    Add(t, "camisa_artilheiro", 1, 1, 1f);
                    Add(t, "calca_artilheiro", 1, 1, 1f);
                    Add(t, "cartucheira_artilheiro", 1, 1, 0.5f);
                    break;
                case "crate_armory":
                    Add(t, "capacete_artilheiro", 1, 1, 1.6f);
                    Add(t, "camisa_artilheiro", 1, 1, 1.6f);
                    Add(t, "calca_artilheiro", 1, 1, 1.6f);
                    Add(t, "cartucheira_artilheiro", 1, 1, 0.9f);
                    break;
            }
        }
    }
}
