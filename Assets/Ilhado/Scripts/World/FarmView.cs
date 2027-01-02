using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public sealed class FarmView
    {
        sealed class Look
        {
            public int seen;
            public int crop;
            public int stage;
            public float changed;
            public float soilAt;
            public float mowAt;
            public float bump;
        }

        sealed class Pack
        {
            public Mesh mesh;
            public Material paint;
            public Matrix4x4[] near = new Matrix4x4[16];
            public Matrix4x4[] far = new Matrix4x4[16];
            public int nearCount;
            public int farCount;

            public void Add(in Matrix4x4 place, bool close)
            {
                if (close)
                {
                    if (nearCount == near.Length) System.Array.Resize(ref near, nearCount * 2);
                    near[nearCount++] = place;
                }
                else
                {
                    if (farCount == far.Length) System.Array.Resize(ref far, farCount * 2);
                    far[farCount++] = place;
                }
            }
        }

        const float reach = 210f;
        const float growRoom = 45f;
        const float shadowReach = 42f;
        const float swayReach = 48f;
        const float popSeconds = 0.45f;
        const float mowEvery = 900f;
        const int batch = 400;

        readonly Dictionary<ushort, Look> looks = new Dictionary<ushort, Look>();
        readonly Dictionary<Mesh, Pack> packs = new Dictionary<Mesh, Pack>();
        readonly List<Pack> order = new List<Pack>();
        readonly List<ushort> gone = new List<ushort>();
        readonly Plane[] planes = new Plane[6];
        int pass;

        public static bool single;

        public int drawn { get; private set; }

        public void Clear()
        {
            looks.Clear();
            packs.Clear();
            order.Clear();
        }

        public void Sync(List<FarmTileState> tiles)
        {
            pass++;
            for (int i = 0; i < tiles.Count; i++)
            {
                FarmTileState tile = tiles[i];
                if (!looks.TryGetValue(tile.id, out Look look)) looks[tile.id] = look = new Look { crop = tile.crop, stage = tile.stage, changed = Time.time, soilAt = Time.time };
                look.seen = pass;
                if (look.crop == tile.crop && look.stage == tile.stage) continue;
                look.crop = tile.crop;
                look.stage = tile.stage;
                look.changed = Time.time;
            }
            if (looks.Count == tiles.Count) return;
            gone.Clear();
            foreach (KeyValuePair<ushort, Look> pair in looks) if (pair.Value.seen != pass) gone.Add(pair.Key);
            for (int i = 0; i < gone.Count; i++) looks.Remove(gone[i]);
        }

        public void Draw(List<FarmTileState> tiles)
        {
            drawn = 0;
            FarmLibrary library = FarmLibrary.instance;
            if (tiles.Count == 0 || library == null || library.plant == null || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            Camera camera = Game.pixels != null ? Game.pixels.sourceCamera : null;
            if (camera == null) return;
            Vector3 eye = camera.transform.position;
            GeometryUtility.CalculateFrustumPlanes(camera, planes);
            for (int i = 0; i < order.Count; i++) order[i].nearCount = order[i].farCount = 0;
            float gust = 0.35f + Mathf.Clamp01(Weather.wind.magnitude / 12f);
            PlayerAgent local = Game.localPlayer;
            Vector3 feet = local != null ? local.transform.position : eye;
            for (int i = 0; i < tiles.Count; i++)
            {
                FarmTileState tile = tiles[i];
                float away = Vector3.Distance(eye, tile.spot);
                if (away > reach || !looks.TryGetValue(tile.id, out Look look)) continue;
                if (!tile.Has(FarmMark.Bed) && Time.time >= look.mowAt && away < 90f) Tend(tile, look);
                if (away > 6f && !InSight(tile.spot + Vector3.up, away > shadowReach ? 1.8f : 5f)) continue;
                Quaternion turn = tile.rotation;
                float rise = Mathf.Clamp01((Time.time - look.soilAt) / popSeconds);
                bool close = away < shadowReach;
                bool bed = tile.Has(FarmMark.Bed);
                bool wet = tile.Has(FarmMark.Wet);
                Mesh soil = bed ? wet ? library.soilWet : library.soilDry : FarmSoil.Shape(tile.id, wet);
                Quaternion lie = bed || tile.id % 2 == 0 ? turn : turn * Quaternion.Euler(0f, 180f, 0f);
                float grow = Mathf.SmoothStep(0f, 1f, (reach - away) / growRoom);
                Put(soil, Matrix4x4.TRS(tile.spot, lie, new Vector3(grow, Mathf.Lerp(0.2f, 1f, rise) * grow, grow)), close, library.plant);
                if (tile.crop == 0) continue;
                float size = Size(tile) * grow;
                float pop = Mathf.Clamp01((Time.time - look.changed) / popSeconds);
                if (pop < 1f) size *= Mathf.Max(0.05f, OutBack(pop));
                Matrix4x4 place = Matrix4x4.TRS(tile.spot, turn, Vector3.one * size);
                if (away < swayReach) Sway(ref place, tile, feet, gust * Mathf.Clamp01((swayReach - away) / 12f));
                Put(library.Crop(tile.crop, tile.stage), place, close, library.plant);
                Put(library.Glow(tile.crop, tile.stage), place, false, library.glow);
            }
            Send();
        }

        static void Tend(in FarmTileState tile, Look look)
        {
            bool first = look.mowAt == 0f;
            look.mowAt = Time.time + mowEvery;
            GrassField.Mow(tile.spot, tile.rotation, Vector2.one * (CropBook.tileSize * 0.5f));
            if (first && Game.terrain != null) Game.terrain.ClearDecor(tile.spot);
        }

        static float Size(in FarmTileState tile)
        {
            float from = tile.stage == 0 ? 0f : tile.stage == 1 ? 0.22f : 0.55f;
            float to = tile.stage == 0 ? 0.22f : tile.stage == 1 ? 0.55f : 1f;
            float size = tile.stage == 3 ? 1f : Mathf.Lerp(0.78f, 1.06f, Mathf.InverseLerp(from, to, tile.growth));
            return size * (1f - tile.bites * 0.07f) * (tile.Has(FarmMark.Rich) ? 1.06f : 1f);
        }

        static void Sway(ref Matrix4x4 place, in FarmTileState tile, Vector3 feet, float gust)
        {
            float phase = tile.spot.x * 0.37f + tile.spot.z * 0.29f;
            bool tree = tile.plant != null && tile.plant.tree;
            float lean = Mathf.Sin(Time.time * 1.7f + phase) * 0.035f * gust * (tree ? 0.35f : 1f);
            float cross = Mathf.Cos(Time.time * 1.3f + phase * 1.6f) * 0.022f * gust * (tree ? 0.35f : 1f);
            Vector3 push = tile.spot - feet;
            if (!tree && Mathf.Abs(push.y) < 1.6f)
            {
                push.y = 0f;
                float near = 1f - Mathf.Clamp01(push.magnitude / 1.3f);
                if (near > 0f)
                {
                    push = push.sqrMagnitude > 0.0001f ? push.normalized : Vector3.forward;
                    lean += push.x * near * 0.28f;
                    cross += push.z * near * 0.28f;
                }
            }
            place.m01 += lean;
            place.m21 += cross;
        }

        void Put(Mesh mesh, in Matrix4x4 place, bool close, Material paint)
        {
            if (mesh == null) return;
            if (!packs.TryGetValue(mesh, out Pack pack))
            {
                packs[mesh] = pack = new Pack { mesh = mesh, paint = paint };
                order.Add(pack);
            }
            pack.Add(place, close);
            drawn++;
        }

        void Send()
        {
            for (int i = 0; i < order.Count; i++)
            {
                Pack pack = order[i];
                if (pack.paint == null) continue;
                var look = new RenderParams(pack.paint) { layer = Layers.world, receiveShadows = true, lightProbeUsage = LightProbeUsage.Off, worldBounds = new Bounds(Vector3.zero, new Vector3(6000f, 2000f, 6000f)) };
                bool many = pack.paint.enableInstancing && !single;
                look.shadowCastingMode = ShadowCastingMode.On;
                Send(look, pack.mesh, pack.near, pack.nearCount, many);
                look.shadowCastingMode = ShadowCastingMode.Off;
                Send(look, pack.mesh, pack.far, pack.farCount, many);
            }
        }

        static void Send(in RenderParams look, Mesh mesh, Matrix4x4[] places, int count, bool many)
        {
            if (many) for (int start = 0; start < count; start += batch) Graphics.RenderMeshInstanced(look, mesh, 0, places, Mathf.Min(batch, count - start), start);
            else for (int i = 0; i < count; i++) Graphics.RenderMesh(look, mesh, 0, places[i]);
        }

        bool InSight(Vector3 center, float radius)
        {
            for (int i = 0; i < 5; i++) if (planes[i].GetDistanceToPoint(center) < -radius) return false;
            return true;
        }

        static float OutBack(float t)
        {
            const float overshoot = 1.5f;
            float u = t - 1f;
            return 1f + (overshoot + 1f) * u * u * u + overshoot * u * u;
        }
    }
}
