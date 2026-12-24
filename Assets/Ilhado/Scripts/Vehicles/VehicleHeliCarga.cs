using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class VehicleHeliCarga : VehicleHeli
    {
        const float searchGap = 0.1f;
        const float reelSpeed = 3.4f;
        const float heaviest = 9000f;
        const int operatorSeat = 2;
        const float partTime = 0.5f;
        const float partGap = 1.4f;
        const float partLimit = 8f;

        public Transform winch;
        public TowRope cable;
        public float shortest = 3.4f;
        public float longest = 15f;
        public float carryLength = 4.4f;
        public float catchRadius = 3.4f;

        [NonSerialized] public NetworkVariable<ulong> load = new NetworkVariable<ulong>();

        readonly HashSet<Vehicle> passed = new HashSet<Vehicle>();
        Vehicle held;
        Vehicle candidate;
        Vehicle parting;
        float partedAt;
        float reel = -1f;
        float wantedReel;
        float searchTimer;
        float asked = -10f;
        float fullCruise;
        float fullBoost;
        float fullClimb;
        float fullStrafe;
        float weighed = -1f;
        Vector3 winchLocal;
        bool worked;

        public Vehicle cargo => load.Value != 0 ? Cargo() : null;
        public Vehicle target => candidate;
        public Vector3 winchPoint => simulates && !body.isKinematic ? body.position + body.rotation * winchLocal : transform.TransformPoint(winchLocal);
        public Vector3 winchVelocity => simulates && !body.isKinematic ? body.GetPointVelocity(winchPoint) : velocity;
        protected override bool isQuiet => base.isQuiet && load.Value == 0 && ReferenceEquals(parting, null);
        protected override bool guidesLanding => cargo == null && candidate == null;
        public override float roomNeeded => Mathf.Max(rotorRadius, base.roomNeeded);
        protected override float hangDepth => cargo != null ? Mathf.Max(0f, reel + held.roofHeight - held.shape.min.y - winchLocal.y + 0.9f) : 0f;

        public bool worksWinch
        {
            get
            {
                PlayerAgent local = Game.localPlayer;
                return local != null && local.isAlive && local.seat != null && local.seat.isSeated && local.seat.vehicle == this && (local.seat.index == 0 || local.seat.index == operatorSeat);
            }
        }

        protected override void Awake()
        {
            base.Awake();
            winchLocal = winch != null ? transform.InverseTransformPoint(winch.position) : new Vector3(0f, 2.3f, 0f);
            fullCruise = cruiseSpeed;
            fullBoost = boostSpeed;
            fullClimb = climbSpeed;
            fullStrafe = strafeSpeed;
            wantedReel = carryLength;
        }

        Vehicle Cargo()
        {
            ulong wanted = load.Value;
            if (held != null && held.IsSpawned && held.NetworkObjectId == wanted) return held;
            held = NetworkManager != null && NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(wanted, out NetworkObject found) && found != null ? found.GetComponent<Vehicle>() : null;
            return held;
        }

        public float HangLength(Vehicle hanging)
        {
            if (reel < 0f) reel = Mathf.Clamp(Vector3.Distance(winchPoint, hanging.roofPoint), shortest, longest);
            reel = Mathf.MoveTowards(reel, Mathf.Clamp(wantedReel, shortest, longest), reelSpeed * Time.fixedDeltaTime);
            return reel;
        }

        public void PassBy(Vehicle other, bool solid)
        {
            if (other == null || solid != passed.Contains(other)) return;
            if (solid) passed.Remove(other);
            else passed.Add(other);
            for (int i = 0; i < chassis.Length; i++)
            {
                for (int k = 0; k < other.chassis.Length; k++)
                {
                    if (chassis[i] != null && other.chassis[k] != null) Physics.IgnoreCollision(chassis[i], other.chassis[k], !solid);
                }
            }
        }

        public void LetGo(Vehicle other)
        {
            if (other == null || !passed.Contains(other)) return;
            if (parting != null && parting != other) PassBy(parting, true);
            parting = other;
            partedAt = Time.time;
        }

        void Separate()
        {
            if (ReferenceEquals(parting, null)) return;
            float since = Time.time - partedAt;
            if (parting != null && parting.towedBy.Value != NetworkObjectId)
            {
                if (since < partTime) return;
                Vector3 gap = transform.position - parting.transform.position;
                bool apart = new Vector2(gap.x, gap.z).magnitude > roomNeeded + parting.roomNeeded || gap.y > parting.roofHeight + partGap || gap.y < -roofHeight - partGap;
                if (!apart && since < partLimit) return;
                if (!apart && Overlaps(parting))
                {
                    partedAt = Time.time - partLimit + partTime;
                    return;
                }
                PassBy(parting, true);
            }
            parting = null;
        }

        bool Overlaps(Vehicle other)
        {
            for (int i = 0; i < chassis.Length; i++)
            {
                for (int k = 0; k < other.chassis.Length; k++)
                {
                    Collider mine = chassis[i];
                    Collider theirs = other.chassis[k];
                    if (mine == null || theirs == null || !mine.enabled || !theirs.enabled || !mine.bounds.Intersects(theirs.bounds)) continue;
                    if (Physics.ComputePenetration(mine, mine.transform.position, mine.transform.rotation, theirs, theirs.transform.position, theirs.transform.rotation, out _, out _)) return true;
                }
            }
            return false;
        }

        public override Vector3 SavePosition()
        {
            Vehicle hanging = cargo;
            if (hanging == null || isTowed || isLandedShown) return base.SavePosition();
            Vector3 taken = hanging.SavePosition();
            float room = roomNeeded + hanging.roomNeeded + 1f;
            for (int i = 0; i < 8; i++)
            {
                Vector3 around = taken + Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward * (room + 3f);
                if (!FindPad(around, out Vector3 spot, this)) continue;
                if (new Vector2(spot.x - taken.x, spot.z - taken.z).magnitude < room) continue;
                return new Vector3(spot.x, Game.terrain.GetHeight(spot.x, spot.z) + 0.04f, spot.z);
            }
            return base.SavePosition();
        }

        public override Quaternion SaveRotation() => cargo == null || isTowed || isLandedShown ? base.SaveRotation() : Quaternion.Euler(0f, transform.eulerAngles.y, 0f);

        public override void OnNetworkDespawn()
        {
            if (IsServer) ServerRelease(false);
            passed.Clear();
            parting = null;
            base.OnNetworkDespawn();
        }

        protected override void Animate(float step)
        {
            base.Animate(step);
            if (IsServer) Supervise();
            if (cargo == null) reel = -1f;
            Burden();
            Separate();
            bool works = worksWinch;
            if (works && !worked) HudHook.Show(this);
            worked = works;
            if (works) Work(step);
            else candidate = null;
        }

        void Supervise()
        {
            if (load.Value == 0) return;
            Vehicle hanging = cargo;
            if (hanging == null || hanging.towedBy.Value != NetworkObjectId)
            {
                load.Value = 0;
                return;
            }
            if (!isRunnable || isRotorGone)
            {
                ServerRelease(true);
                return;
            }
            if (hanging.OwnerClientId == OwnerClientId) return;
            if (IsOwner) hanging.NetworkObject.RemoveOwnership();
            else hanging.NetworkObject.ChangeOwnership(OwnerClientId);
        }

        void Burden()
        {
            float share = cargo != null ? Mathf.Clamp01(cargo.body.mass / heaviest) : 0f;
            if (Mathf.Approximately(share, weighed)) return;
            weighed = share;
            cruiseSpeed = fullCruise * Mathf.Lerp(1f, 0.72f, share);
            boostSpeed = fullBoost * Mathf.Lerp(1f, 0.7f, share);
            strafeSpeed = fullStrafe * Mathf.Lerp(1f, 0.7f, share);
            climbSpeed = fullClimb * Mathf.Lerp(1f, 0.74f, share);
        }

        void Work(float step)
        {
            if (cargo != null)
            {
                candidate = null;
                if (simulates && Mathf.Abs(GameInput.scroll) > 0.01f) wantedReel = Mathf.Clamp(wantedReel - Mathf.Sign(GameInput.scroll) * 0.8f, shortest, longest - 3f);
            }
            else
            {
                wantedReel = carryLength;
                searchTimer -= step;
                if (searchTimer <= 0f)
                {
                    searchTimer = searchGap;
                    candidate = isLandedShown || isTowed ? null : FindCatch();
                }
            }
            if (!GameInput.firePressed || Time.time - asked < 0.4f) return;
            asked = Time.time;
            if (cargo != null) ReleaseRpc();
            else if (candidate != null) CatchRpc(candidate.NetworkObjectId);
            else
            {
                Sfx.Play(SfxId.UiError, 0.5f);
                GameEvents.Notify("Desça mais, bem em cima de um veículo, para fisgar.", UiTheme.accent);
            }
        }

        Vehicle FindCatch()
        {
            Vector3 from = winchPoint;
            Vehicle best = null;
            float nearest = float.MaxValue;
            IReadOnlyList<Vehicle> vehicles = all;
            for (int i = 0; i < vehicles.Count; i++)
            {
                Vehicle other = vehicles[i];
                if (!Catchable(other)) continue;
                Vector3 gap = from - other.roofPoint;
                float aside = new Vector2(gap.x, gap.z).magnitude;
                float reach = catchRadius + Mathf.Max(0f, gap.y) * 0.14f + Mathf.Min(other.shape.extents.x, other.shape.extents.z) * 0.6f;
                if (candidate == other) reach *= 1.3f;
                if (gap.y < -0.6f || gap.y > longest || aside > reach || aside >= nearest) continue;
                nearest = aside;
                best = other;
            }
            return best;
        }

        bool Catchable(Vehicle other) => other != null && other != this && other.IsSpawned && other.isRunnable && !other.isTowed && (!(other is VehicleHeliCarga crane) || crane.cargo == null);

        [Rpc(SendTo.Server)]
        void CatchRpc(ulong vehicleId, RpcParams rpcParams = default)
        {
            if (!Handles(rpcParams.Receive.SenderClientId) || load.Value != 0 || !isRunnable || isRotorGone) return;
            if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(vehicleId, out NetworkObject found) || !found.TryGetComponent(out Vehicle other) || !Catchable(other)) return;
            Vector3 gap = transform.TransformPoint(winchLocal) - other.roofPoint;
            float slack = 5f + velocity.magnitude * 0.4f + other.velocity.magnitude * 0.4f;
            if (new Vector2(gap.x, gap.z).magnitude > catchRadius * 1.6f + other.shape.extents.z + slack || gap.y > longest + slack || gap.y < -slack) return;
            ServerCatch(other);
        }

        public bool ServerCatch(Vehicle other)
        {
            if (!IsServer || load.Value != 0 || isTowed || !Catchable(other)) return false;
            if (other is VehicleHeliCarga crane) crane.ServerRelease(false);
            load.Value = other.NetworkObjectId;
            other.ServerHang(this);
            if (other.OwnerClientId != OwnerClientId)
            {
                if (IsOwner) other.NetworkObject.RemoveOwnership();
                else other.NetworkObject.ChangeOwnership(OwnerClientId);
            }
            HookRpc(true, other.roofPoint);
            return true;
        }

        [Rpc(SendTo.Server)]
        void ReleaseRpc(RpcParams rpcParams = default)
        {
            if (Handles(rpcParams.Receive.SenderClientId)) ServerRelease(true);
        }

        public void ServerRelease(bool shown)
        {
            if (!IsServer || load.Value == 0) return;
            Vehicle hanging = cargo;
            load.Value = 0;
            held = null;
            if (hanging != null && hanging.IsSpawned) hanging.ServerHang(null);
            if (shown && IsSpawned) HookRpc(false, hanging != null ? hanging.roofPoint : winchPoint);
        }

        bool Handles(ulong clientId)
        {
            PlayerAgent player = Game.FindPlayer(clientId);
            return player != null && player.isAlive && player.seat != null && player.seat.isSeated && player.seat.vehicle == this && (player.seat.index == 0 || player.seat.index == operatorSeat);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void HookRpc(bool caught, Vector3 point)
        {
            Sfx.PlayAt(caught ? SfxId.ImpactMetal : SfxId.ReloadEnd, point, 1f, caught ? 0.6f : 0.55f);
            if (caught) Sfx.PlayAt(SfxId.CarDoor, point, 0.9f, 0.6f);
            Rattle(caught ? 0.3f : 0.12f);
            if (caught && CombatLibrary.canRender) ShotFx.Impact(ShotSurface.Metal, point, Vector3.up, 40f, null, false);
        }

        public override string SeatHints(int seat) => seat == operatorSeat ? ControlHints(false) : base.SeatHints(seat);

        public override string ControlHints(bool pilot)
        {
            if (pilot) return Tag(GameInput.FireLabel()) + " fisgar   " + Tag(GameInput.RiseLabel()) + " subir   " + Tag(GameInput.CrouchLabel()) + " descer   " + Tag(GameInput.MoveKeys()) + " voar   " + Tag(GameInput.LookKeys()) + " virar   " + Tag(GameInput.BoostKey()) + " acelerar   " + Tag(GameInput.AimLabel()) + " olhar em volta   " + Key(GameButton.Perspective) + " câmera   " + Key(GameButton.Interact) + " sair" + LampHint() + LockKeyHint();
            PlayerAgent local = Game.localPlayer;
            if (local == null || local.seat == null || local.seat.index != operatorSeat) return base.ControlHints(false);
            return Tag(GameInput.FireLabel()) + " fisgar e soltar   " + Key(GameButton.Interact) + " sair   " + Key(GameButton.Perspective) + " câmera";
        }
    }
}
