using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot76CORPO
    {
        const string mode = "roupas76";

        static readonly (string id, ClothingSlot slot, int style, Swatch tint)[] garments =
        {
            ("camiseta", ClothingSlot.Shirt, 0, Swatch.ClothYellow),
            ("jaqueta", ClothingSlot.Shirt, 1, Swatch.Leather),
            ("moletom", ClothingSlot.Shirt, 2, Swatch.ClothGray),
            ("blusa_combate", ClothingSlot.Shirt, 3, Swatch.OliveDark),
            ("casaco_ladrao", ClothingSlot.Shirt, 4, Swatch.ClothBlack),
            ("camisa_xadrez", ClothingSlot.Shirt, 5, Swatch.ClothRed),
            ("camisa_florida", ClothingSlot.Shirt, 6, Swatch.AirlinerTeal),
            ("regata", ClothingSlot.Shirt, 7, Swatch.ClothWhite),
            ("terno", ClothingSlot.Shirt, 8, Swatch.SteelGrayDark),
            ("macacao", ClothingSlot.Shirt, 9, Swatch.RoofBlue),
            ("casaco_inverno", ClothingSlot.Shirt, 10, Swatch.HullRed),
            ("poncho", ClothingSlot.Shirt, 11, Swatch.ClothBrown),
            ("calca_jeans", ClothingSlot.Pants, 0, Swatch.Denim),
            ("bermuda", ClothingSlot.Pants, 1, Swatch.ClothBlue),
            ("calca_cargo", ClothingSlot.Pants, 2, Swatch.ClothKhaki),
            ("calca_combate", ClothingSlot.Pants, 3, Swatch.OliveDark),
            ("calca_larga", ClothingSlot.Pants, 4, Swatch.SteelGrayDark),
            ("calca_social", ClothingSlot.Pants, 5, Swatch.SteelGrayDark),
            ("calca_macacao", ClothingSlot.Pants, 6, Swatch.RoofBlue),
            ("calca_moletom", ClothingSlot.Pants, 7, Swatch.ClothGray),
            ("kilt", ClothingSlot.Pants, 8, Swatch.ClothRed),
            ("colete_tatico", ClothingSlot.Vest, 0, Swatch.ClothOlive),
            ("colete_policia", ClothingSlot.Vest, 1, Swatch.ClothNavy),
            ("colete_pesado", ClothingSlot.Vest, 2, Swatch.ClothBlack),
            ("bolsa_ladrao", ClothingSlot.Vest, 3, Swatch.ClothBrown),
            ("colete_cacador", ClothingSlot.Vest, 4, Swatch.ClothKhaki),
            ("colete_salva_vidas", ClothingSlot.Vest, 5, Swatch.ClothOrange)
        };

        static readonly string[][] outfits =
        {
            new[] { "blusa_combate", "calca_combate", "colete_pesado", "capacete", "mochila_militar" },
            new[] { "casaco_ladrao", "calca_larga", "bolsa_ladrao", "bandana", "gorro" },
            new[] { "camisa_xadrez", "calca_jeans", "colete_cacador", "chapeu_cowboy", "mochila_pequena" },
            new[] { "camisa_florida", "bermuda", "oculos_sol", "mochila_pequena" },
            new[] { "terno", "calca_social", "mochila_militar" },
            new[] { "macacao", "calca_macacao", "bone", "mochila_viagem" },
            new[] { "casaco_inverno", "calca_moletom", "ushanka", "mochila_viagem" },
            new[] { "poncho", "kilt", "mochila_pequena" },
            new[] { "regata", "calca_moletom", "colete_salva_vidas" },
            new[] { "moletom", "calca_cargo", "colete_policia", "mochila_militar" },
            new[] { "jaqueta", "calca_jeans", "colete_tatico", "mochila_viagem" },
            new[] { "camiseta", "calca_jeans", "mochila_pequena" }
        };

        static readonly EquipSlot[] slots = { EquipSlot.Hat, EquipSlot.Glasses, EquipSlot.Mask, EquipSlot.Shirt, EquipSlot.Vest, EquipSlot.Backpack, EquipSlot.Pants };
        static readonly Dictionary<string, ItemDefinition> made = new Dictionary<string, ItemDefinition>();

        public static void Register() => AutoPilot.RegisterMode(mode, (pilot, player, t) => { if (t > 1f && pilot.Once(mode)) pilot.StartCoroutine(Run(pilot, player)); });

        static string Argument(string key)
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, key);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : string.Empty;
        }

        static ItemDefinition Item(string id)
        {
            ItemDefinition item = Game.items.Find(id);
            if (item != null && item.isClothing) return item;
            if (made.TryGetValue(id, out item) && item != null) return item;
            foreach (var garment in garments)
            {
                if (garment.id != id) continue;
                item = ScriptableObject.CreateInstance<ItemDefinition>();
                item.id = id;
                item.category = ItemCategory.Clothing;
                item.clothingSlot = garment.slot;
                item.wornStyle = garment.style;
                item.tint = Palette.ColorOf(garment.tint);
                made[id] = item;
                return item;
            }
            return null;
        }

        static void Dress(CharacterModel model, params string[] ids)
        {
            foreach (EquipSlot slot in slots)
            {
                ItemDefinition worn = null;
                foreach (string id in ids)
                {
                    ItemDefinition item = Item(id);
                    if (item != null && ItemRules.SlotFor(item.clothingSlot) == slot) worn = item;
                }
                model.SetClothing(slot, worn);
            }
        }

        static IEnumerator Run(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            string parts = Argument("-" + mode);
            string trial = Argument("-roupasProva");
            CharacterLibrary.Load(player.model.library);
            if (File.Exists(trial)) CharacterLibrary.Load(File.ReadAllBytes(trial));
            Census(pilot);
            if (parts.Contains("folha")) yield return Pieces(pilot);
            if (parts.Contains("conjuntos")) yield return Bodies(pilot);
            if (parts.Contains("poses")) yield return Poses(pilot, player);
            if (parts.Contains("gente")) yield return People(pilot, player);
            if (parts.Contains("itens")) yield return Items(pilot, player);
            if (parts.Contains("saque")) Loot(pilot);
            if (parts.Contains("longe")) yield return Far(pilot, player);
            pilot.Leave();
        }

        static void Census(AutoPilot pilot)
        {
            int missing = 0;
            foreach (var garment in garments)
            {
                CharacterPartGroup group = garment.slot == ClothingSlot.Shirt ? CharacterPartGroup.Shirt : garment.slot == ClothingSlot.Pants ? CharacterPartGroup.Pants : CharacterPartGroup.Vest;
                bool whole = CharacterLibrary.Find(group, garment.style) != null && (group == CharacterPartGroup.Vest || CharacterLibrary.Find(group, garment.style + CharacterGarments.covered) != null);
                bool sleeved = group != CharacterPartGroup.Shirt || CharacterGarments.ShowsWrist(garment.style) || CharacterLibrary.Find(CharacterPartGroup.ViewCuffRight, garment.style) != null;
                if (!whole || !sleeved) missing++;
            }
            int real = 0;
            foreach (var garment in garments)
            {
                ItemDefinition item = Game.items.Find(garment.id);
                if (item != null && item.isClothing && item.wornStyle == garment.style && item.clothingSlot == garment.slot && item.icon != null && item.mesh != null) real++;
            }
            pilot.Note((missing == 0 ? "OK " : "FALHA ") + $"{garments.Length} roupas na biblioteca, {missing} sem modelo");
            pilot.Note((real == garments.Length ? "OK " : "FALHA ") + $"{real} de {garments.Length} existem como item com ícone e modelo");
            var profile = CharacterProfile.Default();
            var assembly = new CharacterAssembly();
            foreach (string[] outfit in outfits)
            {
                CharacterWear wear = CharacterWear.None();
                foreach (string id in outfit)
                {
                    ItemDefinition item = Item(id);
                    if (item == null) continue;
                    if (item.clothingSlot == ClothingSlot.Shirt) wear.shirt = item.wornStyle;
                    if (item.clothingSlot == ClothingSlot.Pants) wear.pants = item.wornStyle;
                    if (item.clothingSlot == ClothingSlot.Vest) wear.vest = item.wornStyle;
                }
                var watch = System.Diagnostics.Stopwatch.StartNew();
                assembly.Build(profile, wear, null);
                double mesh = watch.Elapsed.TotalMilliseconds;
                watch.Restart();
                CharacterPaint.Paint(new Color32[1024 * 768], 1024, 768, profile, wear);
                pilot.Note($"{outfit[0]} e {outfit[1]}: {assembly.vertexCount} vértices, {assembly.indexCount / 3} triângulos, malha {mesh:0.0} ms, pintura {watch.Elapsed.TotalMilliseconds:0.0} ms");
            }
            assembly.Release();
        }

        static IEnumerator Sheet(AutoPilot pilot, string name, int width, int height, int columns, List<CharacterPortraits.Request> cells)
        {
            UiRoot ui = UnityEngine.Object.FindAnyObjectByType<UiRoot>();
            CharacterPortraits studio = CharacterPortraits.Create(ui != null ? ui.previewPrefab : null);
            if (studio == null) yield break;
            foreach (CharacterPortraits.Request cell in cells)
            {
                cell.target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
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

        static IEnumerator Pieces(AutoPilot pilot)
        {
            var cells = new List<CharacterPortraits.Request>();
            foreach (var garment in garments)
            {
                string id = garment.id;
                foreach (float yaw in new[] { 24f, 90f, 204f })
                {
                    PortraitFrame frame = garment.slot == ClothingSlot.Pants ? new PortraitFrame(yaw, 5f, 0f, 0.5f, 1.16f) : new PortraitFrame(yaw, 5f, 0f, 1.09f, 1.16f);
                    cells.Add(new CharacterPortraits.Request { profile = CharacterProfile.Default(), frame = frame, dress = model => Dress(model, garment.slot == ClothingSlot.Vest ? new[] { id, "camiseta", "calca_jeans" } : new[] { id }) });
                }
            }
            yield return Sheet(pilot, "pecas", 300, 330, 9, cells);
        }

        static IEnumerator Bodies(AutoPilot pilot)
        {
            var cells = new List<CharacterPortraits.Request>();
            for (int side = 0; side < 2; side++)
            {
                foreach (string[] outfit in outfits) cells.Add(new CharacterPortraits.Request { profile = CharacterProfile.Default(), frame = new PortraitFrame(side == 0 ? 24f : 205f, 5f, 0f, 0.98f, 2.2f), dress = model => Dress(model, outfit) });
            }
            yield return Sheet(pilot, "conjuntos", 330, 560, 12, cells);
            cells.Clear();
            foreach (int index in new[] { 0, 1, 2, 3, 4, 6, 7 })
            {
                for (int body = 1; body < CharacterTraits.CountOf(Trait.Body); body++)
                {
                    CharacterProfile profile = CharacterProfile.Default();
                    profile[Trait.Body] = (byte)body;
                    string[] outfit = outfits[index];
                    cells.Add(new CharacterPortraits.Request { profile = profile, frame = new PortraitFrame(body % 2 == 0 ? 60f : 24f, 5f, 0f, 0.98f, 2.2f), dress = model => Dress(model, outfit) });
                }
            }
            yield return Sheet(pilot, "corpos", 330, 560, 12, cells);
        }

        static IEnumerator Settled(PlayerAgent player)
        {
            yield return null;
            yield return null;
            while (!player.model.lookReady || player.model.lookBusy) yield return null;
        }

        static void Frame(AutoPilot pilot, PlayerAgent player, string name, Vector3 offset, float height, float lens = 38f)
        {
            Transform body = player.transform;
            pilot.DroneShot(name, body.TransformPoint(offset), body.position + Vector3.up * height, lens, 600f);
        }

        static IEnumerator Equip(AutoPilot pilot, PlayerAgent player, string[] ids)
        {
            player.inventory.ServerClear();
            yield return new WaitForSeconds(0.3f);
            DebugCheats.Give(player, "fuzil_ak", 1);
            foreach (string id in ids)
            {
                DebugCheats.Give(player, id, 1);
                yield return new WaitForSeconds(0.15f);
                pilot.EquipAll(player);
                yield return new WaitForSeconds(0.15f);
            }
            yield return Settled(player);
        }

        static IEnumerator Poses(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 spot = player.transform.position;
            foreach (int index in new[] { 0, 2, 3, 7, 4 })
            {
                string tag = "p" + index + "_";
                player.ServerTeleport(spot, 0f);
                yield return Equip(pilot, player, outfits[index]);
                if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
                yield return new WaitForSeconds(0.6f);
                pilot.Shot(tag + "primeira_punhos");
                yield return new WaitForSeconds(0.2f);
                GameInput.SimulatePress(GameButton.Hotbar1);
                yield return new WaitForSeconds(1.2f);
                pilot.Shot(tag + "primeira");
                yield return new WaitForSeconds(0.2f);
                GameInput.SimulatePress(GameButton.Perspective);
                yield return new WaitForSeconds(0.6f);
                GameInput.simulatedAim = true;
                yield return new WaitForSeconds(0.8f);
                Frame(pilot, player, tag + "mira", new Vector3(1.5f, 1.35f, 1.9f), 0.95f);
                GameInput.simulatedAim = false;
                GameInput.simulatedCrouch = true;
                yield return new WaitForSeconds(0.9f);
                Frame(pilot, player, tag + "agachado", new Vector3(-1.5f, 1.1f, 1.8f), 0.7f);
                GameInput.simulatedCrouch = false;
                yield return new WaitForSeconds(0.4f);
                for (float until = Time.time + 1.1f; Time.time < until;)
                {
                    GameInput.simulatedMove = Vector2.up;
                    GameInput.simulatedSprint = true;
                    yield return null;
                }
                Frame(pilot, player, tag + "corrida", new Vector3(2.2f, 1.2f, 1.1f), 0.9f);
                GameInput.simulatedMove = Vector2.zero;
                GameInput.simulatedSprint = false;
                yield return new WaitForSeconds(0.3f);
                GameInput.SimulatePress(GameButton.Prone);
                yield return new WaitForSeconds(1.1f);
                Frame(pilot, player, tag + "deitado", new Vector3(1.9f, 1.5f, 0.3f), 0.2f);
                GameInput.SimulatePress(GameButton.Prone);
                yield return new WaitForSeconds(0.7f);
                Vehicle car = VehicleSystem.instance != null ? VehicleSystem.instance.Spawn("jipe", spot + new Vector3(5f, 0.8f, 0f), Quaternion.identity, Swatch.ClothOlive) : null;
                if (car != null)
                {
                    car.ServerSetup(car.maxHealth, car.tankLiters);
                    yield return new WaitForSeconds(0.8f);
                    player.seat.ServerEnter(car, 0);
                    yield return new WaitForSeconds(1f);
                    Transform seat = car.seats[0].anchor;
                    pilot.DroneShot(tag + "sentado", seat.TransformPoint(new Vector3(-1.3f, 0.9f, 1.2f)), seat.TransformPoint(new Vector3(0f, 0.3f, 0.1f)), 40f, 500f);
                    player.seat.ServerLeave(car.CurrentPose());
                    yield return new WaitForSeconds(0.5f);
                    car.NetworkObject.Despawn(true);
                }
            }
        }

        static void Loot(AutoPilot pilot)
        {
            int lost = 0;
            foreach (var garment in garments)
            {
                int tables = 0;
                float best = 0f;
                string place = "nenhum lugar";
                foreach (LootTable table in Game.data.lootTables)
                {
                    float total = 0f;
                    float mine = 0f;
                    foreach (LootEntry entry in table.entries)
                    {
                        total += entry.weight;
                        if (entry.item != null && entry.item.id == garment.id) mine += entry.weight;
                    }
                    if (mine <= 0f) continue;
                    tables++;
                    if (mine / total <= best) continue;
                    best = mine / total;
                    place = table.id;
                }
                int shops = 0;
                foreach (ShopCatalog shop in Game.data.shops) if (shop.Sells(Game.items.Find(garment.id))) shops++;
                if (tables == 0) lost++;
                pilot.Note($"{garment.id}: {tables} tabelas, melhor {best * 100f:0.0}% em {place}, {shops} lojas");
            }
            pilot.Note((lost == 0 ? "OK " : "FALHA ") + $"{lost} roupas sem lugar para achar");
        }

        static IEnumerator Far(AutoPilot pilot, PlayerAgent player)
        {
            if (!player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            foreach (int index in new[] { 0, 2, 3 })
            {
                yield return Equip(pilot, player, outfits[index]);
                yield return new WaitForSeconds(0.4f);
                foreach (float away in new[] { 6f, 14f, 30f, 60f }) Frame(pilot, player, $"longe_{index}_{away:00}", new Vector3(away * 0.35f, 1.4f, away), 0.95f, Mathf.Atan(1.3f / away) * 2f * Mathf.Rad2Deg);
            }
        }

        static IEnumerator Items(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 spot = player.transform.position;
            for (int i = 0; i < garments.Length; i++)
            {
                ItemDefinition item = Game.items.Find(garments[i].id);
                if (item == null) continue;
                WorldItem.ServerSpawn(new ItemStack(Game.items.IndexOf(item), 1), spot + new Vector3((i % 9 - 4) * 0.75f, 0.4f, 2.2f + i / 9 * 0.8f));
            }
            yield return new WaitForSeconds(2f);
            pilot.DroneShot("itens_chao", spot + new Vector3(0f, 3.6f, 0.4f), spot + new Vector3(0f, 0f, 3f), 58f, 400f);
            pilot.DroneShot("itens_chao_perto", spot + new Vector3(-1.5f, 1.6f, 1f), spot + new Vector3(-1.5f, 0f, 2.6f), 50f, 400f);
            foreach (string[] set in new[] { new[] { "casaco_ladrao", "calca_larga", "bolsa_ladrao", "mochila_viagem" }, new[] { "blusa_combate", "calca_combate", "colete_pesado", "capacete" } })
            {
                yield return Equip(pilot, player, set);
                foreach (var garment in garments) DebugCheats.Give(player, garment.id, 1);
                yield return new WaitForSeconds(0.8f);
                yield return Settled(player);
                pilot.Note($"{set[0]}: proteção {player.stats.Get(StatId.DamageReductionPercent):0}%");
                Game.ui.OpenInventory();
                yield return new WaitForSeconds(1.2f);
                pilot.Shot("inventario_" + set[0]);
                yield return new WaitForSeconds(0.3f);
                Game.ui.CloseAll();
                yield return new WaitForSeconds(0.3f);
            }
        }

        static IEnumerator People(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 spot = player.transform.position;
            foreach (string id in new[] { "bandido", "bandido", "policial", "cacador", "cacador", "pirata", "pirata" })
            {
                Enemy enemy = Game.enemies.ServerSpawn(id, spot + new Vector3(0f, 0.3f, 7f), 1f);
                if (enemy == null) continue;
                enemy.moveSpeed = enemy.aggroRange = 0f;
                yield return new WaitForSeconds(1.4f);
                Transform foe = enemy.transform;
                string name = "g_" + id + "_" + Time.frameCount;
                pilot.DroneShot(name, foe.TransformPoint(new Vector3(0.9f, 1.4f, 2f)), foe.position + Vector3.up, 40f, 500f);
                pilot.DroneShot(name + "_costas", foe.TransformPoint(new Vector3(-1.2f, 1.5f, -1.9f)), foe.position + Vector3.up, 40f, 500f);
                enemy.NetworkObject.Despawn(true);
                yield return null;
            }
        }
    }
}
