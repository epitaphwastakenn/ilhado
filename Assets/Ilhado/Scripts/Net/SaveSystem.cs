using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(-140)]
    public partial class SaveSystem : MonoBehaviour
    {
        const string extension = ".json";
        const string backupSuffix = ".bak";
        const string tempSuffix = ".tmp";
        const int maxFileStemLength = 48;

        public float autosaveInterval = 300f;
        public float playerSnapshotInterval = 15f;
        public float backupMinimumAge = 30f;
        public bool prettyPrint = true;

        static readonly char[] invalidFileCharacters = { '<', '>', ':', '"', '/', '\\', '|', '?', '*', '.' };
        static readonly char[] pathCharacters = { '/', '\\', ':' };
        static readonly string[] reservedNames = { "CON", "PRN", "AUX", "NUL", "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9", "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9" };

        readonly Dictionary<string, PlayerSave> records = new Dictionary<string, PlayerSave>(StringComparer.OrdinalIgnoreCase);
        readonly List<PlayerAgent> tracked = new List<PlayerAgent>();
        readonly List<StructureSave> carriedStructures = new List<StructureSave>();

        WorldSave loaded;
        WorldSave lastWritten;
        WorldSave writingSave;
        string writingPath;
        Task<string> writing;
        string fileStem;
        string worldName;
        long createdTicks;
        float playSecondsBase;
        float sessionStartTime;
        float nextAutosave;
        float nextSnapshot;
        int snapshotsLeft;
        bool sessionActive;
        bool contentRestored;
        int worldGeneration;
        string importedFrom;
        int importedCount;

        public string savesFolder { get; private set; }
        public WorldSave current => loaded;
        public bool hasLoadedWorld => loaded != null;
        public bool sessionRunning => sessionActive;
        public bool contentReady => contentRestored;
        public string currentWorldName => worldName;
        public DateTime lastSaveTime { get; private set; }
        public string lastError { get; private set; }

        public event Action<WorldSave> capturing;
        public event Action<WorldSave> restored;
        public event Action<string> worldSaved;

        void Awake()
        {
            Game.save = this;
            bool autopilot = SaveFolders.isAutopilot;
            savesFolder = SaveFolders.Worlds(autopilot);
            if (!autopilot || SaveFolders.overrideFolder != null) importedCount = SaveFolders.ImportOldWorlds(savesFolder);
        }

        void Start()
        {
            if (importedCount > 0) GameEvents.Notify(importedCount == 1 ? "Um mundo da versão anterior foi trazido para esta. O original continua guardado." : importedCount + " mundos de versões anteriores foram trazidos para esta. Os originais continuam guardados.", UiTheme.good);
        }

        void OnDestroy()
        {
            FinishWrite(false);
            if (Game.save == this) Game.save = null;
        }

        void Update()
        {
            if (writing != null && writing.IsCompleted) FinishWrite(true);
            if (!sessionActive || !contentRestored || !Game.isServer) return;
            float now = Time.unscaledTime;
            if (playerSnapshotInterval > 0f && now >= nextSnapshot)
            {
                nextSnapshot = now + playerSnapshotInterval;
                snapshotsLeft = tracked.Count;
            }
            if (snapshotsLeft > 0) SnapshotAt(--snapshotsLeft);
            if (autosaveInterval > 0f && now >= nextAutosave)
            {
                nextAutosave = now + autosaveInterval;
                WriteInBackground();
            }
        }

        public WorldSummary[] ListWorlds()
        {
            var summaries = new List<WorldSummary>();
            if (string.IsNullOrEmpty(savesFolder) || !Directory.Exists(savesFolder)) return summaries.ToArray();
            var stems = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                foreach (string file in Directory.GetFiles(savesFolder))
                {
                    string name = Path.GetFileName(file);
                    if (name.EndsWith(extension, StringComparison.OrdinalIgnoreCase)) stems.Add(name.Substring(0, name.Length - extension.Length));
                    else if (name.EndsWith(extension + backupSuffix, StringComparison.OrdinalIgnoreCase)) stems.Add(name.Substring(0, name.Length - extension.Length - backupSuffix.Length));
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Save] Não deu para listar os mundos: " + exception.Message);
            }
            foreach (string stem in stems)
            {
                if (stem.Length == 0) continue;
                string path = MainPath(stem);
                bool fromBackup = false;
                WorldSave save = Parse(path);
                if (save == null)
                {
                    save = Parse(path + backupSuffix);
                    fromBackup = save != null;
                }
                if (save != null) summaries.Add(Summarize(save, stem, path, fromBackup));
            }
            summaries.Sort((a, b) => b.lastPlayed.CompareTo(a.lastPlayed));
            return summaries.ToArray();
        }

        public bool Exists(string name)
        {
            string path = MainPath(ResolveStem(name));
            return File.Exists(path) || File.Exists(path + backupSuffix);
        }

        public void Delete(string name)
        {
            string stem = ResolveStem(name);
            if (sessionActive && string.Equals(stem, fileStem, StringComparison.OrdinalIgnoreCase))
            {
                Debug.LogWarning("[Save] O mundo em uso não pode ser apagado: " + name);
                return;
            }
            string path = MainPath(stem);
            TryDelete(path);
            TryDelete(path + backupSuffix);
            TryDelete(path + tempSuffix);
            DeleteCopies(stem);
            Debug.Log("[Save] Mundo apagado: " + stem);
        }

        public string UniqueWorldName(string name)
        {
            string clean = WorldConfig.CleanName(name);
            if (!Exists(clean)) return clean;
            for (int index = 2; index < 1000; index++)
            {
                string suffix = " (" + index + ")";
                int room = WorldConfig.maxWorldNameLength - suffix.Length;
                string head = clean.Length > room ? clean.Substring(0, Mathf.Max(1, room)).TrimEnd() : clean;
                string candidate = head + suffix;
                if (!Exists(candidate)) return candidate;
            }
            return clean;
        }

        public void BeginNewWorld(WorldConfig config)
        {
            ResetSession();
            WorldConfig clean = config.Sanitized();
            worldName = clean.worldName;
            fileStem = FileStem(clean.worldName);
            createdTicks = DateTime.Now.Ticks;
            worldGeneration = clean.worldGeneration;
            importedFrom = string.Empty;
            worldKey = PlayerIdentity.NewWorldKey();
            playSecondsBase = 0f;
            sessionStartTime = Time.unscaledTime;
            sessionActive = true;
        }

        public bool LoadInto(string name, out WorldConfig config)
        {
            config = WorldConfig.Default();
            string stem = ResolveStem(name);
            string path = MainPath(stem);
            WorldSave save = Parse(path);
            bool fromBackup = false;
            if (save == null)
            {
                save = Parse(path + backupSuffix);
                fromBackup = save != null;
            }
            if (save == null)
            {
                lastError = "Arquivo do mundo ausente ou corrompido.";
                Debug.LogWarning("[Save] Não deu para carregar o mundo \"" + name + "\" (" + path + ").");
                return false;
            }
            if (SaveMigration.IsNewer(save))
            {
                lastError = "Esse mundo foi salvo por uma versão mais nova do Ilhado" + (save.gameVersion.Length > 0 ? " (" + save.gameVersion + ")" : string.Empty) + ". Atualize o jogo para continuar nele.";
                Debug.LogWarning("[Save] " + lastError);
                return false;
            }
            if (!SaveMigration.IsOlder(save) && save.mapRevision < MapRevision.current && save.worldGeneration == SaveMigration.currentGeneration && ResolveMapIndex(save) == CavernMap.index && !SaveMigration.KeepCopy(fromBackup ? path + backupSuffix : path, savesFolder, stem, save.saveFormat, out string oldError)) Debug.LogWarning("[Save] Cópia do mundo antes do Abismo novo falhou: " + oldError);
            if (SaveMigration.IsOlder(save))
            {
                int format = save.saveFormat;
                if (!SaveMigration.KeepCopy(fromBackup ? path + backupSuffix : path, savesFolder, stem, format, out string copyError))
                {
                    lastError = "Não deu para guardar uma cópia do mundo antes de convertê-lo (" + copyError + ").";
                    Debug.LogWarning("[Save] " + lastError);
                    return false;
                }
                SaveMigration.Upgrade(save);
                Debug.Log("[Save] Mundo \"" + name + "\" convertido do formato " + format + " para o " + save.saveFormat + "; a cópia original ficou em " + SaveMigration.copiesFolder + ".");
            }
            ResetSession();
            worldGeneration = save.worldGeneration;
            importedFrom = save.importedFrom;
            worldKey = string.IsNullOrEmpty(save.worldKey) ? PlayerIdentity.NewWorldKey() : save.worldKey;
            loaded = save;
            fileStem = stem;
            worldName = WorldConfig.CleanName(DisplayName(save, stem));
            createdTicks = save.createdTicks > 0 ? save.createdTicks : DateTime.Now.Ticks;
            playSecondsBase = Mathf.Max(0f, save.playSeconds);
            sessionStartTime = Time.unscaledTime;
            foreach (PlayerSave player in save.players) records[player.name] = player;
            config = new WorldConfig { worldName = worldName, mapIndex = ResolveMapIndex(save), seed = save.seed, pvp = save.pvp, coop = save.coop, dayLength = save.dayLength, nightLength = save.nightLength, bossIntervalDays = save.bossIntervalDays, worldGeneration = Mathf.Max(SaveMigration.adaptedGeneration, save.worldGeneration) }.Sanitized();
            sessionActive = true;
            if (fromBackup)
            {
                Debug.LogWarning("[Save] Save principal de \"" + worldName + "\" corrompido; usando o backup.");
                GameEvents.Notify("O save principal estava corrompido; carregamos o backup.", UiTheme.accent);
            }
            Debug.Log("[Save] Mundo \"" + worldName + "\" carregado: dia " + save.day + ", " + save.players.Count + " jogadores, " + save.structures.Count + " construções.");
            return true;
        }

        public void SaveWorld()
        {
            if (!Game.isServer || Write()) return;
            GameEvents.Notify("Falha ao salvar o mundo: " + (string.IsNullOrEmpty(lastError) ? "erro desconhecido." : lastError), UiTheme.bad);
        }

        public bool SaveSilently() => Game.isServer && Write();

        public void SaveOnShutdown()
        {
            if (Game.isServer && sessionActive && contentRestored) Write();
        }

        public void EndSession() => ResetSession();

        public void CapturePlayer(PlayerAgent player)
        {
            if (!sessionActive || player == null || !Game.isServer || !IsTracked(player)) return;
            string name = player.displayName;
            if (string.IsNullOrEmpty(name)) return;
            records.TryGetValue(name, out PlayerSave previous);
            PlayerSave record = BuildRecord(player, name, previous);
            record.profileKey = ProfileKeyFor(player, previous);
            records[name] = record;
        }

        public bool RestorePlayer(PlayerAgent player)
        {
            if (!Game.isServer || player == null) return false;
            string name = player.displayName;
            if (string.IsNullOrEmpty(name) || IsTracked(player)) return false;
            if (NameTakenByOther(player, name))
            {
                Debug.LogWarning("[Save] Já existe outro jogador ativo chamado \"" + name + "\"; o save dele não será aplicado.");
                return false;
            }
            tracked.Add(player);
            PlayerSave save = null;
            bool applied = sessionActive && records.TryGetValue(name, out save) && save != null && Apply(player, save);
            if (Game.groups != null) Game.groups.ServerAssign(player);
            if (applied && !string.IsNullOrEmpty(save.pendingNotice))
            {
                Notify(player, save.pendingNotice, UiTheme.accent);
                save.pendingNotice = null;
            }
            return applied;
        }

        public void RestoreWorldContent()
        {
            if (!Game.isServer || contentRestored) return;
            WorldSave save = loaded;
            if (save != null)
            {
                if (Game.groups != null)
                {
                    try
                    {
                        Game.groups.Restore(save.groups.ToArray());
                    }
                    catch (Exception exception)
                    {
                        Debug.LogException(exception);
                    }
                }
                AdaptToNewMap(save);
                RefitMap(save);
                if (save.structures.Count > 0) RestoreStructures(save.structures);
                if (Game.pois != null)
                {
                    try
                    {
                        Game.pois.RestoreCrates(save.crates);
                    }
                    catch (Exception exception)
                    {
                        Debug.LogException(exception);
                    }
                }
                RaiseRestored(save);
            }
            contentRestored = true;
            float now = Time.unscaledTime;
            nextAutosave = now + Mathf.Max(10f, autosaveInterval);
            nextSnapshot = now + Mathf.Max(5f, playerSnapshotInterval);
        }

        void RefitMap(WorldSave save)
        {
            try
            {
                if (!MapRevision.IsStale(save)) return;
                bool rebuilt = save.mapRevision < 1;
                MapRevision.Adapt(save);
                GameEvents.Notify(rebuilt ? "Os lugares do Abismo foram refeitos: portas, caixas e cofres recomeçaram." : "Os lugares do Abismo mudaram um pouco. Suas coisas continuam.", UiTheme.accent);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }

        void AdaptToNewMap(WorldSave save)
        {
            if (worldGeneration >= SaveMigration.adaptedGeneration) return;
            if (Game.building == null || Game.terrain == null || !Game.terrain.isGenerated) return;
            try
            {
                string report = SaveRelocator.Adapt(save);
                if (!string.IsNullOrEmpty(report)) GameEvents.Notify(report, UiTheme.accent);
                worldGeneration = SaveMigration.adaptedGeneration;
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }

        void RestoreStructures(List<StructureSave> saved)
        {
            carriedStructures.Clear();
            if (Game.building == null)
            {
                carriedStructures.AddRange(saved);
                Debug.LogWarning("[Save] Sem BuildingSystem na cena; as construções salvas ficam guardadas no arquivo.");
                return;
            }
            try
            {
                Game.building.RestoreStructures(saved);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
            List<StructureSave> live = null;
            try
            {
                live = Game.building.CaptureStructures();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
            int liveCount = live != null ? live.Count : 0;
            if (liveCount >= saved.Count) return;
            foreach (StructureSave entry in saved)
            {
                if (!IsRestored(entry, live)) carriedStructures.Add(entry);
            }
            if (carriedStructures.Count == 0) return;
            Debug.LogWarning("[Save] " + carriedStructures.Count + " construções do save não puderam ser recriadas; elas continuam guardadas no arquivo.");
            GameEvents.Notify(carriedStructures.Count + " construções do save não puderam ser recriadas; elas continuam guardadas no arquivo.", UiTheme.bad);
        }

        static bool IsRestored(StructureSave entry, List<StructureSave> live)
        {
            if (live == null) return false;
            for (int i = 0; i < live.Count; i++)
            {
                StructureSave current = live[i];
                if (current != null && current.pieceId == entry.pieceId && (current.position - entry.position).sqrMagnitude < 0.25f) return true;
            }
            return false;
        }

        public void PruneTracked()
        {
            for (int i = tracked.Count - 1; i >= 0; i--)
            {
                if (tracked[i] == null) tracked.RemoveAt(i);
            }
            ForgetGonePlayers();
        }

        public bool HasRecord(string playerName) => !string.IsNullOrEmpty(playerName) && records.ContainsKey(playerName);

        public static string FileStem(string worldName)
        {
            string clean = WorldConfig.CleanName(worldName);
            var builder = new StringBuilder(clean.Length);
            foreach (char character in clean) builder.Append(Array.IndexOf(invalidFileCharacters, character) >= 0 || character < ' ' ? '_' : character);
            string stem = builder.ToString().Trim().TrimEnd('_', ' ');
            if (stem.Length > maxFileStemLength) stem = stem.Substring(0, maxFileStemLength).Trim();
            if (stem.Length == 0) stem = "Mundo";
            if (Array.IndexOf(reservedNames, stem.ToUpperInvariant()) >= 0) stem += "_";
            return stem;
        }

        string ResolveStem(string name)
        {
            if (!string.IsNullOrEmpty(name) && name.IndexOfAny(pathCharacters) < 0 && !name.Contains("..") && name.Trim() == name)
            {
                string raw = MainPath(name);
                if (File.Exists(raw) || File.Exists(raw + backupSuffix)) return name;
            }
            return FileStem(name);
        }

        string MainPath(string stem) => Path.Combine(savesFolder, stem + extension);

        bool Write()
        {
            if (!Prepare(out WorldSave save, out string path)) return false;
            return Conclude(save, path, Store(save, savesFolder, path, prettyPrint, backupMinimumAge));
        }

        void WriteInBackground()
        {
            if (!Prepare(out WorldSave save, out string path)) return;
            string folder = savesFolder;
            bool pretty = prettyPrint;
            float minimumAge = backupMinimumAge;
            writingSave = save;
            writingPath = path;
            writing = Task.Run(() => Store(save, folder, path, pretty, minimumAge));
        }

        void FinishWrite(bool announce)
        {
            if (writing == null) return;
            Task<string> task = writing;
            WorldSave save = writingSave;
            writing = null;
            writingSave = null;
            if (Conclude(save, writingPath, task.Result) && announce) GameEvents.Notify("Mundo salvo automaticamente.", UiTheme.textDim);
        }

        bool Prepare(out WorldSave save, out string path)
        {
            save = null;
            path = null;
            FinishWrite(true);
            if (!sessionActive)
            {
                lastError = "nenhum mundo aberto.";
                return false;
            }
            if (!contentRestored)
            {
                lastError = "o mundo ainda está carregando.";
                return false;
            }
            if (string.IsNullOrEmpty(fileStem)) fileStem = FileStem(worldName);
            try
            {
                save = Capture();
            }
            catch (Exception exception)
            {
                lastError = "erro ao montar o save (" + exception.Message + ").";
                Debug.LogException(exception);
                return false;
            }
            path = MainPath(fileStem);
            return true;
        }

        bool Conclude(WorldSave save, string path, string error)
        {
            if (error != null)
            {
                lastError = error;
                return false;
            }
            lastWritten = save;
            lastSaveTime = DateTime.Now;
            lastError = null;
            Debug.Log("[Save] Mundo \"" + worldName + "\" salvo: dia " + save.day + ", " + save.players.Count + " jogadores, " + save.structures.Count + " construções (" + path + ").");
            worldSaved?.Invoke(worldName);
            return true;
        }

        static string Store(WorldSave save, string folder, string path, bool pretty, float minimumAge)
        {
            string json;
            try
            {
                json = JsonUtility.ToJson(save, pretty);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                return "erro ao montar o save (" + exception.Message + ").";
            }
            return WriteFile(folder, path, json, minimumAge);
        }

        WorldSave Capture()
        {
            WorldSave basis = lastWritten != null ? lastWritten : loaded;
            var save = new WorldSave { saveFormat = SaveMigration.currentFormat, mapRevision = MapRevision.current, gameVersion = Application.version, worldGeneration = worldGeneration, importedFrom = importedFrom, worldKey = worldKey, worldName = worldName, createdTicks = createdTicks, savedTicks = DateTime.Now.Ticks, playSeconds = playSecondsBase + Mathf.Max(0f, Time.unscaledTime - sessionStartTime) };
            WorldState world = Game.world;
            if (world != null && world.IsSpawned)
            {
                save.mapIndex = world.mapIndex.Value;
                MapDefinition map = world.map;
                save.mapId = map != null ? map.id : string.Empty;
                save.seed = world.seed.Value;
                save.pvp = world.pvp.Value;
                save.coop = world.coop.Value;
                save.dayLength = world.dayLength.Value;
                save.nightLength = world.nightLength.Value;
                save.bossIntervalDays = world.bossIntervalDays.Value;
                save.day = Mathf.Max(1, world.day.Value);
                save.cycleTime = world.cycleTime;
            }
            else if (basis != null)
            {
                save.mapIndex = basis.mapIndex;
                save.mapId = basis.mapId;
                save.seed = basis.seed;
                save.pvp = basis.pvp;
                save.coop = basis.coop;
                save.dayLength = basis.dayLength;
                save.nightLength = basis.nightLength;
                save.bossIntervalDays = basis.bossIntervalDays;
                save.day = basis.day;
                save.cycleTime = basis.cycleTime;
            }
            else if (Game.session != null)
            {
                WorldConfig config = Game.session.config;
                save.mapIndex = config.mapIndex;
                save.seed = config.seed;
                save.pvp = config.pvp;
                save.coop = config.coop;
                save.dayLength = config.dayLength;
                save.nightLength = config.nightLength;
                save.bossIntervalDays = config.bossIntervalDays;
            }
            SnapshotPlayers();
            foreach (PlayerSave record in records.Values) save.players.Add(record.Copy());
            save.players.Sort((a, b) => string.Compare(a.name, b.name, StringComparison.OrdinalIgnoreCase));
            GroupSave[] groups = Game.groups != null ? Game.groups.Capture() : null;
            if (groups != null) save.groups.AddRange(groups);
            else if (basis != null) save.groups.AddRange(basis.groups);
            List<StructureSave> structures = Game.building != null ? Game.building.CaptureStructures() : null;
            if (structures != null)
            {
                save.structures = structures;
                save.structures.AddRange(carriedStructures);
            }
            else if (basis != null) save.structures.AddRange(basis.structures);
            else save.structures.AddRange(carriedStructures);
            List<CrateSave> crates = Game.pois != null ? Game.pois.CaptureCrates() : null;
            if (crates != null) save.crates = crates;
            else if (basis != null) save.crates.AddRange(basis.crates);
            if (basis != null)
            {
                save.bossCycle = basis.bossCycle;
                save.bossState = basis.bossState;
                save.weatherState = basis.weatherState;
                save.altarState = basis.altarState;
                save.moleState = basis.moleState;
                save.supplyState = basis.supplyState;
                save.treasureState = basis.treasureState;
                save.auroraState = basis.auroraState;
                save.vehiclesKnown = basis.vehiclesKnown;
                save.vehicles.AddRange(basis.vehicles);
                save.marks.AddRange(basis.marks);
            }
            RaiseCapturing(save);
            save.Normalize();
            return save;
        }

        PlayerSave BuildRecord(PlayerAgent player, string name, PlayerSave previous)
        {
            var record = new PlayerSave { name = name, lastSeenTicks = DateTime.Now.Ticks };
            Transform root = player.transform;
            Vector3 position = player.seat != null ? player.seat.StandingPlace() : root.position;
            record.position = IsFinite(position) ? position : previous != null ? previous.position : Vector3.zero;
            record.yaw = root.eulerAngles.y;
            PlayerVitals vitals = player.vitals;
            if (vitals != null)
            {
                record.alive = vitals.isAlive;
                record.health = vitals.health.Value;
                record.food = vitals.food.Value;
                record.water = vitals.water.Value;
                record.brokenLeg = vitals.brokenLegRemaining;
                record.temporaryHealth = vitals.temporaryHealth.Value;
                record.numb = vitals.numbRemaining;
            }
            record.groupId = player.groupId.Value;
            record.reputation = player.reputation.Value;
            record.bounty = player.bounty.Value;
            record.bountyRest = player.bountyRest;
            player.ServerStoreFamily(record);
            record.admin = AdminSystem.Has(player, AdminMark.Admin);
            InventorySave inventory = null;
            PlayerInventory items = player.inventory;
            if (items != null)
            {
                try
                {
                    inventory = items.ServerCapture();
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
            record.inventory = inventory != null ? inventory : previous != null ? previous.inventory : null;
            return record;
        }

        bool Apply(PlayerAgent player, PlayerSave save)
        {
            if (save.admin && AdminSystem.instance != null) AdminSystem.instance.ServerRestoreAdmin(player);
            player.ServerRestoreReputation(save);
            player.ServerRestoreFamily(save);
            if (!save.alive || save.health <= 0.5f)
            {
                if (Game.session != null) Game.session.PlaceAtRespawn(player, true);
                Notify(player, "Você tinha morrido antes de sair. Renascendo...", UiTheme.accent);
                return true;
            }
            PlayerInventory items = player.inventory;
            if (items != null && save.inventory != null)
            {
                try
                {
                    items.ServerRestore(save.inventory);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
            PlayerVitals vitals = player.vitals;
            if (vitals != null)
            {
                vitals.food.Value = Mathf.Clamp(save.food, 0f, 100f);
                vitals.water.Value = Mathf.Clamp(save.water, 0f, 100f);
                vitals.health.Value = Mathf.Clamp(save.health, 1f, Mathf.Max(1f, vitals.maxHealth));
                vitals.ServerBreakLeg(save.brokenLeg);
                vitals.ServerRestoreRelief(save.temporaryHealth, save.numb);
            }
            player.ServerTeleport(SafePosition(player, save.position), save.yaw);
            return true;
        }

        internal Vector3 SafePosition(PlayerAgent player, Vector3 position)
        {
            if (!IsFinite(position) || position.y < -200f || position.y > 2000f) return Game.session != null ? Game.session.SpawnPointFor(player) : Vector3.up * 30f;
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return position + Vector3.up * 0.1f;
            position = terrain.ClampToBounds(position);
            float ground = terrain.GetHeight(position.x, position.z);
            if (position.y < ground - 0.5f) position.y = ground + 0.2f;
            if (position.y > terrain.WaterLevelAt(position.x, position.z) + 0.5f)
            {
                Physics.SyncTransforms();
                if (Physics.Raycast(position + Vector3.up * 0.6f, Vector3.down, out RaycastHit hit, 2400f, Layers.groundMask, QueryTriggerInteraction.Ignore) && position.y - hit.point.y > 2.5f) position = new Vector3(hit.point.x, Mathf.Max(hit.point.y, terrain.WaterLevelAt(hit.point.x, hit.point.z) - 1f), hit.point.z);
            }
            return position + Vector3.up * 0.1f;
        }

        void SnapshotPlayers()
        {
            snapshotsLeft = 0;
            for (int i = tracked.Count - 1; i >= 0; i--) SnapshotAt(i);
        }

        void SnapshotAt(int index)
        {
            if (index >= tracked.Count) return;
            PlayerAgent player = tracked[index];
            if (player == null) tracked.RemoveAt(index);
            else if (player.IsSpawned) CapturePlayer(player);
        }

        bool IsTracked(PlayerAgent player)
        {
            for (int i = 0; i < tracked.Count; i++)
            {
                if (ReferenceEquals(tracked[i], player)) return true;
            }
            return false;
        }

        bool NameTakenByOther(PlayerAgent player, string name)
        {
            for (int i = 0; i < tracked.Count; i++)
            {
                PlayerAgent other = tracked[i];
                if (other != null && !ReferenceEquals(other, player) && other.IsSpawned && NetText.SameName(other.displayName, name)) return true;
            }
            return false;
        }

        void ResetSession()
        {
            FinishWrite(false);
            sessionActive = false;
            contentRestored = false;
            loaded = null;
            lastWritten = null;
            fileStem = null;
            worldName = null;
            worldGeneration = SaveMigration.currentGeneration;
            importedFrom = string.Empty;
            worldKey = string.Empty;
            profileKeys.Clear();
            records.Clear();
            tracked.Clear();
            carriedStructures.Clear();
        }

        static string WriteFile(string folder, string path, string json, float minimumAge)
        {
            string temp = path + tempSuffix;
            string backup = path + backupSuffix;
            try
            {
                Directory.CreateDirectory(folder);
                using (var stream = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    using (var writer = new StreamWriter(stream, new UTF8Encoding(false), 65536, true)) writer.Write(json);
                    stream.Flush(true);
                }
                if (!File.Exists(path))
                {
                    File.Move(temp, path);
                    return null;
                }
                bool rotate = !File.Exists(backup) || (DateTime.UtcNow - File.GetLastWriteTimeUtc(path)).TotalSeconds >= minimumAge;
                ReplaceFile(temp, path, rotate ? backup : null);
                return null;
            }
            catch (Exception exception)
            {
                Debug.LogError("[Save] Falha ao gravar " + path + ": " + exception);
                return exception.Message;
            }
        }

        static void ReplaceFile(string temp, string path, string backup)
        {
            try
            {
                File.Replace(temp, path, backup, true);
            }
            catch (Exception exception) when (exception is IOException || exception is PlatformNotSupportedException || exception is UnauthorizedAccessException)
            {
                Debug.LogWarning("[Save] File.Replace falhou (" + exception.Message + "); usando cópia simples.");
                if (backup != null) File.Copy(path, backup, true);
                File.Copy(temp, path, true);
                File.Delete(temp);
            }
        }

        static WorldSave Parse(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;
                string json = File.ReadAllText(path, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(json)) return null;
                WorldSave save = JsonUtility.FromJson<WorldSave>(json);
                if (save == null || save.version <= 0) return null;
                save.Normalize();
                SaveMigration.Identify(save, json);
                return save;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Save] Arquivo inválido " + path + ": " + exception.Message);
                return null;
            }
        }

        WorldSummary Summarize(WorldSave save, string stem, string path, bool fromBackup)
        {
            int index = ResolveMapIndex(save);
            MapDefinition map = Game.data != null ? Game.data.Map(index) : null;
            DateTime lastPlayed = save.savedTicks > 0 && save.savedTicks < DateTime.MaxValue.Ticks ? new DateTime(save.savedTicks, DateTimeKind.Local) : SafeWriteTime(path);
            string name = DisplayName(save, stem);
            string mapName = map != null && !string.IsNullOrEmpty(map.displayName) ? map.displayName : "Mapa " + (index + 1);
            return new WorldSummary { name = name, fileName = stem, mapIndex = index, mapName = mapName, day = Mathf.Max(1, save.day), lastPlayed = lastPlayed, lastPlayedText = lastPlayed.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture), playerCount = save.players.Count, structureCount = save.structures.Count, fromBackup = fromBackup, gameVersion = save.gameVersion, importedFrom = save.importedFrom, isNewer = SaveMigration.IsNewer(save) };
        }

        static string DisplayName(WorldSave save, string stem) => !string.IsNullOrEmpty(save.worldName) && string.Equals(FileStem(save.worldName), stem, StringComparison.OrdinalIgnoreCase) ? save.worldName : stem;

        void DeleteCopies(string stem)
        {
            string folder = Path.Combine(savesFolder, SaveMigration.copiesFolder);
            if (!Directory.Exists(folder)) return;
            foreach (string file in Directory.GetFiles(folder, "*.json"))
            {
                if (Path.GetFileName(file).StartsWith(stem + ".formato", StringComparison.OrdinalIgnoreCase)) TryDelete(file);
            }
        }

        static int ResolveMapIndex(WorldSave save)
        {
            GameDatabase data = Game.data;
            MapDefinition[] maps = data != null ? data.maps : null;
            int count = maps != null ? maps.Length : 0;
            if (count > 0 && !string.IsNullOrEmpty(save.mapId))
            {
                for (int i = 0; i < count; i++)
                {
                    if (maps[i] != null && maps[i].id == save.mapId) return i;
                }
            }
            return count > 0 ? Mathf.Clamp(save.mapIndex, 0, count - 1) : Mathf.Max(0, save.mapIndex);
        }

        static DateTime SafeWriteTime(string path)
        {
            try
            {
                if (File.Exists(path)) return File.GetLastWriteTime(path);
                if (File.Exists(path + backupSuffix)) return File.GetLastWriteTime(path + backupSuffix);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Save] " + exception.Message);
            }
            return DateTime.MinValue;
        }

        static void TryDelete(string path)
        {
            try
            {
                if (File.Exists(path)) File.Delete(path);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Save] Não deu para apagar " + path + ": " + exception.Message);
            }
        }

        static bool IsFinite(Vector3 value) => !float.IsNaN(value.x) && !float.IsNaN(value.y) && !float.IsNaN(value.z) && !float.IsInfinity(value.x) && !float.IsInfinity(value.y) && !float.IsInfinity(value.z);

        static void Notify(PlayerAgent player, string text, Color color)
        {
            if (Game.chat != null && player != null) Game.chat.ServerNotify(player.OwnerClientId, text, color);
        }

        void RaiseCapturing(WorldSave save)
        {
            if (capturing == null) return;
            foreach (Delegate handler in capturing.GetInvocationList())
            {
                try
                {
                    ((Action<WorldSave>)handler)(save);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }

        void RaiseRestored(WorldSave save)
        {
            if (restored == null) return;
            foreach (Delegate handler in restored.GetInvocationList())
            {
                try
                {
                    ((Action<WorldSave>)handler)(save);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }
    }
}
