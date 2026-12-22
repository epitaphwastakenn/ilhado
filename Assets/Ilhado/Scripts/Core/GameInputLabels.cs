namespace Ilhado
{
    public static partial class GameInput
    {
        static readonly int[] moveParts = { 1, 3, 2, 4 };

        public static string MoveKeys()
        {
            Ensure();
            if (usingPad) return "Analógico esq.";
            string text = string.Empty;
            bool arrows = true;
            foreach (int part in moveParts)
            {
                string path = moveAction.bindings[part].effectivePath ?? string.Empty;
                arrows &= path.EndsWith("Arrow");
                text += (text.Length > 0 ? " " : string.Empty) + KeyName(path);
            }
            return arrows ? "Setas" : text;
        }

        public static string LookKeys() => usingPad ? "Analógico dir." : "Mouse";

        public static string BoostKey() => SprintLabel();
    }
}
