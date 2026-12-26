using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public enum BossErrand : byte
    {
        None,
        Player,
        Base,
        Place
    }

    public struct RavagePose
    {
        public byte windup;
        public byte strike;
        public int fx;
        public float fxScale;
        public SfxId sound;
        public bool blaze;

        public RavagePose(byte windup, byte strike, int fx, float fxScale = 2.2f, SfxId sound = SfxId.BossSlam, bool blaze = false)
        {
            this.windup = windup;
            this.strike = strike;
            this.fx = fx;
            this.fxScale = fxScale;
            this.sound = sound;
            this.blaze = blaze;
        }
    }

    public abstract partial class BossBase
    {
        const float restSeconds = 24f;
        const float resumeSeconds = 3.5f;
        const float territoryStep = 6f;
        const float boredomSeconds = 55f;
        const float sulkSeconds = 45f;
        const float sulkRange = 24f;
        const float grudgeSeconds = 45f;
        const float stuckSeconds = 3.5f;
        const float repathSeconds = 7f;
        const float raidMemory = 900f;
        const float ravageStrength = 0.5f;
        const float siegeMercy = 0.6f;
        const float eventPatience = 120f;

        static readonly List<StructurePiece> ruins = new List<StructurePiece>(64);
        static readonly List<Vector3> raidedSpots = new List<Vector3>(16);
        static readonly List<float> raidedTimes = new List<float>(16);

        public float marchPace = 0.9f;

        public NetworkVariable<bool> eventBoss = new NetworkVariable<bool>(false);

        readonly List<Vector3> route = new List<Vector3>(32);
        bool pendingEvent;
        int routeIndex;
        float marchAt;
        float lastContact;
        float sulkUntil = -1f;
        float grudgeUntil = -1f;
        ulong grudgeId = DamageInfo.noClient;
        ulong snubbedId = DamageInfo.noClient;
        float snubbedUntil = -1f;
        BossErrand errand;
        ulong errandClient = DamageInfo.noClient;
        Vector3 errandPoint;
        string errandName;
        float repathAt;
        float stuckTimer;
        float bestGap;
        int stuckCount;
        float nextMarchRoar;
        float nextAnnounce;

        public bool isEvent => eventBoss.Value;
        public bool marches { get; private set; }
        public bool isMarching { get; private set; }
        public bool isRampaging { get; private set; }
        public BossErrand currentErrand => errand;
        public Vector3 errandTarget => errandPoint;
        public IReadOnlyList<Vector3> currentRoute => route;

        protected virtual bool fliesMarch => false;

        protected virtual RavagePose ravagePose => new RavagePose(animIdle, animIdle, -1);

        public void ServerMarkEvent()
        {
            pendingEvent = true;
            if (IsSpawned && IsServer) eventBoss.Value = true;
        }

        public void ServerSetMarching(bool value)
        {
            if (!IsServer) return;
            marches = value;
            marchAt = Time.time + restSeconds;
        }

        public void ServerMarchNow()
        {
            if (!IsServer) return;
            marches = true;
            marchAt = 0f;
        }

        public static bool HasOwnerOnline(StructurePiece piece)
        {
            if (piece == null) return false;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i] != null && players[i].IsSpawned && !string.IsNullOrEmpty(piece.ownerDisplayName) && BuildingSystem.IsAlly(piece, players[i])) return true;
            }
            return false;
        }

        void MarchTick(float dt)
        {
            float now = Time.time;
            if (currentTarget != null)
            {
                noTargetTime = 0f;
                if (marches && now - lastContact > boredomSeconds) Sulk(now);
                return;
            }
            noTargetTime += dt;
            if (noTargetTime > 90f) damageByName.Clear();
            if (isEvent && noTargetTime > eventPatience) ServerVanish();
        }

        void Sulk(float now)
        {
            snubbedId = currentTarget.OwnerClientId;
            snubbedUntil = now + 120f;
            sulkUntil = now + sulkSeconds;
            SetTarget(null);
            marchAt = 0f;
        }

        void NoteContact() => lastContact = Time.time;

        void NoteAttacker(PlayerAgent attacker)
        {
            NoteContact();
            if (attacker.OwnerClientId == snubbedId) snubbedUntil = -1f;
            sulkUntil = -1f;
            grudgeId = attacker.OwnerClientId;
            grudgeUntil = Time.time + grudgeSeconds;
            if (!marches || currentTarget != null) return;
            marchAt = 0f;
            if (errand != BossErrand.Player || errandClient != grudgeId) repathAt = 0f;
            if (errand != BossErrand.Player || errandClient != grudgeId) errand = BossErrand.None;
        }

        bool Sulking(Vector3 position) => Time.time < sulkUntil && PlanarDistance(position, transform.position) > sulkRange;

        void MoveTerritory(bool force)
        {
            if (!marches) return;
            Vector3 here = transform.position;
            if (!force && PlanarDistance(here, arenaPosition.Value) < territoryStep) return;
            here.y = GroundHeight(here);
            arenaPosition.Value = here;
            homeSpot = here;
            hasHome = true;
        }

        protected virtual void OnMarchStart()
        {
        }

        IEnumerator Idle()
        {
            if (!marches) return ReturnHome();
            float wait = Mathf.Max(marchAt - Time.time, noTargetTime < resumeSeconds ? resumeSeconds - noTargetTime : 0f);
            return wait > 0f ? Rest(Mathf.Min(wait, 0.5f)) : March();
        }

        IEnumerator Rest(float seconds)
        {
            float timer = 0f;
            while (timer < seconds && currentTarget == null && isAlive)
            {
                OnIdle(false);
                timer += Time.deltaTime;
                yield return null;
            }
        }

        IEnumerator March()
        {
            isMarching = true;
            if (exposed.Value) exposed.Value = false;
            OnMarchStart();
            MoveTerritory(true);
            nextMarchRoar = Time.time + Random.Range(12f, 20f);
            while (isAlive && currentTarget == null && marches)
            {
                if (errand == BossErrand.None || !ErrandHolds())
                {
                    if (!ChooseErrand())
                    {
                        yield return Rest(2f);
                        continue;
                    }
                    AnnounceErrand();
                }
                if (errand == BossErrand.Player && Time.time >= repathAt) TrackPrey();
                if (routeIndex >= route.Count)
                {
                    yield return Arrive();
                    errand = BossErrand.None;
                    continue;
                }
                Vector3 waypoint = route[routeIndex];
                float gap = PlanarDistance(transform.position, waypoint);
                if (gap < Mathf.Max(5f, radius * 0.9f))
                {
                    routeIndex++;
                    bestGap = float.MaxValue;
                    stuckTimer = 0f;
                    continue;
                }
                yield return MarchStep(waypoint, Time.time < grudgeUntil ? marchPace * 1.25f : marchPace);
                MoveTerritory(false);
                if (Time.time >= nextMarchRoar)
                {
                    nextMarchRoar = Time.time + Random.Range(24f, 40f);
                    Roar();
                }
                if (WatchProgress(waypoint)) yield return Vault();
            }
            isMarching = false;
            isRampaging = false;
            OnIdle(false);
        }

        protected virtual IEnumerator MarchStep(Vector3 waypoint, float pace)
        {
            float timer = 0f;
            while (timer < 0.4f && isAlive && currentTarget == null)
            {
                MoveTowards(waypoint, pace, Time.deltaTime);
                OnIdle(true);
                timer += Time.deltaTime;
                yield return null;
            }
        }

        protected virtual IEnumerator Vault()
        {
            if (routeIndex >= route.Count) yield break;
            Vector3 way = route[routeIndex] - transform.position;
            way.y = 0f;
            float distance = Mathf.Min(way.magnitude, 14f + radius * 1.5f + 5f * (stuckCount % 3));
            if (distance < 1f) yield break;
            OnIdle(false);
            PlaySound(SfxId.EnemyGrowl, center, 0.8f, 0.5f);
            yield return Rest(0.35f);
            yield return Leap(transform.position + way.normalized * distance, 0.7f + distance * 0.02f, 5f + height * 0.35f);
            if (!isAlive) yield break;
            Vector3 ground = Ground(transform.position);
            PlaySharedFx(BossSharedFx.Dust, ground, Mathf.Max(2f, radius * 0.5f));
            PlaySound(SfxId.BossSlam, ground, 0.7f, 1.1f);
            ShakePlayers(ground, 45f, 0.3f);
        }

        bool WatchProgress(Vector3 waypoint)
        {
            float gap = PlanarDistance(transform.position, waypoint);
            if (gap < bestGap - 1.2f)
            {
                bestGap = gap;
                stuckTimer = Time.time;
                return false;
            }
            if (stuckTimer <= 0f) stuckTimer = Time.time;
            if (Time.time - lastPushTime < 1.5f && Time.time - stuckTimer < stuckSeconds * 4f || Time.time - stuckTimer < stuckSeconds) return false;
            BossRoute.Shun(transform.position + (waypoint - transform.position).normalized * 9f, 80f);
            stuckTimer = 0f;
            bestGap = float.MaxValue;
            stuckCount++;
            if (stuckCount % 5 == 0) Unstick();
            if (!PlanRoute(errandPoint)) errand = BossErrand.None;
            return !ownsHeight && errand != BossErrand.None;
        }

        bool PlanRoute(Vector3 goal)
        {
            errandPoint = goal;
            routeIndex = 0;
            bestGap = float.MaxValue;
            stuckTimer = 0f;
            repathAt = Time.time + repathSeconds;
            if (!fliesMarch) return BossRoute.Find(transform.position, goal, route);
            route.Clear();
            route.Add(goal);
            return true;
        }

        bool ErrandHolds()
        {
            if (errand != BossErrand.Player) return true;
            PlayerAgent prey = Game.FindPlayer(errandClient);
            return CanHunt(prey);
        }

        bool CanHunt(PlayerAgent player)
        {
            if (player == null || !player.IsSpawned || !player.isAlive || InSafeZone(player.transform.position)) return false;
            return player.OwnerClientId != snubbedId || Time.time >= snubbedUntil;
        }

        void TrackPrey()
        {
            PlayerAgent prey = Game.FindPlayer(errandClient);
            repathAt = Time.time + repathSeconds;
            if (prey == null || PlanarDistance(prey.transform.position, errandPoint) < 18f) return;
            if (!PlanRoute(prey.transform.position)) errand = BossErrand.None;
        }

        bool ChooseErrand()
        {
            errand = BossErrand.None;
            if (Time.time < grudgeUntil && TryHunt(Game.FindPlayer(grudgeId))) return true;
            float roll = Random.value;
            if (roll < 0.6f && TryHuntAny()) return true;
            if (roll < 0.85f && TryRaid()) return true;
            return TryPlace() || TryHuntAny() || TryRaid();
        }

        bool TryHunt(PlayerAgent player)
        {
            if (!CanHunt(player) || !PlanRoute(player.transform.position)) return false;
            errand = BossErrand.Player;
            errandClient = player.OwnerClientId;
            errandName = player.displayName;
            return true;
        }

        bool TryHuntAny()
        {
            List<PlayerAgent> players = Game.players;
            float total = 0f;
            for (int i = 0; i < players.Count; i++)
            {
                if (CanHunt(players[i])) total += 1f / (120f + PlanarDistance(players[i].transform.position, transform.position));
            }
            if (total <= 0f) return false;
            float roll = Random.value * total;
            PlayerAgent pick = null;
            for (int i = 0; i < players.Count && roll > 0f; i++)
            {
                if (!CanHunt(players[i])) continue;
                pick = players[i];
                roll -= 1f / (120f + PlanarDistance(pick.transform.position, transform.position));
            }
            return TryHunt(pick);
        }

        bool TryRaid()
        {
            BuildingSystem building = Game.building;
            if (building == null) return false;
            StructurePiece pick = null;
            int seen = 0;
            IReadOnlyList<ClaimFlag> flags = building.claimFlags;
            for (int i = 0; i < flags.Count; i++)
            {
                if (flags[i] != null && flags[i].isActiveClaim && Raidable(flags[i].structure) && Random.Range(0, ++seen) == 0) pick = flags[i].structure;
            }
            if (pick == null)
            {
                IReadOnlyList<Bed> beds = building.allBeds;
                for (int i = 0; i < beds.Count; i++)
                {
                    StructurePiece piece = beds[i] != null && beds[i].isUsable ? beds[i].GetComponent<StructurePiece>() : null;
                    if (Raidable(piece) && Random.Range(0, ++seen) == 0) pick = piece;
                }
            }
            return ServerRaid(pick);
        }

        public bool ServerRaid(StructurePiece piece)
        {
            if (!IsServer || piece == null || !PlanRoute(piece.transform.position)) return false;
            errand = BossErrand.Base;
            errandName = piece.ownerDisplayName;
            return true;
        }

        static bool Buried(Vector3 position)
        {
            TerrainGenerator terrain = Game.terrain;
            return terrain != null && terrain.isGenerated && terrain.IsCaveFootprint(position.x, position.z) && position.y < terrain.GetHeight(position.x, position.z) - 2f;
        }

        static bool Raidable(StructurePiece piece)
        {
            if (piece == null || !piece.isAlive || !HasOwnerOnline(piece) || InSafeZone(piece.transform.position) || Buried(piece.transform.position) || !BossRoute.TryNearestOpen(piece.transform.position, 5, out _)) return false;
            for (int i = raidedSpots.Count - 1; i >= 0; i--)
            {
                if (Time.time - raidedTimes[i] > raidMemory)
                {
                    raidedSpots.RemoveAt(i);
                    raidedTimes.RemoveAt(i);
                    continue;
                }
                if (PlanarDistance(raidedSpots[i], piece.transform.position) < 40f) return false;
            }
            return true;
        }

        bool TryPlace()
        {
            PoiGenerator pois = Game.pois;
            if (pois == null) return false;
            IReadOnlyList<PoiInfo> list = pois.pois;
            for (int attempt = 0; attempt < 10 && list.Count > 0; attempt++)
            {
                PoiInfo poi = list[Random.Range(0, list.Count)];
                float distance = PlanarDistance(poi.position, transform.position) - poi.radius;
                if (poi.kind == PoiKind.Trader || poi.kind == PoiKind.BossArena || distance < 90f || distance > 520f) continue;
                Vector3 side = transform.position - poi.position;
                side.y = 0f;
                if (!PlanRoute(poi.position + side.normalized * (poi.radius + 9f))) continue;
                errand = BossErrand.Place;
                errandName = poi.name;
                return true;
            }
            return false;
        }

        void AnnounceErrand()
        {
            if (Game.chat == null || Time.time < nextAnnounce) return;
            nextAnnounce = Time.time + 45f;
            switch (errand)
            {
                case BossErrand.Player:
                    Game.chat.ServerAnnounce(displayName + " farejou " + errandName + " e está a caminho.");
                    break;
                case BossErrand.Base:
                    Game.chat.ServerAnnounce(displayName + " marcha para a base de " + errandName + ". Defendam!");
                    break;
                case BossErrand.Place:
                    Game.chat.ServerAnnounce(displayName + " saiu andando em direção a: " + errandName + ".");
                    break;
            }
        }

        IEnumerator Arrive()
        {
            if (errand == BossErrand.Player)
            {
                Roar();
                yield return Rest(2f);
                PlayerAgent prey = Game.FindPlayer(errandClient);
                if (currentTarget != null || prey == null) yield break;
                snubbedId = errandClient;
                snubbedUntil = Time.time + 60f;
                yield break;
            }
            bool siege = errand == BossErrand.Base;
            if (siege)
            {
                raidedSpots.Add(errandPoint);
                raidedTimes.Add(Time.time);
            }
            yield return Rampage(errandPoint, siege ? 34f : 14f, siege);
        }

        IEnumerator Rampage(Vector3 focus, float seconds, bool siege)
        {
            isRampaging = true;
            OnIdle(false);
            Roar();
            yield return Rest(1.6f);
            if (Game.enemies != null) Game.enemies.ServerRally(transform.position, siege ? 4 : 3);
            float until = Time.time + seconds;
            int whole = -1;
            while (isAlive && currentTarget == null && Time.time < until)
            {
                int standing = 0;
                StructurePiece prey = siege ? NearestRuin(focus, out standing) : null;
                whole = Mathf.Max(whole, standing);
                if (siege && (prey == null || standing < whole * siegeMercy)) break;
                Vector3 point = prey != null ? prey.transform.position : transform.position + Quaternion.Euler(0f, Random.Range(-70f, 70f), 0f) * forward * (radius + 6f);
                float approach = Time.time + 4f;
                while (isAlive && currentTarget == null && Time.time < approach && PlanarDistance(point, transform.position) > radius + 3.5f) yield return MarchStep(point, 1f);
                MoveTerritory(false);
                OnIdle(false);
                if (!isAlive || currentTarget != null) break;
                yield return Ravage(Ground(point));
                yield return Rest(0.7f);
            }
            isRampaging = false;
        }

        void CrushVehicles(Vector3 middle, Vector3 half, float amount)
        {
            int count = Physics.OverlapBoxNonAlloc(middle, half, bodyHits, Yaw(forward), 1 << Layers.vehicleHull, QueryTriggerInteraction.Collide);
            IDamageable last = null;
            for (int i = 0; i < count; i++)
            {
                var vehicle = bodyHits[i].GetComponentInParent<IDamageable>();
                if (vehicle == null || vehicle == last || !vehicle.isAlive || !(vehicle is Component part) || part is BossBase || part is StructurePiece) continue;
                last = vehicle;
                Vector3 push = part.transform.position - transform.position;
                push.y = 0f;
                DamageSystem.Apply(vehicle, new DamageInfo(amount, bodyHits[i].bounds.center, push.sqrMagnitude > 0.001f ? push.normalized : forward, DamageSource.Boss).WithAttacker(AttackerKind.Enemy, NetworkObjectId, 0));
            }
        }

        StructurePiece NearestRuin(Vector3 focus, out int standing)
        {
            standing = 0;
            BuildingSystem building = Game.building;
            if (building == null) return null;
            building.QueryNearby(focus, 24f, ruins);
            StructurePiece best = null;
            float nearest = float.MaxValue;
            for (int i = 0; i < ruins.Count; i++)
            {
                StructurePiece piece = ruins[i];
                if (piece == null || !piece.isAlive || !HasOwnerOnline(piece)) continue;
                float distance = PlanarDistance(piece.transform.position, transform.position) + Mathf.Abs(piece.transform.position.y - transform.position.y);
                standing++;
                if (distance >= nearest) continue;
                nearest = distance;
                best = piece;
            }
            ruins.Clear();
            return best;
        }

        protected virtual IEnumerator Ravage(Vector3 point)
        {
            RavagePose pose = ravagePose;
            Vector3 direction = point - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude < 1f) direction = forward;
            float blow = 4.5f + radius * 0.6f;
            Vector3 impact = Ground(transform.position + direction.normalized * Mathf.Min(direction.magnitude, radius + 4f));
            float windup = Mathf.Max(1.5f, CircleEscape(blow));
            TelegraphCircle(impact, blow, windup);
            SetAnimState(pose.windup);
            float timer = 0f;
            while (timer < windup && isAlive)
            {
                FaceDirection(direction, Time.deltaTime, 1.6f);
                timer += Time.deltaTime;
                yield return null;
            }
            if (!isAlive) yield break;
            SetAnimState(pose.strike);
            RavageBlow(impact, blow, pose);
            yield return Wait(1f);
            SetAnimState(animIdle);
        }

        protected void RavageBlow(Vector3 impact, float blow, RavagePose pose)
        {
            ImpactWorld(impact, blow, ravageStrength);
            DamageCircle(impact, blow, baseDamage, false, 8f);
            Shockwave(impact, blow + 9f, 10f, baseDamage * 0.4f);
            PlayFx(pose.fx, impact, pose.fxScale);
            PlaySharedFx(BossSharedFx.Dust, impact, Mathf.Max(2f, radius * 0.6f));
            PlaySound(pose.sound, impact, 1f, 0.75f);
            ShakePlayers(impact, 55f, 0.7f);
            if (pose.blaze) FireSystem.ServerBlaze(impact, 3f, 6f);
        }
    }
}
