using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Ilhado
{
    public static partial class AutoPilot71PORTAS
    {
        const BindingFlags inner = BindingFlags.Instance | BindingFlags.NonPublic;

        static void RegisterReview()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-segredoRevisao") < 0) return;
            AutoPilot.RegisterMode("segredoRevisao", (pilot, player, t) => Begin(pilot, t, () => Review(pilot, player)));
            var watcher = new GameObject("[Arquivos no menu]");
            Object.DontDestroyOnLoad(watcher);
            watcher.AddComponent<MenuWalk>();
        }

        class MenuWalk : MonoBehaviour
        {
            AutoPilot pilot;
            bool holding = true;

            void Update()
            {
                if (pilot == null) pilot = FindAnyObjectByType<AutoPilot>();
                if (holding && pilot != null) typeof(AutoPilot).GetField("menuPace", inner).SetValue(pilot, 0f);
            }

            IEnumerator Start()
            {
                yield return new WaitUntil(() => pilot != null && Game.ui != null && Game.ui.mainMenu != null);
                yield return new WaitForSecondsRealtime(4f);
                bool drawn = SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null;
                if (drawn)
                {
                    SecretJournal.Forget();
                    Game.ui.ShowMainMenu();
                    yield return null;
                    Check(pilot, !ButtonIn(Game.ui.mainMenu, "Journal").gameObject.activeInHierarchy, "sem documento, o menu não mostra Arquivos");
                    SecretJournal.Learn("ilha_solto");
                    foreach (Vector2Int size in new[] { new Vector2Int(1280, 720), new Vector2Int(1920, 1080) })
                    {
                        yield return Resize(pilot, size);
                        yield return Tour(pilot, size.y + "_");
                    }
                    SecretJournal.Forget();
                }
                Files(pilot);
                holding = false;
                typeof(AutoPilot).GetField("menuPace", inner).SetValue(pilot, 1f);
            }
        }

        static IEnumerator Resize(AutoPilot pilot, Vector2Int size)
        {
            Screen.SetResolution(size.x, size.y, false);
            for (int i = 0; i < 90 && Screen.width != size.x; i++) yield return null;
            var target = new RenderTexture(size.x, size.y, 24, RenderTextureFormat.ARGB32);
            target.Create();
            Game.pixels.screenCamera.targetTexture = target;
            typeof(AutoPilot).GetField("capture", inner).SetValue(pilot, target);
            yield return new WaitForSeconds(0.6f);
            pilot.Note("tela " + Screen.width + "x" + Screen.height);
        }

        static bool Press(Component target)
        {
            Canvas canvas = target.GetComponentInParent<Canvas>().rootCanvas;
            var rect = (RectTransform)target.transform;
            var pointer = new PointerEventData(EventSystem.current) { position = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, rect.TransformPoint(rect.rect.center)), button = PointerEventData.InputButton.Left };
            var found = new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointer, found);
            GameObject handler = found.Count > 0 ? ExecuteEvents.GetEventHandler<IPointerClickHandler>(found[0].gameObject) : null;
            if (handler != target.gameObject)
            {
                Debug.Log("[Revisão] clique em " + target.name + " " + pointer.position + " parou em: " + string.Join(" | ", found.Take(5).Select(hit => hit.gameObject.name + "<" + hit.gameObject.transform.parent.name + " " + hit.depth + " " + hit.sortingOrder)) + "; alvo prof. " + (target.TryGetComponent(out Graphic graphic) ? graphic.depth + " raio " + graphic.raycastTarget + " toca " + graphic.Raycast(pointer.position, canvas.worldCamera) : "sem imagem"));
                return false;
            }
            return ExecuteEvents.Execute(handler, pointer, ExecuteEvents.pointerClickHandler);
        }

        static Button ButtonIn(Component screen, string name) => screen.GetComponentsInChildren<Button>(true).First(button => button.name == name);

        static IEnumerator Tour(AutoPilot pilot, string size)
        {
            Game.ui.ShowMainMenu();
            yield return new WaitForSeconds(1.2f);
            pilot.Shot(size + "a_menu");
            yield return null;
            Check(pilot, Press(ButtonIn(Game.ui.mainMenu, "Journal")) && Game.ui.journal.isOpen, size + "clique em Arquivos no menu principal abre a tela");
            yield return new WaitForSeconds(0.4f);
            pilot.Shot(size + "b_arquivos_antes");
            yield return null;
            Game.ui.HandleEscape();
            yield return null;
            Check(pilot, !Game.ui.journal.isOpen && Game.ui.mainMenu.isOpen, size + "Esc fecha Arquivos e volta ao menu");
            for (int i = 0; i < SecretPapers.all.Length; i++) SecretJournal.Learn(SecretPapers.all[i].id);
            float started = Time.realtimeSinceStartup;
            Game.ui.OpenJournal();
            Canvas.ForceUpdateCanvases();
            pilot.Note($"{size}Arquivos cheio: {(Time.realtimeSinceStartup - started) * 1000f:0} ms para abrir");
            yield return new WaitForSeconds(0.4f);
            pilot.Shot(size + "c_arquivos_cheio");
            yield return null;
            Button[] sheets = Game.ui.journal.GetComponentsInChildren<Button>().Where(button => button.name == "Sheet").ToArray();
            Check(pilot, sheets.Length == SecretPapers.all.Length, size + sheets.Length + " folhas clicáveis");
            for (int i = 0; i < SecretPapers.all.Length; i++)
            {
                if (!Game.ui.journal.isOpen)
                {
                    Game.ui.OpenJournal();
                    yield return new WaitForSeconds(0.3f);
                }
                sheets = Game.ui.journal.GetComponentsInChildren<Button>().Where(button => button.name == "Sheet").ToArray();
                if (i >= sheets.Length) break;
                UiCoreStyle.Reveal(Game.ui.journal.view, (RectTransform)sheets[i].transform);
                Canvas.ForceUpdateCanvases();
                started = Time.realtimeSinceStartup;
                bool pressed = Press(sheets[i]);
                float built = Time.realtimeSinceStartup;
                Canvas.ForceUpdateCanvases();
                float drawn = Time.realtimeSinceStartup;
                string id = Game.ui.paper.paperId;
                pilot.Note($"{size}{id}: {(built - started) * 1000f:0} + {(drawn - built) * 1000f:0} ms");
                if (!pressed || !Game.ui.paper.isOpen) Check(pilot, false, size + "clique na folha " + i + " não abriu");
                if (!Game.ui.paper.isOpen) sheets[i].onClick.Invoke();
                id = Game.ui.paper.paperId;
                yield return new WaitForSeconds(0.5f);
                Inspect(pilot, size + id);
                pilot.Shot(size + "d" + i.ToString("00") + "_" + id);
                yield return null;
                Game.ui.HandleEscape();
                yield return null;
                if (Game.ui.paper.isOpen || !Game.ui.journal.isOpen) Check(pilot, false, size + id + ": Esc devia fechar só a folha");
            }
            string nick = GameSettings.sessionPlayerName;
            string[] odd = { "J. B. {nome}", "Zé 🙂 <b>ж</b>", "WWWWWWWWWWWWWWWWWWWW" };
            for (int i = 0; i < odd.Length; i++)
            {
                GameSettings.sessionPlayerName = odd[i];
                Game.ui.OpenPaper(SecretPapers.lastId, false);
                yield return new WaitForSeconds(0.5f);
                Inspect(pilot, size + "ficha apelido " + i);
                pilot.Shot(size + "e_ficha" + i);
                yield return null;
                Game.ui.paper.Close();
            }
            GameSettings.sessionPlayerName = nick;
            Game.ui.journal.Close();
        }

        static void Inspect(AutoPilot pilot, string label)
        {
            var corners = new Vector3[4];
            int outside = 0;
            foreach (PenText pen in Game.ui.paper.GetComponentsInChildren<PenText>())
            {
                RectTransform page = (RectTransform)pen.transform.parent;
                pen.rectTransform.GetLocalCorners(corners);
                Vector3 low = page.InverseTransformPoint(pen.rectTransform.TransformPoint(new Vector3(corners[0].x, corners[1].y - pen.textHeight, 0f)));
                Vector3 high = page.InverseTransformPoint(pen.rectTransform.TransformPoint(corners[2]));
                if (low.x < page.rect.xMin + 20f || low.y < page.rect.yMin + 20f || high.x > page.rect.xMax - 20f || high.y > page.rect.yMax) outside++;
            }
            if (outside > 0) Check(pilot, false, label + ": " + outside + " textos passam da folha");
        }

        static void Files(AutoPilot pilot)
        {
            string path = Path.Combine(SaveFolders.root, "ArquivosAutopilot.json");
            SecretJournal.Forget();
            SecretJournal.Learn("ilha_azul");
            SecretJournal.Learn("tundra_azul");
            File.WriteAllText(path, "{ \"read\": [ \"ilha_a");
            SecretJournal.Reload();
            Check(pilot, SecretJournal.Knows("ilha_azul"), "arquivo cortado ao meio: usa a cópia de segurança");
            SecretJournal.Learn("deserto_azul");
            SecretJournal.Reload();
            Check(pilot, SecretJournal.Knows("ilha_azul") && SecretJournal.Knows("deserto_azul") && File.ReadAllText(path + ".bak").Contains("ilha_azul"), "depois do estrago continua guardando e a cópia boa não se perde");
            File.WriteAllText(path, "{\"read\":[\"ilha_azul\",\"deserto_azul\",\"tundra_solto\"]}");
            SecretJournal.Learn("ilha_solto");
            SecretJournal.Reload();
            Check(pilot, SecretJournal.Knows("tundra_solto") && SecretJournal.Knows("ilha_solto"), "dois jogos abertos: um não apaga o que o outro achou");
            SecretJournal.Forget();
        }

        static bool Free(Vector3 point) => !Physics.CheckSphere(point, 0.29f, Layers.worldMask | Layers.defaultMask | 1 << Layers.pane, QueryTriggerInteraction.Ignore);

        static int Escapes(SecretDoor door, out int inside, out string where)
        {
            const float step = 0.3f;
            SecretPlace place = door.place;
            Quaternion facing = Quaternion.Euler(0f, place.roomYaw, 0f);
            Vector3 reach = place.roomSize * 0.5f + Vector3.one * 2.4f;
            var seen = new HashSet<Vector3Int>();
            var open = new Queue<Vector3Int>();
            Vector3 start = door.transform.position - door.transform.forward * 1.1f + Vector3.up;
            open.Enqueue(Vector3Int.zero);
            seen.Add(Vector3Int.zero);
            var ways = new[] { Vector3Int.right, Vector3Int.left, Vector3Int.up, Vector3Int.down, Vector3Int.forward, Vector3Int.back };
            var from = new Dictionary<Vector3Int, Vector3Int>();
            Vector3 Point(Vector3Int cell) => place.roomCenter + facing * (Quaternion.Inverse(facing) * (start - place.roomCenter) + (Vector3)cell * step);
            int leaks = 0;
            inside = 0;
            where = string.Empty;
            while (open.Count > 0 && inside < 200000)
            {
                Vector3Int at = open.Dequeue();
                Vector3 local = Quaternion.Inverse(facing) * (start - place.roomCenter) + (Vector3)at * step;
                float height = local.y - place.roomSize.y * 0.5f;
                if (Mathf.Abs(local.x) > reach.x || Mathf.Abs(local.z) > reach.z || Mathf.Abs(height) > reach.y)
                {
                    leaks++;
                    if (leaks % 900 != 1) continue;
                    var road = new List<string>();
                    Vector3Int spot = at;
                    for (int k = 0; from.TryGetValue(spot, out Vector3Int prior); k++)
                    {
                        if (k % 6 == 0) road.Add(Deadzone.Local(Point(spot)).ToString("0.0"));
                        spot = prior;
                    }
                    where += " | " + string.Join(" < ", road);
                    continue;
                }
                inside++;
                for (int i = 0; i < ways.Length; i++)
                {
                    Vector3Int next = at + ways[i];
                    if (!seen.Add(next)) continue;
                    if (!Free(Point(next))) continue;
                    from[next] = at;
                    open.Enqueue(next);
                }
            }
            return leaks;
        }

        static void Behind(AutoPilot pilot, SecretDoor door)
        {
            int before = 0;
            int now = 0;
            int trapped = 0;
            for (float x = -4.5f; x <= 4.5f; x += 0.3f)
            {
                for (float y = -4.5f; y <= 5f; y += 0.3f)
                {
                    for (float z = -4.5f; z < 0f; z += 0.3f)
                    {
                        Vector3 eye = door.transform.TransformPoint(new Vector3(x, y, z));
                        if ((eye - door.center).sqrMagnitude > 4.5f * 4.5f || !Free(eye)) continue;
                        if (!Physics.Raycast(eye, Vector3.down, out RaycastHit floor, 1.9f, Layers.worldMask, QueryTriggerInteraction.Ignore) || floor.distance < 1f) continue;
                        bool room = DeadzoneSet.Holds(new DeadzoneSet.Spot { position = door.place.roomCenter, yaw = door.place.roomYaw, size = door.place.roomSize }, eye, 0.5f);
                        if (!room)
                        {
                            before++;
                            if (door.IsBehind(eye)) now++;
                        }
                        else if (!door.IsBehind(eye) && !Physics.Linecast(eye, door.center - door.transform.forward * 0.5f, Layers.worldMask, QueryTriggerInteraction.Ignore)) trapped++;
                    }
                }
            }
            Check(pilot, now == 0, $"{door.place.tone}: lugares fora da sala que abririam sem cartão, antes {before}, agora {now}");
            Check(pilot, trapped == 0, $"{door.place.tone}: lugares dentro da sala sem saída {trapped}");
        }

        static IEnumerator Review(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            while (SecretVault.instance == null || !SecretVault.instance.isRunning) yield return null;
            SecretVault vault = SecretVault.instance;
            GroundLoot loot = GroundLoot.instance;
            SecretJournal.Learn("ilha_solto");
            Game.ui.OpenPause();
            yield return new WaitForSeconds(0.4f);
            Check(pilot, ButtonIn(Game.ui.pause, "Journal").gameObject.activeInHierarchy, "com um documento, Arquivos aparece na pausa");
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) ButtonIn(Game.ui.pause, "Journal").onClick.Invoke();
            else Press(ButtonIn(Game.ui.pause, "Journal"));
            Check(pilot, Game.ui.journal.isOpen, "clique em Arquivos na pausa abre a tela");
            yield return new WaitForSeconds(0.3f);
            pilot.Shot("f_pausa_arquivos");
            yield return null;
            Game.ui.HandleEscape();
            yield return null;
            Check(pilot, !Game.ui.journal.isOpen && Game.ui.pause.isOpen, "Esc em Arquivos volta para a pausa");
            Game.ui.CloseAll();
            foreach (SecretDoor door in vault.doorList)
            {
                yield return Stand(player, door.transform.position + door.transform.forward * 1.7f, 180f);
                yield return new WaitForSeconds(1f);
                int leaks = Escapes(door, out int inside, out string where);
                Check(pilot, leaks == 0 && inside > 200, $"{door.place.tone}: sala fechada, {inside} pontos livres por dentro, {leaks} saídas{where}");
                Behind(pilot, door);
            }
            foreach (SecretPaper paper in Object.FindObjectsByType<SecretPaper>())
            {
                int seen = 0;
                for (int i = 0; i < 12; i++)
                {
                    Vector3 way = Quaternion.Euler(0f, i * 30f, 0f) * Vector3.forward;
                    Vector3 eye = paper.transform.position + (paper.transform.up.y > 0.5f ? Vector3.up * 0.8f + way * 0.7f : paper.transform.up * 1.1f + way * 0.5f);
                    if (Vector3.Dot(paper.transform.up, eye - paper.transform.position) > 0f && !GroundLoot.Blocked(eye, paper.transform.position)) seen++;
                }
                Check(pilot, seen >= 2, "documento " + paper.paperId + " se lê de " + seen + " dos 12 lados");
            }
            SecretDoor blue = DoorOf("azul");
            ushort card = Game.items.IndexOf(SecretVault.CardId("azul"));
            yield return Stand(player, blue.transform.position + blue.transform.forward * 1.7f, 180f);
            DebugCheats.Give(player, SecretVault.CardId("azul"), 1);
            DebugCheats.Give(player, SecretVault.CardId("azul"), 1);
            bool first = vault.ServerOpen(blue.index, player);
            bool second = vault.ServerOpen(blue.index, player);
            Check(pilot, first && !second && player.inventory.ServerCount(card) == 1, $"dois pedidos juntos gastam um cartão só, sobra {player.inventory.ServerCount(card)}");
            yield return new WaitForSeconds(5f);
            Vector3 deep = blue.transform.position - blue.transform.forward * 2f;
            var corners = new Vector3[64];
            NavRoute route = NavRoute.None;
            float until = Time.time + 25f;
            while (Time.time < until && (route == NavRoute.None || route == NavRoute.Busy || !Game.enemies.nav.idle))
            {
                yield return new WaitForSeconds(0.5f);
                Game.enemies.nav.Ready(deep, 0);
                route = Game.enemies.nav.FindRoute(blue.transform.position + blue.transform.forward * 2f, deep, 0, corners, out int count);
            }
            Check(pilot, route != NavRoute.Complete, "criatura não entra na sala secreta aberta: " + route);
            LootCrate crate = Object.FindObjectsByType<LootCrate>().First(box => box.style == CrateStyle.Sealed && blue.IsInside(box.transform.position));
            crate.ServerOpen(player);
            crate.ServerClear();
            yield return Stand(player, deep, 0f);
            vault.ServerRenew();
            yield return new WaitForSeconds(0.5f);
            Check(pilot, blue.isOpen && crate.isLooted, "alguém dentro da sala: a porta fica aberta e o cofre não enche de novo");
            player.motor.Teleport(vault.doorList[0].transform.position + new Vector3(300f, 60f, 0f), 0f);
            yield return new WaitForSeconds(0.3f);
            vault.ServerRenew();
            Check(pilot, !crate.isLooted && vault.states[blue.index] == 0, "sala vazia: fecha e enche");
            loot.ServerUproot(card, 0f);
            vault.PlantInZone(loot, "azul");
            foreach (GroundLoot.MaskCache cache in loot.serverMaskCaches) if (cache.kind == PoiKind.DeadZone) loot.ServerRollMasks(cache);
            int cards = 0;
            for (int i = 0; i < loot.entries.Count; i++) if (loot.entries[i].item == card) cards++;
            Check(pilot, cards == 1, "cartão da zona continua lá depois da troca das máscaras: " + cards);
            Lottery(pilot, vault, loot);
            Game.ui.OpenPaper("deserto_vermelho", false);
            yield return new WaitForSeconds(0.4f);
            GameEvents.RaiseLocalDamaged(new DamageInfo(1f, player.transform.position, Vector3.down, DamageSource.Debug));
            bool kept = Game.ui.paper.isOpen;
            GameEvents.RaiseLocalDamaged(new DamageInfo(1f, player.transform.position, Vector3.down, DamageSource.Debug) { attackerKind = AttackerKind.Enemy });
            Check(pilot, kept && !Game.ui.paper.isOpen, "lendo: radiação não fecha a folha, ataque fecha");
            Close(pilot);
        }
    }
}
