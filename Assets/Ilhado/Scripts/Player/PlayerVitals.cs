using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class PlayerVitals : NetworkBehaviour, IDamageable
    {
        static readonly List<Enemy> noEnemies = new List<Enemy>();
        static bool reflecting;

        public float baseMaxHealth = 100f;
        public float maxFood = 100f;
        public float maxWater = 100f;
        public float baseMaxStamina = 100f;
        public float foodDrainSeconds = 2400f;
        public float waterDrainSeconds = 1500f;
        public float regenPerSecond = 0.25f;
        public float regenThreshold = 0.6f;
        public float regenDelay = 10f;
        public float bonusRegenThreshold = 0.4f;
        public float bonusRegenDelay = 3f;
        public float starveDamagePerSecond = 1f;
        public float spawnProtection = 5f;
        public float staminaRegenPerSecond = 16f;
        public float staminaRegenDelay = 0.9f;
        public float brokenLegSeconds = 30f;
        public float minimumDamageMultiplier = 0.25f;
        public float thornsRange = 4f;

        public NetworkVariable<float> health = new NetworkVariable<float>(100f);
        public NetworkVariable<float> food = new NetworkVariable<float>(100f);
        public NetworkVariable<float> water = new NetworkVariable<float>(100f);
        public NetworkVariable<float> stamina = new NetworkVariable<float>(100f, NetworkVariableReadPermission.Owner, NetworkVariableWritePermission.Owner);
        public NetworkVariable<bool> alive = new NetworkVariable<bool>(true);
        public NetworkVariable<float> maxHealthValue = new NetworkVariable<float>(100f);
        public NetworkVariable<double> brokenLegUntil = new NetworkVariable<double>(0.0);

        public bool godMode { get; set; }
        public bool isAlive => alive.Value;
        public float maxHealth => IsServer ? ComputeMaxHealth() : Mathf.Max(1f, maxHealthValue.Value);
        public float armorCap => (1f - minimumDamageMultiplier) * 100f;
        public float armorTotal => agent != null && agent.stats != null ? Mathf.Max(0f, agent.stats.armor) : 0f;
        public float shownArmor => Mathf.Min(armorTotal, armorCap);
        public float maxStamina => baseMaxStamina * (agent != null && agent.stats != null ? Mathf.Max(0.2f, agent.stats.Multiplier(StatId.StaminaPercent)) : 1f);
        public float currentStamina => IsSpawned && IsOwner ? localStamina : stamina.Value;
        public float health01 => Mathf.Clamp01(health.Value / Mathf.Max(1f, maxHealth));
        public float food01 => Mathf.Clamp01(food.Value / Mathf.Max(1f, maxFood));
        public float water01 => Mathf.Clamp01(water.Value / Mathf.Max(1f, maxWater));
        public float stamina01 => Mathf.Clamp01(currentStamina / Mathf.Max(1f, maxStamina));
        public float brokenLegRemaining => IsSpawned && NetworkManager != null ? Mathf.Max(0f, (float)(brokenLegUntil.Value - NetworkManager.ServerTime.Time)) : 0f;
        public bool isLegBroken => brokenLegUntil.Value > 0.0 && alive.Value && brokenLegRemaining > 0f;
        public bool isProtected => IsServer && (away || Time.timeAsDouble < protectedUntil);
        public float lastDamageTime { get; private set; } = -100f;
        public float deathTime { get; private set; } = -100f;

        PlayerAgent agent;
        float localStamina = 100f;
        float lastStaminaUse = -100f;
        double protectedUntil;
        float foodDebt;
        float waterDebt;
        float regenCredit;
        float starveDebt;
        float poisonDebt;
        float poisonDps;
        float poisonUntil;
        float lastRespawnRequest = -100f;
        bool dying;

        void Awake()
        {
            agent = GetComponent<PlayerAgent>();
        }

        public override void OnNetworkSpawn()
        {
            alive.OnValueChanged += OnAliveChanged;
            brokenLegUntil.OnValueChanged += OnLegChanged;
            if (IsServer)
            {
                float max = ComputeMaxHealth();
                maxHealthValue.Value = max;
                if (alive.Value) health.Value = Mathf.Min(Mathf.Max(health.Value, 1f), max);
                protectedUntil = Time.timeAsDouble + spawnProtection;
            }
            if (IsOwner) localStamina = Mathf.Clamp(stamina.Value, 0f, maxStamina);
        }

        public override void OnNetworkDespawn()
        {
            alive.OnValueChanged -= OnAliveChanged;
            brokenLegUntil.OnValueChanged -= OnLegChanged;
        }

        void Update()
        {
            if (!IsSpawned) return;
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            if (IsOwner) UpdateStamina(dt);
            if (IsServer) UpdateServer(dt);
        }

        public bool OwnerSpendStamina(float amount)
        {
            if (!IsOwner || amount <= 0f) return false;
            bool enough = localStamina >= amount;
            localStamina = Mathf.Max(0f, localStamina - amount);
            lastStaminaUse = Time.time;
            SyncStamina(false);
            return enough;
        }

        public void OwnerRestoreStamina(float amount)
        {
            if (!IsOwner || amount <= 0f) return;
            localStamina = Mathf.Min(maxStamina, localStamina + amount);
            SyncStamina(true);
        }

        internal void ServerReflect(DamageInfo info, float amount) => Thorns(info, amount);

        public void OwnerDrainStamina(float amount)
        {
            if (!IsOwner || amount <= 0f) return;
            localStamina = Mathf.Max(0f, localStamina - amount);
            lastStaminaUse = Time.time;
        }

        public void ApplyDamage(DamageInfo info)
        {
            if (!IsServer || !IsSpawned || !alive.Value) return;
            bool debug = info.source == DamageSource.Debug;
            if (!debug && (godMode || away)) return;
            if (!debug && agent != null && !agent.isIdentified) return;
            if (!debug && isProtected && IsAttack(info.source)) return;
            if (float.IsNaN(info.amount) || float.IsInfinity(info.amount) || info.amount <= 0f) return;
            float amount = info.amount;
            if (!debug && !info.piercing && IsArmored(info.source) && agent != null && agent.stats != null) amount *= Mathf.Max(minimumDamageMultiplier, agent.stats.Reduction(StatId.DamageReductionPercent, minimumDamageMultiplier));
            if (!debug && agent != null && agent.seat != null && agent.seat.isSeated) amount = agent.seat.vehicle.ShieldOccupant(info, amount);
            if (!debug && agent != null && agent.weapon != null) amount = WeaponController.ServerWard(agent, info, agent.weapon.ServerGuard(info, amount));
            if (amount <= 0f || !alive.Value) return;
            float pierced = AbsorbHollow(info, amount);
            health.Value = Mathf.Max(0f, health.Value - AbsorbDamage(pierced));
            lastDamageTime = Time.time;
            regenCredit = 0f;
            info.amount = amount;
            if (info.source == DamageSource.Frost) ApplySlow(30f, 2f);
            if (pierced > 0f) DamagedRpc(info);
            if (health.Value <= 0f)
            {
                Die(info);
                return;
            }
            Thorns(info, amount);
        }

        public void ServerEat(float food, float water, float health, float stamina)
        {
            if (!IsServer || !alive.Value) return;
            if (food != 0f) this.food.Value = Mathf.Clamp(this.food.Value + food, 0f, maxFood);
            if (water != 0f) this.water.Value = Mathf.Clamp(this.water.Value + water, 0f, maxWater);
            if (health > 0f) ServerHeal(health);
            else if (health < 0f) this.health.Value = Mathf.Max(1f, this.health.Value + health);
            if (stamina != 0f) AddStaminaRpc(stamina);
        }

        public void ServerHeal(float amount)
        {
            if (!IsServer || !alive.Value || amount <= 0f || float.IsNaN(amount)) return;
            health.Value = Mathf.Min(ComputeMaxHealth(), health.Value + amount);
        }

        public void ServerConsume(ItemDefinition item)
        {
            if (!IsServer || !alive.Value || item == null) return;
            bool medical = item.category == ItemCategory.Medical;
            ServerEat(item.food, item.water, medical ? item.health * 0.01f * ComputeMaxHealth() : item.health, item.stamina);
            if (medical && item.health >= 100f) ServerHealLeg();
            ServerRelieve(item.temporaryHealth, item.numbSeconds);
            ServerMeal(item.mealEffect, item.mealSeconds);
        }

        public void ServerBreakLeg(float seconds)
        {
            if (!IsServer || !alive.Value || away || float.IsNaN(seconds) || seconds <= 0.1f) return;
            double until = NetworkManager.ServerTime.Time + Mathf.Min(seconds, brokenLegSeconds);
            if (until > brokenLegUntil.Value) brokenLegUntil.Value = until;
        }

        public void ServerHealLeg()
        {
            if (IsServer && brokenLegUntil.Value > 0.0) brokenLegUntil.Value = 0.0;
        }

        void OnLegChanged(double previous, double current)
        {
            if (!IsOwner) return;
            if (current > previous && brokenLegRemaining > 0f)
            {
                Sfx.Play(SfxId.BoneBreak, 0.9f);
                GameEvents.Notify("Você quebrou a perna! Um kit médico conserta; analgésico só segura a dor.", UiTheme.bad);
            }
            else if (current <= 0.0 && previous > NetworkManager.ServerTime.Time && alive.Value)
            {
                GameEvents.Notify("Perna curada.", UiTheme.good);
            }
        }

        public void ServerReviveFull()
        {
            if (!IsServer) return;
            brokenLegUntil.Value = 0.0;
            float max = ComputeMaxHealth();
            maxHealthValue.Value = max;
            health.Value = max;
            food.Value = maxFood;
            water.Value = maxWater;
            poisonDps = 0f;
            poisonUntil = 0f;
            foodDebt = 0f;
            waterDebt = 0f;
            regenCredit = 0f;
            starveDebt = 0f;
            poisonDebt = 0f;
            lastDamageTime = -100f;
            ClearDose();
            ClearRelief();
            ClearMeal();
            protectedUntil = Time.timeAsDouble + spawnProtection;
            alive.Value = true;
            AddStaminaRpc(10000f);
        }

        public void ServerShield(float seconds)
        {
            if (IsServer) protectedUntil = System.Math.Max(protectedUntil, Time.timeAsDouble + seconds);
        }

        public void ServerKill(DamageInfo info)
        {
            if (!IsServer || !alive.Value) return;
            health.Value = 0f;
            Die(info);
        }

        public void ApplySlow(float percent, float seconds)
        {
            if (agent != null && agent.motor != null) agent.motor.ApplySlow(percent, seconds);
        }

        public void ApplyFrost(float percent, float seconds) => ApplySlow(percent, seconds);

        public void ApplyPoison(float dps, float seconds)
        {
            if (!IsServer || !alive.Value || away || dps <= 0f || seconds <= 0f) return;
            poisonDps = Mathf.Max(poisonDps, dps);
            poisonUntil = Mathf.Max(poisonUntil, Time.time + Mathf.Min(seconds, 30f));
        }

        public bool CanRequestRespawn()
        {
            if (Time.time - lastRespawnRequest < 0.5f) return false;
            lastRespawnRequest = Time.time;
            return true;
        }

        float VoicePitch() => agent != null ? agent.profile.Value.voicePitch : 1f;

        [Rpc(SendTo.Owner)]
        void DamagedRpc(DamageInfo info)
        {
            GameEvents.RaiseLocalDamaged(info);
            Sfx.Play(SfxId.PlayerHurt, Mathf.Clamp(0.55f + info.amount * 0.02f, 0.55f, 1f), Random.Range(0.94f, 1.06f) * VoicePitch());
            if (agent != null && agent.cameraRig != null) agent.cameraRig.AddShake(Mathf.Clamp(0.2f + info.amount * 0.015f, 0.2f, 0.65f));
        }

        [Rpc(SendTo.Owner)]
        void DiedRpc(FixedString64Bytes killer)
        {
            Sfx.Play(SfxId.PlayerDeath, 1f, VoicePitch());
            if (agent != null && agent.cameraRig != null) agent.cameraRig.AddShake(0.8f);
            GameEvents.RaiseLocalDied(killer.ToString());
        }

        [Rpc(SendTo.Owner)]
        void AddStaminaRpc(float amount)
        {
            if (float.IsNaN(amount)) return;
            localStamina = Mathf.Clamp(localStamina + amount, 0f, maxStamina);
            SyncStamina(true);
        }

        void OnAliveChanged(bool previous, bool current)
        {
            if (IsOwner && !previous && current)
            {
                localStamina = maxStamina;
                SyncStamina(true);
                GameEvents.RaiseLocalRespawned();
            }
            if (IsServer && previous && !current && !dying)
            {
                deathTime = Time.time;
                health.Value = 0f;
                DiedRpc(default);
            }
        }

        void UpdateStamina(float dt)
        {
            float max = maxStamina;
            if (localStamina > max) localStamina = max;
            if (alive.Value && localStamina < max && Time.time - lastStaminaUse > staminaRegenDelay) localStamina = Mathf.Min(max, localStamina + staminaRegenPerSecond * (meal == MealEffect.Vigor ? Meals.vigorRegen : 1f) * dt);
            SyncStamina(false);
        }

        void SyncStamina(bool force)
        {
            if (!IsSpawned || !IsOwner) return;
            float current = stamina.Value;
            float max = maxStamina;
            bool changed = Mathf.Abs(current - localStamina) >= 0.5f || (localStamina >= max && current < max) || (localStamina <= 0f && current > 0f);
            if (force || changed) stamina.Value = localStamina;
        }

        void UpdateServer(float dt)
        {
            float max = ComputeMaxHealth();
            if (!Mathf.Approximately(maxHealthValue.Value, max)) maxHealthValue.Value = max;
            if (!alive.Value) return;
            if (health.Value > max) health.Value = max;
            if (TickAway()) return;
            FadeRelief(dt);
            TickHollow();
            if (godMode) return;
            PlayerStats stats = agent != null ? agent.stats : null;
            float hungerScale = stats != null ? stats.Reduction(StatId.HungerReductionPercent, 0.2f) : 1f;
            float thirstScale = stats != null ? stats.Reduction(StatId.ThirstReductionPercent, 0.2f) : 1f;
            foodDebt += maxFood / Mathf.Max(1f, foodDrainSeconds) * hungerScale * ColdHunger() * dt;
            waterDebt += maxWater / Mathf.Max(1f, waterDrainSeconds) * thirstScale * HeatThirst() * dt;
            if (foodDebt >= 0.25f)
            {
                food.Value = Mathf.Max(0f, food.Value - foodDebt);
                foodDebt = 0f;
            }
            if (waterDebt >= 0.25f)
            {
                water.Value = Mathf.Max(0f, water.Value - waterDebt);
                waterDebt = 0f;
            }
            bool starving = food.Value <= 0f;
            bool parched = water.Value <= 0f;
            if (starving || parched)
            {
                starveDebt += starveDamagePerSecond * ((starving ? 1f : 0f) + (parched ? 1f : 0f)) * dt;
                if (starveDebt >= 1f)
                {
                    float amount = Mathf.Floor(starveDebt);
                    starveDebt -= amount;
                    ApplyDamage(new DamageInfo(amount, transform.position, Vector3.zero, starving ? DamageSource.Hunger : DamageSource.Thirst));
                    if (!alive.Value) return;
                }
            }
            else
            {
                starveDebt = 0f;
            }
            if (poisonDps > 0f)
            {
                if (Time.time >= poisonUntil)
                {
                    poisonDps = 0f;
                    poisonDebt = 0f;
                }
                else
                {
                    poisonDebt += poisonDps * dt;
                    if (poisonDebt >= 1f)
                    {
                        float amount = Mathf.Floor(poisonDebt);
                        poisonDebt -= amount;
                        ApplyDamage(new DamageInfo(amount, transform.position + Vector3.up, Vector3.zero, DamageSource.Poison));
                        if (!alive.Value) return;
                    }
                }
            }
            TickDose(dt);
            if (!alive.Value) return;
            float rest = Time.time - lastDamageTime;
            float regen = Fed(regenThreshold) && rest >= regenDelay ? regenPerSecond : 0f;
            if (stats != null && Fed(bonusRegenThreshold) && rest >= bonusRegenDelay) regen += stats.Get(StatId.HealthRegen);
            if (meal == MealEffect.Mending) regen += Meals.mendingPerSecond;
            if (regen <= 0f || health.Value >= max)
            {
                regenCredit = 0f;
                return;
            }
            regenCredit += regen * dt;
            if (regenCredit < 0.5f && health.Value + regenCredit < max) return;
            health.Value = Mathf.Min(max, health.Value + regenCredit);
            regenCredit = 0f;
        }

        bool Fed(float threshold) => food.Value > maxFood * threshold && water.Value > maxWater * threshold;

        void Die(DamageInfo info)
        {
            Reputation.ServerKilled(info, agent);
            deathTime = Time.time;
            dying = true;
            alive.Value = false;
            dying = false;
            health.Value = 0f;
            ClearRelief();
            ClearMeal();
            ClearHollow();
            poisonDps = 0f;
            poisonDebt = 0f;
            starveDebt = 0f;
            Vector3 resting = agent != null && agent.seat != null ? agent.seat.ServerRestingPlace() : transform.position;
            if (agent != null && agent.inventory != null) agent.inventory.ServerDropAllToDeathBag(resting);
            string cause = DamageSystem.Describe(info);
            if (string.IsNullOrEmpty(cause)) cause = "causas desconhecidas";
            string killerName = cause;
            if (info.fromPlayer)
            {
                PlayerAgent attacker = Game.FindPlayer(info.attackerClientId);
                if (attacker != null) killerName = attacker.displayName;
            }
            var killerText = new FixedString64Bytes();
            killerText.CopyFromTruncated(cause);
            var entry = new KillFeedEntry { weaponItem = info.weaponItem, headshot = info.critical, killerKind = info.attackerKind };
            entry.killer.CopyFromTruncated(killerName);
            entry.victim.CopyFromTruncated(agent != null ? agent.displayName : "Jogador");
            if (Game.chat != null) Game.chat.ServerKillFeed(entry);
            DiedRpc(killerText);
        }

        void Thorns(DamageInfo info, float amount)
        {
            bool bossHit = info.source == DamageSource.Boss && info.attackerKind == AttackerKind.Enemy;
            if (reflecting || (info.source != DamageSource.Melee && !bossHit) || agent == null || agent.stats == null) return;
            float percent = agent.stats.Get(StatId.ThornsPercent);
            if (percent <= 0f) return;
            float reflected = amount * percent / 100f;
            if (reflected < 0.5f) return;
            IDamageable target = null;
            Vector3 targetPosition = transform.position;
            if (info.fromPlayer)
            {
                PlayerAgent attacker = Game.FindPlayer(info.attackerClientId);
                if (attacker != null && attacker != agent && attacker.vitals != null)
                {
                    target = attacker.vitals;
                    targetPosition = attacker.transform.position;
                }
            }
            else if (info.attackerKind == AttackerKind.Enemy && NetworkManager != null && NetworkManager.SpawnManager != null && NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(info.attackerClientId, out NetworkObject source) && source != null && source.TryGetComponent(out IDamageable direct))
            {
                if (bossHit && source.TryGetComponent(out BossBase boss) && BossBase.PlanarDistance(transform.position, source.transform.position) > thornsRange + boss.radius) return;
                target = direct;
                targetPosition = source.transform.position;
            }
            if (bossHit && target == null) return;
            if (target == null && !info.fromPlayer && info.attackerKind == AttackerKind.Enemy && Game.enemies != null)
            {
                Enemy enemy = Game.enemies.FindNearest(transform.position, thornsRange, noEnemies);
                if (enemy != null)
                {
                    target = enemy;
                    targetPosition = enemy.transform.position;
                }
            }
            if (target == null || !target.isAlive) return;
            Vector3 direction = targetPosition - transform.position;
            var thorns = new DamageInfo(reflected, targetPosition + Vector3.up, direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector3.forward, DamageSource.Melee).WithAttacker(AttackerKind.Player, OwnerClientId, 0);
            reflecting = true;
            try
            {
                DamageSystem.Apply(target, thorns, 0f);
            }
            finally
            {
                reflecting = false;
            }
        }

        float ComputeMaxHealth()
        {
            float bonus = agent != null && agent.stats != null ? agent.stats.Get(StatId.MaxHealth) : 0f;
            return Mathf.Max(1f, baseMaxHealth + bonus);
        }

        static bool IsAttack(DamageSource source)
        {
            switch (source)
            {
                case DamageSource.Hunger:
                case DamageSource.Thirst:
                case DamageSource.Fall:
                case DamageSource.Debug:
                case DamageSource.Drown:
                case DamageSource.Radiation:
                    return false;
                default:
                    return true;
            }
        }

        static bool IsArmored(DamageSource source)
        {
            switch (source)
            {
                case DamageSource.Bullet:
                case DamageSource.Explosion:
                case DamageSource.Melee:
                case DamageSource.Boss:
                case DamageSource.Fire:
                case DamageSource.Frost:
                case DamageSource.Vehicle:
                    return true;
                default:
                    return false;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            reflecting = false;
        }
    }
}
