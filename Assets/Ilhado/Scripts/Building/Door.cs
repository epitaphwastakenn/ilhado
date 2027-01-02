using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class Door : NetworkBehaviour, IInteractable
    {
        public Transform hinge;
        public Transform twinHinge;
        public bool bothWays;
        public float gapWidth;
        public string noun = "porta";
        public float openAngle = 100f;
        public float swingSpeed = 6f;
        public float interactRange = 3.5f;

        public NetworkVariable<bool> open = new NetworkVariable<bool>(false);
        public NetworkVariable<bool> away = new NetworkVariable<bool>(false);

        StructurePiece piece;
        float angle;
        float targetAngle;
        float nextRequestTime;
        float nextLockedFeedback;
        bool animating;
        float rattle;
        float rattleSeed;
        float askedAt = -10f;
        float openedAt = -10f;
        Collider[] leaves;
        readonly DoorPass pass = new DoorPass();

        float swingAngle => bothWays && away.Value ? -openAngle : openAngle;
        public bool isOpen => open.Value;
        public bool isPassable => pass.isActive;

        void Awake()
        {
            piece = GetComponent<StructurePiece>();
            if (hinge != null) leaves = hinge.GetComponentsInChildren<Collider>(true);
            if (hinge != null && twinHinge != null) leaves = leaves.Concat(twinHinge.GetComponentsInChildren<Collider>(true)).ToArray();
        }

        public override void OnNetworkSpawn()
        {
            open.OnValueChanged += OnOpenChanged;
            SpawnLock();
            targetAngle = open.Value ? swingAngle : 0f;
            angle = targetAngle;
            ApplyAngle();
        }

        public override void OnNetworkDespawn()
        {
            open.OnValueChanged -= OnOpenChanged;
            pass.End();
            DespawnLock();
        }

        void Update()
        {
            TickHold();
            TickRattle();
            pass.Tick(animating);
            if (!animating)
            {
                if (!holding && rattle <= 0f && !pass.isActive) enabled = false;
                return;
            }
            angle = Mathf.MoveTowards(angle, targetAngle, openAngle * swingSpeed * Time.deltaTime * (0.35f + 0.65f * Mathf.Abs(targetAngle - angle) / Mathf.Max(1f, openAngle)));
            if (Mathf.Abs(angle - targetAngle) < 0.05f)
            {
                angle = targetAngle;
                animating = false;
            }
            ApplyAngle();
        }

        void Stir()
        {
            if (!enabled) enabled = true;
        }

        public void Rattle(float strength)
        {
            if (hinge == null || animating) return;
            if (rattle < 0.05f)
            {
                rattleSeed = Random.Range(0f, 90f);
                Sfx.PlayAt(SfxId.DoorLocked, transform.position + Vector3.up * 1.1f, Mathf.Clamp01(strength * 0.9f), Random.Range(0.7f, 0.85f));
            }
            rattle = Mathf.Max(rattle, Mathf.Clamp01(strength));
            Stir();
        }

        void TickRattle()
        {
            if (rattle <= 0f) return;
            rattle = Mathf.MoveTowards(rattle, 0f, Time.deltaTime * 1.1f);
            if (animating || hinge == null) return;
            float swing = (Mathf.PerlinNoise(Time.time * 17f, rattleSeed) - 0.5f) * rattle * (open.Value ? 9f : 2.6f);
            hinge.localRotation = Quaternion.Euler(0f, angle + swing, 0f);
            if (twinHinge != null) twinHinge.localRotation = Quaternion.Euler(0f, -angle - swing, 0f);
        }

        public string GetPrompt(PlayerAgent viewer)
        {
            if (viewer == null || (piece != null && !piece.isAlive)) return null;
            if (!IsAllowed(viewer)) return LockedPrompt();
            if (IsLockOwner(viewer)) return (open.Value ? "[E] Fechar " : "[E] Abrir ") + noun + " · segure para a tranca";
            return (open.Value ? "[E] Fechar " : "[E] Abrir ") + noun;
        }

        public bool CanInteract(PlayerAgent viewer)
        {
            return viewer != null && viewer.isAlive && (piece == null || piece.isAlive);
        }

        public void Interact(PlayerAgent viewer)
        {
            if (!CanInteract(viewer)) return;
            if (!IsAllowed(viewer))
            {
                if (lockKind.Value == DoorLockKind.Keypad && lockHasCode.Value) OpenLockScreen();
                else LockedFeedback();
                return;
            }
            if (IsLockOwner(viewer))
            {
                holding = true;
                holdStart = Time.time;
                Stir();
                return;
            }
            AskToggle();
        }

        void AskToggle()
        {
            askedAt = Time.time;
            ToggleRpc();
        }

        [Rpc(SendTo.Server)]
        void ToggleRpc(RpcParams rpcParams = default)
        {
            ulong sender = rpcParams.Receive.SenderClientId;
            PlayerAgent player = Game.FindPlayer(sender);
            if (player == null || !player.isAlive || (piece != null && !piece.isAlive)) return;
            if (Time.time < nextRequestTime) return;
            nextRequestTime = Time.time + 0.25f;
            Vector3 middle = transform.position + Vector3.up * (BuildingSystem.doorHeight * 0.5f);
            if (Vector3.Distance(player.eyePosition, middle) > interactRange + 1.5f || !InteractSight.ServerReaches(player, this)) return;
            if (!IsAllowed(player))
            {
                LockedRpc(RpcTarget.Single(sender, RpcTargetUse.Temp));
                return;
            }
            if (bothWays && !open.Value) away.Value = transform.InverseTransformPoint(player.transform.position).z < 0f;
            open.Value = !open.Value;
        }

        [Rpc(SendTo.SpecifiedInParams)]
        void LockedRpc(RpcParams rpcParams)
        {
            LockedFeedback();
        }

        void LockedFeedback()
        {
            if (Time.time < nextLockedFeedback) return;
            nextLockedFeedback = Time.time + 0.6f;
            Sfx.PlayAt(SfxId.DoorLocked, transform.position + Vector3.up * 1.1f);
            GameEvents.Notify("Porta trancada", UiTheme.bad);
        }

        void OnOpenChanged(bool previous, bool current)
        {
            targetAngle = current ? swingAngle : 0f;
            animating = true;
            openedAt = current ? Time.time : -10f;
            pass.Begin(leaves, current && Time.time - askedAt < DoorPass.askWindow ? DoorPass.openerSeconds : 0f);
            Stir();
            FarmFences.MarkDirty();
            Sfx.PlayAt(bothWays ? current ? SfxId.GateOpen : SfxId.GateClose : current ? SfxId.DoorOpen : SfxId.DoorClose, transform.position + Vector3.up * 1.1f);
            if (Game.building != null) Game.building.MarkPhysicsDirty();
        }

        void ApplyAngle()
        {
            if (hinge != null) hinge.localRotation = Quaternion.Euler(0f, angle, 0f);
            if (twinHinge != null) twinHinge.localRotation = Quaternion.Euler(0f, -angle, 0f);
            if (Game.building != null) Game.building.MarkPhysicsDirty();
        }
    }
}
