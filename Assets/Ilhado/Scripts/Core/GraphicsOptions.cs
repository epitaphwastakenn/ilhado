using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum GraphicsPreset
    {
        Low,
        Medium,
        High,
        Ultra,
        Custom
    }

    [NoAutoStaticsCleanup]
    public static class GraphicsOptions
    {
        const string prefix = "gfx.";
        const string presetKey = prefix + "preset";
        const string syncKey = prefix + "vsync";
        const string limitKey = prefix + "limite";

        public static readonly string[] sections = { "Geral", "Mundo", "Luz", "Imagem", "Tela" };

        static readonly string[] presetNames = { "Baixo", "Médio", "Alto", "Ultra", "Personalizado" };
        static readonly string[] onOff = { "Desligado", "Ligado" };
        static readonly int[] frameLimits = { 30, 60, 75, 90, 120, 144, 165, 240, 0 };
        static readonly string[] frameLimitNames = { "30", "60", "75", "90", "120", "144", "165", "240", "Sem limite" };
        static readonly string[] pixelNames = { "Suave", "Médio", "Forte", "Desligado" };
        static readonly string[] windowNames = { "Janela", "Tela cheia" };
        static readonly int[] lampBudgets = { 2, 4, 6, 8 };
        static readonly float[] effectScales = { 0.5f, 0.75f, 1f };
        static readonly float[] grassShares = { 0.35f, 0.7f, 1f, 1f };
        static readonly float[] viewBiases = { 1.2f, 1.6f, 2f, 3f };
        static readonly float[] seaLifeShares = { 0.62f, 0.82f, 1f, 1f };

        public static readonly GraphicsOption preset = new GraphicsOption("preset", "Geral", "Qualidade", "Ajusta tudo de uma vez. Mexer em qualquer opção abaixo vira Personalizado.", () => presetNames, () => (int)current, SelectPreset);

        public static readonly GraphicsOption view = Leveled("distancia", "Mundo", "Distância de visão", "Até onde árvores, pedras e casas aparecem com detalhe.", 0, 1, 2, 3, "Curta", "Média", "Longa", "Máxima");
        public static readonly GraphicsOption grass = Leveled("grama", "Mundo", "Grama e pedrinhas", "Quantidade de grama rasteira, flores e pedrinhas no chão. Arbustos nunca somem.", 0, 1, 2, 3, "Pouca", "Média", "Cheia", "Farta");
        public static readonly GraphicsOption plants = Leveled("plantas", "Mundo", "Vento nas plantas", "Grama, arbustos e copas das árvores balançam com o vento.", 0, 1, 2, 2, "Nenhum", "Só na grama", "Em tudo");
        public static readonly GraphicsOption water = Leveled("agua", "Mundo", "Água", "Reflexos, luz no fundo e quanta vida aparece debaixo d'água.", 0, 1, 2, 3, "Simples", "Média", "Alta", "Ultra");

        public static readonly GraphicsOption shadows = Leveled("sombras", "Luz", "Sombras do sol", "Nitidez e alcance das sombras. De Altas em diante o contorno fica suave.", 0, 1, 2, 3, "Baixas", "Médias", "Altas", "Ultra");
        public static readonly GraphicsOption lamps = Leveled("luzes", "Luz", "Luzes com sombra", "Quantas fogueiras, tochas e lanternas fazem sombra ao mesmo tempo.", 0, 1, 2, 3, "2 luzes", "4 luzes", "6 luzes", "8 luzes");
        public static readonly GraphicsOption occlusion = Leveled("contato", "Luz", "Sombra de contato", "Escurece cantos, frestas e o pé das coisas, para nada parecer solto no chão.", 0, 1, 2, 3, "Desligada", "Leve", "Alta", "Ultra");
        public static readonly GraphicsOption sky = Leveled("ceu", "Luz", "Céu e atmosfera", "Nuvens, estrelas e cores do entardecer. De Alto em diante, raios de sol entre as árvores.", 0, 1, 2, 3, "Simples", "Médio", "Alto", "Ultra");

        public static readonly GraphicsOption smoothing = Leveled("suavizacao", "Imagem", "Suavização", "Tira o serrilhado e o tremido das bordas. Máxima desenha o mundo maior que a tela e pesa mais.", 0, 0, 1, 2, "Desligada", "Leve", "Máxima");
        public static readonly GraphicsOption glow = Leveled("brilho", "Imagem", "Brilho das luzes", "Fogo, tiros e o sol espalham luz em volta.", 0, 1, 1, 1, "Desligado", "Ligado");
        public static readonly GraphicsOption effects = Leveled("efeitos", "Imagem", "Efeitos e partículas", "Quantidade de fumaça, faíscas, chuva, neve e poeira.", 0, 1, 2, 2, "Reduzidos", "Médios", "Completos");
        public static readonly GraphicsOption pixels = new GraphicsOption("pixels", "Imagem", "Filtro de pixels", "Tamanho dos pixels. Desligado usa a resolução inteira e é o que mais pesa.", PixelChoices, ReadPixels, WritePixels);

        public static readonly GraphicsOption window = new GraphicsOption("janela", "Tela", "Modo de tela", "Jogar em janela ou ocupando a tela toda.", () => windowNames, () => fullscreen ? 1 : 0, value => fullscreen = value == 1);
        public static readonly GraphicsOption resolution = new GraphicsOption("resolucao", "Tela", "Resolução", "Tamanho da janela, ou da imagem em tela cheia.", ScreenSizes.Choices, ScreenSizes.Read, ScreenSizes.Write);
        public static readonly GraphicsOption sync = new GraphicsOption("vsync", "Tela", "Sincronização vertical", "Evita a imagem cortada, seguindo o ritmo do monitor.", () => onOff, () => ReadInt(syncKey, 1), value => WriteScreen(syncKey, value));
        public static readonly GraphicsOption frameLimit = new GraphicsOption("limite", "Tela", "Limite de quadros", "Segura o FPS para o computador esquentar menos. Só vale sem sincronização vertical.", () => frameLimitNames, () => ReadInt(limitKey, frameLimits.Length - 1), value => WriteScreen(limitKey, value), null, () => sync.value == 0);

        public static readonly GraphicsOption[] all =
        {
            preset,
            view,
            grass,
            plants,
            water,
            shadows,
            lamps,
            occlusion,
            sky,
            smoothing,
            glow,
            effects,
            pixels,
            window,
            resolution,
            sync,
            frameLimit
        };

        static Dictionary<string, int> session;
        static int[] values;
        static GraphicsPreset loadedPreset;
        static bool loaded;

        public static event Action changed;

        public static bool fresh { get; private set; }

        public static int Look(GraphicsOption option) => fresh ? option.value : 0;

        public static GraphicsPreset current
        {
            get
            {
                Load();
                return loadedPreset;
            }
        }

        public static int lampBudget => lampBudgets[lamps.value];
        public static float effectScale => effectScales[effects.value];
        public static float grassShare => grassShares[grass.value];
        public static float viewBias => viewBiases[view.value];
        public static float seaLifeShare => seaLifeShares[water.value];
        public static int frameTarget => sync.value == 1 || frameLimits[frameLimit.value] == 0 ? -1 : frameLimits[frameLimit.value];

        public static bool fullscreen
        {
            get => ScreenSizes.fullscreen;
            set => ScreenSizes.fullscreen = value;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            changed = null;
            values = null;
            loaded = false;
            session = null;
            string[] args = Environment.GetCommandLineArgs();
            fresh = Array.IndexOf(args, "-graficosAntigo") < 0;
            if (Array.IndexOf(args, "-autopilot") < 0) return;
            session = new Dictionary<string, int>();
            int index = Array.IndexOf(args, "-graficos");
            if (index >= 0 && index + 1 < args.Length && int.TryParse(args[index + 1], out int asked)) session[presetKey] = Mathf.Clamp(asked, 0, 3);
        }

        static GraphicsOption Leveled(
            string key,
            string section,
            string label,
            string help,
            int low,
            int medium,
            int high,
            int ultra,
            params string[] names
        )
        {
            int slot = -1;
            int Slot() => slot >= 0 ? slot : slot = System.Array.FindIndex(all, option => option.key == key);
            return new GraphicsOption(key, section, label, help, () => names, () => ReadLevel(Slot()), value => WriteLevel(Slot(), value), new[] { low, medium, high, ultra });
        }

        public static void Select(GraphicsPreset chosen)
        {
            Load();
            if (chosen != GraphicsPreset.Custom) Fill(chosen);
            loadedPreset = chosen;
            Store();
            changed?.Invoke();
        }

        public static void ResetDefaults()
        {
            WriteInt(syncKey, 1);
            WriteInt(limitKey, frameLimits.Length - 1);
            Select(GraphicsPreset.High);
        }

        static void SelectPreset(int index)
        {
            int last = (int)GraphicsPreset.Custom;
            if (index == last && current != GraphicsPreset.Custom) index = current == GraphicsPreset.Low ? (int)GraphicsPreset.Ultra : (int)GraphicsPreset.Low;
            Select((GraphicsPreset)index);
        }

        static void Load()
        {
            if (loaded) return;
            loaded = true;
            values = new int[all.Length];
            loadedPreset = (GraphicsPreset)Mathf.Clamp(ReadInt(presetKey, (int)GraphicsPreset.High), 0, (int)GraphicsPreset.Custom);
            Fill(loadedPreset == GraphicsPreset.Custom ? GraphicsPreset.High : loadedPreset);
            if (loadedPreset != GraphicsPreset.Custom) return;
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i].followsPreset) values[i] = ReadInt(prefix + all[i].key, values[i]);
            }
        }

        static void Fill(GraphicsPreset source)
        {
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i].followsPreset) values[i] = all[i].levels[(int)source];
            }
        }

        static void Store()
        {
            WriteInt(presetKey, (int)loadedPreset);
            if (loadedPreset != GraphicsPreset.Custom) return;
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i].followsPreset) WriteInt(prefix + all[i].key, values[i]);
            }
        }

        static int ReadLevel(int slot)
        {
            Load();
            return values[slot];
        }

        static void WriteLevel(int slot, int value)
        {
            Load();
            if (values[slot] == value) return;
            values[slot] = value;
            loadedPreset = Matching();
            Store();
            changed?.Invoke();
        }

        static GraphicsPreset Matching()
        {
            for (int candidate = 0; candidate < (int)GraphicsPreset.Custom; candidate++)
            {
                bool equal = true;
                for (int i = 0; i < all.Length && equal; i++) equal = !all[i].followsPreset || all[i].levels[candidate] == values[i];
                if (equal) return (GraphicsPreset)candidate;
            }
            return GraphicsPreset.Custom;
        }

        static void WriteScreen(string key, int value)
        {
            WriteInt(key, value);
            changed?.Invoke();
        }

        static string[] PixelChoices() => Game.pixels != null && Game.pixels.presetLabels != null && Game.pixels.presetLabels.Length > 0 ? Game.pixels.presetLabels : pixelNames;

        static int ReadPixels() => Game.pixels != null ? Game.pixels.presetIndex : Mathf.Max(0, GameSettings.pixelPreset);

        static void WritePixels(int value)
        {
            if (Game.pixels != null) Game.pixels.SetPreset(value);
            else GameSettings.pixelPreset = value;
            changed?.Invoke();
        }

        static int ReadInt(string key, int fallback)
        {
            if (session == null) return PlayerPrefs.GetInt(key, fallback);
            return session.TryGetValue(key, out int value) ? value : fallback;
        }

        static void WriteInt(string key, int value)
        {
            if (session != null) session[key] = value;
            else PlayerPrefs.SetInt(key, value);
        }
    }
}
