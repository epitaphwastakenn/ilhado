using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed class VultoViewer
    {
        public const int sightMask = Layers.defaultMask | Layers.worldMask | Layers.structureMask | Layers.vehicleHullMask;
        const float skin = 0.06f;

        Quaternion unturn = Quaternion.identity;
        float lastYaw;
        float lastPitch;
        bool known;

        public PlayerAgent agent { get; private set; }
        public Camera view { get; private set; }
        public Vector3 eye { get; private set; }
        public Vector3 forward { get; private set; }
        public Vector3 drift { get; private set; }
        public float yaw { get; private set; }
        public float turn { get; private set; }
        public float turnRate { get; private set; }
        public float halfWide { get; private set; }
        public float halfTall { get; private set; }
        public float fov { get; private set; }
        public bool scoped { get; private set; }
        public float zoom { get; private set; } = 1f;

        public void Forget()
        {
            known = false;
            agent = null;
            view = null;
        }

        public bool Refresh(PlayerAgent player, Camera camera, float dt)
        {
            agent = player;
            view = camera;
            if (camera == null) return false;
            Transform frame = camera.transform;
            Vector3 last = eye;
            eye = frame.position;
            forward = frame.forward;
            unturn = Quaternion.Inverse(frame.rotation);
            fov = camera.fieldOfView;
            halfTall = fov * 0.5f;
            halfWide = Mathf.Atan(Mathf.Tan(halfTall * Mathf.Deg2Rad) * camera.aspect) * Mathf.Rad2Deg;
            yaw = Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg;
            float pitch = Mathf.Asin(Mathf.Clamp(forward.y, -1f, 1f)) * Mathf.Rad2Deg;
            if (known && dt > 0.0001f)
            {
                turn = Mathf.DeltaAngle(lastYaw, yaw) / dt;
                turnRate = Mathf.Max(Mathf.Abs(turn), Mathf.Abs(pitch - lastPitch) / dt);
                drift = (eye - last) / dt;
            }
            else
            {
                turn = 0f;
                turnRate = 0f;
                drift = Vector3.zero;
            }
            lastYaw = yaw;
            lastPitch = pitch;
            known = true;
            WeaponController weapon = player != null ? player.weapon : null;
            scoped = weapon != null && weapon.scopeView && weapon.aimBlend > 0.9f;
            zoom = scoped ? weapon.scopeZoom : 1f;
            return true;
        }

        public bool Outside(List<Vector3> points, float margin)
        {
            float wide = Mathf.Min(88f, halfWide + margin) * Mathf.Deg2Rad;
            float tall = Mathf.Min(88f, halfTall + margin) * Mathf.Deg2Rad;
            float wideCos = Mathf.Cos(wide);
            float wideSin = Mathf.Sin(wide);
            float tallCos = Mathf.Cos(tall);
            float tallSin = Mathf.Sin(tall);
            bool right = true;
            bool left = true;
            bool above = true;
            bool below = true;
            for (int i = 0; i < points.Count; i++)
            {
                Vector3 local = unturn * (points[i] - eye);
                right &= local.x * wideCos - local.z * wideSin > 0f;
                left &= -local.x * wideCos - local.z * wideSin > 0f;
                above &= local.y * tallCos - local.z * tallSin > 0f;
                below &= -local.y * tallCos - local.z * tallSin > 0f;
                if (!right && !left && !above && !below) return false;
            }
            return true;
        }

        public float Near(Vector3 point)
        {
            float distance = Vector3.Distance(eye, point);
            return agent != null ? Mathf.Min(distance, Vector3.Distance(agent.transform.position + Vector3.up * 1.5f, point)) : distance;
        }

        public float Aside(Vector3 point)
        {
            Vector3 way = point - eye;
            return way.sqrMagnitude > 0.0001f ? Vector3.Angle(forward, way) : 0f;
        }

        public bool Clear(Vector3 point)
        {
            Vector3 way = point - eye;
            float distance = way.magnitude;
            return distance < 0.2f || !Physics.Raycast(eye, way / distance, distance - skin, sightMask, QueryTriggerInteraction.Ignore);
        }

        public int CountClear(List<Vector3> points, int first, int stride)
        {
            int clear = 0;
            for (int i = first; i < points.Count; i += stride)
            {
                if (Clear(points[i])) clear++;
            }
            return clear;
        }
    }
}
