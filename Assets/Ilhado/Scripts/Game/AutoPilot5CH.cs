using System;
using System.Collections.Generic;
using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot5CH
    {
        sealed class Sheet
        {
            public string name;
            public int width;
            public int height;
            public int columns;
            public readonly List<CharacterPortraits.Request> cells = new List<CharacterPortraits.Request>();
        }

        static readonly List<Sheet> sheets = new List<Sheet>();
        static readonly List<CharacterModel> dolls = new List<CharacterModel>();
        static readonly List<float> busyFrames = new List<float>();
        static readonly List<float> freeFrames = new List<float>();
        static CharacterPortraits studio;
        static int sheetIndex;
        static int scene = -1;
        static int sceneFrames;
        static float sceneTime;
        static float netSent;
        static int passed;
        static int failed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            sheets.Clear();
            dolls.Clear();
            busyFrames.Clear();
            freeFrames.Clear();
            studio = null;
            sheetIndex = 0;
            scene = -1;
            sceneFrames = 0;
            sceneTime = 0f;
            netSent = 0f;
            passed = 0;
            failed = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("lookTest", RunNumbers);
            AutoPilot.RegisterMode("lookSheets", RunSheets);
            AutoPilot.RegisterMode("lookLine", RunLine);
            AutoPilot.RegisterMode("lookPlay", RunPlay);
            AutoPilot.RegisterMode("lookNet", RunNet);
            AutoPilot76CABECA.Register();
            AutoPilot85TESOURO.Register();
            AutoPilot87COFRE.Register();
            AutoPilot86PESCA.Register();
            AutoPilot88FAMILIA.Register();
            AutoPilot88SINAL.Register();
            AutoPilot89NAVE.Register();
            AutoPilot89BARCO.Register();
            AutoPilot89MARE.Register();
            AutoPilot89MAR.Register();
            string[] args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-lookNet") < 0 || System.Array.IndexOf(args, "client") < 0) return;
            var watcher = new GameObject("[Cliente do visual]");
            UnityEngine.Object.DontDestroyOnLoad(watcher);
            watcher.AddComponent<NetClient>();
        }

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK " : "FALHA ") + text);
        }

        static void Total(AutoPilot pilot) => pilot.Note($"personagem: {passed} OK, {failed} FALHA");

        static void RunNumbers(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t > 2f && pilot.Once("lookOptions")) CheckOptions(pilot);
            if (t > 3f && pilot.Once("lookFormat")) CheckFormat(pilot);
            if (t > 4f && pilot.Once("lookFuzz")) CheckFuzz(pilot);
            if (t > 5f && pilot.Once("lookPieces")) CheckPieces(pilot);
            if (t > 6f && pilot.Once("lookTimes")) CheckTimes(pilot);
            if (t > 9f && pilot.Once("lookLive")) CheckLive(pilot, player);
            if (t < 11f || !pilot.Once("lookDone")) return;
            Total(pilot);
            pilot.Leave();
        }

        static void CheckOptions(AutoPilot pilot)
        {
            void Least(Trait trait, int wanted)
            {
                int count = CharacterTraits.CountOf(trait);
                Check(pilot, count >= wanted, $"{CharacterTraits.Of(trait).title}: {count} opções (mínimo {wanted})");
            }

            Least(Trait.Skin, 16);
            Least(Trait.Hair, 24);
            Least(Trait.HairColor, 24);
            Least(Trait.Beard, 14);
            Least(Trait.Eyes, 14);
            Least(Trait.EyeColor, 12);
            Least(Trait.Brows, 6);
            Least(Trait.Nose, 6);
            Least(Trait.Mouth, 6);
            Least(Trait.FaceShape, 6);
            Least(Trait.Ears, 4);
            Least(Trait.Body, 4);
            bool named = true;
            for (int i = 0; i < CharacterTraits.count; i++)
            {
                TraitOptions options = CharacterTraits.Of((Trait)i);
                var seen = new HashSet<string>();
                foreach (string name in options.names)
                {
                    if (!string.IsNullOrWhiteSpace(name) && seen.Add(name)) continue;
                    named = false;
                    pilot.Note($"nome repetido ou vazio em {options.title}: '{name}'");
                }
                if (options.order == null) continue;
                var order = new HashSet<int>(options.order);
                if (order.Count == options.count) continue;
                named = false;
                pilot.Note("ordem incompleta em " + options.title);
            }
            Check(pilot, named, $"{CharacterTraits.count} características com nomes únicos e ordem completa");
        }

        static void CheckFormat(AutoPilot pilot)
        {
            var random = new System.Random(5);
            int wrong = 0;
            int longest = 0;
            for (int i = 0; i < 5000; i++)
            {
                CharacterProfile profile = (i & 1) == 0 ? CharacterProfile.RandomStyle(random) : CharacterProfile.Random(random);
                string text = profile.Encode();
                longest = Mathf.Max(longest, text.Length);
                if (!CharacterProfile.TryDecode(text, out CharacterProfile back) || !back.Equals(profile)) wrong++;
            }
            Check(pilot, wrong == 0, $"5000 perfis salvos e lidos iguais (maior texto {longest} letras, {CharacterProfile.capacity} bytes na rede)");
            int moved = 0;
            int legacy = 0;
            for (int skin = 0; skin < 8; skin++)
            for (int hair = 0; hair < 6; hair++)
            for (int color = 0; color < 8; color++)
            for (int eyes = 0; eyes < 4; eyes++)
            for (int beard = 0; beard < 3; beard++)
            for (int face = 0; face < 3; face++)
            {
                CharacterProfile old = CharacterProfile.FromLegacy(skin | hair << 4 | color << 8 | eyes << 12 | beard << 16 | face << 20);
                legacy++;
                bool same = old.skinTone == skin && old.hairStyle == hair && old.hairColor == color && old.eyeColor == eyes && old.beard == beard && old.face == face;
                if (!same || !old.Equals(old.Sanitized())) moved++;
            }
            Check(pilot, moved == 0, $"{legacy} perfis do formato antigo convertidos sem perder nada");
            Check(pilot, !CharacterProfile.TryDecode("lixo", out _) && !CharacterProfile.TryDecode(null, out _) && !CharacterProfile.TryDecode(new string('A', 400), out _), "texto inválido é recusado");
        }

        static void CheckFuzz(AutoPilot pilot)
        {
            var random = new System.Random(11);
            var bytes = new byte[CharacterTraits.count + 9];
            int wrong = 0;
            for (int i = 0; i < 4000; i++)
            {
                random.NextBytes(bytes);
                bytes[0] = CharacterProfile.formatVersion;
                if (!CharacterProfile.TryDecode(Convert.ToBase64String(bytes), out CharacterProfile profile))
                {
                    wrong++;
                    continue;
                }
                for (int k = 0; k < CharacterTraits.count; k++)
                {
                    if (profile[(Trait)k] >= CharacterTraits.CountOf((Trait)k)) wrong++;
                }
            }
            Check(pilot, wrong == 0, "4000 perfis com bytes aleatórios ficam dentro dos limites");
        }

        static void CheckPieces(AutoPilot pilot)
        {
            int missing = 0;
            void Need(CharacterPartGroup group, Trait trait, int from)
            {
                for (int i = from; i < CharacterTraits.CountOf(trait); i++)
                {
                    if (CharacterLibrary.Find(group, i) != null) continue;
                    missing++;
                    pilot.Note($"sem modelo: {group} {CharacterTraits.Of(trait).names[i]}");
                }
            }

            CharacterLibrary.Load(Game.localPlayer.model.library);
            Need(CharacterPartGroup.EyeRight, Trait.Eyes, 0);
            Need(CharacterPartGroup.EyeLeft, Trait.Eyes, 0);
            Need(CharacterPartGroup.Nose, Trait.Nose, 0);
            Need(CharacterPartGroup.Mouth, Trait.Mouth, 0);
            Need(CharacterPartGroup.Ears, Trait.Ears, 0);
            Need(CharacterPartGroup.Necklace, Trait.Necklace, 1);
            Need(CharacterPartGroup.Earrings, Trait.Earrings, 1);
            Need(CharacterPartGroup.Piercing, Trait.Piercing, 1);
            Need(CharacterPartGroup.FaceGear, Trait.FaceGear, 1);
            Need(CharacterPartGroup.WristRight, Trait.WristRight, 1);
            Need(CharacterPartGroup.WristLeft, Trait.WristLeft, 1);
            Need(CharacterPartGroup.ViewWristRight, Trait.WristRight, 1);
            Need(CharacterPartGroup.ViewWristLeft, Trait.WristLeft, 1);
            Need(CharacterPartGroup.Ring, Trait.Ring, 1);
            Check(pilot, missing == 0 && CharacterLibrary.count > 0, $"{CharacterLibrary.count} modelos na biblioteca, {missing} faltando");
        }

        static void CheckTimes(AutoPilot pilot)
        {
            foreach (int width in new[] { CharacterTailor.crowdWidth, CharacterTailor.playerWidth, CharacterTailor.portraitWidth })
            {
                var random = new System.Random(3);
                var watch = new System.Diagnostics.Stopwatch();
                double mesh = 0;
                double paint = 0;
                double slowest = 0;
                long vertices = 0;
                int most = 0;
                const int count = 30;
                for (int i = 0; i < count + 4; i++)
                {
                    var order = new CharacterTailor.Order { profile = width == CharacterTailor.crowdWidth ? CharacterProfile.Random(random) : CharacterProfile.RandomStyle(random), wear = RandomWear(random), width = width, wantsMesh = true };
                    watch.Restart();
                    CharacterTailor.Make(order);
                    double first = watch.Elapsed.TotalMilliseconds;
                    int size = order.body.vertexCount;
                    order.wantsMesh = false;
                    order.wantsPaint = true;
                    watch.Restart();
                    CharacterTailor.Make(order);
                    double second = watch.Elapsed.TotalMilliseconds;
                    CharacterTailor.Recycle(order);
                    if (i < 4) continue;
                    mesh += first;
                    paint += second;
                    slowest = Math.Max(slowest, first + second);
                    vertices += size;
                    most = Mathf.Max(most, size);
                }
                pilot.Note($"montar {width}px: malha {mesh / count:0.0} ms, pintura {paint / count:0.0} ms, pior {slowest:0.0} ms (fora da thread do jogo); vértices {vertices / count} em média, {most} no máximo");
            }
        }

        static CharacterWear RandomWear(System.Random random)
        {
            int Style(int count, double chance) => random.NextDouble() < chance ? random.Next(count) : -1;
            CharacterWear wear = CharacterWear.None();
            wear.shirt = Style(3, 0.8);
            wear.pants = Style(3, 0.8);
            wear.vest = Style(2, 0.3);
            wear.backpack = Style(3, 0.4);
            wear.hat = Style(5, 0.5);
            wear.glasses = Style(2, 0.2);
            wear.mask = Style(2, 0.2);
            return wear;
        }

        static void CheckLive(AutoPilot pilot, PlayerAgent player)
        {
            CharacterProfile wanted = GameSettings.profile;
            Check(pilot, player.profile.Value.Equals(wanted), "perfil do servidor igual ao salvo");
            Check(pilot, player.model.profile.Equals(wanted), "modelo usa o perfil do servidor");
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            Check(pilot, player.model.lookReady, "modelo do jogador montado");
            pilot.Note($"entregas {CharacterTailor.finishedCount}, montagem mais lenta {CharacterTailor.slowestWork * 1000f:0.0} ms, envio mais lento {CharacterTailor.slowestUpload * 1000f:0.0} ms na thread do jogo");
        }

        static ItemDefinition Pick(System.Random random, EquipSlot slot, double chance)
        {
            if (random.NextDouble() >= chance) return null;
            var options = new List<ItemDefinition>();
            foreach (ItemDefinition item in Game.items.items)
            {
                if (item != null && item.isClothing && ItemRules.SlotFor(item.clothingSlot) == slot) options.Add(item);
            }
            return options.Count > 0 ? options[random.Next(options.Count)] : null;
        }

        static readonly EquipSlot[] slots = { EquipSlot.Hat, EquipSlot.Glasses, EquipSlot.Mask, EquipSlot.Shirt, EquipSlot.Vest, EquipSlot.Backpack, EquipSlot.Pants };

        static Action<CharacterModel> Outfit(int seed, double amount)
        {
            return model =>
            {
                var random = new System.Random(seed);
                foreach (EquipSlot slot in slots) model.SetClothing(slot, Pick(random, slot, slot == EquipSlot.Shirt || slot == EquipSlot.Pants ? Math.Min(1.0, amount * 2.0) : amount));
            };
        }

        static Action<CharacterModel> Only(EquipSlot worn, string id)
        {
            return model =>
            {
                foreach (EquipSlot slot in slots) model.SetClothing(slot, slot == worn ? Game.items.Find(id) : null);
            };
        }

        static void Naked(CharacterModel model)
        {
            foreach (EquipSlot slot in slots) model.SetClothing(slot, null);
        }

        static Sheet Add(string name, int width, int height, int columns)
        {
            var sheet = new Sheet { name = name, width = width, height = height, columns = columns };
            sheets.Add(sheet);
            return sheet;
        }

        static void Cell(Sheet sheet, CharacterProfile profile, PortraitFrame frame, Action<CharacterModel> dress)
        {
            sheet.cells.Add(new CharacterPortraits.Request { profile = profile, frame = frame, dress = dress });
        }

        static readonly PortraitFrame bodyFront = new PortraitFrame(24f, 6f, 0f, 0.98f, 2.35f);
        static readonly PortraitFrame bodyBack = new PortraitFrame(205f, 6f, 0f, 0.98f, 2.35f);
        static readonly PortraitFrame headFront = new PortraitFrame(22f, 3f, 0f, 1.62f, 0.86f);
        static readonly PortraitFrame headBack = new PortraitFrame(215f, 5f, 0f, 1.58f, 0.9f);

        static void PlanSheets(string wanted)
        {
            bool All(string name) => wanted == "all" || wanted.Contains(name);
            var random = new System.Random(21);
            if (All("random"))
            {
                Sheet sheet = Add("aleatorios", 420, 700, 12);
                for (int i = 0; i < 36; i++) Cell(sheet, CharacterProfile.RandomStyle(random), i % 4 == 3 ? bodyBack : bodyFront, i % 3 == 0 ? Naked : Outfit(100 + i, 0.4));
            }
            if (All("npc"))
            {
                Sheet sheet = Add("npcs", 420, 700, 12);
                for (int i = 0; i < 24; i++) Cell(sheet, CharacterProfile.Random(random), i % 4 == 3 ? bodyBack : bodyFront, Outfit(200 + i, 0.5));
            }
            if (All("faces"))
            {
                Sheet sheet = Add("rostos", 420, 420, 12);
                for (int i = 0; i < 48; i++) Cell(sheet, CharacterProfile.RandomStyle(random), new PortraitFrame(i % 3 == 0 ? -28f : 20f, 2f, 0f, 1.61f, 0.8f), Naked);
            }
            if (All("hair"))
            {
                Sheet sheet = Add("cabelos", 380, 380, 16);
                for (int pass = 0; pass < 2; pass++)
                {
                    for (int i = 0; i < CharacterTraits.CountOf(Trait.Hair); i++)
                    {
                        CharacterProfile profile = CharacterProfile.Default();
                        profile[Trait.Hair] = (byte)i;
                        profile[Trait.HairColor] = (byte)(i % CharacterTraits.CountOf(Trait.HairColor));
                        profile[Trait.Streaks] = (byte)(i % 5 == 0 ? 1 + i % 4 : 0);
                        profile[Trait.StreakColor] = (byte)((i * 7 + 14) % CharacterTraits.CountOf(Trait.StreakColor));
                        profile[Trait.Skin] = (byte)(i % 7);
                        profile[Trait.Eyes] = (byte)(i % 10);
                        Cell(sheet, profile, pass == 0 ? headFront : headBack, Naked);
                    }
                }
            }
            if (All("hats"))
            {
                Sheet sheet = Add("chapeus", 300, 300, 32);
                foreach (string hat in new[] { "bone", "gorro", "capacete", "chapeu_cowboy", "ushanka" })
                {
                    for (int i = 0; i < CharacterTraits.CountOf(Trait.Hair); i++)
                    {
                        CharacterProfile profile = CharacterProfile.Default();
                        profile[Trait.Hair] = (byte)i;
                        profile[Trait.HairColor] = (byte)(i % 2 == 0 ? 4 : 3);
                        profile[Trait.FaceShape] = (byte)(i % 10);
                        Cell(sheet, profile, i % 3 == 2 ? headBack : headFront, Only(EquipSlot.Hat, hat));
                    }
                }
            }
            if (All("bodies"))
            {
                Sheet sheet = Add("corpos", 420, 700, 14);
                for (int outfit = 0; outfit < 4; outfit++)
                {
                    for (int side = 0; side < 2; side++)
                    {
                        for (int i = 0; i < CharacterTraits.CountOf(Trait.Body); i++)
                        {
                            CharacterProfile profile = CharacterProfile.Default();
                            profile[Trait.Body] = (byte)i;
                            profile[Trait.Height] = (byte)(i % 5);
                            profile[Trait.Hair] = (byte)(i == 6 ? 3 : 1);
                            profile[Trait.Top] = (byte)(i == 6 ? 1 : 0);
                            int style = outfit;
                            Cell(sheet, profile, side == 0 ? new PortraitFrame(24f, 4f, 0f, 0.98f, 2.35f) : new PortraitFrame(115f, 4f, 0f, 0.98f, 2.35f), model => Uniform(model, style));
                        }
                    }
                }
            }
            if (All("beards"))
            {
                Sheet sheet = Add("barbas", 340, 340, 18);
                for (int cover = 0; cover < 3; cover++)
                {
                    for (int i = 0; i < CharacterTraits.CountOf(Trait.Beard); i++)
                    {
                        CharacterProfile profile = CharacterProfile.Default();
                        profile[Trait.Beard] = (byte)i;
                        profile[Trait.HairColor] = (byte)(i % 6);
                        profile[Trait.Skin] = (byte)(i % 6);
                        profile[Trait.FaceShape] = (byte)(cover == 0 ? 0 : i % 10);
                        Cell(sheet, profile, headFront, cover == 0 ? (Action<CharacterModel>)Naked : Only(EquipSlot.Mask, cover == 1 ? "bandana" : "mascara_gas"));
                    }
                }
            }
            if (All("gas"))
            {
                Sheet sheet = Add("mascara", 330, 330, 16);
                string[] hats = { string.Empty, "bone", "gorro", "capacete", "chapeu_cowboy", "ushanka" };
                for (int side = 0; side < 2; side++)
                {
                    for (int i = 0; i < CharacterTraits.CountOf(Trait.Hair); i++)
                    {
                        CharacterProfile profile = CharacterProfile.Default();
                        profile[Trait.Hair] = (byte)i;
                        profile[Trait.HairColor] = (byte)(i % CharacterTraits.CountOf(Trait.HairColor));
                        profile[Trait.FaceShape] = (byte)(i % 10);
                        profile[Trait.Beard] = (byte)(i % 3 == 1 ? i % CharacterTraits.CountOf(Trait.Beard) : 0);
                        profile[Trait.Skin] = (byte)(i % 7);
                        profile[Trait.FaceGear] = (byte)(i % 4 == 3 ? i % CharacterTraits.CountOf(Trait.FaceGear) : 0);
                        profile[Trait.Earrings] = (byte)(i % 5 == 2 ? 1 + i % 4 : 0);
                        Cell(sheet, profile, side == 0 ? headFront : headBack, Only(EquipSlot.Mask, "mascara_gas"));
                    }
                }
                for (int h = 1; h < hats.Length; h++)
                {
                    for (int i = 0; i < 16; i++)
                    {
                        CharacterProfile profile = CharacterProfile.Default();
                        profile[Trait.Hair] = (byte)(i * 2 + h % 2);
                        profile[Trait.HairColor] = (byte)(i % 5);
                        profile[Trait.FaceShape] = (byte)((i + h) % 10);
                        ItemDefinition hat = Game.items.Find(hats[h]);
                        Action<CharacterModel> mask = Only(EquipSlot.Mask, "mascara_gas");
                        Cell(sheet, profile, i % 4 == 3 ? headBack : i % 4 == 2 ? new PortraitFrame(80f, 3f, 0f, 1.62f, 0.86f) : headFront, model =>
                        {
                            mask(model);
                            model.SetClothing(EquipSlot.Hat, hat);
                            model.SetClothing(EquipSlot.Glasses, Game.items.Find("oculos_sol"));
                        });
                    }
                }
            }
            if (All("shapes"))
            {
                Sheet sheet = Add("formatos", 400, 400, 10);
                for (int side = 0; side < 2; side++)
                {
                    for (int i = 0; i < CharacterTraits.CountOf(Trait.FaceShape); i++)
                    {
                        CharacterProfile profile = CharacterProfile.Default();
                        profile[Trait.FaceShape] = (byte)i;
                        profile[Trait.Eyes] = 1;
                        profile[Trait.Mouth] = 3;
                        Cell(sheet, profile, new PortraitFrame(side == 0 ? 0f : 50f, 2f, 0f, 1.6f, 0.78f), Naked);
                    }
                }
            }
        }

        static void Uniform(CharacterModel model, int style)
        {
            string[][] uniforms =
            {
                new string[0],
                new[] { "camiseta", "calca_jeans", "bone", "mochila_pequena" },
                new[] { "jaqueta", "calca_cargo", "colete_tatico", "mochila_viagem", "capacete" },
                new[] { "moletom", "bermuda", "colete_policia", "mochila_militar" }
            };
            Naked(model);
            foreach (string id in uniforms[style])
            {
                ItemDefinition item = Game.items.Find(id);
                if (item != null && item.isClothing) model.SetClothing(ItemRules.SlotFor(item.clothingSlot), item);
            }
        }

        static string Argument(string key, string fallback)
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, key);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : fallback;
        }

        static GameObject PreviewPrefab()
        {
            UiRoot ui = UnityEngine.Object.FindAnyObjectByType<UiRoot>();
            return ui != null ? ui.previewPrefab : null;
        }

        static void RunSheets(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t < 1.5f) return;
            if (pilot.Once("sheetPlan"))
            {
                studio = CharacterPortraits.Create(PreviewPrefab());
                PlanSheets(Argument("-lookSheets", "all"));
                sheetIndex = -1;
            }
            if (studio == null || studio.isBusy) return;
            if (sheetIndex >= 0 && sheetIndex < sheets.Count) SaveSheet(pilot, sheets[sheetIndex]);
            sheetIndex++;
            if (sheetIndex >= sheets.Count)
            {
                if (!pilot.Once("sheetDone")) return;
                pilot.Note($"{sheets.Count} folhas de retratos em {t:0.0} s, envio mais lento {CharacterTailor.slowestUpload * 1000f:0.0} ms, montagem mais lenta {CharacterTailor.slowestWork * 1000f:0.0} ms");
                UnityEngine.Object.Destroy(studio.gameObject);
                studio = null;
                pilot.Leave();
                return;
            }
            Sheet sheet = sheets[sheetIndex];
            foreach (CharacterPortraits.Request cell in sheet.cells)
            {
                cell.target = new RenderTexture(sheet.width, sheet.height, 24, RenderTextureFormat.ARGB32);
                studio.Ask(cell);
            }
        }

        static void SaveSheet(AutoPilot pilot, Sheet sheet)
        {
            int rows = (sheet.cells.Count + sheet.columns - 1) / sheet.columns;
            var image = new Texture2D(sheet.width * sheet.columns, sheet.height * rows, TextureFormat.RGB24, false);
            RenderTexture active = RenderTexture.active;
            for (int i = 0; i < sheet.cells.Count; i++)
            {
                RenderTexture.active = sheet.cells[i].target;
                image.ReadPixels(new Rect(0, 0, sheet.width, sheet.height), i % sheet.columns * sheet.width, (rows - 1 - i / sheet.columns) * sheet.height);
                RenderTexture.active = null;
                sheet.cells[i].target.Release();
                UnityEngine.Object.Destroy(sheet.cells[i].target);
            }
            RenderTexture.active = active;
            File.WriteAllBytes(Path.Combine(pilot.shotFolder, sheet.name + ".png"), image.EncodeToPNG());
            UnityEngine.Object.Destroy(image);
        }

        static void RunLine(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t > 1.5f && pilot.Once("lineUp")) LineUp(player);
            if (t > 7f && pilot.Once("lineFree"))
            {
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = -1;
            }
            if (t > 8f && t <= 13f) busyFrames.Add(Time.unscaledDeltaTime);
            if (t > 13f && pilot.Once("lineHide"))
            {
                foreach (CharacterModel doll in dolls) doll.gameObject.SetActive(false);
            }
            if (t > 13.5f && t <= 18.5f) freeFrames.Add(Time.unscaledDeltaTime);
            bool dressed = dolls.Count > 0;
            foreach (CharacterModel doll in dolls) dressed &= doll != null && doll.lookReady && !doll.lookBusy;
            if (t > 4f && dressed && pilot.Once("lineShots"))
            {
                Transform center = player.transform;
                Vector3 middle = center.position + center.forward * 7f;
                pilot.DroneShot("fila_frente", center.position + center.forward * 0.5f + Vector3.up * 1.7f, middle + Vector3.up * 0.9f, 62f, 900f);
                pilot.DroneShot("fila_perto", middle - center.forward * 3f - center.right * 1.5f + Vector3.up * 1.6f, middle - center.right * 1.5f + Vector3.up * 1.05f, 50f, 900f);
                pilot.DroneShot("fila_costas", middle + center.forward * 5f + Vector3.up * 1.9f + center.right, middle + Vector3.up, 58f, 900f);
                pilot.DroneShot("fila_rosto", middle - center.forward * 1.35f + center.right * 1.1f + Vector3.up * 1.62f, middle + center.right * 1.1f + Vector3.up * 1.52f, 40f, 900f);
            }
            if (t < 18.6f || !pilot.Once("lineDone")) return;
            float with = Middle(busyFrames);
            float without = Middle(freeFrames);
            int vertices = 0;
            foreach (CharacterModel doll in dolls) vertices += doll.skin != null && doll.skin.sharedMesh != null ? doll.skin.sharedMesh.vertexCount : 0;
            pilot.Note($"{dolls.Count} personagens na tela ({vertices} vértices): {with * 1000f:0.00} ms por quadro, sem eles {without * 1000f:0.00} ms, cada um custa {(with - without) * 1000f / Mathf.Max(1, dolls.Count):0.000} ms");
            foreach (CharacterModel doll in dolls) UnityEngine.Object.Destroy(doll.gameObject);
            dolls.Clear();
            pilot.Leave();
        }

        static float Middle(List<float> values)
        {
            if (values.Count == 0) return 0f;
            values.Sort();
            return values[values.Count / 2];
        }

        static void LineUp(PlayerAgent player)
        {
            var random = new System.Random(77);
            GameObject prefab = PreviewPrefab();
            Transform center = player.transform;
            for (int i = 0; i < 9; i++)
            {
                Vector3 spot = center.position + center.forward * (7f + (i % 2) * 0.8f) + center.right * ((i - 4) * 1.05f);
                if (Physics.Raycast(spot + Vector3.up * 30f, Vector3.down, out RaycastHit hit, 80f, Layers.groundMask)) spot = hit.point;
                GameObject body = UnityEngine.Object.Instantiate(prefab, spot, Quaternion.LookRotation(-center.forward));
                var model = body.GetComponentInChildren<CharacterModel>(true);
                CharacterProfile profile = i % 2 == 0 ? CharacterProfile.RandomStyle(random) : CharacterProfile.Random(random);
                model.ApplyProfile(profile);
                if (i % 3 == 0) Naked(model);
                else Outfit(300 + i, 0.45)(model);
                dolls.Add(model);
            }
        }

        static readonly string[] sceneItems = { string.Empty, "fuzil_ak", "fuzil_ak", "pistola", "machado", "bandagem", "fuzil_ak", "fuzil_ak", "fuzil_ak" };
        static readonly string[] scenes = { "soco", "fuzil", "mira", "pistola", "machado", "bandagem", "camiseta", "jaqueta", "equipado" };

        static void RunPlay(AutoPilot pilot, PlayerAgent player, float t)
        {
            GameInput.simulatedAim = scene >= 0 && scene < scenes.Length && scenes[scene] == "mira";
            if (t < 1.5f || player.model == null) return;
            if (scene < 0)
            {
                if (player.vitals != null) player.vitals.godMode = true;
                BeginScene(pilot, player);
                return;
            }
            if (scene >= scenes.Length)
            {
                if (!pilot.Once("playDone")) return;
                Total(pilot);
                pilot.Leave();
                return;
            }
            bool settled = player.model.lookReady && !player.model.lookBusy;
            sceneFrames = settled ? sceneFrames + 1 : 0;
            sceneTime = settled ? sceneTime + Time.unscaledDeltaTime : 0f;
            if (sceneTime > 0.5f && pilot.Once("playHold" + scene)) Hold(player, sceneItems[scene]);
            if (sceneFrames < 12 || sceneTime < 2.2f) return;
            string name = scenes[scene];
            if (name == "soco" && pilot.Once("playPunch"))
            {
                GameInput.simulatedFireFrame = Time.frameCount;
                sceneTime = 2.2f - 0.19f;
                return;
            }
            string held = player.weapon.heldItem != null ? player.weapon.heldItem.id : string.Empty;
            Check(pilot, held == sceneItems[scene] && player.model.viewMaterial != null, $"cena {name}: na mão '{held}', braços com a pele do perfil");
            pilot.Shot($"jogo_{scene}_{name}_primeira");
            Transform body = player.transform;
            player.model.SetFirstPersonMode(false);
            pilot.DroneShot($"jogo_{scene}_{name}_frente", body.position + body.forward * 2.5f + body.right * 1f + Vector3.up * 1.5f, body.position + Vector3.up * 0.95f, 46f, 900f);
            pilot.DroneShot($"jogo_{scene}_{name}_costas", body.position - body.forward * 2.5f + body.right * 1.2f + Vector3.up * 1.7f, body.position + Vector3.up * 0.95f, 46f, 900f);
            player.model.SetFirstPersonMode(!player.cameraRig.isThirdPerson);
            BeginScene(pilot, player);
        }

        static void Hold(PlayerAgent player, string id)
        {
            if (string.IsNullOrEmpty(id) || player.weapon.heldItem != null && player.weapon.heldItem.id == id) return;
            ushort wanted = Game.items.IndexOf(Game.items.Find(id));
            for (int i = 0; i < InventoryModel.hotbarSize; i++)
            {
                if (player.inventory.model.hotbar[i] != wanted) continue;
                GameInput.SimulatePress(GameButton.Hotbar1 + i);
                return;
            }
        }

        static void BeginScene(AutoPilot pilot, PlayerAgent player)
        {
            scene++;
            sceneFrames = 0;
            sceneTime = 0f;
            if (scene >= scenes.Length) return;
            var random = new System.Random(500 + scene);
            CharacterProfile profile = CharacterProfile.RandomStyle(random);
            profile[Trait.TattooArmRight] = (byte)(1 + scene * 2 % 15);
            profile[Trait.TattooArmLeft] = (byte)(1 + (scene * 2 + 5) % 15);
            profile[Trait.WristRight] = (byte)(1 + scene % 9);
            profile[Trait.WristLeft] = (byte)(1 + (scene + 2) % 9);
            profile[Trait.Ring] = (byte)(1 + scene % 5);
            profile[Trait.Body] = (byte)(scene % 7);
            profile[Trait.Skin] = (byte)(new[] { 2, 0, 5, 3, 1, 6, 4, 2, 9 }[scene]);
            player.profile.Value = profile;
            switch (scenes[scene])
            {
                case "fuzil":
                    DebugCheats.Give(player, "fuzil_ak", 1);
                    DebugCheats.Give(player, "pistola", 1);
                    DebugCheats.Give(player, "machado", 1);
                    DebugCheats.Give(player, "bandagem", 3);
                    break;
                case "camiseta":
                    DebugCheats.Give(player, "camiseta", 1);
                    break;
                case "jaqueta":
                    player.inventory.RequestUseRpc(ItemLocation.AtEquip(EquipSlot.Shirt));
                    DebugCheats.Give(player, "jaqueta", 1);
                    break;
                case "equipado":
                    pilot.GiveKit(player);
                    break;
            }
        }

        static string Print(CharacterProfile profile) => $"{profile.GetHashCode():x8} cabelo={CharacterTraits.Of(Trait.Hair).names[profile[Trait.Hair]]} pele={CharacterTraits.Of(Trait.Skin).names[profile[Trait.Skin]]} altura={profile.heightScale:0.000}";

        class NetClient : MonoBehaviour
        {
            float clock;

            void Update()
            {
                PlayerAgent player = Game.localPlayer;
                if (player == null || !Game.worldReady || Game.isServer || !player.motor.isPlaced) return;
                clock += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
                RunNet(FindAnyObjectByType<AutoPilot>(), player, clock);
            }
        }

        static void RunNet(AutoPilot pilot, PlayerAgent player, float t)
        {
            bool host = Game.isServer;
            if (t > 1f && pilot.Once("netSend"))
            {
                CharacterProfile profile = CharacterProfile.RandomStyle(new System.Random(host ? 901 : 902 + (int)player.OwnerClientId));
                GameSettings.profile = profile;
                player.SubmitProfile();
                netSent = Time.unscaledTime;
                pilot.Note("meu perfil " + Print(profile));
            }
            if (netSent > 0f && Time.unscaledTime - netSent > 4f && pilot.Once("netOwn")) Check(pilot, player.profile.Value.Equals(GameSettings.profile), "servidor aceitou meu perfil");
            foreach (float moment in new[] { 12f, 24f, 40f })
            {
                if (t < moment || !pilot.Once("netList" + moment)) continue;
                foreach (PlayerAgent other in UnityEngine.Object.FindObjectsByType<PlayerAgent>(FindObjectsInactive.Exclude))
                {
                    bool same = other.model != null && other.model.profile.Equals(other.profile.Value);
                    Check(pilot, same, $"{(other.IsOwner ? "eu" : "outro")} {other.displayName}: {Print(other.profile.Value)}");
                }
            }
            if (t < (host ? 60f : 42f) || !pilot.Once("netDone")) return;
            Total(pilot);
            pilot.Leave();
        }
    }
}
