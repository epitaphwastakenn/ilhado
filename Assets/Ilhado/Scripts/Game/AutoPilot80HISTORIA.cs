using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Ilhado
{
    public static class AutoPilot80HISTORIA
    {
        const string probeFlag = "-historia80Provas";
        const string probePrefix = "prova_";

        public static void Register()
        {
            string[] arguments = Environment.GetCommandLineArgs();
            int at = Array.IndexOf(arguments, probeFlag);
            if (at >= 0 && at + 1 < arguments.Length && int.TryParse(arguments[at + 1], out int count)) AddProbes(count);
            AutoPilot.RegisterMode("historia80Arquivos", (pilot, player, t) => Begin(pilot, t, () => Archive(pilot, player)));
            AutoPilot.RegisterMode("historia80Lugar", (pilot, player, t) => Begin(pilot, t, () => Places(pilot, player)));
            AutoPilot.RegisterMode("historia80Volta", (pilot, player, t) => Begin(pilot, t, () => Reloaded(pilot)));
            AutoPilot.RegisterMode("historia80Rede", (pilot, player, t) => Begin(pilot, t, () => Share(pilot, player)));
            AutoPilot.RegisterMode("historia80Fixos", (pilot, player, t) => Begin(pilot, t, () => Fixed(pilot, player)));
            AutoPilot.ShareMode("historia80Rede");
            AutoPilot.ShareMode("historia80Fixos");
        }

        static void Begin(AutoPilot pilot, float t, Func<IEnumerator> routine)
        {
            if (t > 1f && pilot.Once("historia80")) pilot.StartCoroutine(routine());
        }

        static void Check(AutoPilot pilot, bool ok, string text) => pilot.Note((ok ? "OK    " : "FALHA ") + text);

        static void AddProbes(int count)
        {
            PaperInfo[] all = SecretPapers.all;
            PaperPlace[] rules =
            {
                new PaperPlace { kinds = new[] { PoiKind.Town, PoiKind.Village }, tags = new[] { LootTag.Living, LootTag.Bedroom } },
                new PaperPlace { kinds = new[] { PoiKind.Military, PoiKind.Airfield }, tags = new[] { LootTag.Military, LootTag.Office } },
                new PaperPlace { kinds = new[] { PoiKind.Camp, PoiKind.SurvivorCamp, PoiKind.FishingCamp }, chance = 0.5f },
                new PaperPlace { zone = true, tags = new[] { LootTag.Deadzone } }
            };
            var joined = all.Take(all.Length - 2).ToList();
            for (int i = 0; i < count; i++)
            {
                PaperInfo source = all[i % 13];
                PaperPlace place = rules[i % rules.Length];
                place.maps = new[] { Biome.Island, Biome.Tundra, Biome.Desert, Biome.Cavern };
                var probe = new PaperInfo { id = probePrefix + i.ToString("00"), title = source.title, text = source.text, model = source.model, style = source.style, signature = source.signature, place = place };
                if (i == 0)
                {
                    probe.style = PaperStyle.Transcript;
                    probe.model = "folha";
                    probe.signature = 0;
                    probe.house = "ESTAÇÃO NADIR";
                    probe.title = "Decalque de teste nº 01";
                    probe.text = "Peça: prova de página, sala 1\nData: 00/00. Resp.: teste\n\nNinguém chega\nNinguém sai\nNada acaba\n\nLinha de teste para medir a letra da anotação. Outra linha de teste, com o mesmo tamanho.";
                }
                if (i == 1)
                {
                    probe.style = PaperStyle.Memo;
                    probe.text = "De: Teste\nPara: Teste\nAssunto: Teste\n\nTexto de teste.";
                    probe.signature = 0;
                    probe.house = "MERIDIANO S.A., ESCRITÓRIO DE CONCESSÕES";
                }
                if (i == 2) probe.house = "ESTAÇÃO NADIR";
                joined.Add(probe);
            }
            joined.AddRange(all.Skip(all.Length - 2));
            typeof(SecretPapers).GetProperty(nameof(SecretPapers.all)).SetValue(null, joined.ToArray());
        }

        static IEnumerator Running()
        {
            while (SecretVault.instance == null || Game.isServer && !SecretVault.instance.isRunning) yield return null;
        }

        static IEnumerator Resize(AutoPilot pilot, int width, int height)
        {
            Screen.SetResolution(width, height, false);
            for (int i = 0; i < 90 && Screen.width != width; i++) yield return null;
            var target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            target.Create();
            Game.pixels.screenCamera.targetTexture = target;
            typeof(AutoPilot).GetField("capture", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(pilot, target);
            yield return new WaitForSeconds(0.6f);
        }

        static Button[] Sheets() => Game.ui.journal.GetComponentsInChildren<Button>().Where(button => button.name == "Sheet").ToArray();

        static bool InView(RectTransform item)
        {
            RectTransform viewport = Game.ui.journal.view.viewport;
            Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, item);
            return bounds.min.y >= viewport.rect.yMin - 1f && bounds.max.y <= viewport.rect.yMax + 1f;
        }

        static IEnumerator Archive(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            yield return Running();
            foreach (Vector2Int size in new[] { new Vector2Int(1280, 720), new Vector2Int(1920, 1080) })
            {
                yield return Resize(pilot, size.x, size.y);
                string tag = size.y + "_";
                foreach (int amount in new[] { 1, 7, SecretPapers.all.Length })
                {
                    SecretJournal.Forget();
                    int learned = 0;
                    for (int i = 0; i < SecretPapers.coreIds.Count && learned < amount; i++) if (SecretJournal.Learn(SecretPapers.coreIds[i])) learned++;
                    int others = amount > 13 ? amount - 1 : amount;
                    for (int i = 0; i < SecretPapers.all.Length && learned < others; i++) if (SecretJournal.Learn(SecretPapers.all[i].id)) learned++;
                    if (amount > 13) yield return new WaitForSeconds(2f);
                    float started = Time.realtimeSinceStartup;
                    Game.ui.OpenJournal();
                    Canvas.ForceUpdateCanvases();
                    float spent = (Time.realtimeSinceStartup - started) * 1000f;
                    yield return new WaitForSeconds(0.5f);
                    pilot.Shot(tag + amount.ToString("00") + "_a_topo");
                    yield return null;
                    Button[] sheets = Sheets();
                    Check(pilot, sheets.Length == amount, $"{tag}{sheets.Length} folhas de {amount}, {spent:0} ms para abrir");
                    if (amount > 13) yield return Walk(pilot, tag, sheets);
                    Game.ui.CloseAll();
                    yield return null;
                }
            }
            SecretJournal.Forget();
            pilot.Leave();
        }

        static IEnumerator Walk(AutoPilot pilot, string tag, Button[] sheets)
        {
            var window = (RectTransform)Game.ui.journal.transform;
            var corners = new Vector3[4];
            ((RectTransform)Game.ui.journal.view.transform).GetWorldCorners(corners);
            Check(pilot, window.InverseTransformPoint(corners[0]).y > window.rect.yMin && window.InverseTransformPoint(corners[1]).y < window.rect.yMax, tag + "janela inteira dentro da tela");
            UiCoreStyle.Select(sheets[0]);
            yield return null;
            int foot = (sheets.Length - 1) / 5 * 5;
            int hidden = 0;
            int moves = 0;
            GameObject last = null;
            while (EventSystem.current.currentSelectedGameObject != last && moves < 40)
            {
                last = EventSystem.current.currentSelectedGameObject;
                ExecuteEvents.Execute(last, new AxisEventData(EventSystem.current) { moveDir = MoveDirection.Down, moveVector = Vector2.down }, ExecuteEvents.moveHandler);
                moves++;
                yield return null;
                yield return null;
                if (!InView((RectTransform)EventSystem.current.currentSelectedGameObject.transform)) hidden++;
                if (moves == 4)
                {
                    pilot.Shot(tag + sheets.Length + "_b_meio");
                    yield return null;
                }
            }
            Check(pilot, hidden == 0 && last == sheets[foot].gameObject, $"{tag}controle desce até a última fila em {moves} passos, {hidden} vezes fora da vista");
            for (int i = foot; i < sheets.Length - 1; i++) ExecuteEvents.Execute(EventSystem.current.currentSelectedGameObject, new AxisEventData(EventSystem.current) { moveDir = MoveDirection.Right, moveVector = Vector2.right }, ExecuteEvents.moveHandler);
            yield return new WaitForSeconds(0.4f);
            Check(pilot, EventSystem.current.currentSelectedGameObject == sheets[sheets.Length - 1].gameObject, tag + "controle chega à última folha");
            pilot.Shot(tag + sheets.Length + "_c_fim");
            yield return null;
            sheets[40].onClick.Invoke();
            yield return new WaitForSeconds(0.6f);
            Check(pilot, Game.ui.paper.isOpen, tag + "folha 41 abre");
            Game.ui.HandleEscape();
            UiCoreStyle.ClearSelection();
            yield return null;
            Game.ui.journal.FocusDefault();
            yield return null;
            yield return null;
            Check(pilot, Game.ui.journal.isOpen && EventSystem.current.currentSelectedGameObject == sheets[40].gameObject && InView((RectTransform)sheets[40].transform), tag + "ao fechar, o foco volta para a folha lida");
        }

        static string Listing() => string.Join(" | ", SecretVault.instance.placed.ToEnumerable().OrderBy(paper => paper.id, StringComparer.Ordinal).Select(paper => $"{paper.id} {paper.position.x:0.00} {paper.position.y:0.00} {paper.position.z:0.00} {paper.yaw:0}"));

        static IEnumerable<PlacedPaper> ToEnumerable(this Unity.Netcode.NetworkList<PlacedPaper> list)
        {
            for (int i = 0; i < list.Count; i++) yield return list[i];
        }

        static int Drawn()
        {
            SecretPaper[] sheets = Object.FindObjectsByType<SecretPaper>(FindObjectsInactive.Exclude);
            return SecretVault.instance.placed.ToEnumerable().Count(paper => sheets.Any(sheet => sheet.paperId == paper.id && (sheet.transform.position - paper.position).sqrMagnitude < 0.0001f));
        }

        static int Expected(bool certain) => SecretPapers.all.Count(info => info.place != null && (info.place.chance >= 1f || !certain) && info.place.maps.Contains(Game.world.map.biome) && (!info.place.zone || Deadzone.exists) && !SecretSpots.HasPaper(info.id));

        static int Dirty() => SecretVault.instance.placed.ToEnumerable().Count(paper => !GroundLoot.instance.serverSpots.Select((spot, index) => (spot, index)).Any(entry => (entry.spot.position - paper.position).sqrMagnitude < 0.04f && GroundLoot.instance.IsKept(entry.index) && GroundLoot.instance.entries[entry.index].isEmpty));

        static IEnumerator Places(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            yield return Running();
            yield return new WaitForSeconds(1f);
            SecretVault vault = SecretVault.instance;
            pilot.Note($"geração {pilot.worldGeneration}, zona {Deadzone.exists}, portas {vault.doorList.Count}, papéis fixos {SecretSpots.papers.Count}, pontos {GroundLoot.instance.serverSpots.Count}");
            Check(pilot, vault.placed.Count >= Expected(true) && vault.placed.Count <= Expected(false), $"{vault.placed.Count} papéis postos, certos {Expected(true)}, possíveis {Expected(false)}");
            Check(pilot, Drawn() == vault.placed.Count && Dirty() == 0, $"{Drawn()} desenhados, {Dirty()} pontos com saque em cima");
            string before = Listing();
            pilot.Note("PAPEIS " + before);
            foreach (PlacedPaper paper in vault.placed.ToEnumerable().ToArray())
            {
                IReadOnlyList<PoiSite> sites = Game.pois.siteList;
                LootSpot spot = GroundLoot.instance.serverSpots.OrderBy(one => (one.position - paper.position).sqrMagnitude).First();
                PaperPlace place = SecretPapers.Find(paper.id).place;
                PoiKind kind = spot.poiIndex >= 0 && spot.poiIndex < sites.Count ? sites[spot.poiIndex].info.kind : PoiKind.Landmark;
                bool matches = (place.zone || place.kinds.Length == 0 || place.kinds.Contains(kind)) && (place.tags.Length == 0 || place.tags.Contains(spot.tag));
                pilot.Note($"{paper.id}: {kind} {spot.tag} alto={spot.raised} fora={spot.outdoor} regra={(matches ? "exata" : "aproximada")}");
                Check(pilot, Deadzone.Contains(paper.position, 0f) == place.zone, paper.id + ": lado certo da zona");
                Vector3 way = Quaternion.Euler(0f, paper.yaw, 0f) * Vector3.forward;
                yield return AutoPilot7ZONAS.Gaze(pilot, player, "l_" + paper.id, paper.position + Vector3.up * 0.9f - way * 0.9f, paper.position, 0.8f);
            }
            yield return new WaitForSeconds(0.5f);
            int least = int.MaxValue;
            int most = 0;
            int moved = 0;
            var certain = vault.placed.ToEnumerable().Where(paper => SecretPapers.Find(paper.id).place.chance >= 1f).ToArray();
            player.motor.Teleport(new Vector3(0f, 400f, 0f), 0f);
            yield return new WaitForSeconds(0.3f);
            for (int i = 0; i < 40; i++)
            {
                vault.ServerRenew();
                least = Mathf.Min(least, vault.placed.Count);
                most = Mathf.Max(most, vault.placed.Count);
                foreach (PlacedPaper paper in certain) if (vault.placed.IndexOf(paper) < 0) moved++;
            }
            yield return null;
            yield return null;
            Check(pilot, moved == 0 && least >= Expected(true) && most <= Expected(false), $"40 renovações: de {least} a {most} papéis, {moved} papéis certos fora do lugar");
            Check(pilot, Drawn() == vault.placed.Count && Dirty() == 0, "desenho e pontos certos depois das renovações");
            if (certain.Length == 0)
            {
                Check(pilot, SecretSpots.papers.Count > 0, $"todos os papéis do mapa têm lugar fixo: {SecretSpots.papers.Count}");
                pilot.Leave();
                yield break;
            }
            PlacedPaper target = certain[0];
            int kept = GroundLoot.instance.serverSpots.Select((spot, index) => (spot, index)).OrderBy(entry => (entry.spot.position - target.position).sqrMagnitude).First().index;
            GroundLoot.instance.ServerExpire(kept);
            yield return new WaitForSeconds(3f);
            Check(pilot, GroundLoot.instance.entries[kept].isEmpty, "saque não renasce em cima do papel");
            pilot.Note("SALVO " + Listing());
            Game.save.SaveWorld();
            yield return new WaitForSeconds(1f);
            pilot.Leave();
        }

        static IEnumerator Reloaded(AutoPilot pilot)
        {
            pilot.Once("timeout");
            yield return Running();
            yield return new WaitForSeconds(1f);
            pilot.Note("SALVO " + Listing());
            Check(pilot, Drawn() == SecretVault.instance.placed.Count && Dirty() == 0, $"mundo carregado: {SecretVault.instance.placed.Count} papéis, saque restaurado {GroundLoot.instance.wasRestored}");
            Check(pilot, SecretVault.instance.placed.Count >= Expected(true), $"certos {Expected(true)}, portas {SecretVault.instance.doorList.Count}");
            Game.save.SaveWorld();
            yield return new WaitForSeconds(1f);
            pilot.Leave();
        }

        static IEnumerator Share(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            yield return Running();
            SecretVault vault = SecretVault.instance;
            if (Game.isServer)
            {
                while (Game.players.Count < 2) yield return null;
                player.motor.Teleport(new Vector3(0f, 400f, 0f), 0f);
                float limit = Time.time + 110f;
                while (Time.time < limit && !Game.players.Any(other => other != null && other != player && vault.placed.ToEnumerable().Any(paper => (paper.position - other.transform.position).sqrMagnitude < 4f))) yield return null;
                yield return new WaitForSeconds(9f);
                int count = vault.placed.Count;
                for (int i = 0; i < 30 && vault.placed.Count == count; i++) vault.ServerRenew();
                pilot.Note($"renovação mudou de {count} para {vault.placed.Count}");
                yield return null;
                pilot.Note("FIM " + Listing());
                yield return new WaitForSeconds(20f);
                pilot.Leave();
                yield break;
            }
            SecretJournal.Forget();
            yield return new WaitForSeconds(3f);
            int first = vault.placed.Count;
            Check(pilot, first > 0 && Drawn() == first, $"quem entrou depois recebe {first} papéis e desenha {Drawn()}");
            PlacedPaper near = vault.placed.ToEnumerable().First(paper => SecretPapers.Find(paper.id).place.chance >= 1f);
            Vector3 way = Quaternion.Euler(0f, near.yaw, 0f) * Vector3.forward;
            player.motor.Teleport(near.position + Vector3.up * 0.05f - way * 0.7f, near.yaw);
            yield return new WaitForSeconds(3f);
            SecretPaper sheet = Object.FindObjectsByType<SecretPaper>(FindObjectsInactive.Exclude).First(one => one.paperId == near.id);
            Check(pilot, sheet.GetPrompt(player) == "[E] Ler", "convidado vê o aviso: " + sheet.GetPrompt(player));
            sheet.Interact(player);
            yield return new WaitForSeconds(1f);
            Check(pilot, Game.ui.headless || Game.ui.paper.isOpen && Game.ui.paper.paperId == near.id, "a folha abre no convidado");
            Check(pilot, SecretJournal.Knows(near.id), "entrou em Arquivos do convidado");
            pilot.Shot("r1_folha");
            yield return null;
            Game.ui.CloseAll();
            float until = Time.time + 40f;
            while (vault.placed.Count == first && Time.time < until) yield return null;
            yield return new WaitForSeconds(2f);
            Check(pilot, vault.placed.Count != first && Drawn() == vault.placed.Count, $"renovação chega ao convidado: {first} para {vault.placed.Count}, desenhados {Drawn()}");
            pilot.Note("FIM " + Listing());
            pilot.Leave();
        }

        static IEnumerator Fixed(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            yield return Running();
            yield return new WaitForSeconds(2f);
            Biome biome = Game.world.map.biome;
            SecretPlace[] places = SecretSpots.papers.ToArray();
            pilot.Note("FIXOS " + string.Join(" | ", places.OrderBy(place => place.tone, StringComparer.Ordinal).ThenBy(place => place.position.x).Select(place => $"{place.tone} {place.position.x:0.00} {place.position.y:0.00} {place.position.z:0.00} {Mathf.Repeat(place.yaw, 360f):0}")));
            pilot.Note("SORTEADOS " + Listing());
            string prefix = biome == Biome.Cavern ? "abismo_" : biome == Biome.Tundra ? "tundra_" : biome == Biome.Desert ? "deserto_" : "ilha_";
            string[] absent = SecretPapers.all.Where(info => info.id.StartsWith(prefix) && !places.Any(place => place.tone == info.id) && !SecretVault.instance.placed.ToEnumerable().Any(paper => paper.id == info.id)).Select(info => info.id).ToArray();
            Check(pilot, absent.Length == 0, $"{places.Length} fixos, {SecretVault.instance.placed.Count} sorteados, sem lugar: {string.Join(", ", absent)}");
            string[] twice = places.GroupBy(place => place.tone).Where(group => group.Count() > 1).Select(group => group.Key).ToArray();
            Check(pilot, twice.Length == 0, "sem papel repetido " + string.Join(", ", twice));
            if (Game.isServer && Game.ui.headless)
            {
                while (Game.players.Count < 2) yield return null;
                while (Game.players.Count > 1) yield return null;
                pilot.Leave();
                yield break;
            }
            SecretJournal.Forget();
            foreach (SecretPlace place in places)
            {
                SecretPaper sheet = Object.FindObjectsByType<SecretPaper>(FindObjectsInactive.Exclude).FirstOrDefault(one => one.paperId == place.tone && (one.transform.position - place.position).sqrMagnitude < 0.0001f);
                Vector3 way = Quaternion.Euler(0f, place.yaw, 0f) * Vector3.forward;
                Vector3 eye = place.position + (place.stand > 0.5f ? way * 1.1f + Vector3.up * 0.1f : Vector3.up * 0.9f - way * 0.7f);
                yield return AutoPilot7ZONAS.Gaze(pilot, player, "x_" + place.tone, eye, place.position, 1.2f);
                player.motor.Teleport(eye + player.transform.position - player.eyePosition, place.yaw);
                bool seen = sheet != null && sheet.GetPrompt(player) == "[E] Ler";
                if (seen) sheet.Interact(player);
                yield return null;
                Check(pilot, seen && SecretJournal.Knows(place.tone), $"{place.tone}: {(sheet == null ? "sem folha" : seen ? "lê" : "tapado")}");
                Game.ui.CloseAll();
                yield return null;
            }
            SecretJournal.Forget();
            pilot.Leave();
        }
    }
}
