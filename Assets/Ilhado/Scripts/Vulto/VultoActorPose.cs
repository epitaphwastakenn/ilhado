using UnityEngine;

namespace Ilhado
{
    public sealed partial class VultoActor
    {
        float sink;
        Vector3 restHips, restSpine, restChest, restNeck, restHead, restFreeArm, restFreeFore, restFreeHand, restArm, restFore, restHand, restThigh, restShin, restAnkle;

        void Measure()
        {
            restHips = Rest(rig.hips);
            restSpine = Rest(rig.spine);
            restChest = Rest(rig.chest);
            restNeck = Rest(rig.neck);
            restHead = Rest(rig.head);
            restFreeArm = Rest(rig.freeArm);
            restFreeFore = Rest(rig.freeFore);
            restFreeHand = Rest(rig.freeHand);
            restArm = Rest(rig.arm);
            restFore = Rest(rig.fore);
            restHand = Rest(rig.hand);
            restThigh = Rest(rig.thighR);
            restShin = Rest(rig.shinR);
            restAnkle = Rest(rig.footR);
        }

        Vector3 Rest(Transform bone) => transform.InverseTransformPoint(bone.position);

        void Pose()
        {
            Quaternion root = transform.rotation;
            Vector3 origin = transform.position;
            Vector3 up = Vector3.up;
            origin.y -= sink + 0.014f * Mathf.SmoothStep(0f, 1f, gait) * (onStage ? 1f - Rise() : 1f);
            Quaternion gaze = Quaternion.Euler(-lookPitch - headTurn.y, lookYaw + headTurn.x, headTilt);
            Quaternion chestTurn = Quaternion.Euler(-lookPitch * 0.05f, lookYaw * 0.12f, 0f);
            Quaternion spineTurn = Quaternion.Euler(0f, lookYaw * 0.05f, 0f);
            Quaternion neckTurn = Quaternion.Euler(-lookPitch * 0.32f - headTurn.y * 0.3f, lookYaw * 0.5f + headTurn.x * 0.45f, headTilt * 0.4f);
            rig.hips.SetPositionAndRotation(origin + root * restHips, root);
            Vector3 spine = restHips + (restSpine - restHips);
            Vector3 chest = spine + spineTurn * (restChest - restSpine);
            Vector3 neck = chest + chestTurn * (restNeck - restChest);
            Vector3 head = neck + neckTurn * (restHead - restNeck);
            Set(rig.spine, origin, root, spine, spineTurn);
            Set(rig.chest, origin, root, chest, chestTurn);
            Set(rig.neck, origin, root, neck, neckTurn);
            Set(rig.head, origin, root, head, gaze);

            float swing = 0f;
            if (gait > 0f) swing = Mathf.Clamp(Vector3.Dot(feet[1].spot - feet[0].spot, transform.forward) * 6f, -2.5f, 2.5f) * gait;
            Quaternion free = chestTurn * Quaternion.Euler(-swing, 0f, 0f);
            Vector3 freeArm = chest + chestTurn * (restFreeArm - restChest);
            Vector3 freeFore = freeArm + free * (restFreeFore - restFreeArm);
            Vector3 freeHand = freeFore + free * (restFreeHand - restFreeFore);
            Set(rig.freeArm, origin, root, freeArm, free);
            Set(rig.freeFore, origin, root, freeFore, free);
            Set(rig.freeHand, origin, root, freeHand, free);

            Vector3 away = Quaternion.Euler(0f, tiltSide, 0f) * Vector3.back;
            Quaternion lean = Quaternion.AngleAxis(tilt, Vector3.Cross(up, away));
            Vector3 shaft = lean * rig.shaft;
            float back = Mathf.Max(0f, tilt) / 48f;
            Vector3 grip = chest + chestTurn * (rig.grip - restChest) + new Vector3(0.015f, 0.03f, -0.05f) * back + new Vector3(0.085f, -0.01f, -0.015f) * aside;
            Vector3 shoulder = chest + chestTurn * (restArm - restChest);
            Vector3 wrist = grip + lean * (restHand - rig.grip);
            Limb(rig.arm, rig.fore, origin, root, shoulder, wrist, restArm, restFore, restHand, chestTurn * (restFore - (restArm + restHand) * 0.5f));
            Set(rig.hand, origin, root, wrist, lean);
            rig.umbrella.SetPositionAndRotation(origin + root * grip, root * Quaternion.LookRotation(Vector3.Cross(Vector3.Cross(shaft, Vector3.forward), shaft), shaft));

            Leg(0, rig.thighL, rig.shinL, rig.footL, origin, root);
            Leg(1, rig.thighR, rig.shinR, rig.footR, origin, root);
        }

        static void Set(Transform bone, Vector3 origin, Quaternion root, Vector3 local, Quaternion turn) => bone.SetPositionAndRotation(origin + root * local, root * turn);

        void Leg(int i, Transform thigh, Transform shin, Transform ankle, Vector3 origin, Quaternion root)
        {
            var side = new Vector3(i == 0 ? -1f : 1f, 1f, 1f);
            Vector3 hip = Vector3.Scale(restThigh, side);
            Vector3 knee = Vector3.Scale(restShin, side);
            Vector3 joint = Vector3.Scale(restAnkle, side);
            Foot foot = feet[i];
            Quaternion yaw = Quaternion.Euler(0f, foot.yaw, 0f);
            float hinge = foot.pitch > 0f ? 0.125f : -0.075f;
            var pivot = new Vector3(joint.x - hip.x, 0f, hinge);
            Vector3 rise = pivot + Quaternion.Euler(foot.pitch, 0f, 0f) * (new Vector3(joint.x - hip.x, joint.y, joint.z) - pivot);
            Vector3 goal = Quaternion.Inverse(root) * (foot.spot + Vector3.up * foot.lift + yaw * rise - origin);
            float longest = (knee - hip).magnitude + (joint - knee).magnitude + 0.006f;
            goal = hip + Vector3.ClampMagnitude(goal - hip, longest);
            Limb(thigh, shin, origin, root, hip, goal, hip, knee, joint, Vector3.forward, 0.014f);
            ankle.SetPositionAndRotation(origin + root * goal, yaw * Quaternion.Euler(foot.pitch, 0f, 0f));
        }

        static void Limb(Transform upper, Transform lower, Vector3 origin, Quaternion root, Vector3 from, Vector3 to, Vector3 restFrom, Vector3 restMiddle, Vector3 restTo, Vector3 hint, float ease = 0f)
        {
            float first = (restMiddle - restFrom).magnitude;
            float second = (restTo - restMiddle).magnitude;
            Vector3 way = to - from;
            float whole = first + second;
            float reach = way.magnitude;
            if (ease > 0f && reach > whole - ease) reach = whole - ease * Mathf.Exp(-(reach - whole + ease) / ease);
            reach = Mathf.Clamp(reach, 0.05f, whole * 0.99999f);
            way.Normalize();
            float along = (reach * reach + first * first - second * second) / (2f * reach);
            float out2 = Mathf.Max(0f, first * first - along * along);
            Vector3 bend = Vector3.ProjectOnPlane(hint, way).normalized;
            Vector3 middle = from + way * along + bend * Mathf.Sqrt(out2);
            Vector3 end = from + way * reach;
            Vector3 restWay = (restTo - restFrom).normalized;
            Vector3 restBend = Vector3.ProjectOnPlane(restMiddle - restFrom, restWay);
            if (restBend.sqrMagnitude < 0.0004f) restBend = Vector3.ProjectOnPlane(hint, restWay);
            Quaternion upperTurn = Quaternion.LookRotation(middle - from, bend) * Quaternion.Inverse(Quaternion.LookRotation(restMiddle - restFrom, restBend));
            Quaternion lowerTurn = Quaternion.LookRotation(end - middle, bend) * Quaternion.Inverse(Quaternion.LookRotation(restTo - restMiddle, restBend));
            Set(upper, origin, root, from, upperTurn);
            Set(lower, origin, root, middle, lowerTurn);
        }
    }
}
