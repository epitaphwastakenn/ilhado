using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class AdminSystem : NetworkBehaviour
    {
        public const ulong everyone = ulong.MaxValue;
        public const string materialsId = "kit_materiais";
        public const int maxItems = 1000;
        public const int maxCreatures = 20;
        public const int maxBosses = 6;
        const int maxPerSecond = 12;
        const float goodbyeSeconds = 3f;

        [NonSerialized] public NetworkVariable<bool> infiniteAmmo = new NetworkVariable<bool>(false);
        [NonSerialized] public NetworkList<AdminEntry> entries = new NetworkList<AdminEntry>();

        readonly Dictionary<ulong, float> goodbyes = new Dictionary<ulong, float>();
        readonly List<ulong> gone = new List<ulong>();
        readonly List<PlayerAgent> targets = new List<PlayerAgent>();
        readonly Dictionary<ulong, Queue<float>> requests = new Dictionary<ulong, Queue<float>>();

        public static AdminSystem instance { get; private set; }
        public static event Action changed;

        public static bool endlessAmmo => instance != null && instance.IsSpawned && instance.infiniteAmmo.Value;
        public static bool localAdmin => IsAdmin(Game.localPlayer);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            instance = null;
            changed = null;
        }

        public override void OnNetworkSpawn()
        {
            instance = this;
            entries.OnListChanged += OnEntriesChanged;
            infiniteAmmo.OnValueChanged += OnAmmoChanged;
            if (IsServer) NetworkManager.OnClientDisconnectCallback += OnClientLeft;
        }

        public override void OnNetworkDespawn()
        {
            entries.OnListChanged -= OnEntriesChanged;
            infiniteAmmo.OnValueChanged -= OnAmmoChanged;
            if (IsServer && NetworkManager != null) NetworkManager.OnClientDisconnectCallback -= OnClientLeft;
            if (instance == this) instance = null;
            requests.Clear();
            goodbyes.Clear();
            changed?.Invoke();
        }

        void OnEntriesChanged(NetworkListEvent<AdminEntry> change) => changed?.Invoke();

        void OnAmmoChanged(bool before, bool now) => changed?.Invoke();

        void OnClientLeft(ulong client)
        {
            requests.Remove(client);
            goodbyes[client] = Time.unscaledTime + goodbyeSeconds;
        }

        void Update()
        {
            if (!IsSpawned || !IsServer || goodbyes.Count == 0) return;
            gone.Clear();
            foreach (KeyValuePair<ulong, float> pair in goodbyes) if (Time.unscaledTime >= pair.Value) gone.Add(pair.Key);
            foreach (ulong client in gone)
            {
                goodbyes.Remove(client);
                int index = IndexOf(client);
                if (index >= 0) entries.RemoveAt(index);
            }
        }

        public static bool IsAdmin(PlayerAgent player)
        {
            if (player == null || !player.IsSpawned) return false;
            return player.OwnerClientId == NetworkManager.ServerClientId || Has(player, AdminMark.Admin);
        }

        public static bool Has(PlayerAgent player, AdminMark mark)
        {
            if (player == null || instance == null || !instance.IsSpawned) return false;
            int index = instance.IndexOf(player.OwnerClientId);
            return index >= 0 && (instance.entries[index].marks & mark) != 0;
        }

        int IndexOf(ulong client)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].client == client) return i;
            }
            return -1;
        }

        void Mark(PlayerAgent player, AdminMark mark, bool on)
        {
            int index = IndexOf(player.OwnerClientId);
            AdminMark before = index >= 0 ? entries[index].marks : AdminMark.None;
            AdminMark after = on ? before | mark : before & ~mark;
            if (after == before) return;
            var entry = new AdminEntry { client = player.OwnerClientId, marks = after };
            if (index < 0) entries.Add(entry);
            else if (after == AdminMark.None) entries.RemoveAt(index);
            else entries[index] = entry;
        }

        public void ServerRestoreAdmin(PlayerAgent player)
        {
            if (!IsServer || player == null || IsAdmin(player)) return;
            Mark(player, AdminMark.Admin, true);
            if (Game.chat == null) return;
            Game.chat.ServerAnnounce("[Admin] " + player.displayName + " entrou e continua sendo admin.");
            Game.chat.ServerNotify(player.OwnerClientId, "Você é admin neste mundo. F1 abre o painel.", UiTheme.accent);
        }

        public static void Ask(AdminAction action, string id = "", int amount = 1, ulong target = everyone)
        {
            if (instance == null || !instance.IsSpawned) return;
            instance.AskRpc(action, NetText.ToFixed64(id ?? string.Empty), amount, target);
        }

        [Rpc(SendTo.Server)]
        void AskRpc(AdminAction action, FixedString64Bytes id, int amount, ulong target, RpcParams rpcParams = default)
        {
            ulong sender = rpcParams.Receive.SenderClientId;
            PlayerAgent actor = Game.FindPlayer(sender);
            if (actor == null) return;
            if (!requests.TryGetValue(sender, out Queue<float> recent)) requests[sender] = recent = new Queue<float>();
            while (recent.Count > 0 && Time.unscaledTime - recent.Peek() > 1f) recent.Dequeue();
            if (recent.Count >= maxPerSecond)
            {
                Refuse(actor, "Calma! São pedidos demais de uma vez.");
                return;
            }
            recent.Enqueue(Time.unscaledTime);
            ServerRun(actor, action, id.ToString(), amount, target);
        }

        public bool ServerRun(PlayerAgent actor, AdminAction action, string id, int amount, ulong target)
        {
            if (!IsServer || !IsSpawned || actor == null) return false;
            if (!IsAdmin(actor))
            {
                Refuse(actor, "Só admins podem fazer isso.");
                return false;
            }
            string done;
            try
            {
                done = Perform(actor, action, id, amount, target, out string problem);
                if (done == null)
                {
                    Refuse(actor, problem ?? "Não deu para fazer isso agora.");
                    return false;
                }
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Refuse(actor, "Algo deu errado com essa ação.");
                return false;
            }
            if (Game.chat != null) Game.chat.ServerAnnounce("[Admin] " + actor.displayName + " " + done);
            return true;
        }

        static void Refuse(PlayerAgent actor, string text)
        {
            if (Game.chat != null) Game.chat.ServerNotify(actor.OwnerClientId, text, UiTheme.bad);
        }
    }
}
