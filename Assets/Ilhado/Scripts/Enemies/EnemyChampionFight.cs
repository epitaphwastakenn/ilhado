using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class Enemy
    {
        const float leapRadius = 4.4f;
        const float leapCrouch = 0.5f;
        const float leapFlight = 0.85f;
        const float leapRest = 0.9f;
        const float leapDamage = 38f;
        const float leapStructureDamage = 280f;
        const float leapVehicleDamage = 220f;
        const float leapNear = 6f;
        const float leapFar = 48f;
        const float championBlastShare = 0.6f;
        const float championStaggerPause = 5f;

        static readonly List<StructurePiece> leapPieces = new List<StructurePiece>(32);
        static readonly Color leapColor = new Color(1f, 0.2f, 0.12f, 1f);

        Vector3 trialCenter;
        float trialRadius;
        float leapWait = 4f;
        float leapClock;
        byte leapStage;
        Vector3 leapFrom;
        Vector3 leapTo;
        float nextChampionStagger;
        float nextOutsideNotice;

        public int rage => Mathf.Max(0, champion.Value - 1);
        public bool isLeaping => leapStage == 2;

        public void ServerBindTrial(Vector3 center, float radius)
        {
            trialCenter = center;
            trialRadius = radius;
            ServerJoinTrial();
            leapWait = Random.Range(2.5f, 6f);
        }

        public void ServerEnrage()
        {
            if (IsServer && isAlive && champion.Value > 0 && champion.Value < 3) champion.Value++;
        }

        public void ServerScaleHealth(float ratio)
        {
            if (!IsServer || !isAlive || ratio <= 1f) return;
            healthMax.Value *= ratio;
            health.Value *= ratio;
        }

        public void ServerMend(float fraction)
        {
            if (IsServer && isAlive && health.Value < healthMax.Value) health.Value = Mathf.Min(healthMax.Value, health.Value + healthMax.Value * fraction);
        }

        public void ServerForget()
        {
            hunted = null;
            if (target != null) LoseTarget();
        }

        bool OutsideTrial(Vector3 point, float margin = 1.5f) => trialRadius > 0f && !ChallengeAltar.Holds(trialCenter, point, margin);

        float ChampionGuard(DamageInfo info, float amount)
        {
            if (info.fromPlayer && trialRadius > 0f)
            {
                PlayerAgent attacker = Game.FindPlayer(info.attackerClientId);
                if (attacker == null || OutsideTrial(attacker.transform.position))
                {
                    if (attacker != null && Time.time >= nextOutsideNotice)
                    {
                        nextOutsideNotice = Time.time + 6f;
                        OutsideNoticeRpc(RpcTarget.Single(attacker.OwnerClientId, RpcTargetUse.Temp));
                    }
                    return 0f;
                }
            }
            return info.source == DamageSource.Explosion ? amount * championBlastShare : amount;
        }

        bool ResistsStagger()
        {
            if (!isChampion) return false;
            if (leapStage != 0 || Time.time < nextChampionStagger) return true;
            nextChampionStagger = Time.time + championStaggerPause;
            return false;
        }

        float ChampionPace() => isChampion ? 1f + rage * 0.15f : 1f;

        bool TickLeap(float dt, Vector3 position)
        {
            if (!isChampion || Game.terrain == null) return false;
            switch (leapStage)
            {
                case 1:
                    leapClock += dt;
                    FaceNow(leapTo - position);
                    ShowPose(EnemyAnim.Windup);
                    if (leapClock < leapCrouch) return true;
                    leapStage = 2;
                    leapClock = 0f;
                    leapFrom = position;
                    SetSolid(false);
                    return true;
                case 2:
                    leapClock += dt;
                    float t = Mathf.Clamp01(leapClock / leapFlight);
                    Vector3 spot = Vector3.Lerp(leapFrom, leapTo, t);
                    spot.y += Mathf.Sin(t * Mathf.PI) * (4f + BossBase.PlanarDistance(leapFrom, leapTo) * 0.14f);
                    transform.position = spot;
                    ShowPose(EnemyAnim.Attack);
                    if (t >= 1f) Land();
                    return true;
                case 3:
                    leapClock += dt;
                    ShowPose(EnemyAnim.Idle);
                    if (leapClock < TrialRest(leapRest, leapCrouch + leapFlight)) return true;
                    leapStage = 0;
                    leapWait = TrialRest(Random.Range(5f, 7.5f) - rage * 1.2f, 0f);
                    return false;
            }
            bool strayed = OutsideTrial(position, 4f);
            if (behaviour != null && behaviour.isBusy || controller == null || !controller.enabled || windupTimer > 0f) return false;
            PlayerAgent prey = target != null ? target : hunted;
            if (prey != null && (!prey.IsSpawned || !prey.isAlive || OutsideTrial(prey.transform.position))) prey = null;
            if (prey == null)
            {
                if (!strayed) return false;
                return BeginLeap(position, trialCenter + Flat(position - trialCenter).normalized * (trialRadius * 0.55f));
            }
            Vector3 feet = prey.transform.position;
            float distance = Flat(feet - position).magnitude;
            bool perched = feet.y - position.y > 2.2f;
            bool cutOff = blockedTime > 2f;
            leapWait -= dt * (strayed || perched || cutOff ? 3f : distance > 14f ? 2f : 1f);
            if (leapWait > 0f || distance > leapFar || distance < leapNear && !perched && !cutOff) return false;
            Vector3 lead = prey.motor != null ? Vector3.ClampMagnitude(Flat(prey.motor.velocity) * 0.6f, 4.5f) : Vector3.zero;
            return BeginLeap(position, AimLeap(position, feet + lead));
        }

        Vector3 AimLeap(Vector3 position, Vector3 goal)
        {
            if (trialRadius > 0f) goal = new Vector3(trialCenter.x, goal.y, trialCenter.z) + Vector3.ClampMagnitude(Flat(goal - trialCenter), trialRadius - 1f);
            const int roof = Layers.worldMask | Layers.structureMask;
            if (Physics.Raycast(goal + Vector3.up * 1f, Vector3.up, height + 2f, roof, QueryTriggerInteraction.Ignore)) goal += Flat(position - goal).normalized * (radius + 3f);
            return goal;
        }

        bool BeginLeap(Vector3 position, Vector3 goal)
        {
            Vector3 landing = Physics.Raycast(goal + Vector3.up * 1.5f, Vector3.down, out RaycastHit hit, 12f, Layers.groundMask, QueryTriggerInteraction.Ignore) ? hit.point : EnemyManager.GroundAt(goal);
            if (!Walkable(Game.terrain, landing) || IsSafe(landing))
            {
                leapWait = 1.5f;
                return false;
            }
            DropBash();
            Halt();
            blockedTime = 0f;
            leapTo = landing + Vector3.up * 0.05f;
            leapClock = 0f;
            leapStage = 1;
            LeapWarnRpc(landing);
            return true;
        }

        void ShowPose(EnemyAnim pose)
        {
            byte value = (byte)pose;
            if (animState.Value != value) animState.Value = value;
        }

        void Land()
        {
            leapStage = 3;
            leapClock = 0f;
            Place(leapTo);
            SetSolid(true);
            cooldownTimer = Mathf.Max(cooldownTimer, leapRest);
            LeapLandRpc(leapTo);
            float power = leapDamage * (1f + rage * 0.2f) * (isTrial ? trialDamage : 1f);
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.IsSpawned || !player.isAlive) continue;
                Vector3 offset = player.transform.position - leapTo;
                float away = Flat(offset).magnitude;
                if (away > leapRadius || offset.y < -2f || offset.y > 3f) continue;
                Vector3 chest = player.transform.position + Vector3.up;
                if (Physics.Linecast(leapTo + Vector3.up * 1.2f, chest, blockMask, QueryTriggerInteraction.Ignore)) continue;
                Vector3 push = away > 0.1f ? Flat(offset).normalized : Forward();
                if (Hurt(player, power * Mathf.Lerp(1f, 0.6f, away / leapRadius), push, DamageSource.Boss) && player.isAlive && player.motor != null) player.motor.ServerKnock(push * 6f + Vector3.up * 3.5f);
            }
            CrushAround();
        }

        void CrushAround()
        {
            int count = Physics.OverlapSphereNonAlloc(leapTo + Vector3.up, leapRadius, overlapBuffer, Layers.vehicleHullMask, QueryTriggerInteraction.Collide);
            Vehicle last = null;
            for (int i = 0; i < count; i++)
            {
                Vehicle vehicle = overlapBuffer[i] != null ? overlapBuffer[i].GetComponentInParent<Vehicle>() : null;
                overlapBuffer[i] = null;
                if (vehicle == null || vehicle == last || !vehicle.isAlive) continue;
                last = vehicle;
                Smash(vehicle, vehicle.transform.position, leapVehicleDamage);
            }
            if (Game.building == null) return;
            Game.building.QueryNearby(leapTo, leapRadius, leapPieces);
            Vector3 above = leapTo + Vector3.up * 1.2f;
            leapPieces.RemoveAll(piece => piece == null || !DamageSystem.Exposed(above, piece));
            for (int i = leapPieces.Count - 1; i >= 0; i--)
            {
                StructurePiece piece = i < leapPieces.Count ? leapPieces[i] : null;
                if (piece != null && piece.IsSpawned && piece.isAlive && Mathf.Abs(piece.center.y - leapTo.y) < 4.5f) Smash(piece, piece.center, leapStructureDamage);
            }
            leapPieces.Clear();
        }

        void Smash(IDamageable thing, Vector3 at, float amount)
        {
            Vector3 way = Flat(at - leapTo);
            DamageSystem.Apply(thing, new DamageInfo(amount, at, way.sqrMagnitude > 0.01f ? way.normalized : Vector3.up, DamageSource.Boss).WithAttacker(AttackerKind.Enemy, attackerId, 0));
        }

        void DropFromLeap()
        {
            if (leapStage == 2) transform.position = EnemyManager.GroundAt(transform.position);
            leapStage = 0;
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void LeapWarnRpc(Vector3 landing)
        {
            leapPassFrom = Time.time + leapCrouch;
            leapPassUntil = leapPassFrom + leapFlight + 0.25f;
            BossFx.ShowTelegraph(new BossTelegraphData { shape = BossTelegraphShape.Circle, origin = landing, size = leapRadius, seconds = leapCrouch + leapFlight, color = leapColor });
            Sfx.PlayAt(SfxId.BossWarning, center, 0.5f, 1.25f, 70f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void LeapLandRpc(Vector3 landing)
        {
            BossFx.LaunchShockwave(landing + Vector3.up * 0.15f, leapRadius + 1f, 18f, leapColor);
            BossFx.Shake(landing, 28f, 0.5f);
            Sfx.PlayAt(SfxId.BossSlam, landing, 0.9f, 1.15f, 90f);
        }

        [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
        void OutsideNoticeRpc(RpcParams rpcParams) => GameEvents.Notify("De fora do círculo você não fere os gigantes.", UiTheme.bad);
    }
}
