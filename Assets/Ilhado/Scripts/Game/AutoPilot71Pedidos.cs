using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using TMPro;
using Unity.Collections;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot71Pedidos
    {
        const BindingFlags hidden = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
        const string upName = "ilhado.a1";
        const string downName = "ilhado.a2";

        static readonly List<string> heard = new List<string>();
        static readonly List<string> forced = new List<string>();
        static readonly List<byte[]> nonces = new List<byte[]>();
        static AutoPilot pilot;
        static bool started;
        static int passed;
        static int failed;
        static int downs;
        static Action<VultoState> answer;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Register()
        {
            started = false;
            passed = 0;
            failed = 0;
            downs = 0;
            answer = null;
            heard.Clear();
            forced.Clear();
            nonces.Clear();
            AutoPilot.RegisterMode("pedidos", Run);
            AutoPilot.ShareMode("pedidos");
            AutoPilot.RegisterMode("pedidosReal", RunReal);
            AutoPilot.RegisterMode("pedidosPonta", RunEnds);
            AutoPilot.ShareMode("pedidosPonta");
        }

        static void Begin(AutoPilot owner, IEnumerator script)
        {
            if (started) return;
            started = true;
            pilot = owner;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            if (Keyboard.current == null) InputSystem.AddDevice<Keyboard>();
            GameEvents.chatReceived += entry => heard.Add("chat: " + entry.text);
            GameEvents.notified += (text, color) => heard.Add("aviso: " + text);
            pilot.StartCoroutine(script);
            if (VultoDirector.current != null) pilot.StartCoroutine(AutoPilot7APARECE.Overhear(pilot));
        }

        static void Run(AutoPilot owner, PlayerAgent player, float t)
        {
            if (Game.isHost && player.vitals != null) player.vitals.godMode = true;
            if (started || t < 3f) return;
            VultoOrders.force = Pretend;
            VultoOrders.drop = () => forced.Add("solta");
            string role = SaveFolders.Argument("-papel");
            Begin(owner, Game.isHost ? Host() : role == "chave" ? Holder() : Stranger());
        }

        static void RunReal(AutoPilot owner, PlayerAgent player, float t)
        {
            if (!started && t >= 3f) Begin(owner, Real());
        }

        static bool Pretend(VultoKind kind, Action<VultoState> report)
        {
            forced.Add(kind.ToString());
            answer = report;
            if (kind == VultoKind.Cave) return false;
            if (kind == VultoKind.Glimpse || kind == VultoKind.Window) pilot.StartCoroutine(Later(kind == VultoKind.Glimpse ? VultoState.Happened : VultoState.GaveUp, report));
            return true;
        }

        static IEnumerator Later(VultoState state, Action<VultoState> report)
        {
            yield return new WaitForSecondsRealtime(1.5f);
            report(state);
        }

        static void Check(bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static string PathOf(string name) => Path.Combine(SaveFolders.Argument("-marcas") ?? pilot.shotFolder, name);

        static void Mark(string name) => File.WriteAllText(PathOf("marca_" + name), "1");

        static IEnumerator Until(Func<bool> ready, float seconds)
        {
            float limit = Time.realtimeSinceStartup + seconds;
            while (!ready() && Time.realtimeSinceStartup < limit) yield return null;
        }

        static IEnumerator Await(string name, float seconds = 150f) => Until(() => File.Exists(PathOf("marca_" + name)), seconds);

        static void MakePair(string name)
        {
            using (RSA key = new RSACryptoServiceProvider(2048))
            {
                File.WriteAllText(PathOf(name + ".par"), key.ToXmlString(true));
                File.WriteAllText(PathOf(name + ".pub"), key.ToXmlString(false));
            }
        }

        static IEnumerator Type(string text)
        {
            Keyboard keyboard = Keyboard.current;
            foreach (char letter in text)
            {
                InputSystem.QueueTextEvent(keyboard, letter);
                yield return null;
                yield return null;
            }
        }

        static string Word() => Environment.GetEnvironmentVariable("ILHADO_PALAVRA") ?? string.Empty;

        static AdminScreen panel => Game.ui.admin;

        static T Field<T>(object owner, string name) => (T)owner.GetType().GetField(name, hidden).GetValue(owner);

        static bool[] Tabs() => Field<List<UiListButton>>(panel, "nav").Select(button => button.rect.gameObject.activeInHierarchy).ToArray();

        static bool OnlyAdminTabs() => Tabs().Take(7).All(on => on) && !Tabs()[7];

        static bool NoTabs() => Tabs().All(on => !on);

        static bool OnlySecret() => Tabs().Take(7).All(on => !on) && Tabs()[7];

        static bool AreaShown() => Field<RectTransform>(panel, "vultoArea").gameObject.activeInHierarchy;

        static VultoState StateOf(ulong target) => VultoOrders.all.TryGetValue(target, out VultoReport report) ? report.state : VultoState.None;

        static ulong Find(string name)
        {
            PlayerAgent player = Game.players.FirstOrDefault(one => one != null && one.IsSpawned && one.displayName == name);
            return player != null ? player.OwnerClientId : ulong.MaxValue;
        }

        static object Orders() => typeof(VultoOrders).GetField("instance", hidden).GetValue(null);

        static int OrderCount() => ((ICollection)Field<object>(Orders(), "orders")).Count;

        static int WordsIn(string text) => heard.Count(line => line.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0);

        static void Total()
        {
            foreach (string line in heard) pilot.Note(line);
            pilot.Note("figura: " + string.Join(" ", forced));
            pilot.Note($"TOTAL OK={passed} FALHAS={failed}");
        }

        static void Quit() => pilot.StartCoroutine(QuitSoon());

        static IEnumerator QuitSoon()
        {
            Game.session.Leave();
            yield return Until(() => Game.session.state == SessionState.Menu, 30f);
            yield return new WaitForSecondsRealtime(1f);
            typeof(AutoPilot).GetMethod("Finish", hidden).Invoke(pilot, new object[] { "ok" });
        }

        static IEnumerator Host()
        {
            PlayerAgent player = Game.localPlayer;
            ulong self = player.OwnerClientId;
            MakePair("boa");
            MakePair("outra");
            Mark("par");
            string word = Word();
            Check(word.Length > 0, "palavra veio do ambiente");
            yield return new WaitForSecondsRealtime(3.5f);
            bool hasKey = SaveFolders.Argument("-vultoChave") != null && VultoKey.present;
            pilot.Note("anfitrião com chave: " + hasKey);
            yield return Type(word);
            Check(!VultoKey.unlocked, "palavra com o painel fechado não faz nada");
            Game.ui.ToggleAdmin();
            yield return new WaitForSecondsRealtime(0.5f);
            Check(panel.isOpen && OnlyAdminTabs() && !AreaShown(), "painel de admin igual a antes da palavra");
            yield return Type("abc" + word.Substring(0, word.Length - 1) + "x");
            Check(!VultoKey.unlocked && OnlyAdminTabs(), "palavra errada não mostra nada");
            pilot.Shot("antes");
            yield return Type(word);
            yield return null;
            if (!hasKey)
            {
                Check(!VultoKey.unlocked && OnlyAdminTabs() && !AreaShown(), "sem chave, a palavra não faz nada");
                panel.Close();
            }
            else yield return HostOrders(player, self, word);
            Mark("hostPronto");
            yield return Await("convidadosProntos");
            yield return new WaitForSecondsRealtime(1f);
            yield return Await("estranhoSaiu", 200f);
            yield return new WaitForSecondsRealtime(4f);
            Check(WordsIn("pedido") + WordsIn("???") == 0, "nada no chat nem nos avisos do anfitrião");
            Total();
            yield return Await("fim", 200f);
            Quit();
        }

        static IEnumerator HostOrders(PlayerAgent player, ulong self, string word)
        {
            Check(VultoKey.unlocked && Tabs().All(on => on) && !AreaShown(), "a palavra mostra a página, sem abrir sozinha");
            TMP_InputField search = Field<TMP_InputField>(panel, "search");
            search.text = "ak";
            for (int i = 0; i < word.Length; i++)
            {
                yield return Type(word.Substring(i, 1));
                if (i < word.Length - 1) search.text += word[i];
            }
            search.text = "ak" + word;
            for (int i = 0; i < 8; i++) yield return null;
            Check(!VultoKey.unlocked && OnlyAdminTabs() && search.text == "ak", "de novo esconde, e o campo de busca fica como estava: " + search.text.Length + " letras");
            yield return Type(word.ToUpperInvariant());
            Check(VultoKey.unlocked, "volta a mostrar, com maiúsculas");
            panel.ShowPage(AdminPage.Vulto);
            yield return null;
            Check(AreaShown(), "página abre");
            float asked = Time.realtimeSinceStartup;
            VultoOrders.Ask(VultoAction.Force, VultoKind.Glimpse, self);
            Check(VultoOrders.IsSending(self), "pedido indo");
            yield return Until(() => StateOf(self) == VultoState.Waiting, 5f);
            Check(StateOf(self) == VultoState.Waiting, $"anfitrião pede para si e fica esperando em {(Time.realtimeSinceStartup - asked) * 1000f:0} ms");
            yield return Until(() => StateOf(self) == VultoState.Happened, 5f);
            Check(StateOf(self) == VultoState.Happened, "aconteceu volta para quem pediu");
            VultoOrders.Ask(VultoAction.Force, VultoKind.Cave, self);
            yield return Until(() => StateOf(self) == VultoState.GaveUp, 5f);
            Check(StateOf(self) == VultoState.GaveUp, "recusa imediata vira desistiu");
            yield return Until(() => Find("Bruno") != ulong.MaxValue && Find("Carla") != ulong.MaxValue, 120f);
            yield return new WaitForSecondsRealtime(4f);
            ulong bruno = Find("Bruno");
            ulong carla = Find("Carla");
            VultoOrders.Ask(VultoAction.Force, VultoKind.Ridge, bruno);
            VultoOrders.Ask(VultoAction.Force, VultoKind.Window, carla);
            VultoOrders.Ask(VultoAction.Force, VultoKind.Scope, self);
            yield return Until(() => StateOf(bruno) == VultoState.Waiting && StateOf(self) == VultoState.Waiting && StateOf(carla) == VultoState.GaveUp, 12f);
            Check(StateOf(bruno) == VultoState.Waiting && StateOf(self) == VultoState.Waiting && StateOf(carla) == VultoState.GaveUp, "três pessoas ao mesmo tempo, cada uma com o seu estado");
            Field<MenuChoice>(panel, "vultoChoice").Pick(4);
            yield return new WaitForSecondsRealtime(0.6f);
            pilot.Shot("pagina");
            VultoOrders.Ask(VultoAction.Force, VultoKind.Glimpse, bruno);
            yield return Until(() => StateOf(bruno) == VultoState.Happened, 8f);
            Check(StateOf(bruno) == VultoState.Happened, "pedido novo no lugar do antigo acontece");
            VultoOrders.Ask(VultoAction.Cancel, VultoKind.Any, self);
            yield return Until(() => StateOf(self) == VultoState.None, 8f);
            Check(StateOf(self) == VultoState.None && forced.Last() == "solta", "cancelar solta a figura e limpa o estado");
            yield return new WaitForSecondsRealtime(0.6f);
            pilot.Shot("pagina_depois");
            panel.Close();
        }

        static IEnumerator Holder()
        {
            Mark("brunoEntrou");
            yield return Await("hostPronto");
            string word = Word();
            Check(!AdminSystem.localAdmin, "convidado com chave não é admin");
            bool target = forced.Count > 0;
            if (target) Check(string.Join(" ", forced) == "Ridge solta Glimpse", "como alvo recebeu: " + string.Join(" ", forced));
            Game.ui.ToggleAdmin();
            yield return new WaitForSecondsRealtime(0.5f);
            Check(panel.isOpen && NoTabs() && !AreaShown(), "F1 abre um painel vazio");
            pilot.Shot("painel_vazio");
            yield return Type(word);
            yield return null;
            Check(OnlySecret() && AreaShown(), "a palavra mostra só a página");
            ulong host = NetworkManager.ServerClientId;
            VultoOrders.Ask(VultoAction.Force, VultoKind.Glimpse, host);
            yield return Until(() => StateOf(host) == VultoState.Happened, 10f);
            Check(StateOf(host) == VultoState.Happened, "convidado pede para o anfitrião e aconteceu");
            VultoOrders.Ask(VultoAction.Force, VultoKind.Balcony, Game.localPlayer.OwnerClientId);
            yield return Until(() => StateOf(Game.localPlayer.OwnerClientId) == VultoState.Waiting, 8f);
            Check(StateOf(Game.localPlayer.OwnerClientId) == VultoState.Waiting, "convidado pede para si");
            yield return Until(() => Find("Carla") != ulong.MaxValue, 60f);
            ulong carla = Find("Carla");
            VultoOrders.Ask(VultoAction.Force, VultoKind.Ridge, carla);
            yield return Until(() => StateOf(carla) == VultoState.Waiting, 8f);
            Check(StateOf(carla) == VultoState.Waiting, "convidado pede para a terceira pessoa");
            yield return new WaitForSecondsRealtime(0.6f);
            pilot.Shot("pagina");
            yield return Replay();
            yield return new WaitForSecondsRealtime(1.5f);
            Check(StateOf(carla) == VultoState.Waiting, "pedido repetido não mexe nos outros");
            Mark("brunoPediu");
            yield return Await("carlaAtacou");
            Check(StateOf(carla) == VultoState.Waiting, "ataques da terceira pessoa não mexeram no pedido");
            Game.session.Leave();
            yield return Until(() => Game.session.state == SessionState.Menu, 20f);
            Check(forced.Last() == "solta", "sair do mundo solta a figura de quem saiu");
            Mark("brunoSaiu");
            yield return Await("carlaViu");
            yield return new WaitForSecondsRealtime(3f);
            Check(VultoKey.unlocked && VultoOrders.all.Count == 0, "fora do mundo, a página segue liberada e sem estados");
            ushort port = ushort.Parse(SaveFolders.Argument("-port"));
            Check(Game.session.Join("127.0.0.1", port), "volta ao mundo");
            yield return Until(() => Game.localPlayer != null && Game.worldReady && Game.session.state == SessionState.InGame && Find("Carla") != ulong.MaxValue, 90f);
            yield return new WaitForSecondsRealtime(3f);
            Game.ui.ToggleAdmin();
            carla = Find("Carla");
            yield return Until(() => StateOf(carla) == VultoState.Happened, 10f);
            float age = VultoOrders.all.TryGetValue(carla, out VultoReport report) ? Time.realtimeSinceStartup - report.since : -1f;
            Check(OnlySecret() && report.state == VultoState.Happened && age > 4f, $"quem pediu volta e vê que aconteceu há {age:0} s");
            VultoOrders.Ask(VultoAction.Force, VultoKind.Ridge, carla);
            yield return Until(() => StateOf(carla) == VultoState.Waiting, 8f);
            Mark("carlaPodeSair");
            yield return Until(() => StateOf(carla) == VultoState.GaveUp, 40f);
            yield return new WaitForSecondsRealtime(1f);
            Check(StateOf(carla) == VultoState.GaveUp && Find("Carla") == ulong.MaxValue, "alvo saiu: desistiu");
            pilot.Shot("alvo_saiu");
            Total();
            Mark("fim");
            Quit();
        }

        static IEnumerator Stranger()
        {
            string word = Word();
            bool wrongKey = SaveFolders.Argument("-vultoChave") != null;
            yield return Await("hostPronto");
            var messages = NetworkManager.Singleton.CustomMessagingManager;
            Game.ui.ToggleAdmin();
            yield return new WaitForSecondsRealtime(0.5f);
            yield return Type(word);
            yield return null;
            Check(!panel.isOpen && !VultoKey.unlocked && !VultoKey.present, "sem a chave certa, F1 e a palavra não fazem nada" + (wrongKey ? " (chave errada)" : string.Empty));
            Check(heard.Count(line => line.Contains("Só admins abrem o painel")) == 1, "F1 avisa como sempre avisou");
            yield return Await("brunoPediu");
            Mark("convidadosProntos");
            object orders = Orders();
            MethodInfo original = typeof(VultoOrders).GetMethod("OnDown", hidden);
            var forward = (CustomMessagingManager.HandleNamedMessageDelegate)Delegate.CreateDelegate(typeof(CustomMessagingManager.HandleNamedMessageDelegate), orders, original);
            messages.RegisterNamedMessageHandler(downName, (sender, reader) =>
            {
                downs++;
                int start = reader.Position;
                reader.ReadValueSafe(out byte kind);
                if (kind == 0)
                {
                    var nonce = new byte[32];
                    reader.ReadBytesSafe(ref nonce, 32);
                    nonces.Add(nonce);
                }
                reader.Seek(start);
                forward(sender, reader);
            });
            int seenForced = forced.Count;
            ulong host = NetworkManager.ServerClientId;
            var owner = new byte[32];
            using (RSA forged = RSA.Create())
            {
                forged.FromXmlString(File.ReadAllText(PathOf("outra.par")));
                for (int i = 0; i < 3; i++)
                {
                    nonces.Clear();
                    Send(new byte[] { 0 });
                    yield return Until(() => nonces.Count > 0, 5f);
                    Check(nonces.Count == 1, "ataque " + i + ": servidor deu um número");
                    if (nonces.Count == 0) continue;
                    byte[] payload = Payload(nonces[0], Game.localPlayer.OwnerClientId, owner, 100UL + (ulong)i, host);
                    byte[] signature = i == 0 ? forged.SignData(payload, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1) : new byte[256];
                    byte[] order = i == 2 ? File.ReadAllBytes(PathOf("ordem_boa.bin")) : Order(owner, 100UL + (ulong)i, host, signature);
                    Send(order);
                    yield return new WaitForSecondsRealtime(2.5f);
                }
            }
            var random = new System.Random(5);
            for (int size = 0; size < 60; size++)
            {
                var junk = new byte[size * 6];
                random.NextBytes(junk);
                if (junk.Length > 0) junk[0] = (byte)(size % 4);
                Send(junk);
            }
            int own = Field<int>(orders, "currentId");
            for (int id = 0; id < 40; id++) if (id != own) Send(new byte[] { 2, (byte)id, 0, 0, 0, 2 });
            nonces.Clear();
            for (int i = 0; i < 300; i++) Send(new byte[] { 0 });
            yield return new WaitForSecondsRealtime(2f);
            Check(nonces.Count < 40, "300 pedidos de número seguidos: respondeu " + nonces.Count);
            Check(StateOf(host) == VultoState.None && VultoOrders.all.Count == 0, "nenhum estado chegou a quem não pediu");
            Check(forced.Count == seenForced, "nenhum pedido falso chegou à figura");
            Mark("carlaAtacou");
            yield return Await("brunoSaiu");
            yield return new WaitForSecondsRealtime(2f);
            Check(forced.Count > 0 && forced.Last() == "Ridge", "como alvo, a figura espera: " + string.Join(" ", forced));
            answer(VultoState.Happened);
            Mark("carlaViu");
            yield return Await("carlaPodeSair");
            Check(heard.All(line => line.IndexOf("pedido", StringComparison.OrdinalIgnoreCase) < 0 && line.IndexOf("vulto", StringComparison.OrdinalIgnoreCase) < 0), "nada no chat nem nos avisos da terceira pessoa");
            Total();
            Game.session.Leave();
            Mark("estranhoSaiu");
            Quit();
        }

        static IEnumerator Replay()
        {
            object orders = Orders();
            ulong self = Game.localPlayer.OwnerClientId;
            byte[] owner = (byte[])typeof(VultoOrders).GetMethod("Owner", hidden).Invoke(null, null);
            var messages = NetworkManager.Singleton.CustomMessagingManager;
            var forward = (CustomMessagingManager.HandleNamedMessageDelegate)Delegate.CreateDelegate(typeof(CustomMessagingManager.HandleNamedMessageDelegate), orders, typeof(VultoOrders).GetMethod("OnDown", hidden));
            messages.RegisterNamedMessageHandler(downName, (sender, reader) =>
            {
                int start = reader.Position;
                reader.ReadValueSafe(out byte kind);
                var nonce = new byte[32];
                if (kind == 0) reader.ReadBytesSafe(ref nonce, 32);
                if (kind == 0) nonces.Add(nonce);
                reader.Seek(start);
                forward(sender, reader);
            });
            ulong host = NetworkManager.ServerClientId;
            nonces.Clear();
            Send(new byte[] { 0 });
            yield return Until(() => nonces.Count > 0, 5f);
            FieldInfo counter = typeof(VultoOrders).GetField("counter", hidden);
            ulong number = (ulong)counter.GetValue(orders) + 1UL;
            counter.SetValue(orders, number);
            byte[] good = Order(owner, number, host, VultoKey.Sign(Payload(nonces[0], self, owner, number, host)));
            File.WriteAllBytes(PathOf("ordem_boa.bin"), good);
            Send(good);
            yield return Until(() => StateOf(host) == VultoState.Waiting, 5f);
            Check(StateOf(host) == VultoState.Waiting, "pedido montado à mão com a chave certa passa (o ataque testa o que deve)");
            VultoOrders.Ask(VultoAction.Cancel, VultoKind.Any, host);
            yield return Until(() => StateOf(host) == VultoState.None, 8f);
            Check(StateOf(host) == VultoState.None, "cancelar tira o pedido montado à mão");
            Send(good);
            yield return new WaitForSecondsRealtime(1.5f);
            Check(StateOf(host) == VultoState.None, "a mesma mensagem outra vez é recusada");
            nonces.Clear();
            Send(new byte[] { 0 });
            yield return Until(() => nonces.Count > 0, 5f);
            Send(good);
            yield return new WaitForSecondsRealtime(1.5f);
            Check(StateOf(host) == VultoState.None, "a mesma mensagem com número novo é recusada");
            messages.RegisterNamedMessageHandler(downName, forward);
        }

        static byte[] Payload(byte[] nonce, ulong client, byte[] owner, ulong number, ulong target) => (byte[])typeof(VultoOrders).GetMethod("Payload", hidden).Invoke(null, new object[] { nonce, client, owner, number, VultoAction.Force, VultoKind.Ridge, target });

        static byte[] Order(byte[] owner, ulong number, ulong target, byte[] signature)
        {
            using (var stream = new MemoryStream())
            using (var writer = new BinaryWriter(stream))
            {
                writer.Write((byte)1);
                writer.Write(owner);
                writer.Write(number);
                writer.Write((byte)VultoAction.Force);
                writer.Write((byte)VultoKind.Ridge);
                writer.Write(target);
                writer.Write(signature);
                writer.Flush();
                return stream.ToArray();
            }
        }

        static void Send(byte[] bytes)
        {
            using (var writer = new FastBufferWriter(Mathf.Max(1, bytes.Length), Allocator.Temp))
            {
                if (bytes.Length > 0) writer.WriteBytesSafe(bytes, bytes.Length);
                NetworkManager.Singleton.CustomMessagingManager.SendNamedMessage(upName, NetworkManager.ServerClientId, writer);
            }
        }

        static IEnumerator Real()
        {
            ulong self = Game.localPlayer.OwnerClientId;
            Check(SaveFolders.Argument("-vultoChave") == null && VultoKey.present, "a chave do computador combina com o código");
            Game.ui.ToggleAdmin();
            yield return new WaitForSecondsRealtime(0.5f);
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-teclado") >= 0)
            {
                TMP_InputField search = Field<TMP_InputField>(panel, "search");
                search.ActivateInputField();
                yield return new WaitForSecondsRealtime(0.5f);
                Mark("teclado");
                yield return Until(() => VultoKey.unlocked, 40f);
                for (int i = 0; i < 8; i++) yield return null;
                Check(VultoKey.unlocked && search.text == "ak", "teclas de verdade na busca: a palavra some e fica só o que veio antes, " + search.text.Length + " letras, campo com foco " + search.isFocused);
            }
            else yield return Type(Word());
            yield return null;
            Check(VultoKey.unlocked && Tabs()[7], "a palavra mostra a página");
            panel.ShowPage(AdminPage.Vulto);
            yield return null;
            pilot.Shot("pagina_inicial");
            VultoOrders.Ask(VultoAction.Force, VultoKind.Any, self);
            yield return Until(() => StateOf(self) == VultoState.Waiting, 5f);
            Check(StateOf(self) == VultoState.Waiting, "pedido com a chave de verdade passa");
            yield return new WaitForSecondsRealtime(1f);
            pilot.Shot("pagina");
            VultoOrders.Ask(VultoAction.Cancel, VultoKind.Any, self);
            yield return Until(() => StateOf(self) == VultoState.None, 5f);
            Check(StateOf(self) == VultoState.None, "cancelar passa");
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-esperar") >= 0)
            {
                Game.localPlayer.vitals.godMode = true;
                VultoOrders.Ask(VultoAction.Force, VultoKind.Any, self);
                yield return new WaitForSecondsRealtime(1f);
                panel.Close();
                float from = Time.realtimeSinceStartup;
                yield return Until(() => StateOf(self) == VultoState.Happened || StateOf(self) == VultoState.GaveUp, 300f);
                pilot.Note($"direção de verdade: {StateOf(self)} depois de {Time.realtimeSinceStartup - from:0} s com o painel fechado");
                Game.ui.ToggleAdmin();
                yield return new WaitForSecondsRealtime(1f);
                pilot.Shot("pagina_fim");
            }
            VultoOrders.Ask(VultoAction.Force, VultoKind.Cave, self);
            yield return Until(() => StateOf(self) == VultoState.Waiting, 5f);
            Check(StateOf(self) == VultoState.Waiting, "sai do mundo com um pedido aberto (erros no fim têm de ser 0)");
            Total();
            Quit();
        }
    }
}
