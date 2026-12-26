using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot80MARCAS
    {
        static AutoPilot pilot;
        static int passed;
        static int failed;

        static MapMarks marks => MapMarks.instance;
        static MapScreen map => Game.ui.map;

        public static void Register()
        {
            passed = 0;
            failed = 0;
            Mode("marcas80", Alone, false);
            Mode("marcasVolta80", Again, false);
            Mode("marcasFotos80", Album, false);
            Mode("marcasRede80", Pair, true);
        }

        static void Mode(string flag, System.Func<PlayerAgent, IEnumerator> run, bool shared)
        {
            AutoPilot.RegisterMode(flag, (owner, player, t) =>
            {
                if (t < 2f || !owner.Once(flag)) return;
                pilot = owner;
                owner.Once("timeout");
                owner.StartCoroutine(run(player));
            });
            if (shared) AutoPilot.ShareMode(flag);
        }

        static void Check(bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
            Debug.Log("[Marcas] " + (ok ? "OK    " : "FALHA ") + text);
        }

        static void End(string name)
        {
            pilot.Note($"resultado {name}: {passed} OK, {failed} falhas");
            pilot.Leave();
        }

        static WaitForSecondsRealtime Wait(float seconds) => new WaitForSecondsRealtime(seconds);

        static float Flat(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

        static bool Click(Vector2 screen, PointerEventData.InputButton button, GameObject wanted = null)
        {
            var data = new PointerEventData(EventSystem.current) { position = screen, pressPosition = screen, button = button };
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(data, hits);
            if (hits.Count == 0) return false;
            data.pointerCurrentRaycast = hits[0];
            GameObject handler = ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject);
            if (handler == null || wanted != null && handler != wanted) return false;
            ExecuteEvents.Execute(handler, data, ExecuteEvents.pointerClickHandler);
            return true;
        }

        static bool Press(string name)
        {
            foreach (Button button in map.GetComponentsInChildren<Button>())
            {
                if (button.name != name) continue;
                Camera camera = InventoryUi.EventCamera(map);
                RectTransform rect = (RectTransform)button.transform;
                Vector2 at = RectTransformUtility.WorldToScreenPoint(camera, rect.TransformPoint(rect.rect.center + new Vector2(5f, 2f)));
                bool hit = Click(at, PointerEventData.InputButton.Left, button.gameObject);
                Check(hit, "clique no botão " + name);
                return hit;
            }
            return false;
        }

        static void Type(string text) => map.GetComponentsInChildren<TMP_InputField>(true).First(field => field.name == "Nome").text = text;

        static Vector3 Around(float angle, float distance)
        {
            float turn = angle * Mathf.Deg2Rad;
            return MapMarks.Ground(new Vector3(Mathf.Sin(turn) * distance, 0f, Mathf.Cos(turn) * distance));
        }

        static MapMarks.View Newest() => marks.visible.OrderBy(view => view.id).LastOrDefault();

        static IEnumerator Alone(PlayerAgent player)
        {
            player.vitals.godMode = true;
            Check(marks != null, "marcações existem no mundo");
            Check(GameInput.KeyLabel(GameButton.Mark) == "H", "tecla de marcar: " + GameInput.KeyLabel(GameButton.Mark));
            Check(marks.visible.Count == 0, "mundo novo começa sem marcações");
            Game.ui.OpenMap();
            yield return Wait(1f);
            pilot.Shot("m00_mapa_vazio");
            yield return Wait(0.3f);
            float extent = Game.terrain.mapWorldSize * 0.5f;
            foreach (float zoom in new[] { 1f, 4f, 8f })
            {
                for (int quarter = 0; quarter < 4; quarter++)
                {
                    var target = new Vector3((quarter % 2 == 0 ? 0.43f : -0.43f) * extent, 0f, (quarter < 2 ? 0.37f : -0.37f) * extent);
                    map.LookAt(target + new Vector3(40f, 0f, -35f) / zoom, zoom);
                    yield return Wait(0.15f);
                    bool inside = map.ScreenPointOf(target, out Vector2 screen);
                    bool hit = Click(screen, PointerEventData.InputButton.Right);
                    yield return Wait(0.15f);
                    bool opened = map.isMarkPanelOpen;
                    int before = marks.visible.Count;
                    Press("Salvar");
                    yield return Wait(0.35f);
                    MapMarks.View made = Newest();
                    float error = made != null ? Flat(made.position, target) : -1f;
                    Check(inside && hit && opened && marks.visible.Count == before + 1 && error >= 0f && error < 3f / Mathf.Max(1f, zoom * 0.5f), $"clique zoom {zoom} quadrante {quarter}: erro {error:0.00} m, painel {opened}");
                    if (made == null) continue;
                    marks.Remove(made.id);
                    yield return Wait(0.3f);
                }
            }
            Check(marks.visible.Count == 0, "apagou todas: " + marks.visible.Count);
            Vector3 home = Around(20f, 170f);
            map.LookAt(home, 2.4f);
            yield return Wait(0.3f);
            map.ScreenPointOf(home, out Vector2 at);
            Click(at, PointerEventData.InputButton.Right);
            yield return Wait(0.4f);
            Check(EventSystem.current.currentSelectedGameObject != null && EventSystem.current.currentSelectedGameObject.name == "Nome", "nome já pronto para escrever");
            Type("Nossa base çãé");
            Press("Icone1");
            Press("Cor5");
            Press("Seguir");
            yield return Wait(0.4f);
            pilot.Shot("m01_painel_novo");
            yield return Wait(0.3f);
            Press("Salvar");
            yield return Wait(0.5f);
            MapMarks.View mine = Newest();
            Check(mine != null && mine.title == "Nossa base çãé" && mine.data.icon == 1 && mine.data.color == 5 && mine.data.shared && mine.mine, $"criada: {mine?.title} ícone {mine?.data.icon} cor {mine?.data.color}");
            Check(mine != null && marks.followedId == mine.id, "seguindo a nova");
            map.ScreenPointOf(home, out at);
            Click(at + new Vector2(0f, 12f), PointerEventData.InputButton.Left);
            yield return Wait(0.4f);
            Check(map.isMarkPanelOpen, "clique na marcação abre o painel");
            Type("Cofre");
            Press("Icone2");
            Press("Cor0");
            Press("Grupo");
            yield return Wait(0.3f);
            pilot.Shot("m02_painel_editar");
            yield return Wait(0.3f);
            Press("Salvar");
            yield return Wait(0.5f);
            mine = Newest();
            Check(marks.visible.Count == 1 && mine.title == "Cofre" && mine.data.icon == 2 && mine.data.color == 0 && !mine.data.shared, $"editada: {mine.title}, grupo {mine.data.shared}");
            map.ScreenPointOf(Around(200f, 60f), out at);
            Click(at, PointerEventData.InputButton.Right);
            yield return Wait(0.3f);
            Game.ui.HandleEscape();
            yield return Wait(0.2f);
            Check(map.isOpen, "Esc com o painel aberto não fecha o mapa");
            Press("Apagar");
            yield return Wait(0.4f);
            Check(!map.isMarkPanelOpen && marks.visible.Count == 1, "cancelar não cria");
            Press("MarcarAqui");
            yield return Wait(0.4f);
            Check(map.isMarkPanelOpen, "marcar aqui abre o painel");
            Press("Salvar");
            yield return Wait(0.4f);
            Check(marks.visible.Count == 2 && Vector3.Distance(Newest().position, player.transform.position) < 1.5f, "marcar aqui usa a posição do jogador");
            for (int i = 0; i < 24; i++)
            {
                marks.Place(Around(i * 15f, 120f + i * 12f), string.Empty, i % 8, i % 8, i % 3 == 0);
                yield return Wait(0.3f);
            }
            yield return Wait(0.5f);
            Check(marks.CountMine() == MapMarks.limit, "limite de " + MapMarks.limit + ": " + marks.CountMine());
            pilot.Shot("m03_mapa_cheio");
            yield return Wait(0.3f);
            marks.Place(new Vector3(float.NaN, 0f, 0f), "x", 0, 0, true);
            foreach (MapMarks.View extra in marks.visible.Where(view => view.id > Newest().id - 14).ToList())
            {
                marks.Remove(extra.id);
                yield return Wait(0.3f);
            }
            Game.ui.CloseAll();
            yield return Wait(0.5f);
            Check(marks.visible.Count == 6, "restaram " + marks.visible.Count);
            Game.save.SaveWorld();
            yield return Wait(1f);
            Directory.CreateDirectory(SaveFolders.root);
            File.WriteAllLines(Path.Combine(SaveFolders.root, "marcas.txt"), Digest());
            Check(Digest().Count == 6, "resumo gravado");
            End("marcas80");
        }

        static List<string> Digest() => marks.visible.Where(view => !view.isQuick).OrderBy(view => view.id).Select(view => $"{view.id}|{view.owner}|{view.name}|{view.data.icon}|{view.data.color}|{view.data.shared}|{view.position.x:0.0}|{view.position.y:0.0}|{view.position.z:0.0}").ToList();

        static IEnumerator Again(PlayerAgent player)
        {
            yield return Wait(1.5f);
            string file = Path.Combine(SaveFolders.root, "marcas.txt");
            List<string> now = Digest();
            foreach (string line in now) pilot.Note(line);
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-mundoVelho") >= 0)
            {
                Check(marks != null && now.Count == 0, "mundo antigo abre sem marcações");
                marks.Place(player.transform.position, "Primeira", 0, 3, true);
                yield return Wait(0.5f);
                Check(marks.visible.Count == 1, "mundo antigo aceita marcações");
                Game.save.SaveWorld();
                yield return Wait(1f);
            }
            else Check(File.Exists(file) && File.ReadAllLines(file).SequenceEqual(now), $"voltaram iguais: {now.Count}");
            int highest = marks.visible.Count > 0 ? marks.visible.Max(view => view.id) : 0;
            marks.Place(player.transform.position, "Depois", 0, 0, false);
            yield return Wait(0.5f);
            Check(Newest().id == highest + 1, "número novo não repete: " + Newest().id);
            End("marcasVolta80");
        }

        static IEnumerator Album(PlayerAgent player)
        {
            player.vitals.godMode = true;
            Vector3 stand = Open(player);
            string[] names = { "Nossa base", "Baú do chefe", "Jipe parado", "Ninho de lobos", "Minério bom" };
            int[] icons = { 1, 2, 4, 3, 5 };
            int[] colors = { 5, 0, 7, 2, 6 };
            float[] turns = { 0f, 24f, -26f, 46f, -58f };
            float[] reach = { 300f, 45f, 95f, 140f, 30f };
            for (int i = 0; i < names.Length; i++)
            {
                float turn = turns[i] * Mathf.Deg2Rad;
                marks.Place(MapMarks.Ground(stand + new Vector3(Mathf.Sin(turn), 0f, Mathf.Cos(turn)) * reach[i]), names[i], icons[i], colors[i], i != 1, i == 0);
                yield return Wait(0.35f);
            }
            player.motor.Face(0f, -2f);
            yield return Wait(1.2f);
            Check(Game.ui.hud.minimap.visibleMarks >= 3, "minimapa mostra " + Game.ui.hud.minimap.visibleMarks);
            Check(Game.ui.hud.compass.visibleMarks >= 3, "bússola mostra " + Game.ui.hud.compass.visibleMarks);
            Check(Game.ui.hud.marks.visibleCount >= 4, "cenário mostra " + Game.ui.hud.marks.visibleCount);
            pilot.Shot("f01_cenario");
            yield return Wait(0.3f);
            player.motor.Face(12f, 6f);
            GameInput.SimulateHold(GameButton.Mark, true);
            yield return Wait(0.6f);
            Check(Game.ui.hud.marks.isAiming, "segurar a tecla mostra a mira da marca");
            pilot.Shot("f02_segurando");
            Vector3 aimed = player.cameraRig.AimPoint(1000f);
            yield return Wait(0.2f);
            GameInput.SimulateHold(GameButton.Mark, false);
            yield return Wait(0.5f);
            MapMarks.View quick = marks.visible.FirstOrDefault(view => view.isQuick);
            Check(quick != null && Vector3.Distance(quick.position, aimed) < 2.5f, $"marca rápida a {(quick != null ? Vector3.Distance(quick.position, aimed) : -1f):0.00} m da mira");
            pilot.Shot("f03_rapida");
            yield return Wait(0.3f);
            player.motor.Face(150f, 0f);
            yield return Wait(0.8f);
            pilot.Shot("f04_rapida_fora_da_tela");
            yield return Wait(0.3f);
            player.motor.Face(0f, -80f);
            GameInput.SimulateHold(GameButton.Mark, true);
            yield return Wait(0.3f);
            GameInput.SimulateHold(GameButton.Mark, false);
            yield return Wait(0.4f);
            Check(marks.visible.Count(view => view.isQuick) == 1, "olhar para o céu não marca");
            player.motor.Face(0f, 0f);
            Game.ui.OpenMap();
            map.LookAt(stand + Vector3.forward * 90f, 3f);
            yield return Wait(1f);
            pilot.Shot("f05_mapa");
            yield return Wait(0.3f);
            map.LookAt(Vector3.zero, 1f);
            yield return Wait(0.7f);
            pilot.Shot("f06_mapa_longe");
            yield return Wait(0.3f);
            Game.ui.CloseAll();
            Game.ui.OpenSettings();
            Game.ui.settings.ShowBindings(true);
            yield return Wait(0.6f);
            ScrollRect keys = Game.ui.settings.GetComponentsInChildren<ScrollRect>().FirstOrDefault(scroll => scroll.isActiveAndEnabled);
            if (keys != null) keys.verticalNormalizedPosition = 0.5f;
            yield return Wait(0.4f);
            pilot.Shot("f07_teclas");
            yield return Wait(0.3f);
            Game.ui.settings.ShowPage(SettingsPage.Game);
            yield return Wait(0.4f);
            pilot.Shot("f08_opcao");
            yield return Wait(0.3f);
            Game.ui.CloseAll();
            GameSettings.worldMarks = false;
            yield return Wait(0.6f);
            Check(Game.ui.hud.marks.visibleCount <= 1, "opção desligada esconde as marcações");
            GameSettings.worldMarks = true;
            yield return Wait(Mathf.Max(0f, quick != null ? quick.data.until - marks.clock + 0.6f : 0f));
            Check(marks.visible.All(view => !view.isQuick), "marca rápida some em 60 s");
            End("marcasFotos80");
        }

        static Vector3 Open(PlayerAgent player)
        {
            Vector3 best = player.transform.position;
            float least = float.MaxValue;
            TerrainGenerator terrain = Game.terrain;
            for (int i = 0; i < 400; i++)
            {
                Vector3 spot = Around(i * 137.5f, 40f + i * 0.9f);
                if (spot.y < terrain.seaLevel + 4f) continue;
                float rise = 0f;
                for (int k = 1; k <= 12; k++) rise = Mathf.Max(rise, terrain.SurfaceHeight(spot.x, spot.z + k * 25f) - spot.y);
                if (rise >= least || Physics.CheckSphere(spot + Vector3.up * 3f, 2f, Layers.groundMask)) continue;
                least = rise;
                best = spot;
            }
            player.ServerTeleport(best + Vector3.up * 0.3f, 0f);
            return best;
        }

        static PlayerAgent Other(PlayerAgent player) => Game.players.FirstOrDefault(one => one != null && one != player && one.IsSpawned && one.isIdentified);

        static IEnumerator Until(System.Func<bool> ready, float limit)
        {
            for (float start = Time.realtimeSinceStartup; !ready() && Time.realtimeSinceStartup - start < limit;) yield return null;
        }

        static bool Sees(string title) => marks.visible.Any(view => view.title == title);

        static IEnumerator Pair(PlayerAgent player) => Game.isHost ? HostSide(player) : GuestSide(player);

        static IEnumerator HostSide(PlayerAgent player)
        {
            player.vitals.godMode = true;
            marks.Place(player.transform.position + Vector3.forward * 40f, "Do anfitriao", 1, 5, true);
            yield return Wait(0.3f);
            marks.Place(player.transform.position + Vector3.forward * 60f, "So minha", 2, 2, false);
            yield return Until(() => Other(player) != null, 90f);
            PlayerAgent guest = Other(player);
            Check(guest != null, "convidado entrou");
            guest.vitals.godMode = true;
            guest.ServerTeleport(player.transform.position + new Vector3(2f, 0.3f, 0f), 0f);
            yield return Wait(6f);
            Check(!Sees("Do convidado"), "sem grupo: não vejo a do convidado");
            Game.groups.RequestInviteRpc(guest.OwnerClientId);
            yield return Until(() => Game.groups.AreAllies(player, guest), 15f);
            yield return Wait(1f);
            Check(Game.groups.AreAllies(player, guest), "mesmo grupo");
            Check(Sees("Do convidado") && !Sees("Segredo"), "em grupo: vejo a marcação compartilhada do convidado e não a particular");
            int foreign = marks.visible.First(view => view.title == "Do convidado").id;
            marks.Edit(foreign, "Hackeado", 0, 0, false);
            marks.Remove(foreign);
            yield return Wait(1f);
            Check(Sees("Do convidado"), "não dá para mexer na marcação dos outros");
            marks.Point(player.transform.position + Vector3.forward * 25f);
            yield return Until(() => marks.visible.Any(view => view.isQuick && !view.mine), 20f);
            Check(marks.visible.Any(view => view.isQuick && !view.mine), "vejo a marca rápida do convidado");
            pilot.Shot("r01_rede");
            yield return Wait(4f);
            Game.save.SaveWorld();
            yield return Until(() => !Game.groups.AreAllies(player, guest), 25f);
            yield return Wait(1f);
            Check(!Sees("Do convidado") && marks.visible.All(view => view.mine), "saiu do grupo: sumiram as dele");
            Check(marks.storedCount >= 4, "o anfitrião continua guardando todas: " + marks.storedCount);
            Game.groups.ServerSetCoop(true);
            yield return Wait(1f);
            Check(Sees("Do convidado") && !Sees("Segredo"), "co-op ligado: compartilhadas voltam");
            yield return Wait(4f);
            End("marcasRede80 anfitrião");
        }

        static IEnumerator GuestSide(PlayerAgent player)
        {
            yield return Until(() => player.isIdentified, 10f);
            yield return Wait(1f);
            Check(marks != null && marks.visible.Count == 0, "sem grupo: não vejo nada do anfitrião (" + marks.visible.Count + ")");
            marks.Place(player.transform.position + Vector3.right * 50f, "Do convidado", 4, 6, true);
            yield return Wait(0.3f);
            marks.Place(player.transform.position + Vector3.right * 70f, "Segredo", 3, 4, false);
            yield return Wait(0.8f);
            Check(Sees("Do convidado") && Sees("Segredo") && marks.visible.All(view => view.mine), "vejo as minhas duas");
            yield return Until(() => Game.groups.pendingInvites.Count > 0, 30f);
            foreach (int invite in new List<int>(Game.groups.pendingInvites)) Game.groups.AcceptInvite(invite);
            yield return Until(() => Sees("Do anfitriao"), 8f);
            Check(Sees("Do anfitriao") && !Sees("So minha"), "em grupo: vejo a compartilhada e não a particular");
            yield return Until(() => marks.visible.Any(view => view.isQuick && !view.mine), 15f);
            Check(marks.visible.Any(view => view.isQuick && !view.mine), "vejo a marca rápida do anfitrião");
            marks.Point(player.transform.position + new Vector3(12f, 0f, 30f));
            yield return Wait(1.2f);
            Check(marks.visible.Count(view => view.isQuick) == 2, "duas marcas rápidas, uma de cada");
            pilot.Shot("r02_rede");
            yield return Wait(0.3f);
            Game.ui.OpenMap();
            yield return Wait(0.8f);
            map.LookAt(player.transform.position + Vector3.forward * 30f, 6f);
            yield return Wait(0.6f);
            map.ScreenPointOf(marks.visible.First(view => view.title == "Do anfitriao").position, out Vector2 at);
            Click(at + new Vector2(0f, 10f), PointerEventData.InputButton.Left);
            yield return Wait(0.5f);
            if (!Game.ui.headless) Check(map.isMarkPanelOpen, "abre a marcação de outro só para ver e seguir");
            pilot.Shot("r03_mapa_do_convidado");
            yield return Wait(0.3f);
            Game.ui.CloseAll();
            yield return Wait(3f);
            Game.groups.RequestLeaveRpc();
            yield return Wait(1.5f);
            Check(!Sees("Do anfitriao") && marks.visible.All(view => view.mine), "saí do grupo: só vejo as minhas");
            yield return Until(() => Sees("Do anfitriao"), 12f);
            Check(Sees("Do anfitriao"), "co-op ligado: vejo de novo");
            End("marcasRede80 convidado");
        }
    }
}
