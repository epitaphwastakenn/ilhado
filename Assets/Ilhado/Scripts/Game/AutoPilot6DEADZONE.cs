using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot6DEADZONE
    {
        static int passed;
        static int failed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            passed = 0;
            failed = 0;
            reel = 0;
            lens = null;
            told = 0;
            steering = false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            BootGuest();
            AutoPilot.RegisterMode("dzPlan", (pilot, player, t) => Begin(pilot, t, () => Plan(pilot)));
            AutoPilot.RegisterMode("dzProve", (pilot, player, t) => Begin(pilot, t, () => Prove(pilot, player)));
            AutoPilot.RegisterMode("dzShots", (pilot, player, t) => Begin(pilot, t, () => Shots(pilot, player)));
            AutoPilot.RegisterMode("dzMobs", (pilot, player, t) => Begin(pilot, t, () => Mobs(pilot, player)));
            AutoPilot.RegisterMode("dzLab", (pilot, player, t) =>
            {
                Begin(pilot, t, () => Lab(pilot, player));
                if (steering) AutoPilot6VEIC.Steer();
            });
            AutoPilot.RegisterMode("dzRede", (pilot, player, t) => { if (Game.isServer) Begin(pilot, t, () => Together(pilot, player)); });
        }

        static void Begin(AutoPilot pilot, float t, System.Func<IEnumerator> routine)
        {
            if (t > 1f && pilot.Once("dzStart")) pilot.StartCoroutine(routine());
        }

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static void Summary(AutoPilot pilot, string label) => pilot.Note($"resultado {label}: {passed} OK, {failed} falhas");

        static Dictionary<int, Vector3> NatureOutside(Vector3 center, float reach)
        {
            var result = new Dictionary<int, Vector3>();
            foreach (ResourceNode node in Object.FindObjectsByType<ResourceNode>(FindObjectsInactive.Exclude))
            {
                Vector3 offset = node.transform.position - center;
                offset.y = 0f;
                if (offset.magnitude > reach) result[node.nodeId] = node.transform.position;
            }
            return result;
        }

        static IEnumerator Plan(AutoPilot pilot)
        {
            TerrainGenerator terrain = Game.terrain;
            int[] seeds = { 7, 42, 1337, 5, 99, 2024 };
            foreach (int map in new[] { pilot.mapNumber })
            {
                foreach (int seed in seeds)
                {
                    MapDefinition definition = Game.data.Map(map);
                    terrain.guestChooser = null;
                    terrain.GenerateWorld(definition, seed, 2);
                    yield return null;
                    bool planned = Game.pois.TryFind(PoiKind.DeadZone, out PoiInfo zone);
                    float relief = 0f;
                    if (planned) relief = zone.position.y;
                    Check(pilot, planned && Deadzone.exists, $"mapa {map} semente {seed} geração 2: zona em {zone.position} nível {relief:0.0}, alcance {new Vector2(zone.position.x, zone.position.z).magnitude / terrain.islandRadius:0.00}, saídas {(planned ? Game.pois.siteList[zone.index].gates.Count : 0)}, cavernas {terrain.caves.Count}, tempo {terrain.lastGenerationMilliseconds} ms");
                    terrain.GenerateWorld(definition, seed, 1);
                    yield return null;
                    int doors = Game.pois.doorways.Count;
                    Dictionary<int, Vector3> before = NatureOutside(Vector3.zero, 0f);
                    terrain.guestChooser = spots => PoiDeadZone.FreeSlot(spots, null);
                    terrain.GenerateWorld(definition, seed, 1);
                    yield return null;
                    if (!Deadzone.exists)
                    {
                        Check(pilot, false, $"mapa {map} semente {seed} geração 1: nenhum lugar livre ({terrain.guestReport})");
                        continue;
                    }
                    Vector3 center = Deadzone.center;
                    Dictionary<int, Vector3> after = NatureOutside(center, 0f);
                    int moved = 0;
                    int hidden = 0;
                    foreach (KeyValuePair<int, Vector3> pair in before)
                    {
                        Vector3 offset = pair.Value - center;
                        offset.y = 0f;
                        bool inside = offset.magnitude < DeadzoneGround.reach + 3f;
                        if (after.TryGetValue(pair.Key, out Vector3 now))
                        {
                            if ((now - pair.Value).sqrMagnitude > 0.0001f || inside) moved++;
                        }
                        else if (inside) hidden++;
                        else moved++;
                    }
                    int extra = 0;
                    foreach (int id in after.Keys) if (!before.ContainsKey(id)) extra++;
                    Check(pilot, moved == 0 && extra == 0 && Game.pois.doorways.Count == doors, $"mapa {map} semente {seed} geração 1: {terrain.guestReport}, escolhido {center}, natureza movida {moved}, nova {extra}, retirada {hidden}, tempo {terrain.lastGenerationMilliseconds} ms");
                }
            }
            Summary(pilot, "dzPlan");
            pilot.Leave();
        }
    }
}
