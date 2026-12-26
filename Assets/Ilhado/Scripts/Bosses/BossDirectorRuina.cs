using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class BossDirector
    {
        const string sleeperId = "fortaleza_viva";
        const float unseenRange = 130f;
        const float settleSeconds = 6f;
        const float wakeReach = 45f;

        [System.NonSerialized] public NetworkVariable<Vector4> ruin = new NetworkVariable<Vector4>(Vector4.zero);

        float ruinTimer;
        float ruinReadyAt = -1f;
        FortalezaViva sleeper;

        bool ruinStands => ruin.Value.w > 0f;
        Vector3 ruinSpot => new Vector3(ruin.Value.x, ruin.Value.y, ruin.Value.z);

        int OmenLine() => ruinStands ? 0 : Random.Range(0, BossOmens.lineCount);

        void ShowRuin()
        {
            bool standing = FortalezaRuina.current != null;
            if (standing == ruinStands) return;
            if (standing)
            {
                FortalezaRuina.Clear();
                return;
            }
            if (activeBoss != null || Game.terrain == null || !Game.terrain.isGenerated) return;
            FortalezaViva source = Sleeper();
            if (source != null) FortalezaRuina.Raise(source, ruinSpot, ruin.Value.w - 1f);
        }

        void StirRuin(int code)
        {
            if (FortalezaRuina.current != null && code != 0) FortalezaRuina.current.Stir();
        }

        FortalezaViva Sleeper()
        {
            if (sleeper != null) return sleeper;
            foreach (GameObject candidate in AllPrefabs())
            {
                if (candidate != null && candidate.TryGetComponent(out FortalezaViva found)) return sleeper = found;
            }
            return null;
        }

        void TickRuin(WorldState world)
        {
            ruinTimer -= Time.deltaTime;
            if (ruinTimer > 0f) return;
            ruinTimer = 0.5f;
            if (ruinReadyAt < 0f) ruinReadyAt = Time.time;
            if (!RuinWanted(world))
            {
                if (ruinStands) ruin.Value = Vector4.zero;
                return;
            }
            if (ruinStands) return;
            FortalezaViva source = Sleeper();
            if (source == null) return;
            Vector3 center = ArenaPosition();
            float yaw = RuinYaw(world, center);
            Vector3 spot = source.FindStandSpot(center, center, 26f, true, false, Quaternion.Euler(0f, yaw, 0f) * Vector3.forward);
            if (Time.time - ruinReadyAt > settleSeconds && AnyoneNear(spot)) return;
            ruin.Value = new Vector4(spot.x, spot.y, spot.z, yaw + 1f);
        }

        bool RuinWanted(WorldState world)
        {
            int interval = Mathf.Max(1, world.bossIntervalDays.Value);
            int day = Mathf.Max(1, world.day.Value);
            if (day % interval != 0 || lastBossDay >= day || activeBoss != null || Sleeper() == null) return false;
            MapDefinition map = world.map;
            return map != null && Known(map.bosses, sleeperId) && PrepareNext() == sleeperId;
        }

        static float RuinYaw(WorldState world, Vector3 center)
        {
            int roll = WorldNoise.Combine(world.seed.Value, world.day.Value) & 0xffff;
            float inward = Mathf.Atan2(-center.x, -center.z) * Mathf.Rad2Deg;
            return Mathf.Repeat(inward - 40f + 80f * (roll / 65535f), 360f);
        }

        static bool AnyoneNear(Vector3 spot)
        {
            foreach (PlayerAgent player in Game.players)
            {
                if (player != null && BossBase.PlanarDistance(player.transform.position, spot) < unseenRange) return true;
            }
            return false;
        }

        bool WakesRuin(BossBase template, ref Vector3 spot, ref Quaternion rotation)
        {
            if (!ruinStands || !(template is FortalezaViva) || BossBase.PlanarDistance(spot, ruinSpot) > wakeReach) return false;
            spot = ruinSpot;
            rotation = Quaternion.Euler(0f, ruin.Value.w - 1f, 0f);
            return true;
        }
    }
}
