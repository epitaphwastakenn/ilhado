using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public sealed class CavernSpike : MonoBehaviour
    {
        public const float fall = 3f;
        const float rest = 7.5f;
        const float leave = 2.2f;
        const int shapes = 4;

        static readonly Stack<CavernSpike> idle = new Stack<CavernSpike>();
        static readonly Mesh[] bodies = new Mesh[shapes];
        static Mesh plume;

        MeshFilter body;
        MeshRenderer skin;
        GameObject trail;
        Vector3 top;
        Vector3 ground;
        Quaternion tilt;
        float size;
        float settled;
        bool dropping;
        bool landed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            idle.Clear();
            for (int i = 0; i < shapes; i++) bodies[i] = null;
            plume = null;
        }

        public static CavernSpike Take(Vector3 roof, Vector3 floor, float scale, int seed)
        {
            CavernSpike spike = null;
            while (idle.Count > 0 && spike == null) spike = idle.Pop();
            if (spike == null) spike = Forge();
            spike.gameObject.SetActive(true);
            spike.body.sharedMesh = Shape(Mathf.Abs(seed) % shapes);
            spike.top = roof;
            spike.ground = floor;
            spike.size = scale;
            spike.tilt = Quaternion.Euler((WorldNoise.Hash01(seed, 1, 3) - 0.5f) * 22f, WorldNoise.Hash01(seed, 2, 3) * 360f, (WorldNoise.Hash01(seed, 3, 3) - 0.5f) * 22f);
            spike.dropping = false;
            spike.landed = false;
            spike.settled = 0f;
            spike.trail.SetActive(false);
            spike.transform.localScale = Vector3.one * scale;
            spike.transform.SetPositionAndRotation(roof, spike.tilt);
            return spike;
        }

        static CavernSpike Forge()
        {
            var holder = new GameObject("Estalactite") { layer = Layers.world };
            var spike = holder.AddComponent<CavernSpike>();
            spike.body = holder.AddComponent<MeshFilter>();
            spike.skin = holder.AddComponent<MeshRenderer>();
            CavernLibrary library = CavernLibrary.instance;
            spike.skin.sharedMaterial = library != null ? library.stone : null;
            spike.trail = new GameObject("Poeira");
            spike.trail.transform.SetParent(holder.transform, false);
            spike.trail.AddComponent<MeshFilter>().sharedMesh = Plume();
            var dust = spike.trail.AddComponent<MeshRenderer>();
            dust.sharedMaterial = library != null ? library.mist : null;
            dust.shadowCastingMode = ShadowCastingMode.Off;
            return spike;
        }

        static Mesh Shape(int index)
        {
            if (bodies[index] != null) return bodies[index];
            var kit = new StoneKit();
            var tone = new StoneTone { rock = Color.Lerp(Palette.ColorOf(Swatch.CavernRock), Palette.ColorOf(Swatch.CavernRockLight), index * 0.2f), layer = 1f };
            int levels = 6;
            var centers = new Vector3[levels];
            var radii = new float[levels];
            for (int i = 0; i < levels; i++)
            {
                float t = i / (levels - 1f);
                centers[i] = new Vector3(Mathf.Sin(t * 5f + index) * 0.16f, 3.2f - t * 11.5f, Mathf.Cos(t * 4f + index) * 0.16f);
                radii[i] = Mathf.Max(0.03f, 1.55f * Mathf.Pow(1f - t, 0.8f) * (1f + 0.14f * Mathf.Sin(t * 11f + index)));
            }
            kit.Rings(centers, radii, 7, 70 + index, tone, StoneKit.Shade(tone, 1.35f), 0.32f, true, false, false);
            var mesh = new Mesh { name = "Estalactite" };
            mesh.SetVertices(kit.points);
            mesh.SetColors(kit.colors);
            mesh.SetUVs(0, kit.looks);
            mesh.SetTriangles(kit.indices, 0);
            mesh.RecalculateBounds();
            bodies[index] = mesh;
            return mesh;
        }

        static Mesh Plume()
        {
            if (plume != null) return plume;
            var kit = new SheetKit();
            for (int i = 0; i < 12; i++)
            {
                float roll = WorldNoise.Hash01(i, 5, 17);
                kit.Board(new Vector3((roll - 0.5f) * 1.6f, 2f, (WorldNoise.Hash01(i, 6, 17) - 0.5f) * 1.6f), new Color(0.72f, 0.74f, 0.78f, i / 12f), 1.5f + roll * 1.6f, 0.9f, new Vector4((roll - 0.5f) * 3f, 14f + roll * 8f, (WorldNoise.Hash01(i, 7, 17) - 0.5f) * 3f, 1.4f));
            }
            plume = new Mesh { name = "RastroDePoeira" };
            plume.SetVertices(kit.points);
            plume.SetColors(kit.colors);
            plume.SetUVs(0, kit.first);
            plume.SetUVs(1, kit.second);
            plume.SetTriangles(kit.indices, 0);
            plume.bounds = new Bounds(new Vector3(0f, 10f, 0f), new Vector3(16f, 34f, 16f));
            return plume;
        }

        public bool Pose(float age, float impact, bool loud)
        {
            float start = impact - fall;
            if (age < start)
            {
                float shake = Mathf.Clamp01((age - start + 2.6f) / 2.6f);
                Vector3 sway = new Vector3(Mathf.Sin(age * 47f + size * 9f), 0f, Mathf.Cos(age * 53f + size * 5f)) * (0.12f * shake * shake);
                transform.SetPositionAndRotation(top + sway - Vector3.up * (shake * 0.6f), tilt);
                return true;
            }
            if (!dropping)
            {
                dropping = true;
                trail.SetActive(true);
                if (loud) Sfx.PlayAt(SfxId.StalactiteFall, Vector3.Lerp(top, ground, 0.7f), 1f, Random.Range(0.9f, 1.08f));
            }
            float u = Mathf.Clamp01((age - start) / fall);
            Vector3 seat = ground + Vector3.up * (4.6f * size);
            Vector3 place = Vector3.Lerp(top, seat, u * u);
            transform.SetPositionAndRotation(place, Quaternion.Slerp(tilt, Quaternion.Euler(0f, tilt.eulerAngles.y, 0f), Mathf.Min(1f, u * 2.4f)));
            if (u < 1f) return true;
            landed = true;
            settled = 0f;
            return false;
        }

        void Update()
        {
            if (!landed) return;
            settled += Time.deltaTime;
            float sink = Mathf.Clamp01((settled - rest) / leave);
            float jolt = Mathf.Exp(-settled * 7f) * Mathf.Sin(settled * 60f) * 0.12f;
            transform.position = ground + Vector3.up * ((4.6f - 9.5f * sink * sink) * size - 0.5f) + new Vector3(jolt, 0f, -jolt);
            if (settled > 0.5f && trail.activeSelf) trail.SetActive(false);
            if (sink >= 1f) Release();
        }

        public void Release()
        {
            if (!gameObject.activeSelf) return;
            landed = false;
            gameObject.SetActive(false);
            idle.Push(this);
        }
    }
}
