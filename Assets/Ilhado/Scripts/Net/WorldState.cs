using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(-120)]
    public class WorldState : NetworkBehaviour
    {
        public NetworkVariable<FixedString64Bytes> worldName = new NetworkVariable<FixedString64Bytes>();
        public NetworkVariable<int> mapIndex = new NetworkVariable<int>();
        public NetworkVariable<int> seed = new NetworkVariable<int>();
        public NetworkVariable<int> worldGeneration = new NetworkVariable<int>(SaveMigration.currentGeneration);
        public NetworkVariable<int> deadzoneSlot = new NetworkVariable<int>(-1);
        public NetworkVariable<int> deadzoneAnnexes = new NetworkVariable<int>(-1);
        public NetworkVariable<bool> pvp = new NetworkVariable<bool>(true);
        public NetworkVariable<bool> coop = new NetworkVariable<bool>(false);
        public NetworkVariable<int> day = new NetworkVariable<int>(1);
        public NetworkVariable<double> cycleAnchor = new NetworkVariable<double>();
        public NetworkVariable<float> dayLength = new NetworkVariable<float>(WorldConfig.defaultDayLength);
        public NetworkVariable<float> nightLength = new NetworkVariable<float>(WorldConfig.defaultNightLength);
        public NetworkVariable<int> bossIntervalDays = new NetworkVariable<int>(WorldConfig.defaultBossIntervalDays);

        public NetworkVariable<FixedString64Bytes> worldKey = new NetworkVariable<FixedString64Bytes>();

        readonly NetworkVariable<int> zoneRamp = new NetworkVariable<int>(-1);

        public int zoneRampLength => zoneRamp.Value;

        static readonly string[] twoDigits = BuildTwoDigits();

        WorldConfig pendingConfig;
        int pendingDay = 1;
        float pendingCycleTime;
        bool configurePending;
        bool serverContentPending;
        bool sitesOpened;
        bool lastNight;
        int lastDay;
        bool phaseTracking;
        int clockMinute = -1;
        string clockCache = "06:00";

        public bool isReady { get; private set; }
        public bool contentReady { get; private set; }
        public string worldNameText => worldName.Value.ToString();

        public MapDefinition map => Game.data != null ? Game.data.Map(mapIndex.Value) : null;
        public float cycleLength => SafeDayLength + SafeNightLength;
        public float cycleTime => Mathf.Clamp((float)(Now() - cycleAnchor.Value), 0f, cycleLength);
        public bool isNight => cycleTime >= SafeDayLength;
        public float hours
        {
            get
            {
                float value = isNight ? 18f + 12f * phase01 : 6f + 12f * phase01;
                return value >= 24f ? value - 24f : value;
            }
        }

        public float phase01
        {
            get
            {
                float time = cycleTime;
                float length = SafeDayLength;
                return time < length ? time / length : Mathf.Clamp01((time - length) / SafeNightLength);
            }
        }

        public float timeUntilPhaseChange
        {
            get
            {
                float time = cycleTime;
                float length = SafeDayLength;
                return time < length ? length - time : Mathf.Max(0f, cycleLength - time);
            }
        }

        public int daysUntilBoss
        {
            get
            {
                int interval = Mathf.Max(1, bossIntervalDays.Value);
                int current = Mathf.Max(1, day.Value);
                return (interval - current % interval) % interval;
            }
        }

        public string clockText
        {
            get
            {
                int minute = Mathf.Clamp(Mathf.FloorToInt(hours * 60f), 0, 1439);
                if (minute != clockMinute)
                {
                    clockMinute = minute;
                    clockCache = twoDigits[minute / 60] + ":" + twoDigits[minute % 60];
                }
                return clockCache;
            }
        }

        float SafeDayLength => Mathf.Max(1f, dayLength.Value);
        float SafeNightLength => Mathf.Max(1f, nightLength.Value);

        public void Configure(WorldConfig config, int startDay, float startCycleTime)
        {
            pendingConfig = config.Sanitized();
            pendingDay = Mathf.Max(1, startDay);
            pendingCycleTime = Mathf.Max(0f, startCycleTime);
            configurePending = true;
            if (IsSpawned && IsServer) ApplyConfiguration();
        }

        public override void OnNetworkSpawn()
        {
            if (IsServer && configurePending) ApplyConfiguration();
            if (IsServer && Game.save != null) Game.save.capturing += KeepDeadzone;
            Game.world = this;
            lastNight = isNight;
            lastDay = day.Value;
            phaseTracking = true;
            GenerateLocalWorld();
            if (IsServer) serverContentPending = true;
            if (Game.session != null) Game.session.OnWorldSpawned(this);
        }

        public override void OnNetworkDespawn()
        {
            phaseTracking = false;
            if (Game.save != null) Game.save.capturing -= KeepDeadzone;
            if (Game.world == this) Game.world = null;
        }

        void Update()
        {
            if (!IsSpawned) return;
            if (IsServer)
            {
                if (serverContentPending && (Game.worldReady || Game.terrain == null || isReady)) SpawnServerContent();
                AdvanceCycle();
            }
            if (phaseTracking) TrackPhase();
        }

        public void SkipToNight()
        {
            if (!IsServer || !IsSpawned) return;
            cycleAnchor.Value = Now() - SafeDayLength;
        }

        public void SkipToDay()
        {
            if (!IsServer || !IsSpawned) return;
            day.Value = Mathf.Max(1, day.Value) + 1;
            cycleAnchor.Value = Now();
        }

        public void SetPvp(bool enabled)
        {
            if (!IsServer || pvp.Value == enabled) return;
            pvp.Value = enabled;
            if (Game.chat != null) Game.chat.ServerAnnounce(enabled ? "PvP ATIVADO: jogadores podem se ferir (exceto na zona segura do comerciante)." : "PvP desativado: jogadores não se ferem.");
        }

        public void ServerNotifyPlaced(ulong clientId)
        {
            if (!IsServer || !IsSpawned || !NetworkManager.ConnectedClients.ContainsKey(clientId)) return;
            PlacedRpc(RpcTarget.Single(clientId, RpcTargetUse.Temp));
        }

        [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
        void PlacedRpc(RpcParams rpcParams)
        {
            if (Game.session != null) Game.session.OnLocalPlayerPlaced();
        }

        void ApplyConfiguration()
        {
            configurePending = false;
            WorldConfig clean = pendingConfig;
            worldName.Value = NetText.ToFixed64(clean.worldName);
            worldKey.Value = NetText.ToFixed64(Game.save != null ? Game.save.currentWorldKey : PlayerIdentity.NewWorldKey());
            mapIndex.Value = clean.mapIndex;
            seed.Value = clean.seed;
            worldGeneration.Value = clean.worldGeneration;
            choices = Game.session != null && Game.session.choices != null ? Game.session.choices : new HostChoices(Game.save != null ? Game.save.current : null);
            deadzoneSlot.Value = choices.deadzoneSlot;
            deadzoneAnnexes.Value = choices.deadzoneAnnexes;
            zoneRamp.Value = choices.zoneRamp;
            pvp.Value = clean.pvp;
            coop.Value = clean.coop;
            dayLength.Value = clean.dayLength;
            nightLength.Value = clean.nightLength;
            bossIntervalDays.Value = clean.bossIntervalDays;
            day.Value = pendingDay;
            float offset = Mathf.Clamp(pendingCycleTime, 0f, Mathf.Max(0f, clean.dayLength + clean.nightLength - 0.5f));
            cycleAnchor.Value = Now() - offset;
        }

        void GenerateLocalWorld()
        {
            MapDefinition definition = map;
            if (Game.terrain == null || definition == null)
            {
                Debug.LogError("[Mundo] Sem TerrainGenerator ou mapa " + mapIndex.Value + " para gerar o mundo.");
                isReady = true;
                return;
            }
            if (Game.terrain.Take(ticket))
            {
                isReady = true;
                return;
            }
            Debug.Log("[Mundo] o mundo não estava pronto; gerando de uma vez.");
            float started = Time.realtimeSinceStartup;
            Game.terrain.guestChooser = ChooseDeadzone;
            Game.terrain.annexChooser = ChooseAnnexes;
            Game.terrain.rampChooser = ChooseRamp;
            try
            {
                Game.terrain.GenerateWorld(definition, seed.Value, worldGeneration.Value);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                GameEvents.Notify("Falha ao gerar o mundo. Veja o log.", UiTheme.bad);
            }
            isReady = true;
            Debug.Log("[Mundo] " + definition.displayName + " (semente " + seed.Value + ") gerado em " + Mathf.RoundToInt((Time.realtimeSinceStartup - started) * 1000f) + " ms.");
        }

        void KeepDeadzone(WorldSave save)
        {
            save.deadzoneSlot = deadzoneSlot.Value;
            save.deadzoneAnnexes = deadzoneAnnexes.Value;
            save.deadzonePlan = choices != null ? choices.annexPlan : 0;
            save.zoneRamp = zoneRamp.Value;
        }

        int ChooseRamp(IReadOnlyList<int> lengths)
        {
            if (IsServer) zoneRamp.Value = choices.ChooseRamp(lengths);
            return zoneRamp.Value;
        }

        HostChoices choices;

        public WorldTicket ticket => new WorldTicket { mapIndex = mapIndex.Value, seed = seed.Value, worldGeneration = worldGeneration.Value, deadzoneSlot = deadzoneSlot.Value, deadzoneAnnexes = deadzoneAnnexes.Value, zoneRamp = zoneRamp.Value, worldName = worldNameText };

        int ChooseAnnexes(IReadOnlyList<DeadzoneDistrict> spots)
        {
            if (IsServer) deadzoneAnnexes.Value = choices.ChooseAnnexes(spots);
            return deadzoneAnnexes.Value;
        }

        int ChooseDeadzone(IReadOnlyList<Vector3> spots)
        {
            if (IsServer) deadzoneSlot.Value = choices.ChooseDeadzone(spots);
            return deadzoneSlot.Value;
        }

        void SpawnServerContent()
        {
            if (!sitesOpened)
            {
                sitesOpened = true;
                if (Game.pois == null) return;
                try
                {
                    Game.pois.SpawnServerContent();
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
                return;
            }
            serverContentPending = false;
            if (Game.save != null)
            {
                try
                {
                    Game.save.RestoreWorldContent();
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
            if (VehicleSystem.instance != null)
            {
                try
                {
                    VehicleSystem.instance.ServerPopulate(Game.save != null ? Game.save.current : null);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
            contentReady = true;
            if (Game.session != null) Game.session.OnWorldContentReady(this);
        }

        void AdvanceCycle()
        {
            double now = Now();
            double elapsed = now - cycleAnchor.Value;
            float length = cycleLength;
            if (elapsed < -length)
            {
                cycleAnchor.Value = now;
                return;
            }
            int guard = 0;
            while (elapsed >= length && guard < 16)
            {
                cycleAnchor.Value += length;
                day.Value = Mathf.Max(1, day.Value) + 1;
                elapsed -= length;
                guard++;
            }
        }

        void TrackPhase()
        {
            bool night = isNight;
            int currentDay = day.Value;
            if (night == lastNight && currentDay == lastDay) return;
            bool newDay = currentDay != lastDay;
            lastNight = night;
            lastDay = currentDay;
            GameEvents.RaiseDayPhaseChanged(currentDay, night);
            AnnounceBossCountdown(night, newDay);
        }

        void AnnounceBossCountdown(bool night, bool newDay)
        {
            if (night || !newDay) return;
            int until = daysUntilBoss;
            if (until == 0) GameEvents.Notify("Hoje é dia de chefe! Preparem-se.", UiTheme.bad);
            else if (until == 1) GameEvents.Notify("O chefe chega amanhã.", UiTheme.accent);
        }

        double Now()
        {
            NetworkManager network = IsSpawned ? NetworkManager : null;
            return network != null ? network.ServerTime.Time : 0d;
        }

        static string[] BuildTwoDigits()
        {
            var values = new string[60];
            for (int i = 0; i < values.Length; i++) values[i] = i < 10 ? "0" + i : i.ToString();
            return values;
        }
    }
}
