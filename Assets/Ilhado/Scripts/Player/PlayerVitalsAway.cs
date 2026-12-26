using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class PlayerVitals
    {
        const float awayLimit = 110f;
        const float awayPause = 15f;
        const float skyLimit = 20f;
        const float skyHeight = 210f;
        const float skyRoof = 8f;
        const float skyClear = 0.2f;
        const float skyLeast = 12f;
        const float skyDistance = 150f;
        const int skyDraws = 14;
        const float returnShield = 8f;

        bool away;
        bool aloft;
        float awayUntil;
        float awayAgain;

        public bool isAway => IsServer && away;

        bool TickAway()
        {
            if (away && Time.time > awayUntil) ServerReturn(aloft);
            return away;
        }

        [Rpc(SendTo.Server)]
        internal void LeaveWorldRpc(RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || away || !alive.Value || Time.time < awayAgain) return;
            away = true;
            aloft = false;
            awayUntil = Time.time + awayLimit;
        }

        [Rpc(SendTo.Server)]
        internal void AskSkyRpc(RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || !away || !alive.Value || agent == null) return;
            if (aloft || !TrySky(out Vector3 point, out float yaw)) return;
            aloft = true;
            awayUntil = Mathf.Max(awayUntil, Time.time + skyLimit);
            agent.ServerTeleport(point, yaw);
        }

        [Rpc(SendTo.Server)]
        internal void ReturnRpc(bool fall, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId == OwnerClientId && away) ServerReturn(fall);
        }

        void ServerReturn(bool fall)
        {
            away = aloft = false;
            awayAgain = Time.time + awayPause;
            if (!alive.Value) return;
            ServerShield(returnShield);
            if (!fall || agent == null || agent.motor == null) return;
            Vector3 ahead = agent.transform.forward;
            agent.motor.ServerToss(new Vector3(ahead.x, 0f, ahead.z).normalized * 6f + Vector3.down * 10f);
        }

        bool TrySky(out Vector3 point, out float yaw)
        {
            point = Vector3.zero;
            yaw = 0f;
            if (Game.session == null) return false;
            Vector3 old = transform.position;
            float best = -1f;
            for (int i = 0; i < skyDraws; i++)
            {
                Vector3 spot = Game.session.SpawnPointFor(agent);
                if (Deadzone.exists && Deadzone.Contains(spot, 40f)) continue;
                float room = skyHeight;
                if (Physics.Raycast(spot + Vector3.up * 2f, Vector3.up, out RaycastHit hit, skyHeight + skyRoof, Layers.groundMask, QueryTriggerInteraction.Ignore)) room = Mathf.Min(skyHeight, hit.distance + 2f - Mathf.Max(skyRoof, hit.distance * skyClear));
                if (room < skyLeast) continue;
                float apart = new Vector2(spot.x - old.x, spot.z - old.z).magnitude;
                float worth = Mathf.Min(1f, room / skyHeight) + (apart > skyDistance ? 1f : apart / skyDistance * 0.5f);
                if (worth <= best) continue;
                best = worth;
                point = spot + Vector3.up * room;
                if (worth > 1.98f) break;
            }
            if (best < 0f) return false;
            yaw = Mathf.Atan2(-point.x, -point.z) * Mathf.Rad2Deg;
            return true;
        }
    }
}
