using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot77SISTEMA
    {
        static readonly string[] shirts = { null, "camiseta", "jaqueta", "camisa_xadrez", "moletom" };
        static readonly string[] legs = { null, "calca_jeans", "bermuda", "calca_cargo" };
        static readonly EquipSlot[] slots = { EquipSlot.Hat, EquipSlot.Glasses, EquipSlot.Mask, EquipSlot.Shirt, EquipSlot.Vest, EquipSlot.Backpack, EquipSlot.Pants };

        public static void Register()
        {
            AutoPilot.RegisterMode("pecas77", (pilot, player, t) => { if (t > 1.5f && pilot.Once("pecas77")) pilot.StartCoroutine(Run(pilot, player)); });
        }

        static void Check(AutoPilot pilot, bool ok, string text) => pilot.Note((ok ? "OK    " : "FALHA ") + text);

        static string Argument(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            int at = Array.IndexOf(args, name);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : null;
        }

        public static void LoadPieces()
        {
            string file = Argument("-pecas");
            if (file != null) CharacterLibrary.Load(File.ReadAllBytes(file));
        }

        static CharacterProfile Look(int top, int jacket, int pants, int shoes, int body = 0, int topColor = 0, int jacketColor = 0, int pantsColor = 0, int shoesColor = 0)
        {
            CharacterProfile look = Plain();
            look[Trait.Body] = (byte)body;
            look[Trait.CosmeticTop] = (byte)top;
            look[Trait.CosmeticJacket] = (byte)jacket;
            look[Trait.CosmeticPants] = (byte)pants;
            look[Trait.CosmeticShoes] = (byte)shoes;
            look[Trait.TopColor] = (byte)topColor;
            look[Trait.JacketColor] = (byte)jacketColor;
            look[Trait.PantsColor] = (byte)pantsColor;
            look[Trait.ShoesColor] = (byte)shoesColor;
            return look;
        }

        static int Seen(CharacterAssembly body, int slot)
        {
            int found = 0;
            for (int k = 0; k < 3; k++)
            {
                Vector2 uv = CharacterLook.Uv(slot + k);
                for (int i = 0; i < body.vertexCount; i++) if ((body.uvs[i] - uv).sqrMagnitude < 1e-7f) found++;
            }
            return found;
        }

        static void Sample(AutoPilot pilot, int count)
        {
            _ = CosmeticLibrary.instance;
            var random = new System.Random(77);
            var body = new CharacterAssembly();
            var pixels = new Color32[CharacterTailor.PixelCount(512)];
            int failed = 0;
            int lost = 0;
            int most = 0;
            string first = null;
            for (int i = 0; i < count; i++)
            {
                int Any(Trait trait) => random.NextDouble() < 0.25 ? 0 : random.Next(CharacterTraits.CountOf(trait));
                int Real(int total) => random.NextDouble() < 0.3 ? -1 : random.Next(total);
                CharacterProfile look = CharacterProfile.RandomStyle(random);
                foreach (CosmeticSlot slot in Cosmetics.shown) look[Cosmetics.TraitOf(slot)] = (byte)Any(Cosmetics.TraitOf(slot));
                CharacterWear wear = CharacterWear.None();
                wear.shirt = Real(CharacterGarments.shirtCount);
                wear.pants = Real(CharacterGarments.pantsCount);
                wear.vest = Real(CharacterGarments.vestCount);
                wear.backpack = Real(CharacterHeadgear.packCount);
                wear.hat = Real(CharacterHeadgear.hatCount);
                wear.mask = Real(CharacterHeadgear.maskCount);
                try
                {
                    body.Build(look, wear, null);
                    most = Mathf.Max(most, body.vertexCount);
                    bool ok = Seen(body, CharacterLook.shirt) > 0 || look[Trait.CosmeticTop] == 0 || !CharacterLibrary.Has(CharacterPartGroup.CosmeticTop, look[Trait.CosmeticTop]);
                    ok &= Seen(body, CharacterLook.jacket) > 0 || !CharacterLibrary.Has(CharacterPartGroup.CosmeticJacket, look[Trait.CosmeticJacket]);
                    ok &= Seen(body, CharacterLook.pants) > 0 || !CharacterLibrary.Has(CharacterPartGroup.CosmeticPants, look[Trait.CosmeticPants]);
                    ok &= Seen(body, CharacterLook.shoes) > 0 || !CharacterLibrary.Has(CharacterPartGroup.CosmeticShoes, look[Trait.CosmeticShoes]);
                    for (int k = 0; k < body.indexCount; k++) ok &= body.indices[k] >= 0 && body.indices[k] < body.vertexCount;
                    if (!ok) lost++;
                    if (!ok && first == null) first = look.Encode() + " camisa " + wear.shirt + " calça " + wear.pants;
                    body.BuildView(look, wear, true);
                    body.BuildView(look, wear, false);
                    if (i % 20 == 0) CharacterPaint.Paint(pixels, 512, 384, look, wear);
                    if (i % 20 == 0) CharacterPaint.PaintView(pixels, 512, 384, look, wear);
                }
                catch (Exception failure)
                {
                    failed++;
                    if (first == null) first = failure.ToString();
                }
            }
            Check(pilot, failed == 0 && lost == 0, $"{count} combinações montadas com roupa de verdade: {failed} exceções, {lost} com peça sumida, até {most} vértices {first}");
        }

        static void Missing(AutoPilot pilot)
        {
            foreach (CosmeticSlot slot in Cosmetics.shown)
            {
                if (!Cosmetics.IsCloth(slot)) continue;
                string none = string.Empty;
                string uncolored = string.Empty;
                string uncut = string.Empty;
                CharacterPartGroup snug = slot == CosmeticSlot.Top ? CharacterPartGroup.CosmeticTopSnug : CharacterPartGroup.CosmeticPantsSnug;
                for (int i = 1; i < CharacterTraits.CountOf(Cosmetics.TraitOf(slot)); i++)
                {
                    if (!CharacterLibrary.Has(CharacterCover.GroupOf(slot), i)) none += " " + i;
                    if (!CosmeticTints.Has(slot, i)) uncolored += " " + i;
                    if ((slot == CosmeticSlot.Top || slot == CosmeticSlot.Pants) && !CharacterLibrary.Has(snug, i)) uncut += " " + i;
                }
                pilot.Note($"      {slot}: sem malha [{none}], sem cor original [{uncolored}], sem versão justa [{uncut}]");
            }
        }

        static Action<CharacterModel> Dress(params string[] ids)
        {
            return model =>
            {
                foreach (EquipSlot slot in slots) model.SetClothing(slot, null);
                foreach (string id in ids)
                {
                    ItemDefinition item = id != null ? Game.items.Find(id) : null;
                    if (item != null) model.SetClothing(ItemRules.SlotFor(item.clothingSlot), item);
                }
            };
        }

        static CharacterProfile Plain()
        {
            CharacterProfile look = CharacterProfile.Default();
            string[] args = Environment.GetCommandLineArgs();
            int at = Array.IndexOf(args, "-pecasSilhueta");
            if (at < 0) return look;
            look[Trait.Silhouette] = CharacterSilhouette.feminine;
            look[Trait.Body] = byte.Parse(args[at + 1]);
            look[Trait.Hair] = 36;
            return CharacterSilhouette.Suited(look, CharacterSilhouette.masculine);
        }

        static IEnumerator Shoot(AutoPilot pilot, CharacterPortraits studio, string name, int columns, int width, int height, List<CharacterPortraits.Request> cells)
        {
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
                UnityEngine.Object.Destroy(cells[i].target);
            }
            RenderTexture.active = active;
            File.WriteAllBytes(Path.Combine(pilot.shotFolder, name + ".png"), image.EncodeToPNG());
            UnityEngine.Object.Destroy(image);
        }

        static CharacterPortraits.Request Cell(CharacterProfile look, float yaw, Action<CharacterModel> dress, float span = 2.2f, float height = 0.96f) => new CharacterPortraits.Request { profile = look, frame = new PortraitFrame(yaw, 6f, 0f, height, span), dress = dress };

        static CharacterProfile Loaded(int i, int effect)
        {
            CharacterProfile look = Look(1 + i % 24, i % 3 == 0 ? 0 : 1 + i % 18, 1 + i % 20, 1 + i % 16, i % 7);
            foreach (CosmeticSlot slot in Cosmetics.rigid)
            {
                look[Cosmetics.TraitOf(slot)] = (byte)(1 + (i * 3 + (int)slot) % (CharacterTraits.CountOf(Cosmetics.TraitOf(slot)) - 1));
                look[Cosmetics.EffectOf(slot)] = (byte)effect;
            }
            return look;
        }

        static IEnumerator Chests(AutoPilot pilot, CharacterPortraits studio)
        {
            var cells = new List<CharacterPortraits.Request>();
            string[][] layers = { new string[0], new[] { "camiseta" }, new[] { "jaqueta" }, new[] { "jaqueta", "colete_tatico" }, new[] { "moletom", "colete_pesado" } };
            for (int row = 0; row < 7; row++)
            {
                for (int i = 1; i <= 12; i++)
                {
                    if (i >= CharacterTraits.CountOf(Trait.CosmeticChest)) continue;
                    CharacterProfile look = Look(row == 5 ? 9 : 0, row >= 5 ? 5 + i : 0, 0, 0, row == 6 ? i % 7 : 0);
                    look[Trait.CosmeticChest] = (byte)i;
                    if (row == 6) look[Trait.CosmeticTop] = 15;
                    if (row == 6) look[Trait.Hair] = 3;
                    if (row == 6) look[Trait.CosmeticBack] = (byte)(1 + i % 10);
                    if (row == 6) look[Trait.CosmeticWaist] = (byte)(1 + i % 10);
                    cells.Add(Cell(look, 30f, Dress(row < layers.Length ? layers[row] : new[] { "camiseta" }), 0.9f, 1.14f));
                }
            }
            yield return Shoot(pilot, studio, "peito", CharacterTraits.CountOf(Trait.CosmeticChest) - 1, 260, 260, cells);
            var full = new List<CharacterPortraits.Request>();
            for (int i = 0; i < 20; i++) full.Add(Cell(Loaded(i, 0), i % 2 == 0 ? 26f : 206f, Dress("camiseta", "calca_jeans"), 2.4f, 1.02f));
            yield return Shoot(pilot, studio, "completos", 10, 260, 420, full);
            var coats = new List<CharacterPortraits.Request>();
            foreach (float yaw in new[] { 30f, 210f })
            {
                foreach (int jacket in new[] { 2, 13, 16, 18 }) foreach (int skirt in new[] { 3, 4, 20 }) coats.Add(Cell(Look(9, jacket, skirt, 3), yaw, Dress()));
            }
            yield return Shoot(pilot, studio, "casacos_saias", 12, 220, 400, coats);
        }

        static List<CharacterModel> Line(Vector3 middle, int count)
        {
            var dolls = new List<CharacterModel>();
            for (int i = 0; i < count; i++)
            {
                Transform stand = new GameObject("Boneco" + i).transform;
                stand.position = middle + new Vector3((i - (count - 1) * 0.5f) * 1.4f, 0f, 0f);
                CharacterModel doll = UnityEngine.Object.Instantiate(Game.ui.previewPrefab, stand).GetComponentInChildren<CharacterModel>(true);
                doll.closeUp = true;
                doll.autoAnimate = false;
                dolls.Add(doll);
            }
            return dolls;
        }

        static IEnumerator Capes(AutoPilot pilot, PlayerAgent player)
        {
            int[] waists = { 0, 1, 2, 11, 14, 17, 18, 20 };
            Vector3 middle = player.transform.position + Vector3.up * 40f;
            List<CharacterModel> dolls = Line(middle, waists.Length);
            for (int i = 0; i < dolls.Count; i++) CharacterStage.Dress(dolls[i], new[] { "camiseta", "calca_jeans" });
            yield return Dressing(dolls, i =>
            {
                CharacterProfile look = Plain();
                look[Trait.CosmeticBack] = 9;
                look[Trait.CosmeticWaist] = (byte)waists[i];
                return look;
            });
            foreach (string pose in new[] { "parado", "agachado", "correndo" })
            {
                for (float until = Time.time + 1.6f; Time.time < until;)
                {
                    foreach (CharacterModel doll in dolls) doll.Animate(pose == "correndo" ? Vector3.forward * 6f : Vector3.zero, true, pose == "agachado", pose == "correndo", false, 0f, Time.deltaTime);
                    yield return null;
                }
                pilot.DroneShot("capa_" + pose, middle + new Vector3(3.5f, 1.8f, -9f), middle + Vector3.up * 0.9f, 40f, 400f);
            }
            foreach (CharacterModel doll in dolls) UnityEngine.Object.Destroy(doll.transform.parent.gameObject);
        }

        static IEnumerator Cost(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 middle = player.transform.position + Vector3.up * 40f;
            List<CharacterModel> dolls = Line(middle, 10);
            yield return Dressing(dolls, i => Look(0, 0, 0, 0));
            pilot.DroneShot("sem_nada", middle + new Vector3(1.5f, 1.4f, 9f), middle + Vector3.up, 42f, 400f);
            double plain = Measure(dolls);
            yield return Dressing(dolls, i => Loaded(i, 1 + i % 6));
            pilot.DroneShot("com_tudo", middle + new Vector3(1.5f, 1.4f, 9f), middle + Vector3.up, 42f, 400f);
            double loaded = Measure(dolls);
            int bodies = 0;
            int glows = 0;
            int triangles = 0;
            foreach (CharacterModel doll in dolls)
            {
                foreach (CosmeticSlot slot in Cosmetics.rigid)
                {
                    MeshRenderer body = doll.CosmeticBody(slot);
                    if (body == null || !body.enabled) continue;
                    bodies++;
                    triangles += (int)(body.GetComponent<MeshFilter>().sharedMesh.GetIndexCount(0) / 3);
                    if (doll.CosmeticGlow(slot) != null && doll.CosmeticGlow(slot).activeSelf) glows++;
                }
            }
            Check(pilot, bodies == 40 && glows == 40, $"10 bonecos com chapéu, costas, cintura e peito ao mesmo tempo: {bodies} de 40 peças e {glows} de 40 efeitos acesos, {triangles / 10} triângulos a mais por boneco");
            Check(pilot, loaded - plain < 0.05, $"animar um boneco: {plain:0.000} ms sem nada e {loaded:0.000} ms com tudo");
            foreach (CharacterModel doll in dolls) UnityEngine.Object.Destroy(doll.transform.parent.gameObject);
        }

        static IEnumerator Dressing(List<CharacterModel> dolls, Func<int, CharacterProfile> look)
        {
            for (int i = 0; i < dolls.Count; i++) dolls[i].ApplyProfile(look(i));
            float least = Time.time + 1.5f;
            for (float until = Time.time + 10f; Time.time < until && (Time.time < least || dolls.Exists(doll => !doll.lookReady || doll.lookBusy));)
            {
                foreach (CharacterModel doll in dolls) doll.Animate(Vector3.forward * 5f, true, false, true, false, 0f, Time.deltaTime);
                yield return null;
            }
        }

        static double Measure(List<CharacterModel> dolls)
        {
            const int rounds = 300;
            var watch = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < rounds; i++) foreach (CharacterModel doll in dolls) doll.Animate(Vector3.forward * 5f, true, false, true, false, 0f, 0.016f);
            return watch.Elapsed.TotalMilliseconds / rounds / dolls.Count;
        }

        static IEnumerator Run(AutoPilot pilot, PlayerAgent player)
        {
            LoadPieces();
            Missing(pilot);
            Sample(pilot, 1500);
            UiRoot ui = UnityEngine.Object.FindAnyObjectByType<UiRoot>();
            if (ui == null || SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
            {
                pilot.Leave();
                yield break;
            }
            CharacterPortraits studio = CharacterPortraits.Create(ui.previewPrefab);
            yield return null;
            var alone = new List<CharacterPortraits.Request>();
            foreach (float yaw in new[] { 24f, 204f })
            {
                alone.Add(Cell(Look(9, 0, 0, 0), yaw, Dress()));
                alone.Add(Cell(Look(0, 6, 0, 0), yaw, Dress()));
                alone.Add(Cell(Look(0, 0, 12, 0), yaw, Dress()));
                alone.Add(Cell(Look(0, 0, 0, 12), yaw, Dress()));
                alone.Add(Cell(Look(0, 6, 0, 0), yaw, Dress("camisa_xadrez", "calca_jeans")));
                alone.Add(Cell(Look(0, 0, 14, 0), yaw, Dress("jaqueta", "calca_cargo", "colete_tatico")));
                alone.Add(Cell(Look(0, 0, 0, 10), yaw, Dress("camiseta", "calca_cargo", "mochila_viagem")));
                alone.Add(Cell(Look(13, 0, 0, 0), yaw, Dress("jaqueta", "calca_jeans", "colete_tatico", "mochila_viagem")));
                alone.Add(Cell(Look(0, 10, 0, 0), yaw, Dress("moletom", "calca_jeans", "colete_tatico", "mochila_viagem")));
                alone.Add(Cell(Look(15, 14, 17, 12), yaw, Dress("mascara_gas", "mochila_militar")));
            }
            yield return Shoot(pilot, studio, "sozinhas", 10, 260, 420, alone);
            var mixed = new List<CharacterPortraits.Request>();
            var random = new System.Random(7);
            for (int i = 0; i < 40; i++)
            {
                CharacterProfile look = CharacterCatalog.Combine(Plain(), random);
                look[Trait.Body] = (byte)(i % 7);
                mixed.Add(Cell(look, i % 4 == 3 ? 200f : 24f, Dress(shirts[i % 5], legs[i % 4], i % 3 == 0 ? "mochila_viagem" : null)));
            }
            yield return Shoot(pilot, studio, "combinar", 10, 260, 420, mixed);
            var dyes = new List<CharacterPortraits.Request>();
            for (int i = 0; i <= 22; i++) dyes.Add(Cell(Look(13, 6, 13, 10, 0, i, i == 0 ? 0 : 1 + (i + 6) % 22, i, i), 24f, Dress()));
            yield return Shoot(pilot, studio, "cores", 12, 240, 400, dyes);
            var hairs = new List<CharacterPortraits.Request>();
            string[] heads = { null, "bone", "ushanka", "capacete_moto", "balaclava", "mascara_gas", "bandana" };
            for (int row = 0; row < heads.Length + 2; row++)
            {
                for (int i = 0; i < 10; i++)
                {
                    CharacterProfile look = Plain();
                    look[Trait.Hair] = (byte)(CharacterTraits.plainHairs + i);
                    look[Trait.HairColor] = (byte)(row == 0 ? 3 : row == 1 ? 6 : row == 2 ? 15 : 4);
                    look[Trait.Streaks] = (byte)(row == 1 ? i : 0);
                    look[Trait.StreakColor] = 7;
                    hairs.Add(Cell(look, 26f, Dress("camiseta", row < 2 ? null : heads[row - 2]), 1.16f, 1.64f));
                }
            }
            yield return Shoot(pilot, studio, "cabelos", 10, 240, 240, hairs);
            yield return Chests(pilot, studio);
            UnityEngine.Object.Destroy(studio.gameObject);
            yield return Cost(pilot, player);
            yield return Capes(pilot, player);
            DebugCheats.Give(player, "fuzil_m4", 1);
            yield return new WaitForSeconds(0.6f);
            player.inventory.RequestSelectRpc(1);
            foreach (CharacterProfile look in new[] { Look(13, 0, 12, 0), Look(9, 7, 12, 0), Look(9, 0, 0, 0), Look(7, 4, 0, 0) })
            {
                GameSettings.profile = look;
                player.SubmitProfile();
                yield return new WaitForSeconds(1.6f);
                pilot.Shot("pessoa_" + look[Trait.CosmeticTop] + "_" + look[Trait.CosmeticJacket]);
                yield return new WaitForSeconds(0.3f);
            }
            pilot.Leave();
        }
    }
}
