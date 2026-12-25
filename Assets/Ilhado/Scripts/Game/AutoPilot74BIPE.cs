using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5W
    {
        static readonly FieldInfo viewUnderField = typeof(WeaponController).GetField("viewUnder", hidden);
        static readonly FieldInfo worldUnderField = typeof(WeaponController).GetField("worldUnder", hidden);
        static int looseFrames;
        static string looseWhen;
        static string bipodMoment = "inicio";

        static void RegisterBipod()
        {
            AutoPilot.RegisterMode("bipe74Fotos", (pilot, player, t) => Drive(pilot, player, t, BipodPictures));
            AutoPilot.RegisterMode("bipe74Prova", (pilot, player, t) => Drive(pilot, player, t, BipodProof));
            AutoPilot.RegisterMode("bipe74Tela", (pilot, player, t) => Drive(pilot, player, t, BipodScreen));
            AutoPilot.RegisterMode("bipe74Rede", (pilot, player, t) => Drive(pilot, player, t, Game.isHost ? BipodNetHost : BipodNetGuest));
            AutoPilot.ShareMode("bipe74Rede");
        }

        static string[] BipodGuns() => Asked("-armas") ? WantedGuns() : WeaponMounts.ids.Where(id => Attachments.Fits(Game.items.Find(id), Attachments.Find("bipe"))).ToArray();

        static AttachmentGear Gear(PlayerAgent player, bool view) => (view ? viewUnderField : worldUnderField).GetValue(player.weapon) as AttachmentGear;

        static bool Seen(AttachmentGear gear) => gear != null && gear.renderers.Any(part => part.enabled);

        static IEnumerator WatchLoose(PlayerAgent player)
        {
            while (true)
            {
                yield return new WaitForEndOfFrame();
                var model = viewModelField.GetValue(player.weapon) as ViewModel;
                bool gunShown = model != null && model.weaponRenderer.enabled && !player.cameraRig.isThirdPerson;
                if (!Seen(Gear(player, true)) || gunShown) continue;
                looseFrames++;
                if (looseWhen == null || !looseWhen.Contains(bipodMoment)) looseWhen += " " + bipodMoment;
            }
        }

        static void MeasureSeat(string gun)
        {
            ItemDefinition item = Game.items.Find(gun);
            WeaponMounts.TryGet(gun, out WeaponMount mount);
            Mesh body = item.weapon.viewMesh != null ? item.weapon.viewMesh : item.mesh;
            Vector3[] vertices = body.vertices;
            int[] triangles = body.triangles;
            string profile = string.Empty;
            for (int step = -4; step <= 6; step++)
            {
                float z = mount.grip.z + step * 0.03f;
                float low = 9f;
                for (int i = 0; i < triangles.Length; i += 3)
                {
                    Vector3 a = vertices[triangles[i]];
                    Vector3 b = vertices[triangles[i + 1]];
                    Vector3 c = vertices[triangles[i + 2]];
                    for (int side = -1; side <= 1; side++) if (CrossY(a, b, c, side * 0.006f, z, out float y)) low = Mathf.Min(low, y);
                }
                profile += $" z{z * 1000f:0}:{(low > 8f ? "vazio" : (low * 1000f).ToString("0"))}";
            }
            pilot.Note($"{gun}: bipe y {mount.grip.y * 1000f:0} z {mount.grip.z * 1000f:0}, cano {item.weapon.muzzleLocal * 1000f}, corpo {body.bounds.min * 1000f} a {body.bounds.max * 1000f}, embaixo{profile}");
        }

        static bool CrossY(Vector3 a, Vector3 b, Vector3 c, float x, float z, out float y)
        {
            y = 0f;
            float area = (b.x - a.x) * (c.z - a.z) - (c.x - a.x) * (b.z - a.z);
            if (Mathf.Abs(area) < 1e-10f) return false;
            float u = ((x - a.x) * (c.z - a.z) - (c.x - a.x) * (z - a.z)) / area;
            float v = ((b.x - a.x) * (z - a.z) - (x - a.x) * (b.z - a.z)) / area;
            if (u < 0f || v < 0f || u + v > 1f) return false;
            y = a.y + u * (b.y - a.y) + v * (c.y - a.y);
            return true;
        }

        static IEnumerator BipodPictures(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 80f);
            if (Asked("-canhoto")) GameSettings.sessionLeftHanded = true;
            Vector3 ahead = feet + new Vector3(0f, 1.2f, 30f);
            player.StartCoroutine(WatchLoose(player));
            yield return new WaitForSeconds(0.6f);
            foreach (string gun in BipodGuns())
            {
                MeasureSeat(gun);
                string sight = Asked("-luneta") ? "luneta" : Asked("-holo") ? "mira_holografica" : null;
                yield return EquipFitted(player, gun, sight == null ? Parts(gun, "bipe") : Parts(gun, sight, "bipe"));
                bipodMoment = gun + "_quadril";
                yield return Face(player, ahead, 0.35f);
                Picture(gun + "_1_quadril");
                bipodMoment = gun + "_mira";
                wantAim = true;
                yield return Face(player, ahead, 0.9f);
                Picture(gun + "_2_mira");
                wantAim = false;
                yield return new WaitForSeconds(0.4f);
                bipodMoment = gun + "_correndo";
                wantMove = new Vector2(0f, 1f);
                GameInput.simulatedSprint = true;
                yield return new WaitForSeconds(0.7f);
                Picture(gun + "_3_correndo");
                wantMove = Vector2.zero;
                GameInput.simulatedSprint = false;
                player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
                yield return new WaitForSeconds(0.4f);
                bipodMoment = gun + "_deitado";
                GameInput.SimulatePress(GameButton.Prone);
                yield return new WaitForSeconds(1.2f);
                yield return Face(player, player.eyePosition + Vector3.forward * 20f, 0.3f);
                Picture(gun + "_4_deitado");
                Expect(player.weapon.isBraced, gun + " deitado apoiado");
                bipodMoment = gun + "_deitado_mira";
                wantAim = true;
                yield return new WaitForSeconds(0.8f);
                Picture(gun + "_5_deitado_mira");
                wantAim = false;
                yield return new WaitForSeconds(0.4f);
                bipodMoment = gun + "_recarga";
                player.inventory.ServerSetHeldData(1);
                DebugCheats.Give(player, Game.items.Find(gun).weapon.ammoItem != null ? Game.items.Find(gun).weapon.ammoItem.id : "municao_556", 60);
                yield return new WaitForSeconds(0.3f);
                GameInput.SimulatePress(GameButton.Reload);
                yield return new WaitForSeconds(0.9f);
                Picture(gun + "_6_recarga");
                bipodMoment = gun + "_terceira";
                float limit = Time.time + 5f;
                while (player.weapon.isReloading && Time.time < limit) yield return null;
                player.cameraRig.SetThirdPerson(true);
                yield return new WaitForSeconds(0.7f);
                pilot.DroneShot(gun + "_7_deitado_corpo", player.eyePosition + new Vector3(-1.4f, 0.25f, 0.9f), player.eyePosition + new Vector3(0f, -0.12f, 0.45f), 44f, 200f);
                GameInput.SimulatePress(GameButton.Prone);
                yield return new WaitForSeconds(1.3f);
                Portrait(player, gun + "_8_corpo", new Vector3(-1.25f, 0.1f, 0.7f), 44f);
                player.cameraRig.SetThirdPerson(false);
                bipodMoment = gun + "_volta";
                yield return new WaitForSeconds(0.2f);
            }
            Expect(looseFrames == 0, $"quadros com pernas do bipe sem a arma: {looseFrames}{looseWhen}");
        }

        static IEnumerator BipodScreen(AutoPilot pilot, PlayerAgent player)
        {
            BuildRange(player, 60f);
            yield return new WaitForSeconds(0.6f);
            yield return DragReview(player);
            foreach (string gun in new[] { "awp", "sniper_50" })
            {
                yield return EquipFitted(player, gun, Parts(gun, "bipe"));
                CraftingStation bench = TestBench(player);
                bench.Interact(player);
                yield return new WaitForSeconds(0.5f);
                Game.ui.attachments.PickSlot(AttachSlot.Under);
                yield return new WaitForSeconds(1.2f);
                Picture("tela_" + gun);
                yield return new WaitForSeconds(0.3f);
                Game.ui.CloseAll();
                Object.Destroy(bench.gameObject);
                yield return new WaitForSeconds(0.3f);
            }
        }

        static bool Hollow(PlayerAgent player)
        {
            AttachmentGear gear = Gear(player, false);
            var held = player.model.heldRenderer;
            return Seen(gear) && held.shadowCastingMode == UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly && gear.renderers.Any(part => part.enabled && part.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly);
        }

        static GameObject Slab(Vector3 center, Vector3 size, float tilt = 0f)
        {
            var slab = GameObject.CreatePrimitive(PrimitiveType.Cube);
            slab.layer = Layers.structure;
            slab.transform.SetPositionAndRotation(center, Quaternion.Euler(tilt, 0f, 0f));
            slab.transform.localScale = size;
            Physics.SyncTransforms();
            return slab;
        }

        static float Kickback(PlayerAgent player) => (float)typeof(WeaponController).GetMethod("StanceRecoil", hidden).Invoke(player.weapon, new object[] { player.motor }) * Mathf.Lerp(1f, WeaponFit.bracedRecoil, player.weapon.brace01);

        static IEnumerator BipodProof(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 80f);
            yield return new WaitForSeconds(0.6f);
            yield return EquipFitted(player, "fuzil_m4", Parts("fuzil_m4", "bipe"));
            player.cameraRig.SetThirdPerson(true);
            GameObject back = Slab(player.transform.position + new Vector3(0f, 1.5f, -0.55f), new Vector3(4f, 3f, 0.2f));
            foreach (float look in new[] { 0f, 35f })
            {
                float until = Time.time + 1.2f;
                bool hollow = false;
                while (Time.time < until)
                {
                    player.motor.AddRecoil(player.motor.pitch - look, 0f);
                    hollow |= Hollow(player);
                    yield return null;
                }
                Picture("parede_nas_costas_" + look);
                bool away = player.model.heldRenderer.shadowCastingMode == UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
                Expect(away && !hollow, $"terceira pessoa com a parede nas costas, olhar {look}: corpo escondido {away}, bipe solto {hollow}");
            }
            yield return EquipFitted(player, "fuzil_m4", Parts("fuzil_m4", "lanca_granadas"));
            yield return new WaitForSeconds(0.6f);
            Expect(Seen(Gear(player, false)) && !Hollow(player), "lanca-granadas com a parede nas costas some junto");
            Object.Destroy(back);
            yield return EquipFitted(player, "awp", Parts("awp", "bipe"));
            wantAim = true;
            float scoped = Time.time + 1.4f;
            bool alone = false;
            while (Time.time < scoped)
            {
                alone |= Hollow(player);
                yield return null;
            }
            Picture("terceira_luneta");
            Expect(player.weapon.isScoped && !alone, "luneta de tela cheia em terceira pessoa: bipe nao sobra");
            wantAim = false;
            yield return new WaitForSeconds(0.5f);
            yield return EquipFitted(player, "fuzil_m4", Parts("fuzil_m4", "bipe"));
            player.cameraRig.SetThirdPerson(false);
            yield return Face(player, player.eyePosition + Vector3.forward * 20f, 0.8f);
            Expect(!player.weapon.isBraced, "em pe sem apoio: solto");
            wantCrouch = true;
            yield return new WaitForSeconds(0.8f);
            Expect(player.motor.isCrouching && !player.weapon.isBraced, "agachado sem apoio: solto");
            wantCrouch = false;
            yield return new WaitForSeconds(0.6f);
            GameInput.SimulatePress(GameButton.Prone);
            float limit = Time.time + 2f;
            while (!player.motor.isProne && Time.time < limit) yield return null;
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();
            Expect(player.motor.isProne && player.weapon.brace01 == 1f, $"logo depois de deitar: apoio {player.weapon.brace01:0.00}");
            yield return Lying(player, "chao plano");
            player.inventory.ServerSetHeldData(1);
            DebugCheats.Give(player, "municao_556", 60);
            yield return new WaitForSeconds(0.3f);
            GameInput.SimulatePress(GameButton.Reload);
            yield return new WaitForSeconds(0.5f);
            Expect(player.weapon.isReloading && player.weapon.isBraced && Gear(player, true).opened < 0.5f, "recarregando deitado: apoiado, pernas fechadas");
            limit = Time.time + 6f;
            while (player.weapon.isReloading && Time.time < limit) yield return null;
            GameObject wall = Slab(player.transform.position + new Vector3(0f, 1f, 0.7f), new Vector3(4f, 2f, 0.2f));
            yield return Lying(player, "cara na parede");
            Object.Destroy(wall);
            Vector3 hill = feet + new Vector3(0f, 6f, 30f);
            GameObject ramp = Slab(hill, new Vector3(8f, 0.6f, 14f), -32f);
            player.motor.Teleport(hill + Vector3.up * 0.6f, 0f);
            yield return new WaitForSeconds(0.8f);
            if (!player.motor.isProne) GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(0.8f);
            yield return Lying(player, "rampa de 32 graus");
            Picture("rampa");
            Object.Destroy(ramp);
            player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(0.8f);
            if (player.motor.isProne) GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(1.3f);
            Expect(!player.motor.isProne && !player.weapon.isBraced, "levantou: solto");
            GameObject low = Slab(player.transform.position + new Vector3(0f, 0.65f, 0.75f), new Vector3(2.4f, 1.3f, 0.3f));
            yield return new WaitForSeconds(0.8f);
            Expect(player.weapon.isBraced, "em pe no muro: apoiado");
            Object.Destroy(low);
            yield return new WaitForSeconds(0.6f);
            Expect(!player.weapon.isBraced, "muro sumiu: solto");
            yield return EquipFitted(player, "awp", Parts("awp", "bipe"));
            yield return EquipFitted(player, "fuzil_m4", 0);
            Expect(Gear(player, true) == null && Gear(player, false) == null, "trocar para arma sem bipe limpa as pernas");
        }

        static IEnumerator Lying(PlayerAgent player, string where)
        {
            float least = 1f;
            float most = 0f;
            float traveled = 0f;
            bool prone = true;
            bool air = false;
            for (int turn = 0; turn < 4; turn++)
            {
                wantMove = turn % 2 == 1 ? new Vector2(0f, 1f) : Vector2.zero;
                float until = Time.time + 0.6f;
                while (Time.time < until)
                {
                    player.motor.AddRecoil(0f, 150f * Time.deltaTime);
                    yield return null;
                    prone &= player.motor.isProne;
                    air |= !player.motor.isGrounded;
                    least = Mathf.Min(least, player.weapon.brace01);
                    most = Mathf.Max(most, Kickback(player));
                    traveled += player.motor.velocity.magnitude * Time.deltaTime;
                }
            }
            wantMove = Vector2.zero;
            Expect(prone && least == 1f && most < 0.4f, $"deitado em {where}, girando 360 e rastejando {traveled:0.0} m: apoio minimo {least:0.00}, coice maximo x{most:0.00}, saiu do chao {air}");
        }

        static IEnumerator BipodNetHost(AutoPilot pilot, PlayerAgent player)
        {
            BuildRange(player, 60f, netHeight);
            float limit = Time.time + 80f;
            while (Other(player) == null && Time.time < limit) yield return null;
            yield return new WaitForSeconds(8f);
            PlayerAgent guest = Other(player);
            Expect(guest != null, "visitante entrou");
            if (guest == null) yield break;
            guest.vitals.godMode = true;
            guest.ServerTeleport(new Vector3(0f, netHeight + 0.1f, 4f), 180f);
            guest.inventory.ServerClear();
            guest.inventory.ServerAdd(Game.items.Create("fuzil_m4", 1, 30, Parts("fuzil_m4", "bipe")));
            yield return new WaitForSeconds(1f);
            guest.inventory.ServerSelect(1);
            limit = Time.time + 30f;
            while (!guest.motor.isProne && Time.time < limit) yield return null;
            yield return null;
            yield return null;
            Expect(guest.motor.isProne && guest.weapon.isBraced, "anfitriao ve o visitante deitado apoiado");
            yield return new WaitForSeconds(6f);
        }

        static IEnumerator BipodNetGuest(AutoPilot pilot, PlayerAgent player)
        {
            BuildRange(null, 60f, netHeight);
            float limit = Time.time + 60f;
            while ((player.weapon.heldWeapon == null || !player.weapon.heldWeapon.hasBipod) && Time.time < limit) yield return null;
            yield return new WaitForSeconds(2f);
            Expect(player.weapon.heldWeapon != null && player.weapon.heldWeapon.hasBipod && !player.weapon.isBraced, "visitante em pe: solto");
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(0.8f);
            yield return Lying(player, "chao, como visitante");
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(1.5f);
            Expect(!player.motor.isProne && !player.weapon.isBraced, "visitante levantou: solto");
        }
    }
}
