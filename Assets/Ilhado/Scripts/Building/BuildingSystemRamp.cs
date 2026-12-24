using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class BuildingSystem
    {
        const float rampReach = halfCell + 0.2f;
        const float roofAim = 1f;
        const int rampSlices = 3;

        readonly List<StructurePiece> slantScratch = new List<StructurePiece>();

        public static float RampHeight(StructurePiece ramp, Vector3 point)
        {
            Vector3 local = Quaternion.Inverse(ramp.transform.rotation) * (point - ramp.transform.position);
            return Mathf.Clamp01((local.z + halfCell) / cellSize) * halfRise;
        }

        static Vector3 LowEdge(Vector3 cell, Quaternion rotation) => cell - rotation * Vector3.forward * halfCell;

        static Vector3 HighEdge(Vector3 cell, Quaternion rotation) => cell + rotation * Vector3.forward * halfCell + Vector3.up * halfRise;

        bool SnapRamp(Ray ray, float yaw, bool hasHit, RaycastHit hit, out Vector3 position, out Quaternion rotation)
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            float limit = hasHit ? hit.distance + 0.5f : snapRayLength;
            Vector3? contact = hasHit ? ray.GetPoint(hit.distance) : (Vector3?)null;
            float facing = YawOf(ray.direction);
            QueryNearby(ray.origin, snapRayLength, nearby);
            var best = new SnapCandidate { score = float.MaxValue, rotation = Quaternion.identity };
            for (int i = 0; i < nearby.Count; i++)
            {
                StructurePiece piece = nearby[i];
                Vector3 origin = piece.transform.position;
                Quaternion pieceRotation = piece.transform.rotation;
                Vector3 forward = pieceRotation * Vector3.forward;
                if (piece.kind == PieceKind.Ramp)
                {
                    Vector3 next = origin + forward * cellSize + Vector3.up * halfRise;
                    Vector3 previous = origin - forward * cellSize + Vector3.down * halfRise;
                    bool aimed = contact.HasValue && hit.collider != null && piece.Owns(hit.collider);
                    bool upper = aimed && Vector3.Dot(contact.Value - origin, forward) > 0f;
                    ScoreRamp(ray, limit, upper ? next : contact, next, pieceRotation, facing, 0f, ref best);
                    ScoreRamp(ray, limit, aimed && !upper ? previous : contact, previous, pieceRotation, facing, 0f, ref best);
                    for (int side = -1; side <= 1; side += 2) ScoreRamp(ray, limit, contact, origin + pieceRotation * Vector3.right * (cellSize * side), pieceRotation, facing, 0.05f, ref best);
                }
                else if (BuildText.IsSurface(piece.kind))
                {
                    ScoreRamp(ray, limit, contact, origin, pieceRotation, facing, 0f, ref best);
                    for (int edge = 0; edge < 4; edge++)
                    {
                        if (!HasEdge(piece.kind, edge)) continue;
                        Vector3 cell = origin + pieceRotation * edgeDirections[edge] * cellSize;
                        ScoreRamp(ray, limit, contact, cell + Vector3.down * halfRise, pieceRotation, facing, 0.05f, ref best);
                        ScoreRamp(ray, limit, contact, cell, pieceRotation, facing, 0.2f, ref best);
                    }
                    if (!BuildText.IsTriangle(piece.kind) || IsWhole(piece)) continue;
                    Quaternion outward = pieceRotation * Quaternion.Euler(0f, 45f, 0f);
                    Vector3 beyond = origin + outward * Vector3.forward * halfCell;
                    ScoreRamp(ray, limit, contact, beyond + Vector3.down * halfRise, outward, facing, 0.05f, ref best);
                    ScoreRamp(ray, limit, contact, beyond, outward, facing, 0.2f, ref best);
                }
                else if (BuildText.IsWallLike(piece.kind) && !piece.slanted)
                {
                    Vector3 top = origin + Vector3.up * RiseOf(piece.kind);
                    if (WallOver(top, halfRise) != null) continue;
                    bool chosen = contact.HasValue && hit.collider != null && piece.Owns(hit.collider) && contact.Value.y > top.y - roofAim;
                    for (int side = -1; side <= 1; side += 2)
                    {
                        Vector3 cell = top + forward * (halfCell * side);
                        Vector3 room = cell + Vector3.down * RiseOf(piece.kind);
                        float handicap = 0.42f - WallsOn(PieceKind.Floor, room, pieceRotation) * 0.06f - (SurfaceTaking(PieceKind.Floor, room, pieceRotation) != null ? 0.12f : 0f);
                        ScoreRamp(ray, limit, chosen ? cell : contact, cell, pieceRotation, facing, handicap, ref best);
                    }
                }
            }
            if (best.score == float.MaxValue) return false;
            position = best.position;
            rotation = best.rotation;
            int skip = QuarterOf(yaw);
            for (int turn = 1; turn <= 12 && skip > 0; turn++)
            {
                if (RampSupported(position, best.rotation * Turn(turn))) skip--;
                if (skip == 0) rotation = best.rotation * Turn(turn);
            }
            return true;
        }

        void ScoreRamp(Ray ray, float limit, Vector3? contact, Vector3 cell, Quaternion cellRotation, float facing, float handicap, ref SnapCandidate best)
        {
            Quaternion inverse = Quaternion.Inverse(cellRotation);
            float score = float.MaxValue;
            if (contact.HasValue)
            {
                Vector3 local = inverse * (contact.Value - cell);
                if (Mathf.Abs(local.x) <= rampReach && Mathf.Abs(local.z) <= rampReach && local.y > -halfRise && local.y < halfRise * 2f)
                {
                    float away = Mathf.Max(0f, Mathf.Max(-local.y, local.y - halfRise));
                    score = new Vector2(local.x, local.z).magnitude * 0.3f + away * 0.5f;
                }
            }
            if (RayPlaneY(ray, cell.y + halfRise * 0.5f, out float distance) && distance <= limit)
            {
                Vector3 local = inverse * (ray.GetPoint(distance) - cell);
                if (Mathf.Abs(local.x) <= halfCell && Mathf.Abs(local.z) <= halfCell) score = Mathf.Min(score, 0.25f + new Vector2(local.x, local.z).magnitude * 0.3f);
            }
            score += handicap;
            if (score >= best.score || CellTaken(PieceKind.Ramp, cell) != null) return;
            float closest = float.MaxValue;
            for (int turn = 0; turn < 4; turn++)
            {
                Quaternion rotation = cellRotation * Turn(turn);
                float away = Mathf.Abs(Mathf.DeltaAngle(rotation.eulerAngles.y, facing));
                if (away >= closest || !RampSupported(cell, rotation) || SlantClash(PieceKind.Ramp, cell, rotation) != null) continue;
                closest = away;
                best = new SnapCandidate { score = score, position = cell, rotation = rotation };
            }
        }

        bool RampSupported(Vector3 cell, Quaternion rotation, PlayerAgent ally = null)
        {
            if (RampAnchored(cell, rotation, ally)) return true;
            Vector3 step = rotation * Vector3.forward * cellSize + Vector3.up * halfRise;
            StructurePiece lower = FindRamp(cell - step, rotation, ally);
            StructurePiece upper = FindRamp(cell + step, rotation, ally);
            if (lower == null && upper == null) return false;
            if (lower != null && RampAnchored(lower.transform.position, rotation)) return true;
            if (upper != null && RampAnchored(upper.transform.position, rotation)) return true;
            return RampGrounded(cell, rotation);
        }

        bool RampAnchored(Vector3 cell, Quaternion rotation, PlayerAgent ally = null)
        {
            if (FindSurfaceAt(cell, rotation, null, ally, true) != null) return true;
            Vector3 low = LowEdge(cell, rotation);
            if (FindSurfaceEdge(low, rotation, null, ally) != null || FindWallBelow(low, rotation, ally) != null) return true;
            Vector3 high = HighEdge(cell, rotation);
            if (FindSurfaceEdge(high, rotation, null, ally) != null) return true;
            Vector3 forward = rotation * Vector3.forward;
            return FindOpenSlant(low, forward, ally) || FindOpenSlant(high, -forward, ally);
        }

        bool FindOpenSlant(Vector3 middle, Vector3 outward, PlayerAgent ally)
        {
            QueryNearby(middle, 0.4f, supportScratch);
            for (int i = 0; i < supportScratch.Count; i++)
            {
                StructurePiece surface = supportScratch[i];
                if (!BuildText.IsTriangle(surface.kind) || (ally != null && !IsAlly(surface, ally))) continue;
                if (Mathf.Abs(surface.transform.position.y - middle.y) > heightTolerance || HorizontalDistance(surface.transform.position, middle) > positionTolerance) continue;
                if (Vector3.Angle(surface.transform.rotation * new Vector3(1f, 0f, 1f), outward) < 3f && !IsWhole(surface)) return true;
            }
            return false;
        }

        StructurePiece SlantClash(PieceKind kind, Vector3 cell, Quaternion rotation)
        {
            SpanOf(kind, cell.y, out float low, out float high);
            QueryNearby(cell, cellSize * 1.5f, slantScratch);
            for (int i = 0; i < slantScratch.Count; i++)
            {
                StructurePiece piece = slantScratch[i];
                if (kind != PieceKind.Ramp && piece.kind != PieceKind.Ramp || !BuildText.IsSurface(piece.kind) && !FillsCell(piece.kind)) continue;
                if (!SameYaw(rotation.eulerAngles.y + 45f, piece.transform.eulerAngles.y, 90f, 3f)) continue;
                SpanOf(piece.kind, piece.transform.position.y, out float bottom, out float top);
                if (low < top - spanMargin && bottom < high - spanMargin && FootprintsOverlap(kind, cell, rotation, piece, 0.06f)) return piece;
            }
            return null;
        }

        StructurePiece FindRamp(Vector3 cell, Quaternion rotation, PlayerAgent ally)
        {
            StructurePiece ramp = FindKindAt(PieceKind.Ramp, cell, positionTolerance, heightTolerance, null);
            if (ramp == null || (ally != null && !IsAlly(ramp, ally))) return null;
            return SameYaw(rotation.eulerAngles.y, ramp.transform.eulerAngles.y, 360f, 3f) ? ramp : null;
        }

        static bool RampGrounded(Vector3 cell, Quaternion rotation)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return false;
            Vector3 low = LowEdge(cell, rotation);
            return terrain.GroundHeight(low.x, low.z, low.y) >= low.y - 0.25f;
        }

        static bool RampBuried(Vector3 cell, Quaternion rotation)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return false;
            for (int i = 0; i <= 4; i++)
            {
                float t = i * 0.25f;
                Vector3 point = Vector3.Lerp(LowEdge(cell, rotation), HighEdge(cell, rotation), t);
                if (terrain.GroundHeight(point.x, point.z, point.y) < point.y + 0.05f) return false;
            }
            return true;
        }

        bool CheckRamp(Vector3 position, Quaternion rotation, PlayerAgent player, out string reason)
        {
            reason = null;
            StructurePiece clash = CellTaken(PieceKind.Ramp, position) ?? SlantClash(PieceKind.Ramp, position, rotation);
            if (clash != null)
            {
                reason = ClashText(clash.kind);
                return false;
            }
            if (!RampSupported(position, rotation))
            {
                reason = "Sem suporte: encaixe em um piso, na borda dele ou em cima de uma parede";
                return false;
            }
            if (player != null && !canGrief && !RampSupported(position, rotation, player))
            {
                reason = "Essa construção não é sua";
                return false;
            }
            if (RampBuried(position, rotation))
            {
                reason = "Terreno no caminho";
                return false;
            }
            for (int i = 0; i < rampSlices; i++)
            {
                float height = halfRise * (i + 0.5f) / rampSlices;
                float depth = cellSize / rampSlices;
                Vector3 middle = position + rotation * new Vector3(0f, height * 0.5f + 0.03f, -halfCell + depth * (i + 0.5f));
                if (!CheckBlockers(middle, new Vector3(halfCell - 0.18f, Mathf.Max(0.04f, height * 0.5f - 0.04f), depth * 0.5f - 0.02f), rotation, true, out reason, i > 0)) return false;
            }
            return true;
        }
    }
}
