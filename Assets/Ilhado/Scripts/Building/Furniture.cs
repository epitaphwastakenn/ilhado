using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public class FurnitureSkin
    {
        public MeshFilter filter;
        public Mesh[] meshes = new Mesh[0];
    }

    [NoAutoStaticsCleanup]
    public class Furniture : NetworkBehaviour
    {
        const float standRadius = 0.27f;
        const float standHeight = 1.7f;
        const float supportInterval = 2.5f;
        const float swingLimit = 40f;
        const float reachHeight = 0.55f;
        const float standStep = 0.3f;

        static readonly RaycastHit[] reachHits = new RaycastHit[16];
        static readonly Dictionary<string, byte> lastChoice = new Dictionary<string, byte>();

        public FurnitureSkin[] skins = new FurnitureSkin[0];
        public GameObject[] faces = new GameObject[0];
        public int variants = 1;
        public string variantAction = "Trocar a cor";
        public GameObject drawnParts;
        public GameObject gatheredParts;
        public VehicleSeat[] seats = new VehicleSeat[0];
        public Transform hourHand;
        public Transform minuteHand;
        public Transform pendulum;
        public bool flat;
        public bool compound;
        public bool overWindow;
        public bool clings;

        public NetworkVariable<byte> variant = new NetworkVariable<byte>();
        public NetworkVariable<bool> gathered = new NetworkVariable<bool>();

        StructurePiece piece;
        float supportTime;
        float serverNextTime;
        int loose;
        int shownMinute = -1;
        string clockText;

        public StructurePiece structure => piece;
        public bool isUsable => IsSpawned && (piece == null || piece.isAlive);
        public bool hasVariants => variants > 1;
        public bool opens => drawnParts != null && gatheredParts != null;
        public bool isClock => hourHand != null && minuteHand != null;
        public string timeText => clockText;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => lastChoice.Clear();

        void Awake()
        {
            piece = GetComponent<StructurePiece>();
        }

        public override void OnNetworkSpawn()
        {
            variant.OnValueChanged += OnVariantChanged;
            gathered.OnValueChanged += OnGatheredChanged;
            Vector3 place = transform.position;
            supportTime = Time.time + 8f + Mathf.Repeat(place.x * 3.71f + place.y * 5.13f + place.z * 7.37f, supportInterval);
            ShowVariant();
            ShowOpening();
        }

        public override void OnNetworkDespawn()
        {
            variant.OnValueChanged -= OnVariantChanged;
            gathered.OnValueChanged -= OnGatheredChanged;
        }

        public void ServerPrepare(StructureSave state, bool fresh)
        {
            if (fresh)
            {
                variant.Value = lastChoice.TryGetValue(ChoiceKey(state.ownerName, state.pieceId), out byte chosen) ? chosen : (byte)0;
                return;
            }
            variant.Value = (byte)Mathf.Clamp(state.variant, 0, variants - 1);
            gathered.Value = state.gathered;
        }

        public void ServerCapture(StructureSave save)
        {
            save.variant = variant.Value;
            save.gathered = gathered.Value;
        }

        static string ChoiceKey(string owner, string id) => owner + "/" + id;

        public void AskVariant()
        {
            if (hasVariants && isUsable) VariantRpc();
        }

        public void AskOpening()
        {
            if (opens && isUsable) OpeningRpc();
        }

        bool ServerAccepts(RpcParams rpcParams, out PlayerAgent player)
        {
            player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || !player.isAlive || !isUsable || Time.time < serverNextTime) return false;
            if (Vector3.Distance(player.eyePosition, piece != null ? piece.center : transform.position) > 10f) return false;
            serverNextTime = Time.time + 0.15f;
            return true;
        }

        [Rpc(SendTo.Server)]
        void VariantRpc(RpcParams rpcParams = default)
        {
            if (!hasVariants || !ServerAccepts(rpcParams, out PlayerAgent player) || !BuildingSystem.IsAlly(piece, player)) return;
            variant.Value = (byte)((variant.Value + 1) % variants);
            if (piece != null) lastChoice[ChoiceKey(player.displayName, piece.pieceId)] = variant.Value;
        }

        [Rpc(SendTo.Server)]
        void OpeningRpc(RpcParams rpcParams = default)
        {
            if (opens && ServerAccepts(rpcParams, out PlayerAgent player) && InteractSight.ServerReaches(player, GetComponent<FurnitureUse>())) gathered.Value = !gathered.Value;
        }

        void OnVariantChanged(byte previous, byte next)
        {
            ShowVariant();
            Sfx.PlayAt(SfxId.InventoryMove, piece != null ? piece.center : transform.position, 0.5f, 1.1f, 14f);
            if (piece != null) piece.Nudge(0.12f);
        }

        void OnGatheredChanged(bool previous, bool next)
        {
            ShowOpening();
            Sfx.PlayAt(SfxId.Slide, transform.position, 0.4f, next ? 1.35f : 1.2f, 14f);
        }

        void ShowVariant()
        {
            int index = Mathf.Clamp(variant.Value, 0, variants - 1);
            for (int i = 0; i < skins.Length; i++)
            {
                if (skins[i].filter != null && index < skins[i].meshes.Length) skins[i].filter.sharedMesh = skins[i].meshes[index];
            }
            for (int i = 0; i < faces.Length; i++)
            {
                if (faces[i] != null) faces[i].SetActive(i == index);
            }
        }

        void ShowOpening()
        {
            if (!opens) return;
            drawnParts.SetActive(!gathered.Value);
            gatheredParts.SetActive(gathered.Value);
        }

        public int FreeSeat(Vector3 near)
        {
            int best = -1;
            float closest = float.MaxValue;
            for (int i = 0; i < seats.Length; i++)
            {
                if (!seats[i].isFree || seats[i].anchor == null) continue;
                float away = (seats[i].anchor.position - near).sqrMagnitude;
                if (away >= closest) continue;
                closest = away;
                best = i;
            }
            return best;
        }

        public bool IsWalledOff(int index, Vector3 feet)
        {
            Vector3 from = feet + Vector3.up * reachHeight;
            Vector3 offset = seats[index].anchor.position - from;
            float length = offset.magnitude;
            if (length < 0.05f) return false;
            int count = Physics.RaycastNonAlloc(from, offset / length, reachHits, length, Layers.structureMask | Layers.worldMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                StructurePiece owner = reachHits[i].collider.GetComponentInParent<StructurePiece>();
                if (owner != null ? owner.isAlive && owner.kind != PieceKind.Placeable : BuildingSystem.IsBarrier(reachHits[i].collider)) return true;
            }
            return false;
        }

        public Vector3 FindStand(int index, Vector3 from)
        {
            Transform anchor = seats[Mathf.Clamp(index, 0, seats.Length - 1)].anchor;
            var floor = new Vector3(anchor.position.x, transform.position.y, anchor.position.z);
            float ahead = (piece != null ? piece.boundsSize.z * 0.5f : 0.4f) + standRadius + 0.08f;
            Vector3 forward = Flat(anchor.forward);
            Vector3 right = Flat(anchor.right);
            if (Standable(floor + forward * ahead, out Vector3 point)) return point;
            if ((from - floor).sqrMagnitude < 12f && Standable(from, out point)) return point;
            float aside = (piece != null ? piece.boundsSize.x * 0.5f : 0.4f) + standRadius + 0.08f;
            for (int side = -1; side <= 1; side += 2)
            {
                if (Standable(transform.position + right * (side * aside), out point)) return point;
            }
            if (Standable(floor - forward * ahead, out point)) return point;
            return (from - floor).sqrMagnitude < 12f ? from + Vector3.up * 0.1f : floor + Vector3.up * 0.6f;
        }

        static Vector3 Flat(Vector3 direction) => new Vector3(direction.x, 0f, direction.z).normalized;

        static bool Standable(Vector3 place, out Vector3 point)
        {
            point = place;
            if (!Physics.Raycast(place + Vector3.up * 0.7f, Vector3.down, out RaycastHit hit, 1.5f, Layers.groundMask, QueryTriggerInteraction.Ignore) || hit.normal.y < 0.6f || hit.point.y > place.y + standStep) return false;
            point = hit.point + Vector3.up * 0.06f;
            return !Physics.CheckCapsule(point + Vector3.up * (standRadius + 0.03f), point + Vector3.up * (standHeight - standRadius), standRadius, Layers.groundMask, QueryTriggerInteraction.Ignore);
        }

        void Update()
        {
            if (!IsSpawned) return;
            if (isClock) Tick();
            else if (!IsServer || StandsAlone())
            {
                enabled = false;
                return;
            }
            if (IsServer) HoldOn();
        }

        bool StandsAlone()
        {
            BuildPiece definition = piece != null ? piece.definition : null;
            return definition != null && definition.mount == MountKind.Floor;
        }

        void HoldOn()
        {
            if (Time.time < supportTime) return;
            supportTime = Time.time + supportInterval;
            if (piece == null || !piece.isAlive || !Game.worldReady || Game.building == null) return;
            BuildPiece definition = piece.definition;
            if (definition == null || definition.mount == MountKind.Floor) return;
            loose = Game.building.HasSupport(piece) ? 0 : loose + 1;
            if (loose > 1) piece.ServerDestroy(true);
        }

        void Tick()
        {
            WorldState world = Game.world;
            if (world == null) return;
            float minutes = (world.isNight ? 1080f : 360f) + Mathf.Clamp01(world.phase01) * 720f;
            int total = Mathf.FloorToInt(minutes) % 1440;
            if (total != shownMinute)
            {
                shownMinute = total;
                clockText = (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
                hourHand.localRotation = Quaternion.Euler(0f, 0f, minutes * 0.5f);
                minuteHand.localRotation = Quaternion.Euler(0f, 0f, total % 60 * 6f);
            }
            PlayerAgent viewer = Game.localPlayer;
            if (pendulum == null || viewer == null || (viewer.transform.position - transform.position).sqrMagnitude > swingLimit * swingLimit) return;
            pendulum.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * Mathf.PI) * 11f);
        }
    }
}
