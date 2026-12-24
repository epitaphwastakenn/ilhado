using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot7AR
    {
        struct Watch71
        {
            public bool engine;
            public float rotor;
            public float highest;
            public float away;
            public bool lost;
        }

        static void Register71()
        {
            Mode("vooVazio", Empty71, null);
            Mode("vooPresa", Prey71, null);
            Mode("vooDestroco", Wrecks71, null);
            Mode("vooJatos", Jets71, null);
            Mode("vooJatosNet", JetHost71, JetGuest71);
            Mode("vooPresaNet", PreyHost71, PreyGuest71);
            Mode("vooRevisao", Review71, null);
            Mode("vooAlbum", Album71, null);
            Mode("vooRevisaoNet", ReviewHost71, ReviewGuest71);
        }

        static float Above(Vehicle vehicle) => vehicle != null ? vehicle.transform.position.y - Game.terrain.GetHeight(vehicle.transform.position.x, vehicle.transform.position.z) : -1f;

        static IEnumerator Observe71(Vehicle vehicle, float seconds, System.Action<Watch71> done)
        {
            var seen = new Watch71();
            Vector3 from = vehicle.transform.position;
            float began = Time.time;
            while (Time.time - began < seconds && vehicle != null && vehicle.IsSpawned)
            {
                seen.engine |= vehicle.engineOn;
                if (vehicle is VehicleHeli heli) seen.rotor = Mathf.Max(seen.rotor, heli.rotor);
                seen.highest = Mathf.Max(seen.highest, vehicle.transform.position.y - from.y);
                Vector3 gap = vehicle.transform.position - from;
                gap.y = 0f;
                seen.away = Mathf.Max(seen.away, gap.magnitude);
                yield return null;
            }
            seen.lost = vehicle == null || !vehicle.isRunnable;
            done(seen);
        }

        static string Say71(Watch71 seen, Vehicle vehicle) => $"motor {seen.engine}, rotor {seen.rotor:0.00}, subiu {seen.highest:0.0} m, andou {seen.away:0.0} m, destruído {seen.lost}, vida {(vehicle != null ? vehicle.health01 : 0f):0.00}, altura final {Above(vehicle):0.0}";

        static void Remove71(Vehicle vehicle)
        {
            if (vehicle != null && vehicle.IsSpawned) vehicle.NetworkObject.Despawn(true);
        }

        static IEnumerator Empty71(AutoPilot pilot, PlayerAgent player)
        {
            Noon();
            AutoPilot5ST.FreezeEnemies();
            player.vitals.godMode = true;
            Strip(out Vector3 start, out float yaw);
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            Watch71 seen = default;
            foreach (string kind in new[] { "helicoptero", "heli_militar", "heli_carga" })
            {
                Vehicle heli = Make(kind, start + way * 50f + Vector3.up * 0.1f, yaw);
                yield return new WaitForSeconds(2f);
                heli.AddPush((Vector3.up + way * 0.4f) * heli.body.mass * 6f, heli.center);
                yield return Observe71(heli, 9f, value => seen = value);
                Check(pilot, kind + " vazio empurrado para o ar não liga", !seen.engine && seen.rotor < 0.1f && seen.away < 12f, Say71(seen, heli));
                Remove71(heli);
                heli = Make(kind, start + way * 50f + Vector3.up * 0.1f, yaw);
                yield return new WaitForSeconds(1.5f);
                heli.ApplyDamage(new DamageInfo(99999f, heli.center, Vector3.up, DamageSource.Explosion));
                yield return Observe71(heli, 6f, value => seen = value);
                Check(pilot, kind + " vazio destruído não liga", !seen.engine && seen.rotor < 0.1f && seen.away < 12f && seen.lost, Say71(seen, heli));
                Remove71(heli);
                yield return new WaitForSeconds(0.5f);
            }
            Vehicle low = Make("helicoptero", start + way * 50f + Vector3.up * 2.2f, yaw);
            low.Wake();
            yield return Observe71(low, 6f, value => seen = value);
            Check(pilot, "largado a 2 m assenta inteiro", !seen.lost && !seen.engine && Above(low) < 0.5f && ((VehicleHeli)low).isLanded, Say71(seen, low));
            Remove71(low);
            var flown = Make("helicoptero", start + way * 50f + Vector3.up * 0.1f, yaw) as VehicleHeli;
            yield return new WaitForSeconds(1f);
            yield return Board(pilot, player, flown);
            yield return Until(() => flown.spool > 0.99f, 8f);
            rise = true;
            yield return Until(() => flown.altitude > 30f, 14f);
            rise = false;
            yield return new WaitForSeconds(1f);
            Check(pilot, "com piloto continua voando", flown.engineOn && flown.altitude > 25f, $"altura {flown.altitude:0}, rotor {flown.rotor:0.00}");
            player.vitals.godMode = false;
            player.vitals.ServerKill(new DamageInfo(9999f, player.transform.position, Vector3.down, DamageSource.Bullet));
            yield return Until(() => !flown.isDriven, 3f);
            yield return new WaitForSeconds(0.3f);
            yield return Observe71(flown, 9f, value => seen = value);
            Check(pilot, "piloto morto: cai sem motor", !seen.engine && seen.lost && seen.highest < 3f, Say71(seen, flown));
            End(pilot);
        }

        static IEnumerator Wrecks71(AutoPilot pilot, PlayerAgent player)
        {
            Noon();
            AutoPilot5ST.FreezeEnemies();
            player.vitals.godMode = true;
            Strip(out Vector3 start, out float yaw);
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            foreach (string kind in new[] { "helicoptero", "heli_militar", "heli_carga" })
            {
                for (int round = 0; round < 3; round++)
                {
                    var wrecks = new System.Collections.Generic.List<Vehicle>();
                    for (int i = 0; i < 6; i++) wrecks.Add(Make(kind, start + way * (8f + i * 21f) + Vector3.up * 0.1f, yaw));
                    yield return new WaitForSeconds(1.5f);
                    foreach (Vehicle wreck in wrecks) wreck.ApplyDamage(new DamageInfo(99999f, wreck.center, Vector3.up, DamageSource.Explosion));
                    float peak = 0f;
                    float away = 0f;
                    float began = Time.time;
                    var from = wrecks.ConvertAll(wreck => wreck.center);
                    while (Time.time - began < 9f)
                    {
                        for (int i = 0; i < wrecks.Count; i++)
                        {
                            Vector3 gap = wrecks[i].center - from[i];
                            peak = Mathf.Max(peak, gap.y);
                            gap.y = 0f;
                            away = Mathf.Max(away, gap.magnitude);
                        }
                        yield return null;
                    }
                    Check(pilot, kind + " 6 destroços", peak < 3.5f && away < 9f, $"subiu no máximo {peak:0.0} m, andou {away:0.0} m");
                    foreach (Vehicle wreck in wrecks) Remove71(wreck);
                    yield return new WaitForSeconds(0.3f);
                }
            }
            End(pilot);
        }

        static IEnumerator Carry71(AutoPilot pilot, PlayerAgent player, VehicleHeliCarga crane, Vehicle prey, string name, bool high)
        {
            yield return Until(() => crane.spool > 0.99f, 10f);
            yield return Hover(player, crane, prey, prey.roofPoint.y - prey.transform.position.y + 3f, 26f);
            yield return Until(() => crane.target == prey, 4f);
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return Until(() => crane.cargo == prey, 4f);
            Check(pilot, name + " fisgado", crane.cargo == prey, $"altura {crane.altitude:0.0}");
            if (crane.cargo != prey) yield break;
            Watch71 seen = default;
            rise = true;
            yield return Observe71(prey, 6f, value => seen = value);
            rise = false;
            move = new Vector2(0f, 1f);
            float swing = 0f;
            float began = Time.time;
            while (Time.time - began < 4f && prey != null)
            {
                swing = Mathf.Max(swing, Vector3.Angle(Vector3.up, crane.winchPoint - prey.roofPoint));
                yield return null;
            }
            Drone(pilot, name + "_voo", crane, new Vector3(17f, -2f, 12f), 56f);
            yield return Snap(pilot, name + "_tela");
            move = Vector2.zero;
            Watch71 later = default;
            yield return Observe71(prey, 4f, value => later = value);
            Check(pilot, name + " carregado fica inerte", !seen.engine && !later.engine && later.rotor < 0.1f && prey.health01 > 0.97f && crane.isRunnable && crane.health01 > 0.99f && Above(prey) > 5f, Say71(later, prey) + $", balanço {swing:0}, guindaste vida {crane.health01:0.00} altura {crane.altitude:0.0}");
            if (!high)
            {
                sink = true;
                yield return Until(() => Above(prey) < 0.7f || prey.speed < 0.1f && crane.altitude < 9f, 30f);
                yield return new WaitForSeconds(0.6f);
                sink = false;
            }
            float health = prey.health01;
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return Until(() => crane.cargo == null, 3f);
            yield return Observe71(prey, 7f, value => seen = value);
            bool fine = high ? seen.lost : !seen.lost && prey.health01 > health - 0.12f;
            Check(pilot, name + (high ? " solto do alto cai" : " solto no chão fica quieto"), fine && !seen.engine && seen.highest < 1f && crane.isRunnable && crane.health01 > 0.99f, Say71(seen, prey) + $", guindaste vida {crane.health01:0.00} altura {crane.altitude:0.0}");
        }

        static IEnumerator Prey71(AutoPilot pilot, PlayerAgent player)
        {
            Noon();
            AutoPilot5ST.FreezeEnemies();
            player.vitals.godMode = true;
            Strip(out Vector3 start, out float yaw);
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            (string kind, bool high)[] runs = { ("helicoptero", false), ("heli_militar", false), ("heli_carga", false), ("helicoptero", true) };
            for (int i = 0; i < runs.Length; i++)
            {
                var crane = Make("heli_carga", start + way * 20f + Vector3.up * 0.1f, yaw) as VehicleHeliCarga;
                Vehicle prey = Make(runs[i].kind, start + way * 62f + Vector3.up * 0.1f, yaw + 40f);
                yield return new WaitForSeconds(1f);
                yield return Board(pilot, player, crane);
                yield return Carry71(pilot, player, crane, prey, runs[i].kind + (runs[i].high ? "_alto" : ""), runs[i].high);
                Still();
                if (player.seat.isSeated) player.seat.ServerLeave(player.seat.vehicle.CurrentPose());
                yield return new WaitForSeconds(0.4f);
                Remove71(crane);
                Remove71(prey);
                yield return new WaitForSeconds(0.6f);
            }
            End(pilot);
        }

        static IEnumerator PreyHost71(AutoPilot pilot, PlayerAgent player)
        {
            Noon();
            AutoPilot5ST.FreezeEnemies();
            PlayerAgent guest = null;
            yield return Until(() => (guest = Other(player)) != null && guest.isIdentified, 90f);
            yield return new WaitForSeconds(28f);
            Check(pilot, "convidado", guest != null, "entrou");
            if (guest == null)
            {
                End(pilot);
                yield break;
            }
            guest.vitals.godMode = true;
            player.vitals.godMode = true;
            Strip(out Vector3 start, out float yaw);
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            for (int i = 0; i < 2; i++)
            {
                bool manned = i == 1;
                string name = manned ? "helicóptero com anfitrião dentro" : "helicóptero vazio";
                var crane = Make("heli_carga", start + way * 20f + Vector3.up * 0.1f, yaw) as VehicleHeliCarga;
                var prey = Make("helicoptero", start + way * 62f + Vector3.up * 0.1f, yaw + 40f) as VehicleHeli;
                yield return new WaitForSeconds(1f);
                if (manned) yield return Board(pilot, player, prey);
                else player.ServerTeleport(start + way * 40f - Quaternion.Euler(0f, yaw, 0f) * Vector3.right * 22f, yaw + 90f);
                guest.ServerTeleport(crane.transform.position + crane.transform.right * -3.4f, 0f);
                yield return new WaitForSeconds(1.5f);
                guest.seat.ServerEnter(crane, 0);
                yield return Until(() => prey.isTowed, 70f);
                Check(pilot, name + " fisgado pelo convidado", prey.isTowed && prey.OwnerClientId == guest.OwnerClientId, $"dono {prey.OwnerClientId}");
                yield return new WaitForSeconds(2f);
                float began = Time.time;
                bool engine = false;
                float rotor = 0f;
                float peak = 0f;
                yield return new WaitForSeconds(manned ? 5f : 0f);
                while (prey.isTowed && Time.time - began < 40f)
                {
                    engine |= prey.engineOn;
                    rotor = Mathf.Max(rotor, prey.rotor);
                    peak = Mathf.Max(peak, Above(prey));
                    yield return null;
                }
                Check(pilot, name + " inerte no gancho", !engine && rotor < 0.15f && peak > 8f && crane.health01 > 0.99f, $"motor {engine}, rotor {rotor:0.00}, chegou a {peak:0.0} m, guindaste vida {crane.health01:0.00}");
                Watch71 seen = default;
                float released = Above(prey);
                yield return Observe71(prey, 7f, value => seen = value);
                bool fine = manned ? !seen.lost : !seen.engine && seen.highest < 1f;
                Check(pilot, name + " depois de solto", fine && crane.isRunnable && crane.health01 > 0.99f, $"solto a {released:0.0} m, " + Say71(seen, prey) + $", guindaste vida {crane.health01:0.00}, dono {prey.OwnerClientId}");
                Still();
                if (player.seat.isSeated) player.seat.ServerLeave(player.seat.vehicle.CurrentPose());
                if (!manned)
                {
                    guest.seat.ServerLeave(crane.CurrentPose());
                    yield return new WaitForSeconds(0.4f);
                    yield return Observe71(crane, 8f, value => seen = value);
                    Check(pilot, "guindaste sem o convidado cai sem motor", !seen.engine && seen.highest < 3f, Say71(seen, crane));
                }
                else
                {
                    guest.vitals.godMode = false;
                    guest.vitals.ServerKill(new DamageInfo(9999f, guest.transform.position, Vector3.down, DamageSource.Bullet));
                    yield return Until(() => !crane.isDriven, 3f);
                    yield return new WaitForSeconds(0.4f);
                    yield return Observe71(crane, 8f, value => seen = value);
                    Check(pilot, "convidado morto pilotando: cai sem motor", !seen.engine && seen.highest < 3f, Say71(seen, crane));
                }
                Remove71(crane);
                Remove71(prey);
                yield return new WaitForSeconds(1f);
            }
            End(pilot);
        }

        static IEnumerator PreyGuest71(AutoPilot pilot, PlayerAgent player)
        {
            for (int i = 0; i < 2; i++)
            {
                yield return Until(() => player.seat.isSeated && player.seat.vehicle is VehicleHeliCarga && player.seat.vehicle.simulates, 140f);
                var crane = player.seat.vehicle as VehicleHeliCarga;
                if (crane == null) yield break;
                yield return Until(() => crane.spool > 0.99f, 12f);
                Vehicle prey = null;
                foreach (Vehicle other in Vehicle.all) if (other != crane && other.kind == "helicoptero" && (other.transform.position - crane.transform.position).magnitude < 80f) prey = other;
                if (prey == null) yield break;
                yield return Hover(player, crane, prey, prey.roofPoint.y - prey.transform.position.y + 3f, 28f);
                yield return Until(() => crane.target == prey, 4f);
                GameInput.simulatedFireFrame = Time.frameCount;
                yield return Until(() => crane.cargo == prey, 4f);
                rise = true;
                Watch71 seen = default;
                yield return Observe71(prey, 8f, value => seen = value);
                rise = false;
                move = new Vector2(0f, 1f);
                yield return new WaitForSeconds(3f);
                move = Vector2.zero;
                yield return Observe71(prey, 4f, value => seen = value);
                Check(pilot, "na tela do convidado, carga " + i + " inerte", !seen.engine && seen.rotor < 0.1f && crane.isRunnable, Say71(seen, prey));
                GameInput.simulatedFireFrame = Time.frameCount;
                yield return Until(() => crane.cargo == null, 3f);
                yield return Until(() => !player.seat.isSeated, 25f);
                Still();
            }
        }
    }
}
