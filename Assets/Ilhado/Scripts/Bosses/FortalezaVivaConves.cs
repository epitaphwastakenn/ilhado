using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public enum FortalezaPlace : byte
    {
        Away,
        Below,
        Ramp,
        Court,
        Wall,
        Roof
    }

    public partial class FortalezaViva
    {
        struct TollPlan
        {
            public Vector3 middle;
            public float yaw;
            public float step;
            public int count;
            public int gaps;
            public float interval;
            public double start;
            public int shown;
            public int rung;
        }

        const float rideRange = 45f;
        const float towerGirth = 2.2f;
        const float shoveSpeed = 10f;

        public FortalezaOnda wavePrefab;
        public ParticleSystem breathStream;

        readonly DeckRide ride = new DeckRide();
        TollPlan toll;
        bool tolling;
        float courtWind;
        bool hinted;
        bool streaming;

        public FortalezaPlace PlaceOf(PlayerAgent player) => player != null && corpo != null ? Locate(player.transform.position) : FortalezaPlace.Away;

        public FortalezaPlace Locate(Vector3 feet)
        {
            Vector3 onBridge = bridge.InverseTransformPoint(feet);
            if (Mathf.Abs(onBridge.x) < 2.5f && onBridge.z > 0.05f && onBridge.z < 7.9f && onBridge.y > -0.4f && onBridge.y < 2.4f) return FortalezaPlace.Ramp;
            Vector3 inside = corpo.InverseTransformPoint(feet);
            if (Mathf.Abs(inside.x) > 6.1f || inside.z > 6.95f || inside.z < -7f) return FortalezaPlace.Away;
            if (inside.y < 0.45f) return feet.y < GroundHeight(feet) + 3f ? FortalezaPlace.Below : FortalezaPlace.Away;
            if (inside.y > 8.3f) return FortalezaPlace.Roof;
            return inside.y > 2.3f || Mathf.Abs(inside.x) > 3.95f ? FortalezaPlace.Wall : FortalezaPlace.Court;
        }

        void RideLocal(byte state, float dt)
        {
            PlayerAgent player = Game.localPlayer;
            PlayerMotor motor = player != null ? player.motor : null;
            bool open = state != animDead || solidInDeath;
            if (motor == null || !player.isAlive || !open)
            {
                ride.Release(motor);
                return;
            }
            ride.Follow(transform, rideRange);
            if (ride.riding) TellRide(player);
            if (!motor.canRideDeck || (player.transform.position - transform.position).sqrMagnitude > rideRange * rideRange) return;
            if (!ride.riding && !isIntro) ShoveLocal(motor, dt);
            KeepClear(motor, state, dt);
            Inhale(motor, state);
        }

        void ShoveLocal(PlayerMotor motor, float dt)
        {
            Vector3 feet = motor.transform.position;
            Vector3 chest = feet + Vector3.up * 0.9f;
            for (int i = 0; i < 4; i++)
            {
                if (i < 2 && stonesHold[i]) continue;
                Vector3 knee = towers[i].position + towers[i].up * 2f;
                Vector3 sole = towers[i].TransformPoint(new Vector3(0f, -shin, 0f));
                Vector3 axis = knee - sole;
                float along = Mathf.Clamp01(Vector3.Dot(chest - sole, axis) / axis.sqrMagnitude);
                Vector3 away = chest - (sole + axis * along);
                float girth = towerGirth + 0.35f * Mathf.Clamp01(1f - along * 5f);
                if (Mathf.Abs(away.y) > 1.6f) continue;
                away.y = 0f;
                float distance = away.magnitude;
                if (distance >= girth) continue;
                Vector3 out01 = distance > 0.05f ? away / distance : transform.rotation * outs[i];
                motor.Carry(out01 * Mathf.Min(girth - distance, shoveSpeed * dt), 0f);
                return;
            }
            if ((stoneMode == StoneMode.Resting || stoneMode == StoneMode.Called) && ShoveStones(motor, feet, dt)) return;
            if (Locate(feet) != FortalezaPlace.Below) return;
            Vector3 inside = corpo.InverseTransformPoint(feet);
            float bulge = Mathf.Max(0f, 1f - (inside.x * inside.x + inside.z * inside.z) / 42f) * 3f;
            float belly = corpo.TransformPoint(new Vector3(inside.x, -bulge, inside.z)).y;
            if (feet.y + 1.85f < belly) return;
            float sideways = 6.2f - Mathf.Abs(inside.x);
            float lengthways = 7.05f - Mathf.Abs(inside.z);
            Vector3 exit = sideways < lengthways ? corpo.right * Mathf.Sign(inside.x) : corpo.forward * Mathf.Sign(inside.z);
            exit.y = 0f;
            motor.Carry(exit.normalized * (shoveSpeed * dt), 0f);
        }

        void TellRide(PlayerAgent player)
        {
            if (Time.time < nextTell || Game.players.Count < 2) return;
            nextTell = Time.time + 0.08f;
            byte seat = SeatOf(ride.surface);
            RiderRpc(player.OwnerClientId, seat, FrameOf(seat).InverseTransformPoint(player.transform.position));
        }

        float nextTell;

        byte SeatOf(Transform surface)
        {
            if (surface == null) return 0;
            if (surface.IsChildOf(bridge)) return 1;
            if (surface.IsChildOf(corpo)) return 0;
            for (int i = 0; i < towers.Length; i++) if (surface.IsChildOf(towers[i])) return (byte)(2 + i);
            return 6;
        }

        Transform FrameOf(byte seat) => seat == 0 ? corpo : seat == 1 ? bridge : seat < 6 ? towers[seat - 2] : transform;

        [Rpc(SendTo.NotMe, InvokePermission = RpcInvokePermission.Everyone, Delivery = RpcDelivery.Unreliable)]
        void RiderRpc(ulong rider, byte seat, Vector3 local)
        {
            if (corpo != null && seat < 7 && local.sqrMagnitude < 2500f) DeckRiders.Note(rider, FrameOf(seat), local);
        }

        void KeepClear(PlayerMotor motor, byte state, float dt)
        {
            Vector3 feet = motor.transform.position;
            if (ride.surface != null && ride.surface.IsChildOf(bridge) && jawAngle < 100f && state != stateSlam)
            {
                Vector3 inward = -corpo.forward;
                inward.y = 0f;
                motor.Drag(inward.normalized * 7.5f);
                return;
            }
            Vector3 inside = corpo.InverseTransformPoint(feet);
            if (grateLift > 1.95f || Mathf.Abs(inside.x) > 2.3f || Mathf.Abs(inside.z - 5.6f) > 0.62f || inside.y < 0.4f || inside.y > 3f) return;
            motor.Carry(corpo.forward * ((inside.z < 5.75f ? -5f : 5f) * dt), 0f);
        }

        bool ShoveStones(PlayerMotor motor, Vector3 feet, float dt)
        {
            for (int i = 0; i < stoneCount; i++)
            {
                Vector3 away = feet - stones[i].to;
                if (away.y > stoneHeights[i] * 0.55f || away.y < -3f) continue;
                away.y = 0f;
                float distance = away.magnitude;
                if (distance >= 2.05f) continue;
                motor.Carry((distance > 0.05f ? away / distance : Vector3.right) * Mathf.Min(2.05f - distance, shoveSpeed * dt), 0f);
                return true;
            }
            return false;
        }

        void Inhale(PlayerMotor motor, byte state)
        {
            courtWind = Mathf.Max(0f, courtWind - Time.deltaTime);
            Vector3 feet = motor.transform.position;
            FortalezaPlace place = Locate(feet);
            if (courtWind > 0f && place == FortalezaPlace.Court)
            {
                motor.Drag(corpo.forward * 1.6f);
                return;
            }
            if (state != stateInhale || animStateTime > breathSeconds || motor.isTossed || place >= FortalezaPlace.Court) return;
            float strength = Smooth(animStateTime / 0.6f);
            float hold = motor.isProne ? 0.45f : motor.isCrouching ? 0.75f : 1f;
            if (place == FortalezaPlace.Ramp)
            {
                Vector3 throat = corpo.TransformPoint(new Vector3(0f, hingeHeight, 3f)) - feet;
                throat.y = 0f;
                motor.Drag(throat.normalized * (6.4f * strength));
                return;
            }
            Vector3 mouth = transform.position + transform.forward * 12f;
            Vector3 way = mouth - feet;
            way.y = 0f;
            Vector3 seen = feet - (transform.position + transform.forward * 4f);
            seen.y = 0f;
            float distance = way.magnitude;
            if (seen.magnitude > breathRange || distance < 0.3f || Vector3.Angle(transform.forward, seen) > breathAngle * 0.5f + 4f) return;
            motor.Drag(way / distance * (Mathf.Lerp(6f, 3.4f, distance / breathRange) * strength * hold));
        }

        void UpdateTolls()
        {
            bool drawing = animState.Value == stateInhale && animStateTime < breathSeconds;
            if (breathStream != null && drawing != streaming)
            {
                streaming = drawing;
                if (drawing) breathStream.Play(true);
                else breathStream.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
            if (!tolling) return;
            float now = (float)(NetTime() - toll.start);
            if (!isAlive || animState.Value == stateStun || now > toll.count * toll.interval + 1f)
            {
                tolling = false;
                return;
            }
            float lead = Mathf.Min(1.9f, toll.interval + 0.25f);
            if (toll.shown < toll.count && now >= toll.shown * toll.interval - lead)
            {
                int k = toll.shown++;
                float delay = Mathf.Max(0.05f, k * toll.interval - now);
                if (wavePrefab != null && BossFx.canRender)
                {
                    FortalezaOnda wave = Pools.Spawn(wavePrefab, toll.middle, Quaternion.identity);
                    if (wave != null) wave.Begin(toll.middle, toll.yaw + toll.step * k, toll.gaps, delay, waveFrom, waveSpeed, waveReach);
                }
            }
            if (toll.rung >= toll.count || now < toll.rung * toll.interval) return;
            toll.rung++;
            SwingBell(195f);
            hitGlow = 0.8f;
            if (toll.rung % 2 == 1 && BossFx.canRender) SpawnFx(fxToll, bellPoint, 1.8f);
            BossFx.Sound(SfxId.FortressBell, bellPoint, 1f, 1f - 0.03f * toll.rung, 240f);
        }

        void NoteCritical(Vector3 point) => PunchRpc(point, 0.4f);

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void TollRpc(Vector3 middle, float yaw, float step, byte count, byte gaps, float interval, double start)
        {
            toll = new TollPlan { middle = middle, yaw = yaw, step = step, count = count, gaps = gaps, interval = interval, start = start };
            tolling = true;
            SwingBell(120f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void RungRpc(Vector3 point)
        {
            tolling = false;
            SwingBell(270f);
            hitGlow = 1f;
            BossFx.Sound(SfxId.FortressBell, point, 1f, 0.82f, 260f);
            BossFx.LaunchShockwave(Ground(transform.position), 26f, 24f, tollColor);
            BossFx.Shake(point, 60f, 0.8f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void RampRpc()
        {
            PlayerAgent local = Game.localPlayer;
            if (hinted || local == null || !local.isAlive || NetTime() < bellReadyAt.Value || PlanarDistance(local.transform.position, transform.position) > 45f) return;
            hinted = true;
            GameEvents.Notify("A ponte caiu! Suba por ela e toque o sino.", tollColor);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void CourtRpc(float seconds)
        {
            courtWind = seconds;
            PlayerAgent local = Game.localPlayer;
            if (local != null && PlaceOf(local) == FortalezaPlace.Court) GameEvents.Notify("O castelo vai soprar! Suba a escada!", breathColor);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
        void PunchRpc(Vector3 point, float strength)
        {
            hitGlow = Mathf.Max(hitGlow, strength);
            if (openness > 0.5f || (point - bellPoint).sqrMagnitude > 9f || Time.time < nextChime) return;
            nextChime = Time.time + 0.16f;
            SwingBell(45f + 60f * strength);
            BossFx.Sound(SfxId.FortressBell, point, 0.32f, 1.7f, 90f);
        }

        float nextChime;

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        public void RequestRingRpc(RpcParams rpcParams = default) => ServerRing(Game.FindPlayer(rpcParams.Receive.SenderClientId));

        public bool bellRests => NetTime() < bellReadyAt.Value;
        public bool bellAnswers => isAlive && !isIntro && !invulnerable.Value && animState.Value != stateStun && animState.Value != animDead;
    }
}
