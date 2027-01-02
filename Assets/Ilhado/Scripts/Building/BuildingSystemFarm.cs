using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class BuildingSystem
    {
        const float fenceReach = 3.6f;
        const float fenceMagnet = 0.55f;
        const float fenceTwin = 0.3f;
        const float fenceShort = 1.9f;
        const float fenceSteepest = 1f;
        const float gateSteepest = 0.36f;
        const float farmFoot = 0.46f;
        const float poleFoot = 0.95f;

        readonly List<StructurePiece> farmScratch = new List<StructurePiece>();

        public float spanLength { get; set; } = FenceSection.fullLength;

        bool SnapFarm(BuildPiece piece, Ray ray, float yaw, bool hasHit, RaycastHit hit, out Vector3 position, out Quaternion rotation)
        {
            if (piece.mount != MountKind.Floor) return SnapMounted(piece.mount, ray, yaw, hasHit, hit, out position, out rotation);
            StructurePiece template = TemplateOf(piece);
            if (template != null && template.TryGetComponent(out FenceSection fence)) return SnapFence(fence, ray, yaw, hasHit, hit, out position, out rotation);
            if (piece.id == FarmPier.id || piece.id == FarmPier.stairsId) return SnapPier(ray, yaw, hasHit, hit, out position, out rotation);
            return SnapFree(ray, yaw, hasHit, hit, out position, out rotation);
        }

        bool SnapFence(FenceSection template, Ray ray, float yaw, bool hasHit, RaycastHit hit, out Vector3 position, out Quaternion rotation)
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            spanLength = template.isGate ? template.shape.length : FenceSection.fullLength;
            if (!hasHit) return false;
            Vector3 cursor = hit.point;
            StructurePiece touched = hit.collider.GetComponentInParent<StructurePiece>();
            bool barrier = Mathf.Abs(hit.normal.y) < 0.4f && !IsTerrainCollider(hit.collider) && !IsNature(hit.collider) && (touched == null || !(touched.farm is FenceSection));
            float facing = YawOf(ray.direction) + yaw;
            QueryNearby(cursor, fenceReach + FenceSection.longest, farmScratch);
            FenceSection aimed = EndUnder(cursor, out Vector3 goal);
            bool anchored = false;
            Vector3 anchor = Vector3.zero;
            Vector3 anchorWay = Vector3.zero;
            float best = float.MaxValue;
            for (int i = 0; i < farmScratch.Count; i++)
            {
                if (!(farmScratch[i].farm is FenceSection fence)) continue;
                for (int side = 0; side < 2; side++)
                {
                    Vector3 end = fence.End(side);
                    float away = HorizontalDistance(end, cursor);
                    if (aimed != null && (fence == aimed || HorizontalDistance(end, goal) < FenceSection.shortest || HorizontalDistance(end, goal) > FenceSection.longest || Joined(end, goal) || EndsAt(end) > 1)) continue;
                    if (away > fenceReach || Mathf.Abs(FenceShape.GroundAt(new Vector3(end.x, cursor.y, end.z)) - cursor.y) > 2.4f) continue;
                    float score = away + (EndsAt(end) > 1 ? 0.9f : 0f) + (away < fenceMagnet ? 0.4f : 0f);
                    if (score >= best) continue;
                    best = score;
                    anchored = true;
                    anchor = end;
                    anchorWay = fence.transform.right * (side == 0 ? -1f : 1f);
                }
            }
            if (!anchored && aimed != null)
            {
                anchored = true;
                anchor = goal;
                anchorWay = (goal - aimed.transform.position).normalized;
                anchorWay = new Vector3(anchorWay.x, 0f, anchorWay.z).normalized;
                cursor = goal;
            }
            if (!anchored)
            {
                rotation = Quaternion.Euler(0f, facing, 0f);
                position = cursor;
                if (barrier)
                {
                    Vector3 outward = new Vector3(hit.normal.x, 0f, hit.normal.z).normalized;
                    rotation = Quaternion.LookRotation(Quaternion.Euler(0f, yaw, 0f) * Vector3.Cross(outward, Vector3.up), Vector3.up);
                    position = cursor + outward * (spanLength * 0.5f);
                }
                position.y = FenceShape.GroundAt(position);
                return true;
            }
            Vector3 offset = cursor - anchor;
            offset.y = 0f;
            Vector3 way = offset.magnitude > 0.35f ? offset.normalized : anchorWay;
            bool joined = false;
            if (!template.isGate)
            {
                float closest = aimed != null && HorizontalDistance(goal, anchor) < 0.01f ? 0f : fenceMagnet;
                for (int i = 0; i < farmScratch.Count; i++)
                {
                    if (!(farmScratch[i].farm is FenceSection fence)) continue;
                    for (int side = 0; side < 2; side++)
                    {
                        Vector3 end = fence.End(side);
                        float away = HorizontalDistance(end, cursor);
                        float span = HorizontalDistance(end, anchor);
                        if (away >= closest || span < FenceSection.shortest || span > FenceSection.longest) continue;
                        closest = away;
                        joined = true;
                        way = new Vector3(end.x - anchor.x, 0f, end.z - anchor.z).normalized;
                        spanLength = span;
                    }
                }
                if (!joined && barrier && offset.magnitude >= FenceSection.shortest && offset.magnitude <= FenceSection.longest)
                {
                    joined = true;
                    spanLength = offset.magnitude;
                }
            }
            if (!joined)
            {
                if (!template.isGate && offset.magnitude > 0.35f && offset.magnitude < fenceShort) spanLength = Mathf.Max(FenceSection.shortest, offset.magnitude);
                float turn = Vector3.SignedAngle(anchorWay, way, Vector3.up);
                float snapped = Mathf.Round(turn / 45f) * 45f;
                if (Mathf.Abs(turn - snapped) < 5f) way = Quaternion.Euler(0f, snapped, 0f) * anchorWay;
            }
            position = anchor + way * (spanLength * 0.5f);
            position.y = FenceShape.GroundAt(new Vector3(position.x, (anchor.y + cursor.y) * 0.5f, position.z));
            rotation = Quaternion.LookRotation(Vector3.Cross(way, Vector3.up), Vector3.up);
            return true;
        }

        FenceSection EndUnder(Vector3 cursor, out Vector3 goal)
        {
            FenceSection found = null;
            goal = cursor;
            float closest = fenceMagnet;
            for (int i = 0; i < farmScratch.Count; i++)
            {
                if (!(farmScratch[i].farm is FenceSection fence)) continue;
                for (int side = 0; side < 2; side++)
                {
                    Vector3 end = fence.End(side);
                    float away = HorizontalDistance(end, cursor);
                    if (away >= closest) continue;
                    closest = away;
                    found = fence;
                    goal = end;
                }
            }
            return found;
        }

        bool Joined(Vector3 a, Vector3 b)
        {
            for (int i = 0; i < farmScratch.Count; i++)
            {
                if (!(farmScratch[i].farm is FenceSection fence)) continue;
                Vector3 c = fence.End(0);
                Vector3 d = fence.End(1);
                if (HorizontalDistance(a, c) < fenceTwin && HorizontalDistance(b, d) < fenceTwin || HorizontalDistance(a, d) < fenceTwin && HorizontalDistance(b, c) < fenceTwin) return true;
            }
            return false;
        }

        internal bool MatchFarm(BuildPiece piece, float yaw, Vector3 position, ref Quaternion rotation)
        {
            if (piece.group != BuildGroup.Farm) return true;
            bool roof = piece.kind == PieceKind.Floor;
            bool gable = piece.id == "celeiro_oitao" || piece.id == "estufa_oitao";
            if (!roof && !gable) return true;
            QueryNearby(position, cellSize * 1.6f, farmScratch);
            Quaternion best = rotation;
            float top = float.MinValue;
            Quaternion basis = rotation * Quaternion.Inverse(Turn(QuarterOf(yaw)));
            if (gable) basis = rotation;
            for (int quarter = 0; quarter < 4; quarter += gable ? 2 : 1)
            {
                Quaternion option = basis * Turn(quarter);
                float score = roof ? RoofScore(piece, position, option) : GableScore(position, option);
                if (score <= top + 0.01f) continue;
                top = score;
                best = option;
            }
            rotation = best * (gable ? Turn(QuarterOf(yaw) % 2 == 1 ? 2 : 0) : Turn(QuarterOf(yaw)));
            return true;
        }

        float GableScore(Vector3 position, Quaternion option)
        {
            float score = 0f;
            for (int i = 0; i < farmScratch.Count; i++)
            {
                StructurePiece roof = farmScratch[i];
                if (roof.kind != PieceKind.Floor || roof.definition?.group != BuildGroup.Farm || Mathf.Abs(roof.place.y - position.y) > heightTolerance || Mathf.Abs(HorizontalDistance(roof.place, position) - halfCell) > 0.2f) continue;
                score += Vector3.Dot(option * Vector3.right, roof.facing * Vector3.back);
            }
            if (score != 0f) return score;
            for (int i = 0; i < farmScratch.Count; i++)
            {
                StructurePiece wall = farmScratch[i];
                if (!BuildText.IsWallLike(wall.kind) || Mathf.Abs(wall.place.y + storeyHeight - position.y) > heightTolerance || !SameYaw(wall.facingYaw, option.eulerAngles.y + 90f, 180f, 5f)) continue;
                Vector3 offset = wall.place - position;
                float aside = Vector3.Dot(offset, option * Vector3.right);
                if (Mathf.Abs(Mathf.Abs(aside) - halfCell) < 0.2f) score += Mathf.Sign(aside);
            }
            return score;
        }

        float RoofScore(BuildPiece piece, Vector3 position, Quaternion option)
        {
            float score = 0f;
            Vector3 eave = option * Vector3.back;
            for (int i = 0; i < farmScratch.Count; i++)
            {
                StructurePiece other = farmScratch[i];
                Vector3 offset = other.place - position;
                float height = offset.y;
                offset.y = 0f;
                float ahead = Vector3.Dot(offset, eave);
                float aside = Mathf.Abs(Vector3.Dot(offset, option * Vector3.right));
                if (other.kind == PieceKind.Floor && other.pieceId == piece.id && Mathf.Abs(height) < heightTolerance)
                {
                    float same = Vector3.Dot(other.facing * Vector3.back, eave);
                    if (aside > 2.8f && Mathf.Abs(ahead) < 0.2f) score += same * 2f;
                    if (ahead < -2.8f && aside < 0.2f) score -= same * 2f;
                    if (ahead > 2.8f && aside < 0.2f) score -= 2f;
                }
                if (!BuildText.IsWallLike(other.kind)) continue;
                if (Mathf.Abs(height) < heightTolerance && Mathf.Abs(aside - halfCell) < 0.2f && Mathf.Abs(ahead) < 0.2f) score += 3f * Vector3.Dot(other.facing * Vector3.right, eave);
                if (Mathf.Abs(height + storeyHeight) < heightTolerance && Mathf.Abs(ahead - halfCell) < 0.2f && aside < 0.2f) score += 1f;
                if (Mathf.Abs(height + storeyHeight) < heightTolerance && Mathf.Abs(ahead + halfCell) < 0.2f && aside < 0.2f) score -= 1f;
            }
            return score;
        }

        int EndsAt(Vector3 point)
        {
            int count = 0;
            for (int i = 0; i < farmScratch.Count; i++)
            {
                if (!(farmScratch[i].farm is FenceSection fence)) continue;
                for (int side = 0; side < 2; side++)
                {
                    if (HorizontalDistance(fence.End(side), point) < 0.14f) count++;
                }
            }
            return count;
        }

        bool CheckFence(FenceSection template, Vector3 position, Quaternion rotation, out string reason)
        {
            reason = null;
            float length = template.isGate ? template.shape.length : Mathf.Clamp(spanLength, FenceSection.shortest, FenceSection.longest);
            Vector3 along = rotation * Vector3.right;
            if (FenceShape.Steepness(position, along, length) > (template.isGate ? gateSteepest : fenceSteepest))
            {
                reason = template.isGate ? "Portão precisa de um chão mais plano" : "Morro íngreme demais para a cerca";
                return false;
            }
            if (Game.terrain != null && position.y < Game.terrain.seaLevel - 0.5f)
            {
                reason = "Fundo demais para uma cerca";
                return false;
            }
            Vector3 a = position - along * (length * 0.5f);
            Vector3 b = position + along * (length * 0.5f);
            QueryNearby(position, FenceSection.longest + 1f, farmScratch);
            for (int i = 0; i < farmScratch.Count; i++)
            {
                if (!(farmScratch[i].farm is FenceSection fence) || Mathf.Abs(fence.transform.position.y - position.y) > 3f) continue;
                Vector3 c = fence.End(0);
                Vector3 d = fence.End(1);
                bool twin = HorizontalDistance(a, c) < fenceTwin && HorizontalDistance(b, d) < fenceTwin || HorizontalDistance(a, d) < fenceTwin && HorizontalDistance(b, c) < fenceTwin;
                if (!twin && !CrossesInside(a, b, c, d)) continue;
                reason = "Já tem uma cerca aqui";
                return false;
            }
            int mask = Layers.structureMask | Layers.worldMask | Layers.defaultMask | bodyMask;
            var half = new Vector3(Mathf.Max(0.1f, length * 0.5f - 0.3f), 0.35f, template.shape.thickness * 0.4f);
            int found = Physics.OverlapBoxNonAlloc(position + Vector3.up * 0.75f, half, overlapBuffer, rotation, mask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < found; i++)
            {
                Collider collider = overlapBuffer[i];
                if (collider == null || IsTerrainCollider(collider)) continue;
                StructurePiece owner = collider.GetComponentInParent<StructurePiece>();
                if (owner != null && (!owner.isAlive || owner.farm is FenceSection) || owner == null && IsNature(collider)) continue;
                reason = Obstacle(collider) ?? "Espaço ocupado";
                return false;
            }
            return true;
        }

        static bool CrossesInside(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            var first = new Vector2(b.x - a.x, b.z - a.z);
            var second = new Vector2(d.x - c.x, d.z - c.z);
            var offset = new Vector2(c.x - a.x, c.z - a.z);
            float turn = first.x * second.y - first.y * second.x;
            if (Mathf.Abs(turn) < 0.01f)
            {
                float length = first.magnitude;
                Vector2 way = first / length;
                if (Mathf.Abs(offset.x * way.y - offset.y * way.x) > 0.15f) return false;
                float from = Vector2.Dot(offset, way);
                float to = Vector2.Dot(offset + second, way);
                return Mathf.Min(Mathf.Max(from, to), length) - Mathf.Max(Mathf.Min(from, to), 0f) > 0.25f;
            }
            float t = (offset.x * second.y - offset.y * second.x) / turn * first.magnitude;
            float u = (offset.x * first.y - offset.y * first.x) / turn * second.magnitude;
            const float edge = 0.2f;
            return t > edge && t < first.magnitude - edge && u > edge && u < second.magnitude - edge;
        }

        bool SnapPier(Ray ray, float yaw, bool hasHit, RaycastHit hit, out Vector3 position, out Quaternion rotation)
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null) return false;
            float deck = terrain.seaLevel + FarmPier.deckHeight;
            if (!RayPlaneY(ray, deck, out float distance) || distance > snapRayLength) distance = hasHit ? Mathf.Min(hit.distance, 6f) : 5f;
            Vector3 cursor = ray.GetPoint(distance);
            cursor.y = deck;
            float facing = YawOf(ray.direction) + yaw;
            QueryNearby(cursor, cellSize * 2f, farmScratch);
            float best = cellSize;
            for (int i = 0; i < farmScratch.Count; i++)
            {
                if (!(farmScratch[i].farm is FarmPier pier) || pier.isStairs) continue;
                for (int side = 0; side < 4; side++)
                {
                    Vector3 spot = farmScratch[i].place + farmScratch[i].facing * Quaternion.Euler(0f, side * 90f, 0f) * Vector3.forward * cellSize;
                    float away = HorizontalDistance(spot, cursor);
                    if (away >= best || PierAt(spot)) continue;
                    best = away;
                    position = spot;
                    rotation = farmScratch[i].facing * Quaternion.Euler(0f, side * 90f + Mathf.Round(yaw / 90f) * 90f, 0f);
                }
            }
            if (best < cellSize) return true;
            position = cursor;
            rotation = Quaternion.Euler(0f, facing, 0f);
            return true;
        }

        bool PierAt(Vector3 spot)
        {
            for (int i = 0; i < farmScratch.Count; i++)
            {
                if (farmScratch[i].farm is FarmPier && HorizontalDistance(farmScratch[i].place, spot) < 1f) return true;
            }
            return false;
        }

        bool CheckPier(StructurePiece template, Vector3 position, Quaternion rotation, out string reason)
        {
            reason = null;
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || Mathf.Abs(position.y - terrain.seaLevel - FarmPier.deckHeight) > 0.2f)
            {
                reason = "O píer fica na beira do mar";
                return false;
            }
            float highest = float.MinValue;
            float lowest = float.MaxValue;
            for (int i = 0; i < 4; i++)
            {
                Vector3 corner = position + rotation * new Vector3(i % 2 == 0 ? -1.2f : 1.2f, 0f, i < 2 ? -1.2f : 1.2f);
                float ground = terrain.GroundHeight(corner.x, corner.z, position.y);
                highest = Mathf.Max(highest, ground);
                lowest = Mathf.Min(lowest, ground);
            }
            if (lowest > terrain.seaLevel + 0.3f || highest > position.y + 0.25f)
            {
                reason = "Chegue mais perto da água";
                return false;
            }
            if (position.y - lowest > FarmPier.deepest)
            {
                reason = "Fundo demais: as estacas não alcançam";
                return false;
            }
            QueryNearby(position, cellSize, farmScratch);
            if (PierAt(position))
            {
                reason = "Espaço ocupado";
                return false;
            }
            return CheckBlockers(position + Vector3.up * 0.3f, new Vector3(1.3f, 0.35f, 1.3f), rotation, true, out reason);
        }

        bool CheckFarm(BuildPiece piece, StructurePiece template, Vector3 position, Quaternion rotation, PlayerAgent player, out string reason)
        {
            if (piece.mount != MountKind.Floor) return CheckMounted(piece.mount, template, position, rotation, out reason);
            if (template.TryGetComponent(out FenceSection fence)) return CheckFence(fence, position, rotation, out reason);
            if (template.GetComponent<FarmPier>() != null) return CheckPier(template, position, rotation, out reason);
            if (Mathf.Abs(FenceShape.GroundAt(position) - position.y) > 0.6f)
            {
                reason = "Aponte para o chão";
                return false;
            }
            if (Unevenness(template, position, rotation) > (piece.id == "varal_luz" ? poleFoot : farmFoot))
            {
                reason = "Chão inclinado demais: procure um lugar plano ou use uma fundação";
                return false;
            }
            if (CheckPlaceable(template, position, rotation, player, out reason)) return true;
            if (reason == "Espaço ocupado") reason = "Tem alguma coisa no caminho: chegue para o lado";
            return false;
        }

        static float Unevenness(StructurePiece template, Vector3 position, Quaternion rotation)
        {
            float x = Mathf.Min(template.boundsSize.x * 0.45f, 2f);
            float z = Mathf.Min(template.boundsSize.z * 0.45f, 2f);
            float worst = 0f;
            for (int i = 0; i < 4; i++)
            {
                Vector3 corner = position + rotation * new Vector3(i % 2 == 0 ? -x : x, 0f, i < 2 ? -z : z);
                worst = Mathf.Max(worst, Mathf.Abs(FenceShape.GroundAt(corner) - position.y));
            }
            return worst;
        }
    }
}
