using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class VultoKey
    {
        public const int signatureLength = 256;
        const string publicModulus = "t6FgRpe/qvGI6EjDrNfw0RM+fTLHgBvJ/Zj2r/YSuekEHTiAdC3LjtsRNrfGqhXiflXyIdIXUD4YirWFZ/Z06qCjHGfK6gADIXIQAePZUSozVDTwkMi2O0tV9bgml7D+jLPPem8iDUSrJzg+D1FWSkYQj1tzcWCvyLun0q29060zgEZqN27uF+2VM/tuXly+fhW6dK3Eg+evWMME8clVyFU8k1cLAEd9IfpxzRWW1JH8C32E4M/tNtp7QMkFrSjZkMULo7wWEtmYc7ssAo+ARZFfPM2EyOw5QsGFCj/uCeb6e4ajWKMxmMwiiUBukZTFKbWjM+tatmobwVBbHEcQiQ==";
        const string publicExponent = "AQAB";
        const string wordSalt = "imBhwJ0uApygIVm6g/jz0A==";
        const string wordHash = "d6qpuM2vm1GMl7fMD65QckPc4/rBV+i2HwZmd32KpUY=";
        const int wordRounds = 2000;
        const int wordLength = 6;
        const int largestFile = 8192;
        const float retrySeconds = 3f;

        static readonly StringBuilder heard = new StringBuilder();
        static RSA secret;
        static RSA trusted;
        static float nextTry;

        public static bool unlocked { get; private set; }

        public static bool present
        {
            get
            {
                if (secret != null) return true;
                if (Time.realtimeSinceStartup < nextTry) return false;
                nextTry = Time.realtimeSinceStartup + retrySeconds;
                secret = Load();
                return secret != null;
            }
        }

        static string ownPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".ilhado", "chave");

        static string filePath => !SaveFolders.isAutopilot || Array.IndexOf(Environment.GetCommandLineArgs(), "-vultoReal") >= 0 ? ownPath : SaveFolders.Argument("-vultoChave");

        static string testPublicPath => SaveFolders.isAutopilot ? SaveFolders.Argument("-vultoPublica") : null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            secret?.Dispose();
            trusted?.Dispose();
            secret = null;
            trusted = null;
            nextTry = 0f;
            unlocked = false;
            heard.Clear();
        }

        public static void Forget() => heard.Clear();

        public static string Hear(char letter)
        {
            if (!present || char.IsControl(letter)) return null;
            heard.Append(char.ToLowerInvariant(letter));
            if (heard.Length > wordLength) heard.Remove(0, heard.Length - wordLength);
            if (heard.Length < wordLength) return null;
            string word = heard.ToString();
            if (!IsWord(word)) return null;
            heard.Clear();
            unlocked = !unlocked;
            return word;
        }

        public static byte[] Sign(byte[] data) => secret?.SignData(data, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

        public static bool Verify(byte[] data, byte[] signature)
        {
            if (signature == null || signature.Length != signatureLength) return false;
            try
            {
                if (trusted == null) trusted = Trusted();
                return trusted.VerifyData(data, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            }
            catch (CryptographicException)
            {
                return false;
            }
        }

        static bool IsWord(string word)
        {
            byte[] salt = Convert.FromBase64String(wordSalt);
            using (SHA256 hash = SHA256.Create())
            {
                byte[] value = hash.ComputeHash(Join(salt, Encoding.UTF8.GetBytes(word)));
                for (int i = 0; i < wordRounds; i++) value = hash.ComputeHash(Join(value, salt));
                return Convert.ToBase64String(value) == wordHash;
            }
        }

        static byte[] Join(byte[] first, byte[] second)
        {
            var joined = new byte[first.Length + second.Length];
            Buffer.BlockCopy(first, 0, joined, 0, first.Length);
            Buffer.BlockCopy(second, 0, joined, first.Length, second.Length);
            return joined;
        }

        static RSA Trusted()
        {
            RSA key = RSA.Create();
            string path = testPublicPath;
            if (path != null) key.FromXmlString(File.ReadAllText(path));
            else key.ImportParameters(new RSAParameters { Modulus = Convert.FromBase64String(publicModulus), Exponent = Convert.FromBase64String(publicExponent) });
            return key;
        }

        static RSA Load()
        {
            string path = filePath;
            if (string.IsNullOrEmpty(path)) return null;
            RSA key = null;
            try
            {
                var file = new FileInfo(path);
                if (!file.Exists || file.Length > largestFile) return null;
                key = RSA.Create();
                key.FromXmlString(File.ReadAllText(file.FullName));
                byte[] probe = Encoding.UTF8.GetBytes("ilhado");
                if (Verify(probe, key.SignData(probe, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1))) return key;
            }
            catch (Exception)
            {
            }
            key?.Dispose();
            return null;
        }
    }
}
