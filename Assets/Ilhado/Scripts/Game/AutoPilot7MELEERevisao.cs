using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5W
    {
        static void BladeClock(bool night, float phase)
        {
            WorldState world = Game.world;
            float time = night ? world.dayLength.Value + phase * world.nightLength.Value : phase * world.dayLength.Value;
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - time;
        }

        static IEnumerator BladeBosses(AutoPilot pilot, PlayerAgent player)
        {
            if (BladeFlag("-armas", string.Empty).Length > 0) yield return BladePictures(pilot, player);
            Vector3 high = BuildRange(player, 60f);
            MeleeAct act = player.weapon.act;
            var none = new List<Enemy>();
            var group = new List<Enemy>();
            yield return new WaitForSeconds(0.8f);
            foreach (string id in new[] { "espada_longa", "alabarda", "martelo_guerra", "lamina_vermelha" })
            {
                yield return Equip(player, id);
                player.motor.Teleport(high + Vector3.up * 0.1f, 0f);
                yield return new WaitForSeconds(0.5f);
                GameInput.SimulatePress(GameButton.Prone);
                yield return new WaitForSeconds(0.9f);
                bool down = player.motor.isProne;
                group.Add(Dummy("mumia", high + new Vector3(0f, 0.1f, 1.9f), 40f));
                yield return new WaitForSeconds(0.3f);
                float before = Health(group);
                int serial = act.serial;
                float limit = Time.time + 1.6f;
                bool seen = false;
                while (Time.time < limit)
                {
                    if (act.serial == serial) GameInput.simulatedFireFrame = Time.frameCount;
                    if (act.move != null && !seen && act.progress >= act.move.contact)
                    {
                        seen = true;
                        Portrait(player, id + "_deitado", new Vector3(-1.9f, 0.3f, 2.4f), 46f);
                        Picture(id + "_deitado_olho");
                    }
                    Freeze(group);
                    yield return null;
                }
                Expect(down && Health(group) < before - 5f, $"{id}: estocada deitado, {before - Health(group):0} de dano");
                Sweep(group);
                GameInput.SimulatePress(GameButton.Prone);
                yield return new WaitForSeconds(0.9f);
            }
            Vector3 site = new Vector3(60f, 0f, 60f);
            foreach (string id in BladeFlag("-chefes", "rei_gosma,caranguejo_colossal,arvore_ancia").Split(','))
            {
                site.y = Game.terrain.GetHeight(site.x, site.z);
                BossBase boss = Game.bosses.ServerSpawnDebug(id, site);
                if (boss == null)
                {
                    Expect(false, "chefe " + id);
                    continue;
                }
                float limit = Time.time + 20f;
                while (Time.time < limit && (boss.isIntro || boss.invulnerable.Value)) yield return null;
                foreach (string blade in new[] { "espada_curta", "presa_venenosa" })
                {
                    yield return Equip(player, blade);
                    float before = boss.health.Value;
                    limit = Time.time + 3.5f;
                    int shots = 0;
                    while (Time.time < limit && boss != null && boss.isAlive)
                    {
                        Vector3 away = Vector3.ProjectOnPlane(player.transform.position - boss.transform.position, Vector3.up);
                        if (away.magnitude > boss.radius + 2.2f || away.magnitude < boss.radius)
                        {
                            Vector3 spot = boss.transform.position + (away.sqrMagnitude > 0.1f ? away.normalized : Vector3.back) * (boss.radius + 1.1f);
                            spot.y = Mathf.Max(boss.transform.position.y, Game.terrain.GetHeight(spot.x, spot.z)) + 0.1f;
                            Vector3 look = boss.transform.position - spot;
                            player.motor.Teleport(spot, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
                        }
                        GameInput.simulatedFireFrame = Time.frameCount;
                        if (shots == 0 && act.move != null && act.progress >= act.move.contact)
                        {
                            shots++;
                            Picture(id + "_" + blade);
                        }
                        yield return null;
                    }
                    Expect(before - boss.health.Value > 100f, $"{blade} em {id}: {before - boss.health.Value:0} de dano em 3,5 s");
                }
                yield return Equip(player, "espada_longa");
                yield return new WaitForSeconds(1.5f);
                wantAim = true;
                limit = Time.time + 2f;
                while (Time.time < limit && !act.guarding) yield return null;
                yield return new WaitForSeconds(0.6f);
                Vector3 facing = boss.transform.position - player.transform.position;
                float kept = player.weapon.ServerGuard(new DamageInfo(40f, player.eyePosition, facing.normalized * -1f, DamageSource.Boss).WithAttacker(AttackerKind.Enemy, boss.NetworkObjectId, 0), 40f);
                wantAim = false;
                Expect(act.guarding && Mathf.Abs(kept - 10f) < 0.2f, $"guarda contra {id}: passam {kept:0.0} de 40");
                boss.ServerVanish();
                yield return new WaitForSeconds(0.5f);
            }
        }

        static IEnumerator BladeReview(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 60f);
            WeaponController weapon = player.weapon;
            MeleeAct act = weapon.act;
            var group = new List<Enemy>();
            yield return new WaitForSeconds(0.8f);
            yield return Equip(player, "espada_longa");
            Enemy foe = Dummy("mumia", feet + new Vector3(0f, 0.1f, 1.9f), 0.05f);
            yield return new WaitForSeconds(0.3f);
            float held = 0f;
            GameInput.simulatedFireFrame = Time.frameCount + 1;
            float limit = Time.time + 1.2f;
            while (Time.time < limit)
            {
                held = Mathf.Max(held, act.hold);
                yield return null;
            }
            Expect((foe == null || !foe.isAlive) && held > 0.02f, $"golpe que mata tem pausa e faísca para o anfitrião: pausa de {held * 1000f:0} ms");
            player.vitals.ServerReviveFull();
            player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
            wantMove = Vector2.up;
            bool ran = false;
            limit = Time.time + 1.2f;
            while (Time.time < limit)
            {
                GameInput.simulatedSprint = true;
                ran |= player.motor.isSprinting;
                yield return null;
            }
            wantAim = true;
            float pressed = Time.time;
            limit = Time.time + 1f;
            while (Time.time < limit && !act.guarding) yield return null;
            float wait = Time.time - pressed;
            bool up = act.guarding;
            limit = Time.time + 0.3f;
            while (Time.time < limit) yield return null;
            Expect(ran && up && act.guarding && !player.motor.isSprinting, $"correndo, a guarda sobe em {wait * 1000f:0} ms e a corrida para");
            GameInput.simulatedSprint = false;
            wantMove = Vector2.zero;
            player.vitals.godMode = false;
            player.vitals.OwnerDrainStamina(1000f);
            yield return new WaitForSeconds(0.3f);
            wantAim = false;
            player.vitals.godMode = true;
            yield return Equip(player, "espada_do_heroi");
            player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
            player.vitals.ServerReviveFull();
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.layer = Layers.structure;
            wall.transform.position = feet + new Vector3(0.6f, 1.5f, 9f);
            wall.transform.localScale = new Vector3(0.2f, 3f, 6f);
            Physics.SyncTransforms();
            Enemy hidden = Dummy("mumia", feet + new Vector3(1.15f, 0.1f, 9f), 40f);
            Enemy open = Dummy("mumia", feet + new Vector3(-0.2f, 0.1f, 15f), 40f);
            group.Add(hidden);
            group.Add(open);
            yield return new WaitForSeconds(0.3f);
            float safe = hidden.health.Value;
            float bare = open.health.Value;
            yield return Click(player, 1, group);
            yield return new WaitForSeconds(0.8f);
            Expect(hidden.health.Value >= safe - 0.1f && open.health.Value < bare - 20f, $"meia-lua não atravessa parede: atrás dela {safe - hidden.health.Value:0}, no caminho {bare - open.health.Value:0}");
            Object.Destroy(wall);
            Sweep(group);
            yield return Equip(player, "lamina_azul");
            wantAim = true;
            yield return new WaitForSeconds(0.4f);
            up = weapon.isGuarding;
            player.vitals.godMode = false;
            player.vitals.ServerKill(new DamageInfo(1000f, feet, Vector3.zero, DamageSource.Debug));
            yield return new WaitForSeconds(0.5f);
            bool lowered = !weapon.isGuarding && weapon.act.move == null;
            wantAim = false;
            player.vitals.ServerReviveFull();
            player.vitals.godMode = true;
            player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(0.5f);
            Expect(up && lowered, "morrer de guarda erguida solta a guarda");
            BladeClock(false, 0.4f);
            for (int i = 0; i < allBlades.Length; i++) WorldItem.ServerSpawn(new ItemStack(Game.items.IndexOf(allBlades[i]), 1), feet + new Vector3(i * 0.9f - 4f, 0.3f, 4f));
            yield return new WaitForSeconds(1.2f);
            pilot.DroneShot("chao_dia", feet + new Vector3(0f, 3.2f, 0.4f), feet + new Vector3(0f, 0f, 4f), 60f, 400f);
            yield return null;
            yield return null;
            BladeClock(true, 0.5f);
            yield return new WaitForSeconds(1.5f);
            pilot.DroneShot("chao_noite", feet + new Vector3(0f, 3.2f, 0.4f), feet + new Vector3(0f, 0f, 4f), 60f, 400f);
            yield return null;
            yield return null;
        }
    }
}
