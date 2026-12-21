using System.Collections.Generic;
using System.IO;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot4L
    {
        struct LootStop
        {
            public string name;
            public Vector3 stand;
            public Vector3 eye;
            public Vector3 target;
        }

        const int solidMask = Layers.worldMask | Layers.defaultMask;
        const float stopSeconds = 2.4f;

        static readonly List<LootStop> stops = new List<LootStop>();
        static readonly List<ItemStack> rolls = new List<ItemStack>();
        static int pickedIndex = -1;
        static ushort pickedItem;
        static int pickedBefore;
        static float fpsTime;
        static int fpsFrames;
        static float worstFrame;
        static float pickClock;
        static float visitStart;
        static float compareClock;
        static float dropClock;
        static readonly int[] compareFrames = new int[2];
        static readonly float[] compareTime = new float[2];
        static GameObject lootRoot;
        static int lostSpot = -1;
        static string lostReason;
        static float glassClock;
        static BoxCollider glassPane;
        static LootCrate glassCrate;
        static WorldDoor glassDoor;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            stops.Clear();
            rolls.Clear();
            pickedIndex = -1;
            pickedItem = 0;
            pickedBefore = 0;
            fpsTime = 0f;
            fpsFrames = 0;
            worstFrame = 0f;
            pickClock = 0f;
            visitStart = 0f;
            compareClock = 0f;
            dropClock = 0f;
            System.Array.Clear(compareFrames, 0, 2);
            System.Array.Clear(compareTime, 0, 2);
            lootRoot = null;
            lostSpot = -1;
            lostReason = null;
            glassClock = 0f;
            glassPane = null;
            glassCrate = null;
            glassDoor = null;
        }

        sealed class Guest : MonoBehaviour
        {
            AutoPilot pilot;
            float clock;

            void Update()
            {
                PlayerAgent player = Game.localPlayer;
                GroundLoot loot = GroundLoot.instance;
                if (player == null || !Game.worldReady || loot == null || loot.entries.Count == 0) return;
                if (pilot == null) pilot = FindAnyObjectByType<AutoPilot>();
                if (pilot == null) return;
                clock += Time.unscaledDeltaTime;
                RunGuest(pilot, player, loot, clock);
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void BootGuest()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int role = System.Array.IndexOf(args, "-autopilot");
            if (role < 0 || role + 1 >= args.Length || args[role + 1] != "client" || System.Array.IndexOf(args, "-groundLootMp") < 0) return;
            var holder = new GameObject("[LootGuest]");
            Object.DontDestroyOnLoad(holder);
            holder.AddComponent<Guest>();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("groundLoot", Run);
            AutoPilot.RegisterMode("groundLootSaved", RunSaved);
            AutoPilot.RegisterMode("groundLootMp", RunMultiplayer);
        }

        static void Run(AutoPilot pilot, PlayerAgent player, float t)
        {
            GroundLoot loot = GroundLoot.instance;
            if (loot == null || !loot.isPopulated) return;
            if (t > 0.5f && pilot.Once("lootGod") && player.vitals != null) player.vitals.godMode = true;
            if (t > 0.6f && pilot.Once("lootUncapped"))
            {
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = -1;
            }
            if (t > 1f && pilot.Once("lootStats")) Stats(pilot, loot);
            if (t > 1.2f && pilot.Once("lootGunPiles")) GunPiles(pilot, loot);
            if (t > 1.5f && pilot.Once("lootValidate")) Validate(pilot, loot);
            if (t > 2f && pilot.Once("lootTables")) Tables(pilot, loot);
            if (t > 2.2f && pilot.Once("lootCrateThemes")) CrateThemes(pilot);
            if (t > 2.5f && pilot.Once("lootTown")) TownWalk(pilot, loot);
            if (t > 3f && pilot.Once("lootBase")) BaseVisit(pilot, loot);
            if (t > 3.5f && pilot.Once("lootFirstPerson") && player.cameraRig != null && player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            if (t > 4f && pilot.Once("lootPickGo"))
            {
                StartPick(pilot, player, loot);
                pickClock = 0f;
                return;
            }
            if (t > 4f) pickClock += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (pickClock > 0.6f && pilot.Once("lootPickAim") && pickedIndex >= 0) Aim(player, loot.entries[pickedIndex].position);
            if ((pickClock > 1f && player.interactor.canInteract || pickClock > 2f) && pilot.Once("lootPickPrompt"))
            {
                NotePrompt(pilot, player, loot);
                GameInput.SimulatePress(GameButton.Interact);
            }
            if (pickClock > 2.6f && pilot.Once("lootPickCheck")) CheckPick(pilot, player, loot);
            if (pickClock > 2.7f && pilot.Once("lootAway")) player.ServerTeleport(Game.pois.RandomSpawnPoint(), 0f);
            if (pickClock > 3f && pilot.Once("lootExpire")) loot.ServerExpire(pickedIndex);
            if (pickClock > 4.2f && pilot.Once("lootRefill")) CheckRefill(pilot, loot);
            if (pickClock < 4.4f || !Glass(pilot, player)) return;
            if (pilot.Once("lootPlan"))
            {
                PlanStops(loot);
                visitStart = t;
            }
            int index = Mathf.FloorToInt((t - visitStart) / stopSeconds);
            float local = t - visitStart - index * stopSeconds;
            if (index < stops.Count && !Headless())
            {
                LootStop stop = stops[index];
                if (pilot.Once("lootGo" + index)) player.ServerTeleport(stop.stand + Vector3.up * 0.05f, Yaw(stop.target - stop.stand));
                if (local > 0.7f && pilot.Once("lootAim" + index)) Aim(player, stop.target);
                if (local > 1.1f && local < 1.5f) Sample();
                if (local > 1.6f && pilot.Once("lootDrone" + index) && stop.eye != Vector3.zero) pilot.DroneShot($"l{index:00}_{stop.name}_sala", stop.eye, stop.target, 72f, 300f);
                if (local > 2f && pilot.Once("lootShot" + index)) pilot.Shot($"l{index:00}_{stop.name}_olho");
                return;
            }
            if (!Headless() && stops.Count > 0 && !Compare(pilot, player, loot)) return;
            if (!Headless() && stops.Count > 0 && !Drops(pilot, player)) return;
            if (pilot.Once("lootFps")) pilot.Note($"fps durante as visitas: medio={(fpsTime > 0f ? fpsFrames / fpsTime : 0f):0} pior quadro={worstFrame * 1000f:0.0} ms, itens visiveis agora={loot.viewCount}, varredura dos itens={loot.scanMilliseconds:0.000} ms (pior {loot.worstScanMilliseconds:0.00} ms)");
            if (pilot.Once("lootSave") && Game.save != null)
            {
                string crates = LootCrates(pilot, player);
                Game.save.SaveWorld();
                File.WriteAllText(CrateFile(), crates);
                pilot.Note("SALVO " + StateText(loot) + " caixas: " + crates);
            }
            pilot.Leave();
        }

        static bool Compare(AutoPilot pilot, PlayerAgent player, GroundLoot loot)
        {
            compareClock += Time.unscaledDeltaTime;
            if (pilot.Once("lootCompareGo")) player.ServerTeleport(stops[0].stand + Vector3.up * 0.05f, 0f);
            if (compareClock < 2f) return false;
            int phase = Mathf.FloorToInt((compareClock - 2f) / 1.5f);
            if (phase < 6)
            {
                if (pilot.Once("lootCompare" + phase))
                {
                    GroundLootView[] views = Object.FindObjectsByType<GroundLootView>();
                    if (lootRoot == null && views.Length > 0) lootRoot = views[0].transform.parent.gameObject;
                    if (lootRoot != null) lootRoot.SetActive(phase % 2 == 0);
                    return false;
                }
                compareFrames[phase % 2]++;
                compareTime[phase % 2] += Time.unscaledDeltaTime;
                return false;
            }
            if (pilot.Once("lootCompareEnd")) pilot.Note($"custo dos itens na tela: com {loot.viewCount} itens {compareTime[0] * 1000f / compareFrames[0]:0.00} ms por quadro, sem itens {compareTime[1] * 1000f / compareFrames[1]:0.00} ms");
            if (lootRoot != null) lootRoot.SetActive(true);
            return true;
        }

        static bool Drops(AutoPilot pilot, PlayerAgent player)
        {
            dropClock += Time.unscaledDeltaTime;
            LootStop stop = stops[stops.Count - 1];
            if (pilot.Once("lootDropGo")) player.ServerTeleport(stop.stand + Vector3.up * 0.05f, Yaw(stop.target - stop.stand));
            if (dropClock > 0.8f && pilot.Once("lootDropSpawn"))
            {
                string[] ids = { "fuzil_ak", "municao_762", "faca", "machado", "carne_crua" };
                Vector3 side = Quaternion.Euler(0f, 90f, 0f) * (stop.target - stop.stand).normalized;
                for (int i = 0; i < ids.Length; i++) WorldItem.ServerSpawn(Game.items.Create(ids[i], 1), stop.target + side * (i - 2) * 0.8f + Vector3.up * 0.4f);
            }
            if (dropClock > 1.6f && pilot.Once("lootDropAim")) Aim(player, stop.target);
            if (dropClock > 2.2f && pilot.Once("lootDropShot")) pilot.Shot("m_largados");
            return dropClock > 2.8f;
        }

        static bool Headless() => SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null;

        static void RunSaved(AutoPilot pilot, PlayerAgent player, float t)
        {
            GroundLoot loot = GroundLoot.instance;
            if (loot == null || !loot.isPopulated || t < 1f) return;
            if (pilot.Once("lootLoaded")) pilot.Note("CARREGADO " + StateText(loot));
            if (pilot.Once("lootCratesLoaded")) CheckCrates(pilot, player);
            if (t > 3f) pilot.Leave();
        }

        static string CrateFile() => Path.Combine(Game.save.savesFolder, SaveSystem.FileStem(Game.save.currentWorldName) + "-caixas.txt");

        static List<LootCrate> SortedCrates()
        {
            var crates = new List<LootCrate>(Object.FindObjectsByType<LootCrate>());
            crates.RemoveAll(crate => !crate.IsSpawned);
            crates.Sort((a, b) => a.transform.position.x != b.transform.position.x ? a.transform.position.x.CompareTo(b.transform.position.x) : a.transform.position.z.CompareTo(b.transform.position.z));
            return crates;
        }

        static string LootCrates(AutoPilot pilot, PlayerAgent player)
        {
            List<LootCrate> crates = SortedCrates();
            bool emptied = false;
            bool partial = false;
            for (int i = 0; i < crates.Count && !(emptied && partial); i++)
            {
                LootCrate crate = crates[i];
                crate.ServerOpen(player);
                List<GridItem> items = crate.EnsureGrid().items;
                if (items.Count == 0) continue;
                if (!emptied)
                {
                    crate.ServerTakeAll();
                    emptied = true;
                }
                else if (items.Count > 1) partial = crate.ServerTake(items[0].x, items[0].y, 0, out _);
            }
            pilot.Note($"CAIXAS saqueadas antes de salvar: esvaziada={(emptied ? "OK" : "FALHOU")} pela metade={(partial ? "OK" : "FALHOU")}");
            return CrateText();
        }

        static string CrateText()
        {
            var text = new StringBuilder();
            List<LootCrate> crates = SortedCrates();
            for (int i = 0; i < crates.Count; i++)
            {
                if (!crates[i].isLooted) continue;
                Vector3 position = crates[i].transform.position;
                text.Append(Mathf.RoundToInt(position.x)).Append(',').Append(Mathf.RoundToInt(position.z)).Append('[');
                List<GridItem> items = crates[i].EnsureGrid().items;
                for (int k = 0; k < items.Count; k++) text.Append(k > 0 ? " " : string.Empty).Append(items[k].stack.definition.id).Append('x').Append(items[k].stack.amount).Append('/').Append(items[k].stack.data).Append('@').Append(items[k].x).Append(',').Append(items[k].y);
                text.Append("] ");
            }
            return text.ToString();
        }

        static void CheckCrates(AutoPilot pilot, PlayerAgent player)
        {
            if (!File.Exists(CrateFile()))
            {
                pilot.Note("CAIXAS: rode -groundLoot antes para gravar o estado esperado");
                return;
            }
            string expected = File.ReadAllText(CrateFile());
            string loaded = CrateText();
            pilot.Note($"CAIXAS iguais ao recarregar={(loaded.Length > 0 && loaded == expected ? "OK" : "FALHOU")} {loaded}");
            List<LootCrate> crates = SortedCrates();
            int empty = 0;
            for (int i = 0; i < crates.Count; i++)
            {
                if (!crates[i].isLooted) continue;
                if (crates[i].EnsureGrid().isEmpty) empty++;
                crates[i].ServerOpen(player);
            }
            pilot.Note($"CAIXAS iguais depois de reabrir={(empty > 0 && CrateText() == expected ? "OK" : "FALHOU")} vazias={empty}");
        }

        static void CrateThemes(AutoPilot pilot)
        {
            string map = Game.world.map.id + "_";
            var themes = new[] { "crate_pharmacy", "crate_market", "crate_clothing", "crate_police", "crate_tools" };
            for (int i = 0; i < themes.Length; i++)
            {
                LootTable table = Game.data.FindLoot(map + themes[i]);
                string wrong = table == null ? " sem tabela" : string.Empty;
                for (int k = 0; table != null && k < table.entries.Length; k++)
                {
                    ItemDefinition item = table.entries[k].item;
                    if (item == null) continue;
                    bool odd = item.weapon != null && item.weapon.isGun && (themes[i] != "crate_police" || IsMilitary(Game.items.IndexOf(item.id)));
                    if (themes[i] == "crate_pharmacy") odd = item.id != "bandagem" && item.id != "analgesico" && item.id != "kit_medico" && item.id != "pano" && item.id != "molotov";
                    if (odd) wrong += " " + item.id;
                }
                pilot.Note($"TEMA {themes[i]}: {(wrong.Length == 0 ? "OK" : "FALHOU" + wrong)}");
            }
            int themed = 0;
            int mismatched = 0;
            for (int i = 0; i < Game.pois.crateSpots.Count; i++)
            {
                PoiCrateSpot crate = Game.pois.crateSpots[i];
                PoiKind kind = Game.pois.pois[crate.poiIndex].kind;
                if (crate.table != null || crate.military || kind == PoiKind.Military || kind == PoiKind.BossArena || PoiLoot.IsCave(crate, Game.pois.siteList)) continue;
                string theme = PoiGenerator.CrateTheme(PoiLootSpots.CrateTag(Game.pois, crate, out _), kind);
                if (theme == null) continue;
                themed++;
                if (Game.pois.CrateTableId(crate) != map + theme) mismatched++;
            }
            pilot.Note($"CAIXAS em lugar com tema={themed} com a tabela errada={mismatched} {(mismatched == 0 ? "OK" : "FALHOU")}");
        }

        static bool Glass(AutoPilot pilot, PlayerAgent player)
        {
            glassClock += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (pilot.Once("glassGo") && !PlanGlass(player)) pilot.Note("VIDRO: nenhuma janela adequada");
            if (glassCrate != null)
            {
                if (glassClock > 0.7f && pilot.Once("glassAim")) Aim(player, glassCrate.transform.position + Vector3.up * 0.2f);
                if (glassClock > 1.2f && pilot.Once("glassClosed"))
                {
                    bool blocked = !(player.interactor.current is LootCrate) && !glassCrate.CanAccess(player) && GroundLoot.Blocked(player, glassCrate.transform.position);
                    pilot.Note("VIDRO fechado bloqueia caixa e item: " + (blocked ? "OK" : "FALHOU"));
                    glassPane.enabled = false;
                }
                if (glassClock > 1.7f)
                {
                    bool seen = ReferenceEquals(player.interactor.current, glassCrate) && glassCrate.CanAccess(player);
                    pilot.Note("VIDRO retirado libera a mesma caixa: " + (seen ? "OK" : "FALHOU"));
                    glassPane.enabled = true;
                    Object.Destroy(glassCrate.gameObject);
                    glassCrate = null;
                }
                return false;
            }
            if (pilot.Once("glassDoorGo"))
            {
                glassClock = 0f;
                if (!PlanGlassDoor(player)) pilot.Note("VIDRO: nenhuma porta ao lado de janela");
            }
            if (glassDoor == null) return true;
            if (glassClock > 0.7f && pilot.Once("glassDoorAim")) Aim(player, glassDoor.center);
            if (glassClock > 1.2f && pilot.Once("glassDoorPress"))
            {
                pilot.Note("PORTA ao lado da janela com aviso: " + (ReferenceEquals(player.interactor.current, glassDoor) && player.interactor.canInteract ? "OK" : "FALHOU"));
                GameInput.SimulatePress(GameButton.Interact);
            }
            if (glassClock < 2f) return false;
            pilot.Note("PORTA ao lado da janela abriu: " + (glassDoor.isOpen ? "OK" : "FALHOU"));
            glassDoor = null;
            return true;
        }

        static List<BoxCollider> Panes()
        {
            var panes = new List<BoxCollider>(Game.pois.GetComponentsInChildren<BoxCollider>());
            panes.RemoveAll(box => box.gameObject.layer != Layers.pane);
            return panes;
        }

        static bool PlanGlass(PlayerAgent player)
        {
            List<BoxCollider> panes = Panes();
            for (int i = 0; i < panes.Count * 2; i++)
            {
                BoxCollider pane = panes[i / 2];
                if (pane.size.x < 0.7f || pane.size.y < 0.7f) continue;
                Vector3 center = pane.transform.TransformPoint(pane.center);
                Vector3 side = pane.transform.forward * (i % 2 == 0 ? 1f : -1f);
                Vector3 place = center - side * 0.75f + Vector3.down * 0.3f;
                if (!GroundBelow(center + side * 0.9f, out Vector3 stand) || Mathf.Abs(stand.y + 1.6f - center.y) > 0.5f) continue;
                if (Physics.CheckBox(place + Vector3.up * 0.3f, new Vector3(0.55f, 0.35f, 0.4f), pane.transform.rotation, solidMask, QueryTriggerInteraction.Ignore)) continue;
                if (Physics.Linecast(stand + Vector3.up * 1.6f, place + Vector3.up * 0.2f, solidMask, QueryTriggerInteraction.Ignore)) continue;
                glassPane = pane;
                glassCrate = Object.Instantiate(Game.pois.lootCratePrefab, place, pane.transform.rotation).GetComponent<LootCrate>();
                player.ServerTeleport(stand + Vector3.up * 0.05f, Yaw(-side));
                return true;
            }
            return false;
        }

        static bool PlanGlassDoor(PlayerAgent player)
        {
            List<BoxCollider> panes = Panes();
            for (int i = 0; i < Game.pois.doorways.Count; i++)
            {
                WorldDoor door = Game.pois.DoorAt(i);
                if (door == null || door.isOpen || door.isBroken || !panes.Exists(pane => Vector3.Distance(pane.transform.TransformPoint(pane.center), door.center) < 2.2f)) continue;
                Vector3 outward = door.doorway.rotation * Vector3.forward;
                if (!GroundBelow(door.center + outward * 1.3f, out Vector3 stand)) continue;
                if (Physics.Linecast(stand + Vector3.up * 1.6f, door.center, out RaycastHit hit, solidMask, QueryTriggerInteraction.Ignore) && hit.collider.GetComponentInParent<WorldDoor>() != door) continue;
                glassDoor = door;
                player.ServerTeleport(stand + Vector3.up * 0.05f, Yaw(-outward));
                return true;
            }
            return false;
        }

        static bool GroundBelow(Vector3 from, out Vector3 ground)
        {
            bool found = Physics.Raycast(from, Vector3.down, out RaycastHit hit, 2.4f, solidMask, QueryTriggerInteraction.Ignore);
            ground = hit.point;
            return found && hit.normal.y > 0.9f && Free(hit.point);
        }

        static void RunMultiplayer(AutoPilot pilot, PlayerAgent player, float t)
        {
            GroundLoot loot = GroundLoot.instance;
            if (loot == null || !loot.isPopulated) return;
            if (t > 1f && pilot.Once("lootMpHost")) pilot.Note("anfitriao " + StateText(loot));
            if (t > 90f && Game.players.Count < 2) pilot.Leave();
            PlayerAgent guest = null;
            for (int i = 0; i < Game.players.Count; i++)
            {
                if (Game.players[i] != player) guest = Game.players[i];
            }
            if (guest != null && guest.vitals != null) guest.vitals.godMode = true;
            if (guest != null && pilot.Once("lootMpJoin")) pilot.Note("quando o visitante entrou, anfitriao " + StateText(loot));
            if (guest != null && pickedIndex < 0 && FindPick(loot, out int index, out _))
            {
                pickedIndex = index;
                pickedItem = loot.entries[index].item;
                pickedBefore = guest.inventory.ServerCount(pickedItem);
            }
            if (guest == null || pickedIndex < 0) return;
            if (loot.entries[pickedIndex].isEmpty)
            {
                if (pilot.Once("lootMpTaken")) pilot.Note($"PEGO pelo visitante no servidor: OK, inventario dele {pickedBefore} -> {guest.inventory.ServerCount(pickedItem)} {StateText(loot)}");
                return;
            }
            int turn = Mathf.FloorToInt(t / 3f);
            if (!pilot.Once("lootMpPlace" + turn) || !Stand(loot.entries[pickedIndex].position, out Vector3 stand)) return;
            guest.ServerTeleport(stand + Vector3.up * 0.05f, Yaw(loot.entries[pickedIndex].position - stand));
            if (pilot.Once("lootMpPlaced")) pilot.Note($"visitante levado ao ponto {pickedIndex} ({ItemText.NameOf(pickedItem)})");
        }

        static void RunGuest(AutoPilot pilot, PlayerAgent player, GroundLoot loot, float t)
        {
            if (t > 0.5f && pilot.Once("lootMpFirst")) pilot.Note("visitante ao entrar " + StateText(loot));
            if (t > 4f && pickedIndex < 0)
            {
                GroundLootView far = FindView(player, false);
                if (far != null)
                {
                    pickedIndex = far.index;
                    far.Interact(player);
                    fpsTime = t;
                    pilot.Note($"tentou pegar de longe o ponto {far.index} a {Vector3.Distance(far.transform.position, player.transform.position):0} m");
                }
            }
            if (pickedIndex < 0 || t < fpsTime + 2f) return;
            if (pilot.Once("lootMpFarCheck")) pilot.Note("pegar de longe recusado pelo servidor: " + (loot.entries[pickedIndex].isEmpty ? "FALHOU" : "OK"));
            if (fpsFrames == 0)
            {
                GroundLootView near = FindView(player, true);
                if (near == null || !near.CanInteract(player) || Vector3.Distance(near.transform.position, player.transform.position) > 2.5f) return;
                pilot.Note($"visitante ve {loot.viewCount} itens; aviso: {near.GetPrompt(player)}");
                pickedBefore = near.index;
                near.Interact(player);
                fpsFrames = 1;
                worstFrame = t;
            }
            if (t > worstFrame + 2f && pilot.Once("lootMpDone")) pilot.Note("ponto vazio no visitante: " + (loot.entries[pickedBefore].isEmpty ? "OK " : "FALHOU ") + StateText(loot));
        }

        static GroundLootView FindView(PlayerAgent player, bool nearest)
        {
            GroundLootView[] views = Object.FindObjectsByType<GroundLootView>();
            GroundLootView best = null;
            float bestDistance = 0f;
            for (int i = 0; i < views.Length; i++)
            {
                float distance = (views[i].transform.position - player.transform.position).sqrMagnitude;
                if (!nearest && distance < 100f) continue;
                if (best != null && distance >= bestDistance) continue;
                best = views[i];
                bestDistance = distance;
            }
            return best;
        }

        static string StateText(GroundLoot loot)
        {
            int hash = 17;
            int filled = 0;
            for (int i = 0; i < loot.entries.Count; i++)
            {
                GroundLootEntry entry = loot.entries[i];
                if (entry.isEmpty) continue;
                filled++;
                hash = WorldNoise.Combine(hash, WorldNoise.Combine(entry.x * 31 + entry.z, entry.item * 100003 + entry.amount * 101 + entry.data));
            }
            return $"itens={filled} de {loot.entries.Count} hash={hash:X8}";
        }

        static void Stats(AutoPilot pilot, GroundLoot loot)
        {
            int raised = 0;
            int outdoor = 0;
            int floor = 0;
            int filled = 0;
            int guns = 0;
            int extras = 0;
            var tags = new int[System.Enum.GetValues(typeof(LootTag)).Length];
            IReadOnlyList<LootSpot> spots = loot.serverSpots;
            for (int i = 0; i < loot.entries.Count; i++)
            {
                GroundLootEntry entry = loot.entries[i];
                if (i >= spots.Count)
                {
                    if (!entry.isEmpty) extras++;
                    continue;
                }
                if (spots[i].raised) raised++;
                else if (spots[i].outdoor) outdoor++;
                else floor++;
                tags[(int)spots[i].tag]++;
                if (entry.isEmpty) continue;
                filled++;
                if (IsGun(entry.item)) guns++;
            }
            pilot.Note($"pontos={spots.Count} (sobre moveis={raised}, piso interno={floor}, ao ar livre={outdoor}) coleta={loot.lastCollectMilliseconds:0} ms");
            pilot.Note($"com item agora={filled} armas de fogo={guns} pilhas de municao junto={extras}");
            var text = new StringBuilder("por ambiente:");
            for (int i = 0; i < tags.Length; i++) text.Append(' ').Append((LootTag)i).Append('=').Append(tags[i]);
            pilot.Note(text.ToString());
            pilot.Note($"caixas agora={Game.pois.crateSpots.Count} antes={Game.pois.crateSpots.Count + Game.pois.removedCrates.Count}");
            var kinds = new Dictionary<PoiKind, int>();
            for (int i = 0; i < Game.pois.crateSpots.Count; i++)
            {
                PoiKind kind = Game.pois.pois[Game.pois.crateSpots[i].poiIndex].kind;
                kinds.TryGetValue(kind, out int count);
                kinds[kind] = count + 1;
            }
            text = new StringBuilder("caixas por local (com cavernas):");
            foreach (KeyValuePair<PoiKind, int> pair in kinds) text.Append(' ').Append(pair.Key).Append('=').Append(pair.Value);
            pilot.Note(text.ToString());
        }

        static void GunPiles(AutoPilot pilot, GroundLoot loot)
        {
            IReadOnlyList<LootSpot> spots = loot.serverSpots;
            int guns = 0;
            int bare = 0;
            int piles = 0;
            int stacked = 0;
            for (int i = 0; i < spots.Count && guns < 60; i++)
            {
                if (spots[i].tag != LootTag.Police && spots[i].tag != LootTag.Hunting) continue;
                for (int attempt = 0; attempt < 200 && !IsGun(loot.entries[i].item); attempt++) loot.ServerRoll(i, 1f);
                if (IsGun(loot.entries[i].item))
                {
                    guns++;
                    int beside = 0;
                    ItemDefinition ammo = Game.items.Get(loot.entries[i].item).weapon.ammoItem;
                    for (int k = spots.Count; k < loot.entries.Count; k++)
                    {
                        GroundLootEntry entry = loot.entries[k];
                        if (entry.isEmpty || Game.items.Get(entry.item) != ammo || Vector3.Distance(entry.position, spots[i].position) > 1.8f) continue;
                        beside++;
                        if (Vector3.Distance(entry.position, spots[i].position) < 0.2f) stacked++;
                    }
                    piles += beside;
                    if (beside == 0) bare++;
                }
                loot.ServerRoll(i, loot.fillChance);
            }
            pilot.Note($"MUNICAO AO LADO: armas forcadas={guns} sem a municao certa perto={bare} pilhas={piles} em cima da arma={stacked}");
        }

        static bool IsGun(ushort item)
        {
            ItemDefinition definition = Game.items.Get(item);
            return definition != null && definition.weapon != null && definition.weapon.isGun;
        }

        static bool IsMilitary(ushort item)
        {
            ItemDefinition definition = Game.items.Get(item);
            if (definition == null) return false;
            return definition.id == "fuzil_ak" || definition.id == "fuzil_m4" || definition.id == "fuzil_dmr" || definition.id == "metralhadora" || definition.id == "sniper_50" || definition.id == "smg_militar";
        }

        static bool Free(Vector3 point, float radius = 0.3f) => !Physics.CheckCapsule(point + Vector3.up * (radius + 0.08f), point + Vector3.up * 1.5f, radius, solidMask, QueryTriggerInteraction.Ignore);

        static float Flat(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

        static float Yaw(Vector3 direction) => Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;

        static void Validate(AutoPilot pilot, GroundLoot loot)
        {
            IReadOnlyList<LootSpot> spots = loot.serverSpots;
            int floating = 0;
            int stuck = 0;
            int unreachable = 0;
            int indoor = 0;
            int nearDoor = 0;
            int submerged = 0;
            string first = string.Empty;
            for (int i = 0; i < spots.Count; i++)
            {
                LootSpot spot = spots[i];
                if (spot.position.y < Game.terrain.seaLevel + 0.05f) submerged++;
                if (!spot.raised)
                {
                    if (!Physics.Raycast(spot.position + Vector3.up * 0.2f, Vector3.down, out RaycastHit hit, 0.3f, solidMask, QueryTriggerInteraction.Ignore) || Mathf.Abs(hit.point.y - spot.position.y) > 0.06f) floating++;
                    if (!Free(spot.position)) stuck++;
                    if (!spot.outdoor && DoorDistance(spot.position) < 0.9f) nearDoor++;
                }
                if (spot.outdoor) continue;
                indoor++;
                if (ReachesDoor(spot)) continue;
                unreachable++;
                if (lostSpot < 0) lostSpot = i;
                if (first.Length < 360) first += $" #{i}:{spot.tag}({spot.position.x:0.0},{spot.position.y:0.0},{spot.position.z:0.0}) movel={spot.raised} {lostReason}";
            }
            pilot.Note($"validacao: flutuando={floating} presos={stuck} na agua={submerged} na porta={nearDoor} internos={indoor} sem caminho ate a porta={unreachable}{first}");
        }

        static float DoorDistance(Vector3 point)
        {
            float best = float.MaxValue;
            for (int i = 0; i < Game.pois.lootDoors.Count; i++)
            {
                Vector3 door = Game.pois.lootDoors[i];
                if (Mathf.Abs(door.y - point.y) < 1.5f) best = Mathf.Min(best, Flat(door, point));
            }
            return best;
        }

        static bool ReachesDoor(LootSpot spot) => ReachesDoor(spot, 0.22f) || ReachesDoor(spot, 0.11f);

        static bool ReachesDoor(LootSpot spot, float step)
        {
            var seen = new HashSet<Vector2Int>();
            var open = new Queue<Vector2Int>();
            Vector3 floor = spot.position;
            for (int i = 0; i < Game.pois.lootRooms.Count; i++)
            {
                PoiLootRoom room = Game.pois.lootRooms[i];
                if (room.poiIndex == spot.poiIndex && !room.outdoor && InRoom(room, Vector3.MoveTowards(spot.position, room.center, 0.8f))) floor.y = room.center.y;
            }
            int span = Mathf.RoundToInt(2.64f / step);
            int limit = Mathf.RoundToInt(440f / (step * step));
            for (int x = -span; x <= span; x++)
            {
                for (int z = -span; z <= span; z++)
                {
                    Vector3 point = floor + new Vector3(x * step, 0f, z * step);
                    if (Vector3.Distance(point + Vector3.up * 1.6f, spot.position) > 2.7f || !Free(point, 0.34f) || GroundLoot.Blocked(point + Vector3.up * 1.6f, spot.position)) continue;
                    seen.Add(new Vector2Int(x, z));
                    open.Enqueue(new Vector2Int(x, z));
                }
            }
            int starts = open.Count;
            while (open.Count > 0 && seen.Count < limit)
            {
                Vector2Int cell = open.Dequeue();
                if (DoorDistance(floor + new Vector3(cell.x * step, 0f, cell.y * step)) < 0.6f) return true;
                for (int n = 0; n < 4; n++)
                {
                    var next = new Vector2Int(cell.x + (n == 0 ? 1 : n == 1 ? -1 : 0), cell.y + (n == 2 ? 1 : n == 3 ? -1 : 0));
                    if (seen.Add(next) && Free(floor + new Vector3(next.x * step, 0f, next.y * step), 0.34f)) open.Enqueue(next);
                }
            }
            Physics.Raycast(spot.position + new Vector3(1.6f, 0.3f, 0f), Vector3.down, out RaycastHit side, 2.5f, solidMask, QueryTriggerInteraction.Ignore);
            lostReason = $"partidas={starts} celulas={seen.Count} piso={floor.y:0.00} lado={side.point.y:0.00}";
            return false;
        }

        static void Tables(AutoPilot pilot, GroundLoot loot)
        {
            foreach (LootTag tag in System.Enum.GetValues(typeof(LootTag)))
            {
                LootTable table = loot.TableFor(tag);
                if (table == null)
                {
                    pilot.Note("SEM TABELA " + tag);
                    continue;
                }
                var counts = new Dictionary<string, int>();
                int guns = 0;
                int military = 0;
                for (int i = 0; i < 1000; i++)
                {
                    rolls.Clear();
                    table.Roll(rolls, 0f);
                    if (rolls.Count == 0) continue;
                    ItemDefinition item = rolls[0].definition;
                    counts.TryGetValue(item.id, out int count);
                    counts[item.id] = count + 1;
                    if (IsGun(rolls[0].item)) guns++;
                    if (IsMilitary(rolls[0].item)) military++;
                }
                var ordered = new List<KeyValuePair<string, int>>(counts);
                ordered.Sort((a, b) => b.Value.CompareTo(a.Value));
                var text = new StringBuilder($"{table.id}: armas={guns / 10f:0.0}% militares={military / 10f:0.0}% |");
                for (int i = 0; i < ordered.Count; i++) text.Append(' ').Append(ordered[i].Key).Append('=').Append((ordered[i].Value / 10f).ToString("0.0"));
                pilot.Note(text.ToString());
            }
        }

        static bool RollSpot(GroundLoot loot, LootSpot spot, ref bool gun, ref bool military, ref int items)
        {
            if (Random.value >= loot.fillChance) return false;
            rolls.Clear();
            loot.TableFor(spot.tag).Roll(rolls, 0f);
            if (rolls.Count == 0) return false;
            items++;
            gun |= IsGun(rolls[0].item);
            military |= IsMilitary(rolls[0].item);
            return true;
        }

        static void RollCrate(PoiCrateSpot crate, ref bool gun, ref bool military)
        {
            LootTable table = Game.data.FindLoot(Game.pois.CrateTableId(crate));
            if (table == null) return;
            rolls.Clear();
            table.Roll(rolls, 0f);
            for (int i = 0; i < rolls.Count; i++)
            {
                gun |= IsGun(rolls[i].item);
                military |= IsMilitary(rolls[i].item);
            }
        }

        static Dictionary<int, Dictionary<int, List<int>>> GroupRooms(GroundLoot loot)
        {
            var result = new Dictionary<int, Dictionary<int, List<int>>>();
            for (int i = 0; i < loot.serverSpots.Count; i++)
            {
                LootSpot spot = loot.serverSpots[i];
                PoiKind kind = Game.pois.pois[spot.poiIndex].kind;
                if (kind != PoiKind.Town && kind != PoiKind.Village) continue;
                int room = NearestRoom(spot);
                if (room < 0) continue;
                if (!result.TryGetValue(spot.poiIndex, out Dictionary<int, List<int>> poi)) result.Add(spot.poiIndex, poi = new Dictionary<int, List<int>>());
                if (!poi.TryGetValue(room, out List<int> list)) poi.Add(room, list = new List<int>());
                list.Add(i);
            }
            return result;
        }

        static int NearestRoom(LootSpot spot)
        {
            int best = -1;
            float bestDistance = 14f;
            for (int i = 0; i < Game.pois.lootRooms.Count; i++)
            {
                PoiLootRoom room = Game.pois.lootRooms[i];
                if (room.poiIndex != spot.poiIndex || room.outdoor) continue;
                float distance = Flat(room.center, spot.position) - (room.tag == spot.tag ? 1f : 0f);
                if (distance >= bestDistance) continue;
                bestDistance = distance;
                best = i;
            }
            return best;
        }

        static void TownWalk(AutoPilot pilot, GroundLoot loot)
        {
            const int runsEach = 1000;
            Dictionary<int, Dictionary<int, List<int>>> buckets = GroupRooms(loot);
            var totals = new Dictionary<PoiKind, Vector4>();
            foreach (KeyValuePair<int, Dictionary<int, List<int>>> pair in buckets)
            {
                PoiKind kind = Game.pois.pois[pair.Key].kind;
                totals.TryGetValue(kind, out Vector4 sum);
                for (int run = 0; run < runsEach; run++) sum += Walk(loot, pair.Key, pair.Value);
                totals[kind] = sum;
            }
            foreach (KeyValuePair<PoiKind, Vector4> pair in totals)
            {
                int places = 0;
                foreach (int poi in buckets.Keys)
                {
                    if (Game.pois.pois[poi].kind == pair.Key) places++;
                }
                float runs = places * runsEach;
                pilot.Note($"SIMULACAO 10 min saqueando {pair.Key} ({runs:0}x em {places} lugares): qualquer arma de fogo={pair.Value.x * 100f / runs:0.0}% militar={pair.Value.y * 100f / runs:0.0}% itens={pair.Value.z / runs:0} comodos={pair.Value.w / runs:0}");
            }
        }

        static Vector4 Walk(GroundLoot loot, int place, Dictionary<int, List<int>> poi)
        {
            var left = new List<int>(poi.Keys);
            Vector3 at = Game.pois.lootRooms[left[Random.Range(0, left.Count)]].center;
            float time = 0f;
            bool gun = false;
            bool heavy = false;
            int found = 0;
            int rooms = 0;
            while (left.Count > 0 && time < 600f)
            {
                int best = 0;
                for (int i = 1; i < left.Count; i++)
                {
                    if (Flat(Game.pois.lootRooms[left[i]].center, at) < Flat(Game.pois.lootRooms[left[best]].center, at)) best = i;
                }
                int room = left[best];
                left.RemoveAt(best);
                Vector3 center = Game.pois.lootRooms[room].center;
                time += Flat(center, at) * 1.4f / 5.8f + 5f;
                at = center;
                List<int> list = poi[room];
                for (int i = 0; i < list.Count; i++)
                {
                    if (RollSpot(loot, loot.serverSpots[list[i]], ref gun, ref heavy, ref found)) time += 2.5f;
                }
                for (int i = 0; i < Game.pois.crateSpots.Count; i++)
                {
                    PoiCrateSpot crate = Game.pois.crateSpots[i];
                    if (crate.poiIndex != place || crate.table != null || Flat(crate.position, center) > 5f) continue;
                    RollCrate(crate, ref gun, ref heavy);
                    time += 6f;
                }
                rooms++;
            }
            return new Vector4(gun ? 1f : 0f, heavy ? 1f : 0f, found, rooms);
        }

        static void BaseVisit(AutoPilot pilot, GroundLoot loot)
        {
            const int runs = 1000;
            for (int p = 0; p < Game.pois.pois.Count; p++)
            {
                PoiInfo poi = Game.pois.pois[p];
                if (poi.kind != PoiKind.Military && poi.kind != PoiKind.Cabin) continue;
                if (poi.kind == PoiKind.Cabin && !pilot.Once("lootCabinSample")) continue;
                int guns = 0;
                int military = 0;
                int ammo = 0;
                int items = 0;
                for (int run = 0; run < runs; run++)
                {
                    bool gun = false;
                    bool heavy = false;
                    for (int i = 0; i < loot.serverSpots.Count; i++)
                    {
                        if (loot.serverSpots[i].poiIndex != p) continue;
                        if (RollSpot(loot, loot.serverSpots[i], ref gun, ref heavy, ref items) && rolls[0].definition.category == ItemCategory.Ammo) ammo++;
                    }
                    for (int i = 0; i < Game.pois.crateSpots.Count; i++)
                    {
                        if (Game.pois.crateSpots[i].poiIndex == p) RollCrate(Game.pois.crateSpots[i], ref gun, ref heavy);
                    }
                    if (gun) guns++;
                    if (heavy) military++;
                }
                pilot.Note($"SIMULACAO visita completa a {poi.name} ({poi.kind}, {runs}x): qualquer arma={guns / 10f:0.0}% militar={military / 10f:0.0}% itens no chao={items / (float)runs:0} pilhas de municao={ammo / (float)runs:0.0}");
            }
        }

        static bool FindPick(GroundLoot loot, out int index, out Vector3 stand)
        {
            for (int i = 0; i < loot.serverSpots.Count; i++)
            {
                LootSpot spot = loot.serverSpots[i];
                if (!spot.raised || spot.outdoor || loot.entries[i].isEmpty || spot.tag == LootTag.Military || !Stand(spot.position, out stand)) continue;
                index = i;
                return true;
            }
            index = -1;
            stand = Vector3.zero;
            return false;
        }

        static bool Stand(Vector3 item, out Vector3 stand)
        {
            for (int ring = 0; ring < 3; ring++)
            {
                for (int k = 0; k < 16; k++)
                {
                    float angle = k * Mathf.PI / 8f;
                    Vector3 point = item + new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * (0.95f + ring * 0.2f);
                    if (!Physics.Raycast(point + Vector3.up * 0.3f, Vector3.down, out RaycastHit hit, 2f, solidMask, QueryTriggerInteraction.Ignore) || !Free(hit.point)) continue;
                    if (item.y - hit.point.y > 1.4f || hit.point.y > item.y + 0.1f) continue;
                    if (GroundLoot.Blocked(hit.point + Vector3.up * 1.6f, item)) continue;
                    stand = hit.point;
                    return true;
                }
            }
            stand = Vector3.zero;
            return false;
        }

        static void StartPick(AutoPilot pilot, PlayerAgent player, GroundLoot loot)
        {
            if (!FindPick(loot, out pickedIndex, out Vector3 stand))
            {
                pilot.Note("PEGAR: nenhum ponto adequado");
                return;
            }
            player.ServerTeleport(stand + Vector3.up * 0.02f, Yaw(loot.entries[pickedIndex].position - stand));
        }

        static void Aim(PlayerAgent player, Vector3 target)
        {
            if (player.motor == null || player.cameraRig == null) return;
            Ray ray = player.cameraRig.AimRay();
            Vector3 wanted = target + Vector3.up * 0.05f - player.cameraRig.eyePosition;
            float pitchNow = Mathf.Asin(Mathf.Clamp(ray.direction.y, -1f, 1f)) * Mathf.Rad2Deg;
            float pitch = Mathf.Asin(Mathf.Clamp(wanted.normalized.y, -1f, 1f)) * Mathf.Rad2Deg;
            player.motor.AddRecoil(pitch - pitchNow, Mathf.DeltaAngle(Yaw(ray.direction), Yaw(wanted)));
        }

        static void NotePrompt(AutoPilot pilot, PlayerAgent player, GroundLoot loot)
        {
            if (pickedIndex < 0) return;
            pickedItem = loot.entries[pickedIndex].item;
            pickedBefore = player.inventory.ServerCount(pickedItem);
            pilot.Note($"PEGAR ponto {pickedIndex}: item={ItemText.Describe(loot.entries[pickedIndex].stack)} aviso na tela='{player.interactor.currentPrompt}' pode={player.interactor.canInteract} itens visiveis={loot.viewCount}");
        }

        static void CheckPick(AutoPilot pilot, PlayerAgent player, GroundLoot loot)
        {
            if (pickedIndex < 0) return;
            pilot.Note($"PEGAR com a tecla: ponto vazio={(loot.entries[pickedIndex].isEmpty ? "OK" : "FALHOU")} inventario antes={pickedBefore} depois={player.inventory.ServerCount(pickedItem)}");
        }

        static void CheckRefill(AutoPilot pilot, GroundLoot loot)
        {
            if (pickedIndex < 0) return;
            string natural = loot.entries[pickedIndex].isEmpty ? "vazio (sorteio sem item)" : ItemText.Describe(loot.entries[pickedIndex].stack);
            int full = 0;
            for (int i = 0; i < 200; i++)
            {
                loot.ServerRoll(pickedIndex, loot.fillChance);
                if (!loot.entries[pickedIndex].isEmpty) full++;
            }
            loot.ServerRoll(pickedIndex, 1f);
            pilot.Note($"REABASTECE com o tempo vencido e ninguem perto: {natural}; em 200 sorteios {full} com item");
        }

        static void PlanStops(GroundLoot loot)
        {
            stops.Clear();
            var tags = new[] { LootTag.Kitchen, LootTag.Bedroom, LootTag.Living, LootTag.Pharmacy, LootTag.Police, LootTag.Military, LootTag.Hunting, LootTag.Market, LootTag.Fishing, LootTag.Garage, LootTag.Tools, LootTag.Bar, LootTag.Church };
            for (int k = 0; k < tags.Length; k++) PlanRoom(loot, tags[k]);
            for (int i = 0; i < loot.serverSpots.Count; i++)
            {
                if (!IsGun(loot.entries[i].item) || !Stand(loot.entries[i].position, out Vector3 stand)) continue;
                stops.Add(new LootStop { name = "arma", stand = stand, target = loot.entries[i].position });
                break;
            }
            if (lostSpot >= 0)
            {
                Vector3 lost = loot.serverSpots[lostSpot].position;
                stops.Add(new LootStop { name = "perdido", stand = lost + Vector3.up * 0.1f, eye = lost + new Vector3(0.6f, 2.2f, 0.6f), target = lost });
            }
            int outside = 0;
            for (int i = 0; i < loot.serverSpots.Count && outside < 4; i++)
            {
                if (!loot.serverSpots[i].outdoor || loot.entries[i].isEmpty || !Stand(loot.entries[i].position, out Vector3 stand)) continue;
                outside++;
                stops.Add(new LootStop { name = "fora", stand = stand, target = loot.entries[i].position });
                i += loot.serverSpots.Count / 5;
            }
        }

        static void PlanRoom(GroundLoot loot, LootTag tag)
        {
            int best = -1;
            int bestCount = 0;
            for (int r = 0; r < Game.pois.lootRooms.Count; r++)
            {
                PoiLootRoom room = Game.pois.lootRooms[r];
                if (room.outdoor || room.tag != tag) continue;
                int count = CountIn(loot, room);
                if (count <= bestCount) continue;
                bestCount = count;
                best = r;
            }
            if (best < 0) return;
            PoiLootRoom chosen = Game.pois.lootRooms[best];
            var fallback = new LootStop();
            for (int i = 0; i < loot.serverSpots.Count; i++)
            {
                if (loot.entries[i].isEmpty || !InRoom(chosen, loot.serverSpots[i].position) || !Stand(loot.entries[i].position, out Vector3 stand)) continue;
                Vector3 corner = chosen.center + Quaternion.Euler(0f, chosen.yaw, 0f) * new Vector3(chosen.half.x - 0.4f, 2.1f, chosen.half.y - 0.4f);
                fallback = new LootStop { name = tag.ToString().ToLowerInvariant(), stand = stand, eye = corner, target = loot.entries[i].position };
                if (loot.serverSpots[i].raised) break;
            }
            if (fallback.name != null) stops.Add(fallback);
        }

        static bool InRoom(PoiLootRoom room, Vector3 point)
        {
            Vector3 local = Quaternion.Euler(0f, -room.yaw, 0f) * (point - room.center);
            return Mathf.Abs(local.x) < room.half.x && Mathf.Abs(local.z) < room.half.y && local.y > -0.3f && local.y < 2.4f;
        }

        static int CountIn(GroundLoot loot, PoiLootRoom room)
        {
            int count = 0;
            for (int i = 0; i < loot.serverSpots.Count; i++)
            {
                if (loot.serverSpots[i].poiIndex == room.poiIndex && !loot.entries[i].isEmpty && InRoom(room, loot.serverSpots[i].position)) count++;
            }
            return count;
        }

        static void Sample()
        {
            fpsTime += Time.unscaledDeltaTime;
            fpsFrames++;
            worstFrame = Mathf.Max(worstFrame, Time.unscaledDeltaTime);
        }
    }
}
