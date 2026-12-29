using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class MeshKit
    {
        const uint untouched = uint.MaxValue;

        public MatterSkin matter;
        public float floor;

        static int Dress(int points, int corners, Vector3[] positions, Vector2[] tones, int[] sources, MatterSkin skin, ref Packed[] raw)
        {
            for (int i = 0; i < points; i++) raw[i].trait = untouched;
            var twins = new Dictionary<(int, uint, byte), int>();
            var extra = new List<Packed>();
            int count;
            for (int first = 0; first < corners; first += count)
            {
                count = AbismoMatter.Judge(positions, tones, sources, first, corners, skin, out AbismoMatter.Stroke stroke);
                uint lean = (uint)stroke.lean << 24;
                for (int c = 0; c < count; c++)
                {
                    int source = sources[first + c];
                    if (source >= points) continue;
                    ref Packed point = ref raw[source];
                    if (point.trait == untouched)
                    {
                        point.trait = stroke.trait;
                        point.normal = point.normal & 0xffffff | lean;
                        continue;
                    }
                    if (point.trait == stroke.trait && (point.normal & 0xff000000) == lean) continue;
                    if (!twins.TryGetValue((source, stroke.trait, stroke.lean), out int twin))
                    {
                        twin = points + extra.Count;
                        twins.Add((source, stroke.trait, stroke.lean), twin);
                        Packed copy = point;
                        copy.trait = stroke.trait;
                        copy.normal = copy.normal & 0xffffff | lean;
                        extra.Add(copy);
                    }
                    sources[first + c] = twin;
                }
            }
            if (extra.Count == 0) return points;
            Packed[] wider = Stash<Packed>.Rent(points + extra.Count);
            System.Array.Copy(raw, wider, points);
            extra.CopyTo(wider, points);
            Stash<Packed>.Return(raw);
            raw = wider;
            return points + extra.Count;
        }
    }
}
