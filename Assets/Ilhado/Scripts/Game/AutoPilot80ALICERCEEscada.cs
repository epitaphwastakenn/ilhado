using System.Collections;
using System.Text;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot80ALICERCEEscada
    {
        static readonly float[] floors = { 0.12f, 4.4f, 8.6f, 12.62f };
        static readonly float[] starts = { 62f, 223.94f, 25.89f };
        static readonly float[] reaches = { 2.45f, 2.95f, 3.4f };

        const float swing = 115.94f;

        public static void Register()
        {
            AutoPilot.RegisterMode("abismoDegraus", (pilot, player, t) =>
            {
                if (t < 1.5f || !pilot.Once("abismoDegraus")) return;
                pilot.StartCoroutine(Run(pilot, player));
            });
        }

        static IEnumerator Run(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            if (!AbismoPlaces.TryStand("torre_vigia", out AbismoStand stand))
            {
                pilot.Note("FALHA sem torre de vigia no mundo");
                pilot.Leave();
                yield break;
            }
            Vector3 ground = stand.World(new Vector3(2.6f, 0.3f, 7.4f));
            player.ServerTeleport(ground, 0f);
            EnemyNav nav = Game.enemies.nav;
            for (float clock = 0f; clock < 25f && !nav.Ready(stand.position, 0); clock += 0.5f) yield return new WaitForSeconds(0.5f);
            yield return new WaitForSeconds(3f);
            for (int size = 0; size < 3; size++)
            {
                if (!nav.Ready(stand.position, size)) pilot.Note($"corpo {size}: malha ainda não pedida");
                for (int flight = 0; flight < 3; flight++)
                {
                    foreach (float reach in reaches)
                    {
                        var line = new StringBuilder($"corpo {size} lance {flight + 1} raio {reach:0.00} ");
                        for (int k = -2; k <= 22; k++)
                        {
                            float share = Mathf.Clamp01(k / 20f);
                            float angle = (starts[flight] + swing * k / 20f) * Mathf.Deg2Rad;
                            Vector3 local = new Vector3(Mathf.Sin(angle) * reach, Mathf.Lerp(floors[flight], floors[flight + 1], share), Mathf.Cos(angle) * reach);
                            Vector3 spot = stand.World(local);
                            bool found = nav.Sample(spot, 0.6f, size, out Vector3 hit) && Mathf.Abs(hit.y - spot.y) < 0.45f && new Vector2(hit.x - spot.x, hit.z - spot.z).magnitude < 0.35f;
                            line.Append(found ? '#' : '.');
                        }
                        pilot.Note(line.ToString());
                    }
                }
                yield return null;
            }
            var corners = new Vector3[64];
            for (int floor = 3; floor >= 1; floor--)
            {
                Vector3 from = stand.World(new Vector3(-1.2f, floors[floor] + 0.1f, -1.2f));
                NavRoute route = NavRoute.Busy;
                int count = 0;
                while (route == NavRoute.Busy)
                {
                    yield return null;
                    route = nav.FindRoute(from, ground, 0, corners, out count);
                }
                Vector3 last = count > 0 ? stand.Local(corners[count - 1]) : Vector3.zero;
                pilot.Note($"andar {floor} até a porta: {route}, {count} cantos, termina em ({last.x:0.0}, {last.y:0.0}, {last.z:0.0}) ângulo {Mathf.Repeat(Mathf.Atan2(last.x, last.z) * Mathf.Rad2Deg, 360f):0}");
            }
            foreach (CastleGarrison garrison in Object.FindObjectsByType<CastleGarrison>(FindObjectsInactive.Exclude))
            {
                foreach (CastleGarrison.Post post in garrison.places)
                {
                    if ((post.plan.position - stand.position).sqrMagnitude > 400f || post.enemy == null) continue;
                    CharacterController body = post.enemy.GetComponent<CharacterController>();
                    pilot.Note($"{post.plan.enemyId}: raio {body.radius:0.00}, altura {body.height:0.00}, degrau {body.stepOffset:0.00}, corpo {post.enemy.bodySize}, em {stand.Local(post.enemy.transform.position):F1}");
                }
            }
            yield return Follow(pilot, player, stand, ground);
            pilot.Leave();
        }

        static IEnumerator Follow(AutoPilot pilot, PlayerAgent player, AbismoStand stand, Vector3 ground)
        {
            foreach (Enemy guard in Object.FindObjectsByType<Enemy>(FindObjectsInactive.Exclude))
            {
                Vector3 local = stand.Local(guard.transform.position);
                if (!guard.isAlive || guard.isRanged || guard.special is EnemyBehaviourHollowArcher || local.y < 3f || new Vector2(local.x, local.z).magnitude > 6f) continue;
                guard.leashRange = 0f;
                for (float clock = 0f; clock < 30f && guard != null && guard.isAlive; clock += 1f)
                {
                    guard.ServerHunt(player);
                    guard.ServerAlert(player);
                    yield return new WaitForSeconds(1f);
                    local = stand.Local(guard.transform.position);
                    if ((int)clock % 3 == 0) pilot.Note($"   {guard.enemyId} {clock:0}s em ({local.x:0.0}, {local.y:0.0}, {local.z:0.0}) ângulo {Mathf.Repeat(Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg, 360f):0} raio {new Vector2(local.x, local.z).magnitude:0.0}, humor {guard.mood}, alvo {guard.target != null}");
                }
                yield break;
            }
        }
    }
}
