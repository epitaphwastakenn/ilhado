namespace Ilhado
{
    public static partial class GameInput
    {
        static readonly int[] moveParts = { 1, 3, 2, 4 };

        public static string ForwardKey() => MovePart(0, "Analógico esq. para a frente");
        public static string BackKey() => MovePart(2, "Analógico esq. para trás");
        public static string ThrottleKeys() => usingPad ? MoveKeys() : ForwardKey() + " " + BackKey();

        static string MovePart(int part, string stick)
        {
            Ensure();
            return usingPad ? stick : KeyName(moveAction.bindings[moveParts[part]].effectivePath ?? string.Empty);
        }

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

        public static string AheadLabel() => MoveLabel(1, "Analógico para frente");

        public static string BackLabel() => MoveLabel(2, "Analógico para trás");

        static string MoveLabel(int part, string pad)
        {
            Ensure();
            return usingPad ? pad : KeyName(moveAction.bindings[part].effectivePath ?? string.Empty);
        }

        public static string LookKeys() => usingPad ? "Analógico dir." : "Mouse";

        public static string BoostKey() => SprintLabel();
    }
}
