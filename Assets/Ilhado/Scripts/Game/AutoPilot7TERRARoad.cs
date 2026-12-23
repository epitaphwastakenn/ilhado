using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot7TERRA
    {
        static readonly string[] kinds = { "apc", "tanque", "caminhao_misseis" };

        static Vector3 Meadow(float least = 130f, float most = 420f, float size = 9f)
        {
            Vector3 best = Vector3.zero;
            float score = float.MaxValue;
            for (int i = 0; i < 400; i++)
            {
                if (!Game.terrain.TrySpawnPoint(Vector3.zero, least, most, out Vector3 point)) continue;
                float rough = 0f;
                for (int k = 0; k < 8; k++)
                {
                    Vector3 around = point + Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * size;
                    rough += Mathf.Abs(Game.terrain.GetHeight(around.x, around.z) - point.y);
                }
                if (Physics.CheckSphere(point + Vector3.up * (size - 1.5f), size - 2f, Layers.worldMask, QueryTriggerInteraction.Ignore)) rough += 8f;
                if (rough >= score) continue;
                score = rough;
                best = point;
            }
            return best;
        }

        static bool TryRoute(bool crushes, out Vector3 spot, out float yaw, float length = 150f)
        {
            for (int i = 0; i < 30; i++)
            {
                spot = Meadow();
                for (int k = 0; k < 24; k++)
                {
                    yaw = 30f + k * 15f;
                    if (IsOpen(spot, Quaternion.Euler(0f, yaw, 0f) * Vector3.forward, length, crushes)) return true;
                }
            }
            spot = Meadow();
            yaw = 30f;
            return false;
        }

        static bool IsOpen(Vector3 spot, Vector3 way, float length, bool crushes)
        {
            float last = spot.y;
            for (float at = 4f; at <= length; at += 4f)
            {
                Vector3 step = spot + way * at;
                step.y = Game.terrain.GetHeight(step.x, step.z);
                if (step.y < Game.terrain.seaLevel + 0.6f || Mathf.Abs(step.y - last) > 1.7f) return false;
                last = step.y;
                foreach (Collider part in Physics.OverlapSphere(step + Vector3.up * 3f, 2.6f, Layers.worldMask | Layers.structureMask | Layers.vehicleMask, QueryTriggerInteraction.Ignore))
                {
                    ResourceNode node = part.GetComponentInParent<ResourceNode>();
                    if (node == null || !crushes && (node.kind == ResourceKind.Stone || node.kind == ResourceKind.Metal)) return false;
                }
            }
            return true;
        }

        static string Ahead(VehicleCar car)
        {
            Vector3 half = car.shape.extents;
            Vector3 nose = car.transform.TransformPoint(car.shape.center);
            foreach (RaycastHit hit in Physics.BoxCastAll(nose, new Vector3(half.x, half.y * 0.8f, 0.3f), car.transform.forward, car.transform.rotation, half.z + 1.2f, Layers.groundMask, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider is TerrainCollider || hit.collider.name.StartsWith("Terra")) continue;
                ResourceNode node = hit.collider.GetComponentInParent<ResourceNode>();
                return (node != null ? node.kind.ToString() : hit.collider.name) + " a " + hit.distance.ToString("F1") + " m";
            }
            return "nada na frente";
        }

        static IEnumerator Track(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Slab("Pista", new Vector3(0f, labHeight - 0.5f, 0f), new Vector3(420f, 1f, 420f), Quaternion.identity);
            Slab("Rampa", new Vector3(60f, labHeight + 5.6f, 60f), new Vector3(14f, 1f, 32f), Quaternion.Euler(-24f, 0f, 0f));
            foreach (string kind in kinds)
            {
                var car = Make(kind, new Vector3(-120f, labHeight + 0.1f, -170f), 0f, false) as VehicleCar;
                if (car == null) continue;
                yield return new WaitForSeconds(1.4f);
                yield return Board(pilot, player, car);
                float start = Time.time;
                float top = 0f;
                float tilt = 0f;
                float shake = 0f;
                float last = 0f;
                move = Vector2.up;
                while (Time.time - start < 9f)
                {
                    top = Mathf.Max(top, car.forwardSpeed);
                    tilt = Mathf.Max(tilt, Vector3.Angle(car.transform.up, Vector3.up));
                    if (Time.time - start > 5f) shake = Mathf.Max(shake, Mathf.Abs(car.velocity.y - last));
                    last = car.velocity.y;
                    yield return null;
                }
                Check(pilot, kind + " acelera", top > car.topSpeed * 0.88f && tilt < 6f, "maxima " + top.ToString("F1") + " de " + car.topSpeed + " m/s, inclina ate " + tilt.ToString("F1") + ", tremor vertical " + shake.ToString("F2"));
                start = Time.time;
                move = Vector2.down;
                while (car.forwardSpeed > 0.6f && Time.time - start < 6f) yield return null;
                move = Vector2.zero;
                Check(pilot, kind + " freia", Time.time - start < 3f, (Time.time - start).ToString("F2") + " s");
                car.ServerPlace(new Vector3(0f, labHeight + 0.1f, 0f), Quaternion.identity, Vector3.zero);
                yield return new WaitForSeconds(0.8f);
                Vector3 before = car.transform.position;
                float heading = car.transform.eulerAngles.y;
                float turned = 0f;
                start = Time.time;
                bool tracked = car.pivotRate > 0f;
                move = tracked ? Vector2.right : new Vector2(1f, 0.7f);
                while (Time.time - start < 4f)
                {
                    float now = car.transform.eulerAngles.y;
                    turned += Mathf.DeltaAngle(heading, now);
                    heading = now;
                    yield return null;
                }
                move = Vector2.zero;
                float drift = Vector3.Distance(before, car.transform.position);
                Check(pilot, kind + (tracked ? " gira parado" : " vira"), turned > (tracked ? 150f : 70f) && (!tracked || drift < 1.5f), turned.ToString("F0") + " graus em 4 s, andou " + drift.ToString("F1") + " m");
                car.ServerPlace(new Vector3(60f, labHeight + 0.1f, 34f), Quaternion.identity, Vector3.zero);
                yield return new WaitForSeconds(0.8f);
                float height = car.transform.position.y;
                move = Vector2.up;
                yield return new WaitForSeconds(3.6f);
                move = Vector2.zero;
                float rise = car.transform.position.y - height;
                yield return new WaitForSeconds(0.3f);
                Check(pilot, kind + " sobe ladeira de 24 graus", rise > 5f, "subiu " + rise.ToString("F1") + " m");
                player.seat.ServerLeave(car.CurrentPose());
                yield return new WaitForSeconds(0.4f);
                car.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.4f);
            }
            End(pilot);
        }

        static IEnumerator World(AutoPilot pilot, PlayerAgent player)
        {
            yield return new WaitForSeconds(3f);
            int spots = Game.pois.vehicleSpots.Count(spot => spot.kind == PoiVehicles.armorSpot);
            var text = new StringBuilder("bases " + Game.pois.pois.Count(poi => poi.kind == PoiKind.Military) + ", vagas de blindado " + spots + ":");
            int tipped = 0;
            foreach (Vehicle vehicle in Vehicle.all)
            {
                if (!kinds.Contains(vehicle.kind)) continue;
                PoiInfo near = Game.pois.pois.OrderBy(poi => (poi.position - vehicle.transform.position).sqrMagnitude).First();
                text.Append(' ').Append(vehicle.kind).Append(" em ").Append(near.name).Append(" (").Append(Vector3.Distance(near.position, vehicle.transform.position).ToString("F0")).Append(" m, cargas ").Append(vehicle.armament != null ? vehicle.armament.rounds.Value[0] : -1).Append(')');
                if (Vector3.Angle(vehicle.transform.up, Vector3.up) > 18f) tipped++;
            }
            pilot.Note(text.ToString());
            Check(pilot, "vagas de blindado", spots >= 1 && tipped == 0, spots + " vagas, " + tipped + " tombados");
            player.vitals.godMode = true;
            Noon();
            int shot = 0;
            foreach (Vehicle vehicle in Vehicle.all.Where(one => kinds.Contains(one.kind)).ToList())
            {
                player.motor.Teleport(vehicle.transform.TransformPoint(new Vector3(-6f, 1f, 5f)), 0f);
                yield return new WaitForSeconds(2.2f);
                Transform body = vehicle.transform;
                yield return Photograph(pilot, player, "mundo_" + shot++ + "_" + vehicle.kind, body.TransformPoint(new Vector3(-8f, 5f, 10f)), body.TransformPoint(new Vector3(0f, 1f, 0f)), 56f);
            }
            End(pilot);
        }

        static IEnumerator Field(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Noon();
            foreach (string kind in kinds)
            {
                bool open = TryRoute(kind == "tanque", out Vector3 spot, out float yaw);
                player.motor.Teleport(spot + Vector3.up * 0.4f + Vector3.left * 7f, 0f);
                yield return new WaitForSeconds(2.4f);
                var car = Make(kind, spot + Vector3.up * 0.5f, yaw, true) as VehicleCar;
                if (car == null) continue;
                yield return new WaitForSeconds(1.4f);
                yield return Around(pilot, player, car, "campo_" + kind);
                yield return Board(pilot, player, car);
                float stuck = 0f;
                string blocker = null;
                float start = Time.time;
                int before = Game.resources.depletedNodes.Count;
                float worst = 0f;
                move = Vector2.up;
                bool half = false;
                while (Time.time - start < 14f)
                {
                    if (car.speed < 0.7f) stuck += Time.deltaTime;
                    if (stuck > 1.6f && blocker == null) blocker = Ahead(car);
                    worst = Mathf.Max(worst, Vector3.Angle(car.transform.up, Vector3.up));
                    if (!half && Time.time - start > 6f)
                    {
                        half = true;
                        yield return Snap(pilot, "campo_" + kind + "_andando");
                    }
                    yield return null;
                }
                move = Vector2.zero;
                int fallen = Game.resources.depletedNodes.Count - before;
                Check(pilot, kind + " atravessa o mato", stuck < 5f && worst < 50f, (open ? "" : "sem caminho livre, ") + "andou " + Vector3.Distance(spot, car.transform.position).ToString("F0") + " m em 14 s, preso " + stuck.ToString("F1") + " s, inclinou ate " + worst.ToString("F0") + ", derrubadas " + fallen + ", lataria " + (car.health01 * 100f).ToString("F0") + "%" + (blocker != null ? ", parou em " + blocker : ""));
                player.seat.ServerLeave(car.CurrentPose());
                yield return new WaitForSeconds(0.5f);
                car.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.4f);
            }
            End(pilot);
        }
    }
}
