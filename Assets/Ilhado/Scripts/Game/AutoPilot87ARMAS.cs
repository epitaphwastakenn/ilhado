using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5W
    {
        static readonly string[] familyGuns = { MafiaRules.drumId, MafiaRules.sawedId, MafiaRules.revolverId };
        static readonly string[] rivals = { "smg", "smg_militar", "escopeta_dupla", "escopeta_pump", "revolver", "pistola_45" };

        static void RegisterFamily()
        {
            AutoPilot.RegisterMode("familiaProva", (pilot, player, t) => Drive(pilot, player, t, FamilyRules));
            AutoPilot.RegisterMode("familiaFotos", (pilot, player, t) => Drive(pilot, player, t, FamilyPhotos));
            AutoPilot.RegisterMode("armasRede87", (pilot, player, t) => Drive(pilot, player, t, FamilyNet));
            AutoPilot.ShareMode("armasRede87");
        }

        static IEnumerator FullReload(PlayerAgent player, string gun)
        {
            WeaponController weapon = player.weapon;
            yield return Equip(player, gun);
            int capacity = weapon.magazineSize;
            string ammo = weapon.heldWeapon.ammoItem.id;
            player.inventory.ServerSetHeldData(0);
            DebugCheats.Give(player, ammo, capacity + 7);
            yield return new WaitForSeconds(0.3f);
            float limit = Time.time + 2f;
            while (!weapon.isReloading && Time.time < limit)
            {
                GameInput.SimulatePress(GameButton.Reload);
                yield return null;
            }
            float begun = Time.time;
            limit = Time.time + 9f;
            while (weapon.isReloading && Time.time < limit) yield return null;
            float took = Time.time - begun;
            limit = Time.time + 1f;
            while (Spare(player) != 7 && Time.time < limit) yield return null;
            Expect(weapon.ammoInMagazine == capacity && player.inventory.heldStack.data == capacity && Spare(player) == 7, $"{gun}: recarga cheia {weapon.ammoInMagazine}/{capacity} com {ammo} em {took:0.00} s (previsto {weapon.heldWeapon.reloadTime:0.00}), sobraram {Spare(player)}");
        }

        static IEnumerator Emptying(PlayerAgent player, string gun)
        {
            WeaponController weapon = player.weapon;
            int before = shots;
            int capacity = weapon.magazineSize;
            player.inventory.model.Remove(Game.items.IndexOf(weapon.heldWeapon.ammoItem), 500);
            yield return null;
            float begun = Time.time;
            float limit = Time.time + 12f;
            float low = player.motor.pitch;
            while (weapon.ammoInMagazine > 0 && Time.time < limit)
            {
                if (weapon.heldWeapon.fireMode == FireMode.Auto) wantFire = true;
                else Press(player);
                yield return null;
            }
            float took = Time.time - begun;
            wantFire = false;
            pressBuffer.SetValue(weapon, -1f);
            yield return new WaitForSeconds(0.6f);
            int fired = shots - before;
            Press(player);
            yield return new WaitForSeconds(0.4f);
            Expect(fired == capacity && shots - before == capacity && player.inventory.heldStack.data <= 7, $"{gun}: {fired} tiros num carregador de {capacity} em {took:0.00} s, nenhum a mais no clique vazio; cano subiu {low - player.motor.pitch:0.0} graus");
        }

        static IEnumerator Fists(PlayerAgent player, Vector3 feet, string label)
        {
            AimPlate plate = Target(feet, 0f, 1.35f);
            yield return Face(player, plate.transform.position + Vector3.up * 0.55f, 0.5f);
            int left = 0;
            int right = 0;
            System.Action<AvatarAction> count = action =>
            {
                if (action == AvatarAction.PunchLeft) left++;
                if (action == AvatarAction.PunchRight) right++;
            };
            player.weapon.actionPlayed += count;
            plate.Clear();
            float until = Time.time + 4f;
            while (Time.time < until)
            {
                wantFire = wantAim = true;
                yield return null;
            }
            wantFire = false;
            wantAim = false;
            yield return new WaitForSeconds(0.5f);
            player.weapon.actionPlayed -= count;
            Expect(plate.hits > 4 && (label != MafiaRules.knuckleId || left > 2 && right > 2), $"{label}: {plate.hits} golpes em 4 s, {plate.amount:0.0} cada, {plate.total / 4f:0} por segundo, esquerda {left}, direita {right}");
            Destroy(plate.gameObject);
        }

        static IEnumerator FamilyRules(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 80f);
            Listen(player);
            WeaponController weapon = player.weapon;
            yield return new WaitForSeconds(0.6f);
            foreach (string gun in new[] { MafiaRules.drumId, MafiaRules.sawedId, MafiaRules.revolverId, "smg", "smg_militar" })
            {
                yield return FullReload(player, gun);
                yield return Emptying(player, gun);
                player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
            }
            var rows = new List<string>(familyGuns);
            rows.AddRange(rivals);
            foreach (string gun in rows)
            {
                yield return Equip(player, gun);
                WeaponDefinition held = weapon.heldWeapon;
                string line = string.Empty;
                float close = 0f;
                float far = 0f;
                foreach (float distance in new[] { 5f, 20f, 50f })
                {
                    AimPlate plate = Target(feet, 0f, distance);
                    Physics.SyncTransforms();
                    wantAim = true;
                    yield return Face(player, plate.transform.position + Vector3.up * 0.2f, 0.6f);
                    const int count = 4;
                    float total = 0f;
                    int hits = 0;
                    for (int i = 0; i < count; i++)
                    {
                        player.inventory.ServerSetHeldData((ushort)Mathf.Min(weapon.magazineSize, 6));
                        yield return Face(player, plate.transform.position + Vector3.up * 0.2f, 0.55f);
                        plate.Clear();
                        yield return Trigger(player);
                        yield return new WaitForSeconds(0.45f);
                        total += plate.total;
                        hits += plate.hits;
                    }
                    wantAim = false;
                    if (distance < 6f) close = total / count;
                    if (distance > 40f) far = total / count;
                    line += $" {distance:0} m: {total / count:0.0} por tiro ({hits / (float)count:0.0} acertos)";
                    Destroy(plate.gameObject);
                    yield return null;
                }
                string sums = $"{gun}:{line}; {close * held.fireRate:0} por segundo de perto, JxJ {PvpDamage.BodyDamage(held):0.0}";
                if (System.Array.IndexOf(familyGuns, gun) < 0) pilot.Note("comparação " + sums);
                else Expect(close > 0f && (gun != MafiaRules.sawedId || far < close * 0.1f), sums);
            }
            foreach (string blade in new[] { MafiaRules.knuckleId, "faca", Obsidian.daggerId })
            {
                if (Game.items.Find(blade) == null) continue;
                yield return Equip(player, blade);
                yield return Fists(player, feet, blade);
            }
            player.inventory.ServerClear();
            yield return new WaitForSeconds(0.5f);
            yield return Fists(player, feet, "punho limpo");
            LootTable table = Game.data.FindLoot("tundra_crate_familia");
            Expect(table != null && table.entries.Length > 10, $"saque tundra_crate_familia com {(table != null ? table.entries.Length : 0)} linhas");
        }

        static IEnumerator FamilyPhotos(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 40f);
            Listen(player);
            WeaponController weapon = player.weapon;
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-canhoto") >= 0) GameSettings.sessionLeftHanded = true;
            yield return new WaitForSeconds(0.6f);
            var all = new List<string>(familyGuns) { MafiaRules.knuckleId };
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-armas") >= 0) all = new List<string>(WantedGuns());
            foreach (string gun in all)
            {
                yield return Equip(player, gun);
                bool fists = gun == MafiaRules.knuckleId;
                yield return new WaitForSeconds(0.5f);
                Picture($"p_{gun}_1mao");
                yield return null;
                if (fists)
                {
                    for (int side = 0; side < 2; side++)
                    {
                        wantFire = side == 0;
                        wantAim = side == 1;
                        yield return null;
                        while (weapon.swingProgress01 < 0.2f) yield return null;
                        Time.timeScale = 0.05f;
                        while (weapon.swingProgress01 < 0.33f) yield return null;
                        Picture($"p_{gun}_{2 + side}soco");
                        yield return null;
                        wantFire = wantAim = false;
                        Time.timeScale = 1f;
                        yield return new WaitForSeconds(0.8f);
                    }
                }
                else
                {
                    wantAim = true;
                    yield return new WaitForSeconds(0.7f);
                    Picture($"p_{gun}_2mira");
                    yield return null;
                    player.inventory.ServerSetHeldData(2);
                    yield return new WaitForSeconds(0.2f);
                    wantAim = false;
                    yield return new WaitForSeconds(0.5f);
                    Time.timeScale = 0.05f;
                    yield return Trigger(player);
                    Picture($"p_{gun}_3tiro");
                    yield return null;
                    Time.timeScale = 1f;
                }
                player.cameraRig.SetThirdPerson(true);
                yield return new WaitForSeconds(0.7f);
                Portrait(player, $"p_{gun}_4fora", new Vector3(-1.1f, 0.25f, 1.35f), 40f);
                yield return null;
                Portrait(player, $"p_{gun}_5lado", new Vector3(1.7f, 0.15f, 0.7f), 40f);
                yield return null;
                if (!fists) wantAim = true;
                else wantFire = true;
                if (fists)
                {
                    yield return null;
                    while (weapon.swingProgress01 < 0.3f) yield return null;
                    Time.timeScale = 0.05f;
                }
                else yield return new WaitForSeconds(0.6f);
                Portrait(player, $"p_{gun}_6acao", new Vector3(-1.1f, 0.25f, 1.35f), 40f);
                yield return null;
                Time.timeScale = 1f;
                wantAim = wantFire = false;
                player.cameraRig.SetThirdPerson(false);
                Vector3 spot = feet + new Vector3(0f, 0.4f, 2.4f);
                WorldItem.ServerSpawn(new ItemStack { item = Game.items.IndexOf(gun), amount = 1 }, spot);
                yield return new WaitForSeconds(1.6f);
                pilot.DroneShot($"p_{gun}_7chao", feet + new Vector3(0.45f, 0.75f, 1.75f), feet + new Vector3(0f, 0.05f, 2.4f), 46f, 400f);
                yield return null;
                foreach (WorldItem fallen in Object.FindObjectsByType<WorldItem>()) if (fallen.IsSpawned) fallen.NetworkObject.Despawn(true);
                yield return null;
            }
        }

        static IEnumerator Await(System.Func<bool> ready, float seconds)
        {
            float limit = Time.time + seconds;
            while (!ready() && Time.time < limit) yield return null;
        }

        static IEnumerator FamilyTurn(PlayerAgent player, string gun)
        {
            WeaponController weapon = player.weapon;
            ushort index = Game.items.IndexOf(gun);
            InventoryModel model = player.inventory.model;
            yield return Await(() => model.Count(index) > 0 || model.Equipped(EquipSlot.Primary).item == index || model.Equipped(EquipSlot.Secondary).item == index, 25f);
            yield return new WaitForSeconds(0.4f);
            int slot = model.Equipped(EquipSlot.Primary).item == index ? 1 : model.Equipped(EquipSlot.Secondary).item == index ? 2 : 3;
            if (slot == 3) player.inventory.RequestBindHotbarRpc(3, index);
            yield return new WaitForSeconds(0.3f);
            player.inventory.RequestSelectRpc((byte)slot);
            yield return Await(() => weapon.heldItem != null && weapon.heldItem.id == gun && weapon.drawProgress01 >= 1f, 5f);
            Expect(weapon.heldItem != null && weapon.heldItem.id == gun, "visitante segura " + gun);
            yield return Face(player, player.eyePosition + Vector3.forward * 7f, 0.6f);
            if (gun == MafiaRules.knuckleId)
            {
                wantFire = wantAim = true;
                yield return new WaitForSeconds(4f);
                wantFire = wantAim = false;
                yield break;
            }
            yield return new WaitForSeconds(1f);
            int before = shots;
            float until = Time.time + 9f;
            while (Time.time < until && player.inventory.heldStack.data > 0)
            {
                if (weapon.heldWeapon.fireMode == FireMode.Auto) wantFire = true;
                else if (!weapon.isReloading) Press(player);
                yield return null;
            }
            wantFire = false;
            int fired = shots - before;
            yield return Await(() => weapon.isReloading, 3f);
            yield return Await(() => !weapon.isReloading, 8f);
            yield return Await(() => player.inventory.heldStack.data == weapon.magazineSize, 2f);
            Expect(fired >= weapon.magazineSize && player.inventory.heldStack.data == weapon.magazineSize, $"visitante {gun}: {fired} tiros e recarga até {player.inventory.heldStack.data}/{weapon.magazineSize} no servidor");
        }

        static IEnumerator FamilyNet(AutoPilot pilot, PlayerAgent player)
        {
            var all = new List<string>(familyGuns) { MafiaRules.knuckleId };
            Listen(player);
            Vector3 feet = BuildRange(null, 40f);
            if (!player.IsServer)
            {
                player.vitals.godMode = true;
                player.flashlight.Value = true;
                yield return Await(() => Vector3.Distance(player.transform.position, feet) < 3f && player.motor.isGrounded, 60f);
                Expect(Vector3.Distance(player.transform.position, feet) < 3f, $"visitante está na pista, a {Vector3.Distance(player.transform.position, feet):0.0} m do ponto");
                foreach (string gun in all) yield return FamilyTurn(player, gun);
                PlayerAgent host = Other(player);
                int reloads = 0;
                int punches = 0;
                if (host != null)
                {
                    host.weapon.reloadShown += order => reloads++;
                    host.weapon.actionPlayed += action => punches += action == AvatarAction.PunchLeft || action == AvatarAction.PunchRight ? 1 : 0;
                }
                int pictures = 0;
                float end = Time.time + 45f;
                while (host != null && host.IsSpawned && Time.time < end && (reloads < 3 || punches < 5))
                {
                    if (host.model != null && host.weapon.heldItem != null && (host.model.reloadShowing || host.weapon.knuckled) && pilot.Once("vis" + Mathf.FloorToInt(Time.time * 1.5f)) && pictures++ < 14) Portrait(host, $"visto_{pictures:00}_{host.weapon.heldItem.id}", new Vector3(-1.1f, 0.25f, 1.35f), 44f);
                    yield return null;
                }
                Expect(reloads >= 3 && punches >= 5, $"visitante viu o anfitrião recarregar {reloads} vezes e dar {punches} socos");
                yield return new WaitForSeconds(1f);
                yield break;
            }
            yield return Await(() => Other(player) != null && Other(player).flashlight.Value, 200f);
            PlayerAgent guest = Other(player);
            Expect(guest != null, "anfitrião encontrou o visitante");
            if (guest == null) yield break;
            player.vitals.godMode = true;
            guest.vitals.godMode = true;
            player.ServerTeleport(feet + new Vector3(4f, 0.1f, 0f), 0f);
            float settled = 0f;
            float patience = Time.time + 50f;
            while (settled < 3f && Time.time < patience)
            {
                bool there = Vector3.Distance(guest.transform.position, feet) < 2f;
                settled = there ? settled + 0.5f : 0f;
                if (!there) guest.ServerTeleport(feet + Vector3.up * 0.1f, 0f);
                yield return new WaitForSeconds(0.5f);
            }
            Expect(settled >= 3f, $"visitante parado na pista, a {Vector3.Distance(guest.transform.position, feet):0.0} m do ponto");
            int fires = 0;
            int jabs = 0;
            int begins = 0;
            guest.weapon.actionPlayed += action =>
            {
                if (action == AvatarAction.Fire) fires++;
                if (action == AvatarAction.PunchLeft || action == AvatarAction.PunchRight) jabs++;
            };
            guest.weapon.reloadShown += order => begins++;
            foreach (string gun in all)
            {
                bool fists = gun == MafiaRules.knuckleId;
                AimPlate plate = AimPlate.Create("Parede", feet + new Vector3(0f, 1.5f, fists ? 1.5f : 7f), new Vector3(12f, 12f, 0.3f), new Color(0.85f, 0.82f, 0.74f, 1f));
                Physics.SyncTransforms();
                fires = jabs = begins = 0;
                guest.inventory.ServerClear();
                yield return null;
                DebugCheats.Give(guest, gun, 1);
                WeaponDefinition held = Game.items.Find(gun).weapon;
                if (!fists) DebugCheats.Give(guest, held.ammoItem.id, held.magazineSize + 5);
                yield return Await(() => fists ? jabs > 6 && plate.hits > 5 : begins > 0 && guest.inventory.heldStack.data == held.magazineSize && !guest.model.reloadShowing, 26f);
                yield return new WaitForSeconds(fists ? 2f : 0.6f);
                Expect(plate.total > 0f && (fists ? jabs > 5 : begins > 0), $"servidor viu {gun} do visitante: {plate.hits} acertos, {plate.total:0} de dano, {fires} clarões, {begins} recargas, {jabs} socos");
                Destroy(plate.gameObject);
            }
            player.motor.Teleport(feet + new Vector3(0f, 0.1f, 3f), 180f);
            yield return new WaitForSeconds(1.5f);
            foreach (string gun in familyGuns) yield return FullReload(player, gun);
            yield return Equip(player, MafiaRules.knuckleId);
            wantFire = wantAim = true;
            yield return new WaitForSeconds(6f);
            wantFire = wantAim = false;
            yield return new WaitForSeconds(4f);
        }
    }
}
