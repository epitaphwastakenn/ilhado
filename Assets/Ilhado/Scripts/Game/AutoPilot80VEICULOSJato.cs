using System;
using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot7AR
    {
        struct Trial80
        {
            public string name;
            public float back;
            public float side;
            public float up;
            public float turned;
            public float pace;
            public float holdPower;
            public bool brake;
            public bool stare;
            public float low;
        }

        static readonly Trial80[] trials80 =
        {
            new Trial80 { name = "reto", back = 420f, up = 58f, pace = 48f },
            new Trial80 { name = "60 m sem tecla", back = 260f, up = 60f, pace = 50f },
            new Trial80 { name = "torto", back = 300f, side = 60f, up = 45f, turned = 35f, pace = 48f },
            new Trial80 { name = "torto do outro lado", back = 300f, side = -60f, up = 45f, turned = -35f, pace = 48f },
            new Trial80 { name = "20 m na cabeceira", back = 12f, up = 20f, pace = 50f },
            new Trial80 { name = "vista parada", back = 300f, up = 40f, pace = 48f, stare = true },
            new Trial80 { name = "de lado", back = 340f, side = 200f, up = 50f, turned = -62f, pace = 48f },
            new Trial80 { name = "mergulho de turbo", back = 430f, up = 130f, pace = 80f },
            new Trial80 { name = "W até 200 m", back = 480f, up = 50f, pace = 60f, holdPower = 200f },
            new Trial80 { name = "S o tempo todo", back = 330f, up = 45f, pace = 48f, brake = true },
            new Trial80 { name = "raso", back = 400f, low = 14f, pace = 48f }
        };

        public static void Register80()
        {
            Mode("jato80", Landings80, null);
            Mode("jato80Fotos", LandingPhotos80, null);
            Mode("jato80Net", LandingHost80, LandingGuest80);
        }

        static AirStrip.Line Side80(int index)
        {
            AirStrip.Line line = AirStrip.all[0];
            if (index == 0) return line;
            Vector3 swap = line.start;
            line.start = line.end;
            line.end = swap;
            line.yaw = Mathf.Repeat(line.yaw + 180f, 360f);
            return line;
        }

        static string Option80(string name, string fallback)
        {
            string[] line = Environment.GetCommandLineArgs();
            int at = Array.IndexOf(line, name);
            return at >= 0 && at + 1 < line.Length ? line[at + 1] : fallback;
        }

        static void Start80(Trial80 trial, AirStrip.Line line, out Vector3 position, out Quaternion turn)
        {
            Quaternion along = Quaternion.Euler(0f, line.yaw, 0f);
            Vector3 way = Quaternion.Euler(0f, line.yaw + trial.turned, 0f) * Vector3.forward;
            position = line.start - along * Vector3.forward * trial.back + along * Vector3.right * trial.side;
            position.y = line.start.y + trial.up;
            float ground = Game.terrain.seaLevel;
            for (int i = 0; i < 7; i++) ground = Mathf.Max(ground, Game.terrain.GetHeight(position.x + way.x * i * 10f, position.z + way.z * i * 10f));
            position.y = trial.low > 0f ? ground + trial.low : Mathf.Max(position.y, ground + 14f);
            turn = Quaternion.Euler(0f, line.yaw + trial.turned, 0f);
        }

        static IEnumerator Land80(AutoPilot pilot, PlayerAgent player, VehicleJet jet, Trial80 trial, AirStrip.Line line, string name, bool photos)
        {
            Quaternion along = Quaternion.Euler(0f, line.yaw, 0f);
            Vector3 way = along * Vector3.forward;
            Vector3 touch = line.start + way * 15f;
            float began = Time.time;
            bool guided = false;
            float guidedAt = 0f;
            float highest = 0f;
            float alarm = 0f;
            int shots = 0;
            float touchPace = 0f;
            Vector3 last = jet.transform.position;
            while (jet != null && jet.isRunnable && !jet.isLanded && Time.time - began < 45f)
            {
                float left = Vector3.Dot(touch - jet.transform.position, way);
                if (trial.stare) player.motor.Face(line.yaw, 6f);
                else if (left > 20f) Face(player, touch);
                move = left < trial.holdPower || trial.holdPower <= 0f ? new Vector2(0f, trial.brake ? -1f : 0f) : new Vector2(0f, 1f);
                if (jet.isGuided && !guided)
                {
                    guided = true;
                    guidedAt = left;
                }
                alarm = Mathf.Max(alarm, jet.danger);
                highest = Mathf.Max(highest, jet.altitude);
                touchPace = jet.pace;
                last = jet.transform.position;
                if (photos && (shots == 0 && Time.time - began > 3f || shots == 1 && left < 170f || shots == 2 && left < 55f))
                {
                    shots++;
                    yield return Snap(pilot, name + "_" + shots);
                }
                yield return null;
            }
            bool down = jet != null && jet.isRunnable && jet.isLanded;
            Vector3 where = last - line.start;
            float touched = Time.time;
            bool jumped = false;
            while (jet != null && jet.isRunnable && down && jet.speed > 0.6f && Time.time - touched < 14f)
            {
                jumped |= !jet.isLanded;
                yield return null;
            }
            float roll = Time.time - touched;
            if (photos) yield return Snap(pilot, name + "_parado");
            if (trial.brake) yield return new WaitForSeconds(3f);
            bool still = jet != null && jet.speed < 1f;
            Still();
            Vector3 stop = jet != null ? jet.transform.position - line.start : Vector3.zero;
            float far = Vector3.Dot(stop, way);
            float aside = Vector3.Dot(stop, along * Vector3.right);
            bool fine = down && still && !jumped && jet.health01 > 0.9f && far > -6f && far < line.length + 6f && Mathf.Abs(aside) < 7.5f;
            Check(pilot, name, fine, $"guia {guided} a {guidedAt:0} m, tocou a {Vector3.Dot(where, way):0} m ({Vector3.Dot(where, along * Vector3.right):0.0} do meio) com {touchPace:0.0} m/s em {touched - began:0.0} s, parou a {far:0} m em {roll:0.0} s ({aside:0.0} do meio), vida {(jet != null ? jet.health01 : 0f):0.00}, alarme {alarm:0.00}, altura {(jet != null ? jet.altitude : -1f):0}, saltou {jumped}");
        }

        static IEnumerator Landings80(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            Noon();
            AutoPilot5ST.FreezeEnemies();
            GameSettings.sessionSafeFlight = true;
            player.vitals.godMode = true;
            Time.timeScale = float.Parse(Option80("-ritmo", "2"), System.Globalization.CultureInfo.InvariantCulture);
            string only = Option80("-provas", string.Empty);
            bool field = Array.IndexOf(Environment.GetCommandLineArgs(), "-soCampo") >= 0;
            VehicleJet jet = null;
            foreach (string kind in Option80("-jatos", "f16,f18,b2").Split(','))
            {
                for (int side = field ? 2 : 0; side < 2; side++)
                {
                    AirStrip.Line line = Side80(side);
                    for (int i = 0; i < trials80.Length; i++)
                    {
                        if (only.Length > 0 && Array.IndexOf(only.Split(','), i.ToString()) < 0) continue;
                        Trial80 trial = trials80[i];
                        Start80(trial, line, out Vector3 position, out Quaternion turn);
                        yield return Fly71(pilot, player, kind, position, turn, trial.pace, made => jet = made);
                        yield return Land80(pilot, player, jet, trial, line, kind + " lado " + side + " " + trial.name, false);
                        yield return Drop71(player, jet);
                    }
                    if (only.Length == 0) yield return Around80(pilot, player, kind, line, side);
                }
                if (only.Length == 0) yield return Field80(pilot, player, kind);
            }
            Time.timeScale = 1f;
            End(pilot);
        }

        static IEnumerator Around80(AutoPilot pilot, PlayerAgent player, string kind, AirStrip.Line line, int side)
        {
            VehicleJet jet = null;
            Quaternion along = Quaternion.Euler(0f, line.yaw, 0f);
            Vector3 way = along * Vector3.forward;
            yield return Fly71(pilot, player, kind, line.start - way * 260f + Vector3.up * 40f, along, 45f, made => jet = made);
            Vector3 touch = line.start + way * 15f;
            yield return Glance80(player, jet, touch, () => Vector3.Dot(touch - jet.transform.position, way) < 40f, 20f);
            bool committed = jet.isCommitted;
            float low = jet.altitude;
            move = new Vector2(0f, 1f);
            player.motor.Face(line.yaw, -8f);
            float began = Time.time;
            while (jet.isRunnable && Time.time - began < 5f)
            {
                low = Mathf.Min(low, jet.altitude);
                yield return null;
            }
            Check(pilot, kind + " lado " + side + " W desiste do pouso", jet.isRunnable && !jet.isLanded && jet.altitude > 12f && jet.health01 > 0.89f, $"comprometido {committed}, mínimo {low:0.0} m, depois {jet.altitude:0} m a {jet.pace:0} m/s, vida {jet.health01:0.00}");
            yield return Drop71(player, jet);
            yield return Fly71(pilot, player, kind, line.start - way * 330f + Vector3.up * 52f, along, 46f, made => jet = made);
            yield return Glance80(player, jet, touch, () => jet.isLanded, 32f);
            bool down = jet.isLanded;
            player.motor.Face(line.yaw, -4f);
            move = new Vector2(0f, 1f);
            bool rose = false;
            began = Time.time;
            while (Time.time - began < 4f)
            {
                rose |= !jet.isLanded;
                yield return null;
            }
            float pace = jet.speed;
            move = Vector2.zero;
            yield return new WaitForSeconds(0.4f);
            Check(pilot, kind + " lado " + side + " W no toque não decola de novo", down && !rose && pace < 2f && jet.health01 > 0.9f, $"pousou {down}, subiu {rose}, {pace:0.0} m/s");
            yield return Drop71(player, jet);
        }

        static IEnumerator Glance80(PlayerAgent player, VehicleJet jet, Vector3 point, Func<bool> done, float limit)
        {
            float began = Time.time;
            while (jet != null && jet.isRunnable && !done() && Time.time - began < limit)
            {
                Face(player, point);
                yield return null;
            }
        }

        static float best80;

        static bool Meadow80(out Vector3 spot, out float yaw)
        {
            spot = Vector3.zero;
            yaw = 0f;
            float best = float.MaxValue;
            for (int i = 0; i < 500; i++)
            {
                float angle = i * 2.39996f;
                float distance = 60f + i * 0.9f;
                var at = new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);
                float turn = i * 47f % 360f;
                Vector3 way = Quaternion.Euler(0f, turn, 0f) * Vector3.forward;
                float cost = 0f;
                float level = Game.terrain.GetHeight(at.x, at.z);
                if (level < Game.terrain.seaLevel + 2f) continue;
                for (int k = -6; k <= 9; k++)
                {
                    Vector3 step = at + way * (k * 10f);
                    float height = Game.terrain.GetHeight(step.x, step.z);
                    if (height < Game.terrain.seaLevel + 1f) cost += 50f;
                    cost += Mathf.Abs(height - level);
                }
                if (Physics.CheckBox(new Vector3(at.x, level + 3.4f, at.z) + way * 15f, new Vector3(6f, 2.4f, 80f), Quaternion.Euler(0f, turn, 0f), Layers.groundMask, QueryTriggerInteraction.Ignore)) cost += 60f;
                if (cost >= best) continue;
                best = cost;
                spot = new Vector3(at.x, level, at.z);
                yaw = turn;
            }
            best80 = best;
            return best < float.MaxValue;
        }

        static IEnumerator Field80(AutoPilot pilot, PlayerAgent player, string kind)
        {
            if (!Meadow80(out Vector3 spot, out float yaw))
            {
                pilot.Note("sem campo plano para pousar fora da pista");
                yield break;
            }
            VehicleJet jet = null;
            Quaternion along = Quaternion.Euler(0f, yaw, 0f);
            Vector3 way = along * Vector3.forward;
            Vector3 from = spot - way * 190f;
            from.y = Mathf.Max(spot.y + 34f, Game.terrain.GetHeight(from.x, from.z) + 20f);
            yield return Fly71(pilot, player, kind, from, along, 45f, made => jet = made);
            move = new Vector2(0f, -1f);
            yield return Glance80(player, jet, spot, () => jet.isLanded || Vector3.Dot(spot - jet.transform.position, way) < 15f, 25f);
            player.motor.Face(yaw, 6f);
            yield return Until(() => jet.isLanded || !jet.isRunnable, 12f);
            bool down = jet.isRunnable && jet.isLanded;
            Vector3 where = jet.transform.position;
            yield return Until(() => jet.speed < 1f || !jet.isRunnable, 10f);
            float roll = Vector3.Distance(where, jet.transform.position);
            Check(pilot, kind + " fora da pista com S", down && jet.isRunnable && jet.speed < 1f && jet.health01 > 0.6f, $"desnível {best80:0}, tocou a {Vector3.Dot(where - spot, way):0} m do ponto, rolou {roll:0} m, vida {jet.health01:0.00}");
            yield return Drop71(player, jet);
        }

        static IEnumerator LandingPhotos80(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            Noon();
            AutoPilot5ST.FreezeEnemies();
            GameSettings.sessionSafeFlight = true;
            player.vitals.godMode = true;
            VehicleJet jet = null;
            AirStrip.Line line = Side80(0);
            Quaternion along = Quaternion.Euler(0f, line.yaw, 0f);
            Vector3 way = along * Vector3.forward;
            Vector3 touch = line.start + way * 15f;
            yield return Fly71(pilot, player, "f16", line.start - way * 620f + Vector3.up * 75f, along, 48f, made => jet = made);
            move = new Vector2(0f, 1f);
            player.motor.Face(line.yaw + 180f, -4f);
            yield return new WaitForSeconds(6f);
            jet.ServerPlace(line.start - way * 520f + Vector3.up * 72f, along, way * 48f);
            player.motor.Face(line.yaw, 8f);
            yield return new WaitForSeconds(0.3f);
            move = Vector2.zero;
            yield return Land80(pilot, player, jet, trials80[0], line, "tela", true);
            yield return Drop71(player, jet);
            (string name, float back, float side, float up, float turned)[] views = { ("baixo", 330f, 0f, 14f, 0f), ("alto", 40f, 0f, 58f, 0f), ("de_lado", 260f, 190f, 50f, -80f) };
            foreach ((string name, float back, float side, float up, float turned) in views)
            {
                yield return Fly71(pilot, player, "f16", line.start - way * 700f + Vector3.up * 90f, along, 48f, made => jet = made);
                move = new Vector2(0f, 1f);
                player.motor.Face(line.yaw + 180f, -4f);
                yield return new WaitForSeconds(8.5f);
                Quaternion turn = Quaternion.Euler(0f, line.yaw + turned, 0f);
                Vector3 from = line.start - way * back + along * Vector3.right * side + Vector3.up * up;
                jet.ServerPlace(from, turn, turn * Vector3.forward * 40f);
                float began = Time.time;
                while (Time.time - began < 0.7f)
                {
                    Face(player, touch);
                    yield return null;
                }
                yield return Snap(pilot, "aviso_" + name);
                pilot.Note(name + ": " + jet.glide);
                yield return Drop71(player, jet);
            }
            End(pilot);
        }

        static IEnumerator LandingHost80(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            Noon();
            AutoPilot5ST.FreezeEnemies();
            PlayerAgent guest = null;
            yield return Until(() => (guest = Other(player)) != null && guest.isIdentified, 90f);
            yield return new WaitForSeconds(20f);
            if (guest == null)
            {
                Check(pilot, "convidado", false, "não entrou");
                End(pilot);
                yield break;
            }
            guest.vitals.godMode = true;
            player.vitals.godMode = true;
            int run = 0;
            foreach (string kind in new[] { "f16", "f18", "b2" })
            {
                AirStrip.Line line = Side80(run % 2);
                run++;
                Vector3 way = Quaternion.Euler(0f, line.yaw, 0f) * Vector3.forward;
                player.ServerTeleport(line.middle + Quaternion.Euler(0f, line.yaw, 0f) * Vector3.right * 24f, line.yaw - 90f);
                var jet = Make(kind, line.start + Vector3.up * 0.1f, line.yaw) as VehicleJet;
                guest.ServerTeleport(jet.transform.position + jet.transform.right * -(jet.shape.extents.x + 1.5f), 0f);
                yield return new WaitForSeconds(1.5f);
                guest.seat.ServerEnter(jet, 0);
                yield return Until(() => !jet.isLandedShown, 40f);
                bool flew = !jet.isLandedShown;
                yield return Until(() => jet.isLandedShown || !jet.isRunnable, 80f);
                yield return Until(() => jet.speed < 1f || !jet.isRunnable, 14f);
                float far = Vector3.Dot(jet.transform.position - line.start, way);
                float aside = Vector3.Dot(jet.transform.position - line.start, Quaternion.Euler(0f, line.yaw, 0f) * Vector3.right);
                Check(pilot, kind + " convidado pousa torto sem S", flew && jet.isRunnable && jet.isLandedShown && jet.health01 > 0.9f && far > -6f && far < line.length + 6f && Mathf.Abs(aside) < 8f, $"voou {flew}, dono {jet.OwnerClientId}, parou a {far:0} m, {aside:0.0} do meio, vida {jet.health01:0.00}");
                guest.seat.ServerLeave(jet.CurrentPose());
                yield return new WaitForSeconds(0.6f);
                Remove71(jet);
                yield return new WaitForSeconds(1f);
            }
            End(pilot);
        }

        static IEnumerator LandingGuest80(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            GameSettings.sessionSafeFlight = true;
            for (int run = 0; run < 3; run++)
            {
                yield return Until(() => player.seat.isSeated && player.seat.vehicle is VehicleJet && player.seat.vehicle.simulates, 140f);
                var jet = player.seat.vehicle as VehicleJet;
                if (jet == null) yield break;
                AirStrip.Line line = Side80(run % 2);
                player.motor.Face(line.yaw, 2f);
                yield return Until(() => jet.spool > 0.95f, 6f);
                move = new Vector2(0f, 1f);
                yield return Until(() => jet.altitude > 45f, 20f);
                Trial80 trial = trials80[run == 0 ? 2 : run == 1 ? 3 : 1];
                yield return new WaitForSeconds(6f);
                Start80(trial, line, out Vector3 position, out Quaternion turn);
                jet.ServerPlace(position, turn, turn * Vector3.forward * trial.pace);
                player.motor.Face(turn.eulerAngles.y, 8f);
                move = Vector2.zero;
                yield return new WaitForSeconds(0.2f);
                yield return Land80(pilot, player, jet, trial, line, jet.kind + " na tela do convidado, " + trial.name, false);
                yield return Until(() => !player.seat.isSeated, 30f);
            }
        }
    }
}
