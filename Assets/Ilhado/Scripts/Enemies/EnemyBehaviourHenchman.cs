using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public enum HenchmanRole : byte
    {
        Gunman,
        Rusher,
        Heavy,
        Sniper
    }

    public class EnemyBehaviourHenchman : EnemyBehaviour
    {
        enum Speech : byte
        {
            Greet,
            Warn,
            Blown,
            Intruder,
            Body,
            Lost
        }

        const byte calm = 0;
        const byte shoving = 1;
        const byte shoved = 2;
        const float greetRange = 7.5f;
        const float gazeRange = 9f;
        const float alarmRange = 34f;
        const float storey = 5f;
        const float bodyRange = 16f;
        const float shoveRange = 2.3f;
        const float shoveWindup = 0.6f;
        const float shoveRest = 0.55f;
        const float voiceRange = 26f;
        const float perchReach = 4f;

        static readonly string[][] lines =
        {
            new[] { "Noite, chefe.", "Bela roupa. É da casa, né?", "O Dom está de bom humor. Aproveita.", "Se perguntarem, eu não vi você.", "Friozinho, hein?", "Limpa a neve da bota antes de entrar.", "Tem café na cozinha. Do bom.", "A Família agradece a visita." },
            new[] { "Aí não. Regra do Dom.", "Essa sala não é pra você, chefe.", "Dá meia-volta. Com educação.", "Porta errada. Pra sua sorte, eu aviso." },
            new[] { "Esse terno não é seu!", "Impostor!", "Eu sabia que esse chapéu estava torto!" },
            new[] { "Intruso!", "Ei! Quem deixou entrar?", "Pega ele!", "Chama os rapazes!" },
            new[] { "Tem gente caída aqui!", "Derrubaram um dos nossos!", "Todo mundo de olho aberto!" },
            new[] { "Sumiu. Fiquem espertos.", "Deve ter sido o vento.", "Ninguém conta isso pro Dom." }
        };

        public HenchmanRole role;
        public Transform glint;

        float watchTimer;
        float gazeLeft;
        float greetedUntil;
        float shoveTimer;
        float clangTimer;
        bool fought;
        bool perched;
        bool blind;
        bool greeted;
        PlayerAgent guest;
        float glintSize;
        float greetClock;

        public bool anchored => role == HenchmanRole.Sniper && !blind;
        public bool presses => role == HenchmanRole.Rusher;
        public float sight => role == HenchmanRole.Sniper ? 58f : 0f;
        public float nightSight => role == HenchmanRole.Sniper ? 30f : 17f;
        public override bool isBusy => phase.Value != calm;

        public override void ServerBegin()
        {
            watchTimer = Random.Range(0f, 0.5f);
            shoveTimer = 1f;
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            if (shoveTimer > 0f) shoveTimer -= dt;
            if (clangTimer > 0f) clangTimer -= dt;
            if (phase.Value != calm) return Shove(dt, position);
            if (anchored && !perched && enemy.isGrounded) SeekPerch(position);
            if (enemy.target != null)
            {
                guest = null;
                if (MafiaRules.Disguised(enemy.target))
                {
                    if (!enemy.knowsPrey)
                    {
                        enemy.ServerForgive();
                        return false;
                    }
                    MafiaRules.ServerBlow(enemy.target);
                }
                if (!fought) Shout();
                fought = true;
                return role == HenchmanRole.Heavy && StartShove(position);
            }
            if (enemy.rival != null) return false;
            if (fought && enemy.mood == EnemyMood.Patrol)
            {
                fought = false;
                if (FamilyWatch.TryShout(position)) Say(Speech.Lost);
            }
            watchTimer -= dt;
            if (watchTimer <= 0f)
            {
                watchTimer = 0.4f;
                Watch(position);
            }
            if (guest == null || enemy.isLeaving || gazeLeft <= 0f) return false;
            gazeLeft -= dt;
            enemy.GazeAt(guest.transform.position);
            return true;
        }

        void SeekPerch(Vector3 position)
        {
            perched = true;
            Vector3 forward = enemy.facing;
            float reach = Mathf.Min(perchReach, enemy.leashRange * 0.5f);
            Vector3 best = position;
            int top = Outlook(position, forward);
            if (top > 0) top++;
            for (int i = 0; i < 8; i++)
            {
                Vector3 side = Quaternion.Euler(0f, i * 45f, 0f) * forward;
                for (float away = 0.8f; away <= reach; away += 0.8f)
                {
                    Vector3 spot = position + side * away;
                    if (Physics.CheckCapsule(spot + Vector3.up * 0.75f, spot + Vector3.up * 1.4f, 0.34f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) break;
                    if (!Physics.Raycast(spot + Vector3.up * 0.8f, Vector3.down, out RaycastHit floor, 1.1f, Layers.groundMask, QueryTriggerInteraction.Ignore) || Mathf.Abs(floor.point.y - position.y) > 0.25f) break;
                    int open = Outlook(floor.point, forward);
                    if (open <= top) continue;
                    top = open;
                    best = floor.point;
                }
            }
            blind = top <= 1;
            if (blind) return;
            enemy.patrolRadius = 0f;
            enemy.Rehome(best);
        }

        static int Outlook(Vector3 position, Vector3 forward)
        {
            if (Game.terrain == null) return 0;
            Vector3 eye = position + Vector3.up * 1.42f;
            int open = 0;
            for (int i = -2; i <= 2; i++)
            {
                Vector3 side = Quaternion.Euler(0f, i * 25f, 0f) * forward;
                for (float away = 16f; away <= 46f; away += 15f)
                {
                    Vector3 spot = position + side * away;
                    spot.y = Game.terrain.GetHeight(spot.x, spot.z) + 1.1f;
                    if (!Physics.Linecast(eye, spot, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) open++;
                }
            }
            return open;
        }

        void Watch(Vector3 position)
        {
            if (!enemy.isCalm) return;
            FamilyWatch.Body body = FamilyWatch.Discover(enemy, bodyRange);
            if (body != null)
            {
                guest = null;
                Say(Speech.Body);
                CryRpc(SfxId.GunFoley, 1f, 0.85f);
                enemy.Investigate(body.position, true);
                Enemy.Rally(enemy, null, body.position, alarmRange, storey);
                return;
            }
            PlayerAgent near = null;
            float best = gazeRange;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !MafiaRules.Disguised(player)) continue;
                float distance = Vector3.Distance(player.transform.position, position);
                bool inside = distance < 16f && FamilyWatch.NearForbidden(player);
                if (!inside && distance > gazeRange || !enemy.Notices(player, 16f)) continue;
                if (inside)
                {
                    Forbid(player);
                    return;
                }
                if (distance >= best) continue;
                best = distance;
                near = player;
            }
            if (near == null)
            {
                guest = null;
                return;
            }
            if (near != guest)
            {
                guest = near;
                gazeLeft = role == HenchmanRole.Sniper ? 3f : Random.Range(5f, 8f);
                greeted = Time.time < greetedUntil;
            }
            if (greeted || best > greetRange || !FamilyWatch.TryGreet(near)) return;
            greeted = true;
            greetedUntil = Time.time + 45f;
            gazeLeft = Mathf.Max(gazeLeft, 3f);
            Say(Speech.Greet);
        }

        void Forbid(PlayerAgent player)
        {
            guest = player;
            gazeLeft = 3f;
            if (FamilyWatch.TryWarn(player)) Say(Speech.Warn);
            if (!PieceHooks.Inside(MafiaRules.forbiddenHook, player.transform.position) || !FamilyWatch.Trespasses(player)) return;
            Expose(player);
        }

        void Expose(PlayerAgent player)
        {
            MafiaRules.ServerBlow(player);
            Say(Speech.Blown);
            fought = true;
            FamilyWatch.TryShout(transform.position);
            enemy.Pursue(player);
            Enemy.Rally(enemy, player, player.transform.position, alarmRange, storey);
        }

        void Shout()
        {
            if (!FamilyWatch.TryShout(transform.position)) return;
            Say(Speech.Intruder);
            CryRpc(SfxId.GunFoley, 1f, 0.9f);
            Enemy.Rally(enemy, enemy.target, enemy.target.transform.position, alarmRange, storey);
        }

        bool StartShove(Vector3 position)
        {
            PlayerAgent prey = enemy.target;
            if (shoveTimer > 0f || enemy.isStaggered || Planar(prey.transform.position, position) > shoveRange || Mathf.Abs(prey.transform.position.y - position.y) > 1.6f || IsSheltered(prey) || !enemy.Reaches(prey)) return false;
            Enter(shoving);
            CryRpc(SfxId.Whoosh, 0.7f, 0.6f);
            return true;
        }

        bool Shove(float dt, Vector3 position)
        {
            phaseClock += dt;
            PlayerAgent prey = enemy.target;
            if (phase.Value == shoving)
            {
                if (enemy.isStaggered || prey == null)
                {
                    Rest(1.2f);
                    return false;
                }
                enemy.Face(prey.transform.position - position);
                if (phaseClock < shoveWindup) return true;
                Enter(shoved);
                Vector3 direction = Flat(prey.transform.position - position).normalized;
                bool ahead = Vector3.Angle(enemy.facing, direction) < 65f;
                if (ahead && Planar(prey.transform.position, position) <= shoveRange + 0.5f && !IsSheltered(prey) && enemy.Reaches(prey))
                {
                    enemy.Hurt(prey, 16f, direction, DamageSource.Melee);
                    if (prey.motor != null) prey.motor.ServerKnock(direction * 12f + Vector3.up * 3.4f);
                    CryRpc(SfxId.PunchHit, 1f, 0.7f);
                }
                return true;
            }
            if (phaseClock >= shoveRest) Rest(4.5f);
            return true;
        }

        void Rest(float seconds)
        {
            Enter(calm);
            shoveTimer = seconds;
            enemy.HoldAttack(0.4f);
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => phase.Value == shoving ? EnemyAnim.Windup : phase.Value == shoved ? EnemyAnim.Idle : next;

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (info.fromPlayer && amount < enemy.health.Value) Offended(Game.FindPlayer(info.attackerClientId));
            if (role != HenchmanRole.Heavy || info.source != DamageSource.Bullet || info.critical || enemy.IsHeadshot(info.point)) return amount;
            if (clangTimer <= 0f)
            {
                clangTimer = 0.25f;
                CryRpc(SfxId.ImpactMetal, 0.8f, 0.9f);
            }
            return amount * 0.62f;
        }

        void Offended(PlayerAgent player)
        {
            if (player == null || !MafiaRules.Disguised(player)) return;
            MafiaRules.ServerBlow(player);
            Say(Speech.Blown);
        }

        public override void ServerDied(DamageInfo info)
        {
            Vector3 position = transform.position;
            FamilyWatch.Leave(position, enemy.corpseTime + 1f);
            PlayerAgent killer = info.fromPlayer ? Game.FindPlayer(info.attackerClientId) : null;
            if (killer == null || !MafiaRules.Disguised(killer)) return;
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = 0; i < all.Count; i++)
            {
                Enemy other = all[i];
                if (other == null || other == enemy || !other.isFamily || !other.isAlive || !other.Notices(killer, 26f)) continue;
                ((EnemyBehaviourHenchman)other.special).Expose(killer);
                return;
            }
        }

        public void Face(ref CharacterProfile profile, System.Random random)
        {
            FamilyFaces.Paint(role, ref profile, random);
        }

        void Say(Speech speech) => SayRpc((byte)speech, (byte)Random.Range(0, lines[(int)speech].Length));

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void SayRpc(byte speech, byte line)
        {
            if (speech >= lines.Length) return;
            string[] options = lines[speech];
            bool angry = speech >= (byte)Speech.Blown && speech <= (byte)Speech.Body;
            SpeechBubbles.Say(transform, enemy.height + 0.32f, options[line % options.Length], angry ? 2.6f : 3.4f, angry, angry ? 40f : voiceRange);
            if (speech == (byte)Speech.Greet && look != null && look.model != null) look.model.Greet();
        }

        protected override void ShowPhase(byte value)
        {
            if (value == shoved && look != null) look.Lunge();
        }

        protected override void Animate(float dt)
        {
            if (glint == null) return;
            bool aiming = enemy.isAlive && enemy.animState.Value == (byte)EnemyAnim.Windup;
            glintSize = Mathf.MoveTowards(glintSize, aiming ? 1f : 0f, dt / (aiming ? Mathf.Max(0.3f, enemy.attackWindup * 0.75f) : 0.12f));
            bool visible = glintSize > 0.02f;
            if (glint.gameObject.activeSelf != visible) glint.gameObject.SetActive(visible);
            if (!visible) return;
            greetClock += dt;
            Camera view = HudProjection.LocalCamera();
            if (view == null) return;
            Vector3 toward = view.transform.position - glint.position;
            float reach = toward.magnitude;
            float spark = 0.8f + 0.2f * Mathf.Sin(greetClock * 26f);
            glint.rotation = Quaternion.LookRotation(toward) * Quaternion.Euler(0f, 0f, greetClock * 70f);
            glint.localScale = Vector3.one * (glintSize * spark * Mathf.Clamp(reach / 16f, 0.8f, 4.2f));
        }
    }
}
