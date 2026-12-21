using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class FireView
    {
        sealed class Tile
        {
            public readonly List<GroundBurn> burns = new List<GroundBurn>();
            public float nextPaint;
            public float signature;
            public bool seen;
        }

        sealed class Overlay
        {
            public GameObject holder;
            public Mesh mesh;
            public bool seen;
        }

        static readonly int snowId = Shader.PropertyToID("_Snow");
        static readonly int revealId = Shader.PropertyToID("_RevealA");
        static readonly int soilId = Shader.PropertyToID("_RevealB");

        const int paintsPerFrame = 3;
        const int overlaysPerFrame = 4;

        readonly BurnMap map = new BurnMap();
        readonly Dictionary<int, Tile> tiles = new Dictionary<int, Tile>();
        readonly Dictionary<int, Overlay> overlays = new Dictionary<int, Overlay>();
        readonly List<int> touched = new List<int>();
        readonly List<int> stale = new List<int>();
        readonly List<Vector2Int> wanted = new List<Vector2Int>();
        readonly List<Vector3> meshPoints = new List<Vector3>();
        readonly List<Vector3> meshNormals = new List<Vector3>();
        readonly List<int> meshIndices = new List<int>();
        Material groundMaterial;
        bool groundsDirty;
        float groundsCheck;

        public int overlayCount => overlays.Count;
        public int paintedTiles => tiles.Count;

        void BeginGround()
        {
            EndGround();
            TerrainGenerator terrain = Game.terrain;
            map.Begin(terrain);
            FireLibrary library = FireLibrary.instance;
            if (library == null || library.groundTile == null) return;
            groundMaterial = new Material(library.groundTile.GetComponent<MeshRenderer>().sharedMaterial);
            groundMaterial.SetFloat(snowId, terrain.biome == Biome.Tundra ? 1f : 0f);
            groundMaterial.SetColor(revealId, Color.Lerp(Palette.ColorOf(Swatch.GrassDark), Palette.ColorOf(Swatch.TundraMoss), 0.45f));
            groundMaterial.SetColor(soilId, Color.Lerp(Palette.ColorOf(Swatch.Dirt), Palette.ColorOf(Swatch.Mud), 0.5f));
        }

        void EndGround()
        {
            foreach (KeyValuePair<int, Overlay> pair in overlays) Remove(pair.Value);
            overlays.Clear();
            tiles.Clear();
            map.Release();
            if (groundMaterial != null) Destroy(groundMaterial);
            groundMaterial = null;
        }

        static void Remove(Overlay overlay)
        {
            if (overlay.holder != null) Pools.Despawn(overlay.holder);
            if (overlay.mesh != null) Destroy(overlay.mesh);
        }

        void OnGrounds(NetworkListEvent<GroundBurn> change) => groundsDirty = true;

        void UpdateGround(float now)
        {
            groundsCheck -= Time.deltaTime;
            if (groundsDirty || groundsCheck <= 0f)
            {
                groundsDirty = false;
                groundsCheck = 2f;
                SortBurns();
            }
            int paints = 0;
            stale.Clear();
            foreach (KeyValuePair<int, Tile> pair in tiles)
            {
                Tile tile = pair.Value;
                if (now < tile.nextPaint || paints >= paintsPerFrame) continue;
                paints++;
                map.Paint(pair.Key, tile.burns, now);
                tile.nextPaint = now + Pace(tile.burns, now);
                if (tile.burns.Count == 0) stale.Add(pair.Key);
            }
            for (int i = 0; i < stale.Count; i++) tiles.Remove(stale[i]);
            BuildOverlays();
        }

        static float Pace(List<GroundBurn> burns, float now)
        {
            float pace = 6f;
            for (int i = 0; i < burns.Count; i++)
            {
                float age = now - burns[i].time;
                if (age < 45f) return 0.1f;
                if (age > BurnTiming.meltHold) pace = 1.4f;
            }
            return pace;
        }

        void SortBurns()
        {
            foreach (KeyValuePair<int, Tile> pair in tiles)
            {
                pair.Value.burns.Clear();
                pair.Value.seen = false;
            }
            foreach (KeyValuePair<int, Overlay> pair in overlays) pair.Value.seen = false;
            wanted.Clear();
            NetworkList<GroundBurn> grounds = system.grounds;
            for (int i = 0; i < grounds.Count; i++)
            {
                GroundBurn burn = grounds[i];
                float reach = BurnMap.Reach(burn);
                touched.Clear();
                map.Touched(burn.x, burn.z, reach, touched);
                for (int k = 0; k < touched.Count; k++)
                {
                    if (!tiles.TryGetValue(touched[k], out Tile tile))
                    {
                        tile = new Tile();
                        tiles[touched[k]] = tile;
                    }
                    tile.burns.Add(burn);
                    tile.seen = true;
                }
                Want(burn.x, burn.z, reach);
            }
            foreach (KeyValuePair<int, Tile> pair in tiles)
            {
                float signature = pair.Value.burns.Count * 1000f;
                for (int i = 0; i < pair.Value.burns.Count; i++) signature += pair.Value.burns[i].time * 0.37f + pair.Value.burns[i].x * 0.11f;
                if (Mathf.Approximately(signature, pair.Value.signature)) continue;
                pair.Value.signature = signature;
                pair.Value.nextPaint = 0f;
            }
            stale.Clear();
            foreach (KeyValuePair<int, Overlay> pair in overlays)
            {
                if (!pair.Value.seen) stale.Add(pair.Key);
            }
            for (int i = 0; i < stale.Count; i++)
            {
                Remove(overlays[stale[i]]);
                overlays.Remove(stale[i]);
            }
        }

        static int OverlayKey(int x, int z) => z * 4096 + x;

        void Want(float x, float z, float reach)
        {
            TerrainGenerator terrain = Game.terrain;
            float size = terrain.burnTileSize;
            int minX = Mathf.FloorToInt((x - reach - terrain.groundOrigin) / size);
            int maxX = Mathf.FloorToInt((x + reach - terrain.groundOrigin) / size);
            int minZ = Mathf.FloorToInt((z - reach - terrain.groundOrigin) / size);
            int maxZ = Mathf.FloorToInt((z + reach - terrain.groundOrigin) / size);
            for (int j = Mathf.Max(0, minZ); j <= maxZ; j++)
            {
                for (int i = Mathf.Max(0, minX); i <= maxX; i++)
                {
                    if (overlays.TryGetValue(OverlayKey(i, j), out Overlay known)) known.seen = true;
                    else if (!wanted.Contains(new Vector2Int(i, j))) wanted.Add(new Vector2Int(i, j));
                }
            }
        }

        void BuildOverlays()
        {
            FireLibrary library = FireLibrary.instance;
            if (library == null || library.groundTile == null) return;
            for (int k = 0; k < overlaysPerFrame && wanted.Count > 0; k++)
            {
                Vector2Int cell = wanted[wanted.Count - 1];
                wanted.RemoveAt(wanted.Count - 1);
                int key = OverlayKey(cell.x, cell.y);
                if (overlays.ContainsKey(key)) continue;
                var overlay = new Overlay { seen = true, mesh = new Mesh { name = "ChaoQueimado" } };
                if (Game.terrain.FillBurnTile(cell.x, cell.y, overlay.mesh, meshPoints, meshNormals, meshIndices))
                {
                    overlay.holder = Pools.Spawn(library.groundTile, Vector3.zero, Quaternion.identity);
                    overlay.holder.GetComponent<MeshFilter>().sharedMesh = overlay.mesh;
                    if (groundMaterial != null) overlay.holder.GetComponent<MeshRenderer>().sharedMaterial = groundMaterial;
                }
                overlays[key] = overlay;
            }
        }
    }
}
