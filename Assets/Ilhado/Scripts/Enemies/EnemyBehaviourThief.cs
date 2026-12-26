using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class EnemyBehaviourThief : EnemyBehaviour
    {
        const byte escaping = 1;
        const byte skipping = 2;

        public float coinShare = 0.3f;
        public int coinFloor = 5;
        public int coinCeiling = 60;
        public float escapeSpeed = 1.22f;
        public float escapeDistance = 42f;
        public float escapeTime = 16f;
        public float skipTime = 1.8f;
        public float weave = 34f;
        public Renderer[] lootRenderers = new Renderer[0];
        public ParticleSystem trail;

        int stolen;
        Transform leftEar;
        Transform rightEar;
        Transform tail;
        Transform pouch;
        float jingle;

        public int stolenCoins => stolen;

        protected override void Awake()
        {
            base.Awake();
            leftEar = look.FindPart("orelhaE");
            rightEar = look.FindPart("orelhaD");
            tail = look.FindPart("rabo");
            pouch = look.FindPart("saco");
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            if (phase.Value == 0) return false;
            phaseClock += dt;
            if (phase.Value == skipping && phaseClock >= skipTime)
            {
                Enter(0);
                return false;
            }
            PlayerAgent near = NearestPlayer(position, 120f);
            if (phase.Value == escaping && (near == null || phaseClock > escapeTime || phaseClock > 2.5f && Planar(near.transform.position, position) > escapeDistance))
            {
                GoneRpc(position);
                enemy.ServerVanish();
                return true;
            }
            Vector3 away = near != null ? Flat(position - near.transform.position) : enemy.facing;
            away = away.sqrMagnitude > 0.01f ? away.normalized : enemy.facing;
            TerrainGenerator terrain = Game.terrain;
            if (terrain != null && terrain.isGenerated && !terrain.IsLand(position.x + away.x * 7f, position.z + away.z * 7f)) away = Quaternion.Euler(0f, NetworkObjectId % 2 == 0 ? 95f : -95f, 0f) * away;
            float turn = Mathf.Sin(phaseClock * 3.4f + NetworkObjectId) * weave;
            Vector3 direction = Quaternion.Euler(0f, turn, 0f) * away;
            enemy.Face(direction);
            desired = direction * (enemy.moveSpeed * escapeSpeed);
            return true;
        }

        public override void ServerStruck(PlayerAgent victim, Vector3 direction)
        {
            if (phase.Value == escaping) return;
            if (!Steal(victim))
            {
                Enter(skipping);
                return;
            }
            Enter(escaping);
            StoleRpc();
        }

        bool Steal(PlayerAgent victim)
        {
            if (victim.inventory == null || Game.items == null || victim.vitals == null || victim.vitals.isAway || victim.vitals.godMode && stolen > 0) return false;
            ushort coin = Game.items.IndexOf("coin");
            int owned = victim.inventory.ServerCount(coin);
            int amount = Mathf.Min(owned, Mathf.Clamp(Mathf.CeilToInt(owned * coinShare - 0.001f), coinFloor, coinCeiling));
            if (amount <= 0 || !victim.inventory.ServerConsume(coin, amount)) return false;
            stolen += amount;
            victim.inventory.ServerNotify(enemy.displayName + " roubou " + amount + (amount == 1 ? " moeda" : " moedas") + "! Derrube-o antes que ele fuja.", true);
            return true;
        }

        public override void ServerDied(DamageInfo info)
        {
            if (stolen <= 0 || Game.items == null) return;
            ItemStack loot = Game.items.Create("coin", stolen);
            stolen = 0;
            if (!loot.isEmpty) WorldItem.ServerSpawn(loot, enemy.center + Vector3.up * 0.3f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void StoleRpc()
        {
            Sfx.PlayAt(SfxId.FoxYelp, enemy.center, 1f, 1.1f);
            Sfx.PlayAt(SfxId.Buy, enemy.center, 0.8f, 1.2f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void GoneRpc(Vector3 point)
        {
            Sfx.PlayAt(SfxId.FoxYelp, point, 0.9f, 1.3f);
        }

        protected override void ShowPhase(byte value)
        {
            bool loaded = value == escaping;
            for (int i = 0; i < lootRenderers.Length; i++)
            {
                if (lootRenderers[i] != null) lootRenderers[i].enabled = loaded;
            }
            if (trail == null) return;
            if (loaded && !trail.isPlaying) trail.Play();
            else if (!loaded && trail.isPlaying) trail.Stop(false, ParticleSystemStopBehavior.StopEmitting);
        }

        protected override void Animate(float dt)
        {
            float speed = Mathf.Clamp01(look.planarVelocity.magnitude / Mathf.Max(1f, enemy.moveSpeed));
            float time = Time.time + enemy.lookSeed % 13;
            float twitch = Mathf.Repeat(time * 0.41f, 1f) < 0.08f ? 16f : 0f;
            float back = speed * 42f;
            float blend = 1f - Mathf.Exp(-14f * dt);
            Turn(leftEar, Quaternion.Euler(-back, 0f, twitch), blend);
            Turn(rightEar, Quaternion.Euler(-back, 0f, -twitch * 0.5f), blend);
            Turn(tail, Quaternion.Euler(Mathf.Sin(time * 9f) * 10f * speed - 14f * speed, Mathf.Sin(time * (3f + 6f * speed)) * (20f + 8f * speed), 0f), blend);
            float bounce = Mathf.Abs(Mathf.Sin(time * 12f)) * speed;
            if (pouch != null)
            {
                bool loaded = phase.Value == escaping;
                pouch.localScale = Vector3.Lerp(pouch.localScale, loaded ? new Vector3(1.35f + bounce * 0.12f, 1.35f - bounce * 0.15f, 1.35f) : new Vector3(0.7f, 0.6f, 0.7f), blend);
            }
            if (phase.Value != escaping) return;
            jingle -= dt;
            if (jingle > 0f) return;
            jingle = 0.32f;
            Sfx.PlayAt(SfxId.Coin, transform.position, 0.9f, Random.Range(0.9f, 1.2f));
        }

        static void Turn(Transform bone, Quaternion goal, float blend)
        {
            if (bone != null) bone.localRotation = Quaternion.Slerp(bone.localRotation, goal, blend);
        }
    }
}
