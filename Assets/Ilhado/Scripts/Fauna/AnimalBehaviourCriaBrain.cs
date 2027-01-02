using UnityEngine;

namespace Ilhado
{
    public partial class AnimalBehaviour
    {
        const float ropeLength = 2.8f;
        const float ropeLimit = 13f;
        const float ropeCast = 10.5f;
        const float troughRange = 20f;
        const float followGap = 3.4f;
        const float penCheck = 4f;

        PlayerAgent leader;
        PlayerAgent caller;
        float callUntil;
        float tugClock;
        float ropeStrain;
        float eatAt;
        float dry = 20f;
        float wanderAt;
        float penAt;
        Vector3 wanderPoint;
        bool wandering;
        IAnimalTrough trough;

        public PlayerAgent leaderNow => isLeashed ? Game.FindPlayer(leashShown.Value - 1) : null;
        public bool isCalled => caller != null && Time.time < callUntil;

        void TendSpawned()
        {
            if (!IsServer) return;
            fed = Random.Range(45f, 75f);
            joy = Random.Range(45f, 65f);
            age = isYoung ? 0f : kind.grownDays;
            product = Random.Range(0.2f, 0.9f);
            if (coats != null && coats.Length > 1) coatShown.Value = (byte)Random.Range(0, coats.Length);
            ShowCare();
        }

        void TendDespawned()
        {
            DropLook();
            DropRider();
        }

        public PlayerAgent leadBy => leader;

        public bool ServerLead(PlayerAgent player)
        {
            if (!IsServer) return false;
            if (player == null)
            {
                if (leader != null && isTamed) SetHome(transform.position);
                leader = null;
                leashShown.Value = 0;
                return true;
            }
            if (!kind.farmed || isRidden || isPerched || isTamed && !IsMine(player)) return false;
            leader = player;
            ropeStrain = 0f;
            tugClock = 0f;
            leashShown.Value = player.OwnerClientId + 1;
            followShown.Value = false;
            return true;
        }

        [Unity.Netcode.Rpc(Unity.Netcode.SendTo.Server, InvokePermission = Unity.Netcode.RpcInvokePermission.Everyone)]
        public void LassoRpc(Unity.Netcode.RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || !player.isAlive || !Holds(player, lassoId) || isLeashed || !InHand(player, ropeCast)) return;
            ServerLead(player);
        }

        public void ServerCall(PlayerAgent player, float seconds)
        {
            if (!IsServer || isRidden || isLeashed) return;
            caller = player;
            callUntil = Time.time + seconds;
        }

        bool IsTempted(out PlayerAgent giver)
        {
            giver = null;
            if (isTamed && !enemy.isAlive || Time.time < grudgeUntil) return false;
            PlayerAgent near = NearestPlayer(transform.position, kind.flies ? 15f : isTamed ? 9f : 7f);
            if (near == null || !Eats(HeldBy(near)) || isTamed && !IsMine(near)) return false;
            bool gentle = bond >= calmTrust || kind.temper == AnimalTemper.Calm || near.motor != null && !near.motor.isSprinting;
            if (!gentle) return false;
            giver = near;
            return true;
        }

        public void ServerStalkPrey(AnimalBehaviour other)
        {
            if (!IsServer || !isAlive) return;
            if (other != null) BeginStalk(null, other);
            else GiveUp(60f);
        }

        void TendDied()
        {
            if (!IsServer) return;
            if (isSaddled) WorldItem.ServerSpawn(new ItemStack(Game.items.IndexOf(saddleId), 1), transform.position + Vector3.up * 0.6f);
            leader = null;
            leashShown.Value = 0;
            perchShown.Value = 0;
            if (isTamed) AnimalFarm.TellOwners(this, shownName + " morreu.", true);
        }

        protected virtual bool inAir => false;

        protected virtual bool TendAir(Vector3 goal, float gap) => false;

        protected virtual void TendLanded() { }

        static Vector3 Beside(PlayerAgent player)
        {
            Vector3 point = player.transform.position + player.transform.forward * 1.1f + player.transform.right * 0.6f;
            return GroundBelow(point);
        }

        public bool ServerMayBeHunted() => !isTamed || AnimalFarm.preyNow == this;

        bool TendServer(float dt, Vector3 position, ref Vector3 desired)
        {
            desired = Vector3.zero;
            if (!kind.farmed) return false;
            if (HoldRider(position) || HoldPerch()) return true;
            if (inAir) return false;
            if (TendLeash(dt, position, ref desired)) return true;
            if (Time.time < tendUntil) return true;
            if (isCalled)
            {
                float gap = Planar(caller.transform.position, position);
                if (caller.isAlive && gap > 3f)
                {
                    if (TendAir(Beside(caller), gap)) return true;
                    desired = Go(position, caller.transform.position, gap > 12f ? kind.run : kind.run * 0.5f, dt);
                    Enter(AnimalState.Led);
                    return true;
                }
                caller = null;
                SetHome(position);
                Linger(AnimalState.Idle, 6f);
                return true;
            }
            if (Time.time < grudgeUntil) return false;
            if (IsTempted(out PlayerAgent giver))
            {
                float gap = Planar(giver.transform.position, position);
                if (TendAir(Beside(giver), gap)) return true;
                enemy.Face(giver.transform.position - position);
                if (gap > 1.5f + kind.length * 0.5f) desired = Go(position, giver.transform.position, kind.walk, dt);
                Enter(AnimalState.Curious);
                return true;
            }
            if (!isTamed) return false;
            if (TendMeal(dt, position, ref desired)) return true;
            if (follows && TendFollow(dt, position, ref desired)) return true;
            return TendHome(dt, position, ref desired);
        }

        bool TendLeash(float dt, Vector3 position, ref Vector3 desired)
        {
            if (leashShown.Value == 0) return false;
            if (leader == null || !leader.isAlive || !leader.IsSpawned || !CarriesRope(leader))
            {
                ServerLead(null);
                return false;
            }
            Vector3 way = Flat(leader.transform.position - position);
            float gap = way.magnitude;
            bool wild = !isTamed && bond < calmTrust;
            if (gap > ropeLimit || ropeStrain >= 1f)
            {
                Tell(leader, ropeStrain >= 1f ? shownName + " deu um tranco e escapou da corda." : "A corda esticou demais e soltou.", true);
                ServerLead(null);
                if (wild) grudgeUntil = Time.time + 12f;
                return false;
            }
            Enter(AnimalState.Led);
            tugClock += dt;
            bool tugs = wild && Mathf.Repeat(tugClock, 3.4f) < 1.1f;
            if (wild)
            {
                ropeStrain = Mathf.Max(0f, ropeStrain + dt * (tugs && gap > ropeLength + 1.5f ? 0.42f : -0.16f));
                bond = Mathf.Min(calmTrust, bond + dt * 1.6f);
                if (bond >= calmTrust) Tell(leader, shownName + " cansou de puxar e resolveu ir com você.", false);
                Put(trustShown, bond);
            }
            if (tugs && gap < ropeLength + 3f)
            {
                desired = -way.normalized * (kind.run * 0.45f);
                return true;
            }
            if (gap > ropeLength + kind.length * 0.4f)
            {
                float pace = Mathf.Lerp(kind.walk * 1.2f, kind.run, Mathf.InverseLerp(ropeLength, ropeLength + 5f, gap));
                desired = Go(position, leader.transform.position, Mathf.Min(pace, Mathf.Max(kind.run * 0.8f, 6.5f)), dt);
            }
            else enemy.Face(leader.motor != null ? leader.motor.velocity.sqrMagnitude > 0.5f ? leader.motor.velocity : way : way);
            CheckPen(position);
            return true;
        }

        static bool CarriesRope(PlayerAgent player) => player.inventory != null && player.inventory.ServerCount(Game.items.IndexOf(lassoId)) > 0;

        void CheckPen(Vector3 position)
        {
            if (Time.time < penAt) return;
            penAt = Time.time + penCheck;
            FarmPen pen = FarmFences.PenAt(position);
            bool inside = pen != null && pen.closed;
            ServerMark(pennedTrait, isTamed && inside);
            if (!inside || isTamed || leader == null || bond < calmTrust) return;
            PlayerAgent keeper = leader;
            ServerTame(keeper);
            followShown.Value = false;
        }

        bool TendMeal(float dt, Vector3 position, ref Vector3 desired)
        {
            if (trough == null)
            {
                bool hungry = fed < 62f;
                bool thirsty = dry > 45f;
                if (!hungry && !thirsty || Time.time < eatAt) return false;
                eatAt = Time.time + 5f;
                if (hungry) trough = AnimalTroughs.NearestFood(position, troughRange, kind);
                if (trough == null && thirsty) trough = AnimalTroughs.NearestWater(position, troughRange, kind);
                if (trough == null) return false;
            }
            bool sated = !(trough is Object thing && thing == null) && (trough.isWater ? dry < 8f : fed >= 97f);
            if (sated || trough is Object gone && gone == null || !trough.Offers(kind))
            {
                trough = null;
                eatAt = Time.time + 3f;
                return false;
            }
            Vector3 mouth = trough.mouth;
            Vector3 goal = trough is FarmTrough farm ? farm.EatPoint(position) : mouth;
            if (Planar(goal, position) > 0.75f && Planar(mouth, position) > kind.length * 0.5f + 0.5f)
            {
                desired = Go(position, goal, kind.walk * 1.3f, dt);
                Enter(AnimalState.Roam);
                if (Time.time > eatAt + 25f)
                {
                    trough = null;
                    eatAt = Time.time + 20f;
                }
                return true;
            }
            enemy.Face(mouth - position);
            Enter(trough.isWater ? AnimalState.Drink : AnimalState.Graze);
            if (Time.time < mealAt + 2.5f) return true;
            mealAt = Time.time;
            bool water = trough.isWater;
            if (!trough.ServerTake(kind))
            {
                trough = null;
                return true;
            }
            if (water) dry = Mathf.Max(0f, dry - 40f);
            else fed = Mathf.Min(100f, fed + 30f);
            joy = Mathf.Min(100f, joy + 2f);
            ShowCare();
            return true;
        }

        bool TendFollow(float dt, Vector3 position, ref Vector3 desired)
        {
            PlayerAgent friend = null;
            float limit = 45f * 45f;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || !player.isAlive || !IsOwnedBy(player)) continue;
                float away = (player.transform.position - position).sqrMagnitude;
                if (away >= limit) continue;
                limit = away;
                friend = player;
            }
            if (friend == null) return false;
            float gap = Mathf.Sqrt(limit);
            if (gap < followGap + kind.length * 0.5f)
            {
                Enter(AnimalState.Idle);
                return true;
            }
            SetHome(position);
            if (TendAir(Beside(friend), gap)) return true;
            desired = Go(position, friend.transform.position, gap > 14f ? kind.run : Mathf.Lerp(kind.walk, kind.run * 0.6f, Mathf.InverseLerp(4f, 12f, gap)), dt);
            Enter(AnimalState.Led);
            return true;
        }

        bool TendHome(float dt, Vector3 position, ref Vector3 desired)
        {
            CheckPen(position);
            if (wandering)
            {
                if (Planar(wanderPoint, position) > 0.9f && Time.time < wanderAt)
                {
                    desired = Go(position, wanderPoint, kind.walk, dt);
                    Enter(AnimalState.Roam);
                    return true;
                }
                wandering = false;
                wanderAt = Time.time + Random.Range(4f, 12f);
                bool night = Game.world != null && Game.world.isNight;
                ServerStay(night ? AnimalState.Sleep : Random.value < 0.6f ? AnimalState.Graze : Random.value < 0.5f ? AnimalState.Rest : AnimalState.Idle, wanderAt - Time.time);
                return true;
            }
            if (Time.time < wanderAt) return true;
            FarmPen pen = FarmFences.PenAt(position);
            Vector2 ring = Random.insideUnitCircle * 7f;
            wanderPoint = pen != null && pen.closed ? pen.RandomPoint() : homeSpot + new Vector3(ring.x, 0f, ring.y);
            wandering = true;
            wanderAt = Time.time + 14f;
            return true;
        }

        public void ServerAge(float days, bool kept)
        {
            if (!IsServer || !enemy.isAlive || !kind.farmed || !isTamed) return;
            float hunger = days * 62f * (kept ? 1f : 0.25f);
            fed = Mathf.Max(kept ? 0f : Mathf.Min(fed, 15f), fed - hunger);
            dry = Mathf.Min(100f, dry + days * 70f);
            joy = Mathf.MoveTowards(joy, fed < 20f ? 10f : dry > 95f ? 42f : dry < 70f ? 68f : 55f, days * 30f);
            breedRest = Mathf.Max(0f, breedRest - days);
            bool full = fed > 25f;
            if (isYoung)
            {
                if (full) age += days;
                if (age >= kind.grownDays) AnimalFarm.ServerGrow(this);
            }
            else if (!string.IsNullOrEmpty(kind.product) && full && product < 1f)
            {
                product = Mathf.Min(1f, product + days / Mathf.Max(0.05f, kind.productDays) * (joy > 70f ? 1.25f : 1f));
                if (shornShown.Value && product > 0.55f) shornShown.Value = false;
                if (product >= 1f) Yield();
            }
            else if (product >= 1f && !hasProduct) Yield();
            if (carrying >= 0f && full)
            {
                carrying += days;
                if (carrying >= AnimalFarm.carryDays) AnimalFarm.ServerBirth(this);
            }
            ShowCare();
        }

        void Yield()
        {
            if (kind.product == "ovo")
            {
                IAnimalTrough nest = AnimalTroughs.NearestNest(transform.position, troughRange);
                if (nest != null && nest.ServerLay(kind.product, 1))
                {
                    product = 0f;
                    ServerMark(productTrait, false);
                    return;
                }
            }
            ServerMark(productTrait, true);
        }

        public int mateCoat { get; private set; } = -1;

        public void ServerConceive(AnimalBehaviour mate)
        {
            carrying = 0f;
            mateCoat = mate != null && mate.id == id ? mate.coatShown.Value : -1;
            ShowCare();
        }

        public void ServerRestBreeding(float days)
        {
            carrying = -1f;
            breedRest = days;
            fed = Mathf.Max(20f, fed - 20f);
            ShowCare();
        }
    }
}
