using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class VultoSpots
    {
        const float caveQuiet = 60f;
        const float caveStep = 0.32f;
        const float caveFull = 4.2f;
        const float caveSoft = 7f;

        readonly List<int> doors = new List<int>(64);
        readonly List<StructurePiece> built = new List<StructurePiece>(64);
        readonly List<CaveMouth> mouths = new List<CaveMouth>(16);
        readonly List<Vector3> flames = new List<Vector3>(32);
        int flameWorld = int.MinValue;
        readonly List<CaveLayout> mouthCaves = new List<CaveLayout>(16);

        IEnumerator SearchBalcony()
        {
            CollectBalconies();
            yield return null;
            refusal = doors.Count > 0 ? "sem entrada" : "sem sacada";
            for (int attempt = 0; attempt < 10 && doors.Count > 0; attempt++)
            {
                int slot = random.Next(doors.Count);
                PoiDoorway doorway = Game.pois.doorways[doors[slot]];
                doors.RemoveAt(slot);
                WorldDoor door = Game.pois.DoorAt(doorway.id);
                Vector3 outward = doorway.rotation * Vector3.forward;
                if (door == null || door.state != WorldDoors.closed || !Ground(doorway.position + outward * 0.8f, 1f, 0.6f, out RaycastHit deck) || !Fits(deck.point) || !Lonely(doorway.position, 16f, true) || Homely(doorway.position))
                {
                    tally[0]++;
                    yield return null;
                    continue;
                }
                yield return null;
                Vector3 stand = deck.point;
                Vector3 inside = doorway.position - outward * 0.7f;
                Vector3 side = Vector3.Cross(Vector3.up, outward);
                line.Clear();
                line.Add(stand);
                for (int d = 0; d < 7; d++)
                {
                    for (int s = -2; s <= 2; s++)
                    {
                        Vector3 spot = doorway.position - outward * (1.15f + d * 0.35f) + side * (s * 0.65f);
                        if (!Ground(spot, 1f, 0.6f, out RaycastHit floor) || Mathf.Abs(floor.point.y - doorway.position.y) > 0.25f || !Fits(floor.point)) continue;
                        line.Add(floor.point);
                    }
                }
                yield return null;
                if (line.Count < 3)
                {
                    tally[1]++;
                    continue;
                }
                int count = Mathf.Min(line.Count, VultoEye.poseLimit);
                while (Resting()) yield return null;
                if (!Ask(stand + Vector3.up * 1.4f, line, 0, count, Vector3.Distance(viewer.eye, stand) + 8f)) yield break;
                while (Pending()) yield return null;
                if (!Take()) yield break;
                if (shares[0] < 0.34f || pixels[0] < 30)
                {
                    tally[shares[0] < 0.34f ? 2 : 3]++;
                    continue;
                }
                int best = -1;
                float bestWay = float.MaxValue;
                for (int i = 1; i < count; i++)
                {
                    if (pixels[i] != 0) continue;
                    float way = Vector3.Distance(line[i], inside);
                    if (way >= bestWay || Physics.CheckCapsule(Vector3.Lerp(line[i], inside, 0.5f) + Vector3.up * 0.66f, Vector3.Lerp(line[i], inside, 0.5f) + Vector3.up * 1.5f, 0.24f, bodyMask, QueryTriggerInteraction.Ignore)) continue;
                    best = i;
                    bestWay = way;
                }
                if (best < 0)
                {
                    tally[4]++;
                    continue;
                }
                Vector3 last = line[best];
                back.Clear();
                Pave(stand, new Vector3(inside.x, last.y, inside.z), back);
                Pave(back[back.Count - 1], last, back);
                found.Clear(VultoKind.Balcony);
                found.Take(back, 0, back.Count, false);
                found.hiddenFrom = found.length;
                found.speed = 0.68f;
                found.share = shares[0];
                found.eye = askedEye;
                found.door = door;
                found.inward = -outward;
                success = true;
                yield break;
            }
        }

        static void Pave(Vector3 from, Vector3 to, List<Vector3> into)
        {
            int count = Mathf.Max(1, Mathf.CeilToInt(Vector3.Distance(from, to) / 0.2f));
            for (int i = into.Count > 0 ? 1 : 0; i <= count; i++) into.Add(Vector3.Lerp(from, to, i / (float)count));
        }

        void CollectBalconies()
        {
            doors.Clear();
            IReadOnlyList<PoiDoorway> doorways = Game.pois.doorways;
            for (int i = 0; i < doorways.Count; i++)
            {
                PoiDoorway doorway = doorways[i];
                if (doorway.interior || doorway.military) continue;
                Vector3 toward = Flat(viewer.eye - doorway.position);
                float distance = toward.magnitude;
                if (distance < 26f || distance > (viewer.scoped ? 170f : 54f)) continue;
                Vector3 outward = doorway.rotation * Vector3.forward;
                if (Vector3.Dot(toward / distance, outward) < 0.3f) continue;
                Vector3 front = doorway.position + outward * 3f;
                if (doorway.position.y - Game.terrain.SurfaceHeight(front.x, front.z) < 2.2f) continue;
                doors.Add(i);
            }
        }

        IEnumerator SearchCave()
        {
            CollectMouths();
            yield return null;
            refusal = mouths.Count > 0 ? "sem caminho" : "sem boca";
            for (int attempt = 0; attempt < 12 && mouths.Count > 0; attempt++)
            {
                int pick = random.Next(mouths.Count);
                CaveMouth mouth = mouths[pick];
                CaveLayout cave = mouthCaves[pick];
                tally[0]++;
                if (!CavePath(cave, mouth, out int doorstep))
                {
                    yield return null;
                    continue;
                }
                yield return null;
                int count = Mathf.Min(line.Count, VultoEye.poseLimit);
                while (Resting()) yield return null;
                if (!Ask(mouth.position + Vector3.up * 1.2f, line, 0, count, Vector3.Distance(viewer.eye, mouth.position) + 22f)) yield break;
                while (Pending()) yield return null;
                if (!Take()) yield break;
                tally[1]++;
                int from = 0;
                while (from < doorstep && shares[from] < 0.55f) from++;
                if (from >= doorstep || pixels[from] < 60 || shares[doorstep] < 0.45f)
                {
                    if (telling) story = $"boca {mouth.position} olho {askedEye} soleira {doorstep} de {count}: " + string.Join(" ", System.Array.ConvertAll(shares, share => share.ToString("0.00"))) + " pontos " + line[0] + " " + line[doorstep] + " " + line[count - 1];
                    refusal = shares[doorstep] < 0.45f ? "soleira coberta" : pixels[from] < 60 ? "longe" : "fora coberto";
                    continue;
                }
                tally[2]++;
                bool veiled = Hidden(from - 1, -1, count, 3) >= 2;
                if (veiled) from -= Hidden(from - 1, -1, count, 3);
                int hidden = count;
                int tail = Hidden(count - 1, -1, count, count);
                if (tail >= 3) hidden = count - tail;
                var inward = new Vector3(-mouth.outward.x, 0f, -mouth.outward.y);
                float full = Mathf.Clamp(caveFull + (Flat(viewer.eye - mouth.position).magnitude - 25f) * 0.2f, caveFull, caveSoft);
                full = Mathf.Min(full, (Vector3.Dot(line[count - 1] - mouth.position, inward) - 1.1f) / 0.95f);
                if (hidden < count) full = Mathf.Max(full, caveFull * 0.75f);
                if (hidden == count && full < caveFull)
                {
                    refusal = "curto";
                    continue;
                }
                found.Clear(VultoKind.Cave);
                found.Take(line, from, count - from, false);
                found.hiddenFrom = hidden < count ? found.Mark(hidden - from) : found.length;
                found.seenFrom = veiled ? found.Mark(3) : 0f;
                found.speed = Range(1.02f, 1.16f);
                found.share = shares[doorstep];
                found.eye = askedEye;
                found.ambush = !veiled;
                found.mouth = mouth.position;
                found.inward = inward;
                found.darkFrom = 0f;
                found.darkFull = full;
                success = true;
                yield break;
            }
        }

        bool CavePath(CaveLayout cave, CaveMouth mouth, out int doorstep)
        {
            doorstep = 0;
            line.Clear();
            CaveTunnel tunnel = cave.tunnels[mouth.tunnel];
            var outward = new Vector3(mouth.outward.x, 0f, mouth.outward.y);
            var side = new Vector3(outward.z, 0f, -outward.x);
            float lateral = Range(-0.45f, 0.45f) * mouth.halfWidth;
            Vector3 start = mouth.position + outward * (Range(0.7f, 1.1f) + Mathf.Clamp(Flat(viewer.eye - mouth.position).magnitude - 25f, 0f, 10f) * 0.2f) + side * (lateral + Range(-1.2f, 1.2f));
            if (!Ground(start, 1.6f, 2.6f, out RaycastHit hit) || hit.normal.y < 0.7f || !Dry(hit.point) || !Fits(hit.point)) return false;
            Vector3 last = hit.point;
            line.Add(last);
            float inner = lateral * 0.5f;
            int next = 0;
            while (next < tunnel.points.Length - 1 && Vector3.Dot(Flat(tunnel.points[next] - mouth.position), outward) > -0.6f) next++;
            while (line.Count < VultoEye.poseLimit)
            {
                Vector2 course = tunnel.Direction(next);
                Vector3 goal = tunnel.points[next] + new Vector3(course.y, 0f, -course.x) * inner;
                Vector3 way = Flat(goal - last);
                if (way.magnitude < 0.5f)
                {
                    if (++next >= tunnel.points.Length) break;
                    continue;
                }
                if (!CaveStep(ref last, way.normalized * caveStep)) break;
                line.Add(last);
                if (doorstep == 0 && Vector3.Dot(last - mouth.position, outward) < 0f) doorstep = line.Count - 1;
            }
            return doorstep >= 2 && line.Count >= doorstep + 12;
        }

        static bool CaveStep(ref Vector3 last, Vector3 move)
        {
            if (!Ground(last + move, 0.75f, 0.85f, out RaycastHit hit)) return false;
            if (hit.normal.y < 0.62f || Mathf.Abs(hit.point.y - last.y) > move.magnitude + 0.06f || hit.point.y < Game.terrain.seaLevel + 0.1f || !Fits(hit.point)) return false;
            last = hit.point;
            return true;
        }

        void CollectMouths()
        {
            mouths.Clear();
            mouthCaves.Clear();
            TerrainGenerator terrain = Game.terrain;
            if (terrain.IsInsideCave(viewer.eye)) return;
            for (int c = 0; c < terrain.caves.Count; c++)
            {
                CaveLayout cave = terrain.caves[c];
                bool judged = false;
                for (int m = 0; m < cave.mouths.Count; m++)
                {
                    CaveMouth mouth = cave.mouths[m];
                    Vector3 toward = Flat(viewer.eye - mouth.position);
                    float distance = toward.magnitude;
                    if (distance < 23f || distance > 46f || Vector3.Dot(viewer.drift, toward) < -3f * distance || Vector3.Dot(toward / distance, new Vector3(mouth.outward.x, 0f, mouth.outward.y)) < 0.3f || !viewer.Clear(mouth.position + Vector3.up * 1.4f) || Blazing(mouth)) continue;
                    if (!judged && !Deserted(cave, c)) break;
                    judged = true;
                    mouths.Add(mouth);
                    mouthCaves.Add(cave);
                }
            }
        }

        public void Learn()
        {
            if (flameWorld == Game.terrain.seed) return;
            flameWorld = Game.terrain.seed;
            flames.Clear();
            foreach (PoiLamp lamp in Object.FindObjectsByType<PoiLamp>())
            {
                if (lamp.flame != null && Game.terrain.IsCaveFootprint(lamp.transform.position.x, lamp.transform.position.z)) flames.Add(lamp.transform.position);
            }
        }

        bool Blazing(CaveMouth mouth)
        {
            Learn();
            var inward = new Vector3(-mouth.outward.x, 0f, -mouth.outward.y);
            for (int i = 0; i < flames.Count; i++)
            {
                Vector3 way = flames[i] - mouth.position;
                float deep = Vector3.Dot(way, inward);
                if (deep > 2.2f && deep < 24f && Mathf.Abs(way.y) < 6f && Flat(way - inward * deep).magnitude < 3f + deep * 0.6f) return true;
            }
            return false;
        }

        bool Deserted(CaveLayout cave, int index)
        {
            TerrainGenerator terrain = Game.terrain;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null) continue;
                if (terrain.CaveIndexAt(player.transform.position + Vector3.up) == index) return false;
                for (int m = 0; m < cave.mouths.Count; m++)
                {
                    if (player != viewer.agent && (player.transform.position - cave.mouths[m].position).sqrMagnitude < 40f * 40f) return false;
                }
            }
            if (VultoMemory.Slept(cave.mouths[0].position)) return false;
            if (Game.building == null) return true;
            for (int m = 0; m < cave.mouths.Count; m++)
            {
                Game.building.QueryNearby(cave.mouths[m].position, caveQuiet, built);
                bool any = built.Count > 0;
                built.Clear();
                if (any) return false;
            }
            IReadOnlyList<StructurePiece> pieces = Game.building.structures;
            for (int i = 0; i < pieces.Count; i++)
            {
                if (pieces[i] == null) continue;
                Vector3 spot = pieces[i].transform.position;
                if (cave.Contains(spot.x, spot.z) && spot.y < terrain.SurfaceHeight(spot.x, spot.z) - 0.5f) return false;
            }
            return true;
        }
    }
}
