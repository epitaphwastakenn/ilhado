using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class EnemyBehaviourHollowKnight : EnemyBehaviourHollow
    {
        public float shieldHealth = 230f;
        public float guardLimit = 88f;
        public float guardMend = 26f;
        public float guardAngle = 62f;
        public float meleeForce = 1.35f;
        public float blastLeak = 0.45f;
        public float shinHeight = 0.62f;
        public float shinLimit = 34f;
        public GameObject shatterVfx;

        float shieldLeft;
        float pressure;
        float shins;
        float clangTime;

        public override HollowRank rank => HollowRank.Shield;
        public float shieldShare => shieldHealth > 0f ? Mathf.Clamp01(shieldLeft / shieldHealth) : 0f;

        public override void ServerBegin()
        {
            base.ServerBegin();
            shieldLeft = shieldHealth;
            pressure = 0f;
        }

        public override void Enlarge(float scale)
        {
            base.Enlarge(scale);
            shieldHealth *= 3f;
            shieldLeft = shieldHealth;
            guardLimit *= 2.6f;
        }

        protected override void Cool(float dt)
        {
            pressure = Mathf.Max(0f, pressure - guardMend * dt);
            shins = Mathf.Max(0f, shins - 14f * dt);
        }

        protected override void Hearten()
        {
            pressure = 0f;
            if (shieldLeft > 0f) shieldLeft = Mathf.Min(shieldHealth, shieldLeft + shieldHealth * 0.3f);
        }

        bool GuardUp()
        {
            if (shieldLeft <= 0f) return false;
            byte now = phase.Value;
            if (now == opened || now == dazed || now == calm || now == waking) return false;
            if (now < firstBlow) return true;
            HollowBlow blow = blows[now - firstBlow];
            float t = phaseClock / BlowTime(now - firstBlow);
            return t < blow.guard.x || t > blow.guard.y;
        }

        bool OnBoard(Vector3 point)
        {
            BoxCollider board = gear.board;
            if (board == null || !board.enabled) return false;
            return (board.ClosestPoint(point) - point).sqrMagnitude < 0.02f;
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            bool blast = info.source == DamageSource.Explosion;
            bool blade = info.source == DamageSource.Melee;
            if (!blast && !blade && info.source != DamageSource.Bullet && info.source != DamageSource.Laser) return amount;
            if (phase.Value == opened || phase.Value == dazed) return amount * 1.25f;
            Vector3 toward = blast ? Flat(info.point - transform.position) : -Flat(info.direction);
            if (toward.sqrMagnitude < 0.0001f) toward = enemy.facing;
            float angle = Vector3.Angle(enemy.facing, toward);
            bool stopped = blast ? GuardUp() && angle < 75f : blade ? GuardUp() && angle < guardAngle : shieldLeft > 0f && OnBoard(info.point);
            if (!stopped)
            {
                if (!blast && transform.InverseTransformPoint(info.point).y < shinHeight * grown) Stumble(amount);
                return amount;
            }
            float force = amount * (blade ? meleeForce : blast ? 1.6f : 1f);
            pressure += force;
            shieldLeft -= force;
            if (Time.time >= clangTime)
            {
                clangTime = Time.time + 0.06f;
                Vector3 at = blade || blast ? gear.board.transform.position + toward.normalized * 0.1f : info.point;
                ClangRpc(at, toward.normalized, Mathf.Clamp01(force / 45f));
            }
            enemy.Shove(-toward.normalized * Mathf.Min(1.6f, force * 0.03f));
            if (shieldLeft <= 0f)
            {
                marks.Value = (byte)((marks.Value | brokenMark) & ~crackedMark);
                ShatterRpc(gear.board.transform.position, toward.normalized);
                pressure = 0f;
                Enter(opened);
            }
            else
            {
                if (shieldLeft < shieldHealth * 0.5f && (marks.Value & crackedMark) == 0) marks.Value |= crackedMark;
                if (pressure >= guardLimit)
                {
                    pressure = 0f;
                    Enter(opened);
                }
            }
            return blast ? amount * blastLeak : 0f;
        }

        void Stumble(float amount)
        {
            if (phase.Value != ready) return;
            shins += amount;
            if (shins < shinLimit * grown) return;
            shins = 0f;
            Enter(opened);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void ShatterRpc(Vector3 point, Vector3 normal)
        {
            if (shatterVfx != null) Vfx.Spawn(shatterVfx, point, Quaternion.LookRotation(normal), grown);
            Sfx.PlayAt(SfxId.HollowShield, point, 1f, 0.66f);
            Sfx.PlayAt(SfxId.HollowFall, point, 0.8f, 1.25f);
            BossFx.Shake(point, 8f, 0.2f);
        }
    }
}
