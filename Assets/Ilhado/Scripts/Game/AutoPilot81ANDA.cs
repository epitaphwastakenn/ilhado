using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot81ANDA
    {
        const float frame = 0.02f;
        const float patience = 1.5f;

        static AutoPilot pilot;
        static PlayerAgent player;
        static AbismoStand stand;
        static float side = 1f;
        static string piece;
        static readonly HashSet<string> seen = new HashSet<string>();
        static readonly List<int> doors = new List<int>();
        static int faults;
        static float purged;
        static bool failed;

        public static void Register()
        {
            if (Asked("-oficinaRapido")) Time.captureDeltaTime = frame;
            AutoPilot.RegisterMode("oficinaAnda", (owner, agent, t) => { if (t > 1.5f && owner.Once("oficinaAnda")) owner.StartCoroutine(Run(owner, agent)); });
        }

        static string Option(string flag, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static bool Asked(string flag) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), flag) >= 0;

        static float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);

        static string Where(Vector3 world)
        {
            Vector3 local = stand.Local(world);
            return string.Format(CultureInfo.InvariantCulture, "({0:0.0} {1:0.0} {2:0.0})", local.x * side, local.y, local.z);
        }

        static void Fault(string kind, Vector3 at, string text)
        {
            Vector3 local = stand.Local(at);
            if (!seen.Add($"{piece} {kind} {Mathf.RoundToInt(local.x / 1.5f)} {Mathf.RoundToInt(local.y / 1.5f)} {Mathf.RoundToInt(local.z / 1.5f)}")) return;
            faults++;
            string line = $"FALHA {piece} {kind} {Where(at)} {text}";
            pilot.Note(line);
            Debug.Log(line);
        }

        static IEnumerator Run(AutoPilot owner, PlayerAgent agent)
        {
            pilot = owner;
            player = agent;
            pilot.Once("timeout");
            player.vitals.godMode = true;
            Time.captureDeltaTime = frame;
            Application.targetFrameRate = -1;
            QualitySettings.vSyncCount = 0;
            foreach (string note in AbismoPreview.notes) pilot.Note(note);
            string folder = Option("-oficinaRotas", ".");
            float began = Time.realtimeSinceStartup;
            foreach (string id in Option("-oficinaAnda", string.Empty).Split(','))
            {
                piece = id;
                string path = Path.Combine(folder, id + ".txt");
                if (!File.Exists(path) || !Stand(id))
                {
                    pilot.Note("FALHA sem rota ou sem lugar: " + id);
                    continue;
                }
                side = stand.set != null && stand.set.name.Contains(AbismoLibrary.mirrorSuffix) ? -1f : 1f;
                pilot.Note($"{id}: peça {(stand.set != null ? stand.set.name : "da zona")} em {stand.position}, giro {stand.yaw:0}, espelho do mundo {Game.terrain.shape.cavernMirrored}");
                float start = Time.realtimeSinceStartup;
                float game = Time.time;
                faults = 0;
                Purge(true);
                yield return Ready();
                Gather();
                if (!Asked("-oficinaSemPortas")) yield return TryDoors();
                if (!Asked("-oficinaSemRotas")) yield return Routes(File.ReadAllLines(path));
                GameInput.simulatedMove = Vector2.zero;
                GameInput.simulatedSprint = false;
                string done = $"FIM {id}: falhas {faults}, portas {doors.Count}, {Time.time - game:0} s de jogo em {Time.realtimeSinceStartup - start:0} s";
                pilot.Note(done);
                Debug.Log(done);
            }
            pilot.Note($"FIM tudo em {Time.realtimeSinceStartup - began:0} s");
            Time.captureDeltaTime = 0f;
            pilot.Leave();
        }

        static readonly List<Vector3> used = new List<Vector3>();

        static bool Stand(string id)
        {
            if (AbismoPlaces.TryStand(id, out stand)) return true;
            foreach (DeadzoneSet zone in Object.FindObjectsByType<DeadzoneSet>(FindObjectsInactive.Exclude))
            {
                string name = zone.name.Replace("(Clone)", string.Empty).Trim();
                if (name != id && name != "Zona_" + id) continue;
                stand = new AbismoStand { id = id, position = zone.transform.position, yaw = zone.transform.eulerAngles.y };
                return true;
            }
            GameObject prefab = AbismoLibrary.PieceFor(id);
            if (prefab == null) return false;
            float radius = Mathf.Clamp(prefab.GetComponent<AbismoSet>().reach * 0.8f, 5f, 60f);
            TerrainGenerator terrain = Game.terrain;
            Vector3 spot = Vector3.zero;
            float best = float.MaxValue;
            for (int k = 0; k < 9000 && best > 0.4f; k++)
            {
                float angle = k * 2.39996f;
                float reach = Mathf.Sqrt(k / 9000f) * 540f;
                var point = new Vector3(Mathf.Cos(angle) * reach, 0f, Mathf.Sin(angle) * reach);
                point.y = terrain.GetHeight(point.x, point.z);
                if (point.y < terrain.seaLevel + 2f || Game.pois.IsInsidePoi(point, radius + 6f) || terrain.roadMap != null && terrain.roadMap.Near(point.x, point.z, radius) || used.Exists(other => (other - point).magnitude < 90f)) continue;
                float worst = 0f;
                for (int i = 0; i < 16; i++) worst = Mathf.Max(worst, Mathf.Abs(terrain.GetHeight(point.x + Mathf.Cos(i * 0.3927f) * radius, point.z + Mathf.Sin(i * 0.3927f) * radius) - point.y));
                if (worst >= best) continue;
                best = worst;
                spot = point;
            }
            used.Add(spot);
            Game.pois.BuildExtra("Anda " + id, spot, 77, b => LoadRun.Finish(PoiAbismo.Furnish(b, Game.pois, prefab, spot, 0f, 0)));
            while (WorldDoors.instance.states.Count < Game.pois.doorways.Count) WorldDoors.instance.states.Add(WorldDoors.closed);
            pilot.Note($"{id} solta em {spot}, desnível {best:0.00} m");
            if (!AbismoPlaces.TryStand(id, out stand)) return false;
            Level(best);
            return true;
        }

        static readonly List<Collider> hidden = new List<Collider>();

        static void Level(float gap)
        {
            foreach (Collider body in hidden) if (body != null) body.enabled = true;
            hidden.Clear();
            bool flat = stand.set != null && !stand.set.shaped;
            float wide = stand.set != null ? stand.set.reach + 6f : 40f;
            if (!flat && stand.set != null && stand.set.seats.Length > 0 && !stand.set.follows) Game.terrain.Stage(stand.position, stand.set.reach + 2f, 18f, stand.set.ReliefAt);
            Physics.SyncTransforms();
            int cleared = 0;
            foreach (Collider body in Physics.OverlapCapsule(stand.position - Vector3.up * 6f, stand.position + Vector3.up * 40f, wide, Layers.groundMask, QueryTriggerInteraction.Ignore))
            {
                if (body.GetComponentInParent<AbismoSet>() != null || body.GetComponentInParent<WorldDoor>() != null) continue;
                bool ground = body.name.StartsWith("Bloco") || body.name.StartsWith("Falésia");
                if (ground && !flat) continue;
                body.enabled = false;
                if (ground) hidden.Add(body);
                cleared++;
            }
            if (flat)
            {
                var pad = new GameObject("Chapa de prova") { layer = Layers.world };
                pad.transform.SetPositionAndRotation(stand.position - Vector3.up * 0.5f, Quaternion.Euler(0f, stand.yaw, 0f));
                pad.AddComponent<BoxCollider>().size = new Vector3(wide * 2f, 1f, wide * 2f);
            }
            pilot.Note($"entorno limpo: {cleared} colisores, desnível {gap:0.00} m");
        }

        static IEnumerator Ready()
        {
            player.ServerTeleport(stand.position + Vector3.up * 40f, 0f);
            yield return new WaitForSeconds(1.5f);
            Physics.SyncTransforms();
        }

        static void Purge(bool now)
        {
            if (!now && Time.time - purged < 0.7f) return;
            purged = Time.time;
            Game.enemies.ServerKillAll(stand.position, 260f);
            player.vitals.godMode = true;
        }

        static void Gather()
        {
            doors.Clear();
            float reach = (stand.set != null ? stand.set.reach : 70f) + 2f;
            for (int i = 0; i < Game.pois.doorways.Count; i++)
            {
                Vector3 gap = Game.pois.doorways[i].position - stand.position;
                if (new Vector2(gap.x, gap.z).magnitude <= reach && Mathf.Abs(gap.y) < 70f && Game.pois.DoorAt(i) != null && WorldDoors.instance.Has(i)) doors.Add(i);
            }
        }

        static void Put(Vector3 feet, float yaw) => player.ServerTeleport(feet + Vector3.up * 0.06f, yaw);

        static float Heading(Vector3 way) => Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;

        static void Aim(Vector3 target)
        {
            Vector3 gap = target - player.eyePosition;
            player.motor.Face(Heading(gap), -Mathf.Atan2(gap.y, new Vector2(gap.x, gap.z).magnitude) * Mathf.Rad2Deg);
        }

        static void Probe()
        {
            Vector3 feet = player.transform.position;
            if (!Physics.SphereCast(feet + Vector3.up * 0.9f, 0.2f, Vector3.up, out RaycastHit hit, 1f, Layers.worldMask, QueryTriggerInteraction.Ignore)) return;
            float clear = 1.1f + hit.distance;
            bool above = (player.motor.frame.collisionFlags & CollisionFlags.Above) != 0;
            if (clear < 1.95f || above && clear < 2.05f) Fault(above ? "CABECA" : "TETOBAIXO", feet, $"livre {clear:0.00} m, {hit.collider.name}");
        }

        static string Blocking(Vector3 toward)
        {
            Vector3 feet = player.transform.position;
            toward.y = 0f;
            toward.Normalize();
            string text = string.Empty;
            foreach (float height in new[] { 0.15f, 0.5f, 1f, 1.6f, 1.85f })
            {
                if (Physics.Raycast(feet + Vector3.up * height, toward, out RaycastHit hit, 1.2f, Layers.worldMask, QueryTriggerInteraction.Ignore)) text += string.Format(CultureInfo.InvariantCulture, " [h{0:0.0#} {1:0.00} m {2}]", height, hit.distance, hit.collider.transform.parent != null ? hit.collider.transform.parent.name + "/" + hit.collider.name : hit.collider.name);
            }
            foreach (RaycastHit hit in Physics.CapsuleCastAll(feet + Vector3.up * 0.4f - toward * 0.2f, feet + Vector3.up * 1.45f - toward * 0.2f, 0.34f, toward, 0.7f, ~0, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.transform.IsChildOf(player.transform)) continue;
                Bounds box = hit.collider.bounds;
                string at = hit.point == Vector3.zero ? "dentro" : Where(hit.point);
                text += string.Format(CultureInfo.InvariantCulture, " <{0} em {1} centro {2} tam {3:0.0}x{4:0.0}x{5:0.0}>", hit.collider.name, at, Where(box.center), box.size.x, box.size.y, box.size.z);
            }
            foreach (int id in doors)
            {
                Vector3 gap = Game.pois.doorways[id].position - feet;
                if (gap.magnitude < 1.6f) text += $" porta {id} a {new Vector2(gap.x, gap.z).magnitude:0.00} m estado {WorldDoors.instance.states[id]} em {Where(Game.pois.doorways[id].position)} giro {Mathf.DeltaAngle(stand.yaw, Game.pois.doorways[id].rotation.eulerAngles.y):0} caixa {Game.pois.DoorAt(id).Box(0).enabled}";
            }
            return text;
        }

        static IEnumerator Walk(List<Vector3> points, bool sprint, string label)
        {
            failed = false;
            for (int i = 1; i < points.Count; i++)
            {
                Vector3 from = points[i - 1];
                Vector3 goal = points[i];
                float best = float.MaxValue;
                float still = 0f;
                float total = 0f;
                while (true)
                {
                    Purge(false);
                    Vector3 feet = player.transform.position;
                    Vector3 gap = goal - feet;
                    float flat = new Vector2(gap.x, gap.z).magnitude;
                    bool last = i == points.Count - 1;
                    if (flat < (last ? 0.35f : 0.45f) && Mathf.Abs(gap.y) < 0.9f) break;
                    if (flat < best - 0.05f)
                    {
                        best = flat;
                        still = 0f;
                    }
                    still += Time.deltaTime;
                    total += Time.deltaTime;
                    bool fell = feet.y < Mathf.Min(from.y, goal.y) - 1f;
                    if (still > patience || total > 8f || fell)
                    {
                        failed = true;
                        Fault(fell ? "CAIU" : "TRAVOU", fell ? from : feet, $"em {label}{(sprint ? " correndo" : " andando")} indo para {Where(goal)} de {Where(from)}, pés em {Where(feet)}{Blocking(gap)}");
                        GameInput.simulatedMove = Vector2.zero;
                        Put(goal, Heading(gap));
                        yield return new WaitForSeconds(0.25f);
                        break;
                    }
                    int ahead = Closed(feet, gap);
                    if (ahead >= 0)
                    {
                        GameInput.simulatedMove = Vector2.zero;
                        GameInput.simulatedSprint = false;
                        yield return Use(Game.pois.DoorAt(ahead), WorldDoors.opened, label);
                        still = 0f;
                        best = float.MaxValue;
                        continue;
                    }
                    player.motor.Face(Heading(gap), 4f);
                    GameInput.simulatedMove = new Vector2(0f, 1f);
                    GameInput.simulatedSprint = sprint && (last ? flat > 1.4f : flat > 0.9f);
                    yield return null;
                    Probe();
                }
            }
            GameInput.simulatedMove = Vector2.zero;
            GameInput.simulatedSprint = false;
        }

        static int Closed(Vector3 feet, Vector3 way)
        {
            way.y = 0f;
            float length = Mathf.Min(way.magnitude, 1.5f);
            way.Normalize();
            foreach (int id in doors)
            {
                if (WorldDoors.instance.states[id] != WorldDoors.closed) continue;
                PoiDoorway door = Game.pois.doorways[id];
                Vector3 gap = door.position - feet;
                if (Mathf.Abs(gap.y) > 1f) continue;
                gap.y = 0f;
                float along = Vector3.Dot(gap, way);
                if (along < 0.05f || along > length + 0.2f) continue;
                if ((gap - way * along).magnitude < door.width * 0.5f + 0.2f) return id;
            }
            return -1;
        }

        static IEnumerator Use(WorldDoor door, byte wanted, string label)
        {
            if (door == null || door.isBroken || WorldDoors.instance.states[door.id] == wanted) yield break;
            if (door.doorway.barred)
            {
                if (door.isOpen) yield break;
                Vector3 back = door.doorway.rotation * Vector3.back;
                if (door.doorway.Shuts(player.transform.position))
                {
                    door.Interact(player);
                    yield return new WaitForSeconds(0.6f);
                    if (WorldDoors.instance.states[door.id] != WorldDoors.closed) Fault("TRANCA_ABRE_POR_FORA", door.doorway.position, label);
                    player.ServerTeleport(door.doorway.position + back * 1.1f + Vector3.up * 0.1f, 0f);
                    yield return new WaitForSeconds(0.4f);
                }
            }
            Vector3 feet = player.transform.position;
            Vector3 aim = wanted == WorldDoors.opened ? door.center - Vector3.up * Mathf.Min(0.6f, door.doorway.height * 0.25f) : door.Box(0).transform.position;
            if (wanted == WorldDoors.opened && door.leafCount > 1) aim = door.Box(0).transform.position;
            Aim(aim);
            yield return new WaitForSeconds(0.35f);
            string prompt = player.interactor.currentPrompt;
            if (ReferenceEquals(player.interactor.current, door) && prompt != null) GameInput.SimulatePress(GameButton.Interact);
            else
            {
                if (wanted == WorldDoors.opened) Fault("PORTA_SEM_AVISO", door.doorway.position, $"sem [F] olhando de {Where(feet)} ({label}), aviso: {prompt ?? "nenhum"}");
                door.Interact(player);
            }
            for (float t = 0f; t < 1.2f && WorldDoors.instance.states[door.id] != wanted; t += Time.deltaTime) yield return null;
            if (WorldDoors.instance.states[door.id] != wanted)
            {
                Fault("PORTA_NAO_ABRE", door.doorway.position, $"de {Where(feet)} ({label}), estado {WorldDoors.instance.states[door.id]}");
                WorldDoors.instance.states[door.id] = wanted;
            }
            yield return new WaitForSeconds(0.45f);
        }

        static bool Floor(Vector3 point, float level, out Vector3 floor)
        {
            floor = point;
            if (!Physics.Raycast(new Vector3(point.x, level + 0.9f, point.z), Vector3.down, out RaycastHit hit, 2f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return false;
            floor = hit.point;
            return Mathf.Abs(hit.point.y - level) < 0.55f;
        }

        static bool Room(Vector3 feet) => !Physics.CheckCapsule(feet + Vector3.up * 0.5f, feet + Vector3.up * 1.5f, 0.32f, Layers.worldMask, QueryTriggerInteraction.Ignore);

        static IEnumerator Settle(Vector3 feet, float yaw)
        {
            Put(feet, yaw);
            yield return new WaitForSeconds(0.4f);
        }

        static IEnumerator Leave(Vector3 to, string kind, Vector3 door, string text)
        {
            Vector3 from = player.transform.position;
            float best = float.MaxValue;
            float still = 0f;
            for (float t = 0f; t < 4f && still < patience; t += Time.deltaTime)
            {
                Vector3 gap = to - player.transform.position;
                float flat = new Vector2(gap.x, gap.z).magnitude;
                if (flat < 0.4f) yield break;
                if (flat < best - 0.05f)
                {
                    best = flat;
                    still = 0f;
                }
                still += Time.deltaTime;
                player.motor.Face(Heading(gap), 4f);
                GameInput.simulatedMove = new Vector2(0f, 1f);
                yield return null;
            }
            GameInput.simulatedMove = Vector2.zero;
            Fault(kind, door, $"{text}, não saiu de {Where(from)} para {Where(to)}, parou em {Where(player.transform.position)}{Blocking(to - player.transform.position)}");
        }

        static void Shoved(Vector3 before, Vector3 door, string text)
        {
            Vector3 gap = player.transform.position - before;
            if (gap.magnitude > 0.35f) Fault("PORTA_EMPURRA", door, $"{text}: deslocou {new Vector2(gap.x, gap.z).magnitude:0.00} m de lado e {gap.y:0.00} m de altura");
        }

        static IEnumerator TryDoors()
        {
            foreach (int id in doors)
            {
                Purge(true);
                WorldDoor door = Game.pois.DoorAt(id);
                PoiDoorway way = door.doorway;
                Vector3 normal = way.rotation * Vector3.forward;
                var spots = new Vector3[2];
                var good = new bool[2];
                for (int s = 0; s < 2; s++)
                {
                    float sign = s == 0 ? 1f : -1f;
                    good[s] = Floor(way.position + normal * (sign * 1.15f), way.position.y, out spots[s]);
                    if (!good[s]) Fault("PORTA_PRO_NADA", way.position, $"sem chão a 1,15 m do lado {Where(way.position + normal * (sign * 1.15f))}");
                    else if (!Room(spots[s])) good[s] = Floor(way.position + normal * (sign * 0.85f), way.position.y, out spots[s]) && Room(spots[s]);
                }
                for (int s = 0; s < 2; s++)
                {
                    if (!good[s]) continue;
                    float sign = s == 0 ? 1f : -1f;
                    Vector3 other = good[1 - s] ? spots[1 - s] : way.position;
                    WorldDoors.instance.states[id] = WorldDoors.closed;
                    yield return new WaitForSeconds(0.45f);
                    yield return Settle(spots[s], Heading(-normal * sign));
                    yield return Use(door, WorldDoors.opened, "teste de porta");
                    yield return Walk(new List<Vector3> { player.transform.position, way.position, other }, s == 1, "porta aberta");
                    if (!Floor(way.position + normal * (sign * 0.6f), way.position.y, out Vector3 near) || !Room(near)) continue;
                    yield return Settle(near, Heading(-normal * sign));
                    Vector3 before = player.transform.position;
                    yield return Use(door, WorldDoors.closed, "fechando encostado");
                    yield return new WaitForSeconds(0.5f);
                    Shoved(before, way.position, "ao fechar a 0,6 m");
                    yield return Leave(spots[s], "PORTA_PRENDE", way.position, "depois de fechar encostado");
                    yield return Settle(near, Heading(-normal * sign));
                    before = player.transform.position;
                    yield return Use(door, WorldDoors.opened, "abrindo encostado");
                    Shoved(before, way.position, "ao abrir a 0,6 m");
                    yield return Leave(spots[s], "PORTA_PRENDE", way.position, "depois de abrir encostado");
                }
                if (good[0] && good[1])
                {
                    WorldDoors.instance.states[id] = WorldDoors.opened;
                    yield return new WaitForSeconds(0.45f);
                    yield return Settle(way.position, Heading(-normal));
                    WorldDoors.instance.states[id] = WorldDoors.closed;
                    yield return new WaitForSeconds(0.6f);
                    Shoved(way.position, way.position, "fechando com o jogador no vão");
                    yield return Leave(spots[0], "PORTA_PRENDE", way.position, "fechada com o jogador no vão");
                }
                WorldDoors.instance.states[id] = WorldDoors.closed;
                GameInput.simulatedMove = Vector2.zero;
            }
        }

        static IEnumerator Corner(Vector3 from, Vector3 into, string label)
        {
            Purge(false);
            yield return Settle(from, Heading(into - from));
            float still = 0f;
            float best = float.MaxValue;
            float hop = 0f;
            for (float t = 0f; t < 7f && still < 2f; t += Time.deltaTime)
            {
                Vector3 gap = into - player.transform.position;
                float flat = new Vector2(gap.x, gap.z).magnitude;
                if (flat < 0.3f) break;
                if (flat < best - 0.05f)
                {
                    best = flat;
                    still = 0f;
                }
                still += Time.deltaTime;
                hop += Time.deltaTime;
                if (still > 0.4f && hop > 0.8f && player.motor.isGrounded)
                {
                    GameInput.SimulatePress(GameButton.Jump);
                    hop = 0f;
                }
                player.motor.Face(Heading(gap), 4f);
                GameInput.simulatedMove = new Vector2(0f, 1f);
                GameInput.simulatedSprint = true;
                yield return null;
            }
            GameInput.simulatedMove = Vector2.zero;
            GameInput.simulatedSprint = false;
            yield return new WaitForSeconds(0.7f);
            Vector3 rest = player.transform.position;
            float far = 0f;
            Vector3 back = from - rest;
            for (int i = 0; i < 9 && far < 1.2f; i++)
            {
                player.motor.Face(Heading(back) + (i % 2 == 0 ? 1f : -1f) * ((i + 1) / 2) * 45f, 4f);
                for (float t = 0f; t < 0.9f && far < 1.2f; t += Time.deltaTime)
                {
                    if (t > 0.2f && player.motor.isGrounded) GameInput.SimulatePress(GameButton.Jump);
                    Purge(false);
                    GameInput.simulatedMove = new Vector2(0f, 1f);
                    yield return null;
                    Vector3 moved = player.transform.position - rest;
                    far = Mathf.Max(far, new Vector2(moved.x, moved.z).magnitude);
                }
            }
            GameInput.simulatedMove = Vector2.zero;
            if (far < 1.2f)
            {
                string touching = string.Empty;
                foreach (Collider hit in Physics.OverlapCapsule(rest + Vector3.up * 0.35f, rest + Vector3.up * 1.45f, 0.45f, Layers.worldMask, QueryTriggerInteraction.Ignore)) touching += $" {hit.name}";
                Fault("PRESO", rest, $"em {label}, partiu de {Where(from)} parou em {Where(rest)} agora {Where(player.transform.position)}, no chão {player.motor.isGrounded}, só saiu {far:0.00} m, encosta em{touching}");
            }
            if (rest.y < from.y - 1.5f) Fault("CAIU", rest, $"em {label}, de {Where(from)} para {Where(rest)}");
        }

        static IEnumerator Routes(string[] lines)
        {
            Vector3 end = Vector3.zero;
            bool placed = false;
            int stairs = 0;
            int stairsFine = 0;
            int legs = 0;
            int corners = 0;
            string wanted = Option("-oficinaSo", string.Empty);
            foreach (string line in lines)
            {
                string[] route = line.Split(';');
                if (route.Length < 7 || wanted.Length > 0 && !System.Array.Exists(wanted.Split('+'), part => route[0].Contains(part))) continue;
                var points = new List<Vector3>();
                for (int i = 1; i + 2 < route.Length; i += 3) points.Add(stand.World(new Vector3(side * Number(route[i]), Number(route[i + 1]), Number(route[i + 2]))));
                if (route[0].StartsWith("canto "))
                {
                    yield return Corner(points[0], points[1], route[0]);
                    placed = false;
                    corners++;
                    continue;
                }
                if (!placed || failed || (player.transform.position - points[0]).sqrMagnitude > 1f)
                {
                    yield return Settle(points[0], Heading(points[1] - points[0]));
                    placed = true;
                }
                else points[0] = player.transform.position;
                bool up = route[0].EndsWith(" sobe");
                bool stair = up || route[0].EndsWith(" desce");
                bool sprint = stair ? (stairs / 2 + (up ? 0 : 1)) % 2 == 0 : legs++ % 3 != 0;
                yield return Walk(points, sprint, route[0]);
                end = points[points.Count - 1];
                if (stair)
                {
                    stairs++;
                    if (!failed) stairsFine++;
                }
            }
            if (corners > 0) pilot.Note($"cantos {piece}: {corners} empurrados");
            string note = $"escadas {piece}: {stairsFine} de {stairs} trechos de subida e descida completos";
            pilot.Note(note);
            Debug.Log(note);
        }
    }
}
