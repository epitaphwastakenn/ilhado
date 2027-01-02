using UnityEngine;

namespace Ilhado
{
    public abstract partial class Vehicle
    {
        public VehicleArmament armament;
        public float armor;
        public bool enclosed;

        public virtual bool canSwitchSeats => armament != null && seats.Length > 1;

        protected virtual bool lacksPilot => false;

        protected virtual bool crewRotates => false;

        public virtual bool ConfirmSwitch(int seat) => true;

        public virtual SfxId startSound => SfxId.EngineStart;

        public virtual SfxId stopSound => SfxId.EngineStop;

        public virtual SfxId hornSound => SfxId.HornLoop;

        public virtual string fuelTitle => "Gasolina";

        public virtual string bodyTitle => "Lataria";

        public virtual float fuelShown => fuel01;

        public virtual float fuelAlarm => 0.15f;

        public virtual string WeaponBlock(int station) => null;

        public virtual bool InRange(int station, Vector3 point) => true;

        public virtual Vector3 AimedPoint(int station) => Vector3.zero;

        public virtual bool TakesTrigger(int station) => false;

        public virtual bool FreeTurret(int turret) => true;

        public virtual void StowTurret(int turret, ref float yaw, ref float pitch)
        {
        }

        public virtual void OnServerFired(int station)
        {
        }

        public virtual void OnShown(int station, Vector3 muzzle, Vector3 direction)
        {
        }

        public void Jolt(float amount) => Rattle(amount);

        internal void WarnMissile() => TellOccupants("Míssil vindo! Fuja!", UiTheme.bad);

        float ArmorScale(DamageInfo info)
        {
            if (armor <= 0f) return 1f;
            bool heavy = info.fromPlayer && Game.items != null && VehicleArmament.IsAmmo(Game.items.Get(info.weaponItem));
            switch (info.source)
            {
                case DamageSource.Bullet: return heavy ? Mathf.Lerp(1.6f, 1f, armor) : Mathf.Lerp(1f, 0.06f, armor);
                case DamageSource.Melee: return Mathf.Lerp(1f, 0.05f, armor);
                case DamageSource.Fire: return Mathf.Lerp(1f, 0.15f, armor);
                case DamageSource.Boss: return Mathf.Lerp(1f, 0.55f, armor);
                case DamageSource.Explosion: return Mathf.Lerp(1f, 0.85f, armor);
                default: return Mathf.Lerp(1f, 0.6f, armor);
            }
        }

        public bool ShowsCrew(PlayerAgent viewer)
        {
            if (!enclosed) return true;
            if (viewer == null || viewer.seat == null || !viewer.seat.isSeated || viewer.seat.vehicle != this || viewer.cameraRig == null || viewer.cameraRig.isThirdPerson) return false;
            return !GunnerOf(viewer.seat.index);
        }

        protected bool GunnerOf(int seat)
        {
            VehicleTurret turret = armament != null ? armament.TurretOf(seat) : null;
            return turret != null && turret.yaw != null && turret.sight != null;
        }

        bool Shelters(DamageInfo info)
        {
            if (!enclosed || !IsServer || !isRunnable) return false;
            switch (info.source)
            {
                case DamageSource.Bullet:
                case DamageSource.Melee:
                case DamageSource.Explosion:
                case DamageSource.Fire:
                case DamageSource.Boss:
                case DamageSource.Lightning:
                case DamageSource.Frost: return true;
                default: return false;
            }
        }

        public int NextSeat(int from)
        {
            if (lacksPilot && from != 0) return 0;
            bool crew = from == 0 || crewRotates || armament != null && armament.Mans(from);
            for (int i = 1; i <= seats.Length; i++)
            {
                int next = crew ? (from + i) % seats.Length : i - 1;
                bool post = next == 0 || crewRotates || armament != null && armament.Mans(next);
                if (next != from && post && seats[next].isFree) return next;
            }
            for (int i = 1; i < seats.Length; i++)
            {
                int next = (from + i) % seats.Length;
                if (seats[next].isFree) return next;
            }
            return -1;
        }

        public virtual float SightLift(int seat) => 0f;

        public virtual string SeatHints(int seat)
        {
            string hints = seat > 0 && seat < seats.Length && !seats[seat].armed ? Key(GameButton.Interact) + " sair   " + Key(GameButton.Perspective) + " câmera" : ControlHints(seat == 0);
            if (armament == null || !armament.Mans(seat)) return canSwitchSeats ? Key(GameButton.Rotate) + " trocar de lugar   " + hints : hints;
            string fire = Tag(GameInput.FireLabel()) + " atirar   " + Tag(GameInput.AimLabel()) + " mira   " + ReloadHint(seat);
            string swap = canSwitchSeats ? Key(GameButton.Rotate) + " trocar de lugar   " : string.Empty;
            string leave = Key(GameButton.Interact) + " sair   " + Key(GameButton.Perspective) + " câmera";
            return seat == 0 ? fire + DriveHints() + swap + leave + LampHint() : fire + swap + leave;
        }
    }
}
