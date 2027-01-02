using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot89FUNDO
    {
        sealed class Tour
        {
            public string piece;
            public float sea;
            public Vector3[] stops;
        }

        static Vector2 push;
        static bool rising;
        static bool sinking;
        static bool running;
        static int faults;

        static readonly Tour[] tours =
        {
            new Tour { piece = "naufragio", sea = 20f, stops = new[] { V(9, 19.6f, 4), V(7.6f, 0.4f, -1.6f), V(4.2f, 0.5f, 1.6f), V(4.2f, 2.1f, 1.6f), V(4.2f, 0.5f, 1.6f), V(1.2f, 0.4f, 3.4f), V(-2.6f, 1.8f, 11), V(-2.6f, 1.8f, 16), V(-3.4f, 3.3f, 23), V(0.5f, 2.4f, 27), V(3.5f, 2.4f, 24.6f), V(3.5f, 7.2f, 24.6f), V(0, 7.4f, 25), V(-3.5f, 7.4f, 27.9f), V(-3.5f, 9.6f, 27.9f), V(2.6f, 10, 28), V(-3.5f, 9.6f, 27.9f), V(-3.5f, 7.4f, 27.9f), V(0, 7.4f, 25), V(0, 7.3f, 20), V(3.5f, 7.6f, 18.7f), V(3.5f, 10.8f, 18.7f), V(-3.5f, 10.8f, 18.7f), V(-3.5f, 14, 18.7f), V(0, 14.2f, 16), V(0, 14.4f, 12), V(0, 19.4f, 6) } },
            new Tour { piece = "naufragio", sea = 20f, stops = new[] { V(-12, 19.5f, -4), V(-13.2f, 9.4f, -11.6f), V(-14.5f, 3, -12.5f), V(-10.5f, 2.2f, -5), V(-4, 4, 0), V(-4, 19, 0) } },
            new Tour { piece = "aviao_afundado", sea = 11f, stops = new[] { V(9.5f, 10.5f, -4), V(11, 0.4f, -3.4f), V(7.6f, 0.5f, -2.6f), V(7.6f, 2.1f, -2.6f), V(7.6f, 0.5f, -2.6f), V(8.8f, 0.6f, -6), V(4.2f, 2, -6), V(3, 2.2f, -5), V(-1.4f, 2.7f, -2.7f), V(-2.2f, 3, -4.1f), V(-0.6f, 2.8f, -1.2f), V(1.2f, 2.6f, 2.2f), V(3, 2, 5.7f), V(4.5f, 1.7f, 8.5f), V(4.8f, 4.6f, 9.1f), V(5, 10.5f, 10) } },
            new Tour { piece = "ossada", sea = 13f, stops = new[] { V(-11, 12.5f, -9), V(-13.6f, 0.4f, -9), V(-10.5f, 0.5f, -6.5f), V(-10.5f, 2.1f, -6.5f), V(-10.5f, 0.5f, -6.5f), V(-5, 1.2f, 0), V(0.4f, 1.2f, 1), V(0.8f, 1, 6), V(6.6f, 1.1f, 7.6f), V(9.6f, 1.3f, 12), V(10.5f, 2.6f, 13.5f), V(9.6f, 1.3f, 12), V(6.6f, 1.1f, 7.6f), V(3, 12.5f, 0) } },
            new Tour { piece = "templo_raso", sea = 0f, stops = new[] { V(0, -0.6f, -27), V(0, -3.4f, -23), V(0, -3.6f, -18), V(1, -2.4f, -14), V(-3.5f, -2.2f, -17.2f), V(0, -3.6f, -18), V(0, -3.4f, -23), V(0, -0.6f, -27) } }
        };

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        static string N(Vector3 point) => string.Format(CultureInfo.InvariantCulture, "({0:0.0} {1:0.0} {2:0.0})", point.x, point.y, point.z);

        static string Option(string flag, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        public static void Register()
        {
            AutoPilot.RegisterMode("fundoProva", (pilot, player, t) =>
            {
                if (running)
                {
                    GameInput.simulatedMove = push;
                    GameInput.simulatedRise = rising;
                    GameInput.simulatedCrouch = sinking;
                }
                if (t > 1.5f && pilot.Once("fundoProva")) pilot.StartCoroutine(Run(pilot, player));
            });
        }

        static void Tell(AutoPilot pilot, string line)
        {
            pilot.Note(line);
            Debug.Log("FUNDO " + line);
        }

        static IEnumerator Run(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            running = true;
            player.vitals.godMode = true;
            string wanted = Option("-lugar", string.Empty);
            var seen = new List<AbismoStand>();
            foreach (AbismoStand stand in new List<AbismoStand>(AbismoPlaces.stands)) if (System.Array.Exists(SeaCatalog.For(Game.terrain.biome).ToArray(), place => place.piece == stand.id)) seen.Add(stand);
            Tell(pilot, $"lugares do mar: {seen.Count}");
            if (Option("-parte", "tudo") != "nado")
            {
                foreach (AbismoStand stand in seen)
                {
                    if (wanted.Length > 0 && stand.id != wanted) continue;
                    yield return Crates(pilot, player, stand);
                }
            }
            foreach (Tour tour in tours)
            {
                int at = seen.FindIndex(stand => stand.id == tour.piece);
                if (at < 0 || wanted.Length > 0 && tour.piece != wanted) continue;
                yield return Swim(pilot, player, seen[at], tour);
            }
            Tell(pilot, faults == 0 ? "TUDO CERTO" : $"FALHAS {faults}");
            running = false;
            yield return null;
            Application.Quit();
        }

        static IEnumerator Crates(AutoPilot pilot, PlayerAgent player, AbismoStand stand)
        {
            push = Vector2.zero;
            player.ServerTeleport(stand.World(new Vector3(0f, stand.set.pockets.Length > 0 ? 9f : 2f, 0f)), 0f);
            yield return new WaitForSeconds(3f);
            int planned = stand.set.crates.Length;
            int found = 0;
            foreach (LootCrate crate in Object.FindObjectsByType<LootCrate>(FindObjectsInactive.Exclude))
            {
                Vector3 local = stand.Local(crate.transform.position);
                int spot = System.Array.FindIndex(stand.set.crates, one => Vector3.Distance(one.position, local) < 1.2f);
                if (spot < 0) continue;
                found++;
                bool open = false;
                int side = 0;
                for (; side < 4 && !open; side++)
                {
                    Vector3 front = crate.transform.position + Quaternion.Euler(0f, side * 90f, 0f) * crate.transform.forward * 1.35f + Vector3.up * 0.15f;
                    if (Physics.CheckCapsule(front + Vector3.up * 0.4f, front + Vector3.up * 1.4f, 0.28f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                    player.ServerTeleport(front, 0f);
                    yield return new WaitForSeconds(0.5f);
                    Vector3 way = crate.transform.position + Vector3.up * 0.3f - player.eyePosition;
                    player.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg);
                    crate.Interact(player);
                    for (float wait = 0f; wait < 1.2f && ContainerBase.current != crate; wait += Time.deltaTime) yield return null;
                    open = ContainerBase.current == crate;
                }
                List<ItemStack> inside = crate.ServerTakeAll();
                var names = new List<string>();
                foreach (ItemStack stack in inside) names.Add((Game.data.items.Get(stack.item) != null ? Game.data.items.Get(stack.item).id : "?") + "x" + stack.amount);
                bool good = open && inside.Count > 0;
                if (!good) faults++;
                Tell(pilot, $"{(good ? "caixa" : "FALHA caixa")} {stand.id} {stand.set.crates[spot].kind} tabela={crate.tableId} abriu={open} lado={side} itens={inside.Count} [{string.Join(", ", names)}] em {N(local)}");
                crate.ServerMarkChanged();
                if (Game.ui != null) Game.ui.CloseAll();
                yield return new WaitForSeconds(0.3f);
            }
            if (found < planned)
            {
                faults++;
                Tell(pilot, $"FALHA {stand.id}: {found} caixas no mundo de {planned} da planta");
            }
            else Tell(pilot, $"{stand.id}: {found} de {planned} caixas");
        }

        static IEnumerator Go(PlayerAgent player, Vector3 goal, float limit, float near, System.Action<bool> done)
        {
            float best = float.MaxValue;
            float stuck = 0f;
            for (float clock = 0f; clock < limit; clock += Time.deltaTime)
            {
                Vector3 way = goal - player.transform.position;
                float flat = new Vector2(way.x, way.z).magnitude;
                if (flat < near && Mathf.Abs(way.y) < near + 0.35f)
                {
                    push = Vector2.zero;
                    rising = sinking = false;
                    done(true);
                    yield break;
                }
                player.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, 0f);
                push = flat > near * 0.6f ? Vector2.up : Vector2.zero;
                rising = way.y > 0.25f;
                sinking = way.y < -0.25f;
                float far = way.magnitude;
                stuck = far < best - 0.05f ? 0f : stuck + Time.deltaTime;
                best = Mathf.Min(best, far);
                if (stuck > 3f) break;
                yield return null;
            }
            push = Vector2.zero;
            rising = sinking = false;
            done(false);
        }

        static IEnumerator Swim(AutoPilot pilot, PlayerAgent player, AbismoStand stand, Tour tour)
        {
            player.ServerTeleport(stand.World(tour.stops[0]), 0f);
            yield return new WaitForSeconds(4f);
            player.ServerTeleport(stand.World(tour.stops[0]), 0f);
            yield return new WaitForSeconds(1.5f);
            Time.captureDeltaTime = 0.02f;
            var breath = player.GetComponent<PlayerBreath>();
            float least = 1f;
            float held = 0f;
            float longest = 0f;
            bool whole = true;
            int strays = 0;
            int lost = 0;
            var random = new System.Random(7);
            for (int i = 1; i < tour.stops.Length; i++)
            {
                bool arrived = false;
                bool finished = false;
                IEnumerator step = Go(player, stand.World(tour.stops[i]), 45f, 0.75f, ok => { arrived = ok; finished = true; });
                while (!finished && step.MoveNext())
                {
                    held = breath.isSubmerged ? held + Time.deltaTime : 0f;
                    longest = Mathf.Max(longest, held);
                    least = Mathf.Min(least, breath.serverAir);
                    yield return step.Current;
                }
                if (!arrived)
                {
                    whole = false;
                    faults++;
                    Tell(pilot, $"FALHA {tour.piece} nado parou em {N(stand.Local(player.transform.position))} indo para {N(tour.stops[i])} de {N(tour.stops[i - 1])}");
                    player.ServerTeleport(stand.World(tour.stops[i]), 0f);
                    yield return new WaitForSeconds(0.4f);
                }
                if (AirPockets.LevelAt(stand.World(tour.stops[i]), out float pool) && pool - stand.World(tour.stops[i]).y < 1.6f)
                {
                    rising = true;
                    for (float wait = 0f; wait < 4f && breath.isSubmerged; wait += Time.deltaTime) yield return null;
                    yield return new WaitForSeconds(1.5f);
                    rising = false;
                    held = breath.isSubmerged ? held : 0f;
                }
                if (held <= 0f) Tell(pilot, $"   {tour.piece} respira em {N(stand.Local(player.transform.position))}, folego {breath.serverAir:0.00}");
            }
            Tell(pilot, $"{tour.piece} volta {(whole ? "inteira" : "com falha")}: mais longo sem ar {longest:0.0} s, folego minimo {least:0.00}");
            for (int i = 1; i < tour.stops.Length - 1; i++)
            {
                for (int turn = 0; turn < 1; turn++)
                {
                    player.ServerTeleport(stand.World(tour.stops[i]), 0f);
                    yield return new WaitForSeconds(0.2f);
                    float yaw = (float)random.NextDouble() * 360f;
                    player.motor.Face(yaw, 0f);
                    for (float clock = 0f; clock < 2.6f; clock += Time.deltaTime)
                    {
                        push = Vector2.up;
                        rising = i % 3 == 0;
                        sinking = i % 3 == 1;
                        yield return null;
                    }
                    strays++;
                    Vector3 far = player.transform.position;
                    bool back = false;
                    yield return Go(player, stand.World(tour.stops[i]), 12f, 1.2f, ok => back = ok);
                    if (!back) yield return Go(player, far + Vector3.up * 6f, 16f, 1.5f, ok => back = ok || player.transform.position.y > far.y + 2.5f);
                    if (back) continue;
                    lost++;
                    Tell(pilot, $"   {tour.piece} nao voltou de {N(stand.Local(far))} para {N(tour.stops[i])}, ficou em {N(stand.Local(player.transform.position))}");
                }
            }
            Time.captureDeltaTime = 0f;
            Tell(pilot, $"{tour.piece} solto ao acaso {strays} vezes, sem volta {lost}");
        }
    }
}
