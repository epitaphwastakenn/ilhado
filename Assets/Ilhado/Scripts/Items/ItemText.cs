using Unity.Collections;

namespace Ilhado
{
    public static class ItemText
    {
        public static FixedString32Bytes Fixed32(string text) => new FixedString32Bytes(Fit(text, 29));

        public static FixedString64Bytes Fixed64(string text) => new FixedString64Bytes(Fit(text, 61));

        public static FixedString128Bytes Fixed128(string text) => new FixedString128Bytes(Fit(text, 125));

        public static string Fit(string text, int maxBytes)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            int bytes = 0;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                bool pair = char.IsHighSurrogate(c) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]);
                int size = pair ? 4 : c < 0x80 ? 1 : c < 0x800 ? 2 : 3;
                if (bytes + size > maxBytes) return text.Substring(0, i);
                bytes += size;
                if (pair) i++;
            }
            return text;
        }

        public static string NameOf(ushort item)
        {
            ItemDefinition definition = Game.items != null ? Game.items.Get(item) : null;
            return NameOf(definition);
        }

        public static string NameOf(ItemDefinition definition)
        {
            if (definition == null) return "Item";
            return string.IsNullOrEmpty(definition.displayName) ? definition.id : definition.displayName;
        }

        public static string Describe(ItemStack stack)
        {
            string name = NameOf(stack.item);
            return stack.amount > 1 ? name + " x" + stack.amount : name;
        }
    }
}
