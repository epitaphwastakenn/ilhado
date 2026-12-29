using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class LightRibbon : MonoBehaviour
    {
        const string shaderName = "Ilhado/LaserGlow";
        const int steps = 14;

        static readonly int fadeId = Shader.PropertyToID("_Fade");
        static readonly int colorId = Shader.PropertyToID("_Color");
        static readonly int gainId = Shader.PropertyToID("_Gain");
        static readonly int beamId = Shader.PropertyToID("_Beam");

        public static Camera view => Game.localPlayer != null && Game.localPlayer.cameraRig != null ? Game.localPlayer.cameraRig.worldCamera : Camera.main;

        MeshRenderer shown;
        Material skin;
        Mesh sheet;
        bool flare;
        float size;

        public static LightRibbon Beam(Transform parent, Vector3 from, Quaternion turn, float length, float near, float far, Color color, float gain)
        {
            var points = new Vector3[(steps + 1) * 2];
            var uvs = new Vector2[points.Length];
            var triangles = new int[steps * 6];
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                float half = Mathf.Lerp(near, far, t);
                points[i * 2] = new Vector3(-half, 0f, t * length);
                points[i * 2 + 1] = new Vector3(half, 0f, t * length);
                uvs[i * 2] = new Vector2(t, 0f);
                uvs[i * 2 + 1] = new Vector2(t, 1f);
                if (i == steps) break;
                int a = i * 2;
                int k = i * 6;
                triangles[k] = a;
                triangles[k + 1] = a + 2;
                triangles[k + 2] = a + 1;
                triangles[k + 3] = a + 1;
                triangles[k + 4] = a + 2;
                triangles[k + 5] = a + 3;
            }
            LightRibbon made = Make("Facho", parent, from, turn, points, uvs, triangles, color, gain, 1f);
            if (made != null) made.sheet.bounds = new Bounds(new Vector3(0f, 0f, length * 0.5f), new Vector3(far * 2f, far * 2f, length));
            return made;
        }

        public static LightRibbon Flare(Transform parent, Vector3 at, float size, Color color, float gain)
        {
            var points = new[] { new Vector3(-1f, -1f, 0f), new Vector3(-1f, 1f, 0f), new Vector3(1f, 1f, 0f), new Vector3(1f, -1f, 0f) };
            var uvs = new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right };
            LightRibbon made = Make("Clarão", parent, at, Quaternion.identity, points, uvs, new[] { 0, 1, 2, 0, 2, 3 }, color, gain, 0f);
            if (made == null) return null;
            made.flare = true;
            made.size = size;
            return made;
        }

        static LightRibbon Make(string name, Transform parent, Vector3 at, Quaternion turn, Vector3[] points, Vector2[] uvs, int[] triangles, Color color, float gain, float beam)
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return null;
            Shader shader = Shader.Find(shaderName);
            if (shader == null) return null;
            var host = new GameObject(name) { layer = Layers.world };
            host.transform.SetParent(parent, false);
            host.transform.localPosition = at;
            host.transform.localRotation = turn;
            var made = host.AddComponent<LightRibbon>();
            made.sheet = new Mesh { name = name, vertices = points, uv = uvs, triangles = triangles };
            made.sheet.RecalculateBounds();
            made.skin = new Material(shader) { name = name };
            made.skin.SetFloat(beamId, beam);
            made.skin.SetFloat(gainId, gain);
            made.skin.SetColor(colorId, color);
            host.AddComponent<MeshFilter>().sharedMesh = made.sheet;
            made.shown = host.AddComponent<MeshRenderer>();
            made.shown.sharedMaterial = made.skin;
            made.shown.shadowCastingMode = ShadowCastingMode.Off;
            made.shown.receiveShadows = false;
            made.shown.enabled = false;
            return made;
        }

        void OnDestroy()
        {
            Destroy(skin);
            Destroy(sheet);
        }

        public void Glow(float fade)
        {
            bool lit = fade > 0.004f;
            if (shown.enabled != lit) shown.enabled = lit;
            if (lit) skin.SetFloat(fadeId, Mathf.Clamp01(fade));
        }

        public void Face(Vector3 eye, Vector3 axis, float scale = 1f)
        {
            Vector3 toward = eye - transform.position;
            if (flare)
            {
                if (toward.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(-toward);
                transform.localScale = Vector3.one * (size * scale);
                return;
            }
            Vector3 up = Vector3.ProjectOnPlane(toward, axis);
            if (up.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(axis, up);
        }
    }
}
