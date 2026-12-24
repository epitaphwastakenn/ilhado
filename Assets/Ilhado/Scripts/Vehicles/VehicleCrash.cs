using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public abstract partial class Vehicle
    {
        const float hurtFrom = 9f;
        const float mostHurt = 70f;
        const int impactSteps = 4;

        public float crashSpeed = 20f;
        public float gentleSpeed = 3.6f;
        public float crashWear = 0.65f;
        public bool crashExplodes;

        float lastJolt;
        Vector3 carried;
        Vector3 carriedSpin;
        bool crashed;
        int impactLeft;
        float impactJolt;
        Vector3 impactFrom;
        Vector3 impactPoint;
        Vector3 impactNormal;
        Vehicle impactOther;

        void KeepMomentum()
        {
            MeasureImpact();
            carried = body.linearVelocity;
            carriedSpin = body.angularVelocity;
        }

        void BeginImpact(ContactPoint touch, Vehicle other, float jolt)
        {
            bool open = impactLeft > 0;
            if (!open)
            {
                impactLeft = impactSteps;
                impactFrom = carried;
                impactJolt = 0f;
                impactOther = null;
            }
            impactJolt = Mathf.Max(impactJolt, jolt);
            if (other != null) impactOther = other;
            if (open && touch.normal.y >= impactNormal.y) return;
            impactPoint = touch.point;
            impactNormal = touch.normal;
        }

        void MeasureImpact()
        {
            if (impactLeft <= 0) return;
            impactJolt = Mathf.Max(impactJolt, (body.linearVelocity - impactFrom).magnitude);
            if (--impactLeft > 0) return;
            float jolt = impactJolt;
            if (impactNormal.y > 0.75f && impactOther == null) jolt -= Mathf.Min(jolt * 0.5f, 4f);
            if (jolt < 2.2f) return;
            BangRpc(jolt, impactPoint, impactNormal, impactOther != null && impactOther.IsSpawned ? impactOther.NetworkObjectId : 0);
        }

        protected void RestoreMomentum(float keep)
        {
            body.linearVelocity = carried * keep;
            body.angularVelocity = carriedSpin;
        }

        protected float carriedSpeed => carried.magnitude;
        protected Vector3 carriedVelocity => carried;

        float Jolt(Collision contact, ContactPoint touch, Vehicle other)
        {
            if (isTowed) return Mathf.Max(0f, -Vector3.Dot(carried, touch.normal));
            float change = (body.linearVelocity - carried).magnitude;
            if (crashExplodes && other == null) return Mathf.Max(change, -Vector3.Dot(carried, touch.normal));
            return Mathf.Max(contact.impulse.magnitude / Mathf.Max(1f, body.mass), change);
        }

        protected virtual float CrashWear(float jolt)
        {
            float hard = Mathf.Max(0f, jolt - gentleSpeed) / Mathf.Max(0.5f, crashSpeed - gentleSpeed);
            return maxHealth * crashWear * Mathf.Pow(hard, 1.4f);
        }

        protected void ReportCrash(float jolt, Vector3 point, Vector3 normal)
        {
            nextBang = Time.time + bangGap;
            lastJolt = jolt;
            BangRpc(jolt, point, normal, 0);
        }

        void HurtOccupants(float jolt, Vector3 normal, float mercy = 0f)
        {
            if (jolt <= hurtFrom) return;
            float amount = Mathf.Min((jolt - hurtFrom) * 3.5f, mostHurt);
            for (int i = 0; i < seats.Length; i++)
            {
                PlayerAgent occupant = seats[i].occupant;
                if (occupant == null || occupant.vitals == null) continue;
                float share = mercy > 0f ? Mathf.Min(amount, occupant.vitals.health.Value - mercy) : amount;
                if (share > 0f) occupant.vitals.ApplyDamage(new DamageInfo(share, occupant.transform.position, -normal, DamageSource.Crash));
            }
        }

        protected virtual void OnServerCrash()
        {
        }

        public void ServerCrash()
        {
            if (!IsServer || !isRunnable) return;
            OnServerCrash();
            crashed = true;
            health.Value = 0f;
            Blow();
        }

        void KillOccupants(DamageInfo template)
        {
            template.amount = 9999f;
            template.source = DamageSource.Crash;
            for (int i = 0; i < seats.Length; i++)
            {
                PlayerAgent occupant = seats[i].occupant;
                if (occupant == null || occupant.vitals == null || !occupant.isAlive || occupant.vitals.godMode) continue;
                template.point = occupant.transform.position + Vector3.up;
                occupant.vitals.ServerKill(template);
            }
        }
    }
}
