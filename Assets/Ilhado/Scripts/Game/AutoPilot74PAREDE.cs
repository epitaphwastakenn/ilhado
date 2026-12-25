using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot74PAREDE
    {
        const float inner = 2.85f;

        static AutoPilot pilot;
        static PlayerAgent player;
        static Vector3 site;
        static readonly List<StructurePiece> shell = new List<StructurePiece>();
        static readonly List<StructurePiece> roof = new List<StructurePiece>();

        public static void Register()
        {
            AutoPilot.RegisterMode("parede74", (owner, agent, t) => Begin(owner, agent, t, Objects));
            AutoPilot.RegisterMode("paredeMundo74", (owner, agent, t) => Begin(owner, agent, t, Places));
            AutoPilot.RegisterMode("paredeInimigo74", (owner, agent, t) => Begin(owner, agent, t, Raiders));
            AutoPilot.RegisterMode("paredeMp74", (owner, agent, t) => Begin(owner, agent, t, Game.isServer ? Together : (System.Func<IEnumerator>)Guest));
            AutoPilot.RegisterMode("paredeAndar74", (owner, agent, t) => Begin(owner, agent, t, Storeys));
            AutoPilot.RegisterMode("paredeGolpe74", (owner, agent, t) => Begin(owner, agent, t, Strikers));
            AutoPilot.RegisterMode("consertos74", (owner, agent, t) => Begin(owner, agent, t, Mends));
            AutoPilot.RegisterMode("cartoesAbrir74", (owner, agent, t) => Begin(owner, agent, t, Cards));
            AutoPilot.ShareMode("paredeMp74");
        }

        static void Begin(AutoPilot owner, PlayerAgent agent, float t, System.Func<IEnumerator> routine)
        {
            if (t < 1.5f || !Game.worldReady || !owner.Once("parede74")) return;
            pilot = owner;
            player = agent;
            pilot.StartCoroutine(routine());
        }

        static void Check(bool ok, string text) => pilot.Note((ok ? "OK " : "FALHA ") + text);

        static WaitForSecondsRealtime Wait(float seconds) => new WaitForSecondsRealtime(seconds);

        static Vector3 At(float x, float y, float z) => site + new Vector3(x, y, z);

        static StructurePiece Spawn(string id, Vector3 position, float yaw, string owner)
        {
            BuildPiece piece = Game.data.buildCatalog.Find(id);
            var state = new StructureSave { pieceId = id, position = position, rotation = Quaternion.Euler(0f, yaw, 0f), health = piece.maxHealth, ownerName = owner };
            return Game.building.ServerSpawn(piece, state, true);
        }

        static StructurePiece Furnish(BuildPiece piece, string owner)
        {
            var made = piece.prefab.GetComponent<StructurePiece>();
            Vector3 size = made.boundsSize;
            Vector3 middle = made.boundsCenter;
            float y = piece.mount == MountKind.Wall ? 1.6f : piece.mount == MountKind.Ceiling ? BuildingSystem.wallHeight - 0.01f - size.y * 0.5f - middle.y : 0f;
            StructurePiece result = Spawn(piece.id, At(1.5f, y, inner - 0.01f - size.z * 0.5f + middle.z), 180f, owner);
            Physics.SyncTransforms();
            return result;
        }

        static void House(string tier, string owner)
        {
            for (int i = 0; i < Game.building.structures.Count; i++) if (Game.building.structures[i] != null) shell.Add(Game.building.structures[i]);
            foreach (StructurePiece old in shell) if (old != null && old.IsSpawned) old.NetworkObject.Despawn(true);
            shell.Clear();
            roof.Clear();
            site = AutoPilot4G.TestSite();
            float top = site.y;
            for (int i = 0; i < 81; i++) top = Mathf.Max(top, Game.terrain.GetHeight(site.x + (i % 9 - 4) * 1.6f, site.z + (i / 9 - 4) * 1.6f));
            site.y = top + 0.25f;
            for (int x = -1; x <= 1; x += 2)
            {
                for (int z = -3; z <= 3; z += 2) Spawn("fundacao_" + tier, At(x * 1.5f, 0f, z * 1.5f), 0f, owner);
                for (int z = -1; z <= 1; z += 2)
                {
                    roof.Add(Spawn("piso_" + tier, At(x * 1.5f, BuildingSystem.storeyHeight, z * 1.5f), 0f, owner));
                    shell.Add(Spawn("parede_" + tier, At(z * 1.5f, 0f, x * 3f), 0f, owner));
                    shell.Add(Spawn("parede_" + tier, At(x * 3f, 0f, z * 1.5f), 90f, owner));
                }
            }
            Physics.SyncTransforms();
        }

        static bool Current(GameObject target) => player.interactor.current is Component found && found != null && found.gameObject == target;

        static string State(GameObject target)
        {
            string text = string.Empty;
            if (target.TryGetComponent(out ContainerBase box)) text += "aberto=" + box.viewerCount;
            if (target.TryGetComponent(out BaseLight lamp)) text += " aceso=" + lamp.lit.Value;
            if (target.TryGetComponent(out Bed bed)) text += " cama=" + bed.assignedName;
            if (target.TryGetComponent(out Generator engine)) text += " motor=" + engine.running.Value;
            if (target.TryGetComponent(out Furniture chair)) text += " cortina=" + chair.gathered.Value;
            if (target.TryGetComponent(out Door door)) text += " porta=" + door.isOpen;
            return text;
        }

        static IEnumerator Stand(Vector3 feet, Vector3 look, float seconds)
        {
            player.ServerTeleport(feet + Vector3.up * 0.03f, 0f);
            yield return null;
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                AutoPilot5ST.Aim(player, look);
                yield return null;
            }
        }

        static IEnumerator Perspective(bool third)
        {
            if (player.cameraRig.isThirdPerson != third) GameInput.SimulatePress(GameButton.Perspective);
            yield return Wait(0.3f);
        }

        static IEnumerator Objects()
        {
            player.vitals.godMode = true;
            foreach (string tier in new[] { "metal", "madeira" })
            {
                House(tier, player.displayName);
                yield return Stand(At(1.5f, 0f, 0f), At(1.5f, 1f, 3f), 0.6f);
                int outside = 0;
                int leaks = 0;
                int orders = 0;
                int answered = 0;
                int inside = 0;
                int served = 0;
                int grid = 0;
                int gridLeaks = 0;
                var trouble = new List<string>();
                foreach (BuildPiece piece in Game.data.buildCatalog.pieces)
                {
                    if (piece.prefab == null || piece.kind != PieceKind.Placeable || piece.prefab.GetComponent<IInteractable>() == null || piece.prefab.GetComponent<StructurePiece>().boundsSize.x > 3f) continue;
                    if (tier == "madeira" && inside >= 8) break;
                    StructurePiece made = Furnish(piece, player.displayName);
                    if (made == null) continue;
                    GameObject target = made.gameObject;
                    if (target.TryGetComponent(out Generator engine)) engine.ServerSet(20f, false);
                    if (target.TryGetComponent(out Bed bed)) bed.ServerSetAssigned(string.Empty);
                    var use = target.GetComponent<IInteractable>();
                    bool third = false;
                    for (int i = 0; i < 8; i++)
                    {
                        if (i == 6) yield return Perspective(true);
                        third = i >= 6;
                        Vector3 feet = i == 5 ? At(1.5f, BuildingSystem.storeyHeight, made.center.z - site.z) : At(1.5f + (i % 3 - 1) * 0.8f, 0f, i % 2 == 0 ? 3.6f : 4.1f);
                        GameInput.simulatedCrouch = i == 3 || i == 4;
                        yield return Stand(feet, i % 2 == 0 ? made.center : made.center + Vector3.up * 0.3f, i == 3 || i == 5 ? 0.35f : 0.12f);
                        outside++;
                        if (Current(target))
                        {
                            leaks++;
                            trouble.Add(piece.id + " visto de fora " + i);
                        }
                        string before = State(target);
                        use.Interact(player);
                        yield return Wait(0.06f);
                        orders++;
                        if (State(target) != before)
                        {
                            answered++;
                            trouble.Add(piece.id + " usado de fora " + i + before + " ->" + State(target));
                        }
                        if (Game.ui != null) Game.ui.CloseAll();
                    }
                    GameInput.simulatedCrouch = false;
                    if (third) yield return Perspective(false);
                    for (int i = 0; i < 280; i++)
                    {
                        grid++;
                        if (!InteractSight.Reaches(At(0.3f + i % 7 * 0.4f, 0.3f + i / 7 % 10 * 0.28f, 3.17f + i / 70 * 0.35f), use)) continue;
                        gridLeaks++;
                        if (gridLeaks < 12) trouble.Add(piece.id + " na grade " + i);
                    }
                    float front = inner - made.boundsSize.z - 0.75f;
                    yield return Stand(At(1.5f, 0f, front), made.center, 0.35f);
                    inside++;
                    bool seen = Current(target);
                    string idle = State(target);
                    use.Interact(player);
                    yield return Wait(0.3f);
                    bool changed = idle.Length == 0 || State(target) != idle || target.TryGetComponent(out Furniture seat) && !seat.opens || target.TryGetComponent(out DefenseBox _);
                    if (seen && changed) served++;
                    else trouble.Add(piece.id + " de dentro: mira=" + seen + " muda=" + changed + idle + " atual=" + player.interactor.current);
                    if (player.seat != null && player.seat.isBusy) player.seat.GetType().GetMethod("AskStand")?.Invoke(player.seat, null);
                    if (Game.ui != null) Game.ui.CloseAll();
                    if (made.IsSpawned) made.NetworkObject.Despawn(true);
                    yield return Wait(0.15f);
                }
                WorldItem item = WorldItem.ServerSpawn(new ItemStack(Game.items.IndexOf("madeira"), 5), At(1.5f, 0.3f, 2.72f));
                yield return Stand(At(1.5f, 0f, 3.6f), item.transform.position, 0.4f);
                outside++;
                if (Current(item.gameObject)) trouble.Add("item visto de fora");
                item.RequestPickupRpc();
                yield return Wait(0.1f);
                Check(item != null && item.IsSpawned, tier + ": item encostado na parede não é pego por fora");
                yield return Stand(At(1.5f, 0f, 1.6f), At(1.5f, 0.1f, 2.72f), 0.4f);
                bool shown = item != null && Current(item.gameObject);
                if (item != null) item.RequestPickupRpc();
                yield return Wait(0.2f);
                Check(shown && (item == null || !item.IsSpawned), tier + ": item é pego por dentro");
                Check(leaks == 0, $"{tier}: por fora nenhuma mira pega objeto de dentro, {leaks} vazaram em {outside}");
                Check(answered == 0, $"{tier}: anfitrião recusa pedidos por fora, {answered} aceitos em {orders}");
                Check(gridLeaks == 0, $"{tier}: olhos em grade por fora, {gridLeaks} vazaram em {grid}");
                Check(served == inside && inside > 7, $"{tier}: por dentro funcionam {served} de {inside}");
                foreach (string line in trouble) pilot.Note("   " + line);
                yield return DoorCase(tier);
            }
            pilot.Note("FIM");
            pilot.Leave();
        }

        static IEnumerator DoorCase(string tier)
        {
            StructurePiece wall = shell.First(piece => Vector3.Distance(piece.transform.position, At(1.5f, 0f, 3f)) < 0.2f);
            wall.NetworkObject.Despawn(true);
            shell.Remove(wall);
            shell.Add(Spawn("batente_" + tier, At(1.5f, 0f, 3f), 0f, player.displayName));
            StructurePiece leaf = Spawn("porta_" + tier, At(1.5f, 0f, 3f), 0f, player.displayName);
            StructurePiece chest = Spawn("caixa_madeira", At(1.5f, 0f, 1.6f), 0f, player.displayName);
            Physics.SyncTransforms();
            int good = 0;
            for (int i = 0; i < 4; i++)
            {
                yield return Stand(At(1.5f, 0f, i % 2 == 0 ? 4.4f : 2.35f - 0.1f), At(1.5f, 1.2f, 3f), 0.4f);
                bool seen = Current(leaf.gameObject) || leaf.door.isOpen;
                bool open = leaf.door.isOpen;
                leaf.door.Interact(player);
                yield return Wait(1f);
                if (seen && leaf.door.isOpen != open) good++;
            }
            Check(good == 4, $"{tier}: porta abre e fecha dos dois lados, {good} de 4");
            leaf.door.open.Value = false;
            yield return Wait(1f);
            yield return Stand(At(1.5f, 0f, 3.7f), chest.center, 0.4f);
            bool shut = !Current(chest.gameObject);
            chest.storage.RequestOpenRpc();
            yield return Wait(0.1f);
            shut &= chest.storage.viewerCount == 0;
            leaf.door.open.Value = true;
            yield return Wait(1f);
            yield return Stand(At(1.5f, 0f, 3.7f), chest.center, 0.4f);
            bool clear = Current(chest.gameObject);
            Check(shut && clear, $"{tier}: porta fechada esconde o baú ({shut}) e aberta mostra ({clear})");
            chest.NetworkObject.Despawn(true);
            leaf.NetworkObject.Despawn(true);
            StructurePiece frame = shell[shell.Count - 1];
            frame.NetworkObject.Despawn(true);
            shell[shell.Count - 1] = Spawn("janela_" + tier, At(1.5f, 0f, 3f), 0f, player.displayName);
            chest = Spawn("armario_madeira", At(1.5f, 0f, 1.9f), 0f, player.displayName);
            yield return Stand(At(1.5f, 0f, 3.7f), chest.center + Vector3.up * 0.5f, 0.4f);
            Check(Current(chest.gameObject), tier + ": pela janela aberta alcança o armário, atual=" + player.interactor.current);
            chest.NetworkObject.Despawn(true);
        }

        static IEnumerator Places()
        {
            player.vitals.godMode = true;
            AutoPilot5ST.FreezeEnemies();
            yield return Perspective(false);
            var kinds = new (string name, Component[] all)[]
            {
                ("vendedor", Object.FindObjectsByType<Trader>()),
                ("altar", ChallengeAltar.all.ToArray()),
                ("porta do mundo", Object.FindObjectsByType<WorldDoor>()),
                ("bomba", Object.FindObjectsByType<FuelPump>()),
                ("arbusto", Object.FindObjectsByType<BerryBush>()),
                ("veiculo", Object.FindObjectsByType<Vehicle>()),
                ("porta secreta", Object.FindObjectsByType<SecretDoorUse>())
            };
            foreach ((string name, Component[] all) in kinds)
            {
                int tried = 0;
                int seen = 0;
                int server = 0;
                foreach (Component thing in all.Take(12))
                {
                    var use = (IInteractable)thing;
                    Collider part = thing.GetComponentInChildren<Collider>();
                    if (part == null) continue;
                    Vector3 middle = thing is Vehicle car ? car.center : thing is WorldDoor door ? door.center : part.bounds.center;
                    bool stood = false;
                    bool found = false;
                    bool allowed = false;
                    for (int i = 0; i < 16 && !found; i++)
                    {
                        Vector3 way = Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward;
                        Vector3 spot = part.bounds.ClosestPoint(middle + way * 9f);
                        spot = new Vector3(spot.x, middle.y, spot.z) + way * (i < 8 ? 0.9f : 1.5f);
                        if (!Physics.Raycast(spot + Vector3.up * 0.6f, Vector3.down, out RaycastHit hit, 4f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                        if (Physics.CheckCapsule(hit.point + Vector3.up * 0.45f, hit.point + Vector3.up * 1.6f, 0.33f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                        stood = true;
                        yield return Stand(hit.point, middle, 0.25f);
                        found = ReferenceEquals(player.interactor.current, use) || player.interactor.current is VehicleTrunk && use is Vehicle;
                        allowed = InteractSight.ServerReaches(player, use);
                    }
                    if (!stood || !found && Vector3.Distance(player.eyePosition, middle) > 5f) continue;
                    tried++;
                    if (found) seen++;
                    if (allowed) server++;
                    if (!found || !allowed) pilot.Note($"   {name} {middle:0.0} mira={found} anfitrião={allowed} atual={player.interactor.current} olho={player.eyePosition:0.0} alcança={InteractSight.Reaches(player.eyePosition, use)} distância={Vector3.Distance(player.eyePosition, middle):0.0}");
                }
                Check(seen == tried && server == tried, $"{name}: {seen} miras e {server} aceites em {tried} de {all.Length}");
            }
            pilot.Leave();
        }

        static string Aim(Enemy enemy)
        {
            const System.Reflection.BindingFlags hidden = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            var piece = typeof(Enemy).GetField("bashTarget", hidden).GetValue(enemy) as StructurePiece;
            object prey = typeof(Enemy).GetField("target", hidden)?.GetValue(enemy);
            return $"[{enemy.displayName} {enemy.transform.position - site:0.0} alvo={(prey != null)} bate={(piece != null ? piece.pieceId : "nada")}]";
        }

        static IEnumerator Raiders()
        {
            string[] horde = { "goblin", "gosma", "mumia", "lobo" };
            foreach (string tier in new[] { "metal", "madeira" })
            {
                House(tier, player.displayName);
                StructurePiece chest = Spawn("armario_madeira", At(1.5f, 0f, 2.5f), 180f, player.displayName);
                StructurePiece bench = Spawn("bancada", At(-1.5f, 0f, 2.35f), 180f, player.displayName);
                player.vitals.godMode = false;
                yield return Stand(At(0f, 0f, 2.4f), At(0f, 1f, 3f), 0.6f);
                var raiders = new List<Enemy>();
                for (int i = 0; i < 8; i++)
                {
                    Enemy enemy = Game.enemies.ServerSpawn(horde[i % 4], i < 5 ? At(-2.6f + i * 1.3f, 0.1f, 3.9f) : At(0.6f + (i - 5) * 0.7f, BuildingSystem.storeyHeight + 0.1f, 2f), 50f, true);
                    if (enemy == null) continue;
                    raiders.Add(enemy);
                    enemy.Pursue(player);
                }
                float chestFull = chest.health.Value;
                float benchFull = bench.health.Value;
                float body = 0f;
                float things = 0f;
                float last = player.vitals.health.Value;
                float broke = -1f;
                float wallHurt = 0f;
                for (float t = 0f; t < 45f && broke < 0f; t += Time.deltaTime)
                {
                    yield return null;
                    if (Time.frameCount % 20 == 0) foreach (Enemy enemy in raiders) if (enemy != null && enemy.isAlive) enemy.Pursue(player);
                    if (shell.Concat(roof).Any(piece => piece == null || !piece.isAlive))
                    {
                        broke = t;
                        break;
                    }
                    wallHurt = shell.Concat(roof).Sum(piece => piece.maxHealth - piece.health.Value);
                    things = chestFull - (chest != null ? chest.health.Value : 0f) + benchFull - (bench != null ? bench.health.Value : 0f);
                    float now = player.vitals.health.Value;
                    body += Mathf.Max(0f, last - now);
                    last = now;
                }
                pilot.Note("   alvos " + string.Join(" ", raiders.Where(enemy => enemy != null).Select(Aim)));
                Check(things <= 0f, $"{tier}: baú e bancada com a parede de pé perderam {things:0.0}");
                Check(body <= 0f, $"{tier}: jogador encostado na parede perdeu {body:0.0}");
                Check(tier == "metal" ? wallHurt <= 0f && broke < 0f : wallHurt > 0f, $"{tier}: paredes perderam {wallHurt:0}, primeira caiu em {broke:0.0} s, {raiders.Count(enemy => enemy != null && enemy.isAlive)} inimigos vivos");
                player.vitals.godMode = true;
                foreach (Enemy enemy in raiders) if (enemy != null && enemy.IsSpawned) enemy.NetworkObject.Despawn(true);
                yield return Wait(0.5f);
            }
            pilot.Leave();
        }

        static IEnumerator Together()
        {
            player.vitals.godMode = true;
            House("metal", string.Empty);
            string[] ids = { "caixa_madeira", "tocha_chao", "cama", "gerador", "bancada" };
            player.ServerTeleport(At(-1.5f, 0.1f, -1.5f), 0f);
            PlayerAgent guest = null;
            for (float t = 0f; t < 80f && guest == null; t += 0.5f)
            {
                yield return Wait(0.5f);
                guest = Game.players.FirstOrDefault(other => other != player && other.isIdentified);
            }
            Check(guest != null, "convidado conectado");
            if (guest == null) yield break;
            guest.vitals.godMode = true;
            yield return Wait(4f);
            foreach (string id in ids)
            {
                StructurePiece made = Furnish(Game.data.buildCatalog.Find(id), string.Empty);
                if (made.TryGetComponent(out Generator engine)) engine.ServerSet(20f, false);
                if (made.TryGetComponent(out Bed bed)) bed.ServerSetAssigned(string.Empty);
                string idle = State(made.gameObject);
                guest.ServerTeleport(At(1.5f, 0.05f, 3.7f), 180f);
                bool leaked = false;
                for (float t = 0f; t < 3.5f; t += Time.unscaledDeltaTime)
                {
                    leaked |= State(made.gameObject) != idle;
                    yield return null;
                }
                guest.ServerTeleport(At(1.5f, 0.05f, inner - made.boundsSize.z - 0.8f), 0f);
                bool used = false;
                for (float t = 0f; t < 3.5f; t += Time.unscaledDeltaTime)
                {
                    used |= State(made.gameObject) != idle;
                    yield return null;
                }
                Check(!leaked && (used || idle.Length == 0), $"{id}: convidado por fora mudou={leaked}, por dentro mudou={used} ({idle})");
                made.NetworkObject.Despawn(true);
                yield return Wait(0.5f);
            }
            yield return GuestExtras(guest);
            pilot.Leave();
        }

        static IEnumerator Guest()
        {
            var seen = new HashSet<string>();
            yield return Perspective(false);
            while (true)
            {
                StructurePiece near = Game.building.structures.FirstOrDefault(piece => piece != null && piece.isAlive && piece.kind == PieceKind.Placeable && Vector3.Distance(piece.transform.position, player.transform.position) < 5f);
                if (near != null)
                {
                    if (Game.ui != null) Game.ui.CloseAll();
                    for (float t = 0f; t < 0.3f && near != null; t += Time.unscaledDeltaTime)
                    {
                        AutoPilot5ST.Aim(player, near.center);
                        yield return null;
                    }
                    if (near == null) continue;
                    bool inside = player.transform.position.z < near.center.z;
                    string line = $"{near.pieceId} {(inside ? "por dentro" : "por fora")} mira={Current(near.gameObject)}";
                    if (seen.Add(line)) pilot.Note(line);
                    near.GetComponent<IInteractable>().Interact(player);
                }
                else yield return GuestOthers(seen);
                yield return Wait(0.3f);
            }
        }
    }
}
