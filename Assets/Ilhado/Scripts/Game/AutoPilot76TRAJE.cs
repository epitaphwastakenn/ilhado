using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot76TRAJE
    {
        const int outfits = 10;

        static readonly PortraitFrame front = new PortraitFrame(24f, 6f, 0f, 0.96f, 2.2f);
        static readonly PortraitFrame back = new PortraitFrame(204f, 8f, 0f, 0.96f, 2.2f);

        public static void Register()
        {
            AutoPilot.RegisterMode("trajes", (pilot, player, t) => { if (t > 1.5f && pilot.Once("trajes")) pilot.StartCoroutine(Run(pilot, player)); });
        }

        static CharacterProfile Dressed(int outfit, int body)
        {
            CharacterProfile profile = CharacterProfile.Default();
            profile[Trait.Body] = (byte)body;
            profile[Trait.CosmeticTop] = (byte)outfit;
            CosmeticMigration.Apply(ref profile);
            return profile;
        }

        static bool Ready(CharacterProfile profile)
        {
            foreach (CosmeticSlot slot in Cosmetics.shown) if (Cosmetics.IsCloth(slot) && profile[Cosmetics.TraitOf(slot)] > 0 && CharacterLibrary.Find(CharacterCover.GroupOf(slot), profile[Cosmetics.TraitOf(slot)]) == null) return false;
            return true;
        }

        static void Step(CharacterModel model, float time, Vector3 velocity, bool crouch = false, bool sprint = false, bool aim = false)
        {
            for (float t = 0f; t < time; t += 0.04f) model.Animate(model.transform.rotation * velocity, true, crouch, sprint, aim, 0f, 0.04f);
        }

        static void Shelter(CharacterModel model)
        {
            const string name = "[Abrigo do traje]";
            Transform parent = model.transform.parent;
            if (parent != null && parent.name == name) return;
            var shelter = new GameObject(name).transform;
            shelter.SetParent(parent, false);
            shelter.position = model.transform.position;
            model.transform.SetParent(shelter, true);
        }

        static IEnumerator Hold(PlayerAgent player, string id)
        {
            DebugCheats.Give(player, id, 1);
            yield return new WaitForSeconds(0.6f);
            ushort index = Game.items.IndexOf(id);
            int slot = player.inventory.model.Equipped(EquipSlot.Primary).item == index ? 1 : player.inventory.model.Equipped(EquipSlot.Secondary).item == index ? 2 : 3;
            if (slot == 3) player.inventory.RequestBindHotbarRpc(3, index);
            player.inventory.RequestSelectRpc((byte)slot);
            yield return new WaitForSeconds(1.6f);
        }

        static void Clean(CharacterModel model)
        {
            Shelter(model);
            model.SetHeldItem(null);
            model.SetClothing(EquipSlot.Backpack, null);
            model.prone = false;
            model.swimming = false;
            model.swimEffort = 0f;
            Step(model, 1.6f, Vector3.zero);
        }

        static IEnumerator Run(AutoPilot pilot, PlayerAgent player)
        {
            UiRoot ui = UnityEngine.Object.FindAnyObjectByType<UiRoot>();
            CharacterPortraits studio = CharacterPortraits.Create(ui.previewPrefab);
            yield return null;
            string file = Argument("-pecas");
            if (file != null) CharacterLibrary.Load(File.ReadAllBytes(file));
            for (int i = 1; i <= outfits; i++) pilot.Note((Ready(Dressed(i, 0)) ? "OK    " : "FALHA ") + "peças do conjunto " + i + " na biblioteca");
            var stand = new List<CharacterPortraits.Request>();
            var moves = new List<CharacterPortraits.Request>();
            var bodies = new List<CharacterPortraits.Request>();
            ItemDefinition rifle = null;
            foreach (ItemDefinition item in Game.items.items) if (rifle == null && item != null && item.weapon != null && item.category == ItemCategory.Weapon && item.mesh != null && item.mesh.bounds.size.z > 0.6f) rifle = item;
            ItemDefinition pack = Game.items.Find("mochila_viagem");
            for (int i = 1; i <= outfits; i++)
            {
                int outfit = i;
                Add(stand, Dressed(outfit, 0), front, model => { Clean(model); Step(model, 0.5f, Vector3.zero); });
                Add(stand, Dressed(outfit, 0), back, model => { Clean(model); Step(model, 0.5f, Vector3.zero); });
                Add(moves, Dressed(outfit, 0), front, model => { Clean(model); Step(model, 0.62f, new Vector3(0f, 0f, 6f), false, true); });
                Add(moves, Dressed(outfit, 0), front, model => { Clean(model); Step(model, 1f, Vector3.zero, true); });
                Add(moves, Dressed(outfit, 0), front, model => { Clean(model); model.SetHeldItem(rifle); model.SetClothing(EquipSlot.Backpack, pack); Step(model, 1.2f, Vector3.zero, false, false, true); });
                Add(moves, Dressed(outfit, 0), new PortraitFrame(205f, 14f, 0f, 0.96f, 2.2f), model => { Clean(model); model.SetClothing(EquipSlot.Backpack, pack); Step(model, 0.7f, new Vector3(0f, 0f, 3f)); });
                Add(moves, Dressed(outfit, 0), new PortraitFrame(150f, 26f, 0f, 0.3f, 2.2f, -0.3f), model => { Clean(model); model.prone = true; Step(model, 1.6f, Vector3.zero); });
                Add(moves, Dressed(outfit, 0), new PortraitFrame(60f, 14f, 0f, 1f, 2.4f), model => { Clean(model); model.swimming = true; model.swimEffort = 1f; model.strokePhase = 0.5f; Step(model, 1.6f, new Vector3(0f, 0f, 2f)); });
                for (int body = 1; body < 7; body++) Add(bodies, Dressed(outfit, body), front, model => { Clean(model); Step(model, 0.5f, Vector3.zero); });
            }
            yield return Shoot(pilot, studio, stand, "trajes_parado", 300, 480, 10);
            yield return Shoot(pilot, studio, moves, "trajes_poses", 300, 340, 12);
            yield return Shoot(pilot, studio, bodies, "trajes_corpos", 220, 360, 12);
            UnityEngine.Object.Destroy(studio.gameObject);
            yield return Hold(player, "fuzil_m4");
            for (int i = 1; i <= outfits; i++)
            {
                GameSettings.profile = Dressed(i, 0);
                player.SubmitProfile();
                yield return new WaitForSeconds(1.4f);
                pilot.Shot("pessoa_" + i.ToString("00"));
                yield return new WaitForSeconds(0.3f);
                Transform body = player.transform;
                player.model.SetFirstPersonMode(false);
                Vector3 spot = body.position + body.forward * 2.3f + body.right * 1.1f + Vector3.up * 1.5f;
                pilot.DroneShot("mundo_" + i.ToString("00"), spot, body.position + Vector3.up * 0.95f, 48f, 400f);
                yield return new WaitForSeconds(0.2f);
                player.model.SetFirstPersonMode(true);
            }
            pilot.Leave();
        }

        static string Argument(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            int at = Array.IndexOf(args, name);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : null;
        }

        static void Add(List<CharacterPortraits.Request> list, CharacterProfile profile, PortraitFrame frame, Action<CharacterModel> dress) => list.Add(new CharacterPortraits.Request { profile = profile, frame = frame, dress = dress });

        static IEnumerator Shoot(AutoPilot pilot, CharacterPortraits studio, List<CharacterPortraits.Request> cells, string name, int width, int height, int columns)
        {
            foreach (CharacterPortraits.Request cell in cells)
            {
                cell.target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
                studio.Ask(cell);
            }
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
    }
}
