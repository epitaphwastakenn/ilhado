using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(-150)]
    public class SessionManager : MonoBehaviour
    {
        public const int protocolVersion = 1;
        const string payloadTag = "ILHADO";
        const string askMark = "?";
        const string waitMark = "aguarde";
        const float waitPause = 1f;
        const int maxPayloadBytes = 512;
        const int connectionTagLength = 16;

        public ushort port = GameSettings.defaultPort;
        public GameObject worldStatePrefab;
        public Camera menuCamera;
        public int backdropSeed = 1337;
        public int maxPlayers = 8;
        public int connectTimeoutMs = 1000;
        public int maxConnectAttempts = 25;
        [NonSerialized] public int disconnectTimeoutMs = 60000;
        [NonSerialized] public int guestTimeoutMs = 120000;
        public float startTimeout = 90f;
        public float placementTimeout = 8f;
        public bool orbitMenuCamera = true;
        public float menuOrbitSpeed = 2.5f;
        const float menuViewDistance = 6000f;

        readonly Dictionary<ulong, string> namesByClient = new Dictionary<ulong, string>();
        readonly Dictionary<ulong, string> tagsByClient = new Dictionary<ulong, string>();
        readonly HashSet<PlayerAgent> identifiedPlayers = new HashSet<PlayerAgent>();
        readonly HashSet<ulong> approvedPending = new HashSet<ulong>();
        readonly HashSet<ulong> goneBeforeEntry = new HashSet<ulong>();
        readonly List<ulong> emptyClients = new List<ulong>();
        readonly List<PendingProfile> pendingPlayers = new List<PendingProfile>();

        struct PendingProfile
        {
            public PlayerAgent player;
            public string requestedName;
            public string profileKey;
        }

        NetworkManager manager;
        UnityTransport transport;
        AudioListener menuListener;
        bool subscribed;
        bool backdropPending;
        bool hosting;
        bool leaveRequested;
        bool wasConnected;
        bool worldContentReady;
        bool placedLocally;
        bool quitting;
        int worldSpawnDelay;
        ushort joinPort;
        string joinAddress;
        const float longestStep = 1f;
        const float entryShield = 10f;
        const float guestPatience = 60f;

        const float calmStep = 0.05f;
        const float calmPatience = 2.5f;
        const int calmTarget = 5;
        const int askLimit = 3;

        float waited;
        float calmClock;
        float longestEntry;
        int calmFrames;
        float readySince = -1f;
        MenuStage menuStage;
        WorldLoader loader;
        WorldTicket invitation;
        bool hasTicket;
        bool asking;
        bool joinPending;
        bool silent;
        bool early;
        float joinAfter;
        int askRounds;
        string pendingMessage;
        string refusedVersion;

        public SessionState state { get; private set; } = SessionState.Menu;
        public WorldConfig config { get; private set; }
        public bool isLoadedWorld { get; private set; }
        public string lastStatus { get; private set; } = string.Empty;
        public bool isHosting => hosting && manager != null && manager.IsHost;
        public bool isWorldContentReady => worldContentReady;
        public LanDiscovery discovery { get; private set; }
        public HostChoices choices { get; private set; }
        public bool isAsking => asking;
        public string worldLabel => hosting ? config.worldName : hasTicket ? invitation.worldName : string.Empty;
        public static string versionText => Version();

        public event Action<SessionState> stateChanged;

        void Awake()
        {
            Game.session = this;
            manager = GetComponent<NetworkManager>();
            transport = GetComponent<UnityTransport>();
            config = WorldConfig.Default();
            Application.runInBackground = true;
            if (menuCamera != null) menuListener = menuCamera.GetComponent<AudioListener>();
            if (menuCamera != null) menuCamera.farClipPlane = menuViewDistance;
            Subscribe();
            discovery = gameObject.AddComponent<LanDiscovery>();
            loader = gameObject.AddComponent<WorldLoader>();
            menuStage = gameObject.AddComponent<MenuStage>();
            Application.quitting += OnQuitting;
        }

        void Start()
        {
            if (!Game.isOnline) backdropPending = true;
            UpdateMenuCamera(0f);
        }

        void OnDestroy()
        {
            Application.quitting -= OnQuitting;
            Unsubscribe();
            if (Game.session == this) Game.session = null;
        }

        void OnApplicationQuit()
        {
            quitting = true;
        }

        void Update()
        {
            DropEmptyClients();
            if (backdropPending && state == SessionState.Menu && !quitting)
            {
                backdropPending = false;
                GenerateBackdrop();
            }
            if (joinPending && Time.unscaledTime >= joinAfter && !manager.IsListening && !manager.ShutdownInProgress)
            {
                joinPending = false;
                if (!Dial()) ReturnToMenu("Falha ao conectar: não deu para falar com " + joinAddress + ".");
            }
            if (state == SessionState.Starting && worldSpawnDelay > 0)
            {
                worldSpawnDelay--;
                if (worldSpawnDelay == 0) SpawnWorldState();
            }
            if (state == SessionState.Starting || state == SessionState.Connecting) UpdateLoading();
            UpdateMenuCamera(Time.unscaledDeltaTime);
        }

        public bool HostNew(WorldConfig config)
        {
            if (!CanStart()) return false;
            WorldConfig clean = config.Sanitized();
            if (Game.save != null)
            {
                string unique = Game.save.UniqueWorldName(clean.worldName);
                if (unique != clean.worldName) GameEvents.Notify("Já existia um mundo \"" + clean.worldName + "\"; o novo se chama \"" + unique + "\".", UiTheme.accent);
                clean.worldName = unique;
                Game.save.BeginNewWorld(clean);
            }
            isLoadedWorld = false;
            return StartHosting(clean);
        }

        public bool HostLoad(string worldName)
        {
            if (!CanStart()) return false;
            if (Game.save == null)
            {
                Status("Falha ao carregar: sistema de salvamento ausente.");
                return false;
            }
            if (!Game.save.LoadInto(worldName, out WorldConfig loadedConfig))
            {
                Status("Falha ao carregar \"" + worldName + "\": " + (string.IsNullOrEmpty(Game.save.lastError) ? "arquivo ausente ou corrompido." : Game.save.lastError));
                return false;
            }
            isLoadedWorld = true;
            return StartHosting(loadedConfig);
        }

        public bool Join(string address, ushort port)
        {
            if (!CanStart()) return false;
            string target = string.IsNullOrWhiteSpace(address) ? string.Empty : address.Trim();
            int colon = target.LastIndexOf(':');
            if (colon > 0 && target.IndexOf(':') == colon && ushort.TryParse(target.Substring(colon + 1), out ushort parsedPort))
            {
                target = target.Substring(0, colon).Trim();
                port = parsedPort;
            }
            if (target.Length == 0)
            {
                Status("Falha ao conectar: digite o IP do host.");
                return false;
            }
            if (port == 0) port = this.port;
            GameSettings.lastAddress = target;
            GameSettings.lastPort = port;
            GameSettings.Save();
            hosting = false;
            isLoadedWorld = false;
            joinPort = port;
            joinAddress = target;
            ResetSessionFlags();
            loader.Cancel();
            asking = true;
            SetState(SessionState.Connecting);
            Status("Conectando a " + target + ":" + port + "...");
            if (Dial()) return true;
            asking = false;
            ReturnToMenu("Falha ao conectar: endereço inválido (" + target + ").");
            return false;
        }

        bool Dial()
        {
            PrepareTransport(joinAddress, joinPort, null);
            PrepareConfig();
            try
            {
                return manager.StartClient();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                return false;
            }
        }

        void LoadInvitation()
        {
            MapDefinition map = Game.data != null && invitation.mapIndex >= 0 && invitation.mapIndex < Game.data.maps.Length ? Game.data.maps[invitation.mapIndex] : null;
            if (map == null || Game.terrain == null)
            {
                ReturnToMenu("Falha ao conectar: este jogo não tem o mapa do host.");
                return;
            }
            Status("Gerando o mundo...");
            WorldTicket ticket = invitation;
            loader.Begin(new LoadRequest { ticket = ticket, map = map, complete = true, guestChooser = spots => ticket.deadzoneSlot, annexChooser = spots => ticket.deadzoneAnnexes, rampChooser = lengths => ticket.zoneRamp }, fine =>
            {
                if (!fine)
                {
                    ReturnToMenu("Falha ao gerar o mundo. Veja o log.");
                    return;
                }
                Game.terrain.ticket = ticket;
                joinPending = true;
                waited = 0f;
                Status("Entrando no mundo...");
            });
        }

        public void Leave()
        {
            if (state == SessionState.Menu || state == SessionState.Leaving) return;
            leaveRequested = true;
            loader.Cancel();
            joinPending = false;
            bool server = manager != null && manager.IsServer;
            if (server && worldContentReady && Game.save != null) Game.save.SaveWorld();
            SetState(SessionState.Leaving);
            Status(server ? "Salvando e fechando o mundo..." : "Desconectando...");
            if (manager != null && (manager.IsServer || manager.IsClient))
            {
                manager.Shutdown();
                return;
            }
            FinishSession();
        }

        public string[] LocalAddresses() => NetAddresses.Local();

        public void OnProfileSubmitted(PlayerAgent player, string requestedName, string profileKey)
        {
            if (player == null || manager == null || !manager.IsServer || !player.IsSpawned || state == SessionState.Leaving) return;
            if (!identifiedPlayers.Add(player)) return;
            var pending = new PendingProfile { player = player, requestedName = requestedName, profileKey = profileKey };
            if (worldContentReady) Identify(pending);
            else pendingPlayers.Add(pending);
        }

        void Identify(PendingProfile pending)
        {
            PlayerAgent player = pending.player;
            if (player == null || !player.IsSpawned) return;
            ProfileClaim claim = Game.save != null ? Game.save.ServerClaim(player, pending.profileKey, pending.requestedName) : new ProfileClaim { accepted = true, name = pending.requestedName };
            if (!claim.accepted)
            {
                Debug.Log("[Sessão] Cliente " + player.OwnerClientId + " recusado: perfil inválido ou já em uso neste mundo.");
                if (player.OwnerClientId != NetworkManager.ServerClientId) manager.DisconnectClient(player.OwnerClientId, NetText.reasonMarker + "Este perfil já está jogando neste mundo. Feche a outra cópia do jogo e entre de novo.");
                return;
            }
            player.ServerSetName(claim.name);
            namesByClient[player.OwnerClientId] = player.displayName;
            PlacePlayer(player);
            if (player.vitals != null) player.vitals.ServerShield(entryShield);
            if (Game.chat == null) return;
            if (claim.notice != null) Game.chat.ServerNotify(player.OwnerClientId, claim.notice, UiTheme.accent);
            if (claim.hostNotice != null && player.OwnerClientId != NetworkManager.ServerClientId) Game.chat.ServerNotify(NetworkManager.ServerClientId, claim.hostNotice, UiTheme.info);
        }

        public void RespawnPlayer(PlayerAgent player, bool atBed)
        {
            if (player == null || manager == null || !manager.IsServer || !player.IsSpawned || player.isAlive) return;
            PlaceAtRespawn(player, atBed);
        }

        public void PlaceAtRespawn(PlayerAgent player, bool atBed)
        {
            if (player == null || manager == null || !manager.IsServer || !player.IsSpawned) return;
            Vector3 point = Vector3.zero;
            bool usedBed = false;
            if (atBed && Game.building != null)
            {
                Vector3? bed = Game.building.FindBed(player.displayName);
                if (bed.HasValue)
                {
                    point = bed.Value + Vector3.up * 0.6f;
                    usedBed = true;
                }
            }
            if (!usedBed) point = SpawnPointFor(player);
            player.ServerTeleport(point, FacingIsland(point));
            if (player.vitals != null) player.vitals.ServerReviveFull();
            if (atBed && !usedBed && Game.chat != null) Game.chat.ServerNotify(player.OwnerClientId, Game.terrain != null && Game.terrain.biome == Biome.Cavern ? "Você não tem cama (ou ela foi destruída). Renascendo na margem do lago." : "Você não tem cama (ou ela foi destruída). Renascendo na praia.", UiTheme.accent);
        }

        public Vector3 SpawnPointFor(PlayerAgent player)
        {
            Vector3 point = Vector3.zero;
            bool found = false;
            if (Game.pois != null)
            {
                try
                {
                    point = Game.pois.RandomSpawnPoint();
                    found = true;
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
            TerrainGenerator terrain = Game.terrain;
            bool terrainReady = terrain != null && terrain.isGenerated;
            if (!found && terrainReady) found = terrain.TrySpawnPoint(Vector3.zero, 10f, Mathf.Max(20f, terrain.boundaryRadius * 0.7f), out point);
            if (!found) point = Vector3.zero;
            if (terrainReady) point.y = Mathf.Max(point.y, terrain.GetHeight(point.x, point.z));
            return point + Vector3.up * 0.3f;
        }

        public void OnWorldSpawned(WorldState world)
        {
            if (state == SessionState.Connecting) Status("Recebendo o mundo...");
        }

        public void OnWorldContentReady(WorldState world)
        {
            if (manager == null || !manager.IsServer) return;
            worldContentReady = true;
            var waiting = new List<PendingProfile>(pendingPlayers);
            pendingPlayers.Clear();
            for (int i = 0; i < waiting.Count; i++) Identify(waiting[i]);
        }

        public void OnLocalPlayerPlaced()
        {
            placedLocally = true;
        }

        public string ClientName(ulong clientId) => namesByClient.TryGetValue(clientId, out string name) ? name : string.Empty;

        bool CanStart()
        {
            if (state != SessionState.Menu)
            {
                Status("Já existe uma partida em andamento.");
                return false;
            }
            if (manager == null || transport == null)
            {
                Status("Rede indisponível: NetworkManager ou UnityTransport ausente na cena.");
                return false;
            }
            if (manager.IsListening || manager.ShutdownInProgress)
            {
                Status("Aguarde, a partida anterior ainda está fechando...");
                return false;
            }
            return true;
        }

        static bool loopbackOnly => Array.IndexOf(Environment.GetCommandLineArgs(), "-loopback") >= 0;

        bool StartHosting(WorldConfig worldConfig)
        {
            if (worldStatePrefab == null || Game.data == null || Game.data.Map(worldConfig.mapIndex) == null)
            {
                if (Game.save != null) Game.save.EndSession();
                Status(worldStatePrefab == null ? "Falha ao hospedar: prefab do mundo ausente." : "Falha ao hospedar: mapa não encontrado.");
                return false;
            }
            config = worldConfig;
            hosting = true;
            ResetSessionFlags();
            PrepareTransport("127.0.0.1", port, loopbackOnly ? "127.0.0.1" : "0.0.0.0");
            PrepareConfig();
            SetState(SessionState.Starting);
            choices = new HostChoices(Game.save != null ? Game.save.current : null);
            if (!NetAddresses.IsFree(port, loopbackOnly))
            {
                ReturnToMenu("Falha ao hospedar: a porta " + port + " pode estar em uso (outro Ilhado aberto?).");
                return false;
            }
            Status("Gerando o mundo...");
            if (Game.terrain == null)
            {
                OpenHost();
                return true;
            }
            var ticket = new WorldTicket { mapIndex = config.mapIndex, seed = config.seed, worldGeneration = config.worldGeneration };
            HostChoices chosen = choices;
            loader.Begin(new LoadRequest { ticket = ticket, map = Game.data.Map(config.mapIndex), complete = true, guestChooser = chosen.ChooseDeadzone, annexChooser = chosen.ChooseAnnexes, rampChooser = chosen.ChooseRamp }, fine =>
            {
                if (!fine)
                {
                    ReturnToMenu("Falha ao gerar o mundo. Veja o log.");
                    return;
                }
                ticket.deadzoneSlot = chosen.deadzoneSlot;
                ticket.deadzoneAnnexes = chosen.deadzoneAnnexes;
                ticket.zoneRamp = chosen.zoneRamp;
                Game.terrain.ticket = ticket;
                OpenHost();
            });
            return true;
        }

        void OpenHost()
        {
            waited = 0f;
            Status("Abrindo o mundo...");
            bool started;
            try
            {
                started = manager.StartHost();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                started = false;
            }
            if (started)
            {
                worldSpawnDelay = 2;
                Debug.Log("[Sessão] Hospedando \"" + config.worldName + "\" na porta " + port + " (mapa " + config.mapIndex + ", semente " + config.seed + ").");
                return;
            }
            ReturnToMenu("Falha ao hospedar: a porta " + port + " pode estar em uso (outro Ilhado aberto?).");
        }

        void PrepareTransport(string address, ushort targetPort, string listenAddress)
        {
            transport.SetConnectionData(true, address, targetPort, listenAddress);
            transport.ConnectTimeoutMS = Mathf.Max(250, connectTimeoutMs);
            transport.MaxConnectAttempts = Mathf.Max(1, maxConnectAttempts);
            transport.DisconnectTimeoutMS = Mathf.Max(5000, hosting ? guestTimeoutMs : disconnectTimeoutMs);
            transport.MaxPacketQueueSize = Mathf.Max(transport.MaxPacketQueueSize, 512);
        }

        void PrepareConfig()
        {
            NetworkConfig networkConfig = manager.NetworkConfig;
            if (networkConfig != null)
            {
                networkConfig.ConnectionApproval = true;
                networkConfig.ConnectionData = BuildPayload(hosting ? string.Empty : joinAddress, joinPort, asking);
            }
            manager.ConnectionApprovalCallback = ApproveConnection;
        }

        void SpawnWorldState()
        {
            if (manager == null || !manager.IsServer || Game.world != null) return;
            GameObject instance = Instantiate(worldStatePrefab);
            instance.name = "WorldState";
            WorldState world = instance.GetComponent<WorldState>();
            NetworkObject networkObject = instance.GetComponent<NetworkObject>();
            if (world == null || networkObject == null)
            {
                Destroy(instance);
                pendingMessage = "Falha ao hospedar: prefab do mundo inválido.";
                Leave();
                return;
            }
            int startDay = 1;
            float startTime = config.dayLength / 12f;
            WorldSave save = Game.save != null ? Game.save.current : null;
            if (save != null)
            {
                startDay = Mathf.Max(1, save.day);
                startTime = Mathf.Max(0f, save.cycleTime);
            }
            world.Configure(config, startDay, startTime);
            try
            {
                networkObject.Spawn(true);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                if (!networkObject.IsSpawned) Destroy(instance);
                pendingMessage = "Falha ao abrir o mundo. Veja o log.";
                Leave();
            }
        }

        void PlacePlayer(PlayerAgent player)
        {
            bool restored = Game.save != null && Game.save.RestorePlayer(player);
            if (!restored)
            {
                if (Game.groups != null) Game.groups.ServerAssign(player);
                PlaceAtRespawn(player, false);
            }
            ulong clientId = player.OwnerClientId;
            string name = player.displayName;
            if (Game.chat != null)
            {
                Game.chat.ServerSendHistory(clientId);
                Game.chat.ServerAnnounce(restored ? name + " voltou." : name + " entrou no jogo.");
                Game.chat.ServerNotify(clientId, WelcomeText(restored), UiTheme.accent);
            }
            if (Game.world != null) Game.world.ServerNotifyPlaced(clientId);
            Debug.Log("[Sessão] " + name + (restored ? " restaurado do save." : " entrou como novo sobrevivente."));
        }

        string WelcomeText(bool restored)
        {
            string text = restored ? "Bem-vindo de volta!" : "Digite /ajuda no chat para ver os comandos.";
            return GroupManager.isCoop ? text + " Co-op: todos no mesmo grupo." : text;
        }

        void UpdateLoading()
        {
            if (loader.isRunning || joinPending)
            {
                waited = 0f;
                return;
            }
            bool ready = Game.localPlayer != null && Game.world != null && Game.world.isReady;
            if (ready && !hosting && Game.localPlayer.motor != null && Game.localPlayer.motor.isPlaced) placedLocally = true;
            if (ready && placedLocally)
            {
                if (!IsCalm()) return;
                EnterGame();
                return;
            }
            if (ready)
            {
                if (readySince < 0f) readySince = Time.realtimeSinceStartup;
                else if (Time.realtimeSinceStartup - readySince > (hosting ? placementTimeout : guestPatience))
                {
                    Debug.LogWarning("[Sessão] O servidor não confirmou o posicionamento do jogador; entrando assim mesmo.");
                    EnterGame();
                    return;
                }
            }
            waited += Mathf.Min(Time.unscaledDeltaTime, longestStep);
            if (waited <= startTimeout) return;
            pendingMessage = state == SessionState.Starting ? "Falha ao iniciar: o mundo demorou demais para carregar." : "Falha ao conectar: o host não enviou o mundo a tempo.";
            Leave();
        }

        bool IsCalm()
        {
            calmClock += Mathf.Min(Time.unscaledDeltaTime, longestStep);
            longestEntry = Mathf.Max(longestEntry, Time.unscaledDeltaTime);
            calmFrames = Time.unscaledDeltaTime < calmStep ? calmFrames + 1 : 0;
            if (calmClock > calmPatience) return true;
            bool stocked = !hosting || GroundLoot.instance == null || GroundLoot.instance.isPopulated;
            return stocked && calmFrames >= calmTarget;
        }

        void EnterGame()
        {
            Debug.Log("[Sessão] Dentro do mundo; acomodação de " + Mathf.RoundToInt(calmClock * 1000f) + " ms, maior quadro " + Mathf.RoundToInt(longestEntry * 1000f) + " ms.");
            readySince = -1f;
            SetState(SessionState.InGame);
            if (!hosting)
            {
                Status("Conectado.");
                return;
            }
            Status("Hospedando \"" + config.worldName + "\".");
            GameEvents.Notify("Mundo aberto: ele aparece em \"Entrar\" para quem está na sua rede.", UiTheme.accent);
        }

        void FinishSession()
        {
            if (state == SessionState.Menu) return;
            string message = pendingMessage;
            if (string.IsNullOrEmpty(message)) message = leaveRequested ? (hosting ? "Mundo salvo. Você saiu da partida." : "Desconectado.") : "Conexão perdida.";
            ReturnToMenu(message);
        }

        void ReturnToMenu(string message)
        {
            SetState(SessionState.Menu);
            ResetSessionFlags();
            hosting = false;
            UiFocus.typing = false;
            UiFocus.SetInGame(false);
            Game.localPlayer = null;
            Game.players.Clear();
            Game.world = null;
            Game.groups = null;
            Game.chat = null;
            if (Game.save != null) Game.save.EndSession();
            GameEvents.RaiseSessionEnded();
            if (!string.IsNullOrEmpty(message)) Status(message);
            if (refusedVersion != null && !quitting) UpdateManager.OfferFor(refusedVersion);
            refusedVersion = null;
            if (!quitting) backdropPending = true;
        }

        void ResetSessionFlags()
        {
            leaveRequested = false;
            wasConnected = false;
            worldContentReady = false;
            placedLocally = false;
            readySince = -1f;
            calmClock = longestEntry = 0f;
            calmFrames = 0;
            worldSpawnDelay = 0;
            pendingMessage = null;
            asking = false;
            silent = false;
            early = false;
            joinAfter = 0f;
            askRounds = 0;
            hasTicket = false;
            joinPending = false;
            choices = null;
            namesByClient.Clear();
            tagsByClient.Clear();
            identifiedPlayers.Clear();
            approvedPending.Clear();
            goneBeforeEntry.Clear();
            emptyClients.Clear();
            pendingPlayers.Clear();
        }

        void SetState(SessionState next)
        {
            if (state == next) return;
            state = next;
            waited = 0f;
            stateChanged?.Invoke(next);
        }

        void Status(string message)
        {
            lastStatus = message;
            Debug.Log("[Sessão] " + message);
            GameEvents.RaiseConnectionStatus(message);
        }

        void GenerateBackdrop()
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null || Game.terrain == null || Game.data == null) return;
            MapDefinition map = Game.data.Map(0);
            if (map == null) return;
            loader.Begin(new LoadRequest { ticket = new WorldTicket { seed = backdropSeed, worldGeneration = SaveMigration.adaptedGeneration }, map = map }, fine =>
            {
                if (fine && Game.dayNight != null) Game.dayNight.Refresh();
            });
        }

        void UpdateMenuCamera(float deltaTime)
        {
            if (menuCamera == null) return;
            bool show = Game.localPlayer == null;
            bool render = show && !loader.isOpening && state != SessionState.Starting && state != SessionState.Connecting;
            if (menuCamera.enabled != render) menuCamera.enabled = render;
            if (menuListener != null && menuListener.enabled != show) menuListener.enabled = show;
            if (!show) menuStage.Rest();
            else if (orbitMenuCamera) menuStage.Drive(menuCamera, deltaTime);
        }

        static float FacingIsland(Vector3 point)
        {
            var toCenter = new Vector3(-point.x, 0f, -point.z);
            return toCenter.sqrMagnitude > 0.01f ? Mathf.Atan2(toCenter.x, toCenter.z) * Mathf.Rad2Deg : 0f;
        }

        void Subscribe()
        {
            if (manager == null)
            {
                Debug.LogError("[Sessão] NetworkManager não encontrado no mesmo objeto do SessionManager.");
                return;
            }
            if (subscribed) return;
            subscribed = true;
            manager.OnClientConnectedCallback += HandleClientConnected;
            manager.OnClientDisconnectCallback += HandleClientDisconnected;
            manager.OnServerStopped += HandleServerStopped;
            manager.OnClientStopped += HandleClientStopped;
            manager.OnTransportFailure += HandleTransportFailure;
            manager.OnPreShutdown += HandlePreShutdown;
            manager.ConnectionApprovalCallback = ApproveConnection;
        }

        void Unsubscribe()
        {
            if (!subscribed || manager == null) return;
            subscribed = false;
            manager.OnClientConnectedCallback -= HandleClientConnected;
            manager.OnClientDisconnectCallback -= HandleClientDisconnected;
            manager.OnServerStopped -= HandleServerStopped;
            manager.OnClientStopped -= HandleClientStopped;
            manager.OnTransportFailure -= HandleTransportFailure;
            manager.OnPreShutdown -= HandlePreShutdown;
            manager.ConnectionApprovalCallback = null;
        }

        void OnQuitting()
        {
            quitting = true;
        }

        void DropEmptyClients()
        {
            if (emptyClients.Count == 0) return;
            for (int i = emptyClients.Count - 1; i >= 0; i--)
            {
                ulong clientId = emptyClients[i];
                emptyClients.RemoveAt(i);
                if (manager == null || !manager.IsServer || manager.ShutdownInProgress || !manager.ConnectedClients.ContainsKey(clientId)) continue;
                Debug.Log("[Sessão] O cliente " + clientId + " desistiu antes de entrar; o corpo vazio dele foi retirado.");
                manager.DisconnectClient(clientId);
            }
        }

        void HandleClientConnected(ulong clientId)
        {
            if (manager.IsServer)
            {
                approvedPending.Remove(clientId);
                if (goneBeforeEntry.Remove(clientId)) emptyClients.Add(clientId);
                if (clientId != NetworkManager.ServerClientId) Debug.Log("[Sessão] Cliente " + clientId + " conectado.");
                return;
            }
            if (clientId != manager.LocalClientId) return;
            wasConnected = true;
            RecentServers.Remember(joinAddress);
            Status("Conectado! Carregando o mundo...");
        }

        void HandleClientDisconnected(ulong clientId)
        {
            if (manager.IsServer)
            {
                if (approvedPending.Remove(clientId)) goneBeforeEntry.Add(clientId);
                if (clientId == NetworkManager.ServerClientId) return;
                if (namesByClient.TryGetValue(clientId, out string name)) namesByClient.Remove(clientId);
                tagsByClient.Remove(clientId);
                for (int i = pendingPlayers.Count - 1; i >= 0; i--)
                {
                    PlayerAgent player = pendingPlayers[i].player;
                    if (player == null || player.OwnerClientId == clientId) pendingPlayers.RemoveAt(i);
                }
                identifiedPlayers.RemoveWhere(agent => agent == null || agent.OwnerClientId == clientId);
                if (Game.save != null) Game.save.PruneTracked();
                bool announce = !manager.ShutdownInProgress && state == SessionState.InGame && !string.IsNullOrEmpty(name) && Game.chat != null;
                if (announce) Game.chat.ServerAnnounce(name + " saiu do jogo.");
                Debug.Log("[Sessão] Cliente " + clientId + " desconectado" + (string.IsNullOrEmpty(name) ? "." : " (" + name + ")."));
                return;
            }
            if (asking && !leaveRequested && WorldTicket.TryRead(NetText.StripReasonMarker(manager.DisconnectReason), out invitation))
            {
                hasTicket = true;
                return;
            }
            if (asking && !leaveRequested && NetText.StripReasonMarker(manager.DisconnectReason) == waitMark)
            {
                early = true;
                return;
            }
            if (string.IsNullOrEmpty(pendingMessage)) pendingMessage = DescribeDisconnect(manager.DisconnectReason);
        }

        void HandleServerStopped(bool wasClient)
        {
            FinishSession();
        }

        void HandleClientStopped(bool wasHost)
        {
            if (asking && hasTicket && !leaveRequested && !quitting)
            {
                asking = false;
                LoadInvitation();
                return;
            }
            if (asking && early && !leaveRequested && !quitting)
            {
                early = false;
                pendingMessage = null;
                joinPending = true;
                joinAfter = Time.unscaledTime + waitPause;
                Status("O host está terminando de abrir o mundo...");
                return;
            }
            if (asking && silent && !leaveRequested && !quitting && askRounds < askLimit - 1)
            {
                askRounds++;
                silent = false;
                pendingMessage = null;
                joinPending = true;
                Status("Ninguém respondeu ainda. O host pode estar abrindo o mundo; tentando de novo...");
                return;
            }
            FinishSession();
        }

        void HandleTransportFailure()
        {
            if (!string.IsNullOrEmpty(pendingMessage)) return;
            pendingMessage = manager != null && manager.IsServer ? "Falha na rede do host; a partida foi encerrada." : "Falha na rede: conexão perdida.";
        }

        void HandlePreShutdown()
        {
            if (manager != null && manager.IsServer && Game.save != null) Game.save.SaveOnShutdown();
        }

        void ApproveConnection(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
        {
            response.Pending = false;
            response.CreatePlayerObject = true;
            if (request.ClientNetworkId == NetworkManager.ServerClientId)
            {
                response.Approved = true;
                return;
            }
            string rejection = Rejection(request.Payload, request.ClientNetworkId, out string tag, out bool asks);
            if (rejection == null)
            {
                response.Approved = true;
                approvedPending.Add(request.ClientNetworkId);
                tagsByClient[request.ClientNetworkId] = tag;
                return;
            }
            response.Approved = false;
            response.CreatePlayerObject = false;
            response.Reason = NetText.reasonMarker + rejection;
            if (asks)
            {
                Debug.Log("[Sessão] O cliente " + request.ClientNetworkId + " perguntou qual é o mundo.");
                return;
            }
            Debug.Log("[Sessão] Conexão recusada (cliente " + request.ClientNetworkId + "): " + rejection);
        }

        void DropLostConnection(ulong newcomer, string tag)
        {
            ulong lost = NetworkManager.ServerClientId;
            foreach (KeyValuePair<ulong, string> pair in tagsByClient)
            {
                if (pair.Key != newcomer && pair.Value == tag) lost = pair.Key;
            }
            if (lost == NetworkManager.ServerClientId) return;
            Debug.Log("[Sessão] O cliente " + lost + " voltou depois de uma queda; a conexão antiga foi encerrada.");
            approvedPending.Remove(lost);
            tagsByClient.Remove(lost);
            manager.DisconnectClient(lost);
        }

        string Rejection(byte[] payload, ulong newcomer, out string tag, out bool asks)
        {
            if (!ParsePayload(payload, out string version, out tag, out asks)) return "cliente incompatível com este host.";
            string hostVersion = Version();
            if (version != hostVersion) return "versão diferente do host (host " + hostVersion + ", você " + version + "). Usem a mesma versão do jogo.";
            if (state == SessionState.Leaving || manager.ShutdownInProgress) return "o host está fechando o mundo.";
            if (tag.Length != connectionTagLength) return "cliente incompatível com este host.";
            if (!asks) DropLostConnection(newcomer, tag);
            int limit = Mathf.Max(1, maxPlayers);
            bool returning = asks && tagsByClient.ContainsValue(tag);
            if (!returning && manager.ConnectedClientsIds.Count + approvedPending.Count >= limit) return "servidor cheio (" + limit + " jogadores).";
            if (!asks) return null;
            return Game.world != null && Game.world.isReady ? Game.world.ticket.Write() : waitMark;
        }

        string DescribeDisconnect(string reason)
        {
            if (leaveRequested) return "Desconectado.";
            string custom = NetText.StripReasonMarker(reason);
            if (!string.IsNullOrEmpty(custom))
            {
                Match host = Regex.Match(custom, "\\(host ([0-9.-]+), você");
                if (host.Success) refusedVersion = host.Groups[1].Value;
                string sentence = char.ToUpperInvariant(custom[0]) + custom.Substring(1);
                return wasConnected ? sentence : "Falha ao conectar: " + custom;
            }
            string text = reason ?? string.Empty;
            if (text.IndexOf("shutting down", StringComparison.OrdinalIgnoreCase) >= 0) return "O host fechou o mundo.";
            bool refused = text.IndexOf("disconnected by server", StringComparison.OrdinalIgnoreCase) >= 0;
            if (wasConnected) return refused ? "Você foi desconectado pelo host." : "Conexão perdida.";
            if (refused) return "Falha ao conectar: o host recusou a conexão (versões diferentes do jogo?).";
            silent = true;
            return "Falha ao conectar: ninguém respondeu. Confira o IP, a porta " + joinPort + " e se o mundo já terminou de abrir.";
        }

        static string Version() => protocolVersion + "-" + Application.version;

        static byte[] BuildPayload(string address, ushort port, bool asks)
        {
            string text = payloadTag + "|" + Version() + "|" + PlayerIdentity.ConnectionTag(address, port) + "|" + (asks ? askMark : string.Empty) + "|" + NetText.CleanPlayerName(GameSettings.playerName);
            return Encoding.UTF8.GetBytes(text);
        }

        static bool ParsePayload(byte[] payload, out string version, out string tag, out bool asks)
        {
            asks = false;
            version = string.Empty;
            tag = string.Empty;
            if (payload == null || payload.Length == 0 || payload.Length > maxPayloadBytes) return false;
            string text;
            try
            {
                text = Encoding.UTF8.GetString(payload);
            }
            catch (ArgumentException)
            {
                return false;
            }
            string[] parts = text.Split(new[] { '|' }, 5);
            if (parts.Length < 3 || parts[0] != payloadTag) return false;
            version = parts[1];
            if (parts.Length < 5) return true;
            tag = parts[2];
            asks = parts[3] == askMark;
            return true;
        }
    }
}
