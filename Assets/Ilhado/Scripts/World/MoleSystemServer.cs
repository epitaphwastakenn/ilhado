using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class MoleSystem
    {
        readonly Collider[] caught = new Collider[96];
        readonly HashSet<Component> struck = new HashSet<Component>();

        void ServeMoles(float now)
        {
            for (int i = moles.Count - 1; i >= 0; i--)
            {
                MoleData mole = moles[i];
                MolePath path = PathOf(mole);
                Run run = RunOf(mole.seed);
                if (path == null) continue;
                float age = now - mole.time;
                if (run != null && !run.finished) Serve(mole, path, run, age, now, i);
                if (age < MolePlan.EndOf(mole, path.run) + MolePlan.remains) continue;
                if (run != null) runs.Remove(run);
                paths.Remove(mole.seed);
                moles.RemoveAt(i);
            }
        }

        void Serve(MoleData mole, MolePath path, Run run, float age, float now, int index)
        {
            MolePhase phase = MolePlan.Phase(mole, path.run, age);
            if (phase.state == MoleState.Gone)
            {
                run.finished = true;
                if (mole.stopped > 0f) Fizzle(mole, path, run);
                else Detonate(mole, path, run);
                return;
            }
            if (phase.state == MoleState.Bore) return;
            if (!run.opened)
            {
                run.opened = true;
                Burst(mole, path, run);
            }
            if (run.hull < run.shared * hull - 1f && now >= run.nextShare)
            {
                run.nextShare = now + 0.2f;
                run.shared = run.hull / hull;
                mole.hull = (byte)Mathf.Clamp(Mathf.CeilToInt(run.shared * 200f), 0, 200);
                moles[index] = mole;
            }
            if (phase.state == MoleState.Dead || now < run.nextTick) return;
            run.nextTick = now + tickSeconds;
            Grind(mole, path, run, phase, now);
        }

        public DamageInfo Template(MoleData mole, Vector3 point)
        {
            var info = new DamageInfo(0f, point, Vector3.up, DamageSource.Explosion);
            bool away = DamageSystem.pvpEnabled && Game.FindPlayer(mole.caller) == null;
            return away ? info.WithAttacker(AttackerKind.World, DamageInfo.noClient, Game.items.IndexOf(itemId)) : info.WithAttacker(AttackerKind.Player, mole.caller, Game.items.IndexOf(itemId));
        }

        void Burst(MoleData mole, MolePath path, Run run)
        {
            Vector3 point = path.At(1.6f);
            DamageSystem.Explode(point, 5.5f * mole.scale, burstDamage, 420f, Template(mole, point), false, false, (piece, amount) => Spend(run, piece, amount));
        }

        void Grind(MoleData mole, MolePath path, Run run, MolePhase phase, float now)
        {
            DamageSystem.SyncPhysics();
            float radius = MoleRig.radius * mole.scale;
            float nose = phase.tip + 0.35f;
            Vector3 front = path.At(nose);
            Vector3 rear = path.At(Mathf.Max(-0.5f, phase.tip - 3.2f * mole.scale));
            DamageInfo template = Template(mole, front);
            int hit = DamageSystem.ServerCrush(rear, front, radius, template, piece => Spend(run, piece, siegeDamage), out Vector3 place, out bool metal);
            if (hit > 0) CrushRpc(mole.seed, place, metal, (byte)Mathf.Min(hit, 200));
            Clear(rear, front, radius + 0.4f);
            Maul(mole, path, run, phase, now);
        }

        void Clear(Vector3 from, Vector3 to, float radius)
        {
            if (Game.resources == null) return;
            int count = Physics.OverlapCapsuleNonAlloc(from, to, radius, caught, Layers.worldMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                ResourceNode node = caught[i].GetComponentInParent<ResourceNode>();
                if (node == null || node.isDepleted) continue;
                if (node.kind == ResourceKind.Wood) Game.resources.ServerFell(node.nodeId, (to - from).normalized);
                else Game.resources.ServerCrush(node.nodeId);
            }
        }

        void Maul(MoleData mole, MolePath path, Run run, MolePhase phase, float now)
        {
            Vector3 front = path.At(phase.tip + 0.35f);
            Vector3 tail = path.At(Mathf.Max(-0.5f, phase.tip - MoleRig.length * mole.scale));
            float radius = MoleRig.radius * mole.scale + 0.35f;
            DamageInfo template = Template(mole, front);
            const int mask = Layers.playerMask | Layers.enemyMask | Layers.bossMask | Layers.vehicleHullMask;
            int count = Physics.OverlapCapsuleNonAlloc(tail, front, radius, caught, mask, QueryTriggerInteraction.Ignore);
            struck.Clear();
            Vector3 heading = (front - path.At(phase.tip - 1f)).normalized;
            Vector3 face = path.At(phase.tip - 2.4f * mole.scale);
            for (int i = 0; i < count; i++)
            {
                IDamageable target = caught[i].GetComponentInParent<IDamageable>();
                var component = target as Component;
                if (component == null || component is MoleBody || !target.isAlive || !struck.Add(component)) continue;
                if (run.touched.TryGetValue(component, out float until) && now < until) continue;
                Vector3 center = caught[i].bounds.center;
                bool ahead = Vector3.Dot(center - face, heading) > 0f;
                run.touched[component] = now + (ahead ? 0.25f : 0.5f);
                float amount = ahead ? drillDamage : sideDamage * (phase.state == MoleState.Overload ? 1.6f : 1f);
                var vitals = component as PlayerVitals;
                if (vitals == null) amount = Limit(run, component, amount * creatureScale);
                Vector3 axis = Nearest(path, phase.tip, mole.scale, center);
                Vector3 away = center - axis;
                away.y = 0f;
                away = away.sqrMagnitude > 0.01f ? away.normalized : new Vector3(-heading.z, 0f, heading.x);
                DamageInfo info = template;
                info.amount = amount;
                info.point = caught[i].bounds.ClosestPoint(axis);
                info.direction = away;
                DamageSystem.Apply(target, info);
                if (vitals == null) continue;
                PlayerAgent player = component.GetComponentInParent<PlayerAgent>();
                if (player != null && player.isAlive && player.motor != null) player.motor.ServerKnock(away * (ahead ? 7f : 5f) + heading * (ahead ? 3f : 0f) + Vector3.up * 2.4f);
            }
            struck.Clear();
        }

        static Vector3 Nearest(MolePath path, float tip, float scale, Vector3 point)
        {
            Vector3 best = path.At(tip);
            float closest = float.MaxValue;
            for (float back = 0f; back <= MoleRig.length * scale; back += 0.8f)
            {
                Vector3 spot = path.At(tip - back);
                float distance = (spot - point).sqrMagnitude;
                if (distance >= closest) continue;
                closest = distance;
                best = spot;
            }
            return best;
        }

        float Limit(Run run, Component target, float amount)
        {
            var boss = target as BossBase;
            if (boss == null) return amount;
            run.dealt.TryGetValue(boss, out float dealt);
            float allowed = Mathf.Clamp(boss.maxHealthValue.Value * bossShare - dealt, 0f, amount);
            run.dealt[boss] = dealt + allowed;
            return allowed;
        }

        float Spend(Run run, StructurePiece piece, float amount)
        {
            run.spent.TryGetValue(piece, out float spent);
            float allowed = Mathf.Clamp(siegeDamage - spent, 0f, amount);
            if (allowed > 0f) run.spent[piece] = spent + allowed;
            return allowed;
        }

        void Detonate(MoleData mole, MolePath path, Run run)
        {
            Vector3 center = path.At(path.run - 1.6f * mole.scale);
            DamageInfo template = Template(mole, center);
            DamageSystem.ServerSiegeCave(center, MolePlan.blastRadius + siegeEdge, template, piece => Spend(run, piece, siegeDamage * SiegeShare(center, piece.center)));
            DamageSystem.Explode(center, blastReach, blastDamage, doorDamage, template, false, true);
            Kindle(mole, center);
        }

        public float SiegeShare(Vector3 center, Vector3 point)
        {
            Vector3 offset = point - center;
            offset.y *= 0.6f;
            float edge = Mathf.Clamp01((MolePlan.blastRadius + siegeEdge - offset.magnitude) / siegeEdge);
            return edge <= 0f || MoleSound.Rock(center, point) > 2.2f ? 0f : edge;
        }

        void Kindle(MoleData mole, Vector3 center)
        {
            float start = Random.Range(0f, 360f);
            for (int i = 0; i < 5; i++)
            {
                Vector3 spot = center + Quaternion.Euler(0f, start + i * 72f + Random.Range(-20f, 20f), 0f) * Vector3.forward * Random.Range(2.5f, 6.5f);
                if (mole.surfaced) spot.y = Game.terrain.GetHeight(spot.x, spot.z);
                if (!MoleScout.Ground(spot, out Vector3 floor, out CaveLayout _) && !mole.surfaced) continue;
                Fire.ServerIgniteArea(floor + Vector3.up * 0.1f, 1.3f, mole.caller);
            }
        }

        void Fizzle(MoleData mole, MolePath path, Run run)
        {
            float tip = MolePlan.Phase(mole, path.run, mole.stopped).tip;
            Vector3 center = path.At(Mathf.Max(0.5f, tip - 2f * mole.scale));
            DamageSystem.Explode(center, 6f, 80f, 260f, Template(mole, center), false, false, (piece, amount) => Spend(run, piece, amount));
        }

        public bool ServerHurt(int seed, DamageInfo info, bool head)
        {
            int index = IndexOf(seed);
            Run run = RunOf(seed);
            if (!IsServer || index < 0 || run == null || run.finished || run.hull <= 0f) return false;
            MoleData mole = moles[index];
            float age = clock - mole.time;
            if (mole.stopped > 0f || age < MolePlan.warning) return false;
            float amount = info.amount * (info.source == DamageSource.Explosion ? explosiveScale : head ? headArmor : 1f);
            run.hull = Mathf.Max(0f, run.hull - amount);
            HurtRpc(seed, info.point, info.direction, amount);
            if (run.hull > 0f) return true;
            mole.hull = 0;
            mole.stopped = age;
            moles[index] = mole;
            StoppedRpc(seed, info.fromPlayer ? info.attackerClientId : DamageInfo.noClient);
            return true;
        }

        public float HullOf(int seed)
        {
            Run run = RunOf(seed);
            return run != null && !run.finished ? run.hull : 0f;
        }
    }
}
