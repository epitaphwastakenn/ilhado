using System;

namespace Ilhado.EditorTools
{
    public static partial class CharacterGearModels
    {
        public static bool IsCastHat(string id) => Array.IndexOf(castHats, id) >= 0;
    }
}
