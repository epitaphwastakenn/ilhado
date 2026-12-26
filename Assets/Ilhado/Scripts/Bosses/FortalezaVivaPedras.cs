using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class FortalezaViva
    {
        enum StoneMode : byte
        {
            Set,
            Flying,
            Resting,
            Called,
            Homing
        }

        struct Stone
        {
            public Vector3 from;
            public Quaternion fromTurn;
            public Vector3 to;
            public Quaternion toTurn;
            public bool home;
        }

        const int stoneCount = 5;
        const int drumsPerLeg = 6;
        const float raisedAngle = 124f;
        const float homeSeconds = 0.42f;
        const float homeStagger = 0.085f;

        static readonly int[] stoneDrums = { 0, 1, 2, 3, 5 };
        static readonly float[] stoneHeights = { 1.05f, 1.72f, 0.95f, 1.66f, 1.2f };

        public Transform[] drums = new Transform[0];
        public Collider[] drumShells = new Collider[0];
        public Transform[] ballistas = new Transform[2];
        public Transform[] arms = new Transform[2];
        public Transform[] darts = new Transform[2];
        public Transform[] sights = new Transform[2];
        public Renderer[] sightRenderers = new Renderer[2];
        public Transform[] sentinels = new Transform[3];
        public Transform[] sentinelArms = new Transform[3];
        public Transform[] sentinelHelms = new Transform[3];
        public FortalezaVirote boltPrefab;
        public FortalezaPedra rockPrefab;

        readonly Stone[] stones = new Stone[stoneCount];
        readonly bool[] stonesHold = new bool[2];
        Vector3[] drumRest;
        StoneMode stoneMode;
        float stoneClock;
        float stoneFlight = 1.2f;
        int crumbleLeg;
        float crumbleSide = 1f;
        Vector3 crumbleWay = Vector3.forward;
        float crumbleWindup = 1.7f;
        float bend;
        readonly ulong[] sightTargets = { DamageInfo.noClient, DamageInfo.noClient };
        readonly float[] sightUntil = new float[2];
        readonly bool[] sightLocked = new bool[2];
        readonly Vector3[] sightPoints = new Vector3[2];
        readonly float[] reloaded = new float[2];
        readonly float[] recoil = new float[2];
        readonly float[] sentinelThrow = { -10f, -10f, -10f };
        Quaternion[] sentinelRest;
        MaterialPropertyBlock sightBlock;
        bool hatGone;
        float hatClock;
        Vector3 hatSpeed;
        Vector3 hatSpin;
        Vector3 hatPlace;
        Quaternion hatTurn;
        bool hatLanded;

        void PrepareStones()
        {
            drumRest = new Vector3[drums.Length];
            for (int i = 0; i < drums.Length; i++) drumRest[i] = drums[i].localPosition;
            sentinelRest = System.Array.ConvertAll(sentinels, item => item != null ? item.localRotation : Quaternion.identity);
            if (!inPhaseTwo) return;
            hatGone = true;
            hat.gameObject.SetActive(false);
            crater.gameObject.SetActive(true);
        }

        void PrepareAims()
        {
            for (int i = 0; i < sights.Length; i++) if (sights[i] != null) sights[i].gameObject.SetActive(false);
        }

        void BendLeg(int index, Vector3 hip, ref Vector3 knee, ref Quaternion beam, ref Quaternion tall)
        {
            if (index != crumbleLeg) return;
            byte state = shownState;
            bool bent = state == stateHeave || state == stateFall || state == stateKneel || state == stateRecall;
            float dt = Time.deltaTime;
            bend = bent ? Mathf.MoveTowards(bend, 1f, dt * 5f) : Mathf.MoveTowards(bend, 0f, dt * (state == stateGather ? 1.6f : 3f));
            stonesHold[index] = bent;
            if (bend <= 0.001f) return;
            float heave = state == stateHeave ? Smooth(animStateTime / Mathf.Max(0.4f, crumbleWindup - 0.25f)) : 1f;
            float fall = state == stateHeave ? 0f : state == stateFall ? Mathf.Pow(Mathf.Clamp01(animStateTime / 0.24f), 2f) : 1f;
            float angle = Mathf.Lerp(Mathf.Lerp(0f, raisedAngle, heave), 90f, fall) + (state == stateHeave ? 2.5f * Mathf.Sin(clock * 31f) * heave : 0f);
            Vector3 low = new Vector3(hip.x, GroundHeight(hip) + 1.95f, hip.z) + crumbleWay * 4.4f;
            Vector3 high = hip + (crumbleWay * 0.92f + Vector3.up * 0.3f) * shoulder;
            Vector3 joint = Vector3.Lerp(Vector3.Lerp(knee, high, heave), low, fall);
            joint = hip + (joint - hip).normalized * shoulder;
            float radians = angle * Mathf.Deg2Rad;
            Vector3 down = crumbleWay * Mathf.Sin(radians) - Vector3.up * Mathf.Cos(radians);
            Vector3 front = crumbleWay * Mathf.Cos(radians) + Vector3.up * Mathf.Sin(radians);
            Quaternion laid = Quaternion.LookRotation(front, -down);
            float weight = Smooth(bend);
            knee = Vector3.Lerp(knee, joint, weight);
            beam = Quaternion.LookRotation(knee - hip, Vector3.up);
            tall = Quaternion.Slerp(tall, laid, weight);
        }

        void UpdateStones(float dt)
        {
            if (stoneMode == StoneMode.Set || drumRest == null) return;
            stoneClock += dt;
            if (stoneMode == StoneMode.Resting && stoneClock > 12f && isAlive) BeginHoming();
            int left = 0;
            for (int i = 0; i < stoneCount; i++)
            {
                int slot = crumbleLeg * drumsPerLeg + stoneDrums[i];
                Transform drum = drums[slot];
                ref Stone stone = ref stones[i];
                switch (stoneMode)
                {
                    case StoneMode.Flying:
                        float k = Mathf.Clamp01(stoneClock / stoneFlight);
                        Vector3 place = Vector3.Lerp(stone.from, stone.to, k);
                        place.y += 4f * (4.2f + i * 0.6f) * k * (1f - k);
                        drum.SetPositionAndRotation(place, Quaternion.AngleAxis((1f - k) * (300f + 70f * i), Vector3.Cross(Vector3.up, stone.to - stone.from).normalized) * Quaternion.Slerp(stone.fromTurn, stone.toTurn, Smooth(k)));
                        break;
                    case StoneMode.Resting:
                        float jolt = Mathf.Exp(-stoneClock * 7f) * 0.25f * Mathf.Abs(Mathf.Sin(stoneClock * 17f));
                        drum.SetPositionAndRotation(stone.to + Vector3.up * jolt, stone.toTurn);
                        break;
                    case StoneMode.Called:
                        float rise = Smooth(stoneClock / stoneWarn);
                        Vector3 shiver = new Vector3(Mathf.Sin(clock * 43f + i), 0f, Mathf.Cos(clock * 39f + i * 2f)) * (0.07f * rise);
                        drum.SetPositionAndRotation(stone.to + Vector3.up * (1.1f * rise) + shiver, stone.toTurn * Quaternion.Euler(3f * Mathf.Sin(clock * 11f + i) * rise, 0f, 3f * Mathf.Cos(clock * 13f + i) * rise));
                        break;
                    case StoneMode.Homing:
                        if (stone.home) break;
                        left++;
                        float t = Mathf.Clamp01((stoneClock - i * homeStagger) / homeSeconds);
                        Transform tower = towers[crumbleLeg];
                        Vector3 seat = tower.TransformPoint(drumRest[slot]);
                        float eased = t * t;
                        Vector3 way = Vector3.Lerp(stone.from, seat, eased);
                        way.y += 1.6f * Mathf.Sin(t * Mathf.PI);
                        drum.SetPositionAndRotation(way, Quaternion.Slerp(stone.fromTurn, tower.rotation, Smooth(t)));
                        if (t < 1f) break;
                        stone.home = true;
                        left--;
                        drum.localPosition = drumRest[slot];
                        drum.localRotation = Quaternion.identity;
                        hitGlow = 0.7f;
                        if (!BossFx.canRender) break;
                        SpawnFx(fxStep, seat, 0.9f);
                        BossFx.Sound(SfxId.HammerHit, seat, 0.8f, 0.5f + 0.05f * i, 110f);
                        BossFx.Shake(seat, 30f, 0.12f);
                        break;
                }
            }
            if (stoneMode == StoneMode.Flying && stoneClock >= stoneFlight) Enter(StoneMode.Resting);
            else if (stoneMode == StoneMode.Homing && left == 0) Enter(StoneMode.Set);
        }

        void Enter(StoneMode next)
        {
            stoneMode = next;
            stoneClock = 0f;
            bool solid = next == StoneMode.Set || next == StoneMode.Resting || next == StoneMode.Called;
            for (int i = 0; i < stoneCount; i++)
            {
                Collider shell = drumShells[crumbleLeg * drumsPerLeg + stoneDrums[i]];
                if (shell != null) shell.enabled = solid;
            }
        }

        void BeginHoming()
        {
            for (int i = 0; i < stoneCount; i++)
            {
                Transform drum = drums[crumbleLeg * drumsPerLeg + stoneDrums[i]];
                stones[i].from = drum.position;
                stones[i].fromTurn = drum.rotation;
                stones[i].home = false;
            }
            Enter(StoneMode.Homing);
            stand[crumbleLeg].planted = SolePoint(transform.position + transform.rotation * (new Vector3(hips[crumbleLeg].x, 0f, hips[crumbleLeg].z) + outs[crumbleLeg] * stance));
            stand[crumbleLeg].moving = false;
        }

        public Vector3 MuzzlePoint(int side) => arms[side] != null ? arms[side].TransformPoint(new Vector3(0f, 0.34f, 2.7f)) : center;

        bool HitsSelf(Vector3 from, Vector3 to, int side, out Vector3 wound)
        {
            wound = to;
            Vector3 way = to - from;
            float length = way.magnitude;
            if (length < 1f) return false;
            Physics.SyncTransforms();
            int count = Physics.RaycastNonAlloc(from, way / length, selfHits, length - 0.6f, Layers.vehicleHullMask, QueryTriggerInteraction.Ignore);
            float nearest = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                Transform struck = selfHits[i].collider.transform;
                if (selfHits[i].distance >= nearest || !struck.IsChildOf(transform) || struck.IsChildOf(towers[side])) continue;
                nearest = selfHits[i].distance;
                wound = selfHits[i].point;
            }
            return nearest < float.MaxValue;
        }

        static readonly RaycastHit[] selfHits = new RaycastHit[24];

        void UpdateAims(byte state, float dt)
        {
            for (int side = 0; side < 2; side++)
            {
                Transform turret = ballistas[side];
                Transform arm = arms[side];
                if (turret == null || arm == null) continue;
                bool scattered = stoneMode != StoneMode.Set && crumbleLeg == side;
                bool hunting = !scattered && Time.time < sightUntil[side] && isAlive && state != stateStun;
                PlayerAgent prey = hunting && !sightLocked[side] ? Game.FindPlayer(sightTargets[side]) : null;
                if (prey != null) sightPoints[side] = prey.transform.position + Vector3.up * 0.4f;
                Vector3 idle = arm.position + transform.rotation * Heading((side == 0 ? -16f : 16f) + 14f * Mathf.Sin(clock * 0.5f + side * 2f)) * 20f - Vector3.up * 2f;
                Vector3 way = (hunting ? sightPoints[side] : idle) - arm.position;
                Transform crown = turret.parent;
                Vector3 flat = Vector3.ProjectOnPlane(way, crown.up);
                if (flat.sqrMagnitude > 0.01f) turret.rotation = Quaternion.RotateTowards(turret.rotation, Quaternion.LookRotation(flat, crown.up), dt * (hunting ? 210f : 45f));
                recoil[side] = Mathf.MoveTowards(recoil[side], 0f, dt * 2.6f);
                float slant = -Mathf.Atan2(Vector3.Dot(way, crown.up), Mathf.Max(0.1f, flat.magnitude)) * Mathf.Rad2Deg;
                float kick = Mathf.Sin(recoil[side] * Mathf.PI) * 13f;
                arm.localRotation = Quaternion.RotateTowards(arm.localRotation, Quaternion.Euler(Mathf.Clamp(slant, -40f, 74f) - kick, 0f, 0f), dt * 190f);
                bool loaded = Time.time > reloaded[side];
                if (darts[side].gameObject.activeSelf != loaded) darts[side].gameObject.SetActive(loaded);
                DrawSight(side, hunting && loaded);
            }
        }

        void DrawSight(int side, bool shown)
        {
            Transform sight = sights[side];
            if (sight == null) return;
            if (sight.gameObject.activeSelf != shown) sight.gameObject.SetActive(shown);
            if (!shown || !BossFx.canRender) return;
            Vector3 from = MuzzlePoint(side);
            Vector3 line = sightPoints[side] - from;
            float length = line.magnitude;
            if (length < 0.2f) return;
            bool locked = sightLocked[side];
            float pulse = locked ? 0.2f + 0.08f * Mathf.Sin(clock * 38f) : 0.06f + 0.02f * Mathf.Sin(clock * 14f);
            sight.SetPositionAndRotation(from, Quaternion.LookRotation(line / length));
            sight.localScale = new Vector3(pulse, pulse, length);
            if (sightRenderers[side] == null) return;
            if (sightBlock == null) sightBlock = new MaterialPropertyBlock();
            Color color = locked ? Color.Lerp(ballistaColor, Color.white, 0.55f + 0.45f * Mathf.Sin(clock * 38f)) : ballistaColor;
            color.a = locked ? 0.95f : 0.5f;
            sightRenderers[side].GetPropertyBlock(sightBlock);
            sightBlock.SetColor(baseColorId, color);
            sightRenderers[side].SetPropertyBlock(sightBlock);
        }

        void UpdateSentinels(float dt)
        {
            for (int i = 0; i < sentinels.Length; i++)
            {
                if (sentinels[i] == null) continue;
                float since = Time.time - sentinelThrow[i];
                bool alive = openness > 0.6f && isAlive;
                Quaternion turn = sentinelRest[i];
                PlayerAgent foe = alive ? target : null;
                if (foe != null)
                {
                    Vector3 way = corpo.InverseTransformPoint(foe.transform.position) - sentinels[i].localPosition;
                    way.y = 0f;
                    if (way.sqrMagnitude > 1f) turn = Quaternion.LookRotation(way);
                }
                sentinels[i].localRotation = Quaternion.RotateTowards(sentinels[i].localRotation, turn, dt * 130f);
                float raise = since < 0.35f ? Smooth(since / 0.3f) : since < 0.55f ? 1f - Smooth((since - 0.35f) / 0.12f) * 1.5f : -0.5f * (1f - Smooth((since - 0.55f) / 0.8f));
                sentinelArms[i].localRotation = Quaternion.Slerp(sentinelArms[i].localRotation, Quaternion.Euler(alive ? -150f * raise - 12f : 0f, 0f, alive ? 14f : 0f), 1f - Mathf.Exp(-22f * dt));
                sentinelHelms[i].localRotation = Quaternion.Euler(alive ? 6f + 5f * Mathf.Sin(clock * 1.3f + i) : 0f, alive ? 9f * Mathf.Sin(clock * 0.7f + i * 2f) : 0f, 0f);
            }
        }

        void ThrowHat()
        {
            if (hatGone) return;
            hatGone = true;
            hatClock = 0f;
        }

        void UpdateHat(float dt)
        {
            if (!hatGone || !hat.gameObject.activeSelf) return;
            float before = hatClock;
            hatClock += dt;
            const float blow = 0.7f;
            if (hatClock < blow)
            {
                hat.localPosition = hatRest + new Vector3(Mathf.Sin(clock * 61f), Mathf.Abs(Mathf.Sin(clock * 37f)) * 2f, Mathf.Cos(clock * 57f)) * (0.09f * hatClock / blow);
                return;
            }
            if (before < blow)
            {
                hatPlace = hat.position;
                hatTurn = hat.rotation;
                hatSpeed = transform.right * 7.5f + transform.forward * 5f + Vector3.up * 13f;
                hatSpin = transform.forward * -150f + transform.right * 90f;
                crater.gameObject.SetActive(true);
                BossFx.Shake(hatPlace, 60f, 0.5f);
            }
            float floor = GroundHeight(hatPlace);
            if (!hatLanded)
            {
                hatSpeed += Vector3.down * (17f * dt);
                hatPlace += hatSpeed * dt;
                hatTurn = Quaternion.AngleAxis(hatSpin.magnitude * dt, hatSpin.normalized) * hatTurn;
                if (hatPlace.y < floor + 1.7f && hatSpeed.y < 0f)
                {
                    hatLanded = true;
                    hatPlace.y = floor + 1.5f;
                    hatClock = 100f;
                    SpawnFx(fxRubble, hatPlace, 1.8f);
                    BossFx.Sound(SfxId.BuildBreak, hatPlace, 0.9f, 0.7f, 120f);
                    BossFx.Shake(hatPlace, 40f, 0.35f);
                }
            }
            else if (hatClock > 112f) hatPlace.y -= dt * 0.9f;
            hat.SetPositionAndRotation(hatPlace, hatTurn);
            if (hatClock > 118f) hat.gameObject.SetActive(false);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void AimRpc(ulong left, ulong right, float seconds)
        {
            for (int side = 0; side < 2; side++)
            {
                sightTargets[side] = side == 0 ? left : right;
                sightUntil[side] = Time.time + seconds;
                sightLocked[side] = false;
            }
            BossFx.Sound(SfxId.DrawbridgeMove, center, 0.6f, 1.35f, 130f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void LockRpc(byte side, Vector3 entry, Vector3 end, float seconds, bool high)
        {
            if (side > 1) return;
            sightPoints[side] = entry;
            sightLocked[side] = true;
            sightUntil[side] = Time.time + seconds + 0.05f;
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void BoltRpc(byte side, Vector3 from, Vector3 entry, Vector3 end, bool high, bool sticks)
        {
            if (side > 1) return;
            sightUntil[side] = 0f;
            reloaded[side] = Time.time + 0.95f;
            recoil[side] = 1f;
            BossFx.Sound(SfxId.FortressBallista, from, 1f, Random.Range(0.94f, 1.05f), 200f);
            BossFx.Shake(from, 34f, 0.2f);
            if (boltPrefab == null || !BossFx.canRender) return;
            FortalezaVirote bolt = Pools.Spawn(boltPrefab, from, Quaternion.LookRotation(entry - from));
            if (bolt != null) bolt.Fly(from, entry, end, boltSpeed, sticks ? boltFuse + 0.22f : 0f, high);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void HeaveRpc(byte leg, Vector3 way, float windup)
        {
            if (stoneMode != StoneMode.Set) SettleStones();
            crumbleLeg = Mathf.Clamp(leg, 0, 1);
            crumbleSide = crumbleLeg == 0 ? 1f : -1f;
            crumbleWay = way;
            crumbleWindup = windup;
            stonesHold[1 - crumbleLeg] = false;
            BossFx.Sound(SfxId.StalactiteFall, towers[crumbleLeg].position, 0.7f, 0.55f, 130f);
        }

        void SettleStones()
        {
            for (int i = 0; i < stoneCount; i++)
            {
                int slot = crumbleLeg * drumsPerLeg + stoneDrums[i];
                drums[slot].localPosition = drumRest[slot];
                drums[slot].localRotation = Quaternion.identity;
            }
            Enter(StoneMode.Set);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void ShatterRpc(byte leg, Vector3 way, Vector3[] places, float flight)
        {
            if (drumRest == null || places == null || places.Length < stoneCount) return;
            crumbleLeg = Mathf.Clamp(leg, 0, 1);
            crumbleSide = crumbleLeg == 0 ? 1f : -1f;
            crumbleWay = way;
            stoneFlight = Mathf.Max(0.3f, flight);
            for (int i = 0; i < stoneCount; i++)
            {
                Transform drum = drums[crumbleLeg * drumsPerLeg + stoneDrums[i]];
                float yaw = Mathf.Repeat(places[i].x * 37f + places[i].z * 53f, 360f);
                bool side = i == 1 || i == 3;
                stones[i] = new Stone { from = drum.position, fromTurn = drum.rotation, to = places[i] + Vector3.up * stoneHeights[i], toTurn = Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(side ? 86f : 9f, 0f, side ? 0f : 7f) };
            }
            Enter(StoneMode.Flying);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void CallStonesRpc()
        {
            if (stoneMode == StoneMode.Set) return;
            Enter(StoneMode.Called);
            BossFx.Sound(SfxId.FortressBell, center, 0.45f, 1.5f, 150f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void GatherRpc(bool rushed)
        {
            if (stoneMode != StoneMode.Set && stoneMode != StoneMode.Homing) BeginHoming();
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void ThrowRpc(byte hand, Vector3 spot, float flight)
        {
            int index = hand == 0 ? 0 : 1 + thrown++ % 2;
            if (sentinels[index] == null) return;
            sentinelThrow[index] = Time.time;
            if (rockPrefab == null || !BossFx.canRender) return;
            FortalezaPedra rock = Pools.Spawn(rockPrefab, sentinelArms[index].position, Quaternion.identity);
            if (rock != null) rock.Fly(sentinelArms[index], spot, 0.36f, flight);
            BossFx.Sound(SfxId.Whoosh, sentinelArms[index].position, 0.7f, 0.7f, 90f);
        }

        int thrown;
    }
}
