namespace Ilhado
{
    public enum PieceKind
    {
        Foundation,
        Wall,
        Doorway,
        Window,
        Floor,
        Stairs,
        Door,
        Placeable,
        Lock
    }

    public enum BuildTier
    {
        Wood,
        Stone,
        Metal
    }

    public static class BuildText
    {
        public static string TierName(BuildTier tier)
        {
            switch (tier)
            {
                case BuildTier.Stone: return "Pedra";
                case BuildTier.Metal: return "Metal";
                default: return "Madeira";
            }
        }

        public static string KindName(PieceKind kind)
        {
            switch (kind)
            {
                case PieceKind.Foundation: return "Fundação";
                case PieceKind.Wall: return "Parede";
                case PieceKind.Doorway: return "Batente";
                case PieceKind.Window: return "Janela";
                case PieceKind.Floor: return "Piso";
                case PieceKind.Stairs: return "Escada";
                case PieceKind.Door: return "Porta";
                case PieceKind.Lock: return "Tranca";
                default: return "Objeto";
            }
        }

        public static string MaterialId(BuildTier tier)
        {
            switch (tier)
            {
                case BuildTier.Stone: return "pedra";
                case BuildTier.Metal: return "metal";
                default: return "madeira";
            }
        }

        public static bool IsWallLike(PieceKind kind) => kind == PieceKind.Wall || kind == PieceKind.Doorway || kind == PieceKind.Window;

        public static bool IsSurface(PieceKind kind) => kind == PieceKind.Foundation || kind == PieceKind.Floor;
    }
}
