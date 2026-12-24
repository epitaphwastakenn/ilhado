using System;
using System.Collections;
using System.Reflection;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot71MENU
    {
        const BindingFlags inner = BindingFlags.Instance | BindingFlags.NonPublic;

        static bool Has(string flag) => Array.IndexOf(Environment.GetCommandLineArgs(), flag) >= 0;

        internal static bool busy;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => busy = false;

        public static bool Watch()
        {
            if (!Has("-menuFotos") && !Has("-menuTempo") && !Has("-menuVistas") && !Has("-menuEspera") && !Has("-menuBusca") && !Has("-menuTudo")) return false;
            var host = new GameObject("[Menu MENU]");
            Object.DontDestroyOnLoad(host);
            host.AddComponent<Tour>();
            busy = Has("-menuTudo");
            return true;
        }

        [DefaultExecutionOrder(2000)]
        sealed class Tour : MonoBehaviour
        {
            AutoPilot pilot;
            readonly System.Text.StringBuilder said = new System.Text.StringBuilder();
            string wanted;

            void LateUpdate()
            {
                if (wanted == null) return;
                pilot.Shot(wanted);
                wanted = null;
            }

            IEnumerator Snap(string name)
            {
                wanted = name;
                while (wanted != null) yield return null;
            }

            IEnumerator Start()
            {
                yield return new WaitUntil(() => Game.ui != null && Game.pixels != null && Game.pixels.screenCamera.targetTexture != null && MenuStage.current != null && MenuStage.current.isReady);
                pilot = FindAnyObjectByType<AutoPilot>();
                pilot.enabled = false;
                yield return new WaitForSecondsRealtime(1f);
                pilot.Note($"pronto aos {Time.realtimeSinceStartup:0.0} s, ilha {Game.terrain.lastGenerationMilliseconds} ms");
                if (Has("-menuTudo")) yield return Everything();
                if (Has("-menuEspera") || Has("-vultoMenuProva")) yield return new WaitForSecondsRealtime(170f);
                if (Has("-menuTempo")) yield return Sequence();
                if (Has("-menuBusca")) yield return Search();
                if (Has("-menuVistas")) yield return Scenes();
                if (Has("-menuFotos"))
                {
                    yield return Screens(new Vector2Int(1920, 1080), "g");
                    yield return Screens(new Vector2Int(1280, 720), "p");
                    yield return Screens(new Vector2Int(1720, 720), "u");
                    yield return Screens(new Vector2Int(1024, 768), "q");
                    yield return Screens(new Vector2Int(1600, 450), "f");
                    yield return Resize(new Vector2Int(1600, 900));
                }
                pilot.Conclude("ok");
            }

            IEnumerator Resize(Vector2Int size)
            {
                Screen.SetResolution(size.x, size.y, false);
                for (int i = 0; i < 90 && Screen.width != size.x; i++) yield return null;
                var target = new RenderTexture(size.x, size.y, 24, RenderTextureFormat.ARGB32);
                target.Create();
                Game.pixels.screenCamera.targetTexture = target;
                typeof(AutoPilot).GetField("capture", inner).SetValue(pilot, target);
                yield return new WaitForSecondsRealtime(0.5f);
                pilot.Note("tela " + Screen.width + "x" + Screen.height);
            }

            IEnumerator Sequence()
            {
                yield return Resize(new Vector2Int(1920, 1080));
                Game.ui.ShowMainMenu();
                yield return new WaitForSecondsRealtime(1.5f);
                for (int i = 0; i < 12; i++)
                {
                    yield return Snap($"t{i:00}");
                    yield return new WaitForSecondsRealtime(2.6f);
                }
            }

            IEnumerator Search()
            {
                yield return Resize(new Vector2Int(1280, 720));
                MenuStage stage = MenuStage.current;
                yield return new WaitForSecondsRealtime(1.5f);
                for (int i = 0; i < stage.shores.Count; i++)
                {
                    MenuBeach beach = stage.shores[i];
                    pilot.Note($"praia {i}: acampamento {beach.camp:0.0} olhando {MenuSpots.Bearing(beach.facing):0} nota {beach.score:0.0}");
                    stage.Adopt(beach);
                    yield return Take($"b{i}", 0.8f);
                }
                if (stage.shores.Count == 0) yield break;
                foreach ((string name, float side, float height, float gain, float ambient, float air) in new[] { ("base", -66f, 11f, 1.35f, 0.78f, 0.9f), ("baixo", -66f, 7f, 1.6f, 0.62f, 0.9f), ("escuro", -66f, 10f, 1.7f, 0.55f, 0.9f), ("bruma", -66f, 10f, 1.5f, 0.66f, 1.4f), ("lateral", -98f, 9f, 1.5f, 0.6f, 0.9f), ("frontal", -48f, 9f, 1.6f, 0.6f, 1f), ("direita", 62f, 12f, 1.6f, 0.6f, 0.9f) })
                {
                    MenuBeach beach = stage.shores[0];
                    beach.view.sun += side - MenuSpots.sunSide;
                    beach.view.elevation = height;
                    beach.view.gain = gain;
                    beach.view.ambient = ambient;
                    beach.view.air = air;
                    stage.Adopt(beach);
                    yield return Take("c_" + name, 0.8f);
                }
                for (int i = 1; i < stage.all.Count; i++)
                {
                    stage.Show(i, 0f);
                    yield return Take($"d{i}_{stage.all[i].name.Replace(' ', '_')}", 1f);
                }
                stage.Adopt(stage.shores[0]);
            }

            IEnumerator Scenes()
            {
                MenuStage stage = MenuStage.current;
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var shores = new System.Collections.Generic.List<MenuBeach>();
                MenuSpots.Beaches(Game.terrain, Game.pois.pois, shores);
                Check(shores.Count > 0, $"{shores.Count} praias em {watch.Elapsed.TotalMilliseconds:0.0} ms, modelo {FindAnyObjectByType<MenuCamp>(FindObjectsInactive.Include) != null}");
                Game.ui.mainMenu.Close();
                for (int i = 0; i < stage.all.Count; i++)
                {
                    stage.Show(i, 0f);
                    MenuView view = stage.all[i];
                    pilot.Note($"vista {i} {view.name}: olho {view.eye:0.0} alvo {view.target:0.0} sol {view.sun:0}");
                    yield return Take($"v{i}_{view.name.Replace(' ', '_')}_a", 1.2f);
                    yield return Take($"v{i}_{view.name.Replace(' ', '_')}_b", 5f);
                }
                stage.Show(1, 2f);
                yield return Take("w_troca", 0.8f);
                stage.Show(0, 0f);
                yield return Close();
                stage.Show(0, 0f);
                Game.ui.ShowMainMenu();
            }

            IEnumerator Close()
            {
                MenuCamp camp = FindAnyObjectByType<MenuCamp>(FindObjectsInactive.Include);
                if (camp == null) yield break;
                Game.session.orbitMenuCamera = false;
                Camera eye = Game.session.menuCamera;
                Transform home = camp.transform;
                foreach (Transform prop in camp.props) pilot.Note($"{prop.name}: {prop.position:0.00} chão {Game.terrain.GetHeight(prop.position.x, prop.position.z):0.00} mar {Game.terrain.seaLevel:0.00} inclinação {Vector3.Angle(Vector3.up, Game.terrain.GetNormal(prop.position.x, prop.position.z)):0}");
                foreach ((string name, Vector3 from, Vector3 to) in new[] { ("frente", new Vector3(0.6f, 1.3f, -4.2f), new Vector3(0.7f, 0.5f, 0.6f)), ("violoes", new Vector3(1.2f, 0.8f, -1.6f), new Vector3(1.75f, 0.45f, 1.2f)), ("barraca", new Vector3(1.6f, 1.5f, 1.2f), new Vector3(4.7f, 0.7f, 5f)), ("barco", new Vector3(-0.6f, 1.6f, 3f), new Vector3(-3f, 0.4f, 7f)) })
                {
                    Vector3 place = home.TransformPoint(from);
                    place.y = Game.terrain.GetHeight(place.x, place.z) + from.y;
                    Vector3 target = home.TransformPoint(to);
                    target.y = Game.terrain.GetHeight(target.x, target.z) + to.y;
                    eye.transform.SetPositionAndRotation(place, Quaternion.LookRotation(target - place));
                    yield return Take("x_" + name, 0.9f);
                }
                Game.session.orbitMenuCamera = true;
            }

            static void Press(string name)
            {
                foreach (Button button in Game.ui.mainMenu.GetComponentsInChildren<Button>(true))
                {
                    if (button.name != name) continue;
                    button.onClick.Invoke();
                    return;
                }
            }

            static Rect Area(RectTransform item)
            {
                var corners = new Vector3[4];
                item.GetWorldCorners(corners);
                var screen = (RectTransform)Game.ui.mainMenu.transform;
                Vector2 low = screen.InverseTransformPoint(corners[0]);
                Vector2 high = screen.InverseTransformPoint(corners[2]);
                return Rect.MinMaxRect(low.x, low.y, high.x, high.y);
            }

            void Check(bool ok, string text) => Say((ok ? "OK    " : "FALHA ") + text);

            void Say(string text)
            {
                pilot.Note(text);
                said.AppendLine(text);
                System.IO.File.WriteAllText(System.IO.Path.Combine((string)typeof(AutoPilot).GetField("folder", inner).GetValue(pilot), "menu.txt"), said.ToString());
            }

            IEnumerator Everything()
            {
                MenuStage stage = MenuStage.current;
                var other = FindAnyObjectByType<VultoMenu>(FindObjectsInactive.Include);
                if (other != null) other.enabled = false;
                yield return Resize(new Vector2Int(1920, 1080));
                stage.hurried = false;
                stage.Show(0, 0f);
                yield return new WaitForSecondsRealtime(1.5f);
                Say($"{stage.shores.Count} praias, acampamento {stage.shores[0].camp:0.0}, vistas {stage.all.Count}");
                Measure("g", false);
                for (int i = 0; i < 6; i++)
                {
                    yield return Snap($"t{i}");
                    yield return new WaitForSecondsRealtime(5f);
                }
                for (int i = 1; i < stage.all.Count; i++)
                {
                    stage.Show(i, 0f);
                    yield return Take($"d{i}_{stage.all[i].name.Replace(' ', '_')}", 1.5f);
                }
                Game.ui.mainMenu.Close();
                stage.Show(0, 0f);
                yield return Close();
                Game.ui.ShowMainMenu();
                yield return Quick(new Vector2Int(1600, 450), "f");
                yield return Quick(new Vector2Int(1280, 720), "p");
                GraphicsOptions.Select(GraphicsPreset.Low);
                yield return Take("baixo", 2f);
                GraphicsOptions.Select(GraphicsPreset.High);
                yield return Return();
                stage.hurried = true;
                busy = false;
                if (other != null) other.enabled = true;
            }

            IEnumerator Quick(Vector2Int size, string mark)
            {
                yield return Resize(size);
                yield return Take(mark + "1_menu", 1f);
                Measure(mark, false);
                Press("Host");
                yield return Take(mark + "2_hospedar", 1.4f);
                Measure(mark, true);
                Game.ui.mainMenu.Back();
                yield return new WaitForSecondsRealtime(0.4f);
            }

            IEnumerator Return()
            {
                SessionManager session = Game.session;
                WorldConfig config = WorldConfig.Default();
                config.worldName = "autopilot-menu";
                config.seed = 7;
                config.worldGeneration = 3;
                session.port = 33100;
                bool opened = session.HostNew(config);
                float limit = Time.realtimeSinceStartup + 90f;
                while (Time.realtimeSinceStartup < limit && (session.state != SessionState.InGame || Game.localPlayer == null || !Game.worldReady)) yield return null;
                bool played = session.state == SessionState.InGame && Game.localPlayer != null;
                yield return new WaitForSecondsRealtime(2.5f);
                yield return Snap("mundo");
                bool gone = FindAnyObjectByType<MenuCamp>(FindObjectsInactive.Include) == null && !MenuStage.current.isReady;
                float sun = Game.dayNight.sun.transform.eulerAngles.x;
                Check(opened && played && gone, $"dentro do mundo não sobra nada do menu (sol a {sun:0} graus)");
                session.Leave();
                while (Time.realtimeSinceStartup < limit + 60f && (session.state != SessionState.Menu || !MenuStage.current.isReady)) yield return null;
                yield return new WaitForSecondsRealtime(2f);
                yield return Snap("volta");
                Check(MenuStage.current.all.Count > 1 && FindAnyObjectByType<MenuCamp>() != null && Game.ui.mainMenu.isOpen, $"de volta ao menu: {MenuStage.current.all.Count} vistas e o acampamento montado");
            }

            void Measure(string mark, bool panel)
            {
                Transform menu = Game.ui.mainMenu.transform;
                Rect screen = ((RectTransform)menu).rect;
                Rect title = Area((RectTransform)menu.Find("TitleBlock/Title"));
                float footer = Area((RectTransform)menu.Find("Version")).yMax;
                string order = string.Empty;
                bool inside = screen.Contains(title.min) && screen.Contains(title.max);
                float above = title.yMin;
                Selectable item = menu.Find("Host").GetComponent<Button>();
                for (int i = 0; item != null && i < 8 && item.transform.parent == menu; i++)
                {
                    Rect area = Area((RectTransform)item.transform);
                    inside &= area.yMax < above + 0.5f && area.yMin > footer && screen.Contains(area.min) && screen.Contains(area.max);
                    above = area.yMin;
                    order += item.name + " ";
                    item = panel ? null : item.FindSelectableOnDown();
                }
                inside &= Area((RectTransform)menu.Find("Profile")).yMin > footer;
                if (!panel)
                {
                    Check(inside, $"{mark} tela {screen.width:0}x{screen.height:0}: título, botões e rodapé cabem sem encostar");
                    Check(order == (SecretJournal.isEmpty ? "Host Join Character Settings Quit " : "Host Join Character Journal Settings Quit "), mark + " seta para baixo passa por: " + order);
                    return;
                }
                Rect host = Area((RectTransform)menu.Find("HostPanel"));
                bool shown = menu.Find("TitleBlock").GetComponent<UiCoreTween>().isShown;
                Check(screen.Contains(host.min) && screen.Contains(host.max) && (!shown || host.xMin > title.xMax), $"{mark} janela Hospedar inteira na tela e fora do título (título à mostra: {shown})");
            }

            IEnumerator Take(string name, float wait = 1.1f)
            {
                yield return new WaitForSecondsRealtime(wait);
                yield return Snap(name);
            }

            IEnumerator Screens(Vector2Int size, string mark)
            {
                yield return Resize(size);
                SecretJournal.Forget();
                Game.ui.mainMenu.Close();
                Game.ui.ShowMainMenu();
                yield return Take(mark + "1_menu", 1.6f);
                Measure(mark, false);
                Press("Host");
                yield return Take(mark + "2_hospedar");
                Measure(mark, true);
                Press("Join");
                yield return Take(mark + "3_entrar");
                Game.ui.mainMenu.Back();
                SecretJournal.Learn(SecretPapers.all[0].id);
                Game.ui.mainMenu.Close();
                Game.ui.ShowMainMenu();
                yield return Take(mark + "4_menu_arquivos", 1.6f);
                Measure(mark, false);
                if (mark == "q" || mark == "f")
                {
                    SecretJournal.Forget();
                    yield break;
                }
                Press("Quit");
                yield return Take(mark + "5_sair");
                Game.ui.ShowMainMenu();
                Game.ui.OpenSettings();
                yield return Take(mark + "6_config");
                Game.ui.ShowMainMenu();
                Game.ui.OpenJournal();
                yield return Take(mark + "7_arquivos");
                Game.ui.ShowMainMenu();
                Game.ui.OpenCreator();
                yield return Take(mark + "8_personagem", 1.6f);
                Game.ui.ShowMainMenu();
                Game.ui.naming.Ask(null);
                yield return Take(mark + "9_nome");
                Game.ui.naming.Close();
                SecretJournal.Forget();
                Game.ui.ShowMainMenu();
            }
        }
    }
}
