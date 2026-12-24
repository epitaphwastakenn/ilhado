using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using Random = System.Random;

namespace Ilhado
{
    public static partial class AutoPilot7CONSTR
    {
        const int leakLayer = 30;

        static readonly System.Reflection.FieldInfo pressBuffer = typeof(WeaponController).GetField("pressBufferUntil", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        static string houseNotes => Path.Combine(Game.save.savesFolder, "rev_casa.txt");

        static bool quiet;

        static float CellTop(Vector3 spot, int index)
        {
            Vector3 middle = index < 0 ? spot : spot + Quaternion.Euler(0f, cornerTurns[index % 4], 0f) * (index < 4 ? new Vector3(0f, 0f, cell) : new Vector3(cell - 0.6f, 0f, cell - 0.6f));
            float reach = index < 4 ? half : half * 0.6f;
            float highest = float.MinValue;
            for (int k = 0; k < 9; k++) highest = Mathf.Max(highest, Game.terrain.GetHeight(middle.x + (k % 3 - 1) * reach, middle.z + (k / 3 - 1) * reach));
            return highest;
        }

        static List<(Vector3 spot, int side)> SlopeSites()
        {
            var found = new List<(Vector3 spot, int side, float score)>();
            var random = new Random(23);
            IReadOnlyList<ResourceNode> nodes = Game.terrain.resourceNodes;
            for (int i = 0; i < 20000; i++)
            {
                var spot = new Vector3((float)random.NextDouble() * 900f - 450f, 0f, (float)random.NextDouble() * 900f - 450f);
                float low = float.MaxValue;
                float high = float.MinValue;
                for (int k = 0; k < 24; k++)
                {
                    float angle = k * Mathf.PI / 12f;
                    float height = Game.terrain.GetHeight(spot.x + Mathf.Cos(angle) * (k % 2 == 0 ? 3f : 7f), spot.z + Mathf.Sin(angle) * (k % 2 == 0 ? 3f : 7f));
                    low = Mathf.Min(low, height);
                    high = Mathf.Max(high, height);
                }
                spot.y = high;
                float score = Mathf.Abs(high - low - 2.6f);
                if (low < Game.terrain.seaLevel + 1.5f || score > 1.2f || Enumerable.Range(0, 9).Any(k => Game.terrain.IsCaveFootprint(spot.x + (k % 3 - 1) * 9f, spot.z + (k / 3 - 1) * 9f))) continue;
                int top = 0;
                for (int side = 1; side < 4; side++) top = CellTop(spot, side) > CellTop(spot, top) ? side : top;
                float limit = CellTop(spot, top) + 0.1f;
                if (CellTop(spot, -1) > limit || Enumerable.Range(0, 4).Any(corner => CellTop(spot, corner + 4) > limit)) continue;
                if (nodes.Any(node => node != null && (node.transform.position - spot).sqrMagnitude < 56f)) continue;
                if (Physics.OverlapSphere(spot, 8f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore).Any(near => near.GetComponentInParent<TerrainGenerator>() == null)) continue;
                if (Game.pois.pois.Any(poi => Vector2.Distance(new Vector2(poi.position.x, poi.position.z), new Vector2(spot.x, spot.z)) < poi.radius + 40f) || Deadzone.Contains(spot, 40f) || ChallengeAltar.Near(spot, ChallengeAltar.keepOut + 14f)) continue;
                found.Add((spot, top, score));
            }
            pilot.Note($"{found.Count} ladeiras servem");
            return found.OrderBy(entry => entry.score).Take(40).Select(entry => (entry.spot, entry.side)).ToList();
        }

        static Vector3 Turned(int corner, float side, float y, float outward) => CornerAt(site, corner, y) + Quaternion.Euler(0f, cornerTurns[corner] + 45f, 0f) * new Vector3(side, 0f, outward);

        static StructurePiece Raise(string id, string expected, Vector3 place, float yaw, float modulo, params Vector3[] eyes)
        {
            BuildPiece chosen = Piece(id);
            string last = "sem encaixe";
            foreach (Vector3 eye in eyes)
            {
                for (int i = 0; i < 45; i++)
                {
                    Vector3 target = place + new Vector3((i % 3 - 1) * 0.35f, new[] { 0.05f, 0.6f, 1.4f, 2.4f, -0.3f }[i / 9], (i / 3 % 3 - 1) * 0.35f);
                    for (int turn = 0; turn < 4; turn++)
                    {
                        if (!Snap(id, eye, target, turn * 90f, out Vector3 position, out Quaternion rotation)) break;
                        float off = Mathf.Repeat(Mathf.DeltaAngle(rotation.eulerAngles.y, yaw), modulo);
                        BuildPiece fitted = Game.building.Fitted(chosen, position, rotation);
                        if (Vector3.Distance(position, place) > 0.05f || off > 1f && off < modulo - 1f || fitted.id != expected)
                        {
                            if (last == "sem encaixe") last = $"{fitted.id} em {(position - site).ToString("0.0")} giro {rotation.eulerAngles.y:0}";
                            continue;
                        }
                        Supply(BuildText.MaterialId(chosen.tier), 80);
                        if (!Game.building.ServerBuild(chosen, position, rotation, player, out string reason))
                        {
                            last = reason;
                            continue;
                        }
                        Physics.SyncTransforms();
                        StructurePiece made = Near(expected, place);
                        if (made != null) return made;
                    }
                }
            }
            if (!quiet) Check($"construir {id} em {(place - site).ToString("0.0")}", false, last);
            return null;
        }

        static StructurePiece Furnish(string id, Vector3 eye, Vector3 target, float yaw = 0f)
        {
            if (!Snap(id, eye, target, yaw, out Vector3 position, out Quaternion rotation))
            {
                Check("mobiliar com " + id, false, "sem encaixe");
                return null;
            }
            bool valid = Game.building.ValidatePlacement(Piece(id), position, rotation, player, false, out string reason);
            StructurePiece made = valid ? Game.building.ServerSpawnFor(Piece(id), position, rotation, player) : null;
            Physics.SyncTransforms();
            Check("mobiliar com " + id, made != null, $"em {(position - site).ToString("0.0")} giro {rotation.eulerAngles.y:0} {reason}");
            return made;
        }

        static IEnumerator HouseFromNothing()
        {
            Vector3 Side(int i, float reach, float y) => At(0f, y, 0f) + Quaternion.Euler(0f, cornerTurns[i], 0f) * Vector3.forward * reach;
            bool laid = false;
            foreach ((Vector3 spot, int side) in SlopeSites())
            {
                ClearAll();
                Vector3 step = Quaternion.Euler(0f, cornerTurns[side], 0f) * Vector3.forward * cell;
                Vector3 aside = spot + new Vector3(0f, 0f, -13f);
                aside.y = Game.terrain.GetHeight(aside.x, aside.z) + 0.3f;
                player.ServerTeleport(aside, 0f);
                yield return Wait(0.2f);
                Supply("madeira", 80);
                Vector3 first = spot + step;
                first.y = Game.terrain.GetHeight(first.x, first.z);
                if (!Snap("fundacao_madeira", first + new Vector3(0f, 2.4f, -3f), first, 0f, out Vector3 start, out Quaternion facing) || !Game.building.ServerBuild(Piece("fundacao_madeira"), start, facing, player, out _)) continue;
                site = start - step;
                Physics.SyncTransforms();
                quiet = true;
                laid = Raise("fundacao_madeira", "fundacao_madeira", site, 0f, 90f, start + Vector3.up * 1.6f, start + Vector3.up * 3.4f) != null;
                for (int i = 0; i < 4; i++) laid = laid && (i == side || Raise("fundacao_madeira", "fundacao_madeira", Side(i, cell, 0f), 0f, 90f, At(0f, 1.6f, 0f), At(0f, 3.4f, 0f), Side(i, cell, 5f)) != null);
                for (int i = 0; i < 4; i++) laid = laid && Raise("fundacao_diagonal_madeira", "fundacao_diagonal_madeira", CornerAt(site, i), cornerTurns[i], 360f, Side(i, cell, 1.6f), Side((i + 1) % 4, cell, 1.6f)) != null;
                laid = laid && !Physics.CheckBox(At(0f, 1.3f, 0f), new Vector3(4.2f, 0.95f, 4.2f), Quaternion.identity, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore);
                quiet = false;
                if (laid) break;
            }
            Check("cinco fundações e quatro cantos cortados na ladeira", laid, site.ToString("0"));
            if (!laid) yield break;
            int before = failed;
            string[] straight = { "parede", "janela", "batente", "parede" };
            string[] cut = { "janela", "batente", "meia_parede", "parede" };
            for (int storeyIndex = 0; storeyIndex < 2; storeyIndex++)
            {
                float y = storeyIndex * storey;
                for (int i = 0; i < 4; i++)
                {
                    string key = storeyIndex == 0 ? straight[i] : i == 1 ? "batente" : "janela";
                    Raise(key + "_madeira", key + "_madeira", Side(i, cell + half, y), cornerTurns[i], 180f, At(0f, y + 1.6f, 0f), Side(i, cell - 0.6f, y + 1.6f));
                    string slant = cut[(i + storeyIndex) % 4];
                    Vector3 eye = Turned(i, 0f, y + 1.6f, -1.9f);
                    StructurePiece wall = Raise(slant + "_madeira", SlantId(slant, "madeira"), CornerAt(site, i, y), cornerTurns[i] + 45f, 180f, eye, Turned(i, 0f, y + 1.6f, 2.2f));
                    if (slant == "meia_parede" && storeyIndex == 0) Raise("meia_parede_madeira", "meia_parede_diagonal_madeira", CornerAt(site, i, y + rise), cornerTurns[i] + 45f, 180f, eye);
                    if (slant == "batente" && wall != null) Raise("porta_madeira", "porta_madeira", CornerAt(site, i, y), cornerTurns[i] + 45f, 180f, eye);
                }
                Raise("escada_madeira", "escada_madeira", storeyIndex == 0 ? Side(0, cell, 0f) : Side(2, cell, y), 0f, 90f, At(0f, y + 1.6f, 0f));
                float top = y + storey;
                for (int i = 0; i < 4; i++)
                {
                    if (i != (storeyIndex == 0 ? 0 : 2)) Raise("piso_madeira", "piso_madeira", Side(i, cell, top), 0f, 90f, At(0f, y + 1.6f, 0f), Side(i, cell - 1f, y + 1.6f), Side(i, cell, top + 2f));
                    Raise("piso_diagonal_madeira", "piso_diagonal_madeira", CornerAt(site, i, top), cornerTurns[i], 360f, Side(i, cell, y + 1.6f), Side((i + 1) % 4, cell, y + 1.6f), Turned(i, 0f, y + 1.6f, -1.9f), CornerAt(site, i, top + 2f));
                }
                Raise("piso_madeira", "piso_madeira", At(0f, top, 0f), 0f, 90f, At(0f, y + 1.6f, 0.6f), At(0.4f, top + 1.6f, -cell));
                yield return null;
            }
            Vector3 rampPlace = Turned(1, 0f, -rise, half);
            StructurePiece ramp = Raise("rampa_madeira", "rampa_madeira", rampPlace, cornerTurns[1] + 225f, 360f, Turned(1, 0f, 1.6f, -0.4f), Turned(1, 0f, 1.2f, 5f));
            Check("casa inteira levantada só mirando", failed == before, Game.building.count + " peças");
            if (ramp != null)
            {
                Vector3 outward = Quaternion.Euler(0f, cornerTurns[1] + 45f, 0f) * Vector3.forward;
                Door door = Near("porta_madeira", CornerAt(site, 1)).door;
                door.open.Value = true;
                yield return Wait(1.2f);
                Vector3 foot = Turned(1, 0f, -rise, 2.6f);
                yield return Climb("subir a rampa da borda diagonal e entrar pela porta", new Vector3(foot.x, Mathf.Max(foot.y + 0.4f, Game.terrain.GetHeight(foot.x, foot.z)), foot.z), -outward, Turned(1, 0f, 0f, -0.9f));
                Refuse("a outra metade não entra em cima da rampa", "fundacao_diagonal_madeira", CornerAt(site, 1), cornerTurns[1] + 180f);
                Refuse("fundação inteira não atravessa a rampa", "fundacao_madeira", At(cell * 2f, 0f, -cell), 0f);
                door.open.Value = false;
            }
            Furnish("tocha_parede", Turned(3, 0f, 1.6f, -2f), Turned(3, 1.1f, 1.8f, 0f));
            Furnish("prateleira_parede", Turned(3, 0f, 1.6f, -2f), Turned(3, -0.3f, 1.5f, 0f));
            Furnish("cortina", Turned(0, 0f, 1.6f, -2f), Turned(0, 0f, 1.6f, 0f));
            Furnish("tocha_parede", Turned(1, 0f, 1.6f, 3f), Turned(1, 1.5f, 1.9f, 0f));
            Furnish("lustre", Turned(3, 0f, 1.6f, -1.6f), Turned(3, 0f, storey, -1f));
            Furnish("criado_mudo", Turned(3, 0.3f, 1.6f, -2.2f), Turned(3, -0.4f, 0f, -0.45f));
            Furnish("caixa_madeira", Turned(2, 0f, 1.6f, -2.2f), Turned(2, 0.1f, 0f, -0.5f));
            Furnish("poltrona", Turned(2, 0f, storey + 1.6f, -2.2f), Turned(2, 0f, storey, -0.8f));
            Furnish("sentinela", At(0f, storey * 2f + 1.6f, 0f), Turned(0, 0f, storey * 2f, -0.8f));
            StructurePiece rail = Raise("meia_parede_madeira", "meia_parede_diagonal_madeira", CornerAt(site, 3, storey * 2f), cornerTurns[3] + 45f, 180f, Turned(3, 0f, storey * 2f + 1.6f, -1.9f));
            if (rail != null) Furnish(Defenses.wireId, Turned(3, 0f, storey * 2f + 1.7f, -2f), Turned(3, 0f, storey * 2f + BuildingSystem.parapetTop, 0f));
            yield return Wait(1f);
            for (int i = 0; i < 4; i++) pilot.DroneShot("casa_a_canto" + i, Turned(i, 2f, 4.2f, 9f), At(0f, 2.8f, 0f), 58f, 400f);
            pilot.DroneShot("casa_b_alto", At(8f, 13f, -8f), At(0f, 5f, 0f), 55f, 400f);
            pilot.DroneShot("casa_c_rampa", Turned(1, 3f, 1.8f, 5.5f), Turned(1, 0f, 0.4f, 0.6f), 58f, 400f);
            pilot.DroneShot("casa_c_rampa_lado", Turned(1, 3.6f, 0.6f, 1.6f), Turned(1, 0f, -0.3f, 1f), 58f, 400f);
            for (int i = 0; i < 4; i++) pilot.DroneShot("casa_d_dentro" + i, Turned(i, 0f, 1.7f, -3.3f), Turned(i, 0f, 1.4f, 0f), 74f, 400f);
            pilot.DroneShot("casa_e_andar", At(0.2f, storey + 1.7f, 0.4f), Turned(2, 0f, storey + 1.1f, 0f), 80f, 400f);
        }

        static List<string> HouseNames() => Game.building.structures.Where(piece => piece != null && piece.isAlive).Select(piece => $"{piece.pieceId} {piece.transform.position.ToString("0.0")} {Mathf.RoundToInt(piece.transform.eulerAngles.y) % 360} n{piece.level.Value} {piece.standsLow} {piece.transform.localScale.x:0.00} {(piece.door != null ? piece.door.isOpen + " " + piece.door.lockKind.Value : string.Empty)}").OrderBy(text => text, StringComparer.Ordinal).ToList();

        static void KeepHouse()
        {
            StructurePiece door = Game.building.structures.FirstOrDefault(piece => piece.kind == PieceKind.Door && piece.transform.position.y > site.y + 1f);
            if (door != null) door.door.open.Value = true;
            Spawn("fundacao_metal", At(0f, 0f, -cell * 5f), 0f);
            Spawn("fundacao_diagonal_metal", At(cell, 0f, -cell * 5f), 0f, 1);
            Spawn("janela_diagonal_metal", At(cell, 0f, -cell * 5f), 45f, 2);
            bool written = Game.save.SaveSilently();
            File.WriteAllLines(houseNotes, HouseNames());
            Check("mundo gravado no arquivo", written, $"{Game.building.count} peças em {Path.GetFileName(Game.save.savesFolder)}");
        }

        static void Catalogue()
        {
            ClearAll();
            float range = Game.building.buildRange;
            Game.building.buildRange = 40f;
            for (int x = 0; x < 3; x++)
            {
                for (int z = 0; z < 3; z++)
                {
                    bool corner = x == 2 && z == 2;
                    Spawn(corner ? "fundacao_diagonal_madeira" : "fundacao_madeira", At(x * cell, 0f, z * cell), 0f);
                    Spawn(corner ? "piso_diagonal_madeira" : "piso_madeira", At(x * cell, storey, z * cell), 0f);
                }
            }
            StructurePiece slant = Spawn("parede_diagonal_madeira", At(cell * 2f, 0f, cell * 2f), 45f);
            StructurePiece plain = Spawn("parede_madeira", At(0f, 0f, cell * 2f + half), 0f);
            var lost = new List<string>();
            var both = new List<string>();
            var neither = new List<string>();
            foreach (BuildPiece piece in Game.building.catalog.pieces)
            {
                if (piece.kind != PieceKind.Placeable) continue;
                int onPlain = Fits(piece, plain.transform, piece.mount);
                int onSlant = Fits(piece, slant.transform, piece.mount);
                (onPlain > 0 && onSlant == 0 ? lost : onPlain == 0 ? neither : both).Add($"{piece.id} {onPlain}/{onSlant}");
            }
            Game.building.buildRange = range;
            Check("tudo que cabe na borda reta cabe na diagonal", lost.Count == 0, $"{both.Count} cabem nas duas; só na reta: {string.Join(", ", lost)}");
            pilot.Note("cabem nas duas (mira na reta/na diagonal): " + string.Join(", ", both));
            pilot.Note("não couberam em nenhuma: " + string.Join(", ", neither));
        }

        static int Fits(BuildPiece piece, Transform wall, MountKind mount)
        {
            int total = 0;
            Vector3 inward = -wall.forward;
            Vector3 eye = wall.position + inward * 2.6f + Vector3.up * 1.6f;
            for (int side = -4; side <= 4; side++)
            {
                for (int step = 0; step < 5; step++)
                {
                    Vector3 target = wall.position + wall.right * (side * 0.25f) + (mount == MountKind.Wall ? Vector3.up * (0.6f + step * 0.45f) : inward * (0.3f + step * 0.3f) + Vector3.up * (mount == MountKind.Ceiling ? storey : 0f));
                    if (!Game.building.TrySnap(piece, new Ray(eye, target - eye), 0f, out Vector3 position, out Quaternion rotation)) continue;
                    if (Game.building.ValidatePlacement(piece, position, rotation, player, false, out _)) total++;
                }
            }
            return total;
        }

        static IEnumerator SeenLeaks()
        {
            foreach ((string tier, int level) in new[] { ("madeira", 0), ("pedra", 0), ("metal", 0), ("metal", 1), ("metal", 2) })
            {
                ClearAll();
                Spawn("fundacao_" + tier, site, 0f, level);
                Spawn("piso_" + tier, At(0f, storey, 0f), 0f, level);
                for (int i = 0; i < 4; i++)
                {
                    Vector3 side = Quaternion.Euler(0f, cornerTurns[i], 0f) * Vector3.forward;
                    Spawn("fundacao_" + tier, site + side * cell, 0f, level);
                    Spawn("piso_" + tier, At(0f, storey, 0f) + side * cell, 0f, level);
                    Spawn("parede_" + tier, site + side * (cell + half), cornerTurns[i], level);
                    Spawn("fundacao_diagonal_" + tier, CornerAt(site, i), cornerTurns[i], level);
                    Spawn("piso_diagonal_" + tier, CornerAt(site, i, storey), cornerTurns[i], level);
                    string key = slantKeys[i];
                    Spawn(SlantId(key, tier), CornerAt(site, i), cornerTurns[i] + 45f, level);
                    if (key == "meia_parede") Spawn(SlantId(key, tier), CornerAt(site, i, rise), cornerTurns[i] + 45f, level);
                }
                Spawn("porta_" + tier, CornerAt(site, 1), 135f, level);
                yield return Wait(0.6f);
                var shells = new List<GameObject>();
                foreach (StructurePiece piece in Game.building.structures)
                {
                    foreach (MeshFilter filter in piece.GetComponentsInChildren<MeshFilter>(false))
                    {
                        if (filter.sharedMesh == null || !filter.sharedMesh.isReadable) continue;
                        var shell = new GameObject("casca") { layer = leakLayer };
                        shell.transform.SetPositionAndRotation(filter.transform.position, filter.transform.rotation);
                        shell.transform.localScale = filter.transform.lossyScale;
                        shell.AddComponent<MeshCollider>().sharedMesh = filter.sharedMesh;
                        shells.Add(shell);
                    }
                }
                Physics.SyncTransforms();
                var holes = new Dictionary<string, int>();
                for (int from = 0; from < 5; from++)
                {
                    Vector3 eye = from == 4 ? At(0f, 1.5f, 0f) : Turned(from, 0.7f, 1.3f, -1.3f);
                    CountHoles(eye, 30000, holes);
                    yield return null;
                }
                string text = string.Join("; ", holes.OrderByDescending(entry => entry.Value).Take(10).Select(entry => entry.Key + " x" + entry.Value));
                int cutHoles = holes.Where(entry => entry.Key.StartsWith("diagonal")).Sum(entry => entry.Value);
                Check($"malha visível fechada nos cantos, {tier} nível {level + 1} ({shells.Count} malhas)", cutHoles == 0 && shells.Count > 20, $"{cutHoles} raios vazaram perto das diagonais, {holes.Values.Sum() - cutHoles} em outros lugares. {text}");
                foreach (GameObject shell in shells) UnityEngine.Object.DestroyImmediate(shell);
            }
        }

        static void CountHoles(Vector3 eye, int count, Dictionary<string, int> holes)
        {
            float golden = Mathf.PI * (3f - Mathf.Sqrt(5f));
            for (int i = 0; i < count; i++)
            {
                float y = 1f - 2f * (i + 0.5f) / count;
                float ring = Mathf.Sqrt(1f - y * y);
                var way = new Vector3(Mathf.Cos(golden * i) * ring, y, Mathf.Sin(golden * i) * ring);
                if (Physics.Raycast(eye, way, 14f, 1 << leakLayer, QueryTriggerInteraction.Ignore)) continue;
                string name = "outro";
                Vector3 local = eye - site;
                for (int corner = 0; corner < 4; corner++)
                {
                    Quaternion turn = Quaternion.Euler(0f, cornerTurns[corner] + 45f, 0f);
                    Vector3 normal = turn * Vector3.forward;
                    float facing = Vector3.Dot(way, normal);
                    if (facing <= 0.01f) continue;
                    Vector3 point = local + way * ((cell * 1.41421356f - Vector3.Dot(local, normal)) / facing);
                    float side = Vector3.Dot(point, turn * Vector3.right);
                    if (Mathf.Abs(side) > BuildingSystem.diagonalHalf + 0.25f || point.y < -0.3f || point.y > storey + 0.2f) continue;
                    if (corner == 1 && Mathf.Abs(side) < 0.85f && point.y < 2.45f) name = "vão da porta";
                    else if (corner == 2 && Mathf.Abs(side) < 0.85f && point.y > 0.9f && point.y < 2.3f) name = "vão da janela";
                    else name = $"diagonal {slantKeys[corner]} lado {side:0.0} altura {point.y:0.0}";
                }
                holes.TryGetValue(name, out int times);
                holes[name] = times + 1;
            }
        }

        static IEnumerator HoldItem(string id, bool loaded = false)
        {
            if (loaded)
            {
                player.inventory.ServerClear();
                yield return null;
                DebugCheats.Give(player, id, 1);
            }
            else Supply(id, 1);
            yield return Wait(0.4f);
            ushort index = Game.items.IndexOf(id);
            player.inventory.RequestBindHotbarRpc(3, index);
            yield return Wait(0.2f);
            for (byte slot = 1; slot <= 5 && (player.weapon.heldItem == null || player.weapon.heldItem.id != id); slot++)
            {
                player.inventory.RequestSelectRpc(slot);
                yield return Wait(0.4f);
            }
            yield return Wait(0.8f);
            if (player.weapon.heldItem == null || player.weapon.heldItem.id != id) Check("segurar " + id, false);
        }

        static IEnumerator HammerUp()
        {
            ClearAll();
            Spawn("fundacao_metal", site, 0f);
            Spawn("fundacao_diagonal_metal", At(cell, 0f, 0f), 0f);
            player.buildTool.Cancel();
            yield return HoldItem("martelo");
            player.ServerTeleport(At(cell - 1.5f, 0.1f, -1.1f), 45f);
            yield return Wait(0.6f);
            foreach (string key in new[] { "parede", "batente", "janela", "meia_parede", "fundacao" })
            {
                StructurePiece piece = key == "fundacao" ? Near("fundacao_diagonal_metal", At(cell, 0f, 0f)) : Spawn(SlantId(key, "metal"), At(cell, 0f, 0f), 45f);
                Supply("metal", 400);
                yield return Wait(0.3f);
                Vector3 target = key == "fundacao" ? At(cell - 0.8f, 0f, -0.6f) : At(cell + 0.7f, 0.7f, -0.7f);
                bool grown = true;
                string text = string.Empty;
                for (int step = 0; step < 2; step++)
                {
                    int have = player.inventory.ServerCount(Game.items.IndexOf("metal"));
                    yield return Aim(target);
                    if (step == 0 && key == "janela") pilot.Shot("martelo_na_janela_diagonal");
                    bool seen = player.buildTool.hammerPiece == piece;
                    GameInput.simulatedAim = true;
                    for (float t = 0f; t < 3f && piece.level.Value == step; t += Time.unscaledDeltaTime)
                    {
                        AutoPilot4B.LookAt(player, target);
                        yield return null;
                    }
                    GameInput.simulatedAim = false;
                    yield return Wait(0.3f);
                    int spent = have - player.inventory.ServerCount(Game.items.IndexOf("metal"));
                    int price = BuildText.UpgradeCost(piece.kind, step, piece.slanted);
                    grown &= seen && piece.level.Value == step + 1 && spent == price;
                    text += $"nível {piece.shownLevel} gastou {spent}/{price} {player.buildTool.upgradeReason}; ";
                }
                Check("martelo na mão sobe a diagonal: " + key, grown, text);
                if (key != "fundacao") piece.NetworkObject.Despawn(true);
                yield return null;
            }
            player.inventory.RequestSelectRpc(0);
            yield return Wait(0.5f);
        }

        static IEnumerator Refusals()
        {
            ClearAll();
            Spawn("fundacao_madeira", site, 0f);
            Spawn("fundacao_diagonal_madeira", At(cell, 0f, 0f), 0f);
            Supply("madeira", 22);
            player.ServerTeleport(At(cell - 1.9f, 0.1f, -0.9f), 45f);
            yield return Wait(0.4f);
            player.buildTool.Select(Game.building.catalog.IndexOf("parede_madeira"));
            yield return Aim(At(cell - 0.1f, 0.05f, -0.1f));
            yield return Wait(0.1f);
            string hint = player.buildTool.hint;
            Check("22 madeiras não bastam para a diagonal e a dica mostra 26", !player.buildTool.lastValid && hint.Contains("26 Madeira") && player.buildTool.lastReason.Contains("madeira"), $"{player.buildTool.lastReason} | {hint}");
            pilot.Shot("recusa_sem_madeira");
            Supply("madeira", 80);
            StructurePiece stairs = Spawn("rampa_madeira", At(cell, 0f, 0f), 0f);
            yield return null;
            Refuse("parede diagonal com rampa na célula", "parede_madeira", At(cell, 0f, 0f), 45f);
            stairs.NetworkObject.Despawn(true);
            Spawn("janela_diagonal_madeira", At(cell, 0f, 0f), 45f);
            yield return null;
            Refuse("lugar já ocupado por janela", "parede_madeira", At(cell, 0f, 0f), 45f);
            Refuse("parede reta com giro diagonal fora da borda", "parede_madeira", At(cell, 0f, -half), 45f);
            yield return Ghost("rampa_diagonal", "rampa_madeira", At(cell - 0.9f, 0.1f, -0.9f), At(cell + 0.75f, -0.5f, 0.75f), false);
            player.buildTool.Cancel();
        }

        static IEnumerator Fire()
        {
            int loaded = player.inventory.heldStack.data;
            for (float left = 2.5f; left > 0f && player.inventory.heldStack.data == loaded; left -= Time.unscaledDeltaTime)
            {
                pressBuffer.SetValue(player.weapon, Time.time + 0.6f);
                yield return null;
            }
            pressBuffer.SetValue(player.weapon, -1f);
        }

        static IEnumerator Shots(bool shotgunOnly = false)
        {
            ClearAll();
            for (int z = -1; z <= 1; z++) Spawn("fundacao_metal", At(0f, 0f, z * cell), 0f);
            foreach ((string gun, string tier, string[] keys) in new[] { ("bazuca_quadrupla", "metal", new[] { "parede", "batente", "janela", "meia_parede" }), ("escopeta_pump", "madeira", new[] { "parede", "batente" }), ("railgun", "metal", new[] { "parede" }) })
            {
                if (shotgunOnly && gun != "escopeta_pump") continue;
                foreach (string key in keys)
                {
                    var hurt = new float[2];
                    for (int slanted = 0; slanted < 2; slanted++)
                    {
                        yield return HoldItem(gun, true);
                        float yaw = slanted * 45f;
                        Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
                        Vector3 place = At(0f, 0f, cell) + way * 3f + Vector3.up * 0.2f;
                        StructurePiece wall = Spawn(slanted == 0 ? key + "_" + tier : SlantId(key, tier), place, yaw);
                        player.ServerTeleport(At(0f, 0.1f, cell) - way * 1f, yaw);
                        yield return Wait(0.7f);
                        Vector3 target = wall.transform.TransformPoint(new Vector3(1.05f, 0.75f, 0f));
                        yield return Aim(target);
                        float full = wall.health.Value;
                        yield return Fire();
                        yield return Wait(1f);
                        hurt[slanted] = full - (wall != null && wall.IsSpawned ? wall.health.Value : 0f);
                        if (wall != null && wall.IsSpawned) wall.NetworkObject.Despawn(true);
                        player.inventory.RequestSelectRpc(0);
                        yield return Wait(0.2f);
                    }
                    Check($"um disparo de {gun} em {key} de {tier}: reta e diagonal perdem o mesmo", Mathf.Abs(hurt[0] - hurt[1]) <= Mathf.Max(6f, hurt[0] * 0.06f) && (hurt[0] > 1f || gun == "railgun"), $"reta {hurt[0]:0.0}, diagonal {hurt[1]:0.0}");
                }
            }
        }

        static IEnumerator Inspect()
        {
            yield return Prepare();
            if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            Clock(0.4f);
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-constr71Rev") >= 0)
            {
                Catalogue();
                yield return null;
                yield return SeenLeaks();
                yield return Refusals();
                yield return HammerUp();
                yield return Shots();
            }
            else if (Array.IndexOf(Environment.GetCommandLineArgs(), "-constr71Casa") >= 0) yield return Shots(true);
            float range = Game.building.buildRange;
            Game.building.buildRange = 40f;
            yield return HouseFromNothing();
            Game.building.buildRange = range;
            KeepHouse();
            yield return Reopen();
        }

        static IEnumerator Reopen()
        {
            string world = Game.save.currentWorldName;
            Game.session.Leave();
            float limit = 40f;
            while ((Game.session.state != SessionState.Menu || Game.localPlayer != null) && (limit -= 0.5f) > 0f) yield return Wait(0.5f);
            yield return Wait(3f);
            bool opened = false;
            for (limit = 20f; !opened && limit > 0f; limit -= 1f)
            {
                opened = Game.session.HostLoad(world);
                yield return Wait(1f);
            }
            limit = 90f;
            while ((Game.localPlayer == null || !Game.worldReady || Game.session.state != SessionState.InGame) && (limit -= 0.5f) > 0f) yield return Wait(0.5f);
            Check("mundo reaberto do arquivo", opened && Game.localPlayer != null, world);
            if (Game.localPlayer == null) yield break;
            player = Game.localPlayer;
            yield return Revisit();
        }

        static StructurePiece SharedDoor() => Game.building.structures.FirstOrDefault(piece => piece != null && piece.isAlive && piece.kind == PieceKind.Door && !piece.door.isOpen && Mathf.Abs(Mathf.Repeat(piece.transform.eulerAngles.y, 90f) - 45f) < 2f);

        static IEnumerator Revisit()
        {
            player.vitals.godMode = true;
            AutoPilot5ST.FreezeEnemies();
            yield return Wait(2f);
            List<string> saved = File.ReadAllLines(houseNotes).ToList();
            List<string> now = HouseNames();
            Check("a casa volta igual do arquivo", saved.Count > 50 && saved.SequenceEqual(now), $"{saved.Count} -> {now.Count} {string.Join(" | ", saved.Except(now).Concat(now.Except(saved)).Take(6))}");
            StructurePiece shared = SharedDoor();
            pilot.DroneShot("casa_reaberta", At(8f, 9f, 8f), At(0f, 2.8f, 0f), 58f, 400f);
            Check("porta diagonal fechada para testar", shared != null);
            if (shared == null || Array.IndexOf(Environment.GetCommandLineArgs(), "-constr71RevMp") < 0) yield break;
            Vector3 inside = shared.transform.position + shared.transform.forward * 1.2f + Vector3.up * 0.1f;
            float limit = 150f;
            PlayerAgent guest = null;
            while (guest == null && limit > 0f)
            {
                limit -= 0.5f;
                yield return Wait(0.5f);
                guest = Game.players.FirstOrDefault(other => other != player && other.isIdentified);
            }
            Check("convidado conectado", guest != null);
            if (guest == null) yield break;
            guest.vitals.godMode = true;
            Vector3 anchor = shared.transform.position;
            for (int i = 0; i < 16; i++)
            {
                if (Vector3.Distance(guest.transform.position, anchor) > 2.4f) guest.ServerTeleport(inside, 0f);
                yield return Wait(0.5f);
            }
            limit = 40f;
            while (!shared.door.isOpen && limit > 0f)
            {
                limit -= 0.1f;
                yield return Wait(0.1f);
            }
            Check("o convidado abre e o anfitrião vê", shared.door.isOpen);
            yield return Wait(4f);
            shared.door.open.Value = false;
            yield return Wait(8f);
        }

        static void BootVisitor(string[] args)
        {
            int role = Array.IndexOf(args, "-autopilot");
            if (role < 0 || role + 1 >= args.Length || args[role + 1] != "client" || Array.IndexOf(args, "-constr71RevMp") < 0) return;
            var holder = new GameObject("[Constr71Visita]");
            UnityEngine.Object.DontDestroyOnLoad(holder);
            holder.AddComponent<Visitor>();
        }

        sealed class Visitor : MonoBehaviour
        {
            bool started;

            void Update()
            {
                PlayerAgent local = Game.localPlayer;
                AutoPilot owner = FindAnyObjectByType<AutoPilot>();
                if (started || local == null || owner == null || !Game.worldReady) return;
                started = true;
                StartCoroutine(Act(owner, local));
            }

            static bool Passable(Transform door)
            {
                Physics.SyncTransforms();
                return Crosses(door.position - door.forward * 1.3f, door.position + door.forward * 1.3f, 0.35f);
            }

            IEnumerator Act(AutoPilot owner, PlayerAgent local)
            {
                yield return new WaitForSecondsRealtime(4f);
                owner.Note($"convidado vê {Game.building.count} peças, {Game.building.structures.Count(piece => piece.slanted)} diagonais");
                StructurePiece door = null;
                yield return new WaitUntil(() => (door = SharedDoor()) != null && Vector3.Distance(local.transform.position, door.transform.position) < 2.4f);
                yield return new WaitForSecondsRealtime(1f);
                Transform place = door.transform;
                bool shut = !Passable(place);
                door.door.Interact(local);
                yield return new WaitForSecondsRealtime(1.6f);
                bool open = door.door.isOpen && Passable(place);
                owner.Note((shut && open ? "OK    " : "FALHA ") + $"convidado: fechada barra={shut}, aberta passa={open}");
                float limit = 10f;
                while (door.door.isOpen && limit > 0f)
                {
                    limit -= Time.unscaledDeltaTime;
                    yield return null;
                }
                yield return new WaitForSecondsRealtime(1.4f);
                bool again = !door.door.isOpen && !Passable(place);
                owner.Note((again ? "OK    " : "FALHA ") + "o anfitrião fecha e no convidado ela barra de novo");
                yield return new WaitForSecondsRealtime(1f);
                owner.Leave();
            }
        }
    }
}
