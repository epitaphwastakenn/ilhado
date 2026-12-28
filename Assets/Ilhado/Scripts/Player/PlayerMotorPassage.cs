using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class PlayerMotor
    {
        const float passageReach = 14f;
        const float passageRest = 1.5f;
        const float passageHeight = 1.1f;

        public static int passagesSeen;

        float passageUntil;

        public void ReportPassage()
        {
            if (IsSpawned && IsOwner) ReportPassageRpc();
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        void ReportPassageRpc()
        {
            if (Time.time < passageUntil || agent == null || !agent.isAlive) return;
            foreach (AbismoLift lift in AbismoLift.all)
            {
                Vector3 place = transform.position;
                if ((place - lift.returnGate).sqrMagnitude > passageReach * passageReach && (place - lift.returnYard).sqrMagnitude > passageReach * passageReach) continue;
                passageUntil = Time.time + passageRest;
                PassageRpc(lift.returnGate, lift.returnYard);
                return;
            }
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void PassageRpc(Vector3 from, Vector3 to)
        {
            if (IsOwner) return;
            passagesSeen++;
            ShowPassage(from, false);
            ShowPassage(to, true);
        }

        public static void ShowPassage(Vector3 feet, bool arriving)
        {
            Sfx.PlayAt(SfxId.SeerBlink, feet + Vector3.up, 0.9f, arriving ? 0.85f : 0.68f);
            MagicLibrary library = MagicLibrary.instance;
            if (library == null) return;
            ProjectileSystem.SpawnEffect(library.lumeBurst, feet + Vector3.up * 0.06f, Vector3.up, 2.1f);
            ProjectileSystem.SpawnEffect(library.lumeBurst, feet + Vector3.up * passageHeight, Vector3.up, arriving ? 1.5f : 1.2f);
            for (int i = 0; i < 4; i++)
            {
                Vector3 side = Quaternion.Euler(0f, 45f + i * 90f, 0f) * Vector3.forward;
                ProjectileSystem.SpawnEffect(library.lumeHit, feet + side * 0.75f + Vector3.up * (0.5f + 0.35f * i), side + Vector3.up * 0.6f, 1.1f);
            }
        }
    }
}
