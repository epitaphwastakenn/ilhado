using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot80MEDUSA
    {
        const byte readySlot = 5;

        static void Check(AutoPilot pilot, bool ok, string text) => pilot.Note((ok ? "OK    " : "FALHA ") + text);

        static PlayerAgent Guest()
        {
            for (int i = 0; i < Game.players.Count; i++) if (Game.players[i] != null && !Game.players[i].IsOwner) return Game.players[i];
            return null;
        }

        static MedusaLume Alive()
        {
            for (int i = 0; i < BossBase.all.Count; i++) if (BossBase.all[i] is MedusaLume medusa && medusa.IsSpawned && medusa.isAlive) return medusa;
            return null;
        }

        static IEnumerator Until(System.Func<bool> done, float seconds)
        {
            float limit = Time.time + seconds;
            while (!done() && Time.time < limit) yield return null;
        }

        static IEnumerator NetHost(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            yield return Until(() => Guest() != null, 60f);
            PlayerAgent guest = Guest();
            if (guest == null)
            {
                pilot.Note("FALHA sem convidado");
                pilot.Leave();
                yield break;
            }
            yield return Until(() => guest.isIdentified, 60f);
            DebugCheats.Give(guest, "bandagem", 1);
            yield return Until(() => guest.inventory != null && guest.inventory.heldSlot.Value == readySlot, 120f);
            Check(pilot, guest.inventory.heldSlot.Value == readySlot, "convidado terminou de carregar");
            yield return new WaitForSeconds(2f);
            DebugCheats.Give(guest, "reliquia_medusa_lume", 1);
            DebugCheats.Give(guest, "pistola", 1);
            DebugCheats.Give(guest, "municao_9mm", 120);
            Vector3 arena = Game.pois.bossArena;
            Stand(player, new Vector3(6f, 0f, -18f));
            guest.ServerTeleport(Ground(arena + new Vector3(0f, 0f, -13f)) + Vector3.up * 0.3f, 0f);
            yield return new WaitForSeconds(2f);
            MedusaLume boss = Spawn(pilot, Vector3.zero);
            if (boss == null) yield break;
            boss.ServerInit(12f, 0.3f, arena);
            yield return Ready(boss);
            foreach (string scene in new[] { "chao_segura", "chao_solta", "ar_segura", "ar_solta" })
            {
                guest.vitals.ServerHeal(200f);
                bool air = scene.StartsWith("ar");
                boss.wantedTide = air ? 1 : 0;
                boss.wantedMove = "mare";
                float before = guest.vitals.effectiveHealth;
                byte serial = boss.tide.Value.serial;
                yield return Until(() => boss.tide.Value.isSet && boss.tide.Value.serial != serial, 14f);
                float peak = 0f;
                float floor = guest.transform.position.y;
                float end = Time.time + 5.2f;
                while (Time.time < end)
                {
                    peak = Mathf.Max(peak, guest.transform.position.y - floor);
                    yield return null;
                }
                float lost = before - guest.vitals.effectiveHealth;
                bool hurt = scene == "chao_solta" || scene == "ar_segura";
                Check(pilot, hurt == lost > 1f && peak > 3f, $"maré {scene}: convidado subiu {peak:0.0} m e perdeu {lost:0.0} de vida");
                yield return new WaitForSeconds(1.5f);
            }
            boss.wantedTide = -1;
            guest.vitals.ServerHeal(200f);
            guest.ServerTeleport(Ground(boss.transform.position + new Vector3(0f, 0f, -11f)) + Vector3.up * 0.3f, 0f);
            float held = guest.vitals.effectiveHealth;
            boss.wantedMove = "ciranda";
            yield return Until(() => boss.dance.Value.isSet, 14f);
            yield return new WaitForSeconds(9f);
            Check(pilot, held - guest.vitals.effectiveHealth > 1f, $"ciranda acerta convidado parado: perdeu {held - guest.vitals.effectiveHealth:0.0}");
            guest.vitals.ServerHeal(200f);
            boss.wantedMove = "ninhada";
            yield return new WaitForSeconds(9f);
            boss.ServerSetHealth01(0.45f);
            yield return Until(() => boss.choir.Value.isSet, 25f);
            MedusaChoir plan = boss.choir.Value;
            yield return Until(() => boss.animState.Value == MedusaLume.stateChoir, 9f);
            guest.vitals.ServerHeal(200f);
            guest.ServerTeleport(Ground(boss.transform.position) + Vector3.up * 0.3f, 0f);
            held = guest.vitals.effectiveHealth;
            yield return Until(() => boss.animState.Value == MedusaLume.stateBlast, 9f);
            yield return new WaitForSeconds(0.6f);
            Check(pilot, held - guest.vitals.effectiveHealth < 1f, $"três sinos: na sombra perdeu {held - guest.vitals.effectiveHealth:0.0}");
            boss.ServerVanish();
            yield return new WaitForSeconds(1f);
            guest.ServerTeleport(Ground(arena + new Vector3(0f, 0f, -13f)) + Vector3.up * 0.3f, 0f);
            var prey = new System.Collections.Generic.List<Enemy>();
            for (int i = 0; i < 4; i++) prey.Add(Game.enemies.ServerSpawn("gosma", Ground(arena + new Vector3(i * 3f - 4.5f, 0f, -4f)), 6f));
            float whole = 0f;
            foreach (Enemy one in prey)
            {
                if (one == null) continue;
                one.moveSpeed = 0f;
                whole += one.health.Value;
            }
            float left = whole;
            float nearest = 999f;
            bool relic = false;
            Game.projectiles.jellySparks = 0;
            int armed = 0;
            int aloft = 0;
            int spent = 0;
            int magazine = 0;
            float close = Time.time + 13f;
            while (Time.time < close && guest != null && guest.IsSpawned)
            {
                if (guest.weapon.isGunHeld) armed++;
                if (guest.motor.isAloft) aloft++;
                relic |= guest.stats.Has(StatId.JellyFloat);
                left = 0f;
                foreach (Enemy one in prey)
                {
                    if (one == null || !one.IsSpawned) continue;
                    left += Mathf.Max(0f, one.health.Value);
                    if (one.isAlive) nearest = Mathf.Min(nearest, Vector3.Distance(one.transform.position, guest.transform.position));
                }
                int now = guest.inventory.heldStack.data;
                if (now < magazine) spent += magazine - now;
                magazine = now;
                yield return null;
            }
            pilot.Note($"convidado no anfitrião: armado {armed} quadros, no ar {aloft}, balas {spent}, relíquia={relic}, gosmas {whole:0} para {left:0} de vida, a mais perto a {nearest:0.0} m");
            Check(pilot, Game.projectiles.jellySparks > 0, $"faíscas da relíquia do convidado: {Game.projectiles.jellySparks}, saltos {Game.projectiles.jellyLeaps}");
            pilot.Note("OK fim do anfitrião");
            pilot.Leave();
        }

        static IEnumerator NetGuest(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            ushort ready = Game.items.IndexOf("bandagem");
            yield return Until(() => player.inventory.model.Count(ready) > 0, 60f);
            player.inventory.RequestBindHotbarRpc(readySlot, ready);
            yield return new WaitForSeconds(0.5f);
            player.inventory.RequestSelectRpc(readySlot);
            yield return Until(() => Alive() != null, 90f);
            MedusaLume boss = Alive();
            if (boss == null)
            {
                pilot.Note("FALHA convidado não viu a Medusa");
                yield break;
            }
            pilot.EquipAll(player);
            string[] scenes = { "chao_segura", "chao_solta", "ar_segura", "ar_solta" };
            int index = 0;
            byte serial = 0;
            int most = 0;
            bool mirrored = false;
            bool danced = false;
            while (Alive() != null)
            {
                boss = Alive();
                MedusaTide tide = boss.tide.Value;
                if (tide.isSet && tide.serial != serial)
                {
                    serial = tide.serial;
                    string scene = index < scenes.Length ? scenes[index++] : "chao_segura";
                    GameInput.SimulateHold(GameButton.Jump, scene.EndsWith("segura"));
                    pilot.Note($"convidado: maré {(tide.air ? "ar" : "chão")} faixa {tide.pulse - boss.NetworkManager.ServerTime.Time:0.00} s antes, {scene}");
                }
                if (!tide.isSet) GameInput.SimulateHold(GameButton.Jump, false);
                if (boss.dance.Value.isSet) danced = true;
                if (boss.choir.Value.isSet) mirrored = true;
                most = Mathf.Max(most, Object.FindObjectsByType<MedusaSpawnling>().Length);
                yield return null;
            }
            Check(pilot, danced && mirrored && most >= 5, $"convidado viu ciranda={danced} três sinos={mirrored} filhotes={most}");
            GameInput.SimulateHold(GameButton.Jump, false);
            pilot.EquipAll(player);
            GameSettings.thirdPerson = false;
            player.cameraRig.SetThirdPerson(false);
            yield return new WaitForSeconds(2f);
            GameInput.SimulatePress(GameButton.Hotbar1);
            yield return new WaitForSeconds(1.5f);
            if (player.weapon != null && !player.weapon.isGunHeld) GameInput.SimulatePress(GameButton.Hotbar2);
            yield return new WaitForSeconds(1f);
            pilot.Note($"convidado: relíquia={player.stats.Has(StatId.JellyFloat)} arma={player.weapon.isGunHeld}");
            float end = Time.time + 9f;
            float slowest = 0f;
            float nextShot = 0f;
            while (Time.time < end)
            {
                Enemy prey = null;
                float best = 40f;
                foreach (Enemy enemy in Object.FindObjectsByType<Enemy>())
                {
                    float away = Vector3.Distance(enemy.transform.position, player.transform.position);
                    if (!enemy.isAlive || away >= best) continue;
                    best = away;
                    prey = enemy;
                }
                if (player.motor.isGrounded)
                {
                    GameInput.SimulatePress(GameButton.Jump);
                    GameInput.SimulateHold(GameButton.Jump, true);
                }
                if (prey != null)
                {
                    Vector3 way = prey.center - player.eyePosition;
                    player.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg);
                }
                if (!player.motor.isGrounded && prey != null && Time.time > nextShot)
                {
                    nextShot = Time.time + 0.3f;
                    GameInput.simulatedFireFrame = Time.frameCount;
                }
                if (player.motor.isFloating) slowest = Mathf.Min(slowest, player.motor.velocity.y);
                yield return null;
            }
            GameInput.SimulateHold(GameButton.Jump, false);
            Check(pilot, slowest > -4f && slowest < -0.5f, $"convidado flutuou, pior queda {slowest:0.0} m/s");
            pilot.Note("OK fim do convidado");
            pilot.Leave();
        }
    }
}
