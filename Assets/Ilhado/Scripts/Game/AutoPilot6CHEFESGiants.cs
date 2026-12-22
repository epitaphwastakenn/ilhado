using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6CHEFES
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterGiants()
        {
            Mode("chTodos", EveryGiant);
            Mode("chCarro", CrushCar);
        }

        static IEnumerator EveryGiant()
        {
            yield return new WaitForSeconds(1f);
            ChallengeAltar altar = ChallengeAltar.all[int.Parse(Option("-chIndice", "0"))];
            string[] ids = Option("-chIds", string.Join(",", AltarSystem.GuardiansOf(Game.world.map.biome))).Split(',');
            Vector3 middle = altar.transform.position;
            Vector3 side = altar.transform.rotation * Quaternion.Euler(0f, 60f, 0f) * Vector3.forward;
            foreach (string id in ids)
            {
                altar.enemyId.Value = new Unity.Collections.FixedString32Bytes(id);
                altar.readyDay.Value = 0;
                yield return new WaitForSeconds(0.4f);
                yield return Go(middle + side * 7f);
                yield return new WaitForSeconds(1.2f);
                Lens(id + "_eco", middle + side * 7f + Vector3.up * 2.4f, middle + Vector3.up * 2.9f, 52f);
                pilot.StartCoroutine(Watch(id, altar));
                yield return Fight(altar);
                yield return new WaitForSeconds(0.6f);
                foreach (WorldItem item in Object.FindObjectsByType<WorldItem>()) if (item.IsSpawned) item.NetworkObject.Despawn(true);
            }
        }

        static IEnumerator Watch(string id, ChallengeAltar altar)
        {
            while (altar.phase != AltarState.Active) yield return null;
            foreach (float wait in new[] { 1.2f, 2.5f, 3f })
            {
                yield return new WaitForSeconds(wait);
                List<Enemy> three = Champions(altar);
                if (three.Count == 0) yield break;
                Vector3 focus = player.transform.position + Vector3.up * 1.6f;
                Vector3 away = Quaternion.Euler(0f, 70f, 0f) * (focus - three[0].transform.position);
                away.y = 0f;
                away = away.sqrMagnitude < 0.01f ? Vector3.forward : away.normalized;
                Lens($"{id}_luta_{wait:0}", focus + away * 11f + Vector3.up * 3.5f, focus, 62f);
            }
        }

        static IEnumerator CrushCar()
        {
            string id = Option("-chBoss", Game.world.map.bosses[0]);
            Vector3 arena = Game.pois.bossArena;
            yield return Go(arena + new Vector3(260f, 0f, 90f));
            BossBase boss = Game.bosses.ServerSpawnDebug(id, arena);
            yield return new WaitForSeconds(boss.introDuration + 1f);
            Vector3 spot = Grounded(boss.transform.position + boss.forward * 3f);
            Vehicle car = VehicleSystem.instance.Spawn("carro", spot + Vector3.up * 0.6f, Quaternion.identity, Swatch.ClothRed);
            float whole = car.health.Value;
            boss.ServerMarchNow();
            float until = Time.time + 20f;
            while (Time.time < until && car != null && car.health.Value > 0f && Mathf.Approximately(car.health.Value, whole)) yield return new WaitForSeconds(0.5f);
            Check(car == null || car.health.Value < whole, $"{id} amassou o carro: {whole:0} para {(car != null ? car.health.Value : 0f):0}");
        }
    }
}
