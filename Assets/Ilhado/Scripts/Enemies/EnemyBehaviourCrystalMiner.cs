using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class EnemyBehaviourCrystalMiner : EnemyBehaviourNadir
    {
        const byte striking = 1;
        const byte stuck = 2;
        const byte freeing = 3;
        const byte sweeping = 4;
        const byte mining = 5;
        const byte digging = 6;
        const byte startled = 7;
        const byte shattering = 8;
        const byte encased = 9;
        const int sproutCount = 3;

        static readonly List<Enemy> nearby = new List<Enemy>(16);

        public float strikeRange = 2.7f;
        public float strikeTime = 1.15f;
        public float strikeContact = 0.755f;
        public float strikeLength = 2.5f;
        public float strikeWidth = 0.75f;
        public float strikeDamage = 28f;
        public float lineLength = 4.1f;
        public float sproutDamage = 14f;
        public float sproutRadius = 0.7f;
        public float sproutDelay = 0.2f;
        public float stuckTime = 1.35f;
        public float stuckWeakness = 1.35f;
        public float freeTime = 0.55f;
        public float sweepRange = 1.9f;
        public float sweepTime = 1.05f;
        public float sweepContact = 0.55f;
        public float sweepReach = 2.35f;
        public float sweepAngle = 105f;
        public float sweepDamage = 18f;
        public Vector2 pause = new Vector2(0.45f, 1.1f);
        public float startleTime = 1.1f;
        public float choreShare = 0.7f;
        public float encasedShare = 0.35f;
        public float wakeRange = 6.5f;
        public float wakeDelay = 2.4f;
        public float encasedGuard = 0.55f;
        public Transform cocoon;
        public float fuse = 0.95f;
        public float burstReach = 4.6f;
        public float burstRadius = 3.3f;
        public float burstDamage = 27f;
        public float burstCreatureDamage = 70f;
        public Transform[] clusters = new Transform[0];
        public Transform pick;
        public Vector3 pickHead = new Vector3(0.012f, -0.715f, 0.02f);
        public GameObject sparkVfx;
        public GameObject strikeVfx;
        public GameObject sproutPrefab;
        public GameObject breakVfx;
        public GameObject burstVfx;
        public GameObject chargeVfx;

        readonly float[] intact = { 1f, 1f, 1f };
        float wait = 0.6f;
        float chore;
        float startleWait;
        float heat = 1f;
        float shown;
        int lost;
        float rousing;
        bool landed;
        bool caught;
        bool gone;
        bool cased;
        float fuseLeft = -1f;
        float sproutLeft = -1f;
        Vector3 sproutFrom;
        Vector3 sproutTo;
        Vector3 fusePoint;
        DamageInfo opener;
        Vector3 workWay;

        public override bool isBusy => phase.Value != 0 && phase.Value != mining && phase.Value != digging;

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            lost = Lost();
            for (int i = 0; i < intact.Length; i++) intact[i] = i < lost ? 0f : 1f;
            gone = false;
            cased = false;
            if (cocoon != null) cocoon.gameObject.SetActive(false);
            look.hidden = false;
            fuseLeft = -1f;
            sproutLeft = -1f;
            heat = 1f;
        }

        public override void ServerBegin()
        {
            chore = Random.Range(0.3f, 2.5f);
            wait = 0.6f;
            rousing = 0f;
            if (cocoon != null && Random.value < encasedShare) Enter(encased);
        }

        public override void Enlarge(float scale)
        {
            strikeRange *= scale * 0.9f;
            strikeLength *= scale;
            strikeWidth *= scale * 0.8f;
            lineLength *= scale * 0.8f;
            sproutRadius *= 1.4f;
            sweepRange *= scale * 0.9f;
            sweepReach *= scale;
            burstRadius *= 1.4f;
        }

        int Lost() => enemy.healthMax.Value <= 0f ? 0 : enemy.health01 <= 0.25f ? 3 : enemy.health01 <= 0.5f ? 2 : enemy.health01 <= 0.75f ? 1 : 0;

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (wait > 0f) wait -= dt;
            if (startleWait > 0f) startleWait -= dt;
            PlayerAgent target = enemy.target;
            Vector3 offset = target != null ? target.transform.position - position : enemy.facing;
            switch (phase.Value)
            {
                case striking:
                    if (phaseClock < strikeTime * 0.5f && target != null) enemy.Face(offset);
                    if (!landed && phaseClock >= strikeTime * strikeContact) Strike(position);
                    if (phaseClock < strikeTime) return true;
                    Enter(caught ? freeing : stuck);
                    return true;
                case stuck:
                    if (phaseClock >= stuckTime) Rest(0.35f);
                    return true;
                case freeing:
                    if (phaseClock >= freeTime) Rest(1f);
                    return true;
                case sweeping:
                    if (phaseClock < sweepTime * 0.4f && target != null) enemy.Face(offset);
                    if (!landed && phaseClock >= sweepTime * sweepContact) Sweep(position);
                    if (phaseClock >= sweepTime) Rest(1f);
                    return true;
                case startled:
                    if (target != null && phaseClock > startleTime * 0.3f) enemy.Face(offset);
                    if (phaseClock >= startleTime) Rest(0.2f);
                    return true;
                case encased:
                    enemy.Halt();
                    if (target != null) rousing += dt;
                    if (rousing < wakeDelay && NearestSeen(position, wakeRange, 2.5f) == null) return true;
                    startleWait = 25f;
                    Enter(startled);
                    return true;
                case mining:
                case digging:
                    enemy.Face(workWay);
                    if (Undisturbed() && phaseClock < chore) return true;
                    chore = Random.Range(3f, 8f);
                    if (target == null || startleWait > 0f)
                    {
                        Enter(0);
                        return target == null;
                    }
                    startleWait = 25f;
                    Enter(startled);
                    return true;
            }
            if (target == null)
            {
                Labour(dt, position);
                return false;
            }
            enemy.HoldAttack(0.5f);
            float distance = Flat(offset).magnitude;
            if (wait > 0f || enemy.isStaggered || Mathf.Abs(offset.y) > 1.9f || distance > strikeRange || !enemy.Reaches(target)) return false;
            landed = false;
            caught = false;
            if (distance < sweepRange && Random.value < 0.45f)
            {
                enemy.FaceNow(offset);
                Enter(sweeping);
                CryRpc(SfxId.MinerMoan, 0.8f, Random.Range(1.2f, 1.3f));
                return true;
            }
            enemy.FaceNow(offset);
            Enter(striking);
            CryRpc(SfxId.MinerMoan, 1f, Random.Range(0.95f, 1.05f));
            return true;
        }

        bool Undisturbed() => enemy.target == null && !enemy.isAlerted && !enemy.isLeaving && !enemy.isStaggered;

        void Labour(float dt, Vector3 position)
        {
            if (!Undisturbed() || !enemy.isGrounded)
            {
                chore = Mathf.Max(chore, 1.5f);
                return;
            }
            chore -= dt;
            if (chore > 0f) return;
            chore = Random.Range(4f, 9f);
            if (Random.value > choreShare) return;
            bool wall = FindFace(position, out Vector3 way);
            workWay = wall ? way : enemy.facing;
            chore = Random.Range(14f, 38f);
            Enter(wall ? mining : digging);
        }

        bool FindFace(Vector3 position, out Vector3 way)
        {
            way = enemy.facing;
            float best = 1.5f;
            for (int i = 0; i < 12; i++)
            {
                Vector3 direction = Quaternion.Euler(0f, i * 30f, 0f) * enemy.facing;
                if (!Physics.Raycast(position + Vector3.up * 0.55f, direction, out RaycastHit hit, best, Layers.worldMask, QueryTriggerInteraction.Ignore) || Mathf.Abs(hit.normal.y) > 0.5f || hit.distance < 0.85f) continue;
                best = hit.distance;
                way = direction;
            }
            return best < 1.5f;
        }

        void Rest(float share)
        {
            wait = Random.Range(pause.x, pause.y) * share;
            Enter(0);
        }

        void Strike(Vector3 position)
        {
            landed = true;
            Vector3 way = enemy.facing;
            caught = StrikeLine(position, way, strikeLength, strikeWidth, 1.7f, strikeDamage, 4.5f, 1.6f) > 0;
            Vector3 origin = GroundBelow(position + way * strikeLength * 0.55f);
            int count = 0;
            Vector3 last = origin;
            for (int i = 0; i < sproutCount && !caught; i++)
            {
                Vector3 spot = GroundBelow(position + way * Mathf.Lerp(strikeLength * 0.8f, lineLength, (i + 0.4f) / sproutCount));
                if (Mathf.Abs(spot.y - last.y) > 0.8f || Physics.Linecast(last + Vector3.up * 0.6f, spot + Vector3.up * 0.6f, solidMask, QueryTriggerInteraction.Ignore)) break;
                last = spot;
                count++;
            }
            StrikeRpc(origin, last, (byte)count, caught);
            if (count == 0) return;
            sproutLeft = sproutDelay;
            sproutFrom = origin;
            sproutTo = last;
        }

        void Pierce()
        {
            Vector3 way = Flat(sproutTo - sproutFrom);
            float length = Mathf.Max(0.1f, way.magnitude);
            way /= length;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (!Fair(player)) continue;
                Vector3 offset = player.transform.position - sproutFrom;
                float along = Mathf.Clamp(Vector3.Dot(Flat(offset), way), 0.4f, length);
                if (Mathf.Abs(offset.y) > 1.3f || (Flat(offset) - way * along).magnitude > sproutRadius || Physics.Linecast(sproutFrom + Vector3.up * 0.7f, player.transform.position + Vector3.up, solidMask, QueryTriggerInteraction.Ignore)) continue;
                Slap(player, sproutDamage, way, 2f, 3.2f);
            }
        }

        void Sweep(Vector3 position)
        {
            landed = true;
            SweepRpc(StrikeArc(position, enemy.facing, sweepReach, sweepAngle, 1.7f, sweepDamage, -Vector3.Cross(Vector3.up, enemy.facing) * 0.9f, 5.5f, 1.4f) > 0);
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (phase.Value == encased)
            {
                rousing = wakeDelay;
                return amount * encasedGuard;
            }
            amount = base.ServerFilterDamage(info, amount);
            return phase.Value == stuck ? amount * stuckWeakness : amount;
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => phase.Value != 0 ? EnemyAnim.Idle : next;

        public override void ServerDied(DamageInfo info)
        {
            if (!info.fromPlayer) return;
            PlayerAgent killer = Game.FindPlayer(info.attackerClientId);
            if (killer == null || (killer.transform.position - transform.position).sqrMagnitude > burstReach * burstReach) return;
            opener = info;
            fusePoint = GroundBelow(transform.position) + Vector3.up * 0.05f;
            fuseLeft = fuse;
            Enter(shattering);
            EnemyLob.ServerQueue(fusePoint, fuse, new EnemyLobImpact { radius = burstRadius, damage = burstDamage, knockback = 6f, source = DamageSource.Explosion, attackerId = enemy.attackerId });
        }

        void Update()
        {
            if (!IsServer) return;
            if (sproutLeft >= 0f)
            {
                sproutLeft -= Time.deltaTime;
                if (sproutLeft < 0f) Pierce();
            }
            if (fuseLeft < 0f) return;
            fuseLeft -= Time.deltaTime;
            if (fuseLeft >= 0f) return;
            fuseLeft = -1f;
            Vector3 center = fusePoint + Vector3.up * 0.9f;
            Game.enemies.QueryRadius(center, burstRadius + 0.5f, nearby);
            Enemy[] caughtOnes = nearby.ToArray();
            nearby.Clear();
            for (int i = 0; i < caughtOnes.Length; i++)
            {
                Enemy other = caughtOnes[i];
                if (other == enemy || !other.isAlive || Mathf.Abs(other.transform.position.y - fusePoint.y) > 2.4f || Physics.Linecast(center, other.center, solidMask, QueryTriggerInteraction.Ignore)) continue;
                var blast = new DamageInfo(burstCreatureDamage * Mathf.Lerp(1f, 0.5f, Planar(center, other.center) / burstRadius), other.center, Flat(other.center - center).normalized, DamageSource.Explosion);
                other.ApplyDamage(blast.WithAttacker(AttackerKind.Player, opener.attackerClientId, opener.weaponItem));
            }
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void StrikeRpc(Vector3 point, Vector3 last, byte count, bool flesh)
        {
            if (flesh) Vfx.Spawn(sparkVfx, point + Vector3.up, Quaternion.LookRotation(Vector3.up), 1.2f);
            else Vfx.Spawn(strikeVfx, point + Vector3.up * 0.05f, Quaternion.identity);
            Sfx.PlayAt(flesh ? SfxId.MeleeHit : SfxId.MinerPick, point, 1f, flesh ? 0.72f : Random.Range(0.86f, 0.94f));
            Shake(point, 0.28f, 9f);
            if (count > 0 && LocalNear(60f) && isActiveAndEnabled) StartCoroutine(Sprouts(point, last, count));
        }

        IEnumerator Sprouts(Vector3 from, Vector3 to, int count)
        {
            Vector3 way = Flat(to - from).normalized;
            for (int i = 0; i < count; i++)
            {
                yield return new WaitForSeconds(i == 0 ? 0.06f : 0.12f);
                Vector3 spot = GroundBelow(Vector3.Lerp(from, to, (i + 1f) / count));
                Pools.Spawn(sproutPrefab, spot, Quaternion.LookRotation(way) * Quaternion.Euler(12f, Random.Range(-40f, 40f), 0f));
            }
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void SweepRpc(bool flesh)
        {
            Sfx.PlayAt(SfxId.HammerBlow, enemy.center, 0.8f, 0.8f);
            if (flesh) Sfx.PlayAt(SfxId.MeleeHit, enemy.center + transform.forward, 1f, 0.8f);
        }

        protected override void ShowPhase(byte value)
        {
            if (look.isDead) return;
            switch (value)
            {
                case striking:
                    body.Play("golpe", 0.1f, body.Length("golpe") / strikeTime);
                    Vector3 feet = GroundBelow(transform.position) + Vector3.up * 0.04f;
                    WarnLine(feet + transform.forward * 0.5f, feet + transform.forward * lineLength, sproutRadius * 1.5f, strikeTime * strikeContact, dangerColor);
                    break;
                case stuck:
                    body.Play("preso", 0.05f, body.Length("preso") / stuckTime);
                    break;
                case freeing:
                    body.Play("solta", 0.05f, body.Length("solta") / freeTime);
                    break;
                case sweeping:
                    body.Play("varrida", 0.08f, body.Length("varrida") / sweepTime);
                    break;
                case mining:
                    body.Play("minerar", 0.35f, 0.92f + Mathf.Repeat(enemy.lookSeed * 0.137f, 0.2f));
                    break;
                case digging:
                    body.Play("cavar", 0.35f, 0.92f + Mathf.Repeat(enemy.lookSeed * 0.137f, 0.2f));
                    break;
                case startled:
                    body.Play("alerta", 0.08f, body.Length("alerta") / startleTime);
                    break;
                case encased:
                    body.Play("fundido", 0.02f, 0.9f + Mathf.Repeat(enemy.lookSeed * 0.137f, 0.2f));
                    break;
                case 0:
                    body.Stop(0.2f);
                    break;
            }
        }

        protected override void Behold(float dt)
        {
            PlayerAgent near = NearestPlayer(transform.position, 14f);
            byte now = phase.Value;
            body.gazeWeight = near != null && now == 0 ? 1f : 0f;
            if (near != null) body.gazePoint = near.eyePosition + Vector3.down * 0.15f;
        }

        protected override void Marked(string mark)
        {
            Vector3 head = pick.TransformPoint(pickHead);
            switch (mark)
            {
                case "bate":
                    Sfx.PlayAt(SfxId.MinerPick, head, 0.75f, Random.Range(0.96f, 1.08f));
                    if (LocalNear(35f)) Vfx.Spawn(sparkVfx, head + transform.forward * 0.12f + Vector3.down * 0.1f, Quaternion.LookRotation(-transform.forward));
                    break;
                case "arrasta":
                    base.Marked("passo");
                    if (LocalNear(22f)) Vfx.Spawn(sparkVfx, head, Quaternion.LookRotation(Vector3.up), 0.6f);
                    Sfx.PlayAt(SfxId.ImpactStone, head, 0.35f, Random.Range(0.6f, 0.7f), 14f);
                    break;
                case "range":
                    Sfx.PlayAt(SfxId.ImpactMetal, head, 0.45f, Random.Range(0.7f, 0.8f), 18f);
                    break;
                case "arranca":
                    Vfx.Spawn(sparkVfx, head, Quaternion.LookRotation(Vector3.up));
                    Sfx.PlayAt(SfxId.MinerPick, head, 0.6f, 1.25f);
                    break;
                case "urra":
                    Sfx.PlayAt(SfxId.MinerMoan, enemy.center, 1f, Random.Range(1.05f, 1.15f));
                    break;
                case "joelho":
                    Sfx.PlayAt(fallSound, transform.position, 0.5f, 1.1f);
                    break;
                case "crava":
                    break;
                default:
                    base.Marked(mark);
                    break;
            }
        }

        protected override void Move(float dt)
        {
            byte now = phase.Value;
            float goal = 0.95f + Mathf.Sin(Time.time * 2.1f + shown) * 0.1f;
            if (now == striking && phaseAge < strikeTime * strikeContact) goal = 1f + 1.9f * phaseAge / (strikeTime * strikeContact);
            else if (now == sweeping && phaseAge < sweepTime * sweepContact) goal = 1f + 1.7f * phaseAge / (sweepTime * sweepContact);
            else if (now == startled) goal = 1.7f;
            else if (now == encased) goal = 0.42f + Mathf.Sin(Time.time * 1.1f + shown) * 0.16f;
            else if (now == stuck) goal = 0.55f + Mathf.PerlinNoise(Time.time * 9f, shown) * 0.4f;
            heat = Mathf.MoveTowards(heat, goal, dt * 9f);
            body.shine = heat;
        }

        protected override string DeathClip() => phase.Value == shattering ? "estoura" : base.DeathClip();

        protected override void Collapse()
        {
            shown = 0f;
            if (phase.Value != shattering) return;
            Vector3 feet = GroundBelow(transform.position) + Vector3.up * 0.05f;
            Telegraph(BossTelegraphShape.Circle, feet, burstRadius, fuse, dangerColor);
            Vfx.Spawn(chargeVfx, enemy.center, Quaternion.identity, 1f, transform);
            Sfx.PlayAt(SfxId.CrystalCharge, enemy.center, 1f, 1.1f);
        }

        protected override float DyingShine()
        {
            if (phase.Value == shattering) return 1.2f + 3.4f * Mathf.Clamp01(look.deathSeconds / fuse) + Mathf.Sin(look.deathSeconds * 70f) * 0.5f;
            return Mathf.Lerp(1f, 0.06f, Mathf.Clamp01((look.deathSeconds - 0.7f) / 1.4f));
        }

        protected override void Perish(float dt)
        {
            base.Perish(dt);
            if (phase.Value != shattering || gone || look.deathSeconds < fuse) return;
            gone = true;
            look.hidden = true;
            Vector3 at = transform.position + Vector3.up;
            BossFx.Spawn(burstVfx, at, transform.rotation, burstRadius / 3.3f);
            Sfx.PlayAt(SfxId.CrystalBreak, at, 1f, 0.85f);
            Sfx.PlayAt(SfxId.PortholeBreak, at, 0.9f, 0.8f);
            Shake(at, 0.5f, 16f);
        }

        void Case()
        {
            bool now = phase.Value == encased && !look.isDead;
            if (now == cased || cocoon == null) return;
            cased = now;
            cocoon.gameObject.SetActive(now);
            if (now) return;
            if (LocalNear(60f))
            {
                for (int i = 0; i < 3; i++)
                {
                    Vector3 way = Quaternion.Euler(0f, transform.eulerAngles.y + 40f + i * 120f, 0f) * Vector3.forward;
                    Vfx.Spawn(breakVfx, transform.position + way * 0.35f + Vector3.up * (0.35f + 0.25f * i), Quaternion.LookRotation(way + Vector3.up * 0.7f), 1.25f);
                }
            }
            Sfx.PlayAt(SfxId.CrystalBreak, enemy.center, 1f, 0.8f);
            Sfx.PlayAt(SfxId.RockBreak, enemy.center, 0.8f, 1.1f);
            Shake(transform.position, 0.22f, 9f);
        }

        protected override void Animate(float dt)
        {
            Case();
            base.Animate(dt);
            int now = look.isDead ? lost : Lost();
            while (lost < now)
            {
                Shed(lost);
                lost++;
            }
            if (now < lost && !look.isDead) lost = now;
            for (int i = 0; i < clusters.Length && i < intact.Length; i++)
            {
                intact[i] = Mathf.MoveTowards(intact[i], i < lost ? 0f : 1f, dt * 14f);
                clusters[i].localScale *= Mathf.Max(0.001f, intact[i]);
            }
        }

        void Shed(int index)
        {
            if (index >= clusters.Length) return;
            Vector3 at = clusters[index].position;
            if (LocalNear(60f)) Vfx.Spawn(breakVfx, at, Quaternion.LookRotation((at - enemy.center).normalized + Vector3.up * 0.4f));
            Sfx.PlayAt(SfxId.CrystalBreak, at, 0.9f, Random.Range(1.05f, 1.2f));
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => nearby.Clear();
    }
}
