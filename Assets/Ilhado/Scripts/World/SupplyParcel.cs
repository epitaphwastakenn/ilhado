using UnityEngine;

namespace Ilhado
{
    public class SupplyParcel : MonoBehaviour, IPoolable
    {
        public Transform box;
        public Transform chute;
        public Transform canopy;
        public Transform lines;
        public GameObject straps;
        public GameObject[] sides = new GameObject[0];
        public GameObject[] tops = new GameObject[0];
        public ParticleSystem blink;

        SoundLoop wind;
        Vector3 chuteRest;

        void Awake() => chuteRest = chute.localPosition;

        public void OnSpawned() { }

        public void OnDespawned()
        {
            if (wind != null) wind.Stop();
        }

        public void Begin(int origin)
        {
            for (int i = 0; i < sides.Length; i++) sides[i].SetActive(i == origin);
            for (int i = 0; i < tops.Length; i++) tops[i].SetActive(i == origin);
            box.gameObject.SetActive(true);
            chute.localPosition = chuteRest;
            chute.localRotation = Quaternion.identity;
            if (wind == null) wind = SoundLoop.Attach(transform, SfxId.ParachuteWind, 85f, 0f);
        }

        public void Hang(Vector3 position, Quaternion rotation, float open, float age)
        {
            transform.SetPositionAndRotation(position, rotation);
            bool shown = open > 0.01f;
            if (chute.gameObject.activeSelf != shown) chute.gameObject.SetActive(shown);
            if (straps.activeSelf != shown) straps.SetActive(shown);
            float breathe = 1f + 0.025f * Mathf.Sin(age * 3.1f) * open;
            float burst = open * (1f + 0.22f * Mathf.Sin(Mathf.Clamp01(open) * Mathf.PI));
            float wide = Mathf.Lerp(0.12f, 1f, burst) * breathe;
            canopy.localScale = new Vector3(wide, Mathf.Lerp(1.12f, 1f, open) / breathe, wide);
            lines.localScale = canopy.localScale;
            if (wind != null) wind.Set(open > 0.05f, 0.7f * open, 1f);
        }

        public void Collapse(float since, Vector3 drift)
        {
            float t = Mathf.Clamp01(since / 5f);
            if (straps.activeSelf) straps.SetActive(false);
            if (chute.gameObject.activeSelf != t < 1f) chute.gameObject.SetActive(t < 1f);
            float ease = 1f - (1f - t) * (1f - t);
            float sag = Mathf.Clamp01(since / 2.6f);
            Vector3 push = drift.sqrMagnitude > 0.01f ? drift.normalized : transform.right;
            chute.position = transform.TransformPoint(chuteRest) + push * (ease * 5.5f) + Vector3.down * (sag * sag * 2.4f + Mathf.Clamp01((since - 2.6f) / 2.4f) * 6f);
            chute.rotation = Quaternion.AngleAxis(ease * 62f, Vector3.Cross(Vector3.up, push)) * transform.rotation;
            float wide = 1f + 0.18f * sag;
            canopy.localScale = new Vector3(wide, Mathf.Lerp(1f, 0.55f, sag), wide * Mathf.Lerp(1f, 0.72f, sag));
            lines.localScale = canopy.localScale;
            if (wind != null) wind.Stop();
        }
    }
}
