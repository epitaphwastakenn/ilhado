using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CharacterClothes
    {
        public const int costumeShirts = 3;
        public const int costumePants = 3;

        static readonly float[] strapHeights = { 1.225f, 1.3f, 1.336f, 1.346f, 1.347f, 1.34f, 1.302f, 1.235f, 1.165f, 1.1f, 1.045f, 1.012f, 0.999f, 0.996f, 0.998f };
        static readonly float[] strapTurns = { 2.86f, 2.74f, 2.42f, 1.76f, 1.12f, 0.66f, 0.45f, 0.43f, 0.48f, 0.61f, 0.86f, 1.25f, 1.7f, 2.2f, 2.72f };
        static readonly float[] strapTurnsVest = { 2.86f, 2.74f, 2.42f, 1.76f, 1.1f, 0.6f, 0.39f, 0.35f, 0.39f, 0.52f, 0.8f, 1.23f, 1.7f, 2.2f, 2.72f };

        static Influence Torso(Vector3 point) => CharacterBody.TorsoInfluence(point);

        static RingSpec ColumnRing(float y, float grow)
        {
            Section section = CharacterBody.TorsoAt(y);
            if (y > CharacterBody.column[CharacterBody.neckBaseSection].y) section = CharacterBody.ColumnAt(y, CharacterBody.neckBaseSection, CharacterBody.neckSection);
            return new RingSpec(new Vector3(0f, y, section.offset), Vector3.up, section.width + grow, section.depth + grow, section.squareness);
        }

        public static void TorsoBand(Sculpt sculpt, float y, float grow, float halfWidth, int slot)
        {
            Shapes.Band(sculpt, ColumnRing(y, 0f), Vector3.forward, 0.004f, grow, halfWidth, CharacterBody.columnSides, Torso, slot);
        }

        static void ArmBand(Sculpt sculpt, float side, int ring, float grow, float halfWidth, int slot)
        {
            RingSpec spec = CharacterBody.armRings[ring].Mirrored(side);
            Influence influence = CharacterBody.ArmInfluence(side, ring);
            Shapes.Band(sculpt, spec, Vector3.forward, 0.004f, grow, halfWidth, CharacterBody.armSides, influence, slot);
        }

        static void LegBand(Sculpt sculpt, float side, int ring, float grow, float halfWidth, int slot)
        {
            RingSpec spec = CharacterBody.legRings[ring].Mirrored(side);
            Shapes.Band(sculpt, spec, Vector3.forward, 0.004f, grow, halfWidth, CharacterBody.legSides, CharacterBody.LegInfluence(side, ring), slot);
        }

        static void OnTorso(
            Sculpt sculpt,
            float theta,
            float y,
            Vector3 radii,
            float protrude,
            float squareness,
            int slot
        )
        {
            Vector3 point = CharacterBody.TorsoSurface(theta, y);
            Vector3 normal = CharacterBody.TorsoNormal(theta, y);
            Quaternion rotation = Quaternion.LookRotation(normal, Vector3.up) * Quaternion.Euler(90f, 0f, 0f);
            Vector3 center = point + normal * (protrude - radii.y);
            Shapes.Blob(sculpt, center, radii, rotation, squareness, squareness, 6, 12, Torso(point), slot);
        }

        public static void BuildCostumeShirt(Sculpt sculpt, int style)
        {
            for (int s = 0; s < 2; s++)
            {
                float side = s == 0 ? -1f : 1f;
                if (style == 0) ArmBand(sculpt, side, CharacterBody.sleeveShortRing, 0.008f, 0.012f, CharacterLook.shirtTrim);
                else ArmBand(sculpt, side, CharacterBody.wristRing, 0.009f, 0.016f, CharacterLook.shirtTrim);
            }
            switch (style)
            {
                case 1:
                    Collar(sculpt, 0.03f, CharacterLook.shirtTrim);
                    TorsoBand(sculpt, 0.972f, 0.01f, 0.02f, CharacterLook.shirtTrim);
                    Zipper(sculpt);
                    for (int s = 0; s < 2; s++)
                    {
                        float side = s == 0 ? -1f : 1f;
                        OnTorso(sculpt, side * 0.5f, 1.138f, new Vector3(0.048f, 0.011f, 0.04f), 0.008f, 3.2f, CharacterLook.shirtTrim);
                        OnTorso(sculpt, side * 0.5f, 1.173f, new Vector3(0.05f, 0.01f, 0.012f), 0.011f, 3.2f, CharacterLook.shirtDark);
                    }
                    return;
                case 2:
                    Collar(sculpt, 0.016f, CharacterLook.shirtTrim);
                    TorsoBand(sculpt, 0.972f, 0.011f, 0.022f, CharacterLook.shirtTrim);
                    Hood(sculpt);
                    OnTorso(sculpt, 0f, 1.04f, new Vector3(0.105f, 0.012f, 0.055f), 0.011f, 3.4f, CharacterLook.shirtTrim);
                    for (int s = 0; s < 2; s++)
                    {
                        float side = s == 0 ? -1f : 1f;
                        var cord = new List<Vector3>();
                        for (int i = 0; i <= 3; i++)
                        {
                            float y = Mathf.Lerp(1.33f, 1.22f, i / 3f);
                            float theta = side * Mathf.Lerp(0.16f, 0.2f, i / 3f);
                            cord.Add(CharacterBody.TorsoSurface(theta, y) + CharacterBody.TorsoNormal(theta, y) * 0.011f);
                        }
                        Shapes.Tube(sculpt, cord, new[] { 0.005f, 0.005f, 0.005f, 0.007f }, 6, Torso(cord[0]), CharacterLook.lace, true, true, Vector3.forward);
                    }
                    return;
                default:
                    Collar(sculpt, 0.012f, CharacterLook.shirtTrim);
                    TorsoBand(sculpt, 0.972f, 0.008f, 0.012f, CharacterLook.shirtTrim);
                    return;
            }
        }

        static void Collar(Sculpt sculpt, float height, int slot)
        {
            float[] heights = { 1.344f, 1.353f, 1.366f, 1.366f + height * 0.6f, 1.366f + height, 1.366f + height, 1.366f };
            float[] grows = { -0.03f, 0.0015f, 0.0125f, 0.0165f + height * 0.25f, 0.0185f + height * 0.4f, 0.0015f, -0.01f };
            float[] follows = { 0f, 0.05f, 0.14f, 0.24f, 0.3f, 0.34f, 0.22f };
            int[] previous = null;
            for (int i = 0; i < heights.Length; i++)
            {
                RingSpec spec = ColumnRing(i == 0 ? 1.366f : i < 5 ? Mathf.Min(heights[i], 1.39f) : 1.385f, grows[i]);
                spec.center.y = heights[i];
                int[] ring = CharacterBody.Ring(sculpt, spec, CharacterBody.columnSides, Influence.Blend(CharacterBody.torso, CharacterBody.head, follows[i]), Vector3.forward);
                if (previous != null && i < 6) Shapes.BridgeAround(sculpt, previous, ring, new Vector3(0f, 1.36f, -0.01f), slot);
                else if (previous != null) Inward(sculpt, previous, ring, slot);
                previous = ring;
            }
        }

        static void Inward(Sculpt sculpt, int[] upper, int[] lower, int slot)
        {
            Vector3 middle = (sculpt.Center(upper) + sculpt.Center(lower)) * 0.5f;
            for (int j = 0; j < upper.Length; j++)
            {
                int next = (j + 1) % upper.Length;
                sculpt.Quad(upper[j], upper[next], lower[next], lower[j], middle - (sculpt.Position(upper[j]) + sculpt.Position(lower[next])) * 0.5f, slot);
            }
        }

        static void Zipper(Sculpt sculpt)
        {
            var path = new List<Vector3>();
            for (int i = 0; i <= 8; i++)
            {
                float y = Mathf.Lerp(0.985f, 1.345f, i / 8f);
                path.Add(CharacterBody.TorsoSurface(0f, y) + CharacterBody.TorsoNormal(0f, y) * 0.004f);
            }
            var radii = new float[path.Count];
            for (int i = 0; i < radii.Length; i++) radii[i] = 0.0055f;
            Shapes.Tube(sculpt, path, radii, 6, Torso(path[4]), CharacterLook.metalLight, true, true, Vector3.forward);
            Vector3 pull = CharacterBody.TorsoSurface(0f, 1.3f) + CharacterBody.TorsoNormal(0f, 1.3f) * 0.012f;
            Shapes.Blob(sculpt, pull, new Vector3(0.008f, 0.016f, 0.005f), Quaternion.identity, 3f, 3f, 4, 8, Torso(pull), CharacterLook.metalLight);
        }

        static void Hood(Sculpt sculpt)
        {
            Influence torso = Influence.One(CharacterBody.torso);
            var path = new List<Vector3>();
            var radii = new List<float>();
            for (int i = 0; i <= 10; i++)
            {
                float t = i / 10f;
                float theta = Mathf.Lerp(-2.05f, 2.05f, t) + Mathf.PI;
                float y = 1.352f + 0.014f * Mathf.Sin(t * Mathf.PI);
                Vector3 surface = CharacterBody.TorsoSurface(theta, Mathf.Min(y, 1.34f));
                Vector3 radial = new Vector3(surface.x, 0f, surface.z).normalized;
                path.Add(new Vector3(surface.x * 0.92f, y + 0.02f, surface.z * 0.92f) + radial * 0.02f);
                radii.Add(Mathf.Lerp(0.03f, 0.058f, Mathf.Sin(t * Mathf.PI)));
            }
            Shapes.Tube(sculpt, path, radii, 10, torso, CharacterLook.shirt, true, true, Vector3.up);
        }

        public static void BuildCostumePants(Sculpt sculpt, int style)
        {
            if (style == 1) TorsoBand(sculpt, 0.94f, 0.009f, 0.016f, CharacterLook.pantsTrim);
            else Belt(sculpt);
            for (int s = 0; s < 2; s++)
            {
                float side = s == 0 ? -1f : 1f;
                switch (style)
                {
                    case 1:
                        LegBand(sculpt, side, CharacterBody.shortsRing, 0.012f, 0.014f, CharacterLook.pantsTrim);
                        CharacterShoes.Sandal(sculpt, side);
                        break;
                    case 2:
                        CargoPocket(sculpt, side);
                        CharacterShoes.Boot(sculpt, side);
                        break;
                    default:
                        LegBand(sculpt, side, CharacterBody.ankleRing - 1, 0.014f, 0.016f, CharacterLook.pantsTrim);
                        CharacterShoes.Sneaker(sculpt, side);
                        break;
                }
            }
        }

        static void Belt(Sculpt sculpt)
        {
            TorsoBand(sculpt, 0.94f, 0.01f, 0.017f, CharacterLook.leather);
            Vector3 front = CharacterBody.TorsoSurface(0f, 0.94f);
            Shapes.Blob(sculpt, front + new Vector3(0f, 0f, 0.011f), new Vector3(0.026f, 0.02f, 0.008f), Quaternion.identity, 3.4f, 3.4f, 4, 10, Torso(front), CharacterLook.brass);
        }

        static void CargoPocket(Sculpt sculpt, float side)
        {
            RingSpec ring = CharacterBody.legRings[1].Mirrored(side);
            Vector3 outward = new Vector3(side, 0f, 0f);
            Vector3 center = ring.center + outward * (ring.side + 0.006f) + new Vector3(0f, -0.02f, 0.01f);
            Quaternion rotation = Quaternion.LookRotation(outward, Vector3.up) * Quaternion.Euler(90f, 0f, 0f);
            Influence leg = Influence.One(CharacterBody.Leg(side));
            Shapes.Blob(sculpt, center, new Vector3(0.05f, 0.014f, 0.062f), rotation, 3.2f, 3.2f, 6, 12, leg, CharacterLook.pantsTrim);
            Shapes.Blob(sculpt, center + outward * 0.006f + Vector3.up * 0.05f, new Vector3(0.054f, 0.012f, 0.016f), rotation, 3.2f, 3.2f, 4, 12, leg, CharacterLook.pantsDark);
        }

        public static void BuildStraps(Sculpt sculpt, int variant)
        {
            bool overVest = variant % 2 == 1;
            for (int s = 0; s < 2; s++) Harness(sculpt, s == 0 ? -1f : 1f, variant / 2, overVest);
        }

        static float Along(float[] values, float t)
        {
            float at = Mathf.Clamp(t * (values.Length - 1), 0f, values.Length - 1.0001f);
            int i = (int)at;
            float f = at - i;
            float a = values[Mathf.Max(0, i - 1)];
            float b = values[i];
            float c = values[i + 1];
            float d = values[Mathf.Min(values.Length - 1, i + 2)];
            return 0.5f * (2f * b + (c - a) * f + (2f * a - 5f * b + 4f * c - d) * f * f + (3f * b - a - 3f * c + d) * f * f * f);
        }

        static Influence StrapSkin(Vector3 p) => CharacterBody.ColumnInfluence(new Vector3(p.x, Mathf.Min(p.y, 1.32f), p.z), 5);

        static void Harness(Sculpt sculpt, float side, int style, bool overVest)
        {
            float[] turns = overVest ? strapTurnsVest : strapTurns;
            float lift = overVest ? 0.0355f : 0.0115f;
            const int steps = 34;
            const float padded = 0.6f;
            var path = new Vector3[steps + 1];
            var skin = new Vector3[steps + 1];
            var ups = new Vector3[steps + 1];
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                float theta = side * Along(turns, t);
                float y = Along(strapHeights, t);
                float low = Mathf.Min(y, 1.335f);
                Vector3 normal = CharacterBody.TorsoNormal(theta, low);
                float crest = CharacterBody.Smooth(1.3f, 1.345f, y);
                Vector3 up = Vector3.Slerp(normal, (Vector3.up * 1.3f + normal * 0.5f).normalized, crest);
                Vector3 point = CharacterBody.TorsoSurface(theta, low);
                point.y = Mathf.Max(point.y, y);
                skin[i] = point;
                path[i] = point + up * lift;
                ups[i] = up;
            }
            for (int pass = 0; pass < 5; pass++)
            {
                Vector3 before = path[0];
                for (int i = 1; i < steps; i++)
                {
                    Vector3 here = path[i];
                    path[i] = (before + here * 2f + path[i + 1]) * 0.25f;
                    before = here;
                }
            }
            for (int i = 0; i <= steps; i++) path[i] += ups[i] * Mathf.Max(0f, lift - Vector3.Dot(path[i] - skin[i], ups[i]));
            float wide = overVest ? 0.0225f : 0.027f;
            int[] previous = null;
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                bool pad = t < padded;
                Vector3 forward = path[Mathf.Min(steps, i + 1)] - path[Mathf.Max(0, i - 1)];
                float taper = pad ? Mathf.Lerp(1f, 0.82f, CharacterBody.Smooth(0.46f, padded, t)) : 0.52f;
                var spec = new RingSpec(path[i], forward.normalized, wide * taper, pad ? 0.0092f : 0.0046f, 3.4f);
                int[] ring = CharacterBody.Ring(sculpt, spec, 8, StrapSkin(path[i]), ups[i]);
                if (previous != null) ring = sculpt.Bridge(previous, ring, pad ? CharacterLook.strap : CharacterLook.strapWeb);
                previous = ring;
            }
            int joint = Mathf.RoundToInt(padded * steps);
            Quaternion turn = Quaternion.LookRotation(ups[joint], path[joint + 1] - path[joint - 1]);
            Shapes.Blob(sculpt, path[joint] + ups[joint] * 0.003f, new Vector3(wide * 0.84f, 0.0165f, 0.0105f), turn, 3.6f, 3.2f, 5, 10, Torso(path[joint]), CharacterLook.metalDark);
            int clip = Mathf.RoundToInt(0.47f * steps);
            if (style == 0) return;
            Quaternion clipTurn = Quaternion.LookRotation(ups[clip], path[clip + 1] - path[clip - 1]);
            Shapes.Blob(sculpt, path[clip] + ups[clip] * 0.006f, new Vector3(wide * 1.12f, 0.0075f, 0.0085f), clipTurn, 3.4f, 3f, 5, 10, Torso(path[clip]), CharacterLook.strapWeb);
        }

        public static void BuildGear(Sculpt sculpt, int kind)
        {
            if (kind == 3)
            {
                CharacterPolice.Build(sculpt);
                return;
            }
            Bandolier(sculpt, kind);
            switch (kind)
            {
                case 0:
                    TorsoBand(sculpt, 0.955f, 0.018f, 0.032f, CharacterLook.red);
                    Shapes.Blob(sculpt, CharacterBody.TorsoSurface(1.15f, 0.95f) + CharacterBody.TorsoNormal(1.15f, 0.95f) * 0.022f, new Vector3(0.035f, 0.03f, 0.026f), Quaternion.identity, 2.4f, 2.4f, 6, 10, Torso(CharacterBody.TorsoSurface(1.15f, 0.95f)), CharacterLook.red);
                    return;
                case 1:
                    Shapes.Band(sculpt, ColumnRing(1.362f, 0f), Vector3.forward, 0.062f, 0.046f, 0.029f, CharacterBody.columnSides, Torso, CharacterLook.fur);
                    return;
                default:
                    Vector3 hip = CharacterBody.TorsoSurface(1.45f, 0.86f) + CharacterBody.TorsoNormal(1.45f, 0.86f) * 0.03f;
                    Influence hips = Influence.One(CharacterBody.hips);
                    Shapes.Blob(sculpt, hip, new Vector3(0.03f, 0.07f, 0.05f), Quaternion.Euler(0f, 0f, 8f), 3f, 2.6f, 6, 10, hips, CharacterLook.leather);
                    Shapes.Blob(sculpt, hip + new Vector3(0.004f, 0.075f, 0.012f), new Vector3(0.016f, 0.03f, 0.026f), Quaternion.Euler(-20f, 0f, 0f), 3f, 3f, 4, 8, hips, CharacterLook.metalDark);
                    return;
            }
        }

        static void Bandolier(Sculpt sculpt, int kind)
        {
            var path = new List<Vector3>();
            var ups = new List<Vector3>();
            const int steps = 32;
            for (int i = 0; i < steps; i++)
            {
                float theta = i * Mathf.PI * 2f / steps;
                float y = 1.155f + 0.17f * Mathf.Cos(theta + 0.95f);
                path.Add(CharacterBody.TorsoSurface(theta, y) + CharacterBody.TorsoNormal(theta, y) * 0.011f);
                ups.Add(CharacterBody.TorsoNormal(theta, y));
            }
            int[] first = null;
            int[] previous = null;
            for (int i = 0; i < steps; i++)
            {
                Vector3 forward = path[(i + 1) % steps] - path[(i + steps - 1) % steps];
                var spec = new RingSpec(path[i], forward.normalized, 0.03f, 0.008f, 3f);
                int[] ring = CharacterBody.Ring(sculpt, spec, 8, Influence.One(0), ups[i]);
                foreach (int index in ring) sculpt.Reweight(index, Torso(path[i]));
                if (previous != null) ring = sculpt.Bridge(previous, ring, CharacterLook.leather);
                else first = ring;
                previous = ring;
            }
            sculpt.Bridge(previous, first, CharacterLook.leather);
            int ammo = kind == 1 ? CharacterLook.red : CharacterLook.brass;
            for (int i = 1; i < 9; i++)
            {
                int index = (steps - 4 + i * 1) % steps;
                Vector3 up = ups[index];
                Vector3 center = path[index] + up * 0.012f;
                Vector3 along = (path[(index + 1) % steps] - path[index]).normalized;
                Quaternion rotation = Quaternion.LookRotation(up, along);
                Shapes.Blob(sculpt, center, new Vector3(0.011f, 0.026f, 0.011f), rotation * Quaternion.Euler(90f, 0f, 0f), 2f, 2.4f, 4, 8, Torso(path[index]), ammo);
            }
        }
    }
}
