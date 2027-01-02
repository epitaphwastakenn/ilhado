using UnityEngine;

namespace Ilhado
{
    public static class AnimalWords
    {
        static readonly string[] parrotLines =
        {
            "Louro quer bolacha!",
            "Foi ele! Foi ele!",
            "Perdeu a chave de novo?",
            "Terra à vista! Ah, não, é pedra.",
            "Alguém aí tem milho?",
            "Eu vi o que você fez.",
            "Atira direito, bonitão!",
            "Curupaco! Cadê o jantar?",
            "Esse caminho de novo?",
            "Louro lindo! Louro rico!",
            "Não fui eu que comi.",
            "Cuidado com o degrau. Brincadeira.",
            "Você ronca, sabia?",
            "Bonito chapéu. Era do seu avô?",
            "Me paga um abacaxi!",
            "Silêncio! Estou pensando.",
            "Eu sou o capitão aqui!",
            "Quem soltou isso? Não fui eu."
        };

        static readonly string[] parrotWarnings =
        {
            "Inimigo! Inimigo!",
            "Olha lá! Olha lá!",
            "Corre, chefe!",
            "Gente ruim chegando!",
            "Perigo! Curupaco! Perigo!"
        };

        static readonly string[] names = { "Mimosa", "Pipoca", "Paçoca", "Trovão", "Farofa", "Estrela", "Biscoito", "Canela", "Tapioca", "Cacau", "Pitanga", "Bolota", "Faísca", "Amora", "Queijinho", "Rapadura" };

        public static int parrotCount => parrotLines.Length;
        public static int warningCount => parrotWarnings.Length;

        public static string Parrot(int index, bool warning) => warning ? parrotWarnings[index % parrotWarnings.Length] : parrotLines[index % parrotLines.Length];

        public static string AnyName() => names[Random.Range(0, names.Length)];

        public static bool IsFeminine(AnimalKind kind) => kind != null && (kind.id == "vaca" || kind.id == "ovelha" || kind.id == "galinha");

        public static string It(AnimalKind kind) => IsFeminine(kind) ? "ela" : "ele";

        static string Ends(AnimalKind kind, string stem) => stem + (IsFeminine(kind) ? "a" : "o");

        public static string Mood(AnimalKind kind, bool young, float fed, float joy, bool carrying)
        {
            if (fed < 12f) return Ends(kind, "fraquinh") + " de fome";
            if (fed < 35f) return "com fome, olhando para a sua mochila";
            if (carrying) return young ? "feliz" : "esperando filhote";
            if (joy < 25f) return Ends(kind, "emburrad");
            if (joy < 50f) return Ends(kind, "quiet");
            if (fed > 80f && joy > 80f) return Ends(kind, "orgulhos") + " da vida";
            return "contente";
        }

        public static string FoodList(AnimalKind kind)
        {
            string text = string.Empty;
            int shown = 0;
            for (int i = 0; i < kind.food.Length && shown < 3; i++)
            {
                ItemDefinition item = Game.items != null ? Game.items.Find(kind.food[i]) : null;
                if (item == null) continue;
                text += (shown == 0 ? string.Empty : shown == 2 ? " ou " : ", ") + item.displayName.ToLowerInvariant();
                shown++;
            }
            return text.Length > 0 ? text : "comida";
        }
    }
}
