using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(900)]
    [DisallowMultipleComponent]
    public sealed partial class VultoActor : MonoBehaviour
    {
        [System.Serializable]
        public struct Rig
        {
            public Transform hips;
            public Transform spine;
            public Transform chest;
            public Transform neck;
            public Transform head;
            public Transform freeArm;
            public Transform freeFore;
            public Transform freeHand;
            public Transform arm;
            public Transform fore;
            public Transform hand;
            public Transform thighL;
            public Transform shinL;
            public Transform footL;
            public Transform thighR;
            public Transform shinR;
            public Transform footR;
            public Transform umbrella;
            public Transform shade;
            public Transform rain;
            public Vector3 grip;
            public Vector3 shaft;
            public Vector3 eyes;
            public Vector3 rim;
            public Vector3 tip;
            public float rimRadius;
        }

        struct Foot
        {
            public Vector3 spot;
            public float yaw;
            public float pitch;
            public Vector3 from;
            public float fromYaw;
            public float fromPitch;
            public float swing;
            public float lift;
        }

        const string resource = "Vulto";
        const float jump = 0.6f;
        public const int jointCount = 17;

        public Rig rig;
        public Renderer[] skins;
        public Transform[] joints;
        public Vector3[] pivots;
        public Renderer shadeSkin;
        public Renderer rainSkin;
        public VultoDark darkness;

        public Vector3 gazePoint;
        public bool gazes = true;
        public bool drizzle;
        public float recline;

        readonly Foot[] feet = new Foot[2];
        bool shown;
        bool moving;
        Vector3 velocity;
        Vector3 pace;
        float wantedYaw;
        VultoDark dark;

        public Bounds bounds
        {
            get
            {
                SampleShape(shape);
                var box = new Bounds(shape[0], Vector3.zero);
                for (int i = 1; i < shape.Count; i++) box.Encapsulate(shape[i]);
                box.Expand(0.12f);
                return box;
            }
        }

        readonly List<Vector3> shape = new List<Vector3>(32);

        public static VultoActor Create(Vector3 feet, float yaw)
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return null;
            var prefab = Resources.Load<VultoActor>(resource);
            if (prefab == null) return null;
            VultoActor actor = Instantiate(prefab, feet, Quaternion.Euler(0f, yaw, 0f));
            actor.gazePoint = feet + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 20f + Vector3.up * 1.7f;
            actor.Place(feet, yaw);
            return actor;
        }

        void Awake()
        {
            block = new MaterialPropertyBlock();
            Measure();
            Enable(false);
        }

        void LateUpdate()
        {
            float dt = Mathf.Min(Time.deltaTime, onStage ? 0.1f : 0.05f) * tempo;
            if (dt > 0.05f)
            {
                dt *= 0.5f;
                Advance(dt);
                if (shown) Watch(dt);
            }
            Advance(dt);
            if (!shown) return;
            Watch(dt);
            Pose();
            Shine();
        }

        public void Stand()
        {
            velocity = Vector3.zero;
            wantedYaw = heading;
            turning = false;
        }

        public void Walk(Vector3 speed, float bodyYaw)
        {
            bool started = !moving && !shown && Flat(speed).sqrMagnitude > 0.001f;
            velocity = speed;
            wantedYaw = bodyYaw;
            turning = false;
            if (started) Warm();
        }

        public void Place(Vector3 spot, float yaw)
        {
            wantedYaw = yaw;
            if (shown && (spot - transform.position).sqrMagnitude < jump * jump)
            {
                transform.position = spot;
                return;
            }
            transform.SetPositionAndRotation(spot, Quaternion.Euler(0f, yaw, 0f));
            Settle();
            if (moving) Warm();
        }

        public void Show(bool on)
        {
            if (on && !shown) Face();
            shown = on;
            Enable(on);
            if (!on) return;
            ChooseKey();
            Pose();
            Shine();
        }

        public void EnterDark(Vector3 mouth, Vector3 inward, float begin, float full)
        {
            if (dark != null) dark.Close();
            dark = Instantiate(darkness);
            dark.gameObject.SetActive(true);
            dark.Open(mouth, inward, begin, full);
        }

        public float darkStrength => dark != null ? dark.strength : 0f;

        public void GatherDark(float full)
        {
            if (dark != null) dark.Gather(full);
        }

        public void HoldDark(bool on)
        {
            if (dark != null) dark.Hold(on);
        }

        public void LeaveDark()
        {
            if (dark != null) dark.Close();
            dark = null;
        }

        public void SampleShape(List<Vector3> points)
        {
            points.Clear();
            Vector3 axis = rig.umbrella.up;
            Vector3 edge = rig.umbrella.TransformPoint(rig.rim) - axis * 0.05f;
            for (int i = 0; i < 8; i++) points.Add(edge + rig.umbrella.rotation * Quaternion.Euler(0f, 22.5f + i * 45f, 0f) * Vector3.forward * (rig.rimRadius + 0.02f));
            points.Add(rig.umbrella.TransformPoint(rig.tip));
            points.Add(rig.head.position + rig.head.up * 0.23f);
            points.Add(rig.head.TransformPoint(rig.eyes - restHead));
            points.Add(rig.neck.position);
            Transform body = transform;
            points.Add(rig.chest.position + body.right * 0.24f + body.up * 0.2f);
            points.Add(rig.chest.position - body.right * 0.24f + body.up * 0.2f);
            points.Add(rig.fore.position);
            points.Add(rig.hand.position);
            points.Add(rig.freeFore.position);
            points.Add(rig.freeHand.position - body.up * 0.17f);
            points.Add(rig.hips.position + body.right * 0.18f);
            points.Add(rig.hips.position - body.right * 0.18f);
            points.Add(rig.shinL.position);
            points.Add(rig.shinR.position);
            points.Add(rig.footL.TransformPoint(new Vector3(0f, -0.08f, 0.19f)));
            points.Add(rig.footL.TransformPoint(new Vector3(0f, -0.08f, -0.1f)));
            points.Add(rig.footR.TransformPoint(new Vector3(0f, -0.08f, 0.19f)));
            points.Add(rig.footR.TransformPoint(new Vector3(0f, -0.08f, -0.1f)));
        }

        public void Dismiss()
        {
            LeaveDark();
            Enable(false);
            Destroy(gameObject);
        }

        void OnDestroy() => LeaveDark();

        void Enable(bool on)
        {
            foreach (Renderer skin in skins) skin.enabled = on;
            shadeSkin.enabled = on;
            rainSkin.enabled = on && drizzle;
        }

        static Vector3 Flat(Vector3 way) => new Vector3(way.x, 0f, way.z);
    }
}
