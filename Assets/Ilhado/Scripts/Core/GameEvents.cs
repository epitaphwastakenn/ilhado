using System;
using Unity.Collections;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public struct KillFeedEntry : INetworkSerializable
    {
        public FixedString64Bytes killer;
        public FixedString64Bytes victim;
        public ushort weaponItem;
        public bool headshot;
        public AttackerKind killerKind;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref killer);
            serializer.SerializeValue(ref victim);
            serializer.SerializeValue(ref weaponItem);
            serializer.SerializeValue(ref headshot);
            serializer.SerializeValue(ref killerKind);
        }
    }

    public enum ChatChannel : byte
    {
        Global,
        Group,
        System
    }

    public struct ChatEntry : INetworkSerializable
    {
        public FixedString64Bytes sender;
        public FixedString512Bytes text;
        public ChatChannel channel;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref sender);
            serializer.SerializeValue(ref text);
            serializer.SerializeValue(ref channel);
        }
    }

    [NoAutoStaticsCleanup]
    public static class GameEvents
    {
        public static event Action<PlayerAgent> playerAdded;
        public static event Action<PlayerAgent> playerRemoved;
        public static event Action<PlayerAgent> localPlayerReady;
        public static event Action worldReady;
        public static event Action<HitConfirm> hitConfirmed;
        public static event Action<DamageInfo> localDamaged;
        public static event Action<string> localDied;
        public static event Action localRespawned;
        public static event Action<KillFeedEntry> killFeed;
        public static event Action<ChatEntry> chatReceived;
        public static event Action<string, Color> notified;
        public static event Action localInventoryChanged;
        public static event Action<ContainerBase> containerOpened;
        public static event Action containerClosed;
        public static event Action<string, Vector3> bossAnnounced;
        public static event Action<string, string> bossDefeated;
        public static event Action<string> nightOmen;
        public static event Action<string, Color> proclaimed;
        public static event Action<Vector3, HollowGuardEvent> guardStruck;
        public static event Action<int, bool> dayPhaseChanged;
        public static event Action<string> connectionStatus;
        public static event Action sessionEnded;
        public static event Action<ushort, int, int, Vector3> resourceGained;

        public static void RaisePlayerAdded(PlayerAgent player) => playerAdded?.Invoke(player);
        public static void RaisePlayerRemoved(PlayerAgent player) => playerRemoved?.Invoke(player);
        public static void RaiseLocalPlayerReady(PlayerAgent player) => localPlayerReady?.Invoke(player);
        public static void RaiseWorldReady() => worldReady?.Invoke();
        public static void RaiseHitConfirmed(HitConfirm hit) => hitConfirmed?.Invoke(hit);
        public static void RaiseLocalDamaged(DamageInfo info) => localDamaged?.Invoke(info);
        public static void RaiseLocalDied(string killer) => localDied?.Invoke(killer);
        public static void RaiseLocalRespawned() => localRespawned?.Invoke();
        public static void RaiseKillFeed(KillFeedEntry entry) => killFeed?.Invoke(entry);
        public static void RaiseChatReceived(ChatEntry entry) => chatReceived?.Invoke(entry);
        public static void Notify(string text, Color color) => notified?.Invoke(text, color);
        public static void Notify(string text) => notified?.Invoke(text, UiTheme.text);
        public static void RaiseLocalInventoryChanged() => localInventoryChanged?.Invoke();
        public static void RaiseContainerOpened(ContainerBase container) => containerOpened?.Invoke(container);
        public static void RaiseContainerClosed() => containerClosed?.Invoke();
        public static void RaiseBossAnnounced(string bossName, Vector3 position) => bossAnnounced?.Invoke(bossName, position);
        public static void RaiseBossDefeated(string bossName, string killer) => bossDefeated?.Invoke(bossName, killer);
        public static void RaiseNightOmen(string line) => nightOmen?.Invoke(line);
        public static void Proclaim(string line, Color color) => proclaimed?.Invoke(line, color);
        public static void RaiseGuardStruck(Vector3 direction, HollowGuardEvent what) => guardStruck?.Invoke(direction, what);
        public static void RaiseDayPhaseChanged(int day, bool night) => dayPhaseChanged?.Invoke(day, night);
        public static void RaiseConnectionStatus(string status) => connectionStatus?.Invoke(status);
        public static void RaiseSessionEnded() => sessionEnded?.Invoke();
        public static void RaiseResourceGained(ushort item, int amount, int total, Vector3 point) => resourceGained?.Invoke(item, amount, total, point);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            playerAdded = null;
            playerRemoved = null;
            localPlayerReady = null;
            worldReady = null;
            hitConfirmed = null;
            localDamaged = null;
            localDied = null;
            localRespawned = null;
            killFeed = null;
            chatReceived = null;
            notified = null;
            localInventoryChanged = null;
            containerOpened = null;
            containerClosed = null;
            bossAnnounced = null;
            bossDefeated = null;
            nightOmen = null;
            proclaimed = null;
            guardStruck = null;
            dayPhaseChanged = null;
            connectionStatus = null;
            sessionEnded = null;
            resourceGained = null;
        }
    }
}
