using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    public partial class AuroraNet
    {
        const float lookEvery = 3f;
        const float huddle = 60f;
        const int patrolLimit = 8;
        const float firstCatch = 9f;
        const float catchEvery = 150f;
        const float leastTuning = 0.9f;

        readonly Dictionary<ulong, float> tuning = new Dictionary<ulong, float>();
        readonly List<AuroraPatrol> squads = new List<AuroraPatrol>();
        readonly List<int> heard = new List<int>();
        bool restored;
        float nextLook;
        double nextCatch;

        void ServerTick()
        {
            if (!restored) ServerRestore(Game.save != null && Game.save.current != null ? Game.save.current.auroraState : null);
            if (state.Value.until <= 0d) return;
            if (!isOn)
            {
                ServerFall();
                return;
            }
            if (Time.time >= nextLook)
            {
                nextLook = Time.time + lookEvery;
                ServerLook();
            }
            if (clock < nextCatch) return;
            nextCatch = clock + catchEvery;
            ServerCatch(PickNote());
        }

        void ServerLook()
        {
            var next = new AuroraIntel();
            SupplyDropSystem supply = SupplyDropSystem.instance;
            if (supply != null && supply.ServerForecast(out Vector3 spot, out float wait))
            {
                next.hasDrop = true;
                next.drop = spot;
                next.dropAt = Rounded(clock + wait, intel.Value.dropAt);
            }
            WeatherSystem weather = WeatherSystem.instance;
            if (weather != null && weather.nextEventAt > 0d)
            {
                next.sky = weather.ServerForecast();
                next.skyAt = weather.nextEventAt;
            }
            if (!next.Equals(intel.Value)) intel.Value = next;
            GatherSquads();
            for (int i = 0; i < squads.Count; i++)
            {
                if (i >= patrols.Count) patrols.Add(squads[i]);
                else if (patrols[i].officers != squads[i].officers || (patrols[i].position - squads[i].position).sqrMagnitude > 4f) patrols[i] = squads[i];
            }
            while (patrols.Count > squads.Count) patrols.RemoveAt(patrols.Count - 1);
        }

        static double Rounded(double value, double last) => Math.Abs(value - last) < 4d ? last : value;

        void GatherSquads()
        {
            squads.Clear();
            if (Game.enemies == null) return;
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = 0; i < all.Count; i++)
            {
                Enemy officer = all[i];
                if (officer == null || !officer.isPolice || !officer.isAlive) continue;
                Vector3 place = officer.transform.position;
                int home = -1;
                for (int k = 0; k < squads.Count && home < 0; k++) if ((squads[k].position - place).sqrMagnitude < huddle * huddle) home = k;
                if (home >= 0)
                {
                    AuroraPatrol squad = squads[home];
                    squad.position = (squad.position * squad.officers + place) / (squad.officers + 1);
                    squad.officers++;
                    squads[home] = squad;
                }
                else if (squads.Count < patrolLimit) squads.Add(new AuroraPatrol { position = place, officers = 1 });
            }
        }

        int PickNote()
        {
            int count = AuroraNotes.count;
            int pick = Random.Range(0, count);
            for (int i = 0; i < count && (heard.Contains(pick) || !AuroraNotes.Fits(pick, intel.Value)); i++) pick = (pick + 1) % count;
            heard.Add(pick);
            if (heard.Count > count * 3 / 4) heard.RemoveAt(0);
            return pick;
        }

        public void ServerCatch(int number) => caught.Value = new AuroraCatch { number = (ushort)number, at = clock };

        void ServerFall()
        {
            state.Value = new AuroraState { since = clock, rest = state.Value.rest };
            intel.Value = default;
            caught.Value = default;
            patrols.Clear();
        }

        bool Allowed(ulong client, Vector3 spot)
        {
            if (!exists || isOn || isResting) return false;
            PlayerAgent player = Game.FindPlayer(client);
            return player != null && player.isAlive && (player.transform.position - spot).sqrMagnitude < (reach + 2f) * (reach + 2f);
        }

        [Rpc(SendTo.Server)]
        public void PowerRpc(int relay, RpcParams rpcParams = default)
        {
            ulong client = rpcParams.Receive.SenderClientId;
            if (relay < 0 || relay >= relays.Count || IsPowered(relay) || !Allowed(client, relays[relay].position)) return;
            AuroraState next = state.Value;
            next.powered |= (byte)(1 << relay);
            state.Value = next;
        }

        [Rpc(SendTo.Server)]
        public void TuneRpc(int relay, RpcParams rpcParams = default)
        {
            if (relay >= 0 && relay < relays.Count) tuning[rpcParams.Receive.SenderClientId] = Time.time;
        }

        [Rpc(SendTo.Server)]
        public void AlignRpc(int relay, RpcParams rpcParams = default)
        {
            ulong client = rpcParams.Receive.SenderClientId;
            if (relay < 0 || relay >= relays.Count || !IsPowered(relay) || IsAligned(relay) || !Allowed(client, relays[relay].position)) return;
            if (!tuning.TryGetValue(client, out float began) || Time.time - began < leastTuning) return;
            tuning.Remove(client);
            AuroraState next = state.Value;
            next.aligned |= (byte)(1 << relay);
            state.Value = next;
        }

        [Rpc(SendTo.Server)]
        public void PullRpc(RpcParams rpcParams = default)
        {
            if (!isReady || !Allowed(rpcParams.Receive.SenderClientId, central.position)) return;
            ServerStart(listenSeconds);
        }

        public void ServerStart(float seconds)
        {
            AuroraState next = state.Value;
            next.since = clock;
            next.until = clock + seconds;
            next.rest = next.until + restSeconds;
            nextLook = 0f;
            nextCatch = clock + firstCatch;
            state.Value = next;
        }

        public void ServerShorten(float listen, float rest)
        {
            AuroraState next = state.Value;
            if (next.until > 0d) next.until = clock + listen;
            next.rest = clock + rest;
            state.Value = next;
        }

        void OnCapturing(WorldSave save)
        {
            if (restored && exists) save.auroraState = ServerCapture();
        }

        public string ServerCapture()
        {
            AuroraState current = state.Value;
            var saved = new AuroraSave { powered = current.powered, aligned = current.aligned, left = isOn ? listenLeft : 0f, rest = restLeft, heard = isOn && caught.Value.at > 0d ? caught.Value.number + 1 : 0 };
            if (isOn)
            {
                saved.planned = intel.Value.hasDrop;
                saved.drop = intel.Value.drop;
                saved.sky = (int)intel.Value.sky;
            }
            return JsonUtility.ToJson(saved);
        }

        public void ServerRestore(string text)
        {
            restored = true;
            AuroraSave saved = null;
            try
            {
                if (!string.IsNullOrEmpty(text)) saved = JsonUtility.FromJson<AuroraSave>(text);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
            if (saved == null || !float.IsFinite(saved.left) || !float.IsFinite(saved.rest)) return;
            int all = (1 << relays.Count) - 1;
            var next = new AuroraState { powered = (byte)(saved.powered & all), aligned = (byte)(saved.aligned & saved.powered & all) };
            if (saved.rest > 0f) next.rest = clock + Mathf.Min(saved.rest, listenSeconds + restSeconds);
            if (saved.left > 0f)
            {
                next.until = clock + Mathf.Min(saved.left, listenSeconds);
                nextLook = 0f;
                nextCatch = clock + firstCatch * 3f;
                if (saved.planned && SupplyDropSystem.instance != null) SupplyDropSystem.instance.ServerPlan(saved.drop);
                if (saved.sky > 0 && saved.sky <= (int)WeatherKind.Eruption && WeatherSystem.instance != null) WeatherSystem.instance.ServerPlan((WeatherKind)saved.sky);
                if (saved.heard > 0 && saved.heard <= AuroraNotes.count) caught.Value = new AuroraCatch { number = (ushort)(saved.heard - 1), at = clock - 60d };
            }
            state.Value = next;
        }

        public void ServerReset()
        {
            state.Value = default;
            intel.Value = default;
            caught.Value = default;
            patrols.Clear();
        }
    }
}
