using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum Trait : byte
    {
        Skin,
        Body,
        Height,
        BodyHair,
        FaceShape,
        Ears,
        Nose,
        Mouth,
        Lips,
        Eyes,
        EyeColor,
        EyeColorLeft,
        EyeMakeup,
        Brows,
        BrowColor,
        Hair,
        HairColor,
        Streaks,
        StreakColor,
        Beard,
        BeardColor,
        Blush,
        Freckles,
        Scar,
        Mark,
        FacePaint,
        PaintColor,
        TattooArmRight,
        TattooArmLeft,
        TattooChest,
        TattooBack,
        InkColor,
        Underwear,
        UnderwearColor,
        UnderwearPattern,
        PatternColor,
        Top,
        Socks,
        SocksColor,
        Earrings,
        Piercing,
        FaceGear,
        Necklace,
        WristRight,
        WristLeft,
        Ring,
        Metal,
        Pose,
        Voice,
        CosmeticTop,
        CosmeticHair,
        CosmeticHat,
        CosmeticBack,
        CosmeticWaist,
        HatEffect,
        BackEffect,
        WaistEffect,
        CosmeticsOff,
        CosmeticJacket,
        CosmeticPants,
        CosmeticShoes,
        TopColor,
        JacketColor,
        PantsColor,
        ShoesColor,
        CosmeticChest,
        ChestEffect,
        Silhouette
    }

    public sealed class TraitOptions
    {
        public readonly string title;
        public readonly string[] names;
        public readonly Color32[] colors;
        public readonly int[] order;
        public readonly bool canMatch;

        public int count => names.Length;
        public bool isColor => colors != null;

        public TraitOptions(string title, string[] names, int[] order = null)
        {
            this.title = title;
            this.names = names;
            this.order = order;
        }

        public TraitOptions(string title, string[] names, Color32[] colors, string match = null, int[] order = null)
        {
            this.title = title;
            this.colors = colors;
            this.order = order;
            canMatch = match != null;
            if (match == null)
            {
                this.names = names;
                return;
            }
            this.names = new string[names.Length + 1];
            this.names[0] = match;
            for (int i = 0; i < names.Length; i++) this.names[i + 1] = names[i];
        }

        public int OptionAt(int position) => order != null ? order[position] : position;

        public Color ColorAt(int option, Color matched)
        {
            if (colors == null) return matched;
            if (!canMatch) return colors[Mathf.Clamp(option, 0, colors.Length - 1)];
            return option <= 0 ? matched : colors[Mathf.Clamp(option - 1, 0, colors.Length - 1)];
        }
    }

    [NoAutoStaticsCleanup]
    public static class CharacterTraits
    {
        public const int count = (int)Trait.Silhouette + 1;
        public const int naturalSkins = 15;
        public const int plainHairs = 32;
        public const int naturalHairColors = 14;
        public const int naturalEyeColors = 8;

        static readonly string[] skinNames =
        {
            "Muito clara", "Clara", "Morena clara", "Morena", "Parda", "Negra", "Negra escura", "Alienígena",
            "Porcelana", "Rosada", "Dourada", "Oliva", "Bronzeada", "Canela", "Café", "Ébano",
            "Zumbi", "Fantasma", "Azul", "Gelo", "Lilás", "Demônio", "Chiclete", "Robô", "Ouro", "Lagarto"
        };

        static readonly Color32[] skinColors =
        {
            new Color32(255, 224, 196, 255),
            new Color32(244, 200, 160, 255),
            new Color32(226, 172, 128, 255),
            new Color32(198, 140, 96, 255),
            new Color32(160, 104, 68, 255),
            new Color32(120, 76, 50, 255),
            new Color32(88, 56, 38, 255),
            new Color32(132, 196, 120, 255),
            new Color32(255, 238, 226, 255),
            new Color32(250, 208, 188, 255),
            new Color32(238, 188, 130, 255),
            new Color32(204, 164, 112, 255),
            new Color32(182, 120, 76, 255),
            new Color32(142, 88, 54, 255),
            new Color32(104, 66, 46, 255),
            new Color32(62, 42, 36, 255),
            new Color32(152, 172, 128, 255),
            new Color32(222, 230, 242, 255),
            new Color32(92, 146, 216, 255),
            new Color32(160, 212, 236, 255),
            new Color32(180, 146, 220, 255),
            new Color32(204, 66, 60, 255),
            new Color32(248, 150, 188, 255),
            new Color32(146, 156, 170, 255),
            new Color32(232, 186, 70, 255),
            new Color32(74, 132, 88, 255)
        };

        static readonly string[] hairColorNames =
        {
            "Preto", "Castanho", "Ruivo escuro", "Loiro", "Ruivo", "Grisalho", "Azul", "Rosa",
            "Preto azulado", "Castanho escuro", "Castanho claro", "Mel", "Loiro escuro", "Platinado", "Acaju", "Branco", "Chumbo",
            "Vinho", "Vermelho", "Laranja", "Amarelo", "Limão", "Verde", "Verde-água", "Ciano", "Marinho", "Roxo", "Lilás", "Magenta", "Salmão"
        };

        static readonly Color32[] hairColorValues =
        {
            new Color32(30, 26, 24, 255),
            new Color32(92, 60, 36, 255),
            new Color32(150, 100, 56, 255),
            new Color32(236, 204, 120, 255),
            new Color32(190, 76, 40, 255),
            new Color32(200, 200, 204, 255),
            new Color32(60, 110, 220, 255),
            new Color32(230, 90, 170, 255),
            new Color32(28, 34, 52, 255),
            new Color32(58, 38, 28, 255),
            new Color32(126, 86, 54, 255),
            new Color32(184, 132, 70, 255),
            new Color32(204, 168, 98, 255),
            new Color32(246, 234, 204, 255),
            new Color32(118, 44, 32, 255),
            new Color32(244, 244, 246, 255),
            new Color32(104, 106, 114, 255),
            new Color32(96, 22, 44, 255),
            new Color32(214, 40, 44, 255),
            new Color32(242, 128, 36, 255),
            new Color32(252, 216, 50, 255),
            new Color32(168, 222, 60, 255),
            new Color32(56, 158, 78, 255),
            new Color32(64, 204, 172, 255),
            new Color32(70, 202, 240, 255),
            new Color32(34, 52, 120, 255),
            new Color32(116, 58, 184, 255),
            new Color32(184, 150, 236, 255),
            new Color32(214, 44, 196, 255),
            new Color32(255, 150, 130, 255)
        };

        static readonly string[] eyeColorNames = { "Castanho", "Azul", "Verde", "Preto", "Mel", "Âmbar", "Avelã", "Cinza", "Azul-claro", "Verde-água", "Violeta", "Vermelho", "Amarelo", "Rosa", "Laranja", "Gelo" };

        static readonly Color32[] eyeColorValues =
        {
            new Color32(60, 40, 28, 255),
            new Color32(60, 120, 200, 255),
            new Color32(70, 150, 80, 255),
            new Color32(30, 30, 34, 255),
            new Color32(176, 112, 40, 255),
            new Color32(222, 146, 40, 255),
            new Color32(122, 112, 58, 255),
            new Color32(128, 142, 156, 255),
            new Color32(124, 196, 244, 255),
            new Color32(60, 190, 166, 255),
            new Color32(138, 84, 210, 255),
            new Color32(206, 38, 40, 255),
            new Color32(244, 210, 48, 255),
            new Color32(240, 112, 176, 255),
            new Color32(240, 118, 36, 255),
            new Color32(214, 232, 244, 255)
        };

        static readonly string[] fabricNames =
        {
            "Azul", "Branco", "Preto", "Cinza", "Vermelho", "Vinho", "Laranja", "Amarelo", "Limão", "Verde", "Verde-escuro", "Turquesa",
            "Azul-claro", "Marinho", "Roxo", "Lilás", "Rosa", "Magenta", "Marrom", "Bege", "Oliva", "Dourado"
        };

        static readonly Color32[] fabricColors =
        {
            new Color32(70, 112, 214, 255),
            new Color32(238, 240, 246, 255),
            new Color32(38, 38, 46, 255),
            new Color32(138, 144, 156, 255),
            new Color32(212, 48, 50, 255),
            new Color32(116, 28, 52, 255),
            new Color32(240, 128, 44, 255),
            new Color32(250, 208, 58, 255),
            new Color32(164, 214, 70, 255),
            new Color32(64, 160, 84, 255),
            new Color32(36, 92, 62, 255),
            new Color32(52, 190, 184, 255),
            new Color32(126, 192, 244, 255),
            new Color32(38, 52, 106, 255),
            new Color32(112, 62, 172, 255),
            new Color32(186, 156, 230, 255),
            new Color32(246, 146, 184, 255),
            new Color32(222, 56, 148, 255),
            new Color32(120, 78, 50, 255),
            new Color32(226, 200, 156, 255),
            new Color32(112, 118, 64, 255),
            new Color32(218, 170, 62, 255)
        };

        internal static TraitOptions ClothColors() => new TraitOptions("Cor", fabricNames, fabricColors, "Original");

        static readonly Color32[] patternColors = Moved(fabricColors, 1);
        static readonly string[] patternNames = Moved(fabricNames, 1);
        static readonly Color32[] paintColors = Moved(fabricColors, 2);
        static readonly string[] paintNames = Moved(fabricNames, 2);

        static readonly string[] inkNames = { "Preta", "Azul", "Verde", "Vermelha", "Roxa", "Dourada", "Branca", "Rosa" };

        static readonly Color32[] inkColors =
        {
            new Color32(28, 34, 44, 255),
            new Color32(34, 70, 140, 255),
            new Color32(28, 98, 72, 255),
            new Color32(170, 34, 38, 255),
            new Color32(92, 44, 140, 255),
            new Color32(214, 158, 48, 255),
            new Color32(240, 240, 240, 255),
            new Color32(222, 74, 140, 255)
        };

        static readonly string[] lipNames = { "Natural", "Rosado", "Vermelho", "Vinho", "Coral", "Roxo", "Preto", "Nude", "Azul" };

        static readonly Color32[] lipColors =
        {
            new Color32(0, 0, 0, 0),
            new Color32(222, 104, 124, 255),
            new Color32(204, 30, 44, 255),
            new Color32(112, 20, 48, 255),
            new Color32(238, 104, 82, 255),
            new Color32(128, 52, 150, 255),
            new Color32(34, 28, 36, 255),
            new Color32(188, 124, 98, 255),
            new Color32(52, 110, 200, 255)
        };

        static readonly string[] metalNames = { "Ouro", "Prata", "Ouro rosé", "Cobre", "Preto", "Jade" };

        static readonly Color32[] metalColors =
        {
            new Color32(248, 196, 62, 255),
            new Color32(204, 212, 222, 255),
            new Color32(236, 158, 138, 255),
            new Color32(196, 110, 58, 255),
            new Color32(48, 50, 58, 255),
            new Color32(72, 176, 124, 255)
        };

        static readonly TraitOptions[] all = Create();

        static TraitOptions[] Create()
        {
            var list = new TraitOptions[count];
            list[(int)Trait.Skin] = new TraitOptions("Tom de pele", skinNames, skinColors, null, new[] { 8, 0, 9, 1, 10, 2, 11, 3, 12, 4, 13, 5, 14, 6, 15, 7, 25, 16, 17, 19, 18, 20, 22, 21, 23, 24 });
            list[(int)Trait.Body] = new TraitOptions("Tipo de corpo", new[] { "Normal", "Magro", "Atlético", "Forte", "Gordinho", "Parrudo", "Curvilíneo" }, new[] { 1, 0, 2, 3, 6, 4, 5 });
            list[(int)Trait.Height] = new TraitOptions("Altura", new[] { "Média", "Muito baixa", "Baixa", "Alta", "Muito alta" }, new[] { 1, 2, 0, 3, 4 });
            list[(int)Trait.BodyHair] = new TraitOptions("Pelos do corpo", new[] { "Nenhum", "Poucos", "Peito", "Peito e barriga", "Peludo", "Urso" });
            list[(int)Trait.FaceShape] = new TraitOptions("Formato do rosto", new[] { "Padrão", "Redondo", "Quadrado", "Fino", "Coração", "Comprido", "Queixudo", "Bochechudo", "Pera", "Ossudo" });
            list[(int)Trait.Ears] = new TraitOptions("Orelhas", new[] { "Normais", "Pequenas", "Grandes", "De abano", "Pontudas", "Élficas", "Caídas", "Rasgada" });
            list[(int)Trait.Nose] = new TraitOptions("Nariz", new[] { "Botão", "Batata", "Comprido", "Arrebitado", "Adunco", "Largo", "Fino", "Boxeador", "Bolota", "Pontudo", "Achatado", "Sem nariz" });
            list[(int)Trait.Mouth] = new TraitOptions("Boca", new[] { "Neutra", "Sorrisão", "Brava", "Sorriso", "De canto", "Triste", "Espantada", "Dentuça", "Banguela", "Linguaruda", "Biquinho", "Carnuda", "Vampiro", "Dentes cerrados", "Dentes de ouro", "Matinho", "Delicada" });
            list[(int)Trait.Lips] = new TraitOptions("Batom", lipNames, lipColors);
            list[(int)Trait.Eyes] = new TraitOptions("Formato dos olhos", new[] { "Clássicos", "Redondos", "Amendoados", "Puxados", "Sonolentos", "Determinados", "Tristonhos", "Cílios longos", "Cansados", "Miúdos", "Felinos", "Brilhantes", "Esbugalhados", "Risonhos", "Assustados", "Vazios", "Estrelados", "Apaixonados", "Nocauteado", "Delicados" });
            list[(int)Trait.EyeColor] = new TraitOptions("Cor dos olhos", eyeColorNames, eyeColorValues);
            list[(int)Trait.EyeColorLeft] = new TraitOptions("Olho esquerdo", eyeColorNames, eyeColorValues, "Igual ao direito");
            list[(int)Trait.EyeMakeup] = new TraitOptions("Maquiagem dos olhos", new[] { "Nenhuma", "Delineado", "Gatinho", "Sombra rosa", "Sombra azul", "Sombra roxa", "Esfumado", "Borrada" });
            list[(int)Trait.Brows] = new TraitOptions("Sobrancelhas", new[] { "Padrão", "Arqueadas", "Bravas", "Grossas", "Finas", "Monocelha", "Tristes", "Falhada", "Retas", "Cheias", "Desconfiada", "Pontinhos", "Raio", "Nenhuma", "Suaves" });
            list[(int)Trait.BrowColor] = new TraitOptions("Cor da sobrancelha", hairColorNames, hairColorValues, "Igual ao cabelo");
            list[(int)Trait.Hair] = new TraitOptions("Cabelo", new[]
            {
                "Careca", "Curto", "Moicano", "Longo", "Rabo de cavalo", "Black power", "Raspado", "Topete", "Tigela", "Chanel", "Bagunçado", "Espetado",
                "Coque alto", "Dois coques", "Maria-chiquinha", "Trança", "Duas tranças", "Dreads", "Nagô", "Cacheado", "Cacheado longo", "Ondulado de lado",
                "Undercut", "Social", "Para trás", "Mullet", "Moicano punk", "Franja no olho", "Repicado", "Calvo", "Samurai", "Palmeirinha",
                "Espetado de herói", "Maria-chiquinha longa", "Cachos em espiral", "Franja lateral", "Coque com hashis", "Rabo alto de guerreiro", "Moicano de fogo", "Nuvem fofa", "Diabrete meio a meio", "Longo com fitas"
            });
            list[(int)Trait.HairColor] = new TraitOptions("Cor do cabelo", hairColorNames, hairColorValues);
            list[(int)Trait.Streaks] = new TraitOptions("Mechas", new[] { "Sem mechas", "Pontas", "Degradê", "Mechas finas", "Mecha frontal", "Metade", "Raízes", "Faixas", "Costeletas", "Arco-íris" });
            list[(int)Trait.StreakColor] = new TraitOptions("Cor das mechas", hairColorNames, hairColorValues);
            list[(int)Trait.Beard] = new TraitOptions("Barba", new[]
            {
                "Sem barba", "Bigode", "Barba cheia", "Por fazer", "Cavanhaque", "Cavanhaque longo", "Bigodão", "Bigode enrolado", "Ferradura", "Suíças",
                "Contorno", "Mosca", "Lenhador", "Barbão", "Trançada", "Bifurcada", "Náufrago", "Mosqueteiro"
            });
            list[(int)Trait.BeardColor] = new TraitOptions("Cor da barba", hairColorNames, hairColorValues, "Igual ao cabelo");
            list[(int)Trait.Blush] = new TraitOptions("Bochechas", new[] { "Naturais", "Rosadas", "Bem coradas", "Queimadas de sol", "Blush redondo", "Contorno" });
            list[(int)Trait.Freckles] = new TraitOptions("Sardas", new[] { "Nenhuma", "Leves", "Muitas", "No nariz", "Rosto todo" });
            list[(int)Trait.Scar] = new TraitOptions("Cicatrizes", new[] { "Nenhuma", "Sobrancelha", "Bochecha", "Sobre o olho", "Cruz", "Pontos", "Garras", "Nariz", "Sorriso cortado" });
            list[(int)Trait.Mark] = new TraitOptions("Marcas", new[] { "Nenhuma", "Pinta", "Rugas", "Olheiras", "Vitiligo", "Sujeira", "Mancha", "Lágrima", "Remendos" });
            list[(int)Trait.FacePaint] = new TraitOptions("Pintura facial", new[]
            {
                "Nenhuma", "Listras de guerra", "Faixa nos olhos", "Meio rosto", "Caveira", "Palhaço", "Tigre", "Gatinho", "Camuflagem", "Raio",
                "Estrela", "Riscos", "Corações", "Mímico", "Kabuki", "Guaxinim", "Torcedor", "Tribal"
            });
            list[(int)Trait.PaintColor] = new TraitOptions("Cor da pintura", paintNames, paintColors);
            string[] arms = { "Nenhuma", "Tribal", "Fechada", "Faixas", "Âncora", "Coração", "Caveira", "Serpente", "Rosas", "Chamas", "Estrelas", "Geométrica", "Circuito", "Ondas", "Teia", "Runas" };
            list[(int)Trait.TattooArmRight] = new TraitOptions("Braço direito", arms);
            list[(int)Trait.TattooArmLeft] = new TraitOptions("Braço esquerdo", arms);
            list[(int)Trait.TattooChest] = new TraitOptions("Peito", new[] { "Nenhuma", "Asas", "Caveira", "Coração", "Tribal", "Sol", "Andorinhas", "Rosa dos ventos", "Estrelas", "Frase", "Garras", "Dragão" });
            list[(int)Trait.TattooBack] = new TraitOptions("Costas", new[] { "Nenhuma", "Asas", "Caveira", "Coluna", "Tribal", "Mandala", "Ilha", "Dragão", "Cruz", "Onda gigante", "Árvore", "Lobo" });
            list[(int)Trait.InkColor] = new TraitOptions("Cor da tinta", inkNames, inkColors);
            list[(int)Trait.Underwear] = new TraitOptions("Roupa de baixo", new[] { "Boxer", "Sunga", "Samba-canção", "Shortinho", "Ceroula", "Fralda", "Cavada" });
            list[(int)Trait.UnderwearColor] = new TraitOptions("Cor da peça", fabricNames, fabricColors);
            list[(int)Trait.UnderwearPattern] = new TraitOptions("Estampa", new[] { "Lisa", "Listras", "Listras em pé", "Bolinhas", "Corações", "Xadrez", "Estrelas", "Camuflada", "Bananas", "Caveirinhas", "Tie-dye", "Oncinha" });
            list[(int)Trait.PatternColor] = new TraitOptions("Cor do detalhe", patternNames, patternColors);
            list[(int)Trait.Top] = new TraitOptions("Parte de cima", new[] { "Nenhuma", "Top esportivo", "Regata", "Biquíni", "Faixas", "Suspensório", "Espartilho" });
            list[(int)Trait.Socks] = new TraitOptions("Meias", new[] { "Descalço", "Soquete", "Meia média", "Três-quartos", "Listrada longa", "Só uma", "Trocadas", "Furada" });
            list[(int)Trait.SocksColor] = new TraitOptions("Cor da meia", patternNames, patternColors);
            list[(int)Trait.Earrings] = new TraitOptions("Brincos", new[] { "Nenhum", "Pontinho", "Argolas", "Argolas grandes", "Argola só", "Cruz", "Pena", "Alargador", "Presa", "Pérola" });
            list[(int)Trait.Piercing] = new TraitOptions("Piercing", new[] { "Nenhum", "Argola no nariz", "Septo", "Sobrancelha", "Lábio", "Duplo no lábio", "Ponte", "Corrente" });
            list[(int)Trait.FaceGear] = new TraitOptions("No rosto", new[] { "Nada", "Tapa-olho", "Curativo", "Óculos de leitura", "Monóculo", "Nariz de palhaço", "Lápis na orelha", "Flor na orelha" });
            list[(int)Trait.Necklace] = new TraitOptions("Colar", new[] { "Nenhum", "Corrente", "Cordão grosso", "Plaquinhas", "Dente de tubarão", "Miçangas", "Gargantilha", "Cruz", "Coração", "Concha", "Apito" });
            string[] wrists = { "Nada", "Munhequeira", "Pulseira de couro", "Relógio", "Corrente", "Miçangas", "Fitinhas", "Espinhos", "Bracelete", "Bandagem" };
            list[(int)Trait.WristRight] = new TraitOptions("Pulso direito", wrists);
            list[(int)Trait.WristLeft] = new TraitOptions("Pulso esquerdo", wrists);
            list[(int)Trait.Ring] = new TraitOptions("Anel", new[] { "Nenhum", "Aliança", "Pedra vermelha", "Pedra verde", "Caveira", "Sinete" });
            list[(int)Trait.Metal] = new TraitOptions("Metal", metalNames, metalColors);
            list[(int)Trait.Pose] = new TraitOptions("Jeito", new[] { "Natural", "Confiante", "Durão", "Tímido", "Elétrico", "Sentinela", "Zumbi", "Dançante", "Pensativo", "Folgado", "Cansado", "Pistoleiro", "Leve" });
            list[(int)Trait.Voice] = new TraitOptions("Voz", new[] { "Normal", "Gigante", "Muito grave", "Grave", "Aguda", "Muito aguda", "Esquilo" }, new[] { 1, 2, 3, 0, 4, 5, 6 });
            list[(int)Trait.Silhouette] = CharacterSilhouette.Options();
            Cosmetics.AddOptions(list);
            return list;
        }

        static T[] Moved<T>(T[] source, int first)
        {
            var result = new T[source.Length];
            result[0] = source[first];
            int next = 1;
            for (int i = 0; i < source.Length; i++)
            {
                if (i != first) result[next++] = source[i];
            }
            return result;
        }

        public static TraitOptions Of(Trait trait) => all[(int)trait];

        public static int CountOf(Trait trait) => all[(int)trait].count;

        public static float VoicePitch(int voice)
        {
            switch (voice)
            {
                case 1: return 0.62f;
                case 2: return 0.76f;
                case 3: return 0.88f;
                case 4: return 1.14f;
                case 5: return 1.3f;
                case 6: return 1.6f;
                default: return 1f;
            }
        }

        public static float HeightScale(int height)
        {
            switch (height)
            {
                case 1: return 0.955f;
                case 2: return 0.978f;
                case 3: return 1.02f;
                case 4: return 1.038f;
                default: return 1f;
            }
        }
    }
}
