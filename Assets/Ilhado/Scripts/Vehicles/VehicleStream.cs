using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public abstract partial class Vehicle
    {
        const int streamGap = 2;
        const int streamRestGap = 20;
        const double streamDelay = 0.105;
        const double streamReach = 0.25;
        const float streamHold = 0.55f;
        const float streamFade = 7f;
        const float streamJump = 8f;

        struct Snap
        {
            public double time;
            public Vector3 position;
            public Quaternion rotation;
            public Vector3 velocity;
        }

        readonly Snap[] snaps = new Snap[24];
        int snapHead;
        int snapCount;
        int streamStep;
        ulong streamSource = ulong.MaxValue;
        double clockOffset;
        double clockGoal;
        float lastSnap = -10f;
        bool streaming;
        bool shownKnown;
        Vector3 shownPosition;
        Quaternion shownRotation = Quaternion.identity;
        Vector3 slipPosition;
        Quaternion slipRotation = Quaternion.identity;
        Vector3 streamVelocity;

        void SendStream()
        {
            if (!simulates || body.isKinematic) return;
            if (IsServer && NetworkManager.ConnectedClientsIds.Count < 2) return;
            streamStep++;
            bool still = body.linearVelocity.sqrMagnitude < 0.001f && body.angularVelocity.sqrMagnitude < 0.001f;
            if (streamStep < (still ? streamRestGap : streamGap)) return;
            streamStep = 0;
            StreamRpc(Time.fixedTimeAsDouble, body.position, body.rotation, body.linearVelocity);
        }

        [Rpc(SendTo.NotOwner, InvokePermission = RpcInvokePermission.Everyone, Delivery = RpcDelivery.Unreliable)]
        void StreamRpc(double time, Vector3 position, Quaternion rotation, Vector3 pushing, RpcParams rpcParams = default)
        {
            ulong source = rpcParams.Receive.SenderClientId;
            if (simulates || source != OwnerClientId || !IsFinite(position) || !IsFinite(pushing) || double.IsNaN(time)) return;
            double sample = time - Time.timeAsDouble;
            if (source != streamSource || snapCount == 0 || System.Math.Abs(sample - clockGoal) > 0.6)
            {
                streamSource = source;
                clockGoal = sample;
                clockOffset = sample;
                snapCount = 0;
                streaming = false;
            }
            else
            {
                Snap newest = snaps[snapHead];
                if (time <= newest.time) return;
                clockGoal += (sample - clockGoal) * 0.06;
                Vector3 expected = newest.position + newest.velocity * (float)(time - newest.time);
                if ((position - expected).sqrMagnitude > streamJump * streamJump)
                {
                    snapCount = 0;
                    streaming = false;
                    shownKnown = false;
                }
            }
            snapHead = (snapHead + 1) % snaps.Length;
            snaps[snapHead] = new Snap { time = time, position = position, rotation = rotation, velocity = pushing };
            snapCount = Mathf.Min(snapCount + 1, snaps.Length);
            lastSnap = Time.time;
        }

        void PlayStream(float step)
        {
            if (simulates)
            {
                streaming = false;
                snapCount = 0;
                slipPosition = Vector3.zero;
                slipRotation = Quaternion.identity;
                Remember(transform.position, transform.rotation);
                return;
            }
            Vector3 position = transform.position;
            Quaternion rotation = transform.rotation;
            bool live = snapCount > 1 && Time.time - lastSnap < streamHold;
            clockOffset += (clockGoal - clockOffset) * (1d - System.Math.Exp(-1.6 * step));
            if (live) Sample(Time.timeAsDouble + clockOffset - streamDelay, out position, out rotation, out streamVelocity);
            if (live != streaming)
            {
                streaming = live;
                bool close = shownKnown && (shownPosition - position).sqrMagnitude < streamJump * streamJump;
                slipPosition = close ? shownPosition - position : Vector3.zero;
                slipRotation = close ? shownRotation * Quaternion.Inverse(rotation) : Quaternion.identity;
            }
            float fade = Mathf.Exp(-streamFade * step);
            slipPosition *= fade;
            slipRotation = Quaternion.Slerp(Quaternion.identity, slipRotation, fade);
            position += slipPosition;
            rotation = slipRotation * rotation;
            if (live || slipPosition.sqrMagnitude > 0.000001f) transform.SetPositionAndRotation(position, rotation);
            Remember(position, rotation);
        }

        void Remember(Vector3 position, Quaternion rotation)
        {
            shownKnown = true;
            shownPosition = position;
            shownRotation = rotation;
        }

        void Sample(double time, out Vector3 position, out Quaternion rotation, out Vector3 moving)
        {
            Snap newer = snaps[snapHead];
            if (time >= newer.time)
            {
                float ahead = (float)System.Math.Min(time - newer.time, streamReach);
                position = newer.position + newer.velocity * ahead;
                rotation = newer.rotation;
                moving = newer.velocity;
                return;
            }
            for (int i = 1; i < snapCount; i++)
            {
                Snap older = snaps[(snapHead - i + snaps.Length) % snaps.Length];
                if (time < older.time)
                {
                    newer = older;
                    continue;
                }
                float span = (float)(newer.time - older.time);
                float t = span > 0.0001f ? (float)(time - older.time) / span : 1f;
                float t2 = t * t;
                float t3 = t2 * t;
                position = older.position * (2f * t3 - 3f * t2 + 1f) + older.velocity * (span * (t3 - 2f * t2 + t)) + newer.position * (3f * t2 - 2f * t3) + newer.velocity * (span * (t3 - t2));
                rotation = Quaternion.Slerp(older.rotation, newer.rotation, t);
                moving = Vector3.Lerp(older.velocity, newer.velocity, t);
                return;
            }
            position = newer.position;
            rotation = newer.rotation;
            moving = newer.velocity;
        }
    }
}
