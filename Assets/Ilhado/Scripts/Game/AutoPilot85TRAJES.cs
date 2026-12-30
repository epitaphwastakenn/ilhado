using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(1000)]
    public class CastNetClient : MonoBehaviour
    {
        void Start() => StartCoroutine(AutoPilot5W.CastClientScript());

        void Update() => AutoPilot5W.TickClient();
    }

    public static class AutoPilot85TRAJES
    {
        public static void Register() => AutoPilot5W.RegisterCast();
    }

    public static partial class AutoPilot5W
    {
        static readonly string[] arcanist = { "capuz_arcanista", "manto_arcanista", "cinto_arcanista", "calca_arcanista" };
        static readonly string[] gunner = { "capacete_artilheiro", "camisa_artilheiro", "cartucheira_artilheiro", "calca_artilheiro" };

        internal static void RegisterCast()
        {
            AutoPilot.RegisterMode("trajes85", (pilot, player, t) => Drive(pilot, player, t, CastTour));
            AutoPilot.RegisterMode("trajes85rede", (pilot, player, t) => Drive(pilot, player, t, CastNet));
            string[] args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-trajes85rede") < 0 || System.Array.IndexOf(args, "client") < 0) return;
            var holder = new GameObject("CastNetClient");
            Object.DontDestroyOnLoad(holder);
            holder.AddComponent<CastNetClient>();
        }

        static IEnumerator Clothe(PlayerAgent target, string gun, params string[] ids)
        {
            wantFire = false;
            target.inventory.ServerClear();
            foreach (string id in ids) target.inventory.model.equipment[(int)ItemRules.SlotFor(Game.items.Find(id).clothingSlot)] = Game.items.Create(id, 1);
            WeaponDefinition weapon = gun != null ? Game.items.Find(gun).weapon : null;
            if (gun != null) DebugCheats.Give(target, gun, 1);
            else DebugCheats.Give(target, "coin", 1);
            if (weapon != null && weapon.ammoItem != null) DebugCheats.Give(target, weapon.ammoItem.id, 180);
            target.stats.Recalculate(target.inventory.model);
            yield return new WaitForSeconds(1.2f);
            target.inventory.ServerSelect(0);
            target.inventory.ServerSelect(gun != null ? 1 : 0);
            yield return new WaitForSeconds(1f);
        }

        static string Named(string[] ids) => ids.Length == 0 ? "sem roupa" : ids.Length == 4 ? "conjunto " + ClothingSets.Find(ids[0]).name : string.Join(" + ", ids);

        static string Values(PlayerAgent player) => $"dano mágico {player.stats.Get(StatId.MagicDamagePercent):0}%, energia {player.stats.Get(StatId.MagicEnergyPercent):0}%, regeneração {player.stats.Get(StatId.MagicRegenPercent):0}%, recarga {player.stats.Get(StatId.ReloadSpeedPercent):0}%, pente {player.stats.Get(StatId.MagazinePercent):0}%, recuo -{player.stats.Get(StatId.RecoilReductionPercent):0}%, dispersão -{player.stats.Get(StatId.SpreadReductionPercent):0}%";

        static IEnumerator CastTour(AutoPilot pilot, PlayerAgent player)
        {
            string parts = Option("-parte", "fmid");
            player.vitals.godMode = true;
            CharacterLibrary.Load(player.model.library);
            foreach (string id in arcanist.Concat(gunner))
            {
                ItemDefinition item = Game.items.Find(id);
                Expect(item != null && item.icon != null && item.mesh != null && item.effects.Length > 0, id + " existe com ícone, modelo e passiva");
                if (item != null) CastLoot(item);
            }
            if (parts.Contains("f")) yield return CastPortraits();
            yield return Hall(player);
            Listen(player);
            SetClock(false, 0.5f);
            Game.enemies.ServerKillAll(hall, 200f);
            if (parts.Contains("d")) yield return CastTips(player);
            if (parts.Contains("i")) yield return CastPoses(player);
            if (parts.Contains("m")) yield return CastMeasure(player);
        }

        static void CastLoot(ItemDefinition item)
        {
            var found = new List<string>();
            foreach (LootTable table in Game.data.lootTables)
            {
                float total = table.entries.Sum(entry => entry.weight);
                float mine = table.entries.Where(entry => entry.item == item).Sum(entry => entry.weight);
                if (mine > 0f) found.Add($"{table.name} {100f * mine / total:0.00}%");
            }
            pilot.Note(item.id + " por sorteio: " + string.Join(", ", found));
        }

        static IEnumerator CastPortraits()
        {
            string[][] looks = { arcanist, gunner, arcanist.Append("mochila_militar").ToArray(), gunner.Append("mochila_viagem").ToArray() };
            for (int side = 0; side < 2; side++)
            {
                var cells = new List<CharacterPortraits.Request>();
                foreach (string[] look in looks)
                {
                    foreach (float yaw in new[] { 0f, 35f, 180f })
                    {
                        CharacterProfile profile = CharacterProfile.Default();
                        if (side == 1) profile[Trait.Silhouette] = CharacterSilhouette.feminine;
                        if (side == 1) profile[Trait.Hair] = 8;
                        cells.Add(new CharacterPortraits.Request { profile = profile, frame = new PortraitFrame(yaw, 5f, 0f, 1f, 2.15f), dress = model => Put(model, look) });
                    }
                }
                yield return Contact("retratos_" + (side == 0 ? "masculino" : "feminino"), 480, 620, 6, cells);
            }
            var mixed = new List<CharacterPortraits.Request>();
            string[][] mixes = { new[] { "capuz_arcanista", "jaqueta", "calca_jeans" }, new[] { "manto_arcanista", "colete_pesado", "calca_cargo" }, new[] { "manto_arcanista", "kilt", "bone" }, new[] { "manto_arcanista", "peitoral_cavaleiro", "grevas_cavaleiro", "elmo_cavaleiro" }, new[] { "cinto_arcanista", "poncho", "calca_jeans" }, new[] { "calca_arcanista", "regata" }, new[] { "capacete_artilheiro", "terno", "calca_social", "oculos_sol" }, new[] { "camisa_artilheiro", "colete_tatico", "calca_arcanista" }, new[] { "cartucheira_artilheiro", "manto_arcanista", "calca_jeans" }, new[] { "cartucheira_artilheiro", "casaco_ladrao", "calca_combate" }, new[] { "calca_artilheiro", "moletom", "colete_cacador" }, new[] { "cinto_arcanista", "casaco_inverno", "calca_artilheiro", "capuz_arcanista" } };
            for (int i = 0; i < mixes.Length; i++)
            {
                string[] mix = mixes[i];
                CharacterProfile profile = CharacterProfile.Default();
                if (i % 2 == 1) profile[Trait.Silhouette] = CharacterSilhouette.feminine;
                foreach (float yaw in new[] { 25f, 200f }) mixed.Add(new CharacterPortraits.Request { profile = profile, frame = new PortraitFrame(yaw, 5f, 0f, 1f, 2.15f), dress = model => Put(model, mix) });
            }
            yield return Contact("misturas", 360, 480, 8, mixed);
        }

        static void Put(CharacterModel model, string[] ids)
        {
            foreach (EquipSlot slot in InventoryRules.clothingSlots) model.SetClothing(slot, ids.Select(id => Game.items.Find(id)).FirstOrDefault(item => item != null && ItemRules.SlotFor(item.clothingSlot) == slot));
        }

        static IEnumerator Contact(string name, int width, int height, int columns, List<CharacterPortraits.Request> cells)
        {
            UiRoot ui = Object.FindAnyObjectByType<UiRoot>();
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
            for (int i = 0; i < cells.Count; i++)
            {
                RenderTexture.active = cells[i].target;
                image.ReadPixels(new Rect(0, 0, width, height), i % columns * width, (rows - 1 - i / columns) * height);
                RenderTexture.active = null;
                cells[i].target.Release();
            }
            File.WriteAllBytes(Path.Combine(pilot.shotFolder, name + ".png"), image.EncodeToPNG());
            Object.Destroy(image);
            Object.Destroy(studio.gameObject);
        }

        static IEnumerator CastTips(PlayerAgent player)
        {
            var shows = new (string name, string hover, string[] ids)[] { ("dica_meia", "manto_arcanista", arcanist.Take(2).ToArray()), ("dica_inteira", "manto_arcanista", arcanist), ("dica_artilheiro", "cartucheira_artilheiro", gunner), ("selo", null, arcanist.Take(3).ToArray()) };
            foreach (var show in shows)
            {
                yield return Clothe(player, "cajado_lume", show.ids);
                Game.ui.ShowTab(ScreenTab.Inventory);
                yield return new WaitForSeconds(1.2f);
                EquipmentView view = Object.FindAnyObjectByType<EquipmentView>();
                if (show.hover != null)
                {
                    ItemDefinition item = Game.items.Find(show.hover);
                    InventorySlot slot = view.SlotFor(ItemRules.SlotFor(item.clothingSlot));
                    InventoryScreen screen = Object.FindAnyObjectByType<InventoryScreen>();
                    screen.ShowTooltip(slot, item, slot.stack, TooltipContext.Equipped, RectTransformUtility.WorldToScreenPoint(InventoryUi.EventCamera((RectTransform)slot.transform), slot.transform.position));
                }
                else view.HoverSet();
                yield return new WaitForSeconds(0.4f);
                pilot.Shot(show.name);
                yield return new WaitForSeconds(0.4f);
                Game.ui.CloseAll();
                yield return new WaitForSeconds(0.3f);
            }
            pilot.Note(InventoryText.SetTip(ClothingSets.Find("manto_arcanista"), player.inventory.model.equipment).Replace("\n", " | "));
        }

        static IEnumerator CastPoses(PlayerAgent player)
        {
            foreach (var look in new[] { ("manga", "fuzil_ak", arcanist), ("arcanista", "cajado_lume", arcanist.Append("mochila_pequena").ToArray()), ("artilheiro", "fuzil_ak", gunner.Append("mochila_militar").ToArray()) })
            {
                string tag = look.Item1;
                player.ServerTeleport(hall + new Vector3(0f, 0.1f, 6f), 0f);
                yield return Clothe(player, look.Item2, look.Item3);
                yield return Face(player, hall + new Vector3(0f, 1.6f, 30f), 0.6f);
                while (!player.model.lookReady || player.model.lookBusy) yield return null;
                yield return new WaitForSeconds(1f);
                pilot.Shot(tag + "_primeira");
                yield return new WaitForSeconds(0.4f);
                player.cameraRig.SetThirdPerson(true);
                yield return new WaitForSeconds(0.8f);
                Shoot(player, tag + "_frente", new Vector3(0.5f, 1.35f, 2.6f), 0.98f);
                yield return new WaitForSeconds(0.3f);
                Shoot(player, tag + "_costas", new Vector3(-1.2f, 1.6f, -2.4f), 0.98f);
                yield return new WaitForSeconds(0.3f);
                wantCrouch = true;
                yield return new WaitForSeconds(0.9f);
                Shoot(player, tag + "_agachado", new Vector3(-1.6f, 1.1f, 2f), 0.65f);
                yield return new WaitForSeconds(0.3f);
                wantCrouch = false;
                yield return new WaitForSeconds(0.6f);
                wantMove = Vector2.up;
                yield return new WaitForSeconds(0.7f);
                Shoot(player, tag + "_andando", new Vector3(2.4f, 1.2f, 1.2f), 0.9f);
                yield return new WaitForSeconds(0.35f);
                Shoot(player, tag + "_andando2", new Vector3(-2.2f, 1.2f, 1.5f), 0.9f);
                wantMove = Vector2.zero;
                yield return new WaitForSeconds(0.4f);
                player.ServerTeleport(hall + new Vector3(0f, 0.1f, 6f), 0f);
                SetClock(true, 0.5f);
                yield return new WaitForSeconds(1.5f);
                Shoot(player, tag + "_noite", new Vector3(-1.1f, 1.4f, 2.3f), 1f);
                SetClock(false, 0.5f);
                player.cameraRig.SetThirdPerson(false);
                yield return new WaitForSeconds(0.6f);
            }
        }

        static void Shoot(PlayerAgent player, string name, Vector3 offset, float height) => pilot.DroneShot(name, player.transform.TransformPoint(offset), player.transform.position + Vector3.up * height, 42f, 600f);

        static IEnumerator Empty(PlayerAgent player, System.Action<int, float> done)
        {
            WeaponController weapon = player.weapon;
            float limit = Time.time + 25f;
            while (weapon.energy01 < 1f && Time.time < limit) yield return null;
            int before = shots;
            limit = Time.time + 25f;
            while (weapon.castsLeft > 0 && Time.time < limit) yield return Tap(player);
            int spent = shots - before;
            float dry = Time.time;
            float left = weapon.energy01;
            while (weapon.energy01 < 1f && Time.time < limit + 25f) yield return null;
            done(spent, (Time.time - dry) / Mathf.Max(0.01f, 1f - left));
        }

        static IEnumerator Reload(PlayerAgent player, System.Action<int, float> done)
        {
            WeaponController weapon = player.weapon;
            for (int i = 0; i < 2; i++) yield return Tap(player);
            yield return new WaitForSeconds(0.5f);
            GameInput.SimulatePress(GameButton.Reload);
            float limit = Time.time + 2f;
            while (!weapon.isReloading && Time.time < limit) yield return null;
            float began = Time.time;
            limit = Time.time + 8f;
            while (weapon.isReloading && Time.time < limit) yield return null;
            float took = Time.time - began;
            yield return new WaitForSeconds(0.4f);
            done(weapon.ammoInMagazine, took);
        }

        static IEnumerator CastMeasure(PlayerAgent player)
        {
            player.ServerTeleport(hall + new Vector3(0f, 0.1f, 0f), 0f);
            AimPlate plate = AimPlate.Create("Alvo", hall + new Vector3(0f, 1.6f, 12f), new Vector3(3f, 3.2f, 0.4f), Color.red);
            Physics.SyncTransforms();
            WeaponDefinition staff = Game.items.Find("cajado_lume").weapon;
            float plainRefill = 0f;
            foreach (string[] ids in new[] { new string[0], new[] { "capuz_arcanista" }, new[] { "manto_arcanista" }, new[] { "cinto_arcanista" }, new[] { "calca_arcanista" }, arcanist.Take(2).ToArray(), arcanist })
            {
                yield return Clothe(player, "cajado_lume", ids);
                yield return Face(player, plate.transform.position, 0.7f);
                plate.Clear();
                yield return Tap(player);
                yield return new WaitForSeconds(0.7f);
                float hit = plate.hits > 0 ? plate.total / plate.hits : 0f;
                float wanted = staff.damage * (1f + player.stats.Get(StatId.MagicDamagePercent) / 100f);
                int spent = 0;
                float refill = 0f;
                int promised = MagicRules.CastsIn(staff, 1f, player.stats);
                yield return Empty(player, (count, seconds) => { spent = count; refill = seconds; });
                if (ids.Length == 0) plainRefill = refill;
                float quick = plainRefill / Mathf.Max(0.1f, refill);
                Expect(Near(hit, wanted, 0.15f) && spent >= promised && spent <= promised + 2, $"dono, {Named(ids)}: {hit:0.0} de dano por lume (esperado {wanted:0.0}), {spent} conjurações até secar (contador dizia {promised}), enche em {refill:0.0} s (×{quick:0.00}) [{Values(player)}]");
            }
            float plainReload = 0f;
            foreach (string[] ids in new[] { new string[0], new[] { "capacete_artilheiro" }, new[] { "camisa_artilheiro" }, new[] { "cartucheira_artilheiro" }, new[] { "calca_artilheiro" }, gunner })
            {
                yield return Clothe(player, "fuzil_ak", ids);
                int rounds = 0;
                float took = 0f;
                yield return Reload(player, (count, seconds) => { rounds = count; took = seconds; });
                if (ids.Length == 0) plainReload = took;
                WeaponDefinition gun = player.weapon.heldWeapon;
                float wanted = gun.reloadTime / player.stats.Multiplier(StatId.ReloadSpeedPercent);
                int size = Mathf.RoundToInt(gun.magazineSize * player.stats.Multiplier(StatId.MagazinePercent));
                Expect(rounds == size && Near(took, wanted, 0.2f), $"dono, {Named(ids)}: pente {rounds} (esperado {size}), recarga {took:0.00} s (esperado {wanted:0.00}, sem roupa {plainReload:0.00}) [{Values(player)}]");
            }
            Object.Destroy(plate.gameObject);
        }

        static IEnumerator CastNet(AutoPilot pilot, PlayerAgent player)
        {
            float limit = Time.time + 200f;
            while (Game.players.Count < 2 && Time.time < limit) yield return null;
            Vector3 feet = BuildRange(null, 100f, netHeight);
            AimPlate plate = AimPlate.Create("Alvo", feet + new Vector3(0f, 1.6f, 11f), new Vector3(3f, 3.2f, 0.3f), Color.gray);
            player.vitals.godMode = true;
            player.ServerTeleport(feet + new Vector3(3.4f, 0.1f, 3f), -120f);
            PlayerAgent guest = null;
            float settled = 0f;
            limit = Time.time + 200f;
            while (settled < 3f && Time.time < limit)
            {
                guest = Other(player);
                bool there = guest != null && Vector3.Distance(guest.transform.position, feet) < 3f;
                settled = there ? settled + 0.5f : 0f;
                if (!there && guest != null) guest.ServerTeleport(feet + Vector3.up * 0.1f, 0f);
                yield return new WaitForSeconds(0.5f);
            }
            if (settled < 3f || guest == null)
            {
                Expect(false, "convidado não chegou");
                yield break;
            }
            guest.vitals.godMode = true;
            WeaponDefinition staff = Game.items.Find("cajado_lume").weapon;
            foreach (string[] ids in new[] { new string[0], arcanist })
            {
                yield return Clothe(guest, "cajado_lume", ids);
                plate.Clear();
                yield return new WaitForSeconds(24f);
                if (CombatLibrary.canRender && ids.Length > 0) Shoot(guest, "convidado_arcanista", new Vector3(1.1f, 1.4f, 2.4f), 1f);
                float wanted = staff.damage * (1f + guest.stats.Get(StatId.MagicDamagePercent) / 100f);
                float hit = plate.hits > 0 ? plate.total / plate.hits : 0f;
                int promised = MagicRules.CastsIn(staff, 1f, guest.stats);
                Expect(Near(hit, wanted, 0.15f) && plate.hits >= promised, $"servidor, convidado com {Named(ids)}: aceitou {plate.hits} conjurações, {hit:0.0} de dano por lume (esperado {wanted:0.0}), contador {promised} [{Values(guest)}]");
            }
            foreach (string[] ids in new[] { new string[0], gunner })
            {
                yield return Clothe(guest, "fuzil_ak", ids);
                yield return new WaitForSeconds(9f);
                if (CombatLibrary.canRender && ids.Length > 0) Shoot(guest, "convidado_artilheiro", new Vector3(1.1f, 1.4f, 2.4f), 1f);
                WeaponDefinition gun = Game.items.Find("fuzil_ak").weapon;
                int size = Mathf.RoundToInt(gun.magazineSize * guest.stats.Multiplier(StatId.MagazinePercent));
                Expect(guest.inventory.heldStack.data == size, $"servidor, convidado com {Named(ids)}: pente {guest.inventory.heldStack.data} (esperado {size}) [{Values(guest)}]");
            }
            CharacterWear seen = guest.model.CurrentWear();
            Expect(seen.shirt == CharacterGarments.gunnerShirt && seen.hat == CharacterHeadgear.firstCastHat + 1 || !CombatLibrary.canRender, $"dono vê o convidado vestido (camisa {seen.shirt}, chapéu {seen.hat})");
        }

        public static IEnumerator CastClientScript()
        {
            while (Game.session == null || Game.session.state != SessionState.InGame || Game.localPlayer == null || !Game.worldReady || !Game.localPlayer.IsSpawned || Game.localPlayer.transform.position.y < netHeight - 20f) yield return null;
            PlayerAgent player = Game.localPlayer;
            pilot = Object.FindAnyObjectByType<AutoPilot>();
            pilot.enabled = false;
            scripted = true;
            GameSettings.thirdPerson = false;
            player.cameraRig.SetThirdPerson(false);
            Vector3 feet = BuildRange(null, 100f, netHeight);
            AimPlate.Create("Alvo", feet + new Vector3(0f, 1.6f, 11f), new Vector3(3f, 3.2f, 0.3f), Color.gray);
            Listen(player);
            string done = null;
            while (player != null && player.IsSpawned)
            {
                WeaponDefinition weapon = player.weapon.heldWeapon;
                string now = weapon == null ? null : weapon.name + ClothingSets.Worn(ClothingSets.Find(arcanist[0]), player.inventory.model.equipment) + ClothingSets.Worn(ClothingSets.Find(gunner[0]), player.inventory.model.equipment);
                if (now == null || now == done)
                {
                    yield return null;
                    continue;
                }
                yield return new WaitForSeconds(0.6f);
                if (player.weapon.heldWeapon != weapon) continue;
                now = weapon.name + ClothingSets.Worn(ClothingSets.Find(arcanist[0]), player.inventory.model.equipment) + ClothingSets.Worn(ClothingSets.Find(gunner[0]), player.inventory.model.equipment);
                done = now;
                yield return Face(player, feet + new Vector3(0f, 1.6f, 11f), 0.7f);
                if (weapon.isMagic)
                {
                    int promised = player.weapon.castsLeft;
                    yield return Empty(player, (count, seconds) => Debug.Log($"[TRAJES] convidado {now}: contador {promised}, {count} conjurações, enche em {seconds:0.0} s [{Values(player)}]"));
                }
                else yield return Reload(player, (count, seconds) => Debug.Log($"[TRAJES] convidado {now}: pente {count}, recarga {seconds:0.00} s [{Values(player)}]"));
            }
        }
    }
}
