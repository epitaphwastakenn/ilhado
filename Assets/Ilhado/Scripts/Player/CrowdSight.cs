using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class CrowdSight
    {
        const float shadowReach = 16f;
        const float closeSpan = 34f;
        const float middleSpan = 84f;
        const float middleInterval = 1f / 30f;
        const float farInterval = 1f / 15f;

        sealed class View
        {
            public readonly Plane[] planes = new Plane[6];
            public Vector3 eye;
            public float zoom;
        }

        static Camera[] cameras = new Camera[4];
        static View[] views = new View[0];
        static int count;
        static int frame = -1;

        public static float Interval(Vector3 point)
        {
            Look();
            float interval = float.PositiveInfinity;
            for (int i = 0; i < count; i++)
            {
                if (!Reaches(views[i], point)) continue;
                float span = Vector3.Distance(views[i].eye, point) * views[i].zoom;
                interval = Mathf.Min(interval, span < closeSpan ? 0f : span < middleSpan ? middleInterval : farInterval);
            }
            return interval;
        }

        static bool Reaches(View view, Vector3 point)
        {
            for (int i = 0; i < view.planes.Length; i++)
            {
                if (view.planes[i].GetDistanceToPoint(point) < -shadowReach) return false;
            }
            return true;
        }

        static void Look()
        {
            if (frame == Time.frameCount) return;
            frame = Time.frameCount;
            count = 0;
            if (cameras.Length < Camera.allCamerasCount) cameras = new Camera[Camera.allCamerasCount];
            if (views.Length < cameras.Length) System.Array.Resize(ref views, cameras.Length);
            int found = Camera.GetAllCameras(cameras);
            for (int i = 0; i < found; i++)
            {
                Camera camera = cameras[i];
                if ((camera.cullingMask & ~Layers.viewModelMask) == 0) continue;
                if (views[count] == null) views[count] = new View();
                View view = views[count++];
                GeometryUtility.CalculateFrustumPlanes(camera, view.planes);
                view.eye = camera.transform.position;
                view.zoom = camera.orthographic ? 0f : Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            }
        }
    }
}
