using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class DamageSystem
    {
        static readonly Collider[] crushHits = new Collider[160];
        static readonly HashSet<StructurePiece> crushed = new HashSet<StructurePiece>();

        public static int ServerCrush(Vector3 from, Vector3 to, float radius, float amount, DamageInfo template, out Vector3 place, out bool metal)
        {
            place = to;
            metal = false;
            if (!Game.isServer) return 0;
            int count = Physics.OverlapCapsuleNonAlloc(from, to, radius, crushHits, Layers.structureMask, QueryTriggerInteraction.Ignore);
            int broken = 0;
            Vector3 sum = Vector3.zero;
            crushed.Clear();
            for (int i = 0; i < count; i++)
            {
                StructurePiece piece = crushHits[i] != null ? crushHits[i].GetComponentInParent<StructurePiece>() : null;
                if (piece == null || !piece.isAlive || !piece.IsSpawned || !crushed.Add(piece) || !CanDamage(template, piece)) continue;
                DamageInfo info = template;
                info.amount = amount;
                info.point = piece.center;
                info.direction = (to - from).normalized;
                metal |= piece.tier == BuildTier.Metal;
                sum += piece.center;
                piece.ApplyDamage(info);
                if (!piece.isAlive) broken++;
            }
            if (broken > 0) place = Vector3.Lerp(sum / crushed.Count, to, 0.5f);
            crushed.Clear();
            return broken;
        }

        public static int ServerSiegeCave(Vector3 center, float radius, float amount, DamageInfo template, Func<Vector3, float> share)
        {
            if (!Game.isServer || Game.building == null || amount <= 0f || radius <= 0f) return 0;
            Game.building.QueryNearby(center, radius, besieged);
            int count = 0;
            for (int i = 0; i < besieged.Count; i++)
            {
                StructurePiece piece = besieged[i];
                float part = share(piece.center);
                if (part <= 0f || piece.kind == PieceKind.Placeable && HasRoof(piece)) continue;
                Besiege(piece, amount * part, template);
                count++;
            }
            besieged.Clear();
            return count;
        }
    }
}
