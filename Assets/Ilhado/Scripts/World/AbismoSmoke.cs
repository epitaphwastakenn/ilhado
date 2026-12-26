using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public class AbismoSmoke : MonoBehaviour
    {
        const float reach = 170f;
        const float glance = 0.5f;
        const float perSecond = 2.4f;

        struct Flue
        {
            public Vector3 mouth;
            public float size;
            public float rise;
            public float share;
            public float debt;
        }

        readonly List<Flue> flues = new List<Flue>();
        ParticleSystem puffs;
        float timer;
        float gust;

        public static void Add(Transform root, Vector3 mouth, float size, float rise)
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null || AbismoLibrary.instance == null || AbismoLibrary.instance.smoke == null) return;
            AbismoSmoke host = root.GetComponentInChildren<AbismoSmoke>();
            if (host == null)
            {
                host = new GameObject("Fumaça das chaminés").AddComponent<AbismoSmoke>();
                host.transform.SetParent(root, false);
                host.puffs = Instantiate(AbismoLibrary.instance.smoke, host.transform);
                host.puffs.gameObject.SetActive(true);
                host.puffs.Play(true);
            }
            host.flues.Add(new Flue { mouth = mouth, size = size, rise = rise, debt = Random.value });
        }

        void Update()
        {
            float dt = Time.deltaTime;
            timer -= dt;
            if (timer <= 0f)
            {
                timer = glance;
                Measure();
            }
            gust += dt;
            var wind = new Vector3(Mathf.Sin(gust * 0.11f) * 0.5f, 0f, Mathf.Cos(gust * 0.07f) * 0.5f);
            for (int i = 0; i < flues.Count; i++)
            {
                Flue flue = flues[i];
                if (flue.share <= 0f) continue;
                flue.debt += perSecond * flue.share * dt;
                if (flue.debt >= 1f)
                {
                    flue.debt -= 1f;
                    var puff = new ParticleSystem.EmitParams { position = flue.mouth + Random.insideUnitSphere * (flue.size * 0.2f), startLifetime = Random.Range(4.2f, 6.6f), startSize = flue.size * Random.Range(1f, 1.5f), rotation = Random.Range(0f, 360f), applyShapeToPosition = false };
                    float shade = Random.Range(0.5f, 0.66f);
                    puff.velocity = new Vector3(wind.x * Random.Range(0.6f, 1.2f), flue.rise * Random.Range(0.18f, 0.26f), wind.z * Random.Range(0.6f, 1.2f));
                    puff.startColor = new Color(shade * 0.94f, shade * 0.98f, shade * 1.06f, 0.5f);
                    puffs.Emit(puff, 1);
                }
                flues[i] = flue;
            }
        }

        void Measure()
        {
            Camera view = Game.localPlayer != null && Game.localPlayer.cameraRig != null ? Game.localPlayer.cameraRig.worldCamera : Camera.main;
            float scale = Mathf.Lerp(0.4f, 1f, Mathf.Clamp01(GraphicsOptions.effectScale));
            for (int i = 0; i < flues.Count; i++)
            {
                Flue flue = flues[i];
                float away = view != null ? Vector3.Distance(view.transform.position, flue.mouth) : float.MaxValue;
                flue.share = away > reach ? 0f : scale * Mathf.Lerp(1f, 0.45f, away / reach);
                flues[i] = flue;
            }
        }
    }
}
