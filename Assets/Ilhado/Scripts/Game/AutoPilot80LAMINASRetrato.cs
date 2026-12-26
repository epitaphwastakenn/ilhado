using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5W
    {
        static byte Pick(string[] names, string name) => (byte)Mathf.Max(0, System.Array.IndexOf(names, name));

        static CharacterProfile Costume(string id)
        {
            CharacterProfile look = CharacterProfile.Default();
            void Wear(string pants, string shoes, string top, string jacket, string hat, string back)
            {
                look[Trait.CosmeticPants] = Pick(CosmeticPants.names, pants);
                look[Trait.CosmeticShoes] = Pick(CosmeticShoes.names, shoes);
                look[Trait.CosmeticTop] = Pick(CosmeticTops.names, top);
                look[Trait.CosmeticJacket] = Pick(CosmeticJackets.names, jacket);
                look[Trait.CosmeticHat] = Pick(CosmeticHats.names, hat);
                look[Trait.CosmeticBack] = Pick(CosmeticBacks.names, back);
            }
            switch (id)
            {
                case "montante_geodo":
                    look.skinTone = 4;
                    look.hairStyle = 3;
                    Wear("Perneiras de cavaleiro", "Botas de cavaleiro", "Cota de malha", "Peitoral de cavaleiro", "Chifres sombrios", "Capa do lobo");
                    break;
                case "lamina_juramento":
                    look.skinTone = 1;
                    look.hairStyle = 2;
                    Wear("Perneiras de cavaleiro", "Botas de cavaleiro", "Cota de malha", "Peitoral de cavaleiro", "Elmo de valquíria", "Nenhum");
                    break;
                case "sabre_sineiro":
                    look.skinTone = 3;
                    look.hairStyle = 5;
                    Wear("Calça de gala", "Botas de gala", "Camisa social", "Túnica de gala", "Nenhum", "Nenhum");
                    break;
                default:
                    look.skinTone = 0;
                    look.hairStyle = 7;
                    look.hairColor = 4;
                    Wear("Calça sombria", "Botas sombrias", "Camisa sombria", "Sobretudo sombrio", "Nenhum", "Nenhum");
                    break;
            }
            return look;
        }

        static IEnumerator AbismoPortraits(AutoPilot pilot, PlayerAgent player)
        {
            bool cave = BladeFlag("-cenario", "pista") == "mapa";
            Vector3 feet = cave ? player.transform.position : BuildRange(player, 60f);
            player.vitals.godMode = true;
            if (!cave) PlainFloor(Swatch.CavernRock);
            BladeClock(BladeFlag("-hora", "n") == "n", 0.5f);
            player.cameraRig.SetThirdPerson(true);
            var group = new List<Enemy>();
            yield return new WaitForSeconds(6f);
            foreach (string id in BladeFlag("-armas", string.Join(",", abismoBlades)).Split(','))
            {
                player.motor.Teleport(feet + Vector3.up * 0.1f, player.transform.eulerAngles.y);
                yield return Equip(player, id);
                player.model.ApplyProfile(Costume(id));
                yield return Rest(1.4f);
                Portrait(player, id + "_r1_inteiro", new Vector3(-1.9f, -0.35f, 2.7f), 44f);
                Portrait(player, id + "_r2_baixo", new Vector3(-0.9f, -0.95f, 2.5f), 52f);
                yield return null;
                wantAim = true;
                yield return Rest(0.6f);
                Portrait(player, id + "_r3_guarda", new Vector3(-1.5f, 0.05f, 2.3f), 46f);
                yield return null;
                wantAim = false;
                yield return Rest(0.6f);
                MeleeAct act = player.weapon.act;
                foreach (int index in new[] { 0, act.art.combo.Length - 1, MeleeArt.heavyIndex })
                {
                    if (act.art.embers > 0) FillEmbers(player, act.art.embers);
                    yield return Record(player, group, index, $"{id}_r4_g{index:00}", true, new Vector3(-2.6f, 0.2f, 3f), new Vector3(0f, 0f, 0.4f), -0.14f, -0.05f, 0.02f, 0.1f, 0.24f);
                    yield return Rest(0.4f);
                }
            }
        }
    }
}
