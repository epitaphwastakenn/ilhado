using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class Explosive
    {
        const float airDrag = 0.05f;
        const float airSpinDrag = 0.6f;
        const float groundDrag = 1.6f;
        const float groundDragGain = 2.6f;
        const float groundDragMost = 7f;
        const float groundSpinDrag = 5f;
        const float reboundMost = 2.8f;
        const float gripSpeed = 6f;
        const float gripShare = 0.45f;
        const float settleSpeed = 0.55f;
        const float settleTime = 0.12f;
        const float growTime = 0.18f;
        const float flareReach = 0.22f;
        const float steepest = 0.78f;

        public static readonly List<Explosive> armed = new List<Explosive>(8);

        bool touching;
        bool flatEnough;
        float settled;
        float grounded;
        float grown;

        public float fuseLeft => IsSpawned ? (float)(detonateTime.Value - NetworkManager.ServerTime.Time) : 0f;
        public bool isThreat => IsSpawned && !exploded && kind != ExplosiveKind.Fire && !IsLauncherRound(NetworkManager.ServerTime.Time);

        bool IsLauncherRound(double now) => impact || detonateTime.Value - now > fuseTime + 0.5;

        void BeginMotion()
        {
            armed.Add(this);
            if (streak != null) streak.Clear();
            if (visual != null && shownScale > 1f) visual.transform.localScale = Vector3.one;
            if (body != null) body.maxAngularVelocity = 40f;
        }

        Vector3 LaunchSpin()
        {
            Vector3 side = Vector3.Cross(Vector3.up, launchVelocity);
            side = side.sqrMagnitude > 0.01f ? side.normalized : transform.right;
            return (side + Random.insideUnitSphere * 0.35f) * spinSpeed;
        }

        void GrowVisual()
        {
            if (grown >= 1f || visual == null || shownScale <= 1f) return;
            grown = Mathf.Min(1f, grown + Time.deltaTime / growTime);
            visual.transform.localScale = Vector3.one * Mathf.Lerp(1f, shownScale, grown);
        }

        void Flash()
        {
            ParticleSystem.MainModule main = flare.main;
            main.startSize = Mathf.Clamp(FaceFlare() * 0.045f, 0.4f, 1f);
            flare.Play();
        }

        float FaceFlare()
        {
            Camera view = HudProjection.LocalCamera();
            if (view == null) return 0f;
            Vector3 center = visual != null ? visual.transform.position : transform.position;
            Vector3 toward = view.transform.position - center;
            float away = toward.magnitude;
            if (away > 0.01f) flare.transform.position = center + toward * (Mathf.Min(flareReach, away * 0.5f) / away);
            return away;
        }

        void Grip(Vector3 normal, float hit)
        {
            if (body == null || body.isKinematic) return;
            Vector3 velocity = body.linearVelocity;
            Vector3 along = Vector3.ProjectOnPlane(velocity, normal);
            Vector3 rebound = Vector3.ClampMagnitude(velocity - along, reboundMost);
            body.linearVelocity = rebound + along * (1f - gripShare * Mathf.Clamp01(hit / gripSpeed));
        }

        void OnCollisionStay(Collision collision)
        {
            if (kind != ExplosiveKind.Grenade || collision.contactCount == 0) return;
            touching = true;
            if (collision.GetContact(0).normal.y > steepest) flatEnough = true;
        }

        void FixedUpdate()
        {
            if (!IsServer || !IsSpawned || impact || kind != ExplosiveKind.Grenade || body == null || body.isKinematic) return;
            if (touching) grounded += Time.fixedDeltaTime;
            body.linearDamping = touching ? Mathf.Min(groundDragMost, groundDrag + groundDragGain * grounded) : airDrag;
            body.angularDamping = touching ? groundSpinDrag : airSpinDrag;
            settled = touching && flatEnough && body.linearVelocity.sqrMagnitude < settleSpeed * settleSpeed ? settled + Time.fixedDeltaTime : 0f;
            RigidbodyConstraints wanted = settled > settleTime ? RigidbodyConstraints.FreezeRotation : RigidbodyConstraints.None;
            if (body.constraints != wanted) body.constraints = wanted;
            touching = false;
            flatEnough = false;
        }
    }
}
