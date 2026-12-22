using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot5U
    {
        static int passed;
        static int failed;
        static readonly Collider[] overlaps = new Collider[64];

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            passed = 0;
            failed = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("mundoAntigo", (pilot, player, t) => Begin(pilot, t, () => RunOldWorld(pilot, player)));
            AutoPilot.RegisterMode("regrasAtualizacao", (pilot, player, t) => Begin(pilot, t, () => RunRules(pilot)));
            string[] args = System.Environment.GetCommandLineArgs();
            bool shots = System.Array.IndexOf(args, "-fotosAtualizacao") >= 0;
            bool accept = System.Array.IndexOf(args, "-aceitaOferta") >= 0;
            if (!shots && !accept) return;
            var watcher = new GameObject("[Vigia U]");
            Object.DontDestroyOnLoad(watcher);
            if (shots) watcher.AddComponent<MenuShots>();
            else watcher.AddComponent<OfferClick>();
        }

        class OfferClick : MonoBehaviour
        {
            float opened;

            void Update()
            {
                if (Game.ui == null || Game.ui.dialog == null || !Game.ui.dialog.isOpen) return;
                opened += Time.unscaledDeltaTime;
                if (opened < 1f) return;
                Debug.Log("[Teste] Aceitando a oferta de atualizar.");
                var pilot = FindAnyObjectByType<AutoPilot>();
                if (pilot != null) pilot.enabled = false;
                Click(Game.ui.dialog, "Confirm");
                Destroy(gameObject);
            }
        }

        class MenuShots : MonoBehaviour
        {
            IEnumerator Start()
            {
                while (Game.ui == null || Game.session == null || FindAnyObjectByType<AutoPilot>() == null) yield return null;
                var pilot = FindAnyObjectByType<AutoPilot>();
                for (float waited = 0f; waited < 1.5f; waited += Time.unscaledDeltaTime) yield return null;
                pilot.enabled = false;
                UpdateManager updates = UpdateManager.instance;
                if (updates != null)
                {
                    float limit = Time.realtimeSinceStartup + 25f;
                    while ((updates.state == UpdateState.Idle || updates.state == UpdateState.Checking || updates.state == UpdateState.Available) && Time.realtimeSinceStartup < limit) yield return null;
                    yield return new WaitForSecondsRealtime(1.2f);
                    pilot.Shot("u_tela_" + updates.state);
                    if (updates.state != UpdateState.Offline)
                    {
                        updates.Postpone();
                        yield return new WaitForSecondsRealtime(0.8f);
                        pilot.Shot("u_depois_" + updates.state);
                        UpdateManager.OfferFor("1-99.0.0");
                        yield return new WaitForSecondsRealtime(0.5f);
                        pilot.Shot("u_oferta");
                        Game.ui.dialog.Close();
                        yield return new WaitForSecondsRealtime(0.3f);
                    }
                }
                Click(Game.ui.mainMenu, "Host");
                yield return new WaitForSecondsRealtime(0.9f);
                pilot.Shot("u_mundos");
                yield return new WaitForSecondsRealtime(0.3f);
                Application.Quit();
            }
        }

        static void Click(Component parent, string name)
        {
            foreach (UnityEngine.UI.Button button in parent.GetComponentsInChildren<UnityEngine.UI.Button>(true))
            {
                if (button.name != name || !button.gameObject.activeInHierarchy) continue;
                button.onClick.Invoke();
                return;
            }
        }

        static void Begin(AutoPilot pilot, float t, System.Func<IEnumerator> routine)
        {
            if (t > 2f && pilot.Once("uStart")) pilot.StartCoroutine(routine());
        }

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static IEnumerator RunOldWorld(AutoPilot pilot, PlayerAgent player)
        {
            if (player.vitals != null) player.vitals.godMode = true;
            string folder = Game.save.savesFolder;
            string stem = SaveFolders.Argument("-loadWorld");
            pilot.Shot("aviso");
            WorldSummary[] list = Game.save.ListWorlds();
            foreach (WorldSummary world in list) pilot.Note($"lista: \"{world.name}\" versão {world.gameVersion} importado de \"{world.importedFrom}\" dia {world.day} {world.lastPlayedText} mapa {world.mapName}");
            string copy = Directory.Exists(Path.Combine(folder, SaveMigration.copiesFolder)) ? Directory.GetFiles(Path.Combine(folder, SaveMigration.copiesFolder), stem + ".formato*.json").FirstOrDefault() : null;
            bool again = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-segundaVez") >= 0;
            Check(pilot, copy != null, "cópia do save original guardada antes de converter");
            if (copy != null) Compare(pilot, JsonUtility.FromJson<WorldSave>(File.ReadAllText(copy)), again);
            pilot.Note($"relocação: ajustadas={SaveRelocator.lastAdjusted} bases movidas={SaveRelocator.lastMoved} sem lugar={SaveRelocator.lastStuck}");
            Inspect(pilot);
            yield return Photograph(pilot);
            pilot.Note($"jogador {player.displayName} em {player.transform.position}, chão {Game.terrain.GroundHeight(player.transform.position.x, player.transform.position.z, player.transform.position.y):0.00}, preso={Stuck(player.transform.position)}");
            Check(pilot, !Stuck(player.transform.position), "jogador fora de paredes");
            Game.save.SaveWorld();
            yield return new WaitForSecondsRealtime(0.5f);
            WorldSave written = JsonUtility.FromJson<WorldSave>(File.ReadAllText(Path.Combine(folder, stem + ".json")));
            Check(pilot, written.saveFormat == SaveMigration.currentFormat && written.worldGeneration == SaveMigration.adaptedGeneration && written.gameVersion == Application.version, $"salvo no formato {written.saveFormat}, geração {written.worldGeneration}, versão {written.gameVersion}, importado de {written.importedFrom}");
            foreach (PlayerSave waiting in written.players.Where(other => !string.IsNullOrEmpty(other.pendingNotice))) pilot.Note($"recado guardado para {waiting.name}: {waiting.pendingNotice}");
            if (copy != null)
            {
                WorldSave source = JsonUtility.FromJson<WorldSave>(File.ReadAllText(copy));
                Check(pilot, written.players.Count >= source.players.Count && written.structures.Count == source.structures.Count, $"jogadores {source.players.Count}->{written.players.Count}, construções {source.structures.Count}->{written.structures.Count}");
                foreach (PlayerSave old in source.players)
                {
                    PlayerSave now = written.players.Find(other => other.name == old.name);
                    string before = Items(old.inventory);
                    string after = now != null ? Items(now.inventory) : "ausente";
                    Check(pilot, now != null && before == after, $"mochila de {old.name}: {(before == after ? Total(old.inventory) + " itens iguais" : before + " => " + after)}");
                }
                Check(pilot, written.day >= source.day && written.bossCycle >= source.bossCycle, $"progresso: dia {source.day}->{written.day}, chefes {source.bossCycle}->{written.bossCycle}");
            }
            pilot.Note($"resultado mundoAntigo: {passed} OK, {failed} falhas");
            pilot.Shot("fim");
            pilot.Leave();
        }

        static IEnumerator RunRules(AutoPilot pilot)
        {
            string[,] order = { { "0.5.1", "0.5.0" }, { "0.10.0", "0.9.9" }, { "1.0", "0.99.99" }, { "0.5.0.1", "0.5.0" } };
            for (int i = 0; i < order.GetLength(0); i++) Check(pilot, GameVersion.IsNewer(order[i, 0], order[i, 1]) && !GameVersion.IsNewer(order[i, 1], order[i, 0]), order[i, 0] + " é mais nova que " + order[i, 1]);
            Check(pilot, !GameVersion.IsNewer("0.5.0", "0.5.0") && !GameVersion.IsNewer("0.5.0", "0.5") && !GameVersion.IsNewer("abc", "0.5.0") && !GameVersion.IsNewer("", "0.5.0"), "versões iguais ou inválidas não contam como novas");
            string root = Path.Combine(pilot.shotFolder, "regras");
            string[] attacks = { "../fora.txt", "a/../../fora.txt", "C:/fora.txt", "/fora.txt", "\\\\pc\\fora.txt", "a\\..\\..\\fora.txt", "NUL", "a/con.txt", "a/b.txt:dados", "a//b", "a/ ", "a.", "", "." };
            foreach (string attack in attacks) Check(pilot, Throws(() => UpdateFiles.SafePath(root, attack)), "caminho recusado: " + attack);
            Check(pilot, UpdateFiles.SafePath(root, "Ilhado_Data/Managed/a.dll") == Path.GetFullPath(Path.Combine(root, "Ilhado_Data", "Managed", "a.dll")), "caminho comum aceito");
            Directory.CreateDirectory(root);
            string zip = Path.Combine(root, "ataque.zip");
            string outside = Path.Combine(pilot.shotFolder, "fora.txt");
            using (var archive = new System.IO.Compression.ZipArchive(File.Create(zip), System.IO.Compression.ZipArchiveMode.Create))
            {
                using (var writer = new StreamWriter(archive.CreateEntry("../../fora.txt").Open())) writer.Write("invadiu");
            }
            Check(pilot, Throws(() => UpdateFiles.Extract(zip, Path.Combine(root, "saida", "dentro"), null, default)) && !File.Exists(outside), "zip com caminho para fora é recusado e nada vaza");
            string sample = new string('a', 64);
            Check(pilot, new UpdateInfo { version = "0.5.1", file = "Ilhado-0.5.1-Windows.zip", size = 5, sha256 = sample }.Problem() == null, "version.json correto aceito");
            string[] names = { "../a.zip", "a/b.zip", "a.exe", "http://x/a.zip", "", null, "a.zip?x=1", ".zip" };
            foreach (string name in names) Check(pilot, new UpdateInfo { version = "0.5.1", file = name, size = 5, sha256 = sample }.Problem() != null, "nome de arquivo recusado: " + name);
            Check(pilot, new UpdateInfo { version = "0.5.1", file = "a.zip", size = 0, sha256 = sample }.Problem() != null && new UpdateInfo { version = "0.5.1", file = "a.zip", size = 5, sha256 = "abc" }.Problem() != null, "tamanho e assinatura inválidos recusados");
            Check(pilot, UpdateFiles.Quote("C:\\Meus Jogos\\Ilha ção\\") == "\"C:\\Meus Jogos\\Ilha ção\\\\\"" && UpdateFiles.Quote("a\"b") == "\"a\\\"b\"", "argumentos com espaço, acento e aspas");
            Check(pilot, UpdateFiles.FreeSpace(pilot.shotFolder) > 0 && UpdateFiles.FreeSpace(pilot.shotFolder) < long.MaxValue, "espaço livre lido: " + UpdateManager.Megabytes(UpdateFiles.FreeSpace(pilot.shotFolder)) + " MB");
            Check(pilot, UpdateFiles.IsWritable(pilot.shotFolder, out string _), "pasta gravável reconhecida");
            Check(pilot, UpdateManager.CleanVersion("1-0.5.1") == "0.5.1" && !UpdateManager.IsNewerHost("1-" + Application.version) && UpdateManager.IsNewerHost("1-99.0"), "versão do host lida da recusa");
            bool lowArea = UpdateFiles.defaultFolder.IndexOf("LocalLow", System.StringComparison.OrdinalIgnoreCase) >= 0;
            Check(pilot, !lowArea && Path.IsPathRooted(UpdateFiles.defaultFolder), "a versão nova é preparada fora da área de baixa permissão do Windows");
            RunSaveRules(pilot);
            pilot.Note($"resultado regrasAtualizacao: {passed} OK, {failed} falhas");
            yield return null;
            pilot.Leave();
        }

        static void RunSaveRules(AutoPilot pilot)
        {
            SaveSystem save = Game.save;
            string folder = save.savesFolder;
            var newer = new WorldSave { worldName = "Teste Futuro U", saveFormat = SaveMigration.currentFormat + 1, gameVersion = "9.0.0", worldGeneration = 1 };
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, "Teste Futuro U.json");
            string text = JsonUtility.ToJson(newer);
            File.WriteAllText(path, text);
            WorldSummary listed = save.ListWorlds().FirstOrDefault(world => world.name == "Teste Futuro U");
            Check(pilot, listed.isNewer && listed.gameVersion == "9.0.0", "mundo de versão mais nova aparece marcado na lista");
            var probe = pilot.gameObject.AddComponent<SaveSystem>();
            Game.save = save;
            bool opened = probe.LoadInto("Teste Futuro U", out WorldConfig _);
            Check(pilot, !opened && File.ReadAllText(path) == text, "formato mais novo recusado sem mexer no arquivo: " + probe.lastError);
            Object.DestroyImmediate(probe);
            Game.save = save;
            File.Delete(path);
        }

        static bool Throws(System.Action action)
        {
            try
            {
                action();
                return false;
            }
            catch (System.Exception)
            {
                return true;
            }
        }

        static void Compare(AutoPilot pilot, WorldSave source, bool again)
        {
            source.Normalize();
            List<StructureSave> live = Game.building.CaptureStructures();
            Check(pilot, Pieces(source.structures) == Pieces(live), $"peças {source.structures.Count} no arquivo, {live.Count} no mundo");
            Check(pilot, Storages(source.structures) == Storages(live), "conteúdo das caixas idêntico: " + source.structures.Sum(piece => Total(piece.storage)) + " itens");
            float expected = source.structures.Sum(piece => BuildingSystem.StartHealth(Game.data.buildCatalog.Find(piece.pieceId), piece, false));
            Check(pilot, Mathf.Abs(expected - live.Sum(piece => piece.health)) < 1f, $"vida somada {expected:0} (na proporção do máximo de hoje) / {live.Sum(piece => piece.health):0}");
            if (again) Check(pilot, SaveRelocator.lastAdjusted == 0 && SaveRelocator.lastMoved == 0, "segunda abertura não mexe mais nas bases");
            int blocked = 0;
            int buried = 0;
            foreach (StructureSave piece in source.structures)
            {
                if (Blocked(piece)) blocked++;
                if (Buried(piece)) buried++;
            }
            pilot.Note($"sem adaptação: {blocked} peças dentro de prédios e {buried} enterradas, de {source.structures.Count}");
            var moves = new Dictionary<string, int>();
            for (int i = 0; i < source.structures.Count; i++)
            {
                Vector3 delta = Game.save.current.structures[i].position - source.structures[i].position;
                string key = $"({delta.x:0.0}, {delta.y:0.00}, {delta.z:0.0})";
                moves[key] = moves.TryGetValue(key, out int count) ? count + 1 : 1;
            }
            pilot.Note("deslocamentos: " + string.Join("  ", moves.Select(pair => pair.Key + " x" + pair.Value)));
        }

        static void Inspect(AutoPilot pilot)
        {
            List<StructureSave> live = Game.building.CaptureStructures();
            int blocked = 0;
            int buried = 0;
            int floating = 0;
            foreach (StructureSave piece in live)
            {
                if (Blocked(piece))
                {
                    blocked++;
                    pilot.Note("ainda bloqueada: " + piece.pieceId + " " + piece.position + " por " + blocker);
                }
                if (Buried(piece))
                {
                    buried++;
                    pilot.Note("ainda enterrada: " + piece.pieceId + " " + piece.position);
                }
                BuildPiece definition = Game.data.buildCatalog.Find(piece.pieceId);
                if (definition.kind == PieceKind.Placeable && !Physics.Raycast(piece.position + Vector3.up * 0.15f, Vector3.down, 0.45f, Layers.groundMask, QueryTriggerInteraction.Ignore))
                {
                    floating++;
                    pilot.Note("no ar: " + piece.pieceId + " " + piece.position);
                }
            }
            int hostile = live.Count(piece => Game.pois.pois.Any(place => (place.kind == PoiKind.Camp || place.kind == PoiKind.Military || place.kind == PoiKind.Outpost || place.kind == PoiKind.BossArena) && new Vector2(place.position.x - piece.position.x, place.position.z - piece.position.z).magnitude < place.radius));
            if (SaveRelocator.lastAdjusted > 0) Check(pilot, hostile == 0, hostile + " peças em território inimigo");
            Check(pilot, blocked == 0 && buried == 0 && floating == 0, $"depois de abrir: {blocked} dentro de prédios, {buried} enterradas, {floating} no ar, de {live.Count}");
        }

        static string blocker;

        static bool Blocked(StructureSave piece)
        {
            BuildPiece definition = Game.data.buildCatalog.Find(piece.pieceId);
            if (definition == null) return false;
            var template = definition.prefab.GetComponent<StructurePiece>();
            bool placeable = definition.kind == PieceKind.Placeable;
            Vector3 half = Vector3.Max(template.boundsSize * 0.5f - Vector3.one * 0.15f, Vector3.one * 0.05f);
            if (placeable) half.y = Mathf.Max(0.05f, half.y - 0.06f);
            Vector3 middle = piece.position + piece.rotation * template.boundsCenter + Vector3.up * (placeable ? 0.06f : 0f);
            if (definition.kind == PieceKind.Foundation)
            {
                half = new Vector3(1.4f, 1f, 1.4f);
                middle = piece.position + Vector3.up * 1.15f;
            }
            int count = Physics.OverlapBoxNonAlloc(middle, half, overlaps, piece.rotation, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (!overlaps[i].transform.IsChildOf(Game.pois.transform)) continue;
                blocker = overlaps[i].name + " em " + overlaps[i].bounds.center.ToString("0.0") + " tamanho " + overlaps[i].bounds.size.ToString("0.0") + " dentro de " + (overlaps[i].transform.parent != null ? overlaps[i].transform.parent.name : "nada");
                return true;
            }
            return false;
        }

        static bool Buried(StructureSave piece)
        {
            BuildPiece definition = Game.data.buildCatalog.Find(piece.pieceId);
            if (definition == null) return false;
            float ground = Game.terrain.GroundHeight(piece.position.x, piece.position.z, piece.position.y);
            return ground > piece.position.y + (definition.kind == PieceKind.Placeable ? 0.12f : 0.25f);
        }

        static bool Stuck(Vector3 feet)
        {
            int count = Physics.OverlapCapsuleNonAlloc(feet + Vector3.up * 0.6f, feet + Vector3.up * 1.5f, 0.25f, overlaps, Layers.worldMask | Layers.defaultMask | Layers.structureMask, QueryTriggerInteraction.Ignore);
            return count > 0;
        }

        static IEnumerator Photograph(AutoPilot pilot)
        {
            var left = new List<StructureSave>(Game.building.CaptureStructures());
            int index = 0;
            while (left.Count > 0 && index < 8)
            {
                Vector3 seed = left[0].position;
                List<StructureSave> near = left.Where(piece => (piece.position - seed).magnitude < 14f).ToList();
                left.RemoveAll(piece => near.Contains(piece));
                Vector3 middle = Vector3.zero;
                foreach (StructureSave piece in near) middle += piece.position / near.Count;
                Vector3 target = middle + Vector3.up;
                Game.localPlayer.motor.Teleport(middle + new Vector3(5f, 6f, 5f), 0f);
                yield return new WaitForSecondsRealtime(1.2f);
                pilot.DroneShot("base" + index + "_perto", target + new Vector3(9f, 6f, -9f), target, 60f, 600f);
                pilot.DroneShot("base" + index + "_longe", target + new Vector3(-28f, 24f, 28f), target, 60f, 900f);
                index++;
            }
        }

        static string Pieces(List<StructureSave> list) => string.Join(",", list.GroupBy(piece => piece.pieceId).OrderBy(group => group.Key, System.StringComparer.Ordinal).Select(group => group.Key + "x" + group.Count()));

        static string Storages(List<StructureSave> list) => string.Join("|", list.Select(piece => Items(piece.storage)).Where(text => text.Length > 0).OrderBy(text => text, System.StringComparer.Ordinal));

        static int Total(InventorySave save) => save == null || save.items == null ? 0 : save.items.Sum(item => item.amount);

        static string Items(InventorySave save)
        {
            if (save == null || save.items == null) return string.Empty;
            var builder = new StringBuilder();
            foreach (IGrouping<string, InventorySaveItem> group in save.items.GroupBy(item => item.id + ":" + item.data).OrderBy(group => group.Key, System.StringComparer.Ordinal)) builder.Append(group.Key).Append('x').Append(group.Sum(item => item.amount)).Append(' ');
            return builder.ToString();
        }
    }
}
