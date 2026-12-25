using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class EnemyBehaviourHost : EnemyBehaviourAlien
    {
        const byte lashing = 1;
        const byte birthing = 2;
        const float guestSeconds = 90f;

        public Vector2 lashRange = new Vector2(2f, 4.3f);
        public Vector2 lashPause = new Vector2(2.6f, 4.2f);
        public float lashReach = 4.7f;
        public float lashWidth = 0.75f;
        public float lashDamage = 19f;
        public float lashPull = 5f;
        public float lashAim = 0.44f;
        public float lashContact = 0.545f;
        public float lashSeconds = 1.55f;
        public float bloomShare = 0.5f;
        public float birthDelay = 1.24f;
        public string childId = "parasita";
        public GameObject lashVfx;
        public GameObject birthVfx;
        public Transform bloom;
        public Transform tip;
        public Vector3 bloomForward = Vector3.forward;

        float wait = 1.2f;
        float bloomDamage;
        float birthAt;
        bool struck;
        bool severed;
        Vector3 way;

        public override bool isBusy => phase.Value == lashing;

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            severed = false;
            birthAt = 0f;
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (wait > 0f) wait -= dt;
            PlayerAgent target = enemy.target;
            if (phase.Value == lashing)
            {
                Lash(target, position);
                return true;
            }
            if (target == null || wait > 0f || enemy.isStaggered || !enemy.isGrounded || enemy.state == EnemyAnim.Windup) return false;
            Vector3 offset = target.transform.position - position;
            float distance = Flat(offset).magnitude;
            if (distance < lashRange.x || distance > lashRange.y || Mathf.Abs(offset.y) > 1.8f || !enemy.Reaches(target)) return false;
            way = Flat(offset).normalized;
            struck = false;
            Enter(lashing);
            CryRpc(SfxId.HostAggro, 0.75f, Random.Range(1.1f, 1.2f));
            return true;
        }

        void Lash(PlayerAgent target, Vector3 position)
        {
            float t = phaseClock / lashSeconds;
            if (!struck && enemy.isStaggered || t >= 1f)
            {
                Enter(0);
                wait = Random.Range(lashPause.x, lashPause.y);
                enemy.HoldAttack(0.5f);
                return;
            }
            if (t < lashAim && target != null) way = Vector3.Slerp(way, Flat(target.transform.position - position).normalized, 0.25f);
            enemy.Face(way);
            if (struck || t < lashContact) return;
            struck = true;
            float reach = lashReach;
            Vector3 eye = position + Vector3.up * 1.25f;
            if (Physics.Raycast(eye, way, out RaycastHit wall, lashReach, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) reach = wall.distance;
            LashRpc(eye + way * reach);
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (IsSheltered(player) || !player.isAlive) continue;
                Vector3 offset = player.transform.position - position;
                float along = Vector3.Dot(Flat(offset), way);
                float aside = (Flat(offset) - way * along).magnitude;
                if (along < 0f || along > reach + 0.35f || aside > lashWidth || Mathf.Abs(offset.y) > 1.7f || !enemy.Reaches(player)) continue;
                if (!enemy.Hurt(player, lashDamage, way, DamageSource.Melee)) continue;
                player.vitals.ApplySlow(28f, 1f);
                if (player.motor != null && along > 1.8f) player.motor.ServerKnock(-way * lashPull);
            }
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
        void LashRpc(Vector3 end)
        {
            Sfx.PlayAt(SfxId.HostLash, end, 0.9f, Random.Range(0.94f, 1.06f));
            if (lashVfx != null) Vfx.Spawn(lashVfx, end, Quaternion.LookRotation(transform.position + Vector3.up * 1.25f - end));
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            amount = base.ServerFilterDamage(info, amount);
            bool burns = info.source == DamageSource.Fire || info.source == DamageSource.Explosion;
            if (burns || info.critical || enemy.IsHeadshot(info.point) && info.point.sqrMagnitude > 0.01f) bloomDamage += Mathf.Min(amount, enemy.health.Value);
            return amount;
        }

        public override void ServerDied(DamageInfo info)
        {
            bool clean = info.source == DamageSource.Debug || info.critical || bloomDamage >= enemy.healthMax.Value * bloomShare;
            if (clean) return;
            Enter(birthing);
            birthAt = Time.time + birthDelay;
        }

        void Update()
        {
            if (!IsSpawned || !IsServer || birthAt <= 0f || Time.time < birthAt) return;
            birthAt = 0f;
            Vector3 spot = GroundBelow(transform.position + transform.forward * 0.2f);
            PlayerAgent prey = NearestPlayer(transform.position, 30f);
            Enemy child = prey != null ? Game.enemies.ServerSpawnGuest(childId, spot, prey, guestSeconds, true) : null;
            if (child == null) return;
            if (enemy.isZoneNative) child.ServerJoinZone();
            child.ServerFace(prey.transform.position - spot);
            child.ServerHunt(prey);
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => phase.Value == lashing ? EnemyAnim.Idle : next;

        protected override void ShowPhase(byte value)
        {
            if (value == birthing)
            {
                if (look.isDead) body.Play("parto", 0.06f);
                return;
            }
            if (look.isDead) return;
            if (value == lashing) body.Play("chicote", 0.1f, body.Length("chicote") / lashSeconds);
            else body.Stop(0.2f);
        }

        protected override string DeathClip() => phase.Value == birthing ? "parto" : "morte";

        protected override void Marked(string mark)
        {
            if (mark == "arrasta") Sfx.PlayAt(stepSound, transform.position, stepVolume * 0.6f, 0.75f);
            else if (mark == "joelho") Sfx.PlayAt(fallSound, transform.position, 0.45f, 1f);
            else base.Marked(mark);
        }

        protected override void Behold(float dt)
        {
            PlayerAgent near = NearestPlayer(transform.position, 16f);
            body.gazeWeight = near != null ? phase.Value == lashing ? 0.35f : 1f : 0f;
            if (near != null) body.gazePoint = near.eyePosition;
        }

        protected override void Move(float dt)
        {
            float charge = phase.Value == lashing ? Mathf.Clamp01(phaseAge / (lashSeconds * lashAim)) * (phaseAge < lashSeconds * lashContact ? 1f : 0.2f) : 0f;
            body.slack = Mathf.MoveTowards(body.slack, phase.Value == lashing && phaseAge > lashSeconds * 0.3f && phaseAge < lashSeconds * 0.72f ? 0.12f : 1f, dt * 8f);
            body.shine = 1f + charge * 1.1f + (enemy.health01 < 0.4f ? Mathf.PingPong(Time.time * 3f, 0.5f) : 0f);
            if (bloom != null) TrackHead(bloom, bloomForward);
        }

        protected override void Perish(float dt)
        {
            base.Perish(dt);
            if (phase.Value != birthing || severed || phaseAge < birthDelay) return;
            severed = true;
            if (birthVfx != null && bloom != null) Vfx.Spawn(birthVfx, bloom.position, Quaternion.identity);
            Sfx.PlayAt(SfxId.HostBirth, enemy.center, 1f, Random.Range(0.96f, 1.05f));
        }
    }
}
