using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public abstract partial class Vehicle
    {
        public const float smokeBelow = 0.35f;
        public const float fireBelow = 0.15f;
        public const float burnSeconds = 14f;
        public const float wreckSeconds = 600f;
        const float sunkSeconds = 60f;
        const float staleSmoke = 90f;
        const float creditSeconds = 25f;

        public float maxHealth = 600f;
        public float tankLiters = 40f;
        public float tankSeconds = 720f;
        public Vector2 freshHealth = new Vector2(0.5f, 1f);
        public Vector2 freshFuel = new Vector2(0.2f, 0.65f);
        public float blastRadius = 5.5f;
        public float blastDamage = 110f;
        public float blastStructure = 160f;

        public NetworkVariable<float> health = new NetworkVariable<float>(600f);
        public NetworkVariable<float> fuel = new NetworkVariable<float>(20f);

        DamageInfo lastBlow;
        float lastBlowTime = -100f;
        double wreckUntil;
        float fuelDebt;
        float drownTimer;
        float sunkTime;
        bool lowFuelTold;
        bool fireTold;

        public float health01 => Mathf.Clamp01(health.Value / Mathf.Max(1f, maxHealth));
        public float fuel01 => Mathf.Clamp01(fuel.Value / Mathf.Max(1f, tankLiters));
        public bool isWreck => IsSpawned && health.Value <= 0f;
        public bool isRunnable => IsSpawned && health.Value > 0f;
        public bool isBurning => burns && isRunnable && health01 < fireBelow;
        protected virtual bool burns => true;
        protected virtual bool sinks => true;
        public bool isAlive => isRunnable;

        void SpawnDamage()
        {
            health.OnValueChanged += OnHealthChanged;
            if (!isWreck) return;
            wreckShown = Time.time - staleSmoke;
            ShowWreck();
        }

        void DespawnDamage()
        {
            health.OnValueChanged -= OnHealthChanged;
        }

        void OnHealthChanged(float previous, float next)
        {
            if (previous > 0f && next <= 0f) ShowWreck();
        }

        void ServerTick(float step)
        {
            if (isWreck)
            {
                if (wreckUntil > 0d && Time.timeAsDouble > wreckUntil) NetworkObject.Despawn(true);
                return;
            }
            if (isBurning)
            {
                health.Value = Mathf.Max(0f, health.Value - maxHealth * fireBelow / burnSeconds * step);
                if (!fireTold)
                {
                    fireTold = true;
                    TellOccupants("O motor pegou fogo! Saia daí, vai explodir!", UiTheme.bad);
                }
                if (health.Value <= 0f)
                {
                    Blow();
                    return;
                }
            }
            else fireTold = false;
            DrainFuel(step);
            RunOver();
            TickLockGroup(step);
            CheckDrowning(step);
            CheckSunk(step);
        }

        void DrainFuel(float step)
        {
            if (!isDriven || !engineOn || fuel.Value <= 0f || tankSeconds <= 0f) return;
            fuelDebt += tankLiters / tankSeconds * step * Mathf.Lerp(0.3f, 1.15f, Mathf.Abs(motion.Value.power01));
            if (fuelDebt < 0.05f) return;
            fuel.Value = Mathf.Max(0f, fuel.Value - fuelDebt);
            fuelDebt = 0f;
            if (fuel.Value <= 0f) TellDriver("Acabou a gasolina. Procure um posto ou use um galão.", UiTheme.bad);
            else if (fuel01 < 0.15f && !lowFuelTold) TellDriver("Tanque na reserva.", UiTheme.accent);
            lowFuelTold = fuel01 < 0.15f;
        }

        void CheckDrowning(float step)
        {
            drownTimer += step;
            if (drownTimer < 0.5f) return;
            drownTimer = 0f;
            if (Game.terrain == null) return;
            for (int i = 0; i < seats.Length; i++)
            {
                PlayerAgent occupant = seats[i].occupant;
                if (occupant == null || occupant.seat == null || occupant.seat.EyePoint().y > Game.terrain.seaLevel - 0.2f) continue;
                occupant.seat.ServerLeave(CurrentPose());
            }
        }

        void CheckSunk(float step)
        {
            bool under = sinks && Game.terrain != null && !hasPassengers && center.y + shape.extents.y * 0.7f < Game.terrain.seaLevel;
            sunkTime = under ? sunkTime + step : 0f;
            if (sunkTime < sunkSeconds) return;
            if (trunk != null) trunk.ServerSpill();
            if (VehicleSystem.instance != null) VehicleSystem.instance.ServerDestroyed(this);
            NetworkObject.Despawn(true);
        }

        public virtual void ApplyDamage(DamageInfo info)
        {
            if (!IsServer || !isRunnable || info.amount <= 0f || float.IsNaN(info.amount)) return;
            float amount = info.amount * Toughness(info.source) * ArmorScale(info);
            if (amount <= 0f) return;
            if (info.fromPlayer)
            {
                lastBlow = info;
                lastBlowTime = Time.time;
            }
            health.Value = Mathf.Max(0f, health.Value - amount);
            if (health.Value <= 0f) Blow();
        }

        static float Toughness(DamageSource source)
        {
            switch (source)
            {
                case DamageSource.Bullet: return 0.6f;
                case DamageSource.Melee: return 0.45f;
                case DamageSource.Explosion: return 1.7f;
                case DamageSource.Fire: return 0.5f;
                case DamageSource.Hunger:
                case DamageSource.Thirst:
                case DamageSource.Poison:
                case DamageSource.Frost:
                case DamageSource.Drown:
                case DamageSource.Radiation: return 0f;
                default: return 1f;
            }
        }

        protected void Credit(DamageInfo info)
        {
            lastBlow = info;
            lastBlowTime = Time.time;
        }

        protected void ServerWear(float amount)
        {
            if (!IsServer || !isRunnable || amount <= 0f) return;
            health.Value = Mathf.Max(0f, health.Value - amount);
            if (health.Value <= 0f) Blow();
        }

        internal virtual void ServerMend()
        {
        }

        public void ServerRepair(float amount)
        {
            if (!IsServer || !isRunnable || amount <= 0f) return;
            ServerMend();
            health.Value = Mathf.Min(maxHealth, health.Value + amount);
        }

        public void ServerFill(float liters)
        {
            if (!IsServer || !isRunnable || liters <= 0f) return;
            fuel.Value = Mathf.Min(tankLiters, fuel.Value + liters);
        }

        void Blow()
        {
            if (wreckUntil > 0d) return;
            wreckUntil = Time.timeAsDouble + wreckSeconds;
            health.Value = 0f;
            lights.Value = false;
            Vector3 heart = center;
            DamageInfo template = Time.time - lastBlowTime < creditSeconds ? lastBlow : new DamageInfo(0f, heart, Vector3.up, DamageSource.Explosion);
            template.source = DamageSource.Explosion;
            template.critical = false;
            template.point = heart;
            VehiclePose pose = CurrentPose();
            if (crashed) KillOccupants(template);
            locked.Value = false;
            if (burns) DamageSystem.Explode(heart, blastRadius, blastDamage, blastStructure, template);
            for (int i = 0; i < seats.Length; i++)
            {
                PlayerAgent occupant = seats[i].occupant;
                if (occupant != null && occupant.seat != null) occupant.seat.ServerLeave(pose);
            }
            if (!IsOwner) NetworkObject.RemoveOwnership();
            Wake();
            if (burns) body.AddForce(Vector3.up * 5.5f + Random.insideUnitSphere * 1.2f, ForceMode.VelocityChange);
            if (burns) body.AddTorque(Random.insideUnitSphere * 2.2f, ForceMode.VelocityChange);
            if (trunk != null) trunk.ServerSpill();
            if (burns) FireSystem.ServerBlaze(transform.position, 2.6f, 14f);
            if (VehicleSystem.instance != null) VehicleSystem.instance.ServerDestroyed(this);
        }

        protected void TellDriver(string text, Color color)
        {
            if (driver != null) Tell(driver, text, color);
        }

        protected void TellOccupants(string text, Color color)
        {
            for (int i = 0; i < seats.Length; i++)
            {
                if (seats[i].occupant != null) Tell(seats[i].occupant, text, color);
            }
        }

        protected static void Tell(PlayerAgent player, string text, Color color)
        {
            if (Game.chat != null) Game.chat.ServerNotify(player.OwnerClientId, text, color);
        }

        public void ServerSetup(float startHealth, float startFuel)
        {
            if (!IsServer) return;
            health.Value = Mathf.Clamp(startHealth, 1f, maxHealth);
            fuel.Value = Mathf.Clamp(startFuel, 0f, tankLiters);
        }

        public virtual Vector3 SavePosition() => isTowed || whirlAge > 0f ? Dropped() : transform.position;

        public virtual Quaternion SaveRotation() => isTowed || whirlAge > 0f ? Quaternion.Euler(0f, transform.eulerAngles.y, 0f) : transform.rotation;
    }
}
