using UnityEngine;

namespace Ilhado
{
    public partial class VehicleBoat
    {
        const float crewWeight = 46f;
        const float mostSink = 2.5f;
        const float keelSkin = 0.06f;

        struct Buoy
        {
            public Vector3 local;
            public float level;
            public float rise;
            public bool known;
        }

        static readonly int[] across = { -1, 0, 1 };

        Buoy[] buoys = new Buoy[0];
        float touch;
        float airTime;
        bool aground;
        float strandedTime;
        float tippedTime;
        float pushUntil = -1f;
        float fallPace;
        double sinkingSince;
        float stiff;
        float soft;

        public float touchShare => touch;
        public float airSeconds => airTime;

        void PrepareFloats()
        {
            int rows = spec.length > 8f ? 5 : 4;
            buoys = new Buoy[rows * 3];
            for (int r = 0; r < rows; r++)
            {
                float z = Mathf.Lerp(-0.43f, 0.43f, r / (rows - 1f)) * spec.length;
                float narrow = r == rows - 1 ? 0.18f : r == rows - 2 ? 0.33f : 0.38f;
                for (int s = 0; s < 3; s++) buoys[r * 3 + s].local = new Vector3(across[s] * narrow * spec.beam, 0f, z);
            }
            stiff = Mathf.Abs(Physics.gravity.y) / spec.draft;
            soft = 2f * 0.34f * Mathf.Sqrt(stiff);
        }

        public static float SurfaceAt(float x, float z) => WaterSurface.isReady ? WaterSurface.HeightAt(x, z) + SeaPulse.HeightAt(x, z) : Game.terrain != null ? Game.terrain.WaterLevelAt(x, z) : -1000f;

        float WaterDepthHere()
        {
            Vector3 here = transform.position;
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return 0f;
            return terrain.WaterLevelAt(here.x, here.z) - terrain.GetHeight(here.x, here.z);
        }

        protected override void Simulate()
        {
            Quaternion turn = body.rotation;
            Vector3 linear = body.linearVelocity;
            ReadHelm();
            Float(turn);
            Weigh(turn);
            Sound(turn);
            if (isWreck)
            {
                if (sinkingSince <= 0d) sinkingSince = Time.timeAsDouble;
                body.AddForce(-linear * 1.1f, ForceMode.Acceleration);
                return;
            }
            if (touch > 0.02f) Sail(turn, linear);
            else Fly(turn);
            Hold(turn);
            Free(turn);
            Right();
        }

        void Float(Quaternion turn)
        {
            Vector3 origin = body.position;
            Vector3 middle = body.worldCenterOfMass;
            Vector3 linear = body.linearVelocity;
            Vector3 spinning = body.angularVelocity;
            float share = 1f / buoys.Length;
            float gravity = Mathf.Abs(Physics.gravity.y);
            float leak = isWreck ? Mathf.Clamp01((float)(Time.timeAsDouble - sinkingSince) / 14f) * 1.9f : 0f;
            float hurt = burns ? 0f : Mathf.Clamp01((smokeBelow - health01) / smokeBelow) * 0.55f;
            float lifted = spec.plane * Mathf.Clamp01((Mathf.Abs(Vector3.Dot(linear, turn * Vector3.forward)) / spec.top - 0.3f) / 0.45f);
            float rush = Mathf.Clamp01((linear.magnitude / spec.top - 0.5f) / 0.35f) * spec.hop;
            touch = 0f;
            for (int i = 0; i < buoys.Length; i++)
            {
                Vector3 point = origin + turn * buoys[i].local;
                float level = SurfaceAt(point.x, point.z);
                float rise = buoys[i].known ? Mathf.Clamp((level - buoys[i].level) / dt, -5f, 5f) : 0f;
                buoys[i].rise = Mathf.Lerp(buoys[i].rise, rise, 0.35f);
                buoys[i].level = level;
                buoys[i].known = true;
                float under = (level - point.y) / spec.draft + 1f;
                if (under <= 0f) continue;
                float wet = Mathf.Min(1f, under);
                touch += wet * share;
                float pace = Vector3.Dot(linear + Vector3.Cross(spinning, point - middle), Vector3.up);
                float push = gravity * (Mathf.Min(under, mostSink) - leak * wet - hurt * wet + lifted * wet) + Mathf.Clamp((buoys[i].rise - pace) * soft, -gravity * 1.6f, gravity * 2.4f) * wet;
                if (rush > 0f && buoys[i].rise > 0.4f) push += gravity * Mathf.Min(2f, (buoys[i].rise - 0.4f) * rush) * wet * (i >= buoys.Length / 2 ? 1.35f : 0.75f);
                body.AddForceAtPosition(Vector3.up * (Mathf.Max(0f, push) * share * body.mass), point, ForceMode.Force);
            }
            airTime = touch > 0.02f || aground ? 0f : airTime + dt;
            if (touch <= 0.02f) fallPace = Mathf.Min(fallPace, linear.y);
            else if (fallPace < -2.2f)
            {
                Slam(-fallPace);
                fallPace = 0f;
            }
            else fallPace = 0f;
            if (touch <= 0f) return;
            Vector3 level3 = new Vector3(spinning.x, 0f, spinning.z);
            body.AddTorque(-level3 * (1.5f * touch), ForceMode.Acceleration);
        }

        void Slam(float pace)
        {
            body.linearVelocity *= Mathf.Lerp(1f, 0.93f, Mathf.Clamp01((pace - 3f) / 6f));
            SlamRpc((byte)Mathf.Clamp(pace * 20f, 0f, 255f));
        }

        void Weigh(Quaternion turn)
        {
            float gravity = Mathf.Abs(Physics.gravity.y);
            for (int i = 0; i < seats.Length; i++)
            {
                if (seats[i].occupant == null || seats[i].anchor == null) continue;
                Vector3 local = transform.InverseTransformPoint(seats[i].anchor.position);
                body.AddForceAtPosition(Vector3.down * (crewWeight * gravity), body.position + turn * new Vector3(local.x * 0.7f, 0f, local.z * 0.7f), ForceMode.Force);
            }
            for (int i = 0; spec.deck && i < Game.players.Count; i++)
            {
                if (!Aboard(Game.players[i], out Vector3 local)) continue;
                body.AddForceAtPosition(Vector3.down * (crewWeight * gravity), body.position + turn * new Vector3(local.x, 0f, local.z), ForceMode.Force);
            }
            if (cargoLoad.Value == 0) return;
            Vector3 hold = trunk != null ? transform.InverseTransformPoint(trunk.transform.position) : Vector3.zero;
            body.AddForceAtPosition(Vector3.down * (cargoLoad.Value * 0.01f * spec.mass * 0.28f * gravity), body.position + turn * new Vector3(hold.x * 0.5f, 0f, hold.z * 0.5f), ForceMode.Force);
        }

        void Sound(Quaternion turn)
        {
            TerrainGenerator terrain = Game.terrain;
            aground = false;
            if (terrain == null || !terrain.isGenerated) return;
            int hits = 0;
            for (int i = 1; i < buoys.Length; i += 3)
            {
                Vector3 keel = body.position + turn * (buoys[i].local + Vector3.down * (spec.keel + keelSkin));
                if (terrain.GetHeight(keel.x, keel.z) > keel.y) hits++;
            }
            aground = hits > 0;
        }

        public bool Deeper(Vector3 from, out Vector3 way)
        {
            way = Vector3.zero;
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null) return false;
            float here = terrain.GetHeight(from.x, from.z);
            for (int ring = 1; ring <= 3; ring++)
            {
                float reach = ring * 5f;
                for (int i = 0; i < 12; i++)
                {
                    Vector3 aside = Quaternion.Euler(0f, i * 30f, 0f) * Vector3.forward;
                    float there = terrain.GetHeight(from.x + aside.x * reach, from.z + aside.z * reach);
                    if (there < here - 0.15f) way += aside * (here - there);
                }
                if (way.sqrMagnitude > 0.05f) break;
            }
            way.y = 0f;
            if (way.sqrMagnitude < 0.001f) return false;
            way.Normalize();
            return true;
        }

        void Free(Quaternion turn)
        {
            bool shoved = Time.time < pushUntil;
            bool backing = isSail && isDriven && input.move.y < -0.1f;
            bool trying = isDriven && (Mathf.Abs(throttle) > 0.15f || isSail && sailSet > 0.2f || backing);
            if (!aground || !shoved && !trying)
            {
                strandedTime = 0f;
                return;
            }
            strandedTime += dt;
            if (!Deeper(body.position, out Vector3 way)) return;
            Vector3 wanted = turn * Vector3.forward * (backing ? -1f : isSail ? 1f : Mathf.Sign(throttle));
            if (!shoved && Vector3.Dot(wanted, way) < -0.15f && strandedTime < 1.6f) return;
            float pace = Vector3.Dot(body.linearVelocity, way);
            float gravity = Mathf.Abs(Physics.gravity.y);
            body.AddForce(way * Mathf.Clamp((3.4f - pace) * 4f, 0f, 9f) + Vector3.up * (gravity * (1f - touch) * 0.72f), ForceMode.Acceleration);
        }

        void Right()
        {
            tippedTime = isTipped ? tippedTime + dt : 0f;
            if (!isDriven && !holdsCrew || tippedTime < 1.6f) return;
            tippedTime = 0f;
            RightSelf();
        }

        void Fly(Quaternion turn)
        {
            Vector3 top = turn * Vector3.up;
            Vector3 fix = Vector3.Cross(top, Vector3.up);
            Vector3 around = body.angularVelocity;
            body.AddTorque(fix * 4f - new Vector3(around.x, 0f, around.z) * 1.4f, ForceMode.Acceleration);
            if (isDriven && spec.kind == BoatBook.ski) body.AddTorque(turn * new Vector3(input.move.y * 1.2f, input.move.x * 1.6f, 0f), ForceMode.Acceleration);
        }
    }
}
