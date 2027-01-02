using UnityEngine;

namespace Ilhado
{
    public abstract partial class Vehicle
    {
        public const float exitRadius = 0.34f;
        public const float exitHeight = 1.75f;

        static readonly Collider[] exitHits = new Collider[16];
        static readonly RaycastHit[] exitRays = new RaycastHit[8];

        public bool hasPassengers
        {
            get
            {
                for (int i = 0; i < seats.Length; i++)
                {
                    if (seats[i].occupant != null) return true;
                }
                return false;
            }
        }

        public virtual int PickSeat(Vector3 from)
        {
            if (seats.Length == 0) return -1;
            if (seats[0].isFree) return 0;
            int best = -1;
            float nearest = float.MaxValue;
            for (int i = 1; i < seats.Length; i++)
            {
                if (!seats[i].isFree || seats[i].anchor == null) continue;
                float distance = (seats[i].anchor.position - from).sqrMagnitude;
                if (distance >= nearest) continue;
                nearest = distance;
                best = i;
            }
            return best;
        }

        internal void Bind(int index, PlayerAgent agent)
        {
            if (index < 0 || index >= seats.Length) return;
            seats[index].occupant = agent;
            Sfx.PlayAt(SfxId.CarDoor, seats[index].anchor.position, 0.6f, Random.Range(0.96f, 1.05f));
            if (index != 0) return;
            heldSince = Time.time;
            if (agent != null) OnDriverChanged(agent);
        }

        internal void Release(int index, PlayerAgent agent)
        {
            if (index < 0 || index >= seats.Length || seats[index].occupant != agent) return;
            seats[index].occupant = null;
            SpareLeaver(agent);
            Sfx.PlayAt(SfxId.CarDoor, seats[index].anchor.position, 0.6f, Random.Range(0.86f, 0.94f));
            if (index == 0) OnDriverChanged(null);
        }

        protected virtual void OnDriverChanged(PlayerAgent next)
        {
            input = idle;
            if (next != null) Wake();
        }

        void FreeSeats()
        {
            for (int i = 0; i < seats.Length; i++)
            {
                PlayerAgent occupant = seats[i].occupant;
                if (occupant != null && occupant.seat != null) occupant.seat.VehicleGone(this);
                seats[i].occupant = null;
            }
        }

        public Vector3 NearestPoint(Vector3 from)
        {
            Vector3 local = transform.InverseTransformPoint(from);
            return transform.TransformPoint(shape.ClosestPoint(local));
        }

        public bool InReach(PlayerAgent player, float range) => player != null && (NearestPoint(player.eyePosition) - player.eyePosition).sqrMagnitude <= range * range;

        public bool ServerInReach(PlayerAgent player) => InReach(player, boardRange) && InteractSight.ServerReaches(player, this);

        public virtual float roomNeeded => Mathf.Max(shape.extents.x, shape.extents.z);

        public virtual bool isTipped => transform.up.y < 0.35f;

        public virtual bool canBoard => isRunnable && !isTipped && speed < boardSpeed;

        public virtual string GetPrompt(PlayerAgent viewer)
        {
            if (isWreck) return displayName + (feminine ? " destruída" : " destruído");
            string service = ServicePrompt(viewer);
            if (service != null) return service;
            if (isTipped) return "[E] Desvirar " + displayName;
            int seat = PickSeat(viewer.eyePosition);
            if (!IsAllowed(viewer)) return displayName + ": " + lockedWord.ToLowerInvariant();
            if (seat < 0) return displayName + (feminine ? " (lotada)" : " (lotado)");
            if (speed >= boardSpeed) return displayName;
            return (seat == 0 ? "[E] Dirigir " + displayName : "[E] Entrar: " + seats[seat].title) + LockHint();
        }

        public virtual bool CanInteract(PlayerAgent viewer) => IsSpawned && viewer != null && viewer.isAlive && viewer.seat != null && !viewer.seat.isLinked && !isWreck;

        public virtual void Interact(PlayerAgent viewer)
        {
            if (!CanInteract(viewer) || TryService(viewer)) return;
            if (isTipped) RequestRightRpc();
            else BeginInteract();
        }

        public virtual bool FindExit(int index, out Vector3 point)
        {
            Physics.SyncTransforms();
            VehicleSeat seat = index >= 0 && index < seats.Length ? seats[index] : null;
            Vector3 local = seat != null && seat.anchor != null ? transform.InverseTransformPoint(seat.anchor.position) : shape.center;
            float side = local.x < -0.05f ? -1f : 1f;
            float reach = shape.extents.x + exitRadius + 0.25f;
            float back = shape.min.z - exitRadius - 0.3f;
            float front = shape.max.z + exitRadius + 0.3f;
            if (seat != null && seat.door != null && TryExit(seat.door.position, out point)) return true;
            for (int ring = 0; ring < 2; ring++)
            {
                float extra = ring * 0.7f;
                if (TryExit(Flat(new Vector3(side * (reach + extra), 0f, local.z)), out point)) return true;
                if (TryExit(Flat(new Vector3(-side * (reach + extra), 0f, local.z)), out point)) return true;
                if (TryExit(Flat(new Vector3(side * (reach + extra), 0f, local.z - 1.1f)), out point)) return true;
                if (TryExit(Flat(new Vector3(-side * (reach + extra), 0f, local.z - 1.1f)), out point)) return true;
                if (TryExit(Flat(new Vector3(0f, 0f, back - extra)), out point)) return true;
                if (TryExit(Flat(new Vector3(0f, 0f, front + extra)), out point)) return true;
            }
            point = center + Vector3.up * (shape.extents.y + 0.35f);
            return false;
        }

        Vector3 Flat(Vector3 local)
        {
            Vector3 origin = transform.TransformPoint(new Vector3(shape.center.x, 0f, shape.center.z));
            return origin + Quaternion.Euler(0f, transform.eulerAngles.y, 0f) * (local - new Vector3(shape.center.x, 0f, shape.center.z));
        }

        bool TryExit(Vector3 near, out Vector3 point)
        {
            point = near;
            Vector3 high = center + Vector3.up * 0.35f;
            Vector3 over = new Vector3(near.x, Mathf.Max(near.y, high.y) + 0.35f, near.z);
            Vector3 way = over - high;
            if (Physics.SphereCast(high, 0.2f, way.normalized, out _, way.magnitude, Layers.groundMask, QueryTriggerInteraction.Ignore)) return false;
            int count = Physics.RaycastNonAlloc(over, Vector3.down, exitRays, 4.5f, Layers.groundMask, QueryTriggerInteraction.Ignore);
            float highest = float.MinValue;
            for (int i = 0; i < count; i++)
            {
                if (exitRays[i].normal.y > 0.5f) highest = Mathf.Max(highest, exitRays[i].point.y);
            }
            if (highest == float.MinValue) return false;
            point = new Vector3(near.x, highest + 0.06f, near.z);
            Vector3 bottom = point + Vector3.up * (exitRadius + 0.12f);
            Vector3 top = point + Vector3.up * (exitHeight - exitRadius);
            int found = Physics.OverlapCapsuleNonAlloc(bottom, top, exitRadius, exitHits, Layers.groundMask | Layers.vehicleHullMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < found; i++)
            {
                if (exitHits[i] is TerrainCollider || exitHits[i] is MeshCollider mesh && !mesh.convex && point.y - 0.1f > exitHits[i].bounds.min.y) continue;
                return false;
            }
            return true;
        }
    }
}
