using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class GrassField
    {
        const float wheelReach = 40f;
        const float wheelPress = 2.2f;
        const float litterReach = 20f;
        const float litterDepth = 40f;
        const float litterPause = 0.3f;
        const float litterMargin = 0.6f;

        readonly Collider[] touched = new Collider[512];
        readonly List<Vector3> litter = new List<Vector3>();
        readonly List<Vehicle> parked = new List<Vehicle>();
        readonly Dictionary<long, int> litterNow = new Dictionary<long, int>();
        float litterAt;

        public int replanted { get; private set; }

        int PressWheels(Vector3 near, int count)
        {
            for (int i = 0; i < Vehicle.all.Count && count + 1 < pressLimit; i++)
            {
                Vehicle vehicle = Vehicle.all[i];
                if (vehicle == null || (vehicle.transform.position - near).sqrMagnitude > wheelReach * wheelReach) continue;
                Vector3 middle = vehicle.transform.position;
                Vector3 along = vehicle.transform.forward * (vehicle.shape.extents.z * 0.5f);
                presses[count++] = new Vector4(middle.x + along.x, middle.y + along.y, middle.z + along.z, wheelPress);
                presses[count++] = new Vector4(middle.x - along.x, middle.y - along.y, middle.z - along.z, wheelPress);
            }
            return count;
        }

        void WatchLitter(TerrainGenerator terrain, Vector3 eye)
        {
            if (Time.unscaledTime < litterAt) return;
            litterAt = Time.unscaledTime + litterPause;
            int count = Physics.OverlapBoxNonAlloc(eye, new Vector3(litterReach, litterDepth, litterReach), touched, Quaternion.identity, Layers.itemMask, QueryTriggerInteraction.Collide);
            if (count == touched.Length) return;
            litterNow.Clear();
            for (int i = 0; i < count; i++)
            {
                if (Lies(touched[i], terrain, out Vector3 spot)) Share(spot.x, spot.z, litterMargin, Mark(spot));
            }
            for (int i = 0; i < Vehicle.all.Count; i++)
            {
                Vehicle vehicle = Vehicle.all[i];
                if (Rests(vehicle, terrain)) Share(vehicle.transform.position.x, vehicle.transform.position.z, Span(vehicle), Mark(vehicle));
            }
            float near = litterReach - chunkSize * 0.5f - litterMargin;
            foreach (KeyValuePair<long, Chunk> pair in chunks)
            {
                Chunk chunk = pair.Value;
                if (chunk.version != version || Mathf.Abs((chunk.x + 0.5f) * chunkSize - eye.x) > near || Mathf.Abs((chunk.z + 0.5f) * chunkSize - eye.z) > near || Mathf.Abs(chunk.bounds.center.y - eye.y) > litterDepth - 12f) continue;
                litterNow.TryGetValue(pair.Key, out int expected);
                if (expected == chunk.litter) continue;
                chunk.version = -1;
                cursor = 0;
                replanted++;
            }
        }

        void Gather(Chunk chunk, TerrainGenerator terrain, float middle)
        {
            litter.Clear();
            parked.Clear();
            chunk.litter = 0;
            float half = chunkSize * 0.5f + litterMargin + 1f;
            int count = Physics.OverlapBoxNonAlloc(new Vector3((chunk.x + 0.5f) * chunkSize, middle, (chunk.z + 0.5f) * chunkSize), new Vector3(half, litterDepth, half), touched, Quaternion.identity, Layers.itemMask, QueryTriggerInteraction.Collide);
            for (int i = 0; i < count; i++)
            {
                if (!Lies(touched[i], terrain, out Vector3 spot) || !Reaches(spot.x, spot.z, litterMargin, chunk)) continue;
                litter.Add(spot);
                chunk.litter += Mark(spot);
            }
            for (int i = 0; i < Vehicle.all.Count; i++)
            {
                Vehicle vehicle = Vehicle.all[i];
                if (!Rests(vehicle, terrain) || !Reaches(vehicle.transform.position.x, vehicle.transform.position.z, Span(vehicle), chunk)) continue;
                parked.Add(vehicle);
                chunk.litter += Mark(vehicle);
            }
        }

        float Room(float x, float z)
        {
            float room = 1f;
            for (int i = 0; i < litter.Count; i++)
            {
                float dx = x - litter[i].x;
                float dz = z - litter[i].z;
                float gap = Mathf.Sqrt(dx * dx + dz * dz) - litter[i].y;
                if (gap <= 0f) return 0f;
                room = Mathf.Min(room, 0.4f + gap * 1.5f);
            }
            for (int i = 0; i < parked.Count; i++)
            {
                Transform body = parked[i].transform;
                Bounds shape = parked[i].shape;
                Vector3 local = body.InverseTransformPoint(new Vector3(x, body.position.y, z)) - shape.center;
                if (Mathf.Abs(local.x) < shape.extents.x + 0.04f && Mathf.Abs(local.z) < shape.extents.z + 0.04f) return 0f;
            }
            return room;
        }

        void Share(float x, float z, float margin, int mark)
        {
            int lastX = Mathf.FloorToInt((x + margin) / chunkSize);
            int lastZ = Mathf.FloorToInt((z + margin) / chunkSize);
            for (int cz = Mathf.FloorToInt((z - margin) / chunkSize); cz <= lastZ; cz++)
            {
                for (int cx = Mathf.FloorToInt((x - margin) / chunkSize); cx <= lastX; cx++)
                {
                    long key = Key(cx, cz);
                    litterNow.TryGetValue(key, out int sum);
                    litterNow[key] = sum + mark;
                }
            }
        }

        static bool Reaches(float x, float z, float margin, Chunk chunk)
        {
            return chunk.x >= Mathf.FloorToInt((x - margin) / chunkSize) && chunk.x <= Mathf.FloorToInt((x + margin) / chunkSize) && chunk.z >= Mathf.FloorToInt((z - margin) / chunkSize) && chunk.z <= Mathf.FloorToInt((z + margin) / chunkSize);
        }

        static bool Lies(Collider part, TerrainGenerator terrain, out Vector3 spot)
        {
            Bounds bounds = part.bounds;
            spot = new Vector3(bounds.center.x, Mathf.Min(Mathf.Max(bounds.extents.x, bounds.extents.z), 1.1f) + 0.08f, bounds.center.z);
            return Mathf.Abs(bounds.min.y - terrain.GetHeight(spot.x, spot.z)) < 0.6f;
        }

        static bool Rests(Vehicle vehicle, TerrainGenerator terrain)
        {
            if (vehicle == null || vehicle.speed > Vehicle.restSpeed) return false;
            Vector3 place = vehicle.transform.position;
            return Mathf.Abs(place.y - terrain.GetHeight(place.x, place.z)) < 1.2f;
        }

        static float Span(Vehicle vehicle) => new Vector2(vehicle.shape.extents.x, vehicle.shape.extents.z).magnitude;

        static int Mark(Vector3 spot) => (Mathf.RoundToInt(spot.x * 4f) * 73856093) ^ (Mathf.RoundToInt(spot.z * 4f) * 19349663) ^ (Mathf.RoundToInt(spot.y * 8f) * 83492791);

        static int Mark(Vehicle vehicle)
        {
            Vector3 place = vehicle.transform.position;
            return (Mathf.RoundToInt(place.x * 2f) * 73856093) ^ (Mathf.RoundToInt(place.z * 2f) * 19349663) ^ (Mathf.RoundToInt(vehicle.transform.eulerAngles.y / 15f) * 83492791);
        }
    }
}
