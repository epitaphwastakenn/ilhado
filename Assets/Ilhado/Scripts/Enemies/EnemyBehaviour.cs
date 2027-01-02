using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    [RequireComponent(typeof(Enemy))]
    public abstract class EnemyBehaviour : NetworkBehaviour
    {
        const float settleSeconds = 3f;

        public NetworkVariable<byte> phase = new NetworkVariable<byte>(0);

        protected Enemy enemy;
        protected EnemyAnimator look;
        protected float phaseClock;
        protected float phaseAge;
        protected bool quietHit;
        byte shownPhase;
        bool shown;

        protected virtual void Awake()
        {
            enemy = GetComponent<Enemy>();
            look = GetComponent<EnemyAnimator>();
        }

        public bool isSettled => shown && phase.Value == shownPhase && phaseAge > settleSeconds;

        public virtual bool isBusy => phase.Value != 0;

        public virtual bool passesPlayers => false;

        public virtual bool holdsCourse => false;

        public virtual bool ownsSpace => false;

        public virtual void ServerBegin() { }

        public virtual void Enlarge(float scale) { }

        public virtual bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            return false;
        }

        public virtual bool ServerMove(float dt, Vector3 position, Vector3 desired) => false;

        public virtual EnemyAnim ServerPose(EnemyAnim next) => next;

        public virtual float ServerFilterDamage(DamageInfo info, float amount) => amount;

        public bool TakeQuiet()
        {
            bool quiet = quietHit;
            quietHit = false;
            return quiet;
        }

        public virtual void ServerStruck(PlayerAgent victim, Vector3 direction) { }

        public virtual void ServerDied(DamageInfo info) { }

        protected virtual void ShowPhase(byte value) { }

        protected virtual void Animate(float dt) { }

        public virtual bool plainBody => false;

        public virtual bool DriveModel(float dt) => false;

        public void TickLook(float dt)
        {
            phaseAge += dt;
            if (!shown || phase.Value != shownPhase)
            {
                shown = true;
                shownPhase = phase.Value;
                phaseAge = 0f;
                ShowPhase(shownPhase);
            }
            Animate(dt);
        }

        public void ServerStage(byte value) => Enter(value);

        protected void Enter(byte value)
        {
            phase.Value = value;
            phaseClock = 0f;
        }

        protected PlayerAgent NearestPlayer(Vector3 position, float range)
        {
            PlayerAgent best = null;
            float limit = range * range;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.IsSpawned || !player.isAlive) continue;
                float distance = (player.transform.position - position).sqrMagnitude;
                if (distance >= limit) continue;
                limit = distance;
                best = player;
            }
            return best;
        }

        protected PlayerAgent NearestSeen(Vector3 position, float range, float rise)
        {
            PlayerAgent best = null;
            float limit = range * range;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.IsSpawned || !player.isAlive) continue;
                Vector3 offset = player.transform.position - position;
                float distance = offset.sqrMagnitude;
                if (distance >= limit || Mathf.Abs(offset.y) > rise || IsSheltered(player) || !enemy.Reaches(player)) continue;
                limit = distance;
                best = player;
            }
            return best;
        }

        protected void Slim(float width, float tall)
        {
            CharacterController frame = GetComponent<CharacterController>();
            frame.radius = Mathf.Min(frame.radius, width);
            frame.height = Mathf.Max(frame.radius * 2f + 0.02f, Mathf.Min(frame.height, tall));
            frame.center = Vector3.up * (frame.height * 0.5f);
        }

        protected static bool InSafeZone(Vector3 position) => Game.pois != null && Game.pois.IsSafeZone(position);

        protected static bool IsSheltered(PlayerAgent player) => player == null || player.vitals.isAway || InSafeZone(player.transform.position);

        protected static Vector3 Flat(Vector3 value) => new Vector3(value.x, 0f, value.z);

        protected static float Planar(Vector3 a, Vector3 b) => Flat(a - b).magnitude;

        protected static Vector3 PlayerVelocity(PlayerAgent player) => player.motor != null ? player.motor.velocity : Vector3.zero;

        protected static float SurfaceAt(Vector3 position)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return position.y;
            return Mathf.Max(terrain.GetHeight(position.x, position.z), terrain.WaterLevelAt(position.x, position.z));
        }

        protected static Vector3 GroundBelow(Vector3 position)
        {
            if (Physics.Raycast(position + Vector3.up * 1.2f, Vector3.down, out RaycastHit hit, 8f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return hit.point;
            return new Vector3(position.x, SurfaceAt(position), position.z);
        }

        protected bool LocalNear(float range)
        {
            PlayerAgent local = Game.localPlayer;
            return local != null && (local.transform.position - transform.position).sqrMagnitude <= range * range;
        }

        protected static void Telegraph(BossTelegraphShape shape, Vector3 origin, float size, float seconds, Color color)
        {
            BossFx.ShowTelegraph(new BossTelegraphData { shape = shape, origin = origin, size = size, seconds = seconds, color = color });
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        protected void WarnRpc(Vector3 origin, float size, float seconds, Color color)
        {
            Telegraph(BossTelegraphShape.Circle, origin, size, seconds, color);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        protected void CryRpc(SfxId sound, float volume, float pitch)
        {
            Sfx.PlayAt(sound, enemy != null ? enemy.center : transform.position, volume, pitch);
        }
    }
}
