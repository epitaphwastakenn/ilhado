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
        const int maxPayloadBytes = 512;

        public ushort port = GameSettings.defaultPort;
        public GameObject worldStatePrefab;
        public Camera menuCamera;
        public int backdropSeed = 1337;
        public int maxPlayers = 8;
        public int connectTimeoutMs = 1000;
        public int maxConnectAttempts = 12;
        [NonSerialized] public int disconnectTimeoutMs = 60000;
        public float startTimeout = 90f;
        public float placementTimeout = 8f;
        public bool orbitMenuCamera = true;
        public float menuOrbitSpeed = 2.5f;

        readonly Dictionary<ulong, string> namesByClient = new Dictionary<ulong, string>();
        readonly Dictionary<ulong, string> requestedNames = new Dictionary<ulong, string>();
        readonly HashSet<PlayerAgent> identifiedPlayers = new HashSet<PlayerAgent>();
        readonly HashSet<ulong> approvedPending = new HashSet<ulong>();
        readonly List<PlayerAgent> pendingPlayers = new List<PlayerAgent>();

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
        float stateSince;
        float readySince = -1f;
        float menuAngle = 35f;
        string pendingMessage;
        string refusedVersion;

        public SessionState state { get; private set; } = SessionState.Menu;
        public WorldConfig config { get; private set; }
        public bool isLoadedWorld { get; private set; }
        public string lastStatus { get; private set; } = string.Empty;
        public bool isHosting => hosting && manager != null && manager.IsHost;
        public bool isWorldContentReady => worldContentReady;
        public LanDiscovery discovery { get; private set; }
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
            Subscribe();
            discovery = gameObject.AddComponent<LanDiscovery>();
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
            float now = Time.unscaledTime;
            if (backdropPending && state == SessionState.Menu && !quitting)
            {
                backdropPending = false;
                GenerateBackdrop();
            }
            if (state == SessionState.Starting && worldSpawnDelay > 0)
            {
                worldSpawnDelay--;
                if (worldSpawnDelay == 0) SpawnWorldState();
            }
            if (state == SessionState.Starting || state == SessionState.Connecting) UpdateLoading(now);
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
            PrepareTransport(target, port, null);
            PrepareConfig();
            SetState(SessionState.Connecting);
            Status("Conectando a " + target + ":" + port + "...");
            bool started;
            try
            {
                started = manager.StartClient();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                started = false;
            }
            if (started) return true;
            SetState(SessionState.Menu);
            pendingMessage = null;
            Status("Falha ao conectar: endereço inválido (" + target + ").");
            return false;
        }

        public void Leave()
        {
            if (state == SessionState.Menu || state == SessionState.Leaving) return;
            leaveRequested = true;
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

        public void OnPlayerIdentified(PlayerAgent player)
        {
            if (player == null || manager == null || !manager.IsServer || !player.IsSpawned || state == SessionState.Leaving) return;
            if (!identifiedPlayers.Add(player)) return;
            namesByClient[player.OwnerClientId] = player.displayName;
            if (!worldContentReady)
            {
                if (!pendingPlayers.Contains(player)) pendingPlayers.Add(player);
                return;
            }
            PlacePlayer(player);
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
            if (atBed && !usedBed && Game.chat != null) Game.chat.ServerNotify(player.OwnerClientId, "Você não tem cama (ou ela foi destruída). Renascendo na praia.", UiTheme.accent);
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
            if (state == SessionState.Connecting) Status("Gerando o mundo...");
        }

        public void OnWorldContentReady(WorldState world)
        {
            if (manager == null || !manager.IsServer) return;
            worldContentReady = true;
            for (int i = 0; i < pendingPlayers.Count; i++)
            {
                PlayerAgent player = pendingPlayers[i];
                if (player != null && player.IsSpawned) PlacePlayer(player);
            }
            pendingPlayers.Clear();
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
            PrepareTransport("127.0.0.1", port, System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-loopback") >= 0 ? "127.0.0.1" : "0.0.0.0");
            PrepareConfig();
            SetState(SessionState.Starting);
            Status("Gerando o mundo...");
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
                return true;
            }
            hosting = false;
            SetState(SessionState.Menu);
            pendingMessage = null;
            if (Game.save != null) Game.save.EndSession();
            Status("Falha ao hospedar: a porta " + port + " pode estar em uso (outro Ilhado aberto?).");
            return false;
        }

        void PrepareTransport(string address, ushort targetPort, string listenAddress)
        {
            transport.SetConnectionData(true, address, targetPort, listenAddress);
            transport.ConnectTimeoutMS = Mathf.Max(250, connectTimeoutMs);
            transport.MaxConnectAttempts = Mathf.Max(1, maxConnectAttempts);
            transport.DisconnectTimeoutMS = Mathf.Max(5000, disconnectTimeoutMs);
            transport.MaxPacketQueueSize = Mathf.Max(transport.MaxPacketQueueSize, 512);
        }

        void PrepareConfig()
        {
            NetworkConfig networkConfig = manager.NetworkConfig;
            if (networkConfig != null)
            {
                networkConfig.ConnectionApproval = true;
                networkConfig.ConnectionData = BuildPayload();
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
                Game.chat.ServerAnnounce(restored ? name + " voltou." : name + " chegou na ilha.");
                Game.chat.ServerNotify(clientId, WelcomeText(restored), UiTheme.accent);
                if (requestedNames.TryGetValue(clientId, out string requested) && !NetText.SameName(requested, name)) Game.chat.ServerNotify(clientId, "Já tinha alguém chamado \"" + requested + "\" aqui, então você entrou como \"" + name + "\". Use um nome único em Personagem para não misturar o progresso.", UiTheme.bad);
            }
            if (Game.world != null) Game.world.ServerNotifyPlaced(clientId);
            Debug.Log("[Sessão] " + name + (restored ? " restaurado do save." : " entrou como novo sobrevivente."));
        }

        string WelcomeText(bool restored)
        {
            WorldState world = Game.world;
            int day = world != null ? world.day.Value : 1;
            bool pvp = world != null ? world.pvp.Value : config.pvp;
            return (restored ? "Bem-vindo de volta a " : "Bem-vindo a ") + config.worldName + "! Dia " + day + " · PvP " + (pvp ? "ligado" : "desligado") + (GroupManager.isCoop ? " · Co-op: todos no mesmo grupo" : string.Empty) + ". Digite /ajuda no chat para ver os comandos.";
        }

        void UpdateLoading(float now)
        {
            bool ready = Game.localPlayer != null && Game.world != null && Game.world.isReady;
            if (ready && placedLocally)
            {
                EnterGame();
                return;
            }
            if (ready)
            {
                if (readySince < 0f) readySince = Time.realtimeSinceStartup;
                else if (Time.realtimeSinceStartup - readySince > placementTimeout)
                {
                    Debug.LogWarning("[Sessão] O servidor não confirmou o posicionamento do jogador; entrando assim mesmo.");
                    EnterGame();
                    return;
                }
            }
            if (now - stateSince <= startTimeout) return;
            pendingMessage = state == SessionState.Starting ? "Falha ao iniciar: o mundo demorou demais para carregar." : "Falha ao conectar: o host não enviou o mundo a tempo.";
            Leave();
        }

        void EnterGame()
        {
            readySince = -1f;
            SetState(SessionState.InGame);
            if (!hosting)
            {
                Status("Conectado.");
                return;
            }
            string[] addresses = LocalAddresses();
            string address = addresses.Length > 0 ? addresses[0] : "127.0.0.1";
            Status("Hospedando \"" + config.worldName + "\".");
            string hint = NetAddresses.IsRadmin(address) ? string.Empty : " Ligue o Radmin VPN para jogar com amigos de fora.";
            GameEvents.Notify("Mundo aberto! Ele já aparece em \"Entrar\" para quem está na mesma rede (ou pelo IP " + address + ")." + hint, UiTheme.accent);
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
            worldSpawnDelay = 0;
            pendingMessage = null;
            namesByClient.Clear();
            requestedNames.Clear();
            identifiedPlayers.Clear();
            approvedPending.Clear();
            pendingPlayers.Clear();
        }

        void SetState(SessionState next)
        {
            if (state == next) return;
            state = next;
            stateSince = Time.unscaledTime;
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
            try
            {
                Game.terrain.GenerateWorld(map, backdropSeed);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }

        void UpdateMenuCamera(float deltaTime)
        {
            if (menuCamera == null) return;
            bool show = Game.localPlayer == null;
            if (menuCamera.enabled != show) menuCamera.enabled = show;
            if (menuListener != null && menuListener.enabled != show) menuListener.enabled = show;
            if (!show || !orbitMenuCamera) return;
            menuAngle = Mathf.Repeat(menuAngle + menuOrbitSpeed * deltaTime, 360f);
            MapDefinition map = Game.terrain != null && Game.terrain.isGenerated ? Game.terrain.map : null;
            float radius = map != null ? map.islandRadius * 1.25f : 160f;
            float height = map != null ? Mathf.Max(28f, map.maxHeight * 2.6f) : 55f;
            float focus = map != null ? map.maxHeight * 0.3f : 5f;
            float radians = menuAngle * Mathf.Deg2Rad;
            var position = new Vector3(Mathf.Sin(radians) * radius, height, Mathf.Cos(radians) * radius);
            menuCamera.transform.SetPositionAndRotation(position, Quaternion.LookRotation(new Vector3(0f, focus, 0f) - position, Vector3.up));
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

        void HandleClientConnected(ulong clientId)
        {
            if (manager.IsServer)
            {
                approvedPending.Remove(clientId);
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
                approvedPending.Remove(clientId);
                if (clientId == NetworkManager.ServerClientId) return;
                if (namesByClient.TryGetValue(clientId, out string name)) namesByClient.Remove(clientId);
                requestedNames.Remove(clientId);
                for (int i = pendingPlayers.Count - 1; i >= 0; i--)
                {
                    PlayerAgent player = pendingPlayers[i];
                    if (player == null || player.OwnerClientId == clientId) pendingPlayers.RemoveAt(i);
                }
                identifiedPlayers.RemoveWhere(agent => agent == null || agent.OwnerClientId == clientId);
                if (Game.save != null) Game.save.PruneTracked();
                bool announce = !manager.ShutdownInProgress && state == SessionState.InGame && !string.IsNullOrEmpty(name) && Game.chat != null;
                if (announce) Game.chat.ServerAnnounce(name + " saiu do jogo.");
                Debug.Log("[Sessão] Cliente " + clientId + " desconectado" + (string.IsNullOrEmpty(name) ? "." : " (" + name + ")."));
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
            string rejection = Rejection(request.Payload, out string requestedName);
            if (rejection == null)
            {
                response.Approved = true;
                approvedPending.Add(request.ClientNetworkId);
                requestedNames[request.ClientNetworkId] = requestedName;
                DropLostConnection(request.ClientNetworkId, requestedName);
                return;
            }
            response.Approved = false;
            response.CreatePlayerObject = false;
            response.Reason = NetText.reasonMarker + rejection;
            Debug.Log("[Sessão] Conexão recusada (cliente " + request.ClientNetworkId + "): " + rejection);
        }

        void DropLostConnection(ulong newcomer, string playerName)
        {
            string address = AddressOf(newcomer);
            if (address.Length == 0) return;
            for (int i = Game.players.Count - 1; i >= 0; i--)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || player.OwnerClientId == NetworkManager.ServerClientId || player.OwnerClientId == newcomer) continue;
                if (!string.Equals(player.displayName, playerName, System.StringComparison.OrdinalIgnoreCase) || AddressOf(player.OwnerClientId) != address) continue;
                Debug.Log("[Sessão] " + playerName + " voltou depois de uma queda; a conexão antiga foi encerrada.");
                manager.DisconnectClient(player.OwnerClientId);
            }
        }

        string AddressOf(ulong clientId)
        {
            string endpoint = transport.GetEndpoint(clientId).ToString();
            int colon = endpoint.LastIndexOf(':');
            return colon > 0 ? endpoint.Substring(0, colon) : string.Empty;
        }

        string Rejection(byte[] payload, out string requestedName)
        {
            if (!ParsePayload(payload, out string version, out requestedName)) return "cliente incompatível com este host.";
            string hostVersion = Version();
            if (version != hostVersion) return "versão diferente do host (host " + hostVersion + ", você " + version + "). Usem a mesma versão do jogo.";
            if (state == SessionState.Leaving || manager.ShutdownInProgress) return "o host está fechando o mundo.";
            int limit = Mathf.Max(1, maxPlayers);
            if (manager.ConnectedClientsIds.Count + approvedPending.Count >= limit) return "servidor cheio (" + limit + " jogadores).";
            return null;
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
            return "Falha ao conectar: o host não respondeu. Confira se o mundo está aberto, o IP, a porta " + joinPort + " e se o Radmin VPN está ligado nos dois PCs.";
        }

        static string Version() => protocolVersion + "-" + Application.version;

        static byte[] BuildPayload()
        {
            string text = payloadTag + "|" + Version() + "|" + NetText.CleanPlayerName(GameSettings.playerName);
            return Encoding.UTF8.GetBytes(text);
        }

        static bool ParsePayload(byte[] payload, out string version, out string name)
        {
            version = string.Empty;
            name = string.Empty;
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
            string[] parts = text.Split(new[] { '|' }, 3);
            if (parts.Length < 3 || parts[0] != payloadTag) return false;
            version = parts[1];
            name = NetText.CleanPlayerName(parts[2]);
            return true;
        }
    }
}
