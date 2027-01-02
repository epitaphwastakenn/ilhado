using System;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public struct MountPose : INetworkSerializable, IEquatable<MountPose>
    {
        public float heading;
        public float pace;
        public byte breath;
        public bool rearing;

        public bool Equals(MountPose other) => heading == other.heading && pace == other.pace && breath == other.breath && rearing == other.rearing;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref heading);
            serializer.SerializeValue(ref pace);
            serializer.SerializeValue(ref breath);
            serializer.SerializeValue(ref rearing);
        }
    }

    public partial class PlayerSeat
    {
        const float mountExitDelay = 0.5f;
        const float farthestLag = 3f;
        const float whistlePause = 2.5f;

        readonly NetworkVariable<SeatLink> mountLink = new NetworkVariable<SeatLink>();
        readonly NetworkVariable<MountPose> ridePose = new NetworkVariable<MountPose>(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

        AnimalBehaviour steedShown;
        float mountedAt;
        float headingShown;
        Vector3 feetShown;
        float whistledAt = -10f;
        float whistleAsked = -10f;

        public AnimalBehaviour steed => steedShown;
        public bool isMounting => mountLink.Value.isTaken;
        public bool isMounted => steedShown != null && steedShown.saddleSeat != null && steedShown.riderNow == agent;
        public float mountSeconds => Time.time - mountedAt;
        public MountPose mountPose => ridePose.Value;
        public float mountHeading => headingShown;

        void SpawnMount()
        {
            mountLink.OnValueChanged += OnMountChanged;
            ResolveMount();
        }

        void DespawnMount()
        {
            mountLink.OnValueChanged -= OnMountChanged;
            UnbindMount();
        }

        void OnMountChanged(SeatLink previous, SeatLink next)
        {
            if (previous.vehicle == next.vehicle && previous.placed == next.placed) return;
            UnbindMount();
            if (next.isTaken)
            {
                ResolveMount();
                return;
            }
            if (!previous.isTaken || !next.placed || !IsOwner || agent.motor == null) return;
            leftAt = Time.time;
            float pitch = agent.motor.pitch;
            agent.motor.Teleport(next.exit, next.exitYaw);
            agent.motor.Face(next.exitYaw, pitch);
            if (next.push.sqrMagnitude > 0.01f) agent.motor.AddImpulse(next.push);
        }

        void ResolveMount()
        {
            SeatLink current = mountLink.Value;
            if (!current.isTaken || NetworkManager == null || NetworkManager.SpawnManager == null) return;
            if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(current.vehicle, out NetworkObject found) || found == null) return;
            AnimalBehaviour target = found.GetComponent<AnimalBehaviour>();
            if (target == null) return;
            steedShown = target;
            mountedAt = Time.time;
            headingShown = target.transform.eulerAngles.y;
            feetShown = transform.position;
            target.BindRider(agent);
            Sfx.PlayAt(SfxId.SaddleOn, target.transform.position + Vector3.up, 0.5f, 0.9f, 12f);
        }

        void UnbindMount()
        {
            if (steedShown != null) steedShown.FreeRider(agent);
            steedShown = null;
        }

        void TickMount()
        {
            if (!isMounting) return;
            if (!isMounted) ResolveMount();
            if (IsServer && (!isMounted || !agent.isAlive || steedShown == null || !steedShown.IsSpawned || !steedShown.isAlive))
            {
                bool thrown = agent.isAlive;
                ServerDismount(thrown ? transform.forward * 3f + Vector3.up * 4f : Vector3.zero);
                return;
            }
            if (!IsOwner || !isMounted || !agent.isAlive || agent.motor == null) return;
            MountPose pose = agent.motor.ridePose;
            MountPose sent = ridePose.Value;
            if (Mathf.Abs(Mathf.DeltaAngle(pose.heading, sent.heading)) > 0.4f || Mathf.Abs(pose.pace - sent.pace) > 0.12f || pose.pace == 0f && sent.pace != 0f || pose.breath != sent.breath || pose.rearing != sent.rearing) ridePose.Value = pose;
            if (Time.time - mountedAt < mountExitDelay || Time.time - exitAsked < 0.3f || AimsAtGate() || !GameInput.interactPressed) return;
            exitAsked = Time.time;
            GameInput.SpendInteract();
            DismountRpc();
        }

        bool AimsAtGate()
        {
            PlayerInteractor hand = agent.interactor;
            return hand != null && hand.current != null && hand.canInteract;
        }

        void FollowMount()
        {
            PlayerMotor motor = agent.motor;
            float dt = Time.deltaTime;
            MountPose pose = IsOwner && motor != null ? motor.ridePose : ridePose.Value;
            headingShown = IsOwner ? pose.heading : Mathf.LerpAngle(headingShown, pose.heading, 1f - Mathf.Exp(-13f * dt));
            float drop = IsOwner && motor != null ? motor.rideDrop : 0f;
            steedShown.CarryRider(IsOwner ? transform.position + Vector3.up * drop : SmoothFeet(pose, dt), pose, headingShown, dt);
            if (motor != null) motor.PoseSeat(this);
        }

        Vector3 SmoothFeet(MountPose pose, float dt)
        {
            Vector3 real = transform.position;
            Vector3 stride = Quaternion.Euler(0f, headingShown, 0f) * Vector3.forward * (pose.pace * dt);
            feetShown += stride;
            Vector3 gap = real - feetShown;
            if (gap.sqrMagnitude > farthestLag * farthestLag) feetShown = real;
            else feetShown += new Vector3(gap.x, 0f, gap.z) * (1f - Mathf.Exp(-7f * dt)) + Vector3.up * (gap.y * (1f - Mathf.Exp(-16f * dt)));
            return feetShown;
        }

        public bool ServerMount(AnimalBehaviour target)
        {
            if (!IsServer || target == null || !target.IsSpawned || isBusy || !agent.isAlive || target.isRidden) return false;
            mountLink.Value = new SeatLink { vehicle = target.NetworkObjectId };
            return true;
        }

        [Rpc(SendTo.Server)]
        void DismountRpc(RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId == OwnerClientId) ServerDismount(Vector3.zero);
        }

        public void ServerDismount(Vector3 push)
        {
            if (!IsServer || !isMounting) return;
            ServerDismountAt(MountExit(), transform.eulerAngles.y, push);
        }

        void ServerDismountAt(Vector3 point, float yaw, Vector3 push) => mountLink.Value = new SeatLink { placed = true, exit = point, exitYaw = yaw, push = push };

        Vector3 MountExit()
        {
            Vector3 feet = transform.position;
            Quaternion way = Quaternion.Euler(0f, headingShown, 0f);
            float aside = 1.05f;
            float along = steedShown != null ? steedShown.kind.length * 0.5f + 0.8f : 2f;
            for (int i = 0; i < 4; i++)
            {
                Vector3 offset = way * (i == 0 ? Vector3.left * aside : i == 1 ? Vector3.right * aside : i == 2 ? Vector3.back * along : Vector3.forward * along);
                if (Physics.Linecast(feet + Vector3.up * 1.1f, feet + offset + Vector3.up * 1.1f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                if (!Physics.Raycast(feet + offset + Vector3.up * 1.6f, Vector3.down, out RaycastHit hit, 3.4f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                Vector3 spot = hit.point + Vector3.up * 0.06f;
                if (Game.terrain != null) spot.y = Mathf.Max(spot.y, Mathf.Min(feet.y, Game.terrain.WaterLevelAt(spot.x, spot.z) - 1.1f));
                if (!Physics.CheckCapsule(spot + Vector3.up * 0.42f, spot + Vector3.up * 1.4f, 0.32f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return spot;
            }
            return feet + Vector3.up * 0.1f;
        }

        public void AskKick()
        {
            if (IsOwner && isMounted) KickRpc();
        }

        [Rpc(SendTo.Server)]
        void KickRpc(RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId == OwnerClientId && isMounted) steedShown.ServerKick(agent);
        }

        public void AskWhistle()
        {
            if (!IsOwner || Time.time - whistleAsked < whistlePause) return;
            whistleAsked = Time.time;
            WhistleRpc();
        }

        [Rpc(SendTo.Server)]
        void WhistleRpc(RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || Time.time - whistledAt < whistlePause * 0.8f || !agent.isAlive) return;
            whistledAt = Time.time;
            WhistleFxRpc();
            AnimalFarm.ServerWhistle(agent);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void WhistleFxRpc()
        {
            Sfx.PlayAt(SfxId.CallWhistle, agent.eyePosition);
        }
    }
}
