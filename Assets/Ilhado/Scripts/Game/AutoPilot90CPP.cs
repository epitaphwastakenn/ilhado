using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot90CPP
    {
        internal static void Register()
        {
            AutoPilot.RegisterMode("cppProva", (pilot, player, t) => { if (t > 2.5f && pilot.Once("cppProva")) pilot.StartCoroutine(Run(pilot)); });
        }

        static void Try(AutoPilot pilot, string label, Func<bool> body)
        {
            try
            {
                pilot.Note((body() ? "OK    " : "FALHA ") + label);
            }
            catch (Exception exception)
            {
                pilot.Note("FALHA " + label + ": " + exception.GetType().Name + " " + exception.Message);
            }
        }

        static IEnumerator Run(AutoPilot pilot)
        {
            pilot.Once("timeout");
            string shell = Environment.GetEnvironmentVariable("ComSpec");
            string here = Path.Combine(UpdateFiles.installFolder, UpdateFiles.executableName);
            Try(pilot, "numero do proprio processo", () => WindowsProcess.currentId > 0);
            Try(pilot, "abre outro programa e espera fechar", () => WindowsProcess.WaitForExit(WindowsProcess.Start(shell, "/c ping -n 2 127.0.0.1 >nul", Path.GetDirectoryName(shell)), 15000));
            Try(pilot, "percebe programa que demora", () => !WindowsProcess.WaitForExit(WindowsProcess.Start(shell, "/c ping -n 4 127.0.0.1 >nul", Path.GetDirectoryName(shell)), 300));
            Try(pilot, "acha outro programa aberto", () => WindowsProcess.IsRunning(shell));
            Try(pilot, "nao conta a propria janela", () => !WindowsProcess.IsRunning(here));
            Try(pilot, "espaco em disco", () => UpdateFiles.FreeSpace(UpdateFiles.installFolder) > 0);
            Try(pilot, "assinatura de chave", () =>
            {
                using (RSA key = RSA.Create())
                using (RSA other = RSA.Create())
                {
                    byte[] data = { 1, 2, 3, 4, 5 };
                    byte[] signed = key.SignData(data, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                    RSAParameters open = key.ExportParameters(false);
                    other.ImportParameters(new RSAParameters { Modulus = open.Modulus, Exponent = open.Exponent });
                    bool right = other.VerifyData(data, signed, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                    data[0] = 9;
                    return right && !other.VerifyData(data, signed, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                }
            });
            Try(pilot, "placas de rede com endereco e mascara", () => NetworkInterface.GetAllNetworkInterfaces().Any(one => one.OperationalStatus == OperationalStatus.Up && one.NetworkInterfaceType != NetworkInterfaceType.Loopback && one.GetIPProperties().UnicastAddresses.Any(two => two.Address.AddressFamily == AddressFamily.InterNetwork && two.IPv4Mask != null)));
            Try(pilot, "guarda e le mundo", () => JsonUtility.FromJson<UpdateJournal>(JsonUtility.ToJson(new UpdateJournal { install = "a", version = "b", attempts = 2 })).attempts == 2);
            yield return null;
            pilot.Leave();
        }
    }
}
