using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class FishingRod
    {
        public const float tipHeight = 1.91f;
        public const float bendFrom = 0.5f;
        public const float handleRadius = 0.0185f;
        const float checkStep = 0.12f;
        const float pullStep = 0.16f;
        const float castGap = 0.7f;
        const float swingLead = 0.22f;

        public static readonly Vector3 grip = new Vector3(0f, 0.12f, 0f);

        static string text;
        static string refused;
        static bool found;
        static Vector3 spot;
        static int frame = -10;
        static float nextCheck;
        static float nextPull;
        static float nextClick;
        static float castAt = -10f;
        static float hookAt = -10f;
        static bool sent;
        static double sentEnd = -1d;
        static bool thrown;
        static bool needsRelease;

        public static FishFight fight { get; private set; }
        public static bool pulling { get; private set; }
        public static ItemDefinition hooked { get; private set; }
        public static string prompt => frame >= Time.frameCount - 1 ? text : null;
        public static bool isActive => frame >= Time.frameCount - 1;
        public static float castAge => Time.time - castAt;
        public static float hookAge => Time.time - hookAt;

        public static bool Holds(ItemDefinition item) => item != null && item.id == FishBook.rodId;

        public static void Tick(PlayerAgent player, float dt, bool blocked)
        {
            FishingSystem system = FishingSystem.instance;
            if (system == null || player == null) return;
            frame = Time.frameCount;
            if (system.TryLine(player.OwnerClientId, out FishingLineState state))
            {
                sent = false;
                Work(system, player, state, dt, blocked);
                return;
            }
            Forget();
            if (sent && castAge > 1.6f) sent = false;
            if (sent)
            {
                text = null;
                if (!thrown && castAge >= swingLead)
                {
                    thrown = true;
                    system.CastRpc(spot);
                }
                return;
            }
            if (Time.time >= nextCheck || Time.time < nextCheck - checkStep)
            {
                nextCheck = Time.time + checkStep;
                found = FishingSpots.Find(player, out spot, out refused);
            }
            text = !found ? null : refused ?? "[" + GameInput.FireLabel() + "] Lançar a linha";
            if (blocked || castAge < castGap || Time.time < nextClick || !GameInput.firePressed) return;
            if (!found || refused != null)
            {
                Sfx.Play(SfxId.UiError, 0.6f);
                if (!found) GameEvents.Notify("Vire para a água, com fundo de pelo menos um metro.", UiTheme.bad);
                nextClick = Time.time + 0.4f;
                return;
            }
            sent = true;
            thrown = false;
            castAt = Time.time;
            nextCheck = 0f;
            Sfx.Play(SfxId.Whoosh, 0.55f, 1.3f);
        }

        static void Work(FishingSystem system, PlayerAgent player, in FishingLineState state, float dt, bool blocked)
        {
            if (state.phase != FishPhase.Fight)
            {
                fight = null;
                text = state.phase == FishPhase.Bite ? "[" + GameInput.FireLabel() + "] FISGAR!" : state.phase == FishPhase.Flying ? null : "[" + GameInput.FireLabel() + "] Recolher a linha";
                if (blocked || state.phase == FishPhase.Flying || Time.time < nextClick || !GameInput.firePressed) return;
                nextClick = Time.time + 0.5f;
                hookAt = Time.time;
                needsRelease = true;
                Sfx.Play(state.phase == FishPhase.Bite ? SfxId.Whoosh : SfxId.ReelClick, 0.5f, state.phase == FishPhase.Bite ? 1.7f : 0.8f);
                system.ClickRpc();
                return;
            }
            text = null;
            FishKind kind = FishBook.all[Mathf.Min(state.kind, FishBook.all.Length - 1)];
            if (fight == null)
            {
                fight = new FishFight(kind.power, state.gap, Time.frameCount * 7919 + state.kind);
                nextPull = 0f;
                hooked = Game.items.Get(Game.items.IndexOf(kind.id));
            }
            if (!GameInput.fireHeld) needsRelease = false;
            pulling = !blocked && GameInput.fireHeld && !needsRelease;
            FightEnd end = fight.Step(dt, pulling);
            if (Time.time >= nextPull || end != FightEnd.None)
            {
                nextPull = Time.time + pullStep;
                system.PullRpc(fight.gap, (byte)Mathf.RoundToInt(fight.tension * 255f));
            }
            if (end == FightEnd.None || sentEnd == state.since) return;
            sentEnd = state.since;
            if (end == FightEnd.Landed) system.LandRpc();
            else
            {
                Sfx.Play(end == FightEnd.Snapped ? SfxId.WireSnag : SfxId.WaterExit, 0.8f, end == FightEnd.Snapped ? 1.6f : 1.1f);
                system.LoseRpc(end == FightEnd.Snapped);
            }
        }

        static void Forget()
        {
            if (fight != null) nextClick = Time.time + 0.6f;
            fight = null;
            pulling = false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            text = null;
            refused = null;
            found = false;
            frame = -10;
            nextCheck = 0f;
            nextPull = 0f;
            nextClick = 0f;
            castAt = -10f;
            hookAt = -10f;
            sent = false;
            thrown = false;
            needsRelease = false;
            sentEnd = -1d;
            fight = null;
            pulling = false;
            hooked = null;
        }
    }
}
