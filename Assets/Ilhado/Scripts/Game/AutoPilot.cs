using System.Collections.Generic;
using System.IO;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class AutoPilot : MonoBehaviour
    {
        enum Role
        {
            Host,
            Client
        }

        static bool booted;

        public static bool finished { get; private set; }
        public static int errorTotal { get; private set; }
        public static string report { get; private set; }

        public float aimSpeed = 8f;
        public float fireCone = 5f;
        public float engageDistance = 70f;

        readonly List<string> errorOrder = new List<string>();
        readonly Dictionary<string, int> errorCounts = new Dictionary<string, int>();
        readonly Dictionary<string, string> errorTraces = new Dictionary<string, string>();
        readonly HashSet<string> done = new HashSet<string>();
        static readonly Dictionary<string, System.Action<AutoPilot, PlayerAgent, float>> modes = new Dictionary<string, System.Action<AutoPilot, PlayerAgent, float>>();
        static readonly HashSet<string> guestModes = new HashSet<string>();
        System.Action<AutoPilot, PlayerAgent, float> customMode;
        bool guestRuns;
        readonly List<string> notes = new List<string>();
        readonly List<ItemLocation> locations = new List<ItemLocation>();
        Role role;
        string folder;
        string address = "127.0.0.1";
        string originalAddress;
        float menuPace = 1f;
        ushort originalPort;
        bool originalThirdPerson;
        ushort port = GameSettings.defaultPort;
        int mapIndex;
        int seed = 42;
        float duration = 95f;
        float timeLimit = 300f;
        internal bool muted = true;
        bool noShots;
        bool gallery;
        bool tour;
        int tourIndex;
        float tourNext;
        bool meleeTest;
        Enemy meleeTarget;
        Enemy clientTarget;
        float clientStart = -1;
        float confirmedDamage;
        int bladeContacts;
        GameObject shield;
        float previousHealth;
        int galleryCount = 4;
        float clock;
        float stageClock = -1f;
        float joinRetryAt;
        int frames;
        float frameTime;
        int maxEnemies;
        int maxPlayers;
        int fireFrames;
        bool inventorySynced;
        bool wasInGame;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            booted = false;
            finished = false;
            errorTotal = 0;
            report = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (booted || System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-autopilot") < 0) return;
            booted = true;
            var go = new GameObject("[AutoPilot]");
            DontDestroyOnLoad(go);
            go.AddComponent<AutoPilot>();
        }

        void Awake()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            role = Arg(args, "-autopilot", "host") == "client" ? Role.Client : Role.Host;
            folder = Arg(args, "-shots", Path.Combine(Application.persistentDataPath, "AutoPilot"));
            address = Arg(args, "-address", "127.0.0.1");
            port = (ushort)Mathf.Clamp(Number(args, "-port", GameSettings.defaultPort), 1024, 65535);
            if (role == Role.Client) port = (ushort)Mathf.Clamp(Number(args, "-portaVisitante", port), 1024, 65535);
            mapIndex = Number(args, "-map", 0);
            seed = Number(args, "-seed", 42);
            worldGeneration = Number(args, "-generation", 0);
            duration = Number(args, "-duration", role == Role.Host ? 95 : 75);
            timeLimit = Number(args, "-limite", 300);
            muted = System.Array.IndexOf(args, "-sound") < 0;
            meleeTest = System.Array.IndexOf(args, "-meleeTest") >= 0;
            gallery = System.Array.IndexOf(args, "-gallery") >= 0;
            tour = System.Array.IndexOf(args, "-tour") >= 0;
            foreach (KeyValuePair<string, System.Action<AutoPilot, PlayerAgent, float>> pair in modes)
            {
                if (System.Array.IndexOf(args, "-" + pair.Key) < 0) continue;
                customMode = pair.Value;
                guestRuns = guestModes.Contains(pair.Key);
                Note("modo de teste: " + pair.Key);
                break;
            }
            galleryCount = Mathf.Clamp(Number(args, "-gallery", 4), 1, 10);
            menuPace = System.Array.IndexOf(args, "-menuLento") >= 0 ? 0.35f : System.Array.IndexOf(args, "-fotografo") >= 0 ? 4f : 1f;
            noShots = SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null;
            if (noShots) Application.targetFrameRate = 60;
            offscreen = !noShots && System.Array.IndexOf(args, "-offscreenShots") >= 0;
            Directory.CreateDirectory(folder);
            originalAddress = GameSettings.lastAddress;
            originalPort = GameSettings.lastPort;
            originalThirdPerson = GameSettings.thirdPerson;
            GameSettings.sessionPlayerName = Arg(args, "-name", role == Role.Host ? "Anfitriao" : "Visitante");
            finished = false;
            errorTotal = 0;
            report = null;
            Application.logMessageReceived += OnLog;
            Note($"papel={role} mapa={mapIndex} semente={seed} headless={noShots}");
            if (AutoPilot71MENU.Watch() || AutoPilot80CARGA.Watch(this)) menuPace = 0f;
        }

        void OnDestroy()
        {
            if (capture != null)
            {
                if (Game.pixels != null) Game.pixels.screenCamera.targetTexture = null;
                capture.Release();
                Destroy(capture);
            }
            GameEvents.hitConfirmed -= LogConfirmation;
            if (SfxPlayer.instance != null) SfxPlayer.instance.played -= LogSound;
            Application.logMessageReceived -= OnLog;
            GameInput.ClearSimulation();
            RestoreName();
        }

        void OnLog(string message, string stackTrace, LogType type)
        {
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
            errorTotal++;
            string key = $"[{type}] {message}";
            if (errorCounts.TryGetValue(key, out int count))
            {
                errorCounts[key] = count + 1;
                return;
            }
            if (errorOrder.Count >= 80) return;
            errorOrder.Add(key);
            errorCounts[key] = 1;
            errorTraces[key] = stackTrace;
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            clock += dt;
            frames++;
            frameTime += dt;
            if (offscreen && capture == null && clock > 1f && Game.pixels != null && Game.ui != null) ConfigureCapture();
            if (muted) AudioListener.volume = 0f;
            if (Game.enemies != null) maxEnemies = Mathf.Max(maxEnemies, Game.enemies.aliveCount);
            maxPlayers = Mathf.Max(maxPlayers, Game.players.Count);
            GameInput.simulatedFire = false;
            GameInput.simulatedMove = Vector2.zero;
            if (role == Role.Host) UpdateHost(dt);
            else UpdateClient(dt);
            if (clock > timeLimit && Once("timeout")) Finish("tempo limite global");
        }

        void LateUpdate()
        {
            if (Cursor.lockState == CursorLockMode.None) return;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        void UpdateHost(float dt)
        {
            SessionManager session = Game.session;
            if (session == null || Game.ui == null) return;
            if (session.state == SessionState.Menu)
            {
                float menuClock = clock * menuPace;
                if (menuClock > 3f && Once("menuShotEarly")) Shot("00_menu_inicio");
                if (menuClock > 4f && Once("creator") && Game.ui != null && !gallery) Game.ui.OpenCreator();
                if (menuClock > 5.5f && Once("creatorShot") && !gallery) Shot("00_personagem");
                if (menuClock > 6.5f && Once("creatorClose") && Game.ui != null && !gallery) Game.ui.ShowMainMenu();
                if (menuClock > 7f && Once("menuShot")) Shot("00_menu");
                if (menuClock > 7.5f && Once("bindings") && !gallery)
                {
                    Game.ui.OpenSettings();
                    Game.ui.settings.ShowBindings(true);
                }
                if (menuClock > 8.5f && Once("keysShot") && !gallery) Shot("00_controles");
                if (menuClock > 9f && Once("keysClose") && !gallery) Game.ui.ShowMainMenu();
                if (menuClock > 10f && Once("host"))
                {
                    WorldConfig config = WorldConfig.Default();
                    config.worldName = "autopilot-" + mapIndex + "-" + port;
                    config.mapIndex = mapIndex;
                    config.seed = seed;
                    config.worldGeneration = worldGeneration;
                    config.pvp = true;
                    session.port = port;
                    string savedWorld = Arg(System.Environment.GetCommandLineArgs(), "-loadWorld", null);
                    Note(savedWorld != null ? "HostLoad=" + session.HostLoad(savedWorld) : "HostNew=" + session.HostNew(config));
                }
                if (wasInGame && Once("backToMenu")) Note("voltou ao menu");
                if (wasInGame && stageClock > duration && Once("finishMenu")) Finish("ok");
                return;
            }
            PlayerAgent player = Game.localPlayer;
            if (player == null || !Game.worldReady || session.state != SessionState.InGame) return;
            wasInGame = true;
            if (stageClock < 0f)
            {
                stageClock = 0f;
                Note($"no jogo aos {clock:0.0}s");
                Note($"raio={Game.terrain.islandRadius} lagos={Game.terrain.shape.pondCount} POIs={Game.pois.pois.Count}");
            }
            stageClock += dt;
            float t = stageClock;
            AutoPilotFilme.Watch(this, t);
            if (meleeTest)
            {
                RunMeleeTest(player, t);
                if (t > duration && Once("leave")) session.Leave();
                return;
            }
            if (gallery)
            {
                RunGallery(player, t);
                return;
            }
            if (customMode != null)
            {
                customMode(this, player, t);
                return;
            }
            if (tour)
            {
                RunTour(player, t);
                return;
            }
            bool fighting = (t >= 15f && t < 28f) || (t >= 56f && t < 70f);
            if (fighting) DriveCombat(player, dt);
            if (t > 2f && Once("spawnShot")) Shot("01_spawn");
            if (t > 3f && Once("kit")) GiveKit(player);
            if (t > 5f && Once("equip")) EquipAll(player);
            if (t > 6.5f && Once("equipment")) NoteEquipment(player);
            if (t > 7f && Once("giveClients")) GiveClients(player);
            if (t > 8f && Once("inventory")) Game.ui.OpenInventory();
            if (t > 9.5f && Once("inventoryShot")) Shot("02_inventario");
            if (t > 10.5f && Once("closeInventory")) Game.ui.CloseAll();
            if (t > 11f && Once("selectGun")) GameInput.SimulatePress(GameButton.Hotbar1);
            GameInput.simulatedAim = t >= 11.4f && t < 13f || fighting;
            if (t > 12.5f && Once("firstPersonShot")) Shot("03_primeira_pessoa");
            if (t > 13f && Once("thirdPerson")) GameInput.SimulatePress(GameButton.Perspective);
            if (t > 14f && Once("goCamp")) TeleportNear(player, PoiKind.Camp, 20f);
            if (t > 22f && Once("combatShot")) Shot("04_combate");
            if (t > 28f && Once("goBuild")) TeleportToBuildSite(player);
            if (t > 29.5f && Once("build")) BuildBase(player);
            if (t > 31.5f && Once("buildShot")) Shot("05_base");
            if (t > 33f && Once("goTrader")) TeleportNear(player, PoiKind.Trader, 5f);
            if (t > 35f && Once("trader")) OpenTrader(player);
            if (t > 36.5f && Once("traderShot")) Shot("06_comerciante");
            if (t > 37.5f && Once("closeTrader")) Game.ui.CloseAll();
            if (t > 38f && Once("map")) Game.ui.OpenMap();
            if (t > 39.5f && Once("mapShot")) Shot("07_mapa");
            if (t > 40.5f && Once("closeMap")) Game.ui.CloseAll();
            if (t > 41f && Once("night") && Game.world != null) Game.world.SkipToNight();
            if (t > 52f && Once("nightShot")) Shot("08_noite");
            if (t > 52.5f && Once("goArena")) TeleportNear(player, PoiKind.BossArena, 45f);
            if (t > 53.5f && Once("boss")) SpawnBoss(player);
            if (t > 62f && Once("bossShot")) Shot("09_chefe");
            if (t > 64f && Once("killBoss")) KillBoss(player);
            if (t > 72f && Once("chestOpen")) LootChest(player, true);
            if (t > 73.5f && Once("chestShot")) Shot("09b_bau");
            if (t > 74.5f && Once("chestLoot")) LootChest(player, false);
            if (t > 75.5f && Once("relicNote")) NoteEquipment(player);
            if (t > 80f && Once("die")) KillLocal(player);
            if (t > 83f && Once("deathShot")) Shot("10_morte");
            if (t > 85f && Once("respawn")) player.RequestRespawnRpc(false);
            if (t > 88f && Once("save") && Game.save != null) Game.save.SaveWorld();
            if (t > duration && Once("leave")) session.Leave();
            if (t > duration + 4f && Once("finish")) Finish("ok");
        }

        void UpdateClient(float dt)
        {
            SessionManager session = Game.session;
            if (session == null) return;
            if (session.state == SessionState.Connecting && Once("joinShot")) Shot("00_conectando");
            if (session.state == SessionState.Menu)
            {
                if (wasInGame && Once("lost")) Note("voltou ao menu durante o teste");
                if (wasInGame) stageClock += dt;
                if (!wasInGame && clock > 4f && clock >= joinRetryAt)
                {
                    joinRetryAt = clock + 10f;
                    Note($"Join({address}:{port})={session.Join(address, port)} aos {clock:0.0}s");
                }
                if (!wasInGame && clock > 150f && Once("never")) Finish("nunca conectou");
                if (wasInGame && stageClock > duration && Once("finishMenu")) Finish("ok");
                return;
            }
            PlayerAgent player = Game.localPlayer;
            if (player == null || !Game.worldReady || session.state != SessionState.InGame) return;
            wasInGame = true;
            if (stageClock < 0f)
            {
                stageClock = 0f;
                Note($"cliente no jogo aos {clock:0.0}s, jogadores={Game.players.Count}");
            }
            stageClock += dt;
            float t = stageClock;
            AutoPilotFilme.Watch(this, t);
            if (meleeTest)
            {
                if (Once("listen"))
                {
                    GameSettings.thirdPerson = false;
                    GameEvents.hitConfirmed += LogConfirmation;
                    SfxPlayer.instance.played += LogSound;
                }
                if (clientStart < 0 && player.inventory.model != null &&
                    player.inventory.model.Equipped(EquipSlot.Secondary).item == Game.items.IndexOf("faca"))
                    clientStart = t;
                if (clientStart >= 0)
                {
                    inventorySynced = true;
                    float age = t - clientStart;
                    if (age > .5f && Once("clientKnife")) GameInput.SimulatePress(GameButton.Hotbar2);
                    GameInput.simulatedFire = age > 1.5f && age < 1.73f;
                    if (age > 1.78f && Once("clientImpact")) Shot("golpe");
                    if (age > 3f && Once("clientResult"))
                    {
                        Note($"cliente arma={player.weapon.heldItem?.id} dano={confirmedDamage} impactos={bladeContacts}");
                        if (confirmedDamage <= 0 || bladeContacts != 1) Debug.LogError("Confirmação de golpe remoto incorreta");
                    }
                }
                if (t > duration && Once("leave")) session.Leave();
                return;
            }
            if (guestRuns)
            {
                customMode(this, player, t);
                if (t > duration && Once("leave")) session.Leave();
                return;
            }
            GameInput.simulatedMove = new Vector2(Mathf.Sin(t * 0.5f), 0.6f);
            if (t > 3f && Once("clientShot")) Shot("c01_cliente");
            if (t > 5f && Once("clientWorld")) NoteClientWorld();
            if (t > 30f && Once("clientWorldLate")) NoteClientWorld();
            if (t > 62f && Once("clientWorldBoss")) NoteClientWorld();
            if (t > 20f && Once("clientEquip")) EquipAll(player);
            if (t > 22f && Once("clientSelect")) GameInput.SimulatePress(GameButton.Hotbar2);
            if (t > 24f && t < 40f) DriveCombat(player, dt);
            if (t > 30f && !inventorySynced) inventorySynced = CountItems(player) > 0;
            if (t > 42f && Once("clientInventory")) Game.ui.OpenInventory();
            if (t > 43.5f && Once("clientInventoryShot")) Shot("c02_inventario_cliente");
            if (t > 44.5f && Once("clientClose")) Game.ui.CloseAll();
            if (t > duration && Once("leave")) session.Leave();
            if (t > duration + 3f && Once("finish")) Finish("ok");
        }

        void NoteClientWorld()
        {
            int structures = Game.building != null ? Game.building.count : -1;
            int enemies = Game.enemies != null ? Game.enemies.active.Count : -1;
            int bosses = FindObjectsByType<BossBase>().Length;
            Note($"cliente vê: estruturas={structures}, inimigos={enemies}, chefes={bosses}, jogadores={Game.players.Count}");
        }

        void LogConfirmation(HitConfirm hit)
        {
            if (hit.melee) confirmedDamage += hit.amount;
        }

        void LogSound(SfxId id, AudioSource source)
        {
            if (id == SfxId.BladeHit && source.spatialBlend == 0) bladeContacts++;
            if (source.spatialBlend == 0 && source.clip != null)
                Note($"som={id} clip={source.clip.name} volume={source.volume:F2} tocando={source.isPlaying}");
        }

        void RunMeleeTest(PlayerAgent player, float t)
        {
            if (t > 0.5f && Once("startBlade"))
            {
                player.vitals.godMode = true;
                GameSettings.thirdPerson = false;
                SfxPlayer.instance.played += LogSound;
                TeleportToBuildSite(player);
                DebugCheats.Give(player, "faca", 1);
            }
            if (t > 1f && Once("selectBlade")) GameInput.SimulatePress(GameButton.Hotbar2);
            if (t > 1.4f && t < 3f) GameInput.simulatedMove = Vector2.up;
            if (t < 3.5f) return;
            if (Once("target"))
            {
                meleeTarget = Game.enemies.ServerSpawn("mumia", player.transform.position + Vector3.forward * 1.65f, 5f);
                meleeTarget.moveSpeed = meleeTarget.lungeSpeed = meleeTarget.knockbackScale = meleeTarget.aggroRange = 0;
                meleeTarget.patrolRadius = meleeTarget.attackRange = meleeTarget.hitKnockback = 0;
                Note("arma=" + player.weapon.heldItem?.displayName);
            }
            if (clientTarget == null && Game.players.Count > 1)
            {
                foreach (PlayerAgent guest in Game.players)
                {
                    if (guest == null || guest == player || !guest.isAlive || guest.inventory == null) continue;
                    if (clientStart < 0) clientStart = t;
                    if (t - clientStart < 2f) break;
                    Vector3 feet = meleeTarget.transform.position + Vector3.right * 5f;
                    feet.y = Game.terrain.GetHeight(feet.x, feet.z) + .1f;
                    guest.ServerTeleport(feet, 0);
                    guest.vitals.godMode = true;
                    clientTarget = Game.enemies.ServerSpawn("mumia", feet + Vector3.forward * 1.6f, 5f);
                    clientTarget.moveSpeed = clientTarget.lungeSpeed = clientTarget.aggroRange = 0;
                    clientTarget.knockbackScale = clientTarget.patrolRadius = clientTarget.attackRange = 0;
                    DebugCheats.Give(guest, "faca", 1);
                    Note($"alvo remoto vida={clientTarget.health.Value}");
                    break;
                }
            }
            if (clientTarget != null && clientTarget.health.Value < clientTarget.healthMax.Value && Once("remoteDamage"))
                Note($"servidor dano remoto={clientTarget.healthMax.Value - clientTarget.health.Value}");
            int test = Mathf.FloorToInt((t - 3.5f) / 1.6f);
            if (test >= 7 || meleeTarget == null) return;
            float elapsed = t - 3.5f - 1.6f * test;
            if (Once("place" + test))
            {
                float distance = test == 1 ? 0.72f : test == 2 ? 3.5f : 1.65f;
                Vector3 pos = meleeTarget.transform.position - Vector3.forward * distance;
                if (test == 5) pos.x += meleeTarget.radius + .15f;
                pos.y = Game.terrain.GetHeight(pos.x, pos.z);
                player.motor.Teleport(pos, 0);
                previousHealth = meleeTarget.health.Value;
                bladeContacts = 0;
                if (test == 3 || test == 6)
                {
                    shield = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    shield.layer = Layers.structure;
                    shield.transform.position = pos + Vector3.up + Vector3.forward * .8f;
                    shield.transform.localScale = new Vector3(2, 3, .12f);
                }
                if (test == 4) Destroy(shield);
                if (test == 6)
                {
                    shield.transform.position += Vector3.right * .38f;
                    shield.transform.localScale = new Vector3(.25f, 3f, .12f);
                }
            }
            if (elapsed > .42f && elapsed < .64f) GameInput.simulatedFire = true;
            if (elapsed > .64f && Once("contact" + test)) Shot("golpe_" + test);
            if (elapsed > 1f && Once("dmg" + test))
            {
                float damage = previousHealth - meleeTarget.health.Value;
                bool shouldDamage = test != 2 && test != 3;
                if (shouldDamage != (damage > 0) || bladeContacts != (shouldDamage ? 1 : 0)) Debug.LogError($"Golpe {test} inesperado. Dano de {damage}");
                Note($"golpe {test} dano={damage} distancia={Vector3.Distance(player.transform.position, meleeTarget.transform.position):F2}");
            }
        }

        void DriveCombat(PlayerAgent player, float dt)
        {
            if (player.cameraRig == null || player.cameraRig.worldCamera == null || Game.enemies == null || player.motor == null) return;
            Transform view = player.cameraRig.worldCamera.transform;
            Enemy target = Game.enemies.FindNearest(player.transform.position, engageDistance, null);
            if (target == null)
            {
                GameInput.simulatedMove = new Vector2(Mathf.Sin(clock * 0.7f), 0.5f);
                return;
            }
            Vector3 aimPoint = target.transform.position + Vector3.up * target.height * 0.55f;
            Vector3 direction = (aimPoint - view.position).normalized;
            Vector3 forward = view.forward;
            float yawDelta = Mathf.DeltaAngle(Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg, Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg);
            float pitchDelta = (Mathf.Asin(Mathf.Clamp(direction.y, -1f, 1f)) - Mathf.Asin(Mathf.Clamp(forward.y, -1f, 1f))) * Mathf.Rad2Deg;
            float step = 1f - Mathf.Exp(-aimSpeed * dt);
            player.motor.AddRecoil(pitchDelta * step, yawDelta * step);
            bool onTarget = Vector3.Angle(forward, direction) < fireCone;
            GameInput.simulatedFire = onTarget;
            if (onTarget) fireFrames++;
            if (player.weapon != null && player.weapon.ammoInMagazine == 0 && !player.weapon.isReloading) GameInput.SimulatePress(GameButton.Reload);
        }

        public void GiveKit(PlayerAgent player)
        {
            if (player.vitals != null) player.vitals.godMode = true;
            string[] kit = { "camiseta", "calca_cargo", "colete_tatico", "mochila_militar", "capacete", "fuzil_ak", "pistola", "machado", "martelo", "mod_balas_magneticas", "mod_bala_semente", "mod_pes_ligeiros" };
            foreach (string id in kit) DebugCheats.Give(player, id, 1);
            DebugCheats.Give(player, "municao_762", 150);
            DebugCheats.Give(player, "municao_9mm", 60);
            DebugCheats.Give(player, "madeira", 300);
            DebugCheats.Give(player, "pedra", 200);
            DebugCheats.Give(player, "metal", 200);
            DebugCheats.Give(player, "bandagem", 5);
            DebugCheats.Give(player, "agua", 2);
            DebugCheats.Give(player, "enlatado", 3);
            DebugCheats.Give(player, "coin", 600);
            Note("kit entregue");
        }

        void GiveClients(PlayerAgent host)
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent other = Game.players[i];
                if (other == null || other == host) continue;
                DebugCheats.Give(other, "camiseta", 1);
                DebugCheats.Give(other, "pistola", 1);
                DebugCheats.Give(other, "municao_9mm", 60);
                DebugCheats.Give(other, "bandagem", 3);
                if (other.vitals != null) other.vitals.godMode = true;
                Note("itens entregues para " + other.displayName);
            }
        }

        public void EquipAll(PlayerAgent player)
        {
            if (player.inventory == null || player.inventory.model == null || Game.items == null) return;
            locations.Clear();
            foreach (InventoryPage page in new[] { InventoryPage.Hands, InventoryPage.Shirt, InventoryPage.Pants, InventoryPage.Vest, InventoryPage.Backpack })
            {
                InventoryModel.Grid grid = player.inventory.model.Page(page);
                if (grid == null) continue;
                for (int i = 0; i < grid.items.Count; i++)
                {
                    GridItem item = grid.items[i];
                    ItemDefinition definition = Game.items.Get(item.stack.item);
                    if (definition == null) continue;
                    bool equip = definition.isClothing || definition.isUpgrade || (definition.isWeapon && definition.weapon.isGun);
                    if (equip) locations.Add(ItemLocation.AtPage(page, item.x, item.y));
                }
            }
            foreach (ItemLocation location in locations) player.inventory.RequestUseRpc(location);
            Note("equipando " + locations.Count + " itens");
        }

        void NoteEquipment(PlayerAgent player)
        {
            if (player.inventory == null || player.inventory.model == null || Game.items == null) return;
            var builder = new StringBuilder("equipado:");
            ItemStack[] equipment = player.inventory.model.equipment;
            for (int i = 0; i < equipment.Length; i++)
            {
                ItemDefinition definition = Game.items.Get(equipment[i].item);
                if (definition != null) builder.Append(' ').Append((EquipSlot)i).Append('=').Append(definition.id);
            }
            builder.Append(" | itens na mochila: ").Append(CountItems(player));
            Note(builder.ToString());
        }

        void TeleportToBuildSite(PlayerAgent player)
        {
            if (Game.pois == null || Game.terrain == null) return;
            foreach (var center in Game.terrain.buildingSites)
            {
                Vector3 position = new Vector3(center.x, 0, center.y - 7);
                if (Game.pois.IsSafeZone(position)) continue;
                position.y = Game.terrain.GetHeight(position.x, position.z) + .3f;
                player.ServerTeleport(position, 0);
                Note("clareiras para construção: " + Game.terrain.buildingSites.Count);
                return;
            }
            Note("nenhuma clareira fora da zona segura");
        }

        int CountItems(PlayerAgent player)
        {
            if (player.inventory == null || player.inventory.model == null) return 0;
            int count = 0;
            foreach (InventoryPage page in new[] { InventoryPage.Hands, InventoryPage.Shirt, InventoryPage.Pants, InventoryPage.Vest, InventoryPage.Backpack })
            {
                InventoryModel.Grid grid = player.inventory.model.Page(page);
                if (grid != null) count += grid.items.Count;
            }
            return count;
        }

        public void TeleportNear(PlayerAgent player, PoiKind kind, float extraDistance)
        {
            if (Game.pois == null || Game.terrain == null || !Game.pois.TryFind(kind, out PoiInfo poi))
            {
                Note("POI não encontrado: " + kind);
                return;
            }
            Vector3 away = new Vector3(-poi.position.x, 0f, -poi.position.z);
            if (away.sqrMagnitude < 1f) away = Vector3.back;
            away.Normalize();
            Vector3 position = poi.position + away * (poi.radius + extraDistance);
            position.y = Game.terrain.GetHeight(position.x, position.z) + 0.3f;
            Vector3 look = poi.position - position;
            float yaw = Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg;
            player.ServerTeleport(position, yaw);
            Note($"teleporte perto de {poi.name} ({kind})");
        }

        void BuildBase(PlayerAgent player)
        {
            BuildingSystem building = Game.building;
            BuildCatalog catalog = Game.data != null ? Game.data.buildCatalog : null;
            if (building == null || catalog == null)
            {
                Note("construção indisponível");
                return;
            }
            Vector3 forward = player.transform.forward;
            Vector3 right = player.transform.right;
            Vector3 origin = player.transform.position + forward * 7f;
            float yaw = player.transform.eulerAngles.y;
            int placed = 0;
            placed += Place(building, catalog.Find("fundacao_madeira"), origin, yaw, player);
            placed += Place(building, catalog.Find("fundacao_madeira"), origin + right * 3f, yaw, player);
            placed += Place(building, catalog.Find("parede_madeira"), origin + forward * 1.4f, yaw, player);
            placed += Place(building, catalog.Find("parede_madeira"), origin + right * 3f + forward * 1.4f, yaw, player);
            placed += Place(building, catalog.Find("batente_madeira"), origin - forward * 1.4f, yaw, player);
            placed += Place(building, catalog.Find("janela_madeira"), origin + right * 4.4f, yaw, player);
            placed += Place(building, catalog.Find("parede_madeira"), origin - right * 1.4f, yaw, player);
            placed += Place(building, catalog.Find("porta_madeira"), origin - forward * 1.4f, yaw, player);
            Note("peças construídas: " + placed);
        }

        int Place(BuildingSystem building, BuildPiece piece, Vector3 point, float yaw, PlayerAgent player)
        {
            if (piece == null) return 0;
            Physics.SyncTransforms();
            // A vertical ray hits the lintel. Aim through the opening from the player's side.
            var ray = piece.kind == PieceKind.Door
                ? new Ray(player.transform.position + Vector3.up * 1.4f, (point - player.transform.position).normalized)
                : new Ray(point + Vector3.up * 12f, Vector3.down);
            if (!building.TrySnap(piece, ray, yaw, out Vector3 position, out Quaternion rotation))
            {
                Note("sem encaixe para " + piece.id);
                return 0;
            }
            if (building.ServerBuild(piece, position, rotation, player, out string reason)) return 1;
            Note($"recusado {piece.id}: {reason}");
            return 0;
        }

        void OpenTrader(PlayerAgent player)
        {
            Vector3 around = player.transform.position;
            float reach = 25f;
            if (Game.pois != null && Game.pois.TryFind(PoiKind.Trader, out PoiInfo post))
            {
                around = post.position;
                reach = post.radius + 12f;
            }
            Collider[] hits = Physics.OverlapSphere(around, reach, Layers.interactMask, QueryTriggerInteraction.Collide);
            foreach (Collider hit in hits)
            {
                Trader trader = hit.GetComponentInParent<Trader>();
                if (trader == null) continue;
                StandBefore(player, trader.transform);
                Game.ui.OpenTrader(trader);
                Note("comerciante aberto");
                return;
            }
            Note("comerciante não encontrado");
        }

        void SpawnBoss(PlayerAgent player)
        {
            if (DebugCheats.bossSpawnHandler == null)
            {
                Note("sistema de chefes ainda não disponível");
                return;
            }
            DebugCheats.bossSpawnHandler(player);
            BossBase[] bosses = FindObjectsByType<BossBase>();
            string names = string.Empty;
            for (int i = 0; i < bosses.Length; i++)
            {
                if (bosses[i] != null && bosses[i].isAlive) names += bosses[i].displayName + " ";
            }
            Note($"chefe invocado: {names}");
        }

        void StandBefore(PlayerAgent player, Transform target)
        {
            if (player.motor == null || target == null) return;
            Vector3 spot = target.position + target.forward * 2.5f;
            if (Game.terrain != null) spot.y = Mathf.Max(target.position.y, Game.terrain.GetHeight(spot.x, spot.z)) + 0.2f;
            Vector3 look = target.position - spot;
            player.motor.Teleport(spot, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
        }

        void KillBoss(PlayerAgent player)
        {
            BossBase[] bosses = FindObjectsByType<BossBase>();
            for (int i = 0; i < bosses.Length; i++)
            {
                BossBase boss = bosses[i];
                if (boss == null || !boss.isAlive) continue;
                DamageInfo info = new DamageInfo(100000f, boss.transform.position, Vector3.down, DamageSource.Debug).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0);
                DamageSystem.Apply(boss, info);
                Note($"golpe final em {boss.displayName}: vivo={boss.isAlive}");
                return;
            }
            Note("nenhum chefe vivo para derrotar");
        }

        void LootChest(PlayerAgent player, bool open)
        {
            BossChest[] chests = FindObjectsByType<BossChest>();
            if (chests.Length == 0 || chests[0] == null)
            {
                Note("baú do chefe não apareceu");
                return;
            }
            BossChest chest = chests[0];
            if (open)
            {
                StandBefore(player, chest.transform);
                chest.Interact(player);
                Note($"baú do chefe aberto: {chest.displayTitle}");
                return;
            }
            List<ItemStack> items = chest.ServerTakeAll();
            chest.ServerMarkChanged();
            var builder = new StringBuilder($"saqueou {items.Count} pilhas do baú:");
            for (int i = 0; i < items.Count; i++)
            {
                ItemDefinition definition = Game.items != null ? Game.items.Get(items[i].item) : null;
                builder.Append(' ').Append(definition != null ? definition.id : items[i].item.ToString()).Append('x').Append(items[i].amount);
                player.inventory.ServerAddOrDrop(items[i]);
            }
            Note(builder.ToString());
            Game.ui.CloseAll();
        }

        public static void RegisterMode(string flag, System.Action<AutoPilot, PlayerAgent, float> run)
        {
            if (string.IsNullOrEmpty(flag) || run == null) return;
            modes[flag] = run;
        }

        public static void ShareMode(string flag) => guestModes.Add(flag);

        public int mapNumber => mapIndex;
        public int worldSeed => seed;
        public int worldGeneration { get; private set; }
        public string shotFolder => folder;

        public void Leave()
        {
            if (!Once("customLeave")) return;
            duration = Mathf.Min(duration, stageClock - 1f);
            Game.session.Leave();
        }

        void RunTour(PlayerAgent player, float t)
        {
            if (t > 1.5f && Once("tourKit")) GiveKit(player);
            if (t > 3f && Once("tourEquip")) EquipAll(player);
            if (t > 4f && Once("tourFirstPerson") && player.cameraRig != null && player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            if (t > 4.5f && Once("tourHands") && player.inventory != null) player.inventory.RequestSelectRpc(0);
            if (t > 5.5f && Once("tourIdleShot")) Shot("t00_maos_vazias");
            if (t > 6f && Once("tourPunchLeft")) GameInput.simulatedFire = true;
            if (t > 6.08f && Once("tourPunchLeftA")) Shot("t01_soco_m1_a");
            if (t > 6.18f && Once("tourPunchLeftB")) Shot("t01_soco_m1_b");
            if (t > 6.3f && Once("tourPunchLeftEnd")) GameInput.simulatedFire = false;
            if (t > 7.5f && Once("tourPunchRight")) GameInput.simulatedAim = true;
            if (t > 7.58f && Once("tourPunchRightA")) Shot("t02_soco_m2_a");
            if (t > 7.68f && Once("tourPunchRightB")) Shot("t02_soco_m2_b");
            if (t > 7.8f && Once("tourPunchRightEnd")) GameInput.simulatedAim = false;
            if (t > 8.5f && Once("tourGun")) GameInput.SimulatePress(GameButton.Hotbar1);
            if (t > 10f && Once("tourFire")) GameInput.simulatedFire = true;
            if (t > 10.04f && Once("tourTracerA")) Shot("t03_tracante_a");
            if (t > 10.1f && Once("tourTracerB")) Shot("t03_tracante_b");
            if (t > 10.35f && Once("tourTracerC")) Shot("t03_tracante_c");
            if (t > 10.5f && Once("tourFireEnd")) GameInput.simulatedFire = false;
            if (t > 11f && Once("tourThirdPerson")) GameInput.SimulatePress(GameButton.Perspective);
            if (t > 12.5f && Once("tourCharacter")) Shot("t04_personagem_3p");
            if (t > 13f && Once("tourOverview")) TourOverview();
            if (t > 14f && t >= tourNext && Game.pois != null && tourIndex < Game.pois.pois.Count)
            {
                TourPoi(Game.pois.pois[tourIndex], tourIndex);
                tourIndex++;
                tourNext = t + 0.25f;
            }
            if (t > 14f && Game.pois != null && tourIndex >= Game.pois.pois.Count && Once("tourForest")) TourForests();
            if (t > 16f && Game.pois != null && tourIndex >= Game.pois.pois.Count && Once("leave"))
            {
                duration = Mathf.Min(duration, t - 1f);
                Game.session.Leave();
            }
        }

        void TourOverview()
        {
            if (Game.terrain == null) return;
            float radius = Game.terrain.islandRadius;
            DroneShot("t05_mapa_visao_geral", new Vector3(0f, radius * 1.15f, -radius * 1.1f), Vector3.zero, 50f, radius * 4f);
            DroneShot("t05_mapa_topo", new Vector3(0f, radius * 2.4f, -1f), Vector3.zero, 50f, radius * 4f);
        }

        void TourPoi(PoiInfo poi, int index)
        {
            if (Game.terrain == null) return;
            string label = $"t1{index:00}_{Slug(poi.name)}";
            Vector3 center = poi.position;
            center.y = Game.terrain.GetHeight(center.x, center.z);
            Vector3 away = new Vector3(center.x, 0f, center.z);
            if (away.sqrMagnitude < 1f) away = Vector3.back;
            away = Quaternion.Euler(0f, 35f, 0f) * away.normalized;
            float reach = Mathf.Max(18f, poi.radius);
            Vector3 high = center + away * reach * 1.25f + Vector3.up * reach * 0.95f;
            DroneShot(label + "_aereo", high, center, 55f, 1200f);
            Vector3 ground = center + away * (reach + 4f);
            ground.y = Game.terrain.GetHeight(ground.x, ground.z) + 1.65f;
            DroneShot(label + "_chao", ground, center + Vector3.up * 1.5f, 70f, 1200f);
            Vector3 inside = center + away * reach * 0.35f;
            inside.y = Game.terrain.GetHeight(inside.x, inside.z) + 1.65f;
            Vector3 across = center - away * reach * 0.6f;
            across.y = Game.terrain.GetHeight(across.x, across.z) + 1.4f;
            DroneShot(label + "_dentro", inside, across, 75f, 1200f);
        }

        void TourForests()
        {
            if (Game.terrain == null) return;
            float radius = Game.terrain.islandRadius;
            var random = new System.Random(seed * 31 + 7);
            for (int i = 0; i < 6; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float distance = radius * (0.25f + 0.55f * (float)random.NextDouble());
                Vector3 point = new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);
                point.y = Game.terrain.SurfaceHeight(point.x, point.z) + 1.65f;
                Vector3 look = point + new Vector3(Mathf.Sin(angle * 3f), 0f, Mathf.Cos(angle * 3f)) * 30f;
                look.y = point.y + 1f;
                DroneShot($"t3{i}_paisagem", point, look, 70f, 1200f);
            }
        }

        static string Slug(string text)
        {
            if (string.IsNullOrEmpty(text)) return "poi";
            var builder = new StringBuilder();
            foreach (char c in text.ToLowerInvariant())
            {
                if (char.IsLetterOrDigit(c)) builder.Append(c);
                else if (c == ' ' && builder.Length > 0 && builder[builder.Length - 1] != '_') builder.Append('_');
            }
            return builder.Length > 0 ? builder.ToString() : "poi";
        }

        public void DroneShot(string name, Vector3 position, Vector3 target, float fieldOfView, float farClip)
        {
            if (noShots) return;
            Camera source = Game.localPlayer != null && Game.localPlayer.cameraRig != null ? Game.localPlayer.cameraRig.worldCamera : Camera.main;
            var holder = new GameObject("DroneCamera");
            var drone = holder.AddComponent<Camera>();
            if (source != null) drone.CopyFrom(source);
            drone.transform.SetPositionAndRotation(position, Quaternion.LookRotation((target - position).sqrMagnitude > 0.01f ? target - position : Vector3.forward));
            drone.fieldOfView = fieldOfView;
            drone.nearClipPlane = 0.2f;
            drone.farClipPlane = farClip;
            drone.enabled = false;
            var data = holder.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = true;
            var texture = new RenderTexture(1600, 900, 24, RenderTextureFormat.ARGB32);
            var image = new Texture2D(1600, 900, TextureFormat.RGB24, false);
            var active = RenderTexture.active;
            bool fog = RenderSettings.fog;
            try
            {
                if (farClip > 1000f) RenderSettings.fog = false;
                drone.targetTexture = texture;
                drone.Render();
                RenderTexture.active = texture;
                image.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0);
                File.WriteAllBytes(Path.Combine(folder, name + ".png"), image.EncodeToPNG());
            }
            finally
            {
                RenderSettings.fog = fog;
                RenderTexture.active = active;
                drone.targetTexture = null;
                texture.Release();
                Destroy(texture);
                Destroy(image);
                Destroy(holder);
            }
        }

        void RunGallery(PlayerAgent player, float t)
        {
            if (t > 2f && Once("galleryKit")) GiveKit(player);
            if (t > 4f && Once("galleryEquip")) EquipAll(player);
            if (t > 5f && Once("galleryArena")) TeleportNear(player, PoiKind.BossArena, 4f);
            if (t > 6f && Once("galleryView") && player.cameraRig != null && !player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            for (int i = 0; i < galleryCount; i++)
            {
                float start = 8f + i * 20f;
                if (t > start && Once("gallerySpawn" + i)) SpawnBoss(player);
                if (t > start + 2.6f && Once("galleryShotA" + i)) Shot($"chefe_{mapIndex}_{i}_a");
                if (t > start + 9f && Once("galleryShotB" + i)) Shot($"chefe_{mapIndex}_{i}_b");
            }
            if (t > 8f + galleryCount * 20f && Once("leave"))
            {
                duration = Mathf.Min(duration, t - 1f);
                Game.session.Leave();
            }
        }

        void KillLocal(PlayerAgent player)
        {
            if (player.vitals == null) return;
            player.vitals.godMode = false;
            player.vitals.ApplyDamage(new DamageInfo(99999f, player.transform.position, Vector3.down, DamageSource.Debug));
            Note("jogador local morto para testar a morte");
        }

        public bool Once(string key) => done.Add(key);

        public void Note(string text)
        {
            notes.Add($"[{clock:0.0}s] {text}");
        }

        bool offscreen;
        RenderTexture capture;

        internal RenderTexture picture => capture;

        internal void Fit(int width, int height)
        {
            if (Screen.width != width || Screen.height != height) Screen.SetResolution(width, height, FullScreenMode.Windowed);
        }

        internal bool Fits(int width, int height)
        {
            if (!offscreen || capture == null) return false;
            if (capture.width == width && capture.height == height) return true;
            if (Screen.width != width || Screen.height != height) return false;
            RenderTexture before = capture;
            capture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            capture.Create();
            Game.pixels.screenCamera.targetTexture = capture;
            before.Release();
            Destroy(before);
            return false;
        }

        // A minimized swap chain may never present. Composite the same canvases into a texture.
        void ConfigureCapture()
        {
            Camera camera = Game.pixels.screenCamera;
            capture = new RenderTexture(Screen.width, Screen.height, 24, RenderTextureFormat.ARGB32);
            capture.Create();
            camera.targetTexture = capture;
            camera.cullingMask = 1 << Layers.ui;
            foreach (var canvas in FindObjectsByType<Canvas>(FindObjectsInactive.Include))
            {
                if (!canvas.isRootCanvas || canvas.renderMode != RenderMode.ScreenSpaceOverlay) continue;
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 5f;
            }
        }

        public void Shot(string name)
        {
            if (noShots) return;
            string path = Path.Combine(folder, (role == Role.Client ? "cliente_" : string.Empty) + name + ".png");
            if (!offscreen) ScreenCapture.CaptureScreenshot(path);
            else if (capture != null)
            {
                Canvas.ForceUpdateCanvases();
                foreach (Camera view in Camera.allCameras)
                    if (view.enabled && view.targetTexture != null && view != Game.pixels.screenCamera)
                        view.Render();
                Game.pixels.screenCamera.Render();
                var active = RenderTexture.active;
                var image = new Texture2D(capture.width, capture.height, TextureFormat.RGB24, false);
                try
                {
                    RenderTexture.active = capture;
                    image.ReadPixels(new Rect(0, 0, image.width, image.height), 0, 0);
                    File.WriteAllBytes(path, image.EncodeToPNG());
                }
                finally
                {
                    RenderTexture.active = active;
                    Destroy(image);
                }
            }
        }

        void Finish(string reason)
        {
            var builder = new StringBuilder();
            builder.AppendLine($"papel={role} motivo={reason} segundos={clock:0.0} fpsMedio={(frameTime > 0f ? frames / frameTime : 0f):0.0}");
            builder.AppendLine($"jogadoresMax={maxPlayers} inimigosMax={maxEnemies} framesAtirando={fireFrames} inventarioSincronizado={inventorySynced} entrouNoJogo={wasInGame}");
            foreach (string note in notes) builder.AppendLine(note);
            builder.AppendLine($"erros={errorTotal} unicos={errorOrder.Count}");
            foreach (string key in errorOrder) builder.AppendLine($"x{errorCounts[key]} {key}\n{errorTraces[key]}");
            report = builder.ToString();
            File.WriteAllText(Path.Combine(folder, role == Role.Client ? "autopilot_cliente.txt" : "autopilot.txt"), report);
            RestoreName();
            finished = true;
            Application.Quit();
        }

        void RestoreName()
        {
            if (role == Role.Client)
            {
                GameSettings.lastAddress = originalAddress;
                GameSettings.lastPort = originalPort;
            }
            GameSettings.thirdPerson = originalThirdPerson;
            GameSettings.Save();
        }

        internal static string Arg(string[] args, string key, string fallback)
        {
            int index = System.Array.IndexOf(args, key);
            return index >= 0 && index + 1 < args.Length && !args[index + 1].StartsWith("-") ? args[index + 1] : fallback;
        }

        static int Number(string[] args, string key, int fallback)
        {
            return int.TryParse(Arg(args, key, null), out int value) ? value : fallback;
        }
    }
}
