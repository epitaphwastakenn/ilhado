using UnityEngine;

namespace Ilhado
{
    public class MagicStaffGear : MagicGear
    {
        public Transform crystal;
        public Transform outerRing;
        public Transform innerRing;
        public Transform shards;
        public Transform ribbon;
        public Transform[] orbs = new Transform[0];
        public float orbRadius = 0.105f;
        public float bob = 0.006f;

        Vector3 crystalRest;
        Vector3 knot;
        Vector3 knotSpeed;
        Vector3 tail;
        Vector3 tailSpeed;
        Quaternion ribbonRest;
        float turn;
        float outerTurn;
        float innerTurn;
        float orbit;
        float spread = 1f;
        readonly float[] orbSize = new float[MagicRules.maxOrbs];

        void Awake()
        {
            crystalRest = crystal.localPosition;
            if (ribbon != null) ribbonRest = ribbon.localRotation;
        }

        protected override void Begin(in MagicState state)
        {
            for (int i = 0; i < orbSize.Length; i++) orbSize[i] = 0f;
            if (ribbon == null) return;
            knot = ribbon.position;
            knotSpeed = Vector3.zero;
            tail = Vector3.down;
            tailSpeed = Vector3.zero;
        }

        protected override void Struck(in MagicState state) => spread = 0.55f;

        protected override void Pose(in MagicState state, float dt)
        {
            float time = Time.time;
            float haste = Mathf.Lerp(state.dry ? 0.12f : 1f, 8f, state.power) + flare * 9f;
            turn += dt * 26f * haste;
            outerTurn += dt * 34f * haste;
            innerTurn -= dt * 52f * haste;
            crystal.localPosition = crystalRest + Vector3.forward * (Mathf.Sin(time * 1.8f) * bob + state.power * 0.004f + flare * 0.012f);
            crystal.localRotation = Quaternion.AngleAxis(turn, Vector3.forward);
            crystal.localScale = Vector3.one * (Mathf.Lerp(0.82f, 1f, state.energy) + 0.1f * state.power + 0.16f * flare);
            outerRing.localRotation = Quaternion.AngleAxis(outerTurn, new Vector3(0.94f, 0.2f, 0.28f));
            innerRing.localRotation = Quaternion.AngleAxis(innerTurn, new Vector3(0.16f, 0.96f, -0.22f));
            spread = Mathf.Lerp(spread, 1f + 0.22f * state.power, 1f - Mathf.Exp(-6f * dt));
            shards.localRotation = Quaternion.AngleAxis(-turn * 1.6f, Vector3.forward);
            shards.localScale = new Vector3(spread, spread, Mathf.Lerp(1f, spread, 0.4f));
            Orbs(state, dt);
            if (ribbon != null) Sway(dt);
        }

        void Orbs(in MagicState state, float dt)
        {
            orbit += dt * Mathf.Lerp(170f, 420f, state.power);
            for (int i = 0; i < orbs.Length; i++)
            {
                bool shown = i < state.orbs;
                orbSize[i] = shown ? Mathf.Min(1f, orbSize[i] + dt * 5.5f) : 0f;
                bool visible = orbSize[i] > 0.001f;
                if (orbs[i].gameObject.activeSelf != visible) orbs[i].gameObject.SetActive(visible);
                if (!visible) continue;
                float angle = (orbit + i * 360f / orbs.Length) * Mathf.Deg2Rad;
                float lift = Mathf.Sin(angle * 2f + i) * 0.016f;
                orbs[i].localPosition = crystalRest + new Vector3(Mathf.Cos(angle) * orbRadius, Mathf.Sin(angle) * orbRadius, lift);
                orbs[i].localScale = Vector3.one * (Back(orbSize[i]) * (1f + 0.1f * Mathf.Sin(Time.time * 19f + i * 2f)));
            }
        }

        void Sway(float dt)
        {
            if (dt <= 0f) return;
            Vector3 now = ribbon.position;
            Vector3 speed = (now - knot) / dt;
            knot = now;
            if (speed.sqrMagnitude > 900f)
            {
                knotSpeed = Vector3.zero;
                return;
            }
            Vector3 push = Vector3.ClampMagnitude((speed - knotSpeed) / dt, 45f);
            knotSpeed = Vector3.Lerp(knotSpeed, speed, 1f - Mathf.Exp(-20f * dt));
            var breeze = new Vector3(Mathf.Sin(Time.time * 1.3f), 0f, Mathf.Cos(Time.time * 0.9f)) * 0.9f;
            tailSpeed += (Vector3.down * 26f + breeze - push * 0.32f) * dt;
            tailSpeed *= Mathf.Exp(-3.4f * dt);
            tail = (tail + tailSpeed * dt).normalized;
            tailSpeed = Vector3.ProjectOnPlane(tailSpeed, tail);
            Vector3 local = ribbon.parent.InverseTransformDirection(tail);
            Vector3 rest = ribbonRest * Vector3.back;
            Vector3 hang = Vector3.RotateTowards(rest, local, 62f * Mathf.Deg2Rad, 0f);
            ribbon.localRotation = Quaternion.FromToRotation(rest, hang) * ribbonRest;
        }
    }
}
