using System.Collections.Generic;
using System.IO;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot74CASAS
    {
        const float wallGap = 0.2f;
        const float touch = 0.03f;

        sealed class Piece
        {
            public string name;
            public Vector3 center;
            public Vector3 half;
            public Vector3 floor;
            public Quaternion turn;
            public float top;
            public float low;
            public readonly List<Piece> boxes = new List<Piece>();
            public Vector3 front => turn * Vector3.forward;
            public Vector3 side => turn * Vector3.right;
        }

        sealed class Flaw
        {
            public string rule;
            public string where;
            public Vector3 eye;
            public Vector3 target;
        }

        static readonly HashSet<string> backed = new HashSet<string> { "Fogao", "Fogareiro", "Geladeira", "Guarda-roupa", "Comoda", "Bau", "Estante", "Livros", "Sofa", "Televisao", "Lareira", "Cama", "Beliche", "Criado", "Maca", "Escrivaninha", "Arquivo", "Armario", "Armeiro", "ArmarioRemedio", "Freezer", "Prateleira", "Piano", "Porta-palete", "Bancada", "Cocho", "Varas", "Sanitario", "Banco" };
        static readonly HashSet<string> served = new HashSet<string> { "Fogao", "Fogareiro", "Geladeira", "Guarda-roupa", "Comoda", "Bau", "Estante", "Livros", "Sofa", "Televisao", "Arquivo", "Armario", "Armeiro", "ArmarioRemedio", "Freezer", "Piano", "Bancada", "Sanitario" };
        static readonly HashSet<string> seats = new HashSet<string> { "Cadeira", "CadeiraEscritorio", "Mesa", "Mesinha", "Banqueta", "Tapete", "Quadro" };
        static readonly HashSet<string> homely = new HashSet<string> { "Cama", "Sofa", "Televisao", "Sanitario", "Guarda-roupa" };
        static readonly List<Vector2Int> queue = new List<Vector2Int>();
        static readonly List<Flaw> flaws = new List<Flaw>();
        static readonly StringBuilder report = new StringBuilder();
        static int index;
        static float next;
        static int total;

        public static void Register()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-casasCheck") >= 0) PoiBuild.recordAll = true;
            queue.Clear();
            flaws.Clear();
            report.Clear();
            index = 0;
            next = 0f;
            total = 0;
            AutoPilot.RegisterMode("casasCheck", Run);
            AutoPilot.ShareMode("casasCheck");
        }

        static void Run(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t < 1.5f) return;
            if (pilot.Once("casasSetup"))
            {
                player.vitals.godMode = true;
                foreach (int map in Numbers("-checkMaps", pilot.mapNumber))
                {
                    foreach (int seed in Numbers("-checkSeeds", pilot.worldSeed)) queue.Add(new Vector2Int(map, seed));
                }
                next = t;
            }
            if (t < next) return;
            if (index >= queue.Count)
            {
                if (!pilot.Once("casasFim")) return;
                File.WriteAllText(Path.Combine(pilot.shotFolder, "casas.txt"), report.ToString());
                pilot.Note((total == 0 ? "OK" : "FALHA") + $" casas: {total} defeitos em {queue.Count} mundos");
                pilot.Leave();
                return;
            }
            Vector2Int run = queue[index];
            if ((Game.terrain.map != Game.data.Map(run.x) || Game.terrain.seed != run.y) && pilot.Once("casasMundo" + index))
            {
                Game.terrain.GenerateWorld(Game.data.Map(run.x), run.y, pilot.worldGeneration);
                next = t + 1.5f;
                return;
            }
            index++;
            next = t + 0.3f;
            Inspect(pilot, run);
        }

        static void Inspect(AutoPilot pilot, Vector2Int run)
        {
            flaws.Clear();
            int rooms = 0;
            int pieces = 0;
            int print = 17;
            var names = new SortedDictionary<string, int>();
            IReadOnlyList<PoiRecord> records = Game.pois.buildRecords;
            for (int r = 0; r < records.Count; r++)
            {
                PoiRecord record = records[r];
                List<Piece> all = Pieces(record);
                foreach (Piece piece in all) print = Print(print, piece);
                for (int i = 0; i < record.rooms.Count; i++)
                {
                    PoiRoomRecord room = record.rooms[i];
                    if (room.name == "Torre" || room.name == "Terraco") continue;
                    var inside = new List<Piece>();
                    foreach (Piece piece in all)
                    {
                        if (Holds(room, piece.center, 0f) && Mathf.Abs(piece.floor.y - room.center.y) < 1.6f) inside.Add(piece);
                    }
                    if (inside.Count == 0) continue;
                    rooms++;
                    pieces += inside.Count;
                    foreach (Piece piece in inside) names[piece.name] = names.TryGetValue(piece.name, out int n) ? n + 1 : 1;
                    Room(record, room, inside);
                }
            }
            Crates();
            total += flaws.Count;
            var counts = new SortedDictionary<string, int>();
            foreach (Flaw flaw in flaws) counts[flaw.rule] = counts.TryGetValue(flaw.rule, out int n) ? n + 1 : 1;
            string head = $"mapa={run.x} semente={run.y} comodos={rooms} moveis={pieces} defeitos={flaws.Count}";
            pilot.Note(head);
            report.AppendLine("##### " + head);
            foreach (KeyValuePair<string, int> pair in counts)
            {
                pilot.Note($"  {pair.Key} x{pair.Value}");
                report.AppendLine($"  {pair.Key} x{pair.Value}");
            }
            foreach (KeyValuePair<string, int> pair in names) report.Append(pair.Key).Append('=').Append(pair.Value).Append(' ');
            report.AppendLine();
            foreach (Flaw flaw in flaws) report.AppendLine(flaw.rule + " | " + flaw.where);
            string gold = "OURO mapa=" + run.x + " semente=" + run.y + " " + AutoPilot5Gold.Describe();
            pilot.Note(gold + $" geracao={Game.terrain.lastGenerationMilliseconds}ms");
            report.AppendLine(gold);
            report.AppendLine($"DISPOSICAO mapa={run.x} semente={run.y} {print:x8}");
            Look(pilot, run);
            int limit = Numbers("-casasFotos", 0)[0];
            var shown = new Dictionary<string, int>();
            foreach (Flaw flaw in flaws)
            {
                shown.TryGetValue(flaw.rule, out int count);
                if (count >= limit) continue;
                shown[flaw.rule] = count + 1;
                AutoPilot5Q.Photo(pilot, $"{run.x}_{run.y}_{flaw.rule.Replace(' ', '_').Replace(':', '_')}_{count}", flaw.eye, flaw.target, 78f, 960, 540);
            }
        }

        static List<Piece> Pieces(PoiRecord record)
        {
            var found = new Dictionary<int, Piece>();
            var low = new Dictionary<int, Vector3>();
            var high = new Dictionary<int, Vector3>();
            for (int i = 0; i < record.parts.Count; i++)
            {
                PoiPart part = record.parts[i];
                if (part.group < 0 || part.glow || part.role == PartRole.Light) continue;
                PoiGroup group = record.groups[part.group];
                bool main = group.role == PartRole.Furniture || group.name == "Tapete" || group.name == "Quadro" || group.name == "Banco" || group.name == "Barril" || group.name == "Saco" || group.name == "Planta" || group.name == "Luminaria";
                if (!main || group.role == PartRole.Furniture && part.role == PartRole.Decor) continue;
                if (!found.TryGetValue(part.group, out Piece piece))
                {
                    if (part.shape != PartShape.Box && group.role == PartRole.Furniture && group.name != "Banqueta") continue;
                    piece = new Piece { name = group.name, turn = Quaternion.Euler(0f, part.rotation.eulerAngles.y, 0f) };
                    found.Add(part.group, piece);
                    low.Add(part.group, Vector3.one * float.MaxValue);
                    high.Add(part.group, Vector3.one * float.MinValue);
                }
                Quaternion inverse = Quaternion.Inverse(piece.turn);
                Vector3 center = inverse * part.center;
                Quaternion turn = inverse * part.rotation;
                Vector3 x = turn * Vector3.right * part.half.x;
                Vector3 y = turn * Vector3.up * part.half.y;
                Vector3 z = turn * Vector3.forward * part.half.z;
                var half = new Vector3(Mathf.Abs(x.x) + Mathf.Abs(y.x) + Mathf.Abs(z.x), Mathf.Abs(x.y) + Mathf.Abs(y.y) + Mathf.Abs(z.y), Mathf.Abs(x.z) + Mathf.Abs(y.z) + Mathf.Abs(z.z));
                low[part.group] = Vector3.Min(low[part.group], center - half);
                high[part.group] = Vector3.Max(high[part.group], center + half);
                if (part.role == PartRole.Collider) piece.boxes.Add(new Piece { turn = piece.turn, center = piece.turn * center, half = half, low = center.y - half.y, top = center.y + half.y });
            }
            var list = new List<Piece>();
            foreach (KeyValuePair<int, Piece> pair in found)
            {
                Piece piece = pair.Value;
                Vector3 a = low[pair.Key];
                Vector3 b = high[pair.Key];
                piece.half = (b - a) * 0.5f;
                piece.center = piece.turn * ((a + b) * 0.5f);
                piece.low = a.y;
                piece.top = b.y;
                piece.floor = new Vector3(piece.center.x, a.y, piece.center.z);
                list.Add(piece);
            }
            return list;
        }

        static void Room(PoiRecord record, PoiRoomRecord room, List<Piece> pieces)
        {
            bool station = record.GroupName(room.group).Contains("elegacia");
            string label = $"{record.name}/{record.GroupName(room.group)}/{room.name}";
            for (int i = 0; i < pieces.Count; i++)
            {
                Piece piece = pieces[i];
                string name = piece.name;
                float square = Mathf.Repeat(Mathf.DeltaAngle(room.rotation.eulerAngles.y, piece.turn.eulerAngles.y) + 45f, 90f) - 45f;
                if (Mathf.Abs(square) > 1f && name != "Atril" && name != "Banqueta" && name != "Barril" && name != "Saco" && name != "Planta" && name != "Luminaria" && name != "Castical") Add("torto: " + name, label, room, piece);
                if (name == "Quadro")
                {
                    float behind = ToWall(room, piece.center, piece.front) - piece.half.z;
                    float across = ToWall(room, piece.center, -piece.front) - piece.half.z;
                    if (Mathf.Min(behind, across) > 0.06f) Add("quadro longe da parede", label, room, piece);
                    foreach (Piece other in pieces)
                    {
                        if (other != piece && other.top > piece.low + 0.03f && other.low < piece.top && Overlap(piece, other) > 0.01f) Add("quadro tapado: " + other.name, label, room, piece);
                    }
                    continue;
                }
                float lift = piece.low - room.center.y;
                bool stage = room.name.Contains("ave") || name == "Banco";
                if (!stage && name != "Ferramentas" && (lift > touch || lift < -touch * 2f)) Add((lift > 0f ? "flutuando: " : "enterrado: ") + name, label + $" {lift:0.00}", room, piece);
                if (name == "Tapete") continue;
                float back = ToWall(room, piece.center, -piece.front) - piece.half.z;
                float ahead = ToWall(room, piece.center, piece.front) - piece.half.z;
                float right = ToWall(room, piece.center, piece.side) - piece.half.x;
                float left = ToWall(room, piece.center, -piece.side) - piece.half.x;
                if (Mathf.Min(Mathf.Min(back, ahead), Mathf.Min(left, right)) < -0.05f) Add("atravessa parede: " + name, label + $" {Mathf.Min(Mathf.Min(back, ahead), Mathf.Min(left, right)):0.00}", room, piece);
                bool pew = name == "Banco" && room.name.Contains("ave");
                bool island = station && name == "Escrivaninha" || name == "Bau" && Nearest(pieces, piece, "Beliche") != null;
                if (backed.Contains(name) && !pew && !island && back > (name == "Fogareiro" ? 0.32f : name == "Banco" ? 0.4f : wallGap))
                {
                    if (name != "Escrivaninha" || back < 1.2f) Add((ahead < 0.35f ? "frente na parede: " : "costas longe da parede: ") + name, label + $" {back:0.00}", room, piece);
                }
                if (served.Contains(name))
                {
                    Piece blocker = Blocker(pieces, piece, 0.5f);
                    if (blocker != null && blocker.name == "Balcao" && name == "Estante") blocker = null;
                    if (blocker != null || ahead < 0.55f) Add("frente tapada: " + name + (blocker != null ? " por " + blocker.name : string.Empty), label, room, piece);
                }
                for (int k = i + 1; k < pieces.Count; k++)
                {
                    Piece other = pieces[k];
                    if (other.name == "Tapete" || other.name == "Quadro" || piece.low > other.top - touch || other.low > piece.top - touch) continue;
                    if ((name == "Mesa" && other.name == "Cadeira" || name == "Cadeira" && other.name == "Mesa") || (name == "Escrivaninha" && other.name == "CadeiraEscritorio")) continue;
                    if (Overlap(piece, other) > 0.05f && (name != "Banqueta" || Pierces(other, piece)) && (other.name != "Banqueta" || Pierces(piece, other))) Add("moveis atravessados: " + name + " e " + other.name, label + $" {Overlap(piece, other):0.00}", room, piece);
                }
                if (name == "Cadeira" || name == "CadeiraEscritorio") Chair(label, room, pieces, piece, name == "Cadeira" ? "Mesa" : "Escrivaninha");
                if (name == "Televisao") Screen(label, room, pieces, piece);
                if (name == "Sofa" && piece.half.x < 0.7f) Armchair(label, room, pieces, piece);
                if (name == "Fogao") Cook(label, room, pieces, piece);
                if (name == "Mesinha") Low(label, room, pieces, piece);
                if (room.name == "Cozinha" && homely.Contains(name)) Add("fora de lugar: " + name + " na cozinha", label, room, piece);
                Openings(record, label, room, piece);
            }
        }

        static void Chair(string label, PoiRoomRecord room, List<Piece> pieces, Piece chair, string wanted)
        {
            Piece table = Nearest(pieces, chair, wanted);
            if (table == null)
            {
                Add("cadeira sem mesa", label, room, chair);
                return;
            }
            Vector3 to = Quaternion.Inverse(chair.turn) * (table.center - chair.center);
            if (to.z <= 0f || Mathf.Abs(to.x) > (wanted == "Mesa" ? table.half.x + table.half.z : 0.8f)) Add("cadeira de costas para a mesa", label, room, chair);
        }

        static void Screen(string label, PoiRoomRecord room, List<Piece> pieces, Piece screen)
        {
            Piece sofa = null;
            foreach (Piece piece in pieces)
            {
                if (piece.name == "Sofa" && piece.half.x > 0.7f) sofa = piece;
            }
            if (sofa == null) return;
            Vector3 to = Quaternion.Inverse(screen.turn) * (sofa.center - screen.center);
            Vector3 back = Quaternion.Inverse(sofa.turn) * (screen.center - sofa.center);
            if (back.z < 0.4f) Add("sofa de costas para a TV", label, room, screen);
            else if (to.z < 0.4f) Add("TV de costas para o sofa", label, room, screen);
            else if (Mathf.Abs(back.x) > Mathf.Max(1.2f, back.z * 1.2f) || Mathf.Abs(to.x) > Mathf.Max(1.2f, to.z * 1.2f)) Add("TV fora da vista do sofa", label + $" {to.x:0.0} {to.z:0.0}", room, screen);
        }

        static void Armchair(string label, PoiRoomRecord room, List<Piece> pieces, Piece chair)
        {
            Piece screen = Nearest(pieces, chair, "Televisao");
            if (screen == null) return;
            Vector3 to = Quaternion.Inverse(chair.turn) * (screen.center - chair.center);
            foreach (Piece sofa in pieces)
            {
                if (sofa.name == "Sofa" && sofa.half.x > 0.7f && (Quaternion.Inverse(chair.turn) * (sofa.center - chair.center)).z > 1.2f) return;
            }
            if (to.z < 0.3f) Add("poltrona sem ver a TV", label + $" {to.x:0.0} {to.z:0.0}", room, chair);
        }

        static void Cook(string label, PoiRoomRecord room, List<Piece> pieces, Piece stove)
        {
            Piece counter = Nearest(pieces, stove, "Bancada");
            if (counter == null) return;
            if (Vector3.Dot(counter.front, stove.front) < 0.9f)
            {
                Add("fogao virado para outro lado da bancada", label, room, stove);
                return;
            }
            float gap = Mathf.Abs(Vector3.Dot(stove.center - counter.center, counter.side)) - stove.half.x - counter.half.x;
            if (gap > 0.2f) Add("fogao solto da bancada", label + $" {gap:0.00}", room, stove);
        }

        static void Low(string label, PoiRoomRecord room, List<Piece> pieces, Piece table)
        {
            foreach (Piece sofa in pieces)
            {
                if (sofa.name != "Sofa" || sofa.half.x < 0.7f) continue;
                if (Mathf.Abs(Vector3.Dot(sofa.side, table.side)) < 0.9f) Add("mesinha atravessada do sofa", label, room, table);
            }
        }

        static void Openings(PoiRecord record, string label, PoiRoomRecord room, Piece piece)
        {
            for (int i = 0; i < record.openings.Count; i++)
            {
                PoiOpeningRecord opening = record.openings[i];
                if (opening.kind == OpeningKind.Vent || Mathf.Abs(opening.bottom - room.center.y) > 2f || !Holds(room, opening.center, 0.5f)) continue;
                Vector3 inward = Vector3.Dot(room.center - opening.center, opening.outward) > 0f ? opening.outward : -opening.outward;
                bool door = opening.kind != OpeningKind.Window;
                if (!door && piece.top < opening.bottom + 0.12f) continue;
                Vector3 along = Vector3.Cross(Vector3.up, inward);
                Vector3 to = piece.center - opening.center;
                float reachAlong = Mathf.Abs(Vector3.Dot(piece.side, along)) * piece.half.x + Mathf.Abs(Vector3.Dot(piece.front, along)) * piece.half.z;
                float reachIn = Mathf.Abs(Vector3.Dot(piece.side, inward)) * piece.half.x + Mathf.Abs(Vector3.Dot(piece.front, inward)) * piece.half.z;
                float cover = reachAlong + opening.width * 0.5f - Mathf.Abs(Vector3.Dot(to, along));
                float depth = Vector3.Dot(to, inward) - reachIn - opening.thickness * 0.5f;
                if (cover > 0.06f && depth < (door ? 0.75f : 0.3f) && Vector3.Dot(to, inward) > 0f) Add((door ? "tapa porta: " : "tapa janela: ") + piece.name, label + $" {cover:0.00} {depth:0.00}", room, piece);
            }
        }

        static void Crates()
        {
            LootCrate[] crates = Object.FindObjectsByType<LootCrate>(FindObjectsInactive.Exclude);
            foreach (LootCrate crate in crates)
            {
                if (crate.style == CrateStyle.Wood || crate.style == CrateStyle.Military || crate.style == CrateStyle.Altar || crate.style == CrateStyle.Old || crate.style == CrateStyle.Market || crate.style == CrateStyle.Cooler) continue;
                foreach (PoiRecord record in Game.pois.buildRecords)
                {
                    foreach (PoiRoomRecord room in record.rooms)
                    {
                        if (!Holds(room, crate.transform.position, 0f) || Mathf.Abs(room.center.y - crate.transform.position.y) > 0.5f) continue;
                        float back = ToWall(room, crate.transform.position, crate.transform.forward);
                        if (back < 0.6f) continue;
                        var piece = new Piece { name = crate.style.ToString(), center = crate.transform.position, turn = crate.transform.rotation * Quaternion.Euler(0f, 180f, 0f) };
                        Add("caixa de costas longe da parede: " + crate.style, $"{record.name}/{room.name} {back:0.00}", room, piece);
                    }
                }
            }
        }

        static Piece Nearest(List<Piece> pieces, Piece from, string name)
        {
            Piece best = null;
            foreach (Piece piece in pieces)
            {
                if (piece.name == name && (best == null || (piece.center - from.center).sqrMagnitude < (best.center - from.center).sqrMagnitude)) best = piece;
            }
            return best;
        }

        static Piece Blocker(List<Piece> pieces, Piece piece, float reach)
        {
            var probe = new Piece { turn = piece.turn, half = new Vector3(piece.half.x * 0.6f, 1f, reach * 0.5f), center = piece.center + piece.front * (piece.half.z + reach * 0.5f) };
            foreach (Piece other in pieces)
            {
                if (other == piece || seats.Contains(other.name) || other.low > piece.top) continue;
                if (Overlap(probe, other) > 0.05f) return other;
            }
            return null;
        }

        static float Overlap(Piece a, Piece b)
        {
            float least = float.MaxValue;
            for (int i = 0; i < 4; i++)
            {
                Vector3 axis = i == 0 ? a.side : i == 1 ? a.front : i == 2 ? b.side : b.front;
                float reach = Reach(a, axis) + Reach(b, axis);
                least = Mathf.Min(least, reach - Mathf.Abs(Vector3.Dot(b.center - a.center, axis)));
            }
            return least;
        }

        static int Print(int hash, Piece piece)
        {
            hash = WorldNoise.Combine(hash, WorldNoise.StableHash(piece.name));
            hash = WorldNoise.Combine(hash, Mathf.RoundToInt(piece.center.x * 50f));
            hash = WorldNoise.Combine(hash, Mathf.RoundToInt(piece.center.z * 50f));
            hash = WorldNoise.Combine(hash, Mathf.RoundToInt(piece.half.x * 50f));
            return WorldNoise.Combine(hash, Mathf.RoundToInt(piece.turn.eulerAngles.y) % 360);
        }

        static bool Pierces(Piece furniture, Piece stool)
        {
            foreach (Piece box in furniture.boxes)
            {
                if (box.low < stool.top - touch && stool.low < box.top - touch && Overlap(box, stool) > 0.02f) return true;
            }
            return furniture.boxes.Count == 0;
        }

        static void Look(AutoPilot pilot, Vector2Int run)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, "-casasOlhar");
            if (at < 0 || at + 1 >= args.Length) return;
            string[] views = args[at + 1].Split(';');
            for (int i = 0; i < views.Length; i++)
            {
                string[] text = views[i].Split(',');
                var values = new float[8];
                for (int k = 0; k < values.Length && k < text.Length; k++) float.TryParse(text[k], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out values[k]);
                if (values[0] != run.x || values[1] != run.y) continue;
                AutoPilot5Q.Photo(pilot, $"olhar_{run.x}_{run.y}_{i}", new Vector3(values[2], values[3], values[4]), new Vector3(values[5], values[6], values[7]), 82f, 960, 540);
            }
        }

        static float Reach(Piece piece, Vector3 axis) => Mathf.Abs(Vector3.Dot(piece.side, axis)) * piece.half.x + Mathf.Abs(Vector3.Dot(piece.front, axis)) * piece.half.z;

        static bool Holds(PoiRoomRecord room, Vector3 point, float margin)
        {
            Vector3 local = Quaternion.Inverse(room.rotation) * (point - room.center);
            return Mathf.Abs(local.x) < room.half.x + margin && Mathf.Abs(local.z) < room.half.y + margin && local.y > -0.5f && local.y < 3f;
        }

        static float ToWall(PoiRoomRecord room, Vector3 point, Vector3 direction)
        {
            Vector3 local = Quaternion.Inverse(room.rotation) * (point - room.center);
            Vector3 way = Quaternion.Inverse(room.rotation) * direction;
            float x = Mathf.Abs(way.x) < 0.01f ? float.MaxValue : (room.half.x - local.x * Mathf.Sign(way.x)) / Mathf.Abs(way.x);
            float z = Mathf.Abs(way.z) < 0.01f ? float.MaxValue : (room.half.y - local.z * Mathf.Sign(way.z)) / Mathf.Abs(way.z);
            return Mathf.Min(x, z);
        }

        static void Add(string rule, string where, PoiRoomRecord room, Piece piece)
        {
            Vector3 middle = room.center + Vector3.up * 1.7f;
            Vector3 away = middle - piece.center;
            away.y = 0f;
            Vector3 eye = new Vector3(piece.center.x, middle.y, piece.center.z) + (away.sqrMagnitude > 0.2f ? away.normalized : piece.front) * Mathf.Max(2.4f, away.magnitude);
            Vector3 local = Quaternion.Inverse(room.rotation) * (eye - room.center);
            local.x = Mathf.Clamp(local.x, -room.half.x + 0.3f, room.half.x - 0.3f);
            local.z = Mathf.Clamp(local.z, -room.half.y + 0.3f, room.half.y - 0.3f);
            flaws.Add(new Flaw { rule = rule, where = where + $" @{piece.center.x:0.0},{piece.center.y:0.0},{piece.center.z:0.0}", eye = room.center + room.rotation * local, target = new Vector3(piece.center.x, room.center.y + 0.8f, piece.center.z) });
        }

        static List<int> Numbers(string key, int fallback)
        {
            var result = new List<int>();
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, key);
            if (at >= 0 && at + 1 < args.Length)
            {
                foreach (string part in args[at + 1].Split(','))
                {
                    if (int.TryParse(part, out int value)) result.Add(value);
                }
            }
            if (result.Count == 0) result.Add(fallback);
            return result;
        }
    }
}
