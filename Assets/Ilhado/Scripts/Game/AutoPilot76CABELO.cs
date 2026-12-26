using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot76CABELO
    {
        static readonly byte[] tints = { 2, 5, 3, 9, 1, 4, 0, 5, 0, 2 };
        static readonly EquipSlot[] slots = { EquipSlot.Hat, EquipSlot.Glasses, EquipSlot.Mask, EquipSlot.Shirt, EquipSlot.Vest, EquipSlot.Backpack, EquipSlot.Pants };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register() => AutoPilot.RegisterMode("cabelo76", (pilot, player, t) => { if (t > 1.5f && pilot.Once("cabelo76")) pilot.StartCoroutine(Prove(pilot, player)); });

        static void Check(AutoPilot pilot, bool ok, string text) => pilot.Note((ok ? "OK    " : "FALHA ") + text);

        static CharacterProfile With(int hair)
        {
            CharacterProfile profile = CharacterProfile.Default();
            profile[Trait.Hair] = (byte)(CharacterTraits.plainHairs - 1 + hair);
            profile[Trait.HairColor] = tints[hair - 1];
            return profile;
        }

        static Action<CharacterModel> Dress(params string[] ids)
        {
            return model =>
            {
                foreach (EquipSlot slot in slots) model.SetClothing(slot, null);
                foreach (string id in ids)
                {
                    ItemDefinition item = Game.items.Find(id);
                    if (item != null) model.SetClothing(ItemRules.SlotFor(item.clothingSlot), item);
                }
            };
        }

        static IEnumerator Prove(AutoPilot pilot, PlayerAgent player)
        {
            int missing = 0;
            for (int i = 1; i <= 10; i++)
            {
                if (CharacterLibrary.Find(CharacterPartGroup.Hair, CharacterTraits.plainHairs - 1 + i) == null) missing++;
                if (CharacterLibrary.Find(CharacterPartGroup.HairUnderHat, CharacterTraits.plainHairs - 1 + i) == null) missing++;
            }
            Check(pilot, missing == 0, $"20 peças de cabelo na biblioteca ({missing} faltando)");
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-semFolha") < 0) yield return Sheet(pilot);
            if (player.vitals != null) player.vitals.godMode = true;
            foreach (int hair in new[] { 2, 6 }) yield return Move(pilot, player, hair);
            pilot.Leave();
        }

        static IEnumerator Sheet(AutoPilot pilot)
        {
            const int cell = 300;
            UiRoot ui = UnityEngine.Object.FindAnyObjectByType<UiRoot>();
            CharacterPortraits studio = ui != null ? CharacterPortraits.Create(ui.previewPrefab) : null;
            if (studio == null) yield break;
            float[] yaws = { 0f, 32f, 90f, 180f, 28f, 215f, 24f, 200f };
            Action<CharacterModel>[] wears = { Dress("jaqueta"), Dress("jaqueta"), Dress("jaqueta"), Dress("jaqueta"), Dress("jaqueta", "bone"), Dress("jaqueta", "capacete"), Dress("jaqueta", "mascara_gas"), Dress("jaqueta", "mochila_viagem") };
            var cells = new List<CharacterPortraits.Request>();
            for (int row = 0; row < yaws.Length; row++)
            {
                for (int i = 1; i <= 10; i++)
                {
                    CharacterProfile profile = With(i);
                    if (row >= 4) profile[Trait.FaceShape] = (byte)(i - 1);
                    if (row >= 4) profile[Trait.Body] = (byte)(i % 7);
                    var request = new CharacterPortraits.Request { profile = profile, frame = new PortraitFrame(yaws[row], 4f, 0f, 1.6f, 1.2f), dress = wears[row], target = new RenderTexture(cell, cell, 24, RenderTextureFormat.ARGB32) };
                    cells.Add(request);
                    studio.Ask(request);
                }
            }
            yield return null;
            while (studio.isBusy) yield return null;
            var image = new Texture2D(cell * 10, cell * yaws.Length, TextureFormat.RGB24, false);
            for (int i = 0; i < cells.Count; i++)
            {
                RenderTexture.active = cells[i].target;
                image.ReadPixels(new Rect(0, 0, cell, cell), i % 10 * cell, (yaws.Length - 1 - i / 10) * cell);
                RenderTexture.active = null;
                cells[i].target.Release();
                UnityEngine.Object.Destroy(cells[i].target);
            }
            File.WriteAllBytes(Path.Combine(pilot.shotFolder, "cabelos_folha.png"), image.EncodeToPNG());
            UnityEngine.Object.Destroy(image);
            UnityEngine.Object.Destroy(studio.gameObject);
        }

        static IEnumerator Move(AutoPilot pilot, PlayerAgent player, int hair)
        {
            GameSettings.profile = With(hair);
            player.SubmitProfile();
            player.model.SetFirstPersonMode(false);
            yield return new WaitForSeconds(1.2f);
            Photo(pilot, player, $"cabelo{hair}_parado", false);
            float swing = 0f;
            for (float left = 1.5f; left > 0f; left -= Time.deltaTime)
            {
                GameInput.simulatedMove = new Vector2(0f, 1f);
                GameInput.simulatedSprint = true;
                swing = Mathf.DeltaAngle(0f, player.model.ponytail.localEulerAngles.x);
                yield return null;
            }
            Check(pilot, swing > 15f, $"cabelo {hair} correndo a {player.motor.velocity.magnitude:0.0} m/s: rabo vai para trás ({swing:0} graus)");
            Photo(pilot, player, $"cabelo{hair}_correndo", true);
            GameInput.simulatedMove = Vector2.zero;
            GameInput.simulatedSprint = false;
            for (float left = 1.2f; left > 0f; left -= Time.deltaTime)
            {
                GameInput.simulatedCrouch = true;
                yield return null;
            }
            Photo(pilot, player, $"cabelo{hair}_agachado", true);
            GameInput.simulatedCrouch = false;
            yield return new WaitForSeconds(0.4f);
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(1.4f);
            Photo(pilot, player, $"cabelo{hair}_deitado", true);
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(0.8f);
        }

        static void Photo(AutoPilot pilot, PlayerAgent player, string name, bool side)
        {
            Transform body = player.transform;
            Vector3 head = player.model.head.position;
            Vector3 from = side ? body.right * 1.9f - body.forward * 0.7f : body.right * 1.1f - body.forward * 1.7f;
            pilot.DroneShot(name, head + from + Vector3.up * 0.35f, head - Vector3.up * 0.25f, 46f, 900f);
        }
    }
}
