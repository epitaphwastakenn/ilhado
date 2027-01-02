using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class SecretVault : NetworkBehaviour
    {
        [Serializable]
        class State
        {
            public int doors;
            public int open;
            public float left;
            public Vector4 bulletin;
            public bool laid;
            public SavedPaper[] papers;
        }

        const string cardPrefix = "cartao_";

        public static readonly string[] tones = { "azul", "amarelo", "vermelho" };
        static readonly string[] cardIds = Array.ConvertAll(tones, tone => cardPrefix + tone);

        public const float blueShare = 0.44f;
        public const float yellowShare = 0.35f;
        public const int zoneCardsMin = 1;
        public const int zoneCardsMax = 2;

        public float bulletinChance = 0.3f;
        public float renewMinMinutes = 45f;
        public float renewMaxMinutes = 60f;
        public float useRange = 4.5f;
        public float quietReach = 14f;
        public float cityQuiet = 45f;

        public NetworkList<byte> states = new NetworkList<byte>();
        public NetworkVariable<Vector4> bulletin = new NetworkVariable<Vector4>();

        readonly List<SecretDoor> doors = new List<SecretDoor>();
        readonly List<SecretRoomTone> voices = new List<SecretRoomTone>();
        readonly List<int> choices = new List<int>();
        const float lagReach = 7f;
        const float closeQuiet = 14f;
        Transform root;
        GameObject bulletinView;
        bool subscribedSave;
        bool started;
        bool restored;
        float left;
        float tickTimer;
        float lampTimer;

        public static SecretVault instance { get; private set; }

        public IReadOnlyList<SecretDoor> doorList => doors;
        public bool isRunning => started;
        public float lastGap { get; private set; }
        public float renewSeconds => left;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => instance = null;

        public static string CardId(string tone)
        {
            for (int i = 0; i < tones.Length; i++) if (tones[i] == tone) return cardIds[i];
            return cardPrefix + tone;
        }

        public override void OnNetworkSpawn()
        {
            instance = this;
            states.OnListChanged += OnStateChanged;
            bulletin.OnValueChanged += OnBulletinChanged;
            placed.OnListChanged += OnPlacedChanged;
            GameEvents.worldReady += OnWorldReady;
            if (IsServer && Game.save != null)
            {
                Game.save.capturing += Capture;
                Game.save.restored += Restore;
                subscribedSave = true;
            }
            SpawnVault();
            if (Game.worldReady) OnWorldReady();
        }

        public override void OnNetworkDespawn()
        {
            DespawnVault();
            states.OnListChanged -= OnStateChanged;
            bulletin.OnValueChanged -= OnBulletinChanged;
            placed.OnListChanged -= OnPlacedChanged;
            GameEvents.worldReady -= OnWorldReady;
            if (subscribedSave && Game.save != null)
            {
                Game.save.capturing -= Capture;
                Game.save.restored -= Restore;
            }
            subscribedSave = false;
            started = false;
            restored = false;
            savedPapers = null;
            Demolish();
            if (instance == this) instance = null;
        }

        public void OnWorldReady()
        {
            SecretSpots.Gather();
            if (IsServer)
            {
                states.Clear();
                placed.Clear();
                for (int i = 0; i < SecretSpots.doors.Count; i++) states.Add(0);
            }
            Raise();
            ReadyVault();
        }

        void Demolish()
        {
            doors.Clear();
            voices.Clear();
            bulletinView = null;
            ClearPaperViews();
            if (root != null) Destroy(root.gameObject);
            root = null;
        }

        void Raise()
        {
            Demolish();
            SecretLibrary library = SecretLibrary.instance;
            if (library == null) return;
            root = new GameObject("Segredos").transform;
            for (int i = 0; i < SecretSpots.doors.Count; i++)
            {
                SecretPlace place = SecretSpots.doors[i];
                GameObject prefab = library.DoorFor(place.tone);
                if (prefab == null) continue;
                var door = Instantiate(prefab, place.position, Quaternion.Euler(0f, place.yaw, 0f), root).GetComponent<SecretDoor>();
                door.Setup(i, place);
                doors.Add(door);
                AudioClip[] clips = Resources.LoadAll<AudioClip>("FieldAudio/" + VoiceId(place.tone));
                voices.Add(clips.Length > 0 ? SecretRoomTone.Attach(door, clips[0], SecretRoomTone.PeakOf(VoiceId(place.tone))) : null);
            }
            for (int i = 0; i < SecretSpots.papers.Count; i++)
            {
                SecretPlace place = SecretSpots.papers[i];
                Lay(library, place.tone, place.position, place.yaw, place.stand > 0.5f);
            }
            ApplyAll();
            ShowBulletin();
            ShowPlaced();
            Physics.SyncTransforms();
            if (Game.ui != null && !Game.ui.headless) PaperSheet.Prepare(SecretPapers.Find(SecretPapers.bulletinId));
        }

        GameObject Lay(SecretLibrary library, string id, Vector3 position, float yaw, bool upright)
        {
            PaperInfo info = SecretPapers.Find(id);
            GameObject prefab = info != null ? library.PaperFor(info.model) : null;
            if (prefab == null)
            {
                Debug.LogWarning("[Segredos] Documento sem modelo: " + id);
                return null;
            }
            Quaternion facing = Quaternion.Euler(0f, yaw, 0f);
            GameObject sheet = Instantiate(prefab, position, upright ? facing * Quaternion.Euler(-90f, 180f, 0f) : facing, root);
            sheet.GetComponent<SecretPaper>().paperId = id;
            return sheet;
        }

        void ApplyAll()
        {
            for (int i = 0; i < doors.Count; i++)
            {
                int index = doors[i].index;
                bool open = index < states.Count && states[index] != 0;
                if (open != doors[i].isOpen) doors[i].SetOpen(open, true);
            }
        }

        public static string VoiceId(string tone) => "SecretRoom" + (Deadzone.biome == Biome.Tundra ? "Tundra" : Deadzone.biome == Biome.Desert ? "Desert" : Deadzone.biome == Biome.Cavern ? "Cavern" : "Island") + (tone == tones[0] ? "Blue" : tone == tones[1] ? "Yellow" : "Red");

        public SecretRoomTone VoiceOf(SecretDoor door) => voices[doors.IndexOf(door)];

        SecretDoor DoorAt(int index)
        {
            for (int i = 0; i < doors.Count; i++) if (doors[i].index == index) return doors[i];
            return null;
        }

        void OnStateChanged(NetworkListEvent<byte> change)
        {
            if (change.Type != NetworkListEvent<byte>.EventType.Value)
            {
                if (change.Type == NetworkListEvent<byte>.EventType.Full) ApplyAll();
                return;
            }
            SecretDoor door = DoorAt(change.Index);
            if (door != null) door.SetOpen(change.Value != 0, false);
        }

        void OnBulletinChanged(Vector4 previous, Vector4 current) => ShowBulletin();

        void ShowBulletin()
        {
            if (bulletinView != null) Destroy(bulletinView);
            bulletinView = null;
            Vector4 spot = bulletin.Value;
            if (root == null || spot == Vector4.zero || SecretLibrary.instance == null) return;
            bulletinView = Lay(SecretLibrary.instance, SecretPapers.bulletinId, spot, spot.w, false);
        }

        void Update()
        {
            if (!IsSpawned) return;
            ShowPlaced();
            lampTimer -= Time.deltaTime;
            if (lampTimer <= 0f)
            {
                lampTimer = 0.4f;
                PlayerAgent local = Game.localPlayer;
                Vector3 eye = local != null ? local.eyePosition : new Vector3(0f, -10000f, 0f);
                for (int i = 0; i < doors.Count; i++) doors[i].ShowLamp(eye);
                if (local != null) PrepareNear(eye);
            }
            if (!IsServer) return;
            TickVault(Time.deltaTime);
            tickTimer -= Time.deltaTime;
            if (tickTimer > 0f) return;
            tickTimer = 1f;
            ServerTick();
        }

        void ServerTick()
        {
            WorldState world = Game.world;
            if (world == null || !world.contentReady || !Game.worldReady || GroundLoot.instance == null || !GroundLoot.instance.isPopulated) return;
            if (!started)
            {
                started = true;
                StartPapers(GroundLoot.instance);
                if (!restored) Renew(GroundLoot.instance);
                else if (!GroundLoot.instance.wasRestored) PlantAll(GroundLoot.instance);
                return;
            }
            left -= 1f;
            if (left <= 0f && IsQuiet()) ServerRenew();
        }

        bool IsQuiet()
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null) continue;
                if (Deadzone.Contains(player.transform.position, quietReach)) return false;
                for (int d = 0; d < doors.Count; d++) if ((player.transform.position - doors[d].transform.position).sqrMagnitude < cityQuiet * cityQuiet) return false;
            }
            return true;
        }

        public void ServerRenew()
        {
            if (!IsServer) return;
            RenewPapers(GroundLoot.instance);
            Renew(GroundLoot.instance);
        }

        void Renew(GroundLoot loot)
        {
            left = Random.Range(renewMinMinutes, renewMaxMinutes) * 60f;
            for (int i = 0; i < tones.Length; i++) loot.ServerUproot(Game.items.IndexOf(CardId(tones[i])), cityQuiet);
            for (int i = 0; i < doors.Count; i++)
            {
                int index = doors[i].index;
                if (index >= states.Count || states[index] == 0 || Sheltered(doors[i])) continue;
                states[index] = 0;
            }
            foreach (LootCrate crate in FindObjectsByType<LootCrate>(FindObjectsInactive.Exclude))
            {
                if (crate.style == CrateStyle.Sealed && crate.viewerCount == 0 && !BehindOpenDoor(crate.transform.position)) crate.ServerRefill();
            }
            PlantAll(loot);
        }

        void PlantAll(GroundLoot loot)
        {
            bulletin.Value = Vector4.zero;
            if (doors.Count == 0) return;
            string tone = Tone();
            if (!PlantOutside(loot, tone)) Debug.LogWarning("[Segredos] Sorteio sem lugar para o cartão da cidade.");
            int extras = Deadzone.exists ? Random.Range(zoneCardsMin, zoneCardsMax + 1) : 0;
            for (int i = 0; i < extras; i++) PlantInZone(loot, Tone(tone));
            if (Random.value < bulletinChance) PlantBulletin(loot);
        }

        static string Tone(string avoid = null)
        {
            string tone;
            do
            {
                float roll = Random.value;
                tone = tones[roll < blueShare ? 0 : roll < blueShare + yellowShare ? 1 : 2];
            }
            while (tone == avoid);
            return tone;
        }

        bool Sheltered(SecretDoor door)
        {
            for (int i = 0; i < Game.players.Count; i++) if (Game.players[i] != null && door.IsInside(Game.players[i].transform.position)) return true;
            return Game.save != null && Game.save.AnyoneAwayAt(door.IsInside);
        }

        bool BehindOpenDoor(Vector3 position)
        {
            for (int i = 0; i < doors.Count; i++) if (doors[i].index < states.Count && states[doors[i].index] != 0 && doors[i].IsInside(position)) return true;
            return false;
        }

        public bool PlantInZone(GroundLoot loot, string tone)
        {
            choices.Clear();
            for (int pass = 0; pass < 2 && choices.Count == 0; pass++)
            {
                for (int i = 0; i < SecretSpots.cards.Count; i++)
                {
                    SecretPlace card = SecretSpots.cards[i];
                    if ((pass > 0 || card.tone == tone || card.tone == SecretSpots.anyTone) && !HasCard(loot, card.position)) choices.Add(i);
                }
            }
            if (choices.Count > 0)
            {
                SecretPlace place = SecretSpots.cards[choices[Random.Range(0, choices.Count)]];
                if (loot.ServerPlant(place.position, place.yaw, Game.items.Create(CardId(tone)))) return true;
            }
            choices.Clear();
            for (int i = 0; i < loot.serverSpots.Count; i++) if (Deadzone.Contains(loot.serverSpots[i].position, 0f) && !loot.serverSpots[i].outdoor) choices.Add(i);
            return PinCard(loot, tone);
        }

        public bool PlantOutside(GroundLoot loot, string tone)
        {
            for (int step = 0; step < 7; step++)
            {
                GatherOutside(loot, step);
                if (PinCard(loot, tone)) return true;
            }
            return false;
        }

        void GatherOutside(GroundLoot loot, int step)
        {
            choices.Clear();
            IReadOnlyList<PoiSite> sites = Game.pois.siteList;
            for (int i = 0; i < loot.serverSpots.Count; i++)
            {
                LootSpot spot = loot.serverSpots[i];
                if (Deadzone.Contains(spot.position, 0f) || step < 6 && PlayerNear(spot.position, step == 5 ? closeQuiet : cityQuiet)) continue;
                bool known = spot.poiIndex >= 0 && spot.poiIndex < sites.Count;
                PoiKind kind = known ? sites[spot.poiIndex].info.kind : PoiKind.Landmark;
                bool fits = step switch
                {
                    0 => known && kind == PoiKind.Town && !spot.outdoor && IsHome(spot),
                    1 => known && kind == PoiKind.Town && !spot.outdoor,
                    2 => known && kind == PoiKind.Village && !spot.outdoor,
                    3 => !spot.outdoor,
                    _ => true
                };
                if (fits) choices.Add(i);
            }
        }

        bool PinCard(GroundLoot loot, string tone)
        {
            while (choices.Count > 0)
            {
                int pick = Random.Range(0, choices.Count);
                int spot = choices[pick];
                choices[pick] = choices[choices.Count - 1];
                choices.RemoveAt(choices.Count - 1);
                if (loot.IsKept(spot) || IsCard(loot.entries[spot].item) || loot.IsBuiltOver(spot)) continue;
                loot.ServerPin(spot, Game.items.Create(CardId(tone)), renewMaxMinutes * 120f);
                return true;
            }
            return false;
        }

        static bool IsHome(LootSpot spot) => spot.tag == LootTag.Bedroom || spot.tag == LootTag.Living || spot.tag == LootTag.Kitchen;

        static bool HasCard(GroundLoot loot, Vector3 position)
        {
            for (int i = loot.serverSpots.Count; i < loot.entries.Count; i++) if (IsCard(loot.entries[i].item) && (loot.entries[i].position - position).sqrMagnitude < 0.09f) return true;
            return false;
        }

        public bool PlantBulletin(GroundLoot loot)
        {
            int spot = CityHouse(loot);
            if (spot < 0) return false;
            loot.ServerPin(spot, ItemStack.empty, renewMaxMinutes * 120f);
            LootSpot place = loot.serverSpots[spot];
            bulletin.Value = new Vector4(place.position.x, place.position.y + 0.005f, place.position.z, place.yaw);
            return true;
        }

        int CityHouse(GroundLoot loot)
        {
            choices.Clear();
            IReadOnlyList<PoiSite> sites = Game.pois.siteList;
            for (int i = 0; i < loot.serverSpots.Count; i++)
            {
                LootSpot spot = loot.serverSpots[i];
                if (spot.outdoor || spot.poiIndex < 0 || spot.poiIndex >= sites.Count || sites[spot.poiIndex].info.kind != PoiKind.Town) continue;
                if (!IsHome(spot)) continue;
                if (spot.raised && spot.space < 0.6f || loot.IsKept(i)) continue;
                if (!PlayerNear(spot.position, cityQuiet) && !IsCard(loot.entries[i].item)) choices.Add(i);
            }
            return choices.Count > 0 ? choices[Random.Range(0, choices.Count)] : -1;
        }

        public static bool IsCard(ushort item)
        {
            for (int i = 0; item != 0 && i < tones.Length; i++) if (Game.items.IndexOf(CardId(tones[i])) == item) return true;
            return false;
        }

        static bool PlayerNear(Vector3 position, float radius)
        {
            for (int i = 0; i < Game.players.Count; i++) if (Game.players[i] != null && (Game.players[i].transform.position - position).sqrMagnitude < radius * radius) return true;
            return false;
        }

        [Rpc(SendTo.Server)]
        public void RequestOpenRpc(byte index, Vector3 eye, RpcParams rpcParams = default)
        {
            SecretDoor door = DoorAt(index);
            SecretDoorUse use = door != null ? door.GetComponentInChildren<SecretDoorUse>() : null;
            if (use == null || InteractSight.Reaches(eye, use)) ServerOpen(index, Game.FindPlayer(rpcParams.Receive.SenderClientId), eye);
            else DenyRpc(index);
        }

        public bool ServerOpen(int index, PlayerAgent player) => player != null && ServerOpen(index, player, player.eyePosition);

        bool ServerOpen(int index, PlayerAgent player, Vector3 eye)
        {
            SecretDoor door = DoorAt(index);
            if (!IsServer || door == null || index >= states.Count || states[index] != 0) return false;
            if (player == null || !player.isAlive || player.inventory == null) return false;
            lastGap = (player.eyePosition - eye).magnitude;
            bool near = lastGap < lagReach && door.Distance(eye) < useRange;
            if (!near || !door.IsBehind(eye) && !player.inventory.ServerConsume(Game.items.IndexOf(CardId(door.place.tone)), 1))
            {
                DenyRpc((byte)index);
                return false;
            }
            states[index] = 1;
            return true;
        }

        [Rpc(SendTo.ClientsAndHost)]
        void DenyRpc(byte index)
        {
            SecretDoor door = DoorAt(index);
            if (door != null) door.Deny();
        }

        void Capture(WorldSave save)
        {
            if (!started)
            {
                if (Game.save != null && Game.save.current != null) save.secretState = Game.save.current.secretState;
                return;
            }
            var state = new State { doors = states.Count, left = left, bulletin = bulletin.Value, laid = true, papers = CapturePapers() };
            for (int i = 0; i < states.Count; i++) if (states[i] != 0) state.open |= 1 << i;
            save.secretState = JsonUtility.ToJson(state);
        }

        void Restore(WorldSave save)
        {
            if (!IsServer || string.IsNullOrEmpty(save.secretState)) return;
            State state = JsonUtility.FromJson<State>(save.secretState);
            if (state != null && state.laid) savedPapers = state.papers ?? new SavedPaper[0];
            if (state == null || state.doors != states.Count) return;
            restored = true;
            left = state.left;
            bulletin.Value = state.bulletin;
            for (int i = 0; i < states.Count; i++) if ((state.open & 1 << i) != 0) states[i] = 1;
        }
    }
}
