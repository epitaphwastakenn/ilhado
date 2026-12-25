using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot76CABECA
    {
        sealed class Sheet
        {
            public string name;
            public int width;
            public int height;
            public int columns;
            public readonly List<CharacterPortraits.Request> cells = new List<CharacterPortraits.Request>();
        }

        static readonly string[] hats = { "bone", "gorro", "capacete", "chapeu_cowboy", "ushanka", "capacete_tatico", "touca_ladrao", "capacete_obra", "chapeu_palha", "boina", "bandana_cabeca", "capacete_moto" };
        static readonly string[] glasses = { "oculos_sol", "oculos_aviador", "oculos_taticos", "oculos_redondos" };
        static readonly string[] masks = { "bandana", "mascara_gas", "balaclava", "mascara_ladrao", "mascara_solda" };
        static readonly string[] packs = { "mochila_pequena", "mochila_militar", "mochila_viagem", "mochila_paraquedas", "mochila_assalto", "saco_ladrao", "mochila_escolar", "cesto_vime", "bolsa_tiracolo" };
        static readonly string[] force = { "capacete_tatico", "oculos_taticos", "balaclava", "mochila_assalto", "colete_tatico", "jaqueta", "calca_cargo" };
        static readonly string[] thief = { "touca_ladrao", "mascara_ladrao", "saco_ladrao", "moletom", "calca_cargo" };
        static readonly EquipSlot[] slots = { EquipSlot.Hat, EquipSlot.Glasses, EquipSlot.Mask, EquipSlot.Shirt, EquipSlot.Vest, EquipSlot.Backpack, EquipSlot.Pants };
        static readonly List<Sheet> sheets = new List<Sheet>();
        static CharacterPortraits studio;
        static int index;

        public static void Register()
        {
            sheets.Clear();
            studio = null;
            index = -1;
            AutoPilot.RegisterMode("cabecaFolhas", RunSheets);
            AutoPilot.RegisterMode("cabecaTeste", RunChecks);
            AutoPilot.RegisterMode("cabecaVivo", RunLive);
        }

        static Action<CharacterModel> Dress(params string[] ids)
        {
            return model =>
            {
                foreach (EquipSlot slot in slots)
                {
                    ItemDefinition worn = null;
                    foreach (string id in ids)
                    {
                        ItemDefinition item = Game.items.Find(id);
                        if (item != null && item.isClothing && ItemRules.SlotFor(item.clothingSlot) == slot) worn = item;
                    }
                    model.SetClothing(slot, worn);
                }
            };
        }

        static Sheet Begin(string name, int width, int height, int columns)
        {
            var sheet = new Sheet { name = name, width = width, height = height, columns = columns };
            sheets.Add(sheet);
            return sheet;
        }

        static void Cell(Sheet sheet, CharacterProfile profile, PortraitFrame frame, params string[] ids) => sheet.cells.Add(new CharacterPortraits.Request { profile = profile, frame = frame, dress = Dress(ids) });

        static CharacterProfile Person(int hair, int color = 1, int skin = 2)
        {
            CharacterProfile profile = CharacterProfile.Default();
            profile[Trait.Hair] = (byte)hair;
            profile[Trait.HairColor] = (byte)color;
            profile[Trait.Skin] = (byte)skin;
            return profile;
        }

        static PortraitFrame Face(float yaw, float pitch = 4f, float span = 0.94f, float height = 1.64f) => new PortraitFrame(yaw, pitch, 0f, height, span);

        static PortraitFrame Body(float yaw, float span = 2.2f, float height = 0.98f) => new PortraitFrame(yaw, 6f, 0f, height, span);

        static void Plan(string wanted)
        {
            bool All(string name) => wanted == "tudo" || wanted.Contains(name);
            int hairs = CharacterTraits.CountOf(Trait.Hair);
            if (All("pecas"))
            {
                Sheet sheet = Begin("pecas", 300, 300, 12);
                foreach (string[] group in new[] { hats, glasses, masks })
                {
                    foreach (string id in group)
                    {
                        foreach (float yaw in new[] { 22f, 90f, 200f }) Cell(sheet, Person(1), Face(yaw), id, "camiseta");
                    }
                }
            }
            if (All("mochilas"))
            {
                Sheet sheet = Begin("mochilas", 340, 460, 9);
                foreach (float yaw in new[] { 208f, 160f, 90f, 24f })
                {
                    foreach (string id in packs) Cell(sheet, Person(1), Body(yaw, 1.75f, 1.12f), id, "camiseta", "calca_jeans");
                }
            }
            if (All("conjuntos"))
            {
                Sheet sheet = Begin("conjuntos", 420, 720, 8);
                foreach (float yaw in new[] { 24f, 205f })
                {
                    Cell(sheet, Person(1), Body(yaw), force);
                    Cell(sheet, Person(3), Body(yaw), thief);
                    Cell(sheet, Person(5), Body(yaw), "capacete_moto", "jaqueta", "calca_jeans", "mochila_escolar");
                    Cell(sheet, Person(9), Body(yaw), "chapeu_palha", "camiseta", "bermuda", "cesto_vime");
                    Cell(sheet, Person(7), Body(yaw), "capacete_obra", "mascara_solda", "colete_policia", "calca_cargo", "mochila_militar");
                    Cell(sheet, Person(12), Body(yaw), "boina", "oculos_redondos", "moletom", "calca_jeans", "bolsa_tiracolo");
                    Cell(sheet, Person(15), Body(yaw), "gorro", "oculos_aviador", "jaqueta", "calca_cargo", "mochila_viagem");
                    Cell(sheet, Person(11), Body(yaw), "bandana_cabeca", "bandana", "oculos_sol", "camiseta", "calca_jeans", "mochila_paraquedas");
                }
            }
            if (All("cabelos"))
            {
                Sheet sheet = Begin("cabelos", 220, 220, hairs);
                foreach (string id in new[] { "capacete_moto", "chapeu_palha", "chapeu_cowboy", "ushanka", "capacete_tatico", "boina", "bandana_cabeca", "balaclava", "mascara_ladrao", "mascara_solda", "bandana", "oculos_taticos", "oculos_aviador" })
                {
                    for (int i = 0; i < hairs; i++)
                    {
                        CharacterProfile profile = Person(i, i % 2 == 0 ? 4 : 3);
                        profile[Trait.FaceShape] = (byte)(i % 10);
                        profile[Trait.Beard] = (byte)(i % 3 == 1 ? i % CharacterTraits.CountOf(Trait.Beard) : 0);
                        profile[Trait.Earrings] = (byte)(i % 4 == 2 ? 1 + i % 8 : 0);
                        profile[Trait.Ears] = (byte)(i % CharacterTraits.CountOf(Trait.Ears));
                        Cell(sheet, profile, Face(new[] { 22f, 70f, 200f, -40f }[i % 4]), id);
                    }
                }
            }
            if (All("mistura"))
            {
                Sheet sheet = Begin("mistura", 260, 260, hats.Length);
                foreach (string mask in masks)
                {
                    for (int side = 0; side < 2; side++)
                    {
                        for (int i = 0; i < hats.Length; i++) Cell(sheet, Person(3 + i * 2, i % 6), Face(side == 0 ? 24f : 82f), hats[i], mask);
                    }
                }
                for (int g = 0; g < glasses.Length; g++)
                {
                    for (int i = 0; i < hats.Length; i++) Cell(sheet, Person(2 + i * 2, i % 6), Face(i % 2 == 0 ? 24f : 60f), hats[i], glasses[g], g == 2 ? "balaclava" : string.Empty);
                }
            }
            if (All("corpos"))
            {
                int bodies = CharacterTraits.CountOf(Trait.Body);
                Sheet sheet = Begin("corpos", 280, 380, bodies * 2);
                foreach (string pack in packs)
                {
                    for (int i = 0; i < bodies * 2; i++)
                    {
                        CharacterProfile profile = Person(i == 6 ? 3 : 1);
                        profile[Trait.Body] = (byte)(i % bodies);
                        Cell(sheet, profile, Body(i < bodies ? 125f : 30f, 1.75f, 1.12f), pack, "camiseta", "calca_jeans", i % 2 == 0 ? "colete_tatico" : string.Empty);
                    }
                }
            }
        }

        static string Argument(string key, string fallback)
        {
            string[] args = Environment.GetCommandLineArgs();
            int at = Array.IndexOf(args, key);
            return at >= 0 && at + 1 < args.Length && !args[at + 1].StartsWith("-", StringComparison.Ordinal) ? args[at + 1] : fallback;
        }

        static void RunSheets(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t < 1.5f) return;
            if (pilot.Once("cabecaPlano"))
            {
                UiRoot ui = UnityEngine.Object.FindAnyObjectByType<UiRoot>();
                studio = CharacterPortraits.Create(ui != null ? ui.previewPrefab : null);
                Plan(Argument("-cabecaFolhas", "tudo"));
            }
            if (studio == null || studio.isBusy) return;
            if (index >= 0 && index < sheets.Count) Save(pilot, sheets[index]);
            index++;
            if (index >= sheets.Count)
            {
                if (!pilot.Once("cabecaFim")) return;
                pilot.Note($"{sheets.Count} folhas em {t:0.0} s, montagem mais lenta {CharacterTailor.slowestWork * 1000f:0.0} ms");
                UnityEngine.Object.Destroy(studio.gameObject);
                pilot.Leave();
                return;
            }
            Sheet sheet = sheets[index];
            foreach (CharacterPortraits.Request cell in sheet.cells)
            {
                cell.target = new RenderTexture(sheet.width, sheet.height, 24, RenderTextureFormat.ARGB32);
                studio.Ask(cell);
            }
        }

        static void Save(AutoPilot pilot, Sheet sheet)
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

        static void Check(AutoPilot pilot, bool ok, string text) => pilot.Note((ok ? "OK " : "FALHA ") + text);

        static void RunChecks(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t < 2f || !pilot.Once("cabecaChecagem")) return;
            pilot.StartCoroutine(Checks(pilot, player));
        }

        static IEnumerator Checks(AutoPilot pilot, PlayerAgent player)
        {
            CharacterLibrary.Load(player.model.library);
            int most = 0;
            string heaviest = string.Empty;
            foreach (string[] group in new[] { hats, glasses, masks, packs })
            {
                foreach (string id in group)
                {
                    ItemDefinition item = Game.items.Find(id);
                    if (item == null)
                    {
                        Check(pilot, false, "item ausente: " + id);
                        continue;
                    }
                    int triangles = item.mesh != null ? (int)item.mesh.GetIndexCount(0) / 3 : 0;
                    CharacterPartGroup part = group == hats ? CharacterPartGroup.Hat : group == glasses ? CharacterPartGroup.Glasses : group == masks ? CharacterPartGroup.Mask : CharacterPartGroup.Backpack;
                    int style = item.wornStyle > 0 || item.id == group[0] ? item.wornStyle : -1;
                    bool worn = CharacterLibrary.Find(part, style) != null;
                    if (triangles > most && id != Deadzone.maskId)
                    {
                        most = triangles;
                        heaviest = id;
                    }
                    if (triangles == 0 || item.icon == null || !worn) Check(pilot, false, $"{id}: {triangles} triângulos, ícone {item.icon != null}, vestido {worn}");
                }
            }
            Check(pilot, most > 0 && most <= 1800, $"modelo de chão mais pesado: {heaviest} com {most} triângulos");
            foreach ((string name, string[] set) in new[] { ("forças especiais", force), ("ladrão", thief) })
            {
                yield return Change(pilot, player, set);
                float armor = player.stats.Get(StatId.DamageReductionPercent);
                float speed = player.stats.Multiplier(StatId.MoveSpeedPercent);
                ItemDefinition pack = Game.items.Find(set == force ? "mochila_assalto" : "saco_ladrao");
                Check(pilot, armor <= 60f, $"conjunto {name}: proteção {armor:0}%, velocidade x{speed:0.00}, mochila {pack.storageCells} casas");
            }
            int tables = 0;
            var found = new HashSet<string>();
            foreach (LootTable table in Game.data.lootTables)
            {
                float sum = 0f;
                foreach (LootEntry entry in table.entries)
                {
                    sum += entry.weight;
                    if (entry.weight < 0f) Check(pilot, false, "peso negativo em " + table.id);
                    if (entry.item != null) found.Add(entry.item.id);
                }
                if (sum > 0f) tables++;
            }
            foreach (string[] group in new[] { hats, glasses, masks, packs })
            {
                foreach (string id in group) if (!found.Contains(id)) pilot.Note("não aparece em saque nenhum: " + id);
            }
            Check(pilot, tables == Game.data.lootTables.Length, $"{tables} tabelas de saque válidas");
            pilot.Leave();
        }

        static IEnumerator Change(AutoPilot pilot, PlayerAgent player, string[] set)
        {
            player.inventory.ServerClear();
            yield return new WaitForSeconds(0.3f);
            foreach (string id in set)
            {
                player.inventory.ServerAdd(Game.items.Create(id, 1));
                yield return new WaitForSeconds(0.25f);
                pilot.EquipAll(player);
                yield return new WaitForSeconds(0.25f);
            }
            yield return new WaitForSeconds(0.4f);
        }

        static void RunLive(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t < 1f || !pilot.Once("cabecaVivo")) return;
            pilot.StartCoroutine(Live(pilot, player));
        }

        static void Snap(AutoPilot pilot, PlayerAgent player, string name, float yaw, float distance, float height)
        {
            Transform body = player.transform;
            Vector3 focus = body.position + Vector3.up * height;
            pilot.DroneShot(name, focus + Quaternion.Euler(0f, body.eulerAngles.y + yaw, 0f) * Vector3.forward * distance + Vector3.up * 0.35f, focus, 42f, 900f);
        }

        static IEnumerator Run(float seconds)
        {
            for (float end = Time.time + seconds; Time.time < end;)
            {
                GameInput.simulatedMove = Vector2.up;
                GameInput.simulatedSprint = true;
                yield return null;
            }
        }

        static IEnumerator Live(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            if (!player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            foreach ((string name, string[] set) in new[] { ("forca", force), ("ladrao", thief) })
            {
                yield return Change(pilot, player, set);
                yield return new WaitForSeconds(1f);
                Snap(pilot, player, name + "_parado_frente", 25f, 2.7f, 1f);
                Snap(pilot, player, name + "_parado_costas", 205f, 2.7f, 1f);
                yield return new WaitForSeconds(0.5f);
                yield return Run(1.4f);
                Snap(pilot, player, name + "_correndo_lado", 95f, 2.9f, 1f);
                yield return Run(0.17f);
                Snap(pilot, player, name + "_correndo_costas", 200f, 2.9f, 1f);
                yield return Run(0.2f);
                GameInput.simulatedMove = Vector2.zero;
                GameInput.simulatedSprint = false;
                GameInput.simulatedCrouch = true;
                yield return new WaitForSeconds(1.2f);
                Snap(pilot, player, name + "_agachado", 125f, 2.5f, 0.75f);
                yield return new WaitForSeconds(0.3f);
                GameInput.simulatedCrouch = false;
                yield return new WaitForSeconds(0.5f);
                GameInput.SimulatePress(GameButton.Prone);
                yield return new WaitForSeconds(1.6f);
                Snap(pilot, player, name + "_deitado", 120f, 2.9f, 0.4f);
                yield return new WaitForSeconds(0.3f);
                GameInput.SimulatePress(GameButton.Prone);
                yield return new WaitForSeconds(1f);
            }
            Game.ui.OpenInventory();
            yield return new WaitForSeconds(1.2f);
            pilot.Shot("inventario");
            yield return new WaitForSeconds(0.5f);
            pilot.Leave();
        }
    }
}
