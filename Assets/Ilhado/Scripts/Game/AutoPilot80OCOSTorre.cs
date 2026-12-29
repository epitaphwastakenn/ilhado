using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot80OCOS
    {
        static CastleGarrison Keepers(Vector3 place)
        {
            CastleGarrison best = null;
            float nearest = 90f;
            foreach (CastleGarrison one in Object.FindObjectsByType<CastleGarrison>())
            {
                if (one.places.Count == 0) continue;
                float gap = Flat(one.places[0].plan.position - place).magnitude;
                if (gap >= nearest) continue;
                nearest = gap;
                best = one;
            }
            return best;
        }

        static bool Standing(CastleGarrison garrison)
        {
            for (int i = 0; i < garrison.places.Count; i++) if (garrison.places[i].enemy == null) return false;
            return true;
        }

        static string Watchmen(CastleGarrison garrison, out float worstGap, out float worstTurn)
        {
            worstGap = 0f;
            worstTurn = 0f;
            var text = new System.Text.StringBuilder();
            for (int i = 0; i < garrison.places.Count; i++)
            {
                Enemy enemy = garrison.places[i].enemy;
                if (enemy == null || !enemy.isAlive) continue;
                float gap = Vector3.Distance(enemy.transform.position, garrison.places[i].plan.position);
                float turn = Quaternion.Angle(Quaternion.Euler(0f, enemy.transform.eulerAngles.y, 0f), Quaternion.Euler(0f, garrison.places[i].plan.yaw, 0f));
                worstGap = Mathf.Max(worstGap, gap);
                worstTurn = Mathf.Max(worstTurn, turn);
                text.Append($" {enemy.enemyId} {gap:0.0}m {turn:0}g");
            }
            return text.ToString();
        }

        static IEnumerator Tower()
        {
            player.vitals.godMode = true;
            string id = Option("-peca", "torre_vigia");
            bool found = AbismoPlaces.TryStand(id, out AbismoStand stand);
            Check(found, "peça " + id + " no mapa");
            if (!found) yield break;
            Clock(Flag("-ocosNoite"), 0.42f);
            Vector3 gate = Quaternion.Euler(0f, stand.yaw, 0f) * Vector3.forward;
            Vector3 side = new Vector3(gate.z, 0f, -gate.x);
            float reach = Mathf.Max(6f, stand.set.reach);
            player.ServerTeleport(Ground(stand.position - gate * (reach + 34f)) + Vector3.up * 0.3f, stand.yaw);
            yield return new WaitForSeconds(3f);
            CastleGarrison garrison = Keepers(stand.position);
            Check(garrison != null, "guarnição do lugar");
            if (garrison == null) yield break;
            yield return Until(() => Standing(garrison), 25f);
            yield return new WaitForSeconds(5f);
            string places = Watchmen(garrison, out float gap, out float turn);
            Check(Standing(garrison) && gap < 3f, $"{garrison.places.Count} postos ocupados:" + places);
            for (int i = 0; i < garrison.places.Count && i < 8; i++)
            {
                Enemy enemy = garrison.places[i].enemy;
                if (enemy == null) continue;
                Check(enemy.special is EnemyBehaviourHollow, $"posto {i} com {enemy.enemyId}");
                Vector3 ahead = enemy.transform.forward;
                pilot.DroneShot($"{id}_posto{i}_{enemy.enemyId}", enemy.transform.position + ahead * 2.9f + Vector3.up * 1.7f + new Vector3(ahead.z, 0f, -ahead.x) * 1.1f, enemy.transform.position + Vector3.up * 1.1f, 52f, 700f);
            }
            pilot.DroneShot(id + "_paz", Ground(stand.position + gate * (reach + 11f) + side * 6f) + Vector3.up * 2.4f, stand.position + Vector3.up * reach * 0.62f, 62f, 900f);

            Vector3 spot = Ground(stand.position + gate * (reach + 13f)) + Vector3.up * 0.3f;
            int hits = HollowVolley.hits;
            int misses = HollowVolley.misses;
            player.ServerTeleport(spot, stand.yaw + 180f);
            float began = Time.time;
            float shot = -1f;
            float met = -1f;
            int photo = 0;
            while (Time.time - began < 32f)
            {
                float clock = Time.time - began;
                if (shot < 0f && HollowVolley.hits + HollowVolley.misses > hits + misses) shot = clock;
                for (int i = 0; i < garrison.places.Count && met < 0f; i++)
                {
                    Enemy enemy = garrison.places[i].enemy;
                    if (enemy != null && enemy.isAlive && !(enemy.special is EnemyBehaviourHollowArcher) && Vector3.Distance(enemy.transform.position, player.transform.position) < 3.6f) met = clock;
                }
                if (photo < 6 && clock > 1.6f + photo * 4.6f)
                {
                    if (photo % 2 == 0) pilot.DroneShot($"{id}_cerco{photo}", player.transform.position + gate * 3.2f + side * 1.6f + Vector3.up * 2.2f, stand.position + Vector3.up * reach * 0.5f, 60f, 900f);
                    else pilot.DroneShot($"{id}_cerco{photo}", player.transform.position + side * 6.5f + Vector3.up * 2.4f, player.transform.position - gate * 2f + Vector3.up * 1f, 55f, 900f);
                    photo++;
                }
                yield return null;
            }
            pilot.Note($"primeira flecha chega em {shot:0.0} s, {HollowVolley.hits - hits} acertos e {HollowVolley.misses - misses} erros; corpo a corpo em {met:0.0} s");
            bool archers = false;
            for (int i = 0; i < garrison.places.Count; i++) archers |= garrison.places[i].plan.enemyId.StartsWith("arqueiro");
            if (archers) Check(shot >= 0f, "arqueiro atira do alto");
            Check(met >= 0f, "os outros chegam no jogador");

            player.ServerTeleport(Ground(stand.position + gate * (reach + 62f)) + Vector3.up * 0.3f, stand.yaw);
            began = Time.time;
            while (Time.time - began < 70f)
            {
                places = Watchmen(garrison, out gap, out turn);
                if (gap < 3f && turn < 45f) break;
                yield return null;
            }
            Check(gap < 3f && turn < 45f, $"voltam ao posto em {Time.time - began:0} s:" + places);
        }
    }
}
