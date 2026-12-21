using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class Shapes
    {
        public static void Ellipsoid(
            Sculpt sculpt,
            Vector3 center,
            Vector3 radii,
            Quaternion rotation,
            int stacks,
            int slices,
            Influence influence,
            int slot
        )
        {
            Blob(sculpt, center, radii, rotation, 2f, 2f, stacks, slices, influence, slot);
        }

        public static void Blob(
            Sculpt sculpt,
            Vector3 center,
            Vector3 radii,
            Quaternion rotation,
            float squareness,
            float roundness,
            int stacks,
            int slices,
            Influence influence,
            int slot
        )
        {
            int bottom = sculpt.Add(center + rotation * new Vector3(0f, -radii.y, 0f), influence);
            int top = sculpt.Add(center + rotation * new Vector3(0f, radii.y, 0f), influence);
            int[] previous = null;
            for (int i = 1; i < stacks; i++)
            {
                float polar = Mathf.PI * i / stacks;
                float ring = CharacterBody.Super(Mathf.Sin(polar), roundness);
                float height = CharacterBody.Super(-Mathf.Cos(polar), roundness);
                var current = new int[slices];
                for (int j = 0; j < slices; j++)
                {
                    float angle = Mathf.PI * 2f * j / slices;
                    var local = new Vector3(radii.x * ring * CharacterBody.Super(Mathf.Sin(angle), squareness), radii.y * height, radii.z * ring * CharacterBody.Super(Mathf.Cos(angle), squareness));
                    current[j] = sculpt.Add(center + rotation * local, influence);
                }
                if (previous == null) sculpt.Fan(current, bottom, center, slot);
                else BridgeAround(sculpt, previous, current, center, slot);
                previous = current;
            }
            if (previous != null) sculpt.Fan(previous, top, center, slot);
        }

        public static void BridgeAround(Sculpt sculpt, int[] lower, int[] upper, Vector3 interior, int slot)
        {
            int count = Mathf.Min(lower.Length, upper.Length);
            for (int j = 0; j < count; j++)
            {
                int next = (j + 1) % count;
                sculpt.QuadAround(lower[j], lower[next], upper[next], upper[j], interior, slot);
            }
        }

        public static void Tube(
            Sculpt sculpt,
            IList<Vector3> path,
            IList<float> radii,
            int sides,
            Influence influence,
            int slot,
            bool capStart,
            bool capEnd,
            Vector3 reference
        )
        {
            int[] previous = null;
            int[] first = null;
            for (int i = 0; i < path.Count; i++)
            {
                Vector3 forward = i + 1 < path.Count ? path[i + 1] - path[i] : path[i] - path[i - 1];
                if (i > 0 && i + 1 < path.Count) forward = path[i + 1] - path[i - 1];
                var spec = new RingSpec(path[i], forward.normalized, radii[i], radii[i], 2f);
                int[] ring = CharacterBody.Ring(sculpt, spec, sides, influence, reference);
                if (previous == null) first = ring;
                else ring = sculpt.Bridge(previous, ring, slot);
                previous = ring;
            }
            if (capStart && first != null) sculpt.Cap(first, path[0] - (path[1] - path[0]).normalized * radii[0] * 0.5f, influence, slot);
            if (capEnd && previous != null)
            {
                int last = path.Count - 1;
                sculpt.Cap(previous, path[last] + (path[last] - path[last - 1]).normalized * radii[last] * 0.5f, influence, slot);
            }
        }

        public static void Loft(
            Sculpt sculpt,
            IList<Vector3> path,
            IList<float> side,
            IList<float> front,
            int sides,
            Influence influence,
            int slot,
            Vector3 reference,
            float squareness
        )
        {
            int[] previous = null;
            int last = path.Count - 1;
            for (int i = 0; i <= last; i++)
            {
                Vector3 forward = i == 0 ? path[1] - path[0] : i == last ? path[last] - path[last - 1] : (path[i + 1] - path[i]).normalized + (path[i] - path[i - 1]).normalized;
                Vector3 axis = forward.normalized;
                int[] ring = CharacterBody.Ring(sculpt, new RingSpec(path[i], axis, side[i], front[i], squareness), sides, influence, reference);
                if (previous == null) sculpt.Cap(ring, path[0] - axis * Mathf.Min(side[0], front[0]) * 0.55f, influence, slot);
                else ring = sculpt.Bridge(previous, ring, slot);
                previous = ring;
            }
            Vector3 end = (path[last] - path[last - 1]).normalized;
            sculpt.Cap(previous, path[last] + end * Mathf.Min(side[last], front[last]) * 0.55f, influence, slot);
        }

        public static void Band(
            Sculpt sculpt,
            RingSpec spec,
            Vector3 reference,
            float inset,
            float grow,
            float halfWidth,
            int sides,
            Influence influence,
            int slot
        )
        {
            Band(sculpt, spec, reference, inset, grow, halfWidth, sides, point => influence, slot);
        }

        public static void Band(
            Sculpt sculpt,
            RingSpec spec,
            Vector3 reference,
            float inset,
            float grow,
            float halfWidth,
            int sides,
            System.Func<Vector3, Influence> influenceAt,
            int slot
        )
        {
            Vector3 axis = spec.axis.normalized;
            RingSpec inner = spec.Grown(-inset);
            RingSpec outer = spec.Grown(grow);
            RingSpec outerSoft = spec.Grown(grow * 0.7f);
            var rings = new int[6][];
            RingSpec[] specs = { Shifted(inner, axis * -halfWidth), Shifted(outerSoft, axis * -halfWidth), Shifted(outer, axis * -halfWidth * 0.45f), Shifted(outer, axis * halfWidth * 0.45f), Shifted(outerSoft, axis * halfWidth), Shifted(inner, axis * halfWidth) };
            for (int i = 0; i < specs.Length; i++)
            {
                rings[i] = CharacterBody.Ring(sculpt, specs[i], sides, Influence.One(0), reference);
                foreach (int index in rings[i]) sculpt.Reweight(index, influenceAt(sculpt.Position(index)));
            }
            for (int i = 0; i + 1 < rings.Length; i++) BandFaces(sculpt, rings[i], rings[i + 1], spec.center, slot);
        }

        static void BandFaces(Sculpt sculpt, int[] lower, int[] upper, Vector3 center, int slot)
        {
            int count = lower.Length;
            for (int j = 0; j < count; j++)
            {
                int next = (j + 1) % count;
                Vector3 quad = (sculpt.Position(lower[j]) + sculpt.Position(lower[next]) + sculpt.Position(upper[next]) + sculpt.Position(upper[j])) * 0.25f;
                Vector3 axisPoint = center + Vector3.Project(quad - center, (sculpt.Center(upper) - sculpt.Center(lower)).sqrMagnitude > 1e-8f ? (sculpt.Center(upper) - sculpt.Center(lower)).normalized : Vector3.up);
                sculpt.Quad(lower[j], lower[next], upper[next], upper[j], quad - axisPoint, slot);
            }
        }

        public static RingSpec Shifted(RingSpec spec, Vector3 offset)
        {
            RingSpec copy = spec;
            copy.center += offset;
            return copy;
        }

        public static void Slab(
            Sculpt sculpt,
            IList<Vector3> outline,
            Vector3 up,
            float thickness,
            Influence influence,
            int topSlot,
            int sideSlot
        )
        {
            int count = outline.Count;
            var lower = new int[count];
            var upper = new int[count];
            Vector3 center = Vector3.zero;
            for (int i = 0; i < count; i++) center += outline[i];
            center /= count;
            for (int i = 0; i < count; i++)
            {
                lower[i] = sculpt.Add(outline[i], influence);
                upper[i] = sculpt.Add(outline[i] + up * thickness, influence);
            }
            Vector3 middle = center + up * (thickness * 0.5f);
            for (int i = 0; i < count; i++)
            {
                int next = (i + 1) % count;
                sculpt.QuadAround(lower[i], lower[next], upper[next], upper[i], middle, sideSlot);
            }
            int bottomCenter = sculpt.Add(center, influence);
            int topCenter = sculpt.Add(center + up * thickness, influence);
            for (int i = 0; i < count; i++)
            {
                int next = (i + 1) % count;
                sculpt.Triangle(lower[i], lower[next], bottomCenter, -up, sideSlot);
                sculpt.Triangle(upper[i], upper[next], topCenter, up, topSlot);
            }
        }
    }
}
