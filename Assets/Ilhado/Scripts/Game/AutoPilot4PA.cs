using System.Collections;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot4PA
    {
        static Vector2 wantMove;
        static bool wantFire;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            wantMove = Vector2.zero;
            wantFire = false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            bool doorTest = System.Array.IndexOf(args, "-doorTest") >= 0;
            bool doorShots = System.Array.IndexOf(args, "-doorShots") >= 0;
            bool doorSync = System.Array.IndexOf(args, "-doorSync") >= 0;
            if (doorTest || doorShots) PoiBuild.recordAll = true;
            AutoPilot.RegisterMode("doorTest", (pilot, player, t) => Drive(pilot, player, t, DoorTest));
            AutoPilot.RegisterMode("doorShots", (pilot, player, t) => Drive(pilot, player, t, DoorShots));
            AutoPilot.RegisterMode("doorSync", (pilot, player, t) => Drive(pilot, player, t, DoorSyncHost));
            AutoPilot.RegisterMode("doorLoad", (pilot, player, t) => Drive(pilot, player, t, DoorLoad));
            AutoPilot.RegisterMode("doorPerf", (pilot, player, t) => Drive(pilot, player, t, DoorPerf));
            if (!doorSync || System.Array.IndexOf(args, "client") < 0) return;
            var watcher = new GameObject("[DoorWatcher]");
            Object.DontDestroyOnLoad(watcher);
            watcher.AddComponent<DoorSyncWatcher>();
        }

        static void Drive(AutoPilot pilot, PlayerAgent player, float t, System.Func<AutoPilot, PlayerAgent, IEnumerator> routine)
        {
            if (t < 1.5f) return;
            if (pilot.Once("paStart"))
            {
                if (player.vitals != null) player.vitals.godMode = true;
                if (player.cameraRig != null && player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
                pilot.StartCoroutine(routine(pilot, player));
            }
            GameInput.simulatedMove = wantMove;
            GameInput.simulatedFire = wantFire;
        }

        static string Pass(bool ok) => ok ? "OK" : "FALHOU";

        static List<WorldDoor> Doors(bool military, bool interior)
        {
            var list = new List<WorldDoor>();
            for (int i = 0; i < Game.pois.doorways.Count; i++)
            {
                WorldDoor door = Game.pois.DoorAt(i);
                if (door == null || door.doorway.military != military || door.doorway.interior != interior) continue;
                Vector3 front = door.doorway.position + door.doorway.rotation * Vector3.forward * 2.2f;
                if (!interior && door.doorway.position.y - Game.terrain.GetHeight(front.x, front.z) > 1.2f) continue;
                if (!interior && Physics.CheckCapsule(front + Vector3.up * 0.7f, front + Vector3.up * 1.6f, 0.35f, Layers.worldMask, QueryTriggerInteraction.Ignore)) continue;
                list.Add(door);
            }
            return list;
        }

        static void Stand(PlayerAgent player, WorldDoor door, float forward)
        {
            Quaternion rotation = door.doorway.rotation;
            Vector3 position = door.doorway.position + rotation * Vector3.forward * forward + Vector3.up * 0.12f;
            Vector3 facing = rotation * (forward > 0f ? Vector3.back : Vector3.forward);
            player.ServerTeleport(position, Mathf.Atan2(facing.x, facing.z) * Mathf.Rad2Deg);
        }

        static float Side(PlayerAgent player, WorldDoor door) => Vector3.Dot(player.transform.position - door.doorway.position, door.doorway.rotation * Vector3.forward);

        static void Look(PlayerAgent player, Vector3 target)
        {
            Vector3 to = target - player.eyePosition;
            float yaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
            float pitch = -Mathf.Atan2(to.y, new Vector2(to.x, to.z).magnitude) * Mathf.Rad2Deg;
            player.motor.AddRecoil(player.motor.pitch - pitch, Mathf.DeltaAngle(player.motor.yaw, yaw));
        }

        static IEnumerator Walk(float seconds)
        {
            wantMove = Vector2.up;
            yield return new WaitForSeconds(seconds);
            wantMove = Vector2.zero;
            yield return new WaitForSeconds(0.25f);
        }

        static IEnumerator DoorTest(AutoPilot pilot, PlayerAgent player)
        {
            PoiGenerator pois = Game.pois;
            WorldDoors doors = WorldDoors.instance;
            Geometry(pilot, pois);
            Glass(pilot, pois);
            List<WorldDoor> wood = Doors(false, false);
            List<WorldDoor> military = Doors(true, false);
            List<WorldDoor> inner = Doors(false, true);
            pilot.Note($"portas de casas={wood.Count} militares={military.Count} internas={inner.Count} estados={doors.states.Count}");
            if (wood.Count < 6)
            {
                pilot.Note("poucas portas para testar: FALHOU");
                pilot.Leave();
                yield break;
            }
            yield return UseDoor(pilot, player, doors, wood[0]);
            yield return BreakDoors(pilot, player, doors, wood);
            if (military.Count > 0) yield return MilitaryDoor(pilot, player, doors, military[0]);
            yield return EnemyAt(pilot, player, wood[4], "lobo");
            yield return EnemyAt(pilot, player, wood[5], "bandido");
            yield return ThroughGlass(pilot, player, pois);
            Game.save.SaveWorld();
            yield return new WaitForSeconds(1f);
            pilot.Note($"salvo mundo=\"{Game.save.currentWorldName}\" {Tally()}");
            pilot.Leave();
        }

        static IEnumerator UseDoor(AutoPilot pilot, PlayerAgent player, WorldDoors doors, WorldDoor door)
        {
            Stand(player, door, 1.7f);
            yield return new WaitForSeconds(1.2f);
            pilot.Shot("d01_porta_fechada");
            pilot.Note($"aviso na tela=\"{player.GetComponent<PlayerInteractor>().currentPrompt}\"");
            yield return Walk(1.2f);
            float blocked = Side(player, door);
            pilot.Note($"fechada bloqueia o jogador: lado={blocked:0.00} m {Pass(blocked > 0.2f)}");
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(0.8f);
            pilot.Shot("d02_porta_aberta");
            pilot.Note($"tecla de interagir abre: estado={door.state} {Pass(door.isOpen)}");
            yield return Walk(1.1f);
            float crossed = Side(player, door);
            pilot.Note($"aberta deixa passar: lado={crossed:0.00} m {Pass(crossed < -0.5f)}");
            Stand(player, door, -1.4f);
            yield return new WaitForSeconds(0.6f);
            pilot.Shot("d03_de_dentro_aberta");
            doors.ServerToggle(door.id, player);
            yield return new WaitForSeconds(0.8f);
            pilot.Shot("d04_de_dentro_fechada");
            Vector3 outward = door.doorway.rotation * Vector3.forward;
            bool sight = Physics.Linecast(door.center - outward, door.center + outward, Layers.shootMask, QueryTriggerInteraction.Ignore);
            pilot.Note($"fechada por dentro tampa visao e tiro: {Pass(!door.isOpen && sight)}");

            Vector3 threshold = door.doorway.position + Vector3.up * 0.1f;
            doors.ServerToggle(door.id, player);
            yield return new WaitForSeconds(0.6f);
            player.ServerTeleport(threshold, 0f);
            yield return new WaitForSeconds(0.4f);
            Vector3 before = player.transform.position;
            doors.ServerToggle(door.id, player);
            yield return new WaitForSeconds(0.8f);
            float pushed = (player.transform.position - before).magnitude;
            pilot.Note($"fechar com alguem no vao: deslocamento={pushed:0.00} m, folha solida={door.Box(0).enabled} {Pass(pushed < 0.4f)}");
            Stand(player, door, -1.6f);
            yield return new WaitForSeconds(0.5f);
            pilot.Note($"solida depois que ele sai: {Pass(door.Box(0).enabled)}");
        }

        static IEnumerator BreakDoors(AutoPilot pilot, PlayerAgent player, WorldDoors doors, List<WorldDoor> wood)
        {
            DebugCheats.Give(player, "machado", 1);
            DebugCheats.Give(player, "fuzil_ak", 1);
            DebugCheats.Give(player, "municao_762", 90);
            yield return new WaitForSeconds(0.8f);
            pilot.EquipAll(player);
            player.inventory.RequestBindHotbarRpc(8, Game.items.IndexOf(Game.items.Find("machado")));
            yield return new WaitForSeconds(0.6f);
            player.inventory.RequestSelectRpc(8);
            WorldDoor chopped = wood[1];
            Stand(player, chopped, 1.25f);
            yield return new WaitForSeconds(1.2f);
            Look(player, chopped.center);
            yield return new WaitForSeconds(0.2f);
            float health = doors.Health(chopped.id);
            float started = Time.time;
            int hits = 0;
            wantFire = true;
            while (!chopped.isBroken && Time.time - started < 25f)
            {
                float now = doors.Health(chopped.id);
                if (now < health - 0.01f)
                {
                    hits++;
                    health = now;
                }
                yield return null;
            }
            wantFire = false;
            pilot.Note($"machado ({player.weapon.heldItem?.id}) quebra a porta: golpes={hits + 1} tempo={Time.time - started:0.0}s {Pass(chopped.isBroken)}");
            yield return new WaitForSeconds(0.4f);
            pilot.Shot("d05_porta_destruida");
            pilot.Note($"vao livre para a porta do jogador: {Pass(WorldDoors.IsFree(chopped.id) && PoiDoorHook.isFree(chopped.id) && !PoiDoorHook.isFree(wood[0].id))}");
            yield return Walk(1.2f);
            pilot.Note($"vao destruido deixa passar: {Pass(Side(player, chopped) < -0.3f)}");

            WorldDoor shot = wood[2];
            Stand(player, shot, 3.2f);
            yield return new WaitForSeconds(0.8f);
            GameInput.SimulatePress(GameButton.Hotbar1);
            yield return new WaitForSeconds(1f);
            Look(player, shot.center);
            yield return new WaitForSeconds(0.2f);
            started = Time.time;
            while (!shot.isBroken && Time.time - started < 14f)
            {
                wantFire = Mathf.Repeat(Time.time, 0.6f) < 0.2f;
                Look(player, shot.center);
                yield return null;
            }
            wantFire = false;
            pilot.Note($"tiros ({player.weapon.heldItem?.id}) na porta: vida={doors.Health(shot.id):0} quebrou={shot.isBroken} tempo={Time.time - started:0.0}s {Pass(shot.isBroken)}");

            WorldDoor blasted = wood[3];
            DamageInfo blast = new DamageInfo(0f, blasted.center, Vector3.up, DamageSource.Explosion).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0);
            DamageSystem.Explode(blasted.center + blasted.doorway.rotation * Vector3.forward * 1.2f, 4f, 90f, 160f, blast);
            yield return new WaitForSeconds(0.3f);
            pilot.Note($"explosao quebra a porta: {Pass(blasted.isBroken)}");
        }

        static IEnumerator MilitaryDoor(AutoPilot pilot, PlayerAgent player, WorldDoors doors, WorldDoor door)
        {
            Stand(player, door, 1.7f);
            yield return new WaitForSeconds(1.2f);
            pilot.Shot("d06_porta_militar");
            DamageInfo hit = new DamageInfo(500f, door.center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0);
            DamageSystem.Apply(door, hit);
            DamageSystem.Explode(door.center, 4f, 90f, 900f, hit);
            bool standing = !door.isBroken;
            bool before = door.isOpen;
            doors.ServerToggle(door.id, player);
            yield return new WaitForSeconds(0.7f);
            pilot.Shot("d07_porta_militar_aberta");
            pilot.Note($"porta militar: resiste={standing} alterna={before}->{door.isOpen} {Pass(standing && door.isOpen != before && !WorldDoors.IsFree(door.id))}");
        }

        static string Tally()
        {
            int open = 0;
            int broken = 0;
            int wrong = 0;
            WorldDoors doors = WorldDoors.instance;
            for (int i = 0; i < doors.states.Count; i++)
            {
                WorldDoor door = Game.pois.DoorAt(i);
                if (door == null) continue;
                if (doors.states[i] == WorldDoors.opened) open++;
                if (doors.states[i] == WorldDoors.broken) broken++;
                bool visible = door.Pivot(0).GetComponentInChildren<MeshRenderer>().enabled;
                if (door.state != doors.states[i] || visible == (doors.states[i] == WorldDoors.broken)) wrong++;
            }
            return $"portas={doors.states.Count} abertas={open} destruidas={broken} divergentes={wrong}";
        }

        static void Geometry(AutoPilot pilot, PoiGenerator pois)
        {
            int count = 0;
            int bad = 0;
            float widest = 0f;
            float highest = 0f;
            float deepest = 0f;
            float narrow = float.MaxValue;
            float low = float.MaxValue;
            for (int i = 0; i < pois.doorways.Count; i++)
            {
                PoiDoorway doorway = pois.doorways[i];
                WorldDoor door = pois.DoorAt(i);
                if (door == null)
                {
                    bad++;
                    continue;
                }
                count++;
                if (!doorway.interior)
                {
                    narrow = Mathf.Min(narrow, doorway.width);
                    low = Mathf.Min(low, doorway.height);
                }
                Quaternion inverse = Quaternion.Inverse(doorway.rotation);
                float left = float.MaxValue;
                float right = float.MinValue;
                float covered = 0f;
                for (int k = 0; k < door.leafCount; k++)
                {
                    BoxCollider box = door.Box(k);
                    Vector3 half = box.size * 0.5f;
                    Vector3 a = inverse * (box.transform.TransformPoint(-half) - doorway.position);
                    Vector3 c = inverse * (box.transform.TransformPoint(half) - doorway.position);
                    left = Mathf.Min(left, Mathf.Min(a.x, c.x));
                    right = Mathf.Max(right, Mathf.Max(a.x, c.x));
                    covered += Mathf.Abs(a.x - c.x);
                    highest = Mathf.Max(highest, Mathf.Max(Mathf.Min(a.y, c.y), doorway.height - Mathf.Max(a.y, c.y)));
                    deepest = Mathf.Max(deepest, Mathf.Max(Mathf.Abs(a.z), Mathf.Abs(c.z)));
                }
                float gap = Mathf.Max(Mathf.Max(left + doorway.width * 0.5f, doorway.width * 0.5f - right), doorway.width - covered);
                widest = Mathf.Max(widest, gap);
                if (gap > 0.02f) bad++;
            }
            pilot.Note($"encaixe das folhas: portas={count} foraDoVao={bad} folgaLateralMax={widest * 100f:0.0}cm folgaVerticalMax={highest * 100f:0.0}cm distanciaDoMeioDaParedeMax={deepest * 100f:0.0}cm vaoExternoMinimo={narrow:0.00}x{low:0.00} {Pass(bad == 0 && highest < 0.02f)}");
        }

        static void Glass(AutoPilot pilot, PoiGenerator pois)
        {
            int windows = 0;
            int clear = 0;
            int walled = 0;
            string sample = string.Empty;
            for (int r = 0; r < pois.buildRecords.Count; r++)
            {
                PoiRecord record = pois.buildRecords[r];
                for (int o = 0; o < record.openings.Count; o++)
                {
                    PoiOpeningRecord opening = record.openings[o];
                    if (opening.kind != OpeningKind.Window || opening.interior || opening.bottom > Game.terrain.GetHeight(opening.center.x, opening.center.z) + 5f) continue;
                    windows++;
                    Vector3 right = Vector3.Cross(Vector3.up, opening.outward);
                    Vector3 middle = new Vector3(opening.center.x, Mathf.Lerp(opening.bottom, opening.top, 0.3f), opening.center.z) + right * (opening.width * 0.23f);
                    bool free = !Physics.Linecast(middle - opening.outward * 0.16f, middle + opening.outward * 0.2f, Layers.shootMask, QueryTriggerInteraction.Ignore);
                    if (free) clear++;
                    else if (sample.Length < 160) sample += " " + record.GroupName(opening.group) + middle.ToString("F1");
                    if (Physics.CheckSphere(middle, 0.1f, 1 << Layers.pane, QueryTriggerInteraction.Ignore)) walled++;
                    else if (sample.Length < 300) sample += $" semBarreira:{record.GroupName(opening.group)} {opening.width:0.00}x{opening.top - opening.bottom:0.00} {middle:F1}";
                }
            }
            pilot.Note($"janelas={windows} tiro/visao atravessa={clear} barram jogador={walled} {Pass(windows > 0 && clear == windows && walled == windows)}{sample}");
        }

        static IEnumerator EnemyAt(AutoPilot pilot, PlayerAgent player, WorldDoor door, string enemyId)
        {
            Stand(player, door, -2.2f);
            yield return new WaitForSeconds(0.6f);
            Vector3 outward = door.doorway.rotation * Vector3.forward;
            Enemy enemy = Game.enemies.ServerSpawn(enemyId, door.doorway.position + outward * 2.6f + Vector3.up * 0.2f, 20f);
            if (enemy == null)
            {
                pilot.Note("inimigo nao surgiu: " + enemyId);
                yield break;
            }
            float started = Time.time;
            float nextPoke = 0f;
            while (door.state == WorldDoors.closed && Time.time - started < 30f && enemy != null)
            {
                if (Time.time > nextPoke)
                {
                    nextPoke = Time.time + 2f;
                    DamageSystem.Apply(enemy, new DamageInfo(1f, enemy.transform.position, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
                }
                yield return null;
            }
            float took = Time.time - started;
            pilot.Note($"{enemyId} (atirador={enemy != null && enemy.isRanged}) contra a porta: estado={door.state} em {took:0.0}s {Pass(door.state != WorldDoors.closed)}");
            started = Time.time;
            while (enemy != null && Time.time - started < 5f && Vector3.Dot(enemy.transform.position - door.doorway.position, outward) > -0.2f) yield return null;
            if (enemy != null) pilot.Note($"{enemyId} depois: lado={Vector3.Dot(enemy.transform.position - door.doorway.position, outward):0.00} m (negativo = entrou)");
            Game.enemies.ServerKillAll(player.transform.position, 40f);
            yield return new WaitForSeconds(0.5f);
        }

        static IEnumerator ThroughGlass(AutoPilot pilot, PlayerAgent player, PoiGenerator pois)
        {
            for (int r = 0; r < pois.buildRecords.Count; r++)
            {
                PoiRecord record = pois.buildRecords[r];
                if (record.kind != PoiKind.Village && record.kind != PoiKind.Town) continue;
                for (int o = 0; o < record.openings.Count; o++)
                {
                    PoiOpeningRecord opening = record.openings[o];
                    if (opening.kind != OpeningKind.Window || opening.interior || opening.width < 0.8f) continue;
                    Vector3 right = Vector3.Cross(Vector3.up, opening.outward);
                    Vector3 pane = new Vector3(opening.center.x, Mathf.Lerp(opening.bottom, opening.top, 0.32f), opening.center.z) + right * (opening.width * 0.22f);
                    Vector3 inside = pane - opening.outward * 1.1f;
                    Vector3 outside = pane + opening.outward * 4f;
                    if (Physics.CheckCapsule(new Vector3(inside.x, opening.bottom - 0.3f, inside.z), new Vector3(inside.x, opening.bottom + 0.6f, inside.z), 0.3f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                    if (Physics.Linecast(inside, outside, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                    float ground = Game.terrain.GetHeight(outside.x, outside.z);
                    if (Mathf.Abs(ground - opening.bottom) > 1.8f) continue;
                    yield return GlassFight(pilot, player, opening, pane, inside, outside, ground);
                    yield break;
                }
            }
            pilot.Note("nenhuma janela livre para o teste de tiro: FALHOU");
        }

        static IEnumerator GlassFight(
            AutoPilot pilot,
            PlayerAgent player,
            PoiOpeningRecord opening,
            Vector3 pane,
            Vector3 inside,
            Vector3 outside,
            float ground)
        {
            Vector3 feet = new Vector3(inside.x, opening.bottom - 0.85f, inside.z);
            player.ServerTeleport(feet, Mathf.Atan2(opening.outward.x, opening.outward.z) * Mathf.Rad2Deg);
            Enemy enemy = Game.enemies.ServerSpawn("mumia", new Vector3(outside.x, ground + 0.1f, outside.z), 5f);
            if (enemy == null) yield break;
            enemy.moveSpeed = enemy.lungeSpeed = enemy.aggroRange = 0f;
            enemy.patrolRadius = enemy.attackRange = enemy.knockbackScale = 0f;
            yield return new WaitForSeconds(1.2f);
            pilot.Shot("d08_atras_do_vidro");
            float before = enemy.health.Value;
            float started = Time.time;
            while (enemy != null && enemy.isAlive && Time.time - started < 4f)
            {
                Look(player, enemy.transform.position + Vector3.up * 1.1f);
                wantFire = Mathf.Repeat(Time.time, 0.6f) < 0.2f;
                yield return null;
            }
            wantFire = false;
            float after = enemy != null ? enemy.health.Value : 0f;
            pilot.Note($"tiro atraves do vidro: vida do alvo {before:0} -> {after:0} {Pass(after < before)}");
            Look(player, pane);
            yield return Walk(1.5f);
            float side = Vector3.Dot(player.transform.position - opening.center, opening.outward);
            pilot.Note($"jogador nao atravessa a janela: lado={side:0.00} m {Pass(side < 0f)}");
            Game.enemies.ServerKillAll(player.transform.position, 40f);
        }

        static IEnumerator DoorLoad(AutoPilot pilot, PlayerAgent player)
        {
            yield return new WaitForSeconds(2f);
            pilot.Note($"carregado mundo=\"{Game.save.currentWorldName}\" {Tally()}");
            pilot.Leave();
        }

        static IEnumerator DoorSyncHost(AutoPilot pilot, PlayerAgent player)
        {
            List<WorldDoor> wood = Doors(false, false);
            WorldDoors doors = WorldDoors.instance;
            for (int i = 0; i < 3; i++)
            {
                Stand(player, wood[i], 1.6f);
                yield return new WaitForSeconds(0.7f);
                doors.ServerToggle(wood[i].id, player);
                yield return new WaitForSeconds(0.4f);
            }
            for (int i = 3; i < 5; i++) Break(wood[i], player);
            yield return new WaitForSeconds(1f);
            pilot.Note("anfitriao antes do cliente: " + Tally());
            while (Game.players.Count < 2) yield return null;
            yield return new WaitForSeconds(4f);
            PlayerAgent guest = null;
            for (int i = 0; i < Game.players.Count; i++)
            {
                if (Game.players[i] != player) guest = Game.players[i];
            }
            if (guest == null) yield break;
            guest.vitals.godMode = true;
            WorldDoor target = wood[5];
            byte before = target.state;
            float started = Time.time;
            while (target.state == before && Time.time - started < 20f)
            {
                Stand(guest, target, 1.5f);
                yield return new WaitForSeconds(0.5f);
            }
            pilot.Note($"cliente abriu a porta {target.id}: {before} -> {target.state} {Pass(target.isOpen)}");
            Break(wood[6], player);
            yield return new WaitForSeconds(1f);
            pilot.Note("anfitriao no fim: " + Tally());
            while (Game.players.Count > 1) yield return null;
            pilot.Leave();
        }

        static void Break(WorldDoor door, PlayerAgent player) => DamageSystem.Apply(door, new DamageInfo(90f, door.center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));

        sealed class DoorSyncWatcher : MonoBehaviour
        {
            float joined = -1f;
            bool first;
            bool last;
            int asked;
            float nextAsk;

            void Update()
            {
                AutoPilot pilot = FindAnyObjectByType<AutoPilot>();
                PlayerAgent player = Game.localPlayer;
                WorldDoors doors = WorldDoors.instance;
                if (pilot == null || player == null || doors == null || !Game.worldReady || Game.pois == null || doors.states.Count == 0) return;
                if (joined < 0f) joined = Time.time;
                float age = Time.time - joined;
                if (age > 2f && !first)
                {
                    first = true;
                    pilot.Note("cliente ao entrar: " + Tally());
                }
                if (Time.time > nextAsk && asked < 40) Ask(player);
                if (age < 45f || last) return;
                last = true;
                pilot.Note($"cliente no fim (pedidos={asked}): " + Tally());
            }

            void Ask(PlayerAgent player)
            {
                nextAsk = Time.time + 0.4f;
                WorldDoor near = null;
                float best = 2.6f;
                for (int i = 0; i < Game.pois.doorways.Count; i++)
                {
                    WorldDoor door = Game.pois.DoorAt(i);
                    if (door == null || door.state != WorldDoors.closed) continue;
                    float distance = Vector3.Distance(door.center, player.eyePosition);
                    if (distance >= best) continue;
                    best = distance;
                    near = door;
                }
                if (near == null) return;
                asked++;
                near.Interact(player);
            }
        }

        static IEnumerator DoorPerf(AutoPilot pilot, PlayerAgent player)
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            var added = new List<Renderer>();
            foreach (MeshRenderer renderer in Object.FindObjectsByType<MeshRenderer>())
            {
                string name = renderer.gameObject.name;
                if (name == "Folha" || name == "Vidro" || name == "Vitral") added.Add(renderer);
            }
            var frames = new int[2];
            var seconds = new float[2];
            for (int i = 0; i < 6; i++)
            {
                pilot.TeleportNear(player, i % 2 == 0 ? PoiKind.Town : PoiKind.Village, -14f);
                yield return new WaitForSeconds(2.5f);
                for (int turn = 0; turn < 4; turn++)
                {
                    bool shown = turn % 2 == 0;
                    for (int k = 0; k < added.Count; k++) added[k].forceRenderingOff = !shown;
                    yield return new WaitForSeconds(0.3f);
                    float started = Time.realtimeSinceStartup;
                    int first = Time.frameCount;
                    yield return new WaitForSeconds(1.5f);
                    frames[shown ? 0 : 1] += Time.frameCount - first;
                    seconds[shown ? 0 : 1] += Time.realtimeSinceStartup - started;
                }
            }
            pilot.Note($"fps com portas e vidros={frames[0] / seconds[0]:0.0} sem={frames[1] / seconds[1]:0.0} pecas={added.Count}");
            pilot.Leave();
        }

        static IEnumerator DoorShots(AutoPilot pilot, PlayerAgent player)
        {
            yield return new WaitForSeconds(0.5f);
            WorldDoors doors = WorldDoors.instance;
            List<WorldDoor> wood = Doors(false, false);
            var seen = new HashSet<int>();
            int taken = 0;
            for (int i = 0; i < wood.Count && taken < 9; i++)
            {
                WorldDoor door = wood[i];
                if (!seen.Add(door.doorway.poiIndex)) continue;
                Quaternion turn = door.doorway.rotation;
                Vector3 front = door.doorway.position + turn * new Vector3(1.1f, 1.65f, 3.1f);
                Vector3 inner = door.doorway.position + turn * new Vector3(0.5f, 1.6f, -2.2f);
                pilot.DroneShot($"p{taken:00}_a_fechada", front, door.center, 62f, 600f);
                pilot.DroneShot($"p{taken:00}_b_dentro", inner, door.center, 72f, 600f);
                Stand(player, door, 1.4f);
                yield return new WaitForSeconds(0.4f);
                doors.ServerToggle(door.id, player);
                yield return new WaitForSeconds(0.7f);
                pilot.DroneShot($"p{taken:00}_c_aberta", front, door.center, 62f, 600f);
                pilot.DroneShot($"p{taken:00}_d_dentro_aberta", inner, door.center, 72f, 600f);
                taken++;
            }
            int windows = 0;
            int tents = 0;
            IReadOnlyList<PoiRecord> records = Game.pois.buildRecords;
            for (int r = 0; r < records.Count; r++)
            {
                if (windows < 10 && WindowShot(pilot, records[r], windows)) windows++;
                yield return null;
                tents = TentShots(pilot, records[r], tents);
            }
            int texts = Object.FindObjectsByType<TMPro.TextMeshPro>(FindObjectsInactive.Include).Length;
            pilot.Note($"fotos: portas={taken} janelas={windows} barracas={tents} textos3D no mundo={texts}");
            pilot.Leave();
        }

        static bool WindowShot(AutoPilot pilot, PoiRecord record, int index)
        {
            for (int o = 0; o < record.openings.Count; o++)
            {
                PoiOpeningRecord opening = record.openings[o];
                if (opening.kind != OpeningKind.Window || opening.interior) continue;
                Vector3 middle = new Vector3(opening.center.x, (opening.bottom + opening.top) * 0.5f, opening.center.z);
                Vector3 side = Vector3.Cross(Vector3.up, opening.outward);
                if (Physics.Linecast(middle + opening.outward * 0.3f, middle + opening.outward * 5f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                pilot.DroneShot($"j{index:00}_a_fora", middle + opening.outward * 1.9f + side * 0.6f + Vector3.up * 0.15f, middle, 62f, 600f);
                pilot.DroneShot($"j{index:00}_b_dentro", middle - opening.outward * 1.5f - side * 0.4f + Vector3.up * 0.15f, middle + opening.outward * 0.5f, 74f, 900f);
                return true;
            }
            return false;
        }

        static int TentShots(AutoPilot pilot, PoiRecord record, int tents)
        {
            for (int g = 0; g < record.groups.Count && tents < 14; g++)
            {
                string name = record.groups[g].name;
                if (name != "Barraca" && name != "Tenda" && name != "Abrigo") continue;
                var bounds = new Bounds();
                bool any = false;
                for (int p = 0; p < record.parts.Count; p++)
                {
                    if (record.parts[p].group != g) continue;
                    if (any) bounds.Encapsulate(record.parts[p].center);
                    else bounds = new Bounds(record.parts[p].center, Vector3.zero);
                    any = true;
                }
                if (!any) continue;
                Vector3 eye = bounds.center + Quaternion.Euler(0f, 35f + tents * 90f, 0f) * new Vector3(0f, 1.8f, name == "Tenda" ? 7f : 4.8f);
                eye.y = Mathf.Max(eye.y, Game.terrain.GetHeight(eye.x, eye.z) + 1.4f);
                pilot.DroneShot($"t{tents:00}_{name}", eye, bounds.center, 55f, 500f);
                tents++;
            }
            return tents;
        }
    }
}
