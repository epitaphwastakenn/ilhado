using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5W
    {
        static readonly string[] fitGuns = { "revolver", "pistola", "smg", "escopeta_pump", "rifle_caca", "besta", "fuzil_ak", "fuzil_m4", "awp", "metralhadora", "railgun", "minigun" };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterAttach()
        {
            AutoPilot.RegisterMode("aFotos", (pilot, player, t) => Drive(pilot, player, t, FitPictures));
            AutoPilot.RegisterMode("aProva", (pilot, player, t) => Drive(pilot, player, t, FitProof));
            AutoPilot.RegisterMode("aBancada", (pilot, player, t) => Drive(pilot, player, t, FitBench));
            AutoPilot.RegisterMode("aExtra", (pilot, player, t) => Drive(pilot, player, t, FitExtra));
            AutoPilot.RegisterMode("aRevisao", (pilot, player, t) => Drive(pilot, player, t, FitReview));
            AutoPilot.RegisterMode("aRede", (pilot, player, t) => Drive(pilot, player, t, Game.isHost ? FitNetHost : FitNetGuest));
            AutoPilot.RegisterMode("aOtica", (pilot, player, t) => Drive(pilot, player, t, FitOptics));
            AutoPilot.RegisterMode("aVolta", (pilot, player, t) => Drive(pilot, player, t, FitReturn));
            AutoPilot.ShareMode("aRede");
            RegisterBipod();
            RegisterCrystal();
        }

        static bool Asked(string flag) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), flag) >= 0;

        static string[] FitGuns() => Asked("-armas") ? WantedGuns() : fitGuns;

        static uint Parts(string gun, params string[] ids)
        {
            ItemDefinition item = Game.items.Find(gun);
            uint extra = 0;
            foreach (string id in ids)
            {
                AttachmentInfo info = Attachments.Find(id);
                if (Attachments.Fits(item, info)) extra = Attachments.Install(item, extra, info);
            }
            return extra;
        }

        static uint Bared(string gun, uint extra) => Attachments.Remove(Game.items.Find(gun), extra, AttachSlot.Sight);

        static IEnumerator EquipFitted(PlayerAgent player, string gun, uint extra)
        {
            yield return Equip(player, gun);
            player.inventory.model.TrySetExtra(player.inventory.heldLocation, extra);
            float limit = Time.time + 2f;
            yield return null;
            while (Time.time < limit && (player.weapon.heldExtra != extra || player.weapon.drawProgress01 < 1f)) yield return null;
            yield return new WaitForSeconds(0.35f);
        }

        static IEnumerator FitPictures(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 80f);
            Listen(player);
            if (Asked("-canhoto")) GameSettings.sessionLeftHanded = true;
            Target(feet, 0f, 14f);
            Target(feet, 4f, 40f);
            yield return new WaitForSeconds(0.6f);
            foreach (string gun in FitGuns())
            {
                var looks = new List<(string name, uint extra)>
                {
                    ("a", Parts(gun, "mira_holografica", "supressor", "lanca_granadas", "mira_laser")),
                    ("b", Parts(gun, "mira_2x", "freio_de_boca", "compensador", "bipe", "empunhadura_vertical")),
                    ("c", Parts(gun, "luneta", "quebra_chamas", "empunhadura_angular", "mira_laser"))
                };
                if (Attachments.HasFactoryScope(Game.items.Find(gun))) looks.Add(("d", Bared(gun, 0)));
                foreach ((string name, uint extra) in looks)
                {
                    if (extra == 0) continue;
                    player.cameraRig.SetThirdPerson(false);
                    yield return EquipFitted(player, gun, extra);
                    yield return Face(player, feet + new Vector3(0f, 1.4f, 14f), 0.35f);
                    Picture($"{gun}_{name}1_quadril");
                    wantAim = true;
                    yield return Face(player, feet + new Vector3(0f, 1.4f, 14f), 0.9f);
                    Picture($"{gun}_{name}2_mira");
                    yield return Trigger(player);
                    yield return null;
                    Picture($"{gun}_{name}3_tiro");
                    wantAim = false;
                    yield return new WaitForSeconds(0.5f);
                    player.cameraRig.SetThirdPerson(true);
                    yield return new WaitForSeconds(0.6f);
                    Portrait(player, $"{gun}_{name}4_corpo", new Vector3(-1.05f, 0.2f, 1.35f), 40f);
                    if (name == "a") Portrait(player, $"{gun}_{name}5_corpo", new Vector3(1.05f, 0.2f, 1.35f), 40f);
                    player.cameraRig.SetThirdPerson(false);
                }
            }
        }

        static IEnumerator FitExtra(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 80f);
            Listen(player);
            Target(feet, 0f, 14f);
            yield return new WaitForSeconds(0.6f);
            uint armed = Parts("fuzil_m4", "mira_holografica", "supressor", "lanca_granadas", "mira_laser");
            yield return EquipFitted(player, "fuzil_m4", armed);
            DebugCheats.Give(player, "granada", 5);
            DebugCheats.Give(player, "municao_556", 60);
            yield return new WaitForSeconds(0.4f);
            yield return Face(player, feet + new Vector3(0f, 1.2f, 40f), 0.4f);
            wantAim = true;
            yield return new WaitForSeconds(0.6f);
            wantFire = true;
            for (int i = 0; i < 4; i++)
            {
                yield return new WaitForSeconds(0.13f);
                Picture("rajada_" + i);
            }
            wantFire = false;
            wantAim = false;
            yield return new WaitForSeconds(0.8f);
            GameInput.SimulatePress(GameButton.Launcher);
            yield return null;
            yield return null;
            Picture("lanca_1");
            for (int i = 2; i <= 6; i++)
            {
                yield return new WaitForSeconds(0.42f);
                Picture("lanca_" + i);
            }
            player.inventory.ServerSetHeldData(4);
            yield return new WaitForSeconds(0.3f);
            GameInput.SimulatePress(GameButton.Reload);
            for (int i = 0; i < 4; i++)
            {
                yield return new WaitForSeconds(0.4f);
                Picture("recarga_" + i);
            }
            yield return new WaitForSeconds(1.2f);
            player.cameraRig.SetThirdPerson(true);
            GameInput.SimulatePress(GameButton.Launcher);
            yield return new WaitForSeconds(0.05f);
            Portrait(player, "lanca_corpo", new Vector3(-1.2f, 0.2f, 1.4f), 44f);
            player.cameraRig.SetThirdPerson(false);
            yield return EquipFitted(player, "fuzil_m4", Parts("fuzil_m4", "mira_2x", "compensador", "bipe", "mira_laser"));
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(1.4f);
            Picture("bipe_deitado");
            wantAim = true;
            yield return new WaitForSeconds(0.8f);
            Picture("bipe_deitado_mira");
            Expect(player.weapon.isBraced, "deitado o bipé abre");
            player.cameraRig.SetThirdPerson(true);
            yield return new WaitForSeconds(0.8f);
            pilot.DroneShot("bipe_deitado_corpo", player.eyePosition + new Vector3(-1.4f, 0.25f, 1.3f), player.eyePosition + new Vector3(0f, -0.12f, 0.55f), 44f, 200f);
            player.cameraRig.SetThirdPerson(false);
            wantAim = false;
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(1.2f);
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.layer = Layers.structure;
            wall.transform.position = player.transform.position + new Vector3(0f, 0.65f, 0.75f);
            wall.transform.localScale = new Vector3(2.4f, 1.3f, 0.3f);
            Physics.SyncTransforms();
            yield return new WaitForSeconds(1f);
            Expect(player.weapon.isBraced, "em pé, apoiada no muro, o bipé abre");
            Picture("bipe_muro");
            player.cameraRig.SetThirdPerson(true);
            yield return new WaitForSeconds(0.6f);
            pilot.DroneShot("bipe_muro_corpo", player.eyePosition + new Vector3(-1.5f, 0.1f, 1.9f), player.eyePosition + new Vector3(0f, -0.2f, 0.4f), 44f, 200f);
            player.cameraRig.SetThirdPerson(false);
            Object.Destroy(wall);
            yield return new WaitForSeconds(0.6f);
            Expect(!player.weapon.isBraced, "em pé sem apoio o bipé fecha");
            for (int i = 0; i < 4; i++)
            {
                string gun = new[] { "fuzil_m4", "revolver", "awp", "escopeta_pump" }[i];
                WorldItem.ServerSpawn(Game.items.Create(gun, 1, 5, Parts(gun, "mira_holografica", "freio_de_boca", "supressor", "lanca_granadas", "mira_laser")), player.transform.position + new Vector3(-1.5f + i, 0.3f, 2f));
            }
            yield return new WaitForSeconds(1.4f);
            pilot.DroneShot("chao", player.transform.position + new Vector3(0f, 1.7f, 0.3f), player.transform.position + new Vector3(0f, 0f, 2f), 60f, 200f);
        }

        static IEnumerator FitProof(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 80f);
            Listen(player);
            yield return new WaitForSeconds(0.6f);
            AttachmentLibrary library = AttachmentLibrary.instance;
            Expect(library != null && library.models.Length == 13 && Attachments.all.All(info => Game.items.Find(info.id) != null), "12 acessórios com item, modelo e ícone na build");
            foreach (string id in WeaponMounts.ids)
            {
                ItemDefinition item = Game.items.Find(id);
                if (item == null)
                {
                    Expect(false, "arma da tabela não existe: " + id);
                    continue;
                }
                int fits = Attachments.all.Count(info => Attachments.Fits(item, info));
                uint all = Parts(id, Attachments.all.Select(info => info.id).ToArray());
                Mesh whole = WeaponFit.WholeMesh(item, all);
                bool launcher = Attachments.Fits(item, Attachments.Find("lanca_granadas"));
                Expect(launcher && all != 0 && whole != null && whole != item.mesh && whole.vertexCount > item.mesh.vertexCount, $"{id}: {fits} peças encaixam, malha {item.mesh.vertexCount} → {(whole != null ? whole.vertexCount : 0)}");
            }
            ItemDefinition awp = Game.items.Find("awp");
            uint bare = Bared("awp", 0);
            Expect(!WeaponFit.Of(awp, bare).scoped && Attachments.Install(awp, bare, Attachments.Find("luneta")) == 0 && WeaponFit.Of(awp, 0).scoped, "luneta de fábrica da AWP sai e volta");
            Expect(WeaponFit.Of(Game.items.Find("fuzil_m4"), Parts("fuzil_m4", "luneta")).scoped, "luneta na M4 usa o zoom de 2x a 8x");
            Expect(Attachments.Clean(Game.items.Find("minigun"), Attachments.With(0, AttachSlot.Muzzle, Attachments.suppressor)) == 0 && Parts("railgun", "quebra_chamas") == 0, "minigun recusa supressor e railgun recusa quebra-chamas");
            uint extra = Parts("fuzil_m4", "mira_holografica", "supressor", "lanca_granadas", "mira_laser");
            yield return EquipFitted(player, "fuzil_m4", extra);
            WeaponDefinition plain = Game.items.Find("fuzil_m4").weapon;
            WeaponDefinition fitted = player.weapon.heldWeapon;
            Expect(fitted.voice == GunVoice.Suppressed && fitted.noise < 0.3f && WeaponController.FlashScale(fitted) == 0f && fitted.hipSpread < plain.hipSpread * 0.7f, $"efeitos na mão: barulho {fitted.noise:0.00}, espalha {plain.hipSpread:0.0} → {fitted.hipSpread:0.0}");
            var restored = new InventoryModel(Game.items);
            restored.FromSave(JsonUtility.FromJson<InventorySave>(JsonUtility.ToJson(player.inventory.ServerCapture())), Game.items);
            Expect(restored.Equipped(EquipSlot.Primary).extra == extra, "o save guarda as peças da arma");
            yield return LauncherProof(player, feet);
            yield return BenchProof(player);
            yield return RecoilProof(player, feet);
        }

        static IEnumerator LauncherProof(PlayerAgent player, Vector3 feet)
        {
            AimPlate wall = AimPlate.Create("Parede", feet + new Vector3(0f, 3f, 45f), new Vector3(20f, 6f, 0.4f), new Color(0.7f, 0.7f, 0.72f, 1f));
            ushort grenade = Game.items.IndexOf("granada");
            player.weapon.LaunchForTest();
            yield return new WaitForSeconds(0.3f);
            Expect(Object.FindObjectsByType<Explosive>().Length == 0, "sem granada na mochila não dispara");
            DebugCheats.Give(player, "granada", 3);
            yield return new WaitForSeconds(0.3f);
            Vector3 target = feet + new Vector3(0f, 2f, 44.8f);
            yield return Face(player, target, 0.7f);
            int before = player.inventory.ServerCount(grenade);
            player.weapon.LaunchForTest();
            Vector3 last = Vector3.zero;
            float begun = Time.time;
            bool seen = false;
            while (Time.time - begun < 4f)
            {
                Explosive flying = Object.FindAnyObjectByType<Explosive>();
                if (flying != null)
                {
                    seen = true;
                    last = flying.transform.position;
                }
                else if (seen) break;
                yield return null;
            }
            float miss = Vector2.Distance(new Vector2(last.x, last.y), new Vector2(target.x, target.y));
            Expect(seen && player.inventory.ServerCount(grenade) == before - 1 && Time.time - begun < 2f && last.z > feet.z + 41f && miss < 1.2f, $"granada voou {Time.time - begun:0.00} s, bateu a {miss:0.00} m da mira e explodiu no toque");
            player.weapon.LaunchForTest();
            yield return new WaitForSeconds(0.2f);
            Expect(player.inventory.ServerCount(grenade) == before - 1, "espera carregar antes do próximo");
            yield return new WaitForSeconds(WeaponController.launcherReload);
            Object.Destroy(wall.gameObject);
        }

        static IEnumerator BenchProof(PlayerAgent player)
        {
            yield return EquipFitted(player, "awp", 0);
            DebugCheats.Give(player, "supressor", 1);
            yield return new WaitForSeconds(0.3f);
            ItemLocation at = player.inventory.heldLocation;
            ushort gun = Game.items.IndexOf("awp");
            player.inventory.RequestAttachRpc(at, gun, Game.items.IndexOf("supressor"));
            yield return new WaitForSeconds(0.3f);
            Expect(player.inventory.heldStack.extra == 0, "longe da bancada o servidor recusa");
            CraftingStation bench = TestBench(player);
            yield return new WaitForSeconds(0.2f);
            player.inventory.RequestAttachRpc(at, gun, Game.items.IndexOf("supressor"));
            yield return new WaitForSeconds(0.3f);
            Expect(Attachments.Has(player.inventory.heldStack.extra, AttachSlot.Muzzle, Attachments.suppressor) && player.inventory.ServerCount(Game.items.IndexOf("supressor")) == 0, "na bancada o supressor entra e sai da mochila");
            player.inventory.RequestDetachRpc(at, gun, (byte)AttachSlot.Sight);
            yield return new WaitForSeconds(0.3f);
            Expect(player.inventory.ServerCount(Game.items.IndexOf("luneta")) == 1 && !player.weapon.heldWeapon.scoped, "a luneta da AWP vira item");
            player.inventory.RequestAttachRpc(at, gun, Game.items.IndexOf("luneta"));
            yield return new WaitForSeconds(0.3f);
            Expect(player.inventory.ServerCount(Game.items.IndexOf("luneta")) == 0 && player.weapon.heldWeapon.scoped, "e volta para o lugar");
            Object.Destroy(bench.gameObject);
        }

        static IEnumerator RecoilProof(PlayerAgent player, Vector3 feet)
        {
            float[] climbs = new float[3];
            uint[] fits = { 0, Parts("fuzil_ak", "freio_de_boca", "empunhadura_vertical"), Parts("fuzil_ak", "bipe") };
            for (int i = 0; i < 3; i++)
            {
                yield return EquipFitted(player, "fuzil_ak", fits[i]);
                if (i == 2)
                {
                    GameInput.SimulatePress(GameButton.Prone);
                    yield return new WaitForSeconds(1.4f);
                }
                yield return Face(player, feet + new Vector3(0f, 1.5f, 40f), 0.5f);
                float pitch = player.motor.pitch;
                int from = shots;
                wantFire = true;
                while (shots - from < 10) yield return null;
                climbs[i] = Mathf.DeltaAngle(player.motor.pitch, pitch);
                wantFire = false;
                yield return new WaitForSeconds(0.6f);
            }
            GameInput.SimulatePress(GameButton.Prone);
            Expect(climbs[1] < climbs[0] * 0.75f && climbs[2] < climbs[0] * 0.5f, $"AK em 10 tiros sobe {climbs[0]:0.0}°, com freio e empunhadura {climbs[1]:0.0}°, deitado com bipé {climbs[2]:0.0}°");
        }

        static CraftingStation TestBench(PlayerAgent player)
        {
            var host = new GameObject("BancadaDeTeste");
            host.transform.position = player.transform.position + new Vector3(1.6f, 0f, 0.6f);
            var bench = host.AddComponent<CraftingStation>();
            bench.kind = CraftingStationKind.WeaponBench;
            return bench;
        }

        static IEnumerator FitBench(AutoPilot pilot, PlayerAgent player)
        {
            BuildRange(player, 40f);
            yield return new WaitForSeconds(0.6f);
            yield return EquipFitted(player, "fuzil_m4", Parts("fuzil_m4", "mira_holografica", "mira_laser"));
            foreach (string id in new[] { "awp", "revolver" }) DebugCheats.Give(player, id, 1);
            foreach (string id in new[] { "supressor", "compensador", "lanca_granadas", "mira_2x", "luneta", "empunhadura_vertical" }) DebugCheats.Give(player, id, 1);
            yield return new WaitForSeconds(0.4f);
            CraftingStation bench = TestBench(player);
            bench.Interact(player);
            yield return new WaitForSeconds(0.8f);
            AttachmentScreen screen = Game.ui.attachments;
            Expect(screen.isOpen && screen.gunCount == 3, $"E na bancada abre a tela com {screen.gunCount} armas");
            Picture("tela_1");
            screen.PickSlot(AttachSlot.Muzzle);
            yield return new WaitForSeconds(0.4f);
            Picture("tela_2_cano");
            screen.Install("supressor");
            yield return new WaitForSeconds(0.9f);
            Picture("tela_3_supressor");
            screen.PickSlot(AttachSlot.Under);
            screen.Install("lanca_granadas");
            yield return new WaitForSeconds(0.9f);
            Picture("tela_4_lancador");
            Expect(player.weapon.heldWeapon.hasLauncher && player.weapon.heldWeapon.voice == GunVoice.Suppressed, "peças postas pela tela valem na mão");
            for (int i = 1; i < screen.gunCount; i++)
            {
                screen.PickGun(i);
                yield return new WaitForSeconds(0.6f);
                Picture("tela_5_arma" + i);
            }
            screen.Close();
            yield return new WaitForSeconds(0.3f);
            Game.ui.OpenCrafting(bench);
            yield return new WaitForSeconds(0.6f);
            Picture("tela_6_fabricar");
            Game.ui.CloseAll();
            yield return new WaitForSeconds(0.3f);
            Game.ui.inventory.Open();
            yield return new WaitForSeconds(1f);
            Picture("tela_7_inventario");
            Game.ui.CloseAll();
            yield return new WaitForSeconds(0.4f);
            Picture("tela_8_hud");
        }

        static IEnumerator FitNetHost(AutoPilot pilot, PlayerAgent player)
        {
            BuildRange(player, 60f, netHeight);
            yield return EquipFitted(player, "awp", HostLook());
            float limit = Time.time + 110f;
            PlayerAgent guest = null;
            float steady = 0f;
            while (steady < 6f && Time.time < limit)
            {
                PlayerAgent seen = Other(player);
                steady = seen != null && seen == guest ? steady + Time.deltaTime : 0f;
                guest = seen;
                yield return null;
            }
            if (guest == null)
            {
                Expect(false, "visitante não entrou");
                yield break;
            }
            yield return new WaitForSeconds(4f);
            guest.vitals.godMode = true;
            guest.ServerTeleport(new Vector3(0f, netHeight + 0.1f, 4f), 180f);
            guest.inventory.ServerClear();
            uint extra = Parts("fuzil_m4", "mira_holografica", "supressor", "lanca_granadas", "mira_laser");
            guest.inventory.ServerAdd(Game.items.Create("fuzil_m4", 1, 30, extra));
            guest.inventory.ServerAdd(Game.items.Create("granada", 3));
            yield return new WaitForSeconds(1.5f);
            CraftingStation bench = TestBench(guest);
            guest.inventory.ServerSelect(1);
            yield return new WaitForSeconds(2.5f);
            Expect(guest.weapon.heldExtra == extra && guest.weapon.heldWeapon != null && guest.weapon.heldWeapon.hasLaser, "anfitrião vê as peças na arma do visitante");
            Portrait(guest, "rede_visitante", new Vector3(-1.1f, 0.2f, 1.4f), 42f);
            Picture("rede_visao_do_anfitriao");
            ushort grenade = Game.items.IndexOf("granada");
            limit = Time.time + 25f;
            while (guest.inventory.ServerCount(grenade) == 3 && Time.time < limit) yield return null;
            Expect(guest.inventory.ServerCount(grenade) == 2, "granada do visitante saiu da mochila no servidor");
            limit = Time.time + 25f;
            while (guest.inventory.heldStack.extra == extra && Time.time < limit)
            {
                bench.transform.position = guest.transform.position + new Vector3(1.2f, 0f, 0.6f);
                yield return null;
            }
            yield return new WaitForSeconds(0.5f);
            Expect(!Attachments.Has(guest.inventory.heldStack.extra, AttachSlot.Muzzle, Attachments.suppressor) && guest.inventory.ServerCount(Game.items.IndexOf("supressor")) == 1, "visitante tirou o supressor na bancada");
            Expect(guest.weapon.heldExtra == guest.inventory.heldStack.extra, "a arma mudou na mão dele para os outros");
            yield return LeftoverReview(player, guest);
        }

        static IEnumerator FitNetGuest(AutoPilot pilot, PlayerAgent player)
        {
            BuildRange(null, 60f, netHeight);
            float limit = Time.time + 60f;
            PlayerAgent host = Other(player);
            while (host == null && Time.time < limit)
            {
                yield return null;
                host = Other(player);
            }
            yield return new WaitForSeconds(1f);
            Expect(host != null && host.weapon.heldExtra == HostLook() && !host.weapon.heldWeapon.scoped, "quem entra depois vê a arma já montada do anfitrião");
            while ((player.weapon.heldItem == null || player.weapon.heldExtra == 0) && Time.time < limit) yield return null;
            yield return new WaitForSeconds(5f);
            Expect(player.weapon.hasLauncher && player.weapon.grenadesLeft == 3, $"visitante: lançador na mão e {player.weapon.grenadesLeft} granadas");
            player.weapon.LaunchForTest();
            yield return new WaitForSeconds(2f);
            Expect(player.weapon.grenadesLeft == 2, "visitante: uma granada a menos");
            CraftingStation bench = TestBench(player);
            yield return new WaitForSeconds(0.3f);
            Game.ui.OpenAttachments(bench);
            yield return new WaitForSeconds(0.8f);
            Expect(Game.ui.attachments.isOpen && Game.ui.attachments.gunCount == 1, "visitante: tela aberta");
            Game.ui.attachments.Detach(AttachSlot.Muzzle);
            yield return new WaitForSeconds(1.5f);
            Expect(player.weapon.heldWeapon.voice != GunVoice.Suppressed, "visitante: supressor fora");
            Game.ui.CloseAll();
            yield return new WaitForSeconds(6f);
        }
    }
}
