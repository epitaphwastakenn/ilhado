using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot6CHEFOES
    {
        struct Pose
        {
            public byte state;
            public float wait;
            public string name;

            public Pose(byte state, float wait, string name)
            {
                this.state = state;
                this.wait = wait;
                this.name = name;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("chefoes", (pilot, player, t) => Begin(pilot, t, () => Gallery(pilot, player)));
        }

        static void Begin(AutoPilot pilot, float t, System.Func<IEnumerator> routine)
        {
            if (t < 4f || !pilot.Once("chefoesBegin")) return;
            pilot.Once("timeout");
            pilot.StartCoroutine(routine());
        }

        static string Arg(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int index = System.Array.IndexOf(args, key);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : fallback;
        }

        static Pose[] PosesOf(BossBase boss)
        {
            switch (boss)
            {
                case ReiGosma _: return new[] { new Pose(2, 0.9f, "agachado"), new Pose(3, 0.6f, "no_ar"), new Pose(5, 0.7f, "cuspe"), new Pose(6, 0.6f, "lacaios"), new Pose(7, 0.7f, "divisao") };
                case CaranguejoColossal _: return new[] { new Pose(2, 0.8f, "garra_arma"), new Pose(3, 0.3f, "garra_golpe"), new Pose(4, 0.8f, "garra_arma_e"), new Pose(5, 0.3f, "garra_golpe_e"), new Pose(6, 0.7f, "bolhas"), new Pose(7, 0.5f, "toca"), new Pose(9, 0.4f, "erupcao"), new Pose(11, 0.4f, "giro"), new Pose(12, 0.6f, "tonto") };
                case ArvoreAncia _: return new[] { new Pose(2, 0.9f, "raiz_arma"), new Pose(3, 0.2f, "raiz_golpe"), new Pose(4, 0.8f, "tronco_arma"), new Pose(5, 0.2f, "tronco_joga"), new Pose(6, 0.7f, "mudas"), new Pose(7, 0.9f, "pisada_arma"), new Pose(8, 0.2f, "pisada"), new Pose(9, 0.8f, "fogo") };
                case YetiTita _: return new[] { new Pose(2, 0.8f, "sopro_arma"), new Pose(3, 0.8f, "sopro"), new Pose(4, 0.8f, "bola_arma"), new Pose(5, 0.3f, "bola_joga"), new Pose(6, 0.8f, "soco_arma"), new Pose(7, 0.3f, "soco"), new Pose(8, 0.8f, "rugido_arma"), new Pose(9, 0.6f, "rugido") };
                case LoboAlfa _: return new[] { new Pose(2, 0.7f, "investida_arma"), new Pose(3, 0.35f, "investida"), new Pose(4, 0.7f, "uivo_arma"), new Pose(5, 0.6f, "uivo"), new Pose(6, 0.7f, "estilhacos_arma"), new Pose(7, 0.3f, "estilhacos") };
                case GolemGelo _: return new[] { new Pose(2, 0.9f, "pilar_arma"), new Pose(3, 0.35f, "pilar"), new Pose(4, 0.9f, "raio_arma"), new Pose(5, 0.6f, "raio"), new Pose(6, 0.9f, "pisada_arma"), new Pose(7, 0.35f, "pisada"), new Pose(10, 0.9f, "escudo_arma"), new Pose(11, 0.7f, "escudo"), new Pose(12, 0.9f, "atordoado") };
                case EscorpiaoImperador _: return new[] { new Pose(2, 0.9f, "ferrao_arma"), new Pose(3, 0.25f, "ferrao"), new Pose(4, 0.8f, "garra_arma"), new Pose(5, 0.3f, "garra"), new Pose(8, 0.3f, "emerge"), new Pose(9, 0.7f, "invoca"), new Pose(10, 0.7f, "furia") };
                case MechaBandido _: return new[] { new Pose(2, 0.7f, "misseis_arma"), new Pose(3, 0.4f, "misseis"), new Pose(4, 0.7f, "metralha_arma"), new Pose(5, 0.5f, "metralha"), new Pose(6, 0.8f, "pisada_arma"), new Pose(7, 0.2f, "pisada"), new Pose(8, 0.5f, "torretas"), new Pose(9, 0.6f, "furia") };
                case FaraoLich _: return new[] { new Pose(4, 0.7f, "orbes"), new Pose(5, 0.8f, "mumias"), new Pose(6, 0.8f, "maldicao_arma"), new Pose(7, 0.25f, "maldicao"), new Pose(8, 0.9f, "escuridao"), new Pose(9, 0.8f, "furia") };
                case CervoBoreal _: return new[] { new Pose(2, 1.1f, "investida_arma"), new Pose(3, 0.5f, "investida"), new Pose(4, 0.4f, "freada"), new Pose(5, 0.9f, "cortina_arma"), new Pose(6, 0.7f, "cortina"), new Pose(7, 0.8f, "pisada_arma"), new Pose(8, 0.3f, "pisada"), new Pose(9, 0.7f, "raios"), new Pose(11, 0.9f, "coroa"), new Pose(12, 1.4f, "cansado"), new Pose(13, 0.9f, "empina"), new Pose(14, 0.8f, "brama") };
                case DragaoGeodo _: return new[] { new Pose(2, 1.6f, "sopro_arma"), new Pose(3, 0.5f, "sopro"), new Pose(4, 2.2f, "vendaval_arma"), new Pose(5, 0.2f, "vendaval"), new Pose(6, 0.9f, "decola"), new Pose(12, 1.2f, "cansado"), new Pose(14, 1.4f, "caido"), new Pose(15, 0.7f, "pancada_arma"), new Pose(16, 0.2f, "pancada"), new Pose(19, 0.8f, "rugido") };
                case GaleaoMaldito _: return new[] { new Pose(2, 1f, "bordada_arma"), new Pose(3, 0.3f, "bordada"), new Pose(4, 1.1f, "ancora_arma"), new Pose(6, 1.2f, "empina"), new Pose(7, 0.14f, "mergulho"), new Pose(8, 1.1f, "abordagem"), new Pose(9, 2.2f, "aderna"), new Pose(10, 0.55f, "emborca"), new Pose(11, 1.4f, "quilha"), new Pose(12, 1.6f, "afunda"), new Pose(13, 0.42f, "ressurge"), new Pose(14, 0.7f, "furia"), new Pose(15, 0.4f, "tonto") };
                case MedusaLume _: return new[] { new Pose(2, 1f, "abre"), new Pose(3, 0.7f, "ciranda"), new Pose(4, 1.4f, "puxa"), new Pose(5, 0.35f, "solta"), new Pose(7, 0.5f, "ninhada"), new Pose(12, 1.4f, "cansada"), new Pose(13, 0.9f, "furia"), new Pose(14, 1.4f, "caida") };
                case ReiOco _: return new[] { new Pose(2, 1.3f, "espada_arma"), new Pose(3, 0.5f, "espada_joga"), new Pose(4, 1.2f, "espada_pega"), new Pose(5, 1.4f, "espada_no_peito"), new Pose(6, 1.3f, "decreto_arma"), new Pose(7, 0.6f, "decreto"), new Pose(9, 0.8f, "corrente_arma"), new Pose(10, 0.4f, "corrente"), new Pose(12, 1.3f, "joelhos_arma"), new Pose(13, 0.2f, "joelhos"), new Pose(14, 0.8f, "joelhos_fim"), new Pose(17, 0.9f, "rugido"), new Pose(20, 1f, "remontado"), new Pose(22, 0.9f, "cheio") };
                case FortalezaViva _: return new[] { new Pose(4, 0.9f, "mira"), new Pose(5, 1.4f, "empina"), new Pose(6, 0.6f, "ponte"), new Pose(8, 1.2f, "sino"), new Pose(9, 1.5f, "ergue_torre"), new Pose(10, 0.35f, "torre_cai"), new Pose(11, 0.8f, "joelho"), new Pose(14, 1f, "inspira"), new Pose(15, 0.3f, "morde"), new Pose(16, 0.9f, "mastiga"), new Pose(17, 0.5f, "cospe"), new Pose(18, 1.4f, "atordoada"), new Pose(20, 0.8f, "sentada"), new Pose(2, 2.5f, "dorme") };
                default: return new Pose[0];
            }
        }

        static IEnumerator Gallery(AutoPilot pilot, PlayerAgent player)
        {
            var ids = new List<string>();
            string wanted = Arg("-bosses", null);
            if (!string.IsNullOrEmpty(wanted) && !wanted.StartsWith("-")) ids.AddRange(wanted.Split(','));
            else ids.AddRange(Game.world.map.bosses);
            bool poses = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-soRetrato") < 0;
            bool onlyWalk = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-soAndar") >= 0;
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-chefesEscuro") >= 0) Game.world.cycleAnchor.Value = Unity.Netcode.NetworkManager.Singleton.ServerTime.Time - Game.world.dayLength.Value - 0.2f * Game.world.nightLength.Value;
            player.vitals.godMode = true;
            for (int i = 0; i < ids.Count; i++)
            {
                Vector3 arena = Game.pois.bossArena;
                Vector3 spot = arena + new Vector3(0f, 0f, -22f);
                spot.y = BossWorld.TerrainHeight(spot) + 0.4f;
                player.ServerTeleport(spot, 0f);
                BossBase boss = Game.bosses.ServerSpawnDebug(ids[i], arena);
                if (boss == null)
                {
                    pilot.Note("FALHA sem chefe " + ids[i]);
                    continue;
                }
                float limit = Time.time + 8f;
                while (boss.isIntro && Time.time < limit) yield return null;
                if (boss is VermeAreia)
                {
                    yield return Worm(pilot, player, boss);
                    boss.ServerVanish();
                    yield return new WaitForSeconds(1f);
                    continue;
                }
                boss.StopAllCoroutines();
                boss.animState.Value = BossBase.animIdle;
                boss.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
                yield return new WaitForSeconds(1.6f);
                if (onlyWalk)
                {
                    yield return Walk(pilot, boss, ids[i], 0);
                    boss.ServerVanish();
                    yield return new WaitForSeconds(1f);
                    yield return Chase(pilot, player, ids[i]);
                    continue;
                }
                Portrait(pilot, boss, ids[i] + "_0frente", 18f, 0.42f, 1f);
                Portrait(pilot, boss, ids[i] + "_1lado", 75f, 0.36f, 1f);
                Portrait(pilot, boss, ids[i] + "_2costas", 205f, 0.55f, 1f);
                Portrait(pilot, boss, ids[i] + "_3jogador", 4f, 0.05f, 1.25f);
                Close(pilot, boss, ids[i] + "_4rosto");
                Report(pilot, boss);
                if (!poses)
                {
                    boss.ServerVanish();
                    yield return new WaitForSeconds(1f);
                    continue;
                }
                foreach (Pose pose in PosesOf(boss))
                {
                    boss.animState.Value = pose.state;
                    yield return new WaitForSeconds(pose.wait);
                    Portrait(pilot, boss, $"{ids[i]}_p{pose.state:00}_{pose.name}", 32f, 0.3f, 1.1f);
                    boss.animState.Value = BossBase.animIdle;
                    yield return new WaitForSeconds(0.45f);
                }
                yield return Walk(pilot, boss, ids[i], 4);
                boss.ServerSetHealth01(0.4f);
                yield return new WaitForSeconds(0.8f);
                Portrait(pilot, boss, ids[i] + "_z_fase2", 24f, 0.35f, 1f);
                boss.ServerVanish();
                yield return new WaitForSeconds(1.2f);
            }
            pilot.Note("OK galeria dos chefes");
            pilot.Leave();
        }

        static IEnumerator Chase(AutoPilot pilot, PlayerAgent player, string id)
        {
            Vector3 arena = Game.pois.bossArena;
            BossBase boss = Game.bosses.ServerSpawnDebug(id, arena);
            if (boss == null) yield break;
            yield return new WaitForSeconds(boss.introDuration + 0.5f);
            var soles = new List<Vector3>();
            float started = Time.time;
            float nextMove = 0f;
            float nextShot = started + 2f;
            float angle = 0f;
            float sunk = 0f;
            float floating = 0f;
            int off = 0;
            int samples = 0;
            int shot = 0;
            while (Time.time - started < 15f && boss != null && boss.isAlive)
            {
                if (Time.time > nextMove)
                {
                    nextMove = Time.time + 1.6f;
                    angle += 75f;
                    Vector3 place = arena + Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, 0f, -15f);
                    place.y = BossWorld.SurfaceHeight(place, 2f) + 0.3f;
                    player.ServerTeleport(place, 0f);
                }
                yield return null;
                byte state = boss.animState.Value;
                if (state != BossBase.animIdle && state != BossBase.animMove || boss.isAirborne) continue;
                Soles(boss, soles);
                if (soles.Count == 0) continue;
                float deepest = float.MaxValue;
                float lowest = float.MaxValue;
                foreach (Vector3 sole in soles)
                {
                    Vector3 probe = sole;
                    probe.y = boss.transform.position.y;
                    deepest = Mathf.Min(deepest, sole.y - BossWorld.TerrainHeight(sole));
                    lowest = Mathf.Min(lowest, sole.y - BossWorld.SurfaceHeight(probe, 1.2f));
                }
                samples++;
                sunk = Mathf.Min(sunk, deepest);
                floating = Mathf.Max(floating, lowest);
                if (deepest < -0.25f || lowest > 0.35f) off++;
                if (Time.time < nextShot || shot >= 4) continue;
                nextShot = Time.time + 1.7f;
                Portrait(pilot, boss, $"{id}_w_caca{shot++}", 75f, 0.06f, 1.15f);
            }
            pilot.Note($"{(off * 20 <= samples ? "OK" : "FALHA")} {id} caçando em volta da plataforma: afunda até {sunk:0.00} m no chão, flutua até {floating:0.00} m do piso, fora do limite em {off} de {samples} quadros");
            if (boss != null && boss.IsSpawned) boss.ServerVanish();
            yield return new WaitForSeconds(1f);
        }

        static IEnumerator Walk(AutoPilot pilot, BossBase boss, string id, int shots)
        {
            if (boss is ReiGosma || boss is FaraoLich) yield break;
            if (boss is GaleaoMaldito) shots = Mathf.Min(shots, 3);
            float seconds = Mathf.Min(6f, 40f / boss.moveSpeed);
            Vector3 home = boss.transform.position;
            boss.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            boss.transform.position = home - boss.transform.forward * (boss.moveSpeed * seconds * 0.5f);
            yield return new WaitForSeconds(0.3f);
            yield return Move(pilot, boss, id, "anda", seconds, boss.moveSpeed, 0f, shots);
            boss.transform.position = home;
            yield return Move(pilot, boss, id, "gira", 3.4f, 0f, 60f, shots / 2);
            boss.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        }

        static IEnumerator Move(AutoPilot pilot, BossBase boss, string id, string name, float seconds, float speed, float turn, int shots)
        {
            var soles = new List<Vector3>();
            var last = new List<Vector3>();
            float start = Time.time;
            float sunk = 0f;
            float floating = 0f;
            float slip = 0f;
            float travel = 0f;
            int shot = 0;
            int samples = 0;
            Vector3 place = boss.transform.position;
            while (Time.time - start < seconds)
            {
                boss.transform.rotation *= Quaternion.Euler(0f, turn * Time.deltaTime, 0f);
                Vector3 next = boss.transform.position + boss.transform.forward * (speed * Time.deltaTime);
                next.y = BossWorld.TerrainHeight(next) + boss.hoverHeight;
                boss.transform.position = next;
                yield return null;
                if (Time.time - start > 1.5f)
                {
                    Soles(boss, soles);
                    float lowest = float.MaxValue;
                    for (int i = 0; i < soles.Count; i++)
                    {
                        float height = soles[i].y - BossWorld.TerrainHeight(soles[i]);
                        lowest = Mathf.Min(lowest, height);
                        if (last.Count != soles.Count || height > 0.1f || last[i].y - BossWorld.TerrainHeight(last[i]) > 0.1f) continue;
                        Vector3 way = turn == 0f ? boss.transform.forward : Vector3.Cross(Vector3.up, soles[i] - boss.transform.position).normalized * Mathf.Sign(turn);
                        slip += Vector3.Dot(soles[i] - last[i], way);
                        travel += Flat(boss.transform.position - place) + Mathf.Abs(turn) * Mathf.Deg2Rad * Time.deltaTime * Flat(soles[i] - boss.transform.position);
                    }
                    if (soles.Count > 0)
                    {
                        samples++;
                        sunk = Mathf.Min(sunk, lowest);
                        floating = Mathf.Max(floating, lowest);
                    }
                    last.Clear();
                    last.AddRange(soles);
                }
                place = boss.transform.position;
                if (Time.time - start < 2f + shot * 0.55f || shot >= shots) continue;
                shot++;
                Portrait(pilot, boss, $"{id}_y_{name}{shot}", 80f, 0.12f, 1.1f);
            }
            bool grounded = boss is LoboAlfa ? sunk > -0.45f : sunk > -0.25f && floating < 0.35f;
            if (samples > 0) pilot.Note($"{(grounded ? "OK" : "FALHA")} {id} {name}: pe mais baixo entre {sunk:0.00} e {floating:0.00} m do chao, deslize {100f * slip / Mathf.Max(0.01f, travel):0}%, {samples} quadros");
        }

        static float Flat(Vector3 way) => new Vector2(way.x, way.z).magnitude;

        static void Soles(BossBase boss, List<Vector3> soles)
        {
            soles.Clear();
            switch (boss)
            {
                case YetiTita yeti:
                    Add(soles, yeti.footLeft, new Vector3(0f, -0.4f, 0f));
                    Add(soles, yeti.footRight, new Vector3(0f, -0.4f, 0f));
                    break;
                case GolemGelo golem:
                    Add(soles, golem.footLeft, new Vector3(0f, -0.4f, 0f));
                    Add(soles, golem.footRight, new Vector3(0f, -0.4f, 0f));
                    break;
                case ReiOco king:
                    Add(soles, king.bones[ReiOco.boneFoot], new Vector3(0f, -0.5f, 0f));
                    Add(soles, king.bones[ReiOco.boneFoot + 1], new Vector3(0f, -0.5f, 0f));
                    break;
                case ArvoreAncia tree:
                    Add(soles, tree.footLeft, new Vector3(0f, -1.2f, 0f));
                    Add(soles, tree.footRight, new Vector3(0f, -1.2f, 0f));
                    break;
                case MechaBandido mecha:
                    for (int i = 0; i < mecha.feet.Length; i++) Add(soles, mecha.feet[i], new Vector3(0f, -0.33f, 0f));
                    break;
                case LoboAlfa wolf:
                    Add(soles, wolf.shinFrontLeft, new Vector3(0f, -2.98f, 0.56f));
                    Add(soles, wolf.shinFrontRight, new Vector3(0f, -2.98f, 0.56f));
                    Add(soles, wolf.shinBackLeft, new Vector3(0f, -2.38f, 0.96f));
                    Add(soles, wolf.shinBackRight, new Vector3(0f, -2.38f, 0.96f));
                    break;
                case EscorpiaoImperador scorpion:
                    for (int i = 0; i < scorpion.legs.Length; i++) Add(soles, scorpion.legs[i], new Vector3(i < 4 ? -5.57f : 5.57f, -2.81f, 1.6f - i % 4 * 1.1f));
                    break;
                case CervoBoreal stag:
                    for (int i = 0; i < 4; i++) soles.Add(stag.body.Sole(i));
                    break;
                case FortalezaViva castle:
                    for (int i = 0; i < castle.towers.Length; i++) Add(soles, castle.towers[i], new Vector3(0f, -8.75f, 0f));
                    break;
                case CaranguejoColossal crab:
                    for (int i = 0; i < crab.legs.Length; i++) Add(soles, crab.legs[i], new Vector3(i < 4 ? -3.98f : 3.98f, -4.62f, 0.02f));
                    break;
            }
        }

        static void Add(List<Vector3> soles, Transform foot, Vector3 sole)
        {
            if (foot != null) soles.Add(foot.TransformPoint(sole));
        }

        static IEnumerator Worm(AutoPilot pilot, PlayerAgent player, BossBase boss)
        {
            var seen = new HashSet<byte>();
            float end = Time.time + 34f;
            float next = 0f;
            int count = 0;
            while (Time.time < end && boss != null && boss.isAlive)
            {
                byte state = boss.animState.Value;
                float floor = BossWorld.TerrainHeight(boss.transform.position);
                bool visible = boss.transform.position.y > floor + 5f;
                if (visible && Time.time > next && count < 14 && (seen.Add(state) || boss.animStateTime > 0.5f))
                {
                    next = Time.time + 0.55f;
                    count++;
                    Vector3 middle = boss.transform.position;
                    middle.y = Mathf.Lerp(floor, middle.y, 0.6f);
                    float angle = (count * 57f + 20f) * Mathf.Deg2Rad;
                    Vector3 eye = middle + new Vector3(Mathf.Sin(angle), 0.25f, Mathf.Cos(angle)).normalized * 21f;
                    eye.y = Mathf.Max(eye.y, BossWorld.TerrainHeight(eye) + 1.5f);
                    pilot.DroneShot($"{boss.bossId}_{count:00}_estado{state}", eye, middle, 58f, 900f);
                }
                if (count == 7) boss.ServerSetHealth01(0.45f);
                yield return null;
            }
            Report(pilot, boss);
        }

        static void Portrait(AutoPilot pilot, BossBase boss, string name, float angle, float lift, float zoom)
        {
            Bounds bounds = Measure(boss);
            float size = Mathf.Max(bounds.size.y, Mathf.Max(bounds.size.x, bounds.size.z) * 0.78f);
            float distance = size * 1.12f / Mathf.Tan(24f * Mathf.Deg2Rad) * 0.5f / zoom + size * 0.35f;
            Vector3 way = Quaternion.Euler(0f, angle, 0f) * boss.transform.forward;
            Vector3 focus = new Vector3(boss.transform.position.x, bounds.center.y, boss.transform.position.z);
            Vector3 eye = focus + (way + Vector3.up * lift).normalized * distance;
            if (lift < 0.1f) eye.y = boss.transform.position.y + 1.7f;
            eye.y = Mathf.Max(eye.y, BossWorld.TerrainHeight(eye) + 1.2f);
            pilot.DroneShot(name, eye, focus, 48f, 900f);
        }

        static void Close(AutoPilot pilot, BossBase boss, string name)
        {
            Vector3 head = boss.transform.TransformPoint(boss.headCenter);
            Vector3 eye = head + (boss.transform.forward + boss.transform.right * 0.35f + Vector3.up * 0.08f).normalized * Mathf.Max(6f, boss.headRadius * 4.2f);
            pilot.DroneShot(name, eye, head, 50f, 900f);
        }

        static Bounds Measure(BossBase boss)
        {
            var bounds = new Bounds(boss.transform.position + Vector3.up * boss.height * 0.5f, Vector3.one);
            if (boss is DragaoGeodo) bounds.Encapsulate(new Bounds(boss.transform.position + Vector3.up * 6.4f, new Vector3(17f, 12.8f, 22f)));
            foreach (MeshRenderer part in boss.visual.GetComponentsInChildren<MeshRenderer>())
            {
                if (part.enabled) bounds.Encapsulate(part.bounds);
            }
            return bounds;
        }

        static void Report(AutoPilot pilot, BossBase boss)
        {
            long triangles = 0;
            int parts = 0;
            foreach (MeshFilter filter in boss.GetComponentsInChildren<MeshFilter>(true))
            {
                if (filter.sharedMesh == null) continue;
                parts++;
                triangles += filter.sharedMesh.GetIndexCount(0) / 3;
            }
            Bounds bounds = Measure(boss);
            pilot.Note($"{boss.bossId}: {parts} malhas, {triangles} triangulos, tamanho {bounds.size.x:0.0} x {bounds.size.y:0.0} x {bounds.size.z:0.0}");
        }
    }
}
