using System.Text;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class PlayerAgent : NetworkBehaviour
    {
        const int nameCapacity = 29;
        const int nameMaxLength = 20;

        public float aimPitchThreshold = 0.5f;
        public float respawnMinimumDelay = 2f;
        public float profileFallbackDelay = 12f;

        public NetworkVariable<FixedString32Bytes> playerName = new NetworkVariable<FixedString32Bytes>();
        public NetworkVariable<CharacterProfile> profile = new NetworkVariable<CharacterProfile>(CharacterProfile.Default());
        public NetworkVariable<int> groupId = new NetworkVariable<int>(0);
        public NetworkVariable<float> aimPitch = new NetworkVariable<float>(0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        public NetworkVariable<bool> flashlight = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

        public PlayerMotor motor { get; private set; }
        public PlayerVitals vitals { get; private set; }
        public PlayerInventory inventory { get; private set; }
        public WeaponController weapon { get; private set; }
        public PlayerStats stats { get; private set; }
        public BuildTool buildTool { get; private set; }
        public PlayerInteractor interactor { get; private set; }
        public PlayerAvatar avatar { get; private set; }
        public CharacterModel model { get; private set; }
        public PlayerCameraRig cameraRig { get; private set; }

        public bool isLocal => IsSpawned && IsOwner;
        public bool isAlive => vitals == null || vitals.isAlive;
        public bool isIdentified => playerName.Value.Length > 0;

        public string displayName
        {
            get
            {
                FixedString32Bytes current = playerName.Value;
                if (cachedName == null || !current.Equals(cachedNameSource))
                {
                    cachedNameSource = current;
                    cachedName = current.Length > 0 ? current.ToString() : "Jogador " + OwnerClientId;
                }
                return cachedName;
            }
        }

        public Vector3 eyePosition
        {
            get
            {
                if (isLocal && cameraRig != null && cameraRig.isActive) return cameraRig.eyePosition;
                float height = motor != null ? motor.currentEyeHeight : 1.6f;
                return transform.position + Vector3.up * height + (motor != null ? motor.eyeOffset : Vector3.zero);
            }
        }

        string cachedName;
        FixedString32Bytes cachedNameSource;
        bool profileSubmitted;
        bool serverIdentified;
        float spawnTime;
        const float profileGap = 0.5f;

        float lastProfileUpdate = -100f;
        CharacterProfile waitingLook;
        bool lookWaiting;

        void Awake()
        {
            motor = GetComponent<PlayerMotor>();
            vitals = GetComponent<PlayerVitals>();
            inventory = GetComponent<PlayerInventory>();
            if (inventory == null) inventory = GetComponentInChildren<PlayerInventory>(true);
            weapon = GetComponent<WeaponController>();
            if (weapon == null) weapon = GetComponentInChildren<WeaponController>(true);
            stats = GetComponent<PlayerStats>();
            if (stats == null) stats = GetComponentInChildren<PlayerStats>(true);
            buildTool = GetComponent<BuildTool>();
            if (buildTool == null) buildTool = GetComponentInChildren<BuildTool>(true);
            interactor = GetComponent<PlayerInteractor>();
            avatar = GetComponent<PlayerAvatar>();
            model = GetComponentInChildren<CharacterModel>(true);
            cameraRig = GetComponentInChildren<PlayerCameraRig>(true);
        }

        public override void OnNetworkSpawn()
        {
            spawnTime = Time.time;
            if (!Game.players.Contains(this)) Game.players.Add(this);
            GameEvents.RaisePlayerAdded(this);
            if (IsOwner)
            {
                Game.localPlayer = this;
                if (cameraRig != null) cameraRig.Activate();
                UiFocus.SetInGame(true);
                return;
            }
            if (cameraRig != null && cameraRig.gameObject != gameObject) cameraRig.gameObject.SetActive(false);
        }

        protected override void OnNetworkPostSpawn()
        {
            if (IsOwner) GameEvents.RaiseLocalPlayerReady(this);
        }

        public override void OnNetworkPreDespawn()
        {
            if (IsServer && serverIdentified && Game.save != null) Game.save.CapturePlayer(this);
        }

        public override void OnNetworkDespawn()
        {
            Game.players.Remove(this);
            GameEvents.RaisePlayerRemoved(this);
            if (Game.localPlayer != this) return;
            Game.localPlayer = null;
            if (cameraRig != null) cameraRig.Deactivate();
            UiFocus.SetInGame(false);
        }

        public override void OnDestroy()
        {
            Game.players.Remove(this);
            if (Game.localPlayer == this) Game.localPlayer = null;
            base.OnDestroy();
        }

        void Update()
        {
            if (!IsSpawned) return;
            if (lookWaiting && Time.time - lastProfileUpdate >= profileGap) ApplyLook(waitingLook);
            if (!IsOwner) return;
            if (!profileSubmitted && (PlayerMotor.SessionWorldReady() || Time.time - spawnTime > profileFallbackDelay)) SubmitProfile();
            if (motor != null)
            {
                float pitch = motor.pitch;
                if (Mathf.Abs(aimPitch.Value - pitch) >= aimPitchThreshold) aimPitch.Value = pitch;
            }
            if (GameInput.flashlightPressed && isAlive)
            {
                flashlight.Value = !flashlight.Value;
                Sfx.Play(SfxId.UiMove, 0.6f, flashlight.Value ? 1.3f : 0.9f);
            }
        }

        public void SubmitProfile()
        {
            if (!IsSpawned || !IsOwner) return;
            profileSubmitted = true;
            var requested = new FixedString32Bytes();
            requested.CopyFromTruncated(GameSettings.playerName);
            SubmitProfileRpc(requested, GameSettings.profile);
        }

        public Ray AimRay()
        {
            if (isLocal && cameraRig != null && cameraRig.isActive) return cameraRig.AimRay();
            float pitch = Mathf.Clamp(aimPitch.Value, -89f, 89f);
            return new Ray(eyePosition, Quaternion.Euler(pitch, transform.eulerAngles.y, 0f) * Vector3.forward);
        }

        public void ServerTeleport(Vector3 position, float yaw)
        {
            if (!IsServer || !IsSpawned) return;
            if (float.IsNaN(position.x) || float.IsNaN(position.y) || float.IsNaN(position.z) || float.IsNaN(yaw)) return;
            TeleportRpc(position, yaw);
        }

        [Rpc(SendTo.Owner)]
        void TeleportRpc(Vector3 position, float yaw)
        {
            if (motor == null) return;
            bool wasDead = !isAlive;
            motor.Teleport(position, yaw);
            if (wasDead) motor.MarkRespawnPending();
        }

        [Rpc(SendTo.Server)]
        public void RequestRespawnRpc(bool atBed, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || vitals == null || vitals.isAlive) return;
            if (Time.time - vitals.deathTime < respawnMinimumDelay || !vitals.CanRequestRespawn()) return;
            if (Game.session != null)
            {
                Game.session.RespawnPlayer(this, atBed);
                if (!vitals.isAlive) vitals.ServerReviveFull();
                return;
            }
            vitals.ServerReviveFull();
            ServerTeleport(FallbackSpawn(atBed), transform.eulerAngles.y);
        }

        [Rpc(SendTo.Server)]
        void SubmitProfileRpc(FixedString32Bytes requestedName, CharacterProfile requestedLook, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId) return;
            if (Time.time - lastProfileUpdate < profileGap)
            {
                waitingLook = requestedLook;
                lookWaiting = true;
                return;
            }
            ApplyLook(requestedLook);
            if (serverIdentified) return;
            serverIdentified = true;
            var unique = new FixedString32Bytes();
            unique.CopyFromTruncated(UniqueName(CleanName(requestedName.ToString())));
            playerName.Value = unique;
            if (Game.session != null) Game.session.OnPlayerIdentified(this);
            else ServerTeleport(FallbackSpawn(false), 0f);
        }

        void ApplyLook(CharacterProfile look)
        {
            lookWaiting = false;
            lastProfileUpdate = Time.time;
            profile.Value = look.Sanitized();
        }

        Vector3 FallbackSpawn(bool atBed)
        {
            if (atBed && Game.building != null)
            {
                Vector3? bed = Game.building.FindBed(displayName);
                if (bed.HasValue) return bed.Value + Vector3.up * 0.5f;
            }
            if (Game.pois != null) return Game.pois.RandomSpawnPoint();
            Vector3 position = transform.position;
            if (Game.terrain != null && Game.terrain.isGenerated) position.y = Game.terrain.GetHeight(position.x, position.z) + 0.3f;
            return position;
        }

        static string CleanName(string raw)
        {
            var builder = new StringBuilder(nameMaxLength);
            if (raw != null)
            {
                for (int i = 0; i < raw.Length && builder.Length < nameMaxLength; i++)
                {
                    char c = raw[i];
                    if (char.IsControl(c) || c == '<' || c == '>' || char.IsSurrogate(c)) continue;
                    builder.Append(c);
                }
            }
            string cleaned = builder.ToString().Trim();
            return cleaned.Length > 0 ? cleaned : "Sobrevivente";
        }

        string UniqueName(string baseName)
        {
            string candidate = Fit(baseName, "");
            for (int number = 2; number < 100 && NameTaken(candidate); number++)
            {
                string suffix = " (" + number + ")";
                candidate = Fit(baseName, suffix) + suffix;
            }
            return candidate;
        }

        static string Fit(string text, string suffix)
        {
            int budget = nameCapacity - Encoding.UTF8.GetByteCount(suffix);
            string result = text;
            while (result.Length > 0 && Encoding.UTF8.GetByteCount(result) > budget) result = result.Substring(0, result.Length - 1);
            return result.TrimEnd();
        }

        bool NameTaken(string candidate)
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent other = Game.players[i];
                if (other == null || other == this || !other.isIdentified) continue;
                if (string.Equals(other.displayName, candidate, System.StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }
    }
}
