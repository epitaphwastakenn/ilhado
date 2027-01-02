using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class VehicleBoat
    {
        const float moorReach = 5.5f;
        const float deepest = 42f;
        const float ropeSlack = 1.1f;

        static readonly Collider[] posts = new Collider[24];

        public Transform rope;
        public Transform anchorBody;
        public Transform anchorOut;

        public NetworkVariable<BoatHold> hold = new NetworkVariable<BoatHold>();

        void Hold(Quaternion turn)
        {
            BoatHold held = hold.Value;
            if (!held.isHeld) return;
            bool tied = held.mode == BoatHold.moored;
            Vector3 grip = tied ? body.position + turn * transform.InverseTransformPoint(CleatFor(held.point)) : body.position + turn * new Vector3(0f, 0f, spec.length * 0.4f);
            Vector3 way = held.point - grip;
            way.y = 0f;
            float reach = way.magnitude;
            float slack = tied ? ropeSlack : held.mode == BoatHold.resting ? 0.8f : 1.6f + Mathf.Max(0f, WaterDepthHere()) * 0.22f;
            Vector3 linear = body.linearVelocity;
            Vector3 flat = new Vector3(linear.x, 0f, linear.z);
            body.AddForce(-flat * (tied ? 1f : 0.7f), ForceMode.Acceleration);
            body.AddTorque(Vector3.up * (-body.angularVelocity.y * 0.9f), ForceMode.Acceleration);
            if (reach <= slack || reach < 0.01f) return;
            way /= reach;
            float pull = Mathf.Min((reach - slack) * 1.8f, 6f);
            body.AddForce(way * pull, ForceMode.Acceleration);
            float turning = Vector3.Cross(turn * Vector3.forward, way).y;
            if (!tied) body.AddTorque(Vector3.up * (turning * pull * 0.12f), ForceMode.Acceleration);
        }

        Vector3 CleatFor(Vector3 point)
        {
            Vector3 best = Bow;
            float nearest = float.MaxValue;
            for (int i = 0; i < cleats.Length; i++)
            {
                if (cleats[i] == null) continue;
                float away = (cleats[i].position - point).sqrMagnitude;
                if (away >= nearest) continue;
                nearest = away;
                best = cleats[i].position;
            }
            return best;
        }

        bool FindPost(out Vector3 point)
        {
            Vector3 middle = transform.position + Vector3.up * 0.6f;
            if (BoatCleat.Nearest(middle, spec.length * 0.5f + moorReach, out point) || FarmPier.FindMooring(middle, spec.length * 0.5f + moorReach, out point)) return true;
            Vector3 half = new Vector3(spec.beam * 0.5f + 2.2f, 1.1f, spec.length * 0.5f + 1.6f);
            int count = Physics.OverlapBoxNonAlloc(middle, half, posts, Quaternion.Euler(0f, transform.eulerAngles.y, 0f), Layers.groundMask, QueryTriggerInteraction.Ignore);
            float best = float.MaxValue;
            bool found = false;
            for (int i = 0; i < count; i++)
            {
                Collider post = posts[i];
                posts[i] = null;
                if (post == null || post is TerrainCollider || post.GetComponentInParent<ResourceNode>() != null || post.GetComponentInParent<Vehicle>() != null) continue;
                if (post is MeshCollider mesh && !mesh.convex && mesh.bounds.size.x > 60f) continue;
                Vector3 edge = post is MeshCollider rough && !rough.convex ? post.bounds.ClosestPoint(middle) : post.ClosestPoint(middle);
                edge.y = Mathf.Clamp(post.bounds.max.y, SurfaceAt(edge.x, edge.z) + 0.3f, middle.y + 1.4f);
                float away = (edge - middle).sqrMagnitude;
                if (away >= best) continue;
                best = away;
                point = edge;
                found = true;
            }
            return found;
        }

        public void AskHold()
        {
            if (hold.Value.isFixed)
            {
                AskRelease();
                return;
            }
            if (speed > 4f)
            {
                GameEvents.Notify("Devagar! Reduza para soltar a âncora ou amarrar.", UiTheme.bad);
                return;
            }
            if (FindPost(out Vector3 point)) HoldRpc(BoatHold.moored, point);
            else if (WaterDepthHere() > deepest) GameEvents.Notify("Fundo demais: a âncora não alcança.", UiTheme.bad);
            else HoldRpc(BoatHold.anchored, AnchorPoint());
        }

        void AskRelease() => HoldRpc(BoatHold.loose, default);

        Vector3 AnchorPoint()
        {
            Vector3 point = transform.TransformPoint(new Vector3(0f, 0f, spec.length * 0.5f));
            point.y = Game.terrain != null ? Game.terrain.GetHeight(point.x, point.z) : point.y - 4f;
            return point;
        }

        [Rpc(SendTo.Server)]
        void HoldRpc(byte mode, Vector3 point, RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || driver != player || mode > BoatHold.moored || !IsFinite(point)) return;
            if (mode != BoatHold.loose && new Vector2(point.x - transform.position.x, point.z - transform.position.z).magnitude > spec.length + 9f) return;
            ServerHold(mode, point);
        }

        public void ServerHold(byte mode, Vector3 point)
        {
            if (!IsServer) return;
            hold.Value = new BoatHold { mode = mode, point = mode == BoatHold.loose ? Vector3.zero : point };
        }

        void ServerRest()
        {
            if (!IsServer || hold.Value.isFixed || WaterDepthHere() < 0.1f) return;
            if (FindPost(out Vector3 point)) ServerHold(BoatHold.moored, point);
            else ServerHold(BoatHold.resting, AnchorPoint());
        }

        internal override void SpareLeaver(PlayerAgent leaver)
        {
            base.SpareLeaver(leaver);
            if (IsServer && IsSpawned && isRunnable && driver == null) ServerRest();
        }

        void OnHoldChanged(BoatHold previous, BoatHold next)
        {
            if (previous.mode == next.mode) return;
            Vector3 place = next.mode == BoatHold.moored ? next.point : Bow;
            if (next.mode == BoatHold.anchored || next.mode == BoatHold.resting && previous.mode == BoatHold.loose)
            {
                Sfx.PlayAt(SfxId.AnchorDrop, place, next.mode == BoatHold.anchored ? 0.8f : 0.35f);
                if (next.mode == BoatHold.anchored) WaterFx.Splash(place, 0.4f);
            }
            else if (next.isFixed || previous.isFixed) Sfx.PlayAt(previous.mode == BoatHold.anchored ? SfxId.AnchorRaise : SfxId.RopeCreak, place, 0.7f);
            if (!drivenHere) return;
            if (next.mode == BoatHold.moored) GameEvents.Notify("Amarrado no píer", UiTheme.good);
            else if (next.mode == BoatHold.anchored) GameEvents.Notify("Âncora no fundo", UiTheme.good);
            else if (previous.isFixed) GameEvents.Notify("Solto! Bons ventos.", UiTheme.accent);
        }

        void ShowRope()
        {
            BoatHold held = hold.Value;
            bool tied = held.mode == BoatHold.moored;
            bool sunk = held.mode == BoatHold.anchored;
            if (rope != null && rope.gameObject.activeSelf != (tied || sunk)) rope.gameObject.SetActive(tied || sunk);
            if (anchorBody != null && anchorBody.gameObject.activeSelf == sunk) anchorBody.gameObject.SetActive(!sunk);
            if (rope == null || !tied && !sunk) return;
            Vector3 from = tied ? CleatFor(held.point) : anchorOut != null ? anchorOut.position : Bow;
            Vector3 to = held.point;
            if (sunk && to.y > from.y - 1f) to.y = from.y - 1f;
            Vector3 way = to - from;
            float reach = way.magnitude;
            rope.SetPositionAndRotation(from, reach > 0.001f ? Quaternion.FromToRotation(Vector3.down, way / reach) : Quaternion.identity);
            rope.localScale = new Vector3(1f, Mathf.Max(0.01f, reach), 1f);
        }
    }
}
