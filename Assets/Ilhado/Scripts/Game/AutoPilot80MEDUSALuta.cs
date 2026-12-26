using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot80MEDUSA
    {
        const float botReach = 13f;

        static readonly Dictionary<string, int> duelHits = new Dictionary<string, int>();
        static readonly Dictionary<string, int> duelMoves = new Dictionary<string, int>();
        static float duelTaken;
        static MedusaLume duelBoss;

        static void OnDuelHurt(DamageInfo info)
        {
            if (duelBoss == null) return;
            string move = (duelBoss.currentMove ?? "nenhum") + (info.amount < 5f ? " (zona)" : string.Empty);
            duelHits.TryGetValue(move, out int count);
            duelHits[move] = count + 1;
            duelTaken += info.amount;
        }

        static IEnumerator Duel(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            string gun = Arg("-arma", "fuzil_assalto");
            string ammo = AmmoOf(gun);
            yield return Arm(pilot, player, gun);
            pilot.StartCoroutine(Clock());
            Time.captureDeltaTime = 1f / 60f;
            GameEvents.localDamaged += OnDuelHurt;
            int fights = int.TryParse(Arg("-lutas", "3"), out int wanted) ? wanted : 3;
            float health = float.TryParse(Arg("-vida", "1"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float scale) ? scale : 1f;
            for (int fight = 0; fight < fights; fight++)
            {
                duelHits.Clear();
                duelMoves.Clear();
                duelTaken = 0f;
                Stand(player, new Vector3(0f, 0f, -15f));
                player.vitals.ServerHeal(500f);
                yield return new WaitForSeconds(1f);
                duelBoss = Spawn(pilot, Vector3.zero);
                if (duelBoss == null) break;
                duelBoss.ServerInit(health, 1f, Game.pois.bossArena);
                yield return Ready(duelBoss);
                float began = Time.time;
                float refill = 0f;
                int moves = 0;
                while (duelBoss != null && duelBoss.isAlive && Time.time - began < 260f)
                {
                    if (duelBoss.moveCount != moves)
                    {
                        moves = duelBoss.moveCount;
                        duelMoves.TryGetValue(duelBoss.currentMove, out int count);
                        duelMoves[duelBoss.currentMove] = count + 1;
                    }
                    if (Time.time > refill)
                    {
                        refill = Time.time + 1f;
                        player.vitals.ServerHeal(500f);
                        if (player.inventory.ServerCount(Game.items.IndexOf(ammo)) < 90) DebugCheats.Give(player, ammo, 120);
                    }
                    Think(player, duelBoss);
                    yield return null;
                }
                Halt();
                float seconds = Time.time - began;
                var text = new System.Text.StringBuilder($"luta {fight + 1}: {(duelBoss != null && duelBoss.isAlive ? "sem fim" : "vencida")} em {seconds:0} s, dano recebido {duelTaken:0}, golpes");
                foreach (KeyValuePair<string, int> pair in duelMoves) text.Append($" {pair.Key}x{pair.Value}");
                text.Append(" | acertos");
                foreach (KeyValuePair<string, int> pair in duelHits) text.Append($" {pair.Key}={pair.Value}");
                pilot.Note(text.ToString());
                duelBoss = null;
                Sweep();
                yield return new WaitForSeconds(9f);
            }
            GameEvents.localDamaged -= OnDuelHurt;
            Time.captureDeltaTime = 0f;
            pilot.Note("OK lutas");
            pilot.Leave();
        }

        static string AmmoOf(string gun)
        {
            ItemDefinition item = Game.items.Find(gun);
            return item != null && item.weapon != null && item.weapon.ammoItem != null ? item.weapon.ammoItem.id : "municao_9mm";
        }

        static IEnumerator Arm(AutoPilot pilot, PlayerAgent player, string gun)
        {
            player.inventory.ServerClear();
            DebugCheats.Give(player, gun, 1);
            DebugCheats.Give(player, AmmoOf(gun), 240);
            yield return new WaitForSeconds(0.6f);
            player.inventory.RequestSelectRpc(0);
            yield return new WaitForSeconds(1.6f);
            pilot.Note($"arma na mao={player.weapon.isGunHeld} {(player.weapon.heldItem != null ? player.weapon.heldItem.id : "nada")}");
        }

        static void Pull(PlayerAgent player)
        {
            WeaponController weapon = player.weapon;
            if (weapon == null || weapon.isReloading) return;
            if (weapon.ammoInMagazine > 0) GameInput.simulatedFireFrame = Time.frameCount;
            else GameInput.SimulatePress(GameButton.Reload);
        }

        static IEnumerator Shots(AutoPilot pilot, PlayerAgent player)
        {
            yield return Arm(pilot, player, Arg("-arma", "fuzil_ak"));
            Stand(player, new Vector3(0f, 0f, -12f));
            MedusaLume boss = Spawn(pilot, Vector3.zero);
            if (boss == null) yield break;
            yield return Ready(boss);
            foreach (string aim in new[] { "campanula", "sino" })
            {
                float before = boss.health.Value;
                float end = Time.time + 5f;
                while (Time.time < end)
                {
                    Vector3 point = aim == "sino" ? boss.skin.heart : boss.transform.position + Vector3.up * 3f;
                    Vector3 look = point - player.eyePosition;
                    player.motor.Face(Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg, Mathf.Clamp(-Mathf.Atan2(look.y, new Vector2(look.x, look.z).magnitude) * Mathf.Rad2Deg, -85f, 85f));
                    Pull(player);
                    yield return null;
                }
                Check(pilot, boss.health.Value < before, $"tiros na {aim}: {before - boss.health.Value:0} de dano em 5 s");
            }
            boss.ServerSetHealth01(0.45f);
            yield return new WaitForSeconds(3f);
            boss.wantedMove = "tres_sinos";
            yield return Until(() => boss.animState.Value == MedusaLume.stateChoir, 20f);
            MedusaMirror mirror = null;
            foreach (MedusaMirror item in Object.FindObjectsByType<MedusaMirror>()) if (item.isAlive) mirror = item;
            float limit = Time.time + 6f;
            byte broken = boss.choir.Value.broken;
            while (Time.time < limit && mirror != null && boss.choir.Value.broken == broken)
            {
                Vector3 look = mirror.transform.position + Vector3.up * 2.5f - player.eyePosition;
                player.motor.Face(Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg, Mathf.Clamp(-Mathf.Atan2(look.y, new Vector2(look.x, look.z).magnitude) * Mathf.Rad2Deg, -85f, 85f));
                Pull(player);
                yield return null;
            }
            Check(pilot, boss.choir.Value.broken != broken, $"medusa falsa quebra com tiro, faltavam {limit - Time.time:0.0} s");
        }

        static void Halt()
        {
            GameInput.simulatedMove = Vector2.zero;
            GameInput.simulatedFire = false;
            GameInput.simulatedSprint = false;
            GameInput.SimulateHold(GameButton.Jump, false);
        }

        static void Think(PlayerAgent player, MedusaLume boss)
        {
            Vector3 feet = player.transform.position;
            Vector3 body = boss.transform.position;
            double now = boss.NetworkManager.ServerTime.Time;
            Vector3 way = Vector3.zero;
            bool sprint = false;
            bool hold = false;
            bool fire = !boss.invulnerable.Value && !boss.isIntro;
            Vector3 aim = boss.skin.heart + Vector3.up * 0.9f;
            MedusaDance dance = boss.dance.Value;
            MedusaTide tide = boss.tide.Value;
            MedusaChoir choir = boss.choir.Value;
            if (dance.isSet) way = DodgeArms(boss, dance, feet, now, out sprint);
            else if (choir.isSet)
            {
                if (boss.animState.Value == MedusaLume.stateChoir && boss.animStateTime > 1.4f)
                {
                    Vector3 to = body - feet;
                    to.y = 0f;
                    if (to.magnitude > 4f)
                    {
                        way = to.normalized;
                        sprint = true;
                    }
                }
                else fire = false;
                aim = body + Vector3.up * 2.5f;
            }
            else
            {
                Vector3 away = feet - body;
                away.y = 0f;
                float distance = away.magnitude;
                Vector3 side = Vector3.Cross(Vector3.up, away.normalized);
                way = side * Mathf.Sign(Mathf.Sin(Time.time * 0.4f)) * 0.7f + away.normalized * Mathf.Clamp((botReach - distance) * 0.3f, -1f, 1f);
            }
            if (tide.isSet && now > tide.pulse + 0.45d && now < tide.strike + 0.1d) hold = !tide.air;
            MedusaSpawnling near = null;
            float best = 8f;
            foreach (MedusaSpawnling spawnling in Object.FindObjectsByType<MedusaSpawnling>())
            {
                float gap = Vector3.Distance(spawnling.core, feet + Vector3.up);
                if (gap >= best || !spawnling.isAlive) continue;
                best = gap;
                near = spawnling;
            }
            if (near != null)
            {
                aim = near.core;
                fire = true;
                if (best < 4f && !dance.isSet && !choir.isSet) way += (feet - near.transform.position).normalized * 1.2f;
            }
            Vector3 look = aim - player.eyePosition;
            float yaw = Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg;
            player.motor.Face(yaw, Mathf.Clamp(-Mathf.Atan2(look.y, new Vector2(look.x, look.z).magnitude) * Mathf.Rad2Deg, -85f, 85f));
            way.y = 0f;
            Vector3 local = Quaternion.Euler(0f, -yaw, 0f) * Vector3.ClampMagnitude(way, 1f);
            GameInput.simulatedMove = new Vector2(local.x, local.z);
            GameInput.simulatedSprint = sprint;
            if (fire) Pull(player);
            GameInput.SimulateHold(GameButton.Jump, hold);
        }

        static Vector3 DodgeArms(MedusaLume boss, MedusaDance dance, Vector3 feet, double now, out bool sprint)
        {
            MedusaCarousel carousel = boss.wheel;
            float elapsed = (float)(now - dance.start) - 0.12f;
            Vector3 offset = feet - dance.center;
            offset.y = 0f;
            float radius = Mathf.Max(0.5f, offset.magnitude);
            float bearing = Mathf.Atan2(offset.x, offset.z) * Mathf.Rad2Deg;
            float heading = carousel.Heading(elapsed);
            float soonest = 999f;
            float gap = radius;
            for (int i = 0; i < dance.arms; i++)
            {
                float behind = Mathf.Repeat((bearing - carousel.Angle(i, elapsed)) * heading, 360f);
                if (behind >= soonest) continue;
                soonest = behind;
                gap = carousel.Gap(i, elapsed + behind / 25f);
            }
            Vector3 outward = offset / radius;
            Vector3 along = Vector3.Cross(Vector3.up, outward) * heading;
            float error = gap - radius;
            sprint = soonest < 40f || Mathf.Abs(error) > 4f;
            Vector3 way = outward * Mathf.Clamp(error, -1f, 1f);
            if (Mathf.Abs(error) > 1.4f && soonest < 26f) way += along * 1.2f;
            return way;
        }
    }
}
