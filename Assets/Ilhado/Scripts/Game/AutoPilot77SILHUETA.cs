using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot77SILHUETA
    {
        const string mode = "silhueta77";

        static readonly float[] turns = { 0f, 38f, 90f, 180f };
        static readonly EquipSlot[] slots = { EquipSlot.Hat, EquipSlot.Glasses, EquipSlot.Mask, EquipSlot.Shirt, EquipSlot.Vest, EquipSlot.Backpack, EquipSlot.Pants };

        static readonly string[][] outfits =
        {
            new[] { "blusa_combate", "calca_combate", "colete_pesado", "mochila_militar" },
            new[] { "casaco_ladrao", "calca_larga", "bolsa_ladrao" },
            new[] { "camisa_xadrez", "calca_jeans", "colete_cacador", "mochila_pequena" },
            new[] { "camisa_florida", "bermuda", "mochila_pequena" },
            new[] { "terno", "calca_social" },
            new[] { "macacao", "calca_macacao", "mochila_viagem" },
            new[] { "casaco_inverno", "calca_moletom", "mochila_viagem" },
            new[] { "poncho", "kilt" },
            new[] { "regata", "calca_moletom", "colete_salva_vidas" },
            new[] { "moletom", "calca_cargo", "colete_policia", "mochila_militar" },
            new[] { "jaqueta", "calca_jeans", "colete_tatico", "mochila_viagem" },
            new[] { "camiseta", "calca_jeans" }
        };

        public static void Register() => AutoPilot.RegisterMode(mode, (pilot, player, t) => { if (t > 1f && pilot.Once(mode)) pilot.StartCoroutine(Run(pilot, player)); });

        static void Check(AutoPilot pilot, bool ok, string text) => pilot.Note((ok ? "OK    " : "FALHA ") + text);

        static string Argument(string key)
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, key);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : string.Empty;
        }

        static CharacterProfile Someone(int silhouette, int body = 0)
        {
            CharacterProfile profile = CharacterProfile.Default();
            profile[Trait.Body] = (byte)body;
            profile[Trait.Silhouette] = (byte)silhouette;
            if (silhouette == CharacterSilhouette.masculine) return profile;
            bool feminine = silhouette == CharacterSilhouette.feminine;
            profile[Trait.Hair] = (byte)(feminine ? body % 2 == 0 ? 3 : 4 : 28);
            profile[Trait.Eyes] = (byte)(feminine ? CharacterTraits.CountOf(Trait.Eyes) - 1 : 2);
            profile[Trait.Brows] = (byte)(feminine ? CharacterTraits.CountOf(Trait.Brows) - 1 : 8);
            profile[Trait.Mouth] = (byte)(feminine ? CharacterTraits.CountOf(Trait.Mouth) - 1 : 0);
            return profile;
        }

        static void Dress(CharacterModel model, params string[] ids)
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
        }

        static void Shelter(CharacterModel model)
        {
            const string name = "[Abrigo da silhueta]";
            Transform parent = model.transform.parent;
            if (parent != null && parent.name == name) return;
            var shelter = new GameObject(name).transform;
            shelter.SetParent(parent, false);
            shelter.position = model.transform.position;
            model.transform.SetParent(shelter, true);
        }

        static void Move(CharacterModel model, float time, float speed, bool crouch = false, bool sprint = false)
        {
            Shelter(model);
            for (float t = 0f; t < time; t += 0.04f) model.Animate(model.transform.rotation * new Vector3(0f, 0f, speed), true, crouch, sprint, false, 0f, 0.04f);
        }

        static void Add(List<CharacterPortraits.Request> cells, CharacterProfile profile, PortraitFrame frame, Action<CharacterModel> dress, bool posed = false) => cells.Add(new CharacterPortraits.Request { profile = profile, frame = frame, dress = dress, posed = posed });

        static IEnumerator Shoot(AutoPilot pilot, CharacterPortraits studio, List<CharacterPortraits.Request> cells, string name, int width, int height, int columns)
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

        static IEnumerator Run(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            string parts = Argument("-" + mode);
            CharacterPortraits studio = CharacterPortraits.Create(Game.ui.previewPrefab);
            yield return null;
            if (parts.Contains("regras")) Rules(pilot);
            if (parts.Contains("quadril")) yield return Hips(pilot, studio);
            if (parts.Contains("corpos")) yield return Bodies(pilot, studio);
            if (parts.Contains("roupas")) yield return Clothes(pilot, studio);
            if (parts.Contains("poses")) yield return Poses(pilot, studio);
            if (parts.Contains("cosmeticos")) yield return Pieces(pilot, studio);
            if (parts.Contains("rosto")) yield return Faces(pilot, studio);
            UnityEngine.Object.Destroy(studio.gameObject);
            if (parts.Contains("editor")) yield return Creator(pilot);
            if (parts.Contains("mundo")) yield return World(pilot, player);
            pilot.Leave();
        }

        static void Rules(AutoPilot pilot)
        {
            var random = new System.Random(77);
            int wrong = 0;
            int turned = 0;
            var drawn = new int[3];
            int odd = 0;
            for (int i = 0; i < 3000; i++)
            {
                CharacterProfile look = CharacterProfile.RandomStyle(random);
                drawn[look[Trait.Silhouette]]++;
                if (CharacterSilhouette.IsFeminine(look) && (look[Trait.Beard] != 0 || CharacterSilhouette.NeedsTop(look))) odd++;
                if (!CharacterProfile.TryDecode(look.Encode(), out CharacterProfile back) || !back.Equals(look)) turned++;
                var bytes = new byte[(int)Trait.Silhouette + 1];
                bytes[0] = CharacterProfile.formatVersion;
                for (int k = 0; k < (int)Trait.Silhouette; k++) bytes[k + 1] = look[(Trait)k];
                look[Trait.Silhouette] = 0;
                if (!CharacterProfile.TryDecode(Convert.ToBase64String(bytes), out CharacterProfile old) || !old.Equals(look)) wrong++;
            }
            Check(pilot, wrong == 0, $"3000 perfis antigos abrem como Masculina ({wrong} errados)");
            Check(pilot, turned == 0, $"3000 perfis com silhueta salvos e lidos iguais ({turned} errados)");
            Check(pilot, odd == 0 && drawn[0] > 900 && drawn[1] > 900 && drawn[2] > 300, $"aleatório sorteia {drawn[0]} masculinas, {drawn[1]} femininas, {drawn[2]} neutras ({odd} sem combinar)");
            CharacterProfile broken = CharacterProfile.Default();
            broken[Trait.Silhouette] = 9;
            Check(pilot, broken.Sanitized()[Trait.Silhouette] == 0, "silhueta inexistente vira Masculina");
            var keys = new HashSet<int>();
            for (int silhouette = 0; silhouette < 3; silhouette++) for (int body = 0; body < 7; body++) keys.Add(CosmeticFitter.KeyFor(CosmeticSlot.Back, 20, Someone(silhouette, body)));
            Check(pilot, keys.Count == 21, $"{keys.Count} de 21 ajustes de acessório diferentes");
            var assembly = new CharacterAssembly();
            CharacterWear wear = CharacterWear.None();
            wear.shirt = 1;
            wear.pants = 2;
            for (int silhouette = 0; silhouette < 3; silhouette++)
            {
                assembly.Build(Someone(silhouette), wear, null);
                var watch = System.Diagnostics.Stopwatch.StartNew();
                for (int i = 0; i < 10; i++) assembly.Build(Someone(silhouette), wear, null);
                pilot.Note($"      montagem da silhueta {silhouette}: {watch.Elapsed.TotalMilliseconds / 10:0.0} ms, {assembly.vertexCount} vértices");
            }
            assembly.Release();
        }

        static IEnumerator Hips(AutoPilot pilot, CharacterPortraits studio)
        {
            string[][] wears = { new string[0], new[] { "calca_larga" }, new[] { "calca_jeans" }, new[] { "bermuda" } };
            string[] names = { "nu", "larga", "jeans", "bermuda" };
            for (int silhouette = 0; silhouette < 2; silhouette++)
            {
                for (int w = 0; w < wears.Length; w++)
                {
                    var cells = new List<CharacterPortraits.Request>();
                    string[] wear = wears[w];
                    if (silhouette > 0 && w > 1) continue;
                    foreach (float yaw in turns) for (int body = 0; body < 7; body++) Add(cells, Someone(silhouette, body), new PortraitFrame(yaw, 5f, 0f, 0.74f, 0.95f), model => Dress(model, wear));
                    yield return Shoot(pilot, studio, cells, "quadril_" + names[w] + "_s" + silhouette, 300, 380, 7);
                }
            }
        }

        static IEnumerator Bodies(AutoPilot pilot, CharacterPortraits studio)
        {
            for (int k = 0; k < 2; k++)
            {
                string[] wear = k == 0 ? new string[0] : new[] { "camiseta", "calca_jeans" };
                var cells = new List<CharacterPortraits.Request>();
                for (int silhouette = 0; silhouette < 3; silhouette++) for (int body = 0; body < 7; body++) Add(cells, Someone(silhouette, body), new PortraitFrame(24f, 5f, 0f, 0.98f, 2.2f), model => Dress(model, wear));
                yield return Shoot(pilot, studio, cells, k == 0 ? "silhuetas_nu" : "silhuetas", 270, 500, 7);
            }
        }

        static IEnumerator Clothes(AutoPilot pilot, CharacterPortraits studio)
        {
            var cells = new List<CharacterPortraits.Request>();
            foreach (float yaw in new[] { 24f, 205f })
            {
                for (int i = 0; i < outfits.Length; i++)
                {
                    string[] outfit = outfits[i];
                    Add(cells, Someone(CharacterSilhouette.feminine, i % 7), new PortraitFrame(yaw, 6f, 0f, 0.98f, 2.2f), model => Dress(model, outfit));
                }
            }
            yield return Shoot(pilot, studio, cells, "roupas_feminina", 270, 480, 12);
        }

        static IEnumerator Poses(AutoPilot pilot, CharacterPortraits studio)
        {
            var cells = new List<CharacterPortraits.Request>();
            foreach (string[] wear in new[] { new string[0], new[] { "camiseta", "calca_larga" } })
            {
                for (int silhouette = 0; silhouette < 2; silhouette++)
                {
                    foreach (float yaw in new[] { 55f, 200f })
                    {
                        CharacterProfile look = Someone(silhouette, silhouette == 0 ? 4 : 0);
                        var frame = new PortraitFrame(yaw, 6f, 0f, 0.85f, 1.9f);
                        Add(cells, look, frame, model => { Dress(model, wear); Move(model, 1.32f, 2f); });
                        Add(cells, look, frame, model => { Dress(model, wear); Move(model, 1.1f, 6f, false, true); });
                        Add(cells, look, frame, model => { Dress(model, wear); Move(model, 1f, 0f, true); });
                    }
                }
            }
            yield return Shoot(pilot, studio, cells, "movimento", 300, 420, 6);
            cells.Clear();
            for (int silhouette = 0; silhouette < 3; silhouette++)
            {
                foreach (float yaw in new[] { 0f, 30f, 180f })
                {
                    CharacterProfile look = Someone(silhouette);
                    look[Trait.Pose] = (byte)(CharacterTraits.CountOf(Trait.Pose) - 1);
                    Add(cells, look, new PortraitFrame(yaw, 5f, 0f, 0.98f, 2.2f), model => Dress(model, "camiseta", "calca_jeans"), true);
                }
            }
            yield return Shoot(pilot, studio, cells, "pose_leve", 300, 520, 9);
        }

        static IEnumerator Pieces(AutoPilot pilot, CharacterPortraits studio)
        {
            var cells = new List<CharacterPortraits.Request>();
            for (int row = 0; row < 4; row++)
            {
                for (int i = 0; i < 10; i++)
                {
                    CharacterProfile look = Someone(CharacterSilhouette.feminine, i % 7);
                    if (row < 2) look[Trait.CosmeticTop] = (byte)(i + 1);
                    else
                    {
                        look[Trait.CosmeticBack] = (byte)(i + 1);
                        look[Trait.CosmeticWaist] = (byte)(i + 1);
                        look[Trait.CosmeticHat] = (byte)(i + 1);
                    }
                    Add(cells, look, new PortraitFrame(row % 2 == 0 ? 24f : 205f, 6f, 0f, 1f, 2.4f), model => Dress(model, "camiseta", "calca_jeans"));
                }
            }
            yield return Shoot(pilot, studio, cells, "cosmeticos_feminina", 280, 480, 10);
        }

        static IEnumerator Faces(AutoPilot pilot, CharacterPortraits studio)
        {
            var cells = new List<CharacterPortraits.Request>();
            byte[] hairs = { 3, 4, 9, 14, 16, 19, 12, 21, 28, 27 };
            for (int row = 0; row < 2; row++)
            {
                for (int shape = 0; shape < 10; shape++)
                {
                    CharacterProfile look = Someone(row == 0 ? CharacterSilhouette.masculine : CharacterSilhouette.feminine);
                    look[Trait.FaceShape] = (byte)shape;
                    look[Trait.Hair] = row == 0 ? (byte)1 : hairs[shape];
                    look[Trait.Skin] = (byte)(shape % 7);
                    Add(cells, look, new PortraitFrame(18f, 3f, 0f, 1.6f, 0.78f), model => Dress(model));
                }
            }
            yield return Shoot(pilot, studio, cells, "rostos", 270, 290, 10);
        }

        static IEnumerator Ready(CharacterCreator creator)
        {
            float until = Time.realtimeSinceStartup + 12f;
            yield return null;
            while (Time.realtimeSinceStartup < until && (creator.isBusy || !creator.CardFor(1).hasPicture)) yield return null;
            yield return new WaitForSeconds(0.9f);
        }

        static IEnumerator Creator(AutoPilot pilot)
        {
            CharacterCreator creator = Game.ui.creator;
            creator.Open();
            yield return Ready(creator);
            pilot.Shot("editor_silhueta");
            creator.Choose(Trait.Silhouette, CharacterSilhouette.feminine);
            creator.Choose(Trait.Hair, 3);
            creator.OpenTab(1);
            yield return Ready(creator);
            pilot.Shot("editor_tipos");
            creator.Randomize();
            yield return Ready(creator);
            pilot.Shot("editor_aleatorio");
            yield return new WaitForSeconds(0.3f);
            Game.ui.CloseAll();
        }

        static IEnumerator World(AutoPilot pilot, PlayerAgent player)
        {
            player.cameraRig.SetThirdPerson(false);
            player.inventory.model.equipment[(int)EquipSlot.Primary] = Game.items.Create("fuzil_ak", 1);
            foreach (string id in new[] { "jaqueta", "calca_larga" })
            {
                ItemDefinition item = Game.items.Find(id);
                player.inventory.model.equipment[(int)ItemRules.SlotFor(item.clothingSlot)] = Game.items.Create(id, 1);
            }
            player.inventory.ServerRestore(player.inventory.ServerCapture());
            player.inventory.ServerSelect(1);
            Vector3 spot = player.transform.position + player.transform.forward * 5f;
            spot.y = Mathf.Max(Game.terrain.GetHeight(spot.x, spot.z), 0f) + 0.3f;
            for (int silhouette = 0; silhouette < 2; silhouette++)
            {
                GameSettings.profile = Someone(silhouette);
                player.SubmitProfile();
                yield return new WaitForSeconds(2f);
                Check(pilot, player.profile.Value[Trait.Silhouette] == silhouette, "perfil replicado com a silhueta " + silhouette);
                pilot.Shot("primeira_pessoa_" + silhouette);
                yield return new WaitForSeconds(0.3f);
                player.model.SetFirstPersonMode(false);
                Transform body = player.transform;
                foreach (float far in new[] { 2.6f, 10f }) pilot.DroneShot("mundo_" + silhouette + "_" + far.ToString("0"), body.position + body.forward * far + body.right * far * 0.4f + Vector3.up * 1.5f, body.position + Vector3.up * 0.95f, 48f, 400f);
                yield return new WaitForSeconds(0.3f);
                player.model.SetFirstPersonMode(true);
            }
            Vehicle vehicle = VehicleSystem.instance.Spawn("jipe", spot, Quaternion.identity, Swatch.ClothRed);
            vehicle.ServerSetup(vehicle.maxHealth, vehicle.tankLiters);
            yield return new WaitForSeconds(1.5f);
            player.seat.ServerEnter(vehicle, 0);
            yield return new WaitForSeconds(1.8f);
            pilot.Shot("jipe_dentro");
            yield return new WaitForSeconds(0.3f);
            player.model.SetFirstPersonMode(false);
            player.model.SetHeadless(false);
            yield return new WaitForSeconds(0.4f);
            Transform car = vehicle.transform;
            pilot.DroneShot("jipe_fora", car.TransformPoint(new Vector3(-2.1f, 2f, 1.6f)), car.TransformPoint(new Vector3(-0.3f, 1.2f, 0.1f)), 40f, 400f);
            yield return new WaitForSeconds(0.4f);
        }
    }
}
