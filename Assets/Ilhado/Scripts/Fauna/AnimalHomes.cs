using UnityEngine;

namespace Ilhado
{
    public partial class AnimalSystem
    {
        static Vector2 Ring(int index, int count) => new Vector2(Mathf.Sin(index * Mathf.PI * 2f / count), Mathf.Cos(index * Mathf.PI * 2f / count));

        public static bool Stands(Vector3 point, bool wades)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return false;
            float depth = terrain.WaterLevelAt(point.x, point.z) - terrain.GetHeight(point.x, point.z);
            if (depth > (wades ? 1.5f : -0.05f)) return false;
            if (terrain.GetNormal(point.x, point.z).y < 0.78f || terrain.IsCaveFootprint(point.x, point.z) || terrain.IsDug(point.x, point.z)) return false;
            GroundStyle paint = terrain.PaintAt(point.x, point.z);
            return paint != GroundStyle.Concrete && paint != GroundStyle.Road;
        }

        static bool SeaWithin(TerrainGenerator terrain, float x, float z, float reach)
        {
            for (int i = 0; i < 8; i++)
            {
                Vector2 way = Ring(i, 8) * reach;
                if (terrain.GetHeight(x + way.x, z + way.y) < terrain.WaterLevelAt(x + way.x, z + way.y) - 0.4f && !terrain.shape.InPond(x + way.x, z + way.y, 1f)) return true;
            }
            return false;
        }

        static bool IsSand(Swatch swatch) => swatch == Swatch.DuneLight || swatch == Swatch.DuneShadow || swatch == Swatch.DesertSand || swatch == Swatch.DesertSandDark;

        static bool IsIce(Swatch swatch) => swatch == Swatch.Ice || swatch == Swatch.IceDark || swatch == Swatch.GlacierIce || swatch == Swatch.GlacierBlue;

        public static bool HomeAt(float x, float z, AnimalHome home)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated || terrain.shape == null) return false;
            float ground = terrain.GetHeight(x, z);
            float depth = terrain.WaterLevelAt(x, z) - ground;
            bool pond = terrain.shape.pondCount > 0 && terrain.shape.InPond(x, z, 0.5f);
            bool cavern = terrain.biome == Biome.Cavern;
            switch (home)
            {
                case AnimalHome.Shallows: return depth > 1.4f && depth < 7f && !pond;
                case AnimalHome.OpenSea: return depth > 4.5f && !pond;
                case AnimalHome.Deep: return depth > (cavern ? 3f : 8f);
            }
            if (!Stands(new Vector3(x, ground, z), false)) return false;
            float up = terrain.GetNormal(x, z).y;
            float forest = terrain.ForestAt(x, z);
            switch (home)
            {
                case AnimalHome.Forest: return forest > 0.45f;
                case AnimalHome.Field: return forest < 0.4f && up > 0.9f && depth < -1.2f;
                case AnimalHome.Farm: return forest < 0.45f && up > 0.93f && depth < -1.2f && NearFarm(x, z);
                case AnimalHome.Beach: return depth > -2.6f && SeaWithin(terrain, x, z, 13f);
                case AnimalHome.Fresh: return cavern ? terrain.shape.NearStream(x, z, 7f) || terrain.shape.pondCount > 0 && terrain.shape.PondEdgeDistance(x, z) < 9f : terrain.shape.pondCount > 0 && terrain.shape.PondEdgeDistance(x, z) < 9f;
                case AnimalHome.Ice: return terrain.TrySurfaceSwatchAt(x, z, out Swatch ice) && IsIce(ice) || depth > -4f && SeaWithin(terrain, x, z, 20f);
                case AnimalHome.Mountain: return up < 0.93f || terrain.TrySurfaceSwatchAt(x, z, out Swatch rock) && !IsSand(rock);
                case AnimalHome.Dunes: return terrain.TrySurfaceSwatchAt(x, z, out Swatch sand) && IsSand(sand);
                case AnimalHome.Cave: return cavern;
                default: return home == AnimalHome.Air;
            }
        }

        static bool NearFarm(float x, float z)
        {
            if (Game.pois == null) return false;
            bool any = false;
            for (int i = 0; i < Game.pois.pois.Count; i++)
            {
                PoiInfo place = Game.pois.pois[i];
                if (place.kind != PoiKind.Farm && place.kind != PoiKind.Village) continue;
                any = true;
                float gap = new Vector2(place.position.x - x, place.position.z - z).magnitude - place.radius;
                if (gap > 6f && gap < 130f) return true;
            }
            return !any;
        }

        public static Vector3 FindCover(Vector3 from, float range)
        {
            TerrainGenerator terrain = Game.terrain;
            Vector3 best = from;
            float score = terrain.ForestAt(from.x, from.z);
            for (int i = 0; i < 12; i++)
            {
                Vector2 offset = Random.insideUnitCircle * range;
                Vector3 next = from + new Vector3(offset.x, 0f, offset.y);
                float value = terrain.ForestAt(next.x, next.z) - offset.magnitude * 0.004f;
                if (value <= score || !Stands(next, false)) continue;
                score = value;
                best = next;
            }
            return best;
        }

        public static bool FindWater(Vector3 from, float range, out Vector3 bank)
        {
            bank = from;
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || terrain.shape == null) return false;
            float near = range;
            for (int i = 0; i < terrain.shape.pondCount; i++)
            {
                TerrainPond pond = terrain.shape.Pond(i);
                if (pond.frozen) continue;
                Vector2 away = new Vector2(from.x - pond.center.x, from.z - pond.center.y);
                float gap = away.magnitude - pond.radius;
                if (gap >= near) continue;
                Vector2 way = away.sqrMagnitude > 0.1f ? away.normalized : Vector2.up;
                for (float reach = pond.radius * 0.4f; reach < pond.radius * 1.5f + 3f; reach += 0.6f)
                {
                    var spot = new Vector3(pond.center.x + way.x * reach, 0f, pond.center.y + way.y * reach);
                    if (!Stands(spot, false)) continue;
                    bank = spot;
                    near = Mathf.Max(0f, gap);
                    break;
                }
            }
            return near < range;
        }
    }
}
