using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        const float railPiece = 4f;
        const float shrineGap = 92f;
        const float rootTile = 180f;
        const float wallProbe = 9f;
        const float rimStep = 0.8f;
        const float rimReach = 13f;

        static readonly string[] greatGeodes = { "geodo_g_ciano", "geodo_g_rosa", "geodo_g_violeta", "geodo_g_rosa", "geodo_g_violeta" };
        static readonly string[] elders = { "guarda_b", "pagode_a", "guarda_b" };
        static readonly string[] monoliths = { "cristal_g_violeta", "cristal_g_rosa", "cristal_g_ciano" };
        static readonly string[] pondLilies = { "ninfeia_b", "ninfeia_a", "ninfeia_c", "ninfeia_a", "ninfeia_c", "ninfeia_a", "ninfeia_c", "ninfeia_b" };
        static readonly string[] cliffFungi = { "orelha_a", "orelha_b", "orelha_a", "orelha_c", "orelha_b" };

        static float Next(System.Random random, float low, float high) => low + (float)random.NextDouble() * (high - low);

        IEnumerator<LoadPause> ComposeCavern(int worldSeed, PoiGenerator pois)
        {
            RaiseArches(new System.Random(WorldNoise.Combine(worldSeed, 8080)), pois);
            yield return LoadPause.slice;
            OpenGeodes(new System.Random(WorldNoise.Combine(worldSeed, 8081)), pois);
            yield return LoadPause.slice;
            RaiseGreat(new System.Random(WorldNoise.Combine(worldSeed, 8087)), pois, "bosque", elders, new Vector2(1.42f, 1.62f));
            RaiseGreat(new System.Random(WorldNoise.Combine(worldSeed, 8088)), pois, "geodo", monoliths, new Vector2(1.8f, 2.3f));
            yield return LoadPause.slice;
            LayBones(new System.Random(WorldNoise.Combine(worldSeed, 8082)), pois);
            yield return LoadPause.slice;
            RaiseStairs(new System.Random(WorldNoise.Combine(worldSeed, 8083)), pois);
            yield return LoadPause.slice;
            LayRails(new System.Random(WorldNoise.Combine(worldSeed, 8084)), pois);
            yield return LoadPause.slice;
            LightShrines(new System.Random(WorldNoise.Combine(worldSeed, 8085)), pois);
            yield return LoadPause.slice;
            DressPonds(new System.Random(WorldNoise.Combine(worldSeed, 8086)), pois);
            yield return LoadPause.slice;
        }

        void RaiseArches(System.Random random, PoiGenerator pois)
        {
            if (roadNetwork == null || !terrainShape.TryCavernSite("geodo", out CavernSite site)) return;
            int raised = 0;
            var spots = new List<Vector2>();
            for (int attempt = 0; attempt < 260 && raised < 2; attempt++)
            {
                RoadLine line = roadNetwork.lines[random.Next(roadNetwork.lines.Count)];
                float s = Next(random, 0f, line.length);
                float roll = (float)random.NextDouble();
                if (line.points == null || line.points.Length < 2 || line.length < 60f || s < 24f || s > line.length - 24f) continue;
                Vector2 point = line.PointAt(s, out Vector2 way);
                if (terrainShape.GeodeAt(point.x, point.y) < 0.45f || pois != null && pois.IsInsidePoi(new Vector3(point.x, 0f, point.y), 12f)) continue;
                Vector2 later = line.Direction(Mathf.Min(line.length, s + 9f));
                Vector2 before = line.Direction(Mathf.Max(0f, s - 9f));
                if (Vector2.Dot(later, before) < 0.97f || InClearing(point, 26f)) continue;
                bool near = false;
                for (int i = 0; i < spots.Count; i++) near |= (spots[i] - point).sqrMagnitude < 70f * 70f;
                if (near) continue;
                const float scale = 1.36f;
                float half = 3.5f * scale + 0.8f;
                var side = new Vector2(-way.y, way.x);
                float ground = GetHeight(point.x, point.y);
                if (Aloft(line, s, ground)) continue;
                float left = GetHeight(point.x + side.x * half, point.y + side.y * half);
                float right = GetHeight(point.x - side.x * half, point.y - side.y * half);
                if (Mathf.Abs(left - ground) > 1.9f || Mathf.Abs(right - ground) > 1.9f) continue;
                float yaw = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
                AbismoSprig arch = cavernFlora.Find(roll < 0.5f ? "arco_rosa" : "arco_violeta");
                if (arch == null) return;
                float fit = arch.span > 0f ? 7f / arch.span * scale : scale;
                PlaceFeature(arch.prefab, new Vector3(point.x, Mathf.Min(ground, Mathf.Min(left, right)) + 0.1f, point.y), Quaternion.Euler(0f, yaw, 0f), Vector3.one * fit, arch.far);
                for (int k = -1; k <= 1; k += 2) Claim(point.x + side.x * (half + 0.6f) * k, point.y + side.y * (half + 0.6f) * k, 2.6f);
                spots.Add(point);
                raised++;
            }
        }

        static bool Aloft(RoadLine line, float s, float ground) => line.heights != null && Mathf.Abs(line.HeightAt(s) - ground) > 1.2f;

        void OpenGeodes(System.Random random, PoiGenerator pois)
        {
            if (!terrainShape.TryCavernSite("geodo", out CavernSite site)) return;
            int opened = 0;
            for (int attempt = 0; attempt < 900 && opened < greatGeodes.Length; attempt++)
            {
                float angle = Next(random, 0f, Mathf.PI * 2f);
                float reach = Mathf.Sqrt((float)random.NextDouble()) * (site.radius + 16f);
                float turn = Next(random, -34f, 34f);
                float grow = Next(random, 0.95f, 1.22f);
                float x = site.center.x + Mathf.Cos(angle) * reach;
                float z = site.center.y + Mathf.Sin(angle) * reach;
                AbismoSprig sprig = cavernFlora.Find(greatGeodes[opened]);
                if (sprig == null) return;
                float radius = sprig.trunk * grow;
                if (!Roomy(x, z, radius, radius + 5f, 11f, pois)) continue;
                float yaw = Facing(x, z, site.center) + turn;
                SetPiece(greatGeodes[opened], x, z, yaw, grow, 0f);
                Claim(x, z, radius);
                float open = yaw * Mathf.Deg2Rad;
                Claim(x + Mathf.Sin(open) * (radius + 2.5f), z + Mathf.Cos(open) * (radius + 2.5f), 2.6f);
                anchors.Add(new Vector3(x, z, radius));
                opened++;
            }
        }

        void RaiseGreat(System.Random random, PoiGenerator pois, string place, string[] pieces, Vector2 sizes)
        {
            if (!terrainShape.TryCavernSite(place, out CavernSite site)) return;
            var spots = new List<Vector2>();
            for (int attempt = 0; attempt < 900 && spots.Count < pieces.Length; attempt++)
            {
                float angle = Next(random, 0f, Mathf.PI * 2f);
                float reach = Mathf.Sqrt((float)random.NextDouble()) * site.radius * 0.72f;
                float yaw = Next(random, 0f, 360f);
                float grow = Next(random, sizes.x, sizes.y);
                var spot = new Vector2(site.center.x + Mathf.Cos(angle) * reach, site.center.y + Mathf.Sin(angle) * reach);
                AbismoSprig sprig = cavernFlora.Find(pieces[spots.Count]);
                if (sprig == null) return;
                bool near = false;
                for (int i = 0; i < spots.Count; i++) near |= (spots[i] - spot).sqrMagnitude < 48f * 48f;
                float radius = sprig.trunk * grow + 0.8f;
                if (near || !Roomy(spot.x, spot.y, radius, radius + sprig.crown * grow * 0.35f, 13f, pois)) continue;
                SetPiece(pieces[spots.Count], spot.x, spot.y, yaw, grow, 0f);
                Claim(spot.x, spot.y, radius);
                AddCanopy(spot.x, spot.y, sprig.crown * grow);
                anchors.Add(new Vector3(spot.x, spot.y, radius));
                spots.Add(spot);
            }
        }

        float Facing(float x, float z, Vector2 toward)
        {
            var way = new Vector2(toward.x - x, toward.y - z);
            if (way.sqrMagnitude < 26f * 26f) way = new Vector2(-x, -z);
            float drop = float.MaxValue;
            float best = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
            for (int k = -2; k <= 2; k++)
            {
                float yaw = best + k * 28f;
                float radians = yaw * Mathf.Deg2Rad;
                float ahead = GetHeight(x + Mathf.Sin(radians) * 13f, z + Mathf.Cos(radians) * 13f) - GetHeight(x, z);
                float cost = Mathf.Abs(ahead) + Mathf.Abs(k) * 0.35f;
                if (cost >= drop) continue;
                drop = cost;
                best = yaw;
            }
            return best;
        }

        void LayBones(System.Random random, PoiGenerator pois)
        {
            int laid = 0;
            for (int attempt = 0; attempt < 1600 && laid < 2; attempt++)
            {
                float angle = Next(random, 0f, Mathf.PI * 2f);
                float reach = Next(random, 175f, 470f);
                float yaw = Next(random, 0f, 360f);
                float curve = Next(random, -7f, 7f);
                float grow = laid == 0 ? 1.12f : 0.84f;
                float x = Mathf.Cos(angle) * reach;
                float z = Mathf.Sin(angle) * reach;
                if (terrainShape.FungusAt(x, z) > 0.5f || terrainShape.GeodeAt(x, z) > 0.5f || terrainShape.NadirAt(x, z) > 0.2f) continue;
                if (!SpineFits(x, z, yaw, curve, grow, pois)) continue;
                LaySpine(x, z, yaw, curve, grow);
                laid++;
            }
        }

        static void Crawl(ref float x, ref float z, ref float yaw, float curve, float step)
        {
            float radians = yaw * Mathf.Deg2Rad;
            x -= Mathf.Sin(radians) * step;
            z -= Mathf.Cos(radians) * step;
            yaw += curve;
        }

        bool SpineFits(float x, float z, float yaw, float curve, float grow, PoiGenerator pois)
        {
            for (int k = 0; k < 13; k++)
            {
                if (!Roomy(x, z, 3.2f * grow, 7f, 15f, pois)) return false;
                Crawl(ref x, ref z, ref yaw, curve, 2.35f * grow);
            }
            return true;
        }

        void LaySpine(float x, float z, float yaw, float curve, float grow)
        {
            string[] body = { "cranio_a", null, "costela_c", "costela_a", "costela_a", "costela_b", "costela_a", "costela_c", "vertebra_a", "vertebra_a", "vertebra_b", "vertebra_b", "ossinhos_a" };
            float[] sizes = { 1.05f, 0f, 1f, 0.94f, 1f, 1f, 0.9f, 0.96f, 1.05f, 0.9f, 1f, 0.8f, 1.4f };
            anchors.Add(new Vector3(x, z, 4f));
            for (int k = 0; k < body.Length; k++)
            {
                if (body[k] != null)
                {
                    SetPiece(body[k], x, z, yaw + (k == 0 ? 6f : 0f), sizes[k] * grow, k == 0 ? 0.6f : body[k].StartsWith("costela") ? 0.7f : 0.9f);
                    if (body[k].StartsWith("costela"))
                    {
                        float radians = yaw * Mathf.Deg2Rad;
                        float half = 1.75f * sizes[k] * grow * (body[k] == "costela_c" ? 0.62f : 1f);
                        for (int side = -1; side <= 1; side += 2) Claim(x + Mathf.Cos(radians) * half * side, z - Mathf.Sin(radians) * half * side, 0.7f);
                    }
                    else Claim(x, z, k == 0 ? 2.7f * grow : 0.9f);
                }
                Crawl(ref x, ref z, ref yaw, curve, (k == 0 ? 3.4f : 2.35f) * grow);
            }
        }

        void RaiseStairs(System.Random random, PoiGenerator pois)
        {
            if (!terrainShape.TryCavernSite("bosque", out CavernSite site)) return;
            string[] pieces = { "escada_a", "mesa_b", "escada_a", "mesa_a", "mesa_b", "mesa_a", "tombado_a", "tombado_b", "tombado_a" };
            int raised = 0;
            for (int attempt = 0; attempt < 1500 && raised < pieces.Length; attempt++)
            {
                float angle = Next(random, 0f, Mathf.PI * 2f);
                float reach = Mathf.Sqrt((float)random.NextDouble()) * (site.radius * 1.05f);
                float yaw = Next(random, 0f, 360f);
                float grow = Next(random, 0.95f, 1.12f);
                float x = site.center.x + Mathf.Cos(angle) * reach;
                float z = site.center.y + Mathf.Sin(angle) * reach;
                AbismoSprig sprig = cavernFlora.Find(pieces[raised]);
                if (sprig == null) return;
                bool lying = pieces[raised].StartsWith("tombado");
                float radius = lying ? sprig.length * 0.5f * grow : sprig.crown * 0.92f * grow;
                if (!Roomy(x, z, radius, radius + 3f, lying ? 9f : 13f, pois)) continue;
                SetPiece(pieces[raised], x, z, yaw, grow, lying ? 0.9f : 0f);
                Claim(x, z, lying ? 2.6f : radius);
                if (lying)
                {
                    float radians = yaw * Mathf.Deg2Rad;
                    for (int side = -1; side <= 1; side += 2) Claim(x + Mathf.Cos(radians) * radius * 0.6f * side, z - Mathf.Sin(radians) * radius * 0.6f * side, 2f);
                }
                anchors.Add(new Vector3(x, z, lying ? 2f : radius * 0.7f));
                raised++;
            }
        }

        void LayRails(System.Random random, PoiGenerator pois)
        {
            int laid = 0;
            for (int attempt = 0; attempt < 1800 && laid < 4; attempt++)
            {
                float angle = Next(random, 0f, Mathf.PI * 2f);
                float reach = Next(random, 190f, 520f);
                float yaw = Next(random, 0f, 360f);
                float curve = Next(random, -4.5f, 4.5f);
                float roll = (float)random.NextDouble();
                float x = Mathf.Cos(angle) * reach;
                float z = Mathf.Sin(angle) * reach;
                bool mining = terrainShape.GeodeAt(x, z) > 0.12f || NearSite("ferro", x, z, 130f) || NearSite("nadir", x, z, 190f);
                if (!mining && roll > 0.16f || terrainShape.NadirAt(x, z) > 0.75f) continue;
                int pieces = 5 + (int)(roll * 23f) % 4;
                if (!RailFits(x, z, yaw, curve, pieces, pois)) continue;
                LayTrack(x, z, yaw, curve, pieces, laid);
                laid++;
            }
        }

        bool NearSite(string id, float x, float z, float reach) => terrainShape.TryCavernSite(id, out CavernSite site) && (site.center - new Vector2(x, z)).sqrMagnitude < reach * reach;

        bool RailFits(float x, float z, float yaw, float curve, int pieces, PoiGenerator pois)
        {
            for (int k = 0; k < pieces; k++)
            {
                if (!Roomy(x, z, 2.1f, 3.5f, 13f, pois)) return false;
                Crawl(ref x, ref z, ref yaw, curve, railPiece);
            }
            return true;
        }

        void LayTrack(float x, float z, float yaw, float curve, int pieces, int index)
        {
            float firstX = x;
            float firstZ = z;
            float firstYaw = yaw;
            for (int k = 0; k < pieces; k++)
            {
                bool last = k == pieces - 1;
                SetPiece(last ? "trilho_b" : "trilho_a", x, z, last ? yaw + 180f : yaw, 1f, 1f);
                Claim(x, z, 1.2f);
                if (k == 1) ParkCart(x, z, yaw, index % 2 == 0);
                Crawl(ref x, ref z, ref yaw, curve, railPiece);
            }
            float radians = firstYaw * Mathf.Deg2Rad;
            var side = new Vector2(Mathf.Cos(radians), -Mathf.Sin(radians));
            SetPiece("escora_a", firstX + Mathf.Sin(radians) * 1.4f, firstZ + Mathf.Cos(radians) * 1.4f, firstYaw, 1f, 0f);
            SetPiece(index % 2 == 0 ? "caixas_a" : "barris_a", firstX + side.x * 3f, firstZ + side.y * 3f, firstYaw + 40f, 1f, 0.9f);
            Claim(firstX + side.x * 3f, firstZ + side.y * 3f, 1.4f);
            SetPiece("poste_a", x - side.x * 1.7f, z - side.y * 1.7f, firstYaw + 90f, 1f, 0f);
            Claim(x - side.x * 1.7f, z - side.y * 1.7f, 0.4f);
            anchors.Add(new Vector3(firstX, firstZ, 2.5f));
        }

        void ParkCart(float x, float z, float yaw, bool upright)
        {
            if (upright)
            {
                Transform cart = SetPiece("carrinho_a", x, z, yaw, 1f, 1f);
                if (cart != null) cart.position += cart.up * 0.21f;
                return;
            }
            float radians = yaw * Mathf.Deg2Rad;
            x += Mathf.Cos(radians) * 2.1f;
            z -= Mathf.Sin(radians) * 2.1f;
            SetPiece("carrinho_b", x, z, yaw + 14f, 1f, 1f);
            Claim(x, z, 1.1f);
        }

        void LightShrines(System.Random random, PoiGenerator pois)
        {
            if (roadNetwork == null) return;
            for (int i = 0; i < roadNetwork.lines.Count; i++)
            {
                RoadLine line = roadNetwork.lines[i];
                if (line.points == null || line.points.Length < 2 || line.kind == RoadClass.Street || line.length < 40f) continue;
                int hand = random.Next(2) * 2 - 1;
                for (float s = Next(random, 18f, 52f); s < line.length - 14f; s += shrineGap * Next(random, 0.82f, 1.25f))
                {
                    hand = -hand;
                    Vector2 point = line.PointAt(s, out Vector2 way);
                    if (Aloft(line, s, GetHeight(point.x, point.y))) continue;
                    var side = new Vector2(-way.y, way.x) * hand;
                    Vector2 spot = point + side * (line.WidthAt(s) * 0.5f + 1.7f);
                    if (terrainShape.NadirAt(spot.x, spot.y) > 0.35f || Hushed(spot.x, spot.y) || pois != null && pois.IsInsidePoi(new Vector3(spot.x, 0f, spot.y), 2f)) continue;
                    if (Mathf.Abs(GetHeight(spot.x, spot.y) - GetHeight(point.x, point.y)) > 1.6f || GetHeight(spot.x, spot.y) < seaLevel + 0.8f) continue;
                    SetPiece("marco_a", spot.x, spot.y, Mathf.Atan2(-side.x, -side.y) * Mathf.Rad2Deg, 1f, 0f);
                    Claim(spot.x, spot.y, 0.6f);
                }
            }
        }

        void DressPonds(System.Random random, PoiGenerator pois)
        {
            for (int i = 0; i < terrainShape.pondCount; i++)
            {
                TerrainPond pond = terrainShape.Pond(i);
                int floated = 0;
                for (int attempt = 0; attempt < 90 && floated < pondLilies.Length; attempt++)
                {
                    float angle = Next(random, 0f, Mathf.PI * 2f);
                    float reach = Mathf.Sqrt((float)random.NextDouble()) * pond.radius;
                    float yaw = Next(random, 0f, 360f);
                    float scale = Next(random, 0.7f, 1.15f);
                    AbismoSprig sprig = cavernFlora.Find(pondLilies[floated]);
                    if (sprig == null) return;
                    if (Float(sprig.prefab, sprig.crown * scale, pond.center.x + Mathf.Cos(angle) * reach, pond.center.y + Mathf.Sin(angle) * reach, yaw, scale, 0f, pois)) floated++;
                }
            }
        }

        IEnumerator<LoadPause> DressCliffs(int worldSeed, PoiGenerator pois)
        {
            var random = new System.Random(WorldNoise.Combine(worldSeed, 8181));
            var kept = new HashSet<long>();
            int placed = 0;
            Physics.SyncTransforms();
            for (int attempt = 0; attempt < 30000 && placed < 820; attempt++)
            {
                if ((attempt & 255) == 255) yield return LoadPause.slice;
                float angle = Next(random, 0f, Mathf.PI * 2f);
                float reach = Mathf.Sqrt((float)random.NextDouble()) * (islandRadius - 34f);
                float roll = (float)random.NextDouble();
                float size = (float)random.NextDouble();
                float pick = (float)random.NextDouble();
                float x = Mathf.Cos(angle) * reach;
                float z = Mathf.Sin(angle) * reach;
                Vector3 normal = GetNormal(x, z);
                if (normal.y > 0.66f || GetHeight(x, z) < seaLevel + 1.2f || terrainShape.NadirAt(x, z) > 0.3f) continue;
                float fungus = terrainShape.FungusAt(x, z);
                float geode = terrainShape.GeodeAt(x, z);
                if (roll > 0.35f + 0.65f * Mathf.Max(fungus, geode) + 0.25f * fungus) continue;
                long key = SpacingKey(Mathf.FloorToInt(x / 5f), Mathf.FloorToInt(z / 5f));
                if (kept.Contains(key) || Hushed(x, z) || NearRoad(x, z, 3.5f) || terrainShape.NearStream(x, z, 6f) || pois != null && pois.IsInsidePoi(new Vector3(x, 0f, z), 1f)) continue;
                var outward = new Vector3(normal.x, 0f, normal.z);
                if (outward.sqrMagnitude < 0.05f) continue;
                outward.Normalize();
                var at = new Vector3(x, GetHeight(x, z), z);
                Face(ref at, ref normal, outward);
                bool dressed = pick < 0.52f && Drape(at, outward, pick < 0.34f ? "cortina_a" : "cortina_b", Mathf.Lerp(0.8f, 1.35f, size));
                if (!dressed && (geode > 0.35f || pick > (normal.y < 0.47f ? 0.86f : 0.7f))) dressed = Cling(at, normal, pick > 0.6f ? "veio_ciano" : "veio_rosa", Mathf.Lerp(0.9f, 2.1f, size));
                if (!dressed && normal.y < 0.47f && normal.y > -0.35f) dressed = Cling(at, normal, cliffFungi[(int)(pick * 31f) % cliffFungi.Length], Mathf.Lerp(0.8f, 1.5f, size)) || Cling(at, normal, "orelha_a", Mathf.Lerp(0.8f, 1.5f, size));
                if (!dressed) continue;
                kept.Add(key);
                placed++;
            }
        }

        static bool Touch(Vector3 from, Vector3 way, float reach, out RaycastHit hit) => Physics.Raycast(from, way, out hit, reach, Layers.groundMask, QueryTriggerInteraction.Ignore) && hit.collider.GetComponentInParent<ResourceNode>() == null;

        static void Face(ref Vector3 at, ref Vector3 normal, Vector3 outward)
        {
            Vector3 up = Vector3.up * 0.4f;
            if (!Touch(at + outward * wallProbe + up, -outward, wallProbe * 1.6f, out RaycastHit hit)) return;
            at = hit.point;
            normal = hit.normal;
        }

        bool Drape(Vector3 at, Vector3 outward, string id, float scale)
        {
            AbismoSprig sprig = cavernFlora.Find(id);
            if (sprig == null || !Touch(at + outward * wallProbe, -outward, wallProbe * 1.6f, out RaycastHit wall)) return false;
            Vector3 rim = wall.point;
            float face = wall.distance;
            bool found = false;
            for (float rise = rimStep; rise < rimReach && !found; rise += rimStep)
            {
                if (Touch(at + outward * wallProbe + Vector3.up * rise, -outward, wallProbe * 2f, out RaycastHit next) && next.distance < face + rimStep * 1.5f)
                {
                    face = next.distance;
                    rim = next.point;
                }
                else found = true;
            }
            if (!found) return false;
            Vector3 across = Vector3.Cross(Vector3.up, outward) * (sprig.near.bounds.extents.x * scale * 0.82f);
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 beside = rim + across * side + outward * wallProbe;
                if (!Touch(beside - Vector3.up * 0.7f, -outward, wallProbe * 1.5f, out RaycastHit edge) || Mathf.Abs(edge.distance - wallProbe) > 1.1f) return false;
                if (Touch(beside + Vector3.up * 1.4f, -outward, wallProbe * 1.5f, out RaycastHit above) && above.distance < wallProbe + 0.6f) return false;
            }
            float length = -sprig.near.bounds.min.y * scale;
            Vector3 low = rim - Vector3.up * (length * 0.7f);
            if (low.y < GetHeight(rim.x + outward.x * 2f, rim.z + outward.z * 2f) - length * 0.25f) return false;
            if (!Touch(low + outward * wallProbe, -outward, wallProbe * 2f, out RaycastHit under)) return false;
            Vector3 fall = under.point - rim;
            if (Vector3.Dot(fall, outward) < 0f) fall = Vector3.down;
            fall.Normalize();
            if (fall.y > -0.62f) return false;
            Vector3 front = Vector3.ProjectOnPlane(outward, fall).normalized;
            PlaceFeature(sprig.prefab, rim + front * 0.24f + Vector3.up * 0.12f, Quaternion.LookRotation(front, -fall), Vector3.one * scale, null);
            return true;
        }

        bool Cling(Vector3 at, Vector3 normal, string id, float scale)
        {
            AbismoSprig sprig = cavernFlora.Find(id);
            if (sprig == null || !Even(at, normal, sprig.near.bounds.extents.x * scale * 0.75f)) return false;
            PlaceFeature(sprig.prefab, at - normal * (0.1f * scale), Quaternion.LookRotation(normal, Vector3.up), Vector3.one * scale, null);
            return true;
        }

        static bool Even(Vector3 at, Vector3 normal, float half)
        {
            Vector3 across = Vector3.Cross(Vector3.up, normal).normalized * half;
            for (int side = -1; side <= 1; side += 2)
            {
                if (!Touch(at + across * side + normal * 4f, -normal, 7f, out RaycastHit hit) || Mathf.Abs(hit.distance - 4f) > 0.2f + half * 0.16f) return false;
            }
            return true;
        }

        void HangRoots(int worldSeed)
        {
            if (!hasCeiling || sprigField == null) return;
            AbismoSprig sprig = cavernFlora.Find("raiz_c");
            if (sprig == null) return;
            var random = new System.Random(WorldNoise.Combine(worldSeed, 8282));
            var tiles = new Dictionary<long, List<CombineInstance>>();
            for (int i = 0; i < 520; i++)
            {
                float angle = Next(random, 0f, Mathf.PI * 2f);
                float reach = Mathf.Sqrt((float)random.NextDouble()) * 560f;
                float yaw = Next(random, 0f, 360f);
                float grow = Next(random, 1.8f, 4.4f);
                float roll = (float)random.NextDouble();
                float x = Mathf.Cos(angle) * reach;
                float z = Mathf.Sin(angle) * reach;
                if (roll > 0.1f + 0.9f * terrainShape.FungusAt(x, z) || terrainShape.NadirAt(x, z) > 0.2f) continue;
                float top = CeilingAt(x, z);
                if (Physics.Raycast(new Vector3(x, top - 60f, z), Vector3.up, out RaycastHit vault, 110f, Layers.groundMask, QueryTriggerInteraction.Ignore)) top = vault.point.y;
                if (top - GetHeight(x, z) < 12f * grow + 22f) continue;
                long key = SpacingKey(Mathf.FloorToInt(x / rootTile), Mathf.FloorToInt(z / rootTile));
                if (!tiles.TryGetValue(key, out List<CombineInstance> list)) tiles[key] = list = new List<CombineInstance>();
                list.Add(new CombineInstance { mesh = sprig.middle, transform = Matrix4x4.TRS(new Vector3(x, top + 0.6f * grow, z), Quaternion.Euler(0f, yaw, 0f), Vector3.one * grow) });
            }
            foreach (KeyValuePair<long, List<CombineInstance>> tile in tiles)
            {
                var mesh = new Mesh { name = "RaizesDoTeto", indexFormat = IndexFormat.UInt32 };
                mesh.CombineMeshes(tile.Value.ToArray(), true, true, false);
                mesh.UploadMeshData(true);
                ownedAssets.Add(mesh);
                var holder = new GameObject("RaizesDoTeto") { layer = Layers.world };
                holder.transform.SetParent(propsRoot, false);
                holder.AddComponent<MeshFilter>().sharedMesh = mesh;
                var shown = holder.AddComponent<MeshRenderer>();
                shown.sharedMaterial = cavernFlora.flora;
                shown.shadowCastingMode = ShadowCastingMode.Off;
                shown.receiveShadows = false;
            }
        }
    }
}
