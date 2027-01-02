using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class SupplyDropSystem : NetworkBehaviour
    {
        sealed class Call
        {
            public ulong client;
            public Vector3 target;
            public float at;
        }

        public const string itemId = "sinalizador_carga";
        public const float callSeconds = AirstrikeSystem.callSeconds;
        const float retrySeconds = 6f;

        [NonSerialized] public NetworkList<SupplyData> drops = new NetworkList<SupplyData>();

        readonly List<int> landed = new List<int>();
        readonly List<Call> calls = new List<Call>();
        float nextLook;

        public static SupplyDropSystem instance { get; private set; }

        public float nextDay { get; private set; }

        public float clock => IsSpawned && NetworkManager != null ? (float)NetworkManager.ServerTime.Time : 0f;

        public static float worldDays => Game.world != null ? Game.world.day.Value + Mathf.Clamp01(Game.world.cycleTime / Mathf.Max(1f, Game.world.cycleLength)) : 0f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => instance = null;

        public override void OnNetworkSpawn()
        {
            instance = this;
            if (IsServer && Game.save != null) Game.save.capturing += OnCapturing;
        }

        public override void OnNetworkDespawn()
        {
            if (Game.save != null) Game.save.capturing -= OnCapturing;
            if (instance == this) instance = null;
            landed.Clear();
            calls.Clear();
            restored = false;
            hasPlan = false;
            ClearShows();
        }

        public bool isBusy => drops.Count > 0 && clock - drops[drops.Count - 1].time < SupplyPlan.land || calls.Count > 0;

        void Update()
        {
            if (!IsSpawned || !Game.worldReady) return;
            float now = clock;
            if (IsServer && Game.world != null && Game.world.contentReady)
            {
                Restore();
                Schedule();
                ServeCalls(now);
                ServeDrops(now);
            }
            UpdateShows(now);
        }

        void Schedule()
        {
            if (Time.unscaledTime < nextLook) return;
            nextLook = Time.unscaledTime + 1f;
            float today = worldDays;
            if (nextDay <= 0f || nextDay > today + SupplyPlan.intervalDays + 0.01f) nextDay = today + SupplyPlan.intervalDays;
            if (today < nextDay || isBusy || !AnyoneAlive()) return;
            if (!TakePlan(out Vector3 spot) && !SupplySpots.Choose(out spot))
            {
                nextLook = Time.unscaledTime + retrySeconds;
                return;
            }
            ServerLaunch(spot, Random.Range(0, SupplyLoot.originCount), false);
            nextDay = today + SupplyPlan.intervalDays;
        }

        static bool AnyoneAlive()
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player != null && player.isAlive && player.isIdentified) return true;
            }
            return false;
        }

        public SupplyData ServerLaunch(Vector3 spot, int origin, bool called)
        {
            int seed = Random.Range(1, 1000000);
            var drop = new SupplyData { seed = seed, origin = (byte)origin, called = called, target = spot, time = clock - (called ? SupplyPlan.calledAge : 0f) };
            drop.heading = SupplyPlan.ChooseHeading(spot, seed, out drop.altitude);
            drops.Add(drop);
            return drop;
        }

        void ServeDrops(float now)
        {
            for (int i = drops.Count - 1; i >= 0; i--)
            {
                SupplyData drop = drops[i];
                float age = now - drop.time;
                if (age >= SupplyPlan.land && !landed.Contains(drop.seed))
                {
                    landed.Add(drop.seed);
                    ClearUnder(drop);
                    SupplyCrate.ServerSpawn(drop.target, RestOf(drop), drop.origin, SupplyPlan.lockSeconds, worldDays + SupplyPlan.lifeDays, null, false);
                }
                if (age < SupplyPlan.endTime) continue;
                landed.Remove(drop.seed);
                drops.RemoveAt(i);
            }
        }

        static void ClearUnder(SupplyData drop)
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || !player.isAlive || player.seat != null && player.seat.isSeated) continue;
                Vector3 offset = player.transform.position - drop.target;
                if (Mathf.Abs(offset.y) > 2f) continue;
                offset.y = 0f;
                if (offset.sqrMagnitude > 2.6f) continue;
                Vector3 away = offset.sqrMagnitude > 0.01f ? offset.normalized : SupplyPlan.Forward(drop);
                Vector3 spot = drop.target + away * 2.5f;
                if (SupplySpots.Floor(spot.x, spot.z, out RaycastHit hit)) spot.y = hit.point.y + 0.15f;
                player.ServerTeleport(spot, player.transform.eulerAngles.y);
            }
        }

        public static Quaternion RestOf(SupplyData drop)
        {
            Vector3 normal = Game.terrain != null && Game.terrain.isGenerated ? Game.terrain.GetNormal(drop.target.x, drop.target.z) : Vector3.up;
            if (SupplySpots.Floor(drop.target.x, drop.target.z, out RaycastHit hit) && Mathf.Abs(hit.point.y - drop.target.y) < 0.5f && hit.normal.y > 0.8f) normal = hit.normal;
            return Quaternion.FromToRotation(Vector3.up, normal) * Quaternion.Euler(0f, SupplyPlan.RestYaw(drop), 0f);
        }

        public void RequestCall()
        {
            if (IsSpawned) CallRpc();
        }

        [Rpc(SendTo.Server)]
        void CallRpc(RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            string refusal = ServerCall(player);
            if (refusal != null && player != null && player.inventory != null) player.inventory.ServerNotify(refusal, true);
        }

        public string ServerCall(PlayerAgent player)
        {
            if (!IsServer || player == null || !player.isAlive || player.inventory == null) return "Você não pode chamar uma carga agora";
            if (player.inventory.heldItem == null || player.inventory.heldItem.id != itemId) return "Segure o sinalizador para chamar a carga";
            if (isBusy) return "Já tem uma carga a caminho. Espere ela cair";
            string refusal = SupplySpots.Refuse(player.transform.position, out Vector3 floor);
            if (refusal != null) return refusal;
            calls.Add(new Call { client = player.OwnerClientId, target = floor, at = clock + callSeconds });
            return null;
        }

        void ServeCalls(float now)
        {
            for (int i = calls.Count - 1; i >= 0; i--)
            {
                Call call = calls[i];
                if (now < call.at) continue;
                calls.RemoveAt(i);
                PlayerAgent player = Game.FindPlayer(call.client);
                if (player == null || !player.isAlive || player.inventory == null) continue;
                if (!player.inventory.ServerConsume(Game.items.IndexOf(itemId), 1))
                {
                    player.inventory.ServerNotify("O sinal apagou: cadê o sinalizador?", true);
                    continue;
                }
                ServerLaunch(call.target, Random.Range(0, SupplyLoot.originCount), true);
            }
        }

        public string ServerSummon(PlayerAgent actor, string id, out string problem)
        {
            problem = "Já tem uma carga no ar. Espere ela cair.";
            if (isBusy) return null;
            Vector3 spot;
            bool found = id == "perto" ? SupplySpots.Choose(new List<Vector3> { actor.transform.position }, 45f, 130f, out spot) : SupplySpots.Choose(out spot);
            problem = "Não achei um lugar aberto. Tente de novo ou vá para outro canto.";
            if (!found) return null;
            problem = null;
            SupplyData drop = ServerLaunch(spot, Random.Range(0, SupplyLoot.originCount), false);
            return "chamou uma carga " + SupplyLoot.OriginOf(drop.origin) + ", " + SupplySpots.Region(spot) + ".";
        }
    }
}
