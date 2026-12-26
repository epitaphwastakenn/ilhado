using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public struct CavernSite
    {
        public string id;
        public Vector2 center;
        public float radius;
        public float level;
        public float yaw;
    }

    public struct CavernDraft
    {
        public Vector2 center;
        public float radius;
        public float top;
    }

    public struct CavernSpot
    {
        public string id;
        public Vector2 center;
        public float radius;
        public float level;
    }

    public sealed partial class TerrainShape
    {
        sealed class Mesa
        {
            public Vector2 center;
            public float radius;
            public float level;
            public float rough;
            public float phase;
            public bool sheer;
        }

        sealed class Trail
        {
            public Spine spine;
            public float[] levels;
        }

        struct Pad
        {
            public Vector2 center;
            public float reach;
            public float level;
            public bool cut;
        }

        const float lakeReach = 152f;
        const float bayReach = 92f;
        const float isletReach = 34f;
        const float lakeLimit = 400f;
        const float plainLevel = 4.6f;
        const float trailHalf = 8f;
        const float wallStart = 592f;
        const float wallRise = 46f;
        const float wallReach = 64f;
        const float chasmHalf = 19.5f;
        const float chasmFloor = 6f;
        const float bridgeCalm = 64f;
        const float pierGap = 13.8f;
        const float chasmStraight = 80f;
        const float sitePad = 7f;
        const float warpReach = 14f;
        const float mesaBend = 19f;
        const float mesaChip = 5.5f;
        const float strataHeight = 7.5f;
        const float strataDepth = 0.82f;
        const float anchorStep = 3.5f;
        const float anchorDrop = 16f;
        const int anchorSides = 18;

        static readonly CavernSite[] noSites = new CavernSite[0];

        readonly List<CavernSite> caverns = new List<CavernSite>();
        readonly List<float[]> cavernGates = new List<float[]>();
        readonly List<CavernDraft> drafts = new List<CavernDraft>();
        readonly List<Vector2[]> streams = new List<Vector2[]>();
        readonly List<Mesa> mesas = new List<Mesa>();
        readonly List<Trail> trails = new List<Trail>();
        readonly List<Spine> streamBeds = new List<Spine>();
        readonly List<Pad> pads = new List<Pad>();
        Trail chasm;
        Trail causeway;
        CavernSite sunken;
        float planTurn;
        bool planMirror;
        Vector2 bay;
        Vector2 geodeHeart;
        Vector2 fungusHeart;
        Vector2 nadirHeart;
        Vector2 castleHeart;
        Vector2 bridgeHeart;
        Vector2 chasmWay;

        public IReadOnlyList<CavernSite> cavernSites => caverns;
        public IReadOnlyList<CavernDraft> cavernDrafts => drafts;
        public IReadOnlyList<Vector2[]> cavernStreams => streams;
        public Vector2[] cavernChasm => chasm != null ? chasm.spine.points : new Vector2[0];
        public bool cavernMirrored => planMirror;
        public float cavernTurn => planTurn;

        public bool TryCavernSite(string id, out CavernSite site)
        {
            for (int i = 0; i < caverns.Count; i++)
            {
                if (caverns[i].id != id) continue;
                site = caverns[i];
                return true;
            }
            site = default;
            return false;
        }

        public float[] CavernGates(string id)
        {
            for (int i = 0; i < caverns.Count; i++)
            {
                if (caverns[i].id == id) return cavernGates[i];
            }
            return null;
        }

        public bool InChasm(float x, float z, float margin) => chasm != null && chasm.spine.Closest(x, z, chasmHalf + margin + 6f, out float distance, out _, out _) && distance < chasmHalf + margin;

        public Vector2 PlanToWorld(float angle, float distance)
        {
            float radians = angle * Mathf.Deg2Rad;
            return PlacePlan(new Vector2(Mathf.Sin(radians) * distance, Mathf.Cos(radians) * distance));
        }

        Vector2 PlacePlan(Vector2 point)
        {
            float fade = Mathf.Clamp01((point.magnitude - 120f) / 140f);
            point.x += noise.Sample(point.x * 0.0017f + warpOffset.x, point.y * 0.0017f + warpOffset.y) * warpReach * 1.6f * fade;
            point.y += noise.Sample(point.x * 0.0017f + warpOffset.y + 57f, point.y * 0.0017f + warpOffset.x + 23f) * warpReach * 1.6f * fade;
            if (planMirror) point.x = -point.x;
            float turn = planTurn * Mathf.Deg2Rad;
            float cos = Mathf.Cos(turn);
            float sin = Mathf.Sin(turn);
            return new Vector2(point.x * cos + point.y * sin, point.y * cos - point.x * sin);
        }

        float PlaceLevel(Vector2 plan, float level)
        {
            float sway = noise.Sample(plan.x * 0.0021f + baseOffset.x, plan.y * 0.0021f + baseOffset.y) * 3.4f;
            float loose = Mathf.Clamp01((Vector2.Distance(plan, Plan(100f, 440f)) - 72f) / 90f);
            return level + Mathf.Clamp(sway, -3f, 3f) * Mathf.Clamp01((level - 6f) / 16f) * loose;
        }

        static Vector2 Plan(float angle, float distance) => new Vector2(Mathf.Sin(angle * Mathf.Deg2Rad), Mathf.Cos(angle * Mathf.Deg2Rad)) * distance;

        void SetupCavern(System.Random random)
        {
            beachHeight = 1.3f;
            seabedDepth = 14f;
            roughness = 1.7f;
            planTurn = Range(random, 0f, 360f);
            planMirror = random.NextDouble() < 0.5;
            bay = PlacePlan(Plan(225f, 232f));
            CavernMesas();
            CavernTrails();
            CavernStreams();
            CavernPlaces();
            SettleStreams();
            CavernPonds();
        }

        void CavernAnchors()
        {
            for (int i = 0; i < mesas.Count; i++)
            {
                Mesa mesa = mesas[i];
                if (mesa.level < 21f) continue;
                for (int k = 0; k < anchorSides; k++)
                {
                    Vector2 direction = Polar(k * Mathf.PI * 2f / anchorSides + mesa.phase, 1f);
                    float before = float.MaxValue;
                    for (float reach = mesa.radius * 0.7f; reach < mesa.radius + 66f; reach += anchorStep)
                    {
                        Vector2 foot = mesa.center + direction * reach;
                        if (foot.magnitude > wallStart - 70f) break;
                        float ground = Sample(foot.x, foot.y);
                        bool level = before - ground < 1f;
                        before = ground;
                        if (!level || mesa.level + seaLevel - ground < anchorDrop || NearStream(foot.x, foot.y, 34f)) continue;
                        AddAnchor(foot, -direction, mesa.level, reach);
                        break;
                    }
                }
            }
        }

        void Raise(float angle, float distance, float radius, float level, float rough = 1f, bool sheer = false)
        {
            Vector2 plan = Plan(angle, distance);
            mesas.Add(new Mesa { center = PlacePlan(plan), radius = radius, level = PlaceLevel(plan, level), rough = rough, phase = mesas.Count * 17.3f + 5f, sheer = sheer });
        }

        void CavernMesas()
        {
            Raise(0f, 440f, 98f, 92f, 0f, true);
            Raise(58f, 338f, 52f, 34f);
            Raise(55f, 420f, 60f, 46f);
            Raise(52f, 505f, 62f, 58f);
            Raise(90f, 452f, 62f, 48f, 0.6f, true);
            Raise(110f, 452f, 62f, 48f, 0.6f, true);
            Raise(100f, 335f, 52f, 27f);
            Raise(145f, 430f, 116f, 20f, 0.6f);
            Raise(142f, 296f, 36f, 11f);
            Raise(124f, 505f, 42f, 37f);
            Raise(166f, 505f, 46f, 34f);
            Raise(185f, 450f, 78f, 38f, 0.4f);
            Raise(190f, 335f, 46f, 18f);
            Raise(213f, 490f, 70f, 47f);
            Raise(238f, 470f, 58f, 33f);
            Raise(268f, 325f, 84f, 8f, 1.2f);
            Raise(273f, 455f, 90f, 15f, 1.4f);
            Raise(291f, 412f, 46f, 17f, 0.3f);
            Raise(297f, 512f, 50f, 28f);
            Raise(318f, 380f, 98f, 30f, 0.4f);
            Raise(322f, 525f, 54f, 44f);
            Raise(340f, 485f, 42f, 63f);
            Raise(3f, 578f, 60f, 84f);
            Raise(27f, 512f, 52f, 72f);
            Raise(351f, 318f, 30f, 42f);
            Raise(9f, 316f, 38f, 60f);
            Raise(29f, 318f, 40f, 44f);
            Raise(336f, 292f, 28f, 17f);
            Raise(78f, 255f, 58f, 12f, 0.2f);
            Raise(165f, 268f, 40f, 8f);
            Raise(126f, 338f, 34f, 15f);
            Raise(250f, 262f, 40f, 6f);
        }

        void Climb(params float[] values)
        {
            var controls = new List<Vector2>();
            var levels = new List<float>();
            for (int i = 0; i + 2 < values.Length; i += 3)
            {
                var plan = new Vector2(values[i], values[i + 1]);
                controls.Add(PlacePlan(plan));
                levels.Add(PlaceLevel(plan, values[i + 2]));
            }
            trails.Add(Lay(controls, levels, 4f));
        }

        static Trail Lay(List<Vector2> controls, List<float> levels, float spacing)
        {
            var heights = new List<float>();
            for (int i = 0; i < controls.Count - 1; i++)
            {
                int steps = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(controls[i], controls[i + 1]) / spacing));
                for (int s = 0; s < steps; s++) heights.Add(Mathf.Lerp(levels[i], levels[i + 1], s / (float)steps));
            }
            heights.Add(levels[levels.Count - 1]);
            float[] smooth = heights.ToArray();
            for (int pass = 0; pass < 6; pass++)
            {
                float previous = smooth[0];
                for (int i = 1; i < smooth.Length - 1; i++)
                {
                    float now = smooth[i];
                    smooth[i] = previous * 0.25f + now * 0.5f + smooth[i + 1] * 0.25f;
                    previous = now;
                }
            }
            return new Trail { spine = new Spine(controls, spacing), levels = smooth };
        }

        void CavernTrails()
        {
            Climb(-206f, 351f, 30f, -180f, 350f, 32.8f, -150f, 334f, 36.6f, -118f, 311f, 41f, -80f, 294f, 45.6f, -40f, 285f, 50f, 20f, 285f, 56.2f, 75f, 289f, 61.6f, 115f, 291f, 65f, 148f, 299f, 67.4f, 168f, 315f, 68.6f, 173f, 339f, 69.2f);
            Climb(0f, 357f, 92f, 0f, 344f, 91f, 7f, 332f, 89.4f, 27f, 329f, 87f, 60f, 336f, 83f, 100f, 345f, 78f, 138f, 345f, 73.6f, 173f, 340f, 69.2f, 205f, 335f, 65.2f, 238f, 320f, 60.8f, 268f, 300f, 56.2f, 300f, 276f, 51f, 332f, 254f, 46.6f, 366f, 224f, 46.5f, 386f, 170f, 47f, 397f, 120f, 47.5f, 408f, 72f, 48f, 430f, 26f, 48f, 442f, -4f, 48f, 444f, -13f, 48f);
            Climb(422f, -139f, 48f, 418f, -166f, 45.6f, 427f, -204f, 41f, 431f, -236f, 37.1f, 418f, -262f, 33.6f, 390f, -274f, 30f, 358f, -271f, 26.2f, 334f, -260f, 23.2f, 318f, -264f, 21f, 308f, -277f, 20f);
            Climb(334f, -260f, 23.2f, 306f, -240f, 20f, 280f, -232f, 17.5f, 235f, -232f, 15.5f, 180f, -250f, 15f, 130f, -290f, 18f, 85f, -330f, 24f, 50f, -365f, 30f, 25f, -393f, 35f, 12f, -405f, 37.5f, 8f, -409f, 38f);
            Climb(180f, -250f, 15f, 150f, -238f, 12f, 112f, -222f, 8f, 70f, -212f, 5.4f, 20f, -210f, 5f);
            Climb(85f, -330f, 24f, 50f, -330f, 22f, 4f, -332f, 18f, -50f, -326f, 13.5f, -104f, -312f, 10f, -150f, -294f, 7f, -200f, -284f, 6f, -244f, -268f, 5.6f);
            Climb(-104f, -312f, 10f, -146f, -326f, 15f, -190f, -340f, 20.5f, -236f, -342f, 26f, -286f, -330f, 31f, -330f, -306f, 33f, -372f, -276f, 33f);
            Climb(-244f, -268f, 5.6f, -274f, -236f, 6f, -294f, -186f, 7.2f, -303f, -130f, 8f, -306f, -80f, 8f, -310f, 0f, 8.4f, -318f, 58f, 11.4f, -326f, 108f, 16.8f, -330f, 150f, 21.6f, -321f, 188f, 26f, -308f, 206f, 28.8f, -302f, 213f, 30f);
            Climb(-326f, 108f, 16.8f, -340f, 117f, 17f, -358f, 130f, 17f, -368f, 137f, 17f);
            Climb(190f, 60f, 5f, 197f, 100f, 9f, 198f, 140f, 14f, 206f, 178f, 19f, 222f, 204f, 23f, 240f, 214f, 26f, 256f, 206f, 29f, 266f, 190f, 32f, 278f, 178f, 34f);
            Climb(278f, 178f, 34f, 300f, 158f, 34.5f, 326f, 148f, 37f, 352f, 152f, 40.5f, 372f, 160f, 43.8f, 388f, 164f, 47f);
            Climb(-200f, -284f, 6f, -150f, -278f, 5.4f, -100f, -266f, 5f, -44f, -232f, 4.8f, 20f, -212f, 5f);
            Climb(-187f, -187f, 3f, -214f, -214f, 3f, -232f, -232f, 3.2f, -240f, -250f, 4.4f, -244f, -268f, 5.6f);
            causeway = trails[trails.Count - 1];
            trails.Remove(causeway);
            Vector2 along = (Plan(101.4f, 350f) - Plan(98.6f, 540f)).normalized * chasmStraight;
            chasmWay = (PlacePlan(Plan(100f, 440f) + along) - PlacePlan(Plan(100f, 440f) - along)).normalized;
            var controls = new List<Vector2> { PlacePlan(Plan(100f, 640f)) };
            var floors = new List<float> { 7f };
            AddStraight(controls, 16);
            for (int i = 1; i < controls.Count; i++) floors.Add(chasmFloor);
            controls.Add(PlacePlan(Plan(99f, 285f)));
            floors.Add(4.8f);
            controls.Add(PlacePlan(Plan(98f, 236f)));
            floors.Add(4.4f);
            chasm = Lay(controls, floors, 5f);
        }

        void AddStraight(List<Vector2> controls, int steps)
        {
            Vector2 middle = PlacePlan(Plan(100f, 440f));
            for (int i = 0; i <= steps; i++) controls.Add(middle + chasmWay * Mathf.Lerp(-chasmStraight, chasmStraight, i / (float)steps));
        }

        void Flow(params float[] values)
        {
            var controls = new List<Vector2>();
            for (int i = 0; i + 1 < values.Length; i += 2) controls.Add(PlacePlan(new Vector2(values[i], values[i + 1])));
            Flow(controls);
        }

        void Flow(List<Vector2> controls)
        {
            var bed = new Spine(controls, 5f);
            streamBeds.Add(bed);
            streams.Add(bed.points);
        }

        void CavernStreams()
        {
            var gorge = new List<Vector2> { PlacePlan(Plan(99f, 610f)) };
            AddStraight(gorge, 16);
            Vector2 heart = PlacePlan(Plan(100f, 440f));
            var beside = new Vector2(-chasmWay.y, chasmWay.x);
            if (Vector2.Dot(beside, PlacePlan(new Vector2(444f, -13f)) - heart) < 0f) beside = -beside;
            for (int i = 1; i < gorge.Count; i++) gorge[i] += beside * (pierGap * (1f - SmoothStep01((Mathf.Abs(Vector2.Dot(gorge[i] - heart, chasmWay)) - 22f) / 30f)));
            gorge.Add(PlacePlan(Plan(99f, 285f)));
            gorge.Add(PlacePlan(Plan(97f, 210f)));
            gorge.Add(PlacePlan(Plan(95f, 104f)));
            Flow(gorge);
            Flow(-206f, 566f, -176f, 480f, -146f, 424f, -128f, 372f, -112f, 326f, -92f, 262f, -74f, 200f, -58f, 138f, -42f, 98f);
            Flow(-330f, -500f, -296f, -420f, -272f, -348f, -258f, -292f, -232f, -252f, -200f, -226f);
        }

        void Site(string id, float angle, float distance, float radius, float level, params float[] gates)
        {
            Vector2 plan = Plan(angle, distance);
            Vector2 center = PlacePlan(plan);
            var yaws = new float[gates.Length / 2];
            for (int i = 0; i < yaws.Length; i++)
            {
                Vector2 toward = PlacePlan(new Vector2(gates[i * 2], gates[i * 2 + 1])) - center;
                yaws[i] = Mathf.Atan2(toward.x, toward.y) * Mathf.Rad2Deg;
            }
            float inward = distance > 1f ? Mathf.Atan2(-center.x, -center.y) * Mathf.Rad2Deg : planTurn;
            caverns.Add(new CavernSite { id = id, center = center, radius = radius, level = seaLevel + PlaceLevel(plan, level), yaw = Mathf.Repeat(yaws.Length > 0 ? yaws[0] : inward, 360f) });
            cavernGates.Add(yaws);
        }

        void Straighten(int index)
        {
            CavernSite bridge = caverns[index];
            float yaw = Mathf.Atan2(-chasmWay.y, chasmWay.x) * Mathf.Rad2Deg;
            if (Mathf.Abs(Mathf.DeltaAngle(yaw, bridge.yaw)) > 90f) yaw += 180f;
            bridge.yaw = Mathf.Repeat(yaw, 360f);
            caverns[index] = bridge;
            cavernGates[index][0] = yaw;
            cavernGates[index][1] = yaw + 180f;
        }

        void Lift(float angle, float distance, float radius, float top)
        {
            Vector2 plan = Plan(angle, distance);
            drafts.Add(new CavernDraft { center = PlacePlan(plan), radius = radius, top = seaLevel + PlaceLevel(plan, top) });
        }

        void CavernPlaces()
        {
            Site("veu", 0f, 0f, 150f, 0f);
            Site("cidadela", 0f, 440f, 80f, 92f, 0f, 357f);
            Site("geodo", 55f, 430f, 120f, 46f);
            Site("ponte", 100f, 440f, 60f, 48f, 444f, -13f, 422f, -139f);
            Straighten(caverns.Count - 1);
            Site("nadir", 145f, 430f, 94f, 20f, 308f, -277f);
            Site("ferro", 185f, 450f, 60f, 38f, 8f, -409f);
            Site("afundado", 225f, 265f, 60f, 3f, -232f, -232f);
            Site("bosque", 270f, 390f, 140f, 11f);
            Site("vila", 318f, 380f, 80f, 30f, -302f, 213f, -206f, 351f);
            Site("arena", 78f, 255f, 45f, 12f);
            Site("mercador", 291f, 412f, 28f, 17f, -358f, 130f);
            for (int i = 1; i < caverns.Count; i++)
            {
                if (caverns[i].radius < 100f && caverns[i].id != "afundado") pads.Add(new Pad { center = caverns[i].center, reach = caverns[i].radius + sitePad, level = caverns[i].level - seaLevel, cut = caverns[i].id == "ponte" });
            }
            TryCavernSite("afundado", out sunken);
            TryCavernSite("geodo", out CavernSite heart);
            geodeHeart = heart.center;
            TryCavernSite("bosque", out heart);
            fungusHeart = heart.center;
            TryCavernSite("nadir", out heart);
            nadirHeart = heart.center;
            TryCavernSite("cidadela", out heart);
            castleHeart = heart.center;
            TryCavernSite("ponte", out heart);
            bridgeHeart = heart.center;
            Lift(353f, 262f, 5f, 48f);
            Lift(12f, 268f, 5f, 66f);
            Lift(330f, 268f, 4.5f, 36f);
            Lift(346f, 402f, 5f, 98f);
            Lift(49f, 276f, 4.5f, 40f);
            Lift(66f, 372f, 4.5f, 52f);
            Lift(98f, 398f, 5f, 54f);
            Lift(136f, 262f, 4.5f, 18f);
            Lift(196f, 290f, 4.5f, 24f);
            Lift(204f, 402f, 5f, 53f);
            Lift(284f, 470f, 4.5f, 34f);
        }

        void CavernPonds()
        {
            AddBasin(260f, 432f, 15f);
            AddBasin(281f, 446f, 17f);
            AddBasin(261f, 352f, 13f);
        }

        void AddBasin(float angle, float distance, float radius)
        {
            Vector2 center = PlacePlan(Plan(angle, distance));
            float land = float.MaxValue;
            for (int i = 0; i < 12; i++)
            {
                Vector2 rim = center + Polar(i * Mathf.PI / 6f, radius * 1.25f);
                land = Mathf.Min(land, Sample(rim.x, rim.y));
            }
            AddPond(new TerrainPond { center = center, radius = radius, level = Mathf.Max(seaLevel + 0.6f, land - 0.9f), frozen = false }, land);
        }

        float SampleCavern(float x, float z, ref TerrainTraits traits)
        {
            float radius = Mathf.Sqrt(x * x + z * z);
            float height = CavernLand(x, z, radius, out float rough);
            float calm = 1f;
            float pad = 0f;
            float padLevel = 0f;
            bool cut = false;
            for (int i = 0; i < pads.Count; i++)
            {
                Pad site = pads[i];
                float dx = x - site.center.x;
                float dz = z - site.center.y;
                float squared = dx * dx + dz * dz;
                if (squared >= (site.reach + 26f) * (site.reach + 26f)) continue;
                float away = (Mathf.Sqrt(squared) - site.reach) / 26f;
                calm = Mathf.Min(calm, SmoothStep01(away + noise.Sample(x * 0.03f + 17f, z * 0.03f + 83f) * 0.3f));
                if (away > 0.4f) continue;
                pad = 1f - SmoothStep01(away / 0.4f);
                padLevel = site.level;
                cut = site.cut;
            }
            height += (Undulation(x, z) + Outcrop(x, z)) * rough * calm;
            if (cut) height = Mathf.Lerp(height, padLevel, pad);
            height = CarveChasm(x, z, height, ref traits);
            height = FollowTrails(x, z, height);
            height = CarveLake(x, z, radius, height, ref traits);
            if (pad > 0f && !cut) height = Mathf.Lerp(height, padLevel, pad);
            float wall = radius > wallStart + 58f ? 1f : radius > wallStart - wallReach - 30f ? SmoothStep01((radius - wallStart - Bulge(x, z)) / 22f) : 0f;
            if (wall > 0f) height += wall * (wallRise + noise.Sample(x * 0.03f + 61f, z * 0.03f + 12f) * 6f) + Mathf.Max(0f, radius - wallStart - 22f) * 0.45f;
            traits.mountain = wall;
            if (rivers.Count > 0) height = CarveStreams(x, z, height, cut ? 0f : pad, ref traits);
            Tint(x, z, height, ref traits);
            if (pondsActive) height = ApplyPonds(x, z, height);
            return seaLevel + height;
        }

        float Bulge(float x, float z)
        {
            float sway = noise.Sample(x * 0.0066f + 9f, z * 0.0066f + 4f) + noise.Sample(x * 0.017f + 31f, z * 0.017f + 17f) * 0.35f;
            float chip = noise.Sample(x * 0.045f + 3f, z * 0.045f + 23f) * 4f;
            if (sway >= 0f) return sway * 16f + chip;
            float free = 1f;
            for (int i = 0; i < pads.Count; i++) free = Mathf.Min(free, SmoothStep01((Vector2.Distance(new Vector2(x, z), pads[i].center) - pads[i].reach - 22f) / 46f));
            for (int i = 0; i < trails.Count && free > 0f; i++)
            {
                if (trails[i].spine.Closest(x, z, 74f, out float distance, out _, out _)) free = Mathf.Min(free, SmoothStep01((distance - 26f) / 46f));
            }
            if (chasm.spine.Closest(x, z, 60f, out float gap, out _, out _)) free = Mathf.Min(free, SmoothStep01((gap - 24f) / 34f));
            return Mathf.Max(-wallReach, sway * 96f) * free + chip;
        }

        float Undulation(float x, float z) => noise.Fbm(x * 0.0095f + maskOffset.x, z * 0.0095f + maskOffset.y, 3, 0.42f, 2.3f) * 5.4f + noise.Sample(x * 0.07f + ridgeOffset.x, z * 0.07f + ridgeOffset.y) * 0.45f;

        float Outcrop(float x, float z)
        {
            float patch = SmoothStep01((noise.Sample01(x * 0.0078f + 211f, z * 0.0078f + 97f) - 0.54f) / 0.1f);
            if (patch <= 0f) return 0f;
            float knob = noise.Sample01(x * 0.031f + 61f, z * 0.031f + 149f) + noise.Sample(x * 0.09f + 13f, z * 0.09f + 41f) * 0.05f;
            return patch * SmoothStep01((knob - 0.62f) / 0.1f) * Mathf.Lerp(6f, 17f, noise.Sample01(x * 0.012f + 5f, z * 0.012f + 15f));
        }

        float CavernLand(float x, float z, float radius, out float rough)
        {
            float edge = noise.Sample(x * 0.017f + cliffOffset.x, z * 0.017f + cliffOffset.y) * 8f + noise.Sample(x * 0.052f + cliffOffset.y, z * 0.052f + cliffOffset.x) * 3.2f;
            float bentX = x + noise.Sample(x * 0.0105f + cliffOffset.x + 11f, z * 0.0105f + cliffOffset.y + 3f) * mesaBend + noise.Sample(x * 0.041f + cliffOffset.y + 7f, z * 0.041f + cliffOffset.x + 13f) * mesaChip;
            float bentZ = z + noise.Sample(x * 0.0105f + cliffOffset.y + 71f, z * 0.0105f + cliffOffset.x + 37f) * mesaBend + noise.Sample(x * 0.041f + cliffOffset.x + 29f, z * 0.041f + cliffOffset.y + 53f) * mesaChip;
            float gentle = SmoothStep01((noise.Sample01(x * 0.0058f + duneOffset.x, z * 0.0058f + duneOffset.y) - 0.43f) / 0.16f);
            float bayRim = Mathf.Abs(Vector2.Distance(new Vector2(x, z), bay) - 116f) - 20f;
            float plain = Mathf.Min(Mathf.Abs(radius - 200f) - 34f, bayRim) + edge * 0.6f;
            float least = plain;
            float nearest = float.MaxValue;
            for (int i = 0; i < mesas.Count; i++)
            {
                Mesa mesa = mesas[i];
                float away = MesaDistance(mesa, bentX, bentZ, edge);
                least = Mathf.Min(least, away);
                if (mesa.sheer) nearest = Mathf.Min(nearest, away);
            }
            gentle *= SmoothStep01((nearest - 34f) / 40f);
            float soft = Mathf.Lerp(5.4f, 23f, gentle);
            float share = Mathf.Exp((least - plain) / soft);
            float sum = share * plainLevel;
            float squares = share * plainLevel * plainLevel;
            float mass = share;
            rough = share * 0.75f;
            for (int i = 0; i < mesas.Count; i++)
            {
                Mesa mesa = mesas[i];
                float away = (MesaDistance(mesa, bentX, bentZ, edge) - least) / soft;
                if (away > 12f) continue;
                share = Mathf.Exp(-away);
                sum += share * mesa.level;
                squares += share * mesa.level * mesa.level;
                rough += share * mesa.rough;
                mass += share;
            }
            rough /= mass;
            float land = sum / mass;
            float spread = Mathf.Sqrt(Mathf.Max(0f, squares / mass - land * land));
            float ledge = SmoothStep01((spread - 3.5f) / 5f) * (1f - gentle);
            return ledge > 0.01f ? Mathf.Lerp(land, Strata(x, z, land), ledge * strataDepth) : land;
        }

        float Strata(float x, float z, float land)
        {
            float wave = noise.Sample(x * 0.019f + ridgeOffset.y, z * 0.019f + ridgeOffset.x) * 3.2f;
            float layer = (land + wave) / strataHeight;
            float floor = Mathf.Floor(layer);
            return (floor + SmoothStep01((layer - floor - 0.5f) / 0.5f)) * strataHeight - wave;
        }

        static float MesaDistance(Mesa mesa, float x, float z, float edge)
        {
            float dx = x - mesa.center.x;
            float dz = z - mesa.center.y;
            return Mathf.Sqrt(dx * dx + dz * dz) - mesa.radius + edge;
        }

        float CarveChasm(float x, float z, float height, ref TerrainTraits traits)
        {
            if (!chasm.spine.Closest(x, z, chasmHalf + 14f, out float distance, out int index, out float t)) return height;
            float wild = Mathf.Clamp01((Vector2.Distance(new Vector2(x, z), bridgeHeart) - bridgeCalm) / 30f);
            float half = chasmHalf + noise.Sample(x * 0.045f + 33f, z * 0.045f + 71f) * 3f * wild;
            float floor = Mathf.Lerp(chasmFloor, Mathf.Lerp(chasm.levels[index], chasm.levels[index + 1], t) + noise.Sample(x * 0.09f + 3f, z * 0.09f + 8f) * 0.5f, wild);
            if (height <= floor) return height;
            float keep = SmoothStep01((distance - half) / 6.5f);
            traits.canyon = 1f - keep;
            return Mathf.Lerp(floor, height, keep);
        }

        float FollowTrails(float x, float z, float height)
        {
            for (int i = 0; i < trails.Count; i++)
            {
                Trail trail = trails[i];
                if (!trail.spine.Closest(x, z, trailHalf + 18f, out float distance, out int index, out float t)) continue;
                float level = Mathf.Lerp(trail.levels[index], trail.levels[index + 1], t);
                float blend = Mathf.Clamp(5f + Mathf.Abs(height - level) * 0.3f, 5f, 17f);
                float weight = 1f - SmoothStep01((distance - trailHalf) / blend);
                height = Mathf.Lerp(height, level, weight);
            }
            return height;
        }

        float CarveLake(float x, float z, float radius, float height, ref TerrainTraits traits)
        {
            if (radius > lakeLimit) return height;
            float ragged = noise.Sample(x * 0.014f + coastOffset.x, z * 0.014f + coastOffset.y) * 9f + noise.Sample(x * 0.05f + coastOffset.y, z * 0.05f + coastOffset.x) * 2.5f;
            float cove = noise.Sample(x * 0.0082f + coastOffset.y + 19f, z * 0.0082f + coastOffset.x + 43f) * 30f + noise.Sample(x * 0.025f + coastOffset.x + 7f, z * 0.025f + coastOffset.y + 5f) * 8f;
            float lake = radius - lakeReach + ragged + cove;
            float inBay = Vector2.Distance(new Vector2(x, z), bay) - bayReach + ragged * 0.7f + Mathf.Max(-9f, cove * 0.45f);
            float shore = Mathf.Min(lake, inBay);
            if (shore > 30f) return height;
            float land = height;
            if (shore < 0f)
            {
                float deep = lake < 0f ? 13.6f * SmoothStep01(-lake / 74f) : 0f;
                float shallow = inBay < 0f ? 2.5f * SmoothStep01(-inBay / 22f) : 0f;
                land = -0.35f - Mathf.Max(deep, shallow);
                traits.valley = 1f;
            }
            else land = Mathf.Lerp(-0.35f, height, SmoothStep01(shore / 30f));
            float islet = isletReach - radius + ragged * 0.55f;
            if (islet > -20f) land = Mathf.Max(land, Mathf.Lerp(land, 3.2f + noise.Sample(x * 0.08f + 2f, z * 0.08f + 6f) * 1.4f, SmoothStep01((islet + 14f) / 18f)));
            float keep = 50f - Vector2.Distance(new Vector2(x, z), sunken.center) + ragged * 0.25f;
            if (keep > -8f) land = Mathf.Max(land, Mathf.Lerp(land, sunken.level - seaLevel, SmoothStep01((keep + 8f) / 8f)));
            if (causeway.spine.Closest(x, z, 14f, out float distance, out int index, out float t)) land = Mathf.Lerp(land, Mathf.Lerp(causeway.levels[index], causeway.levels[index + 1], t), 1f - SmoothStep01((distance - 6.5f) / 6f));
            return land;
        }

        void Tint(float x, float z, float height, ref TerrainTraits traits)
        {
            float ragged = noise.Sample(x * 0.021f + 19f, z * 0.021f + 47f) * 26f;
            traits.glacier = Closeness(geodeHeart, x, z, 126f, 50f, ragged);
            traits.dune = Closeness(fungusHeart, x, z, 150f, 60f, ragged);
            traits.volcanic = Closeness(nadirHeart, x, z, 116f, 46f, ragged) * 0.98f;
            traits.plateau = Closeness(castleHeart, x, z, 96f, 40f, ragged * 0.4f) * SmoothStep01((height - 60f) / 20f);
        }

        static float Closeness(Vector2 heart, float x, float z, float reach, float fade, float ragged)
        {
            float dx = x - heart.x;
            float dz = z - heart.y;
            float squared = dx * dx + dz * dz;
            float limit = reach + fade + 30f;
            return squared >= limit * limit ? 0f : 1f - SmoothStep01((Mathf.Sqrt(squared) + ragged - reach) / fade);
        }

        public float GeodeAt(float x, float z) => biome == Biome.Cavern ? Closeness(geodeHeart, x, z, 126f, 50f, 0f) : 0f;

        public float FungusAt(float x, float z) => biome == Biome.Cavern ? Closeness(fungusHeart, x, z, 150f, 60f, 0f) : 0f;

        public float NadirAt(float x, float z) => biome == Biome.Cavern ? Closeness(nadirHeart, x, z, 116f, 46f, 0f) : 0f;

        public float CavernDome(float x, float z)
        {
            float radius = Mathf.Sqrt(x * x + z * z);
            float dome = 224f - 44f * SmoothStep01(radius / 540f);
            dome += noise.Fbm(x * 0.0058f + maskOffset.y, z * 0.0058f + maskOffset.x, 3, 0.5f, 2.1f) * 26f;
            dome -= Mathf.Max(0f, noise.Ridged(x * 0.009f + ridgeOffset.y, z * 0.009f + ridgeOffset.x, 2) - 0.62f) * 34f;
            dome += 22f * Closeness(castleHeart, x, z, 90f, 110f, 0f);
            dome -= 26f * Closeness(fungusHeart, x, z, 60f, 130f, 0f);
            dome += 46f * Closeness(nadirHeart, x, z, 16f, 34f, 0f);
            return seaLevel + dome;
        }

        public static float CavernEdge(float radius) => SmoothStep01((radius - 546f) / 90f);
    }
}
