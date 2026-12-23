using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6LUZ
    {
        static IEnumerator GuestHands(Sentry sentry, Generator generator)
        {
            for (float left = 25f; left > 0f && (player.groupId.Value != 77 || Game.world.pvp.Value); left -= 0.2f) yield return new WaitForSeconds(0.2f);
            yield return Arrive(generator.transform.position + generator.transform.forward * 1.8f + Vector3.up * 0.05f, generator.piece.center);
            string prompt = player.interactor.currentPrompt;
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(1.2f);
            Check(!generator.running.Value && sentry.state == SentryState.NoPower, $"convidado do grupo desliga o gerador e a sentinela para: \"{prompt}\" {sentry.state}");
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(1.2f);
            Check(generator.running.Value, "convidado liga o gerador de novo");
            yield return Arrive(sentry.transform.position - sentry.transform.forward * 1.7f + Vector3.up * 0.05f, sentry.piece.center + Vector3.up * 0.2f);
            prompt = player.interactor.currentPrompt;
            for (int i = 0; i < 2; i++)
            {
                GameInput.SimulateHold(GameButton.Interact, true);
                GameInput.SimulatePress(GameButton.Interact);
                yield return new WaitForSeconds(0.8f);
                GameInput.SimulateHold(GameButton.Interact, false);
                yield return new WaitForSeconds(0.8f);
                Check(sentry.enabledByOwner.Value == (i == 1), $"convidado segura E: ligada={sentry.enabledByOwner.Value}, \"{prompt}\"");
            }
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(1.2f);
            Check(ContainerBase.current == sentry.piece.storage && !sentry.piece.storage.isEmpty, "convidado abre a sentinela e vê a arma dentro");
            if (Game.ui != null) Game.ui.CloseAll();
            yield return new WaitForSeconds(0.5f);
            StructurePiece wire = null;
            foreach (StructurePiece piece in Game.building.structures) if (piece.device is BarbedWire) wire = piece;
            if (wire == null)
            {
                Check(false, "convidado não vê o arame");
                yield break;
            }
            Vector3 start = wire.transform.position - wire.transform.forward * 0.9f + Vector3.up * 0.05f;
            yield return Arrive(start, start + wire.transform.forward * 5f);
            float life = player.vitals.health.Value;
            float inside = 0f;
            float time = 0f;
            Vector3 before = player.transform.position;
            while (time < 2.4f)
            {
                GameInput.simulatedMove = Vector2.up;
                time += Time.deltaTime;
                if (time < 1f) inside = Vector3.Distance(player.transform.position, before) / Mathf.Max(0.1f, time);
                yield return null;
            }
            GameInput.simulatedMove = Vector2.zero;
            yield return new WaitForSeconds(0.5f);
            Check(player.vitals.health.Value < life && inside < 3.2f, $"arame segura e corta o convidado: vida {life:0} -> {player.vitals.health.Value:0}, passo {inside:0.0} m/s");
        }

        static bool NearPlace(Vector3 place)
        {
            if (Game.pois == null) return false;
            foreach (var poi in Game.pois.pois)
            {
                if (Vector3.ProjectOnPlane(poi.position - place, Vector3.up).magnitude < poi.radius + 28f) return true;
            }
            return Physics.CheckSphere(place + Vector3.up, 9f, Layers.structureMask | Layers.vehicleMask);
        }

        static Vector3 FortSite()
        {
            Vector3 best = AutoPilot4G.TestSite();
            float least = float.MaxValue;
            for (int n = 0; n < 900; n++)
            {
                float turn = n * 2.39996f;
                Vector3 place = Ground(new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn)) * (14f * Mathf.Sqrt(n)));
                if (!Game.terrain.IsLand(place.x, place.z) || Game.terrain.IsCaveFootprint(place.x, place.z) || NearPlace(place)) continue;
                float slope = 0f;
                for (int i = 0; i < 16; i++)
                {
                    Vector3 around = Ground(place + Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward * (i < 8 ? 7f : 13f));
                    slope = Mathf.Max(slope, Mathf.Abs(around.y - place.y));
                }
                if (slope >= least) continue;
                least = slope;
                best = place;
            }
            Game.resources.ServerFellRadius(best, 20f, 200);
            best.y = Level(best, 6f) + 0.14f;
            pilot.Note($"terreno do teste em {best:0}, desnível {least:0.0} m");
            return best;
        }

        static IEnumerator ProveTops(Vector3 site)
        {
            StructurePiece slant = Raise("parede_diagonal_pedra", site + new Vector3(4.5f, 0f, -1.5f), 45f);
            StructurePiece low = Raise("meia_parede_pedra", site + new Vector3(1.5f, 0f, 6f), 0f);
            yield return new WaitForSeconds(0.5f);
            foreach (StructurePiece wall in new[] { slant, low })
            {
                float top = wall.boundsCenter.y + wall.boundsSize.y * 0.5f;
                Vector3 back = Vector3.ProjectOnPlane(site - wall.transform.position, Vector3.up).normalized;
                Vector3 mark = wall.transform.position + Vector3.up * top;
                yield return Arrive(wall.transform.position + back * 2.8f + Vector3.up * 0.05f, mark);
                StructurePiece crown = Fort("arame_farpado", player.eyePosition, mark, 0f, "topo_" + wall.pieceId);
                yield return new WaitForSeconds(0.4f);
                if (crown == null) continue;
                bool shown = ((BarbedWire)crown.device).onWall.Value && crown.GetComponent<WireShape>().onWall.activeSelf;
                Check(shown && Mathf.Abs(crown.transform.position.y - mark.y) < 0.25f && Mathf.Abs(crown.transform.localScale.x * BarbedWire.length - wall.boundsSize.x) < 0.35f, $"arame em cima de {wall.pieceId}: altura {crown.transform.position.y - mark.y:0.00}, largura {crown.transform.localScale.x * BarbedWire.length:0.0} de {wall.boundsSize.x:0.0}");
                if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null) Take("topo_" + wall.pieceId, mark + back * 3.4f + Vector3.up * 1.1f, mark + Vector3.up * 0.1f, 55f);
                if (wall != low) continue;
                wall.ServerDestroy(false);
                yield return new WaitForSeconds(1.6f);
                Check(crown == null || !crown.isAlive, "derrubar o muro derruba o arame que estava em cima");
            }
            forts["topo_" + slant.pieceId].ServerDestroy(false);
            slant.ServerDestroy(false);
            yield return new WaitForSeconds(0.6f);
        }

        static IEnumerator ProveCrush(Vector3 site)
        {
            Vector3 lane = Ground(site + new Vector3(0f, 0f, -14f));
            StructurePiece wire = Raise("arame_farpado", lane, 0f);
            yield return new WaitForSeconds(0.8f);
            float whole = wire.health.Value;
            Vector3 start = Ground(lane + new Vector3(0f, 0f, -7f)) + Vector3.up * 0.4f;
            Vehicle car = VehicleSystem.instance.Spawn("jipe", start, Quaternion.identity, Swatch.ClothRed);
            if (car == null)
            {
                Check(false, "jipe não nasceu");
                yield break;
            }
            car.ServerSetup(car.maxHealth, car.tankLiters);
            yield return new WaitForSeconds(0.5f);
            Check(wire != null && wire.isAlive && wire.health.Value >= whole, "carro parado perto não estraga o arame");
            car.ServerPlace(start, Quaternion.identity, Vector3.forward * 11f);
            float fastest = 0f;
            for (float left = 2.5f; left > 0f && wire != null && wire.isAlive; left -= Time.deltaTime)
            {
                fastest = Mathf.Max(fastest, car.speed);
                yield return null;
            }
            Check(wire == null || !wire.isAlive, $"carro a {fastest:0} m/s esmaga o arame");
            yield return new WaitForSeconds(0.5f);
            if (car != null && car.IsSpawned) car.NetworkObject.Despawn(true);
            if (wire != null && wire.isAlive) wire.ServerDestroy(false);
        }

        static IEnumerator ProveHold(StructurePiece piece, Sentry sentry)
        {
            bool before = sentry.enabledByOwner.Value;
            GameInput.SimulateHold(GameButton.Interact, true);
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(0.9f);
            GameInput.SimulateHold(GameButton.Interact, false);
            yield return new WaitForSeconds(0.4f);
            Check(sentry.enabledByOwner.Value != before && ContainerBase.current == null, $"segurar E troca ligada para {sentry.enabledByOwner.Value} sem abrir a caixa");
            sentry.enabledByOwner.Value = true;
            yield return new WaitForSeconds(0.4f);
        }

        static IEnumerator ProveRaid(StructurePiece piece)
        {
            bool pvp = Game.world.pvp.Value;
            var owner = piece.ownerName.Value;
            int group = piece.groupId.Value;
            Game.world.pvp.Value = true;
            piece.ownerName.Value = BuildingSystem.ToFixed32("Rival");
            piece.groupId.Value = 91;
            foreach (string tool in new[] { "machado", "espada_longa" })
            {
                if (Game.items.Find(tool) == null) continue;
                yield return Hold(tool);
                yield return Arrive(piece.transform.position - piece.transform.forward * 1.3f + Vector3.up * 0.05f, piece.center);
                float before = piece.health.Value;
                for (int i = 0; i < 3; i++)
                {
                    GameInput.simulatedFire = true;
                    GameInput.simulatedFireFrame = Time.frameCount;
                    yield return new WaitForSeconds(0.12f);
                    GameInput.simulatedFire = false;
                    yield return new WaitForSeconds(0.9f);
                }
                Check(piece.health.Value < before - 10f, $"{tool} de rival quebra a sentinela: {before:0} -> {piece.health.Value:0}");
            }
            player.inventory.RequestSelectRpc(0);
            Game.world.pvp.Value = pvp;
            piece.ownerName.Value = owner;
            piece.groupId.Value = group;
            piece.health.Value = piece.fullHealth;
            yield return new WaitForSeconds(0.5f);
        }

        static IEnumerator ProveBoss(Vector3 site, StructurePiece piece)
        {
            var sentry = (Sentry)piece.device;
            Vector3 place = Ground(piece.transform.position + piece.transform.forward * 16f);
            BossBase boss = Game.bosses.ServerSpawnDebug(string.Empty, place);
            if (boss == null)
            {
                Check(false, "chefe não nasceu");
                yield break;
            }
            float full = -1f;
            float time = 0f;
            bool hurt = false;
            while (time < 22f && !hurt && boss != null && piece != null && piece.isAlive)
            {
                time += Time.deltaTime;
                if (full < 0f && boss.introProgress >= 0.7f) full = boss.health.Value;
                hurt = full > 0f && boss.health.Value < full - 1f;
                yield return null;
            }
            Check(hurt, $"sentinela atira no chefe {boss.name} depois da entrada: {full:0} -> {boss.health.Value:0} em {time:0.0} s, {sentry.state}");
            boss.NetworkObject.Despawn(true);
            yield return new WaitForSeconds(0.5f);
        }

        static IEnumerator DefenseReturn()
        {
            AutoPilot5ST.FreezeEnemies();
            yield return Night(false);
            int wires = 0;
            int tops = 0;
            Sentry sentry = null;
            Generator generator = null;
            ShotgunTrap trap = null;
            foreach (StructurePiece piece in Game.building.structures)
            {
                if (piece.device is BarbedWire wire)
                {
                    wires++;
                    if (wire.onWall.Value) tops++;
                }
                if (piece.device is Sentry turret) sentry = turret;
                if (piece.device is Generator engine) generator = engine;
                if (piece.device is ShotgunTrap gun) trap = gun;
            }
            Check(wires >= 4 && tops >= 2, $"mundo reaberto: {wires} arames, {tops} em cima de muro");
            Check(generator != null && generator.isRunning, $"gerador reaberto ligado com {(generator != null ? generator.fuel.Value : 0f):0.0} L");
            Check(sentry != null && sentry.shownGun.Value.definition != null && sentry.state >= SentryState.Watching, $"sentinela reaberta: {(sentry != null ? sentry.state.ToString() : "nenhuma")}, {(sentry != null ? sentry.shownRounds.Value : 0)} tiros");
            Check(trap != null && trap.rounds.Value == 5, $"armadilha reaberta com {(trap != null ? trap.rounds.Value : 0)} cartuchos");
            if (sentry == null) yield break;
            Vector3 middle = sentry.transform.position;
            yield return Stand(Ground(middle + new Vector3(3f, 0f, -6f)) + Vector3.up * 0.05f, middle);
            Take("volta_conjunto", middle + new Vector3(6f, 3.4f, -8.5f), middle + new Vector3(-2.6f, 0.9f, 0f), 52f);
            Take("volta_sentinela", sentry.piece.center + new Vector3(1.3f, 0.8f, -1.7f), sentry.piece.center, 48f);
        }

        static IEnumerator ProveRider(PlayerAgent guest, Sentry sentry, Vector3 mark)
        {
            if (!guest.isAlive) Game.session.RespawnPlayer(guest, false);
            yield return new WaitForSeconds(1f);
            guest.vitals.ServerReviveFull();
            Vehicle car = VehicleSystem.instance.Spawn("jipe", Ground(mark + new Vector3(0f, 0f, 7f)) + Vector3.up * 0.3f, Quaternion.Euler(0f, 90f, 0f), Swatch.ClothRed);
            car.ServerSetup(car.maxHealth, car.tankLiters);
            yield return new WaitForSeconds(1f);
            float body = car.health.Value;
            yield return new WaitForSeconds(1.5f);
            Check(car.health.Value >= body && sentry.state == SentryState.Watching, $"sentinela não gasta tiro em carro vazio: {sentry.state}");
            guest.seat.ServerEnter(car, 0);
            for (float left = 3f; left > 0f && !guest.seat.isSeated; left -= Time.deltaTime) yield return null;
            Game.world.pvp.Value = true;
            float life = guest.vitals.health.Value;
            float time = 0f;
            while (time < 9f && car.health.Value >= body && guest.vitals.health.Value >= life)
            {
                time += Time.deltaTime;
                yield return null;
            }
            Check(guest.seat.isSeated && (car.health.Value < body || guest.vitals.health.Value < life), $"atira em inimigo dentro do carro em {time:0.0} s: sentado={guest.seat.isSeated}, carro {body:0} -> {car.health.Value:0}, vida {life:0} -> {guest.vitals.health.Value:0}, {sentry.state}");
            Game.world.pvp.Value = false;
            car.NetworkObject.Despawn(true);
            yield return new WaitForSeconds(1.5f);
        }

        static IEnumerator DefenseHands()
        {
            AutoPilot5ST.FreezeEnemies();
            yield return Night(false);
            Vector3 site = FortSite();
            Vector3 feet = Ground(site) + Vector3.up * 0.05f;
            Vector3 mark = Ground(site + new Vector3(0f, 0f, -3f));
            foreach (string id in new[] { "gerador", "sentinela", "armadilha_escopeta", "arame_farpado" })
            {
                player.inventory.ServerClear();
                yield return Hold(id);
                yield return Arrive(feet, mark);
                pilot.Shot("mao_" + id);
                yield return null;
                yield return null;
                player.cameraRig.SetThirdPerson(true);
                yield return new WaitForSeconds(0.7f);
                Vector3 chest = player.transform.position + Vector3.up * 1.05f;
                Take("corpo_" + id + "_a", chest + new Vector3(1.5f, 0.25f, -1.3f), chest, 45f);
                Take("corpo_" + id + "_b", chest + new Vector3(-1.4f, 0.25f, -1.4f), chest, 45f);
                player.cameraRig.SetThirdPerson(false);
                yield return new WaitForSeconds(0.5f);
            }
        }
    }
}
