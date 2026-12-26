using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class DamageSystem
    {
        static readonly Collider[] crushHits = new Collider[160];
        static readonly HashSet<StructurePiece> crushed = new HashSet<StructurePiece>();

        public static int ServerCrush(Vector3 from, Vector3 to, float radius, DamageInfo template, Func<StructurePiece, float> dose, out Vector3 place, out bool metal)
        {
            place = to;
            metal = false;
            if (!Game.isServer) return 0;
            int count = Physics.OverlapCapsuleNonAlloc(from, to, radius, crushHits, Layers.structureMask, QueryTriggerInteraction.Ignore);
            int broken = 0;
            int hit = 0;
            Vector3 sum = Vector3.zero;
            crushed.Clear();
            for (int i = 0; i < count; i++)
            {
                StructurePiece piece = crushHits[i] != null ? crushHits[i].GetComponentInParent<StructurePiece>() : null;
                if (piece == null || !piece.isAlive || !piece.IsSpawned || !crushed.Add(piece) || !CanDamage(template, piece)) continue;
                float amount = dose(piece);
                if (amount <= 0f) continue;
                hit++;
                DamageInfo info = template;
                info.amount = amount;
                info.point = piece.center;
                info.direction = (to - from).normalized;
                metal |= piece.tier == BuildTier.Metal;
                sum += piece.center;
                piece.ApplyDamage(info);
                if (!piece.isAlive) broken++;
            }
            if (broken > 0) place = Vector3.Lerp(sum / hit, to, 0.5f);
            crushed.Clear();
            return broken;
        }

        public static int ServerSiegeCave(Vector3 center, float radius, DamageInfo template, Func<StructurePiece, float> dose)
        {
            if (!Game.isServer || Game.building == null || radius <= 0f) return 0;
            Game.building.QueryNearby(center, radius, besieged);
            int count = 0;
            for (int i = 0; i < besieged.Count; i++)
            {
                StructurePiece piece = besieged[i];
                if (piece.kind == PieceKind.Placeable && HasRoof(piece)) continue;
                float amount = dose(piece);
                if (amount <= 0f) continue;
                Besiege(piece, amount, template);
                count++;
            }
            besieged.Clear();
            return count;
        }
    }
}
