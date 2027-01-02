using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class RoadDressing
    {
        struct Look
        {
            public Swatch board;
            public Swatch rim;
            public Swatch ink;
            public Swatch post;
            public bool wood;
        }

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        static Look LookFor(Biome biome)
        {
            switch (biome)
            {
                case Biome.Cavern:
                case Biome.Desert: return new Look { board = Swatch.PlankLight, rim = Swatch.WoodDark, ink = Swatch.RootDark, post = Swatch.WoodDark, wood = true };
                case Biome.Tundra: return new Look { board = Swatch.RoofBlue, rim = Swatch.White, ink = Swatch.White, post = Swatch.MetalPlate };
                default: return new Look { board = Swatch.PaintGreen, rim = Swatch.White, ink = Swatch.White, post = Swatch.MetalPlate };
            }
        }

        public static IEnumerator<LoadPause> Build(PoiBuild b, RoadNetwork network, IReadOnlyList<PoiSite> sites)
        {
            Look look = LookFor(b.biome);
            for (int j = 0; j < network.joints.Count; j++)
            {
                Crossing(b, network, sites, j, look);
                yield return LoadPause.slice;
            }
            for (int i = 0; i < network.lines.Count; i++)
            {
                RoadLine line = network.lines[i];
                if (line.site >= 0) continue;
                if (line.startSite >= 0 && sites[line.startSite].streets != null) Welcome(b, network, line, 0f, sites[line.startSite], look);
                if (line.endSite >= 0 && sites[line.endSite].streets != null) Welcome(b, network, line, line.length, sites[line.endSite], look);
                yield return LoadPause.slice;
                if (line.kind == RoadClass.Highway) Sides(b, network, line, sites);
                yield return LoadPause.slice;
            }
            for (int i = 0; i < network.caps.Count; i++) Turn(b, network.caps[i]);
        }

        static Vector3 Ground(PoiBuild b, Vector2 point) => new Vector3(point.x, b.terrain.GetHeight(point.x, point.y), point.y);

        static Vector2 Right(Vector2 direction) => new Vector2(direction.y, -direction.x);

        static float Yaw(Vector2 direction) => Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;

        static bool Vacant(PoiBuild b, RoadNetwork network, Vector2 point, float margin)
        {
            if (network.Near(point.x, point.y, margin) || !b.terrain.IsLand(point.x, point.y)) return false;
            return b.terrain.GetNormal(point.x, point.y).y > 0.86f;
        }

        static bool NearSite(IReadOnlyList<PoiSite> sites, Vector2 point, float margin)
        {
            for (int i = 0; i < sites.Count; i++)
            {
                float reach = sites[i].info.radius + margin;
                if ((sites[i].center - point).sqrMagnitude < reach * reach) return true;
            }
            return false;
        }

        static bool Strict(PoiBuild b) => b.terrain.worldGeneration >= PieceCatalog.tundraGeneration;

        static bool Hidden(PoiBuild b, Vector2 spot, Vector2 viewer)
        {
            Vector2 sight = viewer - spot;
            float squared = Mathf.Max(0.01f, sight.sqrMagnitude);
            foreach (ResourceNode node in b.terrain.resourceNodes)
            {
                if (node == null || node.kind != ResourceKind.Wood) continue;
                Vector3 foot = node.transform.position;
                Vector2 gap = new Vector2(foot.x, foot.z) - spot;
                float along = Mathf.Clamp01(Vector2.Dot(gap, sight) / squared);
                if ((gap - sight * along).sqrMagnitude < 8.4f) return true;
            }
            return false;
        }

        static void Crossing(PoiBuild b, RoadNetwork network, IReadOnlyList<PoiSite> sites, int index, Look look)
        {
            RoadJoint joint = network.joints[index];
            RoadLine main = network.lines[joint.main];
            RoadLine arm = network.lines[joint.arm];
            if (main.site >= 0) return;
            var texts = new List<string>();
            var yaws = new List<float>();
            if (arm.kind == RoadClass.Highway || main.kind == RoadClass.Highway && arm.startSite >= 0 && sites[arm.startSite].streets != null)
            {
                float[][] ways = new float[3][];
                for (int way = 0; way < 3; way++) ways[way] = network.Reach(index, way, sites.Count);
                for (int way = 0; way < 3; way++)
                {
                    int first = -1;
                    int second = -1;
                    for (int s = 0; s < sites.Count; s++)
                    {
                        PoiKind kind = sites[s].info.kind;
                        if (kind != PoiKind.Town && kind != PoiKind.Village && kind != PoiKind.Military && kind != PoiKind.Trader) continue;
                        float distance = ways[way][s];
                        if (distance == float.MaxValue || distance > ways[(way + 1) % 3][s] || distance > ways[(way + 2) % 3][s]) continue;
                        if (first < 0 || distance < ways[way][first])
                        {
                            second = first;
                            first = s;
                        }
                        else if (second < 0 || distance < ways[way][second]) second = s;
                    }
                    Vector2 heading = way == 0 ? main.Direction(Mathf.Min(main.length, joint.along + 12f)) : way == 1 ? -main.Direction(Mathf.Max(0f, joint.along - 12f)) : joint.atStart ? arm.Direction(Mathf.Min(14f, arm.length)) : -arm.Direction(Mathf.Max(0f, arm.length - 14f));
                    for (int k = 0; k < 2; k++)
                    {
                        int site = k == 0 ? first : second;
                        if (site < 0) continue;
                        texts.Add(sites[site].info.name + "  " + Mathf.Max(10, Mathf.RoundToInt(ways[way][site] / 10f) * 10) + " M");
                        yaws.Add(Yaw(heading));
                    }
                }
            }
            else if (arm.startSite >= 0 && sites[arm.startSite].info.kind != PoiKind.Cabin && !joint.atStart)
            {
                texts.Add(sites[arm.startSite].info.name);
                yaws.Add(Yaw(-arm.Direction(Mathf.Max(0f, arm.length - 12f))));
                look = LookFor(Biome.Desert);
            }
            if (texts.Count == 0) return;
            Vector2 center = main.PointAt(joint.along, out Vector2 tangent);
            Vector2 side = Right(tangent) * joint.side;
            for (int attempt = 0; attempt < 12; attempt++)
            {
                float sign = attempt % 2 == 0 ? 1f : -1f;
                float away = 9f + attempt % 6 / 2 * 2.5f + (arm.kind == RoadClass.Highway ? 3f : 0f);
                Vector2 spot = center + side * (main.width * 0.5f + 2.3f) + tangent * (sign * away);
                if (!Vacant(b, network, spot, 1.2f) || (attempt < 6 || Strict(b)) && Hidden(b, spot, center)) continue;
                Fingerpost(b, Ground(b, spot), texts, yaws, look);
                return;
            }
        }

        static void Fingerpost(PoiBuild b, Vector3 foot, List<string> texts, List<float> yaws, Look look)
        {
            var f = new ItemFrame(b, foot, 0f);
            float height = 2.1f + texts.Count * 0.4f;
            if (look.wood) f.Stand(V(0f, -0.3f, 0f), V(0.16f, height + 0.3f, 0.16f), 0.03f, look.post);
            else
            {
                f.Block(V(0f, 0f, 0f), V(0.42f, 0.24f, 0.42f), 0.03f, Swatch.ConcreteDark);
                f.Lathe(V(0f, 0.1f, 0f), 8, stackalloc Spin[] { new Spin(0.055f, 0f, look.post), new Spin(0.05f, height - 0.1f, look.post), new Spin(0.075f, height - 0.08f, Swatch.MetalDark), new Spin(0.06f, height, Swatch.MetalDark), new Spin(0f, height + 0.04f, Swatch.MetalDark) });
            }
            b.Collide(foot + Vector3.up * (height * 0.5f), V(0.16f, height, 0.16f));
            b.Obstacle(foot, 0.25f);
            for (int i = 0; i < texts.Count; i++) Finger(b, foot + Vector3.up * (height - 0.24f - i * 0.4f), yaws[i], texts[i], look);
        }

        static void Finger(PoiBuild b, Vector3 pivot, float yaw, string text, Look look)
        {
            float pixel = Mathf.Min(0.028f, 2.4f / PoiLetters.Columns(text));
            float length = PoiLetters.Columns(text) * pixel + 0.3f;
            var g = new ItemFrame(b, pivot, yaw);
            Pointer(b, g, 0.17f, length, 0.045f, look.rim, 0f);
            Pointer(b, g, 0.17f, length, 0.06f, look.board, 0.022f);
            using (g.Fine())
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    ItemFrame face = g.Sub(V(side * 0.0325f, -0.01f, length * 0.5f - 0.03f), Quaternion.Euler(0f, side * 90f, 0f));
                    PoiLetters.Write(face, Vector3.zero, pixel, text, look.ink);
                }
            }
        }

        static void Pointer(PoiBuild b, ItemFrame g, float half, float length, float thick, Swatch swatch, float inset)
        {
            var outline = new Vector3[5];
            float x = -thick * 0.5f;
            outline[0] = g.At(V(x, -half + inset, -0.08f + inset));
            outline[1] = g.At(V(x, half - inset, -0.08f + inset));
            outline[2] = g.At(V(x, half - inset, length - inset * 0.4f));
            outline[3] = g.At(V(x, 0f, length + 0.2f - inset * 1.4f));
            outline[4] = g.At(V(x, -half + inset, length - inset * 0.4f));
            b.Extrude(outline, 5, g.rotation * V(thick, 0f, 0f), swatch, swatch, swatch);
        }

        static void Welcome(PoiBuild b, RoadNetwork network, RoadLine line, float end, PoiSite site, Look look)
        {
            bool start = end < 1f;
            float from = site.info.kind == PoiKind.Town ? 24f : 13f;
            for (int attempt = 0; attempt < 14; attempt++)
            {
                float s = from + attempt % 7 * 3f;
                if (s > line.length * 0.45f) continue;
                float at = start ? s : line.length - s;
                Vector2 center = line.PointAt(at, out Vector2 tangent);
                Vector2 outward = start ? tangent : -tangent;
                Vector2 spot = center + Right(-outward) * (line.WidthAt(at) * 0.5f + 3.1f);
                if (!Vacant(b, network, spot, 1.8f) || (attempt < 7 || Strict(b)) && Hidden(b, spot, center + outward * 16f)) continue;
                Billboard(b, Ground(b, spot), Yaw(outward) - 12f, site.info.name, look);
                return;
            }
        }

        static void Billboard(PoiBuild b, Vector3 foot, float yaw, string name, Look look)
        {
            float pixel = Mathf.Min(0.062f, 3.3f / PoiLetters.Columns(name));
            float width = Mathf.Max(2.6f, PoiLetters.Columns(name) * pixel + 0.5f);
            const float tall = 1.16f;
            var f = new ItemFrame(b, foot, yaw);
            float middle = 1.95f;
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 post = V(side * (width * 0.5f - 0.32f), 0f, -0.08f);
                Vector3 world = f.At(post);
                float drop = b.terrain.GetHeight(world.x, world.z) - foot.y;
                f.Stand(V(post.x, drop - 0.3f, post.z), V(0.14f, middle + tall * 0.5f - drop + 0.38f, 0.14f), 0.024f, look.wood ? look.post : Swatch.WoodDark);
                f.Solid(V(post.x, 1.2f, post.z), V(0.14f, 2.4f, 0.14f));
                f.Leg(V(post.x, drop - 0.1f, post.z - 0.75f), V(post.x, 1.5f, post.z - 0.08f), 0.09f, 0.08f, look.wood ? look.post : Swatch.WoodDark);
                b.Obstacle(world, 0.3f);
            }
            f.Block(V(0f, middle, 0.02f), V(width, tall, 0.06f), 0.02f, look.rim);
            f.Block(V(0f, middle, 0.036f), V(width - 0.1f, tall - 0.1f, 0.05f), 0.014f, look.board);
            f.Solid(V(0f, middle, 0.02f), V(width, tall, 0.08f));
            f.Block(V(0f, middle + tall * 0.5f + 0.06f, 0f), V(width + 0.16f, 0.07f, 0.24f), 0.02f, look.wood ? look.post : Swatch.WoodDark);
            using (f.Fine())
            {
                PoiLetters.Write(f, V(0f, middle + 0.33f, 0.064f), 0.026f, "BEM-VINDO", look.ink);
                PoiLetters.Write(f, V(0f, middle - 0.14f, 0.064f), pixel, name, look.ink);
            }
        }

        static void Sides(PoiBuild b, RoadNetwork network, RoadLine line, IReadOnlyList<PoiSite> sites)
        {
            const float step = 2f;
            int count = Mathf.FloorToInt(line.length / step);
            for (int side = -1; side <= 1; side += 2)
            {
                int run = -1;
                for (int k = 0; k <= count; k++)
                {
                    bool steep = k < count && Exposed(b, network, line, k * step, side);
                    if (steep && run < 0) run = k;
                    if (steep || run < 0) continue;
                    if (k - run >= 4) Rail(b, line, run * step, (k - 1) * step, side);
                    else for (int m = run; m < k; m++) if (m % 6 == 0) Marker(b, network, sites, line, m * step, side);
                    run = -1;
                }
                for (int k = 3 + (side > 0 ? 0 : 6); k < count; k += 12)
                {
                    if (!Exposed(b, network, line, k * step, side)) Marker(b, network, sites, line, k * step, side);
                }
            }
        }

        static bool Exposed(PoiBuild b, RoadNetwork network, RoadLine line, float s, int side)
        {
            if (s < 8f || line.length - s < 12f) return false;
            Vector2 center = line.PointAt(s, out Vector2 tangent);
            Vector2 normal = Right(tangent) * side;
            float half = line.WidthAt(s) * 0.5f;
            Vector2 near = center + normal * (half + 1.3f);
            if (network.Near(near.x, near.y, 0.4f)) return false;
            float top = b.terrain.GetHeight(center.x, center.y);
            for (float reach = 5f; reach <= 9f; reach += 2f)
            {
                Vector2 low = center + normal * (half + reach);
                if (top - b.terrain.GetHeight(low.x, low.y) > 1.1f + (reach - 5f) * 0.42f) return true;
            }
            return false;
        }

        static void Rail(PoiBuild b, RoadLine line, float from, float to, int side)
        {
            bool wood = b.biome.Earthen();
            int posts = Mathf.Max(1, Mathf.RoundToInt((to - from) / 2.4f));
            Vector3 previous = Vector3.zero;
            for (int i = 0; i <= posts; i++)
            {
                float s = Mathf.Lerp(from, to, i / (float)posts);
                Vector2 center = line.PointAt(s, out Vector2 tangent);
                Vector2 normal = Right(tangent) * side;
                Vector3 foot = Ground(b, center + normal * (line.WidthAt(s) * 0.5f + 1.15f));
                var f = new ItemFrame(b, foot, Yaw(normal));
                bool tip = i == 0 || i == posts;
                if (wood) f.Stand(V(0f, -0.35f, 0f), V(0.17f, 1.12f, 0.17f), 0.03f, Swatch.WoodDark);
                else f.Block(V(0f, 0.16f, 0.05f), V(0.1f, 1.02f, 0.12f), 0.01f, Swatch.MetalPlateDark);
                Vector3 head = foot + Vector3.up * (tip && !wood ? 0.42f : 0.58f);
                if (i > 0)
                {
                    if (wood)
                    {
                        b.Rod(previous + Vector3.up * 0.08f, head + Vector3.up * 0.08f, 0.075f, 0.065f, 6, Swatch.PlankDark, 0.3f);
                        b.Rod(previous - Vector3.up * 0.26f, head - Vector3.up * 0.26f, 0.06f, 0.065f, 6, Swatch.PlankLight, 0.1f);
                    }
                    else
                    {
                        Vector3 inward = new Vector3(normal.x, 0f, normal.y) * -0.05f;
                        b.Beam(previous + Vector3.up * 0.1f + inward, head + Vector3.up * 0.1f + inward, 0.07f, 0.12f, Swatch.MetalPlate);
                        b.Beam(previous - Vector3.up * 0.08f + inward, head - Vector3.up * 0.08f + inward, 0.07f, 0.12f, Swatch.MetalPlate);
                        b.Beam(previous + Vector3.up * 0.01f + inward * 0.4f, head + Vector3.up * 0.01f + inward * 0.4f, 0.03f, 0.08f, Swatch.MetalPlateDark);
                    }
                    Vector3 span = head - previous;
                    b.CollideRotated((head + previous) * 0.5f - Vector3.up * 0.18f, Quaternion.LookRotation(span.normalized), V(0.14f, 0.84f, span.magnitude + 0.1f));
                    b.ObstacleLine(previous, head, 0.4f);
                    if (!wood && i % 2 == 0) b.Glow(foot + Vector3.up * 0.7f - new Vector3(normal.x, 0f, normal.y) * 0.06f, Quaternion.Euler(0f, Yaw(normal), 0f), V(0.08f, 0.05f, 0.08f), Swatch.ClothOrange);
                }
                previous = head;
            }
        }

        static void Marker(PoiBuild b, RoadNetwork network, IReadOnlyList<PoiSite> sites, RoadLine line, float s, int side)
        {
            if (s < 14f || line.length - s < 14f) return;
            Vector2 center = line.PointAt(s, out Vector2 tangent);
            Vector2 spot = center + Right(tangent) * (side * (line.WidthAt(s) * 0.5f + 1.35f));
            if (!Vacant(b, network, spot, 0.7f) || b.biome == Biome.Cavern && NearSite(sites, spot, 22f)) return;
            Vector3 foot = Ground(b, spot);
            var f = new ItemFrame(b, foot, Yaw(tangent));
            using (f.Fine())
            {
                if (b.biome.Earthen())
                {
                    PoiProps.Stone(f, V(0f, 0.12f, 0f), V(0.44f, 0.36f, 0.4f), b.biome == Biome.Cavern ? Swatch.CastleStoneLight : Swatch.PlasterWhite);
                    return;
                }
                f.Stand(V(0f, -0.2f, 0f), V(0.11f, 1.12f, 0.07f), 0.016f, Swatch.White);
                f.Box(V(0f, 0.7f, 0f), V(0.114f, 0.2f, 0.074f), Swatch.ClothBlack);
            }
            f.Glow(V(0f, 0.7f, 0f), V(0.06f, 0.12f, 0.082f), Swatch.ClothOrange);
        }

        static void Turn(PoiBuild b, RoadCap cap)
        {
            if (cap.radius <= 0f) return;
            Vector3 middle = Ground(b, cap.point);
            var f = new ItemFrame(b, middle, Yaw(cap.outward));
            if (cap.radius > 5f)
            {
                bool sand = b.biome.Earthen();
                Swatch stone = sand ? Swatch.Sandstone : b.biome == Biome.Tundra ? Swatch.StoneBlockDark : Swatch.StoneBlock;
                f.Lathe(V(0f, -0.1f, 0f), 12, stackalloc Spin[] { new Spin(1.35f, 0f, stone), new Spin(1.35f, 0.38f, stone), new Spin(1.3f, 0.43f, PoiTones.Light(stone)), new Spin(1.12f, 0.43f, PoiTones.Light(stone)), new Spin(1.1f, 0.38f, sand ? Swatch.DesertSandDark : Swatch.Soil), new Spin(0f, 0.46f, sand ? Swatch.DesertSandDark : Swatch.Soil) });
                b.Collide(middle + Vector3.up * 0.16f, V(2.3f, 0.5f, 2.3f));
                PoiDecor.Tree(b, middle + Vector3.up * 0.3f, 0.8f, PoiDecor.Native(b, sand));
            }
            Barricade(b, f.At(V(0f, 0f, cap.radius + 1.5f)), Yaw(cap.outward), Mathf.Min(cap.radius * 1.1f, 5f));
        }

        public static void Barricade(PoiBuild b, Vector3 center, float yaw, float width)
        {
            bool wood = b.biome.Earthen();
            center.y = b.GroundAt(center.x, center.z);
            var f = new ItemFrame(b, center, yaw);
            int posts = Mathf.Max(2, Mathf.RoundToInt(width / 1.9f) + 1);
            using (b.Group("Barreira", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded))
                {
                    for (int i = 0; i < posts; i++)
                    {
                        float x = Mathf.Lerp(-width * 0.5f + 0.1f, width * 0.5f - 0.1f, i / (float)(posts - 1));
                        Vector3 foot = f.At(V(x, 0f, 0f));
                        float drop = b.GroundAt(foot.x, foot.z) - center.y;
                        if (wood) f.Stand(V(x, drop - 0.3f, 0f), V(0.18f, 1.5f, 0.18f), 0.03f, Swatch.WoodDark);
                        else
                        {
                            f.Block(V(x, drop + 0.08f, 0f), V(0.34f, 0.36f, 0.5f), 0.04f, Swatch.ConcreteDark);
                            f.Stand(V(x, drop, 0.06f), V(0.1f, 1.24f, 0.08f), 0.014f, Swatch.MetalPlateDark);
                        }
                    }
                }
                using (f.Piece(Swatch.White))
                {
                    for (int row = 0; row < 2; row++)
                    {
                        float y = 0.58f + row * 0.42f;
                        if (wood)
                        {
                            f.Block(V(0f, y, 0.11f), Quaternion.Euler(0f, 0f, row == 0 ? 1.2f : -1.6f), V(width + 0.24f, 0.24f, 0.05f), 0.014f, row == 0 ? Swatch.PlankDark : Swatch.PlankLight);
                            continue;
                        }
                        int stripes = Mathf.Max(6, Mathf.RoundToInt(width / 0.42f));
                        for (int i = 0; i < stripes; i++) f.Block(V((i + 0.5f - stripes * 0.5f) * (width + 0.2f) / stripes, y, 0.02f), V((width + 0.2f) / stripes - 0.002f, 0.26f, 0.045f), 0.008f, (i + row) % 2 == 0 ? Swatch.ClothRed : Swatch.White);
                    }
                }
                f.Solid(V(0f, 0.66f, 0.03f), V(width + 0.2f, 1.32f, 0.3f));
            }
            b.ObstacleLine(f.At(V(-width * 0.5f, 0f, 0f)), f.At(V(width * 0.5f, 0f, 0f)), 0.4f);
        }

        public static void RaisedGate(PoiBuild b, Vector3 position, float yaw, float length)
        {
            Vector3 foot = PoiProps.Settle(b, position);
            var f = new ItemFrame(b, foot, yaw);
            using (b.Group("Cancela", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded))
                {
                    f.Block(V(0f, 0f, 0f), V(0.5f, 0.2f, 0.5f), 0.025f, Swatch.ConcreteDark);
                    f.Block(V(0f, 0.58f, 0f), V(0.34f, 1.0f, 0.34f), 0.03f, Swatch.ClothYellow);
                    f.Block(V(0f, 1.1f, 0f), V(0.38f, 0.08f, 0.38f), 0.02f, Swatch.ClothBlack);
                }
                ItemFrame arm = f.Sub(V(0f, 1.0f, 0.215f), Quaternion.Euler(0f, 0f, 74f));
                using (arm.Piece(Swatch.White))
                {
                    int stripes = Mathf.Max(3, Mathf.RoundToInt(length / 0.5f));
                    for (int i = 0; i < stripes; i++) arm.Block(V(0.16f + (i + 0.5f) * length / stripes, 0f, 0f), V(length / stripes - 0.002f, Mathf.Lerp(0.13f, 0.085f, (i + 0.5f) / stripes), 0.05f), 0.01f, i % 2 == 0 ? Swatch.ClothRed : Swatch.White);
                    arm.Block(V(-0.26f, 0f, 0f), V(0.4f, 0.22f, 0.12f), 0.02f, Swatch.MetalDark);
                }
                f.Solid(V(0f, 0.6f, 0f), V(0.4f, 1.2f, 0.4f));
            }
        }
    }
}
