using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5W
    {
        static readonly string[] scopedGuns = { "rifle_caca", "awp", "fuzil_dmr", "sniper_50" };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterMira()
        {
            AutoPilot.RegisterMode("miraScope", (pilot, player, t) => Drive(pilot, player, t, ScopeTest));
        }

        static IEnumerator Zoom(PlayerAgent player, float zoom)
        {
            float limit = Time.time + 3f;
            while (!Mathf.Approximately(player.weapon.scopeZoom, zoom) && Time.time < limit)
            {
                GameInput.simulatedZoom = player.weapon.scopeZoom < zoom ? 1 : -1;
                yield return new WaitForSeconds(0.06f);
            }
            yield return new WaitForSeconds(0.45f);
        }

        static IEnumerator ScopeTest(AutoPilot pilot, PlayerAgent player)
        {
            bool before = GameSettings.thirdPerson;
            Vector3 feet = BuildRange(player, 120f);
            Listen(player);
            AimPlate target = Target(feet, 0f, 60f);
            Target(feet, 2.5f, 30f);
            Target(feet, -4f, 95f);
            yield return new WaitForSeconds(0.6f);
            Camera view = player.cameraRig.worldCamera;
            for (int g = 0; g < scopedGuns.Length; g++)
            {
                bool third = g != 1;
                string gun = scopedGuns[g];
                player.cameraRig.SetThirdPerson(third);
                yield return Equip(player, gun);
                DebugCheats.Give(player, player.weapon.heldWeapon.ammoItem.id, 30);
                yield return Face(player, target.transform.position, 0.8f);
                int slot = player.inventory.heldSlot.Value;
                float hipLook = player.motor.lookScale;
                wantAim = true;
                float began = Time.time;
                float jump = 0f;
                Vector3 last = view.transform.position;
                while (!player.weapon.scopeView && Time.time < began + 2f)
                {
                    yield return new WaitForEndOfFrame();
                    jump = Mathf.Max(jump, Vector3.Distance(last, view.transform.position) / Mathf.Max(0.005f, Time.deltaTime));
                    last = view.transform.position;
                }
                yield return new WaitForSeconds(0.4f);
                var overlay = Object.FindAnyObjectByType<CombatScope>();
                float off = Vector3.Distance(view.transform.position, player.eyePosition);
                Expect(player.weapon.scopeView && !player.cameraRig.isThirdPerson && off < 0.05f && (overlay != null || !CombatLibrary.canRender), $"{gun}: mirando com a visao em {(third ? "3a" : "1a")} pessoa a camera fica no olho ({off:0.000} m), luneta aberta={overlay != null}, maior passo {jump:0.0} m/s, zoom inicial {player.weapon.scopeZoom}x");
                foreach (float zoom in new[] { 2f, 4f, 8f })
                {
                    yield return Zoom(player, zoom);
                    yield return Face(player, target.transform.position, 0.5f);
                    float wanted = 2f * Mathf.Atan(Mathf.Tan(GameSettings.fieldOfView * 0.5f * Mathf.Deg2Rad) / zoom) * Mathf.Rad2Deg;
                    Expect(Mathf.Abs(view.fieldOfView - wanted) < 0.15f && Mathf.Abs(player.motor.lookScale * zoom - 1f) < 0.03f && player.inventory.heldSlot.Value == slot, $"{gun} {zoom}x: campo {view.fieldOfView:0.00} (esperado {wanted:0.00}), sensibilidade {player.motor.lookScale:0.000} de {hipLook:0.00}, arma continua na mao");
                    if (g < 2) Picture($"luneta_{gun}_{zoom:0}x");
                    yield return new WaitForSeconds(0.2f);
                }
                target.Clear();
                Vector3 center = view.transform.position + view.transform.forward * (target.transform.position.z - 0.25f - view.transform.position.z) / Mathf.Max(0.1f, view.transform.forward.z);
                yield return Trigger(player);
                float fired = Time.time;
                bool dropped = false;
                float farthest = 0f;
                bool pulled = false;
                while (Time.time < fired + 1.5f)
                {
                    yield return new WaitForEndOfFrame();
                    dropped |= player.cameraRig.isThirdPerson;
                    farthest = Mathf.Max(farthest, Vector3.Distance(view.transform.position, player.eyePosition));
                    if (g == 1 && !pulled && player.weapon.boltProgress01 > 0.4f)
                    {
                        pulled = true;
                        Picture("luneta_ferrolho");
                    }
                }
                float error = target.hits > 0 ? Vector2.Distance(target.point, center) : 99f;
                Expect(target.hits > 0 && error < 0.06f, $"{gun}: tiro a 60 m caiu a {error * 100f:0.0} cm do ponto vermelho");
                Expect(!dropped && farthest < 0.08f, $"{gun}: no ciclo do tiro a camera nao saiu do olho (maximo {farthest:0.000} m)");
                wantAim = false;
                yield return new WaitForSeconds(0.9f);
                float back = Vector3.Distance(view.transform.position, player.eyePosition);
                Expect(player.cameraRig.isThirdPerson == third && (!third || back > 1.5f) && player.motor.lookScale > 0.99f, $"{gun}: soltou a mira, terceira pessoa={player.cameraRig.isThirdPerson}, camera a {back:0.00} m");
            }
            player.cameraRig.SetThirdPerson(true);
            yield return Equip(player, "awp");
            yield return Face(player, target.transform.position, 0.6f);
            wantAim = true;
            for (int i = 0; i < 6; i++)
            {
                yield return new WaitForSeconds(0.06f);
                Picture("entrada_" + i);
            }
            wantAim = false;
            yield return new WaitForSeconds(0.5f);
            GameSettings.thirdPerson = before;
        }
    }
}
