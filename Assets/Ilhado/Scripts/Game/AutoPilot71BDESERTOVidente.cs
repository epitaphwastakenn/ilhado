using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot71BDESERTO
    {
        static IEnumerator Blinks(PlayerAgent prey)
        {
            const BindingFlags hidden = BindingFlags.Instance | BindingFlags.NonPublic;
            MethodInfo blink = typeof(EnemyBehaviourSeer).GetMethod("Blink", hidden);
            FieldInfo goal = typeof(EnemyBehaviourSeer).GetField("goal", hidden);
            prey.vitals.godMode = true;
            int tries = 0;
            int done = 0;
            int locked = 0;
            int level = 0;
            int unreachable = 0;
            int places = 0;
            var corners = new Vector3[128];
            foreach (Deadzone.Shelter shelter in Deadzone.shelters)
            {
                if (shelter.set == null || shelter.set.cleans.Length + shelter.set.secrets.Length == 0) continue;
                var rooms = new List<DeadzoneSet.Spot>(shelter.set.cleans);
                rooms.AddRange(shelter.set.secrets);
                foreach (DeadzoneSet.Spot room in rooms)
                {
                    Vector3 middle = shelter.World(room.position);
                    DeadzoneSet.Spot near = default;
                    float best = 18f;
                    foreach (DeadzoneSet.Spot spot in shelter.set.rooms)
                    {
                        Vector3 point = shelter.World(spot.position);
                        float gap = Vector3.Distance(point, middle);
                        if (gap >= best || Mathf.Abs(point.y - middle.y) > 2f || EnemyBehaviourAlien.Sealed(point)) continue;
                        best = gap;
                        near = spot;
                    }
                    if (best >= 18f) continue;
                    places++;
                    Vector3 stand = shelter.World(near.position);
                    prey.ServerTeleport(stand + Vector3.up * 0.1f, 0f);
                    yield return new WaitForSeconds(1.5f);
                    yield return Until(() => Game.enemies.nav.Ready(stand, 0) && Game.enemies.nav.idle, 25f);
                    if (!Game.enemies.nav.Sample(stand + Vector3.right * 1.5f, 2.5f, 0, out Vector3 feet)) feet = stand;
                    Enemy enemy = Game.enemies.ServerSpawn("vidente", feet, 1f, true);
                    yield return null;
                    enemy.enabled = false;
                    var seer = (EnemyBehaviourSeer)enemy.special;
                    for (int i = 0; i < 60; i++)
                    {
                        tries++;
                        bool moved = (bool)blink.Invoke(seer, new object[] { prey, feet });
                        seer.ServerStage(0);
                        yield return null;
                        if (!moved) continue;
                        done++;
                        var to = (Vector3)goal.GetValue(seer);
                        if (EnemyBehaviourAlien.Sealed(to)) locked++;
                        if (Mathf.Abs(to.y - feet.y) > 1.4f) level++;
                        if (Game.enemies.nav.FindRoute(feet, to, 0, corners, out _) == NavRoute.Partial) unreachable++;
                    }
                    enemy.NetworkObject.Despawn(true);
                }
            }
            prey.vitals.godMode = false;
            Check(places > 2 && done > 20, $"sumiço ao lado de {places} salas fechadas ou limpas: {done} destinos em {tries} tentativas");
            Check(locked == 0 && level == 0 && unreachable == 0, $"destinos em sala fechada ou limpa {locked}, em outro andar {level}, sem caminho a pé {unreachable}");
        }

        static IEnumerator Seer(PlayerAgent prey, string who)
        {
            Vector3 spot = Open();
            Clear();
            yield return Fresh(prey, spot);
            Enemy enemy = Bring("vidente", prey, spot, 10f);
            Check(enemy != null, "prefab vidente");
            if (enemy == null) yield break;
            float health = prey.vitals.health.Value;
            yield return Until(() => enemy.special.phase.Value == 1, 20f);
            Check(enemy.special.phase.Value == 1, $"{who}: vidente carrega a {Flat(enemy.transform.position - prey.transform.position).magnitude:0.0} m");
            if (prey.isLocal)
            {
                yield return new WaitForSeconds(0.9f);
                pilot.Shot("vidente_c_carregando");
                yield return Until(() => enemy.special.phase.Value == 2, 2f);
                yield return new WaitForSeconds(0.25f);
                pilot.Shot("vidente_c_esfera");
            }
            yield return new WaitForSeconds(2.2f);
            float lost = health - prey.vitals.health.Value;
            Check(lost > 5f && lost < 45f, $"{who}: esfera em jogador parado tirou {lost:0} de vida");
            Vector3 before = enemy.transform.position;
            yield return Until(() => enemy.special.phase.Value == 0, 4f);
            enemy.ApplyDamage(new DamageInfo(enemy.healthMax.Value * 0.2f, enemy.transform.position + Vector3.up * 0.8f, Vector3.forward, DamageSource.Bullet));
            yield return Until(() => enemy.special.phase.Value == 4, 12f);
            yield return new WaitForSeconds(0.7f);
            float moved = Flat(enemy.transform.position - before).magnitude;
            float gap = Flat(enemy.transform.position - prey.transform.position).magnitude;
            Check(moved > 2f && moved < 18f && gap > 3.5f, $"ferido, some e reaparece a {moved:0.0} m, longe {gap:0.0} m do jogador");
            yield return Until(() => enemy.special.phase.Value == 1, 15f);
            yield return new WaitForSeconds(0.4f);
            Vector3 orb = enemy.transform.TransformPoint(enemy.headCenter);
            enemy.ApplyDamage(new DamageInfo(enemy.healthMax.Value * 0.12f, orb, Vector3.forward, DamageSource.Bullet, true));
            Check(enemy.special.phase.Value == 5, "tiro no olho durante a carga quebra a carga e atordoa");
            yield return new WaitForSeconds(2.4f);
            Vector3 start = prey.transform.position;
            prey.ServerTeleport(enemy.transform.position + (start - enemy.transform.position).normalized * 1.8f + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(0.3f);
            start = prey.transform.position;
            bool pulsed = false;
            float farthest = 0f;
            for (float end = Time.time + 9f; Time.time < end;)
            {
                pulsed |= enemy.special.phase.Value == 6;
                if (pulsed) farthest = Mathf.Max(farthest, Flat(prey.transform.position - start).magnitude);
                yield return null;
            }
            Check(pulsed && farthest < 7f, $"{who}: de perto solta a onda e empurra {farthest:0.0} m");
            Clear();
        }
    }
}
