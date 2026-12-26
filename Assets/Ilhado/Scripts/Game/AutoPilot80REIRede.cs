using System.Collections;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot80REI
    {
        static void Share(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t < 2f || !pilot.Once("reiRede")) return;
            pilot.Once("timeout");
            pilot.StartCoroutine(Game.isHost ? NetHost(pilot, player) : NetGuest(pilot, player));
        }

        static PlayerAgent Other(PlayerAgent player) => Game.players.FirstOrDefault(found => found != null && found != player && found.IsSpawned);

        static ReiOco King() => BossBase.all.OfType<ReiOco>().FirstOrDefault(boss => boss != null && boss.IsSpawned);

        static IEnumerator NetHost(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 arena = Stage(player, 9f);
            yield return Until(() => Other(player) != null, 80f);
            PlayerAgent guest = Other(player);
            if (guest == null)
            {
                Check(pilot, false, "visitante não entrou");
                Close(pilot, "rede");
                yield break;
            }
            yield return new WaitForSeconds(6f);
            guest.vitals.godMode = true;
            guest.inventory.ServerClear();
            guest.inventory.ServerAdd(Game.items.Create("mochila_viagem", 1));
            guest.inventory.ServerAddOrDrop(Game.items.Create(relicId, 1));
            DebugCheats.Give(guest, "fuzil_ak", 1);
            DebugCheats.Give(guest, "municao_762", 180);
            yield return Until(() => guest.vitals.hollowGuard.Value >= 50f, 14f);
            Check(pilot, guest.vitals.hollowGuard.Value == 50f, $"escudo do visitante no anfitrião: {guest.vitals.hollowGuard.Value}");
            yield return Until(() => !guest.vitals.isProtected, 14f);
            guest.vitals.godMode = false;
            guest.vitals.ServerHeal(500f);
            float health = guest.vitals.health.Value;
            guest.vitals.ApplyDamage(Blow(guest, 30f, DamageSource.Bullet));
            Check(pilot, guest.vitals.hollowGuard.Value > 0f && guest.vitals.hollowGuard.Value < 50f && Mathf.Abs(guest.vitals.health.Value - health) < 0.01f, $"tiro no visitante parou no escudo: {guest.vitals.hollowGuard.Value:0}");
            yield return new WaitForSeconds(1.5f);
            Vector3 far = arena + new Vector3(0f, 0f, 27f);
            far.y = BossWorld.TerrainHeight(far) + 0.4f;
            guest.ServerTeleport(far, 180f);
            guest.vitals.godMode = true;
            ReiOco boss = Raise(pilot, arena, false);
            if (boss == null) yield break;
            boss.scripted = "correntes";
            for (float t = 0f; t < 14f && boss.currentMove == null; t += Time.deltaTime)
            {
                boss.SetTarget(guest);
                yield return null;
            }
            yield return Until(() => boss.animState.Value == (byte)HollowAct.ChainWindup, 6f);
            guest.vitals.godMode = false;
            boss.SetTarget(guest);
            float start = BossBase.PlanarDistance(guest.transform.position, boss.transform.position);
            float near = start;
            for (float t = 0f; t < 4f; t += Time.deltaTime)
            {
                near = Mathf.Min(near, BossBase.PlanarDistance(guest.transform.position, boss.transform.position));
                yield return null;
            }
            Check(pilot, near < 11f, $"corrente trouxe o visitante de {start:0.0} m para {near:0.0} m");
            guest.vitals.ServerHeal(500f);
            guest.vitals.godMode = true;
            yield return Until(() => !boss.exposed.Value && boss.animState.Value == BossBase.animIdle, 9f);
            boss.scripted = "desmonte";
            boss.SetTarget(guest);
            yield return Until(() => boss.inCourt && !boss.invulnerable.Value, 24f);
            yield return new WaitForSeconds(3f);
            float whole = boss.health.Value;
            yield return Until(() => boss.PieceHealth(ReiOco.pieceArmRight) < 0.999f || boss.health.Value < whole - 1f, 10f);
            Check(pilot, boss.health.Value < whole - 1f, $"tiros do visitante nas peças soltas valeram {whole - boss.health.Value:0}");
            guest.vitals.godMode = false;
            player.vitals.godMode = true;
            for (float t = 0f; t < 34f && boss.captive.Value != guest.OwnerClientId && boss.animState.Value != (byte)HollowAct.Mend; t += Time.deltaTime)
            {
                boss.SetTarget(guest);
                guest.vitals.ServerHeal(500f);
                yield return null;
            }
            Check(pilot, boss.captive.Value == guest.OwnerClientId, "o Rei vestiu o visitante");
            yield return new WaitForSeconds(2f);
            float off = Vector3.Distance(guest.transform.position, boss.captiveSeat.position);
            Check(pilot, off < 1.6f, $"no anfitrião o visitante aparece a {off:0.00} m do assento");
            if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null) Shot(pilot, "host_visitante_vestido", Around(boss, 12f, 15f, 4f, 6.4f, 46f));
            yield return Until(() => boss.captive.Value == DamageInfo.noClient, 9f);
            yield return new WaitForSeconds(1.5f);
            float away = BossBase.PlanarDistance(guest.transform.position, boss.transform.position);
            Check(pilot, away > 3f, $"visitante cuspido a {away:0.0} m, vida {guest.vitals.health.Value:0}");
            guest.vitals.godMode = true;
            yield return Until(() => boss.courtStart.Value < 0d, 16f);
            yield return new WaitForSeconds(1f);
            boss.ServerKill();
            yield return new WaitForSeconds(boss.deathDuration + 3f);
            Close(pilot, "rede anfitrião");
        }

        static void AimAt(PlayerAgent player, Vector3 point)
        {
            Vector3 way = point - player.cameraRig.worldCamera.transform.position;
            float yaw = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
            float pitch = Mathf.Asin(Mathf.Clamp(way.normalized.y, -1f, 1f)) * Mathf.Rad2Deg;
            player.motor.AddRecoil(pitch + player.motor.pitch, Mathf.DeltaAngle(player.motor.yaw, yaw));
        }

        static IEnumerator NetGuest(AutoPilot pilot, PlayerAgent player)
        {
            bool sees = SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null;
            yield return Until(() => !Locate(player, relicId).isNone || player.inventory.model.equipment[(int)EquipSlot.Relic].item == Game.items.IndexOf(relicId), 60f);
            yield return Wear(player, relicId);
            Check(pilot, player.inventory.model.equipment[(int)EquipSlot.Relic].item == Game.items.IndexOf(relicId), "visitante vestiu a Coroa Oca");
            yield return Until(() => player.vitals.hollowGuard.Value >= 50f, 14f);
            Check(pilot, player.vitals.hollowGuard.Value == 50f && player.vitals.hollowMax == 50f, $"visitante vê o próprio escudo: {player.vitals.hollowGuard.Value}");
            yield return Until(() => player.vitals.hollowGuard.Value < 50f, 14f);
            if (sees) pilot.Shot("visitante_escudo");
            yield return Until(() => King() != null, 40f);
            ReiOco boss = King();
            Check(pilot, boss != null, "visitante vê o Rei Oco");
            if (boss == null) yield break;
            for (float t = 0f; t < 3f; t += Time.deltaTime)
            {
                AimAt(player, boss.transform.position + Vector3.up * 5f);
                yield return null;
            }
            if (sees) pilot.Shot("visitante_chegada");
            yield return Until(() => boss == null || boss.animState.Value == (byte)HollowAct.ChainWindup, 30f);
            float reeled = 0f;
            for (float t = 0f; t < 6f && boss != null; t += Time.deltaTime)
            {
                AimAt(player, boss.transform.position + Vector3.up * 5f);
                if (player.motor.isReeled) reeled += Time.deltaTime;
                if (sees && reeled > 0.2f && pilot.Once("reiPuxado")) pilot.Shot("visitante_puxado");
                yield return null;
            }
            Check(pilot, reeled > 0.1f, $"visitante foi puxado por {reeled:0.00} s");
            yield return Until(() => boss == null || boss.inCourt && !boss.invulnerable.Value, 40f);
            float next = 0f;
            for (float t = 0f; t < 40f && boss != null && !player.motor.isGripped && boss.animState.Value != (byte)HollowAct.Mend; t += Time.deltaTime)
            {
                HollowPlate plate = boss.GetComponentsInChildren<HollowPlate>(false).Where(part => part.isAlive).OrderBy(part => (part.transform.position - player.transform.position).sqrMagnitude).FirstOrDefault();
                if (plate != null)
                {
                    AimAt(player, plate.GetComponent<Collider>().bounds.center);
                    if (Time.time > next && t < 14f)
                    {
                        next = Time.time + 0.4f;
                        GameInput.simulatedFireFrame = Time.frameCount;
                        if (player.weapon != null && !player.weapon.isGunHeld && player.weapon.isReloading == false) GameInput.SimulatePress(GameButton.Hotbar1);
                    }
                }
                if (sees && t > 4f && pilot.Once("reiPecas")) pilot.Shot("visitante_pecas");
                yield return null;
            }
            Check(pilot, player.motor.isGripped, "visitante está preso dentro do Rei");
            yield return new WaitForSeconds(1.5f);
            if (sees) pilot.Shot("visitante_dentro");
            yield return Until(() => !player.motor.isGripped, 12f);
            yield return new WaitForSeconds(1f);
            Check(pilot, player.GetComponent<CharacterController>().enabled, "visitante voltou a andar");
            yield return Until(() => boss == null || !boss.IsSpawned || boss.animState.Value == BossBase.animDead, 40f);
            yield return new WaitForSeconds(4f);
            if (sees && boss != null && boss.IsSpawned) Shot(pilot, "visitante_morte", Around(boss, 20f, 22f, 5f, 4f, 48f));
            yield return new WaitForSeconds(7f);
            Close(pilot, "rede visitante");
        }
    }
}
