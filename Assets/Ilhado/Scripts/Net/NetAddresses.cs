using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class NetAddresses
    {
        const float cacheSeconds = 10f;

        static string[] cached;
        static float cachedAt;

        public static string[] Local()
        {
            float now = Time.realtimeSinceStartup;
            if (cached != null && now - cachedAt < cacheSeconds) return cached;
            cached = Collect();
            cachedAt = now;
            return cached;
        }

        public static bool IsFree(ushort port, bool loopback)
        {
            try
            {
                using (var probe = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp)) probe.Bind(new IPEndPoint(loopback ? IPAddress.Loopback : IPAddress.Any, port));
                return true;
            }
            catch (SocketException)
            {
                return false;
            }
        }

        public static bool IsGameVpn(string address) => address != null && address.StartsWith("26.", StringComparison.Ordinal);

        public static bool IsOtherVpn(string address) => address != null && address.StartsWith("25.", StringComparison.Ordinal);

        public static int Rank(string address)
        {
            if (IsGameVpn(address)) return 0;
            if (IsOtherVpn(address)) return 1;
            if (IsPrivate(address)) return 2;
            return 3;
        }

        static bool IsPrivate(string address)
        {
            if (address == null) return false;
            if (address.StartsWith("192.168.", StringComparison.Ordinal) || address.StartsWith("10.", StringComparison.Ordinal)) return true;
            if (!address.StartsWith("172.", StringComparison.Ordinal)) return false;
            int end = address.IndexOf('.', 4);
            if (end < 0 || !int.TryParse(address.Substring(4, end - 4), out int second)) return false;
            return second >= 16 && second <= 31;
        }

        static string[] Collect()
        {
            var found = new List<string>();
            try
            {
                foreach (NetworkInterface adapter in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (adapter.OperationalStatus != OperationalStatus.Up || adapter.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                    foreach (UnicastIPAddressInformation information in adapter.GetIPProperties().UnicastAddresses) Add(found, information.Address);
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Sessão] Não deu para listar as interfaces de rede: " + exception.Message);
            }
            if (found.Count == 0)
            {
                try
                {
                    foreach (IPAddress address in Dns.GetHostAddresses(Dns.GetHostName())) Add(found, address);
                }
                catch (Exception exception)
                {
                    Debug.LogWarning("[Sessão] Não deu para descobrir o IP local: " + exception.Message);
                }
            }
            found.Sort(Compare);
            if (found.Count == 0) found.Add("127.0.0.1");
            return found.ToArray();
        }

        static void Add(List<string> found, IPAddress address)
        {
            if (address == null || address.AddressFamily != AddressFamily.InterNetwork || IPAddress.IsLoopback(address)) return;
            string text = address.ToString();
            if (text.StartsWith("169.254.", StringComparison.Ordinal) || text == "0.0.0.0" || found.Contains(text)) return;
            found.Add(text);
        }

        static int Compare(string a, string b)
        {
            int rank = Rank(a).CompareTo(Rank(b));
            return rank != 0 ? rank : string.CompareOrdinal(a, b);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            cached = null;
            cachedAt = 0f;
        }
    }
}
