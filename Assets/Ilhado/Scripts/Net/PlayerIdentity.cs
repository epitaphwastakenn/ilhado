using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class PlayerIdentity
    {
        const string folderName = "Perfil";
        const string filePrefix = "chave";
        const string copySuffix = ".copia";
        const string fileExtension = ".txt";
        const string fileNote = "Esta é a chave do seu progresso no Ilhado. Não apague, não mostre e não envie este arquivo para ninguém.";
        const int secretLength = 32;
        const int tokenLength = 44;
        const int tagLength = 16;
        const int maxSlots = 8;

        static FileStream held;
        static byte[] secret;

        public static int slot { get; private set; }
        public static bool isTemporary { get; private set; }

        static bool isDerived => SaveFolders.isAutopilot && Array.IndexOf(Environment.GetCommandLineArgs(), "-perfilReal") < 0;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            if (held != null) held.Dispose();
            held = null;
            secret = null;
            slot = 0;
            isTemporary = false;
        }

        public static string TokenFor(string worldKey) => string.IsNullOrEmpty(worldKey) ? string.Empty : Convert.ToBase64String(Sign("ilhado|mundo|" + worldKey));

        public static string ConnectionTag(string address, ushort port) => Hex(Sign("ilhado|conexao|" + address.ToLowerInvariant() + ":" + port + (isDerived ? SaveFolders.Argument("-etiqueta") : string.Empty))).Substring(0, tagLength);

        public static string KeyOf(string token)
        {
            if (string.IsNullOrEmpty(token) || token.Length != tokenLength) return string.Empty;
            try
            {
                byte[] bytes = Convert.FromBase64String(token);
                if (bytes.Length != secretLength) return string.Empty;
                using (SHA256 hash = SHA256.Create()) return Hex(hash.ComputeHash(bytes));
            }
            catch (FormatException)
            {
                return string.Empty;
            }
        }

        public static string NewWorldKey() => Hex(RandomBytes(16));

        static byte[] Sign(string text)
        {
            using (var hmac = new HMACSHA256(Secret())) return hmac.ComputeHash(Encoding.UTF8.GetBytes(text));
        }

        static byte[] Secret()
        {
            if (isDerived) return Derive(SaveFolders.Argument("-perfil") ?? GameSettings.playerName);
            if (secret == null) secret = Acquire();
            return secret;
        }

        static byte[] Derive(string text)
        {
            using (SHA256 hash = SHA256.Create()) return hash.ComputeHash(Encoding.UTF8.GetBytes("ilhado|teste|" + text));
        }

        static byte[] Acquire()
        {
            string prefix = filePrefix + CleanSuffix(SaveFolders.Argument("-perfil"));
            string folder = Path.Combine(SaveFolders.root, folderName);
            for (int index = 1; index <= maxSlots; index++)
            {
                string path = Path.Combine(folder, prefix + index);
                try
                {
                    Directory.CreateDirectory(folder);
                    held = new FileStream(path + fileExtension, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
                    byte[] value = Read(held, path + copySuffix + fileExtension);
                    slot = index;
                    if (index > 1) GameEvents.Notify("Outra cópia do Ilhado está aberta neste PC, então esta entra com um segundo perfil, com outro progresso. Para usar o seu, feche a outra cópia e abra o jogo de novo.", UiTheme.bad);
                    return value;
                }
                catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
                {
                    if (held != null) held.Dispose();
                    held = null;
                }
            }
            isTemporary = true;
            Debug.LogWarning("[Perfil] Não deu para abrir a pasta do perfil; usando uma chave temporária.");
            GameEvents.Notify("Não deu para abrir o seu perfil neste PC. O progresso desta partida pode não voltar para você depois.", UiTheme.bad);
            return RandomBytes(secretLength);
        }

        static byte[] Read(FileStream stream, string copyPath)
        {
            var content = new byte[Mathf.Clamp((int)Math.Min(stream.Length, 4096), 0, 4096)];
            int count = 0;
            while (count < content.Length)
            {
                int read = stream.Read(content, count, content.Length - count);
                if (read <= 0) break;
                count += read;
            }
            byte[] value = Decode(Encoding.UTF8.GetString(content, 0, count));
            byte[] copy = File.Exists(copyPath) ? Decode(File.ReadAllText(copyPath, Encoding.UTF8)) : null;
            if (value == null)
            {
                value = copy ?? RandomBytes(secretLength);
                byte[] text = Encode(value);
                stream.SetLength(0);
                stream.Write(text, 0, text.Length);
                stream.Flush(true);
            }
            if (copy == null || !value.AsSpan().SequenceEqual(copy)) File.WriteAllBytes(copyPath, Encode(value));
            return value;
        }

        static byte[] Encode(byte[] value) => new UTF8Encoding(false).GetBytes(fileNote + "\r\n" + Convert.ToBase64String(value) + "\r\n");

        static byte[] Decode(string text)
        {
            foreach (string line in text.Split('\n'))
            {
                string candidate = line.Trim();
                if (candidate.Length != tokenLength) continue;
                try
                {
                    byte[] value = Convert.FromBase64String(candidate);
                    if (value.Length == secretLength) return value;
                }
                catch (FormatException)
                {
                    continue;
                }
            }
            return null;
        }

        static byte[] RandomBytes(int length)
        {
            var bytes = new byte[length];
            using (RandomNumberGenerator generator = RandomNumberGenerator.Create()) generator.GetBytes(bytes);
            return bytes;
        }

        static string CleanSuffix(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            var builder = new StringBuilder("-");
            foreach (char character in text)
            {
                if (char.IsLetterOrDigit(character) && builder.Length < 24) builder.Append(character);
            }
            return builder.Length > 1 ? builder.Append('-').ToString() : string.Empty;
        }

        static string Hex(byte[] bytes)
        {
            var builder = new StringBuilder(bytes.Length * 2);
            for (int i = 0; i < bytes.Length; i++) builder.Append(bytes[i].ToString("x2"));
            return builder.ToString();
        }
    }
}
