using System.Collections;
using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot5Astra
    {
        static bool firing;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => firing = false;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("astraMelee", (pilot, player, t) =>
            {
                if (t > 2 && pilot.Once("astra")) pilot.StartCoroutine(Strips(pilot, player));
                GameInput.simulatedFire = firing;
            });
        }

        static IEnumerator Strips(AutoPilot pilot, PlayerAgent player)
        {
            var camera = player.cameraRig;
            var view = camera.GetComponentInChildren<ViewModel>(true);
            var model = player.model;
            var weapon = player.weapon;
            player.vitals.godMode = true;
            var end = new WaitForEndOfFrame();
            const int width = 384;
            const int height = 216;
            var tile = RenderTexture.GetTemporary(width, height, 0);
            float[] marks = { 0, .12f, .22f, .32f, .4f, WeaponController.swingContact, .535f, .67f, .8f, .955f };
            var strip = new Texture2D(width * marks.Length, height, TextureFormat.RGB24, false);
            int checks = 0;
            int failures = 0;
            for (int pass = 0; pass < 2; pass++)
            {
                bool third = pass == 1;
                camera.SetThirdPerson(third);
                if (third) camera.thirdPersonOffset = new Vector3(1.02f, .26f, -1.6f);
                foreach (string id in new[] { "faca", "facao", "machado", "picareta", "taco", "martelo", "machado_pedra", "picareta_pedra" })
                {
                    player.inventory.ServerClear();
                    yield return null;
                    DebugCheats.Give(player, id, 1);
                    yield return null;
                    player.inventory.RequestBindHotbarRpc(3, Game.items.IndexOf(id));
                    player.inventory.RequestSelectRpc(3);
                    float limit = Time.time + 1.5f;
                    while (Time.time < limit && (weapon.heldItem?.id != id || weapon.drawProgress01 < 1f)) yield return null;
                    if (weapon.heldItem?.id != id || model.heldItem?.id != id)
                    {
                        failures++;
                        pilot.Note($"FALHA equipar {id} vista {pass}");
                        continue;
                    }
                    int count = id == "faca" ? 3 : id.EndsWith("_pedra") ? 1 : 2;
                    for (int step = 0; step < count; step++)
                    {
                        string name = $"{id}_{pass + 1}p_{step}";
                        int n = 0;
                        float gap = 0;
                        float contact = 0;
                        float minZ = float.MaxValue;
                        limit = Time.time + 1.65f;
                        firing = true;
                        bool started = false;
                        while (Time.time < limit && n < marks.Length)
                        {
                            yield return end;
                            float t = weapon.swingProgress01;
                            if (t <= 0 || weapon.meleeStep != step)
                            {
                                if (started) break;
                                continue;
                            }
                            firing = false;
                            started = true;
                            var frame = MeleeMoves.Sample(id, t, step, 0, 0, false);
                            if (third)
                            {
                                var hand = model.handLeft;
                                var palm = hand.position + (hand.position - model.forearmLeft.position).normalized * model.handLength;
                                if (frame.support > 0) gap = Mathf.Max(gap, Vector3.Distance(palm, model.heldItemTransform.TransformPoint(Vector3.up * frame.support)));
                            }
                            else
                            {
                                if (frame.support > 0) gap = Mathf.Max(gap, Vector3.Distance(view.leftArm.position, view.weaponPivot.TransformPoint(Vector3.up * frame.support)));
                                gap = Mathf.Max(gap, Vector3.Distance(view.rightArm.position, view.weaponPivot.position));
                                var bounds = view.weaponFilter.sharedMesh.bounds;
                                for (int i = 0; i < 8; i++)
                                {
                                    var point = bounds.center + Vector3.Scale(bounds.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                                    minZ = Mathf.Min(minZ, camera.viewModelCamera.transform.InverseTransformPoint(view.weaponPivot.TransformPoint(point)).z);
                                }
                            }
                            if (t < marks[n]) continue;
                            if (marks[n] == WeaponController.swingContact) contact = t;
                            var previous = RenderTexture.active;
                            Graphics.Blit(Game.pixels.screenCamera.targetTexture, tile);
                            RenderTexture.active = tile;
                            strip.ReadPixels(new Rect(0, 0, width, height), width * n, 0, false);
                            RenderTexture.active = previous;
                            n++;
                        }
                        firing = false;
                        bool ok = n == marks.Length && contact < .52f && gap < .045f && (third || minZ > camera.viewModelCamera.nearClipPlane);
                        checks++;
                        if (!ok) failures++;
                        pilot.Note($"{(ok ? "OK" : "FALHA")} {name} quadros={n} contato={contact:0.000} mão={gap * 1000:0}mm" + (third ? "" : $" z={minZ:0.000}m"));
                        if (n == marks.Length) File.WriteAllBytes(Path.Combine(pilot.shotFolder, name + ".png"), strip.EncodeToPNG());
                    }
                }
            }
            RenderTexture.ReleaseTemporary(tile);
            Object.Destroy(strip);
            pilot.Note($"ASTRA sequências={checks} falhas={failures}");
            pilot.Leave();
        }
    }
}
