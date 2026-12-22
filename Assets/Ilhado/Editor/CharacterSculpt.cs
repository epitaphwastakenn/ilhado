using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public struct Influence
    {
        public Vector4 bones;
        public Vector4 weights;

        public static Influence One(int bone) => new Influence { bones = new Vector4(bone, -1f, -1f, -1f), weights = new Vector4(1f, 0f, 0f, 0f) };

        public static Influence Blend(int from, int to, float amount)
        {
            float t = Mathf.Clamp01(amount);
            if (t <= 0.0001f || from == to) return One(from);
            if (t >= 0.9999f) return One(to);
            return new Influence { bones = new Vector4(from, to, -1f, -1f), weights = new Vector4(1f - t, t, 0f, 0f) };
        }

        public Influence With(int bone, float amount)
        {
            float t = Mathf.Clamp01(amount);
            if (t <= 0.0001f) return this;
            Influence result = this;
            result.weights *= 1f - t;
            result.Add(bone, t);
            return result;
        }

        public static Influence Lerp(Influence a, Influence b, float t)
        {
            float k = Mathf.Clamp01(t);
            Influence result = a;
            result.weights *= 1f - k;
            for (int i = 0; i < 4; i++)
            {
                if (b.bones[i] >= 0f) result.Add((int)b.bones[i], b.weights[i] * k);
            }
            return result;
        }

        void Add(int bone, float weight)
        {
            if (weight <= 0f) return;
            int empty = -1;
            int smallest = 0;
            for (int i = 0; i < 4; i++)
            {
                if ((int)bones[i] == bone && bones[i] >= 0f)
                {
                    weights[i] += weight;
                    return;
                }
                if (bones[i] < 0f && empty < 0) empty = i;
                if (weights[i] < weights[smallest]) smallest = i;
            }
            int target = empty >= 0 ? empty : smallest;
            if (empty < 0 && weights[target] >= weight) return;
            bones[target] = bone;
            weights[target] = weight;
        }

        public BoneWeight ToBoneWeight()
        {
            var order = new[] { 0, 1, 2, 3 };
            for (int i = 0; i < 4; i++)
            {
                for (int j = i + 1; j < 4; j++)
                {
                    if (Amount(order[j]) > Amount(order[i])) (order[i], order[j]) = (order[j], order[i]);
                }
            }
            float total = Amount(0) + Amount(1) + Amount(2) + Amount(3);
            if (total <= 0f) return new BoneWeight { boneIndex0 = 0, weight0 = 1f };
            return new BoneWeight
            {
                boneIndex0 = Bone(order[0]),
                boneIndex1 = Bone(order[1]),
                boneIndex2 = Bone(order[2]),
                boneIndex3 = Bone(order[3]),
                weight0 = Amount(order[0]) / total,
                weight1 = Amount(order[1]) / total,
                weight2 = Amount(order[2]) / total,
                weight3 = Amount(order[3]) / total
            };
        }

        float Amount(int i) => bones[i] >= 0f ? weights[i] : 0f;

        int Bone(int i) => bones[i] >= 0f ? (int)bones[i] : 0;
    }

    public sealed class Sculpt
    {
        readonly List<Vector3> positions = new List<Vector3>();
        readonly List<Influence> influences = new List<Influence>();
        readonly List<int> indices = new List<int>();
        readonly List<int> faceSlots = new List<int>();
        readonly List<bool> folded = new List<bool>();
        readonly HashSet<int> softened = new HashSet<int>();
        readonly Dictionary<long, Vector2> coords = new Dictionary<long, Vector2>();
        readonly Vector2[] corners = new Vector2[3];

        public int vertexCount => positions.Count;
        public int triangleCount => faceSlots.Count;

        public Vector3 Position(int index) => positions[index];

        public Influence InfluenceOf(int index) => influences[index];

        public void Move(int index, Vector3 position) => positions[index] = position;

        public void Reweight(int index, Influence influence) => influences[index] = influence;

        public void Soften(int index) => softened.Add(index);

        public int Add(Vector3 position, Influence influence)
        {
            positions.Add(position);
            influences.Add(influence);
            return positions.Count - 1;
        }

        public void Map(int vertex, int group, float across, float along) => coords[(long)vertex << 8 | (long)group] = new Vector2(across, along);

        public bool TryCoord(int vertex, int group, out Vector2 coord) => coords.TryGetValue((long)vertex << 8 | (long)group, out coord);

        public void Triangle(int a, int b, int c, Vector3 outward, int slot)
        {
            Vector3 normal = Vector3.Cross(positions[b] - positions[a], positions[c] - positions[a]);
            if (normal.sqrMagnitude < 1e-14f) return;
            if (Vector3.Dot(normal, outward) < 0f) (b, c) = (c, b);
            indices.Add(a);
            indices.Add(b);
            indices.Add(c);
            faceSlots.Add(slot);
            folded.Add(false);
        }

        public Influence Near(Vector3 point)
        {
            int best = 0;
            for (int i = 1; i < positions.Count; i++)
            {
                if ((positions[i] - point).sqrMagnitude < (positions[best] - point).sqrMagnitude) best = i;
            }
            return influences[best];
        }

        public bool Hit(Vector3 origin, Vector3 direction, bool farthest, out Vector3 point, out Vector3 normal)
        {
            float best = farthest ? -1f : float.MaxValue;
            point = origin;
            normal = direction;
            for (int t = 0; t < faceSlots.Count; t++)
            {
                Vector3 a = positions[indices[t * 3]];
                Vector3 ab = positions[indices[t * 3 + 1]] - a;
                Vector3 ac = positions[indices[t * 3 + 2]] - a;
                Vector3 p = Vector3.Cross(direction, ac);
                float area = Vector3.Dot(ab, p);
                if (Mathf.Abs(area) < 1e-12f) continue;
                Vector3 from = origin - a;
                float u = Vector3.Dot(from, p) / area;
                Vector3 q = Vector3.Cross(from, ab);
                float v = Vector3.Dot(direction, q) / area;
                float distance = Vector3.Dot(ac, q) / area;
                if (u < 0f || v < 0f || u + v > 1f || distance < 0f || (farthest ? distance <= best : distance >= best)) continue;
                best = distance;
                point = origin + direction * distance;
                normal = Vector3.Cross(ab, ac).normalized;
            }
            if (Vector3.Dot(normal, direction) < 0f == farthest) normal = -normal;
            return best >= 0f && best < float.MaxValue;
        }

        public void Raw(int a, int b, int c, int slot)
        {
            if (Vector3.Cross(positions[b] - positions[a], positions[c] - positions[a]).sqrMagnitude < 1e-14f) return;
            indices.Add(a);
            indices.Add(b);
            indices.Add(c);
            faceSlots.Add(slot);
            folded.Add(false);
        }

        public void Stitch(int[] lower, int[] upper, int slot)
        {
            Vector3 centerA = Center(lower);
            Vector3 centerB = Center(upper);
            Vector3 middle = (centerA + centerB) * 0.5f;
            Vector3 axis = (centerB - centerA).normalized;
            if (Turn(lower, axis) < 0f != Turn(upper, axis) < 0f) System.Array.Reverse(upper);
            int start = 0;
            for (int i = 1; i < upper.Length; i++)
            {
                if ((positions[upper[i]] - positions[lower[0]]).sqrMagnitude < (positions[upper[start]] - positions[lower[0]]).sqrMagnitude) start = i;
            }
            int a = 0;
            int b = 0;
            while (a < lower.Length || b < upper.Length)
            {
                int here = lower[a % lower.Length];
                int there = upper[(start + b) % upper.Length];
                int nextA = lower[(a + 1) % lower.Length];
                int nextB = upper[(start + b + 1) % upper.Length];
                bool first = b >= upper.Length || a < lower.Length && (positions[nextA] - positions[there]).sqrMagnitude <= (positions[nextB] - positions[here]).sqrMagnitude;
                int third = first ? nextA : nextB;
                Triangle(here, there, third, (positions[here] + positions[there] + positions[third]) / 3f - middle, slot);
                if (first) a++;
                else b++;
            }
        }

        float Turn(int[] ring, Vector3 axis)
        {
            Vector3 center = Center(ring);
            float sum = 0f;
            for (int i = 0; i < ring.Length; i++) sum += Vector3.Dot(axis, Vector3.Cross(positions[ring[i]] - center, positions[ring[(i + 1) % ring.Length]] - center));
            return sum;
        }

        void Face(int a, int b, int c, Vector3 outward, int slot)
        {
            Vector3 normal = Vector3.Cross(positions[b] - positions[a], positions[c] - positions[a]);
            if (normal.sqrMagnitude < 1e-14f) return;
            indices.Add(a);
            indices.Add(b);
            indices.Add(c);
            faceSlots.Add(slot);
            folded.Add(Vector3.Dot(normal, outward) < 0f);
        }

        static Vector3 Unit(Vector3 value)
        {
            float length = value.magnitude;
            return length > 1e-12f ? value / length : Vector3.zero;
        }

        public void TriangleAround(int a, int b, int c, Vector3 interior, int slot)
        {
            Vector3 center = (positions[a] + positions[b] + positions[c]) / 3f;
            Triangle(a, b, c, center - interior, slot);
        }

        public void Quad(int a, int b, int c, int d, Vector3 outward, int slot)
        {
            float first = (positions[a] - positions[c]).sqrMagnitude;
            float second = (positions[b] - positions[d]).sqrMagnitude;
            if (first <= second)
            {
                Triangle(a, b, c, outward, slot);
                Triangle(a, c, d, outward, slot);
                return;
            }
            Triangle(a, b, d, outward, slot);
            Triangle(b, c, d, outward, slot);
        }

        public void QuadAround(int a, int b, int c, int d, Vector3 interior, int slot)
        {
            Vector3 center = (positions[a] + positions[b] + positions[c] + positions[d]) * 0.25f;
            Quad(a, b, c, d, center - interior, slot);
        }

        public Vector3 Center(int[] ring)
        {
            Vector3 sum = Vector3.zero;
            for (int i = 0; i < ring.Length; i++) sum += positions[ring[i]];
            return ring.Length > 0 ? sum / ring.Length : sum;
        }

        public int[] Align(int[] reference, int[] ring)
        {
            int count = ring.Length;
            if (count != reference.Length || count == 0) return ring;
            Vector3 centerA = Center(reference);
            Vector3 centerB = Center(ring);
            Vector3 axis = centerB - centerA;
            if (axis.sqrMagnitude < 1e-10f) axis = Vector3.Cross(positions[reference[0]] - centerA, positions[reference[count / 4]] - centerA);
            axis.Normalize();
            var dirA = new Vector3[count];
            var dirB = new Vector3[count];
            for (int i = 0; i < count; i++)
            {
                dirA[i] = Vector3.ProjectOnPlane(positions[reference[i]] - centerA, axis).normalized;
                dirB[i] = Vector3.ProjectOnPlane(positions[ring[i]] - centerB, axis).normalized;
            }
            float best = float.MinValue;
            int bestShift = 0;
            bool bestReverse = false;
            for (int reverse = 0; reverse < 2; reverse++)
            {
                for (int shift = 0; shift < count; shift++)
                {
                    float score = 0f;
                    for (int i = 0; i < count; i++)
                    {
                        int j = reverse == 0 ? (i + shift) % count : (shift - i + count * 2) % count;
                        score += Vector3.Dot(dirA[i], dirB[j]);
                    }
                    if (score <= best) continue;
                    best = score;
                    bestShift = shift;
                    bestReverse = reverse == 1;
                }
            }
            var aligned = new int[count];
            for (int i = 0; i < count; i++) aligned[i] = ring[bestReverse ? (bestShift - i + count * 2) % count : (i + bestShift) % count];
            return aligned;
        }

        public int[] Bridge(int[] lower, int[] upper, int slot)
        {
            int[] aligned = Align(lower, upper);
            Vector3 axis = (Center(lower) + Center(aligned)) * 0.5f;
            int count = lower.Length;
            var outward = new Vector3[count];
            float vote = 0f;
            for (int i = 0; i < count; i++)
            {
                int next = (i + 1) % count;
                outward[i] = (positions[lower[i]] + positions[lower[next]] + positions[aligned[next]] + positions[aligned[i]]) * 0.25f - axis;
                vote += Vector3.Dot(Vector3.Cross(positions[aligned[next]] - positions[lower[i]], positions[aligned[i]] - positions[lower[next]]), outward[i]);
            }
            for (int i = 0; i < count; i++)
            {
                int next = (i + 1) % count;
                int a = lower[i];
                int b = vote >= 0f ? lower[next] : aligned[i];
                int c = aligned[next];
                int d = vote >= 0f ? aligned[i] : lower[next];
                if ((positions[a] - positions[c]).sqrMagnitude <= (positions[b] - positions[d]).sqrMagnitude)
                {
                    Face(a, b, c, outward[i], slot);
                    Face(a, c, d, outward[i], slot);
                }
                else
                {
                    Face(a, b, d, outward[i], slot);
                    Face(b, c, d, outward[i], slot);
                }
            }
            return aligned;
        }

        public void BridgeOpen(int[] lower, int[] upper, Vector3 outward, int slot)
        {
            int count = Mathf.Min(lower.Length, upper.Length);
            for (int i = 0; i + 1 < count; i++) Quad(lower[i], lower[i + 1], upper[i + 1], upper[i], outward, slot);
        }

        public void Fan(int[] ring, int apex, Vector3 interior, int slot)
        {
            int count = ring.Length;
            for (int i = 0; i < count; i++) TriangleAround(ring[i], ring[(i + 1) % count], apex, interior, slot);
        }

        public int Cap(int[] ring, Vector3 tip, Influence influence, int slot)
        {
            Vector3 center = Center(ring);
            int apex = Add(tip, influence);
            Fan(ring, apex, center + (center - tip) * 0.5f, slot);
            return apex;
        }

        public void Append(Sculpt other)
        {
            int offset = positions.Count;
            positions.AddRange(other.positions);
            influences.AddRange(other.influences);
            for (int i = 0; i < other.indices.Count; i++) indices.Add(other.indices[i] + offset);
            faceSlots.AddRange(other.faceSlots);
            folded.AddRange(other.folded);
            foreach (int index in other.softened) softened.Add(index + offset);
            foreach (KeyValuePair<long, Vector2> pair in other.coords) coords[pair.Key + ((long)offset << 8)] = pair.Value;
        }

        public void Transform(Matrix4x4 matrix)
        {
            for (int i = 0; i < positions.Count; i++) positions[i] = matrix.MultiplyPoint3x4(positions[i]);
        }

        public void ReplaceSlots(int firstVertex, System.Func<int, int> replace)
        {
            for (int i = 0; i < faceSlots.Count; i++)
            {
                if (indices[i * 3] >= firstVertex) faceSlots[i] = replace(faceSlots[i]);
            }
        }

        public void ReplaceSlot(int from, int to)
        {
            for (int i = 0; i < faceSlots.Count; i++)
            {
                if (faceSlots[i] == from) faceSlots[i] = to;
            }
        }

        public void RemoveFaces(System.Func<int, int, int, bool> match)
        {
            int kept = 0;
            for (int t = 0; t < faceSlots.Count; t++)
            {
                int a = indices[t * 3];
                int b = indices[t * 3 + 1];
                int c = indices[t * 3 + 2];
                if (match(a, b, c)) continue;
                indices[kept * 3] = a;
                indices[kept * 3 + 1] = b;
                indices[kept * 3 + 2] = c;
                folded[kept] = folded[t];
                faceSlots[kept++] = faceSlots[t];
            }
            indices.RemoveRange(kept * 3, indices.Count - kept * 3);
            faceSlots.RemoveRange(kept, faceSlots.Count - kept);
            folded.RemoveRange(kept, folded.Count - kept);
        }

        public Bounds VertexBounds()
        {
            if (positions.Count == 0) return new Bounds();
            var bounds = new Bounds(positions[0], Vector3.zero);
            for (int i = 1; i < positions.Count; i++) bounds.Encapsulate(positions[i]);
            return bounds;
        }

        public Mesh ToMesh(string name, Matrix4x4[] bindposes, bool smooth, float creaseDegrees)
        {
            int triangles = faceSlots.Count;
            var faceNormals = new Vector3[triangles];
            for (int t = 0; t < triangles; t++)
            {
                Vector3 a = positions[indices[t * 3]];
                Vector3 b = positions[indices[t * 3 + 1]];
                Vector3 c = positions[indices[t * 3 + 2]];
                faceNormals[t] = Unit(Vector3.Cross(b - a, c - a)) * (folded[t] ? -1f : 1f);
            }
            var outVertices = new List<Vector3>();
            var outNormals = new List<Vector3>();
            var outUvs = new List<Vector2>();
            var outWeights = new List<BoneWeight>();
            var outIndices = new List<int>();
            if (!smooth)
            {
                for (int t = 0; t < triangles; t++)
                {
                    if (faceSlots[t] < 0) continue;
                    Corners(t);
                    for (int k = 0; k < 3; k++)
                    {
                        int source = indices[t * 3 + k];
                        outIndices.Add(outVertices.Count);
                        outVertices.Add(positions[source]);
                        outNormals.Add(faceNormals[t]);
                        outUvs.Add(corners[k]);
                        outWeights.Add(influences[source].ToBoneWeight());
                    }
                }
            }
            else
            {
                var adjacency = new List<int>[positions.Count];
                for (int t = 0; t < triangles; t++)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        int v = indices[t * 3 + k];
                        if (adjacency[v] == null) adjacency[v] = new List<int>(6);
                        adjacency[v].Add(t);
                    }
                }
                float crease = Mathf.Cos(creaseDegrees * Mathf.Deg2Rad);
                float soft = Mathf.Cos(118f * Mathf.Deg2Rad);
                var lookup = new Dictionary<(int, long, Vector2), int>();
                for (int t = 0; t < triangles; t++)
                {
                    if (faceSlots[t] < 0) continue;
                    Corners(t);
                    for (int k = 0; k < 3; k++)
                    {
                        int source = indices[t * 3 + k];
                        Vector3 normal = Vector3.zero;
                        float limit = softened.Contains(source) ? soft : crease;
                        foreach (int other in adjacency[source])
                        {
                            if (Vector3.Dot(faceNormals[other], faceNormals[t]) < limit) continue;
                            normal += faceNormals[other] * CornerAngle(other, source);
                        }
                        normal = normal.sqrMagnitude > 1e-8f ? Unit(normal) : faceNormals[t];
                        (int, long, Vector2) key = (source, Quantize(normal), corners[k]);
                        if (!lookup.TryGetValue(key, out int index))
                        {
                            index = outVertices.Count;
                            lookup[key] = index;
                            outVertices.Add(positions[source]);
                            outNormals.Add(normal);
                            outUvs.Add(corners[k]);
                            outWeights.Add(influences[source].ToBoneWeight());
                        }
                        outIndices.Add(index);
                    }
                }
            }
            var mesh = new Mesh { name = name };
            if (outVertices.Count > 65000) mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(outVertices);
            mesh.SetNormals(outNormals);
            mesh.SetUVs(0, outUvs);
            mesh.SetTriangles(outIndices, 0);
            if (bindposes != null)
            {
                mesh.boneWeights = outWeights.ToArray();
                mesh.bindposes = bindposes;
            }
            mesh.RecalculateBounds();
            return mesh;
        }

        void Corners(int triangle)
        {
            int slot = faceSlots[triangle];
            if (slot < CharacterLook.mapped)
            {
                corners[0] = corners[1] = corners[2] = CharacterLook.Uv(slot);
                return;
            }
            int group = CharacterLook.GroupOf(slot);
            float anchor = float.NaN;
            for (int k = 0; k < 3; k++)
            {
                int vertex = indices[triangle * 3 + k];
                if (!TryCoord(vertex, group, out corners[k])) throw new System.InvalidOperationException("[Builder] Vértice sem coordenada de pele no grupo " + group + " em " + positions[vertex]);
                if (float.IsNaN(anchor) && Mathf.Abs(corners[k].x) < 0.499f) anchor = corners[k].x;
            }
            if (float.IsNaN(anchor)) anchor = 0f;
            float sum = 0f;
            int known = 0;
            for (int k = 0; k < 3; k++)
            {
                if (float.IsNaN(corners[k].x)) continue;
                while (corners[k].x - anchor > 0.5f) corners[k].x -= 1f;
                while (anchor - corners[k].x > 0.5f) corners[k].x += 1f;
                sum += corners[k].x;
                known++;
            }
            for (int k = 0; k < 3; k++)
            {
                if (float.IsNaN(corners[k].x)) corners[k].x = known > 0 ? sum / known : 0f;
                corners[k] = CharacterLook.MappedUv(slot, corners[k]);
            }
        }

        float CornerAngle(int triangle, int vertex)
        {
            int a = indices[triangle * 3];
            int b = indices[triangle * 3 + 1];
            int c = indices[triangle * 3 + 2];
            int other1 = vertex == a ? b : a;
            int other2 = vertex == c ? b : c;
            if (vertex == b)
            {
                other1 = a;
                other2 = c;
            }
            Vector3 e1 = positions[other1] - positions[vertex];
            Vector3 e2 = positions[other2] - positions[vertex];
            return Vector3.Angle(e1, e2) * Mathf.Deg2Rad;
        }

        static long Quantize(Vector3 normal)
        {
            long x = Mathf.RoundToInt((normal.x + 1f) * 63f);
            long y = Mathf.RoundToInt((normal.y + 1f) * 63f);
            long z = Mathf.RoundToInt((normal.z + 1f) * 63f);
            return x | y << 7 | z << 14;
        }
    }
}
