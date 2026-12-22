using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class EnemyBehaviourBomb : EnemyBehaviour
    {
        const byte swelling = 1;
        const byte burst = 2;
        const byte sizzling = 3;

        static readonly List<StructurePiece> pieces = new List<StructurePiece>();

        public float triggerRange = 2.8f;
        public float escapeRange = 6.5f;
        public float fuse = 1.2f;
        public float blastRadius = 3.8f;
        public float blastDamage = 40f;
        public float woodDamage = 210f;
        public float popRadius = 2.8f;
        public float popDamage = 30f;
        public float popDelay = 0.6f;
        public float swell = 0.55f;
        public Color dangerColor = new Color(1f, 0.42f, 0.12f, 1f);

        Transform core;
        float popTimer = -1f;
        DamageInfo popInfo;

        protected override void Awake()
        {
            base.Awake();
            core = look.FindPart("nucleo");
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            PlayerAgent target = enemy.target;
            if (phase.Value != swelling)
            {
                if (target == null || enemy.isStaggered || Planar(target.transform.position, position) > triggerRange || !enemy.Reaches(target)) return false;
                Enter(swelling);
                WarnRpc(GroundBelow(position), blastRadius, fuse, dangerColor);
                CryRpc(SfxId.BombHiss, 1f, 1f);
                return true;
            }
            phaseClock += dt;
            if (target == null || Planar(target.transform.position, position) > escapeRange)
            {
                Enter(0);
                enemy.HoldAttack(1f);
                return true;
            }
            enemy.Face(target.transform.position - position);
            if (phaseClock < fuse) return true;
            Detonate(position);
            return true;
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => phase.Value == swelling ? EnemyAnim.Windup : next;

        public override void ServerDied(DamageInfo info)
        {
            if (phase.Value == burst) return;
            Enter(sizzling);
            popInfo = info;
            popTimer = info.source == DamageSource.Explosion ? 0.18f : popDelay;
            WarnRpc(GroundBelow(transform.position), popRadius, popTimer, dangerColor);
            CryRpc(SfxId.BombHiss, 0.9f, 1.35f);
        }

        void Update()
        {
            if (popTimer < 0f || !IsSpawned || !IsServer) return;
            popTimer -= Time.deltaTime;
            if (popTimer >= 0f) return;
            Enter(burst);
            var template = new DamageInfo(0f, enemy.center, Vector3.up, DamageSource.Explosion);
            template = popInfo.fromPlayer ? template.WithAttacker(AttackerKind.Player, popInfo.attackerClientId, 0) : template.WithAttacker(AttackerKind.Enemy, enemy.attackerId, 0);
            template.indirect = true;
            DamageSystem.Explode(enemy.center + Vector3.up * 0.2f, popRadius, popDamage, 0f, template);
        }

        void Detonate(Vector3 position)
        {
            Vector3 middle = enemy.center + Vector3.up * 0.2f;
            var template = new DamageInfo(0f, middle, Vector3.up, DamageSource.Explosion).WithAttacker(AttackerKind.Enemy, enemy.attackerId, 0);
            ChipWood(middle, template);
            Enter(burst);
            enemy.ServerBurst();
            DamageSystem.Explode(middle, blastRadius, blastDamage, 0f, template);
        }

        void ChipWood(Vector3 middle, DamageInfo template)
        {
            if (Game.building == null) return;
            Game.building.QueryNearby(middle, blastRadius + 1f, pieces);
            pieces.RemoveAll(piece => piece == null || !DamageSystem.Exposed(middle, piece));
            for (int i = 0; i < pieces.Count; i++)
            {
                StructurePiece piece = pieces[i];
                if (piece == null || !piece.isAlive || !BuildingSystem.CommonEnemyCanBreak(piece) || !enemy.TargetOwns(piece)) continue;
                float falloff = 1f - Mathf.Clamp01((piece.center - middle).magnitude / (blastRadius + 1f));
                if (falloff <= 0.05f) continue;
                DamageInfo info = template;
                info.amount = woodDamage * falloff;
                info.point = piece.center;
                piece.ApplyDamage(info);
            }
            pieces.Clear();
        }

        protected override void ShowPhase(byte value)
        {
            look.hidden = value == burst;
        }

        protected override void Animate(float dt)
        {
            float charge = 0f;
            if (phase.Value == swelling) charge = Mathf.Clamp01(phaseAge / fuse);
            else if (phase.Value == sizzling) charge = 0.35f + 0.65f * Mathf.Clamp01(phaseAge / popDelay);
            float beat = charge > 0f ? Mathf.Sin(phaseAge * Mathf.Lerp(14f, 46f, charge)) : 0f;
            float size = 1f + swell * charge * charge + beat * 0.06f * charge;
            look.poseScale = new Vector3(size, size * (1f - 0.08f * beat * charge), size);
            if (core == null) return;
            float glow = charge > 0f ? 1f + 0.12f * charge + Mathf.Max(0f, beat) * 0.1f : 0.93f;
            core.localScale = Vector3.one * glow;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            pieces.Clear();
        }
    }
}
