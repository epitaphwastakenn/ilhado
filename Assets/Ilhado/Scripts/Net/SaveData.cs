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
        public List<ServedSave> served = new List<ServedSave>();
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
        public string altarState;
        public string groundLoot;
        public int doorCount;
        public List<int> doors = new List<int>();
        public List<CrateSave> crates = new List<CrateSave>();
        public int saveFormat;
        public string gameVersion;
        public int worldGeneration;
        public string importedFrom;
        public string weatherState;
        public bool vehiclesKnown;
        public bool boatsKnown;
        public List<VehicleSave> vehicles = new List<VehicleSave>();
        public int deadzoneSlot = -1;
        public string worldKey;
        public List<BagSave> bags = new List<BagSave>();
        public int deadzoneAnnexes = -1;
        public int deadzonePlan;
        public string secretState;
        public string moleState;
        public string supplyState;
        public int zoneRamp = -1;
        public List<MarkSave> marks = new List<MarkSave>();
        public int mapRevision;
        public string treasureState;
        public bool mafiaVault;
        public string auroraState;
        public List<CropSave> crops = new List<CropSave>();
        public List<AnimalSave> herd = new List<AnimalSave>();
        [NonSerialized] public bool refitted;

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
            if (gameVersion == null) gameVersion = string.Empty;
            if (importedFrom == null) importedFrom = string.Empty;
            if (vehicles == null) vehicles = new List<VehicleSave>();
            vehicles.RemoveAll(vehicle => vehicle == null || string.IsNullOrEmpty(vehicle.kind));
            if (worldKey == null) worldKey = string.Empty;
            if (bags == null) bags = new List<BagSave>();
            bags.RemoveAll(bag => bag == null || bag.items == null || bag.items.isEmpty);
            if (herd == null) herd = new List<AnimalSave>();
            herd.RemoveAll(animal => animal == null || string.IsNullOrEmpty(animal.id));
            if (marks == null) marks = new List<MarkSave>();
            marks.RemoveAll(mark => mark == null || mark.id <= 0 || string.IsNullOrEmpty(mark.owner));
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
        public string pendingNotice;
        public string profileKey;
        public bool admin;
        public float temporaryHealth;
        public float numb;
        public int reputation;
        public int bounty;
        public float bountyRest;
        public int huntLevel;
        public float huntWait;
        public float coverLeft;
        public float packageLeft;

        public PlayerSave Copy() => (PlayerSave)MemberwiseClone();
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
    public class VehicleSave
    {
        public string kind;
        public string spot;
        public Vector3 position;
        public Quaternion rotation = Quaternion.identity;
        public float health;
        public float fuel;
        public int paint;
        public bool destroyed;
        public float respawnSeconds;
        public InventorySave storage;
        public bool locked;
        public string lockOwner;
        public int lockGroup;
        public bool rotorBroken;
        public int[] rounds;
        public bool boatMotor;
        public int boatHold;
        public Vector3 boatHoldPoint;
        public string boatSleeper;
        public InventorySave boatStorage;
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
        public string gameVersion;
        public string importedFrom;
        public bool isNewer;

        public string map => mapName;
    }
}
