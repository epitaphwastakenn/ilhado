using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot7TERRA
    {
        static BuildPiece PieceOf(PieceKind kind, BuildTier tier)
        {
            foreach (BuildPiece piece in Game.data.buildCatalog.pieces)
            {
                if (piece != null && piece.kind == kind && piece.tier == tier) return piece;
            }
            return null;
        }

        static StructurePiece Put(PlayerAgent player, PieceKind kind, BuildTier tier, Vector3 position, float yaw = 0f)
        {
            BuildPiece piece = PieceOf(kind, tier);
            return piece == null ? null : Game.building.ServerSpawnFor(piece, position, Quaternion.Euler(0f, yaw, 0f), player);
        }

        static List<StructurePiece> Hut(PlayerAgent player, Vector3 center, BuildTier tier)
        {
            var pieces = new List<StructurePiece>();
            for (int x = 0; x < 2; x++)
            {
                for (int z = 0; z < 2; z++) pieces.Add(Put(player, PieceKind.Foundation, tier, center + new Vector3(x * 3f - 1.5f, 0.3f, z * 3f - 1.5f)));
            }
            for (int k = 0; k < 2; k++)
            {
                pieces.Add(Put(player, PieceKind.Wall, tier, center + new Vector3(k * 3f - 1.5f, 0.3f, -3f)));
                pieces.Add(Put(player, PieceKind.Wall, tier, center + new Vector3(k * 3f - 1.5f, 0.3f, 3f), 180f));
                pieces.Add(Put(player, PieceKind.Wall, tier, center + new Vector3(-3f, 0.3f, k * 3f - 1.5f), 90f));
                pieces.Add(Put(player, PieceKind.Wall, tier, center + new Vector3(3f, 0.3f, k * 3f - 1.5f), 270f));
            }
            pieces.RemoveAll(piece => piece == null);
            return pieces;
        }

        static float Life(List<StructurePiece> pieces) => pieces.Where(piece => piece != null && piece.isAlive).Sum(piece => piece.health.Value);

        static int Standing(List<StructurePiece> pieces) => pieces.Count(piece => piece != null && piece.isAlive);

        static IEnumerator Tank(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Noon();
            Vector3 spot = Meadow(130f, 420f, 14f);
            player.motor.Teleport(spot + Vector3.up * 0.4f + Vector3.left * 7f, 0f);
            yield return new WaitForSeconds(2.5f);
            var tank = Make("tanque", spot + Vector3.up * 0.4f, 0f, true) as VehicleTank;
            Check(pilot, "tanque existe", tank != null, tank != null ? tank.seats.Length + " lugares" : "sem prefab");
            if (tank == null)
            {
                End(pilot);
                yield break;
            }
            yield return new WaitForSeconds(1.2f);
            yield return Board(pilot, player, tank);
            Mesh before = tank.belts[0].sharedMesh;
            int changes = 0;
            move = Vector2.up;
            float start = Time.time;
            while (Time.time - start < 1.2f)
            {
                if (tank.belts[0].sharedMesh != before) changes++;
                before = tank.belts[0].sharedMesh;
                yield return null;
            }
            move = Vector2.zero;
            Check(pilot, "esteiras andam", changes > 5, changes + " trocas em 1,2 s");
            yield return new WaitForSeconds(1.5f);
            GameInput.SimulatePress(GameButton.Rotate);
            yield return new WaitForSeconds(0.8f);
            Check(pilot, "artilheiro do tanque", player.seat.index == 1, "lugar " + player.seat.index);
            float bearing = 60f;
            Vector3 way = Vector3.forward;
            Vector3 mark = Vector3.zero;
            for (int i = 0; i < 24; i++)
            {
                bearing = 60f + i * 15f;
                way = Quaternion.Euler(0f, bearing, 0f) * Vector3.ProjectOnPlane(tank.transform.forward, Vector3.up).normalized;
                mark = tank.transform.position + way * 34f;
                mark.y = Game.terrain.GetHeight(mark.x, mark.z);
                Vector3 breech = tank.transform.position + Vector3.up * 1.9f;
                if (!Physics.SphereCast(breech, 0.6f, (mark + way * 12f + Vector3.up * 1.4f - breech).normalized, out _, 48f, Layers.groundMask, QueryTriggerInteraction.Ignore)) break;
            }
            StructurePiece wall = Put(player, PieceKind.Wall, BuildTier.Stone, mark + Vector3.up * 0.2f, tank.transform.eulerAngles.y + bearing);
            Vehicle car = Make("carro", mark + way * 9f + Vector3.up * 1.2f, 0f, false);
            lookPoint = mark + Vector3.up * 1.4f;
            looking = true;
            yield return new WaitForSeconds(3.4f);
            VehicleTurret turret = tank.armament.turrets[0];
            Check(pilot, "canhao aponta", Vector3.Angle(turret.pivot.forward, lookPoint - turret.pivot.position) < 3f, "erro " + Vector3.Angle(turret.pivot.forward, lookPoint - turret.pivot.position).ToString("F2"));
            yield return Snap(pilot, "tanque_terceira");
            aiming = true;
            yield return new WaitForSeconds(0.7f);
            yield return Snap(pilot, "tanque_mira");
            aiming = false;
            yield return new WaitForSeconds(0.5f);
            float life = wall != null ? wall.health.Value : 0f;
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return null;
            yield return null;
            yield return new WaitForSeconds(0.05f);
            Vector3 side = Vector3.Cross(Vector3.up, way);
            yield return Photograph(pilot, player, "tanque_tiro", tank.transform.position + side * 9f + way * 5f + Vector3.up * 3f, tank.transform.position + way * 3f + Vector3.up * 1.6f, 60f);
            yield return new WaitForSeconds(1f);
            float after = wall != null && wall.isAlive ? wall.health.Value : 0f;
            Check(pilot, "obus na parede de pedra", tank.armament.rounds.Value[0] == 15 && after < life, "parede " + life.ToString("F0") + " -> " + after.ToString("F0") + ", cargas " + tank.armament.rounds.Value[0]);
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return new WaitForSeconds(0.5f);
            Check(pilot, "espera recarregar", tank.armament.rounds.Value[0] == 15, "cargas " + tank.armament.rounds.Value[0]);
            yield return new WaitForSeconds(3f);
            if (wall != null && wall.IsSpawned) wall.NetworkObject.Despawn(true);
            if (car != null) lookPoint = car.center;
            yield return new WaitForSeconds(1.6f);
            float hull = car != null ? car.health.Value : 0f;
            Vector3 from = turret.pivot.position;
            string seen = Physics.Raycast(from, lookPoint - from, out RaycastHit first, 80f, Layers.shootMask, QueryTriggerInteraction.Ignore) ? first.collider.name + " a " + first.distance.ToString("F0") + " m" : "nada";
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return new WaitForSeconds(1.4f);
            Check(pilot, "obus no carro", car == null || !car.isRunnable, "carro " + hull.ToString("F0") + " -> " + (car != null ? car.health.Value.ToString("F0") : "sumiu") + ", cargas " + tank.armament.rounds.Value[0] + ", na linha " + seen);
            looking = false;
            DamageSystem.Apply(tank, new DamageInfo(60f, tank.center, Vector3.forward, DamageSource.Bullet));
            pilot.Note("bala de 60 no tanque: sobra " + tank.health.Value.ToString("F0") + " de " + tank.maxHealth);
            player.vitals.godMode = false;
            float blood = player.vitals.health.Value;
            foreach (DamageSource source in new[] { DamageSource.Bullet, DamageSource.Explosion, DamageSource.Fire }) DamageSystem.Apply(player.vitals, new DamageInfo(20f, player.transform.position + Vector3.up, Vector3.forward, source));
            float within = player.vitals.health.Value;
            player.seat.ServerLeave(tank.CurrentPose());
            yield return new WaitForSeconds(0.6f);
            DamageSystem.Apply(player.vitals, new DamageInfo(20f, player.transform.position + Vector3.up, Vector3.forward, DamageSource.Bullet));
            float outside = player.vitals.health.Value;
            player.vitals.godMode = true;
            Check(pilot, "casco protege quem esta dentro", within >= blood && outside < within, "vida " + blood.ToString("F0") + ", dentro " + within.ToString("F0") + ", fora " + outside.ToString("F0"));
            Vehicle second = Make("tanque", tank.transform.position + tank.transform.right * -9f + Vector3.up * 0.6f, 0f, true);
            yield return new WaitForSeconds(1.2f);
            var shell = new DamageInfo(520f, second.center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, Game.items.IndexOf("obus_tanque"));
            float full = second.health.Value;
            DamageSystem.Apply(second, shell);
            DamageSystem.Explode(second.transform.TransformPoint(new Vector3(1.9f, 1f, 0f)), 6f, 260f, 0f, new DamageInfo(0f, second.center, Vector3.up, DamageSource.Explosion).WithAttacker(AttackerKind.Player, player.OwnerClientId, Game.items.IndexOf("obus_tanque")), false);
            float cost = full - second.health.Value;
            Check(pilot, "tanque contra tanque", cost > 400f && cost < 2100f, "um obus tira " + cost.ToString("F0") + " de " + full.ToString("F0") + ": " + Mathf.CeilToInt(full / Mathf.Max(1f, cost)) + " tiros");
            End(pilot);
        }

        static IEnumerator Rockets(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Noon();
            Vector3 spot = Meadow(130f, 380f, 14f);
            player.motor.Teleport(spot + Vector3.up * 0.4f + Vector3.left * 8f, 0f);
            yield return new WaitForSeconds(2.5f);
            var truck = Make("caminhao_misseis", spot + Vector3.up * 0.4f, 0f, false) as VehicleLauncher;
            Check(pilot, "lancador existe", truck != null, truck != null ? truck.seats.Length + " lugares" : "sem prefab");
            if (truck == null)
            {
                End(pilot);
                yield break;
            }
            Vector3 place = Vector3.zero;
            for (int i = 0; i < 200 && place == Vector3.zero; i++)
            {
                if (Game.terrain.TrySpawnPoint(spot, 150f, 260f, out Vector3 found) && StrikePlan.Blocked(found, 13f, "x") == null) place = found;
            }
            List<StructurePiece> hut = Hut(player, place, BuildTier.Stone);
            pilot.Note("base de " + hut.Count + " pecas de pedra a " + Vector3.Distance(spot, place).ToString("F0") + " m, vida " + Life(hut).ToString("F0"));
            yield return new WaitForSeconds(1.2f);
            yield return Board(pilot, player, truck, 1);
            Check(pilot, "operador sentado", player.seat.index == 1 && truck.armament.current != null, "lugar " + player.seat.index);
            DebugCheats.Give(player, "missil_tatico", 1);
            yield return new WaitForSeconds(0.5f);
            GameInput.SimulatePress(GameButton.Reload);
            yield return new WaitForSeconds(0.6f);
            Check(pilot, "carrega o missil", truck.armament.rounds.Value[0] == 1, "cargas " + truck.armament.rounds.Value[0] + ", aviso " + truck.WeaponBlock(0));
            Game.ui.map.BeginTargeting(truck);
            yield return new WaitForSeconds(1.2f);
            yield return Snap(pilot, "missil_mapa");
            Game.ui.map.ChooseTarget(truck.transform.position + Vector3.forward * 20f);
            yield return new WaitForSeconds(0.4f);
            Check(pilot, "recusa alvo perto", !truck.aimed.Value && Game.ui.map.isOpen, "alvo a 20 m");
            Game.ui.map.ChooseTarget(place);
            yield return new WaitForSeconds(0.2f);
            yield return Snap(pilot, "missil_mapa_alvo");
            yield return new WaitForSeconds(1f);
            Check(pilot, "marca o alvo", truck.aimed.Value && !Game.ui.map.isOpen, "aviso " + truck.WeaponBlock(0));
            yield return new WaitForSeconds(2f);
            yield return Snap(pilot, "missil_erguendo");
            float limit = Time.time + 9f;
            while (!truck.isErect && Time.time < limit) yield return null;
            Check(pilot, "ergue", truck.isErect && truck.WeaponBlock(0) == null, "braco a " + truck.armament.turrets[0].pitchNow.ToString("F0") + " graus");
            yield return Around(pilot, player, truck, "missil_erguido");
            GameInput.simulatedFireFrame = Time.frameCount;
            float fired = Time.time;
            yield return new WaitForSeconds(0.9f);
            Vector3 eye = truck.transform.TransformPoint(new Vector3(-13f, 3.2f, 6f));
            yield return Photograph(pilot, player, "missil_lancamento", eye, truck.transform.TransformPoint(new Vector3(0f, 5f, -4f)), 62f);
            VehicleMissile missile = Object.FindAnyObjectByType<VehicleMissile>();
            Check(pilot, "missil no ar", missile != null && truck.armament.rounds.Value[0] == 0, missile != null ? "altura " + (missile.transform.position.y - spot.y).ToString("F0") : "nao achei");
            yield return new WaitForSeconds(1.1f);
            if (missile != null) yield return Photograph(pilot, player, "missil_subindo", eye, missile.transform.position, 60f);
            player.seat.ServerLeave(truck.CurrentPose());
            yield return new WaitForSeconds(0.3f);
            Vector3 watch = place + (spot - place).normalized * 46f;
            watch.y = Game.terrain.GetHeight(watch.x, watch.z);
            player.motor.Teleport(watch + Vector3.up * 0.4f, 0f);
            Vector3 lastSeen = Vector3.zero;
            float life = Life(hut);
            int standing = Standing(hut);
            bool warned = false;
            while (missile != null && missile.IsSpawned && Time.time - fired < 25f)
            {
                lastSeen = missile.transform.position;
                if (!warned && Vector3.Distance(lastSeen, place) < 90f)
                {
                    warned = true;
                    yield return Photograph(pilot, player, "missil_caindo", watch + Vector3.up * 26f, (place + lastSeen) * 0.5f, 72f);
                }
                yield return null;
            }
            float flight = Time.time - fired;
            yield return new WaitForSeconds(0.12f);
            yield return Photograph(pilot, player, "missil_impacto", watch + Vector3.up * 26f, place + Vector3.up * 4f, 60f);
            yield return new WaitForSeconds(0.6f);
            yield return Photograph(pilot, player, "missil_impacto2", watch + Vector3.up * 26f, place + Vector3.up * 6f, 60f);
            yield return new WaitForSeconds(2.5f);
            Check(pilot, "acerta o alvo", Vector3.Distance(lastSeen, place) < 25f && flight > 6f, "voou " + flight.ToString("F1") + " s, ultimo ponto a " + Vector3.Distance(lastSeen, place).ToString("F1") + " m do alvo");
            Check(pilot, "derruba base de pedra", Standing(hut) < standing, standing + " pecas -> " + Standing(hut) + ", vida " + life.ToString("F0") + " -> " + Life(hut).ToString("F0"));
            yield return Photograph(pilot, player, "missil_depois", watch + Vector3.up * 26f, place + Vector3.up * 1f, 55f);
            Check(pilot, "baixa o braco", !truck.raised.Value && !truck.aimed.Value, "braco " + (truck.lift01 * 100f).ToString("F0") + "%");
            End(pilot);
        }
    }
}
