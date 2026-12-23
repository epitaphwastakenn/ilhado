using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class WeatherSystem
    {
        sealed class Bolt
        {
            public ResourceNode node;
            public Vector3 foot;
            public double at;
        }

        public const float omenSeconds = 1.7f;
        public const float strikeReach = 5f;
        public const float strikeDamage = 48f;
        const float boltNear = 40f;
        const float boltFar = 220f;
        const float baseClearance = 25f;

        readonly List<Bolt> bolts = new List<Bolt>();
        readonly List<BurnPlant> candidates = new List<BurnPlant>();
        double nextBolt;

        public int strikeCount { get; private set; }
        public Vector3 lastStrike { get; private set; }

        void ServeLightning(double time)
        {
            for (int i = bolts.Count - 1; i >= 0; i--)
            {
                if (time < bolts[i].at) continue;
                Bolt bolt = bolts[i];
                bolts.RemoveAt(i);
                Discharge(bolt);
            }
            if (now.Value.kind != WeatherKind.Storm || Weather.intensity01 < 0.45f)
            {
                nextBolt = 0.0;
                return;
            }
            if (nextBolt <= 0.0) nextBolt = time + Random.Range(2f, 6f);
            if (time < nextBolt) return;
            nextBolt = time + Random.Range(8f, 20f) / Mathf.Max(0.5f, Weather.intensity01);
            for (int attempt = 0; attempt < 8; attempt++)
            {
                if (!Aim(out BurnPlant plant)) continue;
                ServerStrike(plant.node);
                return;
            }
        }

        bool Aim(out BurnPlant plant)
        {
            plant = default;
            FireSystem fires = FireSystem.instance;
            if (fires == null || !fires.isReady || Game.players.Count == 0) return false;
            PlayerAgent player = Game.players[Random.Range(0, Game.players.Count)];
            if (player == null || !player.isAlive || !player.isIdentified) return false;
            Vector3 way = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward;
            Vector3 around = player.transform.position + way * Random.Range(boltNear, boltFar);
            fires.plants.Near(around, 16f, candidates);
            float best = 0f;
            for (int i = 0; i < candidates.Count; i++)
            {
                BurnPlant candidate = candidates[i];
                if (candidate.height <= best || !CanStrike(candidate)) continue;
                best = candidate.height;
                plant = candidate;
            }
            return best > 0f;
        }

        bool CanStrike(BurnPlant plant)
        {
            ResourceNode node = plant.node;
            if (node == null || node.kind != ResourceKind.Wood || node.isDepleted || node.isBurnt || node.isBurning) return false;
            if (Game.resources != null && Game.resources.IsDepleted(node.nodeId)) return false;
            if (Game.pois != null && Game.pois.IsSafeZone(plant.position)) return false;
            if (Game.building == null) return true;
            Game.building.QueryNearby(plant.position, baseClearance, nearby);
            return nearby.Count == 0;
        }

        public bool ServerStrike(ResourceNode node)
        {
            FireSystem fires = FireSystem.instance;
            if (!IsServer || node == null || fires == null || !fires.plants.TryGet(node.nodeId, out BurnPlant plant)) return false;
            double at = clock + omenSeconds;
            bolts.Add(new Bolt { node = node, foot = plant.position, at = at });
            OmenRpc(plant.position, plant.height, at);
            return true;
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void OmenRpc(Vector3 foot, float height, double at)
        {
            if (view != null) view.Omen(foot, height, at);
        }

        void Discharge(Bolt bolt)
        {
            strikeCount++;
            lastStrike = bolt.foot;
            if (bolt.node != null && FireSystem.instance != null) FireSystem.instance.ServerIgniteNode(bolt.node, true);
            Vector3 center = bolt.foot + Vector3.up;
            for (int i = Game.players.Count - 1; i >= 0; i--)
            {
                PlayerAgent player = Game.players[i];
                if (player != null && player.isAlive && player.vitals != null) Shock(player.vitals, player.transform.position, center);
            }
            if (Game.enemies == null) return;
            IReadOnlyList<Enemy> active = Game.enemies.active;
            for (int i = active.Count - 1; i >= 0; i--)
            {
                if (i < active.Count && active[i] != null && active[i].isAlive) Shock(active[i], active[i].transform.position, center);
            }
        }

        static void Shock(IDamageable target, Vector3 feet, Vector3 center)
        {
            Vector3 offset = feet - center;
            offset.y *= 0.4f;
            float distance = offset.magnitude;
            if (distance > strikeReach) return;
            Vector3 body = feet + Vector3.up;
            if (Physics.Linecast(center + Vector3.up, body, Layers.structureMask, QueryTriggerInteraction.Ignore)) return;
            float amount = strikeDamage * Mathf.Lerp(1f, 0.35f, Mathf.Clamp01((distance - 1f) / (strikeReach - 1f)));
            Vector3 push = offset.sqrMagnitude > 0.01f ? offset.normalized : Vector3.up;
            DamageSystem.Apply(target, new DamageInfo(amount, body, push, DamageSource.Lightning));
        }
    }
}
