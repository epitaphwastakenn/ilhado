using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class VehicleBoat
    {
        const float rideRange = 22f;
        const float chairReach = 2.1f;
        const float deckReach = 2.4f;

        static readonly Collider[] crowd = new Collider[8];

        public Transform[] stands = new Transform[0];
        public Transform[] ladders = new Transform[0];
        public Transform bunk;

        public NetworkVariable<FixedString32Bytes> sleeper = new NetworkVariable<FixedString32Bytes>();

        readonly DeckRide rides = new DeckRide();
        float nextTell;

        public bool localAboard => rides.riding;

        void TellRide()
        {
            if (!rides.riding || Time.time < nextTell || Game.players.Count < 2) return;
            PlayerAgent player = Game.localPlayer;
            if (player == null) return;
            nextTell = Time.time + 0.08f;
            RiderRpc(player.OwnerClientId, transform.InverseTransformPoint(player.transform.position));
        }

        [Rpc(SendTo.NotMe, InvokePermission = RpcInvokePermission.Everyone, Delivery = RpcDelivery.Unreliable)]
        void RiderRpc(ulong rider, Vector3 local, RpcParams rpcParams = default)
        {
            if (local.sqrMagnitude < 400f && IsFinite(local)) DeckRiders.Note(rider, transform, local);
        }

        public bool Aboard(PlayerAgent player, out Vector3 local)
        {
            local = default;
            if (player == null || !player.isAlive || player.seat != null && player.seat.isLinked) return false;
            if (!player.isLocal) return DeckRiders.On(player.OwnerClientId, transform, out local);
            if (!rides.riding) return false;
            local = transform.InverseTransformPoint(player.transform.position);
            return true;
        }

        protected override bool Spares(PlayerAgent player)
        {
            if (player.seat != null && player.seat.isLinked || Aboard(player, out _)) return true;
            Vector3 local = transform.InverseTransformPoint(player.transform.position);
            return holdsCrew && local.y > 0.1f && Mathf.Abs(local.x) < spec.beam * 0.5f && Mathf.Abs(local.z) < spec.length * 0.5f;
        }

        bool FreeStand(Vector3 near, out Vector3 spot)
        {
            spot = transform.TransformPoint(new Vector3(0f, spec.board, 0f));
            float best = float.MaxValue;
            for (int i = 0; i < stands.Length; i++)
            {
                if (stands[i] == null) continue;
                Vector3 place = stands[i].position + Vector3.up * 0.08f;
                float away = (place - near).sqrMagnitude;
                if (Physics.OverlapCapsuleNonAlloc(place + Vector3.up * 0.5f, place + Vector3.up * 1.4f, 0.3f, crowd, Layers.playerMask, QueryTriggerInteraction.Ignore) > 1) away += 9f;
                if (away >= best) continue;
                best = away;
                spot = place;
            }
            return best < float.MaxValue;
        }

        public override bool Settles(int seat, out Vector3 spot)
        {
            spot = default;
            if (!holdsCrew || isTipped) return false;
            Vector3 near = seat >= 0 && seat < seats.Length && seats[seat].anchor != null ? seats[seat].anchor.position : transform.position;
            return FreeStand(near, out spot);
        }

        public override bool FindExit(int index, out Vector3 point)
        {
            if (Settles(index, out point)) return true;
            Vector3 from = index >= 0 && index < seats.Length && seats[index].anchor != null ? seats[index].anchor.position : transform.position;
            if (DryExit(from, out point)) return true;
            Vector3 local = transform.InverseTransformPoint(from);
            float side = local.x < 0f ? -1f : 1f;
            point = transform.TransformPoint(new Vector3(side * (spec.beam * 0.5f + 0.55f), 0f, local.z));
            float level = SurfaceAt(point.x, point.z);
            float floor = Game.terrain != null ? Game.terrain.GetHeight(point.x, point.z) : level - 3f;
            point.y = Mathf.Max(floor + 0.1f, level - 1.5f);
            return true;
        }

        bool Ashore(PlayerAgent viewer, out Vector3 land)
        {
            land = default;
            return speed < 2f && DryExit(viewer.transform.position + Vector3.up * 0.4f, out land);
        }

        bool DryExit(Vector3 from, out Vector3 point)
        {
            point = from;
            float best = float.MaxValue;
            float level = SurfaceAt(from.x, from.z);
            Vector3 high = from + Vector3.up * 1.1f;
            for (int i = 0; i < 24; i++)
            {
                float reach = i < 12 ? 1.1f + spec.beam * 0.5f : 2.3f + spec.beam * 0.5f;
                Vector3 over = high + Quaternion.Euler(0f, transform.eulerAngles.y + i * 30f, 0f) * Vector3.right * reach;
                if (Physics.Linecast(high, over, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                if (!Physics.Raycast(over, Vector3.down, out RaycastHit hit, 2.8f, Layers.groundMask, QueryTriggerInteraction.Ignore) || hit.normal.y < 0.7f || hit.point.y < level - 0.7f) continue;
                Vector3 feet = hit.point + Vector3.up * 0.06f;
                if (Physics.CheckCapsule(feet + Vector3.up * 0.46f, feet + Vector3.up * 1.4f, exitRadius, Layers.groundMask | Layers.vehicleHullMask, QueryTriggerInteraction.Ignore)) continue;
                float away = (feet - from).sqrMagnitude + (hit.point.y < level + 0.05f ? 3f : 0f);
                if (away >= best) continue;
                best = away;
                point = feet;
            }
            return best < float.MaxValue;
        }

        public override int PickSeat(Vector3 from)
        {
            if (!holdsCrew) return base.PickSeat(from);
            PlayerAgent near = null;
            for (int i = 0; i < Game.players.Count; i++) if (Game.players[i] != null && (Game.players[i].eyePosition - from).sqrMagnitude < 0.01f) near = Game.players[i];
            bool inside = near != null && Aboard(near, out _);
            int best = -1;
            float nearest = inside ? chairReach * chairReach : float.MaxValue;
            for (int i = 0; i < seats.Length; i++)
            {
                if (!seats[i].isFree || seats[i].anchor == null) continue;
                float away = (seats[i].anchor.position + Vector3.up * 0.4f - from).sqrMagnitude - (i == 0 ? 0.8f : 0f);
                if (away >= nearest) continue;
                nearest = away;
                best = i;
            }
            return best;
        }

        public override string GetPrompt(PlayerAgent viewer)
        {
            if (isWreck || isTipped) return base.GetPrompt(viewer);
            if (ServicePrompt(viewer) is string service) return service;
            if (FitsMotor(viewer)) return "[E] Encaixar o motor de popa";
            if (Climbs(viewer)) return "[E] Subir a bordo";
            if (Stranded()) return "[E] Empurrar para a água";
            if (!holdsCrew || !Aboard(viewer, out _)) return base.GetPrompt(viewer);
            int seat = PickSeat(viewer.eyePosition);
            if (!IsAllowed(viewer)) return displayName + ": trancada";
            if (seat < 0) return Ashore(viewer, out _) ? "[E] Desembarcar" : null;
            return seat == 0 ? isSail ? "[E] Pegar o leme" : "[E] Pilotar " + displayName : "[E] Sentar: " + seats[seat].title;
        }

        public override void Interact(PlayerAgent viewer)
        {
            if (!CanInteract(viewer)) return;
            if (isTipped || ServicePrompt(viewer) != null)
            {
                base.Interact(viewer);
                return;
            }
            if (FitsMotor(viewer))
            {
                FitRpc();
                return;
            }
            if (Climbs(viewer))
            {
                ClimbAboard(viewer);
                return;
            }
            if (Stranded())
            {
                ShoveRpc();
                return;
            }
            if (holdsCrew && Aboard(viewer, out _) && PickSeat(viewer.eyePosition) < 0)
            {
                if (Ashore(viewer, out Vector3 land)) viewer.motor.Teleport(land, viewer.motor.yaw);
                return;
            }
            base.Interact(viewer);
        }

        bool Climbs(PlayerAgent viewer) => holdsCrew && viewer != null && viewer.motor != null && !Aboard(viewer, out _) && viewer.transform.position.y < transform.position.y + spec.board - 0.2f;

        void ClimbAboard(PlayerAgent viewer)
        {
            if (!IsAllowed(viewer))
            {
                GameEvents.Notify(displayName + (feminine ? " trancada" : " trancado"), UiTheme.bad);
                return;
            }
            Vector3 near = viewer.transform.position;
            Vector3 spot = default;
            float best = float.MaxValue;
            for (int i = 0; i < ladders.Length; i++)
            {
                float away = ladders[i] != null ? (ladders[i].position - near).sqrMagnitude : float.MaxValue;
                if (away >= best) continue;
                best = away;
                spot = ladders[i].position + Vector3.up * 0.1f;
            }
            if (best == float.MaxValue && !FreeStand(near, out spot)) return;
            viewer.motor.Teleport(spot, viewer.motor.yaw);
            Sfx.PlayAt(SfxId.Splash, near, 0.4f, 1.2f);
        }

        bool Stranded() => !hasPassengers && aroundGround && !isTipped;

        bool aroundGround
        {
            get
            {
                TerrainGenerator terrain = Game.terrain;
                if (terrain == null || !terrain.isGenerated) return false;
                Vector3 here = transform.position;
                return SurfaceAt(here.x, here.z) - here.y < -spec.draft * 0.55f || WaterDepthHere() < spec.keel * 0.5f;
            }
        }

        [Rpc(SendTo.Server)]
        void ShoveRpc(RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || !player.isAlive || !Stranded() || !ServerInReach(player)) return;
            ServerHold(BoatHold.loose, default);
            Wake();
            pushUntil = Time.time + 1.6f;
            aground = true;
            Sfx.PlayAt(SfxId.Land, transform.position, 0.5f, 0.7f);
        }

        bool FitsMotor(PlayerAgent viewer) => spec.kind == BoatBook.row && !motorFitted.Value && HoldsItem(viewer, BoatBook.motorItem);

        static bool HoldsItem(PlayerAgent player, string id) => player != null && player.inventory != null && player.inventory.heldItem != null && player.inventory.heldItem.id == id;

        [Rpc(SendTo.Server)]
        void FitRpc(RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || !player.isAlive || !FitsMotor(player) || !ServerInReach(player) || !player.inventory.ServerConsume(Game.items.IndexOf(BoatBook.motorItem), 1)) return;
            ServerFitMotor(BoatBook.rowTank * 0.4f);
            ServiceFxRpc(player.eyePosition, false);
            Tell(player, "Motor encaixado. Já vem com um pouco de gasolina.", UiTheme.good);
        }

        public static bool Angler(PlayerAgent player) => player.seat != null && player.seat.isSeated && player.seat.canShoot && player.seat.vehicle is VehicleBoat;

        public string BunkPrompt(PlayerAgent viewer)
        {
            string name = sleeper.Value.ToString();
            if (BuildingSystem.SameName(name, viewer.displayName)) return "Sua cama a bordo · ponto de renascer";
            return !IsAllowed(viewer) ? "Cama" : "[E] Dormir a bordo: renascer neste barco";
        }

        public bool BunkOpen(PlayerAgent viewer) => bunk != null && isRunnable && viewer != null && viewer.isAlive && IsAllowed(viewer) && !BuildingSystem.SameName(sleeper.Value.ToString(), viewer.displayName);

        [Rpc(SendTo.Server)]
        public void BunkRpc(RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || !BunkOpen(player) || !InReach(player, boardRange)) return;
            if (Game.building != null) Game.building.ServerForgetBed(player.displayName);
            ServerForgetBunk(player.displayName);
            sleeper.Value = BuildingSystem.ToFixed32(player.displayName);
            Tell(player, "Você vai renascer na cama deste barco", UiTheme.good);
        }

        public static void ServerForgetBunk(string playerName)
        {
            for (int i = 0; i < fleet.Count; i++) if (fleet[i].IsServer && BuildingSystem.SameName(fleet[i].sleeper.Value.ToString(), playerName)) fleet[i].sleeper.Value = default;
        }

        public static Vector3? BunkOf(string playerName)
        {
            for (int i = 0; i < fleet.Count; i++)
            {
                VehicleBoat boat = fleet[i];
                if (boat != null && boat.isRunnable && !boat.isTipped && BuildingSystem.SameName(boat.sleeper.Value.ToString(), playerName) && boat.FreeStand(boat.bunk != null ? boat.bunk.position : boat.transform.position, out Vector3 spot)) return spot;
            }
            return null;
        }
    }
}
