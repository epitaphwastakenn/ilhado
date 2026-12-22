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

    public enum MountKind
    {
        Floor,
        Wall,
        Ceiling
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

        public static string MountHint(MountKind mount)
        {
            switch (mount)
            {
                case MountKind.Wall: return "Mire em uma parede";
                case MountKind.Ceiling: return "Mire no teto";
                default: return "Mire em uma superfície plana";
            }
        }

        public static int UpgradeCost(PieceKind kind, int level)
        {
            if (level < 0 || level >= StructurePiece.maxLevel) return 0;
            switch (kind)
            {
                case PieceKind.Door: return level == 0 ? 35 : 95;
                case PieceKind.Foundation: return level == 0 ? 55 : 155;
                case PieceKind.Stairs: return level == 0 ? 50 : 145;
                default: return level == 0 ? 44 : 134;
            }
        }

        public static string LevelNote(BuildPiece piece)
        {
            if (piece == null || !StructurePiece.HasLevels(piece.kind, piece.tier)) return null;
            string Step(int level) => "nível " + (level + 1) + " por " + UpgradeCost(piece.kind, level - 1) + " (vida " + (piece.maxHealth * StructurePiece.LevelScale(level)).ToString("0") + ")";
            return "Com o martelo na mão, segure " + GameInput.AimLabel() + " na peça: " + Step(1) + ", " + Step(2) + ".";
        }

        public static bool IsWallLike(PieceKind kind) => kind == PieceKind.Wall || kind == PieceKind.Doorway || kind == PieceKind.Window;

        public static bool IsSurface(PieceKind kind) => kind == PieceKind.Foundation || kind == PieceKind.Floor;
    }
}
