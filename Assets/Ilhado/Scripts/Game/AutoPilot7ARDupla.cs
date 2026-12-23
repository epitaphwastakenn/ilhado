using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot7AR
    {
        static Vector3 runway;
        static Vector3 along;
        static Vector3 across;

        static void Lay()
        {
            Strip(out runway, out float yaw);
            along = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            across = Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
        }

        static Vehicle Of(string kind, Vector3 near, float range)
        {
            foreach (Vehicle one in Vehicle.all) if (one != null && one.kind == kind && Vector3.Distance(one.transform.position, near) < range) return one;
            return null;
        }

        static WorldItem Rifle(float range)
        {
            foreach (WorldItem one in WorldItem.all) if (one != null && one.stack.Value.extra != 0 && Vector3.Distance(one.transform.position, runway) < range) return one;
            return null;
        }

        static IEnumerator EveningHost(AutoPilot pilot, PlayerAgent player)
        {
            Noon();
            AutoPilot5ST.FreezeEnemies();
            Lay();
            float yaw = Quaternion.LookRotation(along).eulerAngles.y;
            player.vitals.godMode = true;
            player.ServerTeleport(runway + along * 36f + across * 3f + Vector3.up * 0.3f, yaw);
            var heli = Make("heli_carga", runway + along * 16f + Vector3.up * 0.1f, yaw) as VehicleHeliCarga;
            Vehicle car = Make("carro", runway + along * 40f + Vector3.up * 0.1f, yaw + 40f);
            Vehicle tank = Make("tanque", runway + along * 70f + Vector3.up * 0.1f, yaw);
            Vehicle jet = Make("f18", runway + along * 104f + Vector3.up * 0.1f, yaw + 180f);
            yield return new WaitForSeconds(1.5f);
            player.ServerTeleport(car.transform.position + car.transform.right * -2.1f + Vector3.up * 0.2f, car.transform.eulerAngles.y + 90f);
            yield return new WaitForSeconds(0.8f);
            car.AskLock();
            yield return new WaitForSeconds(1f);
            uint extra = 0;
            ItemDefinition gun = Game.items.Find("fuzil_m4");
            foreach (string id in new[] { "mira_holografica", "supressor", "lanca_granadas" }) extra = Attachments.Install(gun, extra, Attachments.Find(id));
            WorldItem.ServerSpawn(Game.items.Create("fuzil_m4", 1, 30, extra), runway + along * 30f + across * 2f + Vector3.up * 0.6f);
            AutoPilot7TORNADO.Stage(runway + across * 220f, along, 34f, 0.02f);
            DebugCheats.Give(player, "lamina_azul", 1);
            yield return new WaitForSeconds(1f);
            player.inventory.ServerSelect(2);
            Check(pilot, "cenario", car.isLocked && tank != null && jet != null && heli != null, $"trancado={car.isLocked} na mao={(player.weapon.heldItem != null ? player.weapon.heldItem.id : "nada")}");
            PlayerAgent guest = null;
            yield return Until(() => (guest = Other(player)) != null, 170f);
            if (guest == null)
            {
                Check(pilot, "convidado", false, "nao entrou");
                End(pilot);
                yield break;
            }
            float seen = Time.realtimeSinceStartup;
            Vector3 ghost = guest.transform.position;
            float ground = Game.terrain.GetHeight(ghost.x, ghost.z);
            guest.vitals.ApplyDamage(new DamageInfo(60f, ghost, Vector3.up, DamageSource.Melee));
            float life = guest.vitals.health.Value;
            yield return Until(() => guest == null || guest.isIdentified, 170f);
            if (guest == null)
            {
                Check(pilot, "convidado", false, "caiu enquanto carregava");
                End(pilot);
                yield break;
            }
            float named = Time.realtimeSinceStartup;
            guest.ServerTeleport(runway + along * 27f + across * 2f + Vector3.up * 0.3f, yaw);
            yield return Until(() => Vector3.Distance(guest.transform.position, runway + along * 27f + across * 2f) < 3f, 60f);
            pilot.Note($"convidado: corpo sem dono {named - seen:0.0} s em {ghost:0} (chao {ground:0}), vida depois de apanhar carregando {life:0}, posicao obedece {Time.realtimeSinceStartup - named:0.0} s depois do nome");
            guest.vitals.godMode = true;
            yield return Until(() => guest.inventory.heldStack.extra != 0, 40f);
            Check(pilot, "convidado pegou o fuzil com pecas", guest.inventory.heldStack.extra == extra && guest.weapon.heldExtra == extra, $"extra {guest.inventory.heldStack.extra:X} de {extra:X}");
            yield return new WaitForSeconds(3f);
            pilot.DroneShot("dupla_anfitriao_ve", guest.transform.position + along * 3f + across * 1.6f + Vector3.up * 1.6f, guest.transform.position + Vector3.up * 1.1f, 50f, 400f);
            guest.ServerTeleport(car.transform.position + car.transform.right * -2.1f + Vector3.up * 0.2f, car.transform.eulerAngles.y + 90f);
            yield return new WaitForSeconds(5f);
            Check(pilot, "estranho nao entra no carro trancado", !guest.seat.isLinked, "sentado=" + guest.seat.isLinked);
            Game.groups.RequestInviteRpc(guest.OwnerClientId);
            yield return Until(() => Game.groups.AreAllies(player, guest), 15f);
            Check(pilot, "grupo", Game.groups.AreAllies(player, guest), "aliados");
            yield return Until(() => guest.seat.isDriver, 15f);
            Check(pilot, "amigo do grupo dirige o carro trancado", guest.seat.isDriver && guest.seat.vehicle == car && car.isLocked, "trancado=" + car.isLocked);
            yield return new WaitForSeconds(4f);
            float drove = car.speed;
            yield return Until(() => car.speed < 0.3f, 8f);
            pilot.Note($"convidado dirigiu a {drove:0.0} m/s");
            yield return Board(pilot, player, heli);
            yield return Until(() => heli.spool > 0.99f, 8f);
            yield return Hover(player, heli, car, 7.5f, 26f);
            yield return Until(() => heli.target == car, 4f);
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return Until(() => heli.cargo == car, 3f);
            Check(pilot, "sequestro do carro trancado", heli.cargo == car && car.isLocked && guest.seat.isSeated, $"carga={heli.cargo == car} trancado={car.isLocked} dentro={guest.seat.isSeated}");
            rise = true;
            yield return Until(() => heli.altitude > 24f, 12f);
            rise = false;
            yield return new WaitForSeconds(3f);
            sink = true;
            yield return Until(() => car.speed < 0.15f && heli.altitude < 9f, 25f);
            sink = false;
            yield return new WaitForSeconds(0.5f);
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return Until(() => heli.cargo == null, 3f);
            yield return new WaitForSeconds(1.5f);
            Check(pilot, "volante devolvido", heli.cargo == null && car.driver == guest && car.OwnerClientId == guest.OwnerClientId, $"vida do carro {car.health01:0.00}");
            rise = true;
            move = new Vector2(-1f, 0f);
            yield return new WaitForSeconds(4f);
            rise = false;
            move = Vector2.zero;
            player.seat.ServerLeave(heli.CurrentPose());
            yield return new WaitForSeconds(0.5f);
            if (heli.IsSpawned) heli.NetworkObject.Despawn(true);
            guest.seat.ServerLeave(car.CurrentPose());
            yield return new WaitForSeconds(0.8f);
            car.NetworkObject.Despawn(true);
            yield return Board(pilot, player, tank);
            guest.ServerTeleport(tank.transform.TransformPoint(new Vector3(-3f, 0.4f, 0f)), yaw);
            yield return new WaitForSeconds(1.2f);
            guest.seat.ServerEnter(tank, 1);
            int shells = tank.armament.rounds.Value[0];
            yield return Until(() => tank.armament.rounds.Value[0] < shells, 16f);
            Check(pilot, "convidado artilheiro do tanque", tank.armament.rounds.Value[0] < shells, $"obuses {shells} para {tank.armament.rounds.Value[0]}");
            player.seat.ServerLeave(tank.CurrentPose());
            guest.seat.ServerLeave(tank.CurrentPose());
            yield return new WaitForSeconds(0.8f);
            tank.NetworkObject.Despawn(true);
            DebugCheats.Give(guest, "mochila_paraquedas", 1);
            guest.ServerTeleport(jet.transform.position + jet.transform.right * -3f + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(2f);
            Check(pilot, "mochila com paraquedas", PlayerMotor.WearsParachute(guest), "nas costas");
            guest.vitals.godMode = false;
            guest.seat.ServerEnter(jet, 0);
            bool opened = false;
            float top = 0f;
            float began = Time.time;
            while (Time.time - began < 75f && guest != null && !(opened && !guest.motor.isGliding))
            {
                opened |= guest.motor.isGliding;
                top = Mathf.Max(top, guest.transform.position.y - Game.terrain.GetHeight(guest.transform.position.x, guest.transform.position.z));
                yield return null;
            }
            yield return new WaitForSeconds(2f);
            Check(pilot, "convidado voa, ejeta e pousa", opened && guest.isAlive, $"subiu {top:0} m, abriu={opened}, vida {guest.vitals.health.Value:0}");
            AutoPilot7TORNADO.Calm();
            yield return new WaitForSeconds(1f);
            Vector3 field = AutoPilot7TORNADO.Meadow(0.15f);
            AutoPilot7TORNADO.Stage(field, Vector3.right, 62f, 0.02f);
            guest.ServerTeleport(field + new Vector3(7f, 0.4f, 0f), 270f);
            player.ServerTeleport(field + new Vector3(-7f, 0.4f, 0f), 90f);
            float mine = 0f;
            float theirs = 0f;
            began = Time.time;
            while (Time.time - began < 18f)
            {
                mine = Mathf.Max(mine, player.transform.position.y - field.y);
                theirs = Mathf.Max(theirs, guest.transform.position.y - field.y);
                yield return null;
            }
            Check(pilot, "tornado joga os dois", mine > 6f && theirs > 6f && guest.isAlive, $"anfitriao {mine:0} m, convidado {theirs:0} m, vida do convidado {guest.vitals.health.Value:0}");
            AutoPilot7TORNADO.Calm();
            yield return new WaitForSeconds(4f);
            End(pilot);
        }

        static IEnumerator EveningGuest(AutoPilot pilot, PlayerAgent player)
        {
            Lay();
            yield return Snap(pilot, "d01_primeira_tela");
            yield return Until(() => Vector3.Distance(player.transform.position, runway + along * 27f) < 6f, 60f);
            yield return new WaitForSeconds(1f);
            PlayerAgent host = Other(player);
            Vehicle car = Of("carro", runway, 80f);
            Check(pilot, "quem entra depois ve tudo", car != null && car.isLocked && Rifle(60f) != null && Tornado.isLive && host != null && host.weapon.heldItem != null, $"carro={car != null} trancado={car != null && car.isLocked} fuzil={Rifle(60f) != null} tornado={Tornado.isLive} arma do amigo={(host != null && host.weapon.heldItem != null ? host.weapon.heldItem.id : "nada")}");
            Face(player, runway + along * 40f + Vector3.up);
            yield return new WaitForSeconds(0.6f);
            yield return Snap(pilot, "d02_chegada");
            Face(player, Tornado.foot + Vector3.up * 40f);
            yield return new WaitForSeconds(0.6f);
            yield return Snap(pilot, "d03_tornado");
            WorldItem rifle = Rifle(60f);
            if (rifle != null)
            {
                Face(player, rifle.transform.position);
                yield return new WaitForSeconds(1f);
                yield return Snap(pilot, "d04_fuzil_no_chao");
                rifle.Interact(player);
                yield return new WaitForSeconds(1.5f);
            }
            for (int slot = 1; slot <= 9 && player.weapon.heldExtra == 0; slot++)
            {
                player.inventory.RequestSelectRpc((byte)slot);
                yield return new WaitForSeconds(0.5f);
            }
            if (host != null) Face(player, host.transform.position + Vector3.up * 1.3f);
            yield return new WaitForSeconds(1.2f);
            yield return Snap(pilot, "d05_fuzil_na_mao");
            aiming = true;
            yield return new WaitForSeconds(0.8f);
            yield return Snap(pilot, "d06_mirando");
            aiming = false;
            yield return Until(() => car != null && Vector3.Distance(player.transform.position, car.transform.position) < 4f, 20f);
            yield return new WaitForSeconds(1f);
            if (car != null)
            {
                Face(player, car.center);
                yield return new WaitForSeconds(0.5f);
                yield return Snap(pilot, "d07_trancado");
                pilot.Note("aviso de estranho: " + car.GetPrompt(player));
                car.Interact(player);
            }
            yield return Until(() => Game.ui.hud.groupHints.shownInvite.Length > 0, 15f);
            yield return Snap(pilot, "d08_convite");
            GroupKeys.Simulate(true);
            yield return Until(() => Game.groups.AreAllies(player, host), 6f);
            yield return new WaitForSeconds(1f);
            if (car != null)
            {
                pilot.Note("aviso de amigo: " + car.GetPrompt(player));
                yield return Snap(pilot, "d09_amigo");
                car.Interact(player);
            }
            yield return Until(() => player.seat.isDriver, 5f);
            Check(pilot, "dirijo o carro do grupo", player.seat.isDriver, "banco " + player.seat.index);
            yield return Until(() => car == null || car.simulates, 4f);
            move = new Vector2(0f, 0.5f);
            yield return new WaitForSeconds(1.6f);
            yield return Snap(pilot, "d10_dirigindo");
            move = new Vector2(0f, -1f);
            yield return Until(() => car == null || car.speed < 0.6f, 4f);
            move = Vector2.zero;
            yield return Until(() => car == null || car.isTowed, 60f);
            yield return new WaitForSeconds(4f);
            yield return Snap(pilot, "d11_sequestrado");
            if (car != null) pilot.DroneShot("d12_corda", car.center + along * 16f + across * 14f + Vector3.up * 4f, car.center + Vector3.up * 3f, 55f, 900f);
            yield return Until(() => player.seat.isSeated && player.seat.vehicle.kind == "tanque", 90f);
            yield return new WaitForSeconds(2f);
            Vector3 mark = runway + along * 135f + Vector3.up * 1.5f;
            for (float t = 0f; t < 3f; t += Time.deltaTime)
            {
                Face(player, mark);
                yield return null;
            }
            yield return Snap(pilot, "d13_artilheiro");
            aiming = true;
            yield return new WaitForSeconds(0.8f);
            yield return Snap(pilot, "d14_luneta");
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return new WaitForSeconds(0.25f);
            yield return Snap(pilot, "d15_tiro");
            aiming = false;
            yield return Until(() => player.seat.isSeated && player.seat.vehicle is VehicleJet, 30f);
            var jet = player.seat.vehicle as VehicleJet;
            if (jet == null)
            {
                Check(pilot, "caca", false, "nao sentou");
                yield break;
            }
            yield return Until(() => jet.simulates && jet.spool > 0.95f, 12f);
            player.motor.Face(jet.transform.eulerAngles.y, 2f);
            move = new Vector2(0f, 1f);
            yield return Until(() => !jet.isLanded, 12f);
            player.motor.Face(jet.transform.eulerAngles.y, -14f);
            yield return Until(() => jet.altitude > 90f, 16f);
            yield return Snap(pilot, "d16_voando");
            move = Vector2.zero;
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(0.8f);
            yield return Snap(pilot, "d17_aviso_ejetar");
            GameInput.SimulatePress(GameButton.Interact);
            yield return Until(() => !player.seat.isLinked && player.motor.canOpenCanopy, 12f);
            yield return Snap(pilot, "d18_caindo");
            GameInput.SimulatePress(GameButton.Jump);
            yield return new WaitForSeconds(1.5f);
            Check(pilot, "paraquedas aberto", player.motor.isGliding, "planando");
            yield return Snap(pilot, "d19_planando");
            sink = false;
            move = new Vector2(0f, 1f);
            yield return Until(() => !player.motor.isGliding, 45f);
            move = Vector2.zero;
            yield return Snap(pilot, "d20_pouso");
            yield return Until(() => player.motor.isWhirling || player.motor.isTossed, 30f);
            yield return Snap(pilot, "d21_no_tornado");
            for (int i = 0; i < 4; i++)
            {
                yield return new WaitForSeconds(1.2f);
                yield return Snap(pilot, "d22_giro_" + i);
            }
            yield return Until(() => !player.motor.isWhirling && !player.motor.isTossed, 12f);
            Check(pilot, "vivo depois do tornado", player.isAlive, $"vida {player.vitals.health.Value:0}");
            pilot.Note("DUPLA convidado OK=" + passed + " FALHA=" + failed);
        }
    }
}
