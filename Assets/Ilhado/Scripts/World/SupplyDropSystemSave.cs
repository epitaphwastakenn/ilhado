using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    [Serializable]
    public class SupplyDropSave
    {
        public int origin;
        public bool called;
        public Vector3 target;
        public float heading;
        public float altitude;
        public float age;
    }

    [Serializable]
    public class SupplyCrateSave
    {
        public int origin;
        public Vector3 position;
        public Quaternion rotation = Quaternion.identity;
        public float lockLeft;
        public float leaveDay;
        public bool opened;
        public InventorySave items;
    }

    [Serializable]
    public class SupplySave
    {
        public float nextDay;
        public List<SupplyDropSave> drops = new List<SupplyDropSave>();
        public List<SupplyCrateSave> crates = new List<SupplyCrateSave>();
    }

    public partial class SupplyDropSystem
    {
        bool restored;

        void OnCapturing(WorldSave save)
        {
            if (restored) save.supplyState = ServerCapture();
        }

        public string ServerCapture()
        {
            var state = new SupplySave { nextDay = nextDay };
            float now = clock;
            for (int i = 0; i < drops.Count; i++)
            {
                SupplyData drop = drops[i];
                if (landed.Contains(drop.seed)) continue;
                state.drops.Add(new SupplyDropSave { origin = drop.origin, called = drop.called, target = drop.target, heading = drop.heading, altitude = drop.altitude, age = now - drop.time });
            }
            for (int i = 0; i < SupplyCrate.all.Count; i++)
            {
                SupplyCrate crate = SupplyCrate.all[i];
                if (crate == null || !crate.IsSpawned || crate.EnsureGrid().isEmpty) continue;
                state.crates.Add(new SupplyCrateSave { origin = crate.origin.Value, position = crate.transform.position, rotation = crate.transform.rotation, lockLeft = crate.lockLeft, leaveDay = crate.leaveDay, opened = crate.opened.Value, items = crate.ServerCapture() });
            }
            return JsonUtility.ToJson(state);
        }

        void Restore()
        {
            if (restored) return;
            restored = true;
            ServerRestore(Game.save != null && Game.save.current != null ? Game.save.current.supplyState : null);
        }

        public void ServerRestore(string json)
        {
            SupplySave state = string.IsNullOrEmpty(json) ? null : JsonUtility.FromJson<SupplySave>(json);
            nextDay = state != null ? state.nextDay : 0f;
            if (state == null) return;
            for (int i = 0; i < state.drops.Count; i++)
            {
                SupplyDropSave saved = state.drops[i];
                drops.Add(new SupplyData { seed = Random.Range(1, 1000000), origin = (byte)saved.origin, called = saved.called, target = saved.target, heading = saved.heading, altitude = saved.altitude, time = clock - saved.age });
            }
            for (int i = 0; i < state.crates.Count; i++)
            {
                SupplyCrateSave saved = state.crates[i];
                SupplyCrate.ServerSpawn(saved.position, saved.rotation, saved.origin, saved.lockLeft, saved.leaveDay, saved.items, saved.opened);
            }
        }

        public void ServerReset()
        {
            drops.Clear();
            landed.Clear();
            calls.Clear();
            hasPlan = false;
            for (int i = SupplyCrate.all.Count - 1; i >= 0; i--) SupplyCrate.all[i].ServerRemove();
        }

        public void ServerSetNext(float day) => nextDay = day;
    }
}
