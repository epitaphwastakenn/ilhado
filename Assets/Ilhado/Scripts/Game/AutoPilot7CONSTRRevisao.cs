using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot7CONSTR
    {
        static readonly PieceKind[] newKinds = { PieceKind.HalfWall, PieceKind.DiagonalWall, PieceKind.Ramp, PieceKind.DiagonalFloor, PieceKind.DiagonalFoundation };

        static IEnumerator Review()
        {
            yield return Prepare();
            if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            Clock(0.4f);
            yield return Wires();
            yield return Grass();
            yield return Strikes();
            yield return Trampled();
            yield return Evening();
        }

        static IEnumerator Wires()
        {
            ClearAll();
            Spawn("fundacao_madeira", site, 0f);
            Spawn("parede_madeira", At(-half, 0f, 0f), 90f);
            StructurePiece low = Spawn("meia_parede_madeira", At(0f, 0f, half), 0f);
            StructurePiece onLow = Spawn(Defenses.wireId, At(0f, BuildingSystem.parapetTop, half), 0f);
            StructurePiece onTall = Spawn(Defenses.wireId, At(-half, storey - 0.02f, 0f), 90f);
            yield return Wait(1f);
            Check("arame preso na mureta e na parede", low.standsLow && Game.building.HasSupport(onLow) && Game.building.HasSupport(onTall));
            pilot.DroneShot("arame_na_mureta", At(-2.6f, 2.6f, 4.8f), At(-0.4f, 1.4f, 0.6f), 60f, 300f);
            Refuse("meia parede em cima do arame da mureta", "meia_parede_madeira", At(0f, rise, half), 0f);
            Refuse("piso atravessando o arame da mureta", "piso_madeira", At(0f, rise, 0f), 0f);
            Refuse("parede em cima do arame da parede", "parede_madeira", At(-half, storey, 0f), 90f);
            Refuse("rampa de telhado em cima do arame", "rampa_madeira", At(0f, storey, 0f), 90f);
            Supply("madeira", 80);
            Check("piso ao lado do arame da parede continua valendo", Game.building.Validate(Piece("piso_madeira"), At(0f, storey, 0f), Quaternion.identity, player, out string reason), reason);
            onLow.ServerDestroy(false);
            yield return Wait(0.8f);
            Check("sem o arame a meia parede de cima entra", Game.building.Validate(Piece("meia_parede_madeira"), At(0f, rise, half), Quaternion.identity, player, out reason), reason);
        }

        static IEnumerator Grass()
        {
            ClearAll();
            yield return Wait(1f);
            pilot.DroneShot("grama_a_antes", At(-4.5f, 4.2f, -6f), At(1f, 0f, 0f), 58f, 300f);
            float ground = Game.terrain.GetHeight(site.x, site.z) - site.y + 0.3f;
            Spawn("fundacao_madeira", At(0f, ground, 0f), 0f);
            Spawn("fundacao_diagonal_madeira", At(cell, ground, 0f), 0f);
            Spawn("fundacao_diagonal_madeira", At(-cell, ground, 0f), 90f);
            Spawn("rampa_madeira", At(0f, ground - rise, -cell), 0f);
            yield return Wait(3f);
            pilot.DroneShot("grama_b_depois", At(-4.5f, 4.2f, -6f), At(1f, 0f, 0f), 58f, 300f);
            pilot.DroneShot("grama_c_perto", At(4.6f, 1.4f + ground, 2.6f), At(2.6f, ground, 0f), 60f, 300f);
            pilot.DroneShot("grama_d_rampa", At(-2.8f, 1.6f + ground, -5.4f), At(0f, ground - 0.4f, -2.6f), 60f, 300f);
        }

        static string Standing(out int hurt)
        {
            hurt = 0;
            string text = string.Empty;
            foreach (PieceKind kind in newKinds)
            {
                List<StructurePiece> all = Game.building.structures.Where(piece => piece != null && piece.kind == kind).ToList();
                int alive = all.Count(piece => piece.isAlive);
                int touched = all.Count(piece => piece.isAlive && piece.health01 < 0.999f);
                hurt += alive < totals[kind] || touched > 0 ? 1 : 0;
                text += $"{kind}: {alive} de {totals[kind]} de pé, {touched} feridas; ";
            }
            return text;
        }

        static readonly Dictionary<PieceKind, int> totals = new Dictionary<PieceKind, int>();

        static IEnumerator Village(string tier, int level)
        {
            ClearAll();
            yield return Wait(0.5f);
            Showcase(site, tier, level);
            totals.Clear();
            foreach (PieceKind kind in newKinds) totals[kind] = Game.building.structures.Count(piece => piece != null && piece.kind == kind);
            yield return Wait(0.5f);
        }

        static IEnumerator Strikes()
        {
            player.ServerTeleport(At(-60f, 3f, -60f), 0f);
            yield return Village("metal", 2);
            Vector3 target = site;
            target.y = Mathf.Max(Game.terrain.SurfaceHeight(target.x, target.z), Game.terrain.seaLevel);
            Object.FindAnyObjectByType<AirstrikeSystem>().ServerLaunch(player.OwnerClientId, player.transform.position, target);
            yield return Wait(StrikePlan.endTime + 1f);
            string text = Standing(out int hurt);
            Check("bombardeio fere as cinco formas", hurt == newKinds.Length, text);
            pilot.DroneShot("depois_do_bombardeio", At(4f, 7f, -14.5f), At(0f, 1.4f, 0f), 55f, 400f);
            yield return Village("metal", 2);
            OrbitalSystem.instance.ServerLaunch(player.OwnerClientId, target);
            yield return Wait(OrbitalPlan.endTime + 1f);
            text = Standing(out hurt);
            Check("canhão orbital fere as cinco formas", hurt == newKinds.Length, text);
        }

        static IEnumerator Trampled()
        {
            yield return Village("madeira", 0);
            StructurePiece bed = Spawn("cama", site, 0f);
            Vector3 start = At(0f, 0f, 26f);
            start.y = Game.terrain.GetHeight(start.x, start.z);
            BossBase boss = Game.bosses.ServerSpawnDebug(Game.world.map.bosses[0], start, start);
            if (boss == null || bed == null)
            {
                Check("chefe para pisar nas peças", false, "não nasceu");
                yield break;
            }
            yield return Wait(boss.introDuration + 1f);
            boss.ServerMarchNow();
            pilot.Note("chefe escolheu a base: " + boss.ServerRaid(bed));
            int hurt = 0;
            string text = string.Empty;
            for (int i = 0; i < 80 && hurt < newKinds.Length; i++)
            {
                yield return Wait(0.5f);
                text = Standing(out hurt);
                if (i == 24) pilot.DroneShot("chefe_na_base", At(11f, 8f, -15f), At(0f, 2f, 3f), 62f, 400f);
            }
            Check("chefe derruba ou fere as cinco formas", hurt == newKinds.Length, text);
            if (boss != null && boss.IsSpawned) boss.ServerVanish();
        }

        static IEnumerator Bashing()
        {
            yield return Bash("parede_diagonal_madeira", "criatura bate na parede diagonal encostada nela");
        }

        static IEnumerator BashBoth()
        {
            yield return Bash("parede_madeira", "criatura bate na parede reta");
            yield return Bash("parede_diagonal_madeira", "criatura bate na parede diagonal encostada nela");
        }

        static IEnumerator Bash(string wallId, string label)
        {
            ClearAll();
            yield return Wait(0.5f);
            bool slanted = wallId.Contains("diagonal");
            Vector3 spot = At(0f, 0f, 16f);
            for (int x = -1; x <= 1; x++)
            {
                for (int z = -1; z <= 1; z++) spot.y = Mathf.Max(spot.y, Game.terrain.GetHeight(spot.x + x * 1.5f, spot.z + z * 1.5f) + 0.3f);
            }
            Spawn(slanted ? "fundacao_diagonal_pedra" : "fundacao_pedra", spot, 0f);
            Spawn("parede_pedra", spot + new Vector3(0f, 0f, -half), 180f);
            Spawn("parede_pedra", spot + new Vector3(-half, 0f, 0f), 270f);
            if (!slanted) Spawn("parede_pedra", spot + new Vector3(half, 0f, 0f), 90f);
            StructurePiece wall = slanted ? Spawn(wallId, spot, 45f) : Spawn(wallId, spot + new Vector3(0f, 0f, half), 0f);
            player.ServerTeleport(spot + (slanted ? new Vector3(-0.8f, 0.1f, -0.8f) : new Vector3(0f, 0.1f, -0.3f)), slanted ? 45f : 0f);
            yield return Wait(0.5f);
            Vector3 outside = spot + (slanted ? new Vector3(3.4f, 0f, 3.4f) : new Vector3(0f, 0f, 5f));
            outside.y = Game.terrain.GetHeight(outside.x, outside.z) + 0.2f;
            Enemy enemy = Game.enemies.ServerSpawnGuest("mumia", outside, player, 60f);
            float limit = 40f;
            while (enemy != null && wall.health01 >= 0.999f && limit > 0f)
            {
                limit -= 0.1f;
                enemy.Pursue(player);
                yield return Wait(0.1f);
            }
            Vector3 body = enemy != null ? enemy.transform.position + Vector3.up : outside;
            float gap = Vector3.Distance(wall.colliders[0].ClosestPoint(body), body) - (enemy != null ? enemy.radius : 0f);
            Check(label, wall.health01 < 0.999f && gap < 1.4f, $"vida {wall.health.Value:0}, distância {gap:0.00} m, faltavam {limit:0} s");
            if (enemy != null && enemy.IsSpawned) enemy.NetworkObject.Despawn(true);
        }

        static IEnumerator Evening()
        {
            ClearAll();
            yield return Wait(0.5f);
            Showcase(site, "madeira", 0);
            Barn(At(8.5f, 0f, -1f), "pedra", 0);
            Clock(1.3f);
            yield return Wait(1.5f);
            pilot.DroneShot("noite_a_frente", At(4f, 7f, -14.5f), At(4f, 1.4f, 0f), 55f, 400f);
            pilot.DroneShot("noite_b_dentro", At(-0.6f, 1.7f, -3.6f), At(1.2f, 1.2f, 3f), 82f, 400f);
            Clock(0.4f);
            player.ServerTeleport(At(0f, 0.1f, -2.6f), 0f);
            yield return Aim(At(1.4f, 1.2f, 3f));
            yield return Wait(0.4f);
            pilot.Shot("primeira_pessoa_dentro");
            GameInput.SimulatePress(GameButton.Perspective);
            player.ServerTeleport(At(cell, 0.9f, 0.2f), 0f);
            yield return Aim(At(cell, 3.4f, 6f));
            yield return Wait(0.8f);
            pilot.Shot("terceira_pessoa_na_rampa");
        }
    }
}
