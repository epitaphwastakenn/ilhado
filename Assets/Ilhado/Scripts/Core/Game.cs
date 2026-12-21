using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class Game
    {
        public static GameDatabase data;
        public static ItemDatabase items;
        public static SessionManager session;
        public static WorldState world;
        public static TerrainGenerator terrain;
        public static PoiGenerator pois;
        public static ResourceSystem resources;
        public static DayNightCycle dayNight;
        public static PlayerAgent localPlayer;
        public static readonly List<PlayerAgent> players = new List<PlayerAgent>();
        public static EnemyManager enemies;
        public static BossDirector bosses;
        public static BuildingSystem building;
        public static ProjectileSystem projectiles;
        public static GroupManager groups;
        public static ChatSystem chat;
        public static SaveSystem save;
        public static UiRoot ui;
        public static PixelRenderer pixels;

        public static NetworkManager network => NetworkManager.Singleton;
        public static bool isOnline => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
        public static bool isServer => NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer;
        public static bool isClient => NetworkManager.Singleton != null && NetworkManager.Singleton.IsClient;
        public static bool isHost => NetworkManager.Singleton != null && NetworkManager.Singleton.IsHost;
        public static ulong localClientId => NetworkManager.Singleton != null ? NetworkManager.Singleton.LocalClientId : DamageInfo.noClient;
        public static bool worldReady => terrain != null && terrain.isGenerated;

        public static PlayerAgent FindPlayer(ulong clientId)
        {
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player != null && player.OwnerClientId == clientId) return player;
            }
            return null;
        }

        public static PlayerAgent FindPlayerByName(string playerName)
        {
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player != null && player.displayName == playerName) return player;
            }
            return null;
        }

        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            data = null;
            items = null;
            session = null;
            world = null;
            terrain = null;
            pois = null;
            resources = null;
            dayNight = null;
            localPlayer = null;
            players.Clear();
            enemies = null;
            bosses = null;
            building = null;
            projectiles = null;
            groups = null;
            chat = null;
            save = null;
            ui = null;
            pixels = null;
        }
    }
}
