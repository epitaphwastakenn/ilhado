using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class VehicleHeli
    {
        const float padRadius = 7f;
        const float padSearch = 90;
        const int padWidest = 5;
        const float padPatience = 5f;

        static readonly List<Obstacle> padObstacles = new List<Obstacle>();
        static readonly Collider[] padHits = new Collider[24];

        Vector3 pad;
        bool padKnown;
        float padTimer;
        bool padScare;
        int padMisses;
        int padGivenUp;
        float padStall;
        Vector3 padShift;
        bool steerFree;

        Vector3 AutoPilotWish(Vector3 position, Vector3 flat, ref float lift)
        {
            if (!canRun)
            {
                lift = 0f;
                return Vector3.zero;
            }
            padTimer -= dt;
            bool stuck = padKnown && flat.sqrMagnitude < 1f && Mathf.Abs(body.linearVelocity.y) < 0.25f;
            padStall = stuck ? padStall + dt : 0f;
            if (padStall > padPatience)
            {
                padStall = 0f;
                padScare = true;
                padGivenUp = Mathf.Min(padGivenUp + 1, padWidest);
            }
            if (padScare)
            {
                padScare = false;
                padKnown = false;
                padTimer = 1.2f;
                holdHeight = Mathf.Max(holdHeight, position.y + 7f);
                padShift = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward * (16f + padGivenUp * 14f);
            }
            if (padTimer <= 0f && (!padKnown || altitude > 3f))
            {
                padTimer = padKnown ? 4f : 0.6f;
                if (!padKnown || !PadClear(pad, this)) padKnown = FindPad(position + flat * 1.2f + padShift, out pad, this, 1 + padMisses);
                padMisses = padKnown ? 0 : Mathf.Min(padMisses + 1, padWidest);
            }
            if (!padKnown)
            {
                lift = 0f;
                if (padShift != Vector3.zero && padTimer > 0f) return Vector3.zero;
                Vector3 inland = new Vector3(-position.x, 0f, -position.z);
                return Vector3.ClampMagnitude(inland * 0.3f, 12f);
            }
            Vector3 way = new Vector3(pad.x - position.x, 0f, pad.z - position.z);
            float away = way.magnitude;
            if (away > 12f) goalHeading = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
            lift = away < (altitude < 9f ? 1.9f : 1.1f) && flat.sqrMagnitude < 3f ? -1f : 0f;
            return Vector3.ClampMagnitude(way * 0.55f, 12f);
        }

        public string PadReport() => padKnown ? $"clareira a {Vector2.Distance(new Vector2(pad.x, pad.z), new Vector2(transform.position.x, transform.position.z)):0.0} m" : "sem clareira";

        bool isHigh => IsSpawned && isRunnable && !isLandedShown && altitude > 1.5f;

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            if (IsServer)
            {
                Survey(transform.position, 70f);
                isLanded = altitude < 1.5f;
            }
            if (!isLanded || !isLandedShown || engineOn) rotor = 1f;
            SpawnRotor();
        }

        public override Vector3 SavePosition()
        {
            if (isTowed) return base.SavePosition();
            if (!isHigh || !FindPad(transform.position, out Vector3 spot, this)) return transform.position;
            return new Vector3(spot.x, Game.terrain.GetHeight(spot.x, spot.z) + 0.04f, spot.z);
        }

        public override Quaternion SaveRotation()
        {
            if (isTowed) return base.SaveRotation();
            if (!isHigh || !FindPad(transform.position, out Vector3 spot, this)) return transform.rotation;
            return Quaternion.FromToRotation(Vector3.up, Game.terrain.GetNormal(spot.x, spot.z)) * Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        }

        public static bool FindPad(Vector3 around, out Vector3 found, Vehicle self = null, int spread = 1)
        {
            for (int i = 0; i < padSearch; i++)
            {
                float angle = i * 2.39996f;
                float distance = 4.6f * spread * Mathf.Sqrt(i);
                found = new Vector3(around.x + Mathf.Cos(angle) * distance, 0f, around.z + Mathf.Sin(angle) * distance);
                if (PadClear(found, self)) return true;
            }
            found = around;
            return false;
        }

        public static bool PadClear(Vector3 point, Vehicle self = null)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return false;
            if (!terrain.IsLand(point.x, point.z) || terrain.GetNormal(point.x, point.z).y < 0.965f) return false;
            float ground = terrain.GetHeight(point.x, point.z);
            for (int i = 0; i < 4; i++)
            {
                float x = point.x + ((i & 1) == 0 ? -2.4f : 2.4f);
                float z = point.z + ((i & 2) == 0 ? -2.4f : 2.4f);
                if (Mathf.Abs(terrain.GetHeight(x, z) - ground) > 0.85f) return false;
            }
            float wide = self is VehicleHeli heli ? heli.rotorRadius / 4.15f : 1f;
            terrain.QueryObstacles(point, padRadius * wide, padObstacles);
            if (padObstacles.Count > 0) return false;
            return !Crowded(new Vector3(point.x, ground + 0.4f + 4f * wide, point.z), 4f * wide, Layers.structureMask | Layers.defaultMask | Layers.vehicleMask, self);
        }

        internal static bool Crowded(Vector3 center, float radius, int mask, Vehicle self)
        {
            int count = Physics.OverlapSphereNonAlloc(center, radius, padHits, mask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (self == null || padHits[i].gameObject.layer != Layers.vehicle || Of(padHits[i]) != self) return true;
            }
            return false;
        }

        public override void SteerView(
            PlayerSeat seat,
            bool chase,
            float turn,
            float idleTime,
            float step,
            ref float yaw,
            ref float pitch
        )
        {
            if (!seat.isDriver)
            {
                if (!GunnerOf(seat.index)) yaw += turn;
                return;
            }
            if (isLanded)
            {
                steerFree = false;
                if (!chase) yaw += turn;
                return;
            }
            if (GameInput.aimHeld)
            {
                steerFree = true;
                yaw += turn;
                return;
            }
            if (steerFree)
            {
                float ease = 1f - Mathf.Exp(-9f * step);
                yaw = Mathf.LerpAngle(yaw + turn, heading, ease);
                pitch = Mathf.Lerp(pitch, chase ? chasePitch : 6f, ease);
                if (Mathf.Abs(Mathf.DeltaAngle(yaw, heading)) < 2f) steerFree = false;
                return;
            }
            float lead = Mathf.DeltaAngle(heading, yaw);
            float most = chase ? 140f : 80f;
            if (Mathf.Abs(lead) > most) yaw = heading + Mathf.Sign(lead) * most;
        }
    }
}
