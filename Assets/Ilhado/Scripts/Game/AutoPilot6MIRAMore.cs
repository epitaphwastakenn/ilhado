using System.Collections;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5W
    {
        static readonly string[] leftReloads = { "pistola", "revolver", "fuzil_m4", "escopeta_pump", "awp" };
        static readonly string[] leftHeavies = { "railgun", "lanca_chamas", "minigun", "bazuca_quadrupla", "cajado_julgamento" };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterMiraMore()
        {
            AutoPilot.RegisterMode("miraCanhoto", (pilot, player, t) => Drive(pilot, player, t, LeftTest));
            AutoPilot.RegisterMode("miraCarona", (pilot, player, t) => Drive(pilot, player, t, RideTest));
            AutoPilot.RegisterMode("miraBrilho", (pilot, player, t) => Drive(pilot, player, t, ShineTest));
        }

        static IEnumerator LeftTest(AutoPilot pilot, PlayerAgent player)
        {
            bool before = GameSettings.thirdPerson;
            GameSettings.sessionLeftHanded = true;
            Vector3 feet = BuildRange(player, 60f);
            Listen(player);
            AimPlate target = Target(feet, 0f, 30f);
            yield return new WaitForSeconds(1f);
            foreach (string gun in leftReloads)
            {
                yield return Equip(player, gun);
                WeaponDefinition weapon = player.weapon.heldWeapon;
                DebugCheats.Give(player, weapon.ammoItem.id, 30);
                yield return Face(player, target.transform.position, 0.4f);
                wantAim = true;
                yield return new WaitForSeconds(0.6f);
                if (!weapon.scoped) Picture($"esq_{gun}_mira");
                yield return Trigger(player);
                yield return new WaitForSeconds(0.1f);
                wantAim = false;
                yield return new WaitForSeconds(1.6f);
                GameInput.SimulatePress(GameButton.Reload);
                float limit = Time.time + 1f;
                while (!player.weapon.isReloading && Time.time < limit) yield return null;
                foreach (float moment in new[] { 0.22f, 0.45f, 0.7f })
                {
                    limit = Time.time + 5f;
                    while (player.weapon.isReloading && player.weapon.reloadProgress01 < moment && Time.time < limit) yield return null;
                    Picture($"esq_{gun}_recarga_{moment * 100f:0}");
                    if (moment != 0.45f) continue;
                    player.model.SetFirstPersonMode(false);
                    Portrait(player, $"esq_{gun}_recarga_corpo", new Vector3(-0.9f, 0.3f, 1.9f), 40f);
                    player.model.SetFirstPersonMode(true);
                }
                limit = Time.time + 5f;
                while (player.weapon.isReloading && Time.time < limit) yield return null;
                Expect(player.weapon.ammoInMagazine > 0 && !player.weapon.isReloading, $"canhoto recarrega {gun}: {player.weapon.ammoInMagazine} no pente");
            }
            foreach (string gun in leftHeavies)
            {
                yield return Equip(player, gun);
                WeaponDefinition weapon = player.weapon.heldWeapon;
                if (weapon.ammoItem != null) DebugCheats.Give(player, weapon.ammoItem.id, 30);
                yield return Face(player, target.transform.position, 0.6f);
                Picture($"esq_{gun}_parado");
                Expect(player.weapon.TryGetWorldMuzzle(out Vector3 muzzle) && player.transform.InverseTransformPoint(muzzle).x < 0.02f, $"canhoto com {gun}: boca da arma em {player.transform.InverseTransformPoint(muzzle).x:0.000}");
                wantAim = true;
                yield return new WaitForSeconds(0.8f);
                Picture($"esq_{gun}_mira");
                target.Clear();
                wantFire = true;
                float limit = Time.time + 1.6f;
                if (weapon.action == WeaponAction.Charge) while (!player.weapon.isHeavyFull && Time.time < limit) yield return null;
                else yield return new WaitForSeconds(1f);
                Picture($"esq_{gun}_fogo");
                player.model.SetFirstPersonMode(false);
                Portrait(player, $"esq_{gun}_corpo", new Vector3(-1.9f, 0.4f, 1.9f), 46f);
                Portrait(player, $"esq_{gun}_frente", new Vector3(0.6f, 0.3f, 2.6f), 46f);
                player.model.SetFirstPersonMode(true);
                wantFire = false;
                yield return new WaitForSeconds(0.15f);
                Picture($"esq_{gun}_depois");
                wantAim = false;
                yield return new WaitForSeconds(0.7f);
            }
            player.cameraRig.SetThirdPerson(true);
            foreach (string gun in new[] { "railgun", "lanca_chamas", "cajado_julgamento" })
            {
                yield return Equip(player, gun);
                if (player.weapon.heldWeapon.ammoItem != null) DebugCheats.Give(player, player.weapon.heldWeapon.ammoItem.id, 30);
                yield return Face(player, target.transform.position, 0.6f);
                wantFire = true;
                yield return new WaitForSeconds(0.8f);
                Picture($"esq_{gun}_costas");
                wantFire = false;
                yield return new WaitForSeconds(0.4f);
            }
            GameSettings.sessionLeftHanded = null;
            GameSettings.thirdPerson = before;
        }

        static IEnumerator RideTest(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 140f);
            Listen(player);
            AimPlate target = Target(feet, 0f, 70f);
            yield return new WaitForSeconds(0.6f);
            foreach (string kind in new[] { "picape", "carro", "helicoptero" })
            {
                Vehicle vehicle = VehicleSystem.instance != null && VehicleSystem.instance.PrefabOf(kind) != null ? VehicleSystem.instance.Spawn(kind, feet + new Vector3(0f, 0.6f, 6f), Quaternion.identity, Swatch.ClothBlue) : null;
                if (vehicle == null)
                {
                    pilot.Note("sem prefab de " + kind);
                    continue;
                }
                vehicle.ServerSetup(vehicle.maxHealth, vehicle.tankLiters);
                yield return new WaitForSeconds(1.2f);
                int seat = System.Array.FindIndex(vehicle.seats, place => place.armed);
                if (seat < 1)
                {
                    pilot.Note(kind + " nao tem banco de atirador");
                    vehicle.NetworkObject.Despawn(true);
                    continue;
                }
                foreach (bool left in new[] { false, true })
                {
                    GameSettings.sessionLeftHanded = left;
                    string hand = left ? "esq" : "dir";
                    player.seat.ServerEnter(vehicle, seat);
                    yield return new WaitForSeconds(0.6f);
                    yield return Equip(player, "awp");
                    DebugCheats.Give(player, "municao_50", 20);
                    player.cameraRig.SetThirdPerson(true);
                    yield return Face(player, target.transform.position, 0.8f);
                    Picture($"carona_{kind}_{hand}_atras");
                    Camera view = player.cameraRig.worldCamera;
                    wantAim = true;
                    float widest = 0f;
                    Vector3 last = view.transform.position;
                    float until = Time.time + 1.2f;
                    int frame = 0;
                    while (Time.time < until)
                    {
                        yield return new WaitForEndOfFrame();
                        widest = Mathf.Max(widest, Vector3.Distance(last, view.transform.position));
                        last = view.transform.position;
                        if (++frame == 3) Picture($"carona_{kind}_{hand}_entrada");
                    }
                    yield return Zoom(player, 4f);
                    yield return Face(player, target.transform.position, 0.6f);
                    Picture($"carona_{kind}_{hand}_luneta");
                    float off = Vector3.Distance(view.transform.position, player.seat.EyePoint());
                    float bent = Vector3.Angle(view.transform.forward, player.AimRay().direction);
                    Expect(player.weapon.scopeView && off < 0.12f && bent < 0.6f, $"{kind} {hand}: passageiro na luneta, camera a {off:0.000} m do olho, desvio {bent:0.00} graus, maior salto {widest:0.00} m");
                    target.Clear();
                    Vector3 center = view.transform.position + view.transform.forward * (target.transform.position.z - 0.25f - view.transform.position.z) / Mathf.Max(0.1f, view.transform.forward.z);
                    yield return Trigger(player);
                    yield return new WaitForSeconds(0.5f);
                    Expect(target.hits > 0 && Vector2.Distance(target.point, center) < 0.12f, $"{kind} {hand}: tiro do banco caiu a {(target.hits > 0 ? Vector2.Distance(target.point, center) * 100f : 999f):0.0} cm do ponto");
                    wantAim = false;
                    yield return new WaitForSeconds(0.8f);
                    Vector3 chest = player.transform.position + Vector3.up * 1f;
                    pilot.DroneShot($"carona_{kind}_{hand}_corpo", chest + new Vector3(left ? -2.6f : 2.6f, 0.9f, 2.4f), chest, 46f, 400f);
                    player.seat.ServerLeave(vehicle.CurrentPose());
                    yield return new WaitForSeconds(0.5f);
                }
                vehicle.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.4f);
            }
            GameSettings.sessionLeftHanded = null;
        }

        static void SwapGlare(ScopeGlare glare)
        {
            string path = Option("-miraPacote", "");
            if (path.Length == 0 || !File.Exists(path)) return;
            AssetBundle bundle = AssetBundle.LoadFromFile(path);
            Material fresh = bundle != null ? bundle.LoadAllAssets<Material>()[0] : null;
            if (fresh != null) glare.flare.sharedMaterial = fresh;
            pilot.Note($"material do reflexo trocado={fresh != null}, shader={(fresh != null ? fresh.shader.name + " aceito=" + fresh.shader.isSupported : "nenhum")}");
        }

        static IEnumerator ShineTest(AutoPilot pilot, PlayerAgent player)
        {
            GameSettings.sessionLeftHanded = false;
            float limit = Time.time + 200f;
            while (Game.players.Count < 2 && Time.time < limit) yield return null;
            yield return new WaitForSeconds(4f);
            Vector3 feet = BuildRange(null, 330f, netHeight);
            player.vitals.godMode = true;
            PlayerAgent guest = null;
            float settled = 0f;
            limit = Time.time + 120f;
            while (settled < 2f && Time.time < limit)
            {
                guest = Other(player);
                bool there = guest != null && Vector3.Distance(guest.transform.position, feet) < 3f;
                settled = there ? settled + 0.5f : 0f;
                if (!there && guest != null) guest.ServerTeleport(feet + Vector3.up * 0.1f, 0f);
                yield return new WaitForSeconds(0.5f);
            }
            if (guest == null || settled < 2f)
            {
                Expect(false, "visitante nao chegou na pista");
                yield break;
            }
            guest.vitals.godMode = true;
            var glare = guest.GetComponentInChildren<ScopeGlare>(true);
            SwapGlare(glare);
            yield return Hand(guest, "awp");
            foreach (float distance in new[] { 25f, 80f, 300f })
            {
                player.ServerTeleport(feet + new Vector3(0f, 0.1f, distance), 180f);
                yield return new WaitForSeconds(1.6f);
                yield return Face(player, guest.transform.position + Vector3.up * 1.5f, 0.6f);
                Expect(glare.strength01 > 0.7f, $"reflexo a {distance:0} m: {glare.strength01:0.00}");
                Picture($"brilho_{distance:000}m");
            }
            yield return Equip(player, "sniper_50");
            wantAim = true;
            yield return new WaitForSeconds(1f);
            foreach (float zoom in new[] { 3f, 8f })
            {
                yield return Zoom(player, zoom);
                yield return Face(player, guest.transform.position + new Vector3(1.2f, 1.3f, 0f), 0.6f);
                Picture($"brilho_300m_luneta_{zoom:0}x");
            }
            wantAim = false;
            player.ServerTeleport(feet + new Vector3(0f, 0.1f, 60f), 180f);
            yield return new WaitForSeconds(1.6f);
            var veil = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.Destroy(veil.GetComponent<Collider>());
            WeaponDummy.Paint(veil, new Color(0.2f, 0.45f, 0.2f, 1f));
            Vector3 middle = Vector3.Lerp(player.eyePosition, guest.transform.position + Vector3.up * 1.5f, 0.5f);
            veil.transform.SetPositionAndRotation(middle, Quaternion.identity);
            veil.transform.localScale = new Vector3(1.2f, 1.2f, 0.2f);
            yield return Face(player, middle, 0.6f);
            Picture("brilho_atras_de_folhagem");
            veil.transform.position = middle + new Vector3(0.75f, 0f, 0f);
            yield return new WaitForSeconds(0.2f);
            Picture("brilho_ao_lado_de_folhagem");
            Object.Destroy(veil);
            player.cameraRig.SetThirdPerson(true);
            yield return Face(player, guest.transform.position + Vector3.up * 1.5f, 0.8f);
            Picture("brilho_terceira_pessoa");
            player.cameraRig.SetThirdPerson(false);
            yield return Ground(player, guest);
            Game.world.SkipToNight();
            yield return new WaitForSeconds(3f);
            yield return Face(player, guest.transform.position + Vector3.up * 1.5f, 0.6f);
            Picture("brilho_noite");
            GameSettings.sessionLeftHanded = null;
        }

        static IEnumerator Ground(PlayerAgent player, PlayerAgent guest)
        {
            var random = new System.Random(5);
            int found = 0;
            for (int i = 0; i < 4000 && found < 3; i++)
            {
                float far = 60f + found * 55f;
                var from = new Vector3((float)(random.NextDouble() - 0.5) * 700f, 0f, (float)(random.NextDouble() - 0.5) * 700f);
                Vector3 to = from + Quaternion.Euler(0f, (float)random.NextDouble() * 360f, 0f) * Vector3.forward * far;
                if (!Floor(from, out Vector3 near) || !Floor(to, out Vector3 away)) continue;
                if (Physics.Linecast(near + Vector3.up * 1.6f, away + Vector3.up * 1.5f, DamageSystem.coverMask, QueryTriggerInteraction.Ignore)) continue;
                found++;
                guest.ServerTeleport(away + Vector3.up * 0.1f, 0f);
                player.ServerTeleport(near + Vector3.up * 0.1f, 0f);
                yield return new WaitForSeconds(3f);
                yield return Face(player, guest.transform.position + Vector3.up * 1.5f, 1f);
                Picture($"brilho_mundo_{found}_{far:0}m");
                yield return new WaitForSeconds(0.2f);
            }
        }

        static bool Floor(Vector3 point, out Vector3 ground)
        {
            ground = Vector3.zero;
            if (!Physics.Raycast(new Vector3(point.x, 220f, point.z), Vector3.down, out RaycastHit hit, 400f, Layers.worldMask, QueryTriggerInteraction.Ignore)) return false;
            ground = hit.point;
            return hit.normal.y > 0.85f && hit.point.y > WaterSurface.HeightAt(hit.point) + 1f;
        }
    }
}
