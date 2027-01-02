using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class EnemyBehaviourDom : EnemyBehaviour
    {
        public const byte seated = 0;
        public const byte talking = 1;
        public const byte flipping = 2;
        public const byte ready = 3;
        public const byte aiming = 4;
        public const byte firing = 5;
        public const byte sweepAim = 6;
        public const byte sweeping = 7;
        public const byte whistling = 8;
        public const byte smoking = 9;
        public const byte reloading = 10;
        public const byte fleeing = 11;
        public const byte drawing = 12;
        public const byte slashWind = 13;
        public const byte slashing = 14;
        public const byte lungeWind = 15;
        public const byte lunging = 16;
        public const byte tired = 17;
        public const byte flinching = 18;
        public const byte tableMark = 1;
        public const byte coatMark = 2;

        public const float hudRange = 60f;
        const float secondStage = 0.68f;
        const float thirdStage = 0.34f;
        const float roomReach = 13f;
        const float giveUpRange = 48f;
        const float giveUpSeconds = 14f;
        const float storey = 2.2f;

        static readonly List<Enemy> nearby = new List<Enemy>(24);

        [System.NonSerialized] public NetworkVariable<byte> stage = new NetworkVariable<byte>(1);
        [System.NonSerialized] public NetworkVariable<byte> marks = new NetworkVariable<byte>(0);
        [System.NonSerialized] public NetworkVariable<byte> hold = new NetworkVariable<byte>(0);
        [System.NonSerialized] public NetworkVariable<Vector4> seat = new NetworkVariable<Vector4>(Vector4.zero);

        readonly Stack<IEnumerator> script = new Stack<IEnumerator>();
        readonly List<Enemy> helpers = new List<Enemy>(4);
        readonly Dictionary<ulong, float> greeted = new Dictionary<ulong, float>();
        Vector3 wish;
        bool fighting;
        bool struck;
        bool shielded;
        float quiet;
        float nextTalk;
        float lastWhistle = -100f;
        float lastSmoke = -100f;
        float fightAge;
        float healthScale = 1f;
        PlayerAgent prey;
        ulong lastPrey;
        Vector3 stuckAnchor;
        float stuckClock;
        int lastMove = -1;

        public static EnemyBehaviourDom current { get; private set; }
        public Enemy self => enemy;
        public bool isFighting => enemy != null && enemy.isAlive && phase.Value > talking;
        public override bool isBusy => true;
        public override bool plainBody => true;
        public override bool passesPlayers => phase.Value == lunging;
        public bool tableDown => (marks.Value & tableMark) != 0;
        public bool coatOff => (marks.Value & coatMark) != 0;
        public int helperCount => helpers.Count;
        public int unstuckCount { get; private set; }
        public string wantedRefuge { get; set; }
        public PlayerAgent foe => prey;
        Vector3 seatPoint => new Vector3(seat.Value.x, seat.Value.y, seat.Value.z);
        Vector3 seatFront => Quaternion.Euler(0f, seat.Value.w, 0f) * Vector3.forward;
        bool lateStage => stage.Value >= 3;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetDom() => current = null;

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            current = this;
            GetReady();
        }

        public override void OnNetworkDespawn()
        {
            if (current == this) current = null;
            PutAway();
            base.OnNetworkDespawn();
        }

        public override void ServerBegin() => ServerSit(transform.position, transform.eulerAngles.y);

        public void ServerSit(Vector3 point, float yaw)
        {
            seat.Value = new Vector4(point.x, point.y, point.z, yaw);
            stage.Value = 1;
            marks.Value = 0;
            hold.Value = 0;
            fighting = struck = shielded = false;
            fightAge = 0f;
            quiet = 0f;
            script.Clear();
            Enter(seated);
            enemy.Rehome(point);
            Teleport(point, yaw);
        }

        void Teleport(Vector3 point, float yaw)
        {
            enemy.Relocate(point);
            enemy.ServerFace(yaw);
            enemy.Halt();
            NetworkTransform sync = GetComponent<NetworkTransform>();
            if (sync != null && IsSpawned) sync.Teleport(point, Quaternion.Euler(0f, yaw, 0f), transform.localScale);
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => next == EnemyAnim.Move ? EnemyAnim.Move : EnemyAnim.Idle;

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            phaseClock += dt;
            wish = Vector3.zero;
            if (script.Count == 0) script.Push(fighting ? Decide() : Office());
            Advance();
            if (fighting) Watch(dt, position);
            if (phase.Value <= talking) enemy.Halt();
            desired = wish;
            return true;
        }

        void Advance()
        {
            for (int guard = 0; guard < 8 && script.Count > 0; guard++)
            {
                IEnumerator step = script.Peek();
                bool more;
                try
                {
                    more = step.MoveNext();
                }
                catch (System.Exception fault)
                {
                    Debug.LogException(fault);
                    script.Clear();
                    return;
                }
                if (script.Count == 0 || script.Peek() != step) return;
                if (!more)
                {
                    script.Pop();
                    continue;
                }
                if (step.Current is IEnumerator child)
                {
                    script.Push(child);
                    continue;
                }
                return;
            }
        }

        void Restart(IEnumerator next)
        {
            script.Clear();
            script.Push(next);
        }

        void Watch(float dt, Vector3 position)
        {
            fightAge += dt;
            for (int i = helpers.Count - 1; i >= 0; i--) if (helpers[i] == null || !helpers[i].IsSpawned || !helpers[i].isAlive) helpers.RemoveAt(i);
            quiet = NearestPlayer(position, giveUpRange) == null ? quiet + dt : 0f;
            if (quiet > giveUpSeconds)
            {
                GoHome();
                return;
            }
            if (wish.sqrMagnitude < 1f)
            {
                stuckClock = 0f;
                stuckAnchor = position;
                return;
            }
            stuckClock += dt;
            if (stuckClock < 1.3f) return;
            bool stopped = Planar(position, stuckAnchor) < 0.45f;
            stuckClock = 0f;
            stuckAnchor = position;
            if (!stopped) return;
            unstuckCount++;
            if (SpotAround(position, 1f, 4f, null, out Vector3 free) || SpotAround(seatPoint + seatFront * 2.6f, 0f, 4f, null, out free)) script.Push(Vanish(free, 0.35f));
        }

        void GoHome()
        {
            Dismiss();
            Say(DomTalk.Alone);
            enemy.health.Value = enemy.healthMax.Value;
            greeted.Clear();
            nextTalk = Time.time + 6f;
            ServerSit(seatPoint, seat.Value.w);
        }

        void Dismiss()
        {
            for (int i = 0; i < helpers.Count; i++) if (helpers[i] != null && helpers[i].IsSpawned && helpers[i].isAlive) helpers[i].ServerDismiss();
            helpers.Clear();
        }

        IEnumerator Office()
        {
            while (!fighting)
            {
                enemy.Face(seatFront);
                PlayerAgent visitor = Visitor(out bool guest);
                if (visitor != null && guest && Time.time >= nextTalk && Unmet(visitor))
                {
                    greeted[visitor.OwnerClientId] = Time.time;
                    nextTalk = Time.time + 9f;
                    Say(DomTalk.Guest);
                    Enter(talking);
                    for (float t = 0f; t < 4.2f && !fighting; t += Time.deltaTime) yield return null;
                    if (!fighting) Enter(seated);
                }
                else if (visitor != null && !guest)
                {
                    prey = visitor;
                    Say(DomTalk.Stranger);
                    Enter(talking);
                    for (float t = 0f; t < 3f && !fighting; t += Time.deltaTime) yield return null;
                    if (fighting) yield break;
                    visitor = Visitor(out guest);
                    if (visitor != null && !guest) Wake(visitor);
                    else Enter(seated);
                }
                yield return null;
            }
        }

        bool Unmet(PlayerAgent player) => !greeted.TryGetValue(player.OwnerClientId, out float at) || Time.time - at > 45f;

        PlayerAgent Visitor(out bool guest)
        {
            guest = true;
            PlayerAgent found = null;
            Vector3 eye = transform.position + Vector3.up * 1.35f;
            foreach (PlayerAgent player in Game.players)
            {
                if (player == null || !player.IsSpawned || !player.isAlive || IsSheltered(player)) continue;
                Vector3 offset = player.transform.position - transform.position;
                if (Mathf.Abs(offset.y) > storey || Flat(offset).magnitude > roomReach) continue;
                if (Physics.Linecast(eye, player.eyePosition, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                bool friend = MafiaRules.Disguised(player);
                if (found != null && (friend || !guest)) continue;
                found = player;
                guest = friend;
            }
            return found;
        }

        public void Wake(PlayerAgent culprit)
        {
            if (fighting || !enemy.isAlive) return;
            fighting = true;
            prey = culprit;
            int crowd = 0;
            foreach (PlayerAgent player in Game.players) if (player != null && player.isAlive && Planar(player.transform.position, transform.position) < 60f) crowd++;
            float wanted = 1f + 0.4f * Mathf.Clamp(crowd - 1, 0, 3);
            float share = enemy.health01;
            enemy.healthMax.Value *= wanted / healthScale;
            enemy.health.Value = enemy.healthMax.Value * share;
            healthScale = wanted;
            Restart(FlipTable());
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            PlayerAgent culprit = info.fromPlayer ? Game.FindPlayer(info.attackerClientId) : null;
            if (culprit != null) MafiaRules.ServerBlow(culprit);
            if (!fighting)
            {
                struck = true;
                PlayerAgent near = culprit != null ? culprit : NearestPlayer(transform.position, 40f);
                if (near != null) Wake(near);
            }
            if (shielded) amount *= 0.3f;
            else if (phase.Value == tired || phase.Value == reloading) amount *= 1.25f;
            float floor = stage.Value == 1 ? secondStage : stage.Value == 2 ? thirdStage : 0f;
            if (floor <= 0f) return amount;
            float left = enemy.health.Value - enemy.healthMax.Value * floor;
            if (amount < left) return amount;
            stage.Value++;
            if (phase.Value > talking) Restart(stage.Value == 2 ? BeginSecond() : BeginThird());
            return Mathf.Max(1f, left);
        }

        public override void ServerDied(DamageInfo info)
        {
            script.Clear();
            Dismiss();
            hold.Value = 0;
            Say(DomTalk.Death);
            if (Game.bosses != null) Game.bosses.ServerDomFell(this, info);
        }

        public override void ServerStruck(PlayerAgent victim, Vector3 direction) { }

        PlayerAgent PickPrey()
        {
            PlayerAgent best = null;
            float score = float.MaxValue;
            Vector3 position = transform.position;
            foreach (PlayerAgent player in Game.players)
            {
                if (player == null || !player.IsSpawned || !player.isAlive || IsSheltered(player)) continue;
                Vector3 offset = player.transform.position - position;
                float value = offset.magnitude + Mathf.Abs(offset.y) * 2f + (Sees(player) ? 0f : 9f) + (player.OwnerClientId == lastPrey ? 5f : 0f) + Random.Range(0f, 3f);
                if (value >= score || offset.magnitude > giveUpRange) continue;
                score = value;
                best = player;
            }
            if (best != null) lastPrey = best.OwnerClientId;
            return best;
        }

        bool Alive(PlayerAgent player) => player != null && player.IsSpawned && player.isAlive && !IsSheltered(player);

        bool Sees(PlayerAgent player) => Alive(player) && Clear(transform.position + Vector3.up * 1.45f, Chest(player));

        static bool Clear(Vector3 from, Vector3 to) => !Physics.Linecast(from, to, Layers.groundMask, QueryTriggerInteraction.Ignore);

        static Vector3 Chest(PlayerAgent player)
        {
            byte flags = player.motor != null ? player.motor.moveFlags.Value : (byte)0;
            float tall = (flags & PlayerMotor.flagProne) != 0 ? 0.3f : (flags & (PlayerMotor.flagCrouching | PlayerMotor.flagSliding)) != 0 ? 0.7f : 1.15f;
            return player.transform.position + Vector3.up * tall;
        }

        Vector3 Toward(Vector3 point)
        {
            Vector3 way = Flat(point - transform.position);
            return way.sqrMagnitude > 0.001f ? way.normalized : enemy.facing;
        }

        bool SpotAround(Vector3 center, float near, float far, PlayerAgent view, out Vector3 found)
        {
            found = center;
            EnemyNav nav = Game.enemies != null ? Game.enemies.nav : null;
            if (nav == null) return false;
            float best = float.MinValue;
            for (int i = 0; i < 14; i++)
            {
                Vector3 way = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward;
                Vector3 point = center + way * Random.Range(near, far);
                if (!nav.Sample(point, 1.2f, enemy.bodySize, out Vector3 floor) || Mathf.Abs(floor.y - center.y) > 1.1f) continue;
                Vector3 chest = floor + Vector3.up * 1f;
                if (Physics.CheckSphere(chest, 0.42f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                if (!Clear(center + Vector3.up * 1f, chest)) continue;
                float value = Random.Range(0f, 2f);
                if (view != null)
                {
                    float gap = Planar(floor, view.transform.position);
                    value -= Mathf.Abs(gap - 6.5f);
                    if (!Clear(floor + Vector3.up * 1.4f, Chest(view))) value -= 6f;
                    if (gap < 2.5f) value -= 5f;
                }
                if (value <= best) continue;
                best = value;
                found = floor;
            }
            return best > float.MinValue;
        }

        void Say(DomTalk talk)
        {
            if (!IsServer || !IsSpawned) return;
            SayRpc(talk, (byte)Random.Range(0, DomLines.Count(talk)));
        }
    }
}
