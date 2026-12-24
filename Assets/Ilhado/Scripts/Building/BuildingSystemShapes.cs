using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class BuildingSystem
    {
        public const float halfRise = storeyHeight * 0.5f;
        public const float parapetTop = 1.16f;
        public const float diagonalHalf = 2.1213203f;
        const float rootHalf = 0.70710678f;
        const float triangleCentre = -0.5f;
        const float spanMargin = 0.1f;
        const float unheldScore = 6f;
        const float crossReach = 0.35f;
        const float crossScore = 1f;
        const string slantMark = "_diagonal_";

        struct FootBox
        {
            public float x;
            public float z;
            public float half;
        }

        static readonly FootBox[] squareFoot = { new FootBox { half = halfCell } };
        static readonly FootBox[] triangleFoot = { new FootBox { x = -0.75f, z = -0.75f, half = 0.75f }, new FootBox { x = 0.375f, z = -1.125f, half = 0.375f }, new FootBox { x = -1.125f, z = 0.375f, half = 0.375f } };

        readonly Dictionary<BuildPiece, BuildPiece> counterparts = new Dictionary<BuildPiece, BuildPiece>();
        readonly List<StructurePiece> halfScratch = new List<StructurePiece>();
        readonly List<StructurePiece> parapetScratch = new List<StructurePiece>();
        readonly Vector2[] footA = new Vector2[4];
        readonly Vector2[] footB = new Vector2[4];

        public static float RiseOf(PieceKind kind) => kind == PieceKind.HalfWall || kind == PieceKind.Ramp ? halfRise : storeyHeight;

        public static float EndOf(StructurePiece wall) => wall.slanted ? diagonalHalf : halfCell;

        static float ThicknessOf(PieceKind kind) => BuildText.IsFoundation(kind) ? foundationThickness : floorThickness;

        static bool HasEdge(PieceKind kind, int edge) => edge >= 2 || !BuildText.IsTriangle(kind);

        static Vector3 CentreOf(PieceKind kind) => BuildText.IsTriangle(kind) ? new Vector3(triangleCentre, 0f, triangleCentre) : Vector3.zero;

        static Quaternion Turn(int quarters) => Quaternion.Euler(0f, quarters * 90f, 0f);

        public static bool Covers(StructurePiece piece, Vector3 point, float margin) => InsideFoot(piece.kind, Quaternion.Inverse(piece.transform.rotation) * (point - piece.transform.position), margin);

        static bool InsideFoot(PieceKind kind, Vector3 local, float margin)
        {
            float reach = halfCell + margin;
            if (Mathf.Abs(local.x) > reach || Mathf.Abs(local.z) > reach) return false;
            return !BuildText.IsTriangle(kind) || (local.x + local.z) * rootHalf <= margin;
        }

        static bool OnEdge(PieceKind kind, Vector3 local)
        {
            bool triangle = BuildText.IsTriangle(kind);
            float x = triangle ? -local.x : Mathf.Abs(local.x);
            float z = triangle ? -local.z : Mathf.Abs(local.z);
            if (Mathf.Abs(x - halfCell) <= positionTolerance && Mathf.Abs(z) <= positionTolerance) return true;
            return Mathf.Abs(z - halfCell) <= positionTolerance && Mathf.Abs(x) <= positionTolerance;
        }

        static bool AreHalves(PieceKind kind, Vector3 cell, Quaternion rotation, StructurePiece other)
        {
            if (!BuildText.IsTriangle(kind) || !BuildText.IsTriangle(other.kind)) return false;
            return HorizontalDistance(cell, other.transform.position) <= positionTolerance && SameYaw(rotation.eulerAngles.y + 180f, other.transform.eulerAngles.y, 360f, 3f);
        }

        static bool SharesEdge(PieceKind kind, Vector3 cell, Quaternion rotation, StructurePiece other)
        {
            if (AreHalves(kind, cell, rotation, other)) return true;
            Vector3 middle = (other.transform.position - cell) * 0.5f;
            middle.y = 0f;
            if (!SameYaw(rotation.eulerAngles.y, other.transform.eulerAngles.y, 90f, 3f)) return false;
            return OnEdge(kind, Quaternion.Inverse(rotation) * middle) && OnEdge(other.kind, Quaternion.Inverse(other.transform.rotation) * -middle);
        }

        static bool CrossesSurface(PieceKind surface, float surfaceYaw, float wallYaw) => SameYaw(wallYaw, surfaceYaw + 45f, BuildText.IsTriangle(surface) ? 180f : 90f, 3f);

        static void SpanOf(PieceKind kind, float height, out float low, out float high)
        {
            bool surface = BuildText.IsSurface(kind);
            low = surface ? height - ThicknessOf(kind) : height;
            high = surface ? height : height + (BuildText.IsWallLike(kind) ? Mathf.Min(wallHeight, RiseOf(kind)) : RiseOf(kind));
        }

        static bool FillsCell(PieceKind kind) => kind == PieceKind.Stairs || kind == PieceKind.Ramp;

        static bool CanClash(PieceKind kind, bool slanted, StructurePiece other)
        {
            if (FillsCell(kind)) return FillsCell(other.kind) || BuildText.IsSurface(other.kind) || other.slanted;
            return FillsCell(other.kind) && (BuildText.IsSurface(kind) || slanted);
        }

        StructurePiece CellTaken(PieceKind kind, Vector3 cell, bool slanted = false)
        {
            SpanOf(kind, cell.y, out float low, out float high);
            QueryNearby(cell, 0.5f, supportScratch);
            for (int i = 0; i < supportScratch.Count; i++)
            {
                StructurePiece piece = supportScratch[i];
                if (!CanClash(kind, slanted, piece)) continue;
                SpanOf(piece.kind, piece.transform.position.y, out float bottom, out float top);
                if (low < top - spanMargin && bottom < high - spanMargin) return piece;
            }
            return null;
        }

        static string ClashText(PieceKind kind)
        {
            switch (kind)
            {
                case PieceKind.Stairs: return "Tem uma escada no caminho";
                case PieceKind.Ramp: return "Tem uma rampa no caminho";
                default: return BuildText.IsWallLike(kind) ? "Tem uma parede no caminho" : "Tem um piso no caminho";
            }
        }

        StructurePiece SurfaceTaking(PieceKind kind, Vector3 cell, Quaternion rotation)
        {
            QueryNearby(cell, 0.6f, supportScratch);
            for (int i = 0; i < supportScratch.Count; i++)
            {
                StructurePiece piece = supportScratch[i];
                if (!BuildText.IsSurface(piece.kind) || AreHalves(kind, cell, rotation, piece)) continue;
                float limit = BuildText.IsFoundation(kind) && BuildText.IsFoundation(piece.kind) ? 1f : 0.3f;
                if (Mathf.Abs(piece.transform.position.y - cell.y) <= limit) return piece;
            }
            return null;
        }

        bool IsWhole(StructurePiece surface)
        {
            if (!BuildText.IsTriangle(surface.kind)) return true;
            Vector3 cell = surface.transform.position;
            QueryNearby(cell, 0.5f, halfScratch);
            for (int i = 0; i < halfScratch.Count; i++)
            {
                if (Mathf.Abs(halfScratch[i].transform.position.y - cell.y) <= heightTolerance && AreHalves(surface.kind, cell, surface.transform.rotation, halfScratch[i])) return true;
            }
            return false;
        }

        StructurePiece WallOver(Vector3 foot, float rise)
        {
            QueryNearby(foot, 0.4f, supportScratch);
            for (int i = 0; i < supportScratch.Count; i++)
            {
                StructurePiece piece = supportScratch[i];
                if (!BuildText.IsWallLike(piece.kind)) continue;
                float bottom = piece.transform.position.y;
                if (bottom < foot.y + rise - 0.3f && foot.y < bottom + RiseOf(piece.kind) - 0.3f) return piece;
            }
            return null;
        }

        StructurePiece FindDiagonal(Vector3 position, Quaternion rotation, PlayerAgent ally = null)
        {
            QueryNearby(position, 0.4f, supportScratch);
            for (int i = 0; i < supportScratch.Count; i++)
            {
                StructurePiece surface = supportScratch[i];
                if (!BuildText.IsSurface(surface.kind) || (ally != null && !IsAlly(surface, ally))) continue;
                Vector3 delta = surface.transform.position - position;
                if (Mathf.Abs(delta.y) > heightTolerance || delta.x * delta.x + delta.z * delta.z > positionTolerance * positionTolerance) continue;
                if (CrossesSurface(surface.kind, surface.transform.eulerAngles.y, rotation.eulerAngles.y)) return surface;
            }
            return null;
        }

        public BuildPiece Fitted(BuildPiece piece, Vector3 position, Quaternion rotation)
        {
            if (piece == null || !BuildText.IsWallLike(piece.kind)) return piece;
            StructurePiece template = TemplateOf(piece);
            bool slant = IsSlant(position, rotation);
            if (template == null || template.slanted == slant) return piece;
            if (counterparts.TryGetValue(piece, out BuildPiece other)) return other;
            string tier = BuildText.MaterialId(piece.tier);
            other = catalog.Find(slant ? piece.id.Replace("_" + tier, slantMark + tier) : piece.id.Replace(slantMark, "_")) ?? piece;
            counterparts[piece] = other;
            return other;
        }

        bool IsSlant(Vector3 position, Quaternion rotation)
        {
            if (FindDiagonal(position, rotation) != null) return true;
            StructurePiece below = FindWallBelow(position, rotation);
            return below != null && below.slanted;
        }

        StructurePiece FindWallBase(bool slanted, Vector3 position, Quaternion rotation, PlayerAgent ally = null)
        {
            StructurePiece surface = slanted ? FindDiagonal(position, rotation, ally) : FindSurfaceEdge(position, rotation, null, ally);
            return surface != null ? surface : FindWallBelow(position, rotation, ally);
        }

        bool TouchesFoundation(PieceKind kind, Vector3 slot, Quaternion rotation)
        {
            QueryNearby(slot, cellSize + 0.4f, supportScratch);
            for (int i = 0; i < supportScratch.Count; i++)
            {
                StructurePiece piece = supportScratch[i];
                if (BuildText.IsFoundation(piece.kind) && Mathf.Abs(piece.transform.position.y - slot.y) <= heightTolerance && SharesEdge(kind, slot, rotation, piece)) return true;
            }
            return false;
        }

        int WallsOn(PieceKind kind, Vector3 slot, Quaternion rotation)
        {
            int total = 0;
            for (int i = 0; i < edgeDirections.Length; i++)
            {
                if (HasEdge(kind, i) && FindWallAt(slot + rotation * edgeDirections[i] * halfCell, null) != null) total++;
            }
            StructurePiece across = FindWallAt(slot, null);
            if (across != null && across.slanted && CrossesSurface(kind, rotation.eulerAngles.y, across.transform.eulerAngles.y)) total++;
            return total;
        }

        void ScoreFoundation(PieceKind kind, Vector3 slot, Quaternion slotRotation, Ray ray, float limit, bool under, ref SnapCandidate best)
        {
            Vector3 reference = ray.GetPoint(limit);
            if (Mathf.Abs(slot.y - reference.y) > maxStiltLength + 1.5f) return;
            bool triangle = BuildText.IsTriangle(kind);
            if (triangle && RayPlaneY(ray, slot.y, out float level) && level < limit) reference = ray.GetPoint(level);
            int turns = triangle ? 4 : 1;
            for (int turn = 0; turn < turns; turn++)
            {
                Quaternion rotation = slotRotation * Turn(turn);
                float score = HorizontalDistance(slot + rotation * CentreOf(kind), reference);
                if (score > foundationSnapRadius) continue;
                if (under) score -= WallsOn(kind, slot, rotation) * 0.3f;
                if (score >= best.score - (under ? 0.01f : 0f) || !FoundationFits(kind, slot, rotation, under)) continue;
                best = new SnapCandidate { score = score, position = slot, rotation = rotation, under = under };
            }
        }

        bool FoundationFits(PieceKind kind, Vector3 slot, Quaternion rotation, bool under)
        {
            if (under ? !FitsTerrain(kind, slot, rotation) : BuildText.IsTriangle(kind) && !TouchesFoundation(kind, slot, rotation)) return false;
            return SurfaceTaking(kind, slot, rotation) == null && CellTaken(kind, slot) == null && SlantClash(kind, slot, rotation) == null;
        }

        bool SnapFoundation(PieceKind kind, Ray ray, float yaw, bool hasHit, RaycastHit hit, out Vector3 position, out Quaternion rotation)
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            freePlacement = false;
            if (!hasHit) return false;
            Vector3 reference = hit.point;
            QueryNearby(reference, cellSize * 2.5f, nearby);
            var best = new SnapCandidate { score = float.MaxValue, rotation = Quaternion.identity };
            for (int i = 0; i < nearby.Count; i++)
            {
                StructurePiece piece = nearby[i];
                if (!BuildText.IsFoundation(piece.kind)) continue;
                Vector3 origin = piece.transform.position;
                Quaternion pieceRotation = piece.transform.rotation;
                if (BuildText.IsTriangle(kind) && BuildText.IsTriangle(piece.kind)) ScoreFoundation(kind, origin, pieceRotation, ray, hit.distance, false, ref best);
                for (int edge = 0; edge < 4; edge++)
                {
                    if (HasEdge(piece.kind, edge)) ScoreFoundation(kind, origin + pieceRotation * edgeDirections[edge] * cellSize, pieceRotation, ray, hit.distance, false, ref best);
                }
            }
            for (int i = 0; i < nearby.Count; i++)
            {
                StructurePiece piece = nearby[i];
                Vector3 origin = piece.transform.position;
                Quaternion pieceRotation = piece.transform.rotation;
                Vector3 forward = pieceRotation * Vector3.forward;
                if (piece.kind == PieceKind.Ramp)
                {
                    ScoreFoundation(kind, origin, pieceRotation, ray, hit.distance, true, ref best);
                    ScoreFoundation(kind, origin - forward * cellSize, pieceRotation, ray, hit.distance, true, ref best);
                    ScoreFoundation(kind, origin + forward * cellSize + Vector3.up * halfRise, pieceRotation, ray, hit.distance, true, ref best);
                    continue;
                }
                bool wall = BuildText.IsWallLike(piece.kind) && !piece.slanted;
                bool floor = BuildText.IsFloor(piece.kind);
                if (!wall && !floor && piece.kind != PieceKind.Stairs && !piece.slanted) continue;
                if (piece.slanted) pieceRotation *= Quaternion.Euler(0f, 45f, 0f);
                for (int storey = floor ? 1 : 0; storey < 2; storey++)
                {
                    for (int side = -1; side <= 1; side += 2) ScoreFoundation(kind, origin + forward * (wall ? halfCell * side : 0f) + Vector3.down * (storeyHeight * storey), pieceRotation, ray, hit.distance, true, ref best);
                }
            }
            if (best.score < float.MaxValue)
            {
                position = best.position;
                rotation = best.rotation;
                if (!BuildText.IsTriangle(kind)) return true;
                int skip = QuarterOf(yaw);
                for (int turn = 1; turn <= 12 && skip > 0; turn++)
                {
                    if (FoundationFits(kind, position, best.rotation * Turn(turn), best.under)) skip--;
                    if (skip == 0) rotation = best.rotation * Turn(turn);
                }
                return true;
            }
            if (hit.collider != null && hit.collider.gameObject.layer == Layers.structure) return false;
            rotation = Quaternion.Euler(0f, YawOf(ray.direction) + yaw, 0f);
            position = reference;
            position.y = FoundationHeight(kind, position, rotation);
            freePlacement = true;
            return true;
        }

        void ScoreDiagonals(PieceKind kind, StructurePiece support, Ray ray, float limit, bool onPlane, Vector3 local, ref SnapCandidate best)
        {
            Vector3 origin = support.transform.position;
            bool triangle = BuildText.IsTriangle(support.kind);
            var view = new Vector3(ray.direction.x, 0f, ray.direction.z);
            view.Normalize();
            for (int turn = 0; turn < (triangle ? 1 : 2); turn++)
            {
                Quaternion across = Quaternion.Euler(0f, 45f + turn * 90f, 0f);
                Quaternion rotation = support.transform.rotation * across;
                Vector3 normal = rotation * Vector3.forward;
                float score = float.MaxValue;
                if (onPlane && triangle)
                {
                    float along = Mathf.Max(Mathf.Abs(Vector3.Dot(local, across * Vector3.right)) - diagonalHalf, 0f);
                    float beyond = Vector3.Dot(local, across * Vector3.forward);
                    score = Focused(Mathf.Sqrt(along * along + beyond * beyond));
                }
                else if (onPlane && new Vector2(local.x, local.z).magnitude <= crossReach) score = crossScore + new Vector2(local.x, local.z).magnitude * 0.5f + (1f - Mathf.Abs(Vector3.Dot(normal, view))) * 0.12f;
                if (triangle && RayPlane(ray, origin, normal, out float distance) && distance <= limit)
                {
                    Vector3 point = ray.GetPoint(distance);
                    float up = point.y - origin.y;
                    if (Mathf.Abs(Vector3.Dot(point - origin, rotation * Vector3.right)) <= diagonalHalf && up >= 0f && up <= wallHeight) score = Mathf.Min(score, 0.05f);
                }
                if (score > 1.35f) continue;
                score += HorizontalDistance(ray.origin, origin) * 0.002f;
                if (score >= best.score || WallOver(origin, RiseOf(kind)) != null || CellTaken(kind, origin, true) != null) continue;
                best = new SnapCandidate { score = score, position = origin, rotation = rotation, under = !triangle };
            }
        }

        void ScoreFloor(PieceKind kind, Ray ray, float limit, Vector3 cell, Quaternion cellRotation, ref SnapCandidate best)
        {
            if (!RayPlaneY(ray, cell.y - floorThickness * 0.5f, out float distance) || distance > limit) return;
            Vector3 local = Quaternion.Inverse(cellRotation) * (ray.GetPoint(distance) - cell);
            local.y = 0f;
            float outsideX = Mathf.Max(Mathf.Abs(local.x) - halfCell, 0f);
            float outsideZ = Mathf.Max(Mathf.Abs(local.z) - halfCell, 0f);
            float outside = Mathf.Sqrt(outsideX * outsideX + outsideZ * outsideZ);
            if (outside > 0.9f) return;
            bool triangle = BuildText.IsTriangle(kind);
            for (int turn = 0; turn < (triangle ? 4 : 1); turn++)
            {
                Vector3 spot = Quaternion.Inverse(Turn(turn)) * local;
                float beyond = triangle ? Mathf.Max(outside, (spot.x + spot.z) * rootHalf) : outside;
                float score = beyond * 4f + (spot - CentreOf(kind)).magnitude * 0.1f;
                Quaternion rotation = cellRotation * Turn(turn);
                if (score >= best.score || !FloorFits(kind, cell, rotation, false)) continue;
                bool held = HasFloorSupport(kind, cell, rotation, null, true);
                if (!held) score += unheldScore;
                if (score >= best.score) continue;
                best = new SnapCandidate { score = score, position = cell, rotation = rotation, under = held };
            }
        }

        bool FloorFits(PieceKind kind, Vector3 cell, Quaternion rotation, bool held)
        {
            if (SurfaceTaking(kind, cell, rotation) != null || CellTaken(kind, cell) != null || SlantClash(kind, cell, rotation) != null) return false;
            return !held || HasFloorSupport(kind, cell, rotation, null, true);
        }

        bool SnapFloor(PieceKind kind, Ray ray, float yaw, bool hasHit, RaycastHit hit, out Vector3 position, out Quaternion rotation)
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            float limit = hasHit ? hit.distance + 0.6f : snapRayLength;
            QueryNearby(ray.origin, snapRayLength, nearby);
            var best = new SnapCandidate { score = float.MaxValue, rotation = Quaternion.identity };
            for (int i = 0; i < nearby.Count; i++)
            {
                StructurePiece piece = nearby[i];
                Vector3 origin = piece.transform.position;
                Quaternion pieceRotation = piece.transform.rotation;
                if (BuildText.IsWallLike(piece.kind))
                {
                    Vector3 top = origin + Vector3.up * RiseOf(piece.kind);
                    if (piece.kind == PieceKind.HalfWall && WallOver(top, halfRise) != null) continue;
                    if (piece.slanted)
                    {
                        ScoreFloor(kind, ray, limit, top, pieceRotation * Quaternion.Euler(0f, 45f, 0f), ref best);
                        continue;
                    }
                    for (int side = -1; side <= 1; side += 2) ScoreFloor(kind, ray, limit, top + pieceRotation * Vector3.forward * (halfCell * side), pieceRotation, ref best);
                }
                else if (BuildText.IsFloor(piece.kind))
                {
                    if (BuildText.IsTriangle(kind) && BuildText.IsTriangle(piece.kind)) ScoreFloor(kind, ray, limit, origin, pieceRotation, ref best);
                    for (int edge = 0; edge < 4; edge++)
                    {
                        if (HasEdge(piece.kind, edge)) ScoreFloor(kind, ray, limit, origin + pieceRotation * edgeDirections[edge] * cellSize, pieceRotation, ref best);
                    }
                }
            }
            if (best.score == float.MaxValue) return false;
            position = best.position;
            rotation = best.rotation;
            int skip = QuarterOf(yaw);
            if (!BuildText.IsTriangle(kind))
            {
                rotation *= Turn(skip);
                return true;
            }
            for (int turn = 1; turn <= 12 && skip > 0; turn++)
            {
                if (FloorFits(kind, position, best.rotation * Turn(turn), best.under)) skip--;
                if (skip == 0) rotation = best.rotation * Turn(turn);
            }
            return true;
        }

        bool CheckFoot(PieceKind kind, Vector3 position, Quaternion rotation, float bottom, float top, float margin, bool bodiesOnly, bool includePlaceables, out string reason)
        {
            reason = null;
            FootBox[] boxes = BuildText.IsTriangle(kind) ? triangleFoot : squareFoot;
            for (int i = 0; i < boxes.Length; i++)
            {
                Vector3 middle = position + rotation * new Vector3(boxes[i].x, (bottom + top) * 0.5f, boxes[i].z);
                var half = new Vector3(boxes[i].half - margin, (top - bottom) * 0.5f, boxes[i].half - margin);
                if (bodiesOnly ? !CheckCreatures(middle, half, rotation, out reason) : !CheckBlockers(middle, half, rotation, includePlaceables, out reason)) return false;
            }
            return true;
        }

        static int Corners(PieceKind kind, Vector3 position, Quaternion rotation, float inset, Vector2[] into)
        {
            float near = halfCell - inset;
            bool triangle = BuildText.IsTriangle(kind);
            float far = triangle ? near - inset / rootHalf : near;
            int count = triangle ? 3 : 4;
            for (int i = 0; i < count; i++)
            {
                Vector3 local = i == 0 ? new Vector3(-near, 0f, -near) : i == 1 ? new Vector3(far, 0f, -near) : i == 2 && !triangle ? new Vector3(near, 0f, near) : new Vector3(-near, 0f, far);
                Vector3 corner = position + rotation * local;
                into[i] = new Vector2(corner.x, corner.z);
            }
            return count;
        }

        bool FootprintsOverlap(PieceKind kind, Vector3 position, Quaternion rotation, StructurePiece other, float inset)
        {
            int countA = Corners(kind, position, rotation, inset, footA);
            int countB = Corners(other.kind, other.transform.position, other.transform.rotation, inset, footB);
            return !IsApart(footA, countA, footB, countB) && !IsApart(footB, countB, footA, countA);
        }

        static bool IsApart(Vector2[] shape, int count, Vector2[] other, int otherCount)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2 edge = shape[(i + 1) % count] - shape[i];
                var normal = new Vector2(edge.y, -edge.x);
                float inside = Vector2.Dot(shape[(i + 2) % count] - shape[i], normal);
                bool apart = true;
                for (int j = 0; j < otherCount && apart; j++) apart = Vector2.Dot(other[j] - shape[i], normal) * Mathf.Sign(inside) <= 0f;
                if (apart) return true;
            }
            return false;
        }

        public void RefreshAround(StructurePiece piece)
        {
            RefreshPosts(piece);
            RefreshParapets(piece);
        }

        void RefreshParapets(StructurePiece piece)
        {
            if (piece == null || FillsCell(piece.kind) && piece.kind != PieceKind.Ramp || piece.kind == PieceKind.Door || piece.kind == PieceKind.Placeable) return;
            Vector3 origin = piece.transform.position;
            QueryNearby(origin, cellSize, parapetScratch);
            for (int i = 0; i < parapetScratch.Count; i++)
            {
                StructurePiece wall = parapetScratch[i];
                if (wall.kind != PieceKind.HalfWall || Mathf.Abs(wall.transform.position.y - origin.y) > storeyHeight + heightTolerance) continue;
                wall.SetLow(StandsLow(wall.transform.position, wall.transform.rotation, wall.slanted));
            }
        }

        public bool StandsLow(Vector3 position, Quaternion rotation, bool slanted)
        {
            Vector3 top = position + Vector3.up * halfRise;
            if (slanted) return FindDiagonal(position, rotation) != null && WallOver(top, halfRise) == null && FindDiagonal(top, rotation) == null;
            if (FindSurfaceEdge(position, rotation, null) == null) return false;
            if (WallOver(top, halfRise) != null || FindSurfaceEdge(top, rotation, null) != null) return false;
            QueryNearby(top, halfCell + 0.4f, supportScratch);
            for (int i = 0; i < supportScratch.Count; i++)
            {
                StructurePiece ramp = supportScratch[i];
                Vector3 delta = top - ramp.transform.position;
                if (ramp.kind == PieceKind.Ramp && Mathf.Abs(delta.y) <= heightTolerance && OnEdge(PieceKind.Floor, Quaternion.Inverse(ramp.transform.rotation) * delta)) return false;
            }
            return true;
        }

        public void ServerCheckLoose(Vector3 position, float height)
        {
            if (Game.isServer) collapseQueue.Add(new CollapseCheck { position = position, height = height, time = Time.time + collapseDelay });
        }
    }
}
