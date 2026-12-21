using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading;
using UnityEngine;

namespace Ilhado
{
    public class LanServer
    {
        public LanServerInfo info;
        public string address;
        public int ping = -1;
        public bool compatible;
        public bool full => info.maxPlayers > 0 && info.players >= info.maxPlayers;
    }

    public class LanDiscovery : MonoBehaviour
    {
        public const int defaultQueryPort = GameSettings.defaultPort + 1;
        const int testPortOffset = 10000;
        const int queryIntervalMs = 2000;
        const int beaconIntervalMs = 2000;
        const int interfaceIntervalMs = 8000;
        const int expireMs = 7000;
        const int selectMicroseconds = 100000;
        const int maxServers = 48;
        const int maxRepliesPerSecond = 60;
        const int ignoreResetsCode = -1744830452;

        enum Mode
        {
            Off,
            Browse,
            Host
        }

        class Entry
        {
            public LanServerInfo info;
            public IPAddress address;
            public int rank;
            public int ping = -1;
            public long seen;
        }

        class Link
        {
            public Mode mode;
            public bool loopback;
            public int queryPort;
            public int beaconPort;
            public volatile bool stopping;
            public volatile bool refresh;
            public volatile int version;
            public Thread thread;
            public IPAddress[] knownTargets = new IPAddress[0];
            public LanServerInfo info;
            public bool hasInfo;
            public readonly object gate = new object();
            public readonly Dictionary<uint, Entry> entries = new Dictionary<uint, Entry>();
        }

        struct Adapter
        {
            public IPAddress address;
            public IPAddress broadcast;
        }

        readonly List<LanServer> visible = new List<LanServer>();
        SessionManager owner;
        Link link;
        Mode mode;
        uint serverId;
        int shownVersion = -1;
        int forcedPort;
        bool loopbackOnly;
        float nextInfo;
        float searchSince;

        public IReadOnlyList<LanServer> servers => visible;
        public int version { get; private set; }
        public bool browsing => mode == Mode.Browse;
        public float searchSeconds => browsing ? Time.unscaledTime - searchSince : 0f;

        void Awake()
        {
            owner = GetComponent<SessionManager>();
            string[] args = Environment.GetCommandLineArgs();
            bool automated = Array.IndexOf(args, "-autopilot") >= 0;
            loopbackOnly = Array.IndexOf(args, "-lan") < 0 && (automated || Array.IndexOf(args, "-loopback") >= 0);
            if (TryNumber(args, "-discoveryPort", out int explicitPort)) forcedPort = explicitPort;
            else if (automated && TryNumber(args, "-port", out int gamePort)) forcedPort = gamePort + testPortOffset;
            if (forcedPort < 1024 || forcedPort > 65534) forcedPort = 0;
        }

        void OnDisable()
        {
            Switch(Mode.Off);
        }

        void OnApplicationQuit()
        {
            Switch(Mode.Off);
            enabled = false;
        }

        void Update()
        {
            Switch(DesiredMode());
            if (link == null) return;
            if (mode == Mode.Host) PublishInfo();
            else CollectServers();
        }

        public void Refresh()
        {
            searchSince = Time.unscaledTime;
            if (link != null) link.refresh = true;
        }

        Mode DesiredMode()
        {
            if (owner == null) return Mode.Off;
            if (owner.state == SessionState.Menu) return Mode.Browse;
            return owner.state == SessionState.InGame && owner.isHosting ? Mode.Host : Mode.Off;
        }

        void Switch(Mode next)
        {
            if (next == mode) return;
            Stop();
            mode = next;
            visible.Clear();
            shownVersion = -1;
            version++;
            if (next == Mode.Off) return;
            searchSince = Time.unscaledTime;
            nextInfo = 0f;
            int queryPort = forcedPort > 0 ? forcedPort : defaultQueryPort;
            var created = new Link { mode = next, loopback = loopbackOnly, queryPort = queryPort, beaconPort = queryPort + 1 };
            link = created;
            if (next == Mode.Browse)
            {
                created.knownTargets = KnownAddresses();
            }
            else
            {
                serverId = (uint)Guid.NewGuid().GetHashCode() | 1u;
                PublishInfo();
            }
            created.thread = new Thread(() => Work(created)) { IsBackground = true, Name = "Ilhado LAN" };
            created.thread.Start();
        }

        void Stop()
        {
            if (link == null) return;
            Link closing = link;
            link = null;
            closing.stopping = true;
            if (closing.thread != null && closing.thread.IsAlive) closing.thread.Join(400);
        }

        void PublishInfo()
        {
            if (Time.unscaledTime < nextInfo) return;
            nextInfo = Time.unscaledTime + 0.5f;
            WorldState world = Game.world;
            if (world == null || !world.IsSpawned) return;
            string hostName = Game.localPlayer != null ? Game.localPlayer.displayName : NetText.CleanPlayerName(GameSettings.playerName);
            var info = new LanServerInfo
            {
                serverId = serverId,
                gamePort = owner.port,
                players = (byte)Mathf.Clamp(Game.players.Count, 1, 255),
                maxPlayers = (byte)Mathf.Clamp(owner.maxPlayers, 1, 255),
                mapIndex = (byte)Mathf.Clamp(world.mapIndex.Value, 0, 255),
                day = (ushort)Mathf.Clamp(world.day.Value, 1, 65535),
                pvp = world.pvp.Value,
                coop = world.coop.Value,
                version = SessionManager.versionText,
                worldName = world.worldNameText,
                hostName = hostName
            };
            lock (link.gate)
            {
                link.info = info;
                link.hasInfo = true;
            }
        }

        void CollectServers()
        {
            if (link.version == shownVersion) return;
            visible.Clear();
            lock (link.gate)
            {
                shownVersion = link.version;
                foreach (Entry entry in link.entries.Values) visible.Add(new LanServer { info = entry.info, address = entry.address.ToString(), ping = entry.ping, compatible = entry.info.version == SessionManager.versionText });
            }
            visible.Sort(CompareServers);
            version++;
        }

        static int CompareServers(LanServer a, LanServer b)
        {
            if (a.compatible != b.compatible) return a.compatible ? -1 : 1;
            int name = string.Compare(a.info.hostName, b.info.hostName, StringComparison.OrdinalIgnoreCase);
            return name != 0 ? name : a.info.serverId.CompareTo(b.info.serverId);
        }

        static IPAddress[] KnownAddresses()
        {
            var found = new List<IPAddress>();
            foreach (string text in RecentServers.List()) AddKnown(found, text);
            if (GameSettings.lastAddress != RecentServers.placeholderAddress) AddKnown(found, GameSettings.lastAddress);
            return found.ToArray();
        }

        static void AddKnown(List<IPAddress> found, string text)
        {
            if (!IPAddress.TryParse(text, out IPAddress address) || address.AddressFamily != AddressFamily.InterNetwork || IPAddress.IsLoopback(address) || found.Contains(address)) return;
            found.Add(address);
        }

        static bool TryNumber(string[] args, string key, out int value)
        {
            value = 0;
            int index = Array.IndexOf(args, key);
            return index >= 0 && index + 1 < args.Length && int.TryParse(args[index + 1], out value);
        }

        static long NowMs() => Stopwatch.GetTimestamp() * 1000L / Stopwatch.Frequency;

        static void Work(Link link)
        {
            try
            {
                if (link.mode == Mode.Host) RunHost(link);
                else RunBrowser(link);
            }
            catch (Exception exception)
            {
                UnityEngine.Debug.LogWarning("[Rede] A busca de servidores parou: " + exception.Message);
            }
        }

        static void RunHost(Link link)
        {
            var input = new byte[LanPacket.maxSize * 2];
            var output = new byte[LanPacket.maxSize * 2];
            var senders = new Dictionary<IPAddress, Socket>();
            var ready = new List<Socket>();
            var adapters = new List<Adapter>();
            Socket listener = null;
            long nextInterfaces = 0L;
            long nextBeacon = 0L;
            long window = 0L;
            int replies = 0;
            try
            {
                while (!link.stopping)
                {
                    long now = NowMs();
                    if (now >= nextInterfaces)
                    {
                        nextInterfaces = now + interfaceIntervalMs;
                        if (listener == null) listener = Bind(link.loopback ? IPAddress.Loopback : IPAddress.Any, link.queryPort, true);
                        CollectAdapters(link, adapters);
                        SyncSockets(senders, adapters);
                    }
                    if (now >= nextBeacon)
                    {
                        nextBeacon = now + beaconIntervalMs;
                        if (TryInfo(link, out LanServerInfo info)) Broadcast(senders, adapters, link.beaconPort, output, LanPacket.WriteInfo(output, LanPacketKind.Beacon, 0L, info));
                    }
                    if (listener == null)
                    {
                        Thread.Sleep(100);
                        continue;
                    }
                    ready.Clear();
                    ready.Add(listener);
                    Socket.Select(ready, null, null, selectMicroseconds);
                    if (ready.Count == 0) continue;
                    EndPoint from = new IPEndPoint(IPAddress.Any, 0);
                    int length = Receive(listener, input, ref from);
                    if (!LanPacket.TryReadHeader(input, length, out LanPacketKind kind, out long stamp) || kind != LanPacketKind.Query) continue;
                    now = NowMs();
                    if (now - window >= 1000L)
                    {
                        window = now;
                        replies = 0;
                    }
                    replies++;
                    if (replies > maxRepliesPerSecond || !TryInfo(link, out LanServerInfo current)) continue;
                    Send(listener, output, LanPacket.WriteInfo(output, LanPacketKind.Reply, stamp, current), from);
                }
                if (TryInfo(link, out LanServerInfo last)) Broadcast(senders, adapters, link.beaconPort, output, LanPacket.WriteGoodbye(output, last.serverId));
            }
            finally
            {
                CloseSocket(listener);
                foreach (Socket socket in senders.Values) CloseSocket(socket);
            }
        }

        static void RunBrowser(Link link)
        {
            var input = new byte[LanPacket.maxSize * 2];
            var output = new byte[LanPacket.maxSize * 2];
            var senders = new Dictionary<IPAddress, Socket>();
            var ready = new List<Socket>();
            var adapters = new List<Adapter>();
            Socket direct = Bind(link.loopback ? IPAddress.Loopback : IPAddress.Any, 0, false);
            Socket beacons = Bind(link.loopback ? IPAddress.Loopback : IPAddress.Any, link.beaconPort, true);
            var sameMachine = new IPEndPoint(IPAddress.Loopback, link.queryPort);
            var known = new IPEndPoint[link.knownTargets.Length];
            for (int i = 0; i < known.Length; i++) known[i] = new IPEndPoint(link.knownTargets[i], link.queryPort);
            long nextInterfaces = 0L;
            long nextQuery = 0L;
            try
            {
                while (!link.stopping)
                {
                    long now = NowMs();
                    if (link.refresh)
                    {
                        link.refresh = false;
                        nextInterfaces = 0L;
                        nextQuery = 0L;
                    }
                    if (now >= nextInterfaces)
                    {
                        nextInterfaces = now + interfaceIntervalMs;
                        CollectAdapters(link, adapters);
                        SyncSockets(senders, adapters);
                    }
                    if (now >= nextQuery)
                    {
                        nextQuery = now + queryIntervalMs;
                        int length = LanPacket.WriteQuery(output, Stopwatch.GetTimestamp());
                        Broadcast(senders, adapters, link.queryPort, output, length);
                        if (!link.loopback)
                        {
                            Send(direct, output, length, sameMachine);
                            for (int i = 0; i < known.Length; i++) Send(direct, output, length, known[i]);
                        }
                        Expire(link, now);
                    }
                    ready.Clear();
                    if (direct != null) ready.Add(direct);
                    if (beacons != null) ready.Add(beacons);
                    foreach (Socket socket in senders.Values) ready.Add(socket);
                    if (ready.Count == 0)
                    {
                        Thread.Sleep(100);
                        continue;
                    }
                    Socket.Select(ready, null, null, selectMicroseconds);
                    for (int i = 0; i < ready.Count; i++)
                    {
                        EndPoint from = new IPEndPoint(IPAddress.Any, 0);
                        int length = Receive(ready[i], input, ref from);
                        if (length > 0) Absorb(link, input, length, ((IPEndPoint)from).Address);
                    }
                }
            }
            finally
            {
                CloseSocket(direct);
                CloseSocket(beacons);
                foreach (Socket socket in senders.Values) CloseSocket(socket);
            }
        }

        static bool TryInfo(Link link, out LanServerInfo info)
        {
            lock (link.gate)
            {
                info = link.info;
                return link.hasInfo;
            }
        }

        static void Absorb(Link link, byte[] input, int length, IPAddress sender)
        {
            if (!LanPacket.TryReadHeader(input, length, out LanPacketKind kind, out long stamp) || kind == LanPacketKind.Query) return;
            if (kind == LanPacketKind.Goodbye)
            {
                if (!LanPacket.TryReadServerId(input, length, out uint closing)) return;
                lock (link.gate)
                {
                    if (!link.entries.TryGetValue(closing, out Entry gone) || !gone.address.Equals(sender)) return;
                    link.entries.Remove(closing);
                    link.version++;
                }
                return;
            }
            if (!LanPacket.TryReadInfo(input, length, out LanServerInfo info)) return;
            long now = NowMs();
            int ping = -1;
            if (kind == LanPacketKind.Reply)
            {
                long elapsed = (Stopwatch.GetTimestamp() - stamp) * 1000L / Stopwatch.Frequency;
                if (elapsed < 0L || elapsed > expireMs) return;
                ping = (int)elapsed;
            }
            int rank = IPAddress.IsLoopback(sender) ? 9 : NetAddresses.Rank(sender.ToString());
            lock (link.gate)
            {
                if (!link.entries.TryGetValue(info.serverId, out Entry entry))
                {
                    if (link.entries.Count >= maxServers) return;
                    entry = new Entry { address = sender, rank = rank };
                    link.entries.Add(info.serverId, entry);
                }
                if (!entry.address.Equals(sender))
                {
                    bool alive = now - entry.seen < queryIntervalMs * 2;
                    if (alive && rank >= entry.rank) return;
                    entry.address = sender;
                    entry.rank = rank;
                    entry.ping = -1;
                }
                entry.info = info;
                entry.seen = now;
                if (ping >= 0) entry.ping = entry.ping < 0 ? ping : (entry.ping * 2 + ping) / 3;
                link.version++;
            }
        }

        static void Expire(Link link, long now)
        {
            lock (link.gate)
            {
                List<uint> stale = null;
                foreach (KeyValuePair<uint, Entry> pair in link.entries)
                {
                    if (now - pair.Value.seen <= expireMs) continue;
                    if (stale == null) stale = new List<uint>();
                    stale.Add(pair.Key);
                }
                if (stale == null) return;
                foreach (uint id in stale) link.entries.Remove(id);
                link.version++;
            }
        }

        static void CollectAdapters(Link link, List<Adapter> adapters)
        {
            adapters.Clear();
            if (link.loopback)
            {
                adapters.Add(new Adapter { address = IPAddress.Loopback, broadcast = IPAddress.Loopback });
                return;
            }
            try
            {
                foreach (NetworkInterface network in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (network.OperationalStatus != OperationalStatus.Up || network.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                    foreach (UnicastIPAddressInformation unicast in network.GetIPProperties().UnicastAddresses)
                    {
                        IPAddress address = unicast.Address;
                        if (address.AddressFamily != AddressFamily.InterNetwork || IPAddress.IsLoopback(address)) continue;
                        byte[] bytes = address.GetAddressBytes();
                        if (bytes[0] == 169 && bytes[1] == 254) continue;
                        adapters.Add(new Adapter { address = address, broadcast = BroadcastOf(address, unicast.IPv4Mask) });
                    }
                }
            }
            catch (NetworkInformationException)
            {
            }
        }

        public static IPAddress BroadcastOf(IPAddress address, IPAddress mask)
        {
            byte[] bytes = address.GetAddressBytes();
            byte[] bits = mask != null ? mask.GetAddressBytes() : null;
            if (bytes[0] == 26 || bytes[0] == 25) bits = new byte[] { 255, 0, 0, 0 };
            else if (bits == null || bits.Length != 4 || bits[0] == 0) bits = new byte[] { 255, 255, 255, 0 };
            for (int i = 0; i < 4; i++) bytes[i] = (byte)(bytes[i] | ~bits[i]);
            return new IPAddress(bytes);
        }

        static void SyncSockets(Dictionary<IPAddress, Socket> sockets, List<Adapter> adapters)
        {
            var stale = new List<IPAddress>();
            foreach (IPAddress address in sockets.Keys)
            {
                if (!adapters.Exists(adapter => adapter.address.Equals(address))) stale.Add(address);
            }
            foreach (IPAddress address in stale)
            {
                CloseSocket(sockets[address]);
                sockets.Remove(address);
            }
            foreach (Adapter adapter in adapters)
            {
                if (sockets.ContainsKey(adapter.address)) continue;
                Socket socket = Bind(adapter.address, 0, false);
                if (socket != null) sockets.Add(adapter.address, socket);
            }
        }

        static void Broadcast(Dictionary<IPAddress, Socket> sockets, List<Adapter> adapters, int port, byte[] data, int length)
        {
            foreach (Adapter adapter in adapters)
            {
                if (!sockets.TryGetValue(adapter.address, out Socket socket)) continue;
                Send(socket, data, length, new IPEndPoint(adapter.broadcast, port));
                if (!IPAddress.IsLoopback(adapter.address)) Send(socket, data, length, new IPEndPoint(IPAddress.Broadcast, port));
            }
        }

        static Socket Bind(IPAddress address, int port, bool shared)
        {
            Socket socket = null;
            try
            {
                socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
                socket.Blocking = false;
                socket.EnableBroadcast = true;
                if (shared) socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                IgnoreResets(socket);
                socket.Bind(new IPEndPoint(address, port));
                return socket;
            }
            catch (SocketException)
            {
                CloseSocket(socket);
                return null;
            }
        }

        static void IgnoreResets(Socket socket)
        {
            try
            {
                socket.IOControl(ignoreResetsCode, new byte[4], null);
            }
            catch (Exception)
            {
            }
        }

        static void Send(Socket socket, byte[] data, int length, EndPoint target)
        {
            if (socket == null) return;
            try
            {
                socket.SendTo(data, 0, length, SocketFlags.None, target);
            }
            catch (SocketException)
            {
            }
        }

        static int Receive(Socket socket, byte[] input, ref EndPoint from)
        {
            try
            {
                return socket.ReceiveFrom(input, 0, input.Length, SocketFlags.None, ref from);
            }
            catch (SocketException)
            {
                return 0;
            }
        }

        static void CloseSocket(Socket socket)
        {
            if (socket == null) return;
            try
            {
                socket.Close();
            }
            catch (SocketException)
            {
            }
        }
    }
}
