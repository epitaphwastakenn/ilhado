using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

namespace Ilhado
{
    public class HitRewind
    {
        class Track
        {
            public readonly Vector3[] positions = new Vector3[capacity];
            public readonly double[] times = new double[capacity];
            public Transform body;
            public NetworkTransform mover;
            public Vector3 present;
            public int head;
            public int count;
            public int stamp;
            public bool moved;
        }

        const int capacity = 48;
        const int blendSteps = 12;
        const float blendSpan = 3f;
        const double interval = 0.02;
        const float maxShift = 6f;
        const float minShift = 0.03f;

        readonly float[] blendAges = new float[blendSteps];
        readonly float[] blendWeights = new float[blendSteps];

        readonly Dictionary<Component, Track> tracks = new Dictionary<Component, Track>(64);
        readonly Stack<Track> spare = new Stack<Track>(64);
        readonly List<Component> stale = new List<Component>(16);
        double nextRecord;
        int stamp;

        public bool active { get; private set; }

        public HitRewind()
        {
            for (int i = 0; i < blendSteps; i++)
            {
                blendAges[i] = (i + 0.5f) * blendSpan / blendSteps;
                blendWeights[i] = Mathf.Exp(-blendAges[i]);
            }
        }

        public void Clear()
        {
            Restore();
            tracks.Clear();
            nextRecord = 0.0;
        }

        public void Record(double now)
        {
            if (now < nextRecord && now > nextRecord - 1.0) return;
            nextRecord = now + interval;
            stamp++;
            for (int i = 0; i < Game.players.Count; i++) Write(Game.players[i], now);
            if (Game.enemies != null)
            {
                IReadOnlyList<Enemy> enemies = Game.enemies.active;
                for (int i = 0; i < enemies.Count; i++) Write(enemies[i], now);
            }
            for (int i = 0; i < AnimalSystem.all.Count; i++) Write(AnimalSystem.all[i].enemyBody, now);
            for (int i = 0; i < BossBase.all.Count; i++)
            {
                if (BossBase.all[i] is DragaoGeodo dragon && dragon.isFlying) Write(dragon, now);
            }
            stale.Clear();
            foreach (KeyValuePair<Component, Track> pair in tracks)
            {
                if (pair.Value.stamp != stamp) stale.Add(pair.Key);
            }
            for (int i = 0; i < stale.Count; i++)
            {
                spare.Push(tracks[stale[i]]);
                tracks.Remove(stale[i]);
            }
        }

        void Write(Component owner, double now)
        {
            if (owner == null) return;
            if (!tracks.TryGetValue(owner, out Track track))
            {
                track = spare.Count > 0 ? spare.Pop() : new Track();
                track.head = 0;
                track.count = 0;
                track.moved = false;
                track.body = owner.transform;
                track.mover = owner.GetComponent<NetworkTransform>();
                tracks[owner] = track;
            }
            track.stamp = stamp;
            track.positions[track.head] = track.body.position;
            track.times[track.head] = now;
            track.head = (track.head + 1) % capacity;
            if (track.count < capacity) track.count++;
        }

        public void Rewind(double time, Transform shooter, double tick)
        {
            Restore();
            active = true;
            foreach (KeyValuePair<Component, Track> pair in tracks)
            {
                Track track = pair.Value;
                if (pair.Key == null || track.body == null || track.body == shooter || !Seen(track, time, tick, out Vector3 past)) continue;
                float shift = (past - track.body.position).sqrMagnitude;
                if (shift < minShift * minShift || shift > maxShift * maxShift) continue;
                track.present = track.body.position;
                track.moved = true;
                track.body.position = past;
            }
            Physics.SyncTransforms();
        }

        public void Restore()
        {
            if (!active) return;
            active = false;
            foreach (KeyValuePair<Component, Track> pair in tracks)
            {
                Track track = pair.Value;
                if (!track.moved) continue;
                track.moved = false;
                if (track.body != null) track.body.position = track.present;
            }
            Physics.SyncTransforms();
        }

        bool Seen(Track track, double time, double tick, out Vector3 position)
        {
            NetworkTransform mover = track.mover;
            if (mover == null || !mover.IsSpawned || !mover.Interpolate) return Sample(track, time, out position);
            bool serverMoves = mover.OwnerClientId == NetworkManager.ServerClientId || mover.AuthorityMode == NetworkTransform.AuthorityModes.Server;
            bool ownerDriven = mover.AuthorityMode == NetworkTransform.AuthorityModes.Owner;
            double shown = time - tick * (!serverMoves ? 1.0 : ownerDriven ? 3.0 : 2.0);
            if (!serverMoves || !mover.PositionLerpSmoothing) return Sample(track, shown, out position);
            float lag = Mathf.Max(0.001f, mover.PositionMaxInterpolationTime);
            position = Vector3.zero;
            float total = 0f;
            int step = 0;
            for (int i = 0; i < blendSteps; i++)
            {
                if (!Sample(track, shown - blendAges[i] * lag, ref step, out Vector3 point)) return false;
                float weight = blendWeights[i];
                position += point * weight;
                total += weight;
            }
            position /= total;
            return true;
        }

        static bool Sample(Track track, double time, out Vector3 position)
        {
            int step = 0;
            return Sample(track, time, ref step, out position);
        }

        static bool Sample(Track track, double time, ref int step, out Vector3 position)
        {
            position = Vector3.zero;
            if (track.count == 0) return false;
            int newer = (track.head - 1 - step + capacity) % capacity;
            position = track.positions[newer];
            if (step == 0 && time >= track.times[newer]) return true;
            for (int i = step + 1; i < track.count; i++)
            {
                step = i - 1;
                int older = (newer - 1 + capacity) % capacity;
                if (time >= track.times[older])
                {
                    double span = track.times[newer] - track.times[older];
                    float t = span > 0.0001 ? (float)((time - track.times[older]) / span) : 1f;
                    position = Vector3.Lerp(track.positions[older], track.positions[newer], t);
                    return true;
                }
                newer = older;
                position = track.positions[newer];
            }
            return true;
        }
    }
}
