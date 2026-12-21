using System;
using System.Text;

namespace Ilhado
{
    public enum LanPacketKind : byte
    {
        Query = 1,
        Reply = 2,
        Beacon = 3,
        Goodbye = 4
    }

    public struct LanServerInfo
    {
        public uint serverId;
        public ushort gamePort;
        public byte players;
        public byte maxPlayers;
        public byte mapIndex;
        public ushort day;
        public bool pvp;
        public bool coop;
        public string version;
        public string worldName;
        public string hostName;
    }

    public static class LanPacket
    {
        public const int maxSize = 256;
        public const byte formatVersion = 1;
        const int headerSize = 6;
        const int maxTextBytes = 60;
        const byte pvpFlag = 1;
        const byte coopFlag = 2;

        public static int WriteQuery(byte[] buffer, long stamp)
        {
            int offset = WriteHeader(buffer, LanPacketKind.Query);
            WriteLong(buffer, ref offset, stamp);
            return offset;
        }

        public static int WriteInfo(byte[] buffer, LanPacketKind kind, long stamp, LanServerInfo info)
        {
            int offset = WriteHeader(buffer, kind);
            WriteLong(buffer, ref offset, stamp);
            WriteLong(buffer, ref offset, info.serverId);
            WriteShort(buffer, ref offset, info.gamePort);
            buffer[offset++] = info.players;
            buffer[offset++] = info.maxPlayers;
            buffer[offset++] = info.mapIndex;
            WriteShort(buffer, ref offset, info.day);
            buffer[offset++] = (byte)((info.pvp ? pvpFlag : 0) | (info.coop ? coopFlag : 0));
            WriteText(buffer, ref offset, info.version);
            WriteText(buffer, ref offset, info.worldName);
            WriteText(buffer, ref offset, info.hostName);
            return offset;
        }

        public static int WriteGoodbye(byte[] buffer, uint serverId)
        {
            int offset = WriteHeader(buffer, LanPacketKind.Goodbye);
            WriteLong(buffer, ref offset, 0L);
            WriteLong(buffer, ref offset, serverId);
            return offset;
        }

        public static bool TryReadHeader(byte[] buffer, int length, out LanPacketKind kind, out long stamp)
        {
            kind = default;
            stamp = 0L;
            if (buffer == null || length < headerSize + 8 || length > maxSize) return false;
            if (buffer[0] != 'I' || buffer[1] != 'L' || buffer[2] != 'H' || buffer[3] != 'A' || buffer[4] != formatVersion) return false;
            if (buffer[5] < (byte)LanPacketKind.Query || buffer[5] > (byte)LanPacketKind.Goodbye) return false;
            kind = (LanPacketKind)buffer[5];
            int offset = headerSize;
            return ReadLong(buffer, length, ref offset, out stamp);
        }

        public static bool TryReadServerId(byte[] buffer, int length, out uint serverId)
        {
            int offset = headerSize + 8;
            bool read = ReadLong(buffer, length, ref offset, out long value);
            serverId = (uint)value;
            return read && serverId != 0;
        }

        public static bool TryReadInfo(byte[] buffer, int length, out LanServerInfo info)
        {
            info = default;
            if (!TryReadServerId(buffer, length, out info.serverId)) return false;
            int offset = headerSize + 16;
            if (offset + 8 > length) return false;
            info.gamePort = ReadShort(buffer, ref offset);
            info.players = buffer[offset++];
            info.maxPlayers = buffer[offset++];
            info.mapIndex = buffer[offset++];
            info.day = ReadShort(buffer, ref offset);
            byte flags = buffer[offset++];
            info.pvp = (flags & pvpFlag) != 0;
            info.coop = (flags & coopFlag) != 0;
            if (!ReadText(buffer, length, ref offset, out info.version) || !ReadText(buffer, length, ref offset, out info.worldName) || !ReadText(buffer, length, ref offset, out info.hostName)) return false;
            info.version = NetText.Clean(info.version, 24);
            info.worldName = NetText.Clean(info.worldName, WorldConfig.maxWorldNameLength);
            info.hostName = NetText.Clean(info.hostName, NetText.maxPlayerNameLength);
            return info.gamePort != 0 && info.version.Length > 0;
        }

        static int WriteHeader(byte[] buffer, LanPacketKind kind)
        {
            buffer[0] = (byte)'I';
            buffer[1] = (byte)'L';
            buffer[2] = (byte)'H';
            buffer[3] = (byte)'A';
            buffer[4] = formatVersion;
            buffer[5] = (byte)kind;
            return headerSize;
        }

        static void WriteLong(byte[] buffer, ref int offset, long value)
        {
            for (int i = 0; i < 8; i++) buffer[offset++] = (byte)(value >> (i * 8));
        }

        static void WriteShort(byte[] buffer, ref int offset, ushort value)
        {
            buffer[offset++] = (byte)value;
            buffer[offset++] = (byte)(value >> 8);
        }

        static void WriteText(byte[] buffer, ref int offset, string text)
        {
            string value = text ?? string.Empty;
            while (value.Length > 0 && Encoding.UTF8.GetByteCount(value) > maxTextBytes) value = value.Substring(0, value.Length - 1);
            int count = Encoding.UTF8.GetBytes(value, 0, value.Length, buffer, offset + 1);
            buffer[offset] = (byte)count;
            offset += count + 1;
        }

        static bool ReadLong(byte[] buffer, int length, ref int offset, out long value)
        {
            value = 0L;
            if (buffer == null || offset + 8 > length) return false;
            for (int i = 0; i < 8; i++) value |= (long)buffer[offset++] << (i * 8);
            return true;
        }

        static ushort ReadShort(byte[] buffer, ref int offset)
        {
            int value = buffer[offset] | buffer[offset + 1] << 8;
            offset += 2;
            return (ushort)value;
        }

        static bool ReadText(byte[] buffer, int length, ref int offset, out string text)
        {
            text = string.Empty;
            if (offset >= length) return false;
            int count = buffer[offset++];
            if (count > maxTextBytes || offset + count > length) return false;
            text = Encoding.UTF8.GetString(buffer, offset, count);
            offset += count;
            return true;
        }
    }
}
