using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public sealed class CharacterCage
    {
        sealed class Edge
        {
            public int a;
            public int b;
            public int first = -1;
            public int second = -1;
            public int point;

            public bool open => second < 0;
        }

        readonly List<Vector3> points = new List<Vector3>();
        readonly List<float[]> skins = new List<float[]>();
        readonly List<Vector3> paints = new List<Vector3>();
        readonly List<int[]> faces = new List<int[]>();
        readonly List<int> slots = new List<int>();

        public int count => points.Count;

        public Vector3 this[int index]
        {
            get => points[index];
            set => points[index] = value;
        }

        public int Add(Vector3 point, Influence influence) => Add(point, influence, Vector3.zero);

        public int Add(Vector3 point, Influence influence, Vector3 paint)
        {
            var skin = new float[CharacterBody.boneCount];
            for (int i = 0; i < 4; i++)
            {
                if (influence.bones[i] >= 0f) skin[(int)influence.bones[i]] += influence.weights[i];
            }
            points.Add(point);
            skins.Add(skin);
            paints.Add(paint);
            return points.Count - 1;
        }

        public void Face(int slot, params int[] corners)
        {
            faces.Add(corners);
            slots.Add(slot);
        }

        public void Sleeve(int[] from, int[] to, int slot, int skipped = -1)
        {
            for (int i = 0; i < from.Length; i++)
            {
                int next = (i + 1) % from.Length;
                if (i != skipped) Face(slot, from[i], from[next], to[next], to[i]);
            }
        }

        public CharacterCage Refined()
        {
            var edges = new Dictionary<long, Edge>();
            var result = new CharacterCage();
            for (int i = 0; i < points.Count; i++)
            {
                result.points.Add(points[i]);
                result.skins.Add((float[])skins[i].Clone());
                result.paints.Add(paints[i]);
            }
            var centers = new int[faces.Count];
            for (int f = 0; f < faces.Count; f++)
            {
                int[] corners = faces[f];
                centers[f] = result.Blend(this, corners, 1f / corners.Length);
                for (int k = 0; k < corners.Length; k++)
                {
                    int a = corners[k];
                    int b = corners[(k + 1) % corners.Length];
                    long key = Key(a, b);
                    if (!edges.TryGetValue(key, out Edge edge)) edges[key] = edge = new Edge { a = a, b = b };
                    if (edge.first < 0) edge.first = f;
                    else edge.second = f;
                }
            }
            var around = new List<Edge>[points.Count];
            foreach (Edge edge in edges.Values)
            {
                edge.point = result.Blend(this, new[] { edge.a, edge.b }, 0.5f);
                if (!edge.open)
                {
                    result.Scale(edge.point, 0.5f);
                    result.Mix(edge.point, result, centers[edge.first], 0.25f);
                    result.Mix(edge.point, result, centers[edge.second], 0.25f);
                }
                (around[edge.a] ??= new List<Edge>()).Add(edge);
                (around[edge.b] ??= new List<Edge>()).Add(edge);
            }
            for (int v = 0; v < points.Count; v++)
            {
                if (around[v] == null || around[v].Exists(edge => edge.open)) continue;
                float n = around[v].Count;
                result.Scale(v, (n - 3f) / n);
                foreach (Edge edge in around[v])
                {
                    result.Mix(v, this, edge.a, 1f / (n * n));
                    result.Mix(v, this, edge.b, 1f / (n * n));
                    result.Mix(v, result, centers[edge.first], 0.5f / (n * n));
                    result.Mix(v, result, centers[edge.second], 0.5f / (n * n));
                }
            }
            for (int f = 0; f < faces.Count; f++)
            {
                int[] corners = faces[f];
                for (int k = 0; k < corners.Length; k++)
                {
                    int next = corners[(k + 1) % corners.Length];
                    int before = corners[(k + corners.Length - 1) % corners.Length];
                    result.Face(slots[f], corners[k], edges[Key(corners[k], next)].point, centers[f], edges[Key(before, corners[k])].point);
                }
            }
            return result;
        }

        static long Key(int a, int b) => a < b ? (long)a << 32 | (uint)b : (long)b << 32 | (uint)a;

        int Blend(CharacterCage source, int[] from, float share)
        {
            points.Add(Vector3.zero);
            skins.Add(new float[CharacterBody.boneCount]);
            paints.Add(Vector3.zero);
            foreach (int index in from) Mix(points.Count - 1, source, index, share);
            return points.Count - 1;
        }

        void Scale(int index, float amount)
        {
            points[index] *= amount;
            paints[index] *= amount;
            for (int i = 0; i < skins[index].Length; i++) skins[index][i] *= amount;
        }

        void Mix(int index, CharacterCage source, int from, float share)
        {
            points[index] += source.points[from] * share;
            paints[index] += source.paints[from] * share;
            for (int i = 0; i < skins[index].Length; i++) skins[index][i] += source.skins[from][i] * share;
        }

        public List<int> Rim()
        {
            var next = new Dictionary<int, int>();
            var seen = new HashSet<long>();
            foreach (int[] corners in faces)
            {
                for (int k = 0; k < corners.Length; k++) seen.Add((long)corners[k] << 32 | (uint)corners[(k + 1) % corners.Length]);
            }
            foreach (long key in seen)
            {
                int a = (int)(key >> 32);
                int b = (int)(key & 0xFFFFFFFF);
                if (!seen.Contains((long)b << 32 | (uint)a)) next[a] = b;
            }
            var loop = new List<int>();
            if (next.Count == 0) return loop;
            int start = int.MaxValue;
            foreach (int index in next.Keys) start = Mathf.Min(start, index);
            int at = start;
            do
            {
                loop.Add(at);
                at = next[at];
            }
            while (at != start && loop.Count <= next.Count);
            return loop;
        }

        public int[] Emit(Sculpt sculpt, int group = -1)
        {
            float volume = 0f;
            Vector3 middle = Vector3.zero;
            for (int i = 0; i < points.Count; i++) middle += points[i] / points.Count;
            foreach (int[] corners in faces)
            {
                for (int k = 1; k + 1 < corners.Length; k++) volume += Vector3.Dot(points[corners[0]] - middle, Vector3.Cross(points[corners[k]] - middle, points[corners[k + 1]] - middle));
            }
            var map = new int[points.Count];
            for (int i = 0; i < points.Count; i++)
            {
                map[i] = sculpt.Add(points[i], Skin(skins[i]));
                sculpt.Soften(map[i]);
            }
            for (int i = 0; group >= 0 && i < points.Count; i++) sculpt.Map(map[i], group, Mathf.Atan2(paints[i].x, paints[i].y) / (Mathf.PI * 2f), paints[i].z);
            for (int f = 0; f < faces.Count; f++)
            {
                int[] c = faces[f];
                bool swap = (points[c[0]] - points[c[2]]).sqrMagnitude > (points[c[1]] - points[c[3]]).sqrMagnitude;
                int a = swap ? c[1] : c[0];
                int b = swap ? c[2] : c[1];
                int d = swap ? c[3] : c[2];
                int e = swap ? c[0] : c[3];
                sculpt.Raw(map[a], map[volume >= 0f ? b : d], map[volume >= 0f ? d : b], slots[f]);
                sculpt.Raw(map[a], map[volume >= 0f ? d : e], map[volume >= 0f ? e : d], slots[f]);
            }
            return map;
        }

        static Influence Skin(float[] weights)
        {
            var influence = new Influence { bones = new Vector4(-1f, -1f, -1f, -1f) };
            var left = (float[])weights.Clone();
            for (int i = 0; i < 4; i++)
            {
                int best = 0;
                for (int bone = 1; bone < left.Length; bone++)
                {
                    if (left[bone] > left[best]) best = bone;
                }
                if (left[best] < 0.004f) break;
                influence.bones[i] = best;
                influence.weights[i] = left[best];
                left[best] = 0f;
            }
            return influence;
        }
    }
}
