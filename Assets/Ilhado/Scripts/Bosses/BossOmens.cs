using UnityEngine;

namespace Ilhado
{
    public static class BossOmens
    {
        public const int lineCount = 3;
        const int stride = 8;

        static readonly string[] bossIds = { "rei_gosma", "caranguejo_colossal", "arvore_ancia", "yeti_tita", "lobo_alfa", "golem_gelo", "escorpiao_imperador", "verme_areia", "mecha_bandido", "farao_lich", "cervo_boreal", "dragao_geodo", "galeao_maldito", "medusa_lume", "rei_oco", "fortaleza_viva" };

        static readonly string[][] lines =
        {
            new[] { "Hoje vai ser uma péssima noite... para quem não gosta de reverências.", "Ajoelhem-se. O chão já está ficando escorregadio.", "Limpem o salão. Esta noite eu vou me esparramar nele." },
            new[] { "A maré trouxe vocês até mim. Hoje ela não leva ninguém de volta.", "Esta noite eu só ando para um lado: por cima de vocês.", "Escutem o estalo na areia... é a noite se fechando." },
            new[] { "Cada machadada ficou gravada nos meus anéis. Hoje eu cobro a conta.", "As raízes já sabem onde vocês dormem.", "Vocês gostam de lenha? A noite também gosta." },
            new[] { "Acendam o fogo que quiserem. Esta noite eu sopro mais forte.", "A montanha acordou com fome, e vocês cheiram a jantar.", "O que vai cair do céu hoje não é neve..." },
            new[] { "Corram agora. É mais divertido quando a presa já começa cansada.", "Quando a lua subir, contem as sombras à sua volta. Vai sobrar uma.", "A matilha já escolheu quem fica para trás." },
            new[] { "Mil anos parado. Esta noite, eu me mexo.", "O gelo não tem pressa. Mas hoje ele chega.", "Vocês vão ficar lindos... congelados." },
            new[] { "Olhem onde pisam. Hoje a noite tem ferrão.", "Uma picada basta. Eu trouxe várias.", "Esta noite o meu império cresce, um túmulo de cada vez." },
            new[] { "Não façam barulho. Não que vá adiantar.", "Sinto cada passo de vocês daqui de baixo.", "Hoje à noite, o chão vai abrir a boca." },
            new[] { "Motor quente, munição cheia. Hoje a noite é minha, bando de sucata!", "Podem guardar as moedas. Depois eu pego dos bolsos.", "Testando, testando... alvo de hoje: todo mundo." },
            new[] { "Dormi três mil anos. Quem me acordou não vai dormir hoje.", "Preparem as faixas. Esta noite tem vaga na pirâmide.", "O sol se põe, e a sorte de vocês vai junto." },
            new[] { "Quando o céu ficar verde, vocês já vão ter passado da hora de ir embora.", "Eu corro uma vez. O que vem depois de mim corre de novo.", "Olhem para cima esta noite. É a última coisa bonita que eu mostro." },
            new[] { "Sabem aquelas estrelas no teto? Uma delas está olhando para vocês.", "Tirem a mão dos cristais. Eu sinto falta de cada um.", "Hoje a pedra respira. Escutem as asas antes de verem os dentes." },
            new[] { "Içar velas. Esta noite a maré sobe em terra firme.", "Faltam marujos a bordo. Hoje eu recruto.", "Se ouvirem o sino, não corram para a praia. Eu não venho de lá." },
            new[] { "Quando o sino tocar, ninguém mais vai sentir o chão.", "Eu desço devagar. Vocês é que vão subir.", "Hoje toda a luz é minha. Procurem a sombra, se acharem." },
            new[] { "Perdi o corpo e guardei a coroa. Hoje eu procuro um corpo do meu tamanho.", "Quando eu mandar, ajoelhem. Quem fica de pé perde a cabeça, e eu sei bem como é.", "O trono está vazio. A armadura saiu para andar." },
            new[] { "Vocês passaram por mim o dia inteiro. Acharam que eu era só uma ruína.", "Hoje a ponte desce. Quem tiver coragem que suba e toque o sino.", "Janelas acesas, portão aberto. Podem entrar. Eu estou com fome." },
            new[] { "Perdi o corpo e guardei a coroa. Hoje eu procuro um corpo do meu tamanho.", "Quando eu mandar, ajoelhem. Quem fica de pé perde a cabeça, e eu sei bem como é.", "O trono está vazio. A armadura saiu para andar." }
        };

        public static int bossCount => bossIds.Length;

        public static string BossAt(int index) => bossIds[index];

        public static int Encode(string bossId, int line)
        {
            int index = System.Array.IndexOf(bossIds, bossId);
            return index < 0 ? 0 : (index + 1) * stride + Mathf.Clamp(line, 0, lineCount - 1);
        }

        public static string TextOf(int code)
        {
            int index = code / stride - 1;
            int line = code % stride;
            return index < 0 || index >= lines.Length || line >= lines[index].Length ? null : lines[index][line];
        }
    }
}
