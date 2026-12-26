using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public struct CavePlanSettings
    {
        public Biome biome;
        public int seed;
        public int target;
        public float seaLevel;
        public float islandRadius;
        public bool hasArena;
        public Vector2 arena;
        public int generation;
    }

    public sealed class CavePlanner
    {
        const float sampleSpacing = 1.6f;
        const float coverAbove = 5.5f;
        const float chamberCover = 7f;
        const float arenaClearance = 150f;
        const float caveGap = 26f;
        const float mouthSpacing = 118f;
        const float maxGrade = 0.15f;
        const float trenchLength = 8f;
        const float openingSearch = 17f;

        static readonly string[][] islandNames =
        {
            new[] { "Gruta dos Cristais", "Caverna Azul", "Gruta do Brilho" },
            new[] { "Gruta dos Cogumelos", "Caverna Verde", "Toca Luminosa" },
            new[] { "Toca do Pirata", "Abrigo do Náufrago", "Esconderijo do Contrabando" },
            new[] { "Gruta Úmida", "Caverna do Eco", "Toca do Morcego" },
            new[] { "Gruta Velha", "Caverna Funda", "Lapa Escura" },
            new[] { "Gruta do Vulcão", "Caverna de Brasa", "Tubo de Lava" }
        };

        static readonly string[][] tundraNames =
        {
            new[] { "Gruta da Aurora", "Caverna Cristalina", "Gruta do Gelo Eterno" },
            new[] { "Caverna do Musgo", "Gruta Fria", "Toca Escondida" },
            new[] { "Abrigo do Caçador", "Toca do Urso", "Refúgio Nevado" },
            new[] { "Caverna de Gelo", "Gruta Glacial", "Fenda Azul" },
            new[] { "Mina Congelada", "Mina do Norte", "Galeria Gelada" },
            new[] { "Caverna do Vento", "Fenda Silenciosa", "Gruta Profunda" }
        };

        static readonly string[][] desertNames =
        {
            new[] { "Gruta de Âmbar", "Caverna do Escorpião", "Gruta Dourada" },
            new[] { "Gruta Vermelha", "Caverna Seca", "Toca da Cobra" },
            new[] { "Esconderijo Bandido", "Toca do Chacal", "Abrigo do Viajante" },
            new[] { "Gruta Fresca", "Caverna do Oásis", "Fenda Fria" },
            new[] { "Mina Abandonada", "Mina do Ouro", "Mina Velha" },
            new[] { "Caverna da Mesa", "Gruta do Eco", "Fenda Rubra" }
        };

        static readonly string[][] cavernNames =
        {
            new[] { "Gruta do Lume", "Veio Azul", "Gruta das Vozes" },
            new[] { "Toca dos Cogumelos", "Jardim Escuro", "Gruta do Mofo" },
            new[] { "Abrigo do Escavador", "Pouso do Vigia", "Toca do Desertor" },
            new[] { "Fenda Fria", "Gruta Úmida", "Poço do Eco" },
            new[] { "Mina Esquecida", "Galeria Nove", "Mina do Sino" },
            new[] { "Fenda Quente", "Caverna de Brasa", "Tubo de Cinza" }
        };

        static readonly CaveTheme[] cavernThemes = { CaveTheme.Crystal, CaveTheme.Mushroom, CaveTheme.Mine, CaveTheme.Camp };

        public readonly List<CaveLayout> caves = new List<CaveLayout>();
        readonly List<Vector3> keepOuts = new List<Vector3>();
        readonly List<Vector4> roadLines = new List<Vector4>();
        readonly List<float> roadReach = new List<float>();
        readonly List<Vector3> discs = new List<Vector3>();
        readonly List<Vector2> mouthPoints = new List<Vector2>();
        readonly List<int> registered = new List<int>();
        int ignoreFrom = -1;
        int ignoreTo = -1;
        readonly int[] themeUse = new int[6];
        readonly int[] nameUse = new int[6];
        TerrainShape shape;
        System.Func<float, float, float> heightAt;
        CavePlanSettings settings;
        float relax;

        public int rejectedMouths { get; private set; }
        public int rejectedDesigns { get; private set; }
        public int throughCount { get; private set; }

        public void Reset()
        {
            caves.Clear();
            keepOuts.Clear();
            roadLines.Clear();
            roadReach.Clear();
            discs.Clear();
            mouthPoints.Clear();
            registered.Clear();
            System.Array.Clear(themeUse, 0, themeUse.Length);
            System.Array.Clear(nameUse, 0, nameUse.Length);
            rejectedMouths = 0;
            rejectedDesigns = 0;
            throughCount = 0;
        }

        public void AddKeepOut(Vector2 center, float radius) => keepOuts.Add(new Vector3(center.x, center.y, radius));

        public void AddRoad(Vector2 start, Vector2 end, float reach)
        {
            roadLines.Add(new Vector4(start.x, start.y, end.x, end.y));
            roadReach.Add(reach);
        }

        public float RoomAround(float x, float z)
        {
            var point = new Vector2(x, z);
            float best = float.MaxValue;
            for (int i = 0; i < keepOuts.Count; i++) best = Mathf.Min(best, Vector2.Distance(point, keepOuts[i]) - keepOuts[i].z + 12f);
            for (int i = 0; i < roadLines.Count; i++)
            {
                Vector4 line = roadLines[i];
                best = Mathf.Min(best, SegmentDistance(point, new Vector2(line.x, line.y), new Vector2(line.z, line.w)) - roadReach[i] + 8f);
            }
            return best;
        }

        public void Plan(TerrainShape shape, System.Func<float, float, float> heightAt, CavePlanSettings settings)
        {
            this.shape = shape;
            this.heightAt = heightAt;
            this.settings = settings;
            caves.Clear();
            discs.Clear();
            mouthPoints.Clear();
            registered.Clear();
            ignoreFrom = ignoreTo = -1;
            IReadOnlyList<TerrainAnchor> anchors = shape.caveAnchors;
            int count = anchors.Count;
            if (count == 0 || settings.target <= 0) return;
            var order = new int[count];
            for (int i = 0; i < count; i++) order[i] = i;
            var random = new System.Random(settings.seed);
            for (int i = count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                int swap = order[i];
                order[i] = order[j];
                order[j] = swap;
            }
            var used = new bool[count];
            for (int pass = 0; pass < 3 && caves.Count < settings.target; pass++)
            {
                relax = pass * 0.75f;
                for (int k = 0; k < count && caves.Count < settings.target; k++)
                {
                    int index = order[k];
                    if (used[index]) continue;
                    var designRandom = new System.Random(WorldNoise.Combine(settings.seed, 7919 * (index + 1) + pass * 104729));
                    CaveLayout layout = Design(anchors, index, designRandom);
                    if (layout == null) continue;
                    used[index] = true;
                    layout.index = caves.Count;
                    caves.Add(layout);
                    Register(layout);
                }
            }
            for (int c = 0; c < caves.Count && throughCount < 2; c++)
            {
                CaveLayout layout = caves[c];
                if (layout.mouths.Count > 1) continue;
                var exitRandom = new System.Random(WorldNoise.Combine(settings.seed, 31337 + c));
                ignoreFrom = registered[c];
                ignoreTo = c + 1 < registered.Count ? registered[c + 1] : discs.Count;
                bool added = TryExit(layout, layout.tunnels[0].halfWidths[0], layout.tunnels[0].heights[0], exitRandom, 14);
                ignoreFrom = ignoreTo = -1;
                if (!added) continue;
                throughCount++;
                CaveTunnel exit = layout.tunnels[layout.tunnels.Count - 1];
                exit.timbered = layout.tunnels[0].timbered;
                layout.Seal();
                for (int k = 0; k < exit.points.Length; k += 3) discs.Add(new Vector3(exit.points[k].x, exit.points[k].z, exit.halfWidths[k] + 2f));
                mouthPoints.Add(Flat(layout.mouths[layout.mouths.Count - 1].position));
            }
        }

        CaveLayout Design(IReadOnlyList<TerrainAnchor> anchors, int index, System.Random random)
        {
            TerrainAnchor anchor = anchors[index];
            if (!FindMouth(anchor.position, anchor.inward, out Vector2 mouth, out float mouthFloor) || Crowded(mouth))
            {
                rejectedMouths++;
                return null;
            }
            var layout = new CaveLayout { seed = random.Next() };
            float halfWidth = Range(random, 2.5f, 3.5f);
            float height = Range(random, 4.8f, 6f);
            if (!TryGrotto(layout, mouth, mouthFloor, anchor.inward, halfWidth, height, random))
            {
                rejectedDesigns++;
                return null;
            }
            bool through = random.NextDouble() < 0.6 && TryExit(layout, halfWidth, height, random, 8);
            if (through) throughCount++;
            else if (random.NextDouble() < 0.5) TryDeep(layout, random);
            if (random.NextDouble() < 0.6) TryPocket(layout, random);
            Finish(layout, random);
            return layout;
        }

        bool TryGrotto(CaveLayout layout, Vector2 mouth, float mouthFloor, Vector2 inward, float halfWidth, float height, System.Random random)
        {
            for (int attempt = 0; attempt < 4; attempt++)
            {
                float shrink = 1f - attempt * 0.14f;
                float length = Range(random, 22f, 38f) * shrink;
                float radius = Mathf.Max(8.5f, Range(random, 9f, 14f) * shrink);
                Vector2 direction = Rotate(inward, Range(random, -0.35f, 0.35f));
                Vector2 side = Perpendicular(direction);
                Vector2 center = mouth + direction * (length + radius * 0.55f) + side * Range(random, -5f, 5f);
                float distance = Vector2.Distance(mouth, center);
                float floor = Graded(mouthFloor, mouthFloor + Range(random, -0.1f, 0.05f) * distance, distance);
                CaveChamber chamber = NewChamber(center, floor, radius, Range(random, 7.5f, 10.5f) * Mathf.Lerp(1f, shrink, 0.5f), random);
                if (!ValidChamber(chamber)) continue;
                CaveTunnel tunnel = BuildTunnel(mouth, mouthFloor, center, floor, halfWidth, height, random);
                if (!ValidTunnel(tunnel, true, out int open)) continue;
                layout.tunnels.Add(tunnel);
                layout.chambers.Add(chamber);
                layout.mouths.Add(MouthOf(tunnel, open, layout.tunnels.Count - 1));
                return true;
            }
            return false;
        }

        bool TryExit(CaveLayout layout, float halfWidth, float height, System.Random random, int attempts)
        {
            CaveChamber chamber = layout.chambers[0];
            Vector2 center = Flat(chamber.center);
            Vector2 entry = (Flat(layout.mouths[0].position) - center).normalized;
            float entryAngle = Mathf.Atan2(entry.y, entry.x);
            for (int attempt = 0; attempt < attempts; attempt++)
            {
                float angle = entryAngle + Mathf.PI + Range(random, -1.35f, 1.35f);
                var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                if (Vector2.Dot(direction, entry) > 0.35f) continue;
                float reach = -1f;
                for (float distance = chamber.RadiusAt(angle) + 8f; distance < 190f; distance += 2f)
                {
                    Vector2 point = center + direction * distance;
                    if (heightAt(point.x, point.y) - chamber.center.y > 4f) continue;
                    reach = distance;
                    break;
                }
                if (reach < 0f) continue;
                Vector2 probe = center + direction * (reach - 4f);
                if (!FindMouth(probe, -direction, out Vector2 exit, out float exitFloor) || Crowded(exit)) continue;
                if (Vector2.Distance(exit, Flat(layout.mouths[0].position)) < 50f) continue;
                float distanceToExit = Vector2.Distance(exit, center);
                if (Mathf.Abs(exitFloor - chamber.center.y) > distanceToExit * maxGrade) continue;
                CaveTunnel tunnel = BuildTunnel(exit, exitFloor, center, chamber.center.y, halfWidth * Range(random, 0.86f, 1.08f), height * Range(random, 0.92f, 1.04f), random);
                if (!ValidTunnel(tunnel, true, out int open)) continue;
                layout.tunnels.Add(tunnel);
                layout.mouths.Add(MouthOf(tunnel, open, layout.tunnels.Count - 1));
                return true;
            }
            return false;
        }

        void TryDeep(CaveLayout layout, System.Random random)
        {
            CaveChamber first = layout.chambers[0];
            Vector2 start = Flat(first.center);
            Vector2 heading = (start - Flat(layout.mouths[0].position)).normalized;
            for (int attempt = 0; attempt < 3; attempt++)
            {
                float radius = Range(random, 9.5f, 14f);
                Vector2 direction = Rotate(heading, Range(random, -0.6f, 0.6f));
                float distance = first.reach * 0.75f + Range(random, 13f, 22f) + radius * 0.75f;
                Vector2 center = start + direction * distance;
                float floor = Graded(first.center.y, first.center.y + Range(random, -0.11f, 0.06f) * distance, distance);
                CaveChamber chamber = NewChamber(center, floor, radius, Range(random, 8f, 11.5f), random);
                if (!ValidChamber(chamber)) continue;
                CaveTunnel tunnel = BuildInner(start, first.center.y, center, floor, Range(random, 2.4f, 3.3f), Range(random, 4.6f, 5.8f), random);
                if (!ValidTunnel(tunnel, false, out int _)) continue;
                layout.tunnels.Add(tunnel);
                layout.chambers.Add(chamber);
                return;
            }
        }

        void TryPocket(CaveLayout layout, System.Random random)
        {
            CaveChamber host = layout.chambers[layout.chambers.Count - 1];
            Vector2 start = Flat(host.center);
            for (int attempt = 0; attempt < 5; attempt++)
            {
                float angle = Range(random, 0f, Mathf.PI * 2f);
                var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                if (!FreeDirection(layout, start, direction, 0.45f)) continue;
                float radius = Range(random, 3.6f, 5.4f);
                float distance = host.RadiusAt(angle) + Range(random, 5f, 11f) + radius;
                Vector2 center = start + direction * distance;
                float floor = Graded(host.center.y, host.center.y + Range(random, -0.08f, 0.08f) * distance, distance);
                CaveChamber pocket = NewChamber(center, floor, radius, Range(random, 4.4f, 5.6f), random);
                pocket.pocket = true;
                if (!ValidChamber(pocket)) continue;
                CaveTunnel tunnel = BuildInner(start, host.center.y, center, floor, Range(random, 2.2f, 2.8f), Range(random, 4.2f, 5f), random);
                if (!ValidTunnel(tunnel, false, out int _)) continue;
                layout.tunnels.Add(tunnel);
                layout.chambers.Add(pocket);
                return;
            }
        }

        bool FreeDirection(CaveLayout layout, Vector2 from, Vector2 direction, float minimumCos)
        {
            for (int i = 0; i < layout.tunnels.Count; i++)
            {
                Vector3[] points = layout.tunnels[i].points;
                for (int end = 0; end < 2; end++)
                {
                    Vector3 tip = end == 0 ? points[0] : points[points.Length - 1];
                    if (Vector2.Distance(Flat(tip), from) > 1f) continue;
                    Vector3 next = end == 0 ? points[Mathf.Min(points.Length - 1, 6)] : points[Mathf.Max(0, points.Length - 7)];
                    Vector2 leaving = (Flat(next) - from).normalized;
                    if (Vector2.Dot(leaving, direction) > minimumCos) return false;
                }
            }
            return true;
        }

        void Finish(CaveLayout layout, System.Random random)
        {
            CaveChamber main = layout.chambers[0];
            shape.Sample(main.center.x, main.center.z, out TerrainTraits traits);
            layout.rock = settings.biome == Biome.Cavern ? CaveRock.Slate : settings.biome == Biome.Desert ? CaveRock.RedRock : settings.biome == Biome.Tundra ? (traits.glacier > 0.35f ? CaveRock.Glacier : CaveRock.Slate) : CaveRock.Basalt;
            bool magma = settings.biome == Biome.Island && traits.volcanic > 0.3f;
            CaveTheme theme = magma ? CaveTheme.Magma : PickTheme(random, layout.rock);
            themeUse[(int)theme]++;
            int deepIndex = 0;
            for (int i = 0; i < layout.chambers.Count; i++)
            {
                CaveChamber chamber = layout.chambers[i];
                if (chamber.pocket)
                {
                    chamber.theme = theme == CaveTheme.Camp ? CaveTheme.Crystal : theme;
                    continue;
                }
                chamber.theme = deepIndex == 0 ? theme : settings.biome == Biome.Cavern && theme == CaveTheme.Crystal ? CaveTheme.Mushroom : SecondTheme(theme, layout.rock);
                deepIndex++;
            }
            if (theme == CaveTheme.Mine)
            {
                for (int i = 0; i < layout.tunnels.Count; i++) layout.tunnels[i].timbered = true;
            }
            string[][] names = settings.biome == Biome.Cavern ? cavernNames : settings.biome == Biome.Desert ? desertNames : settings.biome == Biome.Tundra ? tundraNames : islandNames;
            int slot = (int)theme;
            string[] list = names[slot];
            layout.name = list[nameUse[slot] % list.Length];
            nameUse[slot]++;
            layout.noiseAmplitude = layout.rock == CaveRock.Glacier ? 0.7f : layout.rock == CaveRock.RedRock ? 0.78f : 0.9f;
            layout.Seal();
        }

        CaveTheme PickTheme(System.Random random, CaveRock rock)
        {
            CaveTheme[] options;
            switch (rock)
            {
                case CaveRock.Glacier:
                    options = new[] { CaveTheme.Ice, CaveTheme.Crystal, CaveTheme.Ice };
                    break;
                case CaveRock.Slate:
                    options = new[] { CaveTheme.Crystal, CaveTheme.Camp, CaveTheme.Ice, CaveTheme.Mine };
                    break;
                case CaveRock.RedRock:
                    options = new[] { CaveTheme.Mine, CaveTheme.Crystal, CaveTheme.Camp, CaveTheme.Mine };
                    break;
                default:
                    options = new[] { CaveTheme.Crystal, CaveTheme.Mushroom, CaveTheme.Camp, CaveTheme.Mushroom };
                    break;
            }
            if (settings.biome == Biome.Cavern) options = cavernThemes;
            CaveTheme best = options[0];
            float bestScore = float.MaxValue;
            for (int i = 0; i < options.Length; i++)
            {
                float score = themeUse[(int)options[i]] + (float)random.NextDouble() * 0.9f;
                if (score >= bestScore) continue;
                bestScore = score;
                best = options[i];
            }
            return best;
        }

        static CaveTheme SecondTheme(CaveTheme first, CaveRock rock)
        {
            switch (first)
            {
                case CaveTheme.Camp: return rock == CaveRock.Basalt ? CaveTheme.Mushroom : CaveTheme.Crystal;
                case CaveTheme.Mine: return CaveTheme.Crystal;
                case CaveTheme.Ice: return CaveTheme.Crystal;
                case CaveTheme.Mushroom: return CaveTheme.Crystal;
                case CaveTheme.Magma: return CaveTheme.Magma;
                default: return rock == CaveRock.Glacier || rock == CaveRock.Slate ? CaveTheme.Ice : rock == CaveRock.RedRock ? CaveTheme.Crystal : CaveTheme.Mushroom;
            }
        }

        bool FindMouth(Vector2 anchor, Vector2 inward, out Vector2 mouth, out float floor)
        {
            mouth = anchor;
            floor = 0f;
            float sea = settings.seaLevel;
            for (int k = 0; k < 48; k++)
            {
                float t = (k % 2 == 0 ? 1f : -1f) * ((k + 1) / 2) * 1.5f;
                Vector2 point = anchor + inward * t;
                float ground = heightAt(point.x, point.y);
                if (ground < sea + 2.4f) continue;
                Vector2 near = point - inward * 5f;
                Vector2 far = point - inward * 10f;
                float nearGround = heightAt(near.x, near.y);
                float farGround = heightAt(far.x, far.y);
                if (nearGround > ground + 0.6f || farGround > ground + 1.2f) continue;
                if (ground - nearGround > 3.1f || ground - farGround > 6.2f) continue;
                if (nearGround < sea + 1.2f) continue;
                Vector2 in8 = point + inward * 8f;
                Vector2 in16 = point + inward * 16f;
                if (heightAt(in8.x, in8.y) - ground < 4.4f - relax || heightAt(in16.x, in16.y) - ground < 9.2f - relax) continue;
                Vector2 side = Perpendicular(inward);
                float left = heightAt(point.x + side.x * 7f, point.y + side.y * 7f);
                float right = heightAt(point.x - side.x * 7f, point.y - side.y * 7f);
                if (left < ground - 3.5f || right < ground - 3.5f) continue;
                if (!WalkableApproach(point, inward, side, ground)) continue;
                if (!Clear(point, 14f)) continue;
                mouth = point;
                floor = ground - 0.15f;
                return true;
            }
            return false;
        }

        bool WalkableApproach(Vector2 point, Vector2 inward, Vector2 side, float ground)
        {
            for (int lane = -1; lane <= 1; lane++)
            {
                Vector2 start = point + side * (lane * 2.5f);
                float previous = heightAt(start.x, start.y);
                if (lane == 0) previous = ground;
                for (int k = 1; k <= 6; k++)
                {
                    Vector2 sample = start - inward * (k * 2.5f);
                    float height = heightAt(sample.x, sample.y);
                    float limit = k == 1 && lane != 0 ? 3f : 1.7f;
                    if (Mathf.Abs(height - previous) > limit) return false;
                    if (lane == 0 && height > ground + 1.2f) return false;
                    previous = height;
                }
            }
            return true;
        }

        CaveChamber NewChamber(Vector2 center, float floor, float radius, float height, System.Random random)
        {
            float stretch = Range(random, 0.8f, 1f);
            var chamber = new CaveChamber
            {
                center = new Vector3(center.x, floor, center.y),
                radiusX = radius,
                radiusZ = radius * stretch,
                height = height,
                yaw = Range(random, 0f, Mathf.PI),
                phase = Range(random, 0f, Mathf.PI * 2f)
            };
            chamber.Seal();
            return chamber;
        }

        float Graded(float from, float to, float distance)
        {
            float limit = distance * maxGrade;
            float value = Mathf.Clamp(to, from - limit, from + limit);
            return Mathf.Max(value, settings.seaLevel + 1.6f);
        }

        CaveTunnel BuildTunnel(Vector2 mouth, float mouthFloor, Vector2 target, float targetFloor, float halfWidth, float height, System.Random random)
        {
            Vector2 direction = (target - mouth).normalized;
            Vector2 side = Perpendicular(direction);
            float distance = Vector2.Distance(mouth, target);
            Vector2 trench = mouth - direction * trenchLength;
            float outside = Mathf.Max(mouthFloor, heightAt(trench.x, trench.y) - 0.1f);
            var controls = new List<Vector2> { trench, mouth, mouth + direction * Mathf.Min(6f, distance * 0.25f) };
            var floors = new List<float> { outside, mouthFloor, mouthFloor };
            int middle = distance > 32f ? 2 : 1;
            for (int k = 1; k <= middle; k++)
            {
                float t = Mathf.Lerp(0.25f, 1f, k / (float)(middle + 1));
                controls.Add(Vector2.Lerp(mouth, target, t) + side * Range(random, -1f, 1f) * Mathf.Min(6f, distance * 0.14f));
                floors.Add(Mathf.Lerp(mouthFloor, targetFloor, t));
            }
            controls.Add(target);
            floors.Add(targetFloor);
            return Sample(controls, floors, halfWidth, height, random);
        }

        CaveTunnel BuildInner(Vector2 from, float fromFloor, Vector2 to, float toFloor, float halfWidth, float height, System.Random random)
        {
            Vector2 side = Perpendicular((to - from).normalized);
            float distance = Vector2.Distance(from, to);
            var controls = new List<Vector2> { from, Vector2.Lerp(from, to, 0.5f) + side * Range(random, -1f, 1f) * Mathf.Min(5f, distance * 0.15f), to };
            var floors = new List<float> { fromFloor, (fromFloor + toFloor) * 0.5f, toFloor };
            return Sample(controls, floors, halfWidth, height, random);
        }

        CaveTunnel Sample(List<Vector2> controls, List<float> floors, float halfWidth, float height, System.Random random)
        {
            var points = new List<Vector2>();
            var arcs = new List<float>();
            var controlArc = new float[controls.Count];
            float arc = 0f;
            for (int i = 0; i < controls.Count - 1; i++)
            {
                Vector2 p0 = controls[Mathf.Max(0, i - 1)];
                Vector2 p1 = controls[i];
                Vector2 p2 = controls[i + 1];
                Vector2 p3 = controls[Mathf.Min(controls.Count - 1, i + 2)];
                int steps = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(p1, p2) / sampleSpacing));
                for (int s = 0; s < steps; s++)
                {
                    Vector2 point = CatmullRom(p0, p1, p2, p3, s / (float)steps);
                    if (points.Count > 0) arc += Vector2.Distance(points[points.Count - 1], point);
                    if (s == 0) controlArc[i] = arc;
                    points.Add(point);
                    arcs.Add(arc);
                }
            }
            Vector2 last = controls[controls.Count - 1];
            arc += Vector2.Distance(points[points.Count - 1], last);
            controlArc[controls.Count - 1] = arc;
            points.Add(last);
            arcs.Add(arc);
            float widthPhase = Range(random, 0f, 6.3f);
            float heightPhase = Range(random, 0f, 6.3f);
            var tunnel = new CaveTunnel { points = new Vector3[points.Count], halfWidths = new float[points.Count], heights = new float[points.Count] };
            int segment = 0;
            for (int i = 0; i < points.Count; i++)
            {
                float a = arcs[i];
                while (segment < controls.Count - 2 && a > controlArc[segment + 1]) segment++;
                float span = Mathf.Max(0.001f, controlArc[segment + 1] - controlArc[segment]);
                float floor = Mathf.Lerp(floors[segment], floors[segment + 1], (a - controlArc[segment]) / span);
                tunnel.points[i] = new Vector3(points[i].x, floor, points[i].y);
                tunnel.halfWidths[i] = halfWidth * (1f + 0.15f * Mathf.Sin(a * 0.085f + widthPhase) + 0.07f * Mathf.Sin(a * 0.23f + widthPhase * 1.7f));
                tunnel.heights[i] = height * (1f + 0.09f * Mathf.Sin(a * 0.07f + heightPhase));
            }
            return tunnel;
        }

        bool ValidTunnel(CaveTunnel tunnel, bool fromMouth, out int open)
        {
            open = fromMouth ? -1 : 0;
            float along = 0f;
            float openAlong = fromMouth ? -1f : -100f;
            Vector3[] points = tunnel.points;
            for (int i = 0; i < points.Length; i++)
            {
                if (i > 0) along += Vector2.Distance(Flat(points[i - 1]), Flat(points[i]));
                Vector3 point = points[i];
                float halfWidth = tunnel.halfWidths[i];
                float height = tunnel.heights[i];
                var flat = new Vector2(point.x, point.z);
                if (!Clear(flat, halfWidth + 3f)) return false;
                float surface = heightAt(point.x, point.z);
                if (fromMouth && openAlong < 0f)
                {
                    if (along >= trenchLength - 0.5f && surface - point.y >= height + 0.4f)
                    {
                        openAlong = along;
                        open = i;
                    }
                    else if (along > trenchLength + openingSearch)
                    {
                        return false;
                    }
                    continue;
                }
                if (along < openAlong + 5f) continue;
                if (surface - (point.y + height) < coverAbove - relax) return false;
                Vector2 side = Perpendicular(tunnel.Direction(i));
                float reach = halfWidth + 3.5f;
                float need = point.y + height * 0.6f + 1.4f - relax;
                if (heightAt(point.x + side.x * reach, point.z + side.y * reach) < need) return false;
                if (heightAt(point.x - side.x * reach, point.z - side.y * reach) < need) return false;
            }
            return !fromMouth || openAlong >= 0f;
        }

        bool ValidChamber(CaveChamber chamber)
        {
            var center = new Vector2(chamber.center.x, chamber.center.z);
            if (!Clear(center, chamber.reach + 2f)) return false;
            float floor = chamber.center.y;
            if (heightAt(center.x, center.y) - (floor + chamber.height) < chamberCover - relax) return false;
            for (int k = 0; k < 12; k++)
            {
                float angle = k * Mathf.PI / 6f;
                float wall = chamber.RadiusAt(angle);
                var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                Vector2 inner = center + direction * wall * 0.7f;
                if (heightAt(inner.x, inner.y) - (floor + chamber.height * 0.85f) < chamberCover - 1f - relax) return false;
                Vector2 outer = center + direction * (wall + 3.5f);
                if (heightAt(outer.x, outer.y) - (floor + chamber.height * chamber.spring + 1.5f) < 2f - relax) return false;
            }
            return true;
        }

        CaveMouth MouthOf(CaveTunnel tunnel, int open, int tunnelIndex)
        {
            Vector3 point = tunnel.points[open];
            Vector2 direction = tunnel.Direction(open);
            return new CaveMouth { position = point, trench = tunnel.points[0], outward = -direction, approach = settings.generation >= 2 ? -tunnel.Direction(0) : -direction, halfWidth = tunnel.halfWidths[open], height = tunnel.heights[open], tunnel = tunnelIndex };
        }

        bool Clear(Vector2 point, float radius)
        {
            if (point.magnitude > settings.islandRadius * 0.88f - radius) return false;
            if (settings.hasArena && Vector2.Distance(point, settings.arena) < arenaClearance + radius) return false;
            for (int i = 0; i < keepOuts.Count; i++)
            {
                Vector3 keep = keepOuts[i];
                float dx = point.x - keep.x;
                float dz = point.y - keep.y;
                float limit = keep.z + radius;
                if (dx * dx + dz * dz < limit * limit) return false;
            }
            for (int i = 0; i < roadLines.Count; i++)
            {
                Vector4 line = roadLines[i];
                if (SegmentDistance(point, new Vector2(line.x, line.y), new Vector2(line.z, line.w)) < roadReach[i] + radius) return false;
            }
            for (int i = 0; i < discs.Count; i++)
            {
                if (i >= ignoreFrom && i < ignoreTo) continue;
                Vector3 disc = discs[i];
                float dx = point.x - disc.x;
                float dz = point.y - disc.y;
                float limit = disc.z + radius + caveGap;
                if (dx * dx + dz * dz < limit * limit) return false;
            }
            if (shape.pondCount > 0 && shape.InPond(point.x, point.y, radius + 6f)) return false;
            float coast = radius + 14f;
            for (int k = 0; k < 8; k++)
            {
                float angle = k * Mathf.PI * 0.25f;
                if (heightAt(point.x + Mathf.Cos(angle) * coast, point.y + Mathf.Sin(angle) * coast) < settings.seaLevel + 0.6f) return false;
            }
            return true;
        }

        bool Crowded(Vector2 mouth)
        {
            float limit = mouthSpacing * (1f - relax * 0.22f);
            for (int i = 0; i < mouthPoints.Count; i++)
            {
                if (Vector2.Distance(mouthPoints[i], mouth) < limit) return true;
            }
            return false;
        }

        void Register(CaveLayout layout)
        {
            registered.Add(discs.Count);
            for (int i = 0; i < layout.tunnels.Count; i++)
            {
                CaveTunnel tunnel = layout.tunnels[i];
                for (int k = 0; k < tunnel.points.Length; k += 3) discs.Add(new Vector3(tunnel.points[k].x, tunnel.points[k].z, tunnel.halfWidths[k] + 2f));
            }
            for (int i = 0; i < layout.chambers.Count; i++)
            {
                CaveChamber chamber = layout.chambers[i];
                discs.Add(new Vector3(chamber.center.x, chamber.center.z, chamber.reach));
            }
            for (int i = 0; i < layout.mouths.Count; i++) mouthPoints.Add(Flat(layout.mouths[i].position));
        }

        static float SegmentDistance(Vector2 point, Vector2 a, Vector2 b)
        {
            Vector2 segment = b - a;
            float lengthSquared = segment.sqrMagnitude;
            float t = lengthSquared > 0.0001f ? Mathf.Clamp01(Vector2.Dot(point - a, segment) / lengthSquared) : 0f;
            return Vector2.Distance(point, a + segment * t);
        }

        static Vector2 CatmullRom(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
        {
            float t2 = t * t;
            float t3 = t2 * t;
            return 0.5f * (2f * p1 + (p2 - p0) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (3f * p1 - p0 - 3f * p2 + p3) * t3);
        }

        static Vector2 Rotate(Vector2 direction, float angle)
        {
            float cos = Mathf.Cos(angle);
            float sin = Mathf.Sin(angle);
            return new Vector2(direction.x * cos - direction.y * sin, direction.x * sin + direction.y * cos);
        }

        static Vector2 Perpendicular(Vector2 direction) => new Vector2(-direction.y, direction.x);

        static Vector2 Flat(Vector3 point) => new Vector2(point.x, point.z);

        static float Range(System.Random random, float min, float max) => min + (float)random.NextDouble() * (max - min);
    }
}
