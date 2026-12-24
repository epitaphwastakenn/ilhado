using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class MoleBreach : MonoBehaviour, IPoolable
    {
        static readonly int heatId = Shader.PropertyToID("_Heat");
        static readonly int powerId = Shader.PropertyToID("_Power");
        static readonly List<Vector3> points = new List<Vector3>(2048);
        static readonly RaycastHit[] struck = new RaycastHit[8];

        public const float tunnelDepth = 14f;
        const int sides = 28;
        const int lineRows = 30;
        const float lineStart = -0.45f;
        const float lineSpan = 13.4f;
        const float linePower = 1.15f;
        const float lineEdge = 2.42f;

        static readonly float[] depths = new float[sides];
        static readonly float[] filled = new float[sides];

        public Transform[] rim = new Transform[0];
        public Transform[] stones = new Transform[0];
        public Renderer[] rocks = new Renderer[0];
        public MoleProjector cracks;
        public MoleProjector floorCracks;
        public Renderer[] shafts = new Renderer[0];
        public GameObject opening;
        public MeshFilter throat;
        public GameObject plug;
        public ParticleSystem[] dribble = new ParticleSystem[0];
        public ParticleSystem[] burst = new ParticleSystem[0];
        public ParticleSystem[] collapse = new ParticleSystem[0];
        public ParticleSystem[] dusty = new ParticleSystem[0];
        public Light crackLight;
        public float crackLightPeak = 15f;
        public float burstLightPeak = 80f;
        public float coolSeconds = 13f;

        readonly List<Vector3> liningRest = new List<Vector3>();
        MaterialPropertyBlock block;
        MoleThin thin;
        Material look;
        Mesh lining;
        Vector3[] stoneRest;
        Quaternion[] stoneTurn;
        float share;
        float openAge;
        float nextCrack;
        float lastShare;
        bool seated;
        bool opened;
        bool collapsed;

        void Awake()
        {
            thin = new MoleThin(this);
            stoneRest = Array.ConvertAll(stones, item => item.localPosition);
            stoneTurn = Array.ConvertAll(stones, item => item.localRotation);
            if (rocks.Length == 0) return;
            look = new Material(rocks[0].sharedMaterial);
            for (int i = 0; i < rocks.Length; i++) rocks[i].sharedMaterial = look;
        }

        void OnDestroy()
        {
            if (look != null) Destroy(look);
            if (lining != null) Destroy(lining);
        }

        public void OnSpawned()
        {
            thin.Apply();
            seated = false;
            opened = false;
            collapsed = false;
            share = 0f;
            lastShare = 0f;
            openAge = 0f;
            nextCrack = 0f;
            MoleTone.Learn(transform.position);
            MoleTone.Stain(dusty);
            if (opening != null) opening.SetActive(false);
            if (plug != null)
            {
                plug.SetActive(false);
                plug.transform.localPosition = Vector3.zero;
            }
            Warm(0f);
            Settle();
            Glare(0f);
        }

        public void OnDespawned()
        {
            thin.Silence();
        }

        static float Smooth(float from, float to, float value)
        {
            float t = Mathf.Clamp01((value - from) / (to - from));
            return t * t * (3f - 2f * t);
        }

        void Warm(float heat)
        {
            if (look != null) look.SetFloat(heatId, heat);
            if (opened) MoleHoles.Warm(transform.position, heat);
        }

        public void Crack(float amount)
        {
            share = amount;
            if (opened || collapsed) return;
            if (share > 0f)
            {
                for (int i = 0; i < dribble.Length; i++)
                {
                    if (!dribble[i].isPlaying) dribble[i].Play(true);
                }
            }
            if (share < nextCrack || share <= lastShare) return;
            nextCrack = share + Mathf.Lerp(0.2f, 0.07f, share) * UnityEngine.Random.Range(0.7f, 1.3f);
            lastShare = share;
            Sfx.PlayAt(SfxId.MoleCrack, transform.position + transform.forward * 0.6f, Mathf.Lerp(0.55f, 1f, share), Mathf.Lerp(1.12f, 0.86f, share));
        }

        public void Open(bool instant)
        {
            if (opened) return;
            opened = true;
            openAge = instant ? 30f : 0f;
            if (opening != null)
            {
                opening.SetActive(true);
                Line();
            }
            for (int i = 0; i < dribble.Length; i++) dribble[i].Stop(true, ParticleSystemStopBehavior.StopEmitting);
            if (instant) return;
            for (int i = 0; i < burst.Length; i++) burst[i].Play(true);
        }

        public void Collapse(bool instant)
        {
            if (collapsed) return;
            collapsed = true;
            if (plug != null) plug.SetActive(true);
            if (instant) return;
            for (int i = 0; i < collapse.Length; i++) collapse[i].Play(true);
            Sfx.PlayAt(SfxId.MoleDebris, transform.position + transform.forward, 1f, 1f);
        }

        void LateUpdate()
        {
            if (opened) openAge += Time.deltaTime;
            if (!seated) Seat();
            float heat = opened ? Mathf.Exp(-openAge * 3f / coolSeconds) : 1f;
            Warm(heat < 0.02f ? 0f : opened ? heat * 0.58f : share * share * 0.5f);
            Settle();
            float flicker = 0.7f + 0.6f * Mathf.PerlinNoise(Time.time * 9f, 3.3f);
            if (cracks != null) cracks.Drive(opened ? 1f : Smooth(0f, 1f, share), opened ? heat * 0.9f : (0.2f + 0.62f * share) * flicker);
            if (floorCracks != null) floorCracks.Drive(opened ? 1f : Smooth(0.3f, 1f, share) * 0.8f, opened ? heat * 0.34f : share * share * 0.2f * flicker);
            Glare(opened ? Mathf.Clamp01(1f - openAge * 7f) : Smooth(0.4f, 1f, share) * flicker);
            if (crackLight == null) return;
            float strength = opened ? burstLightPeak * Mathf.Exp(-openAge * 5f) + crackLightPeak * 0.6f * heat * heat : crackLightPeak * share * share * flicker;
            crackLight.enabled = strength > 0.05f;
            crackLight.intensity = strength;
            FxLights.Submit(crackLight.transform.position, opened ? 18f : 10f, crackLight.color, strength * 0.4f);
        }

        void Glare(float power)
        {
            block ??= new MaterialPropertyBlock();
            for (int i = 0; i < shafts.Length; i++)
            {
                shafts[i].enabled = power > 0.01f;
                if (power <= 0.01f) continue;
                block.SetFloat(powerId, power * (0.6f + 0.8f * Mathf.PerlinNoise(Time.time * 5f, i * 4.1f)));
                shafts[i].SetPropertyBlock(block);
            }
        }

        void Settle()
        {
            for (int i = 0; i < stones.Length; i++)
            {
                float roll = Mathf.PerlinNoise(i * 7.31f, 0.71f);
                float other = Mathf.PerlinNoise(i * 3.17f, 5.13f);
                float out01;
                float twist;
                if (!opened)
                {
                    float own = Smooth(0.25f + roll * 0.4f, 1.05f, share);
                    float quake = share > 0.2f ? (Mathf.PerlinNoise(Time.time * 17f, i * 2.3f) - 0.5f) * 0.09f * share : 0f;
                    out01 = Mathf.Lerp(-1.5f, -0.42f, own) + quake;
                    twist = quake * 40f;
                }
                else
                {
                    float t = Mathf.Clamp01(openAge / (0.32f + 0.3f * other));
                    float kick = 1f - (1f - t) * (1f - t) * (1f - t);
                    out01 = Mathf.Lerp(-0.42f, 0f, kick) + Mathf.Sin(t * Mathf.PI) * (0.25f + 0.45f * roll);
                    twist = Mathf.Sin(t * Mathf.PI) * (roll - 0.5f) * 70f;
                }
                stones[i].localPosition = stoneRest[i] + Vector3.forward * out01;
                stones[i].localRotation = stoneTurn[i] * Quaternion.Euler(twist, twist * 0.6f, 0f);
            }
        }

        static bool Wall(Vector3 flat, Vector3 axis, float reach, out Vector3 spot)
        {
            spot = flat;
            float best = float.MaxValue;
            int count = Physics.RaycastNonAlloc(flat + axis * reach, -axis, struck, reach * 2f, Layers.worldMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                float away = Mathf.Abs(struck[i].distance - reach);
                if (away >= best) continue;
                best = away;
                spot = struck[i].point;
            }
            return best < float.MaxValue;
        }

        void Seat()
        {
            seated = true;
            float reach = 2.6f * transform.lossyScale.x;
            for (int i = 0; i < rim.Length; i++)
            {
                Vector3 local = rim[i].localPosition;
                local.z = 0f;
                bool hit = Wall(transform.TransformPoint(local), transform.forward, reach, out Vector3 spot);
                rim[i].gameObject.SetActive(hit);
                if (hit) rim[i].position = spot;
            }
        }

        void Line()
        {
            if (throat == null || throat.sharedMesh == null) return;
            if (lining == null)
            {
                lining = Instantiate(throat.sharedMesh);
                lining.name = "TunelAjustado";
                lining.GetVertices(liningRest);
                throat.sharedMesh = lining;
            }
            Probe(throat.transform);
            points.Clear();
            for (int i = 0; i < liningRest.Count; i++)
            {
                Vector3 point = liningRest[i];
                float turn = Mathf.Repeat(Mathf.Atan2(point.x, point.y) / (Mathf.PI * 2f), 1f) * sides;
                int low = Mathf.FloorToInt(turn) % sides;
                float edge = Mathf.Lerp(depths[low], depths[(low + 1) % sides], turn - Mathf.Floor(turn));
                if (point.z > 0f) point.z = edge - 0.05f;
                else
                {
                    float row = (lineRows - 1) * Mathf.Pow(Mathf.Max(0f, lineStart - point.z) / lineSpan, 1f / linePower);
                    point.z = row < 0.5f ? edge - 0.5f : Mathf.Min(point.z, edge - 0.5f - 0.2f * row);
                }
                points.Add(point);
            }
            lining.SetVertices(points);
            lining.RecalculateBounds();
        }

        static void Probe(Transform place)
        {
            float reach = 5f * place.lossyScale.x;
            int found = 0;
            for (int i = 0; i < sides; i++)
            {
                float angle = i * Mathf.PI * 2f / sides;
                Vector3 flat = place.TransformPoint(new Vector3(Mathf.Sin(angle) * lineEdge, Mathf.Cos(angle) * lineEdge, 0f));
                bool hit = Wall(flat, place.forward, reach, out Vector3 spot);
                depths[i] = hit ? Mathf.Clamp(place.InverseTransformPoint(spot).z, -3.4f, 3.4f) : float.NaN;
                if (hit) found++;
            }
            for (int i = 0; i < sides; i++) filled[i] = float.IsNaN(depths[i]) ? found > 0 ? Bridge(i) : 0f : depths[i];
            Array.Copy(filled, depths, sides);
        }

        static float Bridge(int index)
        {
            float before = 0f;
            float after = 0f;
            for (int k = 1; k < sides; k++)
            {
                before = depths[(index - k + sides) % sides];
                if (!float.IsNaN(before)) break;
            }
            for (int k = 1; k < sides; k++)
            {
                after = depths[(index + k) % sides];
                if (!float.IsNaN(after)) break;
            }
            return Mathf.Max(before, after);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            points.Clear();
            Array.Clear(struck, 0, struck.Length);
            Array.Clear(depths, 0, sides);
            Array.Clear(filled, 0, sides);
        }
    }
}
