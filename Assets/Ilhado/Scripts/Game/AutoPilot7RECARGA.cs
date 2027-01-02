using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5W
    {
        static readonly string[] singleGuns = { "escopeta_pump", "rifle_alavanca", "rifle_caca", "escopeta_dupla", "escopeta_simples", "revolver", "bazuca_quadrupla" };
        static readonly FieldInfo statValues = typeof(PlayerStats).GetField("values", hidden);

        static void RegisterRounds()
        {
            AutoPilot.RegisterMode("r7Regras", (pilot, player, t) => Drive(pilot, player, t, RoundRules));
            AutoPilot.RegisterMode("r7Fotos", (pilot, player, t) => Drive(pilot, player, t, RoundPhotos));
            AutoPilot.RegisterMode("r7Rede", (pilot, player, t) => Drive(pilot, player, t, RoundNet));
            AutoPilot.RegisterMode("r7Granada", (pilot, player, t) => Drive(pilot, player, t, RoundLauncher));
            AutoPilot.ShareMode("r7Rede");
            RegisterFamily();
        }

        static int Spare(PlayerAgent player) => player.inventory.model.Count(Game.items.IndexOf(player.weapon.heldWeapon.ammoItem));

        static IEnumerator Ready(PlayerAgent player, string gun, int loaded, int spare, params string[] mods)
        {
            yield return Equip(player, gun, mods);
            yield return Load(player, loaded, spare);
        }

        static IEnumerator Load(PlayerAgent player, int loaded, int spare)
        {
            player.inventory.ServerSetHeldData((ushort)Mathf.Max(1, loaded));
            yield return null;
            yield return null;
            if (loaded == 0) player.inventory.ServerSetHeldData(0);
            if (spare > 0) DebugCheats.Give(player, player.weapon.heldWeapon.ammoItem.id, spare);
            yield return null;
            float limit = Time.time + 2f;
            while (!player.weapon.isReloading && Time.time < limit)
            {
                GameInput.SimulatePress(GameButton.Reload);
                yield return null;
            }
            GameInput.simulatedFireFrame = -10;
        }

        static IEnumerator UntilLoaded(PlayerAgent player, int rounds, float extra = 0f)
        {
            float limit = Time.time + 9f;
            while (player.weapon.isReloading && player.weapon.ammoInMagazine < rounds && Time.time < limit) yield return null;
            if (extra > 0f) yield return new WaitForSeconds(extra);
        }

        static bool Whole(PlayerAgent player, int total) => player.inventory.heldStack.data + Spare(player) == total && player.weapon.ammoInMagazine + player.weapon.ammoInReserve == total && player.weapon.ammoInMagazine == player.inventory.heldStack.data;

        static IEnumerator RoundRules(AutoPilot pilot, PlayerAgent player)
        {
            BuildRange(player, 60f);
            Listen(player);
            WeaponController weapon = player.weapon;
            yield return new WaitForSeconds(0.6f);
            foreach (string gun in singleGuns)
            {
                yield return Ready(player, gun, 0, 40);
                int capacity = weapon.magazineSize;
                float begun = Time.time;
                float planned = weapon.reloadLead + weapon.reloadLength;
                int steps = 0;
                int last = 0;
                float firstIn = -1f;
                float hitch = 0f;
                int total = player.inventory.heldStack.data + Spare(player);
                bool steady = weapon.isLoadingRounds;
                while (weapon.isReloading)
                {
                    if (weapon.ammoInMagazine != last)
                    {
                        int added = weapon.ammoInMagazine - last;
                        steady &= Whole(player, total) && (added == 1 || Time.deltaTime > 0.15f);
                        last = weapon.ammoInMagazine;
                        steps += added;
                        if (firstIn < 0f) firstIn = Time.time - begun;
                    }
                    hitch = Mathf.Max(hitch, Time.deltaTime);
                    yield return null;
                }
                float full = Time.time - begun;
                Expect(steady && steps == capacity && last == capacity && Whole(player, total) && Mathf.Abs(full - planned) < 0.06f + hitch * 2f && Mathf.Abs(planned - weapon.heldWeapon.reloadTime) < 0.02f, $"{gun}: vazia, {steps} balas uma por uma em {full:0.00} s (tabela {weapon.heldWeapon.reloadTime:0.00}), primeira em {firstIn:0.00} s, munição confere");
                if (capacity < 2) continue;

                yield return Ready(player, gun, capacity - 1, 10);
                float single = weapon.reloadLead + weapon.reloadLength;
                while (weapon.isReloading) yield return null;
                Expect(weapon.ammoInMagazine == capacity && Whole(player, capacity + 9) && single < planned * 0.75f, $"{gun}: uma bala só leva {single:0.00} s");

                yield return Ready(player, gun, 0, 10);
                yield return UntilLoaded(player, 1, 0.12f);
                wantAim = true;
                yield return null;
                yield return null;
                int kept = weapon.ammoInMagazine;
                bool stopped = !weapon.isReloading && weapon.isAiming;
                yield return new WaitForSeconds(0.7f);
                Expect(stopped && kept >= 1 && kept == weapon.ammoInMagazine && !weapon.isReloading && weapon.isAiming && weapon.aimBlend > 0.95f && Whole(player, 10), $"{gun}: mirar para na hora com {kept} dentro, e fica assim");
                wantAim = false;
                yield return new WaitForSeconds(0.3f);

                yield return Ready(player, gun, 1, 10);
                yield return UntilLoaded(player, 2, 0.05f);
                int before = shots;
                kept = weapon.ammoInMagazine;
                begun = Time.time;
                GameInput.simulatedFireFrame = Time.frameCount;
                yield return null;
                yield return null;
                while (shots == before && Time.time < begun + 1f) yield return null;
                float waited = Time.time - begun;
                yield return new WaitForSeconds(0.25f);
                Expect(shots == before + 1 && waited < 0.12f + 2f * Time.maximumDeltaTime && weapon.ammoInMagazine == kept - 1 && Whole(player, 10), $"{gun}: atirar no meio dispara em {waited:0.00} s, sobram {weapon.ammoInMagazine} de {kept}");
            }

            yield return Ready(player, "escopeta_pump", 0, 10);
            yield return new WaitForSeconds(0.25f);
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return null;
            yield return null;
            bool still = weapon.isReloading;
            float patience = Time.time + 3f;
            while (weapon.isReloading && Time.time < patience) yield return null;
            Expect(still && weapon.ammoInMagazine == 1 && Whole(player, 10), $"vazia, clicar espera a primeira bala entrar e para: {weapon.ammoInMagazine}");

            yield return Ready(player, "escopeta_pump", 0, 2);
            while (weapon.isReloading) yield return null;
            Expect(weapon.ammoInMagazine == 2 && Whole(player, 2), $"só 2 na mochila: {weapon.ammoInMagazine} dentro");

            yield return Ready(player, "rifle_alavanca", 0, 20);
            yield return UntilLoaded(player, 3);
            player.inventory.RequestSelectRpc(0);
            yield return new WaitForSeconds(0.4f);
            int slotted = 0;
            foreach (ItemStack stack in player.inventory.model.equipment) if (stack.item == Game.items.IndexOf("rifle_alavanca")) slotted = stack.data;
            Expect(!weapon.isReloading && slotted == 3 && player.inventory.model.Count(Game.items.IndexOf("municao_44")) == 17, $"guardar a arma no meio mantém {slotted} dentro");

            yield return Ready(player, "escopeta_pump", 0, 30, "reliquia_mecha_bandido");
            float started = Time.time;
            while (weapon.isReloading) yield return null;
            Expect(weapon.ammoInMagazine == 12 && Whole(player, 30) && Mathf.Abs(Time.time - started - weapon.heldWeapon.reloadTime) < 0.1f, $"pente dobrado: {weapon.ammoInMagazine} balas em {Time.time - started:0.00} s");

            yield return Equip(player, "escopeta_pump");
            DebugCheats.Give(player, "cartucho_12", 20);
            yield return new WaitForSeconds(0.4f);
            ((float[])statValues.GetValue(player.stats))[(int)StatId.ReloadSpeedPercent] = 50f;
            player.inventory.ServerSetHeldData(0);
            while (!weapon.isReloading) yield return null;
            started = Time.time;
            while (weapon.isReloading) yield return null;
            Expect(weapon.ammoInMagazine == 6 && Time.time - started < weapon.heldWeapon.reloadTime / 1.3f, $"bônus de 50% na recarga: {weapon.ammoInMagazine} em {Time.time - started:0.00} s");
            player.stats.Recalculate(player.inventory.model);

            AdminSystem.instance.infiniteAmmo.Value = true;
            yield return Ready(player, "escopeta_dupla", 0, 0);
            while (weapon.isReloading) yield return null;
            Expect(weapon.ammoInMagazine == 2 && Spare(player) == 0, $"munição infinita: {weapon.ammoInMagazine} dentro sem gastar nada");
            AdminSystem.instance.infiniteAmmo.Value = false;

            yield return Ready(player, "escopeta_pump", 0, 20);
            MethodInfo sneak = typeof(WeaponController).GetMethod("RoundInRpc", hidden);
            for (ushort i = 1; i <= 6; i++) sneak.Invoke(weapon, new object[] { player.inventory.heldStack.item, (ushort)(1000 + i), default(Unity.Netcode.RpcParams) });
            Expect(player.inventory.heldStack.data <= 1 && player.inventory.heldStack.data + Spare(player) == 20, $"servidor recusa seis balas de uma vez: entraram {player.inventory.heldStack.data}");
        }

        sealed class HandTrace
        {
            readonly ViewModel view;
            Vector3 left;
            Vector3 right;
            Vector3 gun;
            bool primed;
            float step;
            public float fastest;
            public float gunFastest;

            public HandTrace(PlayerAgent player) => view = viewModelField.GetValue(player.weapon) as ViewModel;

            public void Step()
            {
                Vector3 nowLeft = view.transform.parent.InverseTransformPoint(view.leftArm.position);
                Vector3 nowRight = view.transform.parent.InverseTransformPoint(view.rightArm.position);
                Vector3 nowGun = view.transform.localPosition;
                float dt = Mathf.Max(0.0005f, step);
                step = Time.deltaTime;
                if (primed)
                {
                    fastest = Mathf.Max(fastest, (nowLeft - left).magnitude / dt, (nowRight - right).magnitude / dt);
                    gunFastest = Mathf.Max(gunFastest, (nowGun - gun).magnitude / dt);
                }
                primed = true;
                left = nowLeft;
                right = nowRight;
                gun = nowGun;
            }
        }

        static IEnumerator RoundLauncher(AutoPilot pilot, PlayerAgent player)
        {
            BuildRange(player, 60f);
            Listen(player);
            WeaponController weapon = player.weapon;
            yield return new WaitForSeconds(0.6f);
            foreach (string gun in Asked("-armas") ? WantedGuns() : singleGuns)
            {
                uint extra = Parts(gun, "lanca_granadas");
                yield return EquipFitted(player, gun, extra);
                if (extra == 0 || !weapon.heldWeapon.hasLauncher)
                {
                    pilot.Note(gun + ": sem lançador");
                    continue;
                }
                DebugCheats.Give(player, "granada", 3);
                yield return new WaitForSeconds(1.2f);
                bool single = weapon.magazineSize < 2;
                yield return Load(player, single ? 0 : 1, 10);
                int total = player.inventory.heldStack.data + Spare(player);
                if (single) yield return new WaitForSeconds(0.5f);
                else yield return UntilLoaded(player, 2, 0.05f);
                int kept = weapon.ammoInMagazine;
                int grenades = weapon.grenadesLeft;
                bool loading = weapon.isReloading;
                weapon.LaunchForTest();
                bool stopped = !weapon.isReloading;
                yield return new WaitForSeconds(0.4f);
                Picture($"g_{gun}");
                Expect((loading || kept == weapon.magazineSize) && stopped && weapon.grenadesLeft == grenades - 1 && (single || weapon.ammoInMagazine == kept) && Whole(player, total), $"{gun}: lançar granada para a recarga com {kept}, granadas {grenades} para {weapon.grenadesLeft}, dentro {weapon.ammoInMagazine}");
                yield return new WaitForSeconds(single ? 2.8f : 0.5f);
                Expect(single ? weapon.ammoInMagazine == 1 : !weapon.isReloading, $"{gun}: depois da granada fica com {weapon.ammoInMagazine}");
            }
        }

        static string AfterFlag(string flag)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int index = System.Array.IndexOf(args, flag);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : "";
        }

        static IEnumerator RoundPhotos(AutoPilot pilot, PlayerAgent player)
        {
            BuildRange(player, 40f);
            Listen(player);
            WeaponController weapon = player.weapon;
            string eyes = AfterFlag("-vista");
            string[] mods = AfterFlag("-mods").Split(',', System.StringSplitOptions.RemoveEmptyEntries);
            string[] pieces = AfterFlag("-pecas").Split(',', System.StringSplitOptions.RemoveEmptyEntries);
            bool whole = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cheia") >= 0;
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-canhoto") >= 0) GameSettings.sessionLeftHanded = true;
            yield return new WaitForSeconds(0.6f);
            string[] wanted = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-armas") >= 0 ? WantedGuns() : singleGuns;
            foreach (string gun in wanted)
            {
                for (int view = 0; view < 2; view++)
                {
                    bool third = view == 1;
                    if (eyes.Length > 0 && eyes != (third ? "fora" : "dentro")) continue;
                    var corner = new Vector3(gun == "bazuca_quadrupla" ? 0.9f : -1.15f, 0.25f, 1.25f);
                    player.cameraRig.SetThirdPerson(third);
                    if (pieces.Length > 0) yield return EquipFitted(player, gun, Parts(gun, pieces));
                    else yield return Equip(player, gun, mods);
                    int capacity = weapon.magazineSize;
                    int start = whole ? 0 : Mathf.Max(0, capacity - 3);
                    if (pieces.Length > 0) yield return Load(player, start, 12);
                    else yield return Ready(player, gun, start, 12, mods);
                    Time.timeScale = 0.1f;
                    var trace = new HandTrace(player);
                    int next = 0;
                    const int moments = 12;
                    while (weapon.isReloading)
                    {
                        if (next < moments && weapon.reloadProgress01 >= (next + 0.5f) / moments)
                        {
                            if (third) Portrait(player, $"t_{gun}_{next:00}", corner, 40f);
                            else Picture($"f_{gun}_{next:00}");
                            next++;
                        }
                        trace.Step();
                        yield return null;
                    }
                    Time.timeScale = 1f;
                    if (!third) Expect(trace.fastest < 11f, $"{gun}: mão até {trace.fastest:0.0} m/s, arma até {trace.gunFastest:0.0} m/s");
                    if (capacity < 2 || whole) continue;
                    if (pieces.Length > 0) yield return Load(player, 0, 12);
                    else yield return Ready(player, gun, 0, 12);
                    yield return UntilLoaded(player, 1);
                    float share = ReloadPace.Of(weapon.heldWeapon, capacity).fetch;
                    yield return new WaitForSeconds(share * 0.62f);
                    Time.timeScale = 0.05f;
                    wantAim = true;
                    next = 0;
                    trace = new HandTrace(player);
                    float limit = Time.time + 0.4f;
                    while (Time.time < limit)
                    {
                        if (!weapon.isReloading && next < 6 && weapon.sinceReloadBreak >= next * 0.035f)
                        {
                            if (third) Portrait(player, $"tc_{gun}_{next:00}", corner, 40f);
                            else Picture($"fc_{gun}_{next:00}");
                            next++;
                        }
                        trace.Step();
                        yield return null;
                    }
                    if (!third) Expect(!weapon.isReloading && trace.fastest < 16f, $"{gun}: parada no meio, mão até {trace.fastest:0.0} m/s, arma até {trace.gunFastest:0.0} m/s");
                    wantAim = false;
                    Time.timeScale = 1f;
                    yield return new WaitForSeconds(0.3f);
                }
            }
        }

        static IEnumerator RoundNet(AutoPilot pilot, PlayerAgent player)
        {
            WeaponController weapon = player.weapon;
            if (player.IsServer)
            {
                float start = Time.time;
                while ((Other(player) == null || !Other(player).flashlight.Value) && Time.time < start + 200f) yield return null;
                PlayerAgent guest = Other(player);
                Expect(guest != null, "anfitrião encontrou o visitante");
                if (guest == null) yield break;
                yield return new WaitForSeconds(1.5f);
                player.ServerTeleport(guest.transform.position + new Vector3(2.5f, 0.3f, 2.5f), 180f);
                WeaponController far = guest.weapon;
                int begins = 0;
                int stops = 0;
                int animated = 0;
                far.reloadShown += order => begins++;
                far.reloadStopped += () => stops++;
                foreach (string gun in new[] { "escopeta_pump", "revolver", "bazuca_quadrupla" })
                {
                    guest.inventory.ServerClear();
                    yield return null;
                    DebugCheats.Give(guest, gun, 1);
                    DebugCheats.Give(guest, Game.items.Get(Game.items.IndexOf(gun)).weapon.ammoItem.id, 20);
                    begins = 0;
                    stops = 0;
                    animated = 0;
                    float limit = Time.time + 25f;
                    float nextHitch = Time.realtimeSinceStartup + 1f;
                    while (Time.time < limit && stops < 2)
                    {
                        if (Asked("-engasga") && Time.realtimeSinceStartup > nextHitch)
                        {
                            System.Threading.Thread.Sleep(900);
                            nextHitch = Time.realtimeSinceStartup + 0.8f;
                        }
                        if (guest.model != null && guest.model.reloadShowing)
                        {
                            animated++;
                            int beat = Mathf.FloorToInt(Time.time * 4f);
                            if (pilot.Once("rede" + beat)) Portrait(guest, $"rede_{beat:0000}_{gun}", new Vector3(-1.15f, 0.25f, 1.35f), 44f);
                        }
                        yield return null;
                    }
                    yield return new WaitForSeconds(1.2f);
                    Expect(begins >= 2 && stops == 2 && animated > 10 && (guest.model == null || !guest.model.reloadShowing), $"anfitrião viu {gun} do visitante: {begins} recargas, {stops} paradas, corpo animado em {animated} quadros");
                    yield return new WaitForSeconds(1.5f);
                }
                foreach (string gun in new[] { "escopeta_pump", "rifle_alavanca" })
                {
                    yield return Ready(player, gun, 0, 20);
                    yield return UntilLoaded(player, 2, 0.05f);
                    wantAim = true;
                    yield return new WaitForSeconds(0.6f);
                    wantAim = false;
                    yield return new WaitForSeconds(1f);
                }
                yield return new WaitForSeconds(4f);
                yield break;
            }
            Listen(player);
            player.flashlight.Value = true;
            PlayerAgent host = null;
            float patience = Time.time + 30f;
            while (host == null && Time.time < patience)
            {
                host = Other(player);
                yield return null;
            }
            int seen = 0;
            int ended = 0;
            if (host != null)
            {
                host.weapon.reloadShown += order => seen += order.capacity > 1 ? 1 : 0;
                host.weapon.reloadStopped += () => ended++;
            }
            foreach (string gun in new[] { "escopeta_pump", "revolver", "bazuca_quadrupla" })
            {
                patience = Time.time + 20f;
                ushort index = Game.items.IndexOf(gun);
                while (Time.time < patience && (player.inventory.model.Count(index) == 0 && player.inventory.model.Equipped(EquipSlot.Primary).item != index && player.inventory.model.Equipped(EquipSlot.Secondary).item != index)) yield return null;
                yield return new WaitForSeconds(0.4f);
                int slot = player.inventory.model.Equipped(EquipSlot.Primary).item == index ? 1 : player.inventory.model.Equipped(EquipSlot.Secondary).item == index ? 2 : 3;
                if (slot == 3) player.inventory.RequestBindHotbarRpc(3, index);
                yield return new WaitForSeconds(0.3f);
                player.inventory.RequestSelectRpc((byte)slot);
                patience = Time.time + 4f;
                while (Time.time < patience && (weapon.heldItem == null || weapon.heldItem.id != gun || weapon.drawProgress01 < 1f)) yield return null;
                if (weapon.heldItem == null || weapon.heldItem.id != gun)
                {
                    Expect(false, "visitante segura " + gun);
                    continue;
                }
                int total = player.inventory.heldStack.data + Spare(player);
                int breaks = weapon.reloadBreaks;
                patience = Time.time + 12f;
                while (player.inventory.heldStack.data > 0 && Time.time < patience)
                {
                    if (!weapon.isReloading) Press(player);
                    yield return null;
                }
                total = player.inventory.heldStack.data + Spare(player);
                patience = Time.time + 3f;
                while (!weapon.isReloading && Time.time < patience) yield return null;
                yield return UntilLoaded(player, 2, 0.05f);
                int kept = weapon.ammoInMagazine;
                wantAim = true;
                yield return null;
                yield return null;
                bool stopped = !weapon.isReloading;
                yield return new WaitForSeconds(0.8f);
                patience = Time.time + 3f;
                while (!Whole(player, total) && Time.time < patience) yield return null;
                wantAim = false;
                Expect(stopped && kept >= 2 && weapon.ammoInMagazine == kept && Whole(player, total), $"visitante {gun}: parou mirando com {kept}, servidor {player.inventory.heldStack.data}, total {player.inventory.heldStack.data + Spare(player)} de {total}");
                yield return new WaitForSeconds(0.2f);
                patience = Time.time + 2f;
                while (!weapon.isReloading && Time.time < patience)
                {
                    GameInput.SimulatePress(GameButton.Reload);
                    yield return null;
                }
                int before = shots;
                yield return UntilLoaded(player, kept + 1, 0.05f);
                int inside = weapon.ammoInMagazine;
                bool loading = weapon.isReloading;
                GameInput.simulatedFireFrame = Time.frameCount;
                yield return null;
                yield return null;
                pilot.Note($"clique com {inside} dentro, recarregando={loading}, depois={weapon.isReloading}, parou há {weapon.sinceReloadBreak:0.00} s, tiros {shots - before}, mira {weapon.isAiming}");
                yield return new WaitForSeconds(0.9f);
                patience = Time.time + 3f;
                while (!Whole(player, total - 1) && Time.time < patience) yield return null;
                Expect(weapon.reloadBreaks == breaks + 2, $"visitante {gun}: só as 2 paradas pedidas, {weapon.reloadBreaks - breaks} no total");
                Expect(shots == before + 1 && Whole(player, total - 1), $"visitante {gun}: parou atirando, tiros {shots - before}, último há {weapon.sinceShot:0.00} s, {weapon.ammoInMagazine} dentro, total {player.inventory.heldStack.data + Spare(player)} de {total - 1}");
                yield return new WaitForSeconds(1.2f);
            }
            patience = Time.time + 30f;
            while (Time.time < patience && ended < 2) yield return null;
            Expect(seen >= 2 && ended >= 2, $"visitante viu o anfitrião recarregar {seen} vezes e parar {ended}");
            yield return new WaitForSeconds(1f);
        }
    }
}
