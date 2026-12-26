using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public abstract class EnemyBehaviourNadir : EnemyBehaviourAlien
    {
        protected const int solidMask = Layers.worldMask | Layers.structureMask;
        protected const int wallMask = solidMask | Layers.defaultMask;

        [System.Serializable]
        public struct Shell
        {
            public SphereCollider ball;
            public Transform bone;
            public Vector3 offset;
        }

        public Color dangerColor = new Color(1f, 0.24f, 0.28f, 1f);
        public Transform headBone;
        public Vector3 headOffset;
        public Shell[] shells = new Shell[0];

        protected override void Animate(float dt)
        {
            base.Animate(dt);
            if (look.isDead) return;
            if (headBone != null) TrackHead(headBone, headOffset);
            for (int i = 0; i < shells.Length; i++) shells[i].ball.center = transform.InverseTransformPoint(shells[i].bone.TransformPoint(shells[i].offset));
        }

        protected bool Slap(PlayerAgent player, float amount, Vector3 push, float knock, float rise, DamageSource source = DamageSource.Melee)
        {
            if (!enemy.Hurt(player, amount, push, source)) return false;
            if (player.motor != null && knock > 0f) player.motor.ServerKnock(push * knock + Vector3.up * rise);
            return true;
        }

        protected static Vector3 Away(Vector3 from, PlayerAgent player, Vector3 fallback)
        {
            Vector3 push = Flat(player.transform.position - from);
            return push.sqrMagnitude > 0.01f ? push.normalized : fallback;
        }

        protected static bool Fair(PlayerAgent player) => player != null && player.isAlive && !IsSheltered(player);

        protected int StrikeLine(Vector3 origin, Vector3 way, float length, float halfWidth, float rise, float amount, float knock, float lift)
        {
            int struck = 0;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (!Fair(player)) continue;
                Vector3 offset = player.transform.position - origin;
                Vector3 flat = Flat(offset);
                float along = Vector3.Dot(flat, way);
                if (Mathf.Abs(offset.y) > rise || along < -0.3f || along > length || (flat - way * along).magnitude > halfWidth || !enemy.Reaches(player)) continue;
                if (Slap(player, amount, way, knock, lift)) struck++;
            }
            return struck;
        }

        protected int StrikeArc(Vector3 origin, Vector3 way, float reach, float angle, float rise, float amount, Vector3 aside, float knock, float lift)
        {
            int struck = 0;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (!Fair(player)) continue;
                Vector3 offset = player.transform.position - origin;
                Vector3 flat = Flat(offset);
                if (Mathf.Abs(offset.y) > rise || flat.magnitude > reach || Vector3.Angle(way, flat) > angle || !enemy.Reaches(player)) continue;
                if (Slap(player, amount, (Away(origin, player, way) + aside).normalized, knock, lift)) struck++;
            }
            return struck;
        }

        protected int StrikeCircle(Vector3 center, float radius, float rise, float amount, float edge, float knock, float lift)
        {
            int struck = 0;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (!Fair(player)) continue;
                Vector3 offset = player.transform.position - center;
                float distance = Flat(offset).magnitude;
                if (distance > radius || Mathf.Abs(offset.y) > rise || Physics.Linecast(center + Vector3.up * 0.6f, player.transform.position + Vector3.up, solidMask, QueryTriggerInteraction.Ignore)) continue;
                if (Slap(player, amount * Mathf.Lerp(1f, edge, distance / radius), Away(center, player, enemy.facing), knock, lift)) struck++;
            }
            return struck;
        }

        protected static void Shake(Vector3 point, float amount, float range) => BossFx.Shake(point, range, amount);

        protected static void WarnLine(Vector3 from, Vector3 to, float width, float seconds, Color color)
        {
            BossFx.ShowTelegraph(new BossTelegraphData { shape = BossTelegraphShape.Line, origin = from, target = to, size = width, seconds = seconds, color = color });
        }

        protected static void WarnCone(Vector3 origin, Vector3 way, float reach, float angle, float seconds, Color color)
        {
            BossFx.ShowTelegraph(new BossTelegraphData { shape = BossTelegraphShape.Cone, origin = origin, target = way, size = reach, angle = angle, seconds = seconds, color = color });
        }

        protected static PlayerAgent PlayerOf(ulong clientId) => clientId == ulong.MaxValue ? null : Game.FindPlayer(clientId);

        protected void UseCaseLoot()
        {
            if (IsServer && Game.world != null && Game.world.map != null) enemy.lootTableId = Game.world.map.id + "_" + PoiDeadZone.caseTable;
        }
    }
}
