using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot71ZDESERTOEscadas
    {
        enum Gait { Walk, Sprint, Jump }

        static readonly string[] gaitNames = { "andando", "correndo", "correndo e pulando" };

        public static IEnumerator Climb(AutoPilot pilot, PlayerAgent player, string file)
        {
            player.vitals.godMode = true;
            int rate = Application.targetFrameRate;
            Application.targetFrameRate = 50;
            int passed = 0;
            int total = 0;
            yield return Quiet(player);
            foreach (string line in File.ReadAllLines(file))
            {
                string[] parts = line.Split(' ', System.StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 8) continue;
                var home = new Deadzone.Shelter { position = Deadzone.center, yaw = Deadzone.yaw };
                foreach (DeadzoneDistrict spot in Game.terrain.deadzoneDistricts) if (spot.prefab.name.EndsWith("_" + parts[1])) home = new Deadzone.Shelter { position = spot.position, yaw = spot.yaw };
                var points = new List<Vector3>();
                for (int i = 2; i + 2 < parts.Length; i += 3) points.Add(home.World(new Vector3(Number(parts[i]), Number(parts[i + 1]), Number(parts[i + 2]))));
                for (int way = 0; way < 2; way++)
                {
                    foreach (Gait gait in new[] { Gait.Walk, Gait.Sprint, Gait.Jump })
                    {
                        var walk = new Walk();
                        yield return Follow(player, points, gait, walk);
                        total++;
                        if (walk.fault == null) passed++;
                        else AutoPilot7ZONAS.Check(pilot, false, $"{parts[0]} {(way == 0 ? "subindo" : "descendo")} {gaitNames[(int)gait]}: {walk.fault}");
                    }
                    points.Reverse();
                }
            }
            GameInput.simulatedMove = Vector2.zero;
            GameInput.simulatedSprint = false;
            Application.targetFrameRate = rate;
            CharacterController body = player.GetComponent<CharacterController>();
            AutoPilot7ZONAS.Check(pilot, total > 0 && passed == total, $"escadas com o corpo de verdade (raio {body.radius:0.00}, altura {body.height:0.00}, degrau {body.stepOffset:0.00}): {passed} de {total} travessias sem prender");
        }

        sealed class Walk
        {
            public string fault;
        }

        static IEnumerator Quiet(PlayerAgent player)
        {
            player.ServerTeleport(Deadzone.World(Deadzone.set.cleans[0].position) + Vector3.up * 0.15f, 0f);
            yield return new WaitForSeconds(3f);
            Clear();
            for (int i = 0; i < Game.pois.doorways.Count; i++) if (!Game.pois.doorways[i].airtight && Deadzone.Contains(Game.pois.doorways[i].position, 0f)) WorldDoors.instance.states[i] = WorldDoors.opened;
            yield return new WaitForSeconds(1f);
        }

        static void Clear()
        {
            foreach (Enemy enemy in Game.enemies.active.ToArraySafe()) if (enemy != null && enemy.isAlive && Deadzone.Contains(enemy.transform.position, 0f)) enemy.ServerKill();
        }

        static Enemy[] ToArraySafe(this IReadOnlyList<Enemy> list)
        {
            var copy = new Enemy[list.Count];
            for (int i = 0; i < copy.Length; i++) copy[i] = list[i];
            return copy;
        }

        static IEnumerator Follow(PlayerAgent player, List<Vector3> points, Gait gait, Walk walk)
        {
            PlayerMotor motor = player.motor;
            Vector3 first = points[1] - points[0];
            GameInput.simulatedMove = Vector2.zero;
            motor.Teleport(points[0] + Vector3.up * 0.1f, Mathf.Atan2(first.x, first.z) * Mathf.Rad2Deg);
            Clear();
            for (float until = Time.time + 0.35f; Time.time < until;) yield return null;
            float low = float.MaxValue;
            float length = 0f;
            for (int i = 0; i < points.Count; i++)
            {
                low = Mathf.Min(low, points[i].y);
                if (i > 0) length += Flat(points[i] - points[i - 1]).magnitude;
            }
            int next = 1;
            float hop = 0f;
            float slow = 0f;
            float expected = gait == Gait.Walk ? motor.walkSpeed : motor.sprintSpeed;
            float limit = Time.time + 3f + length / expected * 2.5f;
            Vector3 last = motor.transform.position;
            GameInput.simulatedSprint = gait != Gait.Walk;
            while (next < points.Count)
            {
                player.vitals.OwnerRestoreStamina(100f);
                Vector3 here = motor.transform.position;
                Vector3 gap = Flat(points[next] - here);
                Vector3 leg = Flat(points[next] - points[next - 1]).normalized;
                if (gap.magnitude < 0.4f || Vector3.Dot(gap, leg) < 0.05f && gap.magnitude < 1.2f)
                {
                    next++;
                    slow = -0.25f;
                    if (next >= points.Count) break;
                    gap = Flat(points[next] - here);
                    motor.AddRecoil(0f, Mathf.DeltaAngle(motor.yaw, Mathf.Atan2(gap.x, gap.z) * Mathf.Rad2Deg));
                }
                Vector3 local = Quaternion.Euler(0f, -motor.yaw, 0f) * gap.normalized;
                GameInput.simulatedMove = new Vector2(local.x, local.z);
                hop -= Time.deltaTime;
                if (gait == Gait.Jump && hop <= 0f)
                {
                    GameInput.SimulatePress(GameButton.Jump);
                    hop = 0.3f;
                }
                yield return null;
                float moved = Vector3.Dot(Flat(motor.transform.position - last), gap.normalized);
                last = motor.transform.position;
                slow = moved < Time.deltaTime * 0.8f ? slow + Time.deltaTime : Mathf.Min(slow, 0f) + (slow < 0f ? Time.deltaTime : 0f);
                string place = Deadzone.Local(last).ToString("0.00", CultureInfo.InvariantCulture);
                if (slow > 0.35f) walk.fault = "prendeu em " + place;
                else if (last.y < low - 1.6f) walk.fault = "caiu em " + place;
                else if (Time.time > limit) walk.fault = "demorou demais, parou em " + place;
                if (walk.fault != null) break;
            }
            GameInput.simulatedMove = Vector2.zero;
            GameInput.simulatedSprint = false;
            for (float until = Time.time + 1.2f; Time.time < until && walk.fault == null && !motor.isGrounded;) yield return null;
            if (walk.fault == null && Mathf.Abs(motor.transform.position.y - points[points.Count - 1].y) > 1.7f) walk.fault = "chegou na altura errada: " + Deadzone.Local(motor.transform.position).ToString("0.00", CultureInfo.InvariantCulture);
        }

        static Vector3 Flat(Vector3 value) => new Vector3(value.x, 0f, value.z);

        static float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);
    }
}
