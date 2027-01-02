using UnityEngine;

namespace Ilhado
{
    public sealed class SharkManner : SeaManner
    {
        enum Stage
        {
            Roam,
            Circle,
            Strike,
            Retreat,
            Leave
        }

        const float warning = 7f;
        const float shoreGuard = 26f;

        Stage stage;
        PlayerAgent prey;
        float clock;
        float lookClock;
        float side = 1f;
        int bites;
        bool struck;
        bool warned;

        protected override float cruise => 0.5f;
        public bool isLeaving => stage == Stage.Leave;

        public override void Begin()
        {
            base.Begin();
            side = Random.value < 0.5f ? -1f : 1f;
        }

        public override void Hurt(DamageInfo info, float amount)
        {
            if (!info.fromPlayer) return;
            if (amount >= 30f || animal.lostHealth > animal.self.maxHealth * 0.2f) Quit();
            else if (stage == Stage.Strike || stage == Stage.Circle) Set(Stage.Retreat);
        }

        void Quit()
        {
            Set(Stage.Leave);
            prey = null;
            if (pod != null) pod.home = at;
        }

        void Set(Stage next)
        {
            stage = next;
            clock = 0f;
            struck = false;
        }

        protected override bool Escape() => false;

        protected override bool Live(float dt)
        {
            clock += dt;
            lookClock -= dt;
            if (lookClock <= 0f)
            {
                lookClock = 0.4f;
                Look();
            }
            switch (stage)
            {
                case Stage.Circle: return Circle();
                case Stage.Strike: return Strike(dt);
                case Stage.Retreat: return Retreat();
                case Stage.Leave:
                    animal.Show(SeaAnimal.swimming);
                    Away(pod != null ? pod.home : at - animal.bearing, kind.run * 0.75f);
                    return true;
                default:
                    Roam(kind.walk);
                    if ((animal.self.lookSeed + (int)(Time.time / 17f)) % 3 == 0) Skim();
                    return true;
            }
        }

        void Skim()
        {
            animal.crest = animal.self.height * 0.74f;
            animal.aim = new Vector3(animal.aim.x, animal.Surface(0.32f), animal.aim.z);
        }

        void Look()
        {
            if (stage == Stage.Leave) return;
            if (prey != null)
            {
                if (Fair(prey, 60f)) return;
                prey = null;
                Set(Stage.Roam);
                return;
            }
            if (stage != Stage.Roam || bites >= 4) return;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                float range = Bleeds(player) ? 62f : 34f;
                if (!Fair(player, range) || !Bleeds(player) && !Lonely(player) && (pod == null || !pod.guards)) continue;
                prey = player;
                warned = false;
                Set(Stage.Circle);
                return;
            }
        }

        bool Fair(PlayerAgent player, float range)
        {
            if (!SeaRoom.Swims(player) || Game.pois != null && Game.pois.IsSafeZone(player.transform.position)) return false;
            if ((player.transform.position - at).sqrMagnitude > range * range) return false;
            if (pod != null && pod.guards && (player.transform.position - pod.home).sqrMagnitude > 900f) return false;
            return SeaRoom.Depth(player.transform.position) > 1.7f && !Guarded(player);
        }

        static bool Guarded(PlayerAgent player)
        {
            for (int i = 0; i < SeaAnimal.all.Count; i++)
            {
                SeaAnimal other = SeaAnimal.all[i];
                if (other.kind.id == "golfinho" && other.self.isAlive && (other.position - player.transform.position).sqrMagnitude < 400f) return true;
            }
            return false;
        }

        static bool Bleeds(PlayerAgent player) => player != null && player.vitals != null && (player.vitals.health01 < 0.45f || player.vitals.health01 < 0.85f && Time.time - player.vitals.lastDamageTime < 25f);

        static bool Lonely(PlayerAgent player)
        {
            if (SeaMap.ShoreAt(player.transform.position) < shoreGuard) return false;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent other = Game.players[i];
                if (other != player && other != null && other.isAlive && (other.transform.position - player.transform.position).sqrMagnitude < 196f) return false;
            }
            return true;
        }

        static bool Taken(SeaAnimal self, PlayerAgent prey)
        {
            for (int i = 0; i < SeaAnimal.all.Count; i++)
            {
                SeaAnimal other = SeaAnimal.all[i];
                if (other != self && other.manner is SharkManner shark && shark.prey == prey && shark.stage == Stage.Strike) return true;
            }
            return false;
        }

        bool Circle()
        {
            Vector3 center = prey.transform.position;
            Vector3 flat = Flat(at - center);
            float gap = flat.magnitude;
            float ring = Mathf.Lerp(15f, 9.5f, Mathf.Clamp01(clock / (warning * 1.6f)));
            animal.Show(SeaAnimal.stalking);
            animal.crest = animal.self.height * 0.6f;
            if (!warned && gap < 24f)
            {
                warned = true;
                clock = 0f;
                animal.WarnSwimmer(prey);
            }
            if (!warned) clock = 0f;
            Vector3 way = gap > 0.1f ? flat / gap : Vector3.forward;
            Vector3 point = center + Quaternion.Euler(0f, side * (gap < ring * 1.6f ? 48f : 14f), 0f) * way * ring;
            point.y = animal.Surface(0.36f);
            Swim(point, gap > 26f ? kind.run * 0.75f : kind.walk * 1.35f);
            bool ready = clock > warning + (bites == 0 ? 2f : 0f) && gap > 7f && gap < 18f;
            if (!ready || Taken(animal, prey)) return true;
            Set(Stage.Strike);
            animal.Cry(SfxId.SharkPass, 1f, 1.15f);
            return true;
        }

        bool Strike(float dt)
        {
            Vector3 chest = prey.transform.position + Vector3.up * 0.7f;
            Vector3 lead = prey.motor != null ? prey.motor.velocity * 0.25f : Vector3.zero;
            Vector3 point = chest + lead - Vector3.up * (animal.self.height * 0.5f);
            Vector3 gap = chest - animal.middle;
            float reach = kind.length * 0.42f + 1.5f;
            animal.crest = animal.self.height * 0.55f;
            if (gap.magnitude < reach + 1.6f) animal.Show(SeaAnimal.biting);
            Swim(point + Flat(gap).normalized * 3f, kind.run);
            if (!struck && animal.Bite(prey, 1.5f, animal.self.damage, true))
            {
                struck = true;
                bites++;
                clock = Mathf.Max(clock, 3.4f);
            }
            if (clock < (struck ? 3.9f : 4.4f)) return true;
            if (bites >= 4) Quit();
            else Set(Stage.Retreat);
            return true;
        }

        bool Retreat()
        {
            animal.Show(SeaAnimal.swimming);
            Away(prey != null ? prey.transform.position : at - animal.bearing, kind.run * 0.7f);
            if (clock < 6f) return true;
            side = -side;
            Set(prey != null ? Stage.Circle : Stage.Roam);
            return true;
        }
    }

    public sealed class OrcaManner : SeaManner
    {
        float lookClock = 3f;
        float peekClock;
        float peekWait = 25f;
        float leapWait = 20f;
        float ramRest;
        float huntRest = 20f;

        public override float peekPitch => 74f;
        protected override float cruise => 0.6f;
        protected override int blowsWanted => 2;
        protected override float blowGap => 3.6f;

        protected override bool Escape() => false;

        protected override bool Live(float dt)
        {
            lookClock -= dt;
            peekWait -= dt;
            leapWait -= dt;
            ramRest -= dt;
            huntRest -= dt;
            if (pod != null && pod.leaving) return base.Escape();
            if (Ram()) return true;
            if (Hunt()) return true;
            if (animal.phase.Value == SeaAnimal.peeking)
            {
                peekClock -= dt;
                animal.held = true;
                animal.crest = -animal.self.height * 0.2f;
                animal.aim = new Vector3(at.x, animal.Surface(0.9f), at.z);
                Vehicle boat = SeaRoom.NearestBoat(at, 50f, 0f);
                if (boat != null) animal.face = boat.transform.position - at;
                if (peekClock <= 0f) animal.Show(SeaAnimal.swimming);
                return true;
            }
            if (breathStage > 0) return false;
            if (peekWait <= 0f && SeaRoom.Depth(at) > kind.length * 0.8f)
            {
                peekWait = Random.Range(40f, 80f);
                if (SeaRoom.NearestBoat(at, 45f, 0f) == null && Random.value < 0.5f) return false;
                peekClock = Random.Range(4f, 6f);
                animal.Show(SeaAnimal.peeking);
                return true;
            }
            if (leapWait > 0f) return false;
            leapWait = Random.Range(pod != null && pod.rare ? 8f : 35f, pod != null && pod.rare ? 16f : 90f);
            return animal.Launch(6f, 7.4f);
        }

        bool Ram()
        {
            if (pod == null || pod.foe == null || Time.time > pod.foeUntil) return false;
            if (!SeaRoom.Swims(pod.foe) || (pod.foe.transform.position - at).sqrMagnitude > 3600f) return false;
            if (ramRest > 0f)
            {
                Away(pod.foe.transform.position, kind.run * 0.6f);
                animal.Show(SeaAnimal.swimming);
                return true;
            }
            Vector3 chest = pod.foe.transform.position + Vector3.up * 0.7f;
            animal.Show(SeaAnimal.biting);
            animal.crest = animal.self.height * 0.6f;
            Swim(chest - Vector3.up * (animal.self.height * 0.5f) + animal.bearing * 2f, kind.run);
            if (!animal.Bite(pod.foe, 1.9f, animal.self.damage, true)) return true;
            ramRest = 8f;
            pod.foeUntil = Mathf.Min(pod.foeUntil, Time.time + 12f);
            return true;
        }

        bool Hunt()
        {
            if (pod == null) return false;
            if (lookClock <= 0f)
            {
                lookClock = 1.2f;
                if (pod.prey != null && (!pod.prey.self.isAlive || !pod.prey.isWet || SeaRoom.Depth(pod.prey.position) < animal.self.height + 0.4f)) pod.prey = null;
                if (pod.prey == null && leads && huntRest <= 0f) pod.prey = Prey();
            }
            if (pod.prey == null) return false;
            int index = pod.IndexOf(animal);
            Vector3 target = pod.prey.middle;
            float gap = (target - animal.middle).magnitude;
            Vector3 flank = Quaternion.Euler(0f, index * 110f, 0f) * Flat(pod.prey.bearing).normalized;
            Vector3 point = gap > 16f ? target + flank * 7f : target;
            point.y -= animal.self.height * 0.5f;
            animal.crest = animal.self.height * 0.62f;
            animal.Show(gap < kind.length ? SeaAnimal.biting : SeaAnimal.swimming);
            Swim(point, kind.run * 0.85f);
            if ((target - (animal.middle + animal.bearing * (kind.length * 0.4f))).magnitude > 1.9f) return true;
            pod.prey.self.ApplyDamage(new DamageInfo(animal.self.damage * 2f, pod.prey.middle, animal.bearing, DamageSource.Melee).WithAttacker(AttackerKind.Enemy, animal.self.attackerId, 0));
            pod.prey = null;
            huntRest = Random.Range(150f, 260f);
            return true;
        }

        SeaAnimal Prey()
        {
            SeaAnimal best = null;
            float limit = 75f * 75f;
            for (int i = 0; i < SeaAnimal.all.Count; i++)
            {
                SeaAnimal other = SeaAnimal.all[i];
                if (other.kind.id != "foca" && other.kind.id != "pinguim" || !other.isWet || !other.self.isAlive || SeaRoom.Depth(other.position) < animal.self.height + 1f) continue;
                float gap = (other.position - at).sqrMagnitude;
                if (gap >= limit) continue;
                limit = gap;
                best = other;
            }
            return best;
        }
    }

    public sealed class NarwhalManner : SeaManner
    {
        float cross = 15f;
        float crossing;
        NarwhalManner partner;

        public override float peekPitch => 40f;
        protected override float blowGap => 3f;
        protected override int blowsWanted => 2;

        protected override bool Escape()
        {
            if (base.Escape())
            {
                crossing = 0f;
                return true;
            }
            PlayerAgent near = SeaRoom.NearestSwimmer(at, 13f);
            Vehicle boat = near == null ? SeaRoom.NearestBoat(at, 24f, 4f) : null;
            if (near == null && boat == null) return false;
            crossing = 0f;
            animal.Show(SeaAnimal.swimming);
            Away(near != null ? near.transform.position : boat.transform.position, kind.run * 0.8f);
            return true;
        }

        protected override bool Live(float dt)
        {
            if (crossing > 0f)
            {
                crossing -= dt;
                if (partner == null || partner.animal == null || !partner.animal.self.isAlive || partner.crossing <= 0f) crossing = 0f;
                if (crossing <= 0f)
                {
                    animal.Show(SeaAnimal.swimming);
                    cross = Random.Range(45f, 90f);
                    breath = breathEvery;
                    return false;
                }
                Cross();
                return true;
            }
            cross -= dt;
            if (cross > 0f || breathStage > 0 || pod == null || !leads) return false;
            cross = 12f;
            for (int i = 0; i < pod.members.Count; i++)
            {
                SeaAnimal other = pod.members[i];
                if (other == animal || !(other.manner is NarwhalManner twin) || (other.position - at).sqrMagnitude > 400f) continue;
                partner = twin;
                twin.partner = this;
                crossing = twin.crossing = Random.Range(16f, 24f);
                return true;
            }
            return false;
        }

        void Cross()
        {
            Vector3 other = partner.animal.position;
            Vector3 middle = (other + at) * 0.5f;
            Vector3 way = Flat(at - other);
            way = way.sqrMagnitude > 0.1f ? way.normalized : Vector3.forward;
            Vector3 seat = middle + way * (kind.length * 0.74f);
            seat.y = animal.Surface(0.45f);
            animal.crest = animal.self.height * 0.3f;
            animal.face = -way;
            if (Gap(seat) > 1.1f && animal.phase.Value != SeaAnimal.peeking)
            {
                Swim(seat, kind.walk);
                return;
            }
            animal.Show(SeaAnimal.peeking);
            animal.held = true;
            animal.aim = seat + Vector3.up * (Mathf.Sin(Time.time * 1.4f + animal.self.lookSeed % 5) * 0.25f);
            animal.face = Quaternion.Euler(0f, Mathf.Sin(Time.time * 1.1f) * 14f, 0f) * -way;
        }
    }

    public sealed class WhaleManner : SeaManner
    {
        float show = 30f;
        float slapClock;
        bool diving;
        float diveClock;
        int breaches;
        bool rising;
        float riseClock;

        protected override float cruise => 0.4f;
        protected override int blowsWanted => 3;
        protected override float blowGap => 5.5f;

        public override void Begin()
        {
            base.Begin();
            breaches = pod != null && pod.rare ? 3 : 1;
            if (pod == null || !pod.rare) return;
            show = Random.Range(5f, 9f);
            breath = 25f;
        }

        protected override bool Live(float dt)
        {
            show -= dt;
            if (diving) return Dive(dt);
            if (rising) return Rise(dt);
            if (slapClock > 0f)
            {
                slapClock -= dt;
                animal.held = true;
                animal.crest = animal.self.height * 0.6f;
                animal.aim = new Vector3(at.x, animal.Surface(0.3f), at.z);
                if (slapClock <= 0f) animal.Show(SeaAnimal.swimming);
                return true;
            }
            if (show > 0f || breathStage > 0) return false;
            if (breaches > 0 && Busy())
            {
                show = Random.Range(3f, 6f);
                return false;
            }
            if (breaches > 0 && SeaRoom.Depth(at) > animal.self.height + 3f)
            {
                breaches--;
                rising = true;
                riseClock = 0f;
                show = pod != null && pod.rare ? Random.Range(11f, 17f) : Random.Range(90f, 160f);
                return true;
            }
            show = Random.Range(40f, 80f);
            slapClock = 5f;
            animal.Show(SeaAnimal.slapping);
            return true;
        }

        bool Busy()
        {
            if (pod == null) return false;
            for (int i = 0; i < pod.members.Count; i++) if (pod.members[i] != animal && (pod.members[i].isLeaping || pod.members[i].manner is WhaleManner other && other.rising)) return true;
            return false;
        }

        bool Rise(float dt)
        {
            riseClock += dt;
            Vector3 ahead = at + Onward() * 20f;
            float bed = Mathf.Max(SeaRoom.Floor(ahead.x, ahead.z) + animal.Clearance(), animal.Under(DepthFor(kind)));
            bool low = riseClock < 4f && at.y > bed + 0.8f;
            ahead.y = low ? bed : animal.Surface(0f);
            Swim(ahead, low ? kind.walk * 1.4f : kind.run * 1.2f);
            if (low) return true;
            animal.crest = animal.self.height + 0.2f;
            if (at.y + animal.self.height < SeaRoom.Top(at) - 1.4f && riseClock < 10f) return true;
            rising = false;
            if (!animal.Launch(4.6f, Mathf.Clamp(6.5f + SeaRoom.Depth(at) * 0.18f, 7.6f, 9.6f)))
            {
                breaches++;
                show = 6f;
            }
            return true;
        }

        public override void Landed()
        {
            if (pod != null && pod.rare && breaches == 0) slapClock = 0f;
            show = Mathf.Max(show, 4f);
        }

        protected override void Breathed()
        {
            diving = SeaRoom.Depth(at) > animal.self.height * 2f;
            diveClock = 0f;
        }

        bool Dive(float dt)
        {
            diveClock += dt;
            Vector3 point = at + Onward() * 9f;
            point.y = Mathf.Max(SeaRoom.Floor(point.x, point.z) + animal.Clearance(), animal.Under(DepthFor(kind)));
            Swim(point, kind.walk * 1.3f);
            if (diveClock > 9f || at.y < point.y + 0.8f) diving = false;
            return true;
        }
    }
}
