using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class VehicleHeli
    {
        const float padRadius = 7f;
        const float padSearch = 90;

        static readonly List<Obstacle> padObstacles = new List<Obstacle>();
        static readonly Collider[] padHits = new Collider[24];

        bool steerFree;

        bool isHigh => IsSpawned && isRunnable && !isLandedShown && altitude > 1.5f;

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            if (IsServer)
            {
                Survey(transform.position, 70f);
                isLanded = altitude < 1.5f;
            }
            if (engineOn || IsServer && !isLanded) rotor = 1f;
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
