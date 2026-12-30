using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot85CAVALEIRO
    {
        const string mode = "cavaleiro85";

        static readonly string[] knight = { "elmo_cavaleiro", "cota_cavaleiro", "peitoral_cavaleiro", "grevas_cavaleiro" };
        static readonly string[] nadir = { "elmo_nadir", "manto_nadir", "couraca_nadir", "grevas_nadir" };
        static readonly string[] nadirTables = { "crate_core", "crate_deadzone" };
        static readonly string[] knightTables = { "castle", "crate_castelo", "crate_nobre", "church" };
        static readonly EquipSlot[] slots = { EquipSlot.Hat, EquipSlot.Glasses, EquipSlot.Mask, EquipSlot.Shirt, EquipSlot.Vest, EquipSlot.Backpack, EquipSlot.Pants };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register() => AutoPilot.RegisterMode(mode, (pilot, player, t) => { if (t > 1.5f && pilot.Once(mode)) pilot.StartCoroutine(Run(pilot, player)); });

        static string Argument(string key)
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, key);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : string.Empty;
        }

        static void Check(AutoPilot pilot, bool ok, string text) => pilot.Note((ok ? "OK    " : "FALHA ") + text);

        static IEnumerator Run(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            CharacterLibrary.Load(player.model.library);
            string parts = Argument("-" + mode);
            string trial = Argument("-roupas85");
            if (File.Exists(trial)) CharacterLibrary.Load(File.ReadAllBytes(trial));
            AutoPilot80ALICERCE.SetPhase(0.35f);
            Game.enemies.ServerKillAll(Vector3.zero, 3000f);
            Items(pilot);
            Loot(pilot);
            if (parts.Contains("folha")) yield return Sheets(pilot);
            if (parts.Contains("conta")) yield return Stats(pilot, player);
            if (parts.Contains("poses"))
            {
                yield return Poses(pilot, player, knight, "cavaleiro");
                yield return Poses(pilot, player, nadir, "nadir");
            }
            if (parts.Contains("cena")) yield return Scene(pilot, player);
            pilot.Leave();
        }

        static void Items(AutoPilot pilot)
        {
            foreach (string id in knight.Concat(nadir))
            {
                ItemDefinition item = Game.items.Find(id);
                if (item == null)
                {
                    Check(pilot, false, id + " não existe");
                    continue;
                }
                CharacterPartGroup group = item.clothingSlot == ClothingSlot.Hat ? CharacterPartGroup.Hat : item.clothingSlot == ClothingSlot.Shirt ? CharacterPartGroup.Shirt : item.clothingSlot == ClothingSlot.Vest ? CharacterPartGroup.Vest : CharacterPartGroup.Pants;
                bool whole = CharacterLibrary.Has(group, item.wornStyle);
                if (group == CharacterPartGroup.Shirt) whole &= CharacterLibrary.Has(group, item.wornStyle + CharacterGarments.covered) && CharacterLibrary.Has(CharacterPartGroup.ViewCuffRight, item.wornStyle) && CharacterLibrary.Has(CharacterPartGroup.ViewCuffLeft, item.wornStyle);
                if (group == CharacterPartGroup.Pants) whole &= CharacterLibrary.Has(group, item.wornStyle + CharacterGarments.covered) && CharacterLibrary.Has(CharacterPartGroup.Shoes, item.wornStyle);
                Check(pilot, whole && item.icon != null && item.mesh != null, $"{id}: {item.rarity}, {item.armor}% de proteção, passivas {string.Join(" ", item.effects.Select(effect => effect.stat + " " + effect.value))}, estilo {item.wornStyle}, ícone e modelo");
            }
        }

        static void Loot(AutoPilot pilot)
        {
            int wrong = 0;
            foreach (LootTable table in Game.data.lootTables)
            {
                float total = table.entries.Sum(entry => entry.weight);
                float crown = table.entries.Where(entry => entry.item != null && nadir.Contains(entry.item.id)).Sum(entry => entry.weight);
                float steel = table.entries.Where(entry => entry.item != null && knight.Contains(entry.item.id)).Sum(entry => entry.weight);
                if (crown <= 0f && steel <= 0f) continue;
                string[] allowed = crown > 0f ? nadirTables : knightTables;
                bool ok = allowed.Any(kind => table.id.EndsWith("_" + kind, StringComparison.Ordinal)) && (crown > 0f || table.id.StartsWith(CavernMap.id, StringComparison.Ordinal));
                if (!ok) wrong++;
                float rolls = (table.rolls.x + table.rolls.y) * 0.5f;
                pilot.Note($"      {table.id}: {(1f - Mathf.Pow(1f - (crown + steel) / total, rolls)) * 100f:0.0}% por caixa de vir alguma peça{(ok ? string.Empty : " ONDE NÃO PODIA")}");
            }
            int sold = Game.data.shops.Sum(shop => knight.Concat(nadir).Count(id => shop.Sells(Game.items.Find(id))));
            Check(pilot, wrong == 0 && sold == 0, $"{wrong} tabelas erradas, {sold} em loja");
        }

        static void Dress(CharacterModel model, IEnumerable<string> ids)
        {
            foreach (EquipSlot slot in slots)
            {
                ItemDefinition worn = null;
                foreach (string id in ids)
                {
                    ItemDefinition item = Game.items.Find(id);
                    if (item != null && ItemRules.SlotFor(item.clothingSlot) == slot) worn = item;
                }
                model.SetClothing(slot, worn);
            }
        }

        static CharacterProfile Body(int body, bool feminine)
        {
            CharacterProfile look = CharacterProfile.Default();
            look[Trait.Body] = (byte)body;
            if (!feminine) return look;
            look[Trait.Silhouette] = CharacterSilhouette.feminine;
            look[Trait.Hair] = 36;
            return CharacterSilhouette.Suited(look, CharacterSilhouette.masculine);
        }

        static IEnumerator Sheet(AutoPilot pilot, string name, int width, int height, int columns, List<CharacterPortraits.Request> cells)
        {
            UiRoot ui = UnityEngine.Object.FindAnyObjectByType<UiRoot>();
            CharacterPortraits studio = CharacterPortraits.Create(ui != null ? ui.previewPrefab : null);
            if (studio == null) yield break;
            foreach (CharacterPortraits.Request cell in cells)
            {
                cell.target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
                studio.Ask(cell);
            }
            yield return null;
            while (studio.isBusy) yield return null;
            int rows = (cells.Count + columns - 1) / columns;
            var image = new Texture2D(width * columns, height * rows, TextureFormat.RGB24, false);
            RenderTexture active = RenderTexture.active;
            for (int i = 0; i < cells.Count; i++)
            {
                RenderTexture.active = cells[i].target;
                image.ReadPixels(new Rect(0, 0, width, height), i % columns * width, (rows - 1 - i / columns) * height);
                RenderTexture.active = null;
                cells[i].target.Release();
            }
            RenderTexture.active = active;
            File.WriteAllBytes(Path.Combine(pilot.shotFolder, name + ".png"), image.EncodeToPNG());
            UnityEngine.Object.Destroy(image);
            UnityEngine.Object.Destroy(studio.gameObject);
        }

        static CharacterPortraits.Request Cell(CharacterProfile look, float yaw, params string[] ids) => new CharacterPortraits.Request { profile = look, frame = new PortraitFrame(yaw, 6f, 0f, 1.1f, 2.55f), dress = model => Dress(model, ids) };

        static IEnumerator Sheets(AutoPilot pilot)
        {
            var cells = new List<CharacterPortraits.Request>();
            foreach (string[] set in new[] { knight, nadir })
            {
                foreach (float yaw in new[] { 0f, 28f, 90f, 180f }) cells.Add(Cell(Body(0, false), yaw, set));
                cells.Add(Cell(Body(0, false), 215f, set.Append("mochila_militar").ToArray()));
                cells.Add(Cell(Body(0, false), 100f, set.Append("mochila_viagem").ToArray()));
            }
            yield return Sheet(pilot, "conjuntos", 400, 560, 6, cells);
            cells.Clear();
            foreach (string[] set in new[] { knight, nadir })
            {
                foreach ((int body, bool woman, float yaw) in new[] { (0, true, 24f), (6, true, 60f), (6, true, 200f), (4, false, 24f), (3, false, 200f), (1, false, 60f) }) cells.Add(Cell(Body(body, woman), yaw, set));
            }
            yield return Sheet(pilot, "corpos", 400, 560, 6, cells);
            cells.Clear();
            cells.Add(Cell(Body(0, false), 24f, "elmo_cavaleiro", "jaqueta", "calca_jeans"));
            cells.Add(Cell(Body(0, false), 24f, "cota_cavaleiro", "calca_jeans", "gorro"));
            cells.Add(Cell(Body(0, false), 24f, "peitoral_cavaleiro", "camiseta", "bermuda"));
            cells.Add(Cell(Body(0, false), 24f, "grevas_cavaleiro", "moletom", "bone"));
            cells.Add(Cell(Body(0, false), 24f, "cota_cavaleiro", "colete_pesado", "grevas_nadir"));
            cells.Add(Cell(Body(6, true), 24f, "peitoral_cavaleiro", "manto_nadir", "calca_cargo"));
            cells.Add(Cell(Body(0, false), 24f, "elmo_nadir", "terno", "calca_social"));
            cells.Add(Cell(Body(0, false), 204f, "manto_nadir", "calca_cargo"));
            cells.Add(Cell(Body(0, false), 24f, "couraca_nadir", "camiseta", "calca_jeans"));
            cells.Add(Cell(Body(0, false), 24f, "couraca_nadir", "cota_cavaleiro", "grevas_cavaleiro", "mascara_gas"));
            cells.Add(Cell(Body(0, false), 24f, "grevas_nadir"));
            cells.Add(Cell(Body(0, false), 24f, "elmo_cavaleiro", "mascara_gas", "oculos_sol", "colete_tatico", "blusa_combate", "calca_combate"));
            yield return Sheet(pilot, "misturas", 400, 560, 6, cells);
        }

        static IEnumerator Equip(AutoPilot pilot, PlayerAgent player, IEnumerable<string> ids)
        {
            player.inventory.ServerClear();
            yield return new WaitForSeconds(0.4f);
            foreach (string id in ids)
            {
                DebugCheats.Give(player, id, 1);
                yield return new WaitForSeconds(0.15f);
                pilot.EquipAll(player);
                yield return new WaitForSeconds(0.15f);
            }
            yield return new WaitForSeconds(0.4f);
            while (!player.model.lookReady || player.model.lookBusy) yield return null;
        }

        static string Sums(PlayerAgent player) => string.Join(" ", new[] { StatId.DamageReductionPercent, StatId.MaxHealth, StatId.ThornsPercent, StatId.MoveSpeedPercent, StatId.ReloadSpeedPercent, StatId.HealthRegen, StatId.DamagePercent, StatId.MagicDamagePercent, StatId.MagicEnergyPercent }.Select(stat => stat + "=" + player.stats.Get(stat).ToString("0.#")));

        static IEnumerator Stats(AutoPilot pilot, PlayerAgent player)
        {
            yield return Equip(pilot, player, new string[0]);
            float life = player.stats.Get(StatId.MaxHealth);
            pilot.Note("      sem roupa: " + Sums(player));
            yield return Equip(pilot, player, knight.Take(2));
            Check(pilot, Near(player, StatId.DamageReductionPercent, 25f) && Near(player, StatId.ThornsPercent, 10f) && Near(player, StatId.MaxHealth, life), "cavaleiro, 2 peças: " + Sums(player));
            yield return Equip(pilot, player, knight);
            Check(pilot, Near(player, StatId.DamageReductionPercent, 63f) && Near(player, StatId.ThornsPercent, 20f) && Near(player, StatId.MaxHealth, life + 20f) && Near(player, StatId.MoveSpeedPercent, -5f), "cavaleiro, 4 peças: " + Sums(player));
            yield return Equip(pilot, player, nadir.Take(2));
            Check(pilot, Near(player, StatId.DamageReductionPercent, 28f) && Near(player, StatId.HealthRegen, 1f) && Near(player, StatId.ReloadSpeedPercent, 12f) && Near(player, StatId.MagicDamagePercent, 15f), "nadir, 2 peças: " + Sums(player));
            yield return Equip(pilot, player, nadir);
            Check(pilot, Near(player, StatId.DamageReductionPercent, 72f) && Near(player, StatId.DamagePercent, 10f) && Near(player, StatId.MagicDamagePercent, 25f) && Near(player, StatId.MagicEnergyPercent, 15f) && Near(player, StatId.MaxHealth, life + 40f) && Near(player, StatId.MoveSpeedPercent, 5f), "nadir, 4 peças: " + Sums(player));
            Game.ui.OpenInventory();
            foreach (string id in knight) DebugCheats.Give(player, id, 1);
            yield return new WaitForSeconds(1.4f);
            pilot.Shot("inventario");
            yield return new WaitForSeconds(0.3f);
            Game.ui.CloseAll();
        }

        static bool Near(PlayerAgent player, StatId stat, float value) => Mathf.Abs(player.stats.Get(stat) - value) < 0.05f;

        static void Frame(AutoPilot pilot, PlayerAgent player, string name, Vector3 offset, float height, float lens = 40f)
        {
            Transform body = player.transform;
            pilot.DroneShot(name, body.TransformPoint(offset), body.position + Vector3.up * height, lens, 700f);
        }

        static IEnumerator Poses(AutoPilot pilot, PlayerAgent player, string[] set, string tag)
        {
            yield return Equip(pilot, player, set.Append("fuzil_ak"));
            if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            yield return new WaitForSeconds(0.6f);
            GameInput.SimulatePress(GameButton.Hotbar1);
            yield return new WaitForSeconds(1.2f);
            pilot.Shot(tag + "_1a_fuzil");
            yield return new WaitForSeconds(0.2f);
            GameInput.SimulatePress(GameButton.Hotbar1);
            yield return new WaitForSeconds(0.9f);
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return new WaitForSeconds(0.16f);
            pilot.Shot(tag + "_1a_mao");
            yield return new WaitForSeconds(0.3f);
            GameInput.SimulatePress(GameButton.Hotbar1);
            GameInput.SimulatePress(GameButton.Perspective);
            yield return new WaitForSeconds(1f);
            Frame(pilot, player, tag + "_fuzil", new Vector3(-1.3f, 1.5f, 2.6f), 1.1f);
            GameInput.simulatedAim = true;
            yield return new WaitForSeconds(0.8f);
            Frame(pilot, player, tag + "_mira", new Vector3(1.8f, 1.5f, 2.2f), 1.1f);
            GameInput.simulatedAim = false;
            GameInput.simulatedCrouch = true;
            yield return new WaitForSeconds(0.9f);
            Frame(pilot, player, tag + "_agachado", new Vector3(-1.7f, 1.2f, 2.2f), 0.8f);
            Frame(pilot, player, tag + "_agachado_costas", new Vector3(1.6f, 1.5f, -2.3f), 0.8f);
            GameInput.simulatedCrouch = false;
            yield return new WaitForSeconds(0.5f);
            foreach (bool fast in new[] { false, true })
            {
                for (float until = Time.time + 1f; Time.time < until;)
                {
                    GameInput.simulatedMove = Vector2.up;
                    GameInput.simulatedSprint = fast;
                    yield return null;
                }
                Frame(pilot, player, tag + (fast ? "_correndo" : "_andando"), new Vector3(2.7f, 1.3f, 1.3f), 1.05f);
                Frame(pilot, player, tag + (fast ? "_correndo_costas" : "_andando_costas"), new Vector3(1.7f, 1.6f, -2.6f), 1.05f);
            }
            GameInput.simulatedMove = Vector2.zero;
            GameInput.simulatedSprint = false;
            yield return new WaitForSeconds(0.6f);
            foreach (float away in new[] { 12f, 40f }) Frame(pilot, player, tag + "_longe_" + away.ToString("00"), new Vector3(away * 0.35f, 1.6f, away), 1.1f, away > 20f ? 14f : 30f);
        }

        static bool Ground(Vector3 point, out Vector3 foot)
        {
            bool found = Physics.Raycast(point + Vector3.up * 12f, Vector3.down, out RaycastHit hit, 40f, Layers.groundMask, QueryTriggerInteraction.Ignore);
            foot = hit.point;
            return found;
        }

        static IEnumerator Scene(AutoPilot pilot, PlayerAgent player)
        {
            string wanted = Argument("-lugar85");
            if (wanted.Length == 0) wanted = "cidadela";
            pilot.Note("      lugares: " + string.Join(", ", AbismoPlaces.stands.Select(one => one.id + (one.set != null ? " " + one.set.gates.Length : " sem peça"))));
            yield return Equip(pilot, player, nadir);
            if (!player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            UiRoot ui = UnityEngine.Object.FindAnyObjectByType<UiRoot>();
            int index = 0;
            foreach (AbismoStand stand in AbismoPlaces.stands.Where(one => one.set != null && wanted.Split(',').Any(name => one.id.Contains(name))).ToArray())
            {
                Renderer[] shapes = stand.set.GetComponentsInChildren<Renderer>();
                float reach = shapes.Length > 0 ? shapes.Max(shape => Mathf.Max(Mathf.Abs(stand.Local(shape.bounds.center).x), Mathf.Abs(stand.Local(shape.bounds.center).z))) : 20f;
                for (int side = 0; side < (Argument("-lado85") == "todos" ? 4 : 1); side++)
                {
                    Quaternion turn = Quaternion.Euler(0f, stand.yaw + side * 90f, 0f);
                    Vector3 foot = stand.position + turn * new Vector3(0f, 0f, Mathf.Min(reach, 60f) + 9f);
                    if (!Ground(foot, out foot)) continue;
                    player.ServerTeleport(foot + turn * new Vector3(0.8f, 1f, 0f), turn.eulerAngles.y);
                    yield return new WaitForSeconds(4f);
                    if (!Ground(player.transform.position - turn * new Vector3(1.7f, 0f, 0f), out Vector3 beside)) continue;
                    GameObject doll = UnityEngine.Object.Instantiate(ui.previewPrefab, beside, turn * Quaternion.Euler(0f, 10f, 0f));
                    var model = doll.GetComponentInChildren<CharacterModel>();
                    Dress(model, knight);
                    foreach (Transform piece in doll.GetComponentsInChildren<Transform>(true)) piece.gameObject.layer = player.model.gameObject.layer;
                    yield return new WaitForSeconds(1.2f);
                    Vector3 middle = (beside + player.transform.position) * 0.5f;
                    string name = "cena_" + index + "_" + stand.id;
                    pilot.DroneShot(name + "_perto", middle + turn * new Vector3(0.5f, 0.75f, 3.5f), middle + Vector3.up * 1.3f, 50f, 900f);
                    pilot.DroneShot(name + "_larga", middle + turn * new Vector3(-0.5f, 0.35f, 4.1f), middle + Vector3.up * 2.1f, 62f, 900f);
                    pilot.DroneShot(name + "_costas", middle + turn * new Vector3(1.4f, 1.8f, -4.2f), middle + Vector3.up * 1.2f, 46f, 900f);
                    yield return null;
                    yield return null;
                    UnityEngine.Object.Destroy(doll);
                    index++;
                }
            }
            Check(pilot, index > 0, index + " cenas");
        }
    }
}
