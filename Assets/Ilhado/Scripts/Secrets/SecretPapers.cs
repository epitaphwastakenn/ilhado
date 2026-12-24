using System;
using Unity.Scripting.LifecycleManagement;

namespace Ilhado
{
    public enum PaperStyle : byte { Notice, Diary, Letter, Report, Note, Memo, Chart, Minutes, Label, Log, Inventory, Contract, Bulletin, Card }

    public sealed class PaperInfo
    {
        public string id;
        public string title;
        public string text;
        public string model;
        public PaperStyle style;
        public int signature;
    }

    [NoAutoStaticsCleanup]
    public static class SecretPapers
    {
        public const string lastId = "ultimo";
        public const string bulletinId = "cidade_boletim";
        public const string nameMark = "{nome}";
        public const string backMark = "\n\n(No verso, a lápis)\n";
        public const char rightMark = '>';

        public static readonly PaperInfo[] all =
        {
            Paper("ilha_solto", PaperStyle.Notice, "folha", 1, "Aviso ao turno da noite", "AVISO\n\nPessoal da noite, já sei da chuva no poço. Três de vocês vieram me falar e o Tião ligou duas vezes lá pra casa. Barulho no poço é ocorrência de equipamento e vai no formulário F-12, que fica na gaveta do almoxarifado. Preenche, assina e deixa na minha mesa. Não precisa me acordar e não precisa ficar comentando no refeitório.\n\nQuem pegou a garrafa térmica azul da sala de controle devolve.\n\nValdir, encarregado"),
            Paper("ilha_azul", PaperStyle.Diary, "caderno", 1, "Diário de sonda, poço 2", "14/08, turno B\n\n06:40 Retomada a perfuração a 398 m. Fluido normal.\n09:15 412 m. Perda total de torque, broca girando em falso. Sem retorno de lama. Parado.\n10:30 Descida da câmera pela coluna. Imagem boa até o fim do revestimento. Abaixo disso, claridade e nuvem. Repetimos a descida, mesma coisa. Gravação entregue ao Sr. Moacir.\n11:00 Aguardando orientação. Bomba 3 vazando na gaxeta de novo, pedir peça.\n\nOp. Renato"),
            Paper("ilha_amarelo", PaperStyle.Letter, "carta", 1, "Carta não enviada", "Mãe,\n\nTá tudo bem por aqui, só o serviço que parou um pouco. Eu ia te mandar dinheiro esse mês mas o barco do pagamento não veio. A gente tentou ir até o continente com a lancha da firma, já foram três vezes. O Juca é de pesca, conferiu a bússola e foi reto o tempo todo. Toda vez a gente chega na mesma praia de onde saiu. Fala pra Cida que eu não esqueci o aniversário do Davi. Toma o remédio da pressão.\n\nBeijo, Toninho"),
            Paper("ilha_vermelho", PaperStyle.Report, "pasta", 0, "Relatório de ocorrência nº 047", "Setor: Segurança patrimonial\nData: 22/08. Hora: 03:12\n\nIndivíduo identificado como consultor externo acessou o poço 2 sem acompanhamento e desceu pela escada de serviço. Trajava terno e portava guarda-chuva aberto. Não havia chuva. Retornou às 03:40 pelo mesmo acesso, com a roupa seca. Não apresentou crachá. Não consta autorização no livro.\n\nDesde a data, a água de infiltração do poço goteja no sentido do teto. Ocorrência repassada à manutenção.\n\nVigilante: Edson R.\nVisto do supervisor: ______"),
            Paper("tundra_solto", PaperStyle.Note, "bilhete", 1, "Bilhete no painel 3", "Paulão, conferi de novo: gerando 900 MW, a cidade puxa 4. O medidor é novo, troquei ontem. Pergunta pro chefe pra onde vai o resto. Café acabou.\nNeto"),
            Paper("tundra_azul", PaperStyle.Memo, "folha", 0, "Memorando interno 112/OP", "De: Diretoria de Operações\nPara: Chefes de turno\nAssunto: Prioridade de carga\n\nAproximadamente 99% da geração da usina segue para o Contorno. Reforçamos que essa carga tem prioridade sobre qualquer outra, inclusive a da cidade. O Contorno não pode ser desligado nem para manutenção programada, nem por um minuto. Em caso de queda de turbina, cortar primeiro a iluminação pública e depois o aquecimento dos alojamentos.\n\nFavor assinar a ciência e devolver ao RH até sexta."),
            Paper("tundra_amarelo", PaperStyle.Chart, "prancheta", 1, "Prontuário 0318", "Paciente: Gilberto S., operador de turbina.\n\nQuarta, 07:20. Trazido pela vigilância, encontrado na praia leste sem roupa. Consciente, hipotermia leve, sem lesões. Não recorda nada desde segunda à noite. Óbito do mesmo paciente registrado por mim na terça, 16:45 (ver folha anterior). Nona ocorrência deste tipo no posto. Mantido em observação com cobertor térmico e soro. Solicito de novo ao almoxarifado mais cobertores e roupa tamanho G.\n\nEnf. Lúcia"),
            Paper("tundra_vermelho", PaperStyle.Minutes, "pasta", 0, "Ata da reunião extraordinária da diretoria", "Data: 03/09, 14h, sala 2\nPresentes: Sr. Arnaldo, Dra. Helena, Sr. Fausto e o consultor.\n\nO Sr. Fausto perguntou qual o prazo de vigência do contrato. O consultor respondeu que o prazo está no contrato. A Dra. Helena pediu cópia para o jurídico e comentou que ninguém aqui se lembra de ter assinado. Os demais concordaram. O original não foi localizado no arquivo e ficou de ser procurado.\n\nEncerrada às 14h20. Próxima reunião a combinar.\nSecretária: Márcia"),
            Paper("deserto_solto", PaperStyle.Label, "etiqueta", 0, "Etiqueta de amostra L-0731", "Material: água, aprox. 2 ml\nOrigem: ombro esquerdo do paletó do visitante\nColeta: 11/09, 16:05\nObs.: frasco aberto há 6 dias, volume não baixou. Não colocar na estufa.\nResp.: Carla"),
            Paper("deserto_azul", PaperStyle.Log, "prancheta", 1, "Registro de operação, abertura 3", "Data: 19/09\n\n10:02:14 Abertura da passagem.\n10:02:25 Fechamento. Duração: 11 s.\nEntrada de três espécimes não catalogados. Contidos na baia 2.\nApós o fechamento, 14 funcionários presentes na sala não foram localizados. Busca no prédio sem resultado.\n20/09: folha de ponto do dia veio com as 14 assinaturas, entrada em horário normal. RH informa que ninguém viu esses funcionários. Encaminhado à diretoria.\nAr-condicionado da sala de controle parado desde as 10h.\n\nTéc. Rodrigo"),
            Paper("deserto_amarelo", PaperStyle.Inventory, "caderno", 0, "Caderno do almoxarifado", "25/09. Caixa 14 do corredor C, esvaziei ontem às 17h e conferi com o Beto. Hoje cedo estava cheia de novo. Mesmas latas, mesmo arranhão na tampa, aquele em forma de L que eu tinha marcado. Já é a quarta vez.\n\n26/09. Seu Ivo ficou de vigia a noite toda. Disse que ninguém mexeu na caixa, só tinha um homem de terno parado na porta, lá pelas 3. Não entrou.\n\nPedir cadeado novo."),
            Paper("deserto_vermelho", PaperStyle.Contract, "contrato", 0, "Contrato", "Entre Meridiano S.A. e o Contratado.\n\nCláusula 1. Ninguém chega.\nCláusula 2. Ninguém sai.\nCláusula 3. Nada acaba.\n\nVigência: conforme cláusula 3.\nAssinatura: ____________\nData: ____________\n\n(No verso, a lápis)\nAchei na gaveta da Márcia. Acho que esse homem é da concorrência e quer travar a firma até vencer a concessão do poço. Meu cunhado disse que fizeram coisa parecida em Macaé. Devolvi pra gaveta."),
            Paper(bulletinId, PaperStyle.Bulletin, "folha", 0, "Boletim meteorológico diário nº 233", "Estação Centro\nData: 22/08\n\nCéu limpo durante toda a noite, vento calmo.\nÀs 03:12, registrada precipitação leve tipo sereno em área circular de aproximadamente 1 m de diâmetro, junto ao pluviômetro 2. Sem nebulosidade. A área molhada se deslocou cerca de 40 m na direção do cais e cessou às 03:19.\nPluviômetro 2 com tampa quebrada, aguardando reposição.\n\nObs.: Jorge"),
            Paper(lastId, PaperStyle.Card, "folha", 0, "Ficha de cadastro de funcionário nº 2.207", "MERIDIANO S.A.\n\nNome: {nome}\nFunção: auxiliar de serviços gerais\nLotação: a definir\nData de admissão: 23/09\nAlojamento: bloco B, quarto 6\nContato de emergência: não informado\nSituação: assinado\nObs.: retirar crachá e uniforme no almoxarifado.")
        };

        static PaperInfo Paper(string id, PaperStyle style, string model, int signature, string title, string text) => new PaperInfo { id = id, signature = signature, style = style, model = model, title = title, text = text };

        public static int IndexOf(string id) => Array.FindIndex(all, paper => paper.id == id);

        public static PaperInfo Find(string id)
        {
            int index = IndexOf(id);
            return index >= 0 ? all[index] : null;
        }

        public static string TextOf(PaperInfo paper)
        {
            string text = paper.text;
            if (paper.signature > 0) text = text.Insert(text.LastIndexOf('\n') + 1, rightMark.ToString());
            return text.Replace(nameMark, GameSettings.playerName.Replace('\n', ' ').Replace(rightMark, ' '));
        }
    }
}
