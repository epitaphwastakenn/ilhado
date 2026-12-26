using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ilhado
{
    public static partial class AutoPilot7TERRA
    {
        static readonly Vector2[] quarters80 = { new Vector2(1f, 1f), new Vector2(-1f, 1f), new Vector2(-1f, -1f), new Vector2(1f, -1f) };
        static readonly string[] quarterNames80 = { "nordeste", "noroeste", "sudoeste", "sudeste" };

        public static void Register80()
        {
            Mode("missil80", Clicks80, null);
            Mode("missil80Net", LauncherHost80, LauncherGuest80);
        }

        static RawImage MapPicture80()
        {
            foreach (RawImage image in Game.ui.map.GetComponentsInChildren<RawImage>(true)) if (image.name == "Imagem") return image;
            return null;
        }

        static readonly Vector3[] corners80 = new Vector3[4];

        static Vector2 ScreenOf80(Vector3 world)
        {
            RawImage picture = MapPicture80();
            Rect shown = picture.uvRect;
            Vector2 at = Game.terrain.WorldToMap01(world);
            picture.rectTransform.GetWorldCorners(corners80);
            float u = (at.x - shown.xMin) / shown.width;
            float v = (at.y - shown.yMin) / shown.height;
            Vector3 point = corners80[0] + (corners80[3] - corners80[0]) * u + (corners80[1] - corners80[0]) * v;
            return RectTransformUtility.WorldToScreenPoint(InventoryUi.EventCamera(picture), point);
        }

        static float Zoom80() => 1f / MapPicture80().uvRect.width;

        static bool Fire80<T>(Vector2 position, ExecuteEvents.EventFunction<T> action, Vector2 scroll, Vector2 pressed, bool dragging) where T : IEventSystemHandler
        {
            GameObject hit = AutoPilot6JOGADORDrag.Hit(position, out PointerEventData pointer);
            GameObject handler = hit != null ? ExecuteEvents.GetEventHandler<T>(hit) : null;
            if (handler == null) return false;
            pointer.scrollDelta = scroll;
            pointer.pressPosition = pressed;
            pointer.dragging = dragging;
            return ExecuteEvents.Execute(handler, pointer, action);
        }

        static bool Press80(Vector2 position) => Fire80(position, ExecuteEvents.pointerClickHandler, Vector2.zero, position, false);

        static IEnumerator Zoom80(Vector3 world, float wanted)
        {
            for (int i = 0; i < 12 && Zoom80() < wanted * 0.93f; i++)
            {
                Fire80(ScreenOf80(world), ExecuteEvents.scrollHandler, Vector2.up, Vector2.zero, false);
                yield return new WaitForSecondsRealtime(0.6f);
            }
        }

        static bool Quarter80(VehicleLauncher truck, Vector2 way, float least, out Vector3 found)
        {
            float half = Game.terrain.mapWorldSize * 0.5f;
            for (int i = 0; i < 400; i++)
            {
                var spot = new Vector3(way.x * half * Random.Range(0.08f, 0.8f), 0f, way.y * half * Random.Range(0.08f, 0.8f));
                float height = Game.terrain.GetHeight(spot.x, spot.z);
                if (height < Game.terrain.seaLevel + 1.5f || truck.FlatDistance(spot) < least || truck.Refusal(spot) != null) continue;
                spot.y = height;
                found = spot;
                return true;
            }
            found = Vector3.zero;
            return false;
        }

        static float Flat80(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

        static IEnumerator Clicks80(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            Random.InitState(80);
            Noon();
            AutoPilot5ST.FreezeEnemies();
            Vector3 spot = Meadow(20f, 380f, 14f);
            player.motor.Teleport(spot + Vector3.up * 0.4f + Vector3.left * 8f, 0f);
            yield return new WaitForSeconds(2.5f);
            var truck = Make("caminhao_misseis", spot + Vector3.up * 0.4f, 0f, true) as VehicleLauncher;
            yield return new WaitForSeconds(1.2f);
            yield return Board(pilot, player, truck);
            yield return new WaitForSeconds(0.6f);
            Check(pilot, "motorista vê o que fazer", player.seat.index == 0 && HudLauncher.current != null && HudLauncher.current.lineText.Contains("assumir"), "painel: " + (HudLauncher.current != null ? HudLauncher.current.lineText : "nenhum"));
            yield return Snap(pilot, "01_motorista");
            aiming = true;
            yield return new WaitForSeconds(0.15f);
            aiming = false;
            yield return new WaitForSeconds(1.2f);
            Check(pilot, "botão direito no volante assume e abre o mapa", player.seat.index == 1 && Game.ui.map.isOpen && Game.ui.map.isTargeting, "lugar " + player.seat.index + ", mapa " + Game.ui.map.isOpen);
            Quarter80(truck, quarters80[0], 160f, out Vector3 good);
            Fire80(ScreenOf80(good), ExecuteEvents.pointerMoveHandler, Vector2.zero, Vector2.zero, false);
            yield return new WaitForSeconds(0.3f);
            Check(pilot, "mira boa em lugar permitido", Game.ui.map.isPointingWell, "verde");
            yield return Snap(pilot, "02_mapa_mira");
            Vector3 close = truck.transform.position + new Vector3(38f, 0f, 20f);
            Fire80(ScreenOf80(close), ExecuteEvents.pointerMoveHandler, Vector2.zero, Vector2.zero, false);
            yield return new WaitForSeconds(0.2f);
            Press80(ScreenOf80(close));
            yield return new WaitForSeconds(0.3f);
            Check(pilot, "clique perto demais é recusado e o mapa fica", !truck.aimed.Value && Game.ui.map.isOpen && !Game.ui.map.isPointingWell, "travado " + truck.aimed.Value);
            yield return Snap(pilot, "03_mapa_recusa");
            Game.ui.CloseAll();
            yield return new WaitForSeconds(0.4f);
            GameInput.SimulatePress(GameButton.Map);
            yield return new WaitForSeconds(0.7f);
            Check(pilot, "tecla do mapa no banco do operador também mira", Game.ui.map.isOpen && Game.ui.map.isTargeting, "mapa " + Game.ui.map.isOpen);
            float worst = 0f;
            bool closed = false;
            bool brief = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-soLancar") >= 0;
            foreach (float zoom in brief ? new[] { 8f } : new[] { 1f, 4f, 8f })
            {
                for (int q = 0; q < (brief ? 1 : 4); q++)
                {
                    if (!Quarter80(truck, quarters80[q], 100f, out Vector3 point))
                    {
                        Check(pilot, "ponto no quarto " + quarterNames80[q], false, "não achei");
                        continue;
                    }
                    Game.ui.CloseAll();
                    yield return new WaitForSeconds(0.3f);
                    Game.ui.map.BeginTargeting(truck);
                    yield return new WaitForSeconds(0.4f);
                    yield return Wide80();
                    yield return Zoom80(point, zoom);
                    yield return new WaitForSeconds(0.6f);
                    Vector2 at = ScreenOf80(point);
                    Fire80(at, ExecuteEvents.pointerMoveHandler, Vector2.zero, Vector2.zero, false);
                    yield return null;
                    bool shaky = q % 2 == 1;
                    bool sent = shaky ? Fire80(at + new Vector2(5f, -4f), ExecuteEvents.pointerClickHandler, Vector2.zero, at, true) : Press80(at);
                    yield return new WaitForSeconds(0.35f);
                    if (zoom > 1f && q == 0) yield return Snap(pilot, "04_travado_zoom" + zoom.ToString("0"));
                    float error = Flat80(truck.target.Value, point);
                    worst = Mathf.Max(worst, error);
                    Check(pilot, "clique " + quarterNames80[q] + " zoom " + Zoom80().ToString("0.0") + (shaky ? " com a mão tremendo" : ""), sent && truck.aimed.Value && error < 3f, "erro " + error.ToString("0.00") + " m, a " + truck.FlatDistance(point).ToString("0") + " m do caminhão");
                    yield return new WaitForSeconds(0.9f);
                    closed = !Game.ui.map.isOpen;
                }
            }
            Check(pilot, "mapa fecha depois de travar", closed, "pior erro " + worst.ToString("0.00") + " m");
            yield return Snap(pilot, "05_travado");
            for (int q = 0; q < 4; q++) yield return Launch80(pilot, player, truck, q);
            GameInput.SimulatePress(GameButton.Rotate);
            yield return new WaitForSeconds(0.9f);
            Check(pilot, "volta ao volante", player.seat.index == 0, "lugar " + player.seat.index);
            End(pilot);
        }

        static IEnumerator Wide80()
        {
            for (int i = 0; i < 12 && Zoom80() > 1.01f; i++)
            {
                Fire80(ScreenOf80(MapMiddle80()), ExecuteEvents.scrollHandler, Vector2.down, Vector2.zero, false);
                yield return new WaitForSeconds(0.5f);
            }
        }

        static Vector3 MapMiddle80() => Game.terrain.Map01ToWorld(MapPicture80().uvRect.center);

        static IEnumerator Launch80(AutoPilot pilot, PlayerAgent player, VehicleLauncher truck, int q)
        {
            truck.armament.ServerFill();
            if (!Quarter80(truck, quarters80[q], 100f, out Vector3 point)) yield break;
            float limit = Time.time + 10f;
            while ((truck.raised.Value || truck.lift01 > 0f) && !truck.aimed.Value && Time.time < limit) yield return null;
            Game.ui.map.BeginTargeting(truck);
            yield return new WaitForSeconds(0.6f);
            yield return Wide80();
            Press80(ScreenOf80(point));
            yield return new WaitForSeconds(1.6f);
            if (q == 1) yield return Snap(pilot, "06_erguendo");
            limit = Time.time + 14f;
            while (truck.WeaponBlock(0) != null && Time.time < limit) yield return null;
            yield return new WaitForSeconds(0.3f);
            if (q == 0)
            {
                player.motor.Face(Mathf.Atan2(point.x - truck.transform.position.x, point.z - truck.transform.position.z) * Mathf.Rad2Deg, 4f);
                yield return new WaitForSeconds(0.4f);
                yield return Snap(pilot, "07_pronto");
            }
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return new WaitForSeconds(1.2f);
            VehicleMissile missile = VehicleMissile.flying.Count > 0 ? VehicleMissile.flying[0] : null;
            if (missile == null)
            {
                Check(pilot, "lança para " + quarterNames80[q], false, "sem míssil: " + truck.WeaponBlock(0));
                yield break;
            }
            if (q == 0) yield return Snap(pilot, "08_contagem");
            string told = HudLauncher.current != null ? HudLauncher.current.lineText : string.Empty;
            float told01 = missile.secondsLeft;
            Vector3 last = missile.transform.position;
            while (missile != null && missile.IsSpawned)
            {
                last = missile.transform.position;
                Time.timeScale = missile.secondsLeft < 0.3f ? 0.15f : missile.secondsLeft < 1.5f ? 1f : 2.5f;
                yield return null;
            }
            Time.timeScale = 1f;
            float error = Flat80(last, point);
            Check(pilot, "míssil cai no clique, " + quarterNames80[q], error < 3f, "erro " + error.ToString("0.0") + " m a " + truck.FlatDistance(point).ToString("0") + " m, altura final " + (last.y - point.y).ToString("0.0") + ", contagem \"" + told + "\" com " + told01.ToString("0.0") + " s");
            yield return new WaitForSeconds(2f);
        }

        static IEnumerator LauncherHost80(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            AutoPilot5ST.FreezeEnemies();
            float limit = Time.time + 90f;
            PlayerAgent guest = null;
            while (Time.time < limit && (guest == null || !guest.isIdentified))
            {
                foreach (PlayerAgent one in Game.players) if (one != null && one != player && one.IsSpawned) guest = one;
                yield return null;
            }
            yield return new WaitForSeconds(14f);
            if (guest == null)
            {
                Check(pilot, "convidado entrou", false, "ninguém");
                End(pilot);
                yield break;
            }
            guest.vitals.godMode = true;
            Vector3 spot = Meadow(20f, 380f, 14f);
            player.motor.Teleport(spot + Vector3.up * 0.4f + Vector3.left * 14f, 0f);
            yield return new WaitForSeconds(2f);
            var truck = Make("caminhao_misseis", spot + Vector3.up * 0.4f, 0f, true) as VehicleLauncher;
            guest.ServerTeleport(truck.transform.TransformPoint(new Vector3(-2.8f, 0.3f, 1f)), 90f);
            yield return new WaitForSeconds(2f);
            guest.seat.ServerEnter(truck, 0);
            limit = Time.time + 25f;
            while (guest.seat.index != 1 && Time.time < limit) yield return null;
            Check(pilot, "convidado assume os mísseis com o botão direito", guest.seat.isSeated && guest.seat.index == 1, "lugar " + guest.seat.index);
            limit = Time.time + 60f;
            while (VehicleMissile.flying.Count == 0 && Time.time < limit) yield return null;
            VehicleMissile missile = VehicleMissile.flying.Count > 0 ? VehicleMissile.flying[0] : null;
            Check(pilot, "convidado lançou", missile != null, "alvo " + truck.target.Value);
            Vector3 last = Vector3.zero;
            while (missile != null && missile.IsSpawned)
            {
                last = missile.transform.position;
                yield return null;
            }
            Check(pilot, "caiu no alvo do convidado", Flat80(last, truck.target.Value) < 12f, "último ponto a " + Flat80(last, truck.target.Value).ToString("0.0") + " m");
            yield return new WaitForSeconds(4f);
            End(pilot);
        }

        static IEnumerator LauncherGuest80(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            float limit = Time.time + 150f;
            while (!(player.seat.isSeated && player.seat.vehicle is VehicleLauncher) && Time.time < limit) yield return null;
            var truck = player.seat.vehicle as VehicleLauncher;
            if (truck == null) yield break;
            yield return new WaitForSeconds(1.5f);
            aiming = true;
            yield return new WaitForSeconds(0.15f);
            aiming = false;
            yield return new WaitForSeconds(2f);
            Check(pilot, "na tela do convidado o mapa abriu mirando", player.seat.index == 1 && Game.ui.map.isOpen && Game.ui.map.isTargeting, "lugar " + player.seat.index);
            Random.InitState(81);
            Quarter80(truck, quarters80[2], 100f, out Vector3 point);
            Vector2 at = ScreenOf80(point);
            Fire80(at, ExecuteEvents.pointerMoveHandler, Vector2.zero, Vector2.zero, false);
            yield return new WaitForSeconds(0.3f);
            yield return Snap(pilot, "cliente_mapa");
            Press80(at);
            yield return new WaitForSeconds(1.8f);
            Check(pilot, "alvo do convidado no lugar do clique", truck.aimed.Value && Flat80(truck.target.Value, point) < 3f, "erro " + Flat80(truck.target.Value, point).ToString("0.00") + " m");
            limit = Time.time + 14f;
            while (truck.WeaponBlock(0) != null && Time.time < limit) yield return null;
            yield return new WaitForSeconds(0.5f);
            yield return Snap(pilot, "cliente_pronto");
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return new WaitForSeconds(2f);
            string line = HudLauncher.current != null ? HudLauncher.current.lineText : "sem painel";
            Check(pilot, "contagem na tela do convidado", line.Contains("Impacto"), line);
            yield return Snap(pilot, "cliente_contagem");
        }
    }
}
