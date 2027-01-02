using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public enum HuntPhase : byte
    {
        Calm,
        Siren,
        Search,
        Chase
    }

    public sealed class FamilyRecord
    {
        public HuntPhase phase;
        public int level = 1;
        public float wait;
        public float clock;
        public float sirenTimer;
        public float hintTimer;
        public int hints;
        public float spotted;
        public float engaged;
        public bool reinforced;
        public Vector3 spot;
        public readonly List<Enemy> squad = new List<Enemy>();
        public float cover;
        public float trespass;
        public bool warnedRoom;
        public bool dressed;
        public float dressedNotice = -1000f;
        public ushort package;
        public float packageLeft;
        public float packageSeen;
        public float call = -1f;
    }

    public partial class PlayerAgent
    {
        [NonSerialized] public NetworkVariable<int> coverLeft = new NetworkVariable<int>(0);
        [NonSerialized] public NetworkVariable<int> huntState = new NetworkVariable<int>(0);
        [NonSerialized] public NetworkVariable<int> packageLeft = new NetworkVariable<int>(0);

        [NonSerialized] public readonly FamilyRecord family = new FamilyRecord();

        public HuntPhase huntPhase => (HuntPhase)(huntState.Value & 15);
        public int huntLevel => huntState.Value >> 4;

        public void ServerSetCover(float seconds)
        {
            if (!IsServer) return;
            family.cover = float.IsNaN(seconds) ? 0f : Mathf.Clamp(seconds, 0f, MafiaRules.blownSeconds);
            ShareFamily();
        }

        public void ServerTickFamily(float dt)
        {
            if (family.cover > 0f)
            {
                family.cover = Mathf.Max(0f, family.cover - dt);
                if (family.cover <= 0f && MafiaRules.FullSuit(this)) MafiaRules.Tell(this, "A Família esqueceu o seu rosto. O disfarce vale de novo.", UiTheme.good);
            }
            ShareFamily();
        }

        void ShareFamily()
        {
            Share(coverLeft, Mathf.CeilToInt(family.cover));
            Share(huntState, (int)family.phase | family.level << 4);
            Share(packageLeft, family.package != 0 ? Mathf.CeilToInt(Mathf.Max(0f, family.packageLeft)) : 0);
        }

        static void Share(NetworkVariable<int> variable, int value)
        {
            if (variable.Value != value) variable.Value = value;
        }

        public void ServerStoreFamily(PlayerSave record)
        {
            record.huntLevel = family.level;
            record.huntWait = family.wait;
            record.coverLeft = family.cover;
            record.packageLeft = family.package != 0 ? Mathf.Max(1f, family.packageLeft) : 0f;
        }

        public void ServerRestoreFamily(PlayerSave save)
        {
            if (!IsServer) return;
            FamilyHunt.Clear(this);
            family.level = Mathf.Clamp(save.huntLevel, 1, FamilyHunt.highest);
            family.wait = float.IsNaN(save.huntWait) || save.huntWait <= 0f ? 0f : Mathf.Min(save.huntWait, FamilyHunt.longestWait);
            family.packageLeft = float.IsNaN(save.packageLeft) ? 0f : Mathf.Max(0f, save.packageLeft);
            ServerSetCover(save.coverLeft);
        }

        public void ServerSiren(Vector3 place, float volume)
        {
            if (IsServer && IsSpawned) SirenRpc(place, volume);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void SirenRpc(Vector3 place, float volume)
        {
            sirensHeard++;
            Sfx.PlayAt(SfxId.PoliceSiren, place, volume);
        }

        [NonSerialized] public int sirensHeard;

        [Rpc(SendTo.Server)]
        public void DeliverPackageRpc(int target, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId == OwnerClientId) FamilyJobs.ServerDeliver(this, target);
        }
    }
}
