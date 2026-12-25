using System.Collections;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot74PAREDE
    {
        static float WoodLost() => shell.Concat(roof).Sum(piece => piece == null || !piece.isAlive ? 550f : piece.maxHealth - piece.health.Value);

        static IEnumerator Mends()
        {
            player.vitals.godMode = true;
            House("madeira", player.displayName);
            yield return Stand(At(0f, 0f, 1.6f), At(0f, 1f, 3f), 0.6f);
            Enemy crab = Game.enemies.ServerSpawn("caranguejo_escudeiro", At(0f, 0.1f, 4.2f), 50f, true);
            for (float t = 0f; t < 20f && WoodLost() <= 0f; t += Time.deltaTime)
            {
                yield return null;
                if (Time.frameCount % 20 == 0 && crab != null && crab.isAlive) crab.Pursue(player);
            }
            Check(WoodLost() > 0f, $"caranguejo encostado na parede tirou {WoodLost():0} dela, jogador a {Vector3.Distance(crab.transform.position, player.transform.position):0.0} m");
            crab.NetworkObject.Despawn(true);
            House("madeira", player.displayName);
            StructurePiece sentry = Spawn(Defenses.sentryId, At(0f, 0f, 1.6f), 0f, player.displayName);
            var device = sentry.GetComponent<DefenseDevice>();
            player.ServerTeleport(site + new Vector3(0f, 40f, -140f), 0f);
            yield return Wait(0.5f);
            Enemy brute = Game.enemies.ServerSpawn("zumbi", At(0f, 0.1f, 4.2f), 50f, true) ?? Game.enemies.ServerSpawn("goblin", At(0f, 0.1f, 4.2f), 50f, true);
            MethodInfo resent = typeof(Enemy).GetMethod("Resent", BindingFlags.NonPublic | BindingFlags.Instance);
            var shot = new DamageInfo(0f, brute.center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.World, device.NetworkObjectId, 0);
            Check(Defenses.DeviceOf(shot) == device, "tiro reconhecido como da sentinela");
            for (float t = 0f; t < 20f && WoodLost() <= 0f; t += 0.12f)
            {
                resent.Invoke(brute, new object[] { shot });
                yield return Wait(0.12f);
            }
            Check(WoodLost() > 0f || !sentry.isAlive || sentry.health.Value < sentry.maxHealth, $"inimigo sob tiro da sentinela tirou {WoodLost():0} da parede e {sentry.maxHealth - sentry.health.Value:0} dela");
            if (brute != null && brute.IsSpawned) brute.NetworkObject.Despawn(true);
            foreach (float height in new[] { 5.5f, 30f })
            {
                player.vitals.ServerHeal(500f);
                Vector3 ground = At(0f, 0f, -12f);
                ground.y = Game.terrain.GetHeight(ground.x, ground.z);
                player.motor.Teleport(ground + Vector3.up * height, 0f);
                player.motor.AddImpulse(Vector3.up * 1f);
                player.motor.SoftenExit();
                player.vitals.godMode = false;
                float before = player.vitals.health.Value;
                yield return Wait(4f);
                float lost = before - player.vitals.health.Value;
                Check(height < 7f ? lost < 0.5f : lost > 5f, $"saída com queda de {height:0.0} m: perdeu {lost:0.0}, vivo {player.isAlive}");
                player.vitals.godMode = true;
            }
            int reached = 0;
            int tries = 0;
            float deepest = float.MinValue;
            for (int i = 0; i < 36 && tries < 4; i++)
            {
                Vector3 home = Rim(i * 10f, 3f);
                Vector3 den = Rim(i * 10f + 50f, 4f);
                if (!Land(i * 10f)) continue;
                tries++;
                player.ServerTeleport(home + Vector3.up * 0.2f, 0f);
                yield return Wait(0.5f);
                Enemy hunter = Game.enemies.ServerSpawn(Game.world.map.roamerEnemies[0], den, 5f);
                hunter.ServerMakeRoamer(player);
                bool near = false;
                for (float t = 0f; t < 40f && !near && hunter != null && hunter.isAlive; t += Time.deltaTime)
                {
                    yield return null;
                    if (Time.frameCount % 20 == 0) hunter.Pursue(player);
                    deepest = Mathf.Max(deepest, Deadzone.Depth(hunter.transform.position));
                    near = Vector3.Distance(hunter.transform.position, home) < 6f;
                }
                if (near) reached++;
                pilot.Note($"   borda {i * 10}: chegou {near}, parou a {(hunter != null ? Vector3.Distance(hunter.transform.position, home) : -1f):0} m");
                if (hunter != null && hunter.IsSpawned) hunter.NetworkObject.Despawn(true);
            }
            Check(tries == 0 || reached >= tries - 1 && deepest <= 0.1f, $"contorna a Zona Morta: {reached} de {tries}, fundo máximo {deepest:0.0} m");
            pilot.Leave();
        }

        static Vector3 Rim(float angle, float outside)
        {
            Vector3 way = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
            float far = 0f;
            while (Deadzone.Contains(Deadzone.center + way * far, 0f)) far += 1f;
            Vector3 point = Deadzone.center + way * (far + outside);
            point.y = Game.terrain.GetHeight(point.x, point.z);
            return point;
        }

        static bool Land(float angle)
        {
            for (float turn = 0f; turn <= 50f; turn += 5f) for (float outside = 0f; outside < 9f; outside += 4f)
            {
                Vector3 point = Rim(angle + turn, outside);
                if (!Game.terrain.IsLand(point.x, point.z)) return false;
            }
            return true;
        }

        static IEnumerator Cards()
        {
            yield return Wait(6f);
            GroundLoot loot = GroundLoot.instance;
            int outside = 0;
            int inside = 0;
            for (int i = 0; i < loot.entries.Count; i++)
            {
                if (!SecretVault.IsCard(loot.entries[i].item)) continue;
                if (Deadzone.Contains(loot.entries[i].position, 0f)) inside++;
                else outside++;
            }
            Check(outside + inside > 0, $"cartões ao abrir: {outside} fora da zona e {inside} dentro, saque restaurado {loot.wasRestored}, próximo sorteio em {SecretVault.instance.renewSeconds / 60f:0} min");
            pilot.Leave();
        }
    }
}
