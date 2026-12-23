using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5W
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterReload()
        {
            AutoPilot.RegisterMode("r6Recarga", (pilot, player, t) => Drive(pilot, player, t, ReloadTest));
            AutoPilot.RegisterMode("r6Maos", (pilot, player, t) => Drive(pilot, player, t, HandsTest));
            AutoPilot.RegisterMode("r6Rede", (pilot, player, t) => Drive(pilot, player, t, ReloadNetTest));
            AutoPilot.ShareMode("r6Rede");
            AutoPilot.RegisterMode("r6Ciclo", (pilot, player, t) => Drive(pilot, player, t, CycleTest));
            AutoPilot.RegisterMode("r6Critico", (pilot, player, t) => Drive(pilot, player, t, CriticTest));
            RegisterRounds();
        }

        static float pictureScale = 0.14f;

        static string[] WantedGuns()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int index = System.Array.IndexOf(args, "-armas");
            return index >= 0 && index + 1 < args.Length ? args[index + 1].Split(',') : allGuns;
        }

        static IEnumerator ReloadTest(AutoPilot pilot, PlayerAgent player)
        {
            BuildRange(player, 40f);
            Listen(player);
            bool pictures = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-semFotos") < 0;
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-canhoto") >= 0) GameSettings.sessionLeftHanded = true;
            int reloadsShown = 0;
            player.weapon.reloadShown += order => reloadsShown++;
            yield return new WaitForSeconds(0.6f);
            foreach (string gun in WantedGuns())
            {
                for (int pass = 0; pass < 3; pass++)
                {
                    bool empty = pass != 1;
                    bool third = pass == 2;
                    if (third && !pictures) continue;
                    player.cameraRig.SetThirdPerson(third);
                    yield return Equip(player, gun);
                    WeaponController weapon = player.weapon;
                    WeaponDefinition definition = weapon.heldWeapon;
                    if (definition == null || !definition.usesAmmo) continue;
                    int capacity = weapon.magazineSize;
                    if (!empty && capacity < 2) continue;
                    player.inventory.ServerSetHeldData((ushort)(empty ? 0 : capacity / 2));
                    yield return null;
                    int started = reloadsShown;
                    DebugCheats.Give(player, definition.ammoItem.id, capacity * 2);
                    float limit = Time.time + 2f;
                    while (!weapon.isReloading && Time.time < limit)
                    {
                        GameInput.SimulatePress(GameButton.Reload);
                        yield return null;
                    }
                    float begun = Time.time;
                    float planned = weapon.reloadLead + weapon.reloadLength;
                    ViewModel view = viewModelField.GetValue(weapon) as ViewModel;
                    int moved = 0;
                    int next = 0;
                    const int moments = 8;
                    if (pictures) Time.timeScale = pictureScale;
                    while (weapon.isReloading)
                    {
                        float t = weapon.reloadProgress01;
                        if (view != null && view.reloadFrame.pose > 0f) moved++;
                        if (pictures && next < moments && t >= (next + 0.6f) / moments)
                        {
                            string label = $"{gun}_{(empty ? "v" : "c")}{next}";
                            if (third) Portrait(player, "p3_" + label, new Vector3(-1.15f, 0.25f, 1.25f), 40f);
                            else Picture("p1_" + label);
                            next++;
                        }
                        yield return null;
                    }
                    Time.timeScale = 1f;
                    float took = Time.time - begun;
                    yield return null;
                    yield return null;
                    Expect(started < reloadsShown && moved > 0 && weapon.ammoInMagazine == capacity && Mathf.Abs(took - planned) < 0.12f, $"{gun} {(third ? "3a pessoa" : empty ? "vazia" : "pela metade")}: {took:0.00} s de {planned:0.00}, {weapon.ammoInMagazine}/{capacity}, {definition.parts.Length} peças, estilo {definition.reloadStyle}, {moved} quadros animados");
                }
            }
        }

        static IEnumerator CycleTest(AutoPilot pilot, PlayerAgent player)
        {
            BuildRange(player, 60f);
            Listen(player);
            yield return new WaitForSeconds(0.6f);
            foreach (string gun in new[] { "escopeta_pump", "rifle_alavanca", "pistola", "fuzil_m4" })
            {
                yield return Equip(player, gun);
                ViewModel view = viewModelField.GetValue(player.weapon) as ViewModel;
                WeaponDefinition definition = player.weapon.heldWeapon;
                float length = ReloadMotion.CycleLength(definition, player.weapon.shotInterval);
                yield return Trigger(player);
                Time.timeScale = pictureScale * 0.6f;
                int next = 0;
                float moved = 0f;
                while (player.weapon.sinceShot < length)
                {
                    for (int i = 0; i < definition.parts.Length; i++) moved = Mathf.Max(moved, view.reloadFrame.parts[i].shift.magnitude + Quaternion.Angle(view.reloadFrame.parts[i].turn, Quaternion.identity) * 0.001f + 1f - Mathf.Max(0.0001f, view.reloadFrame.parts[i].squash));
                    if (next < 4 && player.weapon.sinceShot >= length * (next + 0.5f) / 4f) Picture($"ciclo_{gun}_{next++}");
                    yield return null;
                }
                Time.timeScale = 1f;
                Expect(moved > 0.02f, $"{gun}: peças andaram {moved:0.000} no disparo, ciclo de {length:0.00} s");
                yield return new WaitForSeconds(0.4f);
                if (definition.fireMode == FireMode.Pump) yield return LastShell(player, view, gun);
            }
        }

        static IEnumerator LastShell(PlayerAgent player, ViewModel view, string gun)
        {
            WeaponController weapon = player.weapon;
            WeaponDefinition definition = weapon.heldWeapon;
            DebugCheats.Give(player, definition.ammoItem.id, weapon.magazineSize * 2);
            player.inventory.ServerSetHeldData(1);
            yield return new WaitForSeconds(0.6f);
            yield return Trigger(player);
            Time.timeScale = pictureScale * 0.36f;
            int part = Mathf.Max(ReloadMotion.Find(definition, PartKind.Pump), ReloadMotion.Find(definition, PartKind.Lever));
            float worst = 0f;
            float started = -1f;
            float hand = 0f;
            bool primed = false;
            Vector3 last = Vector3.zero;
            Vector3 lastHand = Vector3.zero;
            float until = Time.time + 1.5f;
            while (Time.time < until)
            {
                ReloadFrame.Place(definition.parts[part], view.reloadFrame.parts[part], out Vector3 position, out Quaternion rotation, out _);
                Vector3 tip = position + rotation * new Vector3(0f, -0.06f, 0f);
                Vector3 palm = view.leftArm.localPosition;
                float step = Mathf.Max(0.0001f, Time.deltaTime);
                if (primed) worst = Mathf.Max(worst, (tip - last).magnitude / step);
                if (primed) hand = Mathf.Max(hand, (palm - lastHand).magnitude / step);
                primed = true;
                last = tip;
                lastHand = palm;
                if (started < 0f && weapon.isReloading) started = weapon.sinceShot;
                yield return null;
            }
            Time.timeScale = 1f;
            Expect(started >= 0f && worst < 7.5f && hand < 11f, $"{gun}: último cartucho, recarga {started:0.00} s depois do tiro, peça até {worst:0.0} m/s, mão até {hand:0.0} m/s");
            float limit = Time.time + 6f;
            while (weapon.isReloading && Time.time < limit) yield return null;
            Expect(weapon.ammoInMagazine == weapon.magazineSize, $"{gun}: carregada depois do último cartucho, {weapon.ammoInMagazine}/{weapon.magazineSize}");
        }

        static IEnumerator CriticTest(AutoPilot pilot, PlayerAgent player)
        {
            pictureScale = 0.3f;
            yield return CabinHands(player);
            yield return CycleTest(pilot, player);
            yield return FallenGuns(player);
            yield return ReloadTest(pilot, player);
            yield return ProneReload(player);
        }

        static IEnumerator CabinHands(PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 60f);
            yield return new WaitForSeconds(0.6f);
            Vehicle car = VehicleSystem.instance.Spawn("carro", feet + new Vector3(8f, 0.05f, 8f), Quaternion.identity, Swatch.ClothRed);
            yield return new WaitForSeconds(1f);
            if (car == null || !player.seat.ServerEnter(car, 0))
            {
                Expect(false, "entrar no carro de teste");
                yield break;
            }
            yield return new WaitForSeconds(0.6f);
            player.cameraRig.SetThirdPerson(false);
            yield return new WaitForSeconds(0.8f);
            Picture("cabine_frente");
            yield return null;
            Expect(player.model.armLeft.localScale.x < 0.01f, "dirigindo em primeira pessoa: mão do corpo recolhida");
            player.motor.AddRecoil(-34f, 0f);
            yield return new WaitForSeconds(0.4f);
            Picture("cabine_baixo");
            yield return null;
            player.cameraRig.SetThirdPerson(true);
            yield return new WaitForSeconds(0.8f);
            Portrait(player, "cabine_fora", new Vector3(-1.4f, 0.5f, 1.9f), 44f);
            yield return null;
            Expect(player.model.armLeft.localScale.x > 0.99f, "dirigindo em terceira pessoa: mão do corpo inteira");
            player.cameraRig.SetThirdPerson(false);
            yield return new WaitForSeconds(0.3f);
            car.NetworkObject.Despawn(true);
            yield return new WaitForSeconds(0.8f);
            Expect(player.model.armLeft.localScale.x > 0.99f, "fora do carro as mãos do corpo voltam");
        }

        static IEnumerator ProneReload(PlayerAgent player)
        {
            foreach (string gun in new[] { "fuzil_ak", "escopeta_pump", "revolver" })
            {
                for (int view = 0; view < 2; view++)
                {
                    player.cameraRig.SetThirdPerson(view == 1);
                    yield return Equip(player, gun);
                    if (!player.motor.isProne)
                    {
                        GameInput.SimulatePress(GameButton.Prone);
                        yield return new WaitForSeconds(1f);
                    }
                    WeaponController weapon = player.weapon;
                    player.inventory.ServerSetHeldData(0);
                    DebugCheats.Give(player, weapon.heldWeapon.ammoItem.id, weapon.magazineSize * 2);
                    float limit = Time.time + 2f;
                    while (!weapon.isReloading && Time.time < limit) yield return null;
                    Time.timeScale = pictureScale;
                    int next = 0;
                    while (weapon.isReloading)
                    {
                        if (next < 4 && weapon.reloadProgress01 >= (next + 0.6f) / 4f)
                        {
                            if (view == 1) Portrait(player, $"deitado3_{gun}_{next}", new Vector3(-1.3f, 0.1f, 1.5f), 44f);
                            else Picture($"deitado1_{gun}_{next}");
                            next++;
                        }
                        yield return null;
                    }
                    Time.timeScale = 1f;
                    Expect(player.motor.isProne && weapon.ammoInMagazine == weapon.magazineSize, $"{gun} deitado: {weapon.ammoInMagazine}/{weapon.magazineSize}");
                }
            }
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(1f);
        }

        static int LooseParts(Component body)
        {
            int count = 0;
            foreach (MeshRenderer part in body.GetComponentsInChildren<MeshRenderer>()) if (part.enabled && (part.name.StartsWith("HeldPart") || part.name.StartsWith("HeldBolt"))) count++;
            return count;
        }

        static IEnumerator FallenGuns(PlayerAgent player)
        {
            Vector3 spot = player.transform.position + player.transform.forward * 5f;
            Enemy hunter = null;
            foreach (Unity.Netcode.NetworkPrefab entry in Unity.Netcode.NetworkManager.Singleton.NetworkConfig.Prefabs.Prefabs)
            {
                if (entry.Prefab == null || !entry.Prefab.TryGetComponent(out Enemy candidate) || candidate.enemyId != "cacador") continue;
                hunter = Object.Instantiate(entry.Prefab, spot, Quaternion.Euler(0f, 180f, 0f)).GetComponent<Enemy>();
                hunter.ServerPrepare(1f, spot);
                hunter.NetworkObject.Spawn(true);
                break;
            }
            if (hunter == null) yield break;
            yield return new WaitForSeconds(1.2f);
            int before = LooseParts(hunter);
            hunter.ServerKill();
            yield return new WaitForSeconds(1.1f);
            pilot.DroneShot("cacador_caido", hunter.transform.position + new Vector3(1.6f, 1.6f, -1.8f), hunter.transform.position + Vector3.up * 0.3f, 44f, 400f);
            yield return null;
            int after = LooseParts(hunter);
            Expect(before > 0 && after == 0, $"caçador caído: {before} peças soltas em pé, {after} depois de cair");
            yield return new WaitForSeconds(0.5f);
        }

        static IEnumerator ReloadNetTest(AutoPilot pilot, PlayerAgent player)
        {
            var seen = new Dictionary<string, int>();
            if (!player.IsServer)
            {
                PlayerAgent other = null;
                player.flashlight.Value = true;
                float patience = Time.time + 30f;
                while (other == null && Time.time < patience)
                {
                    foreach (PlayerAgent agent in Object.FindObjectsByType<PlayerAgent>()) if (agent != player && agent.weapon != null) other = agent;
                    yield return null;
                }
                Expect(other != null, "cliente encontrou o anfitrião");
                if (other == null) yield break;
                other.weapon.reloadShown += order =>
                {
                    string gun = other.weapon.heldItem != null ? other.weapon.heldItem.id : "?";
                    seen[gun] = seen.TryGetValue(gun, out int count) ? count + 1 : 1;
                    pilot.Note($"visto {gun}: {order.rounds} balas, vazia={order.empty}, {order.length:0.00} s");
                };
                int animated = 0;
                float until = Time.time + 55f;
                while (seen.Count < 5 && Time.time < until && other != null && other.IsSpawned)
                {
                    if (other.model != null && other.model.reloadShowing)
                    {
                        animated++;
                        int beat = Mathf.FloorToInt(Time.time * 3f);
                        if (pilot.Once("visto" + beat)) Portrait(other, $"visto_{beat:0000}_{other.weapon.heldItem?.id}", new Vector3(-1.15f, 0.25f, 1.35f), 44f);
                    }
                    yield return null;
                }
                Expect(seen.Count >= 5, $"cliente viu {seen.Count} armas diferentes recarregando, corpo animado em {animated} quadros");
                Expect(animated > 0, "corpo do outro jogador entra na recarga");
                until = Time.time + 90f;
                while (Time.time < until && other != null && (other.model.heldItem == null || other.model.heldItem.id != "besta")) yield return null;
                yield return new WaitForSeconds(2.5f);
                Expect(other != null && other.weapon.bowEmpty, "cliente vê a besta do outro jogador desarmada");
                if (other != null) Portrait(other, "visto_besta_vazia", new Vector3(-0.9f, 0.55f, 1.1f), 40f);
                yield return new WaitForSeconds(1f);
                yield break;
            }
            float start = Time.time;
            while ((Other(player) == null || !Other(player).flashlight.Value) && Time.time < start + 200f) yield return null;
            yield return new WaitForSeconds(3f);
            PlayerAgent guest = Other(player);
            if (guest != null) guest.ServerTeleport(player.transform.position + new Vector3(2.5f, 0.3f, 2.5f), 180f);
            yield return new WaitForSeconds(3f);
            for (int pass = 0; pass < 2; pass++)
            {
                bool together = Object.FindObjectsByType<PlayerAgent>().Length > 1;
                foreach (string gun in new[] { "pistola", "fuzil_ak", "escopeta_pump", "revolver", "metralhadora" })
                {
                    yield return Equip(player, gun);
                    WeaponController weapon = player.weapon;
                    player.inventory.ServerSetHeldData((ushort)(gun == "escopeta_pump" ? 2 : 0));
                    yield return null;
                    DebugCheats.Give(player, weapon.heldWeapon.ammoItem.id, weapon.magazineSize * 2);
                    float limit = Time.time + 8f;
                    while (!weapon.isReloading && Time.time < limit)
                    {
                        GameInput.SimulatePress(GameButton.Reload);
                        yield return null;
                    }
                    while (weapon.isReloading && Time.time < limit) yield return null;
                    Expect(weapon.ammoInMagazine == weapon.magazineSize, $"{gun}: {weapon.ammoInMagazine}/{weapon.magazineSize}");
                }
                if (together && Object.FindObjectsByType<PlayerAgent>().Length < 2) break;
            }
            yield return Equip(player, "besta");
            player.inventory.ServerSetHeldData(0);
            yield return new WaitForSeconds(8f);
        }

        static IEnumerator HandsTest(AutoPilot pilot, PlayerAgent player)
        {
            BuildRange(player, 40f);
            yield return new WaitForSeconds(0.6f);
            player.inventory.ServerClear();
            yield return new WaitForSeconds(0.8f);
            for (int hand = 0; hand < 2; hand++)
            {
                Time.timeScale = 0.15f;
                if (hand == 0) wantFire = true;
                else wantAim = true;
                float limit = Time.time + 1f;
                int next = 0;
                while (Time.time < limit && next < 3)
                {
                    float t = player.weapon.swingProgress01;
                    if (t >= 0.2f + next * 0.16f) Picture($"mao_{hand}_{next++}");
                    yield return null;
                }
                wantFire = false;
                wantAim = false;
                Time.timeScale = 1f;
                yield return new WaitForSeconds(0.8f);
            }
            foreach (string item in new[] { "pistola", "fuzil_m4", "bandagem", "granada", "machado", "faca", "martelo", "refrigerante" })
            {
                if (Game.items.IndexOf(item) == 0) continue;
                yield return Equip(player, item);
                yield return new WaitForSeconds(0.5f);
                Picture("segura_" + item);
            }
            player.inventory.ServerClear();
            player.ServerTeleport(new Vector3(0f, Game.terrain.seaLevel - 0.5f, -(Game.terrain.boundaryRadius - 45f)), 180f);
            yield return new WaitForSeconds(2f);
            wantMove = Vector2.up;
            yield return new WaitForSeconds(1.2f);
            for (int i = 0; i < 4; i++)
            {
                Picture("nado_" + i);
                yield return new WaitForSeconds(0.27f);
            }
            wantMove = Vector2.zero;
            Mesh right = null;
            ViewModel view = viewModelField.GetValue(player.weapon) as ViewModel;
            if (view != null) right = view.rightArm.GetComponent<MeshFilter>().sharedMesh;
            Expect(right != null && right.GetIndexCount(0) / 3 < 1200, $"mão sem dedos: {(right != null ? right.GetIndexCount(0) / 3 : 0)} triângulos no braço");
        }
    }
}
