using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot89NAVE
    {
        static IEnumerator Pair() => Game.isServer ? Captain() : Sailor();

        static IEnumerator Captain()
        {
            OpenWater(60f, 2.6f, out Vector3 sea, out float yaw);
            me.vitals.godMode = true;
            var boat = (VehicleBoat)VehicleSystem.instance.ServerSpawnBoat(BoatBook.trawler, sea, yaw);
            yield return Wait(0.5f);
            yield return Board(boat, 0);
            for (float t = 0f; t < 60f && Game.players.Count < 2; t += Time.deltaTime) yield return null;
            yield return Wait(3f);
            PlayerAgent guest = null;
            foreach (PlayerAgent player in Game.players) if (player != me) guest = player;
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
            stick = new Vector2(0.25f, 1f);
            float worst = 0f;
            float gone = 0f;
            for (float t = 0f; t < 14f; t += Time.deltaTime)
            {
                if (!boat.Aboard(guest, out local)) gone += Time.deltaTime;
                Vector3 seen = boat.transform.InverseTransformPoint(guest.model != null ? guest.model.transform.position : guest.transform.position);
                worst = Mathf.Max(worst, Mathf.Abs(seen.y - local.y));
                yield return null;
            }
            stick = Vector2.zero;
            Check(gone < 0.3f && worst < 0.6f, $"convidado andou 14 s no convés a {boat.speed:0.0} m/s: fora {gone:0.0} s, corpo visto a {worst:0.00} m do piso");
            var fast = (VehicleBoat)VehicleSystem.instance.ServerSpawnBoat(BoatBook.speed, boat.transform.position + boat.transform.right * 9f, yaw);
            yield return Wait(0.5f);
            guest.seat.ServerEnter(fast, 0);
            yield return Wait(1f);
            Check(fast.OwnerClientId == guest.OwnerClientId, "convidado é dono da lancha");
            float shake = 0f;
            Vector3 speedBefore = Vector3.zero;
            Vector3 placeBefore = fast.transform.position;
            float top = 0f;
            for (float t = 0f; t < 9f; t += Time.deltaTime)
            {
                yield return null;
                if (Time.deltaTime <= 0f) continue;
                Vector3 pace = (fast.transform.position - placeBefore) / Time.deltaTime;
                placeBefore = fast.transform.position;
                if (t > 1.5f) shake = Mathf.Max(shake, (pace - speedBefore).magnitude);
                speedBefore = pace;
                top = Mathf.Max(top, fast.speed);
            }
            Check(top > 10f && shake < 6f, $"lancha do convidado vista daqui: {top:0.0} m/s, maior salto de velocidade {shake:0.0} m/s");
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
            Vector3 before = boat.transform.InverseTransformPoint(me.transform.position);
            bool swam = false;
            for (float t = 0f; t < 13f && !me.seat.isSeated; t += Time.deltaTime)
            {
                stick = t < 5f ? Vector2.zero : new Vector2(Mathf.Sin(t * 1.6f), Mathf.Cos(t * 1.6f)) * 0.7f;
                Vector3 local = boat.transform.InverseTransformPoint(me.transform.position);
                if (t < 5f) shake = Mathf.Max(shake, (local - before).magnitude);
                before = local;
                if (!boat.localAboard) away += Time.deltaTime;
                swam |= me.motor.isSwimming;
                yield return null;
            }
            stick = Vector2.zero;
            Check(away < 0.3f && !swam, $"andou no convés em movimento: fora {away:0.0} s, nadou {swam}");
            Check(shake < 0.06f, $"parado de pé, maior tremida por quadro {shake:0.000} m");
            for (float t = 0f; t < 15f && !(me.seat.isDriver && me.seat.vehicle != boat); t += Time.deltaTime) yield return null;
            var mine = me.seat.vehicle as VehicleBoat;
            Check(mine != null && me.seat.isDriver, "no leme da lancha");
            stick = new Vector2(0.15f, 1f);
            yield return Wait(8f);
            Check(mine != null && mine.speed > 10f, $"pilota a lancha a {(mine != null ? mine.speed : 0f):0.0} m/s");
            stick = Vector2.zero;
            yield return Wait(1f);
            yield return End();
        }

        static IEnumerator Photos()
        {
            OpenWater(60f, 2.6f, out Vector3 sea, out float yaw);
            me.vitals.godMode = true;
            var all = new System.Collections.Generic.List<VehicleBoat>();
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            for (int i = 0; i < BoatBook.all.Length; i++) all.Add((VehicleBoat)VehicleSystem.instance.ServerSpawnBoat(BoatBook.all[i].kind, sea + turn * new Vector3(0f, 0f, i * 18f), yaw));
            yield return Wait(1f);
            for (int i = 0; i < all.Count; i++)
            {
                if (all[i] == null) continue;
                yield return Board(all[i], 0);
                all[i].ServerHold(BoatHold.loose, default);
                yield return Wait(1.5f);
                pilot.Shot("nave_" + all[i].kind + "_parado");
                stick = new Vector2(0.15f, 1f);
                yield return Wait(all[i].spec.kind == BoatBook.trawler || all[i].isSail ? 8f : 4.5f);
                pilot.Shot("nave_" + all[i].kind + "_andando");
                yield return Wait(0.4f);
                stick = Vector2.zero;
            }
            yield return End();
        }
    }
}
