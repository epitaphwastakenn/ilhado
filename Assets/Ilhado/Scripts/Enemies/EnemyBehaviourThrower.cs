using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public abstract class EnemyBehaviourThrower : EnemyBehaviour
    {
        const int arcSteps = 8;
        const int blockMask = Layers.worldMask | Layers.structureMask | Layers.defaultMask;

        public GameObject lobPrefab;
        public Vector3 lobMuzzle = new Vector3(0f, 0.7f, 0.5f);
        public float lobSpeed = 12f;
        public float lobArch = 2.4f;
        public float lobRadius = 2f;
        public float lobShare = 1f;
        public float lobKnockback;
        public float lobSlow;
        public float lobSlowSeconds;
        public float poolSeconds;
        public float poolRadius = 1.9f;
        public float poolDps;
        public DamageSource lobSource = DamageSource.Poison;
        public Color lobColor = new Color(0.55f, 0.95f, 0.25f, 1f);
        public SfxId lobSound = SfxId.Spit;
        public float lobPitch = 0.8f;

        public override void Enlarge(float scale)
        {
            lobRadius *= scale * 0.75f;
            poolRadius *= scale * 0.75f;
        }

        protected bool TryAim(PlayerAgent target, out EnemyLobPath path)
        {
            Vector3 from = transform.TransformPoint(lobMuzzle);
            Vector3 feet = target.transform.position;
            float seconds = Mathf.Clamp(Planar(feet, from) / lobSpeed, 0.55f, 1.5f);
            Vector3 lead = Vector3.ClampMagnitude(Flat(PlayerVelocity(target)) * (seconds * 0.7f), 4.5f);
            path = new EnemyLobPath { from = from, to = GroundBelow(feet + lead), arch = lobArch * Mathf.Clamp(seconds, 0.6f, 1.3f), seconds = seconds };
            if (Clear(path)) return true;
            path.to = GroundBelow(feet);
            if (Clear(path)) return true;
            path.arch = 0.6f;
            return Clear(path);
        }

        static bool Clear(EnemyLobPath path)
        {
            Vector3 last = path.from;
            for (int i = 1; i <= arcSteps; i++)
            {
                Vector3 next = path.At(i / (float)arcSteps);
                if (i == arcSteps) next += Vector3.up * 0.35f;
                if (Physics.Linecast(last, next, blockMask, QueryTriggerInteraction.Ignore)) return false;
                last = next;
            }
            return true;
        }

        protected void ServerLob(EnemyLobPath path)
        {
            var impact = new EnemyLobImpact { radius = lobRadius, damage = enemy.damage * lobShare, knockback = lobKnockback, slowPercent = lobSlow, slowSeconds = lobSlowSeconds, poolSeconds = poolSeconds, poolRadius = poolRadius, poolDps = poolDps, source = lobSource, attackerId = enemy.attackerId };
            EnemyLob.ServerQueue(path.to, path.seconds, impact);
            LobRpc(path);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void LobRpc(EnemyLobPath path)
        {
            Telegraph(BossTelegraphShape.Circle, path.to, lobRadius, path.seconds, lobColor);
            if (poolSeconds > 0f) StartCoroutine(ShowPool(path));
            Sfx.PlayAt(lobSound, path.from, 1f, lobPitch * Random.Range(0.94f, 1.06f));
            look.Pulse(0.8f);
            if (!BossFx.canRender || lobPrefab == null) return;
            GameObject ball = Pools.Spawn(lobPrefab, path.from, Quaternion.identity);
            EnemyLobVisual visual = ball != null ? ball.GetComponent<EnemyLobVisual>() : null;
            if (visual != null) visual.Launch(path);
        }

        System.Collections.IEnumerator ShowPool(EnemyLobPath path)
        {
            yield return new WaitForSeconds(path.seconds);
            Telegraph(BossTelegraphShape.Hazard, path.to, poolRadius, poolSeconds, lobColor);
        }
    }
}
