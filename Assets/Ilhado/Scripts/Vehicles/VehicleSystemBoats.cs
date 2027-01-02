using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class VehicleSystem
    {
        public const int boatMost = 12;
        const string boatKey = "barco-";

        static readonly string[] moored = { BoatBook.row, BoatBook.speed, BoatBook.row, BoatBook.sail, BoatBook.trawler, BoatBook.ski, BoatBook.row, BoatBook.speed };
        static readonly string[] beached = { BoatBook.sail, BoatBook.trawler, BoatBook.ski, BoatBook.row, BoatBook.speed, BoatBook.row };

        List<VehicleSpot> BoatSpots()
        {
            var spots = new List<VehicleSpot>();
            int world = Game.terrain != null ? Game.terrain.seed & 0x7fffffff : 0;
            IReadOnlyList<VehicleSpot> given = Game.pois.vehicleSpots;
            for (int i = 0; i < given.Count; i++)
            {
                if (GroupOf(given[i].kind) != VehicleGroup.Boat) continue;
                VehicleSpot spot = given[i];
                if (spot.kind == BoatBook.any) spot.kind = moored[(int)(Roll(world, 300 + i) * moored.Length) % moored.Length];
                spots.Add(spot);
            }
            IReadOnlyList<SeaBerth> berths = SeaMap.berths;
            int piers = 0;
            int shores = 0;
            for (int i = 0; i < berths.Count; i++)
            {
                SeaBerth berth = berths[i];
                string kind = berth.pier ? moored[piers++ % moored.Length] : beached[shores++ % beached.Length];
                float yaw = Mathf.Atan2(berth.seaward.x, berth.seaward.z) * Mathf.Rad2Deg;
                spots.Add(new VehicleSpot { kind = kind, key = boatKey + i, position = berth.position, rotation = Quaternion.Euler(0f, yaw, 0f), seed = world % 99991 * 7 + i * 131 + 17, poi = -1 });
            }
            if (Game.terrain.biome == Biome.Cavern) LakeSpots(spots, world);
            return spots;
        }

        static void LakeSpots(List<VehicleSpot> spots, int world)
        {
            TerrainGenerator terrain = Game.terrain;
            int made = 0;
            for (int i = 0; i < 1600 && made < 2; i++)
            {
                float angle = i * 2.39996f + Roll(world, 410) * 6f;
                float away = Mathf.Sqrt((i + 0.5f) / 1600f) * (terrain.boundaryRadius - 12f);
                var point = new Vector3(Mathf.Cos(angle) * away, terrain.seaLevel, Mathf.Sin(angle) * away);
                if (terrain.DryAt(point.x, point.z) || !LakeRoom(point, 9f, 1.1f) || LakeRoom(point, 24f, 0.2f)) continue;
                bool close = false;
                for (int k = 0; k < spots.Count; k++) close |= (spots[k].position - point).sqrMagnitude < 14400f;
                if (close) continue;
                spots.Add(new VehicleSpot { kind = BoatBook.row, key = boatKey + "lago-" + made, position = point, rotation = Quaternion.Euler(0f, Roll(world, 420 + made) * 360f, 0f), seed = world % 99991 + made * 97, poi = -1 });
                made++;
            }
        }

        static bool LakeRoom(Vector3 point, float reach, float depth)
        {
            for (int i = 0; i < 8; i++)
            {
                Vector3 edge = point + Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward * reach;
                if (SeaMap.DepthAt(edge) < depth) return false;
            }
            return true;
        }

        void CollectBoats(List<VehicleSave> saved)
        {
            List<VehicleSpot> spots = BoatSpots();
            for (int i = 0; i < saved.Count; i++)
            {
                if (GroupOf(saved[i].kind) != VehicleGroup.Boat || PrefabOf(saved[i].kind) == null || FindEntry(saved[i].spot) != null) continue;
                for (int k = 0; k < spots.Count; k++)
                {
                    if (spots[k].key != saved[i].spot) continue;
                    entries.Add(new Entry { spot = spots[k], kind = saved[i].kind });
                    break;
                }
            }
        }

        public int PlanBoats()
        {
            int made = 0;
            List<VehicleSpot> spots = BoatSpots();
            for (int i = 0; i < spots.Count && CountAlive(VehicleGroup.Boat) < boatMost; i++)
            {
                if (PrefabOf(spots[i].kind) == null || FindEntry(spots[i].key) != null) continue;
                if (Place(new Entry { spot = spots[i], kind = spots[i].kind })) made++;
            }
            return made;
        }

        bool SpawnBoat(Entry entry, bool unseen)
        {
            Vector3 position = entry.spot.position;
            if (Game.terrain == null || !BoatRoom(entry.kind, ref position, entry.spot.rotation) || unseen && Noticed(position)) return false;
            Vehicle made = LaunchBoat(entry.kind, position, entry.spot.rotation, Roll(entry.spot.seed, 2), Roll(entry.spot.seed, 3), Roll(entry.spot.seed, 5));
            if (made == null) return false;
            entry.live = made;
            entry.destroyed = false;
            made.spotKey = entry.spot.key;
            if (made is VehicleBoat boat && entry.kind == BoatBook.row && Roll(entry.spot.seed, 7) < 0.34f) boat.ServerFitMotor(BoatBook.rowTank * Roll(entry.spot.seed, 8) * 0.6f);
            return true;
        }

        Vehicle LaunchBoat(string kind, Vector3 position, Quaternion rotation, float condition, float tank, float coat)
        {
            Vehicle prefab = PrefabOf(kind);
            if (prefab == null) return null;
            Swatch paint = prefab.paints.Length > 0 ? prefab.paints[Mathf.Min(prefab.paints.Length - 1, (int)(coat * prefab.paints.Length))] : default;
            Vehicle made = Spawn(kind, position, rotation, paint);
            if (made == null) return null;
            made.ServerSetup(Mathf.Lerp(0.6f, 1f, condition) * made.maxHealth, Mathf.Lerp(0.2f, 0.65f, tank) * made.tankLiters);
            if (made is VehicleBoat boat) boat.ServerHold(BoatHold.resting, position + rotation * Vector3.forward * (boat.spec.length * 0.5f));
            return made;
        }

        static bool BoatRoom(string kind, ref Vector3 position, Quaternion rotation)
        {
            BoatSpec spec = BoatBook.Of(kind);
            if (spec == null) return false;
            float low = -spec.keel;
            float high = spec.board + 0.7f;
            var half = new Vector3(spec.beam * 0.5f + 0.35f, (high - low) * 0.5f, spec.length * 0.5f + 0.5f);
            Vector3 first = position;
            for (int i = 0; i < 54; i++)
            {
                float aside = i % 3 == 0 ? 0f : i % 3 == 1 ? 4.5f : -4.5f;
                position = first + rotation * new Vector3(aside, 0f, i / 3 * 1.6f);
                position.y = Game.terrain.seaLevel;
                float bow = SeaMap.DepthAt(position + rotation * Vector3.forward * spec.length * 0.5f);
                float back = SeaMap.DepthAt(position - rotation * Vector3.forward * spec.length * 0.5f);
                if (Mathf.Min(bow, back) < spec.keel + 0.15f) continue;
                if (!Physics.CheckBox(position + Vector3.up * ((high + low) * 0.5f), half, rotation, Layers.groundMask | Layers.vehicleMask, QueryTriggerInteraction.Ignore)) return true;
            }
            return false;
        }

        public void AskLaunch(Vector3 spot, float yaw) => LaunchRpc(spot, yaw);

        [Rpc(SendTo.Server)]
        void LaunchRpc(Vector3 spot, float yaw, RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || !player.isAlive || player.inventory == null || player.inventory.heldItem == null || !Vehicle.IsFinite(spot) || float.IsNaN(yaw)) return;
            string kind = BoatBook.FromVoucher(player.inventory.heldItem.id);
            if (kind == null || (spot - player.transform.position).sqrMagnitude > 900f) return;
            Vector3 place = spot;
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            if (!BoatRoom(kind, ref place, turn) || (place - player.transform.position).sqrMagnitude > 1600f)
            {
                Game.chat.ServerNotify(player.OwnerClientId, "Aqui não cabe: procure água mais funda e livre", UiTheme.bad);
                return;
            }
            if (!player.inventory.ServerConsume(Game.items.IndexOf(player.inventory.heldItem.id), 1)) return;
            Vehicle made = LaunchBoat(kind, place, turn, 1f, 0.5f, Random.value);
            if (made == null) return;
            made.spotKey = adminKey + System.Guid.NewGuid().ToString("N").Substring(0, 12);
            entries.Add(new Entry { kind = kind, live = made, spot = new VehicleSpot { kind = kind, key = made.spotKey, position = place, rotation = turn, seed = Random.Range(0, int.MaxValue), poi = -1 } });
            Game.chat.ServerNotify(player.OwnerClientId, made.displayName + " na água. Boa viagem!", UiTheme.good);
            LaunchedRpc(place);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void LaunchedRpc(Vector3 place)
        {
            WaterFx.Splash(place, 0.9f);
            Sfx.PlayAt(SfxId.SplashBig, place, 0.8f);
        }

        public Vehicle ServerSpawnBoat(string kind, Vector3 position, float yaw)
        {
            if (!IsServer) return null;
            Vehicle made = LaunchBoat(kind, position, Quaternion.Euler(0f, yaw, 0f), 1f, 1f, 0f);
            if (made == null) return null;
            made.spotKey = adminKey + System.Guid.NewGuid().ToString("N").Substring(0, 12);
            entries.Add(new Entry { kind = kind, live = made, spot = new VehicleSpot { kind = kind, key = made.spotKey, position = position, rotation = made.transform.rotation, seed = 1, poi = -1 } });
            return made;
        }
    }
}
