using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6LUZ
    {
        internal static void RegisterItens()
        {
            Mode("itensFotos", ItemPictures);
            Mode("itensMao", ItemHands);
            Mode("itensAjuste", ItemTuning);
            Mode("itensProva", ItemProof);
            Mode("itensVolta", ItemReturn);
            Mode("itensRede", ItemShared);
            AutoPilot.ShareMode("itensRede");
        }

        static Vector3 ItemSite(int wide, int deep)
        {
            AutoPilot5ST.FreezeEnemies();
            Vector3 site = FortSite();
            for (int x = 0; x < wide; x++) for (int z = 0; z < deep; z++) Raise("fundacao_pedra", site + new Vector3((x - (wide - 1) * 0.5f) * 3f, 0f, (z - (deep - 1) * 0.5f) * 3f), 0f);
            Physics.SyncTransforms();
            return site;
        }

        static void Around(string name, StructurePiece piece, float distance, float fieldOfView, params float[] angles)
        {
            foreach (float angle in angles) Take(name + "_" + Mathf.RoundToInt(angle), piece.center + Quaternion.Euler(0f, angle, 0f) * piece.transform.forward * distance + Vector3.up * distance * 0.32f, piece.center, fieldOfView);
        }

        static IEnumerator ItemPictures()
        {
            Vector3 site = ItemSite(5, 4);
            yield return Night(false);
            string[] ids = { "gerador", "gerador_silencioso", "gerador_industrial", "gerador_industrial_silencioso" };
            float[] spots = { -5.6f, -3.6f, -0.9f, 2.4f };
            var made = new List<StructurePiece>();
            for (int i = 0; i < ids.Length; i++)
            {
                StructurePiece piece = Raise(ids[i], site + new Vector3(spots[i], 0f, 1.6f), 180f);
                made.Add(piece);
                ((Generator)piece.device).ServerSet(1000f * (i == 1 ? 0.03f : 1f), true);
            }
            StructurePiece safe = Raise("cofre_reforcado", site + new Vector3(4.4f, 0f, 1.6f), 180f);
            StructurePiece locker = Raise("armario_metal", site + new Vector3(5.6f, 0f, 1.6f), 180f);
            StructurePiece strong = Raise("armario_reforcado", site + new Vector3(3.6f, 0f, -3.6f), 0f);
            Load(strong, "fuzil_ak", 1);
            yield return Stand(site + new Vector3(0f, 0.05f, -3.4f), site + new Vector3(0f, 0.8f, 1.6f));
            yield return new WaitForSeconds(3f);
            Take("conjunto", site + new Vector3(0.4f, 3.1f, -5.6f), site + new Vector3(-0.2f, 0.5f, 1.4f), 62f);
            pilot.Shot("conjunto_olho");
            yield return null;
            for (int i = 0; i < made.Count; i++) Around("dia_" + ids[i], made[i], i < 2 ? 1.9f : 3.4f, 42f, 28f, -34f, 160f);
            Around("dia_cofre", safe, 2f, 42f, 25f);
            Around("dia_armario_metal", locker, 3.2f, 42f, 25f);
            Around("dia_armario_reforcado", strong, 3.3f, 42f, 25f, -30f, 150f);
            strong.storage.visual.Show(true, true, false);
            yield return new WaitForSeconds(0.55f);
            Around("armario_abrindo", strong, 3.3f, 42f, 20f);
            yield return new WaitForSeconds(1.4f);
            Around("armario_aberto", strong, 3.3f, 42f, 0f, 24f, -20f);
            yield return Night(true);
            yield return new WaitForSeconds(2f);
            Take("noite_conjunto", site + new Vector3(0.4f, 3.1f, -5.6f), site + new Vector3(-0.2f, 0.5f, 1.4f), 62f);
            for (int i = 0; i < made.Count; i++) Around("noite_" + ids[i], made[i], i < 2 ? 1.9f : 3.4f, 42f, 28f);
            Around("noite_armario", strong, 3.3f, 42f, 10f);
            yield return Night(false);
            foreach (string id in new[] { "gerador", "gerador_industrial", "gerador_industrial_silencioso" })
            {
                player.inventory.ServerClear();
                yield return Hold(id);
                yield return Arrive(site + new Vector3(-3f, 0.05f, -4.6f), site + new Vector3(-3f, 0f, -1.4f));
                pilot.Shot("previa_" + id);
                yield return null;
                Take("alcance_" + id, site + new Vector3(0f, 62f, -46f), site, 60f);
            }
        }

        static string Words(string flag)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : null;
        }

        static void Adjust(string variant)
        {
            foreach (string entry in variant.Split(';'))
            {
                string[] parts = entry.Split('=');
                System.Reflection.FieldInfo field = typeof(ViewModel).GetField(parts[0], System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
                if (field == null || parts.Length < 2) continue;
                string[] numbers = parts[1].Split('_');
                float Read(int i) => float.Parse(numbers[i], CultureInfo.InvariantCulture);
                if (field.FieldType == typeof(float)) field.SetValue(null, Read(0));
                else field.SetValue(null, new Vector3(Read(0), Read(1), Read(2)));
            }
        }

        static IEnumerator ItemTuning()
        {
            Vector3 site = ItemSite(5, 5);
            yield return Night(false);
            Vehicle car = VehicleSystem.instance.Spawn("jipe", site + new Vector3(0f, 0.15f, 3.5f), Quaternion.Euler(0f, 90f, 0f), Swatch.ClothBlue);
            yield return new WaitForSeconds(1.5f);
            string[] variants = (Words("-ajustes") ?? "nenhum").Split('|');
            string only = Words("-soGalao");
            for (int v = 0; v < variants.Length; v++)
            {
                Adjust(variants[v]);
                foreach (string id in new[] { FuelCan.smallId, FuelCan.largeId })
                {
                    string tag = id == FuelCan.smallId ? "p" : "g";
                    if (only != null && only != tag) continue;
                    float capacity = FuelCan.Capacity(Game.items.Find(id));
                    player.inventory.ServerClear();
                    Fill(id, capacity * 0.7f);
                    yield return Hold(id);
                    car.ServerSetup(car.maxHealth, 1f);
                    yield return Arrive(site + new Vector3(0f, 0.05f, 1.6f), car.center + Vector3.up * 0.4f);
                    pilot.Shot($"v{v}_{tag}_1");
                    yield return null;
                    GameInput.SimulatePress(GameButton.Interact);
                    yield return new WaitForSeconds(1.1f);
                    pilot.Shot($"v{v}_{tag}_2");
                    yield return new WaitForSeconds(3.4f);
                }
            }
        }

        static void Fill(string id, float left)
        {
            ItemDefinition can = Game.items.Find(id);
            player.inventory.ServerAdd(new ItemStack(Game.items.IndexOf(id), 1, FuelCan.Used(can, left)));
        }

        static IEnumerator ItemHands()
        {
            Vector3 site = ItemSite(5, 5);
            yield return Night(false);
            Vehicle car = VehicleSystem.instance.Spawn("jipe", site + new Vector3(0f, 0.15f, 3.5f), Quaternion.Euler(0f, 90f, 0f), Swatch.ClothBlue);
            car.ServerSetup(car.maxHealth, 1f);
            yield return new WaitForSeconds(1.5f);
            Vector3 feet = site + new Vector3(0f, 0.05f, -1.6f);
            foreach (string id in new[] { FuelCan.smallId, FuelCan.largeId })
            {
                string tag = id == FuelCan.smallId ? "p" : "g";
                float capacity = FuelCan.Capacity(Game.items.Find(id));
                foreach (float share in new[] { 1f, 0.45f, 0f })
                {
                    player.inventory.ServerClear();
                    Fill(id, capacity * share);
                    yield return Hold(id);
                    yield return Arrive(feet, feet + new Vector3(0f, 1.4f, 6f));
                    pilot.Shot($"mao_{tag}_{share * 100f:0}");
                    yield return null;
                    if (share != 0.45f) continue;
                    player.cameraRig.SetThirdPerson(true);
                    yield return new WaitForSeconds(0.9f);
                    Portraits("corpo_" + tag);
                    GameInput.simulatedMove = new Vector2(0f, 1f);
                    yield return new WaitForSeconds(0.45f);
                    Portraits("andando_" + tag);
                    GameInput.simulatedMove = Vector2.zero;
                    player.cameraRig.SetThirdPerson(false);
                    yield return new WaitForSeconds(0.5f);
                }
                player.inventory.ServerClear();
                Fill(id, capacity);
                yield return Hold(id);
                foreach (bool third in new[] { false, true })
                {
                    car.ServerSetup(car.maxHealth, 1f);
                    ItemStack held = player.inventory.heldStack;
                    player.inventory.ServerSetFuel(player.inventory.heldLocation, held.definition, capacity);
                    yield return Arrive(site + new Vector3(0f, 0.05f, 1.6f), car.center);
                    player.cameraRig.SetThirdPerson(third);
                    yield return new WaitForSeconds(0.5f);
                    GameInput.SimulatePress(GameButton.Interact);
                    yield return new WaitForSeconds(0.75f);
                    if (!third) pilot.Shot("despeja_" + tag);
                    else Portraits("despejando_" + tag);
                    yield return new WaitForSeconds(0.5f);
                    if (!third) pilot.Shot("despeja2_" + tag);
                    yield return new WaitForSeconds(4f);
                }
                player.cameraRig.SetThirdPerson(false);
            }
            player.inventory.ServerClear();
            for (int i = 0; i < 4; i++)
            {
                WorldItem.ServerSpawn(new ItemStack(Game.items.IndexOf(FuelCan.smallId), 1, i * 90), site + new Vector3(-1.8f + i * 0.8f, 0.3f, -4.2f));
                if (i < 3) WorldItem.ServerSpawn(new ItemStack(Game.items.IndexOf(FuelCan.largeId), 1, i * 500), site + new Vector3(-1.4f + i * 1.1f, 0.3f, -3.2f));
            }
            yield return Stand(site + new Vector3(-0.3f, 0.05f, -6.2f), site + new Vector3(-0.3f, 0.3f, -3.6f));
            yield return new WaitForSeconds(1f);
            pilot.Shot("chao");
            yield return null;
            Fill(FuelCan.smallId, 30f);
            Fill(FuelCan.smallId, 12f);
            Fill(FuelCan.largeId, 75f);
            foreach (string id in new[] { "gerador_silencioso", "armario_reforcado" }) player.inventory.ServerAdd(new ItemStack(Game.items.IndexOf(id), 1));
            yield return new WaitForSeconds(0.5f);
            Game.ui.OpenInventory();
            yield return new WaitForSeconds(1f);
            pilot.Shot("inventario");
            yield return null;
        }

        static void Portraits(string name)
        {
            Transform body = player.transform;
            Vector3 chest = body.position + Vector3.up * 0.95f;
            Take(name + "_a", chest + body.rotation * new Vector3(1.7f, 0.35f, 2.1f), chest, 46f);
            Take(name + "_b", chest + body.rotation * new Vector3(-1.5f, 0.35f, 2.2f), chest, 46f);
            Take(name + "_c", chest + body.rotation * new Vector3(2.4f, 0.3f, -0.9f), chest, 46f);
        }
    }
}
