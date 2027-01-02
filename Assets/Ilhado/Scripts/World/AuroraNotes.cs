using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AuroraNotes
    {
        public struct Note
        {
            public string from;
            public string text;

            public Note(string from, string text)
            {
                this.from = from;
                this.text = text;
            }
        }

        const string sky = "{clima}";
        const string drop = "{carga}";
        const string family = "Frequência da Família";
        const string amateur = "Rádio amador";
        const string station = "Rádio Pedra Fria";
        const string police = "Faixa da polícia";
        const string unknown = "Origem desconhecida";

        static readonly Note[] notes =
        {
            new Note(station, "Previsão da Rede Aurora: {clima} {quando}. Quem tem lenha tem amigo."),
            new Note(station, "Atenção, pescadores: {clima} {quando}. O gelo não avisa, a gente avisa."),
            new Note("Piloto de carga", "Aqui é o cargueiro. Solto a encomenda {carga}, {horario}. Se cair na sua cabeça, considere entregue."),
            new Note("Piloto de carga", "Confirmado o ponto: {carga}. Desta vez eu amarrei o paraquedas."),
            new Note(family, "Três caixas de champanhe no cais. Se perguntarem, é remédio. Se provarem, é remédio bom."),
            new Note(family, "O Dom quer a neve do portão limpa. Limpa mesmo. Da última vez sobrou um sapato."),
            new Note(family, "Avisa o cozinheiro: jantar para doze. Um deles ainda não sabe que é o último."),
            new Note(family, "Quem estacionou no lugar do Dom tem até a sobremesa para tirar. O carro ou a si mesmo."),
            new Note(family, "Barco sem luz às duas. Se ouvirem um piano caindo na água, era para cair."),
            new Note(family, "Perdemos um pacote no gelo. Quem achar ganha um abraço. Quem abrir ganha dois, bem apertados."),
            new Note(family, "Trocaram o açúcar da padaria pela mercadoria. A cidade inteira está acordada desde terça."),
            new Note(family, "O alfaiate errou a manga do Dom. O alfaiate agora mora longe. Precisamos de outro alfaiate."),
            new Note(amateur, "CQ, CQ, aqui é o Tonho da Geada. Alguém na escuta? Só o alce? Boa noite, alce."),
            new Note(amateur, "Troco um rádio que chia por um rádio que não chia. O meu chia, mas é companheiro."),
            new Note(amateur, "Minha avó captou uma novela inteira no garfo. Diz que o final é triste e que o garfo enferrujou."),
            new Note(amateur, "Dia quarenta e um sem ver ninguém. Hoje o boneco de neve ganhou de mim no dominó."),
            new Note(amateur, "Se você está me ouvindo, desligou o fogão? Pense bem. Eu espero."),
            new Note(amateur, "Aqui é a Nina, da cabana. Compro pele, vendo chá, não respondo sobre o porão."),
            new Note(amateur, "Vende-se trenó, quase novo. Os cachorros não estão à venda, eles pediram para avisar."),
            new Note(amateur, "Pesquei um peixe tão grande que o buraco no gelo foi quem saiu. Câmbio."),
            new Note(amateur, "Lição da semana: não se lambe antena. Repito, não se lambe. Câmbio, com dificuldade."),
            new Note(station, "Achados e perdidos: uma luva esquerda, um dente de ouro e um senhor chamado Osvaldo."),
            new Note(station, "O baile de sábado está mantido. Tragam agasalho, um prato de comida e nenhum rancor."),
            new Note(station, "O cinema avisa: a última fila está interditada. O urso já comprou o ingresso."),
            new Note(station, "Nota da prefeitura: a neve é de todos, mas a pá é do Anselmo. Devolvam a pá do Anselmo."),
            new Note(station, "Hoje no jantar dançante: a banda perdeu o trem, o trem perdeu a banda. Haverá um disco."),
            new Note(station, "O padre de São Nicolau pede que parem de esconder garrafas no sino. Ele toca engraçado."),
            new Note(police, "Central, encontrei pegadas de um homem e de um alce. Lado a lado. De mãos dadas, eu diria."),
            new Note(police, "Suspeito visto de sobretudo elegante. Central, aqui todo suspeito é elegante. Câmbio."),
            new Note(police, "Quem mexeu na rosquinha da viatura dois? Isto não é uma pergunta, é uma investigação."),
            new Note(police, "Denúncia de barulho no morro. Era o vento. Demos uma advertência ao vento."),
            new Note("Estação Polar", "Registro sete: o gelo cantou de novo às três e doze. Mesma nota. Desta vez alguém respondeu."),
            new Note("Estação Polar", "Aos colegas que saíram ontem: a sopa ainda está quente. Isso foi há onze anos."),
            new Note("Estação Polar", "A sonda voltou do fundo com a nossa bandeira amarrada. Nós nunca descemos com bandeira."),
            new Note(unknown, "Sete, quatro, quatro, um. Lã, sal, lanterna. Sete, quatro, quatro, um. Boa noite, morro."),
            new Note(unknown, "O sinal vem de baixo. Repito, de baixo. Parem de apontar as antenas para o céu."),
            new Note(unknown, "Aqui fala a Rede Aurora. Aqui fala a Rede Aurora. Não há ninguém na sala enquanto eu falo."),
            new Note(unknown, "Uma caixinha de música, vinte e dois segundos. Depois alguém dá corda outra vez."),
            new Note("Bunker Boreal", "Porta três fechada, porta quatro fechada. Quem está batendo na porta cinco? Não existe porta cinco."),
            new Note("Bunker Boreal", "Inventário: duzentas latas de ervilha, nenhum abridor. A guerra foi perdida aqui dentro.")
        };

        public static int count => notes.Length;

        public static Note Of(int index) => notes[Mathf.Clamp(index, 0, notes.Length - 1)];

        public static bool Fits(int index, AuroraIntel intel)
        {
            string text = notes[index].text;
            return (!text.Contains(sky) || intel.sky != WeatherKind.Clear) && (!text.Contains(drop) || intel.hasDrop);
        }

        public static string Write(int index, AuroraIntel intel, double clock)
        {
            string text = Of(index).text;
            if (text.IndexOf('{') < 0) return text;
            text = text.Replace(sky, WeatherPlan.Of(intel.sky).title.ToLowerInvariant()).Replace("{quando}", AuroraNet.Soon((float)(intel.skyAt - clock)));
            if (text.Contains(drop)) text = text.Replace(drop, SupplySpots.Region(intel.drop)).Replace("{horario}", AuroraNet.Soon((float)(intel.dropAt - clock)));
            return text;
        }
    }
}
