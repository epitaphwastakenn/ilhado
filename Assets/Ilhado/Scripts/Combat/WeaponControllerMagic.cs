using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class WeaponController
    {
        const float energySlack = 0.05f;
        const float fizzleGap = 0.35f;
        const float fallSlack = 4f;

        readonly MagicEnergy ownEnergy = new MagicEnergy();
        readonly MagicEnergy hostEnergy = new MagicEnergy();

        float magicSince = -1f;
        float magicPower;
        int magicOrbs;
        float lastCastTime = -10f;
        int lastCastPower;
        float nextFizzle;
        float voidUntil = -1f;
        float hostVoidUntil = -1f;

        public bool holdsMagic => heldWeapon != null && heldWeapon.isMagic;
        public float energy01 => !holdsMagic ? 0f : AdminSystem.endlessAmmo ? 1f : IsOwner ? ownEnergy.Level(heldWeapon) : 1f;
        public int castsLeft => holdsMagic ? MagicRules.CastsIn(heldWeapon, energy01, stats) : 0;
        public float castCost => holdsMagic ? MagicRules.CastCost(heldWeapon, stats) : 1f;
        public float orbCost => holdsMagic ? MagicRules.OrbCost(heldWeapon, stats) : 1f;
        public float energyPerSecond => holdsMagic ? heldWeapon.energyRate * MagicRules.Pace(stats) : 1f;
        public float magic01 => magicPower;
        public int magicOrbsShown => magicOrbs;
        public float castAge => Time.time - lastCastTime;
        public int castPower => lastCastPower;
        public bool isWeaving => magicSince >= 0f;
        public bool isWeavingShown => holdsMagic && (IsOwner ? magicSince >= 0f : shownCharge.Value > 0);
        public bool voidFlies => Time.time < voidUntil;
        public float fizzleAge => Time.time - (nextFizzle - fizzleGap);

        public MagicState magicState => new MagicState { energy = energy01, power = magicPower, orbs = magicOrbs, castAge = castAge, castPower = lastCastPower, view = ownFirstPerson, dry = holdsMagic && IsOwner && energy01 < castCost };

        void PaceMagic()
        {
            float pace = MagicRules.Pace(stats);
            if (IsOwner) ownEnergy.Pace(pace);
            if (IsServer) hostEnergy.Pace(pace);
        }

        void CancelMagic()
        {
            magicSince = -1f;
            magicOrbs = 0;
            magicPower = 0f;
            voidUntil = -1f;
            PublishCharge(0);
        }

        float MagicPace(WeaponDefinition weapon) => weapon.isMagic && magicSince >= 0f ? Mathf.Lerp(1f, weapon.magic == MagicKind.Lume ? 0.86f : 0.72f, magicPower) : 1f;

        void RestMagic(float dt)
        {
            magicSince = -1f;
            magicOrbs = 0;
            magicPower = Mathf.MoveTowards(magicPower, 0f, dt * 4.5f);
            PublishCharge(0);
        }

        void UpdateMagic(WeaponDefinition weapon, float dt, float time, bool blocked, bool drawn)
        {
            if (!blocked && WaterRules.BlocksShot(player))
            {
                if (GameInput.firePressed) Fizzle(time, "O lume se apaga debaixo d'água");
                blocked = true;
            }
            if (blocked || !drawn)
            {
                if (blocked && GameInput.firePressed && !UiFocus.gameplayBlocked && player.seat != null && player.seat.isPosed) Fizzle(time, "Sentado não dá para lançar magia");
                if (blocked) fireLocked = true;
                pressBufferUntil = -1f;
                RestMagic(dt);
                return;
            }
            bool held = GameInput.fireHeld;
            if (fireLocked)
            {
                if (!held) fireLocked = false;
                RestMagic(dt);
                return;
            }
            if (GameInput.firePressed) pressBufferUntil = time + pressBufferTime;
            bool pressed = time <= pressBufferUntil && time >= nextFireTime && time >= lastSprintTime + sprintFireDelay;
            switch (weapon.magic)
            {
                case MagicKind.Lume:
                    WeaveLume(weapon, dt, time, held, pressed);
                    break;
                case MagicKind.Fall:
                    WeaveFall(weapon, dt, time, held, pressed);
                    break;
                case MagicKind.Void:
                    WeaveVoid(weapon, dt, time, held, pressed);
                    break;
            }
        }

        bool Afford(WeaponDefinition weapon, float cost) => AdminSystem.endlessAmmo || ownEnergy.Level(weapon) + 0.0005f >= cost;

        void Fizzle(float time, string reason = null)
        {
            pressBufferUntil = -1f;
            if (time < nextFizzle) return;
            nextFizzle = time + fizzleGap;
            Sfx.Play(SfxId.DryFire, 0.55f, 0.62f);
            kicked?.Invoke(0.14f);
            if (reason != null) GameEvents.Notify(reason, UiTheme.bad);
        }

        void WeaveLume(WeaponDefinition weapon, float dt, float time, bool held, bool pressed)
        {
            if (pressed && magicSince < 0f)
            {
                pressBufferUntil = -1f;
                if (!Afford(weapon, MagicRules.CastCost(weapon, stats)))
                {
                    Fizzle(time);
                    return;
                }
                CastLume(weapon, 0, time);
                magicSince = time;
            }
            if (magicSince < 0f)
            {
                RestMagic(dt);
                return;
            }
            if (held)
            {
                float span = time - magicSince;
                int wanted = MagicRules.OrbsAt(span);
                while (wanted > 0 && !Afford(weapon, MagicRules.OrbCost(weapon, stats) * wanted)) wanted--;
                if (wanted > magicOrbs) Sfx.Play(SfxId.LumeCast, 0.3f, 1.35f + 0.2f * wanted);
                magicOrbs = wanted;
                bool gathers = span > 0.16f && Afford(weapon, MagicRules.OrbCost(weapon, stats));
                float full = gathers ? Mathf.Clamp01((span - 0.16f) / (MagicRules.OrbTime(MagicRules.maxOrbs) - 0.16f)) : 0f;
                magicPower = Mathf.MoveTowards(magicPower, full, dt * 5f);
                PublishCharge((byte)(gathers ? 1 + magicOrbs : 0));
                return;
            }
            int orbs = magicOrbs;
            magicSince = -1f;
            magicOrbs = 0;
            PublishCharge(0);
            if (orbs > 0 && time >= nextFireTime) CastLume(weapon, orbs, time);
        }

        void WeaveFall(WeaponDefinition weapon, float dt, float time, bool held, bool pressed)
        {
            if (pressed && magicSince < 0f)
            {
                pressBufferUntil = -1f;
                if (!Afford(weapon, MagicRules.CastCost(weapon, stats)))
                {
                    Fizzle(time);
                    return;
                }
                magicSince = time;
            }
            if (magicSince < 0f)
            {
                RestMagic(dt);
                return;
            }
            magicPower = Mathf.MoveTowards(magicPower, 1f, dt / 0.24f);
            PublishCharge(1);
            if (held || time - magicSince < MagicRules.fallGesture) return;
            magicSince = -1f;
            PublishCharge(0);
            CastFall(weapon, time);
        }

        void WeaveVoid(WeaponDefinition weapon, float dt, float time, bool held, bool pressed)
        {
            if (voidFlies && magicSince < 0f && time <= pressBufferUntil)
            {
                pressBufferUntil = -1f;
                voidUntil = -1f;
                nextFireTime = Mathf.Max(nextFireTime, time + 0.15f);
                CollapseRpc();
                kicked?.Invoke(0.35f);
                return;
            }
            if (pressed && magicSince < 0f)
            {
                pressBufferUntil = -1f;
                if (!Afford(weapon, MagicRules.CastCost(weapon, stats)))
                {
                    Fizzle(time);
                    return;
                }
                magicSince = time;
                Sfx.Play(SfxId.VoidCast, 0.45f, 1.35f);
            }
            if (magicSince < 0f)
            {
                RestMagic(dt);
                return;
            }
            magicPower = Mathf.MoveTowards(magicPower, 1f, dt / MagicRules.voidGather);
            PublishCharge(1);
            if (held && time - magicSince < 6f || time - magicSince < MagicRules.voidGather) return;
            magicSince = -1f;
            PublishCharge(0);
            CastVoid(weapon, time);
        }

        void BeginCast(WeaponDefinition weapon, int power, float time, float push)
        {
            lastShotTime = time;
            lastCastTime = time;
            lastCastPower = power;
            nextFireTime = time + ShotInterval(weapon, stats);
            if (!AdminSystem.endlessAmmo) ownEnergy.Spend(weapon, MagicRules.CostOf(weapon, power, stats), 0.01f);
            DamageSystem.SyncPhysics();
            recoil.Kick(motor, push * Random.Range(0.85f, 1.1f), push * Random.Range(-0.3f, 0.3f), 0.85f, 9f, time + recoilHold);
            if (cameraRig != null) cameraRig.AddShake(0.03f + 0.05f * push);
            fovKick = Mathf.Min(maxRecoilFov, fovKick + 0.01f * push);
            actionPlayed?.Invoke(AvatarAction.Fire);
        }

        void SendCast(MagicCast cast)
        {
            cast.time = NetworkManager != null ? NetworkManager.ServerTime.Time : 0.0;
            CastRpc(cast);
        }

        void CastLume(WeaponDefinition weapon, int orbs, float time)
        {
            BeginCast(weapon, orbs, time, orbs > 0 ? 0.8f + 0.4f * orbs : 0.55f);
            ComputeShotRay(weapon, out Vector3 origin, out Vector3 direction, out Vector3 renderOrigin);
            int seed = Random.Range(1, int.MaxValue);
            ProjectileSpec spec = LumeSpec(weapon, heldIndex, stats, origin, direction, OwnerClientId, orbs);
            spec.guide = AimedPoint(origin, direction, weapon.range);
            int bolts = LumeCount(weapon, stats, orbs);
            float speed = spec.velocity.magnitude;
            float distance = Vector3.Distance(origin, spec.guide);
            for (int i = 0; i < bolts && Game.projectiles != null; i++)
            {
                ProjectileSpec bolt = spec;
                bolt.velocity = MagicRules.Fan(direction, i, bolts, seed, distance) * speed;
                Game.projectiles.ConjureVisual(bolt, renderOrigin);
            }
            SendCast(new MagicCast { kind = MagicKind.Lume, power = (byte)orbs, origin = origin, direction = direction, target = spec.guide, seed = seed });
            CastFx(MagicKind.Lume, orbs, renderOrigin, direction, true);
        }

        void CastFall(WeaponDefinition weapon, float time)
        {
            if (!FindFall(weapon, out Vector3 point, out _))
            {
                Fizzle(time);
                return;
            }
            BeginCast(weapon, 1, time, 1.1f);
            Vector3 eye = Eye();
            SendCast(new MagicCast { kind = MagicKind.Fall, power = 1, origin = eye, direction = (point - eye).normalized, target = point });
            CastFx(MagicKind.Fall, 1, eye, Vector3.up, true);
        }

        void CastVoid(WeaponDefinition weapon, float time)
        {
            BeginCast(weapon, 1, time, 1.3f);
            ComputeShotRay(weapon, out Vector3 origin, out Vector3 direction, out Vector3 renderOrigin);
            ProjectileSpec spec = VoidSpec(weapon, heldIndex, stats, origin, direction, OwnerClientId);
            Vector3 from = PalmPoint(renderOrigin);
            if (Game.projectiles != null) Game.projectiles.ConjureVisual(spec, from);
            voidUntil = time + MagicRules.voidFlight;
            SendCast(new MagicCast { kind = MagicKind.Void, power = 1, origin = origin, direction = direction, target = origin + direction * weapon.range });
            CastFx(MagicKind.Void, 1, from, direction, true);
        }

        internal void VoidOpened()
        {
            voidUntil = -1f;
            hostVoidUntil = -1f;
        }

        static int LumeCount(WeaponDefinition weapon, PlayerStats stats, int orbs) => Mathf.Clamp(Mathf.Max(1, orbs) + Mathf.Clamp(StatInt(stats, StatId.ExtraPellets), 0, 6), 1, 12);

        ProjectileSpec LumeSpec(WeaponDefinition weapon, ushort item, PlayerStats bonus, Vector3 origin, Vector3 direction, ulong owner, int orbs)
        {
            ProjectileSpec spec = BuildSpec(weapon, item, bonus, origin, direction, owner);
            spec.magic = (byte)MagicKind.Lume;
            float plain = StatMultiplier(bonus, StatId.DamagePercent);
            float might = plain > 0.001f ? MagicRules.Might(bonus) / plain : 1f;
            spec.damage *= might * (orbs > 0 ? weapon.chargeDamage.x : 1f);
            spec.explosionDamage *= might;
            spec.girth = orbs > 0 ? ProjectileSystem.heldGirth : ProjectileSystem.tapGirth;
            spec.homingStrength = 0f;
            spec.gravity = 0f;
            return spec;
        }

        static ProjectileSpec VoidSpec(WeaponDefinition weapon, ushort item, PlayerStats bonus, Vector3 origin, Vector3 direction, ulong owner)
        {
            float damage = weapon.damage * MagicRules.Might(bonus);
            return new ProjectileSpec { origin = origin, velocity = direction.normalized * weapon.projectileSpeed, range = weapon.projectileSpeed * MagicRules.voidFlight, damage = damage, headshotMultiplier = 1f, ownerClientId = owner, attackerKind = AttackerKind.Player, weaponItem = item, tracerColor = weapon.tracerColor, girth = 0.32f, magic = (byte)MagicKind.Void, guide = origin + direction * weapon.range };
        }

        Vector3 AimedPoint(Vector3 origin, Vector3 direction, float range)
        {
            int count = Physics.RaycastNonAlloc(origin, direction, meleeHits, range, Layers.shootMask, QueryTriggerInteraction.Ignore);
            float best = Mathf.Min(range, 70f);
            for (int i = 0; i < count; i++)
            {
                Collider collider = meleeHits[i].collider;
                if (collider != null && meleeHits[i].distance < best && !collider.transform.IsChildOf(transform) && !Vehicle.Carries(collider, transform)) best = meleeHits[i].distance;
            }
            return origin + direction * Mathf.Max(best, 3f);
        }

        internal bool FindFall(WeaponDefinition weapon, out Vector3 point, out Vector3 normal)
        {
            DamageSystem.SyncPhysics();
            ComputeShotRay(weapon, out Vector3 origin, out Vector3 direction, out _);
            normal = Vector3.up;
            point = origin;
            int count = Physics.RaycastNonAlloc(origin, direction, meleeHits, weapon.range, Layers.shootMask, QueryTriggerInteraction.Ignore);
            float best = weapon.range;
            int found = -1;
            for (int i = 0; i < count; i++)
            {
                Collider collider = meleeHits[i].collider;
                if (collider == null || meleeHits[i].distance >= best || collider.transform.IsChildOf(transform) || Vehicle.Carries(collider, transform)) continue;
                best = meleeHits[i].distance;
                found = i;
            }
            Vector3 spot = origin + direction * best;
            if (found >= 0)
            {
                Collider collider = meleeHits[found].collider;
                bool ground = (1 << collider.gameObject.layer & Layers.groundMask) != 0;
                if (ground && meleeHits[found].normal.y > 0.45f)
                {
                    point = meleeHits[found].point;
                    normal = meleeHits[found].normal;
                    return true;
                }
                spot -= direction * (ground ? MagicRules.fallStep : 0f);
            }
            float depth = found >= 0 ? 14f : 60f;
            if (!Physics.Raycast(spot + Vector3.up * 0.3f, Vector3.down, out RaycastHit floor, depth, Layers.groundMask, QueryTriggerInteraction.Ignore)) return false;
            point = floor.point;
            normal = floor.normal;
            return (point - origin).sqrMagnitude < (weapon.range + fallSlack) * (weapon.range + fallSlack);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        void CastRpc(MagicCast cast, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || player == null || !player.isAlive || inventory == null || WaterRules.BlocksShot(player) || player.seat != null && player.seat.isPosed) return;
            ItemStack held = inventory.heldStack;
            ItemDefinition item = !held.isEmpty && Game.items != null ? Game.items.Get(held.item) : null;
            WeaponDefinition weapon = item != null ? item.weapon : null;
            ProjectileSystem projectiles = Game.projectiles;
            if (weapon == null || projectiles == null || !weapon.isMagic || weapon.magic != cast.kind) return;
            if (!IsFinite(cast.origin) || !IsFinite(cast.direction) || !IsFinite(cast.target) || cast.direction.sqrMagnitude < 0.0001f) return;
            int power = cast.kind == MagicKind.Lume ? Mathf.Clamp((int)cast.power, 0, MagicRules.maxOrbs) : 1;
            double now = NetworkManager.ServerTime.Time;
            double castTime = ShotTime(cast.time, now);
            float wait = cast.kind == MagicKind.Lume && power > 0 ? MagicRules.OrbTime(power) : ShotInterval(weapon, stats);
            if (castTime - serverLastShot < wait * rateTolerance) return;
            if (!AdminSystem.endlessAmmo && !hostEnergy.Spend(weapon, MagicRules.CostOf(weapon, power, stats), energySlack)) return;
            serverLastShot = castTime;
            session.open = false;
            Vector3 origin = ServerOrigin(cast.origin);
            Vector3 direction = cast.direction.normalized;
            if (Game.enemies != null) Game.enemies.ReportShot(origin, AttackerKind.Player, OwnerClientId, MagicRules.loudness, true);
            CastFxRpc(cast.kind, (byte)power, origin, direction);
            switch (cast.kind)
            {
                case MagicKind.Lume:
                    ServerLume(weapon, held.item, origin, direction, cast, power, castTime, now);
                    break;
                case MagicKind.Fall:
                    ServerFall(weapon, held.item, cast.target);
                    break;
                case MagicKind.Void:
                    projectiles.SpawnServer(VoidSpec(weapon, held.item, stats, origin, direction, OwnerClientId));
                    projectiles.BroadcastLume(VoidSpec(weapon, held.item, stats, origin, direction, OwnerClientId), 1, 0, OwnerClientId);
                    hostVoidUntil = Time.time + MagicRules.voidFlight + 1f;
                    break;
            }
        }

        void ServerLume(
            WeaponDefinition weapon,
            ushort item,
            Vector3 origin,
            Vector3 direction,
            MagicCast cast,
            int orbs,
            double castTime,
            double now
        )
        {
            ProjectileSystem projectiles = Game.projectiles;
            ProjectileSpec spec = LumeSpec(weapon, item, stats, origin, direction, OwnerClientId, orbs);
            spec.guide = (cast.target - origin).sqrMagnitude < weapon.range * weapon.range * 1.2f ? cast.target : origin + direction * 60f;
            int bolts = LumeCount(weapon, stats, orbs);
            bool remote = OwnerClientId != NetworkManager.ServerClientId;
            float lag = remote && projectiles.rewindEnabled ? Mathf.Clamp((float)(now - castTime), 0f, projectiles.maxRewind) : 0f;
            float speed = spec.velocity.magnitude;
            float distance = Vector3.Distance(origin, spec.guide);
            spec.shot = projectiles.NextShot();
            for (int i = 0; i < bolts; i++)
            {
                ProjectileSpec bolt = spec;
                bolt.velocity = MagicRules.Fan(direction, i, bolts, cast.seed, distance) * speed;
                if (i >= Mathf.Max(1, orbs)) bolt.damage *= extraPelletDamage;
                projectiles.SpawnServer(bolt, lag);
            }
            projectiles.BroadcastLume(spec, (byte)bolts, cast.seed, OwnerClientId);
        }

        void ServerFall(WeaponDefinition weapon, ushort item, Vector3 target)
        {
            Vector3 eye = player.eyePosition;
            Vector3 way = target - eye;
            float reach = weapon.range + fallSlack;
            if (way.sqrMagnitude > reach * reach) target = eye + way.normalized * reach;
            if (!Physics.Raycast(target + Vector3.up * 0.8f, Vector3.down, out RaycastHit floor, 3f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return;
            float damage = weapon.damage * MagicRules.Might(stats);
            var spec = new ProjectileSpec { origin = eye, velocity = Vector3.down * 40f, range = weapon.range, damage = damage, ownerClientId = OwnerClientId, attackerKind = AttackerKind.Player, weaponItem = item, magic = (byte)MagicKind.Fall };
            Game.projectiles.ServerFall(spec, floor.point, floor.normal);
            Reputation.ReportShot(OwnerClientId, floor.point + Vector3.up * 6f, floor.point);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        void CollapseRpc(RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || Time.time > hostVoidUntil || Game.projectiles == null) return;
            Game.projectiles.ServerCollapse(OwnerClientId);
        }

        [Rpc(SendTo.NotOwner, InvokePermission = RpcInvokePermission.Server)]
        void CastFxRpc(MagicKind kind, byte power, Vector3 origin, Vector3 direction)
        {
            lastCastTime = Time.time;
            lastCastPower = power;
            actionPlayed?.Invoke(AvatarAction.Fire);
            CastFx(kind, power, TryGetWorldMuzzle(out Vector3 muzzle) ? muzzle : origin, direction, false);
        }

        void WatchMagic(WeaponDefinition weapon, bool magical)
        {
            byte shown = magical ? shownCharge.Value : (byte)0;
            magicOrbs = magical && weapon.magic == MagicKind.Lume ? Mathf.Max(0, shown - 1) : 0;
            float wanted = shown == 0 ? 0f : weapon.magic == MagicKind.Lume ? 0.25f + 0.25f * magicOrbs : 1f;
            magicPower = Mathf.MoveTowards(magicPower, wanted, Time.deltaTime * 4f);
        }
    }
}
