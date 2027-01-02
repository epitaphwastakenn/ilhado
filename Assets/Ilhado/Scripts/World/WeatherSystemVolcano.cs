using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    public partial class WeatherSystem
    {
        const float lavaBeat = 0.45f;
        const float lavaHurt = 11f;
        const float lavaBeast = 30f;
        const float lavaWheels = 38f;
        const float bombHurt = 58f;
        const float bombWoodShare = 0.16f;
        const float lavaWoodShare = 0.05f;
        const float woodFloor = 0.3f;
        const float chipReach = 4.5f;

        [NonSerialized] public NetworkVariable<int> mined = new NetworkVariable<int>();

        readonly List<StructurePiece> scalded = new List<StructurePiece>();
        readonly List<BurnPlant> scorched = new List<BurnPlant>();
        readonly Dictionary<ulong, float> chippedAt = new Dictionary<ulong, float>();
        float bombClock = -1f;
        float lavaTimer;
        float scorchTimer;
        double volcanoNoticed = -1.0;

        public int bombHits { get; private set; }

        public static bool canErupt => Volcano.Survey();

        static bool Contested()
        {
            for (int i = 0; i < ChallengeAltar.all.Count; i++)
            {
                ChallengeAltar altar = ChallengeAltar.all[i];
                if (altar != null && (altar.phase == AltarState.Summoning || altar.phase == AltarState.Active) && Volcano.Distance(altar.transform.position) < VolcanoPlan.reachMost) return true;
            }
            return false;
        }

        bool Erupting(WeatherNow current) => current.kind == WeatherKind.Eruption && age >= 0f && age < current.duration + VolcanoPlan.linger;

        void TickVolcano(float dt)
        {
            WeatherNow current = now.Value;
            if (!Erupting(current) || !Volcano.Survey())
            {
                if (Volcano.isLive) Volcano.Clear();
                bombClock = -1f;
                return;
            }
            if (!Volcano.isLive || Volcano.start != current.start)
            {
                Volcano.Begin(current.start, current.heading);
                bombClock = age;
            }
            Volcano.Tick(age, current.duration);
            Whisper();
            if (IsServer) Scald(dt);
        }

        void Whisper()
        {
            if (!Volcano.depositsReady || volcanoNoticed == Volcano.start) return;
            volcanoNoticed = Volcano.start;
            if (age < now.Value.duration + VolcanoPlan.readyAfter + 8f && Volcano.front > 0.4f && Volcano.deposits.Count > 0) GameEvents.Notify("O vulcão se acalmou. Sobrou obsidiana na beira da lava: leve uma picareta.", UiTheme.good);
        }

        void Scald(float dt)
        {
            float seconds = Volcano.age;
            for (int i = 0; i < Volcano.bombs.Length; i++)
            {
                VolcanoBomb bomb = Volcano.bombs[i];
                if (bomb.launch > seconds) break;
                if (bomb.size <= 0f || bomb.launch > Volcano.duration - 8f || bomb.hitAt <= bombClock || bomb.hitAt > seconds) continue;
                Strike(bomb);
            }
            bombClock = seconds;
            if (!Volcano.burns) return;
            lavaTimer -= dt;
            if (lavaTimer <= 0f)
            {
                lavaTimer = lavaBeat;
                Burn();
            }
            scorchTimer -= dt;
            if (scorchTimer > 0f || Volcano.front <= 0f) return;
            scorchTimer = 1f;
            for (int i = 0; i < Volcano.flows.Count; i++) Sweep(Volcano.flows[i]);
        }

        void Strike(VolcanoBomb bomb)
        {
            bombHits++;
            Vector3 point = Volcano.Roofed(bomb) + Vector3.up * 0.4f;
            float radius = VolcanoPlan.blastRadius * bomb.size;
            var info = new DamageInfo(bombHurt * bomb.size, point, Vector3.up, DamageSource.Volcano);
            DamageSystem.Explode(point, radius, bombHurt * bomb.size, 0f, info, false);
            Batter(point, radius, bombWoodShare * bomb.size);
            if (bomb.smoulders) FireSystem.ServerSmoulder(point, radius);
        }

        void Batter(Vector3 point, float radius, float share)
        {
            if (Game.building == null) return;
            Game.building.QueryNearby(point, radius, scalded);
            for (int i = 0; i < scalded.Count; i++)
            {
                StructurePiece piece = scalded[i];
                if (piece == null || !piece.isAlive || piece.tier != BuildTier.Wood || piece.kind == PieceKind.Placeable || Mathf.Abs(piece.transform.position.y - point.y) > radius + 3f) continue;
                piece.ServerBatter(share, woodFloor);
            }
        }

        void Burn()
        {
            for (int i = Game.players.Count - 1; i >= 0; i--)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || !player.IsSpawned || !player.isAlive || player.vitals == null || player.seat != null && player.seat.isLinked) continue;
                Vector3 feet = player.transform.position;
                if (Volcano.InLava(feet)) Sear(player.vitals, feet, lavaHurt);
            }
            for (int i = Vehicle.all.Count - 1; i >= 0; i--)
            {
                Vehicle vehicle = Vehicle.all[i];
                if (vehicle == null || !vehicle.IsSpawned || Volcano.Distance(vehicle.transform.position) > 480f) continue;
                if (Volcano.InLava(vehicle.transform.position)) Sear(vehicle, vehicle.transform.position, lavaWheels);
            }
            if (Game.enemies == null) return;
            IReadOnlyList<Enemy> active = Game.enemies.active;
            for (int i = active.Count - 1; i >= 0; i--)
            {
                if (i >= active.Count || active[i] == null || !active[i].isAlive) continue;
                Vector3 feet = active[i].transform.position;
                if (Volcano.Distance(feet) < 480f && Volcano.InLava(feet)) Sear(active[i], feet, lavaBeast);
            }
        }

        static void Sear(IDamageable target, Vector3 feet, float amount) => DamageSystem.Apply(target, new DamageInfo(amount * (1f - Volcano.cool), feet + Vector3.up * 0.3f, Vector3.up, DamageSource.Volcano));

        void Sweep(VolcanoFlow flow)
        {
            float head = flow.length * Volcano.front;
            if (head < 12f) return;
            bool moving = Volcano.front < 1f && Volcano.age < Volcano.duration;
            Vector3 tip = flow.At(head, out Vector3 way);
            float half = flow.Half(head);
            if (moving && Random.value < 0.3f) FireSystem.ServerSmoulder(tip, half + 1.5f);
            FireSystem fires = FireSystem.instance;
            if (moving && fires != null && fires.isReady && Game.resources != null)
            {
                fires.plants.Near(tip, half + 1f, scorched);
                for (int i = 0; i < scorched.Count; i++)
                {
                    ResourceNode node = scorched[i].node;
                    if (node != null && node.kind == ResourceKind.Wood && !node.isDepleted) Game.resources.ServerFell(node.nodeId, way.normalized);
                }
            }
            for (float spot = Mathf.Floor(Volcano.age) % 2f * 6f; spot < head; spot += 12f) Batter(flow.At(spot, out _), flow.Half(spot) + 2.5f, lavaWoodShare);
        }

        public bool Mined(int index) => (mined.Value & 1 << index) != 0;

        [Rpc(SendTo.Server)]
        public void ChipRpc(int index, RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || !player.isAlive || !Volcano.depositsReady || index < 0 || index >= Volcano.deposits.Count || Mined(index) || !CanChip(player)) return;
            if (Volcano.deposits[index].share > Volcano.front) return;
            Vector3 place = Volcano.deposits[index].position;
            if ((player.transform.position - place).sqrMagnitude > chipReach * chipReach) return;
            if (chippedAt.TryGetValue(player.OwnerClientId, out float last) && Time.time - last < 1f) return;
            chippedAt[player.OwnerClientId] = Time.time;
            mined.Value |= 1 << index;
            Vector3 top = place + Vector3.up * 0.8f;
            ResourceSystem.GiveShown(player, VolcanoDeposit.itemId, Random.Range(2, 5), top);
            ResourceSystem.GiveShown(player, "metal", Random.Range(5, 11), top);
            if (Random.value < 0.5f) ResourceSystem.GiveShown(player, "polvora", Random.Range(3, 8), top);
        }

        public static bool CanChip(PlayerAgent player) => player != null && player.weapon != null && player.weapon.heldWeapon != null && ResourceSystem.CanGather(player.weapon.heldWeapon, ResourceKind.Metal);
    }
}
