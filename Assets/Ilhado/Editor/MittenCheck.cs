using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class MittenCheck
    {
        const int closed = 2;
        const int open = 3;
        const int turns = 24;
        const int firmColumns = 4;
        const float cell = 0.0008f;
        const float groove = 0.0005f;

        static readonly float[] handles = { 0.004f, 0.0085f, 0.0115f, 0.0145f, 0.0165f, 0.0185f, 0.019f, 0.0245f };

        public static void Run()
        {
            CharacterLibrary.Load(AssetDatabase.LoadAssetAtPath<TextAsset>(AssetPaths.meshes + "/Player/CharacterParts.bytes"));
            int control = Mathf.Min(OpenHand(1f), OpenHand(-1f));
            if (control < 4) throw new InvalidOperationException("Medidor de dedos cego: viu " + control + " na mão de terceira pessoa");
            foreach (int side in new[] { 1, -1 })
            {
                foreach (float handle in handles)
                {
                    var hand = new MeleeHand(handle, side);
                    Demand("punho " + handle + " lado " + side, Digits(hand.points, hand.corners, Vector3.up, CharacterLook.viewWrist.z, 1f), closed);
                }
                CharacterPartGroup group = side > 0 ? CharacterPartGroup.ViewArmRight : CharacterPartGroup.ViewArmLeft;
                int variants = 0;
                while (CharacterLibrary.Has(group, variants))
                {
                    CharacterPiece piece = CharacterLibrary.Find(group, variants);
                    var corners = new List<int>(piece.indices.Length);
                    foreach (ushort index in piece.indices) corners.Add(index);
                    Vector3 fingers = -CharacterLook.viewElbow.normalized;
                    fingers.x *= side;
                    Vector3 height = variants == 0 ? Vector3.up : Vector3.Cross(fingers, Vector3.ProjectOnPlane(Vector3.up, fingers)).normalized;
                    Demand("braço " + variants + " lado " + side, Digits(piece.positions, corners, height, CharacterLook.viewWrist.z, 1f), variants == 0 ? closed : open);
                    variants++;
                }
                if (variants < 3) throw new InvalidOperationException("Faltam braços de primeira pessoa: " + variants);
            }
            Debug.Log("[Check] Mãos de primeira pessoa sem dedos OK (a de terceira mede " + control + ")");
        }

        static void Demand(string label, int digits, int allowed)
        {
            Debug.Log("[Check] " + label + ": " + digits);
            if (digits > allowed) throw new InvalidOperationException("Mão de primeira pessoa com dedos: " + label + " mede " + digits);
        }

        static int OpenHand(float side)
        {
            var sculpt = new Sculpt();
            RingSpec cuff = CharacterBody.armRings[CharacterBody.wristRing].Mirrored(side);
            CharacterHands.Build(sculpt, side, CharacterBody.Ring(sculpt, cuff, CharacterBody.armSides, Influence.One(0), Vector3.forward));
            Mesh mesh = sculpt.ToMesh("Controle", null, true, 84f);
            int digits = Digits(mesh.vertices, mesh.triangles, Vector3.forward, float.MinValue, 0.5f);
            UnityEngine.Object.DestroyImmediate(mesh);
            return digits;
        }

        static int Digits(IReadOnlyList<Vector3> points, IReadOnlyList<int> corners, Vector3 height, float behind, float scale)
        {
            Vector3 start = Vector3.Cross(height, Mathf.Abs(height.y) > 0.7f ? Vector3.forward : Vector3.up).normalized;
            int most = 0;
            for (int i = 0; i < turns; i++)
            {
                Vector3 view = Quaternion.AngleAxis(i * 360f / turns, height) * start;
                if (behind > float.MinValue && view.z < -0.5f) continue;
                most = Mathf.Max(most, Seen(points, corners, height, view, behind, scale));
            }
            return most;
        }

        static int Seen(IReadOnlyList<Vector3> points, IReadOnlyList<int> corners, Vector3 height, Vector3 view, float behind, float scale)
        {
            Vector3 wide = Vector3.Cross(height, view);
            var flat = new Vector3[points.Count];
            Vector2 low = Vector2.one * float.MaxValue;
            Vector2 high = Vector2.one * float.MinValue;
            for (int i = 0; i < flat.Length; i++)
            {
                flat[i] = new Vector3(Vector3.Dot(points[i], wide), Vector3.Dot(points[i], height), Vector3.Dot(points[i], view)) * scale;
                if (points[i].z < behind) continue;
                low = Vector2.Min(low, flat[i]);
                high = Vector2.Max(high, flat[i]);
            }
            int columns = Mathf.CeilToInt((high.x - low.x) / cell) + 1;
            int rows = Mathf.CeilToInt((high.y - low.y) / cell) + 1;
            var depth = new float[columns * rows];
            Array.Fill(depth, -1f);
            for (int t = 0; t < corners.Count; t += 3)
            {
                Vector3 a = flat[corners[t]];
                Vector3 b = flat[corners[t + 1]];
                Vector3 c = flat[corners[t + 2]];
                float area = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
                if (Mathf.Abs(area) < 1e-12f) continue;
                int x0 = Mathf.Max(0, Mathf.CeilToInt((Mathf.Min(a.x, Mathf.Min(b.x, c.x)) - low.x) / cell));
                int x1 = Mathf.Min(columns - 1, Mathf.FloorToInt((Mathf.Max(a.x, Mathf.Max(b.x, c.x)) - low.x) / cell));
                int y0 = Mathf.Max(0, Mathf.CeilToInt((Mathf.Min(a.y, Mathf.Min(b.y, c.y)) - low.y) / cell));
                int y1 = Mathf.Min(rows - 1, Mathf.FloorToInt((Mathf.Max(a.y, Mathf.Max(b.y, c.y)) - low.y) / cell));
                for (int x = x0; x <= x1; x++)
                {
                    for (int y = y0; y <= y1; y++)
                    {
                        var p = new Vector2(low.x + x * cell, low.y + y * cell);
                        float u = ((b.x - p.x) * (c.y - p.y) - (b.y - p.y) * (c.x - p.x)) / area;
                        float v = ((c.x - p.x) * (a.y - p.y) - (c.y - p.y) * (a.x - p.x)) / area;
                        if (u < -1e-4f || v < -1e-4f || u + v > 1.0001f) continue;
                        depth[x * rows + y] = Mathf.Max(depth[x * rows + y], a.z * u + b.z * v + c.z * (1f - u - v));
                    }
                }
            }
            var counts = new int[columns];
            for (int x = 0; x < columns; x++) counts[x] = Peaks(depth, x * rows, rows);
            int most = 0;
            for (int x = 0; x + firmColumns <= columns; x++)
            {
                int least = int.MaxValue;
                for (int k = 0; k < firmColumns; k++) least = Mathf.Min(least, counts[x + k]);
                most = Mathf.Max(most, least);
            }
            return most;
        }

        static int Peaks(float[] depth, int from, int count)
        {
            int peaks = 0;
            float low = -1f;
            float high = -1f;
            bool rising = false;
            for (int i = 0; i <= count; i++)
            {
                float value = i < count ? depth[from + i] : -1f;
                if (rising)
                {
                    high = Mathf.Max(high, value);
                    if (value > high - groove) continue;
                    peaks++;
                    rising = false;
                    low = value;
                }
                else
                {
                    low = Mathf.Min(low, value);
                    if (value < low + groove) continue;
                    rising = true;
                    high = value;
                }
            }
            return peaks;
        }
    }
}
