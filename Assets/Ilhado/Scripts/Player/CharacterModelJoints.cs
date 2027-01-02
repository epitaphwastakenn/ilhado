using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class CharacterModel
    {
        struct HandShape
        {
            public float fingers;
            public float tips;
            public float index;
            public float indexTip;
            public Vector3 thumb;
            public float extend;

            public HandShape(float fingers, float tips, float index, float indexTip, Vector3 thumb, float extend)
            {
                this.fingers = fingers;
                this.tips = tips;
                this.index = index;
                this.indexTip = indexTip;
                this.thumb = thumb;
                this.extend = extend;
            }

            public static HandShape Lerp(HandShape a, HandShape b, float t)
            {
                return new HandShape(Mathf.Lerp(a.fingers, b.fingers, t), Mathf.Lerp(a.tips, b.tips, t), Mathf.Lerp(a.index, b.index, t), Mathf.Lerp(a.indexTip, b.indexTip, t), Vector3.Lerp(a.thumb, b.thumb, t), Mathf.Lerp(a.extend, b.extend, t));
            }
        }

        const int thighJoint = 2;
        const int leftHandJoint = 4;
        const int rightHandJoint = 9;
        const int toeJoint = 14;
        const int supportSteps = 8;
        const int seatSteps = 16;
        const float handSpeed = 16f;
        const float ballReach = 0.132f;
        const float heelReach = 0.07f;

        static readonly HandShape restShape = default;
        static readonly HandShape gripShape = new HandShape(58f, 66f, 60f, 62f, new Vector3(-6f, -52f, 24f), 17f);
        static readonly HandShape triggerShape = new HandShape(58f, 66f, 30f, 34f, new Vector3(-8f, -46f, 20f), 16f);
        static readonly HandShape supportShape = new HandShape(40f, 46f, 34f, 42f, new Vector3(4f, -26f, 6f), 20f);
        static readonly HandShape holdShape = new HandShape(38f, 44f, 34f, 40f, new Vector3(-4f, -34f, 14f), 12f);
        static readonly HandShape wideShape = new HandShape(16f, 18f, 12f, 16f, new Vector3(0f, -14f, 2f), 8f);
        static readonly HandShape fistShape = new HandShape(74f, 84f, 78f, 80f, new Vector3(-10f, -58f, 34f), -4f);
        static readonly HandShape looseFist = new HandShape(48f, 58f, 44f, 54f, new Vector3(-6f, -34f, 18f), 0f);
        static readonly HandShape flatShape = new HandShape(-13f, -24f, -8f, -20f, new Vector3(2f, 12f, -8f), 0f);

        static readonly Dictionary<WeaponDefinition, float[]> supportProfiles = new Dictionary<WeaponDefinition, float[]>();
        static readonly Dictionary<ItemDefinition, ItemSeat> itemSeats = new Dictionary<ItemDefinition, ItemSeat>();
        static readonly int[] boxCorners = { 0, 1, 3, 0, 3, 2, 4, 5, 7, 4, 7, 6, 0, 4, 6, 0, 6, 2, 1, 5, 7, 1, 7, 3 };
        static readonly Vector3 palmFacing = new Vector3(1f, 0f, 0f);
        static readonly Vector3 palmAlong = new Vector3(0f, 0f, 1f);

        public Transform[] joints = new Transform[0];

        float[] supportHeights;
        HandShape rightShape;
        HandShape leftShape;
        bool shapesReady;
        float itemGirth;
        Vector3 palmLeft;
        Vector3 palmRight;

        public float gripGap { get; private set; }
        public float supportGap { get; private set; }

        bool hasJoints => joints != null && joints.Length >= 16;
        bool holdsItem => heldItem != null && heldRenderer != null && heldRenderer.enabled;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ForgetSupports()
        {
            supportProfiles.Clear();
            itemSeats.Clear();
        }

        static float[] SupportProfile(ItemDefinition item, WeaponDefinition weapon, float reach)
        {
            if (item == null || weapon == null) return null;
            if (supportProfiles.TryGetValue(weapon, out float[] known)) return known;
            Mesh mesh = weapon.viewMesh != null ? weapon.viewMesh : item.mesh;
            float[] heights = mesh != null && mesh.isReadable ? new float[supportSteps] : null;
            supportProfiles[weapon] = heights;
            if (heights == null) return null;
            Vector3[] points = mesh.vertices;
            int[] corners = mesh.triangles;
            Quaternion turn = Quaternion.Euler(item.holdEuler);
            for (int i = 0; i < points.Length; i++) points[i] = item.holdOffset + turn * points[i];
            for (int step = supportSteps - 1; step >= 0; step--)
            {
                float height = Underside(points, corners, SupportDepth(step, reach));
                float front = step < supportSteps - 1 ? heights[step + 1] : -0.03f;
                heights[step] = height > 0.2f ? front : Mathf.Clamp(height + 0.002f, step < supportSteps - 1 ? front - 0.03f : -0.09f, 0.08f);
            }
            return heights;
        }

        static float SupportDepth(int step, float reach) => Mathf.Lerp(Mathf.Min(0.075f, reach), reach, step / (supportSteps - 1f));

        static float Underside(Vector3[] points, int[] corners, float depth)
        {
            float lowest = 1f;
            for (int i = 0; i + 2 < corners.Length; i += 3)
            {
                Vector3 a = points[corners[i]];
                Vector3 b = points[corners[i + 1]];
                Vector3 c = points[corners[i + 2]];
                float area = (b.x - a.x) * (c.z - a.z) - (b.z - a.z) * (c.x - a.x);
                if (Mathf.Abs(area) < 1e-10f) continue;
                float u = (-a.x * (c.z - a.z) - (depth - a.z) * (c.x - a.x)) / area;
                float v = ((b.x - a.x) * (depth - a.z) + (b.z - a.z) * a.x) / area;
                if (u >= 0f && v >= 0f && u + v <= 1f) lowest = Mathf.Min(lowest, a.y + (b.y - a.y) * u + (c.y - a.y) * v);
            }
            return lowest;
        }

        Vector3 SupportAt(int step) => new Vector3(-0.004f, supportHeights[step], SupportDepth(step, supportReach));

        Vector3 SupportSpot()
        {
            if (supportHeights == null || armLeft == null) return new Vector3(-0.004f, -0.03f, supportReach);
            Vector3 shoulder = transform.InverseTransformPoint(armLeft.position);
            float limit = (armLengths.x + armLengths.y + handLength) * 0.965f;
            Vector3 ahead = SupportAt(supportSteps - 1);
            float far = Vector3.Distance(poseGrip + poseRotation * ahead, shoulder);
            for (int step = supportSteps - 2; step >= 0 && far > limit; step--)
            {
                Vector3 spot = SupportAt(step);
                float near = Vector3.Distance(poseGrip + poseRotation * spot, shoulder);
                if (near <= limit) return Vector3.Lerp(spot, ahead, Mathf.InverseLerp(near, far, limit));
                ahead = spot;
                far = near;
            }
            return ahead;
        }

        void PoseHands(float dt)
        {
            if (!hasJoints) return;
            float blend = shapesReady ? 1f - Mathf.Exp(-handSpeed * dt) : 1f;
            shapesReady = true;
            rightShape = HandShape.Lerp(rightShape, RightShape(), blend);
            leftShape = HandShape.Lerp(leftShape, LeftShape(), blend);
            float grip = holdsItem && !seatDrives ? 1f : 0f;
            float busy = reloadPosed ? reload.left.weight : 0f;
            gripGap = 0f;
            if (holdPoint != null && grip > 0f)
            {
                TurnWrist(forearmRight, handRight, holdPoint.position, HandleAxis(0f, false), 1f - RightAway());
                gripGap = Vector3.ProjectOnPlane(handRight.position - handRight.up * handLength - holdPoint.position, HandleAxis(0f, false)).magnitude;
            }
            if (seatDrives)
            {
                HoldControl(forearmRight, handRight, seat.place.handRight);
                HoldControl(forearmLeft, handLeft, seat.place.handLeft);
            }
            SeatItem();
            supportGap = 0f;
            if (holdPoint != null && grip > 0f && leftAttach > 0.01f)
            {
                Vector3 support = holdPoint.TransformPoint(poseLeftItem);
                TurnWrist(forearmLeft, handLeft, support, HandleAxis(busy, true), leftAttach);
                supportGap = Vector3.ProjectOnPlane(handLeft.position - handLeft.up * handLength - support, HandleAxis(busy, true)).magnitude;
            }
            if (proneBlend > 0.01f && !actionActive)
            {
                if (holdStyle == HoldStyle.None) LayHand(forearmRight, handRight, 1f);
                if (leftAttach < 0.5f) LayHand(forearmLeft, handLeft, -1f);
            }
            if (idleBlend > 0f)
            {
                LayOnBody(handRight, idle.fingersRight, idle.palmRight, 1f);
                LayOnBody(handLeft, idle.fingersLeft, idle.palmLeft, -1f);
            }
            LayOnHolster();
            LayMagic();
            palmRight = handRight.position - handRight.up * handLength;
            palmLeft = handLeft.position - handLeft.up * handLength;
            Extend(handRight, rightShape, 1f);
            Extend(handLeft, leftShape, -1f);
            Curl(rightHandJoint, rightShape, 1f);
            Curl(leftHandJoint, leftShape, -1f);
        }

        void HoldControl(Transform forearm, Transform hand, Transform control)
        {
            if (control != null) TurnWrist(forearm, hand, control.position, control.parent != null ? control.parent.up : control.up, 1f);
        }

        void SeatItem()
        {
            if (!holdsItem || holdPoint == null || handRight == null || holdStyle == HoldStyle.Rifle || holdStyle == HoldStyle.Pistol || holdStyle == HoldStyle.Cannon || holdStyle == HoldStyle.Magic || holdStyle == HoldStyle.Melee) return;
            if (SeatCan()) return;
            ItemSeat seat = SeatOf(heldItem, heldFilter.sharedMesh, heldFilter.transform.localRotation);
            Transform held = heldFilter.transform;
            Vector3 inward = Quaternion.Inverse(holdPoint.rotation) * (handRight.rotation * Vector3.left);
            float near = seat.Reach(-inward);
            itemGirth = (near + seat.Reach(inward)) * 0.5f;
            held.localRotation = seat.rotation;
            held.localScale = Vector3.one * seat.scale;
            held.localPosition = inward * (near - 0.004f) - seat.grip;
        }

        sealed class ItemSeat
        {
            public Quaternion rotation;
            public float scale;
            public Vector3 grip;
            public readonly float[] reach = new float[seatSteps];

            public float Reach(Vector3 direction)
            {
                float turn = Mathf.Repeat(Mathf.Atan2(direction.x, direction.z) / (Mathf.PI * 2f), 1f) * seatSteps;
                int step = Mathf.Min((int)turn, seatSteps - 1);
                return Mathf.Lerp(reach[step], reach[(step + 1) % seatSteps], turn - step);
            }
        }

        static ItemSeat SeatOf(ItemDefinition item, Mesh mesh, Quaternion rotation)
        {
            if (itemSeats.TryGetValue(item, out ItemSeat known)) return known;
            Bounds bounds = mesh.bounds;
            Vector3 half = bounds.extents;
            float longest = Mathf.Max(half.x, Mathf.Max(half.y, half.z));
            float shortest = Mathf.Min(half.x, Mathf.Min(half.y, half.z));
            float second = half.x + half.y + half.z - longest - shortest;
            var seat = new ItemSeat { rotation = rotation, scale = item.gripSize > 0f ? Mathf.Clamp(item.gripSize * 0.62f / Mathf.Max(longest, 0.01f), 0.3f, 1f) : 1f };
            itemSeats[item] = seat;
            if (AirstrikeRadio.HoldsUplink(item))
            {
                seat.scale = 1f;
                seat.grip = rotation * AirstrikeRadio.grip;
                for (int i = 0; i < seatSteps; i++) seat.reach[i] = AirstrikeRadio.handleRadius;
                return seat;
            }
            if (FishingRod.Holds(item))
            {
                seat.scale = 1f;
                seat.rotation = Quaternion.identity;
                seat.grip = FishingRod.grip;
                for (int i = 0; i < seatSteps; i++) seat.reach[i] = FishingRod.handleRadius;
                return seat;
            }
            Vector3[] points = mesh.isReadable ? mesh.vertices : BoxPoints(bounds);
            int[] corners = mesh.isReadable ? mesh.triangles : boxCorners;
            AlignItem(seat, points, bounds.center, half, longest, second, shortest);
            var placed = new Vector3[points.Length];
            float low = 0f;
            float high = 0f;
            for (int i = 0; i < points.Length; i++)
            {
                placed[i] = seat.rotation * ((points[i] - bounds.center) * seat.scale);
                low = Mathf.Min(low, placed[i].y);
                high = Mathf.Max(high, placed[i].y);
            }
            Rect whole = Slice(placed, corners, low, high);
            Rect stem = Slice(placed, corners, low, low + 0.08f);
            bool stalk = high - low > 0.15f && Mathf.Max(stem.width, stem.height) < Mathf.Max(whole.width, whole.height) * 0.6f;
            float height = stalk ? low + 0.045f : -Mathf.Min(0.03f, (high - low) * 0.17f);
            Rect held = Slice(placed, corners, height - 0.04f, height + 0.04f);
            for (int step = 0; step < seatSteps; step++) seat.reach[step] = Reach(placed, corners, height, held.center, step * Mathf.PI * 2f / seatSteps);
            seat.grip = new Vector3(held.center.x, height, held.center.y) + seat.rotation * (bounds.center * seat.scale);
            return seat;
        }

        static void AlignItem(ItemSeat seat, Vector3[] points, Vector3 center, Vector3 half, float longest, float second, float shortest)
        {
            Vector3 axis = half.x >= longest ? Vector3.right : half.y >= longest ? Vector3.up : Vector3.forward;
            Vector3 thin = half.z <= shortest ? Vector3.forward : half.x <= shortest ? Vector3.right : Vector3.up;
            bool upright = Mathf.Abs((seat.rotation * axis).y) > 0.8f;
            if (longest < second * 1.3f) return;
            if (!upright && second * seat.scale < 0.06f)
            {
                float weight = 0f;
                for (int i = 0; i < points.Length; i++) weight += Vector3.Dot(points[i] - center, axis);
                seat.rotation = Quaternion.FromToRotation(seat.rotation * axis * (weight < 0f ? -1f : 1f), Vector3.up) * seat.rotation;
                upright = true;
            }
            Vector3 facing = seat.rotation * (upright ? thin : axis);
            facing.y = 0f;
            if (facing.sqrMagnitude < 0.3f || upright && shortest > second * 0.8f) return;
            float turn = Vector3.SignedAngle(facing, upright ? palmFacing : palmAlong, Vector3.up);
            seat.rotation = Quaternion.AngleAxis(turn > 90f ? turn - 180f : turn < -90f ? turn + 180f : turn, Vector3.up) * seat.rotation;
        }

        static Rect Slice(Vector3[] placed, int[] corners, float from, float to)
        {
            var low = new Vector2(1f, 1f);
            var high = new Vector2(-1f, -1f);
            for (int i = 0; i < corners.Length; i++)
            {
                if (!Within(placed, corners, i, from, to, out Vector3 a, out Vector3 b)) continue;
                low = Vector2.Min(low, Vector2.Min(new Vector2(a.x, a.z), new Vector2(b.x, b.z)));
                high = Vector2.Max(high, Vector2.Max(new Vector2(a.x, a.z), new Vector2(b.x, b.z)));
            }
            return high.x < low.x ? default : Rect.MinMaxRect(low.x, low.y, high.x, high.y);
        }

        static float Reach(Vector3[] placed, int[] corners, float height, Vector2 middle, float angle)
        {
            float reach = 0.004f;
            float x = Mathf.Sin(angle);
            float z = Mathf.Cos(angle);
            for (int i = 0; i < corners.Length; i++)
            {
                if (!Within(placed, corners, i, height - 0.04f, height + 0.04f, out Vector3 a, out Vector3 b)) continue;
                reach = Mathf.Max(reach, Mathf.Max((a.x - middle.x) * x + (a.z - middle.y) * z, (b.x - middle.x) * x + (b.z - middle.y) * z));
            }
            return reach;
        }

        static bool Within(Vector3[] placed, int[] corners, int edge, float from, float to, out Vector3 a, out Vector3 b)
        {
            a = placed[corners[edge]];
            b = placed[corners[edge % 3 == 2 ? edge - 2 : edge + 1]];
            if (a.y > b.y) (a, b) = (b, a);
            if (b.y < from || a.y > to) return false;
            Vector3 start = a;
            Vector3 way = b - a;
            if (way.y < 1e-6f) return true;
            a = start + way * Mathf.Clamp01((from - start.y) / way.y);
            b = start + way * Mathf.Clamp01((to - start.y) / way.y);
            return true;
        }

        static Vector3[] BoxPoints(Bounds bounds)
        {
            var points = new Vector3[8];
            for (int i = 0; i < 8; i++) points[i] = bounds.center + Vector3.Scale(bounds.extents, new Vector3((i & 1) == 0 ? -1f : 1f, (i & 2) == 0 ? -1f : 1f, (i & 4) == 0 ? -1f : 1f));
            return points;
        }

        void LayHand(Transform forearm, Transform hand, float side)
        {
            if (forearm == null || hand == null) return;
            Vector3 up = transform.up;
            Vector3 ahead = Vector3.ProjectOnPlane(hand.position - forearm.position, up).normalized;
            if (ahead.sqrMagnitude < 0.5f) return;
            Quaternion flat = Quaternion.LookRotation(Vector3.Cross(up * side, -ahead), -ahead);
            hand.rotation = Quaternion.Slerp(hand.rotation, flat, proneBlend);
        }

        void LayOnBody(Transform hand, Vector3 fingers, Vector3 palm, float side)
        {
            if (hand == null || fingers == Vector3.zero) return;
            Vector3 up = -(torso.rotation * fingers).normalized;
            Vector3 right = Vector3.ProjectOnPlane(torso.rotation * palm * -side, up);
            hand.rotation = Quaternion.Slerp(hand.rotation, Quaternion.LookRotation(Vector3.Cross(right, up), up), idleBlend);
        }

        void RelaxHands(float dt)
        {
            if (!hasJoints) return;
            float blend = 1f - Mathf.Exp(-7f * dt);
            rightShape = HandShape.Lerp(rightShape, restShape, blend);
            leftShape = HandShape.Lerp(leftShape, restShape, blend);
            if (handRight != null) handRight.localRotation = Quaternion.Slerp(handRight.localRotation, Quaternion.identity, blend);
            if (handLeft != null) handLeft.localRotation = Quaternion.Slerp(handLeft.localRotation, Quaternion.identity, blend);
            Curl(rightHandJoint, rightShape, 1f);
            Curl(leftHandJoint, leftShape, -1f);
            joints[toeJoint].localRotation = Quaternion.Slerp(joints[toeJoint].localRotation, Quaternion.identity, blend);
            joints[toeJoint + 1].localRotation = Quaternion.Slerp(joints[toeJoint + 1].localRotation, Quaternion.identity, blend);
        }

        void TradeFingers()
        {
            if (!flipping || !hasJoints) return;
            for (int i = 0; i < rightHandJoint - leftHandJoint; i++) Trade(joints[leftHandJoint + i], joints[rightHandJoint + i]);
            Trade(joints[toeJoint], joints[toeJoint + 1]);
        }

        float RightAway()
        {
            float away = reloadPosed ? reload.right.weight : 0f;
            return Mathf.Clamp01(worksBolt ? Mathf.Max(away, BoltMotion.Hand(boltNow)) : away);
        }

        HandShape RightShape()
        {
            if (seatDrives) return gripShape;
            if (knuckled && holsterBlend < 0.01f) return fistShape;
            if (holsterBlend > 0.01f) return HandShape.Lerp(FreeShape(), triggerShape, holsterBlend);
            if (actionActive && Punching() || fistsRaised > 0.3f && holdStyle == HoldStyle.None) return fistShape;
            if (idleBlend > 0f) return HandShape.Lerp(FreeShape(), idle.handRight, idleBlend);
            if (rightPalmTurn > 0f && holdsMagic) return HandShape.Lerp(FreeShape(), spellShape, magicBlend);
            if (holdsItem)
            {
                switch (holdStyle)
                {
                    case HoldStyle.Rifle:
                    case HoldStyle.Pistol:
                    case HoldStyle.Cannon:
                        return HandShape.Lerp(triggerShape, holdShape, RightAway() * 1.6f);
                    case HoldStyle.Melee:
                    case HoldStyle.Magic:
                        return gripShape;
                    default:
                        return itemGirth < 0.036f ? HandShape.Lerp(gripShape, holdShape, Mathf.InverseLerp(0.014f, 0.036f, itemGirth)) : HandShape.Lerp(holdShape, wideShape, Mathf.InverseLerp(0.036f, 0.075f, itemGirth));
                }
            }
            return FreeShape();
        }

        HandShape LeftShape()
        {
            if (seatDrives) return gripShape;
            if (knuckled) return fistShape;
            if (idleBlend > 0f) return HandShape.Lerp(FreeShape(), idle.handLeft, idleBlend);
            if (leftPalmTurn > 0f && holdsMagic) return HandShape.Lerp(FreeShape(), MagicLeftShape(), leftPalmTurn * magicBlend);
            if (holdsItem && reloadPosed) return HandShape.Lerp(supportShape, holdShape, Mathf.Max(reload.left.weight, reload.left.stow) * 1.5f);
            if (holdsItem && leftAttach > 0.5f) return holdStyle == HoldStyle.Melee || can != null && can.twoHands ? gripShape : supportShape;
            if (actionActive && Punching() || fistsRaised > 0.3f && holdStyle == HoldStyle.None) return fistShape;
            if (actionActive && currentAction == AvatarAction.Reload || holdsItem && holdStyle == HoldStyle.Medical && actionActive) return holdShape;
            return FreeShape();
        }

        HandShape FreeShape()
        {
            float flat = Mathf.Max(Mathf.Max(proneBlend, slideBlend), swimBlend);
            HandShape shape = HandShape.Lerp(restShape, looseFist, Mathf.Max(sprintBlend, 0.28f) * gaitAmount);
            float sway = Mathf.Sin(clock * 1.7f) * 3f;
            shape.fingers += sway;
            shape.tips += sway * 1.4f;
            shape.index += sway * 0.5f;
            return HandShape.Lerp(shape, flatShape, flat);
        }

        Vector3 HandleAxis(float busy, bool support)
        {
            if (support && can != null) return can.twoHands ? holdPoint.up : holdPoint.right;
            if (holdStyle == HoldStyle.Melee || support && holdStyle != HoldStyle.Pistol) return busy > 0f ? Vector3.Slerp(holdPoint.forward, holdPoint.up, busy) : holdPoint.forward;
            if (holdStyle == HoldStyle.Magic) return holdPoint.rotation * staffShaft;
            if (holdStyle == HoldStyle.Rifle || holdStyle == HoldStyle.Pistol || holdStyle == HoldStyle.Cannon) return (holdPoint.up + holdPoint.forward * 0.28f).normalized;
            if (can != null && !can.twoHands) return holdPoint.forward;
            return holdPoint.up;
        }

        void TurnWrist(Transform forearm, Transform hand, Vector3 palm, Vector3 axis, float amount)
        {
            if (forearm == null || hand == null) return;
            Vector3 along = (hand.position - forearm.position).normalized;
            Vector3 reach = palm - hand.position;
            Vector3 aimed = reach.sqrMagnitude > 0.0001f ? Vector3.RotateTowards(along, reach.normalized, 0.7f, 0f) : along;
            Vector3 side = Vector3.ProjectOnPlane(axis, along);
            float certain = Mathf.Clamp01(side.magnitude * 1.6f) * amount;
            float twist = Mathf.Clamp(Vector3.SignedAngle(forearm.forward, side, along), -75f, 75f) * certain;
            forearm.rotation = Quaternion.AngleAxis(twist * 0.5f, along) * forearm.rotation;
            Quaternion turned = Quaternion.AngleAxis(twist * 0.5f, along) * forearm.rotation;
            turned = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(along, aimed), amount) * turned;
            Vector3 thumb = turned * Vector3.forward;
            Vector3 flank = turned * Vector3.right;
            float lean = Mathf.Clamp(Vector3.SignedAngle(thumb, Vector3.ProjectOnPlane(axis, flank), flank), -28f, 28f);
            hand.rotation = Quaternion.AngleAxis(lean * certain, flank) * turned;
        }

        static void Extend(Transform hand, HandShape shape, float side)
        {
            if (hand != null) hand.localRotation *= Quaternion.Euler(0f, 0f, side * shape.extend);
        }

        void Curl(int first, HandShape shape, float side)
        {
            joints[first].localRotation = Quaternion.Euler(0f, 0f, -side * shape.fingers);
            joints[first + 1].localRotation = Quaternion.Euler(0f, 0f, -side * shape.tips);
            joints[first + 2].localRotation = Quaternion.Euler(0f, 0f, -side * shape.index);
            joints[first + 3].localRotation = Quaternion.Euler(0f, 0f, -side * shape.indexTip);
            joints[first + 4].localRotation = Quaternion.Euler(shape.thumb.x, side * shape.thumb.y, side * shape.thumb.z);
        }

        float FootRoll(float phase, float duty)
        {
            float peel = Mathf.Lerp(27f, 36f, sprintBlend) * gaitAmount;
            float strike = -13f * gaitAmount;
            if (phase >= duty) return Mathf.Lerp(peel, strike, Smooth((phase - duty) / (1f - duty)));
            float p = phase / duty;
            return strike * (1f - Smooth(p / 0.2f)) + peel * Smooth((p - 0.58f) / 0.42f);
        }

        void PlantFoot(float side, float pitch, ref Vector3 target)
        {
            if (!hasJoints) return;
            float planted = seated ? 0f : (1f - proneBlend) * (1f - slideBlend) * (1f - swimBlend) * (1f - airBlend);
            float radians = pitch * Mathf.Deg2Rad;
            float sine = Mathf.Sin(radians);
            float cosine = Mathf.Cos(radians);
            float ball = ballReach * heightScale;
            float needed = ankleHeight * cosine + (pitch > 0f ? ball * sine : -heelReach * heightScale * sine);
            float near = Mathf.Clamp01(1f - (target.y - needed) / 0.06f) * planted;
            if (target.y < needed) target.y = Mathf.Lerp(target.y, needed, planted);
            if (pitch > 0f) target.z += (ball * (1f - cosine) + ankleHeight * sine) * near;
            Transform toes = joints[side < 0f ? toeJoint : toeJoint + 1];
            toes.localRotation = Quaternion.Euler(-Mathf.Clamp(pitch, 0f, 48f) * near, 0f, 0f);
        }

        void SettleJoints()
        {
            if (!hasJoints) return;
            HalfTurn(joints[0], armLeft, new Vector3(-0.55f, 0f, 0.2f), 0.28f);
            HalfTurn(joints[1], armRight, new Vector3(0.55f, 0f, 0.2f), 0.28f);
            HalfTurn(joints[thighJoint], legLeft, new Vector3(0f, 0f, 0.55f), 0f);
            HalfTurn(joints[thighJoint + 1], legRight, new Vector3(0f, 0f, 0.55f), 0f);
        }

        static void HalfTurn(Transform joint, Transform limb, Vector3 outward, float swell)
        {
            if (joint == null || limb == null) return;
            Quaternion turn = limb.localRotation;
            Vector3 direction = turn * Vector3.down;
            float open = Mathf.Clamp01((1f - Vector3.Dot(direction, Vector3.down)) * 0.5f);
            Quaternion swing = Quaternion.FromToRotation(Vector3.down, direction);
            Quaternion twist = Quaternion.Inverse(swing) * turn;
            float angle = 2f * Mathf.Atan2(twist.y, twist.w) * Mathf.Rad2Deg;
            if (angle > 180f) angle -= 360f;
            else if (angle < -180f) angle += 360f;
            Vector3 half = (Vector3.down + direction + outward * (open * open)).normalized;
            float raised = swell * Smooth(Mathf.InverseLerp(0.4f, 0.9f, open));
            joint.localPosition = limb.localPosition + Vector3.up * (raised * 0.12f);
            joint.localScale = Vector3.one * (1f + raised);
            joint.localRotation = Quaternion.FromToRotation(Vector3.down, half) * Quaternion.AngleAxis(angle * 0.5f * (1f - open), Vector3.up);
        }
    }
}
