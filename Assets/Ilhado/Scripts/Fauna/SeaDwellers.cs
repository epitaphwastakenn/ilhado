using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed class TurtleManner : SeaManner
    {
        enum Nest
        {
            None,
            Approach,
            Climb,
            Rest,
            Return
        }

        Nest nest;
        Vector3 wet;
        Vector3 dry;
        float clock;
        float wait;

        protected override float cruise => 0.3f;

        public override void Begin()
        {
            base.Begin();
            wait = Random.Range(10f, 60f);
        }

        public void Nesting() => wait = 0f;

        public string plan => nest.ToString();

        protected override bool Escape()
        {
            if (nest != Nest.None) return false;
            return base.Escape();
        }

        public override void Hurt(DamageInfo info, float amount)
        {
            if (nest == Nest.Climb || nest == Nest.Rest) Turn(Nest.Return);
        }

        void Turn(Nest next)
        {
            nest = next;
            clock = 0f;
        }

        protected override bool Live(float dt)
        {
            clock += dt;
            switch (nest)
            {
                case Nest.Approach:
                    wet.y = animal.Under(0f);
                    animal.crest = animal.self.height * 0.8f;
                    animal.shoal = true;
                    Swim(wet + (dry - wet).normalized * 3f, kind.walk);
                    if (SeaRoom.Depth(at) < animal.self.height + 0.35f || Gap(wet) < 1.5f)
                    {
                        animal.SetWet(false);
                        animal.Show(SeaAnimal.crawling);
                        animal.crawlGoal = dry;
                        animal.crawlSpeed = 0.42f;
                        Turn(Nest.Climb);
                    }
                    else if (clock > 90f) Turn(Nest.None);
                    return true;
                case Nest.Climb:
                    animal.crawlGoal = dry;
                    if (animal.crawlDone) Turn(Nest.Rest);
                    else if (clock > 60f) Turn(SeaRoom.Depth(at) > 0f ? Nest.Return : Nest.Rest);
                    return true;
                case Nest.Rest:
                    animal.crawlGoal = at;
                    if (clock > 55f || !isDark && clock > 15f) Turn(Nest.Return);
                    return true;
                case Nest.Return:
                    animal.crawlGoal = wet + (wet - dry).normalized * 8f;
                    if (SeaRoom.Depth(at) > animal.self.height + 0.45f)
                    {
                        animal.SetWet(true);
                        pod.home = at + (wet - dry).normalized * 20f;
                        wait = Random.Range(200f, 400f);
                        Turn(Nest.None);
                    }
                    return true;
            }
            wait -= dt;
            if (wait > 0f || !isDark) return false;
            wait = 30f;
            if (!SeaRoom.FindShore(at, 70f, out wet, out dry)) return false;
            Turn(Nest.Approach);
            return true;
        }
    }

    public sealed class RayManner : SeaManner
    {
        bool lying = true;
        float clock;
        float sting;

        public override bool hugsFloor => true;

        protected override bool Escape() => pod != null && pod.leaving && base.Escape();

        protected override bool Live(float dt)
        {
            clock += dt;
            sting -= dt;
            if (Time.time - animal.lastHurt < 0.3f) Bolt();
            PlayerAgent near = Nearest(3.4f);
            if (near != null && sting <= 0f && (near.transform.position - at).sqrMagnitude < 1.7f)
            {
                sting = 6f;
                animal.Show(SeaAnimal.biting);
                Vector3 way = (near.transform.position - at).normalized;
                if (animal.self.Hurt(near, animal.self.damage, way, DamageSource.Melee)) near.vitals.ApplySlow(35f, 3f);
                Bolt();
                return true;
            }
            if (lying)
            {
                animal.held = true;
                animal.aim = new Vector3(at.x, SeaRoom.Floor(at.x, at.z) + 0.03f, at.z);
                bool down = at.y < animal.aim.y + 0.25f;
                if (down) animal.Show(SeaAnimal.buried);
                if (near != null && sting <= 0f && near.motor.velocity.sqrMagnitude > 4f || clock > 45f) Bolt();
                return true;
            }
            if (clock > 1.2f || animal.phase.Value != SeaAnimal.biting) animal.Show(SeaAnimal.swimming);
            if (clock < 14f)
            {
                if (near != null) Away(near.transform.position, kind.run);
                else Roam(clock < 3.5f ? kind.run : kind.walk);
                return true;
            }
            clock = 0f;
            lying = true;
            return true;
        }

        void Bolt()
        {
            lying = false;
            clock = 0f;
            Lost();
        }

        PlayerAgent Nearest(float range)
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player != null && player.isAlive && !player.vitals.isAway && (player.transform.position - at).sqrMagnitude < range * range) return player;
            }
            return null;
        }
    }

    public sealed class JellyManner : SeaManner
    {
        readonly Dictionary<ulong, float> stung = new Dictionary<ulong, float>();
        Vector3 offset;
        float check;

        public override void Begin()
        {
            base.Begin();
            Vector2 flat = Random.insideUnitCircle * 5f;
            offset = new Vector3(flat.x, Random.Range(-1.6f, 0.6f), flat.y);
        }

        protected override bool Escape() => false;

        protected override bool Live(float dt)
        {
            Vector3 center = pod != null ? pod.home : at;
            if (leads && pod != null)
            {
                Vector3 step = pod.home + (Flat(SeaMap.wind).normalized * 0.12f + SeaMap.CurrentAt(at) * 0.5f) * dt;
                if (SeaRoom.Depth(step) > 2.2f && SeaRoom.IsSea(step)) pod.home = step;
            }
            Vector3 point = center + offset + new Vector3(Mathf.Sin(Time.time * 0.21f + offset.x), 0f, Mathf.Cos(Time.time * 0.17f + offset.z)) * 1.2f;
            point.y = Mathf.Min(animal.Under(0.15f), SeaRoom.Level(point.x, point.z) - 1.6f + offset.y + Mathf.Sin(Time.time * 0.35f + offset.z) * 0.5f);
            animal.held = Gap(point) < 1.2f;
            if (animal.held) animal.aim = point;
            else Swim(point, kind.run * 1.3f);
            animal.face = Vector3.zero;
            check -= dt;
            if (check > 0f) return true;
            check = 0.15f;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (!SeaRoom.Swims(player)) continue;
                Vector3 body = player.transform.position;
                float y = Mathf.Clamp(animal.middle.y, body.y + 0.2f, body.y + 1.6f);
                if ((new Vector3(body.x, y, body.z) - animal.middle).sqrMagnitude > 0.72f || stung.TryGetValue(player.OwnerClientId, out float until) && Time.time < until) continue;
                stung[player.OwnerClientId] = Time.time + 2.5f;
                if (animal.self.Hurt(player, animal.self.damage, Vector3.up, DamageSource.Poison)) player.vitals.ApplySlow(30f, 2f);
            }
            return true;
        }
    }

    public sealed class OctopusManner : SeaManner
    {
        float clock;
        float rest;
        PlayerAgent scare;

        public override bool hugsFloor => animal.phase.Value != SeaAnimal.inking;

        protected override bool Escape() => pod != null && pod.leaving && base.Escape();

        protected override bool Live(float dt)
        {
            clock += dt;
            rest -= dt;
            if (animal.phase.Value == SeaAnimal.inking)
            {
                Vector3 from = scare != null ? scare.transform.position : at - animal.bearing;
                Vector3 way = Flat(at - from).normalized;
                Vector3 point = at + way * 9f;
                point.y = Mathf.Lerp(SeaRoom.Floor(point.x, point.z), SeaRoom.Level(point.x, point.z), 0.35f);
                Swim(point, kind.run);
                if (clock > 3.2f)
                {
                    animal.Show(SeaAnimal.swimming);
                    clock = 0f;
                    Lost();
                }
                return true;
            }
            PlayerAgent near = SeaRoom.NearestSwimmer(at, 3.8f);
            bool hurt = Time.time - animal.lastHurt < 0.3f;
            if ((near != null || hurt) && rest <= 0f)
            {
                scare = near != null ? near : pod != null ? pod.foe : null;
                rest = 14f;
                clock = 0f;
                if (scare != null) animal.Turn(Flat(at - scare.transform.position));
                animal.Show(SeaAnimal.inking);
                return true;
            }
            if (clock < 16f) return false;
            animal.held = true;
            animal.aim = new Vector3(at.x, SeaRoom.Floor(at.x, at.z) + 0.04f, at.z);
            animal.Show(SeaAnimal.buried);
            if (clock > 40f)
            {
                clock = 0f;
                animal.Show(SeaAnimal.swimming);
            }
            return true;
        }
    }

    public sealed class EelManner : SeaManner
    {
        PlayerAgent intruder;
        float clock;
        float rest;
        float coil;

        protected override float cruise => 0.2f;

        protected override bool Live(float dt)
        {
            clock += dt;
            rest -= dt;
            coil -= dt;
            if (pod != null && pod.rare && coil <= 0f && intruder == null)
            {
                Vector3 spiral = pod.home + Quaternion.Euler(0f, Time.time * 40f + pod.IndexOf(animal) * 180f, 0f) * Vector3.forward * 3.4f;
                spiral.y = Mathf.Lerp(SeaRoom.Floor(spiral.x, spiral.z) + 0.6f, animal.Under(0.1f), 0.5f + 0.5f * Mathf.Sin(Time.time * 0.35f));
                animal.Show(SeaAnimal.charging);
                Swim(spiral, kind.walk * 1.6f);
                if (age > 50f) pod.rare = false;
                return true;
            }
            switch (animal.phase.Value)
            {
                case SeaAnimal.charging:
                    if (!SeaRoom.Swims(intruder) || (intruder.transform.position - at).sqrMagnitude > 150f)
                    {
                        Calm(3f);
                        return true;
                    }
                    animal.held = true;
                    animal.aim = at;
                    animal.face = intruder.transform.position - at;
                    if (clock > 1.7f)
                    {
                        clock = 0f;
                        animal.Show(SeaAnimal.biting);
                        animal.Turn(intruder.transform.position + Vector3.up * 0.7f - animal.middle);
                    }
                    return true;
                case SeaAnimal.biting:
                    if (!SeaRoom.Swims(intruder) || clock > 2.2f)
                    {
                        Calm(7f);
                        return true;
                    }
                    Swim(intruder.transform.position + Vector3.up * 0.4f + animal.bearing * 2f, kind.run * 1.3f);
                    if (!animal.Bite(intruder, 1.9f, animal.self.damage, false)) return true;
                    intruder.vitals.ApplySlow(50f, 2.5f);
                    Calm(9f);
                    return true;
            }
            if (rest > 0f) return false;
            intruder = SeaRoom.NearestSwimmer(at, kind.alert * 1.5f);
            if (intruder == null || Game.pois != null && Game.pois.IsSafeZone(intruder.transform.position)) return false;
            clock = 0f;
            animal.Show(SeaAnimal.charging);
            animal.Cry(SfxId.EnemyGrowl, 0.4f, 1.7f);
            return true;
        }

        void Calm(float seconds)
        {
            rest = seconds;
            clock = 0f;
            intruder = null;
            Lost();
            animal.Show(SeaAnimal.swimming);
        }
    }
}
