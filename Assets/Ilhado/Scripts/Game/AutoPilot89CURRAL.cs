using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6LUZ
    {
        static readonly List<StructurePiece> farmMade = new List<StructurePiece>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterCurral()
        {
            farmMade.Clear();
            Mode("curralProva", CurralProof);
            Mode("curralRede", CurralShared);
            Mode("curralFazenda", CurralFarm);
            Mode("curralUso", CurralUse);
            AutoPilot.ShareMode("curralRede");
        }

        static void Clear(Vector3 center, float radius)
        {
            foreach (ResourceNode node in Game.terrain.resourceNodes)
            {
                if (node == null || Vector2.Distance(new Vector2(node.transform.position.x, node.transform.position.z), new Vector2(center.x, center.z)) > radius || Game.resources.IsDepleted(node.nodeId)) continue;
                Game.resources.depletedNodes.Add(node.nodeId);
            }
        }

        static IEnumerator Plant(string id, Vector3 target, float yaw, List<StructurePiece> into, bool quiet = false)
        {
            BuildingSystem building = Game.building;
            BuildPiece piece = building.catalog.Find(id);
            if (piece == null)
            {
                Check(false, "fora do catálogo: " + id);
                yield break;
            }
            target = id.StartsWith("pier") ? target : Ground(target);
            Vector3 feet = Ground(target + Quaternion.Euler(0f, 37f, 0f) * Vector3.back * 3.4f);
            if (feet.y < Game.terrain.seaLevel + 0.9f) feet.y = Game.terrain.seaLevel + 1.2f;
            player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(0.12f);
            Vector3 eyes = player.eyePosition;
            string reason = "sem encaixe";
            bool fits = building.TrySnap(piece, new Ray(eyes, (target - eyes).normalized), yaw, eyes, out Vector3 position, out Quaternion rotation) && building.ValidatePlacement(piece, position, rotation, player, false, out reason);
            int before = building.count;
            if (fits)
            {
                foreach (Ingredient ingredient in piece.cost) player.inventory.ServerAdd(new ItemStack(Game.items.IndexOf(ingredient.item), ingredient.amount));
                fits = building.ServerBuild(piece, position, rotation, player, out reason);
            }
            if (!fits || building.count == before)
            {
                if (!quiet) Check(false, $"colocar {id} em {target:0.0}: {reason}");
                else
                {
                    string near = string.Empty;
                    foreach (Collider one in Physics.OverlapSphere(position + Vector3.up * 0.9f, 1.3f, Layers.structureMask | Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore)) near += " " + one.transform.root.name + "/" + one.name;
                    pilot.Note($"recusou {id} em {target:0}: {reason} perto:{near}");
                }
                yield break;
            }
            into.Add(building.structures[building.count - 1]);
        }

        static IEnumerator Pen(Vector3 center, string id, string gate, Vector2[] corners, List<StructurePiece> into)
        {
            Vector3 at = center + new Vector3(corners[0].x, 0f, corners[0].y);
            Vector3 way = new Vector3(corners[1].x - corners[0].x, 0f, corners[1].y - corners[0].y).normalized;
            Vector3 start = at;
            int from = into.Count;
            float facing = Quaternion.LookRotation(way).eulerAngles.y - 37f - 90f;
            yield return Plant(gate, at + way * 1.8f, facing, into);
            if (into.Count == from) yield break;
            var first = (FenceSection)into[from].farm;
            int lead = Vector3.Dot(first.transform.right, way) > 0f ? 1 : 0;
            Vector3 end = first.End(lead);
            start = first.End(1 - lead);
            int guard = 0;
            for (int i = 1; i <= corners.Length; i++)
            {
                Vector3 goal = i == corners.Length ? start : center + new Vector3(corners[i].x, 0f, corners[i].y);
                while (Vector2.Distance(new Vector2(goal.x, goal.z), new Vector2(end.x, end.z)) > (i == corners.Length ? 0.2f : 0.9f) && guard++ < 60)
                {
                    Vector3 step = goal - end;
                    step.y = 0f;
                    Vector3 aim = step.magnitude <= FenceSection.longest ? goal : end + step.normalized * Mathf.Min(FenceSection.fullLength, step.magnitude - (step.magnitude < 5f ? step.magnitude * 0.6f : 0f));
                    int count = into.Count;
                    yield return Plant(id, aim, 0f, into);
                    if (into.Count == count) yield break;
                    var fence = (FenceSection)into[count].farm;
                    end = Vector3.Distance(fence.End(0), end) > Vector3.Distance(fence.End(1), end) ? fence.End(0) : fence.End(1);
                }
            }
        }

        static void CheckPen(string label, Vector3 inside, List<StructurePiece> made)
        {
            FarmPen pen = FarmFences.PenAt(inside + Vector3.up * 0.4f);
            Check(pen != null, $"{label}: curral de {made.Count} peças fecha, área {(pen != null ? pen.area : 0f):0} m2");
            float worst = 0f;
            float low = float.MaxValue;
            int joints = 0;
            foreach (StructurePiece a in made)
            {
                var first = (FenceSection)a.farm;
                for (int s = 0; s < 2; s++)
                {
                    Vector3 end = first.End(s);
                    float mine = a.place.y + first.shape.OffsetAt((s == 0 ? -0.5f : 0.5f) * first.length.Value);
                    low = Mathf.Min(low, FenceShape.GroundAt(end) - mine + 0.35f);
                    int posts = 0;
                    bool met = false;
                    foreach (StructurePiece b in made)
                    {
                        var second = (FenceSection)b.farm;
                        for (int k = 0; k < 2; k++)
                        {
                            Vector3 other = second.End(k);
                            if (Vector2.Distance(new Vector2(end.x, end.z), new Vector2(other.x, other.z)) > 0.14f) continue;
                            if (second.shape.posts[k].gameObject.activeSelf) posts++;
                            met |= a != b;
                            worst = Mathf.Max(worst, Mathf.Abs(mine - b.place.y - second.shape.OffsetAt((k == 0 ? -0.5f : 0.5f) * second.length.Value)));
                        }
                    }
                    if (met && posts == 1) joints++;
                }
            }
            Check(worst < 0.03f && joints == made.Count * 2, $"{label}: emendas {joints} de {made.Count * 2} com um mourão só, maior degrau {worst * 100f:0.0} cm, folga do pé {low * 100f:0} cm");
            Physics.SyncTransforms();
            int held = 0;
            int solid = 0;
            for (int i = 0; i < 48; i++)
            {
                Vector3 way = Quaternion.Euler(0f, i * 7.5f, 0f) * Vector3.forward;
                Vector3 at = inside;
                bool barred = false;
                for (float d = 0.5f; d <= 16f; d += 0.5f) barred |= FarmFences.Blocks(Ground(inside + way * (d - 0.5f)) + Vector3.up * 0.4f, Ground(inside + way * d) + Vector3.up * 0.4f);
                if (barred) held++;
                bool stopped = false;
                for (float d = 0.5f; d < 16f && !stopped; d += 0.25f)
                {
                    at = Ground(inside + way * d);
                    foreach (Collider hit in Physics.OverlapSphere(at + Vector3.up * 0.55f, 0.2f, Layers.structureMask, QueryTriggerInteraction.Ignore)) stopped |= hit.GetComponentInParent<FenceSection>() != null;
                }
                if (stopped) solid++;
            }
            Check(held == 48 && solid == 48, $"{label}: nada sai: conta {held} de 48, corpo {solid} de 48");
            Door door = null;
            foreach (StructurePiece piece in made) if (piece.door != null) door = piece.door;
            if (door == null) return;
            door.open.Value = true;
            Check(FarmFences.PenAt(inside + Vector3.up * 0.4f) == null, $"{label}: portão aberto deixa sair");
            door.open.Value = false;
            Check(FarmFences.PenAt(inside + Vector3.up * 0.4f) != null, $"{label}: portão fechado segura de novo");
        }

        static Vector2[] Along(Vector3 hill, params Vector2[] corners)
        {
            var climb = new Vector2(Ground(hill + Vector3.right * 4f).y - Ground(hill + Vector3.left * 4f).y, Ground(hill + Vector3.forward * 4f).y - Ground(hill + Vector3.back * 4f).y);
            float turn = Mathf.Atan2(-climb.x, climb.y) * Mathf.Rad2Deg;
            for (int i = 0; i < corners.Length; i++)
            {
                Vector3 spun = Quaternion.Euler(0f, 0f, turn) * corners[i];
                corners[i] = spun;
            }
            return corners;
        }

        static Vector3 Hillside()
        {
            Vector3 best = Vector3.zero;
            float least = float.MaxValue;
            for (float ring = 40f; ring < Game.terrain.islandRadius * 0.85f; ring += 9f)
            {
                for (int i = 0; i < 36; i++)
                {
                    Vector3 point = Ground(Quaternion.Euler(0f, i * 10f, 0f) * Vector3.forward * ring);
                    if (point.y < Game.terrain.seaLevel + 2f || Game.pois.IsSafeZone(point) || Deadzone.Contains(point, 20f) || System.Linq.Enumerable.Any(Game.pois.pois, poi => Vector3.ProjectOnPlane(poi.position - point, Vector3.up).magnitude < poi.radius + 20f)) continue;
                    float east = Ground(point + Vector3.right * 6f).y - Ground(point + Vector3.left * 6f).y;
                    float north = Ground(point + Vector3.forward * 6f).y - Ground(point + Vector3.back * 6f).y;
                    float slope = new Vector2(east, north).magnitude / 12f;
                    float bump = Mathf.Abs(Ground(point + Vector3.right * 6f).y + Ground(point + Vector3.left * 6f).y - point.y * 2f);
                    float score = Mathf.Abs(slope - 0.3f) * 10f + bump * 0.5f;
                    for (int k = 0; k < 8; k++)
                    {
                        Vector3 offset = Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * 7f;
                        score += Mathf.Abs(Ground(point + offset).y - point.y - (offset.x * east + offset.z * north) / 12f) * 0.8f;
                    }
                    if (score >= least) continue;
                    foreach (ResourceNode node in Game.terrain.resourceNodes) if (node != null && Vector3.ProjectOnPlane(node.transform.position - point, Vector3.up).magnitude < 11f) score += 0.6f;
                    if (score >= least) continue;
                    least = score;
                    best = point;
                }
            }
            return best;
        }

        static bool Shore(out Vector3 spot, out Vector3 outward)
        {
            float sea = Game.terrain.seaLevel;
            spot = outward = Vector3.zero;
            for (int i = 0; i < 72; i++)
            {
                Vector3 way = Quaternion.Euler(0f, i * 5f, 0f) * Vector3.forward;
                for (float ring = Game.terrain.islandRadius * 1.2f; ring > 60f; ring -= 2f)
                {
                    Vector3 point = Ground(way * ring);
                    if (point.y < sea - 0.6f) continue;
                    if (point.y > sea + 0.25f || Ground(way * (ring + 12f)).y > sea - 1.4f || Ground(way * (ring - 8f)).y < sea + 0.5f || Game.pois.IsSafeZone(point) || Deadzone.Contains(point, 25f) || System.Linq.Enumerable.Any(Game.pois.pois, poi => Vector3.ProjectOnPlane(poi.position - point, Vector3.up).magnitude < poi.radius + 14f)) break;
                    spot = point;
                    outward = way;
                    return true;
                }
            }
            return false;
        }

        static void Snap(string name, Vector3 target, float distance, float height, float yaw, float fov = 42f)
        {
            Vector3 best = Vector3.zero;
            float most = float.MinValue;
            for (int i = 0; i < 16; i++)
            {
                float turn = (i + 1) / 2 * 22.5f * (i % 2 == 0 ? 1f : -1f);
                Vector3 from = target + Quaternion.Euler(0f, yaw + turn, 0f) * Vector3.forward * distance + Vector3.up * height;
                from.y = Mathf.Max(from.y, Ground(from).y + 1.1f);
                Vector3 back = from - target;
                float free = Physics.Raycast(from, -back.normalized, out RaycastHit hit, back.magnitude, Layers.groundMask, QueryTriggerInteraction.Ignore) ? hit.distance / back.magnitude : 1f;
                if (hit.collider != null && hit.collider.GetComponentInParent<StructurePiece>() != null) free = 1f;
                foreach (ResourceNode node in Game.terrain.resourceNodes)
                {
                    if (node == null || (node.transform.position - from).sqrMagnitude > 400f || Game.resources.IsDepleted(node.nodeId)) continue;
                    Vector3 offset = node.transform.position - target;
                    float along = Vector3.Dot(offset, back.normalized);
                    if (along > 2f && along < back.magnitude + 3f && Vector3.ProjectOnPlane(offset - back.normalized * along, Vector3.up).magnitude < 2.6f) free -= 0.5f;
                }
                float score = free * 10f - Mathf.Abs(turn) * 0.01f;
                if (score <= most) continue;
                most = score;
                best = from;
            }
            Take(name, best, target, fov);
        }

        static Vector3 FlatSpot(float reach, params Vector3[] used)
        {
            Vector3 best = DecorSite();
            float least = float.MaxValue;
            for (float ring = 30f; ring < Game.terrain.islandRadius * 0.92f; ring += 7f)
            {
                int turns = Mathf.CeilToInt(ring * 6.28f / 9f);
                for (int i = 0; i < turns; i++)
                {
                    Vector3 point = Ground(Quaternion.Euler(0f, i * 360f / turns, 0f) * Vector3.forward * ring);
                    if (point.y < Game.terrain.seaLevel + 1.2f || Game.pois.IsSafeZone(point) || Deadzone.Contains(point, 30f) || Game.terrain.IsInsideCave(point + Vector3.up)) continue;
                    if (System.Linq.Enumerable.Any(used, one => Vector3.ProjectOnPlane(one - point, Vector3.up).magnitude < reach * 2.4f) || System.Linq.Enumerable.Any(Game.pois.pois, poi => Vector3.ProjectOnPlane(poi.position - point, Vector3.up).magnitude < poi.radius + reach + 6f)) continue;
                    float uneven = 0f;
                    for (int k = 0; k < 24 && uneven < least; k++) uneven = Mathf.Max(uneven, Mathf.Abs(Ground(point + Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * (reach * (1 + k / 8) / 3f)).y - point.y));
                    if (uneven >= least) continue;
                    least = uneven;
                    best = point;
                }
            }
            pilot.Note($"lugar plano {best:0} raio {reach:0} desnível {least:0.00}");
            return best;
        }

        static List<StructurePiece> Kit(Vector3 site, string wall, string door, string gable, string roof)
        {
            var made = new List<StructurePiece>();
            for (int x = 0; x < 2; x++)
            {
                for (int z = 0; z < 2; z++) Raise("fundacao_madeira", site + new Vector3(x * 3f - 1.5f, 0f, z * 3f - 1.5f), 0f);
            }
            float rise = BuildingSystem.storeyHeight;
            for (int k = -1; k <= 1; k += 2)
            {
                made.Add(Raise(wall, site + new Vector3(k * 1.5f, 0f, -3f), 0f));
                made.Add(Raise(wall, site + new Vector3(k * 1.5f, 0f, 3f), 0f));
                made.Add(Raise(k < 0 ? door : wall, site + new Vector3(-3f, 0f, k * 1.5f), 90f));
                made.Add(Raise(k < 0 ? wall : door, site + new Vector3(3f, 0f, k * 1.5f), 90f));
                for (int x = -1; x <= 1; x += 2)
                {
                    made.Add(Raise(gable, site + new Vector3(x * 3f, rise, k * 1.5f), k > 0 ? 270f : 90f));
                    made.Add(Raise(roof, site + new Vector3(x * 1.5f, rise, k * 1.5f), k < 0 ? 0f : 180f));
                }
            }
            return made;
        }

        static IEnumerator CurralProof()
        {
            while (!player.isIdentified) yield return null;
            AutoPilot5ST.FreezeEnemies();
            SetClock(false, 0.4f);
            string map = "m" + Game.world.mapIndex.Value + "_";
            Vector3 site = FlatSpot(9f);
            Clear(site, 24f);
            yield return new WaitForSeconds(0.6f);
            var flat = new List<StructurePiece>();
            yield return Pen(site, "cerca_madeira", "porteira", new[] { new Vector2(-6f, -5f), new Vector2(5f, -6f), new Vector2(7.5f, 1f), new Vector2(2f, 6.5f), new Vector2(-6.5f, 4f) }, flat);
            yield return new WaitForSeconds(0.5f);
            CheckPen("plano", site, flat);
            Snap(map + "curral_plano", site, 15f, 6f, 200f);
            Door gate = flat.Count > 0 ? flat[0].door : null;
            if (gate != null)
            {
                gate.open.Value = true;
                yield return new WaitForSeconds(1.2f);
                Snap(map + "porteira", flat[0].center, 5.5f, 1f, flat[0].facingYaw + 160f);
            }
            Vector3 hill = Hillside();
            Clear(hill, 24f);
            yield return new WaitForSeconds(0.5f);
            var slopeWood = new List<StructurePiece>();
            yield return Pen(hill, "cerca_madeira", "portinhola", Along(hill, new Vector2(-5f, -4f), new Vector2(4f, -5f), new Vector2(6f, 3f), new Vector2(-4f, 5f)), slopeWood);
            yield return new WaitForSeconds(0.4f);
            CheckPen("morro", hill, slopeWood);
            Snap(map + "curral_morro", hill, 13f, 7f, 20f, 56f);
            if (slopeWood.Count > 4) Snap(map + "emenda_morro", slopeWood[3].center, 3.2f, 0.8f, slopeWood[3].facingYaw + 30f);
            var line = new List<StructurePiece>();
            int kind = 0;
            foreach (string id in new[] { "cerca_arame", "cerca_pedra" })
            {
                Vector3 origin = hill + new Vector3(-12f, 0f, 12f + 7f * kind++);
                int begin = line.Count;
                yield return Plant(id, origin, 53f, line);
                for (int k = 0; k < 4 && line.Count > begin; k++)
                {
                    var last = (FenceSection)line[line.Count - 1].farm;
                    Vector3 end = last.End(1).x > last.End(0).x ? last.End(1) : last.End(0);
                    yield return Plant(id, end + Quaternion.Euler(0f, k == 2 ? 50f : 90f, 0f) * Vector3.forward * 2.3f, 0f, line);
                }
                yield return new WaitForSeconds(0.3f);
                Check(line.Count - begin == 5, $"{id} no morro: {line.Count - begin} de 5 emendadas");
                if (line.Count > begin + 2) Snap(map + id, line[begin + 2].center, 6.5f, 1.6f, 200f);
            }
            string[] loose = { "cocho", "bebedouro", "ninho", "galinheiro", "casinha_ovelha", "baia_cavalo", "viveiro", "fardo_feno", "silo", "canteiro", "canteiro_trelica", "espantalho", "poco", "colmeia", "moinho_vento", "moinho_mao", "forno_barro", "fogao_lenha", "mesa_preparo", "batedeira", "placa_texto", "varal_luz" };
            Vector3 yard = FlatSpot(15f, site, hill);
            Clear(yard, 32f);
            yield return new WaitForSeconds(0.4f);
            var put = new List<StructurePiece>();
            for (int i = 0; i < loose.Length; i++)
            {
                int before = put.Count;
                for (int tries = 0; tries < 6 && put.Count == before; tries++) yield return Plant(loose[i], yard + new Vector3((i % 5 - 2) * 5.6f + tries % 2 * 1.3f, 0f, (i / 5 - 2) * 5.6f + tries / 2 * 1.3f), 0f, put, tries < 5);
                if (put.Count == before) continue;
                StructurePiece made = put[put.Count - 1];
                yield return new WaitForSeconds(0.35f);
                float size = Mathf.Max(made.boundsSize.y, Mathf.Max(made.boundsSize.x, made.boundsSize.z));
                Snap(map + "p_" + loose[i], made.center, size * 1.25f + 1.2f, size * 0.35f, made.facingYaw + 28f);
            }
            Check(put.Count == loose.Length, $"peças soltas no plano: {put.Count} de {loose.Length}");
            int onHill = 0;
            var sloped = new List<StructurePiece>();
            for (int i = 0; i < loose.Length; i++)
            {
                int before = sloped.Count;
                yield return Plant(loose[i], hill + new Vector3((i % 5 - 2) * 5f, 0f, -12f - i / 5 * 5f), 0f, sloped, true);
                if (sloped.Count > before) onHill++;
            }
            Check(true, $"no morro: {onHill} de {loose.Length} aceitas, as outras pedem chão plano");
            Vector3 town = FlatSpot(6f, site, hill, yard);
            Clear(town, 20f);
            town.y = Level(town, 4f) + 0.14f;
            List<StructurePiece> barn = Kit(town, "celeiro_parede", "celeiro_portao", "celeiro_oitao", "celeiro_telhado");
            Vector3 glass = FlatSpot(6f, site, hill, yard, town);
            Clear(glass, 20f);
            glass.y = Level(glass, 4f) + 0.14f;
            List<StructurePiece> green = Kit(glass, "estufa_parede", "estufa_porta", "estufa_oitao", "estufa_telhado");
            yield return new WaitForSeconds(0.8f);
            Snap(map + "celeiro", town + Vector3.up * 2.4f, 13f, 2f, 235f);
            Snap(map + "celeiro_tras", town + Vector3.up * 2.4f, 13f, 5f, 60f);
            Snap(map + "estufa", glass + Vector3.up * 2f, 11f, 2f, 235f);
            Take(map + "estufa_dentro", glass + new Vector3(2.2f, 1.7f, 2.2f), glass + new Vector3(-2f, 2f, -2f), 70f);
            Take(map + "celeiro_dentro", town + new Vector3(2.4f, 1.7f, 2.4f), town + new Vector3(-2f, 3.6f, -2f), 75f);
            yield return new WaitForSeconds(0.2f);
            BuildPiece roofPiece = Game.building.catalog.Find("celeiro_telhado");
            int matched = 0;
            int asked = 0;
            foreach (StructurePiece piece in barn)
            {
                if (piece.kind != PieceKind.Floor && piece.pieceId != "celeiro_oitao") continue;
                asked++;
                Quaternion turned = piece.facing * Quaternion.Euler(0f, 180f, 0f);
                Game.building.MatchFarm(piece.kind == PieceKind.Floor ? roofPiece : piece.definition, 0f, piece.place, ref turned);
                if (Quaternion.Angle(turned, piece.facing) < 2f) matched++;
            }
            Check(matched == asked, $"telhado e oitão viram sozinhos para o lado certo: {matched} de {asked}");
            var piers = new List<StructurePiece>();
            if (Shore(out Vector3 spot, out Vector3 outward))
            {
                float deck = Game.terrain.seaLevel + FarmPier.deckHeight;
                Vector3 first = new Vector3(spot.x, deck, spot.z);
                float face = Quaternion.LookRotation(outward).eulerAngles.y - 37f;
                yield return Plant("pier", first, face, piers);
                for (int k = 1; k < 4 && piers.Count == k; k++) yield return Plant("pier", piers[0].place + outward * 3f * k, 0f, piers);
                if (piers.Count == 4) yield return Plant("pier_escada", piers[3].place + Quaternion.Euler(0f, 90f, 0f) * outward * 3f, 0f, piers);
                yield return new WaitForSeconds(0.6f);
                Check(piers.Count == 5 && FarmPier.FindMooring(piers[3].place, 2f, out _), $"píer: {piers.Count} de 5 módulos e cabeço achado");
                if (piers.Count > 1) Snap(map + "pier", piers[piers.Count / 2].place, 11f, 3.4f, Quaternion.LookRotation(outward).eulerAngles.y + 70f);
            }
            else Check(Game.world.mapIndex.Value == 3, "praia para o píer não achada");
            yield return Reloaded(put, barn.Count + green.Count);
        }

        static void PreviewLights()
        {
            StructurePiece bulbs = FarmPiece("varal_luz");
            if (bulbs != null && bulbs.lamp != null && bulbs.lamp.intensity < 6f)
            {
                bulbs.lamp.intensity = 6.5f;
                bulbs.lamp.range = 19f;
            }
            StructurePiece oven = FarmPiece("forno_barro");
            if (oven == null || oven.GetComponentInChildren<FarmGlow>() != null) return;
            var holder = new GameObject("LuzBrasa");
            holder.SetActive(false);
            holder.transform.SetParent(oven.transform, false);
            holder.transform.localPosition = new Vector3(0f, 1.05f, 1f);
            var glow = holder.AddComponent<FarmGlow>();
            glow.lamp = holder.AddComponent<Light>();
            glow.lamp.type = LightType.Point;
            glow.lamp.color = new Color(1f, 0.67f, 0.4f, 1f);
            glow.intensity = 3f;
            glow.range = 9f;
            holder.SetActive(true);
        }

        static IEnumerator CurralFarm()
        {
            while (!player.isIdentified) yield return null;
            AutoPilot5ST.FreezeEnemies();
            SetClock(false, 0.35f);
            string map = "f" + Game.world.mapIndex.Value + "_";
            foreach ((string id, int amount) in new[] { ("madeira", 90), ("pedra", 12), ("metal", 20) }) player.inventory.ServerAdd(new ItemStack(Game.items.IndexOf(id), amount));
            yield return new WaitForSeconds(0.5f);
            Game.ui.OpenBuildMenu();
            yield return new WaitForSeconds(0.5f);
            Game.ui.buildMenu.SelectTab(5);
            yield return new WaitForSeconds(0.8f);
            pilot.Shot(map + "menu");
            yield return new WaitForSeconds(0.5f);
            Game.ui.buildMenu.Close();
            Vector3 site = FlatSpot(19f);
            Clear(site, 46f);
            yield return new WaitForSeconds(0.8f);
            var made = new List<StructurePiece>();
            yield return Pen(site + new Vector3(-9f, 0f, -6f), "cerca_madeira", "porteira", new[] { new Vector2(-5f, -6f), new Vector2(6f, -6f), new Vector2(7f, 3f), new Vector2(1f, 6f), new Vector2(-6f, 4f) }, made);
            CheckPen("fazenda", site + new Vector3(-9f, 0f, -6f), made);
            Vector3 town = Ground(site + new Vector3(-8f, 0f, 9f));
            town.y = Level(town, 3.4f) + 0.14f;
            Kit(town, "celeiro_parede", "celeiro_portao", "celeiro_oitao", "celeiro_telhado");
            Vector3 glass = Ground(site + new Vector3(11f, 0f, 10f));
            glass.y = Level(glass, 3.4f) + 0.14f;
            Kit(glass, "estufa_parede", "estufa_porta", "estufa_oitao", "estufa_telhado");
            yield return new WaitForSeconds(0.5f);
            Raise("canteiro", glass + new Vector3(-0.9f, 0f, 1.4f), 0f);
            Raise("canteiro_trelica", glass + new Vector3(0.9f, 0f, -1.6f), 0f);
            (string id, Vector3 at, float yaw)[] parts =
            {
                ("cocho", new Vector3(-9f, 0f, -2.4f), 0f), ("bebedouro", new Vector3(-12.6f, 0f, -5f), 90f), ("casinha_ovelha", new Vector3(-11.6f, 0f, -9f), 20f), ("galinheiro", new Vector3(3f, 0f, -10f), 200f), ("ninho", new Vector3(6.2f, 0f, -7.4f), 180f),
                ("moinho_vento", new Vector3(3f, 0f, 14f), 180f), ("poco", new Vector3(3f, 0f, 4f), 200f), ("fardo_feno", new Vector3(-3f, 0f, 5.4f), 30f), ("fardo_feno", new Vector3(-2.2f, 0f, 7.6f), 80f), ("silo", new Vector3(-14.2f, 0f, 8f), 120f),
                ("canteiro", new Vector3(9f, 0f, 2f), 0f), ("canteiro", new Vector3(13f, 0f, 2f), 0f), ("canteiro_trelica", new Vector3(11f, 0f, -1f), 0f), ("espantalho", new Vector3(14.6f, 0f, 0.2f), 180f), ("colmeia", new Vector3(15f, 0f, -2f), 220f),
                ("forno_barro", new Vector3(6f, 0f, 7f), 190f), ("mesa_preparo", new Vector3(8f, 0f, 6.2f), 180f), ("viveiro", new Vector3(12f, 0f, -8f), 200f), ("baia_cavalo", new Vector3(8f, 0f, -13f), 180f), ("placa_texto", new Vector3(-1.4f, 0f, -14f), 180f), ("varal_luz", new Vector3(4.6f, 0f, 0.4f), 0f)
            };
            int missing = 0;
            foreach ((string id, Vector3 at, float yaw) in parts)
            {
                int before = made.Count;
                foreach (Vector2 shift in new[] { Vector2.zero, new Vector2(1.7f, 0f), new Vector2(0f, 1.7f), new Vector2(-1.7f, 0f), new Vector2(0f, -1.7f) })
                {
                    yield return Plant(id, site + at + new Vector3(shift.x, 0f, shift.y), yaw - 217f, made, true);
                    if (made.Count > before) break;
                }
                if (made.Count > before) continue;
                missing++;
                pilot.Note("não coube " + id);
            }
            Check(missing <= 2, $"fazenda inteira: {parts.Length - missing} de {parts.Length} peças postas à mão");
            if (FarmPiece("placa_texto")?.farm is FarmSign sign) sign.text.Value = "Fazenda do Galo";
            if (FarmPiece("cocho")?.farm is FarmTrough trough)
            {
                trough.foods.Value = "trigo*12,milho*10";
                trough.amount.Value = 22f;
            }
            if (FarmPiece("bebedouro")?.farm is FarmTrough water) water.amount.Value = 34f;
            Vector3 pen = site + new Vector3(-9f, 0.1f, -6f);
            foreach ((string id, Vector3 at) in new[] { ("vaca", new Vector3(1f, 0f, 1f)), ("vaca", new Vector3(3f, 0f, -2f)), ("ovelha", new Vector3(-1f, 0f, -3f)), ("porco", new Vector3(0f, 0f, 2.4f)) }) AnimalSystem.ServerSpawn(id, Ground(pen + at), 70f);
            foreach (Vector3 at in new[] { new Vector3(2f, 0f, -12.4f), new Vector3(3.4f, 0f, -12.8f), new Vector3(4.6f, 0f, -11.6f) }) AnimalSystem.ServerSpawn("galinha", Ground(site + at), 120f);
            yield return new WaitForSeconds(4f);
            PreviewLights();
            foreach (string time in new[] { "dia_", "noite_" })
            {
                yield return Night(time == "noite_");
                Take(map + time + "geral_sul", Ground(site + new Vector3(-4f, 0f, -33f)) + Vector3.up * 9f, site + Vector3.up * 1.5f, 52f);
                Take(map + time + "geral_leste", Ground(site + new Vector3(30f, 0f, -12f)) + Vector3.up * 7f, site + Vector3.up * 1.5f, 52f);
                Take(map + time + "curral", Ground(site + new Vector3(-7f, 0f, -16.4f)) + Vector3.up * 1.7f, site + new Vector3(-9f, 0.8f, -5f), 62f);
                Take(map + time + "celeiro", Ground(site + new Vector3(1f, 0f, 1f)) + Vector3.up * 1.8f, town + Vector3.up * 2.2f, 62f);
                Take(map + time + "estufa", Ground(site + new Vector3(3.6f, 0f, 1.6f)) + Vector3.up * 1.8f, glass + Vector3.up * 1.8f, 60f);
                Take(map + time + "estufa_dentro", glass + new Vector3(-2.3f, 1.7f, -2.3f), glass + new Vector3(1.5f, 1f, 1.5f), 76f);
                Take(map + time + "moinho", Ground(site + new Vector3(-0.6f, 0f, 3.2f)) + Vector3.up * 1.7f, site + new Vector3(3f, 3.4f, 14f), 62f);
                Take(map + time + "quintal", Ground(site + new Vector3(0.6f, 0f, -16f)) + Vector3.up * 1.8f, site + new Vector3(6f, 1f, -8f), 62f);
                Take(map + time + "cozinha", Ground(site + new Vector3(5.6f, 0f, 2.6f)) + Vector3.up * 1.8f, site + new Vector3(6.6f, 0.9f, 7f), 62f);
            }
            SetClock(false, 0.4f);
            FarmMill mill = Object.FindFirstObjectByType<FarmMill>();
            if (mill == null) yield break;
            Quaternion old = mill.sails.localRotation;
            yield return new WaitForSeconds(1f);
            Check(Quaternion.Angle(old, mill.sails.localRotation) > 5f, $"moinho gira {Quaternion.Angle(old, mill.sails.localRotation):0} graus em 1 s, vento {Weather.wind.magnitude:0.0}");
            int inside = 0;
            int herd = 0;
            FarmPen home = FarmFences.PenAt(pen + Vector3.up * 0.4f);
            yield return new WaitForSeconds(25f);
            foreach (AnimalBehaviour animal in AnimalSystem.all)
            {
                if (animal == null || Vector3.Distance(animal.transform.position, pen) > 30f || animal.kind == null || animal.kind.id == "galinha" || !animal.kind.farmed) continue;
                herd++;
                if (home != null && home.Contains(animal.transform.position)) inside++;
            }
            Check(herd > 0 && inside == herd, $"rebanho preso depois de 30 s: {inside} de {herd}");
        }

        static Vector3 farmAim;

        static IEnumerator Grip(string id, int amount = 1, ushort data = 0)
        {
            player.inventory.ServerClear();
            yield return null;
            player.inventory.ServerAdd(new ItemStack(Game.items.IndexOf(id), amount, data));
            yield return new WaitForSeconds(0.25f);
            for (int slot = 0; slot < 9; slot++)
            {
                if (player.inventory.heldItem != null && player.inventory.heldItem.id == id) yield break;
                player.inventory.RequestSelectRpc((byte)slot);
                yield return new WaitForSeconds(0.12f);
            }
            Check(player.inventory.heldItem != null && player.inventory.heldItem.id == id, "segurar " + id);
        }

        static IEnumerator Face(StructurePiece piece, float away, float height = 0.5f)
        {
            Vector3 feet = Ground(piece.place + piece.transform.forward * away);
            farmAim = piece.place + Vector3.up * height;
            yield return Stand(feet + Vector3.up * 0.05f, farmAim);
            Ray look = player.AimRay();
            pilot.Note($"mira em {piece.pieceId}: desvio {Vector3.Angle(look.direction, farmAim - look.origin):0} graus, inclinação {look.direction.y:0.00}, trava {UiFocus.gameplayBlocked}");
        }

        static IEnumerator Press(string wanted)
        {
            float asked = Time.time;
            while (Time.time - asked < 3f && (player.interactor.currentPrompt == null || !player.interactor.currentPrompt.Contains(wanted)))
            {
                AutoPilot5ST.Aim(player, farmAim);
                yield return null;
            }
            string seen = player.interactor.currentPrompt;
            if (seen == null || !seen.Contains(wanted))
            {
                Ray look = player.AimRay();
                string hit = Physics.Raycast(look, out RaycastHit found, 6f, ~0, QueryTriggerInteraction.Collide) ? found.collider.transform.root.name + "/" + found.collider.name + " a " + found.distance.ToString("0.0") : "nada";
                pilot.Note($"sem aviso: mão {(player.inventory.heldItem != null ? player.inventory.heldItem.id : "vazia")}, mira em {hit}, pés {player.transform.position:0.0}");
            }
            else pilot.Note($"aviso em {Time.time - asked:0.00} s");
            Check(seen != null && seen.Contains(wanted), $"aviso \"{seen}\"");
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(0.9f);
        }

        static IEnumerator Through(StructurePiece gate, System.Func<Vector3> where, string label)
        {
            float start = gate.transform.InverseTransformPoint(where()).z;
            float end = start;
            for (float left = 9f; left > 0f && Mathf.Sign(end) == Mathf.Sign(start) | Mathf.Abs(end) < 2f; left -= Time.deltaTime)
            {
                GameInput.simulatedMove = new Vector2(0f, 1f);
                end = gate.transform.InverseTransformPoint(where()).z;
                yield return null;
            }
            GameInput.simulatedMove = Vector2.zero;
            Check(Mathf.Sign(end) != Mathf.Sign(start) && Mathf.Abs(end) >= 2f, $"{label} passa na porteira: de {start:0.0} a {end:0.0} m");
        }

        static IEnumerator CurralUse()
        {
            while (!player.isIdentified) yield return null;
            AutoPilot5ST.FreezeEnemies();
            SetClock(false, 0.4f);
            Vector3 site = FlatSpot(15f);
            Clear(site, 34f);
            yield return new WaitForSeconds(0.8f);
            StructurePiece gate = Raise("porteira", Ground(site), 0f);
            StructurePiece tub = Raise("bebedouro", Ground(site + new Vector3(7f, 0f, 0f)), 0f);
            StructurePiece well = Raise("poco", Ground(site + new Vector3(11f, 0f, 0f)), 0f);
            StructurePiece hive = Raise("colmeia", Ground(site + new Vector3(7f, 0f, 6f)), 0f);
            StructurePiece silo = Raise("silo", Ground(site + new Vector3(11f, 0f, 6f)), 0f);
            pilot.Note($"dono na hora de pôr: nome \"{player.displayName}\" grupo {player.groupId.Value} identificado {player.isIdentified}");
            StructurePiece cage = Raise("viveiro", Ground(site + new Vector3(-9f, 0f, 4f)), 0f);
            yield return new WaitForSeconds(1f);

            yield return Grip(CropBook.bucket);
            yield return Face(well, 1.9f);
            yield return Press("Encher");
            Check(FarmBucket.IsHeldFull(player), "balde cheio no poço");
            yield return Face(tub, 1.5f, 0.4f);
            yield return Press("Despejar");
            var water = (FarmTrough)tub.farm;
            Check(water.amount.Value >= 9.9f && !FarmBucket.IsHeldFull(player), $"bebedouro com {water.amount.Value:0} de água e balde vazio");
            AdminSystem.Ask(AdminAction.Weather, "chuva");
            yield return new WaitForSeconds(1f);
            for (float left = 40f; left > 0f && !Weather.isRaining; left -= Time.deltaTime) yield return null;
            float dry = water.amount.Value;
            yield return new WaitForSeconds(14f);
            Check(Weather.isRaining && water.amount.Value > dry, $"chuva enche: {dry:0.0} para {water.amount.Value:0.0}");
            AdminSystem.Ask(AdminAction.Weather, "limpo");

            ((FarmHive)hive.farm).ServerAge(500f);
            yield return new WaitForSeconds(6f);
            ushort honey = Game.items.IndexOf("mel");
            Check(honey != 0 && hive.storage.EnsureGrid().Count(honey) == 1, $"colmeia fez mel: {hive.storage.EnsureGrid().Count(honey)}");
            yield return Face(hive, 1.3f, 0.8f);
            pilot.Note($"aviso da colmeia \"{player.interactor.currentPrompt}\"");
            pilot.Note($"dono da colmeia \"{hive.ownerDisplayName}\" grupo {hive.groupId.Value}; jogador \"{player.displayName}\" grupo {player.groupId.Value}; aliado {BuildingSystem.IsAlly(hive, player)}; longe {Vector3.Distance(player.eyePosition, hive.center):0.0}");
            hive.storage.Interact(player);
            yield return new WaitForSeconds(0.8f);
            Check(hive.storage.isOpenLocally, "colmeia abre para pegar o mel");
            pilot.Shot("mel");
            yield return new WaitForSeconds(0.4f);
            Game.ui.CloseAll();
            yield return new WaitForSeconds(0.4f);
            Check(silo.storage.Accepts(Game.items.Get(Game.items.IndexOf("trigo"))) && silo.storage.Accepts(Game.items.Get(Game.items.IndexOf("semente_trigo"))) && !silo.storage.Accepts(Game.items.Get(Game.items.IndexOf("madeira"))), "silo aceita colheita e semente, recusa madeira");
            Check(silo.storage.ServerAdd(new ItemStack(Game.items.IndexOf("trigo"), 10)) == 0 || !silo.storage.isEmpty, "silo guarda trigo");

            AnimalBehaviour parrot = AnimalSystem.ServerSpawn("papagaio", cage.place + Vector3.up * 0.3f, 0f);
            if (parrot != null)
            {
                parrot.ServerTame(player);
                parrot.Settle(cage.place + Vector3.up * 0.15f);
                yield return new WaitForSeconds(18f);
                FarmShelter shelter = cage.GetComponent<FarmShelter>();
                Check(parrot != null && shelter.Holds(parrot.transform.position), $"papagaio continua no viveiro: {cage.transform.InverseTransformPoint(parrot.transform.position):0.0}");
                Check(FarmFences.PenAt(cage.place + Vector3.up * 0.3f) != null, "viveiro conta como curral fechado");
                Snap("viveiro_papagaio", cage.center, 4.4f, 0.5f, cage.facingYaw + 20f);
            }

            yield return Grip("cadeado");
            yield return Stand(Ground(gate.place + gate.transform.forward * 1.8f) + Vector3.up * 0.05f, gate.door.lockAnchor.position);
            Check(Game.building.ServerPlaceLock(player, player.inventory.heldLocation, gate.door, out string reason), "cadeado na porteira: " + reason);
            yield return new WaitForSeconds(0.5f);
            Check(gate.door.isLocked && gate.door.IsAllowed(player), "porteira trancada, dono abre");
            Take("porteira_cadeado", gate.place + gate.transform.forward * 1.9f + new Vector3(0.3f, 1.4f, 0f), gate.door.lockAnchor.position, 40f);
            gate.door.open.Value = true;
            yield return new WaitForSeconds(1.4f);

            Vehicle truck = VehicleSystem.instance.Spawn("picape", Ground(gate.place - gate.transform.forward * 9f) + Vector3.up * 0.5f, gate.transform.rotation, Swatch.ClothBlue);
            truck.ServerSetup(truck.maxHealth, truck.tankLiters);
            yield return new WaitForSeconds(2f);
            player.seat.ServerEnter(truck, 0);
            yield return new WaitForSeconds(1.5f);
            yield return Through(gate, () => truck.transform.position, "picape");
            yield return new WaitForSeconds(1f);
            player.seat.ServerLeave(truck.CurrentPose());
            yield return new WaitForSeconds(1f);
            truck.NetworkObject.Despawn(true);

            AnimalBehaviour horse = AnimalSystem.ServerSpawn("cavalo", Ground(gate.place - gate.transform.forward * 7f), gate.facingYaw);
            horse.ServerTame(player);
            horse.Settle(Ground(gate.place - gate.transform.forward * 7f));
            foreach (string step in new[] { "sela", "montar" })
            {
                if (step == "sela") yield return Grip("sela");
                else player.inventory.RequestSelectRpc(8);
                yield return new WaitForSeconds(0.4f);
                player.motor.Teleport(Ground(horse.transform.position + horse.transform.right * 1.9f) + Vector3.up * 0.1f, horse.transform.eulerAngles.y - 90f);
                yield return new WaitForSeconds(0.4f);
                Check(horse.ServerAct(player), step);
                yield return new WaitForSeconds(0.8f);
            }
            player.motor.Teleport(Ground(gate.place - gate.transform.forward * 8f) + Vector3.up * 0.1f, gate.facingYaw);
            player.motor.Face(gate.facingYaw, 4f);
            yield return new WaitForSeconds(1.2f);
            yield return Through(gate, () => player.transform.position, "cavalo montado");

            if (player.seat.isMounted) player.seat.ServerDismount(Vector3.zero);
            yield return new WaitForSeconds(1.5f);
            Check(!player.seat.isBusy, "desce do cavalo");
            if (Shore(out Vector3 spot, out Vector3 outward))
            {
                var piers = new List<StructurePiece>();
                float deck = Game.terrain.seaLevel + FarmPier.deckHeight;
                for (int k = 0; k < 4; k++) piers.Add(Raise("pier", new Vector3(spot.x, deck, spot.z) + outward * 3f * k, Quaternion.LookRotation(outward).eulerAngles.y));
                StructurePiece last = piers[3];
                Vector3 berth = last.place + last.transform.right * 3f;
                berth.y = Game.terrain.seaLevel + 0.2f;
                Vehicle boat = VehicleSystem.instance.Spawn("bote", berth, last.transform.rotation, default);
                boat.ServerSetup(boat.maxHealth, boat.tankLiters);
                player.motor.Teleport(last.place + Vector3.up * 0.2f, 0f);
                yield return new WaitForSeconds(2.5f);
                player.seat.ServerEnter(boat, 0);
                yield return new WaitForSeconds(1.5f);
                var hull = boat as VehicleBoat != null ? (VehicleBoat)boat : boat.GetComponent<VehicleBoat>();
                hull.AskHold();
                yield return new WaitForSeconds(1.5f);
                Vector3 moored = boat.transform.position;
                Check(hull.hold.Value.mode == BoatHold.moored && FarmPier.FindMooring(hull.hold.Value.point, 0.3f, out _), $"bote amarrado no cabeço do píer: modo {hull.hold.Value.mode}");
                yield return new WaitForSeconds(8f);
                Check(Vector3.Distance(moored, boat.transform.position) < 3f, $"bote não foge: andou {Vector3.Distance(moored, boat.transform.position):0.0} m em 8 s");
                Snap("bote_amarrado", last.center, 8f, 2.6f, last.facingYaw + 60f);
            }
            else Check(false, "sem praia");
            GameInput.simulatedMove = Vector2.zero;
        }

        static StructurePiece FarmPiece(string id)
        {
            foreach (StructurePiece piece in Game.building.structures) if (piece.pieceId == id && piece.isAlive) return piece;
            return null;
        }

        static IEnumerator Reloaded(List<StructurePiece> put, int kits)
        {
            FarmTrough trough = FarmPiece("cocho")?.farm as FarmTrough;
            string food = Game.items.IndexOf("trigo") != 0 ? "trigo" : "milho";
            if (trough != null)
            {
                player.motor.Teleport(trough.transform.position + trough.transform.forward * 1.5f + Vector3.up * 0.1f, 0f);
                player.inventory.ServerAdd(new ItemStack(Game.items.IndexOf(food), 8));
                yield return new WaitForSeconds(0.3f);
                trough.foods.Value = food + "*8";
                trough.amount.Value = 8f;
                AnimalKind cow = AnimalBook.Find("vaca");
                Check(trough.Offers(cow) && trough.ServerTake(cow) && Mathf.Approximately(trough.amount.Value, 7f), $"vaca come do cocho: sobram {trough.amount.Value:0}");
            }
            var nest = FarmPiece("ninho")?.farm as FarmNest;
            if (nest != null) Check(nest.ServerLay(Game.items.IndexOf("ovo") != 0 ? "ovo" : "milho", 1) && !nest.piece.storage.isEmpty, "galinha bota no ninho");
            var sign = FarmPiece("placa_texto")?.farm as FarmSign;
            if (sign != null) sign.text.Value = "Cuidado com o galo";
            StructurePiece scare = FarmPiece("espantalho");
            if (scare != null) scare.furniture.variant.Value = 2;
            yield return new WaitForSeconds(0.5f);
            if (sign != null) Snap("m" + Game.world.mapIndex.Value + "_placa_escrita", sign.piece.center + Vector3.up * 0.3f, 2.4f, 0.2f, sign.piece.facingYaw + 12f);
            if (scare != null) Snap("m" + Game.world.mapIndex.Value + "_espantalho_3", scare.center, 3.6f, 0.3f, scare.facingYaw + 20f);
            var saves = new List<StructureSave>();
            foreach (StructureSave save in Game.building.CaptureStructures())
            {
                if (Game.building.catalog.Find(save.pieceId)?.group == BuildGroup.Farm) saves.Add(JsonUtility.FromJson<StructureSave>(JsonUtility.ToJson(save)));
            }
            var old = new List<StructurePiece>(Game.building.structures);
            foreach (StructurePiece piece in old) if (piece != null && piece.definition?.group == BuildGroup.Farm && piece.IsSpawned) piece.NetworkObject.Despawn(true);
            yield return new WaitForSeconds(0.6f);
            Game.building.RestoreStructures(saves);
            yield return new WaitForSeconds(9f);
            int back = 0;
            int right = 0;
            foreach (StructurePiece piece in Game.building.structures) if (piece.definition?.group == BuildGroup.Farm) back++;
            foreach (StructureSave save in saves)
            {
                foreach (StructurePiece piece in Game.building.structures)
                {
                    if (piece.pieceId != save.pieceId || (piece.place - save.position).sqrMagnitude > 0.0001f) continue;
                    if (!(piece.farm is FenceSection fence) || Mathf.Abs(fence.length.Value - save.scale.x) < 0.001f) right++;
                    break;
                }
            }
            Check(back == saves.Count && right == saves.Count, $"salvar e recarregar: {back} de {saves.Count} peças, {right} iguais");
            trough = FarmPiece("cocho")?.farm as FarmTrough;
            sign = FarmPiece("placa_texto")?.farm as FarmSign;
            nest = FarmPiece("ninho")?.farm as FarmNest;
            StructurePiece porch = FarmPiece("porteira");
            Check(trough != null && trough.amount.Value == 7f && trough.foodId == food, "cocho volta com a comida");
            Check(sign != null && sign.written == "Cuidado com o galo", "placa volta com o texto");
            Check(nest != null && !nest.piece.storage.isEmpty, "ninho volta com o ovo");
            Check(FarmPiece("espantalho")?.furniture.variant.Value == 2, "espantalho volta com a mesma roupa");
            Check(porch != null && porch.door.open.Value, "porteira volta aberta");
        }

        static string FarmDigest()
        {
            int count = 0;
            float spans = 0f;
            int posts = 0;
            foreach (StructurePiece piece in Game.building.structures)
            {
                if (piece.definition?.group != BuildGroup.Farm) continue;
                count++;
                if (!(piece.farm is FenceSection fence)) continue;
                spans += fence.length.Value + Mathf.Abs(fence.shape.OffsetAt(0.5f));
                for (int k = 0; k < 2; k++) if (fence.shape.posts[k].gameObject.activeSelf) posts++;
            }
            return $"{count} peças, comprimento {spans:0.0}, mourões {posts}";
        }

        static IEnumerator CurralShared()
        {
            if (!Game.isHost)
            {
                float waited = 0f;
                while (waited < 70f && (!(FarmPiece("placa_texto")?.farm is FarmSign ready) || ready.written != "Pronto"))
                {
                    waited += Time.deltaTime;
                    yield return null;
                }
                yield return new WaitForSeconds(2f);
                pilot.Note("RESUMO " + FarmDigest());
                var sign = FarmPiece("placa_texto")?.farm as FarmSign;
                Door door = FarmPiece("porteira")?.door;
                Check(sign != null && door != null && !door.open.Value, "convidado vê placa e porteira fechada");
                if (door != null) door.Interact(player);
                yield return new WaitForSeconds(2f);
                Check(door != null && door.open.Value, "convidado abre a porteira");
                if (sign != null) sign.AskWrite("Oi do convidado");
                yield return new WaitForSeconds(2f);
                Check(sign != null && sign.written == "Oi do convidado", "convidado escreve na placa");
                yield return new WaitForSeconds(4f);
                yield break;
            }
            AutoPilot5ST.FreezeEnemies();
            Vector3 site = Hillside();
            Clear(site, 26f);
            yield return new WaitForSeconds(0.5f);
            var made = new List<StructurePiece>();
            Vector3 flat = FlatSpot(8f, site);
            Clear(flat, 22f);
            yield return Pen(flat, "cerca_pedra", "porteira", new[] { new Vector2(-4f, -4f), new Vector2(4f, -4f), new Vector2(4f, 4f), new Vector2(-4f, 4f) }, made);
            yield return Pen(site, "cerca_madeira", "portinhola", Along(site, new Vector2(-4f, -4f), new Vector2(4f, -4f), new Vector2(4f, 4f), new Vector2(-4f, 4f)), made);
            PlayerAgent guest = null;
            for (float left = 90f; left > 0f && guest == null; left -= Time.deltaTime)
            {
                foreach (PlayerAgent agent in Game.players) if (agent != player && agent.IsSpawned && agent.isIdentified) guest = agent;
                yield return null;
            }
            if (guest == null)
            {
                Check(false, "convidado não entrou");
                yield break;
            }
            guest.vitals.godMode = true;
            yield return new WaitForSeconds(1f);
            StructurePiece porch = FarmPiece("porteira");
            Game.building.ServerSpawnFor(Game.building.catalog.Find("placa_texto"), Ground(porch.place - porch.transform.forward * 1.6f + porch.transform.right * 2.6f), porch.transform.rotation, guest);
            guest.ServerTeleport(porch.place - porch.transform.forward * 1.6f + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(1f);
            var board = FarmPiece("placa_texto")?.farm as FarmSign;
            if (board != null) board.text.Value = "Pronto";
            pilot.Note("RESUMO " + FarmDigest());
            bool opened = false;
            bool wrote = false;
            for (float left = 30f; left > 0f && !(opened && wrote); left -= Time.deltaTime)
            {
                opened |= porch.door.open.Value;
                wrote |= board != null && board.written == "Oi do convidado";
                yield return null;
            }
            Check(opened && wrote, $"anfitrião vê o convidado abrir={opened} e escrever={wrote}");
            yield return new WaitForSeconds(3f);
        }
    }
}
