namespace Ilhado
{
    public enum DomTalk : byte
    {
        Guest,
        Stranger,
        Struck,
        Flip,
        Drum,
        Whistle,
        Smoke,
        Reload,
        Flee,
        Blade,
        Shotgun,
        Tired,
        Downed,
        Alone,
        Death
    }

    public static class DomLines
    {
        static readonly string[][] lines =
        {
            new[] { "Sente-se. Não aí. Aí é do meu gato.", "Bela roupa. Eu conheço o alfaiate. Ele também me deve.", "Se for sobre as antenas, já paguei. Se for sobre o barco, nunca vi barco.", "Café? Está fraco, mas o último que reclamou agora serve o café.", "O senhor anda bem. Quem anda bem aqui costuma chegar em casa." },
            new[] { "Hora marcada o senhor não tem. Coragem, vejo que sobrou.", "Limpou os pés na entrada? Não? Que pena.", "A porta por onde entrou também serve para sair. Conto até três." },
            new[] { "Esse terno custou mais que a sua aldeia.", "No meu escritório? Que falta de educação." },
            new[] { "Reunião encerrada.", "Essa mesa era do meu avô. Culpa sua." },
            new[] { "Minha vez de falar. Eu falo rápido.", "Com licença. Vou pontuar a conversa." },
            new[] { "Rapazes! Tem visita sem convite.", "Alguém aí ainda quer receber este mês?" },
            new[] { "Um charuto para clarear as ideias.", "Na minha idade, a gente sai à francesa." },
            new[] { "Um momento. Até trovão respira.", "Cinquenta balas. Antigamente bastava uma." },
            new[] { "Fique com a sala. Eu prefiro a vista.", "Isto não é fuga. É mudança de escritório." },
            new[] { "Mandei afiar esta bengala em 58. Vamos ver se valeu.", "Segure meu casaco. Não, no chão mesmo." },
            new[] { "Dois canos, dois argumentos.", "Chegue mais perto. Fica mais barato." },
            new[] { "Meu médico falou para evitar escada.", "Dói o joelho. Vai nevar." },
            new[] { "Durma. O tapete já ia para a lavanderia.", "Mande a conta para a viúva." },
            new[] { "Foram embora? Nem provaram o café." },
            new[] { "A chave está no bolso de dentro. Não amasse o lenço." }
        };

        public static int Count(DomTalk talk) => lines[(int)talk].Length;

        public static string Of(DomTalk talk, int index) => lines[(int)talk][UnityEngine.Mathf.Abs(index) % lines[(int)talk].Length];
    }
}
