using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5W
    {
        internal static void RegisterHands() => AutoPilot.RegisterMode("maosFotos", (pilot, player, t) => Drive(pilot, player, t, HandPictures));

        static bool Holdable(ItemDefinition item)
        {
            if (item == null || item.mesh == null) return false;
            return item.weapon != null || item.isConsumable || item.category == ItemCategory.Explosive || item.category == ItemCategory.Placeable || item.category == ItemCategory.Tool;
        }

        static IEnumerator Punches(PlayerAgent player, string label)
        {
            player.inventory.ServerClear();
            yield return new WaitForSeconds(0.8f);
            wantFire = true;
            yield return new WaitForSeconds(0.05f);
            Time.timeScale = 0.2f;
            for (int i = 0; i < 8; i++)
            {
                Picture($"soco_{label}_{i}");
                yield return new WaitForSeconds(0.1f);
            }
            Time.timeScale = 1f;
            wantFire = false;
            yield return new WaitForSeconds(0.3f);
            wantAim = true;
            yield return new WaitForSeconds(0.4f);
            Picture($"soco_{label}_guarda");
            wantAim = false;
        }

        static IEnumerator Casts(PlayerAgent player, string label)
        {
            foreach (string id in Option("-magias", "cajado_lume,grimorio_queda,cetro_vazio").Split(','))
            {
                yield return Equip(player, id);
                yield return new WaitForSeconds(0.5f);
                Picture($"magia_{label}_{id}_0");
                yield return Weave(player, 0.5f);
                Picture($"magia_{label}_{id}_1");
                yield return Release(player);
                Time.timeScale = 0.2f;
                for (int i = 2; i < 6; i++)
                {
                    Picture($"magia_{label}_{id}_{i}");
                    yield return new WaitForSeconds(0.06f);
                }
                Time.timeScale = 1f;
            }
        }

        static IEnumerator HandPictures(AutoPilot pilot, PlayerAgent player)
        {
            yield return Stage(player);
            SetClock(false, 0.5f);
            CharacterProfile bare = player.profile.Value;
            bare[Trait.Skin] = 2;
            foreach (CosmeticSlot slot in Cosmetics.shown) bare[Cosmetics.TraitOf(slot)] = 0;
            player.profile.Value = bare;
            player.motor.Face(stageYaw, 4f);
            yield return new WaitForSeconds(1.5f);
            Listen(player);
            string parts = Option("-parte", "123");
            if (parts.Contains("1"))
            {
                yield return Punches(player, "pele");
                yield return Casts(player, "pele");
            }
            if (parts.Contains("2"))
            {
                string only = Option("-so", "");
                foreach (ItemDefinition item in Game.items.items)
                {
                    if (!Holdable(item) || only.Length > 0 && !("," + only + ",").Contains("," + item.id + ",")) continue;
                    yield return Equip(player, item.id);
                    yield return new WaitForSeconds(0.35f);
                    Picture("item_" + item.id);
                    yield return null;
                }
            }
            if (parts.Contains("4"))
            {
                Vehicle ride = Object.FindAnyObjectByType<VehicleSystem>().ServerSpawnAdmin("carro", player.transform);
                yield return new WaitForSeconds(1.5f);
                if (ride != null) player.seat.ServerEnter(ride, 0);
                yield return new WaitForSeconds(1.5f);
                GameInput.SimulatePress(GameButton.Perspective);
                yield return new WaitForSeconds(1f);
                player.motor.Face(player.transform.eulerAngles.y, 25f);
                yield return new WaitForSeconds(1f);
                Picture("dirigindo_dentro");
                yield return null;
            }
            if (!parts.Contains("3")) yield break;
            CharacterProfile gloved = bare;
            gloved[Cosmetics.TraitOf(CosmeticSlot.Jacket)] = 3;
            CharacterProfile inked = bare;
            inked[Trait.TattooArmRight] = 5;
            inked[Trait.TattooArmLeft] = 9;
            foreach (bool gloves in new[] { true, false })
            {
                player.profile.Value = gloves ? gloved : inked;
                yield return new WaitForSeconds(1.5f);
                string label = gloves ? "luva" : "tatuagem";
                yield return Punches(player, label);
                yield return Casts(player, label);
                foreach (string id in new[] { "machado", "pistola", "bandagem" })
                {
                    yield return Equip(player, id);
                    yield return new WaitForSeconds(0.4f);
                    Picture($"{label}_{id}");
                }
            }
            GameSettings.sessionLeftHanded = true;
            yield return new WaitForSeconds(1f);
            yield return Punches(player, "canhoto");
            yield return Equip(player, "machado");
            Picture("canhoto_machado");
            GameSettings.sessionLeftHanded = false;
        }
    }
}
