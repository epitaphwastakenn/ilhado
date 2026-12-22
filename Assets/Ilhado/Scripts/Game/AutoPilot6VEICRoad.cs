using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6VEIC
    {
        sealed class Ride
        {
            public float seconds;
            public float distance;
            public float top;
            public float tilt;
            public float air;
            public float stuck;
            public int flips;
            public int bangs;
            public float roughness;
            public int frames;
        }

        static List<Vector3> RoadPath(float wanted)
        {
            IReadOnlyList<RoadSegment> roads = Game.terrain.roadSegments;
            var best = new List<Vector3>();
            for (int first = 0; first < roads.Count; first++)
            {
                var path = new List<Vector3> { Flat3(roads[first].start), Flat3(roads[first].end) };
                float length = Vector3.Distance(path[0], path[1]);
                var used = new HashSet<int> { first };
                bool grew = true;
                while (grew && length < wanted)
                {
                    grew = false;
                    Vector3 end = path[path.Count - 1];
                    Vector3 course = (end - path[path.Count - 2]).normalized;
                    float score = 0.2f;
                    int next = -1;
                    Vector3 far = end;
                    for (int i = 0; i < roads.Count; i++)
                    {
                        if (used.Contains(i)) continue;
                        Vector3 a = Flat3(roads[i].start);
                        Vector3 b = Flat3(roads[i].end);
                        bool near = (a - end).sqrMagnitude < 9f;
                        if (!near && (b - end).sqrMagnitude >= 9f) continue;
                        Vector3 other = near ? b : a;
                        float along = Vector3.Dot((other - end).normalized, course);
                        if (along <= score) continue;
                        score = along;
                        next = i;
                        far = other;
                    }
                    if (next < 0) break;
                    used.Add(next);
                    length += Vector3.Distance(end, far);
                    path.Add(far);
                    grew = true;
                }
                if (PathLength(path) > PathLength(best)) best = path;
            }
            return best;
        }

        static Vector3 Flat3(Vector2 point) => new Vector3(point.x, 0f, point.y);

        static float PathLength(List<Vector3> path)
        {
            float length = 0f;
            for (int i = 1; i < path.Count; i++) length += Vector3.Distance(path[i - 1], path[i]);
            return length;
        }

        static IEnumerator Follow(AutoPilot pilot, VehicleCar car, List<Vector3> path, float limit, Ride ride, string shot, int shots)
        {
            float start = Time.time;
            int at = 1;
            Vector3 last = car.transform.position;
            float lastHealth = car.health.Value;
            float lastLift = 0f;
            float nextShot = 2f;
            int taken = 0;
            float slowed = 0f;
            float backing = 0f;
            while (Time.time - start < limit && at < path.Count)
            {
                Vector3 position = car.transform.position;
                Vector3 target = path[at];
                Vector3 to = target - position;
                to.y = 0f;
                if (to.magnitude < 7f)
                {
                    at++;
                    continue;
                }
                float turn = Vector3.SignedAngle(Vector3.ProjectOnPlane(car.transform.forward, Vector3.up), to, Vector3.up);
                float bend = 0f;
                if (at + 1 < path.Count) bend = Vector3.Angle(to, path[at + 1] - target);
                float want = Mathf.Lerp(car.topSpeed, 8f, Mathf.Clamp01(bend / 60f) * Mathf.Clamp01(1f - (to.magnitude - 10f) / 30f));
                want = Mathf.Min(want, Mathf.Lerp(car.topSpeed, 6f, Mathf.Clamp01(Mathf.Abs(turn) / 50f)));
                move = new Vector2(Mathf.Clamp(turn / 16f, -1f, 1f), car.forwardSpeed < want ? 1f : car.forwardSpeed > want + 3f ? -0.7f : 0f);
                if (car.speed < 1f && Time.time - start > 2f) slowed += Time.deltaTime;
                else slowed = 0f;
                if (slowed > 1.2f)
                {
                    backing = 1.4f;
                    slowed = 0f;
                    ride.stuck += 1.2f;
                }
                if (backing > 0f)
                {
                    backing -= Time.deltaTime;
                    move = new Vector2(-Mathf.Sign(turn), -1f);
                }
                float dt = Mathf.Max(0.0001f, Time.deltaTime);
                ride.distance += Vector3.Distance(position, last);
                last = position;
                ride.top = Mathf.Max(ride.top, car.speed);
                ride.tilt = Mathf.Max(ride.tilt, Vector3.Angle(car.transform.up, Vector3.up));
                if (car.groundedWheels == 0) ride.air += dt;
                if (car.isTipped) ride.flips++;
                if (car.health.Value < lastHealth - 0.5f) ride.bangs++;
                lastHealth = car.health.Value;
                ride.roughness += Mathf.Abs(car.velocity.y - lastLift);
                lastLift = car.velocity.y;
                ride.frames++;
                if (shot != null && taken < shots && Time.time - start > nextShot)
                {
                    yield return Snap(pilot, shot + "_" + taken);
                    taken++;
                    nextShot += 3.2f;
                }
                yield return null;
            }
            ride.seconds = Time.time - start;
            move = Vector2.zero;
        }

        static string Tell(Ride ride) => ride.distance.ToString("F0") + " m em " + ride.seconds.ToString("F0") + " s (media " + (ride.distance / Mathf.Max(1f, ride.seconds)).ToString("F1") + " m/s, maxima " + ride.top.ToString("F1") + "), inclinacao maxima " + ride.tilt.ToString("F0") + ", no ar " + ride.air.ToString("F1") + " s, preso " + ride.stuck.ToString("F1") + " s, batidas " + ride.bangs + ", capotou " + (ride.flips > 0);

        static IEnumerator Road(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Noon();
            List<Vector3> path = RoadPath(700f);
            pilot.Note("estrada de " + PathLength(path).ToString("F0") + " m em " + path.Count + " pontos, de " + Game.terrain.roadSegments.Count + " trechos");
            if (path.Count < 2)
            {
                Check(pilot, "estrada", false, "sem estrada");
                End(pilot);
                yield break;
            }
            string[] kinds = { "carro", "caminhao" };
            foreach (string kind in kinds)
            {
                Vector3 from = path[0];
                from.y = Game.terrain.GetHeight(from.x, from.z) + 0.5f;
                var car = (VehicleCar)VehicleSystem.instance.Spawn(kind, from, Quaternion.LookRotation(path[1] - path[0]), Swatch.ClothRed);
                car.ServerSetup(car.maxHealth, car.tankLiters);
                yield return new WaitForSeconds(1.5f);
                yield return Board(pilot, player, car);
                yield return new WaitForSeconds(0.5f);
                var ride = new Ride();
                yield return Follow(pilot, car, path, 38f, ride, kind + "_estrada", kind == "carro" ? 5 : 2);
                Check(pilot, kind + " na estrada", ride.distance / ride.seconds > car.topSpeed * 0.42f && ride.flips == 0 && ride.stuck < 5f, Tell(ride));
                while (car.speed > 1f) yield return null;
                yield return Leave(pilot, player, car);
                car.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.2f);
            }
            yield return Wild(pilot, player);
            End(pilot);
        }

        static bool Shore(out Vector3 dry, out Vector3 way)
        {
            float sea = Game.terrain.seaLevel;
            for (int turn = 0; turn < 72; turn++)
            {
                Vector3 course = Quaternion.Euler(0f, turn * 5f, 0f) * Vector3.forward;
                for (float far = 200f; far < 900f; far += 3f)
                {
                    Vector3 at = course * far;
                    float here = Game.terrain.GetHeight(at.x, at.z);
                    if (here > sea + 2.2f || here < sea + 1f) continue;
                    Vector3 near = at + course * 14f;
                    Vector3 deep = at + course * 40f;
                    if (Game.terrain.GetHeight(near.x, near.z) > sea - 0.1f || Game.terrain.GetHeight(deep.x, deep.z) > sea - 1.4f) continue;
                    if (Physics.CheckCapsule(at + Vector3.up * (here + 2.5f), near + Vector3.up * (here + 2.5f), 1.6f, Layers.worldMask, QueryTriggerInteraction.Ignore)) continue;
                    dry = new Vector3(at.x, here, at.z);
                    way = course;
                    return true;
                }
            }
            dry = way = Vector3.zero;
            return false;
        }

        static IEnumerator Water(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            yield return new WaitForSeconds(1f);
            if (!Shore(out Vector3 dry, out Vector3 way))
            {
                Check(pilot, "praia", false, "nenhuma descida para a agua");
                End(pilot);
                yield break;
            }
            var car = (VehicleCar)VehicleSystem.instance.Spawn("jipe", dry + Vector3.up * 0.6f, Quaternion.LookRotation(way, Vector3.up), Swatch.ClothOlive);
            car.ServerSetup(car.maxHealth, car.tankLiters);
            player.motor.Teleport(dry + Vector3.up * 0.5f - way * 4f, 0f);
            yield return new WaitForSeconds(1.5f);
            yield return Board(pilot, player, car);
            move = Vector2.up;
            float limit = Time.time + 14f;
            while (!car.isStalled && Time.time < limit) yield return null;
            bool stalled = car.isStalled;
            float at = Vector3.Distance(car.transform.position, dry);
            yield return new WaitForSeconds(1.5f);
            float depth = Game.terrain.seaLevel - car.transform.position.y;
            bool inside = player.seat.isSeated;
            Check(pilot, "motor afoga no fundo", stalled && car.speed < 4f, "a " + at.ToString("F0") + " m da praia, fundo " + depth.ToString("F1") + " m, velocidade " + car.speed.ToString("F1") + ", ainda sentado " + inside);
            if (!player.seat.isSeated) player.seat.ServerEnter(car, 0);
            move = Vector2.down;
            limit = Time.time + 25f;
            while (car.isStalled && Time.time < limit)
            {
                if (!player.seat.isSeated) player.seat.ServerEnter(car, 0);
                yield return null;
            }
            yield return new WaitForSeconds(3f);
            Check(pilot, "sai da agua de re", !car.isStalled && Game.terrain.seaLevel - car.transform.position.y < 0.7f, "em " + (25f - Mathf.Max(0f, limit - Time.time)).ToString("F0") + " s, fundo " + (Game.terrain.seaLevel - car.transform.position.y).ToString("F1") + " m");
            move = Vector2.zero;
            player.seat.ServerLeave(car.CurrentPose());
            Slab("Pista", new Vector3(0f, labHeight - 0.5f, 0f), new Vector3(120f, 1f, 120f), Quaternion.identity);
            Vehicle turtle = VehicleSystem.instance.Spawn("picape", new Vector3(0f, labHeight + 2.4f, 0f), Quaternion.Euler(0f, 0f, 178f), Swatch.ClothBlue);
            turtle.ServerSetup(turtle.maxHealth, turtle.tankLiters);
            player.motor.Teleport(new Vector3(-2.6f, labHeight + 0.2f, 0f), 90f);
            yield return new WaitForSeconds(2.5f);
            bool tipped = turtle.isTipped;
            string prompt = turtle.GetPrompt(player);
            turtle.Interact(player);
            yield return new WaitForSeconds(2f);
            Check(pilot, "desvira de fora", tipped && !turtle.isTipped, "aviso \"" + prompt + "\", virado antes " + tipped + ", depois " + turtle.isTipped);
            turtle.ServerPlace(new Vector3(0f, labHeight + 2.4f, 0f), Quaternion.Euler(0f, 0f, 178f), Vector3.zero);
            player.seat.ServerEnter(turtle, 0);
            yield return new WaitForSeconds(5f);
            Check(pilot, "desvira com motorista", !turtle.isTipped, "inclinacao " + Vector3.Angle(turtle.transform.up, Vector3.up).ToString("F0"));
            End(pilot);
        }

        static IEnumerator Escape(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            yield return new WaitForSeconds(2f);
            var parked = new List<Vehicle>(Vehicle.all);
            int free = 0;
            var trapped = new StringBuilder();
            foreach (Vehicle vehicle in parked)
            {
                if (!(vehicle is VehicleCar) || vehicle.spotKey.Length == 0) continue;
                vehicle.ServerSetup(vehicle.maxHealth, vehicle.tankLiters);
                Vector3 from = vehicle.transform.position;
                bool heavy = vehicle.kind == "caminhao";
                if (heavy && SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
                {
                    Noon();
                    player.motor.Teleport(from + vehicle.transform.right * 5f + Vector3.up, 0f);
                    yield return new WaitForSeconds(2.5f);
                    yield return Photograph(pilot, player, "vaga_" + from.x.ToString("F0") + "_" + from.z.ToString("F0"), from + new Vector3(-9f, 17f, -9f), from, 62f);
                }
                player.seat.ServerEnter(vehicle, 0);
                yield return new WaitForSeconds(0.4f);
                float best = 0f;
                for (int way = 0; way < 6 && best < 11f; way++)
                {
                    move = new Vector2(way < 2 ? 0f : way % 4 < 2 ? 0.8f : -0.8f, way % 2 == 0 ? 1f : -1f);
                    float until = Time.time + (heavy ? 3.4f : 2.2f);
                    while (Time.time < until)
                    {
                        best = Mathf.Max(best, Vector3.Distance(vehicle.transform.position, from));
                        yield return null;
                    }
                }
                move = Vector2.zero;
                if (best >= 11f) free++;
                else trapped.Append(' ').Append(vehicle.kind).Append(' ').Append(from.ToString("F0")).Append(" andou ").Append(best.ToString("F1")).Append(';');
                player.seat.ServerLeave(vehicle.CurrentPose());
                yield return new WaitForSeconds(0.3f);
            }
            int total = 0;
            foreach (Vehicle vehicle in parked) total += vehicle is VehicleCar && vehicle.spotKey.Length > 0 ? 1 : 0;
            Check(pilot, "carros saem da vaga", free >= total - 1, free + " de " + total + trapped);
            End(pilot);
        }

        static IEnumerator Wild(AutoPilot pilot, PlayerAgent player)
        {
            string[] kinds = { "jipe", "picape" };
            for (int k = 0; k < kinds.Length; k++)
            {
                Vector3 from = Vector3.zero;
                for (int tries = 0; tries < 30; tries++)
                {
                    if (Game.terrain.TrySpawnPoint(Vector3.zero, 80f, 330f, out from) && Game.terrain.GetNormal(from.x, from.z).y > 0.94f) break;
                }
                var path = new List<Vector3> { from };
                Vector3 course = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward;
                for (int i = 0; i < 9; i++)
                {
                    Vector3 next = path[i] + course * 60f;
                    if (!Game.terrain.IsLand(next.x, next.z)) course = Quaternion.Euler(0f, 110f, 0f) * course;
                    else course = Quaternion.Euler(0f, Random.Range(-40f, 40f), 0f) * course;
                    path.Add(path[i] + course * 60f);
                }
                var car = (VehicleCar)VehicleSystem.instance.Spawn(kinds[k], from + Vector3.up * 0.6f, Quaternion.LookRotation(path[1] - path[0]), Swatch.ClothRed);
                car.ServerSetup(car.maxHealth, car.tankLiters);
                yield return new WaitForSeconds(1.5f);
                yield return Board(pilot, player, car);
                var ride = new Ride();
                yield return Follow(pilot, car, path, 30f, ride, kinds[k] + "_mato", 4);
                Check(pilot, kinds[k] + " no mato", ride.distance / ride.seconds > 4.5f && car.isRunnable, Tell(ride) + ", lataria " + (car.health01 * 100f).ToString("F0") + "%");
                float calm = Time.time + 6f;
                while (car.speed > 1f && Time.time < calm) yield return null;
                yield return Leave(pilot, player, car);
                car.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.2f);
            }
        }
    }
}
