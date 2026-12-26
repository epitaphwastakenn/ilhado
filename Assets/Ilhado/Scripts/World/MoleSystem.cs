using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class MoleSystem : NetworkBehaviour
    {
        sealed class Run
        {
            public int seed;
            public float hull;
            public float shared;
            public float nextShare;
            public float nextTick;
            public bool opened;
            public bool finished;
            public string owner;
            public readonly Dictionary<BossBase, float> dealt = new Dictionary<BossBase, float>();
            public readonly Dictionary<StructurePiece, float> spent = new Dictionary<StructurePiece, float>();
            public readonly Dictionary<Component, float> touched = new Dictionary<Component, float>();
        }

        sealed class Call
        {
            public ulong client;
            public Vector3 target;
            public CaveLayout cave;
            public MoleRoute route;
            public float at;
        }

        public const string itemId = "toupeira";
        public const float callSeconds = AirstrikeSystem.callSeconds;
        const float tickSeconds = 0.2f;

        public float hull = 1800f;
        public float headArmor = 0.55f;
        public float explosiveScale = 3f;
        public float drillDamage = 85f;
        public float sideDamage = 14f;
        public float burstDamage = 90f;
        public float blastDamage = 260f;
        public float blastReach = 13f;
        public float siegeDamage = 4950f;
        public float siegeEdge = 3f;
        public float doorDamage = 260f;
        public float creatureScale = 3f;
        public float bossShare = 0.2f;
        public int maxMoles = 3;

        [NonSerialized] public NetworkList<MoleData> moles = new NetworkList<MoleData>();

        readonly List<Run> runs = new List<Run>();
        readonly List<Call> calls = new List<Call>();
        readonly Dictionary<int, MolePath> paths = new Dictionary<int, MolePath>();

        public static MoleSystem instance { get; private set; }

        public float clock => IsSpawned && NetworkManager != null ? (float)NetworkManager.ServerTime.Time : 0f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => instance = null;

        public override void OnNetworkSpawn()
        {
            instance = this;
            if (!IsServer || Game.save == null) return;
            Game.save.capturing += OnCapturing;
            Game.save.playerRenamed += OnRenamed;
        }

        public override void OnNetworkDespawn()
        {
            if (Game.save != null)
            {
                Game.save.capturing -= OnCapturing;
                Game.save.playerRenamed -= OnRenamed;
            }
            if (instance == this) instance = null;
            runs.Clear();
            calls.Clear();
            paths.Clear();
            refunds.Clear();
            restored = false;
            ClearShows();
        }

        public MolePath PathOf(MoleData mole)
        {
            if (paths.TryGetValue(mole.seed, out MolePath path)) return path;
            if (Game.terrain == null || !Game.terrain.isGenerated) return null;
            path = new MolePath(mole);
            paths[mole.seed] = path;
            return path;
        }

        public string Busy(CaveLayout cave)
        {
            int active = calls.Count;
            for (int i = 0; i < moles.Count; i++)
            {
                MoleData mole = moles[i];
                MolePath path = PathOf(mole);
                if (path == null || clock - mole.time > MolePlan.EndOf(mole, path.run) + 1f) continue;
                active++;
                int index = Game.terrain.CaveIndexAt(mole.target + Vector3.up * 1.3f);
                if (cave != null && index >= 0 && Game.terrain.caves[index] == cave) return "Já tem uma Toupeira cavando para cá";
            }
            return active >= maxMoles ? "Todas as Toupeiras estão cavando. Tente daqui a pouco" : null;
        }

        string Crossed(Vector3 floor)
        {
            for (int i = 0; i < moles.Count; i++)
            {
                MoleData mole = moles[i];
                MolePath path = PathOf(mole);
                if (path == null || clock - mole.time > MolePlan.EndOf(mole, path.run) + 1f) continue;
                if ((mole.target - floor).sqrMagnitude < 14f * 14f) return "Já tem uma Toupeira cavando para cá";
            }
            return null;
        }

        public void RequestDrill(Vector3 target, Vector3 from)
        {
            if (IsSpawned) DrillRpc(target, from);
        }

        [Rpc(SendTo.Server)]
        void DrillRpc(Vector3 target, Vector3 from, RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            string refusal = ServerCall(player, target, from);
            if (refusal != null && player != null && player.inventory != null) player.inventory.ServerNotify(refusal, true);
        }

        public string ServerCall(PlayerAgent player, Vector3 target) => ServerCall(player, target, player != null ? player.transform.position : target);

        public string ServerCall(PlayerAgent player, Vector3 target, Vector3 from)
        {
            if (!IsServer || player == null || !player.isAlive || player.inventory == null) return "Você não pode chamar a Toupeira agora";
            if (!float.IsFinite(target.x) || !float.IsFinite(target.y) || !float.IsFinite(target.z)) return "Alvo inválido";
            if (player.inventory.heldItem == null || player.inventory.heldItem.id != itemId) return "Segure o marcador da Toupeira";
            if ((target - player.transform.position).sqrMagnitude > (MolePlan.maxRange + 8f) * (MolePlan.maxRange + 8f)) return "Longe demais: chegue mais perto";
            if (!float.IsFinite(from.sqrMagnitude) || (from - player.transform.position).sqrMagnitude > 16f) from = player.transform.position;
            string refusal = Survey(target, from, out Vector3 floor, out CaveLayout cave, out MoleRoute route);
            if (refusal != null) return refusal;
            for (int i = 0; i < calls.Count; i++)
            {
                if (calls[i].client == player.OwnerClientId) return "A Toupeira já foi chamada";
            }
            calls.Add(new Call { client = player.OwnerClientId, target = floor, cave = cave, route = route, at = clock + callSeconds });
            CallRpc(player.OwnerClientId);
            return null;
        }

        public string Survey(Vector3 spot, Vector3 caller, out Vector3 floor, out CaveLayout cave, out MoleRoute route)
        {
            route = default;
            if (!MoleScout.Settle(spot, out floor, out cave))
            {
                if (Game.terrain == null || !Game.terrain.hasCeiling) return "Só funciona debaixo da terra: marque dentro de uma caverna";
                floor = new Vector3(spot.x, Game.terrain.GetHeight(spot.x, spot.z), spot.z);
                string barred = MoleScout.Barred(floor) ?? Busy(null) ?? Crossed(floor);
                if (barred != null) return barred;
                return MoleScout.Surface(floor, caller, out route) ? null : "A Toupeira não cabe aqui: marque um chão mais aberto";
            }
            string blocked = MoleScout.Blocked(floor, cave) ?? Busy(cave);
            if (blocked != null) return blocked;
            return MoleScout.Find(cave, floor, caller, out route) ? null : "A rocha em volta é fina demais. Marque outro ponto";
        }

        void Update()
        {
            if (!IsSpawned) return;
            float now = clock;
            if (IsServer && Game.worldReady)
            {
                Restore();
                Repay();
                ServeCalls(now);
                ServeMoles(now);
            }
            if (Game.worldReady) UpdateShows(now);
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
                string refusal = Busy(call.cave);
                if (refusal != null)
                {
                    player.inventory.ServerNotify(refusal, true);
                    continue;
                }
                if (!player.inventory.ServerConsume(Game.items.IndexOf(itemId), 1))
                {
                    player.inventory.ServerNotify("O sinal caiu: cadê o marcador?", true);
                    continue;
                }
                ServerLaunch(call.client, call.cave, call.target, call.route);
            }
        }

        public MoleData ServerLaunch(ulong client, CaveLayout cave, Vector3 floor, MoleRoute route)
        {
            MoleData mole = MoleScout.Mark(client, cave, floor, route);
            mole.seed = Random.Range(1, 1000000);
            mole.time = clock;
            Enlist(mole);
            return mole;
        }

        void Enlist(MoleData mole)
        {
            PlayerAgent owner = Game.FindPlayer(mole.caller);
            moles.Add(mole);
            runs.Add(new Run { seed = mole.seed, hull = hull * mole.health01, shared = mole.health01, owner = owner != null ? owner.displayName : string.Empty });
        }

        Run RunOf(int seed)
        {
            for (int i = 0; i < runs.Count; i++)
            {
                if (runs[i].seed == seed) return runs[i];
            }
            return null;
        }

        int IndexOf(int seed)
        {
            for (int i = 0; i < moles.Count; i++)
            {
                if (moles[i].seed == seed) return i;
            }
            return -1;
        }
    }
}
