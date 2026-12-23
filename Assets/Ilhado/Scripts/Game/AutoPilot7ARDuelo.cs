using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot7AR
    {
        static IEnumerator Arm(PlayerAgent player, string id, int ammo)
        {
            player.inventory.ServerClear();
            yield return null;
            DebugCheats.Give(player, id, 1);
            ItemDefinition item = Game.items.Find(id);
            if (ammo > 0 && item.weapon.ammoItem != null) DebugCheats.Give(player, item.weapon.ammoItem.id, ammo);
            yield return new WaitForSeconds(0.3f);
            for (int slot = 1; slot <= 9; slot++)
            {
                if (player.inventory.heldStack.definition == item) break;
                player.inventory.ServerSelect(slot);
                yield return new WaitForSeconds(0.15f);
            }
        }

        static IEnumerator DuelHost(AutoPilot pilot, PlayerAgent player)
        {
            Noon();
            AutoPilot5ST.FreezeEnemies();
            Lay();
            float yaw = Quaternion.LookRotation(along).eulerAngles.y;
            player.vitals.godMode = true;
            Vector3 middle = runway + along * 40f;
            player.ServerTeleport(middle + Vector3.up * 0.3f, yaw + 180f);
            PlayerAgent guest = null;
            yield return Until(() => (guest = Other(player)) != null && guest.isIdentified, 230f);
            if (guest == null)
            {
                Check(pilot, "convidado", false, "nao entrou");
                End(pilot);
                yield break;
            }
            player.vitals.spawnProtection = 0f;
            guest.vitals.spawnProtection = 0f;
            yield return Arm(player, "revolver", 24);
            player.inventory.ServerSetHeldData(0);
            guest.ServerTeleport(middle - along * 2.4f + Vector3.up * 0.3f, yaw);
            float named = Time.realtimeSinceStartup;
            yield return Until(() => Vector3.Distance(guest.transform.position, middle - along * 2.4f) < 1.5f, 60f);
            pilot.Note($"posicao do convidado obedece em {Time.realtimeSinceStartup - named:0.0} s");
            yield return new WaitForSeconds(5f);
            GameInput.SimulatePress(GameButton.Reload);
            yield return new WaitForSeconds(4f);
            Check(pilot, "revolver recarregou", player.weapon.ammoInMagazine == 6, player.weapon.ammoInMagazine + " de 6");
            yield return Arm(player, "lamina_azul", 0);
            yield return Arm(guest, "lamina_verde", 0);
            Game.world.SetPvp(true);
            player.motor.Face(yaw + 180f, 0f);
            aiming = true;
            yield return new WaitForSeconds(3f);
            player.vitals.godMode = false;
            player.vitals.ServerReviveFull();
            float life = player.vitals.health.Value;
            int swings = guest.weapon.act.serial;
            yield return new WaitForSeconds(5f);
            Check(pilot, "golpes do convidado na guarda", guest.weapon.act.serial > swings, $"golpes {guest.weapon.act.serial - swings}, vida {life:0} para {player.vitals.health.Value:0}");
            aiming = false;
            player.vitals.godMode = true;
            yield return new WaitForSeconds(1f);
            guest.vitals.ServerReviveFull();
            float theirs = guest.vitals.health.Value;
            for (int i = 0; i < 4; i++)
            {
                firing = true;
                GameInput.simulatedFireFrame = Time.frameCount;
                yield return new WaitForSeconds(0.12f);
                firing = false;
                yield return new WaitForSeconds(0.55f);
            }
            Check(pilot, "minha espada fere o convidado", guest.vitals.health.Value < theirs, $"vida {theirs:0} para {guest.vitals.health.Value:0}");
            guest.vitals.ServerReviveFull();
            guest.vitals.godMode = true;
            StructurePiece wall = null;
            BuildPiece piece = Game.building.catalog.Find("parede_pedra");
            if (piece != null) wall = Game.building.ServerSpawnFor(piece, middle + along * 4f, Quaternion.Euler(0f, yaw, 0f), player);
            player.ServerTeleport(middle + along * 8f + Vector3.up * 0.3f, yaw + 180f);
            yield return new WaitForSeconds(1.5f);
            player.vitals.baseMaxHealth = 1000f;
            player.vitals.godMode = false;
            player.vitals.ServerReviveFull();

            life = player.vitals.health.Value;
            float stone = wall != null ? wall.health.Value : 0f;
            yield return Arm(guest, "railgun", 10);
            yield return Until(() => player.vitals.health.Value < life - 20f, 16f);
            Check(pilot, "railgun do convidado atravessa a parede", wall != null && player.vitals.health.Value < life - 20f && Mathf.Approximately(wall.health.Value, stone), $"vida {life:0} para {player.vitals.health.Value:0}, parede {stone:0} para {(wall != null ? wall.health.Value : -1f):0}");
            player.vitals.godMode = true;
            Game.groups.RequestInviteRpc(guest.OwnerClientId);
            yield return Until(() => Game.groups.AreAllies(player, guest), 15f);
            ChallengeAltar altar = ChallengeAltar.all[0];
            Vector3 spot = altar.transform.position + altar.transform.forward * 14f;
            spot.y = Game.terrain.GetHeight(spot.x, spot.z) + 0.3f;
            yield return Arm(player, "fuzil_ak", 120);
            yield return Arm(guest, "fuzil_m4", 120);
            player.ServerTeleport(spot + altar.transform.right * 3f, 0f);
            guest.ServerTeleport(spot - altar.transform.right * 3f, 0f);
            yield return new WaitForSeconds(3f);
            AltarSystem.instance.ServerActivate(altar, player);
            yield return new WaitForSeconds(24f);
            guest.ServerTeleport(runway + along * 28f + Vector3.up * 0.3f, yaw);
            player.ServerTeleport(runway + along * 28f + across * 6f + Vector3.up * 0.3f, yaw);
            yield return new WaitForSeconds(2f);
            Vehicle car = Make("carro", runway + along * 34f + Vector3.up * 0.1f, yaw);
            yield return new WaitForSeconds(1f);
            guest.seat.ServerEnter(car, 0);
            yield return Until(() => car.speed > 5f, 12f);
            float pace = car.speed;
            yield return Until(() => guest == null || !guest.IsSpawned, 25f);
            yield return new WaitForSeconds(3f);
            Check(pilot, "convidado cai dirigindo", car != null && car.IsSpawned && car.isRunnable && car.driver == null && car.IsOwnedByServer, $"ia a {pace:0.0} m/s, agora {car.speed:0.0}, jogadores {Game.players.Count}");
            End(pilot);
        }

        static IEnumerator DuelGuest(AutoPilot pilot, PlayerAgent player)
        {
            Lay();
            Vector3 middle = runway + along * 40f;
            PlayerAgent host = null;
            yield return Until(() => (host = Other(player)) != null && Vector3.Distance(player.transform.position, middle) < 6f, 90f);
            if (host == null) yield break;
            int loads = 0;
            host.weapon.reloadShown += order => loads++;
            Face(player, host.transform.position + Vector3.up * 1.25f);
            yield return Until(() => loads > 0, 20f);
            for (int i = 0; i < 4; i++)
            {
                yield return new WaitForSeconds(i == 0 ? 0.45f : 0.6f);
                yield return Snap(pilot, "e01_revolver_" + i);
            }
            Check(pilot, "vejo o revolver recarregar", loads > 0, "recargas " + loads);
            yield return Until(() => player.weapon.heldItem != null && player.weapon.heldItem.id == "lamina_verde", 15f);
            yield return new WaitForSeconds(1.4f);
            move = new Vector2(0f, 1f);
            yield return Until(() => Vector3.Distance(player.transform.position, host.transform.position) < 1.9f, 3f);
            move = Vector2.zero;
            for (int i = 0; i < 7; i++)
            {
                Face(player, host.transform.position + Vector3.up * 1.25f);
                firing = true;
                GameInput.simulatedFireFrame = Time.frameCount;
                yield return new WaitForSeconds(0.1f);
                firing = false;
                yield return new WaitForSeconds(0.12f);
                if (i < 4) yield return Snap(pilot, "e02_espadas_" + i);
                yield return new WaitForSeconds(0.45f);
            }
            for (int i = 0; i < 4; i++)
            {
                yield return Snap(pilot, "e03_golpe_do_amigo_" + i);
                yield return new WaitForSeconds(0.55f);
            }
            yield return Until(() => player.weapon.heldItem != null && player.weapon.heldItem.id == "railgun", 25f);
            yield return new WaitForSeconds(1f);
            for (int i = 0; i < 3 && player.weapon.heldItem != null && player.weapon.heldItem.id == "railgun"; i++)
            {
                Face(player, host.transform.position + Vector3.up * 1.2f);
                firing = true;
                GameInput.simulatedFireFrame = Time.frameCount;
                yield return new WaitForSeconds(1.3f);
                firing = false;
                yield return null;
                yield return Snap(pilot, "e04_railgun_" + i);
                yield return new WaitForSeconds(2.2f);
            }
            yield return Until(() => Game.ui.hud.groupHints.shownInvite.Length > 0, 15f);
            GroupKeys.Simulate(true);
            yield return Until(() => ChallengeAltar.Near(player.transform.position, 25f), 25f);
            yield return Until(() => ChallengeAltar.all[0].phase != AltarState.Idle, 12f);
            for (int i = 0; i < 5; i++)
            {
                yield return new WaitForSeconds(4f);
                Face(player, ChallengeAltar.all[0].transform.position + Vector3.up * 2f);
                yield return new WaitForSeconds(0.3f);
                yield return Snap(pilot, "e05_altar_" + i);
            }
            yield return Until(() => player.seat.isDriver, 30f);
            yield return new WaitForSeconds(1f);
            move = new Vector2(0f, 1f);
            yield return new WaitForSeconds(3f);
            pilot.Note("DUELO convidado OK=" + passed + " FALHA=" + failed);
            pilot.Leave();
        }
    }
}
