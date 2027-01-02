using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot89NAVE
    {
        static IEnumerator Pair() => Game.isServer ? Captain() : Sailor();

        static IEnumerator Captain()
        {
            for (float t = 0f; t < 20f && !me.isIdentified; t += Time.deltaTime) yield return null;
            yield return Wait(2f);
            OpenWater(60f, 2.6f, out Vector3 sea, out float yaw);
            me.vitals.godMode = true;
            var boat = (VehicleBoat)VehicleSystem.instance.ServerSpawnBoat(BoatBook.trawler, sea, yaw);
            yield return Wait(0.5f);
            yield return Board(boat, 0);
            for (float t = 0f; t < 60f && Game.players.Count < 2; t += Time.deltaTime) yield return null;
            yield return Wait(3f);
            PlayerAgent guest = null;
            foreach (PlayerAgent player in Game.players) if (player != me) guest = player;
            for (float t = 0f; t < 25f && guest != null && !guest.isIdentified; t += Time.deltaTime) yield return null;
            yield return Wait(2f);
            Check(guest != null, "convidado entrou");
            if (guest == null)
            {
                yield return End();
                yield break;
            }
            guest.vitals.godMode = true;
            guest.ServerTeleport(boat.transform.position + Vector3.up * 20f, 0f);
            yield return Wait(1.5f);
            guest.seat.ServerEnter(boat, 1);
            yield return Wait(2f);
            guest.seat.ServerLeave(boat.CurrentPose());
            yield return Wait(1.5f);
            Check(boat.Aboard(guest, out Vector3 local), $"o dono sabe que o convidado está no convés {local:0.00}");
            stick = new Vector2(0.06f, 1f);
            float gone = 0f;
            NaveProbe probe = NaveProbe.Begin(boat, guest);
            for (float t = 0f; t < 14f; t += Time.deltaTime)
            {
                if (!boat.Aboard(guest, out local)) gone += Time.deltaTime;
                if ((int)t != (int)(t - Time.deltaTime)) pilot.Note($"  {t:0} s: {boat.speed:0.0} m/s em {boat.transform.position:0}, encalhado {boat.isAground}, fundo {SeaMap.DepthAt(boat.transform.position):0.0}, amarra {boat.hold.Value.mode}");
                yield return null;
            }
            stick = Vector2.zero;
            Check(gone < 0.3f && probe.lift < 0.15f && probe.slip < 0.4f, $"convidado andou 14 s no convés a {boat.speed:0.0} m/s: fora {gone:0.0} s, maior salto do corpo num quadro {probe.slip:0.00} m, na vertical {probe.lift:0.00} m, {probe.slips} de {probe.samples} quadros acima de 0,2 m");
            Object.Destroy(probe.gameObject);
            var fast = (VehicleBoat)VehicleSystem.instance.ServerSpawnBoat(BoatBook.speed, sea, yaw);
            yield return Wait(0.5f);
            guest.seat.ServerEnter(fast, 0);
            yield return Wait(1f);
            Check(fast.OwnerClientId == guest.OwnerClientId, "convidado é dono da lancha");
            me.seat.ServerLeaveTo(sea + Vector3.up * 20f, 0f);
            boat.NetworkObject.Despawn(true);
            yield return Wait(1.5f);
            probe = NaveProbe.Begin(fast, null);
            float top = 0f;
            for (float t = 0f; t < 7f; t += Time.deltaTime)
            {
                top = Mathf.Max(top, fast.speed);
                yield return null;
            }
            Check(top > 10f && probe.jump < 4f, $"lancha do convidado vista daqui: {top:0.0} m/s, maior salto de velocidade num quadro {probe.jump:0.0} m/s (quadro de {probe.jumpFrame * 1000f:0} ms), {probe.rough} de {probe.samples} quadros acima de 1,5");
            yield return Wait(4f);
            yield return End();
        }

        static IEnumerator Sailor()
        {
            VehicleBoat boat = null;
            for (float t = 0f; t < 60f && !(me.seat.vehicle is VehicleBoat); t += Time.deltaTime) yield return null;
            boat = me.seat.vehicle as VehicleBoat;
            Check(boat != null, "sentado na traineira");
            if (boat == null)
            {
                yield return End();
                yield break;
            }
            for (float t = 0f; t < 10f && me.seat.isSeated; t += Time.deltaTime) yield return null;
            yield return Wait(0.6f);
            Check(boat.localAboard && !me.motor.isSwimming, $"de pé no convés {boat.transform.InverseTransformPoint(me.transform.position):0.00}");
            float away = 0f;
            float shake = 0f;
            float shakeAt = 0f;
            NaveProbe probe = NaveProbe.Begin(boat, me);
            Vector3 before = boat.transform.InverseTransformPoint(me.transform.position);
            bool swam = false;
            Vector3 lost = before;
            for (float t = 0f; t < 13f && !me.seat.isSeated; t += Time.deltaTime)
            {
                stick = t < 5f ? Vector2.zero : new Vector2(Mathf.Sin(t * 1.6f), Mathf.Cos(t * 1.6f)) * 0.7f;
                Vector3 local = boat.transform.InverseTransformPoint(me.transform.position);
                if (t >= 5f && shakeAt == 0f)
                {
                    shakeAt = t;
                    shake = probe.slip;
                }
                before = local;
                if (!swam && boat.localAboard) lost = local;
                if (!boat.localAboard) away += Time.deltaTime;
                swam |= me.motor.isSwimming;
                yield return null;
            }
            stick = Vector2.zero;
            Check(away < 0.3f && !swam, $"andou no convés em movimento: fora {away:0.0} s, nadou {swam}, último ponto {lost:0.00}");
            Check(shake < 0.06f, $"parado de pé, maior tremida por quadro {shake:0.000} m");
            for (float t = 0f; t < 15f && !(me.seat.isDriver && me.seat.vehicle != boat); t += Time.deltaTime) yield return null;
            var mine = me.seat.vehicle as VehicleBoat;
            Check(mine != null && me.seat.isDriver, "no leme da lancha");
            stick = new Vector2(0.05f, 1f);
            yield return Wait(8f);
            Check(mine != null && mine.speed > 10f, $"pilota a lancha a {(mine != null ? mine.speed : 0f):0.0} m/s");
            stick = Vector2.zero;
            yield return Wait(1f);
            yield return End();
        }

        static void Drone(VehicleBoat boat, string name, Vector3 from, Vector3 to, float view)
        {
            Transform frame = boat.transform;
            Quaternion flat = Quaternion.Euler(0f, frame.eulerAngles.y, 0f);
            pilot.DroneShot("nave_" + boat.kind + "_" + name, frame.position + flat * from, frame.position + flat * to, view, 900f);
        }

        static IEnumerator Photos()
        {
            OpenWater(60f, 2.6f, out Vector3 sea, out float yaw);
            me.vitals.godMode = true;
            string only = AutoPilot.Arg(System.Environment.GetCommandLineArgs(), "-naveSo", string.Empty);
            for (int i = 0; i < BoatBook.all.Length; i++)
            {
                BoatSpec spec = BoatBook.all[i];
                if (!Wants(only, spec.kind)) continue;
                float heading = yaw;
                if (spec.kind == BoatBook.sail)
                {
                    Vector3 wind = SeaWind.Now();
                    heading = Mathf.Atan2(wind.x, wind.z) * Mathf.Rad2Deg + 80f;
                }
                var boat = (VehicleBoat)VehicleSystem.instance.ServerSpawnBoat(spec.kind, sea, heading);
                yield return Wait(1f);
                yield return Board(boat, 0);
                boat.ServerHold(BoatHold.loose, default);
                yield return Wait(1f);
                float size = spec.length;
                yield return new WaitForEndOfFrame();
                Drone(boat, "1perto", new Vector3(size * 0.75f, size * 0.42f, size * 0.55f), new Vector3(0f, spec.board, 0f), 50f);
                yield return Wait(0.4f);
                yield return new WaitForEndOfFrame();
                Drone(boat, "2cima", new Vector3(0.1f, size * 1.1f, -size * 0.45f), Vector3.zero, 45f);
                yield return Wait(0.4f);
                Vector3 pilotSeat = boat.transform.InverseTransformPoint(boat.seats[0].anchor.position);
                yield return new WaitForEndOfFrame();
                Drone(boat, "3piloto", pilotSeat + new Vector3(1.5f, 0.9f, 1.3f), pilotSeat + Vector3.up * 0.25f, 50f);
                yield return Wait(0.4f);
                stick = new Vector2(0.1f, 1f);
                yield return Wait(spec.kind == BoatBook.trawler || boat.isSail ? 9f : 4.5f);
                yield return new WaitForEndOfFrame();
                Drone(boat, "4andando", new Vector3(size * 1.1f, size * 0.5f, size * 0.9f), new Vector3(0f, spec.board * 0.5f, -size * 0.3f), 50f);
                yield return Wait(0.4f);
                pilot.Shot("nave_" + spec.kind + "_5jogador");
                yield return Wait(0.4f);
                yield return new WaitForEndOfFrame();
                Drone(boat, "6esteira", new Vector3(size * 0.5f, size * 1.3f, -size * 2.6f), new Vector3(0f, 0f, 0f), 55f);
                yield return Wait(0.5f);
                stick = Vector2.zero;
                if (spec.deck)
                {
                    me.seat.ServerLeave(boat.CurrentPose());
                    yield return Wait(1f);
                    boat.netDown.Value = boat.hasNet;
                    yield return Wait(0.6f);
                    pilot.Shot("nave_" + spec.kind + "_7conves");
                    yield return Wait(0.4f);
                    yield return new WaitForEndOfFrame();
                    Drone(boat, "8popa", new Vector3(size * 0.35f, size * 0.45f, -size * 0.95f), new Vector3(0f, spec.board, -size * 0.1f), 55f);
                    yield return Wait(0.5f);
                    me.motor.Teleport(sea + Vector3.up * 20f, 0f);
                }
                else me.seat.ServerLeaveTo(sea + Vector3.up * 20f, 0f);
                yield return Wait(0.3f);
                boat.NetworkObject.Despawn(true);
                yield return Wait(0.3f);
            }
            yield return End();
        }
    }
}
