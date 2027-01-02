using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class FarmSystem : NetworkBehaviour
    {
        public const int mostTiles = 900;
        const float cellSize = 6f;

        readonly NetworkList<FarmTileState> tiles = new NetworkList<FarmTileState>();
        readonly List<FarmTileState> shown = new List<FarmTileState>();
        readonly Dictionary<long, List<int>> cells = new Dictionary<long, List<int>>();
        readonly FarmView view = new FarmView();
        bool stale = true;

        public static FarmSystem instance { get; private set; }

        public IReadOnlyList<FarmTileState> all => shown;
        public int drawn => view.drawn;
        public static int mapIndex => Game.world != null ? Game.world.mapIndex.Value : 0;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => instance = null;

        public override void OnNetworkSpawn()
        {
            instance = this;
            tiles.OnListChanged += OnTiles;
            stale = true;
            if (IsServer) StartServer();
        }

        public override void OnNetworkDespawn()
        {
            tiles.OnListChanged -= OnTiles;
            if (IsServer) StopServer();
            view.Clear();
            DropPests();
            shown.Clear();
            cells.Clear();
            if (instance == this) instance = null;
        }

        void OnTiles(NetworkListEvent<FarmTileState> change) => stale = true;

        void Update()
        {
            if (!IsSpawned || !Game.worldReady) return;
            if (IsServer) ServerTick();
            if (stale) Refresh();
            TickPests();
            FarmHand.Tick(this, Game.localPlayer, Time.deltaTime);
        }

        void LateUpdate()
        {
            if (IsSpawned && Game.worldReady) view.Draw(shown);
        }

        void Refresh()
        {
            stale = false;
            shown.Clear();
            foreach (List<int> cell in cells.Values) cell.Clear();
            for (int i = 0; i < tiles.Count; i++)
            {
                FarmTileState tile = tiles[i];
                shown.Add(tile);
                long key = Key(Mathf.FloorToInt(tile.spot.x / cellSize), Mathf.FloorToInt(tile.spot.z / cellSize));
                if (!cells.TryGetValue(key, out List<int> cell)) cells[key] = cell = new List<int>();
                cell.Add(i);
            }
            view.Sync(shown);
        }

        public void DrawNow() => view.Draw(shown);

        public void ForgetLook()
        {
            view.Clear();
            stale = true;
        }

        static long Key(int x, int z) => (long)x << 32 | (uint)z;

        public int TileAt(Vector3 point, float margin = 0f, float tall = 3f)
        {
            int x = Mathf.FloorToInt(point.x / cellSize);
            int z = Mathf.FloorToInt(point.z / cellSize);
            int best = -1;
            float nearest = float.MaxValue;
            for (int i = -1; i <= 1; i++)
            {
                for (int k = -1; k <= 1; k++)
                {
                    if (!cells.TryGetValue(Key(x + i, z + k), out List<int> cell)) continue;
                    for (int c = 0; c < cell.Count; c++)
                    {
                        FarmTileState tile = shown[cell[c]];
                        float rise = point.y - tile.spot.y;
                        if (rise < -0.8f || rise > tall || !tile.Covers(point, margin)) continue;
                        float away = (tile.spot - point).sqrMagnitude;
                        if (away >= nearest) continue;
                        nearest = away;
                        best = cell[c];
                    }
                }
            }
            return best;
        }

        public int Nearest(Vector3 point, float reach, Predicate<FarmTileState> wanted)
        {
            int span = Mathf.CeilToInt(reach / cellSize);
            int x = Mathf.FloorToInt(point.x / cellSize);
            int z = Mathf.FloorToInt(point.z / cellSize);
            int best = -1;
            float nearest = reach * reach;
            for (int i = -span; i <= span; i++)
            {
                for (int k = -span; k <= span; k++)
                {
                    if (!cells.TryGetValue(Key(x + i, z + k), out List<int> cell)) continue;
                    for (int c = 0; c < cell.Count; c++)
                    {
                        FarmTileState tile = shown[cell[c]];
                        float away = (tile.spot - point).sqrMagnitude;
                        if (away >= nearest || wanted != null && !wanted(tile)) continue;
                        nearest = away;
                        best = cell[c];
                    }
                }
            }
            return best;
        }

        public bool Seek(Vector3 aim, float yaw, out Vector3 place, out float turn, out Vector2 tilt, out string reason)
        {
            turn = yaw;
            Vector3 wanted = aim;
            int near = Nearest(aim, CropBook.tileSize * 1.9f, tile => !tile.Has(FarmMark.Bed));
            if (near >= 0)
            {
                FarmTileState anchor = shown[near];
                turn = anchor.yaw;
                Vector3 local = anchor.Local(aim) / CropBook.tileSize;
                int across = Mathf.RoundToInt(local.x);
                int along = Mathf.RoundToInt(local.z);
                if (across == 0 && along == 0)
                {
                    if (Mathf.Abs(local.x) > Mathf.Abs(local.z)) across = local.x > 0f ? 1 : -1;
                    else along = local.z > 0f ? 1 : -1;
                }
                wanted = anchor.spot + Quaternion.Euler(0f, turn, 0f) * new Vector3(across, 0f, along) * CropBook.tileSize;
            }
            if (Crowded(wanted))
            {
                place = wanted;
                tilt = Vector2.zero;
                reason = null;
                return false;
            }
            return FarmGround.Check(wanted, turn, out place, out tilt, out reason);
        }

        bool Crowded(Vector3 spot) => Nearest(spot, CropBook.tileSize * 0.92f, null) >= 0;

        public bool TreeNear(Vector3 spot, ushort except) => Nearest(spot, FarmRules.treeGap, tile => tile.id != except && tile.plant != null && tile.plant.tree) >= 0;

        public static int Reap(Vector3 center, Quaternion rotation, Vector3 half, VehicleHarvester machine)
        {
            FarmSystem system = instance;
            if (system == null || !system.IsSpawned) return 0;
            int cut = 0;
            float reach = half.magnitude + CropBook.tileSize;
            Quaternion back = Quaternion.Inverse(rotation);
            for (int i = system.shown.Count - 1; i >= 0; i--)
            {
                FarmTileState tile = system.shown[i];
                if (!tile.ripe || tile.plant.tree || tile.Has(FarmMark.Bed) || (tile.spot - center).sqrMagnitude > reach * reach) continue;
                Vector3 local = back * (tile.spot + Vector3.up * 0.4f - center);
                if (Mathf.Abs(local.x) > half.x + 0.4f || Mathf.Abs(local.y) > half.y + 0.6f || Mathf.Abs(local.z) > half.z + 0.5f) continue;
                cut++;
                if (system.IsServer) system.ServerReapTile(tile.id, machine);
            }
            return cut;
        }
    }
}
