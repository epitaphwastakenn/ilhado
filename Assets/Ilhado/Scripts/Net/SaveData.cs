using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public class WorldSave
    {
        public const int currentVersion = 1;

        public int version = currentVersion;
        public string worldName;
        public int mapIndex;
        public string mapId;
        public int seed;
        public bool pvp = true;
        public bool coop;
        public float dayLength = WorldConfig.defaultDayLength;
        public float nightLength = WorldConfig.defaultNightLength;
        public int bossIntervalDays = WorldConfig.defaultBossIntervalDays;
        public int day = 1;
        public float cycleTime;
        public long createdTicks;
        public long savedTicks;
        public float playSeconds;
        public List<PlayerSave> players = new List<PlayerSave>();
        public List<GroupSave> groups = new List<GroupSave>();
        public List<StructureSave> structures = new List<StructureSave>();
        public int bossCycle;
        public string bossState;
        public string groundLoot;
        public int doorCount;
        public List<int> doors = new List<int>();
        public List<CrateSave> crates = new List<CrateSave>();

        public void Normalize()
        {
            if (players == null) players = new List<PlayerSave>();
            if (groups == null) groups = new List<GroupSave>();
            if (structures == null) structures = new List<StructureSave>();
            players.RemoveAll(player => player == null || string.IsNullOrEmpty(player.name));
            groups.RemoveAll(group => group == null || group.id <= 0);
            structures.RemoveAll(structure => structure == null);
            if (day < 1) day = 1;
            if (doors == null) doors = new List<int>();
            if (crates == null) crates = new List<CrateSave>();
            crates.RemoveAll(crate => crate == null);
            if (bossState == null) bossState = string.Empty;
        }
    }

    [Serializable]
    public class PlayerSave
    {
        public string name;
        public Vector3 position;
        public float yaw;
        public float health = 100f;
        public float food = 100f;
        public float water = 100f;
        public int groupId;
        public bool alive = true;
        public InventorySave inventory;
        public long lastSeenTicks;
        public float brokenLeg;
    }

    [Serializable]
    public class CrateSave
    {
        public Vector3 position;
        public bool opened;
        public float refillSeconds;
        public InventorySave items;
    }

    [Serializable]
    public class GroupSave
    {
        public int id;
        public string creator;
        public string leader;
        public string name;
        public bool coop;
        public List<string> members = new List<string>();
    }

    public struct WorldSummary
    {
        public string name;
        public string fileName;
        public int mapIndex;
        public string mapName;
        public int day;
        public DateTime lastPlayed;
        public string lastPlayedText;
        public int playerCount;
        public int structureCount;
        public bool fromBackup;

        public string map => mapName;
    }
}
