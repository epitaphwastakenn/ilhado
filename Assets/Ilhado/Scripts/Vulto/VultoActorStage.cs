using UnityEngine;

namespace Ilhado
{
    public sealed partial class VultoActor
    {
        static readonly int stageId = Shader.PropertyToID("_VultoStage");
        static readonly int lampId = Shader.PropertyToID("_VultoLamp");
        static readonly int lampTintId = Shader.PropertyToID("_VultoLampTint");
        static readonly int backId = Shader.PropertyToID("_VultoBack");
        static readonly int backTintId = Shader.PropertyToID("_VultoBackTint");
        static readonly int glowId = Shader.PropertyToID("_VultoGlow");
        static readonly int spanId = Shader.PropertyToID("_VultoSpan");
        static readonly int gateId = Shader.PropertyToID("_VultoGate");
        static readonly int gateFromId = Shader.PropertyToID("_VultoGateFrom");
        static readonly int gateAlongId = Shader.PropertyToID("_VultoGateAlong");
        static readonly int gazeId = Shader.PropertyToID("_VultoGaze");
        static readonly int tuneId = Shader.PropertyToID("_VultoTune");
        static readonly int clockId = Shader.PropertyToID("_VultoClock");

        internal struct Lighting
        {
            public Vector4 lamp;
            public Vector4 lampTint;
            public Vector4 back;
            public Vector4 backTint;
            public Vector4 glow;
            public Vector4 span;
            public Vector4 gate;
            public Vector4 gateFrom;
            public Vector4 gateAlong;
            public float fill;
            public float rim;
            public float lift;
            public Vector4 tune;
        }

        internal Lighting lighting;
        internal float stageBlend;
        internal float stageRain;
        internal float rainClock;
        internal float rainGlow;
        internal Vector2 headTurn;
        internal float headTilt;
        internal Vector2 eyeTurn;
        internal float gazePace = 16f;
        internal float tempo = 1f;
        internal float turnTime = 0.26f;
        internal float turnRate = 120f;
        internal event System.Action<bool> stepped;

        bool onStage;
        bool turning;

        internal Vector4[] limbStarts => limbFrom;
        internal Vector4[] limbEnds => limbTo;
        internal Vector3 facePoint => rig.head.TransformPoint(rig.eyes - restHead);
        internal Vector3 chestPoint => rig.chest.position;
        internal Vector3 canopyPoint => rig.umbrella.TransformPoint(rig.rim);
        internal Vector3 canopyAxis => rig.umbrella.up;
        internal float canopyRadius => rig.rimRadius;
        internal float eyeLevel => rig.eyes.y;
        internal float facing => heading;
        internal float lookedYaw => lookYaw;
        internal bool isStill => pace.sqrMagnitude < 0.0004f && feet[0].swing < 0f && feet[1].swing < 0f;

        internal Vector4 Sole(int side)
        {
            Vector3 spot = side == 0 ? rig.footL.position : rig.footR.position;
            float lift = Mathf.Max(0f, feet[side].lift);
            return new Vector4(spot.x, spot.y, spot.z, shown ? Mathf.Clamp01(1f - lift * 7f) : 0f);
        }

        float Rise()
        {
            float swing = Mathf.Max(feet[0].swing, feet[1].swing);
            if (swing <= 0f) return 0f;
            float wave = Mathf.Sin(Mathf.PI * swing);
            return wave * wave * 1.05f;
        }

        internal void Turn(float yaw)
        {
            velocity = Vector3.zero;
            wantedYaw = yaw;
            turning = true;
        }

        internal void Cloak(bool on)
        {
            foreach (Renderer skin in skins) skin.enabled = !on && shown;
        }

        internal void Mount(int layer)
        {
            LeaveDark();
            onStage = true;
            pace = Flat(pace) * 0.4f;
            velocity = Flat(velocity);
            drizzle = false;
            shadow = 0f;
            Layers.Spread(transform, layer);
            Cloak(false);
            shadeSkin.enabled = false;
            rainSkin.enabled = false;
        }

        internal void Move(Vector3 offset)
        {
            transform.position += offset;
            for (int i = 0; i < 2; i++)
            {
                feet[i].spot += offset;
                feet[i].from += offset;
            }
        }

        internal void Set(Vector3 spot, float yaw)
        {
            turning = false;
            velocity = pace = Vector3.zero;
            transform.SetPositionAndRotation(spot, Quaternion.Euler(0f, yaw, 0f));
            wantedYaw = yaw;
            heading = yaw;
            turnSpeed = 0f;
            gait = 0f;
            moving = false;
            for (int i = 0; i < 2; i++) feet[i] = new Foot { spot = Home(i, spot, yaw), yaw = yaw, swing = -1f };
            sink = 0f;
        }

        void Illuminate()
        {
            block.SetVector(stageId, new Vector4(stageBlend, lighting.fill, lighting.rim, lighting.lift));
            block.SetVector(tuneId, lighting.tune);
            block.SetVector(lampId, lighting.lamp);
            block.SetVector(lampTintId, lighting.lampTint);
            block.SetVector(backId, lighting.back);
            block.SetVector(backTintId, lighting.backTint);
            block.SetVector(glowId, lighting.glow);
            block.SetVector(spanId, lighting.span);
            block.SetVector(gateId, lighting.gate);
            block.SetVector(gateFromId, lighting.gateFrom);
            block.SetVector(gateAlongId, lighting.gateAlong);
            block.SetVector(gazeId, new Vector4(eyeTurn.x * Mathf.Deg2Rad, eyeTurn.y * Mathf.Deg2Rad, 0f, 0f));
            block.SetVectorArray(fromId, limbFrom);
            block.SetVectorArray(toId, limbTo);
            Paint();
            block.Clear();
            bool wet = shown && stageRain > 0.002f;
            if (rainSkin.enabled != wet) rainSkin.enabled = wet;
            if (!wet) return;
            Vector3 rim = canopyPoint;
            float floor = transform.position.y;
            block.SetVector(keyId, new Vector4(0f, 1f, 0f, stageRain));
            block.SetVector(rimId, new Vector4(rim.x, rim.y, rim.z, rig.rimRadius));
            block.SetVector(axisId, rig.umbrella.up);
            block.SetVector(spinId, rig.umbrella.forward);
            block.SetVector(feetId, new Vector4(rim.x, floor, rim.z, 1f));
            block.SetVector(glowId, lighting.glow);
            block.SetVector(clockId, new Vector4(rainClock, 1f, rainGlow, 0f));
            rainSkin.SetPropertyBlock(block);
            block.Clear();
            rig.rain.SetPositionAndRotation(new Vector3(rim.x, floor + 2f, rim.z), Quaternion.identity);
        }
    }
}
