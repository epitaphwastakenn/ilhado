using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot4G
    {
        static bool started;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => started = false;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("groupTest", (pilot, player, t) => Begin(pilot, player, false));
            AutoPilot.RegisterMode("groupLoadTest", (pilot, player, t) => Begin(pilot, player, true));
            AutoPilot.RegisterMode("mapShots", (pilot, player, t) => BeginShots(pilot, player));
            AutoPilot.RegisterMode("lanHost", (pilot, player, t) => BeginLanHost(pilot, player));
            AutoPilot.RegisterMode("lanAnnounce", (pilot, player, t) => BeginLanAnnounce(pilot, player));
            string[] args = System.Environment.GetCommandLineArgs();
            bool follower = Has(args, "client") && (Has(args, "-groupTest") || Has(args, "-groupLoadTest"));
            bool ownTest = Has(args, "-groupTest") || Has(args, "-groupLoadTest") || Has(args, "-lanHost") || Has(args, "-lanAnnounce") || Has(args, "-lanClient") || Has(args, "-lanProbe");
            if (ownTest)
            {
                var naming = new GameObject("[GroupTestName]");
                Object.DontDestroyOnLoad(naming);
                naming.AddComponent<GroupTestName>().chosen = Has(args, "-name") ? args[System.Array.IndexOf(args, "-name") + 1] : "Anfitriao";
            }
            if (!follower && !Has(args, "-lanClient") && !Has(args, "-lanProbe")) return;
            var holder = new GameObject("[GroupTestClient]");
            Object.DontDestroyOnLoad(holder);
            var client = holder.AddComponent<GroupTestClient>();
            client.probe = Has(args, "-lanProbe");
            client.menuTest = client.probe || Has(args, "-lanClient");
        }

        static bool Has(string[] args, string key) => System.Array.IndexOf(args, key) >= 0;

        static void Begin(AutoPilot pilot, PlayerAgent player, bool loaded)
        {
            if (started) return;
            started = true;
            var test = pilot.gameObject.AddComponent<GroupTestHost>();
            test.pilot = pilot;
            test.host = player;
            test.StartCoroutine(loaded ? test.RunLoaded() : test.Run());
        }

        static void BeginShots(AutoPilot pilot, PlayerAgent player)
        {
            if (started) return;
            started = true;
            var test = pilot.gameObject.AddComponent<GroupTestHost>();
            test.pilot = pilot;
            test.host = player;
            test.StartCoroutine(test.RunShots());
        }

        static void BeginLanHost(AutoPilot pilot, PlayerAgent player)
        {
            if (started) return;
            started = true;
            var test = pilot.gameObject.AddComponent<GroupTestHost>();
            test.pilot = pilot;
            test.host = player;
            test.StartCoroutine(test.RunLanHost());
        }

        static void BeginLanAnnounce(AutoPilot pilot, PlayerAgent player)
        {
            if (started) return;
            started = true;
            var test = pilot.gameObject.AddComponent<GroupTestHost>();
            test.pilot = pilot;
            test.host = player;
            test.StartCoroutine(test.RunLanAnnounce());
        }

        public static string SignalFolder(AutoPilot pilot)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int index = System.Array.IndexOf(args, "-signals");
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : pilot.shotFolder;
        }

        public static void WriteWhole(string path, string text)
        {
            File.WriteAllText(path + ".parte", text);
            File.Move(path + ".parte", path);
        }

        public static Vector3 Ground(Vector3 position)
        {
            position.y = Game.terrain.GetHeight(position.x, position.z) + 0.15f;
            return position;
        }

        public static Vector3 TestSite()
        {
            foreach (Vector2 center in Game.terrain.buildingSites)
            {
                Vector3 position = Ground(new Vector3(center.x, 0f, center.y));
                if (Game.pois == null || !Game.pois.IsSafeZone(position)) return position;
            }
            return Ground(Vector3.zero);
        }
    }

    [DefaultExecutionOrder(-1000)]
    public class GroupTestName : MonoBehaviour
    {
        public string chosen;

        void Update()
        {
            if (FindAnyObjectByType<AutoPilot>() == null) return;
            GameSettings.sessionPlayerName = chosen;
            enabled = false;
        }

        void OnDestroy()
        {
            GameSettings.sessionPlayerName = null;
        }
    }

    public class GroupTestHost : MonoBehaviour
    {
        public AutoPilot pilot;
        public PlayerAgent host;
        string signals;
        int step;
        int passed;
        int failed;
        Vector3 site;

        GroupManager groups => Game.groups;

        void Check(string label, bool ok, string detail = "")
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK   " : "FALHA ") + label + (detail.Length > 0 ? " [" + detail + "]" : string.Empty));
        }

        IEnumerator Until(System.Func<bool> condition, float seconds)
        {
            float limit = Time.unscaledTime + seconds;
            while (!condition() && Time.unscaledTime < limit) yield return null;
        }

        IEnumerator Ask(string who, string command)
        {
            step++;
            string reply = Path.Combine(signals, "resposta_" + step + ".txt");
            AutoPilot4G.WriteWhole(Path.Combine(signals, "pedido_" + who + "_" + step + ".txt"), command);
            yield return Until(() => File.Exists(reply), 15f);
            answer = File.Exists(reply) ? File.ReadAllText(reply) : "sem resposta";
        }

        string answer = string.Empty;

        PlayerAgent Named(string name) => Game.FindPlayerByName(name);

        float Hurt(PlayerAgent attacker, PlayerAgent victim, DamageSource source)
        {
            victim.vitals.godMode = false;
            victim.vitals.health.Value = victim.vitals.maxHealth;
            float before = victim.vitals.health.Value;
            var info = new DamageInfo(12f, victim.transform.position + Vector3.up, Vector3.forward, source).WithAttacker(AttackerKind.Player, attacker.OwnerClientId, 0);
            DamageSystem.Apply(victim.vitals, info);
            float loss = before - victim.vitals.health.Value;
            victim.vitals.health.Value = victim.vitals.maxHealth;
            victim.vitals.godMode = true;
            return loss;
        }

        float Blast(PlayerAgent attacker, PlayerAgent victim)
        {
            victim.vitals.godMode = false;
            victim.vitals.health.Value = victim.vitals.maxHealth;
            float before = victim.vitals.health.Value;
            var info = new DamageInfo(0f, victim.transform.position, Vector3.up, DamageSource.Explosion).WithAttacker(AttackerKind.Player, attacker.OwnerClientId, 0);
            DamageSystem.Explode(victim.transform.position + Vector3.up + Vector3.right * 1.2f, 4f, 40f, 0f, info, false);
            float loss = before - victim.vitals.health.Value;
            victim.vitals.health.Value = victim.vitals.maxHealth;
            victim.vitals.godMode = true;
            return loss;
        }

        void Damages(string label, PlayerAgent attacker, PlayerAgent victim, bool expected)
        {
            DamageSource[] sources = { DamageSource.Bullet, DamageSource.Melee, DamageSource.Fire, DamageSource.Poison };
            string detail = string.Empty;
            bool ok = true;
            foreach (DamageSource source in sources)
            {
                float loss = Hurt(attacker, victim, source);
                detail += source + "=" + loss.ToString("0.0") + " ";
                ok &= loss > 0.01f == expected;
            }
            float blast = Blast(attacker, victim);
            detail += "Explosao=" + blast.ToString("0.0");
            ok &= blast > 0.01f == expected;
            Check(label, ok, detail);
        }

        StructurePiece Spawn(string id, Vector3 position, PlayerAgent owner)
        {
            BuildPiece piece = Game.data.buildCatalog.Find(id);
            StructurePiece spawned = piece != null ? Game.building.ServerSpawnFor(piece, position, Quaternion.identity, owner) : null;
            if (spawned == null) Check("criar peça " + id, false);
            return spawned;
        }

        IEnumerator Gather(params PlayerAgent[] players)
        {
            for (int i = 0; i < players.Length; i++)
            {
                if (players[i] == null) continue;
                players[i].vitals.godMode = true;
                players[i].ServerTeleport(AutoPilot4G.Ground(site + new Vector3(i * 3.4f, 0f, 0f)), 0f);
            }
            yield return new WaitForSecondsRealtime(1.2f);
        }

        IEnumerator AimAndPress(PlayerAgent target)
        {
            host.motor.Teleport(AutoPilot4G.Ground(target.transform.position + Vector3.back * 4f), 0f);
            yield return new WaitForSecondsRealtime(0.9f);
            Vector3 eye = host.cameraRig.eyePosition;
            Vector3 chest = target.transform.position + Vector3.up * 1.1f - eye;
            float pitch = Mathf.Atan2(chest.y, new Vector2(chest.x, chest.z).magnitude) * Mathf.Rad2Deg;
            host.motor.AddRecoil(pitch + host.motor.pitch, Mathf.DeltaAngle(host.motor.yaw, Mathf.Atan2(chest.x, chest.z) * Mathf.Rad2Deg));
            yield return Until(() => Game.ui.hud.groupHints.inviteTarget == target, 2f);
            Check("mira num jogador próximo mostra o convite", Game.ui.hud.groupHints.inviteTarget == target, target.displayName);
            GameInput.SimulatePress(GameButton.Group);
            yield return new WaitForSecondsRealtime(0.6f);
        }

        IEnumerator Wait(int players)
        {
            signals = AutoPilot4G.SignalFolder(pilot);
            Directory.CreateDirectory(signals);
            host.vitals.godMode = true;
            yield return Until(() => Game.players.Count >= players && AllIdentified(), 100f);
            yield return new WaitForSecondsRealtime(4f);
            site = AutoPilot4G.TestSite();
            Check("jogadores conectados", Game.players.Count >= players, Game.players.Count.ToString());
        }

        static bool AllIdentified()
        {
            foreach (PlayerAgent player in Game.players)
            {
                if (player == null || !player.isIdentified || player.motor == null) return false;
            }
            return true;
        }

        public IEnumerator Run()
        {
            yield return Wait(3);
            PlayerAgent bruno = Named("Bruno");
            PlayerAgent carla = Named("Carla");
            if (bruno == null || carla == null)
            {
                Check("Bruno e Carla no servidor", false);
                yield return Finish();
                yield break;
            }
            yield return Gather(host, bruno, carla);
            yield return new WaitForSecondsRealtime(5f);
            Damages("sem grupo: todos se ferem", host, bruno, true);
            StructurePiece door = Spawn("porta_metal", AutoPilot4G.Ground(site + new Vector3(3.4f, 0f, 1.6f)), host);
            StructurePiece box = Spawn("caixa_madeira", AutoPilot4G.Ground(site + new Vector3(5f, 0f, 1.4f)), host);
            StructurePiece bed = Spawn("cama", AutoPilot4G.Ground(site + new Vector3(3.4f, 0f, -1.8f)), host);
            StructurePiece brunoBox = Spawn("caixa_madeira", AutoPilot4G.Ground(site + new Vector3(1.6f, 0f, 1.6f)), bruno);
            yield return new WaitForSecondsRealtime(1f);
            yield return Ask("Bruno", "porta");
            Check("sem grupo: porta de metal do outro não abre", !door.door.open.Value, answer);
            yield return Ask("Bruno", "caixa");
            Check("sem grupo: caixa do outro não abre", !((StorageBox)box.storage).IsViewer(bruno.OwnerClientId), answer);
            Check("sem grupo: anfitrião não acessa caixa de Bruno", !brunoBox.storage.CanAccess(host));
            Game.ui.OpenGroup();
            yield return new WaitForSecondsRealtime(0.6f);
            UnityEngine.UI.Button invite = FindButton(Game.ui.group.transform, "Principal");
            Check("botão Convidar já funciona sem criar grupo antes", invite != null && invite.interactable);
            Game.ui.CloseAll();
            yield return new WaitForSecondsRealtime(0.4f);
            yield return AimAndPress(bruno);
            yield return Ask("Bruno", "convite");
            Check("Bruno vê o convite na tela", answer.Contains("te convidou"), answer);
            yield return Ask("Bruno", "aceitar");
            yield return Until(() => groups.AreAllies(host, bruno), 3f);
            Check("aceitar com a tecla põe os dois no grupo", groups.AreAllies(host, bruno) && host.groupId.Value != 0, groups.GroupName(host.groupId.Value));
            Damages("aliado: nenhum dano meu", host, bruno, false);
            Damages("aliado: nenhum dano dele", bruno, host, false);
            Damages("de fora: continua ferindo", host, carla, true);
            yield return new WaitForSecondsRealtime(0.6f);
            Check("peças antigas de Bruno viram do grupo", brunoBox.groupId.Value == host.groupId.Value && brunoBox.storage.CanAccess(host));
            yield return Ask("Bruno", "porta");
            yield return new WaitForSecondsRealtime(0.4f);
            Check("aliado abre a porta", door.door.open.Value, answer);
            yield return Ask("Bruno", "caixa");
            yield return new WaitForSecondsRealtime(0.3f);
            Check("aliado abre a caixa", box.storage.IsViewer(bruno.OwnerClientId), answer);
            yield return Ask("Bruno", "cama");
            yield return new WaitForSecondsRealtime(0.6f);
            Check("aliado não toma a cama que já tem dono", BuildingSystem.SameName(bed.bed.assignedName, host.displayName), bed.bed.assignedName + " / " + answer);
            yield return Ask("Carla", "porta");
            yield return new WaitForSecondsRealtime(0.4f);
            Check("de fora não mexe na porta", door.door.open.Value, answer);
            StructurePiece flag = Spawn("bandeira", AutoPilot4G.Ground(site + new Vector3(0f, 0f, 6f)), host);
            yield return new WaitForSecondsRealtime(0.4f);
            Vector3 near = AutoPilot4G.Ground(site + new Vector3(8f, 0f, 8f));
            Check("território do grupo: aliado constrói, de fora não", flag != null && Game.building.CanBuildAt(near, bruno) && !Game.building.CanBuildAt(near, carla));
            bool shot = DamageSystem.CanDamage(new DamageInfo(10f, box.center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, bruno.OwnerClientId, 0), box);
            Check("tiro de aliado não fere a base", !shot);
            groups.RequestRenameRpc(NetText.ToFixed32("Lobos"));
            yield return new WaitForSecondsRealtime(0.6f);
            yield return Ask("Bruno", "grupo");
            Check("nome, líder e membros chegam ao cliente", answer.Contains("Lobos") && answer.Contains("lider=Anfitriao") && answer.Contains("Anfitriao,Bruno"), answer);
            bruno.ServerTeleport(AutoPilot4G.Ground(site + new Vector3(3.4f, 0f, 0f)), 0f);
            yield return Ask("Bruno", "mapa");
            Check("cliente vê aliado no minimapa, bússola e mapa", answer.Contains("aliado=True") && answer.Contains("carla=False"), answer);
            yield return Ask("Bruno", "expulsar");
            Check("quem não é líder não remove", groups.AreAllies(host, bruno), answer);

            yield return Invite(carla);
            yield return Ask("Carla", "recusar");
            yield return new WaitForSecondsRealtime(0.5f);
            Check("recusar deixa fora", !groups.AreAllies(host, carla), answer);
            yield return new WaitForSecondsRealtime(1.2f);
            yield return Invite(carla);
            yield return Ask("Carla", "convite");
            Check("convite reaparece depois de recusar", answer.Contains("te convidou"), answer);
            yield return Ask("Carla", "aceitar");
            yield return Until(() => groups.AreAllies(host, carla), 3f);
            Check("três no mesmo grupo", groups.AreAllies(bruno, carla) && groups.AreAllies(host, carla), groups.MemberCount(host.groupId.Value).ToString());
            Damages("três aliados: Bruno não fere Carla", bruno, carla, false);
            groups.RequestKickRpc(NetText.ToFixed32("Carla"));
            yield return Until(() => !groups.AreAllies(host, carla), 3f);
            Check("líder remove do grupo", carla.groupId.Value == 0);
            Damages("removida volta a ser inimiga", carla, bruno, true);

            groups.RequestLeaveRpc();
            yield return new WaitForSecondsRealtime(0.8f);
            Check("líder sai e Bruno assume", host.groupId.Value == 0 && groups.IsLeader(bruno), groups.LeaderOf(bruno.groupId.Value));
            Check("minhas peças saem do grupo", box.groupId.Value == 0 && !BuildingSystem.IsAlly(box, bruno));
            yield return Ask("Bruno", "convidar Anfitriao");
            yield return Until(() => groups.pendingInvites.Count > 0, 3f);
            yield return new WaitForSecondsRealtime(0.3f);
            Check("Bruno convida o anfitrião", Game.ui.hud.groupHints.shownInvite.Contains("Bruno"), Game.ui.hud.groupHints.shownInvite);
            GroupKeys.Simulate(true);
            yield return Until(() => groups.AreAllies(host, bruno), 3f);
            Check("volto ao grupo", groups.AreAllies(host, bruno) && groups.IsLeader(bruno));

            yield return Ask("Bruno", "reconectar");
            yield return Until(() => Named("Bruno") == null, 10f);
            groups.CopyMembers(host.groupId.Value, names);
            Check("desconectado continua na lista do grupo", names.Contains("Bruno") && Named("Bruno") == null, string.Join(",", names));
            yield return Until(() => Named("Bruno") != null && Named("Bruno").isIdentified, 60f);
            yield return new WaitForSecondsRealtime(3f);
            bruno = Named("Bruno");
            Check("volta para o mesmo grupo ao reconectar", bruno != null && groups.AreAllies(host, bruno));
            Game.save.SaveWorld();
            yield return new WaitForSecondsRealtime(0.5f);
            yield return Finish();
        }

        readonly List<string> names = new List<string>();

        IEnumerator Invite(PlayerAgent target)
        {
            groups.RequestInviteRpc(target.OwnerClientId);
            yield return new WaitForSecondsRealtime(0.6f);
        }

        static UnityEngine.UI.Button FindButton(Transform root, string name)
        {
            foreach (UnityEngine.UI.Button button in root.GetComponentsInChildren<UnityEngine.UI.Button>(false))
            {
                if (button.name == name) return button;
            }
            return null;
        }

        public IEnumerator RunLoaded()
        {
            yield return Wait(3);
            PlayerAgent bruno = Named("Bruno");
            PlayerAgent carla = Named("Carla");
            Check("grupo salvo volta com nome e líder", bruno != null && groups.AreAllies(host, bruno) && groups.GroupName(host.groupId.Value) == "Lobos" && groups.IsLeader(bruno), groups.GroupName(host.groupId.Value) + " / " + groups.LeaderOf(host.groupId.Value));
            StructurePiece door = null;
            StructurePiece flag = null;
            StructurePiece bed = null;
            foreach (StructurePiece piece in Game.building.structures)
            {
                if (piece.door != null) door = piece;
                if (piece.flag != null) flag = piece;
                if (piece.bed != null) bed = piece;
            }
            Check("construções salvas continuam do grupo", door != null && flag != null && BuildingSystem.IsAlly(door, bruno) && !BuildingSystem.IsAlly(door, carla));
            Check("cama salva continua do dono", bed != null && BuildingSystem.SameName(bed.bed.assignedName, host.displayName));
            yield return Gather(host, bruno, carla);
            yield return new WaitForSecondsRealtime(5f);
            Damages("depois de carregar: aliados não se ferem", host, bruno, false);
            Damages("depois de carregar: Carla é inimiga", host, carla, true);
            groups.RequestCoopRpc(true);
            yield return new WaitForSecondsRealtime(1f);
            Check("co-op junta todos", host.groupId.Value != 0 && host.groupId.Value == bruno.groupId.Value && host.groupId.Value == carla.groupId.Value, groups.GroupName(host.groupId.Value));
            Damages("co-op: Carla não fere ninguém", carla, bruno, false);
            Check("co-op: Carla abre a porta de todos", BuildingSystem.IsAlly(door, carla));
            yield return Ask("Carla", "sair");
            yield return new WaitForSecondsRealtime(0.5f);
            Check("co-op: não dá para sair do grupo", carla.groupId.Value == host.groupId.Value, answer);
            yield return Ask("Carla", "mapa");
            Check("co-op: cliente vê aliados", answer.Contains("aliados=2"), answer);
            yield return Ask("Carla", "reconectar");
            yield return Until(() => Named("Carla") == null, 10f);
            yield return Until(() => Named("Carla") != null && Named("Carla").isIdentified, 60f);
            yield return new WaitForSecondsRealtime(3f);
            carla = Named("Carla");
            Check("co-op: quem entra já cai no grupo", carla != null && carla.groupId.Value == host.groupId.Value && carla.groupId.Value != 0);
            WorldSave saved = null;
            System.Action<WorldSave> capture = save => saved = save;
            Game.save.capturing += capture;
            Game.save.SaveWorld();
            Game.save.capturing -= capture;
            Check("co-op vai para o save", saved != null && saved.coop && saved.groups.Exists(group => group.coop && group.members.Count == 3));
            groups.RequestCoopRpc(false);
            yield return new WaitForSecondsRealtime(0.8f);
            Check("co-op desligado: grupo continua, mas dá para sair", !GroupManager.isCoop && groups.AreAllies(host, carla));
            yield return Ask("Carla", "sair");
            yield return new WaitForSecondsRealtime(0.8f);
            Check("co-op desligado: Carla sai", carla.groupId.Value == 0, answer);
            yield return Finish();
        }

        public IEnumerator RunLanHost()
        {
            host.vitals.godMode = true;
            yield return Until(() => Game.players.Count > 1 && AllIdentified(), 200f);
            yield return new WaitForSecondsRealtime(3f);
            Check("cliente entrou pela lista de servidores", Game.players.Count > 1);
            PlayerAgent guest = null;
            foreach (PlayerAgent player in Game.players) if (player != host) guest = player;
            if (guest != null)
            {
                site = AutoPilot4G.TestSite();
                yield return Gather(guest, host);
                guest.vitals.godMode = true;
                host.motor.Teleport(AutoPilot4G.Ground(site + new Vector3(0f, 0f, 5f)), 180f);
                Spawn("caixa_madeira", AutoPilot4G.Ground(site + new Vector3(3f, 0f, 5f)), guest);
                Spawn("cama", AutoPilot4G.Ground(site + new Vector3(-5f, 0f, 8f)), guest);
                Spawn("bandeira", AutoPilot4G.Ground(site + new Vector3(9f, 0f, 9f)), host);
                yield return new WaitForSecondsRealtime(22f);
                groups.RequestInviteRpc(guest.OwnerClientId);
                yield return Until(() => groups.AreAllies(host, guest), 30f);
                Check("convite aceito pela tela", groups.AreAllies(host, guest));
                yield return new WaitForSecondsRealtime(10f);
                host.motor.Teleport(AutoPilot4G.Ground(site + new Vector3(60f, 0f, 170f)), 0f);
                yield return Until(() => Game.players.Count < 2, 60f);
            }
            yield return Finish();
        }

        public IEnumerator RunLanAnnounce()
        {
            host.vitals.godMode = true;
            string seen = Path.Combine(AutoPilot4G.SignalFolder(pilot), "visto.txt");
            yield return Until(() => File.Exists(seen), 200f);
            Check("alguém me achou pela rede", File.Exists(seen));
            pilot.Leave();
        }

        public IEnumerator RunShots()
        {
            host.vitals.godMode = true;
            yield return new WaitForSecondsRealtime(2f);
            site = AutoPilot4G.TestSite();
            host.motor.Teleport(site, 40f);
            if (!host.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            Spawn("cama", AutoPilot4G.Ground(site + new Vector3(12f, 0f, 22f)), host);
            Spawn("bandeira", AutoPilot4G.Ground(site + new Vector3(-14f, 0f, 10f)), host);
            var items = new List<ItemStack> { Game.items.Create("bandagem", 2) };
            DeathBag.ServerSpawn(site + new Vector3(-28f, 0f, 36f), items, host.displayName);
            yield return new WaitForSecondsRealtime(2f);
            HudMinimap minimap = Game.ui.hud.minimap;
            minimap.SetMode(MinimapMode.Rotating);
            yield return new WaitForSecondsRealtime(0.3f);
            pilot.Shot("g01_minimapa_girando");
            minimap.SetMode(MinimapMode.North);
            yield return new WaitForSecondsRealtime(0.3f);
            pilot.Shot("g02_minimapa_norte");
            minimap.SetMode(MinimapMode.Off);
            yield return new WaitForSecondsRealtime(0.3f);
            Check("minimapa desliga", !minimap.isShown);
            minimap.SetMode(MinimapMode.Rotating);
            if (DebugCheats.bossSpawnHandler != null) DebugCheats.bossSpawnHandler(host);
            yield return new WaitForSecondsRealtime(4f);
            pilot.Shot("g03_minimapa_chefe");
            Game.ui.OpenMap();
            yield return new WaitForSecondsRealtime(1.2f);
            pilot.Shot("g04_mapa");
            Game.ui.CloseAll();
            yield return new WaitForSecondsRealtime(0.5f);
            Game.ui.OpenGroup();
            yield return new WaitForSecondsRealtime(0.6f);
            pilot.Shot("g05_grupo_sem_grupo");
            groups.RequestCreateGroupRpc();
            yield return new WaitForSecondsRealtime(0.8f);
            pilot.Shot("g06_grupo_criado");
            Game.ui.CloseAll();
            yield return new WaitForSecondsRealtime(0.4f);
            Game.ui.OpenInventory();
            yield return new WaitForSecondsRealtime(0.8f);
            pilot.Shot("g07_inventario");
            Game.ui.CloseAll();
            yield return new WaitForSecondsRealtime(0.4f);
            Game.ui.OpenPause();
            yield return new WaitForSecondsRealtime(0.6f);
            pilot.Shot("g08_pausa");
            Game.ui.CloseAll();
            yield return new WaitForSecondsRealtime(0.3f);
            Game.ui.OpenSettings();
            yield return new WaitForSecondsRealtime(0.6f);
            pilot.Shot("g09_configuracoes");
            Game.ui.CloseAll();
            yield return Measure(minimap);
            yield return Finish();
        }

        IEnumerator Measure(HudMinimap minimap)
        {
            int sync = QualitySettings.vSyncCount;
            int rate = Application.targetFrameRate;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            float[] averages = new float[4];
            for (int pass = 0; pass < 4; pass++)
            {
                minimap.SetMode(pass % 2 == 0 ? MinimapMode.Off : MinimapMode.Rotating);
                yield return new WaitForSecondsRealtime(0.5f);
                long memory = System.GC.GetTotalMemory(false);
                float start = Time.realtimeSinceStartup;
                int frames = 0;
                while (Time.realtimeSinceStartup - start < 3f)
                {
                    host.motor.AddRecoil(0f, 1f);
                    frames++;
                    yield return null;
                }
                averages[pass] = (Time.realtimeSinceStartup - start) * 1000f / Mathf.Max(1, frames);
                pilot.Note((pass % 2 == 0 ? "sem" : "com") + " minimapa: " + averages[pass].ToString("0.000") + " ms/quadro, " + (1000f / averages[pass]).ToString("0") + " FPS, memória " + ((System.GC.GetTotalMemory(false) - memory) / Mathf.Max(1, frames)) + " bytes/quadro");
            }
            QualitySettings.vSyncCount = sync;
            Application.targetFrameRate = rate;
        }

        IEnumerator Finish()
        {
            pilot.Note("RESULTADO grupo: " + passed + " ok, " + failed + " falhas");
            File.WriteAllText(Path.Combine(AutoPilot4G.SignalFolder(pilot), "fim.txt"), "fim");
            yield return new WaitForSecondsRealtime(4f);
            pilot.Leave();
        }
    }

    [DefaultExecutionOrder(1000)]
    public class GroupTestClient : MonoBehaviour
    {
        public bool menuTest;
        public bool probe;
        AutoPilot pilot;
        string signals;
        string address = "127.0.0.1";
        ushort port;
        bool taken;
        bool finished;
        float nextPoll;
        float nextJoin;
        readonly HashSet<string> handled = new HashSet<string>();
        readonly List<string> names = new List<string>();

        PlayerAgent local => Game.localPlayer;
        GroupManager groups => Game.groups;

        void Update()
        {
            if (pilot == null) pilot = FindAnyObjectByType<AutoPilot>();
            if (pilot == null || Game.session == null || Game.ui == null) return;
            if (!taken)
            {
                bool offscreen = SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null;
                if (offscreen && (Game.pixels == null || Game.pixels.screenCamera == null || Game.pixels.screenCamera.targetTexture == null)) return;
                taken = true;
                pilot.enabled = false;
                signals = AutoPilot4G.SignalFolder(pilot);
                string[] args = System.Environment.GetCommandLineArgs();
                port = ushort.Parse(args[System.Array.IndexOf(args, "-port") + 1]);
                if (menuTest) StartCoroutine(probe ? RunProbe() : RunMenu());
            }
            if (menuTest || finished) return;
            AudioListener.volume = 0f;
            if (Game.session.state == SessionState.Menu && Time.unscaledTime >= nextJoin)
            {
                nextJoin = Time.unscaledTime + 8f;
                Game.session.Join(address, port);
            }
            if (Time.unscaledTime < nextPoll) return;
            nextPoll = Time.unscaledTime + 0.1f;
            if (File.Exists(Path.Combine(signals, "fim.txt")) && Game.session.state == SessionState.InGame)
            {
                finished = true;
                StartCoroutine(Exit());
                return;
            }
            if (local == null || !local.isIdentified || Game.session.state != SessionState.InGame) return;
            foreach (string file in Directory.GetFiles(signals, "pedido_" + local.displayName + "_*.txt"))
            {
                if (handled.Contains(file)) continue;
                string command;
                try
                {
                    command = File.ReadAllText(file);
                }
                catch (IOException)
                {
                    continue;
                }
                if (command.Length == 0) continue;
                handled.Add(file);
                string id = Path.GetFileNameWithoutExtension(file);
                string reply = "resposta_" + id.Substring(id.LastIndexOf('_') + 1) + ".txt";
                StartCoroutine(Answer(command, Path.Combine(signals, reply)));
                return;
            }
        }

        IEnumerator Answer(string command, string reply)
        {
            string text = command;
            if (command == "convite") text = Game.ui.hud.groupHints.shownInvite;
            else if (command == "aceitar") GroupKeys.Simulate(true);
            else if (command == "recusar") GroupKeys.Simulate(false);
            else if (command == "sair") groups.RequestLeaveRpc();
            else if (command == "expulsar")
            {
                groups.RequestKickRpc(NetText.ToFixed32("Anfitriao"));
                yield return new WaitForSecondsRealtime(0.6f);
            }
            else if (command.StartsWith("convidar "))
            {
                PlayerAgent target = Game.FindPlayerByName(command.Substring(9));
                if (target != null) groups.RequestInviteRpc(target.OwnerClientId);
            }
            else if (command == "porta" || command == "caixa" || command == "cama")
            {
                text = "nada";
                foreach (StructurePiece piece in Game.building.structures)
                {
                    IInteractable use = command == "porta" ? piece.door : command == "caixa" ? piece.storage : piece.bed;
                    if (piece.ownerDisplayName != "Anfitriao" || use as Object == null) continue;
                    text = use.GetPrompt(local) + " dist=" + Vector3.Distance(local.transform.position, piece.transform.position).ToString("0.0");
                    use.Interact(local);
                }
                yield return new WaitForSecondsRealtime(0.5f);
            }
            else if (command == "grupo")
            {
                int id = local.groupId.Value;
                groups.CopyMembers(id, names);
                text = groups.GroupName(id) + " lider=" + groups.LeaderOf(id) + " membros=" + string.Join(",", names);
            }
            else if (command == "mapa")
            {
                PlayerAgent host = Game.FindPlayerByName("Anfitriao");
                PlayerAgent carla = Game.FindPlayerByName("Carla");
                int allies = 0;
                foreach (PlayerAgent player in Game.players) if (player != local && groups.AreAllies(local, player)) allies++;
                text = "aliado=" + groups.AreAllies(local, host) + " carla=" + groups.AreAllies(local, carla) + " aliados=" + allies + " cor=" + groups.ColorOf(host);
            }
            else if (command == "reconectar")
            {
                AutoPilot4G.WriteWhole(reply, text);
                yield return new WaitForSecondsRealtime(0.3f);
                nextJoin = Time.unscaledTime + 6f;
                Game.session.Leave();
                yield break;
            }
            AutoPilot4G.WriteWhole(reply, text);
        }

        IEnumerator Exit()
        {
            pilot.enabled = true;
            yield return null;
            yield return null;
            yield return null;
            pilot.Leave();
        }

        static UnityEngine.UI.Button Find(Transform root, string name)
        {
            foreach (UnityEngine.UI.Button button in root.GetComponentsInChildren<UnityEngine.UI.Button>(false))
            {
                if (button.name == name) return button;
            }
            return null;
        }

        static string Describe(LanDiscovery discovery)
        {
            string text = string.Empty;
            foreach (LanServer server in discovery.servers) text += server.info.hostName + "|" + server.info.worldName + "|" + server.address + ":" + server.info.gamePort + "|" + server.info.players + "/" + server.info.maxPlayers + "|dia " + server.info.day + "|" + server.ping + "ms|v" + server.info.version + "|compatível=" + server.compatible + " ;; ";
            return text;
        }

        IEnumerator RunProbe()
        {
            LanDiscovery discovery = Game.session.discovery;
            if (Game.session.state != SessionState.Menu) Game.session.Leave();
            while (Game.session.state != SessionState.Menu) yield return null;
            float start = Time.unscaledTime;
            while (!Seen(discovery, "Anfitriao") && Time.unscaledTime - start < 200f) yield return null;
            pilot.Note("achado nas redes reais: " + Seen(discovery, "Anfitriao") + " após " + (Time.unscaledTime - start).ToString("0.0") + " s");
            yield return new WaitForSecondsRealtime(6f);
            pilot.Note("servidores: " + Describe(discovery));
            File.WriteAllText(Path.Combine(signals, "visto.txt"), "visto");
            while (Seen(discovery, "Anfitriao") && Time.unscaledTime - start < 260f) yield return null;
            pilot.Note("sumiu da lista " + (Time.unscaledTime - start - 6f).ToString("0.0") + " s depois, sobraram " + discovery.servers.Count);
            yield return Exit();
        }

        IEnumerator RunMenu()
        {
            LanDiscovery discovery = Game.session.discovery;
            if (Game.session.state != SessionState.Menu) Game.session.Leave();
            while (Game.session.state != SessionState.Menu) yield return null;
            yield return new WaitForSecondsRealtime(0.5f);
            pilot.Note("difusão na VPN: " + LanDiscovery.BroadcastOf(System.Net.IPAddress.Parse("26.10.20.30"), System.Net.IPAddress.Parse("255.0.0.0")) + ", casa: " + LanDiscovery.BroadcastOf(System.Net.IPAddress.Parse("192.168.1.10"), System.Net.IPAddress.Parse("255.255.255.0")) + ", /20: " + LanDiscovery.BroadcastOf(System.Net.IPAddress.Parse("172.16.0.2"), System.Net.IPAddress.Parse("255.255.240.0")));
            float start = Time.unscaledTime;
            Find(Game.ui.mainMenu.transform, "Join").onClick.Invoke();
            yield return new WaitForSecondsRealtime(0.5f);
            pilot.Note("lista no início: " + discovery.servers.Count);
            pilot.Shot("l00_entrar_procurando");
            string wanted = "Anfitriao";
            while (!Seen(discovery, wanted) && Time.unscaledTime - start < 200f) yield return null;
            pilot.Note("servidor achado: " + Seen(discovery, wanted) + " após " + (Time.unscaledTime - start).ToString("0.0") + " s de menu");
            yield return new WaitForSecondsRealtime(3f);
            pilot.Note("servidores: " + Describe(discovery));
            pilot.Shot("l01_entrar_lista");
            Game.ui.mainMenu.Back();
            yield return new WaitForSecondsRealtime(1f);
            pilot.Shot("l02_menu_com_servidor");
            Find(Game.ui.mainMenu.transform, "Host").onClick.Invoke();
            yield return new WaitForSecondsRealtime(0.8f);
            pilot.Shot("l03_hospedar");
            Find(Game.ui.mainMenu.transform, "Join").onClick.Invoke();
            yield return new WaitForSecondsRealtime(1f);
            int index = -1;
            for (int i = 0; i < discovery.servers.Count; i++) if (discovery.servers[i].info.hostName == wanted) index = i;
            pilot.Note("entrando pela lista, linha " + index);
            foreach (ServerListView view in Game.ui.mainMenu.GetComponentsInChildren<ServerListView>(false)) view.Join(index);
            yield return WaitGame(60f);
            pilot.Note("entrou: " + (Game.session.state == SessionState.InGame));
            GameSettings.thirdPerson = false;
            float hintLimit = Time.unscaledTime + 10f;
            while (Game.ui.hud.groupHints.shownHint.Length == 0 && Time.unscaledTime < hintLimit) yield return null;
            yield return new WaitForSecondsRealtime(0.6f);
            pilot.Shot("l04_dica_jogador_no_servidor");
            pilot.Note("dica: " + Game.ui.hud.groupHints.shownHint);
            hintLimit = Time.unscaledTime + 10f;
            while (Game.ui.hud.groupHints.inviteTarget == null && Time.unscaledTime < hintLimit) yield return null;
            yield return new WaitForSecondsRealtime(0.4f);
            pilot.Shot("l05_mirando_jogador");
            pilot.Note("mirando: " + (Game.ui.hud.groupHints.inviteTarget != null));
            float limit = Time.unscaledTime + 40f;
            while (Game.ui.hud.groupHints.shownInvite.Length == 0 && Time.unscaledTime < limit) yield return null;
            yield return new WaitForSecondsRealtime(0.5f);
            pilot.Shot("l06_convite");
            GroupKeys.Simulate(true);
            yield return new WaitForSecondsRealtime(1.5f);
            pilot.Note("aliados: " + groups.AreAllies(local, OtherPlayer()));
            pilot.Shot("l07_aliado_perto");
            Game.ui.OpenGroup();
            yield return new WaitForSecondsRealtime(0.8f);
            pilot.Shot("l08_grupo");
            Game.ui.CloseAll();
            float waitFar = Time.unscaledTime + 25f;
            while (Game.ui.hud.minimap.edgeAllies == 0 && Time.unscaledTime < waitFar) yield return null;
            yield return new WaitForSecondsRealtime(0.8f);
            pilot.Note("aliados no minimapa: " + Game.ui.hud.minimap.visibleAllies + " na borda: " + Game.ui.hud.minimap.edgeAllies);
            pilot.Shot("l09_aliado_longe");
            Game.ui.OpenMap();
            yield return new WaitForSecondsRealtime(1.2f);
            pilot.Shot("l10_mapa");
            Game.ui.CloseAll();
            yield return Exit();
        }

        static bool Seen(LanDiscovery discovery, string hostName)
        {
            foreach (LanServer server in discovery.servers) if (server.info.hostName == hostName) return true;
            return false;
        }

        PlayerAgent OtherPlayer()
        {
            foreach (PlayerAgent player in Game.players) if (player != local) return player;
            return null;
        }

        IEnumerator WaitGame(float seconds)
        {
            float limit = Time.unscaledTime + seconds;
            while (Game.session.state != SessionState.InGame && Time.unscaledTime < limit) yield return null;
        }
    }
}
