using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class EnemyBehaviourDigger : EnemyBehaviour
    {
        const byte throwing = 1;
        const int blockMask = Layers.worldMask | Layers.structureMask | Layers.defaultMask;
        const int arcSteps = 9;
        const float swingLead = 0.34f;
        const float drawTime = 0.16f;
        const string bombStyle = "granada";

        public Vector2 throwRange = new Vector2(7f, 21f);
        public Vector2 throwPause = new Vector2(13f, 20f);
        public float throwTime = 1.15f;
        public float throwMark = 0.62f;
        public float hidePatience = 1.6f;
        public float throwSpeed = 13f;
        public float throwArch = 2.2f;
        public float fuse = 0.85f;
        public float blastRadius = 3.4f;
        public float blastDamage = 34f;
        public float blastStructure = 45f;
        public int sticks = 2;
        public Color dangerColor = new Color(1f, 0.5f, 0.2f, 1f);
        public EnemyFuse stickPrefab;

        float throwWait;
        float hidden;
        int left;
        bool released;
        bool swung;
        MeshFilter shownStick;

        public override void Enlarge(float scale)
        {
            blastRadius *= 1.25f;
            sticks = 99;
            left = 99;
            throwPause *= 0.6f;
        }

        public override void ServerBegin()
        {
            left = sticks;
            throwWait = Random.Range(4f, 9f);
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (throwWait > 0f) throwWait -= dt;
            PlayerAgent target = enemy.target;
            if (phase.Value == throwing)
            {
                if (target != null) enemy.Face(target.transform.position - position);
                if (!released && phaseClock >= throwMark) Release(target);
                if (phaseClock < throwTime) return true;
                Enter(0);
                return true;
            }
            if (target == null)
            {
                hidden = 0f;
                return false;
            }
            hidden = enemy.Reaches(target) && enemy.knowsPrey ? 0f : hidden + dt;
            if (left <= 0 || throwWait > 0f || enemy.isStaggered || hidden < hidePatience && Random.value > dt * 0.05f) return false;
            float distance = Planar(target.transform.position, position);
            if (distance < throwRange.x || distance > throwRange.y || !TryAim(enemy.believedPosition, Vector3.zero, out _))
            {
                throwWait = 1f;
                return false;
            }
            throwWait = Random.Range(throwPause.x, throwPause.y);
            released = false;
            Enter(throwing);
            return true;
        }

        void Release(PlayerAgent target)
        {
            released = true;
            if (target == null || !TryAim(enemy.believedPosition, enemy.knowsPrey ? PlayerVelocity(target) : Vector3.zero, out EnemyLobPath path)) return;
            left--;
            hidden = 0f;
            var impact = new EnemyLobImpact { radius = blastRadius, damage = blastDamage, blast = true, blastStructure = blastStructure, source = DamageSource.Explosion, attackerId = enemy.attackerId };
            EnemyLob.ServerQueue(path.to, path.seconds + fuse, impact);
            StickRpc(path);
        }

        bool TryAim(Vector3 feet, Vector3 speed, out EnemyLobPath path)
        {
            Vector3 start = transform.position + Vector3.up * (1.75f * transform.localScale.y) + enemy.facing * 0.35f;
            float seconds = Mathf.Clamp(Planar(feet, start) / throwSpeed, 0.6f, 1.5f);
            path = new EnemyLobPath { from = start, to = GroundBelow(feet + Vector3.ClampMagnitude(Flat(speed) * (seconds * 0.55f), 3.5f)), arch = throwArch * Mathf.Clamp(seconds, 0.7f, 1.3f), seconds = seconds };
            if (Clear(path)) return true;
            path.arch *= 1.9f;
            return Clear(path);
        }

        static bool Clear(EnemyLobPath path)
        {
            Vector3 last = path.from;
            for (int i = 1; i <= arcSteps; i++)
            {
                Vector3 next = path.At(i / (float)arcSteps);
                if (i == arcSteps) next += Vector3.up * 0.4f;
                if (Physics.Linecast(last, next, blockMask, QueryTriggerInteraction.Ignore)) return false;
                last = next;
            }
            return true;
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void StickRpc(EnemyLobPath path)
        {
            Telegraph(BossTelegraphShape.Circle, path.to + Vector3.up * 0.05f, blastRadius, path.seconds + fuse, dangerColor);
            Sfx.PlayAt(SfxId.Whoosh, path.from, 0.7f, 1.2f);
            if (!BossFx.canRender || stickPrefab == null) return;
            EnemyFuse stick = Pools.Spawn(stickPrefab, path.from, Quaternion.identity);
            if (stick != null) stick.Launch(path, fuse);
        }

        protected override void ShowPhase(byte value)
        {
            swung = false;
            shownStick = null;
            if (value != throwing) look.swap = null;
            else Sfx.PlayAt(SfxId.BombHiss, transform.position + Vector3.up * 1.2f, 0.6f, 1.25f);
        }

        protected override void Animate(float dt)
        {
            CharacterModel model = look.model;
            if (phase.Value != throwing || model == null) return;
            if (look.isDead || phaseAge > throwMark + 0.24f)
            {
                look.swap = null;
                return;
            }
            if (phaseAge < drawTime) return;
            if (look.swap == null) look.swap = Game.items.Find(bombStyle);
            if (shownStick == null && model.heldItem == look.swap) ShowStick(model);
            if (swung || phaseAge < throwMark - swingLead) return;
            swung = true;
            model.PlayAction(AvatarAction.Throw);
        }

        void ShowStick(CharacterModel model)
        {
            var source = stickPrefab != null ? stickPrefab.stick.GetComponent<MeshFilter>() : null;
            shownStick = model.heldItemTransform.GetComponent<MeshFilter>();
            if (source == null || shownStick == null) return;
            shownStick.sharedMesh = source.sharedMesh;
            model.heldRenderer.sharedMaterial = source.GetComponent<Renderer>().sharedMaterial;
            shownStick.transform.SetLocalPositionAndRotation(new Vector3(0f, 0.02f, 0.02f), Quaternion.identity);
        }
    }
}
