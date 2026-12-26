using UnityEngine;

namespace Ilhado
{
    public sealed partial class VultoActor
    {
        const float keyAside = 50f;
        const float keyRise = 21.5f;
        const float castRise = 37f;
        const int limbCount = 11;

        static readonly int keyId = Shader.PropertyToID("_VultoKey");
        static readonly int castId = Shader.PropertyToID("_VultoCast");
        static readonly int rimId = Shader.PropertyToID("_VultoRim");
        static readonly int axisId = Shader.PropertyToID("_VultoAxis");
        static readonly int spinId = Shader.PropertyToID("_VultoSpin");
        static readonly int hazeId = Shader.PropertyToID("_VultoHaze");
        static readonly int feetId = Shader.PropertyToID("_VultoFeet");
        static readonly int fromId = Shader.PropertyToID("_VultoFrom");
        static readonly int toId = Shader.PropertyToID("_VultoTo");

        static readonly int bonesId = Shader.PropertyToID("_VultoBones");
        static readonly int bonedId = Shader.PropertyToID("_VultoBoned");

        readonly Matrix4x4[] bends = new Matrix4x4[jointCount];
        readonly Vector4[] limbFrom = new Vector4[limbCount];
        readonly Vector4[] limbTo = new Vector4[limbCount];
        public float shadow { get; set; } = 1f;

        MaterialPropertyBlock block;
        Vector3 key = Vector3.up;
        Vector3 cast = Vector3.up;

        Vector3 ViewPoint()
        {
            Camera view = Game.pixels != null ? Game.pixels.sourceCamera : Camera.main;
            return view != null ? view.transform.position : gazePoint;
        }

        void ChooseKey()
        {
            Vector3 way = (gazes ? gazePoint : ViewPoint()) - transform.position;
            float gaze = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
            Light sun = RenderSettings.sun;
            Vector3 toSun = sun != null ? -sun.transform.forward : Vector3.up;
            Vector3 left = Quaternion.Euler(0f, gaze - keyAside, 0f) * Vector3.forward;
            Vector3 right = Quaternion.Euler(0f, gaze + keyAside, 0f) * Vector3.forward;
            Vector3 flat = Vector3.Dot(left, toSun) < Vector3.Dot(right, toSun) ? left : right;
            key = flat * Mathf.Cos(keyRise * Mathf.Deg2Rad) + Vector3.up * Mathf.Sin(keyRise * Mathf.Deg2Rad);
            cast = flat * Mathf.Cos(castRise * Mathf.Deg2Rad) + Vector3.up * Mathf.Sin(castRise * Mathf.Deg2Rad);
        }

        static float Bright(Color color) => color.r * 0.3f + color.g * 0.59f + color.b * 0.11f;

        void Shine()
        {
            Light sun = RenderSettings.sun;
            float day = sun != null && sun.isActiveAndEnabled ? Bright(sun.color.linear) * sun.intensity : 0f;
            float sky = Bright(RenderSettings.ambientSkyColor.linear);
            float level = Mathf.Clamp(sky * 1.1f + day * 0.32f, 0.03f, 1f);
            level *= Mathf.Lerp(1f, dark != null ? 0.6f : 0.2f, roof);
            Vector3 rim = rig.umbrella.TransformPoint(rig.rim);
            Vector3 axis = rig.umbrella.up;
            Vector3 ground = (feet[0].spot + feet[1].spot) * 0.5f;
            var rimPack = new Vector4(rim.x, rim.y, rim.z, rig.rimRadius);
            block.SetVector(keyId, new Vector4(key.x, key.y, key.z, level));
            block.SetVector(rimId, rimPack);
            block.SetVector(axisId, axis);
            block.SetVector(hazeId, new Vector4(Game.dayNight != null ? Game.dayNight.nightBlend * 1.6f : 0f, 0f, 0f, 0f));
            if (stageBlend <= 0f) Paint();
            Vector3 stub = Vector3.up * 0.04f;
            Cover(0, rig.hips.position, rig.chest.position, 0.145f);
            Cover(1, rig.chest.position, rig.neck.position - Vector3.up * 0.1f, 0.165f);
            Cover(2, rig.neck.position, rig.head.position + rig.head.up * 0.12f, 0.078f);
            Cover(3, rig.thighL.position, rig.shinL.position, 0.074f);
            Cover(4, rig.shinL.position, rig.footL.position - stub, 0.056f);
            Cover(5, rig.thighR.position, rig.shinR.position, 0.074f);
            Cover(6, rig.shinR.position, rig.footR.position - stub, 0.056f);
            Cover(7, rig.freeArm.position, rig.freeFore.position, 0.05f);
            Cover(8, rig.freeFore.position, rig.freeHand.position - Vector3.up * 0.1f, 0.036f);
            Cover(9, rig.arm.position, rig.fore.position, 0.05f);
            Cover(10, rig.fore.position, rig.hand.position, 0.038f);
            if (stageBlend > 0f)
            {
                Illuminate();
                return;
            }
            block.SetVectorArray(fromId, limbFrom);
            block.SetVectorArray(toId, limbTo);
            block.SetVector(castId, new Vector4(cast.x, cast.y, cast.z, 0.62f * Mathf.Clamp01(day * 1.2f) * shadow));
            block.SetVector(feetId, new Vector4(ground.x, ground.y, ground.z, shadow));
            shadeSkin.SetPropertyBlock(block);
            if (drizzle)
            {
                block.SetVector(spinId, rig.umbrella.forward);
                rainSkin.SetPropertyBlock(block);
                rig.rain.SetPositionAndRotation(new Vector3(rim.x, ground.y + 2f, rim.z), Quaternion.identity);
            }
            if (rainSkin.enabled != drizzle) rainSkin.enabled = drizzle;
            block.Clear();
            Vector3 flat = new Vector3(cast.x, 0f, cast.z).normalized;
            const float length = 4.6f;
            rig.shade.SetPositionAndRotation(ground - flat * (length * 0.5f - 0.9f), Quaternion.LookRotation(flat));
            rig.shade.localScale = new Vector3(1.9f, 2.4f, length);
        }

        void Paint()
        {
            for (int i = 0; i < skins.Length; i++)
            {
                Drape(i, block);
                skins[i].SetPropertyBlock(block);
            }
        }

        public void Drape(int part, MaterialPropertyBlock target)
        {
            target.SetFloat(bonedId, part == 0 ? 1f : 0f);
            if (part != 0) return;
            Transform body = skins[0].transform;
            body.SetPositionAndRotation(rig.hips.position, rig.hips.rotation);
            Matrix4x4 back = body.worldToLocalMatrix;
            for (int i = 0; i < jointCount; i++) bends[i] = back * joints[i].localToWorldMatrix * Matrix4x4.Translate(-pivots[i]);
            target.SetMatrixArray(bonesId, bends);
        }

        void Cover(int i, Vector3 from, Vector3 to, float radius)
        {
            limbFrom[i] = new Vector4(from.x, from.y, from.z, radius);
            limbTo[i] = to;
        }
    }
}
