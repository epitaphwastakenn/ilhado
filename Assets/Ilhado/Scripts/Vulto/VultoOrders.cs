using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Unity.Collections;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum VultoAction : byte { Force, Cancel, Status }

    public struct VultoReport
    {
        public VultoKind kind;
        public VultoState state;
        public string name;
        public float since;
    }

    [NoAutoStaticsCleanup]
    public partial class VultoOrders : MonoBehaviour
    {
        public const float waitSeconds = 600f;
        const string upName = "ilhado.a1";
        const string downName = "ilhado.a2";
        const string purpose = "ilhado|a1|";
        const int nonceLength = 32;
        const int ownerLength = 32;
        const int orderLength = ownerLength + 18 + VultoKey.signatureLength;
        const float answerSeconds = 5f;
        const float statusGap = 2f;
        const byte upAsk = 0;
        const byte upOrder = 1;
        const byte upReport = 2;
        const byte downNonce = 0;
        const byte downState = 1;
        const byte downForce = 2;
        const byte downDrop = 3;

        struct Request
        {
            public VultoAction action;
            public VultoKind kind;
            public ulong target;
        }

        public static Func<VultoKind, Action<VultoState>, bool> force = VultoDirector.Force;
        public static Action drop = VultoDirector.Cancel;

        static VultoOrders instance;

        readonly List<Request> requests = new List<Request>();
        Request signingRequest;
        readonly Dictionary<ulong, VultoReport> reports = new Dictionary<ulong, VultoReport>();
        readonly Dictionary<ulong, float> sending = new Dictionary<ulong, float>();
        NetworkManager manager;
        CustomMessagingManager messages;
        Task<byte[]> signing;
        ulong signingCounter;
        bool asked;
        float askedAt;
        float statusAt = float.NegativeInfinity;
        ulong counter;
        int currentId;

        public static event Action changed;

        public static IReadOnlyDictionary<ulong, VultoReport> all => instance.reports;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            instance = null;
            changed = null;
            force = VultoDirector.Force;
            drop = VultoDirector.Cancel;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (instance != null) return;
            var host = new GameObject("Pedidos") { hideFlags = HideFlags.HideInHierarchy };
            DontDestroyOnLoad(host);
            instance = host.AddComponent<VultoOrders>();
        }

        public static void Ask(VultoAction action, VultoKind kind = VultoKind.Any, ulong target = 0)
        {
            if (instance == null || instance.messages == null || !VultoKey.present || !VultoKey.unlocked) return;
            instance.Queue(new Request { action = action, kind = kind, target = target });
        }

        public static bool IsSending(ulong target) => instance != null && instance.sending.TryGetValue(target, out float until) && Time.realtimeSinceStartup < until;

        void Update()
        {
            NetworkManager current = NetworkManager.Singleton;
            CustomMessagingManager wanted = Usable(current);
            if (wanted != messages)
            {
                Detach();
                if (wanted != null) Attach(current, wanted);
            }
            if (messages == null) return;
            if (manager.IsServer) ServerTick();
            Advance();
        }

        void OnDestroy()
        {
            Detach();
            if (instance == this) instance = null;
        }

        void Attach(NetworkManager current, CustomMessagingManager wanted)
        {
            manager = current;
            messages = wanted;
            messages.RegisterNamedMessageHandler(downName, OnDown);
            if (!manager.IsServer) return;
            messages.RegisterNamedMessageHandler(upName, OnUp);
            manager.OnClientDisconnectCallback += ServerLeft;
        }

        void Detach()
        {
            if (messages == null) return;
            messages.UnregisterNamedMessageHandler(downName);
            messages.UnregisterNamedMessageHandler(upName);
            if (manager != null) manager.OnClientDisconnectCallback -= ServerLeft;
            messages = null;
            manager = null;
            requests.Clear();
            reports.Clear();
            sending.Clear();
            gates.Clear();
            orders.Clear();
            signing = null;
            asked = false;
            statusAt = float.NegativeInfinity;
            DropCurrent();
            changed?.Invoke();
        }

        void Queue(Request request)
        {
            float now = Time.realtimeSinceStartup;
            if (request.action == VultoAction.Status)
            {
                if (now - statusAt < statusGap) return;
                statusAt = now;
            }
            else
            {
                requests.RemoveAll(other => other.action != VultoAction.Status && other.target == request.target);
                sending[request.target] = now + answerSeconds;
            }
            requests.Add(request);
            changed?.Invoke();
        }

        void Advance()
        {
            float now = Time.realtimeSinceStartup;
            if (signing != null)
            {
                if (!signing.IsCompleted) return;
                byte[] signature = signing.Status == TaskStatus.RanToCompletion ? signing.Result : null;
                signing = null;
                asked = false;
                if (signature != null && signature.Length == VultoKey.signatureLength) SendOrder(signingRequest, signingCounter, signature);
                return;
            }
            if (requests.Count == 0) return;
            if (asked && now - askedAt < answerSeconds) return;
            if (asked)
            {
                asked = false;
                requests.RemoveAt(0);
                return;
            }
            asked = true;
            askedAt = now;
            using (var writer = new FastBufferWriter(1, Allocator.Temp))
            {
                writer.WriteValueSafe(upAsk);
                SendUp(writer);
            }
        }

        void Sign(byte[] nonce)
        {
            if (!asked || signing != null || requests.Count == 0) return;
            Request request = requests[0];
            requests.RemoveAt(0);
            signingRequest = request;
            signingCounter = ++counter;
            byte[] payload = Payload(nonce, manager.LocalClientId, Owner(), signingCounter, request.action, request.kind, request.target);
            signing = Task.Run(() => VultoKey.Sign(payload));
        }

        void SendOrder(Request request, ulong number, byte[] signature)
        {
            using (var writer = new FastBufferWriter(1 + orderLength, Allocator.Temp))
            {
                writer.WriteValueSafe(upOrder);
                writer.WriteBytesSafe(Owner(), ownerLength);
                writer.WriteValueSafe(number);
                writer.WriteValueSafe((byte)request.action);
                writer.WriteValueSafe((byte)request.kind);
                writer.WriteValueSafe(request.target);
                writer.WriteBytesSafe(signature, VultoKey.signatureLength);
                SendUp(writer);
            }
        }

        static byte[] Owner() => Convert.FromBase64String(PlayerIdentity.TokenFor(purpose));

        static byte[] Payload(byte[] nonce, ulong client, byte[] owner, ulong number, VultoAction action, VultoKind kind, ulong target)
        {
            using (var stream = new MemoryStream())
            using (var writer = new BinaryWriter(stream))
            {
                writer.Write(Encoding.ASCII.GetBytes(purpose));
                writer.Write(nonce);
                writer.Write(client);
                writer.Write(owner);
                writer.Write(number);
                writer.Write((byte)action);
                writer.Write((byte)kind);
                writer.Write(target);
                writer.Flush();
                return stream.ToArray();
            }
        }

        static CustomMessagingManager Usable(NetworkManager current) => current != null && current.IsListening && !current.ShutdownInProgress && (current.IsServer || current.IsConnectedClient) ? current.CustomMessagingManager : null;

        bool CanSend() => messages != null && Usable(manager) == messages;

        void SendUp(FastBufferWriter writer)
        {
            if (CanSend()) messages.SendNamedMessage(upName, NetworkManager.ServerClientId, writer);
        }

        static bool Has(FastBufferReader reader, int bytes) => reader.Length - reader.Position >= bytes;

        void OnDown(ulong sender, FastBufferReader reader)
        {
            if (sender != NetworkManager.ServerClientId || !Has(reader, 1)) return;
            reader.ReadValueSafe(out byte kind);
            switch (kind)
            {
                case downNonce:
                    if (!Has(reader, nonceLength)) return;
                    var nonce = new byte[nonceLength];
                    reader.ReadBytesSafe(ref nonce, nonceLength);
                    Sign(nonce);
                    break;
                case downState:
                    if (!Has(reader, 14)) return;
                    reader.ReadValueSafe(out ulong target);
                    reader.ReadValueSafe(out byte wanted);
                    reader.ReadValueSafe(out byte state);
                    reader.ReadValueSafe(out float age);
                    Learn(target, (VultoKind)wanted, (VultoState)state, age);
                    break;
                case downForce:
                    if (!Has(reader, 5)) return;
                    reader.ReadValueSafe(out int id);
                    reader.ReadValueSafe(out byte forced);
                    Begin(id, (VultoKind)forced);
                    break;
                case downDrop:
                    if (!Has(reader, 4)) return;
                    reader.ReadValueSafe(out int dropped);
                    if (dropped == currentId) DropCurrent();
                    break;
            }
        }

        void Learn(ulong target, VultoKind kind, VultoState state, float age)
        {
            sending.Remove(target);
            if (state == VultoState.None) reports.Remove(target);
            else
            {
                PlayerAgent player = Game.FindPlayer(target);
                string name = player != null ? player.displayName : reports.TryGetValue(target, out VultoReport before) ? before.name : string.Empty;
                reports[target] = new VultoReport { kind = kind, state = state, name = name, since = Time.realtimeSinceStartup - age };
            }
            changed?.Invoke();
        }

        void Begin(int id, VultoKind kind)
        {
            DropCurrent();
            currentId = id;
            if (!force(kind, state => Report(id, state))) Report(id, VultoState.GaveUp);
        }

        void DropCurrent()
        {
            if (currentId == 0) return;
            currentId = 0;
            drop();
        }

        void Report(int id, VultoState state)
        {
            if (id != currentId || messages == null || state != VultoState.Happened && state != VultoState.GaveUp) return;
            currentId = 0;
            using (var writer = new FastBufferWriter(6, Allocator.Temp))
            {
                writer.WriteValueSafe(upReport);
                writer.WriteValueSafe(id);
                writer.WriteValueSafe((byte)state);
                SendUp(writer);
            }
        }
    }
}
