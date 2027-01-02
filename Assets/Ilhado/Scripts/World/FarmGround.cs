using UnityEngine;

namespace Ilhado
{
    public static class FarmGround
    {
        const float flattest = 0.87f;
        const float shoreReach = 16f;
        const int solidMask = Layers.worldMask | Layers.defaultMask | Layers.structureMask | Layers.vehicleHullMask;
        const int roofMask = Layers.structureMask | Layers.worldMask;

        static readonly Collider[] blockers = new Collider[12];

        public static bool Check(Vector3 spot, float yaw, out Vector3 place, out Vector2 tilt, out string reason)
        {
            place = spot;
            tilt = Vector2.zero;
            reason = null;
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return false;
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            float half = CropBook.tileSize * 0.5f;
            float a = HeightAt(terrain, spot + turn * new Vector3(-half, 0f, -half));
            float b = HeightAt(terrain, spot + turn * new Vector3(half, 0f, -half));
            float c = HeightAt(terrain, spot + turn * new Vector3(-half, 0f, half));
            float d = HeightAt(terrain, spot + turn * new Vector3(half, 0f, half));
            float middle = HeightAt(terrain, spot);
            place.y = Mathf.Max(middle, (a + b + c + d) * 0.25f);
            if (Mathf.Abs(spot.y - place.y) > 2.2f) return false;
            Vector3 right = turn * Vector3.right * (half * 4f) + Vector3.up * (b + d - a - c);
            Vector3 ahead = turn * Vector3.forward * (half * 4f) + Vector3.up * (c + d - a - b);
            Vector3 normal = Vector3.Cross(ahead, right).normalized;
            if (place.y < terrain.WaterLevelAt(spot.x, spot.z) + 0.2f)
            {
                reason = "Aqui alaga. Procure um chão mais seco";
                return false;
            }
            if (normal.y < flattest || Mathf.Max(Mathf.Abs(a - d), Mathf.Abs(b - c)) > 1.15f || Mathf.Abs(middle - (a + b + c + d) * 0.25f) > 0.35f)
            {
                reason = "Muito inclinado para plantar";
                return false;
            }
            tilt = new Vector2(normal.x, normal.z) / normal.y;
            if (!Fertile(terrain, place, turn, out reason)) return false;
            Quaternion lie = Quaternion.FromToRotation(Vector3.up, normal) * turn;
            int count = Physics.OverlapBoxNonAlloc(place + normal * 0.85f, new Vector3(half * 0.86f, 0.5f, half * 0.86f), blockers, lie, solidMask, QueryTriggerInteraction.Ignore);
            if (count > 0)
            {
                reason = "Tem alguma coisa no caminho";
                return false;
            }
            place.y += 0.045f;
            return true;
        }

        static float HeightAt(TerrainGenerator terrain, Vector3 point) => terrain.EarthNear(point.x, point.z, 1f) && terrain.EarthAt(point.x, point.z, out RaycastHit cover) ? cover.point.y : terrain.GetHeight(point.x, point.z);

        static bool Fertile(TerrainGenerator terrain, Vector3 place, Quaternion turn, out string reason)
        {
            reason = null;
            GroundStyle style = terrain.PaintAt(place.x, place.z);
            if (style != GroundStyle.None && style != GroundStyle.Yard && style != GroundStyle.Camp)
            {
                reason = "Aqui é piso, não terra";
                return false;
            }
            if (terrain.EarthNear(place.x, place.z, 0f) && terrain.EarthAt(place.x, place.z, out _)) return true;
            int good = 0;
            int sandy = 0;
            for (int i = 0; i < 5; i++)
            {
                Vector3 at = place + turn * (i == 0 ? Vector3.zero : new Vector3((i & 1) == 0 ? 0.55f : -0.55f, 0f, i > 2 ? 0.55f : -0.55f));
                if (!terrain.TrySwatchAt(at.x, at.z, out Swatch swatch)) continue;
                if (Rich(swatch)) good++;
                else if (Loose(swatch)) sandy++;
            }
            if (good >= 3) return true;
            if (good + sandy < 3)
            {
                reason = "Pedra pura: a enxada nem arranha";
                return false;
            }
            if (Biomed(Biome.Island))
            {
                reason = "Areia pura não segura raiz. Procure grama ou terra";
                return false;
            }
            if (ShoreNear(terrain, place)) return true;
            reason = Biomed(Biome.Tundra) ? "Neve só dá roça perto da água. Ou use um canteiro" : "Areia só dá roça perto da água. Ou use um canteiro";
            return false;
        }

        static bool Biomed(Biome biome) => Game.world != null && Game.world.map != null && Game.world.map.biome == biome;

        static bool Rich(Swatch swatch)
        {
            switch (swatch)
            {
                case Swatch.GrassLight:
                case Swatch.GrassMid:
                case Swatch.GrassDark:
                case Swatch.Dirt:
                case Swatch.JungleGrass:
                case Swatch.JungleGrassDark:
                case Swatch.MeadowGrass:
                case Swatch.MossGreen:
                case Swatch.FernGreen:
                case Swatch.CropGreen:
                case Swatch.Hay:
                case Swatch.HayDark:
                case Swatch.Soil:
                case Swatch.Mud:
                case Swatch.OasisGrass:
                case Swatch.DryBush:
                case Swatch.FrozenGrass:
                case Swatch.TundraMoss:
                case Swatch.CavernGrass:
                case Swatch.CavernGrassTip:
                case Swatch.CavernMoss:
                case Swatch.CavernMossDark:
                    return true;
                default:
                    return false;
            }
        }

        static bool Loose(Swatch swatch)
        {
            switch (swatch)
            {
                case Swatch.Sand:
                case Swatch.SandWet:
                case Swatch.Snow:
                case Swatch.SnowShadow:
                case Swatch.SnowMid:
                case Swatch.DesertSand:
                case Swatch.DesertSandDark:
                case Swatch.DuneLight:
                case Swatch.DuneShadow:
                case Swatch.Clay:
                case Swatch.Gravel:
                    return true;
                default:
                    return false;
            }
        }

        static bool ShoreNear(TerrainGenerator terrain, Vector3 place)
        {
            for (float reach = 4f; reach <= shoreReach; reach += 4f)
            {
                for (int i = 0; i < 10; i++)
                {
                    float turn = i * Mathf.PI * 0.2f;
                    if (FishingSpots.DepthAt(place + new Vector3(Mathf.Cos(turn) * reach, 0f, Mathf.Sin(turn) * reach)) > 0.1f) return true;
                }
            }
            return false;
        }

        public static bool WaterAt(PlayerAgent player)
        {
            Vector3 feet = player.transform.position;
            Vector3 ahead = Vector3.ProjectOnPlane(player.AimRay().direction, Vector3.up).normalized;
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return false;
            if (PieceNear(feet, "poco", 3.4f)) return true;
            for (float reach = 0f; reach <= 3.2f; reach += 0.8f)
            {
                Vector3 at = feet + ahead * reach;
                if (FishingSpots.DepthAt(at) > 0.08f && Mathf.Abs(feet.y - terrain.WaterLevelAt(at.x, at.z)) < 2.4f) return true;
            }
            return Biomed(Biome.Tundra) && terrain.TrySwatchAt(feet.x, feet.z, out Swatch swatch) && (swatch == Swatch.Snow || swatch == Swatch.SnowMid || swatch == Swatch.SnowShadow) && feet.y - terrain.GetHeight(feet.x, feet.z) < 0.4f;
        }

        public static bool Roofed(Vector3 spot) => Physics.Raycast(spot + Vector3.up * 1.2f, Vector3.up, 14f, roofMask, QueryTriggerInteraction.Ignore);

        public static bool Fenced(Vector3 spot)
        {
            BuildingSystem building = Game.building;
            if (building == null) return false;
            int sides = 0;
            for (int i = 0; i < building.structures.Count; i++)
            {
                StructurePiece piece = building.structures[i];
                if (piece == null || !piece.isAlive || piece.pieceId == null || !(piece.pieceId.StartsWith("cerca") || piece.pieceId.StartsWith("port") || BuildText.IsWallLike(piece.kind))) continue;
                Vector3 away = piece.transform.position - spot;
                if (Mathf.Abs(away.y) > 4f || away.x * away.x + away.z * away.z > 18f * 18f) continue;
                sides |= Mathf.Abs(away.x) > Mathf.Abs(away.z) ? away.x > 0f ? 1 : 2 : away.z > 0f ? 4 : 8;
                if (sides == 15) return true;
            }
            return false;
        }

        public static bool PieceNear(Vector3 spot, string id, float reach)
        {
            BuildingSystem building = Game.building;
            if (building == null) return false;
            for (int i = 0; i < building.structures.Count; i++)
            {
                StructurePiece piece = building.structures[i];
                if (piece != null && piece.isAlive && piece.pieceId == id && (piece.transform.position - spot).sqrMagnitude < reach * reach) return true;
            }
            return false;
        }

        public static bool Covered(Vector3 spot, Quaternion rotation) => Physics.CheckBox(spot + Vector3.up * 0.7f, new Vector3(0.45f, 0.35f, 0.45f), rotation, Layers.structureMask, QueryTriggerInteraction.Ignore);
    }
}
