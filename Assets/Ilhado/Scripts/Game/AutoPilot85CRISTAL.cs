using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5W
    {
        static readonly string[] crystalLooted = { "crate_core", "crate_deadzone", "crate_nobre", "crate_castelo", "crate_mina" };

        static void RegisterCrystal()
        {
            AutoPilot.RegisterMode("cristalProva", (pilot, player, t) => Drive(pilot, player, t, CrystalProof));
            AutoPilot.RegisterMode("cristalFotos", (pilot, player, t) => Drive(pilot, player, t, CrystalPictures));
            AutoPilot.RegisterMode("cristalRede", (pilot, player, t) => Drive(pilot, player, t, Game.isHost ? CrystalHost : CrystalGuest));
            AutoPilot.ShareMode("cristalRede");
        }

        static uint Charged(string gun, int wear, params string[] others) => OverCrystal.WithWear(Parts(gun, others.Append(OverCrystal.itemId).ToArray()), wear);

        static IEnumerator CrystalProof(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 200f);
            Listen(player);
            yield return new WaitForSeconds(0.6f);
            CrystalTables();
            yield return CrystalShots(player, feet);
            yield return CrystalFade(player, feet);
            yield return CrystalReload(player);
            yield return CrystalBench(player);
            yield return CrystalKick(player, feet);
        }

        static void CrystalTables()
        {
            AttachmentInfo muffler = Attachments.Find("supressor");
            AttachmentInfo info = Attachments.Find(OverCrystal.itemId);
            var fitting = new List<string>();
            var wrong = new List<string>();
            var bad = new List<string>();
            foreach (string id in WeaponMounts.ids)
            {
                ItemDefinition gun = Game.items.Find(id);
                if (gun == null) continue;
                bool fits = Attachments.Fits(gun, info);
                if (fits != Attachments.Fits(gun, muffler)) wrong.Add(id);
                if (!fits) continue;
                fitting.Add(id);
                WeaponDefinition plain = gun.weapon;
                WeaponDefinition lit = WeaponFit.Of(gun, Charged(id, 4));
                WeaponDefinition dead = WeaponFit.Of(gun, Charged(id, OverCrystal.spent));
                bool ok = lit.hitscan && Mathf.Abs(lit.damage / plain.damage - OverCrystal.damageGain) < 0.001f && lit.falloffStart > plain.falloffStart * 1.5f;
                for (int i = 0; i < plain.recoilPattern.Length; i++) ok &= Mathf.Abs(lit.recoilPattern[i].y - plain.recoilPattern[i].y * OverCrystal.riseGain) < 0.001f && Mathf.Abs(lit.recoilPattern[i].x - plain.recoilPattern[i].x * OverCrystal.swayGain) < 0.001f && dead.recoilPattern[i] == plain.recoilPattern[i];
                ok &= dead.hitscan == plain.hitscan && dead.damage == plain.damage && dead.layerVolume == plain.layerVolume;
                ok &= lit == WeaponFit.Of(gun, Charged(id, 0)) && lit == WeaponFit.Of(gun, Charged(id, 30)) && lit != dead;
                ok &= WeaponFit.WholeMesh(gun, Charged(id, 9)).vertexCount > gun.mesh.vertexCount;
                if (!ok) bad.Add(id);
            }
            Expect(wrong.Count == 0 && fitting.Count > 10, $"encaixa onde o supressor encaixa: {fitting.Count} armas, diferenças: {string.Join(",", wrong)}");
            Expect(bad.Count == 0, $"aceso é instantâneo com +12% de dano e coice maior, apagado é a arma normal, uma arma só por nível: problemas {string.Join(",", bad)}");
            var counts = new List<string>();
            foreach (string id in fitting)
            {
                ItemDefinition gun = Game.items.Find(id);
                uint extra = Charged(id, 0);
                float pending = 0f;
                int count = 0;
                while (OverCrystal.IsLit(extra) && count < 1000)
                {
                    extra = OverCrystal.Spend(extra, gun.weapon, ref pending);
                    count++;
                }
                counts.Add(id + " " + count);
            }
            pilot.Note("tiros do cheio ao zero: " + string.Join(", ", counts));
            bool others = true;
            foreach (string part in new[] { "supressor", "freio_de_boca", "compensador", "quebra_chamas" })
            {
                uint extra = Parts("fuzil_m4", "mira_holografica", part, "lanca_granadas", "mira_laser");
                others &= OverCrystal.Canonical(extra) == extra && Attachments.Clean(Game.items.Find("fuzil_m4"), extra) == extra && Attachments.Installed(Game.items.Find("fuzil_m4"), extra, AttachSlot.Muzzle).id == part && !OverCrystal.IsMounted(extra);
            }
            others &= Attachments.Code(Bared("awp", 0), AttachSlot.Sight) == Attachments.factoryRemoved;
            Expect(others, "supressor, freio, compensador, quebra-chamas e luneta de fábrica continuam iguais");
            var holds = new List<string>();
            foreach (LootTable table in Game.data.lootTables) if (table != null && table.entries.Any(entry => entry.item != null && entry.item.id == OverCrystal.itemId)) holds.Add(table.id);
            Expect(holds.Count == crystalLooted.Length && holds.All(id => id.StartsWith(CavernMap.id)), "só no saque do Abismo: " + string.Join(", ", holds));
        }

        static IEnumerator CrystalShots(PlayerAgent player, Vector3 feet)
        {
            AimPlate plate = AimPlate.Create("Longe", feet + new Vector3(0f, 1.6f, 170f), new Vector3(6f, 6f, 0.4f), new Color(0.85f, 0.3f, 0.2f, 1f));
            foreach (string gun in new[] { "fuzil_m4", "fuzil_dmr", "escopeta_pump" })
            {
                float far = gun == "escopeta_pump" ? 24f : 170f;
                plate.transform.position = feet + new Vector3(0f, 1.6f, far);
                Physics.SyncTransforms();
                float[] flight = new float[2];
                float[] harm = new float[2];
                int[] hits = new int[2];
                for (int i = 0; i < 2; i++)
                {
                    yield return EquipFitted(player, gun, i == 0 ? 0u : Charged(gun, 0));
                    wantAim = true;
                    yield return Face(player, plate.transform.position, 0.9f);
                    plate.Clear();
                    yield return Trigger(player);
                    float fired = Time.time;
                    float limit = Time.time + 1.5f;
                    while (plate.hits == 0 && Time.time < limit) yield return null;
                    yield return new WaitForSeconds(0.1f);
                    flight[i] = plate.time - fired;
                    harm[i] = plate.total;
                    hits[i] = plate.hits;
                    wantAim = false;
                }
                Expect(hits[0] > 0 && hits[1] > 0 && flight[1] <= 0.0001f && (Game.items.Find(gun).weapon.hitscan ? flight[0] <= 0.0001f : flight[0] > (far > 100f ? 0.05f : 0.005f)) && harm[1] / hits[1] >= harm[0] / hits[0] * 1.11f, $"{gun} a {far:0} m: normal {flight[0] * 1000f:0} ms, {hits[0]} acertos e {harm[0]:0.0} de dano; com cristal {Mathf.Max(0f, flight[1]) * 1000f:0} ms, {hits[1]} acertos e {harm[1]:0.0}");
            }
            Object.Destroy(plate.gameObject);
        }

        static IEnumerator CrystalFade(PlayerAgent player, Vector3 feet)
        {
            yield return EquipFitted(player, "fuzil_m4", Charged("fuzil_m4", 30, "mira_holografica"));
            yield return Face(player, feet + new Vector3(0f, 1.2f, 60f), 0.4f);
            int version = player.weapon.heldVersion;
            int from = shots;
            int litShots = 0;
            float last = -1f;
            float longest = 0f;
            float lowestDraw = 1f;
            System.Action count = () =>
            {
                if (last > 0f) longest = Mathf.Max(longest, Time.time - last);
                last = Time.time;
                if (OverCrystal.IsLit(player.weapon.heldExtra)) litShots++;
            };
            onShot += count;
            wantFire = true;
            float limit = Time.time + 6f;
            while (shots - from < 22 && Time.time < limit)
            {
                lowestDraw = Mathf.Min(lowestDraw, player.weapon.drawProgress01);
                yield return null;
            }
            wantFire = false;
            onShot -= count;
            float interval = WeaponController.ShotInterval(player.weapon.heldWeapon, player.stats);
            yield return new WaitForSeconds(0.2f);
            uint extra = player.inventory.heldStack.extra;
            Expect(shots - from >= 22 && litShots < 22 && OverCrystal.IsMounted(extra) && !OverCrystal.IsLit(extra) && !player.weapon.heldWeapon.hitscan, $"zerou no meio da rajada: {litShots} tiros acesos de {shots - from}, cristal continua montado e apagado");
            Expect(player.weapon.heldVersion == version && lowestDraw >= 1f && longest < interval + 0.06f, $"a rajada não parou: maior intervalo {longest * 1000f:0} ms (cadência {interval * 1000f:0} ms), arma não foi sacada de novo");
            Expect(player.weapon.ammoInMagazine == player.inventory.heldStack.data, $"munição certa depois da troca: {player.weapon.ammoInMagazine}");
        }

        static IEnumerator CrystalReload(PlayerAgent player)
        {
            foreach (string gun in new[] { "fuzil_m4", "escopeta_pump" })
            {
                yield return EquipFitted(player, gun, Charged(gun, 30));
                DebugCheats.Give(player, Game.items.Find(gun).weapon.ammoItem.id, 40);
                player.inventory.ServerSetHeldData(1);
                yield return new WaitForSeconds(2.5f);
                int version = player.weapon.heldVersion;
                GameInput.SimulatePress(GameButton.Reload);
                float limit = Time.time + 1.5f;
                while (!player.weapon.isReloading && Time.time < limit) yield return null;
                yield return new WaitForSeconds(0.3f);
                bool before = player.weapon.isReloading;
                float progress = player.weapon.reloadProgress01;
                player.inventory.ServerSetHeldExtra(OverCrystal.WithWear(player.inventory.heldStack.extra, OverCrystal.spent));
                yield return null;
                yield return null;
                bool after = player.weapon.isReloading && player.weapon.reloadProgress01 >= progress;
                limit = Time.time + 8f;
                while (player.weapon.isReloading && Time.time < limit) yield return null;
                yield return new WaitForSeconds(0.3f);
                Expect(before && after && version == player.weapon.heldVersion && player.weapon.ammoInMagazine == player.weapon.magazineSize, $"{gun}: apagar no meio não corta a recarga, pente {player.weapon.ammoInMagazine}/{player.weapon.magazineSize}");
            }
        }

        static IEnumerator CrystalBench(PlayerAgent player)
        {
            ushort crystal = Game.items.IndexOf(OverCrystal.itemId);
            ushort shard = Game.items.IndexOf(OverCrystal.shardId);
            ushort gun = Game.items.IndexOf("fuzil_m4");
            PlayerInventory bag = player.inventory;
            yield return EquipFitted(player, "fuzil_m4", Charged("fuzil_m4", OverCrystal.spent, "mira_holografica"));
            ItemLocation at = bag.heldLocation;
            bag.ServerAdd(new ItemStack(shard, 3));
            yield return new WaitForSeconds(0.2f);
            bag.RequestMendCrystalRpc(at, gun);
            yield return new WaitForSeconds(0.2f);
            Expect(OverCrystal.WearOf(bag.heldStack.extra) == OverCrystal.spent && bag.ServerCount(shard) == 3, "longe da bancada não repara");
            CraftingStation bench = TestBench(player);
            yield return new WaitForSeconds(0.2f);
            int version = player.weapon.heldVersion;
            bag.RequestMendCrystalRpc(at, gun);
            yield return new WaitForSeconds(0.2f);
            int part = OverCrystal.WearOf(bag.heldStack.extra);
            Expect(part == OverCrystal.spent - 12 && bag.ServerCount(shard) == 0 && player.weapon.heldWeapon.hitscan && player.weapon.heldVersion == version, $"3 estilhaços reacendem até {OverCrystal.Percent(part)}%");
            bag.ServerAdd(new ItemStack(shard, 20));
            yield return null;
            bag.RequestMendCrystalRpc(at, gun);
            yield return new WaitForSeconds(0.2f);
            Expect(OverCrystal.WearOf(bag.heldStack.extra) == 0 && bag.ServerCount(shard) == 15, $"completar gasta só o que falta: sobraram {bag.ServerCount(shard)} de 20");
            bag.ServerSetHeldExtra(OverCrystal.WithWear(bag.heldStack.extra, 13));
            yield return new WaitForSeconds(0.2f);
            var restored = new InventoryModel(Game.items);
            restored.FromSave(JsonUtility.FromJson<InventorySave>(JsonUtility.ToJson(bag.ServerCapture())), Game.items);
            Expect(restored.Equipped(EquipSlot.Primary).extra == bag.heldStack.extra && OverCrystal.WearOf(restored.Equipped(EquipSlot.Primary).extra) == 13, "o save guarda a carga na arma");
            bag.RequestDetachRpc(at, gun, (byte)AttachSlot.Muzzle);
            yield return new WaitForSeconds(0.2f);
            bool loose = OverCrystal.TryBest(bag.model, crystal, out _, out ItemStack stack);
            Expect(loose && stack.data == 13 && !OverCrystal.IsMounted(bag.heldStack.extra) && !player.weapon.heldWeapon.hitscan, "tirar devolve o cristal com a mesma carga");
            restored = new InventoryModel(Game.items);
            restored.FromSave(JsonUtility.FromJson<InventorySave>(JsonUtility.ToJson(bag.ServerCapture())), Game.items);
            Expect(OverCrystal.TryBest(restored, crystal, out _, out ItemStack kept) && kept.data == 13, "o save guarda a carga do cristal solto");
            bag.RequestAttachRpc(at, gun, crystal);
            yield return new WaitForSeconds(0.2f);
            Expect(OverCrystal.WearOf(bag.heldStack.extra) == 13 && bag.ServerCount(crystal) == 0 && player.weapon.heldWeapon.hitscan, "recolocar mantém a carga");
            bag.ServerAdd(new ItemStack(crystal, 1, 25));
            bag.ServerAdd(new ItemStack(crystal, 1, 2));
            yield return null;
            bag.RequestAttachRpc(at, gun, crystal);
            yield return new WaitForSeconds(0.2f);
            Expect(OverCrystal.WearOf(bag.heldStack.extra) == 2 && bag.ServerCount(crystal) == 2, "entre vários, a bancada usa o mais inteiro e devolve o outro");
            DebugCheats.Give(player, "supressor", 1);
            yield return new WaitForSeconds(0.2f);
            bag.RequestAttachRpc(at, gun, Game.items.IndexOf("supressor"));
            yield return new WaitForSeconds(0.2f);
            Expect(Attachments.Has(bag.heldStack.extra, AttachSlot.Muzzle, Attachments.suppressor) && bag.ServerCount(crystal) == 3 && bag.heldStack.extra == Parts("fuzil_m4", "mira_holografica", "supressor"), "trocar pelo supressor devolve o cristal e não deixa resto de carga");
            Object.Destroy(bench.gameObject);
        }

        static IEnumerator CrystalKick(PlayerAgent player, Vector3 feet)
        {
            float[] climbs = new float[3];
            uint[] fits = { 0, Charged("fuzil_ak", 0), Charged("fuzil_ak", OverCrystal.spent) };
            for (int i = 0; i < 3; i++)
            {
                yield return EquipFitted(player, "fuzil_ak", fits[i]);
                yield return Face(player, feet + new Vector3(0f, 1.5f, 40f), 0.5f);
                float pitch = player.motor.pitch;
                int from = shots;
                float limit = Time.time + 5f;
                wantFire = true;
                while (shots - from < 10 && Time.time < limit) yield return null;
                climbs[i] = Mathf.DeltaAngle(player.motor.pitch, pitch);
                wantFire = false;
                yield return new WaitForSeconds(0.6f);
            }
            Expect(climbs[1] > climbs[0] * 1.35f && climbs[1] < climbs[0] * 1.8f && climbs[2] < climbs[0] * 1.2f, $"AK em 10 tiros sobe {climbs[0]:0.0}°, com cristal {climbs[1]:0.0}°, com cristal apagado {climbs[2]:0.0}°");
        }

        static IEnumerator CrystalPictures(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 80f);
            Listen(player);
            Target(feet, 0f, 14f);
            Target(feet, 5f, 34f);
            Vector3 aim = feet + new Vector3(0f, 1.35f, 14f);
            yield return new WaitForSeconds(0.6f);
            foreach (string gun in new[] { "fuzil_m4", "pistola", "awp" })
            {
                player.cameraRig.SetThirdPerson(false);
                yield return EquipFitted(player, gun, Charged(gun, 0, "mira_holografica"));
                yield return Face(player, aim, 0.5f);
                Picture(gun + "_1_quadril");
                yield return Trigger(player);
                Picture(gun + "_2_tiro");
                yield return null;
                Picture(gun + "_3_tiro");
                yield return new WaitForSeconds(0.05f);
                Picture(gun + "_4_raio");
                yield return new WaitForSeconds(0.8f);
                wantAim = true;
                yield return Face(player, aim, 0.9f);
                Picture(gun + "_5_mira");
                yield return Trigger(player);
                yield return null;
                Picture(gun + "_6_mira_tiro");
                wantAim = false;
                yield return new WaitForSeconds(0.6f);
                player.cameraRig.SetThirdPerson(true);
                yield return new WaitForSeconds(0.6f);
                Portrait(player, gun + "_7_corpo", new Vector3(-0.95f, 0.15f, 1.3f), 40f);
                yield return Trigger(player);
                yield return null;
                Portrait(player, gun + "_8_corpo_tiro", new Vector3(-2.6f, 0.5f, 2.2f), 60f);
                yield return new WaitForSeconds(0.8f);
                yield return Trigger(player);
                pilot.DroneShot(gun + "_9_raio", feet + new Vector3(-7f, 3f, 5f), feet + new Vector3(0f, 1.2f, 7f), 70f, 400f);
                yield return new WaitForSeconds(0.6f);
            }
            player.cameraRig.SetThirdPerson(false);
            foreach (string gun in new[] { "pistola", "pistola_22", "carabina_22", "smg", "fuzil_ak" })
            {
                yield return EquipFitted(player, gun, Charged(gun, 0));
                wantAim = true;
                yield return Face(player, aim, 0.9f);
                Picture("ferro_" + gun);
                wantAim = false;
            }
            foreach (int wear in new[] { 14, 24, OverCrystal.spent })
            {
                yield return EquipFitted(player, "fuzil_m4", Charged("fuzil_m4", wear));
                yield return Face(player, aim, 0.4f);
                Picture("gasto_" + wear);
            }
            yield return EquipFitted(player, "fuzil_m4", Charged("fuzil_m4", 30));
            yield return Face(player, aim, 0.4f);
            wantFire = true;
            while (OverCrystal.IsLit(player.weapon.heldExtra)) yield return null;
            wantFire = false;
            yield return null;
            Picture("apaga_1");
            yield return new WaitForSeconds(0.15f);
            Picture("apaga_2");
            yield return new WaitForSeconds(0.6f);
            CraftingStation bench = TestBench(player);
            player.inventory.ServerSetHeldExtra(Charged("fuzil_m4", 18, "mira_holografica"));
            player.inventory.ServerAdd(Game.items.Create(OverCrystal.shardId, 12));
            player.inventory.ServerAdd(Game.items.Create(OverCrystal.itemId, 1, 7));
            yield return new WaitForSeconds(0.5f);
            Game.ui.OpenAttachments(bench);
            yield return new WaitForSeconds(0.4f);
            Game.ui.attachments.PickSlot(AttachSlot.Muzzle);
            yield return new WaitForSeconds(1f);
            Picture("tela_1_bancada");
            Expect(Game.ui.attachments.canMend, "botão de reparar aceso na tela");
            Game.ui.attachments.Mend();
            yield return new WaitForSeconds(0.8f);
            Picture("tela_2_reparado");
            Expect(OverCrystal.WearOf(player.inventory.heldStack.extra) == 0 && !Game.ui.attachments.canMend, "reparou pela tela");
            Game.ui.CloseAll();
            yield return new WaitForSeconds(0.3f);
            Game.ui.inventory.Open();
            yield return new WaitForSeconds(0.8f);
            if (OverCrystal.TryBest(player.inventory.model, Game.items.IndexOf(OverCrystal.itemId), out _, out ItemStack loose)) Game.ui.inventory.ShowTooltip(player, loose.definition, loose, default, new Vector2(Screen.width * 0.32f, Screen.height * 0.72f));
            yield return new WaitForSeconds(0.6f);
            Picture("tela_3_inventario");
        }

        static IEnumerator CrystalWait(PlayerAgent player, System.Action<PlayerAgent> found)
        {
            PlayerAgent other = null;
            float limit = Time.time + 110f;
            while (other == null && Time.time < limit)
            {
                foreach (PlayerAgent one in Game.players) if (one != null && one != player && one.IsSpawned && one.isIdentified && one.weapon != null) other = one;
                yield return null;
            }
            if (other == null) Expect(false, "o outro jogador não chegou");
            found(other);
        }

        static IEnumerator CrystalHost(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 100f, netHeight);
            Listen(player);
            yield return EquipFitted(player, "fuzil_ak", Charged("fuzil_ak", 15));
            PlayerAgent guest = null;
            yield return CrystalWait(player, other => guest = other);
            if (guest == null) yield break;
            yield return new WaitForSeconds(4f);
            guest.vitals.godMode = true;
            guest.ServerTeleport(feet + new Vector3(3f, 0.1f, 0f), 0f);
            AimPlate plate = AimPlate.Create("AlvoRede", feet + new Vector3(3f, 1.6f, 80f), new Vector3(8f, 8f, 0.4f), new Color(0.85f, 0.3f, 0.2f, 1f));
            guest.inventory.ServerClear();
            guest.inventory.ServerAdd(Game.items.Create("fuzil_m4", 1, 30, Charged("fuzil_m4", 29, "mira_holografica")));
            guest.inventory.ServerAdd(Game.items.Create(OverCrystal.shardId, 8));
            guest.inventory.ServerSelect(1);
            yield return new WaitForSeconds(5f);
            for (int i = 0; i < 6; i++)
            {
                yield return Face(player, feet + new Vector3(-2f, 1.4f, 60f), 0.4f);
                yield return Trigger(player);
                yield return new WaitForSeconds(0.5f);
            }
            float limit = Time.time + 30f;
            int version = guest.weapon.heldVersion;
            while (OverCrystal.IsLit(guest.inventory.heldStack.extra) && Time.time < limit) yield return null;
            Expect(!OverCrystal.IsLit(guest.inventory.heldStack.extra) && plate.hits >= 8, $"convidado atirou com o cristal até apagar: {plate.hits} acertos a 80 m, {plate.total:0} de dano no servidor");
            yield return new WaitForSeconds(1f);
            Expect(guest.weapon.heldVersion == version && !guest.weapon.heldWeapon.hitscan, "no anfitrião a arma dele apagou sem trocar de mão");
            limit = Time.time + 30f;
            CraftingStation bench = TestBench(guest);
            while (OverCrystal.WearOf(guest.inventory.heldStack.extra) != 0 && Time.time < limit)
            {
                bench.transform.position = guest.transform.position + new Vector3(1.2f, 0f, 0.6f);
                yield return null;
            }
            Expect(OverCrystal.WearOf(guest.inventory.heldStack.extra) == 0 && guest.inventory.ServerCount(Game.items.IndexOf(OverCrystal.shardId)) == 0 && guest.weapon.heldWeapon.hitscan, "convidado reparou na bancada com 8 estilhaços");
            yield return new WaitForSeconds(6f);
        }

        static int CrystalRays() => Object.FindObjectsByType<Tracer>().Count(tracer => tracer.name.StartsWith("CristalRaio") && tracer.line.enabled);

        static IEnumerator CrystalGuest(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(null, 100f, netHeight);
            Listen(player);
            AimPlate.Create("AlvoRede", feet + new Vector3(3f, 1.6f, 80f), new Vector3(8f, 8f, 0.4f), new Color(0.85f, 0.3f, 0.2f, 1f));
            PlayerAgent host = null;
            yield return CrystalWait(player, other => host = other);
            if (host == null) yield break;
            float limit = Time.time + 40f;
            while ((player.weapon.heldItem == null || !player.weapon.hasCrystal || player.transform.position.y < netHeight - 2f) && Time.time < limit) yield return null;
            Expect(player.transform.position.y > netHeight - 2f, "convidado na pista");
            Expect(host.weapon.hasCrystal && host.weapon.crystalWorn == 15 && host.weapon.heldWeapon.hitscan, "quem entra depois vê o cristal do anfitrião com a carga certa");
            yield return Face(player, host.transform.position + new Vector3(0f, 1.3f, 5f), 1f);
            int seen = 0;
            int flashes = 0;
            bool taken = false;
            float until = Time.time + 9f;
            int before = 0;
            while (Time.time < until && seen < 5)
            {
                int now = CrystalRays();
                if (now > before)
                {
                    seen++;
                    if (Object.FindObjectsByType<VfxPlayer>().Any(vfx => vfx.name.StartsWith("CristalDisparoMundo"))) flashes++;
                    if (!taken) Picture("rede_1_raio_do_anfitriao");
                    if (seen == 3) pilot.DroneShot("rede_2_raio_do_anfitriao", feet + new Vector3(-4f, 2.4f, 4f), feet + new Vector3(0f, 1.2f, 2f), 60f, 300f);
                    taken = true;
                }
                before = now;
                yield return null;
            }
            Expect(seen >= 4 && flashes >= 4, $"convidado viu {seen} raios e {flashes} clarões do cristal do anfitrião");
            yield return Face(player, feet + new Vector3(3f, 1.6f, 80f), 0.8f);
            wantAim = true;
            yield return new WaitForSeconds(0.6f);
            int version = player.weapon.heldVersion;
            int from = shots;
            wantFire = true;
            limit = Time.time + 8f;
            while (OverCrystal.IsLit(player.weapon.heldExtra) && Time.time < limit) yield return Face(player, feet + new Vector3(3f, 1.6f, 80f), 0.05f);
            yield return new WaitForSeconds(0.3f);
            wantFire = false;
            wantAim = false;
            int fired = shots - from;
            yield return new WaitForSeconds(0.8f);
            Expect(!OverCrystal.IsLit(player.weapon.heldExtra) && player.weapon.heldVersion == version && player.weapon.ammoInMagazine == 30 - fired, $"convidado: apagou depois de {fired} tiros sem interromper, pente {player.weapon.ammoInMagazine}");
            yield return new WaitForSeconds(1.5f);
            CraftingStation bench = TestBench(player);
            yield return new WaitForSeconds(0.3f);
            Game.ui.OpenAttachments(bench);
            yield return new WaitForSeconds(0.8f);
            Expect(Game.ui.attachments.canMend, "convidado: botão de reparar aceso");
            Game.ui.attachments.Mend();
            yield return new WaitForSeconds(1.2f);
            Expect(OverCrystal.WearOf(player.weapon.heldExtra) == 0 && player.weapon.heldWeapon.hitscan, "convidado: cristal cheio de novo");
            Game.ui.CloseAll();
            yield return new WaitForSeconds(1f);
        }
    }
}
