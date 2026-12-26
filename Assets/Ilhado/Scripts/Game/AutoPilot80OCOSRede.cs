using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot80OCOS
    {
        static int telegraphs;

        static PlayerAgent Guest()
        {
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++) if (players[i] != null && players[i] != Game.localPlayer && players[i].isIdentified) return players[i];
            return null;
        }

        static void Strike(Enemy enemy, float amount, Vector3 from, float height, DamageSource source = DamageSource.Bullet)
        {
            Vector3 way = Flat(enemy.transform.position - from).normalized;
            Vector3 point = enemy.transform.position - way * 0.55f + Vector3.up * height;
            if (enemy.TryGetComponent(out HollowGear gear) && gear.board != null && gear.board.enabled) point = gear.board.ClosestPoint(from + Vector3.up * height);
            enemy.ApplyDamage(new DamageInfo(amount, point, way, source));
        }

        static IEnumerator Pair() => Game.isHost ? Hosted() : Visited();

        static IEnumerator Hosted()
        {
            yield return Stage(13f);
            yield return Until(() => Guest() != null, 120f);
            PlayerAgent guest = Guest();
            Check(guest != null, "convidado entrou");
            if (guest == null) yield break;
            foreach (string id in new[] { "camiseta", "calca_cargo", "mochila_militar", "fuzil_assalto" }) DebugCheats.Give(guest, id, 1);
            DebugCheats.Give(guest, "municao_556", 240);
            player.ServerTeleport(Ground(stage + Vector3.forward * 26f) + Vector3.up * 0.1f, 180f);
            guest.ServerTeleport(Ground(stage + Vector3.back * 6f) + Vector3.up * 0.1f, 0f);
            guest.vitals.godMode = false;
            yield return new WaitForSeconds(3f);
            yield return Until(() => !guest.vitals.isProtected, 40f);
            Vector3 center = Ground(stage + Vector3.forward * 5f);
            List<Enemy> foes = Bring(new[] { "armadura_oca", "armadura_oca", "lanceiro_oco", "capitao_oco" }, 4, center, guest.transform.position, 1.7f);
            foes.AddRange(Bring(new[] { "arqueiro_oco" }, 1, Ground(center + new Vector3(7f, 0f, 4f)), guest.transform.position, 1.7f));
            yield return new WaitForSeconds(0.4f);
            for (int i = 0; i < foes.Count; i++) foes[i].ServerHunt(guest);
            int hits = HollowVolley.hits;
            bool ordered = false;
            float formed = 0f;
            for (float end = Time.time + 26f; Time.time < end;)
            {
                if (guest == null) break;
                if (guest.vitals.health.Value < 55f) guest.vitals.health.Value = guest.vitals.maxHealth;
                ordered |= foes[3].special.phase.Value == 6;
                if (HollowOrder.active.Count > 0 && HollowOrder.active[0].formed) formed += Time.deltaTime;
                yield return null;
            }
            Check(formed > 6f, $"formam contra o convidado por {formed:0} s; capitão deu ordem {ordered}; flechas no convidado {HollowVolley.hits - hits}");
            Check(guest != null && guest.isAlive, "convidado vivo");
            var knight = (EnemyBehaviourHollowKnight)foes[0].special;
            Check(knight.shieldShare < 1f || !foes[0].isAlive || ((EnemyBehaviourHollowKnight)foes[1].special).shieldShare < 1f, $"tiros do convidado gastam o escudo: {knight.shieldShare:0.00} e {((EnemyBehaviourHollowKnight)foes[1].special).shieldShare:0.00}");
            guest.vitals.godMode = true;
            for (int i = 0; i < 60 && foes[0].isAlive && !knight.isBare; i++)
            {
                Strike(foes[0], 14f, foes[0].transform.position + foes[0].transform.forward * 5f, 1.15f);
                yield return new WaitForSeconds(0.22f);
            }
            Check(knight.isBare || !foes[0].isAlive, "escudo quebra no servidor");
            yield return new WaitForSeconds(5f);
            for (int i = 0; i < foes.Count; i++)
            {
                if (i == 3 || foes[i] == null || !foes[i].isAlive) continue;
                foes[i].ApplyDamage(new DamageInfo(9999f, foes[i].center, Vector3.forward, DamageSource.Debug));
                yield return new WaitForSeconds(0.9f);
            }
            var captain = (EnemyBehaviourHollowCaptain)foes[3].special;
            yield return Until(() => captain.isBare || !foes[3].isAlive, 25f);
            Check(captain.isBare, "capitão sozinho finca o estandarte");
            yield return new WaitForSeconds(9f);
            if (foes[3].isAlive) foes[3].ApplyDamage(new DamageInfo(9999f, foes[3].center, Vector3.forward, DamageSource.Debug));
            yield return new WaitForSeconds(9f);
        }

        static IEnumerator Visited()
        {
            GameEvents.localDamaged += Wounded;
            BossFx.telegraphShown += Shown;
            telegraphs = 0;
            yield return Until(() => Hollows(null) >= 4, 150f);
            Check(Hollows(null) >= 4, $"convidado vê {Hollows(null)} ocos");
            taken = 0f;
            struckCount = 0;
            counting = true;
            pilot.EquipAll(player);
            yield return new WaitForSeconds(0.5f);
            GameInput.SimulatePress(GameButton.Hotbar1);
            var seen = new HashSet<string>();
            int arrows = 0;
            int photo = 0;
            float nextPhoto = Time.time + 3f;
            float nextLook = 0f;
            for (float end = Time.time + 95f; Time.time < end && Game.localPlayer != null;)
            {
                Enemy aim = null;
                IReadOnlyList<Enemy> all = Game.enemies.active;
                for (int i = 0; i < all.Count; i++)
                {
                    Enemy enemy = all[i];
                    if (enemy == null || !(enemy.special is EnemyBehaviourHollow hollow)) continue;
                    if (hollow.striking) seen.Add("golpe");
                    if (hollow.isBold) seen.Add("coragem");
                    if (hollow.phase.Value == EnemyBehaviourHollow.opened) seen.Add("guarda aberta");
                    if (hollow.isFallen) seen.Add("desmonte");
                    if (hollow is EnemyBehaviourHollowKnight && hollow.isBare) seen.Add("escudo quebrado");
                    if (hollow is EnemyBehaviourHollowCaptain captain && captain.isBare) seen.Add("estandarte fincado");
                    if (hollow is EnemyBehaviourHollowKnight && enemy.isAlive && aim == null) aim = enemy;
                }
                if (Time.time > nextLook)
                {
                    nextLook = Time.time + 0.25f;
                    foreach (HollowArrow arrow in Object.FindObjectsByType<HollowArrow>()) if (arrow.gameObject.activeInHierarchy) arrows++;
                    foreach (HollowBanner banner in Object.FindObjectsByType<HollowBanner>()) if (banner.gameObject.activeInHierarchy) seen.Add("estandarte no chão");
                }
                if (aim != null)
                {
                    Vector3 way = aim.center - player.eyePosition;
                    player.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -Mathf.Atan2(way.y, Flat(way).magnitude) * Mathf.Rad2Deg);
                    bool empty = player.weapon != null && player.weapon.ammoInMagazine <= 0;
                    if (empty) GameInput.SimulatePress(GameButton.Reload);
                    GameInput.simulatedFire = !empty && Time.time % 1.6f < 0.4f;
                }
                else GameInput.simulatedFire = false;
                if (Time.time > nextPhoto && photo < 14)
                {
                    nextPhoto = Time.time + 4.5f;
                    Vector3 back = -player.transform.forward;
                    pilot.DroneShot($"convidado_{photo}", player.transform.position + back * 2.8f + Vector3.up * 2.4f + player.transform.right * 1.2f, player.transform.position - back * 4f + Vector3.up * 1f, 62f, 700f);
                    photo++;
                }
                if (seen.Contains("estandarte no chão") && Hollows(true) == 0) break;
                yield return null;
            }
            GameInput.simulatedFire = false;
            counting = false;
            foreach (string wanted in new[] { "golpe", "guarda aberta", "desmonte", "escudo quebrado", "estandarte fincado", "estandarte no chão" }) Check(seen.Contains(wanted), "convidado vê: " + wanted);
            pilot.Note("também viu coragem: " + seen.Contains("coragem"));
            Check(arrows > 0, $"convidado vê flechas ({arrows} contagens)");
            Check(telegraphs > 0, $"convidado vê {telegraphs} avisos no chão");
            Check(taken > 0f, $"convidado sente {struckCount} golpes, {taken:0} de dano");
            GameEvents.localDamaged -= Wounded;
            BossFx.telegraphShown -= Shown;
        }

        static void Shown(BossTelegraphData data) => telegraphs++;

        static int Hollows(bool? alive)
        {
            if (Game.enemies == null) return 0;
            int count = 0;
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = 0; i < all.Count; i++) if (all[i] != null && all[i].special is EnemyBehaviourHollow && (alive == null || all[i].isAlive == alive.Value)) count++;
            return count;
        }
    }
}
