using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class DamageSystem
    {
        struct SiegeHit
        {
            public StructurePiece piece;
            public float amount;
            public DamageInfo info;
        }

        const int siegePerFrame = 48;
        const int siegeBreaksPerFrame = 25;
        const float roofReach = 2.3f;
        const float rockDepth = 1.2f;
        const float roofHalf = BuildingSystem.halfCell + 0.12f;

        static readonly List<StructurePiece> besieged = new List<StructurePiece>();
        static readonly List<StructurePiece> roofScratch = new List<StructurePiece>();
        static readonly List<SiegeHit> siegeQueue = new List<SiegeHit>();
        static readonly Dictionary<StructurePiece, int> siegeSlots = new Dictionary<StructurePiece, int>();
        static int siegeCursor;

        public static bool isSieging => siegeQueue.Count > siegeCursor;

        public static int ServerSiege(Vector3 center, float radius, float amount, DamageInfo template, Func<StructurePiece, float> share)
        {
            if (!Game.isServer || Game.building == null || amount <= 0f || radius <= 0f) return 0;
            Game.building.QueryNearby(center, radius, besieged);
            int count = 0;
            for (int i = 0; i < besieged.Count; i++)
            {
                StructurePiece piece = besieged[i];
                if (UnderRock(piece.transform.position)) continue;
                float part = share != null ? share(piece) : 1f;
                if (part <= 0f || piece.kind == PieceKind.Placeable && HasRoof(piece)) continue;
                Besiege(piece, amount * part, template);
                count++;
            }
            besieged.Clear();
            return count;
        }

        static void Besiege(StructurePiece piece, float amount, DamageInfo template)
        {
            if (siegeSlots.TryGetValue(piece, out int slot))
            {
                SiegeHit known = siegeQueue[slot];
                known.amount += amount;
                known.info = template;
                siegeQueue[slot] = known;
                return;
            }
            siegeSlots[piece] = siegeQueue.Count;
            siegeQueue.Add(new SiegeHit { piece = piece, amount = amount, info = template });
        }

        public static bool UnderRock(Vector3 point)
        {
            TerrainGenerator terrain = Game.terrain;
            return terrain != null && terrain.isGenerated && terrain.IsCaveFootprint(point.x, point.z) && point.y < terrain.SurfaceHeight(point.x, point.z) - rockDepth;
        }

        public static bool HasRoof(StructurePiece piece)
        {
            Vector3 position = piece.transform.position;
            Game.building.QueryNearby(position, roofReach, roofScratch);
            for (int i = 0; i < roofScratch.Count; i++)
            {
                StructurePiece roof = roofScratch[i];
                if (!BuildText.IsSurface(roof.kind) || roof.transform.position.y < position.y + 0.6f) continue;
                Vector3 local = Quaternion.Inverse(roof.transform.rotation) * (position - roof.transform.position);
                if (Mathf.Abs(local.x) <= roofHalf && Mathf.Abs(local.z) <= roofHalf) return true;
            }
            return false;
        }

        public static void TickSiege()
        {
            if (siegeQueue.Count == 0) return;
            int breaks = 0;
            int end = Mathf.Min(siegeQueue.Count, siegeCursor + siegePerFrame);
            while (siegeCursor < end && breaks < siegeBreaksPerFrame)
            {
                SiegeHit hit = siegeQueue[siegeCursor++];
                if (hit.piece == null) continue;
                siegeSlots.Remove(hit.piece);
                if (!hit.piece.isAlive || !hit.piece.IsSpawned || !CanDamage(hit.info, hit.piece)) continue;
                hit.info.amount = hit.amount;
                hit.info.point = hit.piece.center;
                hit.piece.ApplyDamage(hit.info);
                if (!hit.piece.isAlive) breaks++;
            }
            if (siegeCursor < siegeQueue.Count) return;
            ClearSiege();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ClearSiege()
        {
            siegeQueue.Clear();
            siegeSlots.Clear();
            siegeCursor = 0;
        }
    }
}
