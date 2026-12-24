using UnityEngine;

namespace Ilhado
{
    public struct UndeadPose
    {
        public Vector3 hips;
        public Vector3 torso;
        public Vector3 chest;
        public Vector3 head;
        public Vector3 jaw;
        public Vector3 armL;
        public Vector3 foreL;
        public Vector3 handL;
        public Vector3 armR;
        public Vector3 foreR;
        public Vector3 handR;
        public Vector3 legL;
        public Vector3 shinL;
        public Vector3 footL;
        public Vector3 legR;
        public Vector3 shinR;
        public Vector3 footR;
        public Vector3 offset;
        public float gripL;
        public float gripR;
        public float tilt;
        public float roll;
        public float ground;

        public static UndeadPose Mix(in UndeadPose a, in UndeadPose b, float t)
        {
            t = Mathf.Clamp01(t);
            UndeadPose p = a;
            p.hips += (b.hips - a.hips) * t;
            p.torso += (b.torso - a.torso) * t;
            p.chest += (b.chest - a.chest) * t;
            p.head += (b.head - a.head) * t;
            p.jaw += (b.jaw - a.jaw) * t;
            p.armL += (b.armL - a.armL) * t;
            p.foreL += (b.foreL - a.foreL) * t;
            p.handL += (b.handL - a.handL) * t;
            p.armR += (b.armR - a.armR) * t;
            p.foreR += (b.foreR - a.foreR) * t;
            p.handR += (b.handR - a.handR) * t;
            p.legL += (b.legL - a.legL) * t;
            p.shinL += (b.shinL - a.shinL) * t;
            p.footL += (b.footL - a.footL) * t;
            p.legR += (b.legR - a.legR) * t;
            p.shinR += (b.shinR - a.shinR) * t;
            p.footR += (b.footR - a.footR) * t;
            p.offset += (b.offset - a.offset) * t;
            p.gripL += (b.gripL - a.gripL) * t;
            p.gripR += (b.gripR - a.gripR) * t;
            p.tilt += (b.tilt - a.tilt) * t;
            p.roll += (b.roll - a.roll) * t;
            p.ground += (b.ground - a.ground) * t;
            return p;
        }

        static Vector3 Across(Vector3 turn) => new Vector3(turn.x, -turn.y, -turn.z);

        public UndeadPose Mirrored()
        {
            UndeadPose p = this;
            p.hips = Across(hips);
            p.torso = Across(torso);
            p.chest = Across(chest);
            p.head = Across(head);
            p.jaw = Across(jaw);
            p.armL = Across(armR);
            p.foreL = Across(foreR);
            p.handL = Across(handR);
            p.armR = Across(armL);
            p.foreR = Across(foreL);
            p.handR = Across(handL);
            p.legL = Across(legR);
            p.shinL = Across(shinR);
            p.footL = Across(footR);
            p.legR = Across(legL);
            p.shinR = Across(shinL);
            p.footR = Across(footL);
            p.gripL = gripR;
            p.gripR = gripL;
            p.offset.x = -offset.x;
            p.roll = -roll;
            return p;
        }

        public static UndeadPose Lying(bool faceUp, float side, float hipHeight)
        {
            var p = new UndeadPose { ground = 1f, tilt = faceUp ? -88f : 87f, offset = new Vector3(0f, 0f, faceUp ? hipHeight : -hipHeight), roll = side * 3f };
            if (faceUp)
            {
                p.head = new Vector3(-4f, 38f * side, 8f * side);
                p.jaw = new Vector3(24f, 0f, 0f);
                p.armL = new Vector3(-6f, 0f, side > 0f ? -64f : -24f);
                p.foreL = new Vector3(-28f, 0f, 0f);
                p.armR = new Vector3(-10f, 0f, side > 0f ? 28f : 70f);
                p.foreR = new Vector3(side > 0f ? -74f : -20f, 0f, 0f);
                p.legL = new Vector3(side > 0f ? -5f : -38f, 0f, -9f);
                p.shinL = new Vector3(side > 0f ? 6f : 62f, 0f, 0f);
                p.legR = new Vector3(side > 0f ? -40f : -4f, 0f, 13f);
                p.shinR = new Vector3(side > 0f ? 64f : 7f, 0f, 0f);
                p.footL = p.footR = new Vector3(26f, 0f, 0f);
                return p;
            }
            p.head = new Vector3(-6f, 62f * side, 0f);
            p.jaw = new Vector3(10f, 0f, 0f);
            p.armL = side > 0f ? new Vector3(-158f, 0f, -16f) : new Vector3(12f, 0f, -26f);
            p.foreL = new Vector3(-16f, 0f, 0f);
            p.armR = side > 0f ? new Vector3(12f, 0f, 30f) : new Vector3(-152f, 0f, 20f);
            p.foreR = new Vector3(-14f, 0f, 0f);
            p.legL = new Vector3(2f, 0f, -8f);
            p.shinL = new Vector3(6f, 0f, 0f);
            p.legR = new Vector3(2f, 0f, 20f);
            p.shinR = new Vector3(14f, 0f, 0f);
            p.footL = p.footR = new Vector3(34f, 0f, 0f);
            return p;
        }

        public static UndeadPose Prop(bool faceUp, float side, float hipHeight)
        {
            UndeadPose p = Lying(faceUp, side, hipHeight);
            if (faceUp)
            {
                p.torso = new Vector3(40f, 6f * side, 0f);
                p.chest = new Vector3(32f, 10f * side, 0f);
                p.head = new Vector3(16f, -14f * side, 0f);
                p.armL = new Vector3(34f, 0f, -34f);
                p.foreL = new Vector3(-8f, 0f, 0f);
                p.armR = new Vector3(-58f, 0f, 16f);
                p.foreR = new Vector3(-30f, 0f, 0f);
                p.legL = new Vector3(-24f, 0f, -8f);
                p.shinL = new Vector3(26f, 0f, 0f);
                p.legR = new Vector3(-72f, 0f, 8f);
                p.shinR = new Vector3(96f, 0f, 0f);
                return p;
            }
            p.torso = new Vector3(-20f, 0f, 0f);
            p.chest = new Vector3(-24f, 6f * side, 0f);
            p.head = new Vector3(-36f, 12f * side, 0f);
            p.armL = new Vector3(-66f, 0f, -22f);
            p.foreL = new Vector3(-8f, 0f, 0f);
            p.armR = new Vector3(-58f, 0f, 24f);
            p.foreR = new Vector3(-18f, 0f, 0f);
            return p;
        }

        public static UndeadPose Crouch(float side)
        {
            var p = new UndeadPose { ground = 1f };
            p.hips = new Vector3(30f, 0f, 0f);
            p.torso = new Vector3(22f, 8f * side, 0f);
            p.chest = new Vector3(18f, 10f * side, 0f);
            p.head = new Vector3(-26f, -18f * side, 10f * side);
            p.jaw = new Vector3(20f, 0f, 0f);
            p.armL = new Vector3(-64f, 0f, -10f);
            p.foreL = new Vector3(-16f, 0f, 0f);
            p.armR = new Vector3(-48f, 0f, 14f);
            p.foreR = new Vector3(-26f, 0f, 0f);
            p.legL = new Vector3(-124f, 0f, -8f);
            p.shinL = new Vector3(112f, 0f, 0f);
            p.footL = new Vector3(-18f, 0f, 0f);
            p.legR = new Vector3(-88f, 0f, 10f);
            p.shinR = new Vector3(124f, 0f, 0f);
            p.footR = new Vector3(-40f, 0f, 0f);
            return p;
        }
    }

    [System.Serializable]
    public struct UndeadGait
    {
        public float reach;
        public float knee;
        public float drag;
        public float sway;
        public float lean;
        public float armSpread;
        public float reachL;
        public float reachR;
    }
}
