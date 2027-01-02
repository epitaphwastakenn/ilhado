using UnityEngine;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class LighthouseBeam : MonoBehaviour
    {
        const float lensRoom = 2f;
        const float dip = 2.5f;
        const float farStar = 0.011f;
        const float nearHaze = 10f;
        const float fullHaze = 95f;

        static readonly Color warm = new Color(1f, 0.93f, 0.74f);

        readonly LightRibbon[] beams = new LightRibbon[2];
        LightRibbon star;
        PoiLamp lamp;
        Transform lens;
        float shine;

        public static void Raise(GameObject beacon, GameObject piece, float length, float lap)
        {
            if (beacon == null || !beacon.TryGetComponent(out PoiLamp lamp) || lamp.spinner == null) return;
            var beam = beacon.AddComponent<LighthouseBeam>();
            beam.lamp = lamp;
            if (lap > 0.5f) lamp.spinSpeed = 360f / lap;
            float reach = length > 1f ? length : 160f;
            for (int i = 0; i < 2; i++) beam.beams[i] = LightRibbon.Beam(lamp.spinner, Vector3.zero, Quaternion.Euler(dip, i * 180f, 0f), reach, 0.55f, reach * 0.075f, warm, 3.4f);
            beam.star = LightRibbon.Flare(beacon.transform, Vector3.zero, 1f, warm, 1.5f);
            foreach (AbismoSpin spin in piece.GetComponentsInChildren<AbismoSpin>(true))
            {
                if ((spin.transform.position - beacon.transform.position).sqrMagnitude < lensRoom * lensRoom * 4f) beam.lens = spin.transform;
            }
        }

        void OnEnable() => AbismoReach.settled += Settle;

        void OnDisable() => AbismoReach.settled -= Settle;

        void Settle(Camera view)
        {
            shine = lamp.glow != null && lamp.glow.enabled ? 1f : 0f;
            Show(view);
        }

        void LateUpdate()
        {
            bool night = lamp.glow != null && lamp.glow.enabled;
            shine = Mathf.MoveTowards(shine, night ? 1f : 0f, Time.deltaTime * 0.5f);
            if (lens != null) lamp.spinner.rotation = lens.rotation;
            Show(LightRibbon.view);
        }

        void Show(Camera view)
        {
            if (view == null || beams[0] == null || star == null) return;
            Vector3 eye = view.transform.position;
            Vector3 toEye = eye - transform.position;
            float away = toEye.magnitude;
            Vector3 heading = lamp.spinner.forward;
            float haze = shine * Mathf.Lerp(0.22f, 1f, Mathf.InverseLerp(nearHaze, fullHaze, away));
            float facing = Mathf.Abs(Vector3.Dot(new Vector3(toEye.x, 0f, toEye.z).normalized, heading));
            for (int i = 0; i < 2; i++)
            {
                beams[i].Glow(haze);
                if (shine > 0f) beams[i].Face(eye, Quaternion.AngleAxis(dip, Vector3.Cross(Vector3.up, i == 0 ? heading : -heading)) * (i == 0 ? heading : -heading));
            }
            float flash = Mathf.Pow(facing, 60f);
            star.Glow(shine * Mathf.Lerp(0.35f, 1f, flash));
            if (shine > 0f) star.Face(eye, heading, Mathf.Max(1.3f, away * farStar) * Mathf.Lerp(0.7f, 2.6f, flash));
        }
    }
}
