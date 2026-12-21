using System.Collections.Generic;
using System.IO;
using System.Text;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot5Q
    {
        const int catalogWidth = 960;
        const int catalogHeight = 720;
        const int placeWidth = 1280;
        const int placeHeight = 720;
        const float studioLift = 190f;

        static readonly StringBuilder signatures = new StringBuilder();
        static readonly StringBuilder solids = new StringBuilder();
        static readonly List<Obstacle> obstacles = new List<Obstacle>();
        static IEnumerator<float> script;
        static float resumeAt;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            signatures.Clear();
            solids.Clear();
            obstacles.Clear();
            script = null;
            resumeAt = 0f;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            if (Has("-qCatalog") || Has("-qRooms") || Has("-qPlaces")) PoiBuild.recordAll = true;
            AutoPilot.RegisterMode("qCatalog", (pilot, player, t) => Drive(pilot, player, t, Catalog));
            AutoPilot.RegisterMode("qRooms", (pilot, player, t) => Drive(pilot, player, t, Rooms));
            AutoPilot.RegisterMode("qPlaces", (pilot, player, t) => Drive(pilot, player, t, Places));
            AutoPilot.RegisterMode("qBudget", (pilot, player, t) => Drive(pilot, player, t, Budget));
        }

        static bool Has(string key) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), key) >= 0;

        static string Value(string key)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, key);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : string.Empty;
        }

        static void Drive(AutoPilot pilot, PlayerAgent player, float t, System.Func<AutoPilot, PlayerAgent, IEnumerator<float>> run)
        {
            if (t < 1.5f) return;
            if (script == null)
            {
                player.vitals.godMode = true;
                script = run(pilot, player);
                resumeAt = t;
            }
            if (t < resumeAt) return;
            if (script.MoveNext()) resumeAt = t + script.Current;
            else if (pilot.Once("qLeave")) pilot.Leave();
        }

        static void SetClock(float phase)
        {
            WorldState world = Game.world;
            world.day.Value = 1;
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - phase * world.dayLength.Value;
        }

        static bool Wanted(string filter, string name)
        {
            if (filter.Length == 0) return true;
            foreach (string part in filter.Split(','))
            {
                if (part.Length > 0 && name.Contains(part)) return true;
            }
            return false;
        }

        static IEnumerator<float> Catalog(AutoPilot pilot, PlayerAgent player)
        {
            SetClock(0.34f);
            yield return 1.2f;
            var list = new List<PropExhibit>();
            PoiShowcaseProps.Fill(list, Game.terrain.biome);
            string filter = Value("-qOnly");
            Vector3 stand = new Vector3(0f, Game.terrain.GetHeight(0f, 0f) + studioLift, 0f);
            float yaw = SunYaw() - 38f;
            GameObject open = Stage(stand, yaw, false);
            GameObject room = Stage(stand, yaw, true);
            signatures.Clear();
            int flickers = 0;
            int total = 0;
            for (int i = 0; i < list.Count; i++)
            {
                PropExhibit exhibit = list[i];
                if (!Wanted(filter, exhibit.name)) continue;
                int children = Game.pois.transform.childCount;
                int tops = Game.pois.lootTops.Count;
                Vector3 center = stand;
                Game.terrain.QueryObstacles(center, 30f, obstacles);
                int blocked = obstacles.Count;
                int next = 0;
                PoiRecord record = Game.pois.BuildExtra(exhibit.name, stand, 4242 + i * 31, b =>
                {
                    b.poiIndex = 0;
                    b.Frame(stand, yaw);
                    b.AddSurface(Vector3.zero, new Vector2(60f, 60f), 0f, 0f);
                    exhibit.build(b);
                    next = b.random.Next();
                });
                Transform root = Game.pois.transform.GetChild(children);
                Bounds bounds = Extent(root);
                int triangles = Triangles(record);
                int bad = Flicker(record, out string where);
                flickers += bad;
                total += triangles;
                Game.terrain.QueryObstacles(center, 30f, obstacles);
                Solids(exhibit.name, root, tops, blocked, stand, Quaternion.Euler(0f, -yaw, 0f));
                signatures.Append(exhibit.name).Append(" sorteio=").Append(next).Append(" saque=").Append(LootHash(tops)).Append(" colisor=").Append(ColliderHash(root)).Append(" obstaculo=").Append(ObstacleHash(blocked)).AppendLine();
                pilot.Note($"{exhibit.name}: tri={triangles} partes={record.parts.Count} tamanho={bounds.size:F2}" + (bad > 0 ? " CINTILA=" + bad + " " + where : string.Empty));
                open.SetActive(!exhibit.indoor);
                room.SetActive(exhibit.indoor);
                yield return 0.05f;
                Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
                float ceiling = exhibit.indoor ? stand.y + 2.85f : float.MaxValue;
                Shoot(pilot, exhibit.name + "_a", bounds, turn * new Vector3(0.52f, 0.36f, 0.84f), ceiling);
                Shoot(pilot, exhibit.name + "_b", bounds, turn * new Vector3(-0.72f, 0.2f, 0.66f), ceiling);
                if (!exhibit.indoor) Shoot(pilot, exhibit.name + "_c", bounds, turn * new Vector3(0.6f, 0.42f, -0.72f), ceiling);
                root.gameObject.SetActive(false);
                yield return 0f;
            }
            File.WriteAllText(Path.Combine(pilot.shotFolder, "assinatura.txt"), signatures.ToString());
            File.WriteAllText(Path.Combine(pilot.shotFolder, "solidos.txt"), solids.ToString());
            pilot.Note($"{(flickers == 0 ? "OK   " : "FALHA")} catalogo: {list.Count} pecas, {total} triangulos, {flickers} faces coplanares de cores diferentes");
        }

        static float SunYaw()
        {
            Light sun = Game.dayNight != null ? Game.dayNight.sun : null;
            if (sun == null) return 0f;
            Vector3 toward = -sun.transform.forward;
            return Mathf.Atan2(toward.x, toward.z) * Mathf.Rad2Deg;
        }

        static GameObject Stage(Vector3 stand, float yaw, bool room)
        {
            int children = Game.pois.transform.childCount;
            Game.pois.BuildExtra("Palco", stand, 1, b =>
            {
                b.Frame(stand, yaw);
                if (!room)
                {
                    Swatch ground = b.biome == Biome.Tundra ? Swatch.Snow : b.biome == Biome.Desert ? Swatch.DesertSand : Swatch.GrassMid;
                    b.Box(new Vector3(0f, -0.1f, 0f), new Vector3(90f, 0.2f, 90f), ground);
                    Mannequin(b, new Vector3(-2.6f, 0f, 1.2f));
                    return;
                }
                for (int i = 0; i < 26; i++) b.Box(new Vector3(0f, -0.1f, -1.2f + i * 0.32f), new Vector3(9f, 0.2f, 0.32f), i % 3 == 1 ? Swatch.WoodLight : Swatch.PlankLight);
                b.Box(new Vector3(0f, 1.5f, -1.42f), new Vector3(9f, 3f, 0.2f), Swatch.PlasterCream);
                b.Box(new Vector3(-4.6f, 1.5f, 1.5f), new Vector3(0.2f, 3f, 6f), Swatch.PlasterWhite);
                b.Box(new Vector3(0f, 3.1f, 2.6f), new Vector3(12f, 0.2f, 9f), Swatch.PlasterWhite);
            });
            GameObject stage = Game.pois.transform.GetChild(children).gameObject;
            stage.SetActive(false);
            return stage;
        }

        static void Mannequin(PoiBuild b, Vector3 foot)
        {
            Swatch skin = Swatch.PlasterPeach;
            for (int side = -1; side <= 1; side += 2)
            {
                b.Box(foot + new Vector3(side * 0.11f, 0.42f, 0f), new Vector3(0.17f, 0.84f, 0.18f), Swatch.Denim);
                b.Box(foot + new Vector3(side * 0.31f, 1.12f, 0f), new Vector3(0.13f, 0.62f, 0.14f), skin);
            }
            b.Box(foot + new Vector3(0f, 1.13f, 0f), new Vector3(0.44f, 0.6f, 0.26f), Swatch.ClothYellow);
            b.Box(foot + new Vector3(0f, 1.62f, 0f), new Vector3(0.28f, 0.34f, 0.28f), skin);
        }

        static Bounds Extent(Transform root)
        {
            var bounds = new Bounds(root.position, Vector3.zero);
            bool any = false;
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>())
            {
                if (renderer is ParticleSystemRenderer) continue;
                if (any) bounds.Encapsulate(renderer.bounds);
                else bounds = renderer.bounds;
                any = true;
            }
            return bounds;
        }

        static void Shoot(AutoPilot pilot, string name, Bounds bounds, Vector3 direction, float ceiling)
        {
            const float fov = 34f;
            float radius = Mathf.Max(0.32f, bounds.extents.magnitude);
            float distance = radius / Mathf.Sin(fov * 0.5f * Mathf.Deg2Rad) * 0.86f;
            Vector3 eye = bounds.center + direction.normalized * distance;
            eye.y = Mathf.Min(eye.y, ceiling);
            Photo(pilot, name, eye, bounds.center, fov, catalogWidth, catalogHeight);
        }

        public static void Photo(
            AutoPilot pilot,
            string name,
            Vector3 position,
            Vector3 target,
            float fov,
            int width,
            int height)
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            Camera source = Game.localPlayer != null && Game.localPlayer.cameraRig != null ? Game.localPlayer.cameraRig.worldCamera : Camera.main;
            var holder = new GameObject("CameraCatalogo");
            var camera = holder.AddComponent<Camera>();
            if (source != null) camera.CopyFrom(source);
            camera.transform.SetPositionAndRotation(position, Quaternion.LookRotation(target - position));
            camera.fieldOfView = fov;
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 900f;
            camera.enabled = false;
            holder.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;
            var texture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            var image = new Texture2D(width, height, TextureFormat.RGB24, false);
            RenderTexture active = RenderTexture.active;
            camera.targetTexture = texture;
            camera.Render();
            RenderTexture.active = texture;
            image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            File.WriteAllBytes(Path.Combine(pilot.shotFolder, name + ".png"), image.EncodeToPNG());
            RenderTexture.active = active;
            camera.targetTexture = null;
            texture.Release();
            Object.Destroy(texture);
            Object.Destroy(image);
            Object.Destroy(holder);
        }

        static int Triangles(PoiRecord record)
        {
            int count = 0;
            if (record.opaque != null) count += (int)record.opaque.GetIndexCount(0) / 3;
            if (record.glow != null) count += (int)record.glow.GetIndexCount(0) / 3;
            return count;
        }

        static void Solids(string name, Transform root, int fromTop, int fromObstacle, Vector3 stand, Quaternion back)
        {
            foreach (BoxCollider box in root.GetComponentsInChildren<BoxCollider>())
            {
                Quaternion turn = back * box.transform.rotation;
                Line(name, "colisor", back * (box.transform.TransformPoint(box.center) - stand), box.size, turn * Vector3.forward);
            }
            IReadOnlyList<PoiLootTop> tops = Game.pois.lootTops;
            for (int i = fromTop; i < tops.Count; i++) Line(name, "saque", back * (tops[i].center - stand), new Vector3(tops[i].half.x, tops[i].half.y, tops[i].embedded ? 1f : tops[i].rug ? 2f : 0f), back * (Quaternion.Euler(0f, tops[i].yaw, 0f) * Vector3.forward));
            for (int i = fromObstacle; i < obstacles.Count; i++) Line(name, "obstaculo", back * (obstacles[i].position - stand), new Vector3(obstacles[i].radius, 0f, 0f), Vector3.zero);
        }

        static void Line(string name, string kind, Vector3 center, Vector3 size, Vector3 forward) => solids.Append(name).Append(' ').Append(kind).Append(' ').Append(Three(center)).Append(' ').Append(Three(size)).Append(' ').Append(Three(forward)).AppendLine();

        static string Three(Vector3 v) => v.x.ToString("F3", System.Globalization.CultureInfo.InvariantCulture) + " " + v.y.ToString("F3", System.Globalization.CultureInfo.InvariantCulture) + " " + v.z.ToString("F3", System.Globalization.CultureInfo.InvariantCulture);

        static string LootHash(int from)
        {
            int hash = 17;
            IReadOnlyList<PoiLootTop> tops = Game.pois.lootTops;
            for (int i = from; i < tops.Count; i++)
            {
                hash = Mix(hash, tops[i].center);
                hash = Mix(hash, new Vector3(tops[i].half.x, tops[i].half.y, tops[i].embedded ? 1f : tops[i].rug ? 2f : 0f));
            }
            return (tops.Count - from) + "/" + (hash & 0xffffff).ToString("x6");
        }

        static string ColliderHash(Transform root)
        {
            int sum = 0;
            int count = 0;
            foreach (BoxCollider box in root.GetComponentsInChildren<BoxCollider>())
            {
                Vector3 center = box.transform.TransformPoint(box.center);
                sum += Mix(Mix(17, center), box.size);
                count++;
            }
            return count + "/" + (sum & 0xffffff).ToString("x6");
        }

        static string ObstacleHash(int before)
        {
            int sum = 0;
            for (int i = before; i < obstacles.Count; i++) sum += Mix(17, new Vector3(obstacles[i].position.x, obstacles[i].radius, obstacles[i].position.z));
            return (obstacles.Count - before) + "/" + (sum & 0xffffff).ToString("x6");
        }

        static int Mix(int hash, Vector3 value)
        {
            unchecked
            {
                hash = hash * 31 + Mathf.RoundToInt(value.x * 100f);
                hash = hash * 31 + Mathf.RoundToInt(value.y * 100f);
                return hash * 31 + Mathf.RoundToInt(value.z * 100f);
            }
        }

        struct Face
        {
            public Vector3 a;
            public Vector3 b;
            public Vector3 c;
            public Vector3 normal;
            public float offset;
            public Vector2 paint;
        }

        static int Flicker(PoiRecord record, out string where)
        {
            const float apart = 0.0015f;
            where = string.Empty;
            var buckets = new Dictionary<Vector3Int, List<Face>>();
            Collect(record.opaque, buckets);
            Collect(record.glow, buckets);
            int found = 0;
            foreach (KeyValuePair<Vector3Int, List<Face>> pair in buckets)
            {
                List<Face> list = pair.Value;
                list.Sort((x, y) => x.offset.CompareTo(y.offset));
                Vector3 normal = list[0].normal;
                Vector3 u = Vector3.Cross(normal, Mathf.Abs(normal.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
                Vector3 v = Vector3.Cross(normal, u);
                for (int i = 0; i < list.Count; i++)
                {
                    for (int j = i + 1; j < list.Count && list[j].offset - list[i].offset < apart; j++)
                    {
                        if (list[i].paint == list[j].paint || Overlap(list[i], list[j], u, v) < 0.0004f) continue;
                        found++;
                        if (where.Length == 0) where = ((list[j].a + list[j].b + list[j].c) / 3f).ToString("F2") + " n=" + normal.ToString("F1");
                    }
                }
            }
            return found;
        }

        static void Collect(Mesh mesh, Dictionary<Vector3Int, List<Face>> buckets)
        {
            if (mesh == null) return;
            Vector3[] vertices = mesh.vertices;
            Vector3 origin = mesh.bounds.center;
            Vector2[] uvs = mesh.uv;
            int[] indices = mesh.triangles;
            for (int i = 0; i < indices.Length; i += 3)
            {
                Vector3 a = vertices[indices[i]] - origin;
                Vector3 b = vertices[indices[i + 1]] - origin;
                Vector3 c = vertices[indices[i + 2]] - origin;
                Vector3 normal = Vector3.Cross(b - a, c - a).normalized;
                if (normal.y < -0.9f) continue;
                var key = new Vector3Int(Mathf.RoundToInt(normal.x * 60f), Mathf.RoundToInt(normal.y * 60f), Mathf.RoundToInt(normal.z * 60f));
                if (!buckets.TryGetValue(key, out List<Face> list)) buckets[key] = list = new List<Face>();
                list.Add(new Face { a = a, b = b, c = c, normal = normal, offset = Vector3.Dot(normal, a), paint = uvs[indices[i]] });
            }
        }

        static readonly List<Vector2> subject = new List<Vector2>();
        static readonly List<Vector2> clipped = new List<Vector2>();

        static float Overlap(Face a, Face b, Vector3 u, Vector3 v)
        {
            subject.Clear();
            subject.Add(Flat(a.a, u, v));
            subject.Add(Flat(a.b, u, v));
            subject.Add(Flat(a.c, u, v));
            Vector2 p0 = Flat(b.a, u, v);
            Vector2 p1 = Flat(b.b, u, v);
            Vector2 p2 = Flat(b.c, u, v);
            if (Side(p0, p1, p2) < 0f) (p1, p2) = (p2, p1);
            Clip(p0, p1);
            Clip(p1, p2);
            Clip(p2, p0);
            float area = 0f;
            for (int i = 0; i < subject.Count; i++)
            {
                Vector2 p = subject[i];
                Vector2 q = subject[(i + 1) % subject.Count];
                area += p.x * q.y - q.x * p.y;
            }
            return Mathf.Abs(area) * 0.5f;
        }

        static Vector2 Flat(Vector3 point, Vector3 u, Vector3 v) => new Vector2(Vector3.Dot(point, u), Vector3.Dot(point, v));

        static float Side(Vector2 a, Vector2 b, Vector2 c) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);

        static void Clip(Vector2 from, Vector2 to)
        {
            clipped.Clear();
            for (int i = 0; i < subject.Count; i++)
            {
                Vector2 current = subject[i];
                Vector2 previous = subject[(i + subject.Count - 1) % subject.Count];
                float now = Side(from, to, current);
                float before = Side(from, to, previous);
                if (now >= 0f != before >= 0f) clipped.Add(previous + (current - previous) * (before / (before - now)));
                if (now >= 0f) clipped.Add(current);
            }
            subject.Clear();
            subject.AddRange(clipped);
        }

        static IEnumerator<float> Rooms(AutoPilot pilot, PlayerAgent player)
        {
            SetClock(0.34f);
            yield return 1.2f;
            int limit = int.TryParse(Value("-qLimit"), out int parsed) ? parsed : 2;
            string filter = Value("-qOnly");
            var taken = new Dictionary<string, int>();
            IReadOnlyList<PoiRecord> records = Game.pois.buildRecords;
            for (int r = 0; r < records.Count; r++)
            {
                PoiRecord record = records[r];
                for (int i = 0; i < record.rooms.Count; i++)
                {
                    PoiRoomRecord room = record.rooms[i];
                    if (room.name == "Torre" || room.name == "Terraco") continue;
                    string key = Slug(room.name) + "_" + Slug(record.GroupName(room.group));
                    if (!Wanted(filter, key)) continue;
                    taken.TryGetValue(key, out int count);
                    if (count >= limit) continue;
                    if (!Corner(room, -1, out Vector3 first)) continue;
                    taken[key] = count + 1;
                    Photo(pilot, $"{key}_{count}_a", first, Across(room, first), 76f, placeWidth, placeHeight);
                    if (Corner(room, 1, out Vector3 second)) Photo(pilot, $"{key}_{count}_b", second, Across(room, second), 76f, placeWidth, placeHeight);
                    yield return 0f;
                }
            }
            foreach (KeyValuePair<string, int> pair in taken) pilot.Note(pair.Key + " x" + pair.Value);
        }

        static bool Corner(PoiRoomRecord room, int side, out Vector3 eye)
        {
            for (float inset = 0.38f; inset < Mathf.Min(room.half.x, room.half.y); inset += 0.22f)
            {
                for (int k = -1; k <= 1; k += 2)
                {
                    eye = room.center + room.rotation * new Vector3(side * k * (room.half.x - inset), 1.62f, side * (room.half.y - inset));
                    if (!Physics.CheckSphere(eye, 0.24f, ~0, QueryTriggerInteraction.Ignore)) return true;
                }
            }
            eye = room.center + Vector3.up * 1.62f;
            return false;
        }

        static Vector3 Across(PoiRoomRecord room, Vector3 eye)
        {
            Vector3 middle = room.center + Vector3.up * 0.85f;
            return middle + (middle - new Vector3(eye.x, middle.y, eye.z)) * 0.35f;
        }

        static string Slug(string text)
        {
            var builder = new StringBuilder();
            foreach (char c in text.ToLowerInvariant()) builder.Append(c >= 'a' && c <= 'z' || c >= '0' && c <= '9' ? c : '_');
            return builder.ToString();
        }

        static IEnumerator<float> Places(AutoPilot pilot, PlayerAgent player)
        {
            SetClock(0.34f);
            yield return 1.2f;
            int limit = int.TryParse(Value("-qLimit"), out int parsed) ? parsed : 2;
            string filter = Value("-qOnly");
            var taken = new Dictionary<string, int>();
            IReadOnlyList<PoiRecord> records = Game.pois.buildRecords;
            for (int r = 0; r < records.Count; r++)
            {
                PoiRecord record = records[r];
                var bounds = new Dictionary<int, Bounds>();
                for (int i = 0; i < record.parts.Count; i++)
                {
                    PoiPart part = record.parts[i];
                    if (part.group < 0 || part.role == PartRole.Collider) continue;
                    var box = new Bounds(part.center, Vector3.one * Mathf.Max(part.half.x, Mathf.Max(part.half.y, part.half.z)));
                    if (bounds.TryGetValue(part.group, out Bounds known)) box.Encapsulate(known);
                    bounds[part.group] = box;
                }
                foreach (KeyValuePair<int, Bounds> pair in bounds)
                {
                    if (Indoors(record, pair.Value.center)) continue;
                    string key = Slug(record.GroupName(pair.Key));
                    if (!Wanted(filter, key)) continue;
                    taken.TryGetValue(key, out int count);
                    if (count >= limit) continue;
                    taken[key] = count + 1;
                    Vector3 target = pair.Value.center;
                    float radius = Mathf.Clamp(pair.Value.extents.magnitude, 0.6f, 14f);
                    Photo(pilot, $"{key}_{count}", Viewpoint(target, radius), target, 58f, placeWidth, placeHeight);
                    yield return 0f;
                }
            }
            foreach (KeyValuePair<string, int> pair in taken) pilot.Note(pair.Key + " x" + pair.Value);
        }

        static bool Indoors(PoiRecord record, Vector3 point)
        {
            for (int i = 0; i < record.rooms.Count; i++)
            {
                Vector3 local = Quaternion.Inverse(record.rooms[i].rotation) * (point - record.rooms[i].center);
                if (local.y > -0.3f && local.y < 3.4f && Mathf.Abs(local.x) < record.rooms[i].half.x && Mathf.Abs(local.z) < record.rooms[i].half.y) return true;
            }
            return false;
        }

        static Vector3 Viewpoint(Vector3 target, float radius)
        {
            Vector3 best = target + new Vector3(0.6f, 0.4f, 0.7f) * radius * 2f;
            float reach = 0f;
            for (int k = 0; k < 16; k++)
            {
                float angle = (SunYaw() + (k % 2 == 0 ? k : -k) * 11.25f) * Mathf.Deg2Rad;
                float distance = radius * 1.75f + 1f;
                Vector3 eye = target + new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * distance;
                eye.y = Mathf.Max(Game.terrain.GetHeight(eye.x, eye.z) + 1.65f, target.y + radius * 0.3f);
                Vector3 delta = target - eye;
                float clear = delta.magnitude;
                if (Physics.CheckSphere(eye, 0.3f, ~0, QueryTriggerInteraction.Ignore)) continue;
                if (Physics.SphereCast(eye, 0.15f, delta.normalized, out RaycastHit hit, delta.magnitude, ~0, QueryTriggerInteraction.Ignore)) clear = hit.distance;
                if (clear > delta.magnitude - radius) return eye;
                if (clear <= reach) continue;
                reach = clear;
                best = eye;
            }
            return best;
        }

        static IEnumerator<float> Budget(AutoPilot pilot, PlayerAgent player)
        {
            yield return 1f;
            long outside = 0;
            long inside = 0;
            long doors = 0;
            long vertices = 0;
            int renderers = 0;
            foreach (MeshFilter filter in Game.pois.GetComponentsInChildren<MeshFilter>(true))
            {
                Mesh mesh = filter.sharedMesh;
                if (mesh == null) continue;
                bool shell = filter.name == "Malha" || filter.name == "Brilho" || filter.name == "Vidro" || filter.name == "Vitral";
                bool furniture = filter.name == "Moveis";
                bool door = filter.GetComponentInParent<WorldDoor>(true) != null;
                if (!shell && !furniture && !door) continue;
                long count = 0;
                for (int i = 0; i < mesh.subMeshCount; i++) count += (long)mesh.GetIndexCount(i) / 3;
                if (shell) outside += count;
                else if (furniture) inside += count;
                else doors += count;
                if (!door) vertices += mesh.vertexCount;
                renderers++;
            }
            pilot.Note($"orcamento mapa={pilot.mapNumber} semente={pilot.worldSeed} externo={outside} interior={inside} portas={doors} vertices={vertices} ({vertices * 32 / 1048576} MB) renderizadores={renderers} geracao={Game.terrain.lastGenerationMilliseconds}ms");
        }
    }
}
