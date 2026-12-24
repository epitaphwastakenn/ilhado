using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot7AR
    {
        static GameObject Wall71(Vector3 center, Quaternion turn, Vector3 size)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = "Parede71";
            box.layer = Layers.world;
            box.transform.SetPositionAndRotation(center, turn);
            box.transform.localScale = size;
            Physics.SyncTransforms();
            return box;
        }

        static IEnumerator Fly71(AutoPilot pilot, PlayerAgent player, string kind, Vector3 position, Quaternion turn, float pace, System.Action<VehicleJet> done)
        {
            if (!player.isAlive) Game.session.RespawnPlayer(player, false);
            yield return Until(() => player.isAlive, 4f);
            player.vitals.ServerReviveFull();
            Strip(out Vector3 start, out float yaw);
            var jet = Make(kind, start + Vector3.up * 0.1f, yaw) as VehicleJet;
            yield return new WaitForSeconds(0.6f);
            yield return Board(pilot, player, jet);
            yield return Until(() => jet.spool > 0.95f, 5f);
            player.motor.Face(turn.eulerAngles.y, Mathf.DeltaAngle(0f, turn.eulerAngles.x));
            jet.ServerPlace(position, turn, turn * Vector3.forward * pace);
            yield return Until(() => !jet.isLanded, 1f);
            done(jet);
        }

        static bool Clear71(ResourceNode tree)
        {
            Vector3 at = tree.transform.position;
            for (int i = -28; i <= 20; i += 4) if (Mathf.Abs(Game.terrain.GetHeight(at.x + i, at.z) - at.y) > 0.8f) return false;
            Collider[] near = Physics.OverlapBox(at + new Vector3(-4f, 3f, 0f), new Vector3(24f, 1.6f, 5f), Quaternion.identity, Layers.groundMask, QueryTriggerInteraction.Ignore);
            foreach (Collider other in near) if (other.GetComponentInParent<ResourceNode>() != tree) return false;
            return true;
        }

        static IEnumerator Drop71(PlayerAgent player, VehicleJet jet)
        {
            Still();
            if (player.seat.isSeated) player.seat.ServerLeave(player.seat.vehicle.CurrentPose());
            yield return new WaitForSeconds(0.4f);
            Remove71(jet);
            yield return new WaitForSeconds(0.4f);
        }

        static IEnumerator Jets71(AutoPilot pilot, PlayerAgent player)
        {
            Noon();
            AutoPilot5ST.FreezeEnemies();
            GameSettings.sessionSafeFlight = true;
            player.vitals.godMode = true;
            Strip(out Vector3 start, out float yaw);
            Quaternion along = Quaternion.Euler(0f, yaw, 0f);
            Vector3 way = along * Vector3.forward;
            VehicleJet jet = null;
            foreach (string kind in new[] { "f16", "f18", "b2" })
            {
                yield return Fly71(pilot, player, kind, start - way * 420f + Vector3.up * 58f, along, 48f, made => jet = made);
                Vector3 touch = start + way * 14f + Vector3.up;
                bool guided = false;
                float began = Time.time;
                while (jet != null && jet.isRunnable && !jet.isLanded && Time.time - began < 40f)
                {
                    if (Vector3.Dot(touch - jet.transform.position, way) > 30f) Face(player, touch);
                    else player.motor.Face(yaw, 2f);
                    if (jet.isGuided && !guided)
                    {
                        guided = true;
                        yield return new WaitForSeconds(1f);
                        yield return Snap(pilot, kind + "_guiado");
                    }
                    yield return null;
                }
                bool down = jet != null && jet.isRunnable && jet.isLanded;
                Vector3 where = down ? jet.transform.position - start : Vector3.zero;
                yield return Until(() => jet == null || jet.speed < 1f, 14f);
                Drone(pilot, kind + "_pousado", jet, new Vector3(9f, 3.5f, 11f));
                Check(pilot, kind + " pousa só olhando para a pista", down && guided && jet.isRunnable && jet.health01 > 0.9f && jet.speed < 1.5f, $"guiado {guided}, tocou a {Vector3.Dot(where, way):0} m, {Vector3.Dot(where, along * Vector3.right):0.0} m do meio, parou a {Vector3.Dot(jet.transform.position - start, way):0} m, vida {jet.health01:0.00}");
                yield return Drop71(player, jet);
            }
            GameSettings.sessionSafeFlight = false;
            int tried = 0;
            foreach (ResourceNode tree in Game.terrain.resourceNodes)
            {
                if (tried > 3) break;
                if (tree == null || tree.kind != ResourceKind.Wood || tree.isDepleted || !Clear71(tree)) continue;
                bool wing = tried % 2 == 0;
                tried++;
                Quaternion side = Quaternion.Euler(0f, 90f, 0f);
                Vector3 from = tree.transform.position - side * Vector3.forward * 24f + Vector3.up * 1.6f + (wing ? side * Vector3.right * 2.6f : Vector3.zero);
                int id = tree.nodeId;
                string what = tree.name;
                yield return Fly71(pilot, player, "f16", from, side, 46f, made => jet = made);
                move = new Vector2(0f, 1f);
                yield return Until(() => Game.terrain.GetNode(id).isDepleted, 1.2f);
                yield return new WaitForSeconds(0.15f);
                Check(pilot, (wing ? "asa" : "nariz") + " em árvore não explode", jet != null && jet.isRunnable && Game.terrain.GetNode(id).isDepleted && jet.health01 > 0.8f, $"{what}, vida {jet.health01:0.00}, árvore derrubada {Game.terrain.GetNode(id).isDepleted}, voa {!jet.isLanded}, {jet.speed:0} m/s");
                yield return Drop71(player, jet);
            }
            Vector3 high = start + Vector3.up * 160f;
            GameObject wall = Wall71(high + way * 60f + along * Vector3.right * 3.6f, along * Quaternion.Euler(0f, -14f, 0f), new Vector3(2f, 40f, 80f));
            yield return Fly71(pilot, player, "f16", high, along, 48f, made => jet = made);
            yield return new WaitForSeconds(2.4f);
            Check(pilot, "raspar a asa na parede não explode", jet != null && jet.isRunnable && jet.health01 < 0.999f, $"vida {jet.health01:0.00}, {jet.speed:0} m/s");
            yield return Drop71(player, jet);
            Object.Destroy(wall);
            wall = Wall71(high + way * 60f, along, new Vector3(60f, 80f, 3f));
            yield return Fly71(pilot, player, "f16", high, along, 60f, made => jet = made);
            yield return Until(() => jet == null || !jet.isRunnable, 4f);
            Check(pilot, "bater de frente na parede ainda explode", jet == null || !jet.isRunnable, "60 m/s");
            yield return Drop71(player, jet);
            Object.Destroy(wall);
            for (int i = 0; i < 2; i++)
            {
                GameSettings.sessionSafeFlight = i == 0;
                yield return Fly71(pilot, player, "f16", start - way * 150f + Vector3.up * 130f, along, 55f, made => jet = made);
                float low = 999f;
                float steep = 0f;
                float began = Time.time;
                while (jet != null && jet.isRunnable && Time.time - began < 7f)
                {
                    move = new Vector2(0f, 1f);
                    player.motor.Face(jet.heading, 80f);
                    low = Mathf.Min(low, jet.altitude);
                    steep = Mathf.Min(steep, jet.climb);
                    yield return null;
                }
                bool whole = jet != null && jet.isRunnable;
                Check(pilot, i == 0 ? "segura: mergulho não bate" : "livre: mergulho bate no chão", i == 0 ? whole : !whole && steep < -70f, $"altura mínima {low:0}, ângulo {steep:0}");
                yield return Drop71(player, jet);
            }
            GameSettings.sessionSafeFlight = true;
            yield return Fly71(pilot, player, "f18", high, along, 50f, made => jet = made);
            yield return new WaitForSeconds(0.5f);
            GameInput.SimulatePress(GameButton.Rotate);
            yield return new WaitForSeconds(0.3f);
            bool off = !GameSettings.safeFlight;
            yield return Snap(pilot, "voo_livre");
            GameInput.SimulatePress(GameButton.Rotate);
            yield return new WaitForSeconds(0.3f);
            Check(pilot, "tecla muda a pilotagem no ar", off && GameSettings.safeFlight && player.seat.isDriver, $"desligou {off}, religou {GameSettings.safeFlight}");
            yield return Drop71(player, jet);
            GameSettings.sessionSafeFlight = false;
            foreach (string kind in new[] { "f16", "b2" })
            {
                BossBase boss = Game.bosses.ServerSpawnAdmin(BossName(), start + way * 95f, player);
                yield return new WaitForSeconds(9f);
                if (boss == null) break;
                float before = boss.health.Value;
                Vector3 far = boss.center - way * 150f + Vector3.up * 45f;
                yield return Fly71(pilot, player, kind, far, Quaternion.LookRotation(boss.center - far), 60f, made => jet = made);
                boost = true;
                move = new Vector2(0f, 1f);
                float began = Time.time;
                while (jet != null && jet.isRunnable && boss != null && Time.time - began < 7f)
                {
                    Face(player, boss.center);
                    yield return null;
                }
                float taken = boss != null ? before - boss.health.Value : before;
                Check(pilot, kind + " embica no chefe", taken > 1200f && !jet.isRunnable, $"tirou {taken:0} de {before:0}");
                yield return Drop71(player, jet);
                if (boss != null && boss.IsSpawned) boss.ServerVanish();
                yield return new WaitForSeconds(1f);
            }
            End(pilot);
        }

        static IEnumerator JetHost71(AutoPilot pilot, PlayerAgent player)
        {
            Noon();
            AutoPilot5ST.FreezeEnemies();
            PlayerAgent guest = null;
            yield return Until(() => (guest = Other(player)) != null && guest.isIdentified, 90f);
            yield return new WaitForSeconds(28f);
            if (guest == null)
            {
                Check(pilot, "convidado", false, "não entrou");
                End(pilot);
                yield break;
            }
            guest.vitals.godMode = true;
            Strip(out Vector3 start, out float yaw);
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            player.ServerTeleport(start + way * 40f - Quaternion.Euler(0f, yaw, 0f) * Vector3.right * 22f, yaw + 90f);
            var jet = Make("f16", start + Vector3.up * 0.1f, yaw) as VehicleJet;
            guest.ServerTeleport(jet.transform.position + jet.transform.right * -3f, 0f);
            yield return new WaitForSeconds(1.5f);
            guest.seat.ServerEnter(jet, 0);
            yield return Until(() => !jet.isLandedShown, 40f);
            Check(pilot, "convidado decola", !jet.isLandedShown && jet.OwnerClientId == guest.OwnerClientId, $"dono {jet.OwnerClientId}");
            yield return Until(() => jet.isLandedShown || !jet.isRunnable, 80f);
            yield return Until(() => jet.speed < 1f || !jet.isRunnable, 14f);
            Check(pilot, "convidado pousa guiado", jet.isRunnable && jet.isLandedShown && jet.health01 > 0.85f, $"vida {jet.health01:0.00}, a {Vector3.Dot(jet.transform.position - start, way):0} m do começo");
            yield return Until(() => !jet.isLandedShown, 40f);
            yield return Until(() => !jet.isRunnable, 60f);
            Check(pilot, "convidado mergulha em voo livre", !jet.isRunnable, $"vida {jet.health01:0.00}");
            End(pilot);
        }

        static IEnumerator JetGuest71(AutoPilot pilot, PlayerAgent player)
        {
            GameSettings.sessionSafeFlight = true;
            yield return Until(() => player.seat.isSeated && player.seat.vehicle is VehicleJet && player.seat.vehicle.simulates, 140f);
            var jet = player.seat.vehicle as VehicleJet;
            if (jet == null) yield break;
            Strip(out Vector3 start, out float yaw);
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            player.motor.Face(yaw, 2f);
            yield return Until(() => jet.spool > 0.95f, 6f);
            move = new Vector2(0f, 1f);
            yield return Until(() => jet.altitude > 50f, 20f);
            move = Vector2.zero;
            Vector3 gate = start - way * 420f + Vector3.up * 60f;
            float began = Time.time;
            while (jet.isRunnable && (gate - jet.transform.position).magnitude > 75f && Time.time - began < 40f)
            {
                Face(player, gate);
                yield return null;
            }
            Vector3 touch = start + way * 14f + Vector3.up;
            began = Time.time;
            while (jet.isRunnable && !jet.isLanded && Time.time - began < 45f)
            {
                if (Vector3.Dot(touch - jet.transform.position, way) > 30f) Face(player, touch);
                else player.motor.Face(yaw, 2f);
                yield return null;
            }
            yield return new WaitForSeconds(8f);
            GameSettings.sessionSafeFlight = false;
            player.motor.Face(jet.transform.eulerAngles.y, 2f);
            move = new Vector2(0f, 1f);
            yield return Until(() => jet.altitude > 60f, 20f);
            began = Time.time;
            while (jet != null && jet.isRunnable && Time.time - began < 20f)
            {
                player.motor.Face(jet.heading, 75f);
                yield return null;
            }
            Still();
        }
    }
}
