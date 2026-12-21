using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5W
    {
        struct Aim
        {
            public Vector3 eye;
            public Vector3 sight;
            public Vector3 center;
        }

        struct Handling
        {
            public float hip;
            public float ads;
            public float move;
            public float bloom;
            public float jitter;
            public float rate;
            public float reload;
            public int magazine;
            public Vector2[] pattern;
        }

        static readonly float[] distances = { 10f, 25f, 50f, 100f };
        static readonly string[] stances = { "em pe", "agachado", "deitado", "inclinado" };
        static readonly string[] stanceGuns = { "pistola", "fuzil_ak", "metralhadora", "rifle_caca" };

        static Handling Steady(WeaponDefinition weapon)
        {
            var saved = new Handling { hip = weapon.hipSpread, ads = weapon.adsSpread, move = weapon.moveSpread, bloom = weapon.bloomPerShot, jitter = weapon.recoilJitter, rate = weapon.fireRate, reload = weapon.reloadTime, magazine = weapon.magazineSize, pattern = weapon.recoilPattern };
            weapon.hipSpread = 0f;
            weapon.adsSpread = 0f;
            weapon.moveSpread = 0f;
            weapon.bloomPerShot = 0f;
            weapon.recoilJitter = 0f;
            weapon.fireRate = 20f;
            weapon.reloadTime = 0.1f;
            weapon.magazineSize = 60;
            weapon.recoilPattern = new[] { Vector2.zero };
            return saved;
        }

        static void Restore(WeaponDefinition weapon, Handling saved)
        {
            weapon.hipSpread = saved.hip;
            weapon.adsSpread = saved.ads;
            weapon.moveSpread = saved.move;
            weapon.bloomPerShot = saved.bloom;
            weapon.recoilJitter = saved.jitter;
            weapon.fireRate = saved.rate;
            weapon.reloadTime = saved.reload;
            weapon.magazineSize = saved.magazine;
            weapon.recoilPattern = saved.pattern;
        }

        static Aim VisibleAim(PlayerAgent player)
        {
            Camera view = player.cameraRig.worldCamera;
            var aim = new Aim { eye = view.transform.position, center = view.transform.forward, sight = view.transform.forward };
            WeaponDefinition weapon = player.weapon.heldWeapon;
            var model = viewModelField.GetValue(player.weapon) as ViewModel;
            if (player.cameraRig.isThirdPerson || weapon.scoped || player.weapon.aimBlend < 1f || model == null || model.weaponPivot == null) return aim;
            Vector3 tip = model.weaponPivot.TransformPoint(new Vector3(0f, -weapon.adsPosition.y, weapon.muzzleLocal.z));
            Vector3 port = player.cameraRig.viewModelCamera.WorldToViewportPoint(tip);
            aim.sight = view.ViewportPointToRay(new Vector3(port.x, port.y, 1f)).direction;
            return aim;
        }

        static Vector2 Degrees(Vector3 from, Vector3 to)
        {
            Vector3 local = Quaternion.Inverse(Quaternion.LookRotation(from)) * to.normalized;
            return new Vector2(Mathf.Atan2(local.x, local.z), Mathf.Atan2(local.y, local.z)) * Mathf.Rad2Deg;
        }

        static IEnumerator AdsFirst(AutoPilot pilot, PlayerAgent player) => AdsTest(player, false);

        static IEnumerator AdsThird(AutoPilot pilot, PlayerAgent player) => AdsTest(player, true);

        static IEnumerator AdsTest(PlayerAgent player, bool third)
        {
            Vector3 feet = BuildRange(player, 140f);
            Listen(player);
            AimPlate plate = AimPlate.Create("Alvo", feet + Vector3.forward * 25f, new Vector3(30f, 30f, 0.2f), new Color(0.85f, 0.82f, 0.74f, 1f));
            yield return new WaitForSeconds(0.6f);
            var worst = new Dictionary<string, float>();
            int missing = 0;
            player.cameraRig.SetThirdPerson(third);
            string view = third ? "3a" : "1a";
            foreach (string gun in allGuns)
            {
                if (Game.items.Find(gun) == null) continue;
                yield return Equip(player, gun);
                WeaponDefinition weapon = player.weapon.heldWeapon;
                Handling saved = Steady(weapon);
                bool full = System.Array.IndexOf(stanceGuns, gun) >= 0;
                for (int stance = 0; stance < (full ? 5 : 2); stance++)
                {
                    bool hip = stance == 0;
                    string label = $"{view} {gun} {(hip ? "quadril" : "mira " + stances[stance - 1])}";
                    yield return Stand(player, hip ? 0 : stance - 1);
                    wantAim = !hip;
                    yield return new WaitForSeconds(hip ? 0.35f : weapon.adsTime + 0.45f);
                    string line = string.Empty;
                    for (int i = 0; i < distances.Length; i++)
                    {
                        plate.transform.position = feet + Vector3.forward * (distances[i] + 0.1f);
                        Physics.SyncTransforms();
                        yield return null;
                        yield return MeasureShot(player, plate);
                        float error = measured.magnitude;
                        if (error > 90f) missing++;
                        else if (weapon.weaponClass != WeaponClass.Bow && (weapon.weaponClass != WeaponClass.Shotgun || distances[i] <= 50f) && (!worst.TryGetValue(view, out float peak) || error > peak)) worst[view] = error;
                        line += $" {distances[i]:0}m=({measured.x:+0.00;-0.00},{measured.y:+0.00;-0.00})";
                    }
                    pilot.Note(label + line);
                }
                yield return Stand(player, 0);
                Restore(weapon, saved);
            }
            foreach (KeyValuePair<string, float> pair in worst) Expect(pair.Value < 0.08f, $"pior erro sistematico em {pair.Key} pessoa ate 100 m (sem besta; escopetas ate 50 m): {pair.Value:0.000} graus; {missing} tiros sem impacto");
            yield return Turning(player, plate, feet, third);
            if (!third) yield return Bursts(player, feet, plate);
        }

        static IEnumerator Stand(PlayerAgent player, int stance)
        {
            wantCrouch = stance == 1;
            wantLean = stance == 3 ? 1f : 0f;
            bool prone = stance == 2;
            if (player.motor.isProne != prone)
            {
                GameInput.SimulatePress(GameButton.Prone);
                yield return new WaitForSeconds(0.9f);
            }
            else if (stance != 0)
            {
                yield return new WaitForSeconds(0.5f);
            }
            float pitch = player.motor.pitch;
            player.motor.AddRecoil(pitch + 0.6f, -player.motor.yaw);
        }

        static Vector2 measured;

        static IEnumerator MeasureShot(PlayerAgent player, AimPlate plate)
        {
            measured = new Vector2(99f, 99f);
            ItemStack held = player.inventory.heldStack;
            if (held.data < 4)
            {
                player.inventory.ServerSetHeldData(60);
                yield return new WaitForSeconds(0.35f);
            }
            plate.Clear();
            Aim aim = default;
            onShot = () => aim = VisibleAim(player);
            int before = shots;
            float limit = Time.time + 1f;
            while (shots == before && Time.time < limit)
            {
                Press(player);
                yield return null;
            }
            pressBuffer.SetValue(player.weapon, -1f);
            limit = Time.time + 1.2f;
            while (plate.hits == 0 && Time.time < limit) yield return null;
            onShot = null;
            if (plate.hits > 0) measured = Degrees(aim.sight, plate.point - aim.eye);
            yield return new WaitForSeconds(0.06f);
        }

        static IEnumerator Turning(PlayerAgent player, AimPlate plate, Vector3 feet, bool third)
        {
            plate.transform.position = feet + Vector3.forward * 25f;
            {
                yield return Equip(player, "fuzil_m4");
                WeaponDefinition weapon = player.weapon.heldWeapon;
                Handling saved = Steady(weapon);
                wantAim = true;
                yield return new WaitForSeconds(0.8f);
                float worst = 0f;
                player.inventory.ServerSetHeldData(60);
                yield return new WaitForSeconds(0.4f);
                for (int i = 0; i < 6; i++)
                {
                    player.motor.AddRecoil(0f, -28.8f);
                    float until = Time.time + 0.14f;
                    while (Time.time < until)
                    {
                        player.motor.AddRecoil(0f, 90f * Time.deltaTime);
                        yield return null;
                    }
                    plate.Clear();
                    Aim aim = default;
                    int before = shots;
                    onShot = () => aim = VisibleAim(player);
                    Press(player);
                    while (Time.time < until + 0.18f)
                    {
                        player.motor.AddRecoil(0f, 90f * Time.deltaTime);
                        if (shots != before) pressBuffer.SetValue(player.weapon, -1f);
                        yield return null;
                    }
                    onShot = null;
                    if (plate.hits == 0) continue;
                    Vector2 error = Degrees(aim.sight, plate.point - aim.eye);
                    pilot.Note($"giro {i}: ({error.x:0.00},{error.y:0.00}) impactos {plate.hits}");
                    worst = Mathf.Max(worst, error.magnitude);
                }
                pilot.Note($"{(third ? "3a" : "1a")} girando a 90 graus/s com M4: pior erro {worst:0.000} graus");
                Restore(weapon, saved);
            }
        }

        static IEnumerator Bursts(PlayerAgent player, Vector3 feet, AimPlate plate)
        {
            plate.transform.position = feet + Vector3.forward * 50f;
            foreach (string gun in new[] { "fuzil_ak", "fuzil_m4", "smg", "metralhadora" })
            {
                yield return Equip(player, gun);
                yield return Stand(player, 0);
                wantAim = true;
                yield return new WaitForSeconds(0.8f);
                var gaps = new List<Vector2>();
                onShot = () =>
                {
                    Aim aim = VisibleAim(player);
                    gaps.Add(Degrees(aim.center, aim.sight));
                };
                int before = shots;
                wantFire = true;
                float limit = Time.time + 3f;
                while (shots - before < 12 && Time.time < limit) yield return null;
                wantFire = false;
                onShot = null;
                float peak = 0f;
                float mean = 0f;
                foreach (Vector2 gap in gaps)
                {
                    peak = Mathf.Max(peak, gap.magnitude);
                    mean += gap.magnitude / gaps.Count;
                }
                pilot.Note($"rajada {gun}: ponta da mira visivel x centro real da tela, media {mean:0.00} graus, pico {peak:0.00} graus em {gaps.Count} tiros");
                yield return new WaitForSeconds(0.7f);
            }
        }
    }
}
