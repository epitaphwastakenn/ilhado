using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public struct PortraitFrame
    {
        public float yaw;
        public float pitch;
        public float side;
        public float height;
        public float span;
        public float depth;

        public PortraitFrame(float yaw, float pitch, float side, float height, float span, float depth = 0f)
        {
            this.depth = depth;
            this.yaw = yaw;
            this.pitch = pitch;
            this.side = side;
            this.height = height;
            this.span = span;
        }

        public static PortraitFrame Lerp(PortraitFrame a, PortraitFrame b, float t)
        {
            return new PortraitFrame(Mathf.LerpAngle(a.yaw, b.yaw, t), Mathf.Lerp(a.pitch, b.pitch, t), Mathf.Lerp(a.side, b.side, t), Mathf.Lerp(a.height, b.height, t), Mathf.Lerp(a.span, b.span, t), Mathf.Lerp(a.depth, b.depth, t));
        }
    }

    public static class PortraitRig
    {
        public const float lens = 16f;

        public static void Aim(Transform camera, Vector3 feet, PortraitFrame frame)
        {
            float distance = Mathf.Max(0.4f, frame.span * 0.5f / Mathf.Tan(lens * 0.5f * Mathf.Deg2Rad));
            Quaternion around = Quaternion.Euler(frame.pitch, 180f, 0f);
            Vector3 focus = feet + new Vector3(-frame.side, frame.height, frame.depth);
            camera.SetPositionAndRotation(focus - around * Vector3.forward * distance, around);
        }

        public static Camera AddCamera(Transform parent, float depth)
        {
            var go = new GameObject("PortraitCamera");
            go.transform.SetParent(parent, false);
            var camera = go.AddComponent<Camera>();
            camera.enabled = false;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.2f, 0.23f, 0.275f, 0f);
            camera.fieldOfView = lens;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 26f;
            camera.allowHDR = false;
            camera.allowMSAA = true;
            camera.cullingMask = ~((1 << Layers.ui) | Layers.viewModelMask);
            camera.depth = depth;
            return camera;
        }

        public static void AddLights(Transform parent, Light[] lights)
        {
            lights[0] = AddLight(parent, "KeyLight", new Vector3(-1.5f, 2.9f, 2.7f), new Color(1f, 0.95f, 0.87f), 7f);
            lights[1] = AddLight(parent, "FillLight", new Vector3(2.4f, 1.1f, 2f), new Color(0.66f, 0.77f, 1f), 2.8f);
            lights[2] = AddLight(parent, "RimLight", new Vector3(0.8f, 2.4f, -2.3f), new Color(1f, 0.84f, 0.6f), 8f);
        }

        static Light AddLight(Transform parent, string name, Vector3 offset, Color color, float intensity)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = offset;
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = 10f;
            light.shadows = LightShadows.None;
            light.renderMode = LightRenderMode.ForcePixel;
            light.enabled = false;
            return light;
        }
    }

    [DefaultExecutionOrder(350)]
    [DisallowMultipleComponent]
    public sealed class CharacterPortraits : MonoBehaviour
    {
        public sealed class Request
        {
            public CharacterProfile profile;
            public PortraitFrame frame;
            public RenderTexture target;
            public PortraitFrame[] frames;
            public RenderTexture[] targets;
            public Action<CharacterModel> dress;
            public Action<Request> finished;
            public bool posed;
            public bool cancelled;
            internal int shot;

            internal int shotCount => frames != null ? frames.Length : 1;
        }

        sealed class Booth
        {
            public GameObject body;
            public CharacterModel model;
            public Request request;
            public bool posed;
            public SkinnedMeshRenderer skin;
        }

        const int boothCount = 3;

        int largest;
        const float spacing = 9f;

        public Vector3 origin = new Vector3(0f, -640f, 0f);

        readonly Booth[] booths = new Booth[boothCount];
        readonly Light[] lights = new Light[3];
        readonly List<Request> queue = new List<Request>();
        Transform rig;
        Camera lens;

        public bool isBusy
        {
            get
            {
                if (queue.Count > 0) return true;
                for (int i = 0; i < booths.Length; i++)
                {
                    if (booths[i] != null && booths[i].request != null) return true;
                }
                return false;
            }
        }

        public static CharacterPortraits Create(GameObject prefab)
        {
            if (prefab == null || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return null;
            var go = new GameObject("CharacterPortraits");
            var portraits = go.AddComponent<CharacterPortraits>();
            portraits.Setup(prefab);
            return portraits;
        }

        void Setup(GameObject prefab)
        {
            rig = new GameObject("PortraitRig").transform;
            rig.SetParent(transform, false);
            lens = PortraitRig.AddCamera(rig, -30f);
            PortraitRig.AddLights(rig, lights);
            for (int i = 0; i < boothCount; i++)
            {
                GameObject body = Instantiate(prefab, origin + new Vector3(i * spacing, 0f, 0f), Quaternion.identity, transform);
                body.name = "PortraitDoll" + i;
                var booth = new Booth { body = body, model = body.GetComponentInChildren<CharacterModel>(true) };
                if (booth.model == null) continue;
                booth.model.autoAnimate = false;
                booth.model.closeUp = true;
                booth.model.stillShot = true;
                booth.model.SharpenLook(CharacterTailor.crowdWidth);
                booths[i] = booth;
            }
        }

        public void Ask(Request request)
        {
            queue.Add(request);
        }

        public void Forget()
        {
            for (int i = 0; i < queue.Count; i++) queue[i].cancelled = true;
            queue.Clear();
            for (int i = 0; i < booths.Length; i++)
            {
                if (booths[i] != null && booths[i].request != null) booths[i].request.cancelled = true;
            }
        }

        void LateUpdate()
        {
            for (int i = 0; i < booths.Length; i++)
            {
                Booth booth = booths[i];
                if (booth == null) continue;
                if (booth.request != null && booth.request.cancelled) booth.request = null;
                if (booth.request != null && booth.model.lookReady && !booth.model.lookBusy) Shoot(booth);
                while (booth.request == null && queue.Count > 0)
                {
                    Request next = queue[0];
                    queue.RemoveAt(0);
                    if (!next.cancelled) Pose(booth, next);
                }
            }
        }

        bool Grew(Booth booth)
        {
            if (booth.skin == null) booth.skin = booth.model.GetComponentInChildren<SkinnedMeshRenderer>(true);
            int count = booth.skin != null && booth.skin.sharedMesh != null ? booth.skin.sharedMesh.vertexCount : 0;
            if (count <= largest) return false;
            largest = count;
            return true;
        }

        static void Pose(Booth booth, Request request)
        {
            booth.request = request;
            booth.model.ApplyProfile(request.profile);
            request.dress?.Invoke(booth.model);
        }

        static void Settle(Booth booth, bool idle)
        {
            const float step = 0.05f;
            booth.posed = idle;
            if (idle) booth.model.ShowIdle();
            for (int i = 0; i < 46; i++) booth.model.Animate(Vector3.zero, true, false, false, false, 0f, step);
            for (int i = 0; i < 8 && !booth.model.eyesOpen; i++) booth.model.Animate(Vector3.zero, true, false, false, false, 0f, step);
        }

        void Shoot(Booth booth)
        {
            Request request = booth.request;
            if (request.shot == 0 && (request.posed || booth.posed)) Settle(booth, request.posed);
            PortraitFrame frame = request.frames != null ? request.frames[request.shot] : request.frame;
            RenderTexture target = request.targets != null ? request.targets[request.shot] : request.target;
            rig.position = booth.body.transform.position;
            booth.body.transform.rotation = Quaternion.Euler(0f, frame.yaw, 0f);
            PortraitRig.Aim(lens.transform, rig.position, frame);
            if (target != null)
            {
                SetLights(true);
                lens.targetTexture = target;
                lens.aspect = target.width / (float)target.height;
                lens.Render();
                lens.targetTexture = null;
                SetLights(false);
                if (Grew(booth)) return;
            }
            request.shot++;
            if (request.shot < request.shotCount) return;
            booth.request = null;
            request.finished?.Invoke(request);
        }

        void SetLights(bool on)
        {
            for (int i = 0; i < lights.Length; i++) lights[i].enabled = on;
        }
    }
}
