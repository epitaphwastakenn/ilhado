namespace Ilhado
{
    public static class CosmeticHats
    {
        public static readonly string[] names = { "Nenhum", "Orelhas de gato", "Touca de sapinho", "Cogumelo", "Patinho no banho", "Boina militar", "Capacete com ninho", "Chifres sombrios", "Auréola quebrada", "Elmo de samurai", "Coelho na cartola" };

        public const byte keepsHair = 0;
        public const byte flattensHair = 1;
        public const byte hidesHair = 2;

        public static readonly byte[] hairRules = { 0, 0, 1, 1, 0, 1, 1, 0, 0, 1, 1 };
    }
}
