using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class PlayerMotor
    {
        const float shallowFrom = 0.25f;
        const float shallowTo = 1.3f;

        const float exitDropLimit = 7f;

        bool softLanding;
        bool exitSoft;
        float exitFrom;
        bool thrown;
        float thrownFrom;

        public bool landsSoftly => softLanding;

        public void ServerSoftenLanding()
        {
            if (!IsServer || !IsSpawned) return;
            if (IsOwner) softLanding = true;
            else SoftenLandingRpc();
        }

        internal void SoftenExit()
        {
            exitSoft = true;
            exitFrom = transform.position.y;
        }

        bool SparesExit() => exitSoft && exitFrom - transform.position.y < exitDropLimit;

        [Rpc(SendTo.Owner, InvokePermission = RpcInvokePermission.Server)]
        void SoftenLandingRpc()
        {
            softLanding = true;
        }

        void MarkThrown()
        {
            if (thrown || !localGrounded) return;
            thrown = true;
            thrownFrom = transform.position.y;
        }

        void ForgetThrow()
        {
            softLanding = false;
            exitSoft = false;
            thrown = false;
        }

        void SettleThrow(bool wasGrounded)
        {
            if (localSwimming || wasGrounded && localGrounded && !spin.active && !launched) ForgetThrow();
        }

        float OwnDrop(float height)
        {
            if (!thrown) return height;
            return Mathf.Max(Mathf.Min(height, PlayerVitals.fallMaxHeight), thrownFrom - transform.position.y);
        }

        void ReportLanding(float height, PlayerStats stats)
        {
            bool spared = SparesExit();
            exitSoft = false;
            if (softLanding || spared || agent == null || agent.vitals == null) return;
            if (stats != null && stats.Has(StatId.NoFallDamage)) return;
            height = OwnDrop(height);
            float wet = WetShare();
            if (PlayerVitals.LandingDamage(height, wet, 100f) > 0f) agent.vitals.ReportFallRpc(height, wet);
        }

        void ReportPlunge(float speed)
        {
            if (!simulating || softLanding || SparesExit() || spin.active || agent == null || agent.vitals == null) return;
            if (agent.stats != null && agent.stats.Has(StatId.NoFallDamage)) return;
            float height = OwnDrop(Mathf.Min(fallPeak - transform.position.y, speed * speed / (2f * Mathf.Abs(gravity))));
            if (PlayerVitals.LandingDamage(height, 1f, 100f) > 0f) agent.vitals.ReportFallRpc(height, 1f);
        }

        float WetShare()
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated || AirPockets.IsDry(transform.position)) return 0f;
            return Mathf.InverseLerp(shallowFrom, shallowTo, terrain.WaterLevelAt(transform.position.x, transform.position.z) - transform.position.y);
        }
    }
}
