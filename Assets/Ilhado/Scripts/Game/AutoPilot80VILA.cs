using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot80VILA
    {
        struct View
        {
            public string piece;
            public string name;
            public Vector3 eye;
            public Vector3 look;
            public float fov;
        }

        static Vector2 walk;

        public static void Register()
        {
            Mode("vilaFotos", Photos);
            Mode("vilaElevador", Ride);
            Mode("vilaPassos", Paths);
            Mode("vilaTudo", Whole);
        }

        static void Mode(string flag, System.Func<AutoPilot, PlayerAgent, IEnumerator> run)
        {
            AutoPilot.RegisterMode(flag, (pilot, player, t) =>
            {
                GameInput.simulatedMove = walk;
                if (t < 1.5f || !pilot.Once(flag)) return;
                pilot.StartCoroutine(Then(pilot, run(pilot, player)));
            });
        }

        static IEnumerator Then(AutoPilot pilot, IEnumerator steps)
        {
            yield return steps;
            pilot.Leave();
        }

        static IEnumerator Whole(AutoPilot pilot, PlayerAgent player)
        {
            yield return Ride(pilot, player);
            yield return Paths(pilot, player);
            yield return Photos(pilot, player);
        }

        static string Option(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, key);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static void SetPhase(float phase)
        {
            WorldState world = Game.world;
            var anchor = typeof(WorldState).GetField("cycleAnchor", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)?.GetValue(world) as Unity.Netcode.NetworkVariable<double>;
            if (anchor == null) return;
            float wanted = phase < 1f ? world.dayLength.Value * phase : world.dayLength.Value + world.nightLength.Value * (phase - 1f);
            anchor.Value += world.cycleTime - wanted;
        }

        static View Town(string name, float ex, float ey, float ez, float lx, float ly, float lz, float fov = 66f) => new View { piece = "vila", name = name, eye = new Vector3(ex, ey, ez), look = new Vector3(lx, ly, lz), fov = fov };

        static View Base(string name, float ex, float ey, float ez, float lx, float ly, float lz, float fov = 66f) => new View { piece = "ferro", name = name, eye = new Vector3(ex, ey, ez), look = new Vector3(lx, ly, lz), fov = fov };

        static List<View> Views()
        {
            var views = new List<View>
            {
                Town("cima", -95f, 78f, 60f, -4f, 2f, 0f, 52f),
                Town("chegada", 2.5f, 1.9f, 60f, -1f, 5f, 0f),
                Town("praca", -3f, 1.9f, 15.5f, 6f, 3.4f, -14f),
                Town("praca2", 4f, 1.9f, -15.5f, -10f, 4f, 10f),
                Town("capela", -20f, 1.9f, -1f, -55f, 6f, 2f),
                Town("mestre", 20f, 1.9f, 1f, 50f, 4.5f, 0f),
                Town("lago", 58f, 2f, -22f, 36f, 2.5f, -48f),
                Town("banca", 3.2f, 1.8f, -3.4f, 10.2f, 1.8f, -9.6f),
                Town("sul", -2.5f, 1.9f, -78f, 1f, 5f, -20f),
                Town("coreto", 30f, 2f, 40f, 46f, 2.5f, 46f),
                Base("cima", -76f, 46f, 66f, 0f, 6f, -6f, 56f),
                Base("portao", 3f, 1.75f, 66f, -2f, 5f, 40f),
                Base("avenida", 0.4f, 1.75f, 40f, 0f, 9f, 0f),
                Base("heli", 18f, 1.75f, -9f, 34f, 1.5f, -21f),
                Base("elevador", -9f, 1.75f, 0f, 2f, 9f, -20f),
                Base("comando", 3f, 1.75f, 22f, 27f, 4f, 6f),
                Base("mapas", 36f, 1.95f, 11f, 29f, 1.2f, 3f, 74f),
                Base("gabinete", 36f, 5.8f, 11f, 28f, 4.8f, 2f, 74f),
                Base("oficina", -27f, 1.85f, -7f, -40f, 2.4f, -18f, 74f),
                Base("refeitorio", -27f, 1.95f, 29f, -34f, 1.2f, 22f, 74f),
                Base("paiol", -6f, 1.75f, -30f, -14f, 1.8f, -42f),
                Base("torre", 23.4f, 10.1f, 38.6f, 6f, 5f, 0f)
            };
            var done = new HashSet<string> { "vila", "ferro" };
            foreach (AbismoStand stand in AbismoPlaces.stands)
            {
                AbismoSet set = stand.set;
                if (set.pieces.Length > 0 || set.reach < 6f || !small.Contains(set.name.Replace("(Clone)", string.Empty)) || !done.Add(set.name)) continue;
                float far = Mathf.Clamp(set.reach, 9f, 26f);
                views.Add(new View { piece = set.id, name = "frente", eye = new Vector3(far * 0.42f, 1.75f, far * 1.02f), look = new Vector3(0f, 3.4f, 0f), fov = 66f });
                views.Add(new View { piece = set.id, name = "lado", eye = new Vector3(-far * 0.95f, 4.5f, far * 0.55f), look = new Vector3(0f, 2.6f, 0f), fov = 60f });
            }
            return views;
        }

        static readonly HashSet<string> small = new HashSet<string> { "farol_lume", "farol_lume_2", "aqueduto", "aqueduto_2", "necropole", "circulo", "circulo_2", "santuario", "santuario_partido", "torre_vigia", "torre_rachada", "posto_meridiano", "mina", "mina_2", "moinho", "eremita", "eremita_2", "capela", "capela_2", "escavadores", "escavadores_poco", "escavadores_perdidos", "caravana", "covil_morcegos", "ninho_cristal", "roda_cogumelos", "toca_aranhas", "fosso_lume" };

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            var only = new HashSet<string>(Option("-so", string.Empty).Split(new[] { ',' }, System.StringSplitOptions.RemoveEmptyEntries));
            bool mirrored = Game.terrain.shape.cavernMirrored;
            pilot.Note($"espelho {mirrored}, peças no mundo {AbismoPlaces.stands.Count}");
            List<View> views = Views();
            foreach (string hour in Option("-hora", "0.45").Split(','))
            {
                float phase = float.Parse(hour, CultureInfo.InvariantCulture);
                SetPhase(phase);
                yield return new WaitForSeconds(2f);
                Game.dayNight.Refresh();
                foreach (View view in views)
                {
                    if (only.Count > 0 && !only.Contains(view.piece) && !only.Contains(view.piece + "." + view.name)) continue;
                    if (!AbismoPlaces.TryStand(view.piece, out AbismoStand stand))
                    {
                        pilot.Note("FALHA sem a peça " + view.piece);
                        continue;
                    }
                    bool flip = mirrored && view.piece == "vila";
                    Vector3 eye = stand.World(Flip(view.eye, flip));
                    Vector3 look = stand.World(Flip(view.look, flip));
                    float ground = Game.terrain.GetHeight(eye.x, eye.z);
                    if (view.eye.y < 3f && eye.y < ground + 1.5f) eye.y = ground + 1.7f;
                    player.ServerTeleport(eye - Vector3.up * 1.6f, Quaternion.LookRotation(look - eye).eulerAngles.y);
                    yield return new WaitForSeconds(1.4f);
                    pilot.DroneShot($"{view.piece}_{view.name}_{(phase < 1f ? "dia" : "noite")}", eye, look, view.fov, 1000f);
                    yield return null;
                }
            }
            pilot.Note("OK fotos");
        }

        static Vector3 Flip(Vector3 point, bool flip) => flip ? new Vector3(-point.x, point.y, point.z) : point;

        static IEnumerator Calm(PlayerAgent player)
        {
            while (true)
            {
                if (player != null) Game.enemies.ServerKillAll(player.transform.position, 260f);
                yield return new WaitForSeconds(0.4f);
            }
        }

        static IEnumerator Ride(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = false;
            if (Option("-semInimigos", "0") == "1") pilot.StartCoroutine(Calm(player));
            if (AbismoLift.all.Count == 0)
            {
                pilot.Note("FALHA sem elevador no mapa");
                yield break;
            }
            GameEvents.localDamaged += info => pilot.Note($"dano {info.amount:0.0} {info.source} {info.attackerKind} em {player.transform.position}, inimigo a {(info.point - player.transform.position).magnitude:0.0} m: {DamageSystem.Describe(info)}");
            AbismoLift lift = AbismoLift.all[0];
            Transform cabin = lift.transform.Find("ferro_cabine 1");
            pilot.Note($"elevador com {lift.height:0.0} m, volta em {lift.period:0.0} s, teto a {Game.terrain.CeilingAt(lift.station.x, lift.station.z) - lift.station.y:0.0} m da estação");
            for (float wait = 0f; wait < lift.period + 2f && cabin.localPosition.y > 0.01f; wait += Time.deltaTime) yield return null;
            player.ServerTeleport(cabin.position + Vector3.up * 0.15f + lift.transform.forward * 0.4f, lift.transform.eulerAngles.y);
            yield return new WaitForSeconds(0.4f);
            float health = player.vitals.health.Value;
            float worst = 0f;
            float last = player.transform.position.y;
            int photos = 0;
            for (float time = 0f; time < lift.period * 0.5f + 1.5f; time += Time.deltaTime)
            {
                float gap = player.transform.position.y - cabin.position.y;
                worst = Mathf.Max(worst, Mathf.Abs(gap));
                if (cabin.localPosition.y > lift.height * (0.3f + photos * 0.34f) && photos < 2)
                {
                    pilot.DroneShot("subindo_" + photos, player.eyePosition, player.eyePosition + lift.transform.forward * 5f - Vector3.up * 1.6f, 74f, 1000f);
                    photos++;
                }
                last = Mathf.Max(last, player.transform.position.y);
                if (cabin.localPosition.y > lift.height - 0.01f) break;
                yield return null;
            }
            yield return new WaitForSeconds(0.5f);
            float off = Vector3.Distance(player.transform.position, cabin.position);
            pilot.Note($"{(off < 2.5f && player.vitals.health.Value > health - 0.5f ? "OK" : "FALHA")} subida: jogador a {player.transform.position.y - lift.transform.position.y:0.0} m, a {off:0.0} m da cabine, maior folga {worst:0.00} m, vida {health:0} para {player.vitals.health.Value:0}");
            player.ServerTeleport(player.transform.position, lift.transform.eulerAngles.y);
            walk = new Vector2(0f, 1f);
            yield return new WaitForSeconds(0.7f);
            walk = Vector2.zero;
            yield return new WaitForSeconds(0.4f);
            Vector3 walked = Quaternion.Inverse(lift.transform.rotation) * (player.transform.position - lift.station);
            pilot.Note($"{(walked.z > 2.4f && Mathf.Abs(walked.y) < 0.4f ? "OK" : "FALHA")} saída na estação: ({walked.x:0.0}, {walked.y:0.0}, {walked.z:0.0})");
            pilot.DroneShot("estacao", player.eyePosition, lift.station + lift.transform.rotation * new Vector3(-4f, 5f, 6.6f), 74f, 1000f);
            pilot.DroneShot("vista", lift.station + lift.transform.rotation * new Vector3(2f, 1.7f, 7.4f), lift.station + lift.transform.rotation * new Vector3(0f, -34f, 60f), 74f, 1000f);
            foreach (Vector3 spot in new[] { new Vector3(10f, -22f, 26f), new Vector3(24f, -30f, 8f), new Vector3(-16f, -30f, 34f) })
            {
                Vector3 eye = lift.station + lift.transform.rotation * spot;
                pilot.Note($"teto {Game.terrain.CeilingAt(eye.x, eye.z) - lift.station.y:0.0} m acima da estação em {spot}");
                pilot.DroneShot($"pendente_{spot.x:0}", eye, lift.station + lift.transform.rotation * new Vector3(-12f, 9f, 8f), 62f, 1000f);
            }
            yield return new WaitForSeconds(0.3f);
            float inward = Mathf.Sign((Quaternion.Inverse(lift.transform.rotation) * (lift.returnGate - lift.station)).x);
            Vector3 before = lift.returnGate - lift.transform.rotation * new Vector3(inward * 3.4f, -0.1f, 0f);
            player.ServerTeleport(before, lift.transform.eulerAngles.y + 90f * inward);
            yield return new WaitForSeconds(0.5f);
            pilot.DroneShot("galeria", player.eyePosition, lift.returnGate + Vector3.up * 1.4f, 74f, 1000f);
            walk = new Vector2(0f, 1f);
            int stage = 0;
            float crossed = -1f;
            for (float time = 0f; time < 4f; time += Time.deltaTime)
            {
                if (crossed < 0f && Vector3.Distance(player.transform.position, lift.returnYard) < 12f) crossed = time;
                if (stage == 0 && time > 0.12f) pilot.Shot("passagem_" + stage++);
                if (crossed >= 0f && stage < 6 && time - crossed > (stage - 1) * 0.18f) pilot.Shot("passagem_" + stage++);
                if (crossed >= 0f && Vector3.Distance(player.transform.position, lift.returnYard) < 4f) walk = Vector2.zero;
                if (crossed >= 0f && time - crossed > 1.7f) break;
                yield return null;
            }
            walk = Vector2.zero;
            pilot.Note($"{(crossed >= 0f && HudPassage.strength <= 0.01f && EarVeil.ceiling > 20000f ? "OK" : "FALHA")} efeito da passagem acaba em 1,2 s: clarão {HudPassage.strength:0.00}, som aberto até {EarVeil.ceiling:0} Hz");
            yield return new WaitForSeconds(0.6f);
            float home = Vector3.Distance(player.transform.position, lift.returnYard);
            pilot.Note($"{(home < 4f ? "OK" : "FALHA")} faixa da cota -400 devolve ao pátio: a {home:0.0} m do ponto, vida {player.vitals.health.Value:0}");
            pilot.DroneShot("patio", player.eyePosition, player.eyePosition + player.transform.forward * 5f + Vector3.up * 0.6f, 74f, 1000f);
            for (float wait = 0f; wait < lift.period + 2f && cabin.localPosition.y < lift.height - 0.01f; wait += Time.deltaTime) yield return null;
            player.ServerTeleport(cabin.position + Vector3.up * 0.15f, lift.transform.eulerAngles.y);
            yield return new WaitForSeconds(0.4f);
            health = player.vitals.health.Value;
            worst = 0f;
            for (float time = 0f; time < lift.period && cabin.localPosition.y > 0.01f; time += Time.deltaTime)
            {
                worst = Mathf.Max(worst, Mathf.Abs(player.transform.position.y - cabin.position.y));
                yield return null;
            }
            yield return new WaitForSeconds(0.5f);
            off = Vector3.Distance(player.transform.position, cabin.position);
            pilot.Note($"{(off < 2.5f && player.vitals.health.Value > health - 0.5f ? "OK" : "FALHA")} descida: jogador a {off:0.0} m da cabine, maior folga {worst:0.00} m, vida {health:0} para {player.vitals.health.Value:0}");
        }

        static IEnumerator Paths(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            yield return new WaitForSeconds(2f);
            var path = new UnityEngine.AI.NavMeshPath();
            foreach (string id in Option("-so", "vila,ferro").Split(','))
            {
                if (!AbismoPlaces.TryStand(id, out AbismoStand stand)) continue;
                Vector3 gate = stand.World(new Vector3(0f, 0f, stand.set.reach + 2f));
                gate.y = Game.terrain.GetHeight(gate.x, gate.z);
                player.ServerTeleport(gate + Vector3.up * 0.3f, stand.yaw + 180f);
                yield return new WaitForSeconds(4f);
                int fine = 0;
                int total = 0;
                foreach (AbismoStand inner in AbismoPlaces.stands)
                {
                    if ((inner.position - stand.position).sqrMagnitude > stand.set.reach * stand.set.reach) continue;
                    foreach (AbismoSet.Spot crate in inner.set.crates)
                    {
                        total++;
                        Vector3 goal = inner.World(crate.position + Quaternion.Euler(0f, crate.yaw, 0f) * Vector3.forward * 0.9f);
                        bool near = UnityEngine.AI.NavMesh.SamplePosition(goal, out UnityEngine.AI.NavMeshHit there, 1.6f, UnityEngine.AI.NavMesh.AllAreas) & UnityEngine.AI.NavMesh.SamplePosition(gate, out UnityEngine.AI.NavMeshHit here, 4f, UnityEngine.AI.NavMesh.AllAreas);
                        bool whole = near && UnityEngine.AI.NavMesh.CalculatePath(here.position, there.position, UnityEngine.AI.NavMesh.AllAreas, path) && path.status == UnityEngine.AI.NavMeshPathStatus.PathComplete;
                        if (whole) fine++;
                        else pilot.Note($"   sem caminho até a caixa {crate.kind} de {inner.id} em ({crate.position.x:0.0}, {crate.position.y:0.0}, {crate.position.z:0.0}){(near ? string.Empty : ", fora da malha")}");
                    }
                }
                pilot.Note($"{id}: {fine} de {total} caixas com caminho do portão");
            }
        }
    }
}
