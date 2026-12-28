using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot82PASSAGEM
    {
        static Vector2 walk;

        public static void Register()
        {
            AutoPilot.RegisterMode("passagemRede", (pilot, player, t) =>
            {
                GameInput.simulatedMove = walk;
                if (t > 1.5f && pilot.Once("passagemRede")) pilot.StartCoroutine(Run(pilot, player));
            });
            AutoPilot.ShareMode("passagemRede");
        }

        static IEnumerator Run(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            PlayerMotor.passagesSeen = 0;
            for (float wait = 0f; wait < 90f && (Game.players.Count < 2 || AbismoLift.all.Count == 0); wait += Time.deltaTime) yield return null;
            pilot.Note($"{Game.players.Count} jogadores, {AbismoLift.all.Count} elevadores, mundo pronto {Game.worldReady}");
            if (Game.players.Count < 2 || AbismoLift.all.Count == 0)
            {
                pilot.Note("FALHA sem o outro jogador ou sem elevador");
                pilot.Leave();
                yield break;
            }
            AbismoLift lift = AbismoLift.all[0];
            float turn = Game.isServer ? 20f : 34f;
            while (Unity.Netcode.NetworkManager.Singleton.ServerTime.TimeAsFloat % 60f < turn || Unity.Netcode.NetworkManager.Singleton.ServerTime.TimeAsFloat % 60f > turn + 6f) yield return null;
            PlayerMotor.passagesSeen = Game.isServer ? 0 : PlayerMotor.passagesSeen;
            yield return Cross(pilot, player, lift);
            player.motor.Teleport(lift.returnYard + lift.transform.right * 5f, lift.transform.eulerAngles.y - 90f);
            for (float wait = 0f; wait < 45f && PlayerMotor.passagesSeen == 0; wait += Time.deltaTime) yield return null;
            pilot.Note($"{(PlayerMotor.passagesSeen == 1 ? "OK" : "FALHA")} {(Game.isServer ? "host" : "convidado")} viu a passagem do outro: {PlayerMotor.passagesSeen}");
            yield return new WaitForSeconds(Game.isServer ? 12f : 4f);
            pilot.Leave();
        }

        static IEnumerator Cross(AutoPilot pilot, PlayerAgent player, AbismoLift lift)
        {
            float inward = Mathf.Sign((Quaternion.Inverse(lift.transform.rotation) * (lift.returnGate - lift.station)).x);
            player.motor.Teleport(lift.returnGate - lift.transform.rotation * new Vector3(inward * 2.6f, -0.1f, 0f), lift.transform.eulerAngles.y + 90f * inward);
            yield return new WaitForSeconds(0.6f);
            walk = new Vector2(0f, 1f);
            for (float time = 0f; time < 4f && Vector3.Distance(player.transform.position, lift.returnYard) > 4f; time += Time.deltaTime) yield return null;
            walk = Vector2.zero;
            yield return new WaitForSeconds(0.6f);
            float home = Vector3.Distance(player.transform.position, lift.returnYard);
            pilot.Note($"{(home < 4f ? "OK" : "FALHA")} {(Game.isServer ? "host" : "convidado")} atravessou e está a {home:0.0} m do pátio");
        }
    }
}
