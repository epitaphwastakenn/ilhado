using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class SoundSpace
    {
        public struct Heard
        {
            public Vector3 position;
            public float distance;
            public float gain;
            public float cutoff;
            public float wet;
            public bool direct;
            public float freeGain;
            public float freeCutoff;
        }

        const float openCutoff = 22000f;
        const float sourceLift = 0.6f;
        const float clearReach = 1.5f;
        const float sourceSkin = 1.3f;
        const float sideStep = 1.6f;
        const float thickWall = 3.5f;
        const float mouthBlend = 6f;
        const float windingScale = 1.2f;
        const float turnReach = 9f;
        const float bendScale = 1.35f;
        const float crossCaveRange = 100f;
        const float carryRange = 120f;
        const float shelterSeconds = 1f;
        const float shelterCutoff = 480f;
        const float shelterAmbience = 0.22f;
        const float shelterGain = 0.4f;
        const float shelterLull = 0.5f;
        const float gapSeal = 0.35f;
        const float deepSeal = 0.92f;
        const float vastWet = 0.24f;
        const float vastFarWet = 0.85f;
        const float vastReach = 130f;

        static int earFrame = -1;
        static bool earKnown;
        static float echoUntil;
        static SecretDoor chamber;

        public static Vector3 ear { get; private set; }
        public static int earCave { get; private set; } = -1;
        public static float earDepth { get; private set; }
        public static float earWet { get; private set; }
        public static float roomWet { get; private set; }
        public static float vast { get; private set; }
        public static float hall { get; private set; }
        public static bool distantEcho => Time.unscaledTime < echoUntil;
        public static int rayCount { get; private set; }
        public static float shelter { get; private set; }
        public static float shelterCeiling { get; private set; } = openCutoff;
        public static float lull => Mathf.Lerp(1f, shelterLull, shelter);
        internal static bool sheltering { get; set; } = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            earFrame = -1;
            earKnown = false;
            echoUntil = 0f;
            ear = Vector3.zero;
            earCave = -1;
            earDepth = 0f;
            earWet = 0f;
            roomWet = 0f;
            vast = 0f;
            hall = 0f;
            rayCount = 0;
            chamber = null;
            shelter = 0f;
            shelterCeiling = openCutoff;
            sheltering = true;
        }

        public static bool Listen()
        {
            if (earFrame == Time.frameCount) return earKnown;
            earFrame = Time.frameCount;
            Vector3 position = Vector3.zero;
            earKnown = GunAudio.instance != null && GunAudio.instance.TryListener(out position);
            if (!earKnown)
            {
                Enclose(null, 0f);
                return false;
            }
            ear = position;
            SecretDoor room = sheltering ? RoomOf(position) : null;
            Enclose(room, room == null ? 0f : Mathf.Lerp(1f, Mathf.Lerp(gapSeal, deepSeal, room.Depth(position)), Mathf.SmoothStep(0f, 1f, room.openness)));
            earCave = CaveOf(position, out float depth);
            earDepth = depth;
            DayNightCycle cycle = Game.dayNight;
            float inside = cycle != null ? cycle.indoor : 0f;
            bool hollow = CavernSound.here && earCave < 0;
            vast = hollow ? 1f - inside : 0f;
            hall = hollow ? inside * CavernSound.castle : 0f;
            roomWet = hollow ? Mathf.Lerp(vastWet, 0.28f + 0.16f * CavernSound.castle, inside) : inside * 0.28f;
            earWet = earCave >= 0 ? Mathf.Lerp(0.25f, 0.85f, depth / 14f) : roomWet;
            return true;
        }

        static SecretDoor RoomOf(Vector3 point)
        {
            SecretVault vault = SecretVault.instance;
            if (vault == null) return null;
            IReadOnlyList<SecretDoor> doors = vault.doorList;
            for (int i = 0; i < doors.Count; i++) if (doors[i] != null && doors[i].IsInside(point)) return doors[i];
            return null;
        }

        static void Enclose(SecretDoor room, float goal)
        {
            if (room != null) chamber = room;
            float next = Mathf.MoveTowards(shelter, goal, Time.deltaTime / shelterSeconds);
            if (next <= 0f) chamber = null;
            if (next == shelter) return;
            shelter = next;
            shelterCeiling = openCutoff * Mathf.Pow(shelterCutoff / openCutoff, next);
        }

        public static float Hush(float already) => Mathf.Lerp(1f, shelterAmbience / Mathf.Max(already, shelterAmbience), shelter) * EarVeil.ambience;

        public static float Veil(Vector3 source) => shelter <= 0f || chamber == null || chamber.Owns(source) ? 1f : Mathf.Lerp(1f, shelterGain, shelter);

        public static void Shelter(Vector3 source, ref Heard heard)
        {
            float veil = Veil(source);
            heard.gain = heard.freeGain * veil;
            heard.cutoff = veil < 1f ? Mathf.Min(heard.freeCutoff, shelterCeiling) : heard.freeCutoff;
        }

        public static bool Resolve(Vector3 source, float range, out Heard heard) => Resolve(source, range, range >= carryRange, out heard);

        public static bool Carries(float range) => range >= carryRange;

        public static bool Resolve(Vector3 source, float range, bool carries, out Heard heard)
        {
            bool audible = Trace(source, range, carries, out heard);
            heard.freeGain = heard.gain;
            heard.freeCutoff = heard.cutoff;
            if (audible) Shelter(source, ref heard);
            return audible;
        }

        static bool Trace(Vector3 source, float range, bool carries, out Heard heard)
        {
            heard = new Heard { position = source, gain = 1f, cutoff = openCutoff, direct = true };
            if (!Listen()) return true;
            heard.distance = Vector3.Distance(ear, source);
            if (heard.distance >= range) return false;
            Vector3 point = source + Vector3.up * sourceLift;
            int sourceCave = CaveOf(point, out float sourceDepth);
            if (sourceCave < 0 && earCave < 0)
            {
                Block(point, carries, ref heard);
                heard.wet = vast > 0f ? Mathf.Lerp(roomWet, vastFarWet, vast * heard.distance / vastReach) : roomWet;
                return true;
            }
            if (sourceCave == earCave)
            {
                heard.wet = Mathf.Max(earWet, Mathf.Lerp(0.25f, 0.85f, sourceDepth / 14f));
                if (Clear(ear, point, heard.distance)) return true;
                heard.distance *= bendScale;
                heard.gain = 0.75f;
                heard.cutoff = 2600f;
                Aim(source, ref heard);
                return heard.distance < range;
            }
            if (sourceCave >= 0 && earCave >= 0) return Across(source, sourceCave, sourceDepth, range, ref heard);
            bool outside = earCave < 0;
            CaveLayout cave = Game.terrain.caves[outside ? sourceCave : earCave];
            float depth = outside ? sourceDepth : earDepth;
            if (!Through(cave, outside ? ear : source, outside ? source : ear, out Vector3 mouth, out Vector3 lead, out float inner, out float outer)) return false;
            float share = Mathf.SmoothStep(0f, 1f, depth / mouthBlend);
            float straight = heard.distance;
            Heard open = heard;
            if (share < 0.999f) Block(point, carries, ref open);
            bool sealedMouth = Sealed(cave, mouth);
            float path = outer + inner;
            heard.distance = Mathf.Lerp(straight, Mathf.Max(straight, path), share);
            if (heard.distance >= range) return false;
            float muffled = Mathf.Lerp(7000f, carries ? 1300f : 950f, Mathf.Clamp01(inner / 45f));
            if (outside) muffled = Mathf.Lerp(12000f, muffled, outer / 10f);
            heard.cutoff = Mathf.Lerp(open.cutoff, muffled, share);
            heard.gain = Mathf.Lerp(open.gain, 0.95f, share);
            if (sealedMouth)
            {
                heard.gain *= Mathf.Lerp(1f, 0.45f, share);
                heard.cutoff = Mathf.Lerp(heard.cutoff, Mathf.Min(heard.cutoff, 900f), share);
            }
            heard.wet = outside ? Mathf.Lerp(0.1f, 0.95f, depth / 14f) : earWet * 0.7f;
            if (outside && heard.wet > 0.2f) echoUntil = Time.unscaledTime + 4f;
            Aim(Vector3.Lerp(source, outside ? mouth : lead, share), ref heard);
            return true;
        }

        static bool Across(Vector3 source, int sourceCave, float sourceDepth, float range, ref Heard heard)
        {
            if (range < crossCaveRange) return false;
            IReadOnlyList<CaveLayout> caves = Game.terrain.caves;
            if (!Through(caves[earCave], source, ear, out Vector3 near, out Vector3 lead, out float inner, out float _)) return false;
            if (!Through(caves[sourceCave], near, source, out Vector3 _, out Vector3 _, out float deep, out float between)) return false;
            heard.distance = Mathf.Max(heard.distance, inner + between + deep);
            if (heard.distance >= range) return false;
            heard.gain = 0.6f;
            heard.cutoff = 650f;
            heard.wet = Mathf.Max(earWet, Mathf.Clamp01(sourceDepth / 14f));
            Aim(lead, ref heard);
            return true;
        }

        static bool Through(CaveLayout cave, Vector3 outsider, Vector3 insider, out Vector3 mouth, out Vector3 lead, out float inner, out float outer)
        {
            float best = float.MaxValue;
            mouth = lead = Vector3.zero;
            inner = outer = 0f;
            List<CaveMouth> mouths = cave.mouths;
            for (int i = 0; i < mouths.Count; i++)
            {
                Vector3 gate = mouths[i].position + Vector3.up * (mouths[i].height * 0.45f);
                float outerPart = Vector3.Distance(outsider, gate);
                float innerPart = Walk(cave, mouths[i], insider, gate, out Vector3 turn);
                float path = outerPart + innerPart;
                if (path >= best) continue;
                best = path;
                mouth = gate;
                lead = turn;
                inner = innerPart;
                outer = outerPart;
            }
            return best < float.MaxValue;
        }

        static float Walk(CaveLayout cave, CaveMouth mouth, Vector3 point, Vector3 gate, out Vector3 turn)
        {
            turn = gate;
            float straight = Vector3.Distance(point, gate);
            if (straight < turnReach || mouth.tunnel < 0 || mouth.tunnel >= cave.tunnels.Count) return straight * windingScale;
            Vector3[] points = cave.tunnels[mouth.tunnel].points;
            int nearest = 0;
            int end = 0;
            float gap = float.MaxValue;
            float endGap = float.MaxValue;
            for (int i = 0; i < points.Length; i++)
            {
                float distance = (points[i] - point).sqrMagnitude;
                if (distance < gap)
                {
                    gap = distance;
                    nearest = i;
                }
                distance = (points[i] - mouth.position).sqrMagnitude;
                if (distance >= endGap) continue;
                endGap = distance;
                end = i;
            }
            int step = end < nearest ? -1 : 1;
            float length = Mathf.Sqrt(gap);
            bool turned = false;
            for (int i = nearest; i != end; i += step)
            {
                length += Vector3.Distance(points[i], points[i + step]);
                if (turned || Vector3.Distance(points[i + step], point) < turnReach) continue;
                turned = true;
                turn = points[i + step] + Vector3.up * 1.5f;
            }
            return Mathf.Max(straight, length);
        }

        static bool Sealed(CaveLayout cave, Vector3 gate)
        {
            for (int i = 0; i < cave.mouths.Count; i++)
            {
                CaveMouth mouth = cave.mouths[i];
                if (Mathf.Abs(mouth.position.x - gate.x) > 0.1f || Mathf.Abs(mouth.position.z - gate.z) > 0.1f) continue;
                var outward = new Vector3(mouth.outward.x, 0f, mouth.outward.y);
                rayCount++;
                return Physics.Linecast(gate + outward * 5f, gate - outward * 7f, Layers.structureMask, QueryTriggerInteraction.Ignore);
            }
            return false;
        }

        static void Aim(Vector3 target, ref Heard heard)
        {
            Vector3 toward = target - ear;
            float length = toward.magnitude;
            heard.position = length > 0.05f ? ear + toward * (heard.distance / length) : ear + Vector3.forward * heard.distance;
            heard.direct = false;
        }

        static void Block(Vector3 point, bool carries, ref Heard heard)
        {
            if (heard.distance < clearReach || Clear(ear, point, heard.distance)) return;
            Vector3 side = Vector3.Cross(Vector3.up, point - ear);
            side = side.sqrMagnitude > 0.01f ? side.normalized * sideStep : Vector3.right * sideStep;
            int open = 0;
            if (Clear(ear, point + side, heard.distance)) open++;
            if (Clear(ear, point - side, heard.distance)) open++;
            float gain;
            float cutoff;
            if (open == 2)
            {
                gain = 0.92f;
                cutoff = 9000f;
            }
            else if (open == 1)
            {
                gain = 0.72f;
                cutoff = 3800f;
            }
            else
            {
                bool thick = Thickness(point, heard.distance) > thickWall;
                gain = thick ? 0.3f : 0.48f;
                cutoff = thick ? 620f : 1150f;
            }
            if (carries)
            {
                gain = Mathf.Sqrt(gain);
                cutoff *= 2f;
            }
            heard.gain *= gain;
            heard.cutoff = Mathf.Min(heard.cutoff, cutoff);
        }

        static float Thickness(Vector3 point, float distance)
        {
            Vector3 along = (point - ear).normalized;
            rayCount += 2;
            float front = Physics.Raycast(ear, along, out RaycastHit near, distance, Layers.groundMask, QueryTriggerInteraction.Ignore) ? near.distance : 0f;
            float back = Physics.Raycast(point, -along, out RaycastHit far, distance, Layers.groundMask, QueryTriggerInteraction.Ignore) ? far.distance : 0f;
            return Mathf.Max(0f, distance - front - back);
        }

        static bool Clear(Vector3 from, Vector3 to, float distance)
        {
            rayCount++;
            return !Physics.Linecast(from, to, out RaycastHit hit, Layers.groundMask, QueryTriggerInteraction.Ignore) || hit.distance > distance - sourceSkin;
        }

        static int CaveOf(Vector3 point, out float depth)
        {
            depth = 0f;
            if (!Game.worldReady || Game.terrain == null || Game.terrain.caves.Count == 0) return -1;
            int index = Game.terrain.CaveIndexAt(point);
            if (index >= 0) depth = Mathf.Max(0f, Game.terrain.caves[index].Depth(point.x, point.z));
            return index;
        }
    }
}
