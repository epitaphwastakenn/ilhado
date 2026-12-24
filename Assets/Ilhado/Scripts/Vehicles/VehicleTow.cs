using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public abstract partial class Vehicle
    {
        const float towStiffness = 0.24f;
        const float towPullLimit = 26f;
        const float towAirDrag = 1.1f;
        const float towUpright = 15f;
        const float towSteady = 5f;
        const float towWeight = 5f;
        const float towJolt = 0.35f;
        const float softDrop = 12f;
        const float softTime = 3f;
        const int drySearch = 480;

        static readonly List<Obstacle> dropObstacles = new List<Obstacle>();

        [NonSerialized] public NetworkVariable<ulong> towedBy = new NetworkVariable<ulong>();

        VehicleHeliCarga tower;
        float unhooked = -10f;
        ulong droppedBy;

        protected virtual bool simulatesTowed => false;

        public bool isTowed => IsSpawned && towedBy.Value != 0;
        bool Hung(float jolt) => isTowed || jolt < softDrop && wasJustDropped;
        public VehicleHeliCarga carrier => isTowed ? Carrier() : null;
        public virtual float roofHeight => shape.max.y;
        public Vector3 roofPoint => transform.TransformPoint(new Vector3(shape.center.x, roofHeight, shape.center.z));
        protected bool wasJustDropped => Time.time - unhooked < softTime;

        bool HangsWith(Vehicle other) => other != null && (LinkedTo(other) || other.LinkedTo(this));

        bool LinkedTo(Vehicle other) => isTowed ? towedBy.Value == other.NetworkObjectId : wasJustDropped && droppedBy == other.NetworkObjectId;

        VehicleHeliCarga Carrier()
        {
            ulong wanted = towedBy.Value;
            if (tower != null && tower.IsSpawned && tower.NetworkObjectId == wanted) return tower;
            tower = NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(wanted, out NetworkObject found) && found != null ? found.GetComponent<VehicleHeliCarga>() : null;
            return tower;
        }

        Vector3 Dropped()
        {
            Vector3 point = transform.position;
            if (Game.terrain == null || !Game.terrain.isGenerated) return point;
            if (FindDry(point, out Vector3 clear)) return new Vector3(clear.x, clear.y + 0.1f, clear.z);
            float floor = Mathf.Max(Game.terrain.GetHeight(point.x, point.z), Game.terrain.seaLevel - 0.4f);
            if (Physics.Raycast(point + Vector3.up * 0.5f, Vector3.down, out RaycastHit hit, 400f, Layers.structureMask, QueryTriggerInteraction.Ignore)) floor = Mathf.Max(floor, hit.point.y);
            return new Vector3(point.x, floor + 0.1f, point.z);
        }

        bool FindDry(Vector3 around, out Vector3 found)
        {
            TerrainGenerator terrain = Game.terrain;
            float room = roomNeeded + 0.6f;
            for (int i = 0; i < drySearch; i++)
            {
                float angle = i * 2.39996f;
                float distance = 2.2f * Mathf.Sqrt(i) * (1f + i * 0.012f);
                found = new Vector3(around.x + Mathf.Cos(angle) * distance, 0f, around.z + Mathf.Sin(angle) * distance);
                if (!terrain.IsLand(found.x, found.z) || terrain.IsCaveFootprint(found.x, found.z) || terrain.GetNormal(found.x, found.z).y < 0.93f) continue;
                terrain.QueryObstacles(found, room, dropObstacles);
                bool blocked = dropObstacles.Count > 0;
                dropObstacles.Clear();
                found.y = terrain.GetHeight(found.x, found.z);
                if (!blocked && !VehicleHeli.Crowded(found + Vector3.up * (room + 0.4f), room, Layers.structureMask | Layers.defaultMask | Layers.vehicleMask, this)) return true;
            }
            found = around;
            return false;
        }

        void SpawnTow() => towedBy.OnValueChanged += OnTowChanged;

        void DespawnTow()
        {
            towedBy.OnValueChanged -= OnTowChanged;
            VehicleHeliCarga held = tower;
            tower = null;
            if (held != null) held.PassBy(this, true);
        }

        void OnTowChanged(ulong previous, ulong current)
        {
            VehicleHeliCarga before = tower;
            tower = null;
            if (current != 0)
            {
                isParked = false;
                ApplyAuthority();
                VehicleHeliCarga next = Carrier();
                if (next != null) next.PassBy(this, false);
                return;
            }
            unhooked = Time.time;
            droppedBy = previous;
            if (before != null) before.LetGo(this);
            if (simulates) Wake();
        }

        internal void ServerHang(VehicleHeliCarga by)
        {
            if (!IsServer) return;
            towedBy.Value = by != null ? by.NetworkObjectId : 0;
            if (by != null)
            {
                TellOccupants("Vocês foram fisgados pelo helicóptero de carga!", UiTheme.bad);
                return;
            }
            PlayerAgent pilot = driver;
            if (pilot != null && pilot.isAlive)
            {
                if (OwnerClientId != pilot.OwnerClientId) NetworkObject.ChangeOwnership(pilot.OwnerClientId);
            }
            else if (!IsOwner) NetworkObject.RemoveOwnership();
        }

        void Hang()
        {
            VehicleHeliCarga by = Carrier();
            if (by == null || by.body == null) return;
            by.PassBy(this, false);
            if (simulatesTowed) Simulate();
            else body.AddForce(Vector3.down * towWeight, ForceMode.Acceleration);
            Vector3 top = body.rotation * Vector3.up;
            Vector3 heart = body.worldCenterOfMass;
            Vector3 hang = by.winchPoint;
            Vector3 way = hang - heart;
            float distance = way.magnitude;
            Vector3 along = distance > 0.01f ? way / distance : Vector3.up;
            float length = by.HangLength(this) + Mathf.Max(0.3f, roofHeight - centerOfMass.y);
            Vector3 linear = body.linearVelocity;
            Vector3 lead = by.winchVelocity;
            Vector3 drift = linear - lead;
            float stretch = distance - length;
            body.AddForce(-drift * towAirDrag, ForceMode.Acceleration);
            if (stretch > -0.05f)
            {
                float closing = Vector3.Dot(drift, along);
                float wanted = Mathf.Clamp(stretch * towStiffness / dt, 0f, towPullLimit);
                float change = Mathf.Max(0f, wanted - closing);
                body.AddForce(along * change, ForceMode.VelocityChange);
                Vector3 around = body.angularVelocity;
                Vector3 straight = Vector3.Slerp(Vector3.up, along, 0.7f);
                Vector3 fix = Vector3.Cross(top, straight) * towUpright;
                float turned = Mathf.DeltaAngle(body.rotation.eulerAngles.y, by.body.rotation.eulerAngles.y);
                fix += Vector3.up * Mathf.Clamp(turned * 0.012f, -0.5f, 0.5f);
                body.AddTorque(fix - around * (simulatesTowed ? 1.8f : towSteady), ForceMode.Acceleration);
            }
            if (linear.sqrMagnitude > 60f * 60f) body.linearVelocity = linear.normalized * 60f;
        }
    }
}
